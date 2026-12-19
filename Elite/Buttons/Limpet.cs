using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BarRaider.SdTools;
using EliteJournalReader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

//using EliteAPI.Logging;

namespace Elite.Buttons
{

    [PluginActionId("com.mhwlng.elite.limpet")]
    public class Limpet : EliteKeypadBase
    {
        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                var instance = new PluginSettings
                {
                    Firegroup = string.Empty,
                    Fire = string.Empty,
                    PrimaryImageFilename = string.Empty,
                    SecondaryImageFilename = string.Empty,
                    PrimaryColor = "#ffffff",
                    SecondaryColor = "#ffffff",

                    PrimaryTopText = string.Empty,
                    PrimaryTopTextColor = "#ffffff",
                    PrimaryTopTextVerticalPosition = "5",
                    PrimaryBottomTextVerticalPosition = "190",
                    PrimaryBold = "true",

                    SecondaryTopText = string.Empty,
                    SecondaryTopTextColor = "#ffffff",
                    SecondaryTopTextVerticalPosition = "5",
                    SecondaryBottomTextVerticalPosition = "190",
                    SecondaryBold = "true",

                    ClickSoundFilename = string.Empty,
                    ErrorSoundFilename = string.Empty
                };

                return instance;
            }

            [JsonProperty(PropertyName = "firegroup")]
            public string Firegroup { get; set; }

            [JsonProperty(PropertyName = "fire")]
            public string Fire { get; set; }

            // Enabled - the commander has limpets and nothing is blocking firing them
            [FilenameProperty]
            [JsonProperty(PropertyName = "primaryImage")]
            public string PrimaryImageFilename { get; set; }

            // Quantity color - set to #ff00ff to hide the limpet count entirely
            [JsonProperty(PropertyName = "primaryColor")]
            public string PrimaryColor { get; set; }

            [JsonProperty(PropertyName = "primaryTopText")] public string PrimaryTopText { get; set; }
            [JsonProperty(PropertyName = "primaryTopTextColor")] public string PrimaryTopTextColor { get; set; }
            [JsonProperty(PropertyName = "primaryTopTextVerticalPosition")] public string PrimaryTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "primaryBottomTextVerticalPosition")] public string PrimaryBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "primaryBold")] public string PrimaryBold { get; set; }

            // Disabled - out of limpets, or on foot/in an SRV/docked/landed/gear down/mid-jump
            [FilenameProperty]
            [JsonProperty(PropertyName = "secondaryImage")]
            public string SecondaryImageFilename { get; set; }

            [JsonProperty(PropertyName = "secondaryColor")]
            public string SecondaryColor { get; set; }

            [JsonProperty(PropertyName = "secondaryTopText")] public string SecondaryTopText { get; set; }
            [JsonProperty(PropertyName = "secondaryTopTextColor")] public string SecondaryTopTextColor { get; set; }
            [JsonProperty(PropertyName = "secondaryTopTextVerticalPosition")] public string SecondaryTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomTextVerticalPosition")] public string SecondaryBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "secondaryBold")] public string SecondaryBold { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "clickSound")]
            public string ClickSoundFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "errorSound")]
            public string ErrorSoundFilename { get; set; }

        }

        private PluginSettings settings;
        private long _lastDrawnVersion = -1;
        private int _ticksSinceDraw;
        private Bitmap _primaryImage = null;
        private Bitmap _secondaryImage = null;

        private bool _primaryImageIsGif = false;
        private bool _secondaryImageIsGif = false;

        private string _primaryFile;
        private string _secondaryFile;
        private CachedSound _clickSound = null;
        private CachedSound _errorSound = null;

        private SolidBrush _primaryBrush = new SolidBrush(Color.White);
        private SolidBrush _secondaryBrush = new SolidBrush(Color.White);

        private async Task HandleDisplay()
        {
            _lastDrawnVersion = EliteData.DataVersion;
            _ticksSinceDraw = 0;

            var isDisabled = (EliteData.StatusData.OnFoot ||
                              EliteData.StatusData.InSRV ||
                              EliteData.StatusData.Docked ||
                              EliteData.StatusData.Landed ||
                              EliteData.StatusData.LandingGearDown ||
                              EliteData.StatusData.FsdJump //||

                              //EliteData.StatusData.Supercruise ||
                              //EliteData.StatusData.CargoScoopDeployed ||
                              //EliteData.StatusData.SilentRunning ||
                              //EliteData.StatusData.ScoopingFuel ||
                              //EliteData.StatusData.IsInDanger ||
                              //EliteData.StatusData.BeingInterdicted ||
                              //EliteData.StatusData.HudInAnalysisMode ||
                              //EliteData.StatusData.FsdMassLocked ||
                              //EliteData.StatusData.FsdCharging ||
                              //EliteData.StatusData.FsdCooldown ||

                              //EliteData.StatusData.HardpointsDeployed
                              );

            // "Enabled" here means the commander has limpets to fire and nothing is blocking
            // firing them right now - it has nothing to do with which fire group is selected;
            // the Firegroup/Fire settings above only decide what KeyPressed presses.
            var isPrimary = EliteData.LimpetCount > 0 && !isDisabled;

            var myBitmap = isPrimary ? _primaryImage : _secondaryImage;
            var imgBase64 = isPrimary ? _primaryFile : _secondaryFile;
            var bitmapImageIsGif = isPrimary ? _primaryImageIsGif : _secondaryImageIsGif;
            var quantityColor = isPrimary ? _primaryBrush.Color : _secondaryBrush.Color;
            var quantityHtmlColor = isPrimary ? settings.PrimaryColor : settings.SecondaryColor;
            var topText = isPrimary ? settings.PrimaryTopText : settings.SecondaryTopText;

            var converter = new ColorConverter();
            Color ParseColor(string hex) => string.IsNullOrEmpty(hex) ? Color.White : (Color)converter.ConvertFromString(hex);
            double ParsePos(string v, double fallback) => double.TryParse(v, out double p) ? p : fallback;

            var topColor = ParseColor(isPrimary ? settings.PrimaryTopTextColor : settings.SecondaryTopTextColor);
            var topPos = ParsePos(isPrimary ? settings.PrimaryTopTextVerticalPosition : settings.SecondaryTopTextVerticalPosition, 5);
            var bottomPos = ParsePos(isPrimary ? settings.PrimaryBottomTextVerticalPosition : settings.SecondaryBottomTextVerticalPosition, 190);
            var bold = (isPrimary ? settings.PrimaryBold : settings.SecondaryBold) == "true";

            // #ff00ff is a long-standing magic value that hides the limpet count entirely.
            var quantityText = EliteData.LimpetCount > 0 && quantityHtmlColor != "#ff00ff" ? EliteData.LimpetCount.ToString() : null;

            if (bitmapImageIsGif)
            {
                if (!string.IsNullOrEmpty(imgBase64))
                    await Connection.SetImageAsync(imgBase64);
                return;
            }

            if (string.IsNullOrEmpty(topText) && quantityText == null)
            {
                if (!string.IsNullOrEmpty(imgBase64))
                    await Connection.SetImageAsync(imgBase64);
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

                        TextFit.DrawFittedText(graphics, topText, topColor, topPos, bold, bitmap.Width);
                        TextFit.DrawFittedText(graphics, quantityText, quantityColor, bottomPos, bold, bitmap.Width);
                    }

                    imgBase64 = BarRaider.SdTools.Tools.ImageToBase64(bitmap, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "Limpet HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        public Limpet(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Limpet Constructor #1");

                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();

            }
            else
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Limpet Constructor #2");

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

        public override void KeyPressed(KeyPayload payload)
        {
            if (StreamDeckCommon.InputRunning || Program.Binding == null)
            {
                StreamDeckCommon.ForceStop = true;
                return;
            }

            StreamDeckCommon.ForceStop = false;

            var isDisabled = (EliteData.StatusData.OnFoot ||
                              EliteData.StatusData.InSRV ||
                              EliteData.StatusData.Docked ||
                              EliteData.StatusData.Landed ||
                              EliteData.StatusData.LandingGearDown ||
                              EliteData.StatusData.FsdJump //||

                    //EliteData.StatusData.Supercruise ||
                    //EliteData.StatusData.CargoScoopDeployed ||
                    //EliteData.StatusData.SilentRunning ||
                    //EliteData.StatusData.ScoopingFuel ||
                    //EliteData.StatusData.IsInDanger ||
                    //EliteData.StatusData.BeingInterdicted ||
                    //EliteData.StatusData.HudInAnalysisMode ||
                    //EliteData.StatusData.FsdMassLocked ||
                    //EliteData.StatusData.FsdCharging ||
                    //EliteData.StatusData.FsdCooldown ||

                    //EliteData.StatusData.HardpointsDeployed
                );



            if (!isDisabled &&  !string.IsNullOrEmpty(settings.Firegroup) && !string.IsNullOrEmpty(settings.Fire))
            {
                var cycle = Convert.ToInt32(settings.Firegroup) - EliteData.StatusData.Firegroup;

                if (cycle < 0)
                {
                    for (var f = 0; f < -cycle; f++)
                    {
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].CycleFireGroupPrevious);
                        Thread.Sleep(70);
                    }
                }
                else if (cycle > 0)
                {
                    for (var f = 0 ; f < cycle; f++)
                    {
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].CycleFireGroupNext);
                        Thread.Sleep(70);
                    }
                }

                Thread.Sleep(100);

                StreamDeckCommon.SendKeypress(settings.Fire == "PRIMARY"
                    ? Program.Binding[BindingType.Ship].PrimaryFire
                    : Program.Binding[BindingType.Ship].SecondaryFire);

                Thread.Sleep(100);

                if (cycle < 0)
                {
                    for (var f = 0; f < -cycle; f++)
                    {
                        Thread.Sleep(70);
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].CycleFireGroupNext);
                    }

                }
                else if (cycle > 0)
                {
                    for (var f = 0; f < cycle; f++)
                    {
                        Thread.Sleep(70);
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].CycleFireGroupPrevious);
                    }
                }

                if (_clickSound != null)
                {
                    try
                    {
                        AudioPlaybackEngine.Instance.PlaySound(_clickSound);
                    }
                    catch (Exception ex)
                    {
                        Logger.Instance.LogMessage(TracingLevel.FATAL, $"PlaySound: {ex}");
                    }
                }

            }
            else
            {
                if (_errorSound != null)
                {
                    try
                    {
                        AudioPlaybackEngine.Instance.PlaySound(_errorSound);
                    }
                    catch (Exception ex)
                    {
                        Logger.Instance.LogMessage(TracingLevel.FATAL, $"PlaySound: {ex}");
                    }
                }

            }

            AsyncHelper.RunSync(HandleDisplay);
        }


        public override void KeyReleased(KeyPayload payload)
        {
            AsyncHelper.RunSync(HandleDisplay);
        }

        public override void Dispose()
        {
            base.Dispose();

            //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Destructor called #1");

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
            //Logger.Instance.LogMessage(TracingLevel.DEBUG, "ReceivedSettings");

            // New in StreamDeck-Tools v2.0:
            BarRaider.SdTools.Tools.AutoPopulateSettings(settings, payload.Settings);
            InitializeSettings();

            AsyncHelper.RunSync(HandleDisplay);
        }

        private void InitializeSettings()
        {
            _clickSound = null;
            if (File.Exists(settings.ClickSoundFilename))
            {
                try
                {
                    _clickSound = new CachedSound(settings.ClickSoundFilename);
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"CachedSound: {settings.ClickSoundFilename} {ex}");

                    _clickSound = null;
                    settings.ClickSoundFilename = null;
                }
            }

            _errorSound = null;
            if (File.Exists(settings.ErrorSoundFilename))
            {
                try
                {
                    _errorSound = new CachedSound(settings.ErrorSoundFilename);
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"CachedSound: {settings.ErrorSoundFilename} {ex}");

                    _errorSound = null;
                    settings.ErrorSoundFilename = null;
                }
            }

            if (string.IsNullOrEmpty(settings.PrimaryColor))
            {
                settings.PrimaryColor = "#ffffff";
            }

            if (string.IsNullOrEmpty(settings.SecondaryColor))
            {
                settings.SecondaryColor = "#ffffff";
            }

            if (string.IsNullOrEmpty(settings.PrimaryTopTextColor)) settings.PrimaryTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.PrimaryTopTextVerticalPosition)) settings.PrimaryTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.PrimaryBottomTextVerticalPosition)) settings.PrimaryBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.PrimaryBold)) settings.PrimaryBold = "true";

            if (string.IsNullOrEmpty(settings.SecondaryTopTextColor)) settings.SecondaryTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.SecondaryTopTextVerticalPosition)) settings.SecondaryTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.SecondaryBottomTextVerticalPosition)) settings.SecondaryBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.SecondaryBold)) settings.SecondaryBold = "true";

            try
            {
                var converter = new ColorConverter();

                _primaryBrush = new SolidBrush((Color) converter.ConvertFromString(settings.PrimaryColor));
                _secondaryBrush = new SolidBrush((Color) converter.ConvertFromString(settings.SecondaryColor));

                if (_primaryImage != null)
                {
                    _primaryImage.Dispose();
                    _primaryImage = null;
                    _primaryFile = null;
                    _primaryImageIsGif = false;
                }

                if (_secondaryImage != null)
                {
                    _secondaryImage.Dispose();
                    _secondaryImage = null;
                    _secondaryFile = null;
                    _secondaryImageIsGif = false;
                }

                if (File.Exists(settings.PrimaryImageFilename))
                {
                    _primaryImage = StreamDeckCommon.LoadBitmap(settings.PrimaryImageFilename);

                    _primaryFile = Tools.FileToBase64(settings.PrimaryImageFilename, true);

                    _primaryImageIsGif = StreamDeckCommon.CheckForGif(settings.PrimaryImageFilename);
                }

                if (File.Exists(settings.SecondaryImageFilename))
                {
                    _secondaryImage = StreamDeckCommon.LoadBitmap(settings.SecondaryImageFilename);

                    _secondaryFile = Tools.FileToBase64(settings.SecondaryImageFilename, true);

                    _secondaryImageIsGif = StreamDeckCommon.CheckForGif(settings.SecondaryImageFilename);
                }
                else
                {
                    _secondaryImage = _primaryImage;

                    _secondaryFile = _primaryFile;

                    _secondaryImageIsGif = StreamDeckCommon.CheckForGif(settings.PrimaryImageFilename);
                }

                if (_primaryImage == null)
                {
                    _primaryImage = _secondaryImage;

                    _primaryFile = _secondaryFile;

                    _primaryImageIsGif = StreamDeckCommon.CheckForGif(settings.SecondaryImageFilename);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "Limpet InitializeSettings " + ex);

            }

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }

    }
}
