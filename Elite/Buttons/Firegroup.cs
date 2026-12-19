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
    // A single button that cycles forward through whichever fire groups the commander has
    // enabled (skipping the rest), and displays per-group image/text for whichever group is
    // currently active - rather than the older model of one button per fixed target group.
    // The game's journal/Status.json never exposes how many fire groups are actually configured
    // on the ship, so "enabled" here is purely a plugin-side filter: it decides what this button
    // cycles through, not what the game allows.
    [PluginActionId("com.mhwlng.elite.firegroup")]
    public class FireGroup : EliteKeypadBase
    {
        // Priority order - A..H map directly to StatusData.Firegroup (0-7); Disabled covers
        // everywhere a fire group can't be cycled at all right now.
        private enum State
        {
            A = 0, B = 1, C = 2, D = 3, E = 4, F = 5, G = 6, H = 7,
            Disabled = 8
        }

        private static readonly State[] AllGroups = { State.A, State.B, State.C, State.D, State.E, State.F, State.G, State.H };

        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                var instance = new PluginSettings
                {
                    EnableA = true,
                    EnableB = true,
                    EnableC = true,
                    EnableD = true,
                    EnableE = true,
                    EnableF = true,
                    EnableG = true,
                    EnableH = true,

                    AImageFilename = string.Empty, ATopText = string.Empty, ATopTextColor = "#ffffff", ATopTextVerticalPosition = "5", ABottomText = string.Empty, ABottomTextColor = "#ffffff", ABottomTextVerticalPosition = "190", ABold = "true",
                    BImageFilename = string.Empty, BTopText = string.Empty, BTopTextColor = "#ffffff", BTopTextVerticalPosition = "5", BBottomText = string.Empty, BBottomTextColor = "#ffffff", BBottomTextVerticalPosition = "190", BBold = "true",
                    CImageFilename = string.Empty, CTopText = string.Empty, CTopTextColor = "#ffffff", CTopTextVerticalPosition = "5", CBottomText = string.Empty, CBottomTextColor = "#ffffff", CBottomTextVerticalPosition = "190", CBold = "true",
                    DImageFilename = string.Empty, DTopText = string.Empty, DTopTextColor = "#ffffff", DTopTextVerticalPosition = "5", DBottomText = string.Empty, DBottomTextColor = "#ffffff", DBottomTextVerticalPosition = "190", DBold = "true",
                    EImageFilename = string.Empty, ETopText = string.Empty, ETopTextColor = "#ffffff", ETopTextVerticalPosition = "5", EBottomText = string.Empty, EBottomTextColor = "#ffffff", EBottomTextVerticalPosition = "190", EBold = "true",
                    FImageFilename = string.Empty, FTopText = string.Empty, FTopTextColor = "#ffffff", FTopTextVerticalPosition = "5", FBottomText = string.Empty, FBottomTextColor = "#ffffff", FBottomTextVerticalPosition = "190", FBold = "true",
                    GImageFilename = string.Empty, GTopText = string.Empty, GTopTextColor = "#ffffff", GTopTextVerticalPosition = "5", GBottomText = string.Empty, GBottomTextColor = "#ffffff", GBottomTextVerticalPosition = "190", GBold = "true",
                    HImageFilename = string.Empty, HTopText = string.Empty, HTopTextColor = "#ffffff", HTopTextVerticalPosition = "5", HBottomText = string.Empty, HBottomTextColor = "#ffffff", HBottomTextVerticalPosition = "190", HBold = "true",

                    DisabledImageFilename = string.Empty,
                    DisabledTopText = string.Empty,
                    DisabledTopTextColor = "#ffffff",
                    DisabledTopTextVerticalPosition = "5",
                    DisabledBottomText = string.Empty,
                    DisabledBottomTextColor = "#ffffff",
                    DisabledBottomTextVerticalPosition = "190",
                    DisabledBold = "true",

                    ClickSoundFilename = string.Empty,
                    ErrorSoundFilename = string.Empty,
                };

                return instance;
            }

            [JsonProperty(PropertyName = "enableA")] public bool EnableA { get; set; }
            [JsonProperty(PropertyName = "enableB")] public bool EnableB { get; set; }
            [JsonProperty(PropertyName = "enableC")] public bool EnableC { get; set; }
            [JsonProperty(PropertyName = "enableD")] public bool EnableD { get; set; }
            [JsonProperty(PropertyName = "enableE")] public bool EnableE { get; set; }
            [JsonProperty(PropertyName = "enableF")] public bool EnableF { get; set; }
            [JsonProperty(PropertyName = "enableG")] public bool EnableG { get; set; }
            [JsonProperty(PropertyName = "enableH")] public bool EnableH { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "aImage")] public string AImageFilename { get; set; }
            [JsonProperty(PropertyName = "aTopText")] public string ATopText { get; set; }
            [JsonProperty(PropertyName = "aTopTextColor")] public string ATopTextColor { get; set; }
            [JsonProperty(PropertyName = "aTopTextVerticalPosition")] public string ATopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "aBottomText")] public string ABottomText { get; set; }
            [JsonProperty(PropertyName = "aBottomTextColor")] public string ABottomTextColor { get; set; }
            [JsonProperty(PropertyName = "aBottomTextVerticalPosition")] public string ABottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "aBold")] public string ABold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "bImage")] public string BImageFilename { get; set; }
            [JsonProperty(PropertyName = "bTopText")] public string BTopText { get; set; }
            [JsonProperty(PropertyName = "bTopTextColor")] public string BTopTextColor { get; set; }
            [JsonProperty(PropertyName = "bTopTextVerticalPosition")] public string BTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "bBottomText")] public string BBottomText { get; set; }
            [JsonProperty(PropertyName = "bBottomTextColor")] public string BBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "bBottomTextVerticalPosition")] public string BBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "bBold")] public string BBold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "cImage")] public string CImageFilename { get; set; }
            [JsonProperty(PropertyName = "cTopText")] public string CTopText { get; set; }
            [JsonProperty(PropertyName = "cTopTextColor")] public string CTopTextColor { get; set; }
            [JsonProperty(PropertyName = "cTopTextVerticalPosition")] public string CTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "cBottomText")] public string CBottomText { get; set; }
            [JsonProperty(PropertyName = "cBottomTextColor")] public string CBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "cBottomTextVerticalPosition")] public string CBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "cBold")] public string CBold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "dImage")] public string DImageFilename { get; set; }
            [JsonProperty(PropertyName = "dTopText")] public string DTopText { get; set; }
            [JsonProperty(PropertyName = "dTopTextColor")] public string DTopTextColor { get; set; }
            [JsonProperty(PropertyName = "dTopTextVerticalPosition")] public string DTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "dBottomText")] public string DBottomText { get; set; }
            [JsonProperty(PropertyName = "dBottomTextColor")] public string DBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "dBottomTextVerticalPosition")] public string DBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "dBold")] public string DBold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "eImage")] public string EImageFilename { get; set; }
            [JsonProperty(PropertyName = "eTopText")] public string ETopText { get; set; }
            [JsonProperty(PropertyName = "eTopTextColor")] public string ETopTextColor { get; set; }
            [JsonProperty(PropertyName = "eTopTextVerticalPosition")] public string ETopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "eBottomText")] public string EBottomText { get; set; }
            [JsonProperty(PropertyName = "eBottomTextColor")] public string EBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "eBottomTextVerticalPosition")] public string EBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "eBold")] public string EBold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "fImage")] public string FImageFilename { get; set; }
            [JsonProperty(PropertyName = "fTopText")] public string FTopText { get; set; }
            [JsonProperty(PropertyName = "fTopTextColor")] public string FTopTextColor { get; set; }
            [JsonProperty(PropertyName = "fTopTextVerticalPosition")] public string FTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "fBottomText")] public string FBottomText { get; set; }
            [JsonProperty(PropertyName = "fBottomTextColor")] public string FBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "fBottomTextVerticalPosition")] public string FBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "fBold")] public string FBold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "gImage")] public string GImageFilename { get; set; }
            [JsonProperty(PropertyName = "gTopText")] public string GTopText { get; set; }
            [JsonProperty(PropertyName = "gTopTextColor")] public string GTopTextColor { get; set; }
            [JsonProperty(PropertyName = "gTopTextVerticalPosition")] public string GTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "gBottomText")] public string GBottomText { get; set; }
            [JsonProperty(PropertyName = "gBottomTextColor")] public string GBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "gBottomTextVerticalPosition")] public string GBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "gBold")] public string GBold { get; set; }

            [FilenameProperty][JsonProperty(PropertyName = "hImage")] public string HImageFilename { get; set; }
            [JsonProperty(PropertyName = "hTopText")] public string HTopText { get; set; }
            [JsonProperty(PropertyName = "hTopTextColor")] public string HTopTextColor { get; set; }
            [JsonProperty(PropertyName = "hTopTextVerticalPosition")] public string HTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "hBottomText")] public string HBottomText { get; set; }
            [JsonProperty(PropertyName = "hBottomTextColor")] public string HBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "hBottomTextVerticalPosition")] public string HBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "hBold")] public string HBold { get; set; }

            // Disabled - can't cycle fire groups right now (on foot, in an SRV, docked, landed, gear down, mid-jump)
            [FilenameProperty][JsonProperty(PropertyName = "disabledImage")] public string DisabledImageFilename { get; set; }
            [JsonProperty(PropertyName = "disabledTopText")] public string DisabledTopText { get; set; }
            [JsonProperty(PropertyName = "disabledTopTextColor")] public string DisabledTopTextColor { get; set; }
            [JsonProperty(PropertyName = "disabledTopTextVerticalPosition")] public string DisabledTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "disabledBottomText")] public string DisabledBottomText { get; set; }
            [JsonProperty(PropertyName = "disabledBottomTextColor")] public string DisabledBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "disabledBottomTextVerticalPosition")] public string DisabledBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "disabledBold")] public string DisabledBold { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "clickSound")]
            public string ClickSoundFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "errorSound")]
            public string ErrorSoundFilename { get; set; }
        }

        private PluginSettings settings;
        private CachedSound _clickSound = null;
        private CachedSound _errorSound = null;

        private class StateAssets
        {
            public Bitmap Image;
            public bool IsGif;
            public string File;
        }

        private readonly System.Collections.Generic.Dictionary<State, StateAssets> _assets = new System.Collections.Generic.Dictionary<State, StateAssets>();

        private bool IsEnabled(State group)
        {
            switch (group)
            {
                case State.A: return settings.EnableA;
                case State.B: return settings.EnableB;
                case State.C: return settings.EnableC;
                case State.D: return settings.EnableD;
                case State.E: return settings.EnableE;
                case State.F: return settings.EnableF;
                case State.G: return settings.EnableG;
                case State.H: return settings.EnableH;
                default: return false;
            }
        }

        private static bool IsHardStop()
        {
            return EliteData.StatusData.OnFoot ||
                   EliteData.StatusData.InSRV ||
                   EliteData.StatusData.Docked ||
                   EliteData.StatusData.Landed ||
                   EliteData.StatusData.LandingGearDown ||
                   EliteData.StatusData.FsdJump;
        }

        private State DetermineState()
        {
            if (IsHardStop()) return State.Disabled;

            var idx = EliteData.StatusData.Firegroup;
            if (idx >= 0 && idx <= 7) return (State)idx;

            return State.Disabled;
        }

        private (string image, bool isGif, string topText, Color topColor, double topPos, string bottomText, Color bottomColor, double bottomPos, bool bold) GetStateDisplay(State state)
        {
            var converter = new ColorConverter();
            Color ParseColor(string hex) => string.IsNullOrEmpty(hex) ? Color.White : (Color)converter.ConvertFromString(hex);
            double ParsePos(string v, double fallback) => double.TryParse(v, out double p) ? p : fallback;

            var asset = _assets.TryGetValue(state, out var a) ? a : null;

            switch (state)
            {
                case State.A:
                    return (asset?.File, asset?.IsGif ?? false, settings.ATopText, ParseColor(settings.ATopTextColor), ParsePos(settings.ATopTextVerticalPosition, 5), settings.ABottomText, ParseColor(settings.ABottomTextColor), ParsePos(settings.ABottomTextVerticalPosition, 190), settings.ABold == "true");
                case State.B:
                    return (asset?.File, asset?.IsGif ?? false, settings.BTopText, ParseColor(settings.BTopTextColor), ParsePos(settings.BTopTextVerticalPosition, 5), settings.BBottomText, ParseColor(settings.BBottomTextColor), ParsePos(settings.BBottomTextVerticalPosition, 190), settings.BBold == "true");
                case State.C:
                    return (asset?.File, asset?.IsGif ?? false, settings.CTopText, ParseColor(settings.CTopTextColor), ParsePos(settings.CTopTextVerticalPosition, 5), settings.CBottomText, ParseColor(settings.CBottomTextColor), ParsePos(settings.CBottomTextVerticalPosition, 190), settings.CBold == "true");
                case State.D:
                    return (asset?.File, asset?.IsGif ?? false, settings.DTopText, ParseColor(settings.DTopTextColor), ParsePos(settings.DTopTextVerticalPosition, 5), settings.DBottomText, ParseColor(settings.DBottomTextColor), ParsePos(settings.DBottomTextVerticalPosition, 190), settings.DBold == "true");
                case State.E:
                    return (asset?.File, asset?.IsGif ?? false, settings.ETopText, ParseColor(settings.ETopTextColor), ParsePos(settings.ETopTextVerticalPosition, 5), settings.EBottomText, ParseColor(settings.EBottomTextColor), ParsePos(settings.EBottomTextVerticalPosition, 190), settings.EBold == "true");
                case State.F:
                    return (asset?.File, asset?.IsGif ?? false, settings.FTopText, ParseColor(settings.FTopTextColor), ParsePos(settings.FTopTextVerticalPosition, 5), settings.FBottomText, ParseColor(settings.FBottomTextColor), ParsePos(settings.FBottomTextVerticalPosition, 190), settings.FBold == "true");
                case State.G:
                    return (asset?.File, asset?.IsGif ?? false, settings.GTopText, ParseColor(settings.GTopTextColor), ParsePos(settings.GTopTextVerticalPosition, 5), settings.GBottomText, ParseColor(settings.GBottomTextColor), ParsePos(settings.GBottomTextVerticalPosition, 190), settings.GBold == "true");
                case State.H:
                    return (asset?.File, asset?.IsGif ?? false, settings.HTopText, ParseColor(settings.HTopTextColor), ParsePos(settings.HTopTextVerticalPosition, 5), settings.HBottomText, ParseColor(settings.HBottomTextColor), ParsePos(settings.HBottomTextVerticalPosition, 190), settings.HBold == "true");
                case State.Disabled:
                    return (asset?.File, asset?.IsGif ?? false, settings.DisabledTopText, ParseColor(settings.DisabledTopTextColor), ParsePos(settings.DisabledTopTextVerticalPosition, 5), settings.DisabledBottomText, ParseColor(settings.DisabledBottomTextColor), ParsePos(settings.DisabledBottomTextVerticalPosition, 190), settings.DisabledBold == "true");
                default:
                    return (null, false, null, Color.White, 5, null, Color.White, 190, true);
            }
        }

        private async Task HandleDisplay()
        {
            var state = DetermineState();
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
                Logger.Instance.LogMessage(TracingLevel.FATAL, "FireGroup HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        public FireGroup(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "FireGroup Constructor #1");

                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();

            }
            else
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "FireGroup Constructor #2");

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

            var isHardStop = IsHardStop();
            var currentIndex = EliteData.StatusData.Firegroup;

            var target = -1;
            if (!isHardStop && currentIndex >= 0 && currentIndex <= 7)
            {
                for (var offset = 1; offset <= 8; offset++)
                {
                    var idx = (currentIndex + offset) % 8;
                    if (IsEnabled(AllGroups[idx]))
                    {
                        target = idx;
                        break;
                    }
                }
            }

            if (!isHardStop && target >= 0)
            {
                // Always cycle forward - the game's own wraparound (over however many fire
                // groups the commander actually has) handles the rest; we just skip presses
                // that would land on a disabled group along the way.
                var presses = ((target - currentIndex) + 8) % 8;

                for (var f = 0; f < presses; f++)
                {
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].CycleFireGroupNext);
                    Thread.Sleep(70);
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

        private void EnsureTextDefaults(ref string color, ref string topPos, ref string bottomPos, ref string bold)
        {
            if (string.IsNullOrEmpty(color)) color = "#ffffff";
            if (string.IsNullOrEmpty(topPos)) topPos = "5";
            if (string.IsNullOrEmpty(bottomPos)) bottomPos = "190";
            if (string.IsNullOrEmpty(bold)) bold = "true";
        }

        private void InitializeSettings()
        {
            // A saved config from before the enable checkboxes existed (or any other settings
            // blob that never set them) deserializes every EnableX to false - bool's C# default
            // when a JSON key is simply absent. That leaves the cycle target search with nothing
            // to land on, so the button sends no keypresses at all. A button with every group
            // disabled is never a deliberate, useful state, so treat it as "never configured" and
            // default to every group enabled, matching CreateDefaultSettings.
            if (!settings.EnableA && !settings.EnableB && !settings.EnableC && !settings.EnableD &&
                !settings.EnableE && !settings.EnableF && !settings.EnableG && !settings.EnableH)
            {
                settings.EnableA = true;
                settings.EnableB = true;
                settings.EnableC = true;
                settings.EnableD = true;
                settings.EnableE = true;
                settings.EnableF = true;
                settings.EnableG = true;
                settings.EnableH = true;
            }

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

            LoadImage(State.A, settings.AImageFilename);
            LoadImage(State.B, settings.BImageFilename);
            LoadImage(State.C, settings.CImageFilename);
            LoadImage(State.D, settings.DImageFilename);
            LoadImage(State.E, settings.EImageFilename);
            LoadImage(State.F, settings.FImageFilename);
            LoadImage(State.G, settings.GImageFilename);
            LoadImage(State.H, settings.HImageFilename);
            LoadImage(State.Disabled, settings.DisabledImageFilename);

            var aTop = settings.ATopTextColor; var aBotPos = settings.ABottomTextVerticalPosition; var aTopPos = settings.ATopTextVerticalPosition; var aBold = settings.ABold;
            EnsureTextDefaults(ref aTop, ref aTopPos, ref aBotPos, ref aBold);
            settings.ATopTextColor = aTop; settings.ATopTextVerticalPosition = aTopPos; settings.ABottomTextVerticalPosition = aBotPos; settings.ABold = aBold;
            if (string.IsNullOrEmpty(settings.ABottomTextColor)) settings.ABottomTextColor = "#ffffff";

            var bTop = settings.BTopTextColor; var bBotPos = settings.BBottomTextVerticalPosition; var bTopPos = settings.BTopTextVerticalPosition; var bBold = settings.BBold;
            EnsureTextDefaults(ref bTop, ref bTopPos, ref bBotPos, ref bBold);
            settings.BTopTextColor = bTop; settings.BTopTextVerticalPosition = bTopPos; settings.BBottomTextVerticalPosition = bBotPos; settings.BBold = bBold;
            if (string.IsNullOrEmpty(settings.BBottomTextColor)) settings.BBottomTextColor = "#ffffff";

            var cTop = settings.CTopTextColor; var cBotPos = settings.CBottomTextVerticalPosition; var cTopPos = settings.CTopTextVerticalPosition; var cBold = settings.CBold;
            EnsureTextDefaults(ref cTop, ref cTopPos, ref cBotPos, ref cBold);
            settings.CTopTextColor = cTop; settings.CTopTextVerticalPosition = cTopPos; settings.CBottomTextVerticalPosition = cBotPos; settings.CBold = cBold;
            if (string.IsNullOrEmpty(settings.CBottomTextColor)) settings.CBottomTextColor = "#ffffff";

            var dTop = settings.DTopTextColor; var dBotPos = settings.DBottomTextVerticalPosition; var dTopPos = settings.DTopTextVerticalPosition; var dBold = settings.DBold;
            EnsureTextDefaults(ref dTop, ref dTopPos, ref dBotPos, ref dBold);
            settings.DTopTextColor = dTop; settings.DTopTextVerticalPosition = dTopPos; settings.DBottomTextVerticalPosition = dBotPos; settings.DBold = dBold;
            if (string.IsNullOrEmpty(settings.DBottomTextColor)) settings.DBottomTextColor = "#ffffff";

            var eTop = settings.ETopTextColor; var eBotPos = settings.EBottomTextVerticalPosition; var eTopPos = settings.ETopTextVerticalPosition; var eBold = settings.EBold;
            EnsureTextDefaults(ref eTop, ref eTopPos, ref eBotPos, ref eBold);
            settings.ETopTextColor = eTop; settings.ETopTextVerticalPosition = eTopPos; settings.EBottomTextVerticalPosition = eBotPos; settings.EBold = eBold;
            if (string.IsNullOrEmpty(settings.EBottomTextColor)) settings.EBottomTextColor = "#ffffff";

            var fTop = settings.FTopTextColor; var fBotPos = settings.FBottomTextVerticalPosition; var fTopPos = settings.FTopTextVerticalPosition; var fBold = settings.FBold;
            EnsureTextDefaults(ref fTop, ref fTopPos, ref fBotPos, ref fBold);
            settings.FTopTextColor = fTop; settings.FTopTextVerticalPosition = fTopPos; settings.FBottomTextVerticalPosition = fBotPos; settings.FBold = fBold;
            if (string.IsNullOrEmpty(settings.FBottomTextColor)) settings.FBottomTextColor = "#ffffff";

            var gTop = settings.GTopTextColor; var gBotPos = settings.GBottomTextVerticalPosition; var gTopPos = settings.GTopTextVerticalPosition; var gBold = settings.GBold;
            EnsureTextDefaults(ref gTop, ref gTopPos, ref gBotPos, ref gBold);
            settings.GTopTextColor = gTop; settings.GTopTextVerticalPosition = gTopPos; settings.GBottomTextVerticalPosition = gBotPos; settings.GBold = gBold;
            if (string.IsNullOrEmpty(settings.GBottomTextColor)) settings.GBottomTextColor = "#ffffff";

            var hTop = settings.HTopTextColor; var hBotPos = settings.HBottomTextVerticalPosition; var hTopPos = settings.HTopTextVerticalPosition; var hBold = settings.HBold;
            EnsureTextDefaults(ref hTop, ref hTopPos, ref hBotPos, ref hBold);
            settings.HTopTextColor = hTop; settings.HTopTextVerticalPosition = hTopPos; settings.HBottomTextVerticalPosition = hBotPos; settings.HBold = hBold;
            if (string.IsNullOrEmpty(settings.HBottomTextColor)) settings.HBottomTextColor = "#ffffff";

            var disTop = settings.DisabledTopTextColor; var disBotPos = settings.DisabledBottomTextVerticalPosition; var disTopPos = settings.DisabledTopTextVerticalPosition; var disBold = settings.DisabledBold;
            EnsureTextDefaults(ref disTop, ref disTopPos, ref disBotPos, ref disBold);
            settings.DisabledTopTextColor = disTop; settings.DisabledTopTextVerticalPosition = disTopPos; settings.DisabledBottomTextVerticalPosition = disBotPos; settings.DisabledBold = disBold;
            if (string.IsNullOrEmpty(settings.DisabledBottomTextColor)) settings.DisabledBottomTextColor = "#ffffff";

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }

    }
}
