using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BarRaider.SdTools;
using EliteJournalReader;
using EliteJournalReader.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

//using EliteAPI.Logging;

namespace Elite.Buttons
{
    public static class AsyncHelper
    {
        private static readonly TaskFactory TaskFactory = new
            TaskFactory(CancellationToken.None,
                TaskCreationOptions.None,
                TaskContinuationOptions.None,
                TaskScheduler.Default);

        public static TResult RunSync<TResult>(Func<Task<TResult>> func)
            => TaskFactory
                .StartNew(func)
                .Unwrap()
                .GetAwaiter()
                .GetResult();

        public static void RunSync(Func<Task> func)
            => TaskFactory
                .StartNew(func)
                .Unwrap()
                .GetAwaiter()
                .GetResult();

        private sealed class RunState { public int Running; public int Dirty; }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, RunState> States =
            new System.Runtime.CompilerServices.ConditionalWeakTable<object, RunState>();

        // Runs func off the calling thread without blocking it. If a run for the same owner is already
        // in flight, the request is coalesced into one follow-up run, so a burst of events never queues
        // up stale redraws and the last state always wins.
        public static void RunCoalesced(object owner, Func<Task> func)
        {
            var state = States.GetOrCreateValue(owner);
            Interlocked.Exchange(ref state.Dirty, 1);

            if (Interlocked.CompareExchange(ref state.Running, 1, 0) != 0)
            {
                return;
            }

            Task.Run(async () =>
            {
                while (true)
                {
                    while (Interlocked.Exchange(ref state.Dirty, 0) == 1)
                    {
                        try
                        {
                            await func();
                        }
                        catch (Exception ex)
                        {
                            BarRaider.SdTools.Logger.Instance.LogMessage(BarRaider.SdTools.TracingLevel.ERROR, $"RunCoalesced: {ex}");
                        }
                    }

                    Volatile.Write(ref state.Running, 0);

                    if (Volatile.Read(ref state.Dirty) == 0 || Interlocked.CompareExchange(ref state.Running, 1, 0) != 0)
                    {
                        return;
                    }
                }
            });
        }
    }

    [PluginActionId("com.mhwlng.elite")]
    public class Toggle : EliteKeypadBase
    {
        private enum State
        {
            Primary = 0,
            Secondary = 1,
            SrvHighBeam = 2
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

                    SrvHighBeamImageFilename = string.Empty,
                    SrvHighBeamTopText = string.Empty,
                    SrvHighBeamTopTextColor = "#ffffff",
                    SrvHighBeamTopTextVerticalPosition = "5",
                    SrvHighBeamBottomText = string.Empty,
                    SrvHighBeamBottomTextColor = "#ffffff",
                    SrvHighBeamBottomTextVerticalPosition = "190",
                    SrvHighBeamBold = "true",

                    ClickSoundFilename = string.Empty
                };

                return instance;
            }

            [JsonProperty(PropertyName = "function")]
            public string Function { get; set; }

            // Primary - the toggle is "on"
            [FilenameProperty][JsonProperty(PropertyName = "primaryImage")] public string PrimaryImageFilename { get; set; }
            [JsonProperty(PropertyName = "primaryTopText")] public string PrimaryTopText { get; set; }
            [JsonProperty(PropertyName = "primaryTopTextColor")] public string PrimaryTopTextColor { get; set; }
            [JsonProperty(PropertyName = "primaryTopTextVerticalPosition")] public string PrimaryTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "primaryBottomText")] public string PrimaryBottomText { get; set; }
            [JsonProperty(PropertyName = "primaryBottomTextColor")] public string PrimaryBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "primaryBottomTextVerticalPosition")] public string PrimaryBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "primaryBold")] public string PrimaryBold { get; set; }

            // Secondary - the toggle is "off"
            [FilenameProperty][JsonProperty(PropertyName = "secondaryImage")] public string SecondaryImageFilename { get; set; }
            [JsonProperty(PropertyName = "secondaryTopText")] public string SecondaryTopText { get; set; }
            [JsonProperty(PropertyName = "secondaryTopTextColor")] public string SecondaryTopTextColor { get; set; }
            [JsonProperty(PropertyName = "secondaryTopTextVerticalPosition")] public string SecondaryTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomText")] public string SecondaryBottomText { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomTextColor")] public string SecondaryBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "secondaryBottomTextVerticalPosition")] public string SecondaryBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "secondaryBold")] public string SecondaryBold { get; set; }

            // Only used for the "Lights" (ShipSpotLightToggle) function, and only ever shown
            // while in an SRV - ships/fighters just have the regular On/Off pair above.
            [FilenameProperty][JsonProperty(PropertyName = "srvHighBeamImage")] public string SrvHighBeamImageFilename { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamTopText")] public string SrvHighBeamTopText { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamTopTextColor")] public string SrvHighBeamTopTextColor { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamTopTextVerticalPosition")] public string SrvHighBeamTopTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamBottomText")] public string SrvHighBeamBottomText { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamBottomTextColor")] public string SrvHighBeamBottomTextColor { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamBottomTextVerticalPosition")] public string SrvHighBeamBottomTextVerticalPosition { get; set; }
            [JsonProperty(PropertyName = "srvHighBeamBold")] public string SrvHighBeamBold { get; set; }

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
                case State.SrvHighBeam:
                    return (asset?.File, asset?.IsGif ?? false, settings.SrvHighBeamTopText, ParseColor(settings.SrvHighBeamTopTextColor), ParsePos(settings.SrvHighBeamTopTextVerticalPosition, 5), settings.SrvHighBeamBottomText, ParseColor(settings.SrvHighBeamBottomTextColor), ParsePos(settings.SrvHighBeamBottomTextVerticalPosition, 190), settings.SrvHighBeamBold == "true");
                default:
                    return (null, false, null, Color.White, 5, null, Color.White, 190, true);
            }
        }

        private async Task HandleDisplay()
        {
            var isPrimary = false;

            switch (settings.Function)
            {
                case "FocusCommsPanel":
                    isPrimary = EliteData.StatusData.GuiFocus == StatusGuiFocus.CommsPanel;
                    break;
                case "FocusRadarPanel":
                    isPrimary = EliteData.StatusData.GuiFocus == StatusGuiFocus.RolePanel;
                    break;
                case "FocusRightPanel":
                    isPrimary = EliteData.StatusData.GuiFocus == StatusGuiFocus.InternalPanel;
                    break;
                case "FocusLeftPanel":
                    isPrimary = EliteData.StatusData.GuiFocus == StatusGuiFocus.ExternalPanel;
                    break;

                case "GalaxyMap":
                    isPrimary = EliteData.StatusData.GuiFocus == StatusGuiFocus.GalaxyMap;
                    break;
                case "SystemMap":
                    isPrimary = EliteData.StatusData.GuiFocus == StatusGuiFocus.SystemMap || EliteData.StatusData.GuiFocus == StatusGuiFocus.Orrery;
                    break;

                case "ToggleCargoScoop":
                    isPrimary = EliteData.StatusData.CargoScoopDeployed;
                    break;
                case "LandingGearToggle":
                    isPrimary = EliteData.StatusData.LandingGearDown;
                    break;

                case "ToggleFlightAssist":
                    isPrimary = !EliteData.StatusData.FlightAssistOff;
                    break;

                case "ShipSpotLightToggle":
                    isPrimary = EliteData.StatusData.LightsOn || EliteData.StatusData.SrvHighBeam;
                    break;

                case "NightVisionToggle":
                    isPrimary = EliteData.StatusData.NightVision;
                    break;

                case "PlayerHUDModeToggle":
                    isPrimary = EliteData.StatusData.HudInAnalysisMode;
                    break;

                case "DeployHardpointToggle":
                    isPrimary = EliteData.StatusData.HardpointsDeployed;
                    break;

                case "Supercruise":
                    isPrimary = EliteData.StatusData.Supercruise;
                    break;

                case "ToggleButtonUpInput":
                    isPrimary = EliteData.StatusData.SilentRunning;
                    break;

                case "ToggleBuggyTurretButton":
                    isPrimary = EliteData.StatusData.SrvTurret;
                    break;

                case "ToggleDriveAssist":
                    isPrimary = EliteData.StatusData.SrvDriveAssist;
                    break;

                case "AutoBreakBuggyButton":
                    isPrimary = EliteData.StatusData.SrvHandbrake;
                    break;
                case "HumanoidSwitchToSuitTool":
                    isPrimary = EliteData.StatusData.SelectedWeapon == "$humanoid_sampletool_name;";
                    break;

            }

            // SRV headlights cycle Off / On / High Beam (one keybind, the game itself advances
            // the state); ship and fighter headlights stay a plain On/Off pair. Falls back to
            // the regular "on" state when nothing is configured for High Beam, so this is a no-op
            // for every other toggle and for anyone who hasn't set one up.
            var state = State.Secondary;
            if (isPrimary)
            {
                state = State.Primary;

                if (settings.Function == "ShipSpotLightToggle" && EliteData.StatusData.SrvHighBeam)
                {
                    var highBeamAsset = _assets.TryGetValue(State.SrvHighBeam, out var hb) ? hb : null;
                    if (highBeamAsset != null || !string.IsNullOrEmpty(settings.SrvHighBeamTopText) || !string.IsNullOrEmpty(settings.SrvHighBeamBottomText))
                        state = State.SrvHighBeam;
                }
            }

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
                Logger.Instance.LogMessage(TracingLevel.FATAL, "Toggle HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        public Toggle(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Toggle Constructor #1");

                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();

            }
            else
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Toggle Constructor #2");

                settings = payload.Settings.ToObject<PluginSettings>();
                HandleFileNames();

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

            // TODO ???

            //SAAMode = 10,  // Surface Area Analysis scanner (same as Detailed Surface Scanner ???)
                             // Can only be used in supercruise and only functions in analysis mode.
                             // no keybind, needs fire group+trigger

            //<ExplorationSAAExitThirdPerson>
            //	<Primary Device="231D0127" Key="Joy_3" />
            //	<Secondary Device="Keyboard" Key="Key_W">
            //		<Modifier Device="Keyboard" Key="Key_LeftAlt" />
            //		<Modifier Device="Keyboard" Key="Key_RightShift" />
            //	</Secondary>
            //</ExplorationSAAExitThirdPerson>


            switch (settings.Function)
            {
                case "FocusCommsPanel":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].FocusCommsPanel_Buggy);
                    else if (EliteData.StatusData.OnFoot)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.OnFoot].FocusCommsPanel_Humanoid);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].FocusCommsPanel);
                    break;
                case "FocusLeftPanel":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].FocusLeftPanel_Buggy);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].FocusLeftPanel);
                    break;
                case "FocusRadarPanel":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].FocusRadarPanel_Buggy);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].FocusRadarPanel);
                    break;
                case "FocusRightPanel":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].FocusRightPanel_Buggy);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].FocusRightPanel);
                    break;

                case "GalaxyMap":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].GalaxyMapOpen_Buggy);
                    else
                    if (EliteData.StatusData.OnFoot)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.OnFoot].GalaxyMapOpen_Humanoid);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].GalaxyMapOpen);
                    break;
                case "SystemMap":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].SystemMapOpen_Buggy);
                    else
                    if (EliteData.StatusData.OnFoot)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.OnFoot].SystemMapOpen_Humanoid);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].SystemMapOpen);
                    break;

                case "ToggleCargoScoop":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].ToggleCargoScoop_Buggy);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].ToggleCargoScoop);
                    break;
                case "LandingGearToggle":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].LandingGearToggle);
                    break;

                case "ToggleFlightAssist":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].ToggleFlightAssist);
                    break;

                case "ShipSpotLightToggle":
                    if (EliteData.StatusData.InSRV)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].HeadlightsBuggyButton);
                    else
                    if (EliteData.StatusData.OnFoot)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.OnFoot].HumanoidToggleFlashlightButton );
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].ShipSpotLightToggle);
                    break;

                case "NightVisionToggle":
                    if (EliteData.StatusData.OnFoot)
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.OnFoot].HumanoidToggleNightVisionButton);
                    else
                        StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].NightVisionToggle);
                    break;

                case "PlayerHUDModeToggle":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].PlayerHUDModeToggle);
                    break;

                case "DeployHardpointToggle":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].DeployHardpointToggle);
                    break;

                case "Supercruise":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].Supercruise);
                    break;

                case "ToggleButtonUpInput":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Ship].ToggleButtonUpInput);
                    break;

                case "ToggleBuggyTurretButton":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].ToggleBuggyTurretButton);
                    break;

                case "ToggleDriveAssist":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].ToggleDriveAssist);
                    break;

                case "AutoBreakBuggyButton":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.Srv].AutoBreakBuggyButton);
                    break;

                case "HumanoidSwitchToSuitTool":
                    StreamDeckCommon.SendKeypress(Program.Binding[BindingType.OnFoot].HumanoidSwitchToSuitTool);
                    break;

            }

            if (_clickSound != null)
            {
                try
                {
                    AudioPlaybackEngine.Instance.PlaySound(_clickSound);
                }
                catch(Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"PlaySound: {ex}");
                }
            }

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
            HandleFileNames();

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

        private void HandleFileNames()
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
            LoadImage(State.SrvHighBeam, settings.SrvHighBeamImageFilename);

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

            if (string.IsNullOrEmpty(settings.SrvHighBeamTopTextColor)) settings.SrvHighBeamTopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.SrvHighBeamTopTextVerticalPosition)) settings.SrvHighBeamTopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.SrvHighBeamBottomTextColor)) settings.SrvHighBeamBottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.SrvHighBeamBottomTextVerticalPosition)) settings.SrvHighBeamBottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.SrvHighBeamBold)) settings.SrvHighBeamBold = "true";

            Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
        }

    }
}
