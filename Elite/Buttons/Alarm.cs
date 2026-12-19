using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using BarRaider.SdTools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

//using EliteAPI.Logging;

namespace Elite.Buttons
{

    [PluginActionId("com.mhwlng.elite.alarm")]
    public class Alarm : EliteKeypadBase
    {
        private enum State
        {
            Primary = 0,
            Secondary = 1
        }

        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                var instance = new PluginSettings
                {
                    Function = string.Empty,
                    PrimaryImageFilename = string.Empty,
                    PrimaryTopText = string.Empty,
                    PrimaryTopTextColor = "#ffffff",
                    PrimaryTopTextVerticalPosition = "5",
                    PrimaryBottomText = string.Empty,
                    PrimaryBottomTextColor = "#ffffff",
                    PrimaryBottomTextVerticalPosition = "190",
                    PrimaryBold = "true",

                    SecondaryImageFilename = string.Empty,
                    SecondaryTopText = string.Empty,
                    SecondaryTopTextColor = "#ffffff",
                    SecondaryTopTextVerticalPosition = "5",
                    SecondaryBottomText = string.Empty,
                    SecondaryBottomTextColor = "#ffffff",
                    SecondaryBottomTextVerticalPosition = "190",
                    SecondaryBold = "true",

                    ClickSoundFilename = string.Empty
                };

                return instance;
            }

            [JsonProperty(PropertyName = "function")]
            public string Function { get; set; }

            // Primary - the alarm condition is not active (e.g. not under attack, shields up)
            [FilenameProperty][JsonProperty(PropertyName = "primaryImage")] public string PrimaryImageFilename { get; set; }
            [JsonProperty(PropertyName = "primaryTopText")] public string PrimaryTopText { get; set; }
            [JsonProperty(PropertyName = "primaryTopTextColor")] public string PrimaryTopTextColor { get; set; }
            [JsonProperty(PropertyName = "primaryTopTextVerticalPosition")] public string PrimaryTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "primaryBottomText")] public string PrimaryBottomText { get; set; }
            [JsonProperty(PropertyName = "primaryBottomTextColor")] public string PrimaryBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "primaryBottomTextVerticalPosition")] public string PrimaryBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "primaryBold")] public string PrimaryBold { get; set; }

            // Secondary - the alarm condition is active (e.g. under attack, overheating)
            [FilenameProperty][JsonProperty(PropertyName = "secondaryImage")] public string SecondaryImageFilename { get; set; }
            [JsonProperty(PropertyName = "secondaryTopText")] public string SecondaryTopText { get; set; }
            [JsonProperty(PropertyName = "secondaryTopTextColor")] public string SecondaryTopTextColor { get; set; }
            [JsonProperty(PropertyName = "secondaryTopTextVerticalPosition")] public string SecondaryTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomText")] public string SecondaryBottomText { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomTextColor")] public string SecondaryBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomTextVerticalPosition")] public string SecondaryBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "secondaryBold")] public string SecondaryBold { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "clickSound")]
            public string ClickSoundFilename { get; set; }

        }


        PluginSettings settings;
        private CachedSound _clickSound = null;

        private class StateAssets
        {
            public Bitmap Image;
            public bool IsGif;
            public string File;
        }

        private readonly System.Collections.Generic.Dictionary<State, StateAssets> _assets = new System.Collections.Generic.Dictionary<State, StateAssets>();

        private (string image, bool isGif, string topText, Color topColor, double topPos, string bottomText, Color bottomColor, double bottomPos, bool bold) GetStateDisplay(State state)
        {
            var converter = new ColorConverter();
            Color ParseColor(string hex) => string.IsNullOrEmpty(hex) ? Color.White : (Color)converter.ConvertFromString(hex);
            double ParsePos(string v, double fallback) => double.TryParse(v, out double p) ? p : fallback;

            var asset = _assets.TryGetValue(state, out var a) ? a : null;

            switch (state)
            {
                case State.Primary:
                    return (asset?.File, asset?.IsGif ?? false, settings.PrimaryTopText, ParseColor(settings.PrimaryTopTextColor), ParsePos(settings.PrimaryTopTextVerticalPosition, 5), settings.PrimaryBottomText, ParseColor(settings.PrimaryBottomTextColor), ParsePos(settings.PrimaryBottomTextVerticalPosition, 190), settings.PrimaryBold == "true");
                case State.Secondary:
                    return (asset?.File, asset?.IsGif ?? false, settings.SecondaryTopText, ParseColor(settings.SecondaryTopTextColor), ParsePos(settings.SecondaryTopTextVerticalPosition, 5), settings.SecondaryBottomText, ParseColor(settings.SecondaryBottomTextColor), ParsePos(settings.SecondaryBottomTextVerticalPosition, 190), settings.SecondaryBold == "true");
                default:
                    return (null, false, null, Color.White, 5, null, Color.White, 190, true);
            }
        }

        private async Task HandleDisplay()
        {
            var isPrimary = false;

            if (EliteData.UnderAttack && (DateTime.Now - EliteData.LastUnderAttackEvent).Seconds > 20)
            {
                EliteData.UnderAttack = false;
            }

            switch (settings.Function)
            {
                case "SelectHighestThreat":
                    isPrimary = !EliteData.UnderAttack;
                    break;
                case "DeployChaff":
                    isPrimary = !EliteData.UnderAttack;
                    break;

                case "DeployHeatsink":
                    isPrimary = !EliteData.StatusData.Overheating;
                    break;

                case "DeployShieldCell":
                    isPrimary = EliteData.StatusData.ShieldsUp;
                    break;
            }

            var state = isPrimary ? State.Primary : State.Secondary;
            var (image, isGif, topText, topColor, topPos, bottomText, bottomColor, bottomPos, bold) = GetStateDisplay(state);

            if (image == null && string.IsNullOrEmpty(topText) && string.IsNullOrEmpty(bottomText)) return;

            if (string.IsNullOrEmpty(topText) && string.IsNullOrEmpty(bottomText))
            {
                await Connection.SetImageAsync(image);
                return;
            }

            // An animated GIF can't be drawn onto with GDI+, so just show it as-is (text is skipped).
            if (isGif)
            {
                await Connection.SetImageAsync(image);
                return;
            }

            var imgBase64 = image;

            try
            {
                using (var bitmap = _assets.TryGetValue(state, out var a) && a.Image != null ? new Bitmap(a.Image) : new Bitmap(256, 256))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        if (!_assets.TryGetValue(state, out var a2) || a2.Image == null)
                            graphics.Clear(Color.Black);

                        TextFit.DrawFittedText(graphics, topText, topColor, topPos, bold, bitmap.Width);
                        TextFit.DrawFittedText(graphics, bottomText, bottomColor, bottomPos, bold, bitmap.Width);
                    }

                    imgBase64 = BarRaider.SdTools.Tools.ImageToBase64(bitmap, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "Alarm HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        public Alarm(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Alarm Constructor #1");

                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();

            }
            else
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Alarm Constructor #2");

                settings = payload.Settings.ToObject<PluginSettings>();
                InitializeSettings();

                AsyncHelper.RunSync(HandleDisplay);

            }

        }

        public override void KeyPressed(KeyPayload payload)
        {
            if (StreamDeckCommon.InputRunning || Program.Binding == null)
            {
                StreamDeckCommon.ForceStop = true;
                return;
            }

            StreamDeckCommon.ForceStop = false;

            switch (settings.Function)
            {
                case "SelectHighestThreat":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].SelectHighestThreat);
                    EliteData.UnderAttack = false;
                    break;
                case "DeployChaff":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].FireChaffLauncher);
                    EliteData.UnderAttack = false;
                    break;

                case "DeployHeatsink":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].DeployHeatSink);
                    break;
                case "DeployShieldCell":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].UseShieldCell);
                    break;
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

            AsyncHelper.RunSync(HandleDisplay);

        }

        public override void Dispose()
        {
            base.Dispose();

            //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Destructor called #1");

            foreach (var a in _assets.Values)
                a.Image?.Dispose();
        }

        public override async void OnTick()
        {
            base.OnTick();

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

        private void LoadImage(State state, string filename)
        {
            if (_assets.TryGetValue(state, out var existing))
            {
                existing.Image?.Dispose();
                _assets.Remove(state);
            }

            if (File.Exists(filename))
            {
                _assets[state] = new StateAssets
                {
                    Image = StreamDeckCommon.LoadBitmap(filename),
                    File = Tools.FileToBase64(filename, true),
                    IsGif = StreamDeckCommon.CheckForGif(filename)
                };
            }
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

            LoadImage(State.Primary, settings.PrimaryImageFilename);
            LoadImage(State.Secondary, settings.SecondaryImageFilename);

            if (string.IsNullOrEmpty(settings.PrimaryTopTextColor)) settings.PrimaryTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.PrimaryTopTextVerticalPosition)) settings.PrimaryTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.PrimaryBottomTextColor)) settings.PrimaryBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.PrimaryBottomTextVerticalPosition)) settings.PrimaryBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.PrimaryBold)) settings.PrimaryBold = "true";

            if (string.IsNullOrEmpty(settings.SecondaryTopTextColor)) settings.SecondaryTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.SecondaryTopTextVerticalPosition)) settings.SecondaryTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.SecondaryBottomTextColor)) settings.SecondaryBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.SecondaryBottomTextVerticalPosition)) settings.SecondaryBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.SecondaryBold)) settings.SecondaryBold = "true";

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }

    }
}
