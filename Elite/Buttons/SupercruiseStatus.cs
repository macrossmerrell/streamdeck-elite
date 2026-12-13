using System;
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
    // A status + action button for the Supercruise key binding: shows why the FSD can't engage
    // Supercruise right now (if anything), and presses the Supercruise binding regardless of
    // that state - the display is informational, pressing is left up to the pilot. Every state
    // below is independently optional; a state with no image/text configured for it is skipped
    // in favour of the next thing that IS configured (Ready's image, then nothing at all), so an
    // unconfigured button stays inert exactly like Alert's states do.
    [PluginActionId("com.mhwlng.elite.supercruisestatus")]
    public class SupercruiseStatus : EliteKeypadBase
    {
        // Priority order - first matching condition wins. Supercruise shares its hard stops with
        // Hyperspace (Mass Locked, Cooldown, Docked, Landed) but, unlike Hyperspace, never needs a
        // target or fuel - entering Supercruise doesn't burn fuel and has nowhere it needs to aim.
        private enum State
        {
            Unavailable = 0,
            Docked = 1,
            Landed = 2,
            MassLocked = 3,
            Cooldown = 4,
            Activation = 5,
            Charging = 6,
            Active = 7,
            Ready = 8
        }

        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                return new PluginSettings
                {
                    ClickSoundFilename = string.Empty,
                    ErrorSoundFilename = string.Empty,

                    ReadyImageFilename = string.Empty,
                    ReadyTopText = string.Empty,
                    ReadyTopTextColor = "#ffffff",
                    ReadyTopTextVerticalPosition = "5",
                    ReadyBottomText = string.Empty,
                    ReadyBottomTextColor = "#ffffff",
                    ReadyBottomTextVerticalPosition = "190",
                    ReadyBold = "true",

                    ChargingImageFilename = string.Empty,
                    ChargingTopText = string.Empty,
                    ChargingTopTextColor = "#ffffff",
                    ChargingTopTextVerticalPosition = "5",
                    ChargingBottomText = string.Empty,
                    ChargingBottomTextColor = "#ffffff",
                    ChargingBottomTextVerticalPosition = "190",
                    ChargingBold = "true",

                    MassLockedImageFilename = string.Empty,
                    MassLockedTopText = string.Empty,
                    MassLockedTopTextColor = "#ffffff",
                    MassLockedTopTextVerticalPosition = "5",
                    MassLockedBottomText = string.Empty,
                    MassLockedBottomTextColor = "#ffffff",
                    MassLockedBottomTextVerticalPosition = "190",
                    MassLockedBold = "true",

                    CooldownImageFilename = string.Empty,
                    CooldownTopText = string.Empty,
                    CooldownTopTextColor = "#ffffff",
                    CooldownTopTextVerticalPosition = "5",
                    CooldownBottomText = string.Empty,
                    CooldownBottomTextColor = "#ffffff",
                    CooldownBottomTextVerticalPosition = "190",
                    CooldownBold = "true",

                    DockedImageFilename = string.Empty,
                    DockedTopText = string.Empty,
                    DockedTopTextColor = "#ffffff",
                    DockedTopTextVerticalPosition = "5",
                    DockedBottomText = string.Empty,
                    DockedBottomTextColor = "#ffffff",
                    DockedBottomTextVerticalPosition = "190",
                    DockedBold = "true",

                    LandedImageFilename = string.Empty,
                    LandedTopText = string.Empty,
                    LandedTopTextColor = "#ffffff",
                    LandedTopTextVerticalPosition = "5",
                    LandedBottomText = string.Empty,
                    LandedBottomTextColor = "#ffffff",
                    LandedBottomTextVerticalPosition = "190",
                    LandedBold = "true",

                    ActiveImageFilename = string.Empty,
                    ActiveTopText = string.Empty,
                    ActiveTopTextColor = "#ffffff",
                    ActiveTopTextVerticalPosition = "5",
                    ActiveBottomText = string.Empty,
                    ActiveBottomTextColor = "#ffffff",
                    ActiveBottomTextVerticalPosition = "190",
                    ActiveBold = "true",

                    ActivationImageFilename = string.Empty,
                    ActivationTopText = string.Empty,
                    ActivationTopTextColor = "#ffffff",
                    ActivationTopTextVerticalPosition = "5",
                    ActivationBottomText = string.Empty,
                    ActivationBottomTextColor = "#ffffff",
                    ActivationBottomTextVerticalPosition = "190",
                    ActivationBold = "true",

                    UnavailableImageFilename = string.Empty,
                    UnavailableTopText = string.Empty,
                    UnavailableTopTextColor = "#ffffff",
                    UnavailableTopTextVerticalPosition = "5",
                    UnavailableBottomText = string.Empty,
                    UnavailableBottomTextColor = "#ffffff",
                    UnavailableBottomTextVerticalPosition = "190",
                    UnavailableBold = "true"
                };
            }

            [FilenameProperty][JsonProperty(PropertyName = "clickSound")] public string ClickSoundFilename { get; set; }
            [FilenameProperty][JsonProperty(PropertyName = "errorSound")] public string ErrorSoundFilename { get; set; }

            // Ready - nothing is blocking Supercruise
            [FilenameProperty][JsonProperty(PropertyName = "readyImage")] public string ReadyImageFilename { get; set; }
            [JsonProperty(PropertyName = "readyTopText")] public string ReadyTopText { get; set; }
            [JsonProperty(PropertyName = "readyTopTextColor")] public string ReadyTopTextColor { get; set; }
            [JsonProperty(PropertyName = "readyTopTextVerticalPosition")] public string ReadyTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "readyBottomText")] public string ReadyBottomText { get; set; }
            [JsonProperty(PropertyName = "readyBottomTextColor")] public string ReadyBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "readyBottomTextVerticalPosition")] public string ReadyBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "readyBold")] public string ReadyBold { get; set; }

            // Charging - FSD is actively charging toward Supercruise
            [FilenameProperty][JsonProperty(PropertyName = "chargingImage")] public string ChargingImageFilename { get; set; }
            [JsonProperty(PropertyName = "chargingTopText")] public string ChargingTopText { get; set; }
            [JsonProperty(PropertyName = "chargingTopTextColor")] public string ChargingTopTextColor { get; set; }
            [JsonProperty(PropertyName = "chargingTopTextVerticalPosition")] public string ChargingTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "chargingBottomText")] public string ChargingBottomText { get; set; }
            [JsonProperty(PropertyName = "chargingBottomTextColor")] public string ChargingBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "chargingBottomTextVerticalPosition")] public string ChargingBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "chargingBold")] public string ChargingBold { get; set; }

            // Mass Locked - too close to a station/large body to engage the FSD at all
            [FilenameProperty][JsonProperty(PropertyName = "massLockedImage")] public string MassLockedImageFilename { get; set; }
            [JsonProperty(PropertyName = "massLockedTopText")] public string MassLockedTopText { get; set; }
            [JsonProperty(PropertyName = "massLockedTopTextColor")] public string MassLockedTopTextColor { get; set; }
            [JsonProperty(PropertyName = "massLockedTopTextVerticalPosition")] public string MassLockedTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "massLockedBottomText")] public string MassLockedBottomText { get; set; }
            [JsonProperty(PropertyName = "massLockedBottomTextColor")] public string MassLockedBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "massLockedBottomTextVerticalPosition")] public string MassLockedBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "massLockedBold")] public string MassLockedBold { get; set; }

            // Cooldown - just jumped, FSD hasn't finished recharging yet
            [FilenameProperty][JsonProperty(PropertyName = "cooldownImage")] public string CooldownImageFilename { get; set; }
            [JsonProperty(PropertyName = "cooldownTopText")] public string CooldownTopText { get; set; }
            [JsonProperty(PropertyName = "cooldownTopTextColor")] public string CooldownTopTextColor { get; set; }
            [JsonProperty(PropertyName = "cooldownTopTextVerticalPosition")] public string CooldownTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "cooldownBottomText")] public string CooldownBottomText { get; set; }
            [JsonProperty(PropertyName = "cooldownBottomTextColor")] public string CooldownBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "cooldownBottomTextVerticalPosition")] public string CooldownBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "cooldownBold")] public string CooldownBold { get; set; }

            // Docked - can't engage the FSD at all while docked
            [FilenameProperty][JsonProperty(PropertyName = "dockedImage")] public string DockedImageFilename { get; set; }
            [JsonProperty(PropertyName = "dockedTopText")] public string DockedTopText { get; set; }
            [JsonProperty(PropertyName = "dockedTopTextColor")] public string DockedTopTextColor { get; set; }
            [JsonProperty(PropertyName = "dockedTopTextVerticalPosition")] public string DockedTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "dockedBottomText")] public string DockedBottomText { get; set; }
            [JsonProperty(PropertyName = "dockedBottomTextColor")] public string DockedBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "dockedBottomTextVerticalPosition")] public string DockedBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "dockedBold")] public string DockedBold { get; set; }

            // Landed - can't engage the FSD at all while landed on a surface
            [FilenameProperty][JsonProperty(PropertyName = "landedImage")] public string LandedImageFilename { get; set; }
            [JsonProperty(PropertyName = "landedTopText")] public string LandedTopText { get; set; }
            [JsonProperty(PropertyName = "landedTopTextColor")] public string LandedTopTextColor { get; set; }
            [JsonProperty(PropertyName = "landedTopTextVerticalPosition")] public string LandedTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "landedBottomText")] public string LandedBottomText { get; set; }
            [JsonProperty(PropertyName = "landedBottomTextColor")] public string LandedBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "landedBottomTextVerticalPosition")] public string LandedBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "landedBold")] public string LandedBold { get; set; }

            // Active - the player is actually in Supercruise right now (StatusData.Supercruise)
            [FilenameProperty][JsonProperty(PropertyName = "activeImage")] public string ActiveImageFilename { get; set; }
            [JsonProperty(PropertyName = "activeTopText")] public string ActiveTopText { get; set; }
            [JsonProperty(PropertyName = "activeTopTextColor")] public string ActiveTopTextColor { get; set; }
            [JsonProperty(PropertyName = "activeTopTextVerticalPosition")] public string ActiveTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "activeBottomText")] public string ActiveBottomText { get; set; }
            [JsonProperty(PropertyName = "activeBottomTextColor")] public string ActiveBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "activeBottomTextVerticalPosition")] public string ActiveBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "activeBold")] public string ActiveBold { get; set; }

            // Activation - the 3, 2, 1... countdown as the FSD actually drops the ship into
            // Supercruise, between Charging finishing and Active starting (StatusData.FsdJump,
            // the same flag Hyperspace's jump uses, disambiguated by the StartJump journal event)
            [FilenameProperty][JsonProperty(PropertyName = "activationImage")] public string ActivationImageFilename { get; set; }
            [JsonProperty(PropertyName = "activationTopText")] public string ActivationTopText { get; set; }
            [JsonProperty(PropertyName = "activationTopTextColor")] public string ActivationTopTextColor { get; set; }
            [JsonProperty(PropertyName = "activationTopTextVerticalPosition")] public string ActivationTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "activationBottomText")] public string ActivationBottomText { get; set; }
            [JsonProperty(PropertyName = "activationBottomTextColor")] public string ActivationBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "activationBottomTextVerticalPosition")] public string ActivationBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "activationBold")] public string ActivationBold { get; set; }

            // Unavailable - not in the main ship (SRV, fighter, on foot, taxi, a non-ship vehicle
            // like the Nomad lander, etc.) - none of this button's other states make sense there
            [FilenameProperty][JsonProperty(PropertyName = "unavailableImage")] public string UnavailableImageFilename { get; set; }
            [JsonProperty(PropertyName = "unavailableTopText")] public string UnavailableTopText { get; set; }
            [JsonProperty(PropertyName = "unavailableTopTextColor")] public string UnavailableTopTextColor { get; set; }
            [JsonProperty(PropertyName = "unavailableTopTextVerticalPosition")] public string UnavailableTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "unavailableBottomText")] public string UnavailableBottomText { get; set; }
            [JsonProperty(PropertyName = "unavailableBottomTextColor")] public string UnavailableBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "unavailableBottomTextVerticalPosition")] public string UnavailableBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "unavailableBold")] public string UnavailableBold { get; set; }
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

        // Tracks which kind of jump is in progress, from the StartJump journal event - FsdJump
        // alone doesn't say which, since it's the same flag Hyperspace's jump uses.
        private bool _isHyperspaceJump = false;

        private State DetermineState()
        {
            var s = EliteData.StatusData;

            // Not in the main ship - SRV, fighter, on foot, taxi, a non-ship vehicle like the
            // Nomad lander, etc. None of the states below apply; the FSD binding has nothing to do.
            if (!s.InMainShip) return State.Unavailable;

            if (s.Docked) return State.Docked;
            if (s.Landed) return State.Landed;
            if (s.FsdMassLocked) return State.MassLocked;
            if (s.FsdCooldown) return State.Cooldown;
            if (s.FsdJump && !_isHyperspaceJump) return State.Activation;
            if (s.FsdCharging && !s.Fsdhyperdrivecharging) return State.Charging;
            if (s.Supercruise) return State.Active;

            return State.Ready;
        }

        private (string image, bool isGif, string topText, Color topColor, double topPos, string bottomText, Color bottomColor, double bottomPos, bool bold) GetStateDisplay(State state)
        {
            var converter = new ColorConverter();
            Color ParseColor(string hex) => string.IsNullOrEmpty(hex) ? Color.White : (Color)converter.ConvertFromString(hex);
            double ParsePos(string v, double fallback) => double.TryParse(v, out double p) ? p : fallback;

            var asset = _assets.TryGetValue(state, out var a) ? a : null;

            switch (state)
            {
                case State.Ready:
                    return (asset?.File, asset?.IsGif ?? false, settings.ReadyTopText, ParseColor(settings.ReadyTopTextColor), ParsePos(settings.ReadyTopTextVerticalPosition, 5), settings.ReadyBottomText, ParseColor(settings.ReadyBottomTextColor), ParsePos(settings.ReadyBottomTextVerticalPosition, 190), settings.ReadyBold == "true");
                case State.Charging:
                    return (asset?.File, asset?.IsGif ?? false, settings.ChargingTopText, ParseColor(settings.ChargingTopTextColor), ParsePos(settings.ChargingTopTextVerticalPosition, 5), settings.ChargingBottomText, ParseColor(settings.ChargingBottomTextColor), ParsePos(settings.ChargingBottomTextVerticalPosition, 190), settings.ChargingBold == "true");
                case State.MassLocked:
                    return (asset?.File, asset?.IsGif ?? false, settings.MassLockedTopText, ParseColor(settings.MassLockedTopTextColor), ParsePos(settings.MassLockedTopTextVerticalPosition, 5), settings.MassLockedBottomText, ParseColor(settings.MassLockedBottomTextColor), ParsePos(settings.MassLockedBottomTextVerticalPosition, 190), settings.MassLockedBold == "true");
                case State.Cooldown:
                    return (asset?.File, asset?.IsGif ?? false, settings.CooldownTopText, ParseColor(settings.CooldownTopTextColor), ParsePos(settings.CooldownTopTextVerticalPosition, 5), settings.CooldownBottomText, ParseColor(settings.CooldownBottomTextColor), ParsePos(settings.CooldownBottomTextVerticalPosition, 190), settings.CooldownBold == "true");
                case State.Docked:
                    return (asset?.File, asset?.IsGif ?? false, settings.DockedTopText, ParseColor(settings.DockedTopTextColor), ParsePos(settings.DockedTopTextVerticalPosition, 5), settings.DockedBottomText, ParseColor(settings.DockedBottomTextColor), ParsePos(settings.DockedBottomTextVerticalPosition, 190), settings.DockedBold == "true");
                case State.Landed:
                    return (asset?.File, asset?.IsGif ?? false, settings.LandedTopText, ParseColor(settings.LandedTopTextColor), ParsePos(settings.LandedTopTextVerticalPosition, 5), settings.LandedBottomText, ParseColor(settings.LandedBottomTextColor), ParsePos(settings.LandedBottomTextVerticalPosition, 190), settings.LandedBold == "true");
                case State.Active:
                    return (asset?.File, asset?.IsGif ?? false, settings.ActiveTopText, ParseColor(settings.ActiveTopTextColor), ParsePos(settings.ActiveTopTextVerticalPosition, 5), settings.ActiveBottomText, ParseColor(settings.ActiveBottomTextColor), ParsePos(settings.ActiveBottomTextVerticalPosition, 190), settings.ActiveBold == "true");
                case State.Activation:
                    return (asset?.File, asset?.IsGif ?? false, settings.ActivationTopText, ParseColor(settings.ActivationTopTextColor), ParsePos(settings.ActivationTopTextVerticalPosition, 5), settings.ActivationBottomText, ParseColor(settings.ActivationBottomTextColor), ParsePos(settings.ActivationBottomTextVerticalPosition, 190), settings.ActivationBold == "true");
                case State.Unavailable:
                    return (asset?.File, asset?.IsGif ?? false, settings.UnavailableTopText, ParseColor(settings.UnavailableTopTextColor), ParsePos(settings.UnavailableTopTextVerticalPosition, 5), settings.UnavailableBottomText, ParseColor(settings.UnavailableBottomTextColor), ParsePos(settings.UnavailableBottomTextVerticalPosition, 190), settings.UnavailableBold == "true");
                default:
                    return (null, false, null, Color.White, 5, null, Color.White, 190, true);
            }
        }

        private async Task HandleDisplay()
        {
            var state = DetermineState();
            var (image, isGif, topText, topColor, topPos, bottomText, bottomColor, bottomPos, bold) = GetStateDisplay(state);

            // Nothing configured for this state at all - leave the button as-is (inert), same as Alert.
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
                Logger.Instance.LogMessage(TracingLevel.FATAL, "SupercruiseStatus HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        public SupercruiseStatus(SDConnection connection, InitialPayload payload) : base(connection, payload)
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
            if (args.EventType == "StartJump")
                _isHyperspaceJump = args.JToken.Value<string>("JumpType") == "Hyperspace";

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

            StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].Supercruise);

            var sound = DetermineState() == State.Ready ? _clickSound : _errorSound;
            if (sound != null)
            {
                try
                {
                    AudioPlaybackEngine.Instance.PlaySound(sound);
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"PlaySound: {ex}");
                }
            }

            AsyncHelper.RunSync(HandleDisplay);
        }

        public override void KeyReleased(KeyPayload payload) { }

        public override void Dispose()
        {
            base.Dispose();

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
                try { _clickSound = new CachedSound(settings.ClickSoundFilename); }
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
                try { _errorSound = new CachedSound(settings.ErrorSoundFilename); }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"CachedSound: {settings.ErrorSoundFilename} {ex}");
                    _errorSound = null;
                    settings.ErrorSoundFilename = null;
                }
            }

            LoadImage(State.Ready, settings.ReadyImageFilename);
            LoadImage(State.Charging, settings.ChargingImageFilename);
            LoadImage(State.MassLocked, settings.MassLockedImageFilename);
            LoadImage(State.Cooldown, settings.CooldownImageFilename);
            LoadImage(State.Unavailable, settings.UnavailableImageFilename);
            LoadImage(State.Docked, settings.DockedImageFilename);
            LoadImage(State.Landed, settings.LandedImageFilename);
            LoadImage(State.Active, settings.ActiveImageFilename);
            LoadImage(State.Activation, settings.ActivationImageFilename);

            if (string.IsNullOrEmpty(settings.ReadyTopTextColor)) settings.ReadyTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ReadyTopTextVerticalPosition)) settings.ReadyTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.ReadyBottomTextColor)) settings.ReadyBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ReadyBottomTextVerticalPosition)) settings.ReadyBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.ReadyBold)) settings.ReadyBold = "true";

            if (string.IsNullOrEmpty(settings.ChargingTopTextColor)) settings.ChargingTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ChargingTopTextVerticalPosition)) settings.ChargingTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.ChargingBottomTextColor)) settings.ChargingBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ChargingBottomTextVerticalPosition)) settings.ChargingBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.ChargingBold)) settings.ChargingBold = "true";

            if (string.IsNullOrEmpty(settings.MassLockedTopTextColor)) settings.MassLockedTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.MassLockedTopTextVerticalPosition)) settings.MassLockedTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.MassLockedBottomTextColor)) settings.MassLockedBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.MassLockedBottomTextVerticalPosition)) settings.MassLockedBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.MassLockedBold)) settings.MassLockedBold = "true";

            if (string.IsNullOrEmpty(settings.CooldownTopTextColor)) settings.CooldownTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.CooldownTopTextVerticalPosition)) settings.CooldownTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.CooldownBottomTextColor)) settings.CooldownBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.CooldownBottomTextVerticalPosition)) settings.CooldownBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.CooldownBold)) settings.CooldownBold = "true";

            if (string.IsNullOrEmpty(settings.UnavailableTopTextColor)) settings.UnavailableTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.UnavailableTopTextVerticalPosition)) settings.UnavailableTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.UnavailableBottomTextColor)) settings.UnavailableBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.UnavailableBottomTextVerticalPosition)) settings.UnavailableBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.UnavailableBold)) settings.UnavailableBold = "true";

            if (string.IsNullOrEmpty(settings.DockedTopTextColor)) settings.DockedTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.DockedTopTextVerticalPosition)) settings.DockedTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.DockedBottomTextColor)) settings.DockedBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.DockedBottomTextVerticalPosition)) settings.DockedBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.DockedBold)) settings.DockedBold = "true";

            if (string.IsNullOrEmpty(settings.LandedTopTextColor)) settings.LandedTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.LandedTopTextVerticalPosition)) settings.LandedTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.LandedBottomTextColor)) settings.LandedBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.LandedBottomTextVerticalPosition)) settings.LandedBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.LandedBold)) settings.LandedBold = "true";

            if (string.IsNullOrEmpty(settings.ActiveTopTextColor)) settings.ActiveTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ActiveTopTextVerticalPosition)) settings.ActiveTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.ActiveBottomTextColor)) settings.ActiveBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ActiveBottomTextVerticalPosition)) settings.ActiveBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.ActiveBold)) settings.ActiveBold = "true";

            if (string.IsNullOrEmpty(settings.ActivationTopTextColor)) settings.ActivationTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ActivationTopTextVerticalPosition)) settings.ActivationTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.ActivationBottomTextColor)) settings.ActivationBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.ActivationBottomTextVerticalPosition)) settings.ActivationBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.ActivationBold)) settings.ActivationBold = "true";

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }
    }
}
