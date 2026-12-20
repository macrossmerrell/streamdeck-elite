using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BarRaider.SdTools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

namespace Elite.Buttons
{
    [PluginActionId("com.mhwlng.elite.shipvitals")]
    public class ShipVitals : EliteKeypadBase
    {
        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                return new PluginSettings
                {
                    InactiveImageFilename = string.Empty,

                    AutoRotateEnabled = "false",
                    AutoRotateSeconds = "5",

                    HullEnabled = "true",
                    HullImageFilename = string.Empty,
                    HullLabelText = "HULL",
                    HullLabelTextVerticalPosition = "5",
                    HullLabelColor = "#ffffff",
                    HullTextVerticalPosition = "190",
                    HullTextBold = "true",
                    HullColor = "#ffffff",
                    HullWarningColor = "#ffaa00",
                    HullWarningThreshold = "50",
                    HullCriticalImageFilename = string.Empty,
                    HullCriticalColor = "#ff4444",
                    HullCriticalThreshold = "20",

                    CargoEnabled = "true",
                    CargoImageFilename = string.Empty,
                    CargoLabelText = "CARGO",
                    CargoLabelTextVerticalPosition = "5",
                    CargoLabelColor = "#ffffff",
                    CargoTextVerticalPosition = "190",
                    CargoTextBold = "true",
                    CargoColor = "#ffffff",
                    CargoWarningColor = "#ffaa00",
                    CargoWarningThreshold = "90",

                    FuelEnabled = "true",
                    FuelImageFilename = string.Empty,
                    FuelLabelText = "FUEL",
                    FuelLabelTextVerticalPosition = "5",
                    FuelLabelColor = "#ffffff",
                    FuelTextVerticalPosition = "190",
                    FuelTextBold = "true",
                    FuelColor = "#ffffff",
                    FuelWarningColor = "#ff4444",

                    HeatEnabled = "false",
                    HeatImageFilename = string.Empty,
                    HeatLabelText = "HEAT",
                    HeatLabelTextVerticalPosition = "5",
                    HeatLabelColor = "#ffffff",
                    HeatTextVerticalPosition = "190",
                    HeatTextBold = "true",
                    HeatNormalText = "NORMAL",
                    HeatColor = "#ffffff",
                    HeatOverheatingText = "OVERHEATING",
                    HeatWarningColor = "#ff4444",

                    ShieldsEnabled = "false",
                    ShieldsUpImageFilename = string.Empty,
                    ShieldsDownImageFilename = string.Empty,
                    ShieldsLabelText = "SHIELDS",
                    ShieldsLabelTextVerticalPosition = "5",
                    ShieldsLabelColor = "#ffffff",
                    ShieldsTextVerticalPosition = "190",
                    ShieldsTextBold = "true",
                    ShieldsUpText = "UP",
                    ShieldsUpColor = "#00ff88",
                    ShieldsDownText = "DOWN",
                    ShieldsDownColor = "#ff4444",

                    ClickSoundFilename = string.Empty
                };
            }

            [FilenameProperty]
            [JsonProperty(PropertyName = "inactiveImage")]
            public string InactiveImageFilename { get; set; }

            [JsonProperty(PropertyName = "autoRotateEnabled")]
            public string AutoRotateEnabled { get; set; }

            [JsonProperty(PropertyName = "autoRotateSeconds")]
            public string AutoRotateSeconds { get; set; }

            // ----- Hull -----
            [JsonProperty(PropertyName = "hullEnabled")]
            public string HullEnabled { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "hullImage")]
            public string HullImageFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "hullWarningImage")]
            public string HullWarningImageFilename { get; set; }

            [JsonProperty(PropertyName = "hullLabelText")]
            public string HullLabelText { get; set; }

            [JsonProperty(PropertyName = "hullLabelTextVerticalPosition")]
            public string HullLabelTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "hullLabelColor")]
            public string HullLabelColor { get; set; }

            [JsonProperty(PropertyName = "hullTextVerticalPosition")]
            public string HullTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "hullTextBold")]
            public string HullTextBold { get; set; }

            [JsonProperty(PropertyName = "hullColor")]
            public string HullColor { get; set; }

            [JsonProperty(PropertyName = "hullWarningColor")]
            public string HullWarningColor { get; set; }

            [JsonProperty(PropertyName = "hullWarningThreshold")]
            public string HullWarningThreshold { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "hullCriticalImage")]
            public string HullCriticalImageFilename { get; set; }

            [JsonProperty(PropertyName = "hullCriticalColor")]
            public string HullCriticalColor { get; set; }

            [JsonProperty(PropertyName = "hullCriticalThreshold")]
            public string HullCriticalThreshold { get; set; }

            // ----- Cargo -----
            [JsonProperty(PropertyName = "cargoEnabled")]
            public string CargoEnabled { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "cargoImage")]
            public string CargoImageFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "cargoWarningImage")]
            public string CargoWarningImageFilename { get; set; }

            [JsonProperty(PropertyName = "cargoLabelText")]
            public string CargoLabelText { get; set; }

            [JsonProperty(PropertyName = "cargoLabelTextVerticalPosition")]
            public string CargoLabelTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "cargoLabelColor")]
            public string CargoLabelColor { get; set; }

            [JsonProperty(PropertyName = "cargoTextVerticalPosition")]
            public string CargoTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "cargoTextBold")]
            public string CargoTextBold { get; set; }

            [JsonProperty(PropertyName = "cargoColor")]
            public string CargoColor { get; set; }

            [JsonProperty(PropertyName = "cargoWarningColor")]
            public string CargoWarningColor { get; set; }

            [JsonProperty(PropertyName = "cargoWarningThreshold")]
            public string CargoWarningThreshold { get; set; }

            // ----- Fuel -----
            [JsonProperty(PropertyName = "fuelEnabled")]
            public string FuelEnabled { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "fuelImage")]
            public string FuelImageFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "fuelWarningImage")]
            public string FuelWarningImageFilename { get; set; }

            [JsonProperty(PropertyName = "fuelLabelText")]
            public string FuelLabelText { get; set; }

            [JsonProperty(PropertyName = "fuelLabelTextVerticalPosition")]
            public string FuelLabelTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "fuelLabelColor")]
            public string FuelLabelColor { get; set; }

            [JsonProperty(PropertyName = "fuelTextVerticalPosition")]
            public string FuelTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "fuelTextBold")]
            public string FuelTextBold { get; set; }

            [JsonProperty(PropertyName = "fuelColor")]
            public string FuelColor { get; set; }

            [JsonProperty(PropertyName = "fuelWarningColor")]
            public string FuelWarningColor { get; set; }

            // ----- Heat -----
            [JsonProperty(PropertyName = "heatEnabled")]
            public string HeatEnabled { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "heatImage")]
            public string HeatImageFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "heatWarningImage")]
            public string HeatWarningImageFilename { get; set; }

            [JsonProperty(PropertyName = "heatLabelText")]
            public string HeatLabelText { get; set; }

            [JsonProperty(PropertyName = "heatLabelTextVerticalPosition")]
            public string HeatLabelTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "heatLabelColor")]
            public string HeatLabelColor { get; set; }

            [JsonProperty(PropertyName = "heatTextVerticalPosition")]
            public string HeatTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "heatTextBold")]
            public string HeatTextBold { get; set; }

            [JsonProperty(PropertyName = "heatNormalText")]
            public string HeatNormalText { get; set; }

            [JsonProperty(PropertyName = "heatColor")]
            public string HeatColor { get; set; }

            [JsonProperty(PropertyName = "heatOverheatingText")]
            public string HeatOverheatingText { get; set; }

            [JsonProperty(PropertyName = "heatWarningColor")]
            public string HeatWarningColor { get; set; }

            // ----- Shields -----
            [JsonProperty(PropertyName = "shieldsEnabled")]
            public string ShieldsEnabled { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "shieldsUpImage")]
            public string ShieldsUpImageFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "shieldsDownImage")]
            public string ShieldsDownImageFilename { get; set; }

            [JsonProperty(PropertyName = "shieldsLabelText")]
            public string ShieldsLabelText { get; set; }

            [JsonProperty(PropertyName = "shieldsLabelTextVerticalPosition")]
            public string ShieldsLabelTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "shieldsLabelColor")]
            public string ShieldsLabelColor { get; set; }

            [JsonProperty(PropertyName = "shieldsTextVerticalPosition")]
            public string ShieldsTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "shieldsTextBold")]
            public string ShieldsTextBold { get; set; }

            [JsonProperty(PropertyName = "shieldsUpText")]
            public string ShieldsUpText { get; set; }

            [JsonProperty(PropertyName = "shieldsUpColor")]
            public string ShieldsUpColor { get; set; }

            [JsonProperty(PropertyName = "shieldsDownText")]
            public string ShieldsDownText { get; set; }

            [JsonProperty(PropertyName = "shieldsDownColor")]
            public string ShieldsDownColor { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "clickSound")]
            public string ClickSoundFilename { get; set; }
        }

        // ===================== fields =====================

        private PluginSettings settings;

        private static readonly string[] OptionOrder = { "Hull", "Cargo", "Fuel", "Heat", "Shields" };
        private int _currentOptionIndex = 0;
        private int _autoRotateTickCount = 0;
        private bool _wasOverheating = false;

        private Bitmap _inactiveImage = null;
        private bool _inactiveImageIsGif = false;
        private string _inactiveFile;

        private Bitmap _hullImage = null;
        private bool _hullImageIsGif = false;
        private string _hullFile;
        private Bitmap _hullWarningImage = null;
        private bool _hullWarningImageIsGif = false;
        private string _hullWarningFile;
        private Bitmap _hullCriticalImage = null;
        private bool _hullCriticalImageIsGif = false;
        private string _hullCriticalFile;
        private SolidBrush _hullLabelBrush = new SolidBrush(Color.White);
        private SolidBrush _hullBrush = new SolidBrush(Color.White);
        private SolidBrush _hullWarningBrush = new SolidBrush(Color.Orange);
        private SolidBrush _hullCriticalBrush = new SolidBrush(Color.Red);

        private Bitmap _cargoImage = null;
        private bool _cargoImageIsGif = false;
        private string _cargoFile;
        private Bitmap _cargoWarningImage = null;
        private bool _cargoWarningImageIsGif = false;
        private string _cargoWarningFile;
        private SolidBrush _cargoLabelBrush = new SolidBrush(Color.White);
        private SolidBrush _cargoBrush = new SolidBrush(Color.White);
        private SolidBrush _cargoWarningBrush = new SolidBrush(Color.Orange);

        private Bitmap _fuelImage = null;
        private bool _fuelImageIsGif = false;
        private string _fuelFile;
        private Bitmap _fuelWarningImage = null;
        private bool _fuelWarningImageIsGif = false;
        private string _fuelWarningFile;
        private SolidBrush _fuelLabelBrush = new SolidBrush(Color.White);
        private SolidBrush _fuelBrush = new SolidBrush(Color.White);
        private SolidBrush _fuelWarningBrush = new SolidBrush(Color.Red);

        private Bitmap _heatImage = null;
        private bool _heatImageIsGif = false;
        private string _heatFile;
        private Bitmap _heatWarningImage = null;
        private bool _heatWarningImageIsGif = false;
        private string _heatWarningFile;
        private SolidBrush _heatLabelBrush = new SolidBrush(Color.White);
        private SolidBrush _heatBrush = new SolidBrush(Color.White);
        private SolidBrush _heatWarningBrush = new SolidBrush(Color.Red);

        private Bitmap _shieldsUpImage = null;
        private bool _shieldsUpImageIsGif = false;
        private string _shieldsUpFile;
        private Bitmap _shieldsDownImage = null;
        private bool _shieldsDownImageIsGif = false;
        private string _shieldsDownFile;
        private SolidBrush _shieldsLabelBrush = new SolidBrush(Color.White);
        private SolidBrush _shieldsUpBrush = new SolidBrush(Color.FromArgb(0, 255, 136));
        private SolidBrush _shieldsDownBrush = new SolidBrush(Color.Red);

        private CachedSound _clickSound = null;

        // ===================== cycling helpers =====================

        private bool IsOptionEnabled(string optionName)
        {
            switch (optionName)
            {
                case "Hull":    return settings.HullEnabled == "true";
                case "Cargo":   return settings.CargoEnabled == "true";
                case "Fuel":    return settings.FuelEnabled == "true";
                case "Heat":    return settings.HeatEnabled == "true";
                case "Shields": return settings.ShieldsEnabled == "true";
                default:        return false;
            }
        }

        private void AdvanceToNextEnabledOption()
        {
            for (int step = 1; step <= OptionOrder.Length; step++)
            {
                var candidate = (_currentOptionIndex + step) % OptionOrder.Length;
                if (IsOptionEnabled(OptionOrder[candidate]))
                {
                    _currentOptionIndex = candidate;
                    return;
                }
            }
        }

        private void EnsureCurrentOptionIsEnabled()
        {
            if (IsOptionEnabled(OptionOrder[_currentOptionIndex])) return;

            for (int i = 0; i < OptionOrder.Length; i++)
            {
                if (IsOptionEnabled(OptionOrder[i]))
                {
                    _currentOptionIndex = i;
                    return;
                }
            }
        }

        // ===================== value helpers =====================

        private static double ParseThreshold(string value, double fallback) =>
            double.TryParse(value, out double parsed) ? parsed : fallback;

        private (string text, SolidBrush valueBrush, SolidBrush labelBrush, Bitmap image, string imageFile, bool imageIsGif,
                 string valuePosition, string labelPosition, string bold) GetOptionData(string optionName)
        {
            switch (optionName)
            {
                case "Hull":
                {
                    var pct = EliteData.HullHealth * 100.0;
                    var isCritical = pct < ParseThreshold(settings.HullCriticalThreshold, 20);
                    var isWarning = !isCritical && pct < ParseThreshold(settings.HullWarningThreshold, 50);

                    SolidBrush brush;
                    Bitmap img;
                    string file;
                    bool gif;

                    if (isCritical)
                    {
                        brush = _hullCriticalBrush;
                        img  = _hullCriticalImage ?? _hullWarningImage ?? _hullImage;
                        file = _hullCriticalImage != null ? _hullCriticalFile : (_hullWarningImage != null ? _hullWarningFile : _hullFile);
                        gif  = _hullCriticalImage != null ? _hullCriticalImageIsGif : (_hullWarningImage != null ? _hullWarningImageIsGif : _hullImageIsGif);
                    }
                    else if (isWarning)
                    {
                        brush = _hullWarningBrush;
                        img  = _hullWarningImage ?? _hullImage;
                        file = _hullWarningImage != null ? _hullWarningFile : _hullFile;
                        gif  = _hullWarningImage != null ? _hullWarningImageIsGif : _hullImageIsGif;
                    }
                    else
                    {
                        brush = _hullBrush;
                        img  = _hullImage;
                        file = _hullFile;
                        gif  = _hullImageIsGif;
                    }

                    return (pct.ToString("0") + "%", brush, _hullLabelBrush,
                            img, file, gif,
                            settings.HullTextVerticalPosition, settings.HullLabelTextVerticalPosition, settings.HullTextBold);
                }
                case "Cargo":
                {
                    var capacity = EliteData.CargoCapacity;
                    var pct = capacity > 0 ? (EliteData.StatusData.Cargo / capacity) * 100.0 : 0;
                    var isWarning = pct >= ParseThreshold(settings.CargoWarningThreshold, 90);
                    var brush = isWarning ? _cargoWarningBrush : _cargoBrush;
                    var img   = (isWarning && _cargoWarningImage != null) ? _cargoWarningImage : _cargoImage;
                    var file  = (isWarning && _cargoWarningImage != null) ? _cargoWarningFile  : _cargoFile;
                    var gif   = (isWarning && _cargoWarningImage != null) ? _cargoWarningImageIsGif : _cargoImageIsGif;
                    return (pct.ToString("0") + "%", brush, _cargoLabelBrush,
                            img, file, gif,
                            settings.CargoTextVerticalPosition, settings.CargoLabelTextVerticalPosition, settings.CargoTextBold);
                }
                case "Fuel":
                {
                    var capacity = EliteData.StatusData.FuelCapacity;
                    var current = EliteData.StatusData.Fuel?.FuelMain ?? 0;
                    var pct = capacity > 0 ? (current / capacity) * 100.0 : 0;
                    var isWarning = EliteData.StatusData.LowFuel;
                    var brush = isWarning ? _fuelWarningBrush : _fuelBrush;
                    var img   = (isWarning && _fuelWarningImage != null) ? _fuelWarningImage : _fuelImage;
                    var file  = (isWarning && _fuelWarningImage != null) ? _fuelWarningFile  : _fuelFile;
                    var gif   = (isWarning && _fuelWarningImage != null) ? _fuelWarningImageIsGif : _fuelImageIsGif;
                    return (pct.ToString("0") + "%", brush, _fuelLabelBrush,
                            img, file, gif,
                            settings.FuelTextVerticalPosition, settings.FuelLabelTextVerticalPosition, settings.FuelTextBold);
                }
                case "Heat":
                {
                    // The game doesn't expose ship heat as a number anywhere in the journal/status
                    // data (Status.json's Temperature field is on-foot/suit only) - the Overheating
                    // flag is the only ship-heat signal that actually exists, so this is a binary
                    // state display, not a percentage.
                    var isOverheating = EliteData.StatusData.Overheating;
                    var text  = isOverheating ? settings.HeatOverheatingText : settings.HeatNormalText;
                    var brush = isOverheating ? _heatWarningBrush : _heatBrush;
                    var img   = (isOverheating && _heatWarningImage != null) ? _heatWarningImage : _heatImage;
                    var file  = (isOverheating && _heatWarningImage != null) ? _heatWarningFile  : _heatFile;
                    var gif   = (isOverheating && _heatWarningImage != null) ? _heatWarningImageIsGif : _heatImageIsGif;
                    return (text, brush, _heatLabelBrush,
                            img, file, gif,
                            settings.HeatTextVerticalPosition, settings.HeatLabelTextVerticalPosition, settings.HeatTextBold);
                }
                case "Shields":
                {
                    var isUp = EliteData.StatusData.ShieldsUp;
                    var text  = isUp ? settings.ShieldsUpText : settings.ShieldsDownText;
                    var brush = isUp ? _shieldsUpBrush : _shieldsDownBrush;
                    var img   = isUp ? (_shieldsUpImage ?? _shieldsDownImage) : (_shieldsDownImage ?? _shieldsUpImage);
                    var file  = isUp ? (_shieldsUpImage != null ? _shieldsUpFile : _shieldsDownFile) : (_shieldsDownImage != null ? _shieldsDownFile : _shieldsUpFile);
                    var gif   = isUp ? (_shieldsUpImage != null ? _shieldsUpImageIsGif : _shieldsDownImageIsGif) : (_shieldsDownImage != null ? _shieldsDownImageIsGif : _shieldsUpImageIsGif);
                    return (text, brush, _shieldsLabelBrush,
                            img, file, gif,
                            settings.ShieldsTextVerticalPosition, settings.ShieldsLabelTextVerticalPosition, settings.ShieldsTextBold);
                }
                default:
                    return (string.Empty, _hullBrush, _hullLabelBrush, null, null, false, "160", "5", "true");
            }
        }

        private string GetLabelText(string optionName)
        {
            switch (optionName)
            {
                case "Hull":    return settings.HullLabelText;
                case "Cargo":   return settings.CargoLabelText;
                case "Fuel":    return settings.FuelLabelText;
                case "Heat":    return settings.HeatLabelText;
                case "Shields": return settings.ShieldsLabelText;
                default:        return string.Empty;
            }
        }

        // ===================== drawing =====================

        private async Task ShowInactive()
        {
            if (_inactiveImage != null)
            {
                await Connection.SetImageAsync(_inactiveFile);
                return;
            }

            // No Inactive Image configured - still need to overwrite whatever was drawn last
            // rather than leaving a stale "active" frame on screen.
            try
            {
                using (var bitmap = new Bitmap(256, 256))
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Black);
                    await Connection.SetImageAsync(BarRaider.SdTools.Tools.ImageToBase64(bitmap, true));
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "ShipVitals ShowInactive " + ex);
            }
        }

        private async Task HandleDisplay()
        {
            // Not meaningful while on foot - no ship to report on
            if (EliteData.StatusData.OnFoot)
            {
                await ShowInactive();
                return;
            }

            // Nothing enabled - there's no option to land on, so show inactive rather than
            // leaving whatever was last drawn on screen.
            if (!OptionOrder.Any(IsOptionEnabled))
            {
                await ShowInactive();
                return;
            }

            // Overheating interrupts whatever's showing and pins the display to Heat, same as an
            // alert - once it clears, just restart the button as if freshly loaded rather than
            // trying to remember where rotation was before the interrupt.
            var isOverheatingNow = EliteData.StatusData.Overheating && IsOptionEnabled("Heat");
            if (isOverheatingNow)
            {
                _currentOptionIndex = Array.IndexOf(OptionOrder, "Heat");
                _autoRotateTickCount = 0;
            }
            else if (_wasOverheating)
            {
                _currentOptionIndex = 0;
                _autoRotateTickCount = 0;
            }
            _wasOverheating = isOverheatingNow;

            EnsureCurrentOptionIsEnabled();

            var optionData = GetOptionData(OptionOrder[_currentOptionIndex]);
            var labelText = GetLabelText(OptionOrder[_currentOptionIndex]);

            // Inactive Image is only for the true inactive case (on foot, handled above) - an
            // item with no image of its own just draws on a plain background, same as having
            // no image configured anywhere, rather than borrowing the "inactive" look.
            var baseImage = optionData.image;
            var baseFile = optionData.imageFile;
            var baseIsGif = optionData.imageIsGif;

            var imgBase64 = baseFile;

            if (!baseIsGif)
            {
                try
                {
                    using (var bitmap = baseImage != null ? new Bitmap(baseImage) : new Bitmap(256, 256))
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        if (baseImage == null)
                            graphics.Clear(Color.Black);

                        var width = bitmap.Width;
                        var isBold = optionData.bold == "true";
                        var valuePos = double.TryParse(optionData.valuePosition, out double vp) ? vp : 160.0;
                        var labelPos = double.TryParse(optionData.labelPosition, out double lp) ? lp : 5.0;

                        TextFit.DrawFittedText(graphics, labelText, optionData.labelBrush.Color, labelPos, isBold, width);
                        TextFit.DrawFittedText(graphics, optionData.text, optionData.valueBrush.Color, valuePos, isBold, width);

                        imgBase64 = BarRaider.SdTools.Tools.ImageToBase64(bitmap, true);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, "ShipVitals HandleDisplay " + ex);
                }
            }

            await Connection.SetImageAsync(imgBase64);
        }

        // ===================== lifecycle =====================

        public ShipVitals(SDConnection connection, InitialPayload payload) : base(connection, payload)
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
            }

            Connection.SetTitleAsync(null).Wait();
            AsyncHelper.RunSync(HandleDisplay);

            Program.StatusWatcher.StatusUpdated += HandleStatusUpdate;
        }

        private void HandleStatusUpdate(object sender, EventArgs e)
        {
            AsyncHelper.RunSync(HandleDisplay);
        }

        public override void KeyPressed(KeyPayload payload)
        {
            if (EliteData.StatusData.OnFoot) return;

            AdvanceToNextEnabledOption();
            _autoRotateTickCount = 0;

            if (_clickSound != null)
            {
                try { AudioPlaybackEngine.Instance.PlaySound(_clickSound); }
                catch (Exception ex) { Logger.Instance.LogMessage(TracingLevel.FATAL, $"PlaySound: {ex}"); }
            }

            AsyncHelper.RunSync(HandleDisplay);
        }

        public override void KeyReleased(KeyPayload payload) { }

        public override void Dispose()
        {
            Program.StatusWatcher.StatusUpdated -= HandleStatusUpdate;
            base.Dispose();
        }

        public override async void OnTick()
        {
            base.OnTick();

            var overheatInterruptActive = EliteData.StatusData.Overheating && IsOptionEnabled("Heat");

            if (settings.AutoRotateEnabled == "true" && !EliteData.StatusData.OnFoot && !overheatInterruptActive)
            {
                var rotateSeconds = int.TryParse(settings.AutoRotateSeconds, out int parsedSeconds) && parsedSeconds > 0
                    ? parsedSeconds : 5;

                _autoRotateTickCount++;
                if (_autoRotateTickCount >= rotateSeconds)
                {
                    _autoRotateTickCount = 0;
                    AdvanceToNextEnabledOption();
                }
            }

            await HandleDisplay();
        }

        public override void ReceivedSettings(ReceivedSettingsPayload payload)
        {
            BarRaider.SdTools.Tools.AutoPopulateSettings(settings, payload.Settings);
            InitializeSettings();
            AsyncHelper.RunSync(HandleDisplay);
        }

        // ===================== initialization =====================

        private void LoadImage(ref Bitmap image, ref string file, ref bool isGif, string filename)
        {
            if (image != null) { image.Dispose(); image = null; file = null; isGif = false; }

            if (File.Exists(filename))
            {
                image = StreamDeckCommon.LoadBitmap(filename);
                file = Tools.FileToBase64(filename, true);
                isGif = StreamDeckCommon.CheckForGif(filename);
            }
        }

        private SolidBrush ParseBrush(string hex, Color fallback)
        {
            try { return new SolidBrush((Color)new ColorConverter().ConvertFromString(hex)); }
            catch { return new SolidBrush(fallback); }
        }

        private void InitializeSettings()
        {
            // ── Enabled defaults ──
            if (string.IsNullOrEmpty(settings.HullEnabled))    settings.HullEnabled    = "true";
            if (string.IsNullOrEmpty(settings.CargoEnabled))   settings.CargoEnabled   = "true";
            if (string.IsNullOrEmpty(settings.FuelEnabled))    settings.FuelEnabled    = "true";
            if (string.IsNullOrEmpty(settings.HeatEnabled))    settings.HeatEnabled    = "false";
            if (string.IsNullOrEmpty(settings.ShieldsEnabled)) settings.ShieldsEnabled = "false";

            // ── Auto-rotate defaults ──
            if (string.IsNullOrEmpty(settings.AutoRotateEnabled)) settings.AutoRotateEnabled = "false";
            if (string.IsNullOrEmpty(settings.AutoRotateSeconds)) settings.AutoRotateSeconds = "5";

            // ── Label text defaults ──
            if (string.IsNullOrEmpty(settings.HullLabelText))    settings.HullLabelText    = "HULL";
            if (string.IsNullOrEmpty(settings.CargoLabelText))   settings.CargoLabelText   = "CARGO";
            if (string.IsNullOrEmpty(settings.FuelLabelText))    settings.FuelLabelText    = "FUEL";
            if (string.IsNullOrEmpty(settings.HeatLabelText))    settings.HeatLabelText    = "HEAT";
            if (string.IsNullOrEmpty(settings.HeatNormalText))      settings.HeatNormalText      = "NORMAL";
            if (string.IsNullOrEmpty(settings.HeatOverheatingText)) settings.HeatOverheatingText = "OVERHEATING";
            if (string.IsNullOrEmpty(settings.ShieldsLabelText)) settings.ShieldsLabelText = "SHIELDS";
            if (string.IsNullOrEmpty(settings.ShieldsUpText))    settings.ShieldsUpText    = "UP";
            if (string.IsNullOrEmpty(settings.ShieldsDownText))  settings.ShieldsDownText  = "DOWN";

            // ── Warning/critical threshold defaults ──
            if (string.IsNullOrEmpty(settings.HullWarningThreshold))  settings.HullWarningThreshold  = "50";
            if (string.IsNullOrEmpty(settings.HullCriticalThreshold)) settings.HullCriticalThreshold = "20";
            if (string.IsNullOrEmpty(settings.CargoWarningThreshold)) settings.CargoWarningThreshold = "90";

            // ── Label position defaults ──
            if (string.IsNullOrEmpty(settings.HullLabelTextVerticalPosition))    settings.HullLabelTextVerticalPosition    = "5";
            if (string.IsNullOrEmpty(settings.CargoLabelTextVerticalPosition))   settings.CargoLabelTextVerticalPosition   = "5";
            if (string.IsNullOrEmpty(settings.FuelLabelTextVerticalPosition))    settings.FuelLabelTextVerticalPosition    = "5";
            if (string.IsNullOrEmpty(settings.HeatLabelTextVerticalPosition))    settings.HeatLabelTextVerticalPosition    = "5";
            if (string.IsNullOrEmpty(settings.ShieldsLabelTextVerticalPosition)) settings.ShieldsLabelTextVerticalPosition = "5";

            // ── Value position defaults ──
            if (string.IsNullOrEmpty(settings.HullTextVerticalPosition))    settings.HullTextVerticalPosition    = "190";
            if (string.IsNullOrEmpty(settings.CargoTextVerticalPosition))   settings.CargoTextVerticalPosition   = "190";
            if (string.IsNullOrEmpty(settings.FuelTextVerticalPosition))    settings.FuelTextVerticalPosition    = "190";
            if (string.IsNullOrEmpty(settings.HeatTextVerticalPosition))    settings.HeatTextVerticalPosition    = "190";
            if (string.IsNullOrEmpty(settings.ShieldsTextVerticalPosition)) settings.ShieldsTextVerticalPosition = "190";

            // ── Bold defaults ──
            if (string.IsNullOrEmpty(settings.HullTextBold))    settings.HullTextBold    = "true";
            if (string.IsNullOrEmpty(settings.CargoTextBold))   settings.CargoTextBold   = "true";
            if (string.IsNullOrEmpty(settings.FuelTextBold))    settings.FuelTextBold    = "true";
            if (string.IsNullOrEmpty(settings.HeatTextBold))    settings.HeatTextBold    = "true";
            if (string.IsNullOrEmpty(settings.ShieldsTextBold)) settings.ShieldsTextBold = "true";

            // ── Color defaults ──
            if (string.IsNullOrEmpty(settings.HullLabelColor))    settings.HullLabelColor    = "#ffffff";
            if (string.IsNullOrEmpty(settings.HullColor))         settings.HullColor         = "#ffffff";
            if (string.IsNullOrEmpty(settings.HullWarningColor))  settings.HullWarningColor  = "#ffaa00";
            if (string.IsNullOrEmpty(settings.HullCriticalColor)) settings.HullCriticalColor = "#ff4444";

            if (string.IsNullOrEmpty(settings.CargoLabelColor))   settings.CargoLabelColor   = "#ffffff";
            if (string.IsNullOrEmpty(settings.CargoColor))        settings.CargoColor        = "#ffffff";
            if (string.IsNullOrEmpty(settings.CargoWarningColor)) settings.CargoWarningColor = "#ffaa00";

            if (string.IsNullOrEmpty(settings.FuelLabelColor))    settings.FuelLabelColor    = "#ffffff";
            if (string.IsNullOrEmpty(settings.FuelColor))         settings.FuelColor         = "#ffffff";
            if (string.IsNullOrEmpty(settings.FuelWarningColor))  settings.FuelWarningColor  = "#ff4444";

            if (string.IsNullOrEmpty(settings.HeatLabelColor))    settings.HeatLabelColor    = "#ffffff";
            if (string.IsNullOrEmpty(settings.HeatColor))         settings.HeatColor         = "#ffffff";
            if (string.IsNullOrEmpty(settings.HeatWarningColor))  settings.HeatWarningColor  = "#ff4444";

            if (string.IsNullOrEmpty(settings.ShieldsLabelColor)) settings.ShieldsLabelColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ShieldsUpColor))    settings.ShieldsUpColor    = "#00ff88";
            if (string.IsNullOrEmpty(settings.ShieldsDownColor))  settings.ShieldsDownColor  = "#ff4444";

            try
            {
                _hullLabelBrush    = ParseBrush(settings.HullLabelColor,    Color.White);
                _hullBrush         = ParseBrush(settings.HullColor,         Color.White);
                _hullWarningBrush  = ParseBrush(settings.HullWarningColor,  Color.Orange);
                _hullCriticalBrush = ParseBrush(settings.HullCriticalColor, Color.Red);

                _cargoLabelBrush   = ParseBrush(settings.CargoLabelColor,   Color.White);
                _cargoBrush        = ParseBrush(settings.CargoColor,       Color.White);
                _cargoWarningBrush = ParseBrush(settings.CargoWarningColor, Color.Orange);

                _fuelLabelBrush    = ParseBrush(settings.FuelLabelColor,    Color.White);
                _fuelBrush         = ParseBrush(settings.FuelColor,         Color.White);
                _fuelWarningBrush  = ParseBrush(settings.FuelWarningColor,  Color.Red);

                _heatLabelBrush    = ParseBrush(settings.HeatLabelColor,    Color.White);
                _heatBrush         = ParseBrush(settings.HeatColor,         Color.White);
                _heatWarningBrush  = ParseBrush(settings.HeatWarningColor,  Color.Red);

                _shieldsLabelBrush = ParseBrush(settings.ShieldsLabelColor, Color.White);
                _shieldsUpBrush    = ParseBrush(settings.ShieldsUpColor,    Color.FromArgb(0, 255, 136));
                _shieldsDownBrush  = ParseBrush(settings.ShieldsDownColor,  Color.Red);

                LoadImage(ref _inactiveImage, ref _inactiveFile, ref _inactiveImageIsGif, settings.InactiveImageFilename);
                LoadImage(ref _hullImage,         ref _hullFile,         ref _hullImageIsGif,         settings.HullImageFilename);
                LoadImage(ref _hullWarningImage,  ref _hullWarningFile,  ref _hullWarningImageIsGif,  settings.HullWarningImageFilename);
                LoadImage(ref _hullCriticalImage, ref _hullCriticalFile, ref _hullCriticalImageIsGif, settings.HullCriticalImageFilename);
                LoadImage(ref _cargoImage,        ref _cargoFile,        ref _cargoImageIsGif,        settings.CargoImageFilename);
                LoadImage(ref _cargoWarningImage, ref _cargoWarningFile, ref _cargoWarningImageIsGif, settings.CargoWarningImageFilename);
                LoadImage(ref _fuelImage,         ref _fuelFile,         ref _fuelImageIsGif,         settings.FuelImageFilename);
                LoadImage(ref _fuelWarningImage,  ref _fuelWarningFile,  ref _fuelWarningImageIsGif,  settings.FuelWarningImageFilename);
                LoadImage(ref _heatImage,         ref _heatFile,         ref _heatImageIsGif,         settings.HeatImageFilename);
                LoadImage(ref _heatWarningImage,  ref _heatWarningFile,  ref _heatWarningImageIsGif,  settings.HeatWarningImageFilename);
                LoadImage(ref _shieldsUpImage,    ref _shieldsUpFile,    ref _shieldsUpImageIsGif,    settings.ShieldsUpImageFilename);
                LoadImage(ref _shieldsDownImage,  ref _shieldsDownFile,  ref _shieldsDownImageIsGif,  settings.ShieldsDownImageFilename);

                _clickSound = null;
                if (File.Exists(settings.ClickSoundFilename))
                {
                    try { _clickSound = new CachedSound(settings.ClickSoundFilename); }
                    catch (Exception ex)
                    {
                        Logger.Instance.LogMessage(TracingLevel.FATAL, $"CachedSound: {settings.ClickSoundFilename} {ex}");
                        _clickSound = null;
                        settings.ClickSoundFilename = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "ShipVitals InitializeSettings " + ex);
            }

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }
    }
}
