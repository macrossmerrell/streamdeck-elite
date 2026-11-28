using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using BarRaider.SdTools;
using EliteJournalReader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

namespace Elite.Buttons
{
    [PluginActionId("com.mhwlng.elite.planetinfo")]
    public class PlanetInfo : EliteKeypadBase
    {
        // Atmosphere abbreviation lookup
        private static readonly Dictionary<string, string> AtmosphereAbbreviations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "silicate vapour",        "SILICATE\nVAPOUR" },
            { "silicate vapor",         "SILICATE\nVAPOUR" },
            { "oxygen",                 "OXYGEN" },
            { "ammonia",                "AMMONIA" },
            { "nitrogen",               "NITROGEN" },
            { "methane",                "METHANE" },
            { "argon",                  "ARGON" },
            { "water",                  "WATER" },
            { "sulphur dioxide",        "SULPHUR\nDIOXIDE" },
            { "sulfur dioxide",         "SULPHUR\nDIOXIDE" },
            { "neon rich",              "NEON\nRICH" },
            { "argon rich",             "ARGON\nRICH" },
            { "carbon dioxide rich",    "CARBON\nDIOXIDE\nRICH" },
            { "carbon dioxide",         "CARBON\nDIOXIDE" },
            { "helium",                 "HELIUM" },
            { "neon",                   "NEON" },
            { "metallic vapour",        "METALLIC\nVAPOUR" },
            { "metallic vapor",         "METALLIC\nVAPOUR" },
            { "water rich",             "WATER\nRICH" },
            { "methane rich",           "METHANE\nRICH" },
            { "ammonia rich",           "AMMONIA\nRICH" },
            { "ammonia and oxygen",     "AMMONIA\nOXYGEN" },
            { "suitable for water-based life", "WATER\nBASED\nLIFE" },
            { "no atmosphere",          "NONE" },
            { "",                       "NONE" }
        };

        private static string AbbreviateAtmosphere(string atmosphere)
        {
            if (string.IsNullOrWhiteSpace(atmosphere)) return "NONE";

            // Capture "hot " / "thin " / "thick " as their own prefix lines instead of
            // discarding them or cramming them in with the body text.
            var cleaned = atmosphere.Trim();
            var prefixWords = new List<string>();

            bool strippedOne = true;
            while (strippedOne)
            {
                strippedOne = false;
                if (cleaned.StartsWith("hot ", StringComparison.OrdinalIgnoreCase))
                {
                    prefixWords.Add("HOT");
                    cleaned = cleaned.Substring(4).Trim();
                    strippedOne = true;
                }
                else if (cleaned.StartsWith("thin ", StringComparison.OrdinalIgnoreCase))
                {
                    prefixWords.Add("THIN");
                    cleaned = cleaned.Substring(5).Trim();
                    strippedOne = true;
                }
                else if (cleaned.StartsWith("thick ", StringComparison.OrdinalIgnoreCase))
                {
                    prefixWords.Add("THICK");
                    cleaned = cleaned.Substring(6).Trim();
                    strippedOne = true;
                }
            }

            if (cleaned.EndsWith(" atmosphere", StringComparison.OrdinalIgnoreCase))
                cleaned = cleaned.Substring(0, cleaned.Length - 11).Trim();
            if (cleaned.Equals("atmosphere", StringComparison.OrdinalIgnoreCase) || cleaned.Length == 0)
                return prefixWords.Count > 0 ? string.Join(" ", prefixWords) + "\nNONE" : "NONE";

            string body;
            if (AtmosphereAbbreviations.TryGetValue(cleaned, out var abbr))
            {
                body = abbr;
            }
            else
            {
                // Fallback - uppercase, split at first space if multi-word
                var upper = cleaned.ToUpper();
                var spaceIdx = upper.IndexOf(' ');
                body = spaceIdx > 0
                    ? upper.Substring(0, spaceIdx) + "\n" + upper.Substring(spaceIdx + 1)
                    : upper;
            }

            if (prefixWords.Count == 0) return body;

            // Each prefix word (HOT, THIN, THICK) gets its own line rather than being crammed
            // together, then merge from the front until we're at 4 lines max - the button has
            // room for a fourth line and shouldn't leave it unused.
            var allLines = new List<string>(prefixWords);
            allLines.AddRange(body.Split('\n'));

            while (allLines.Count > 4)
            {
                allLines[1] = allLines[0] + " " + allLines[1];
                allLines.RemoveAt(0);
            }

            return string.Join("\n", allLines);
        }

        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                var instance = new PluginSettings
                {
                    PrimaryImageFilename = string.Empty,
                    DefaultImageFilename = string.Empty,
                    AtmosphereColor = "#ffffff",
                    TemperatureColor = "#ff8800",
                    AtmosphereVerticalPosition = "28",
                    TemperatureVerticalPosition = "128",
                    TextBold = "true"
                };
                return instance;
            }

            [FilenameProperty]
            [JsonProperty(PropertyName = "primaryImage")]
            public string PrimaryImageFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "defaultImage")]
            public string DefaultImageFilename { get; set; }

            [JsonProperty(PropertyName = "atmosphereColor")]
            public string AtmosphereColor { get; set; }

            [JsonProperty(PropertyName = "temperatureColor")]
            public string TemperatureColor { get; set; }

            [JsonProperty(PropertyName = "atmosphereVerticalPosition")]
            public string AtmosphereVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "temperatureVerticalPosition")]
            public string TemperatureVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "textBold")]
            public string TextBold { get; set; }
        }

        private PluginSettings settings;
        private long _lastDrawnVersion = -1;
        private int _ticksSinceDraw;
        private Bitmap _primaryImage = null;
        private Bitmap _defaultImage = null;
        private string _primaryFile;
        private string _defaultFile;
        private SolidBrush _atmosphereBrush = new SolidBrush(Color.White);
        private SolidBrush _temperatureBrush = new SolidBrush(Color.FromArgb(255, 136, 0));

        private void DrawAtmosphereText(Graphics graphics, string text, SolidBrush brush, double verticalPosition, int width, float maxBlockHeight)
        {
            if (string.IsNullOrEmpty(text)) return;

            var isBold = settings.TextBold == "true";
            var fontStyle = isBold ? FontStyle.Bold : FontStyle.Regular;
            var lines = text.Split('\n');

            var startSize = (int)(64 * (width / 256.0));
            if (startSize < 8) startSize = 8;

            for (int adjustedSize = startSize; adjustedSize >= 8; adjustedSize -= 1)
            {
                using var testFont = new Font("Arial", adjustedSize, fontStyle);
                bool fits = true;
                var lineWidths = new float[lines.Length];
                var lineHeights = new float[lines.Length];
                float totalHeight = 0f;

                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i];
                    if (string.IsNullOrEmpty(line)) { lineWidths[i] = 0; lineHeights[i] = testFont.Height; totalHeight += testFont.Height * 1.1f; continue; }

                    var sf = new StringFormat(StringFormat.GenericTypographic);
                    sf.SetMeasurableCharacterRanges(new[] { new CharacterRange(0, line.Length) });
                    var regions = graphics.MeasureCharacterRanges(line, testFont, new RectangleF(0, 0, 1000, 1000), sf);
                    var bounds = regions[0].GetBounds(graphics);
                    lineWidths[i] = bounds.Width;
                    lineHeights[i] = bounds.Height;
                    totalHeight += bounds.Height * 1.1f;

                    if (bounds.Width > width * 0.90f)
                    {
                        fits = false;
                        break;
                    }
                }

                if (fits && totalHeight > maxBlockHeight)
                    fits = false;

                if (fits)
                {
                    var drawFmt = new StringFormat(StringFormat.GenericTypographic);
                    float currentY = (float)(verticalPosition * (width / 256.0));

                    for (int i = 0; i < lines.Length; i++)
                    {
                        var sf2 = new StringFormat(StringFormat.GenericTypographic);
                        sf2.SetMeasurableCharacterRanges(new[] { new CharacterRange(0, lines[i].Length) });
                        var regions2 = graphics.MeasureCharacterRanges(lines[i], testFont, new RectangleF(0, 0, 1000, 1000), sf2);
                        var b = regions2[0].GetBounds(graphics);
                        var x = (width - b.Width) / 2.0f;
                        // b.Y is offset from draw origin to visual top — subtract to align visual top to currentY
                        graphics.DrawString(lines[i], testFont, brush, x, currentY - b.Y, drawFmt);
                        currentY += b.Height * 1.1f;
                    }
                    testFont.Dispose();
                    return;
                }

                testFont.Dispose();
            }
        }

        private void DrawTemperatureText(Graphics graphics, string text, SolidBrush brush, double verticalPosition, int width)
        {
            if (string.IsNullOrEmpty(text)) return;

            var fontContainerHeight = 100 * (width / 256.0);
            var isBold = settings.TextBold == "true";
            var fontStyle = isBold ? FontStyle.Bold : FontStyle.Regular;

            for (int adjustedSize = 100; adjustedSize >= 10; adjustedSize -= 5)
            {
                using var testFont = new Font("Arial", adjustedSize, fontStyle);
                var measuredSize = graphics.MeasureString(text, testFont);

                if (fontContainerHeight >= measuredSize.Height && measuredSize.Width <= width)
                {
                    var x = (width - measuredSize.Width) / 2.0;
                    var y = verticalPosition * (width / 256.0);
                    graphics.DrawString(text, testFont, brush, (float)x, (float)y);
                    testFont.Dispose();
                    return;
                }

                testFont.Dispose();
            }
        }

        private async Task HandleDisplay()
        {
            _lastDrawnVersion = EliteData.DataVersion;
            _ticksSinceDraw = 0;

            var s = EliteData.StatusData;

            Bitmap myBitmap = null;
            string imgBase64 = null;
            string atmosphereText = null;
            string temperatureText = null;

            // BodyName is only set when HasLatLong; fall back to DestinationName when targeting from afar
            var lookupName = !string.IsNullOrEmpty(s.BodyName) ? s.BodyName : s.DestinationName;

            (double SurfaceGravity, double PlanetRadius, string Atmosphere, double SurfaceTemperature, string PlanetClass, string TerraformState, bool Landable) cached = default;
            bool hasCachedBody = !string.IsNullOrEmpty(lookupName) &&
                                 EliteData.GravityCache.TryGetValue(lookupName, out cached);

            if (hasCachedBody)
            {
                // Planet is targeted or near (with lat/long) and we have scan data — show primary (active) image
                myBitmap = _primaryImage;
                imgBase64 = _primaryFile;

                atmosphereText = AbbreviateAtmosphere(cached.Atmosphere);

                // Use live temperature if on foot, otherwise use cached surface temperature
                double temp = (s.OnFoot && s.Temperature > 0) ? s.Temperature : cached.SurfaceTemperature;
                if (temp > 0)
                    temperatureText = $"{temp:F0}K";
            }
            else if (s.HasLatLong)
            {
                // Near a planet but no scan data yet — show primary image with placeholders
                myBitmap = _primaryImage;
                imgBase64 = _primaryFile;
                atmosphereText = "?";
                temperatureText = "?K";
            }
            else
            {
                // No planet context at all — show default image only
                if (!string.IsNullOrEmpty(_defaultFile))
                    await Connection.SetImageAsync(_defaultFile);
                return;
            }

            try
            {
                using (var bitmap = myBitmap != null ? new Bitmap(myBitmap) : new Bitmap(256, 256))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        if (myBitmap == null)
                            graphics.Clear(Color.Black);

                        var width = bitmap.Width;
                        var atmPos = double.TryParse(settings.AtmosphereVerticalPosition, out double ap) ? ap : 28.0;
                        var tempPos = double.TryParse(settings.TemperatureVerticalPosition, out double tp) ? tp : 128.0;

                        // Budget the atmosphere block to the actual gap between the two configured
                        // positions (scaled to this bitmap) instead of a fixed guess, so multi-line
                        // atmosphere text (e.g. "THIN\nARGON\nSULFIDE") gets the room the user's own
                        // layout actually allows.
                        var atmBudget = (float)((tempPos > atmPos ? tempPos - atmPos : 100.0) * (width / 256.0));

                        DrawAtmosphereText(graphics, atmosphereText, _atmosphereBrush, atmPos, width, atmBudget);
                        DrawTemperatureText(graphics, temperatureText, _temperatureBrush, tempPos, width);
                    }

                    imgBase64 = BarRaider.SdTools.Tools.ImageToBase64(bitmap, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "PlanetInfo HandleDisplay " + ex);
            }

            await Connection.SetImageAsync(imgBase64);
        }

        public PlanetInfo(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
            }
            else
            {
                settings = payload.Settings.ToObject<PluginSettings>();
                InitializeSettings();
                AsyncHelper.RunSync(HandleDisplay);
            }

            Program.JournalWatcher.MessageReceived += HandleEliteEvents;
        }

        public void HandleEliteEvents(object sender, MessageReceivedEventArgs args)
        {
            AsyncHelper.RunCoalesced(this, HandleDisplay);
        }

        public override void KeyPressed(KeyPayload payload) { }
        public override void KeyReleased(KeyPayload payload) { }

        public override void Dispose()
        {
            base.Dispose();
            Program.JournalWatcher.MessageReceived -= HandleEliteEvents;
        }

        public override async void OnTick()
        {
            base.OnTick();

            // Nothing this button shows can have changed since the last draw; redraw at least every 30 ticks as a safety net.
            if (_lastDrawnVersion == EliteData.DataVersion && ++_ticksSinceDraw < 30) return;

            await HandleDisplay();
        }

        public override void ReceivedSettings(ReceivedSettingsPayload payload)
        {
            BarRaider.SdTools.Tools.AutoPopulateSettings(settings, payload.Settings);
            InitializeSettings();
            AsyncHelper.RunSync(HandleDisplay);
        }

        private void InitializeSettings()
        {
            if (string.IsNullOrEmpty(settings.AtmosphereColor))
                settings.AtmosphereColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.TemperatureColor))
                settings.TemperatureColor = "#ff8800";
            if (string.IsNullOrEmpty(settings.AtmosphereVerticalPosition))
                settings.AtmosphereVerticalPosition = "28";
            if (string.IsNullOrEmpty(settings.TemperatureVerticalPosition))
                settings.TemperatureVerticalPosition = "128";
            if (string.IsNullOrEmpty(settings.TextBold))
                settings.TextBold = "true";

            try
            {
                var converter = new ColorConverter();
                _atmosphereBrush = new SolidBrush((Color)converter.ConvertFromString(settings.AtmosphereColor));
                _temperatureBrush = new SolidBrush((Color)converter.ConvertFromString(settings.TemperatureColor));

                if (_primaryImage != null) { _primaryImage.Dispose(); _primaryImage = null; _primaryFile = null; }
                if (_defaultImage != null) { _defaultImage.Dispose(); _defaultImage = null; _defaultFile = null; }

                if (File.Exists(settings.PrimaryImageFilename))
                {
                    _primaryImage = StreamDeckCommon.LoadBitmap(settings.PrimaryImageFilename);
                    _primaryFile = Tools.FileToBase64(settings.PrimaryImageFilename, true);
                }

                if (File.Exists(settings.DefaultImageFilename))
                {
                    _defaultImage = StreamDeckCommon.LoadBitmap(settings.DefaultImageFilename);
                    _defaultFile = Tools.FileToBase64(settings.DefaultImageFilename, true);
                }
                else
                {
                    _defaultImage = _primaryImage;
                    _defaultFile = _primaryFile;
                }

                if (_primaryImage == null)
                {
                    _primaryImage = _defaultImage;
                    _primaryFile = _defaultFile;
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "PlanetInfo InitializeSettings " + ex);
            }

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }
    }
}
