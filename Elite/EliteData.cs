using BarRaider.SdTools;
using EliteJournalReader;
using EliteJournalReader.Events;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Elite
{
    public class EliteData
    {

        public static bool UnderAttack = false;
        public static DateTime LastUnderAttackEvent = DateTime.Now;
        public static string FsdTargetName { get; set; }
        public static int RemainingJumpsInRoute { get; set; }

        // During a hyperspace jump the game drops RemainingJumpsInRoute (FSDTarget) several seconds before
        // the FSDJump arrival updates CurrentStarPos. Route maths that mixes the two mid-jump measures
        // from the departure system to a hop that is one too far ahead. So StartJump freezes the counter
        // here and FSDJump/Location release it; EffectiveRemainingJumps is what position-based route
        // calculations should use. The time limit is a safety net for a jump that never completes.
        public static int? RemainingJumpsAtJumpStart { get; set; }
        public static DateTime JumpStartTime { get; set; }

        public static int EffectiveRemainingJumps =>
            RemainingJumpsAtJumpStart.HasValue && (DateTime.UtcNow - JumpStartTime).TotalSeconds < 120
                ? RemainingJumpsAtJumpStart.Value
                : RemainingJumpsInRoute;
        public static int TotalJumpsInRoute { get; set; }

        // The final destination this TotalJumpsInRoute belongs to, so we know whether a
        // re-fired NavRoute event is the SAME route continuing (e.g. after a relaunch / reopening
        // the Galaxy Map) or a genuinely NEW route that should reset the jump total.
        public static string RouteFinalDestination { get; set; }

        // For an approximate current jump range (see RouteAdv's "Jump Range" option). Both come
        // from the Loadout event - UnladenMass is hull+modules only (excludes fuel/cargo), and
        // BaseJumpRange is the game's own "best case" figure (zero cargo, fuel for one jump).
        public static double UnladenMass { get; set; }
        public static double BaseJumpRange { get; set; }

        // Hull health (0.0-1.0) - baseline from Loadout (fires on launch/respawn/module change),
        // refined live by the HullDamage event (fires whenever hull health actually changes).
        public static double HullHealth { get; set; } = 1.0;

        // Max cargo tonnage the current ship can hold, from Loadout - paired with
        // StatusData.Cargo (current tonnage, from Status.json) to get a cargo-full percentage.
        public static int CargoCapacity { get; set; }

        // The game doesn't write out a live "current jump range" anywhere in the journal - the
        // closest it gives us is BaseJumpRange (Loadout's MaxJumpRange: best case, empty cargo,
        // fuel for one jump) and UnladenMass (hull + modules only, from that same event).
        //
        // Preferred: exact calculation from the ship's own FSD stats (see FsdData). Uses live mass
        // (hull + modules + all fuel + cargo) and caps the fuel that can go into one jump. This
        // correctly returns 0 when the main tank is empty - nothing to burn, so no jump, booster
        // bonus included or not.
        //
        // Fallback (FSD not recognised): ratio estimate from the Loadout's MaxJumpRange, scaling it
        // down by how much heavier the ship is right now versus that baseline unladen weight. This
        // is an estimate, not the exact in-game formula (it ignores the small amount of fuel the
        // baseline figure already assumes for one jump), but it tracks fuel burn and cargo weight
        // closely enough for an at-a-glance readout.
        public static double GetEstimatedJumpRangeLy()
        {
            if (FsdData.Known && UnladenMass > 0)
            {
                var fuel = StatusData?.Fuel;
                var fuelMain = fuel?.FuelMain ?? 0;
                var totalMass = UnladenMass + fuelMain + (fuel?.FuelReservoir ?? 0) + (StatusData?.Cargo ?? 0);

                return FsdData.Range(totalMass, fuelMain);
            }

            if (BaseJumpRange <= 0 || UnladenMass <= 0)
            {
                return 0;
            }

            var currentTotalMass = UnladenMass + (StatusData?.Fuel?.FuelMain ?? 0) + (StatusData?.Cargo ?? 0);

            if (currentTotalMass <= 0)
            {
                return 0;
            }

            return BaseJumpRange * (UnladenMass / currentTotalMass);
        }

        public static string StarClass { get; set; }
        public static string StarSystem { get; set; }
        public static SystemPosition CurrentStarPos { get; set; }

        public static List<RouteItem> RouteList = new List<RouteItem>();


        public static int LimpetCount { get; set; }

        // Bumped whenever journal/status/cache data changes, so data-driven buttons can skip
        // redrawing on ticks where nothing they show could have changed.
        private static long _dataVersion;
        public static long DataVersion => System.Threading.Interlocked.Read(ref _dataVersion);
        public static void MarkChanged() => System.Threading.Interlocked.Increment(ref _dataVersion);

        // Cache of planet data per body name, populated from Scan journal events
        public static ConcurrentDictionary<string, (double SurfaceGravity, double PlanetRadius, string Atmosphere, double SurfaceTemperature, string PlanetClass, string TerraformState, bool Landable)> GravityCache
            = new ConcurrentDictionary<string, (double, double, string, double, string, string, bool)>(StringComparer.OrdinalIgnoreCase);

        // Cache of bio/geo signal counts per body name, populated from FSSBodySignals and SAASignalsFound
        public static ConcurrentDictionary<string, (int BiologyCount, int GeologyCount)> SignalCache
            = new ConcurrentDictionary<string, (int, int)>(StringComparer.OrdinalIgnoreCase);

        // ── Exobiology scan state ─────────────────────────────────────────────────
        // Shared across all ExoBiology button instances and written by Program.BackfillExoBiologyState
        // on startup so the button is populated immediately without waiting for the next scan event.
        //
        // ScanCount:  0 = no active scan
        //             1 = after first Log
        //             2 = after Sample
        //             3 = Analyse complete (sequence done, awaiting reset)

        public static string ExoBioGenus              = null;
        public static string ExoBioSpecies            = null;
        public static int    ExoBioScanCount          = 0;

        // Position of scan 1 (Log) — retained through the whole sequence so the button
        // can measure distance from both scan points simultaneously and use the closest.
        public static double ExoBioLogLat             = double.NaN;
        public static double ExoBioLogLon             = double.NaN;

        // Position of scan 2 (Sample) — only populated after the Sample event fires.
        public static double ExoBioSampleLat          = double.NaN;
        public static double ExoBioSampleLon          = double.NaN;

        // Planet radius — shared, same body for both scan points.
        public static double ExoBioSamplePlanetRadius = 0;

        // Body name at the time of the last sample — used to resolve planet radius from GravityCache
        public static string ExoBioSampleBodyName     = null;

        public static void ResetExoBioState()
        {
            ExoBioGenus              = null;
            ExoBioSpecies            = null;
            ExoBioScanCount          = 0;
            ExoBioLogLat             = double.NaN;
            ExoBioLogLon             = double.NaN;
            ExoBioSampleLat          = double.NaN;
            ExoBioSampleLon          = double.NaN;
            ExoBioSamplePlanetRadius = 0;
            ExoBioSampleBodyName     = null;
        }

        public class Status
        {
            public bool Docked { get; set; }
            public bool Landed { get; set; }
            public bool LandingGearDown { get; set; }
            public bool ShieldsUp { get; set; }
            public bool Supercruise { get; set; }
            public bool FlightAssistOff { get; set; }
            public bool HardpointsDeployed { get; set; }
            public bool InWing { get; set; }
            public bool LightsOn { get; set; }
            public bool CargoScoopDeployed { get; set; }
            public bool SilentRunning { get; set; }
            public bool ScoopingFuel { get; set; }
            public bool SrvHandbrake { get; set; }
            public bool SrvTurret { get; set; }
            public bool SrvUnderShip { get; set; }
            public bool SrvDriveAssist { get; set; }
            public bool FsdMassLocked { get; set; }
            public bool FsdCharging { get; set; }
            public bool FsdCooldown { get; set; }
            public bool LowFuel { get; set; }
            public bool Overheating { get; set; }
            public bool HasLatLong { get; set; }
            public bool IsInDanger { get; set; }
            public bool BeingInterdicted { get; set; }
            public bool InMainShip { get; set; }
            public bool InFighter { get; set; }
            public bool InSRV { get; set; }
            public bool HudInAnalysisMode { get; set; }
            public bool NightVision { get; set; }
            public bool AltitudeFromAverageRadius { get; set; }
            public bool FsdJump { get; set; }
            public bool SrvHighBeam { get; set; }

            public StatusFuel Fuel { get; set; } = new StatusFuel();

            public double FuelCapacity { get; set; }

            public double Cargo { get; set; }
            public string LegalState { get; set; }
            public double JumpRange { get; set; }

            public int Firegroup { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public double Altitude { get; set; }
            public double Heading { get; set; }
            public string BodyName { get; set; }
            public double PlanetRadius { get; set; }
            public StatusGuiFocus GuiFocus { get; set; }

            public int[] Pips { get; set; } = new int[3];

            public bool OnFoot { get; set; }
            public bool InTaxi { get; set; }
            public bool InMulticrew { get; set; }
            public bool OnFootInStation { get; set; }
            public bool OnFootOnPlanet { get; set; }
            public bool AimDownSight { get; set; }
            public bool LowOxygen { get; set; }
            public bool LowHealth { get; set; }
            public bool Cold { get; set; }
            public bool Hot { get; set; }
            public bool VeryCold { get; set; }
            public bool VeryHot { get; set; }
            public bool GlideMode { get; set; }
            public bool OnFootInHangar { get; set; }
            public bool OnFootSocialSpace { get; set; }
            public bool OnFootExterior { get; set; }
            public bool BreathableAtmosphere { get; set; }
            public bool TelepresenceMulticrew { get; set; }
            public bool PhysicalMulticrew { get; set; }
            public bool Fsdhyperdrivecharging { get; set; }
            public bool SuperCruiseOvercharge { get; set; }
            public bool SuperCruiseAssist { get; set; }
            public string SelectedWeapon { get; set; }
            public double Temperature { get; set; }
            public string DestinationName { get; set; }

            // Numeric on-foot suit/environment readings from status.json
            // Oxygen and Health are 0.0–1.0 (multiply by 100 for %)
            // Gravity is live g-force at current position
            public double Oxygen { get; set; }
            public double Health { get; set; }
            public double Gravity { get; set; }
        }

        public static Status StatusData = new Status();

        // ── Route progress cache ────────────────────────────────────────────────
        // Survives a game/plugin relaunch so the RouteAdv progress % stays correct even
        // though the game only re-reports the REMAINING route, not the original total.
        private static bool _routeCacheLoaded = false;

        private static readonly string RouteCacheFilePath =
            Path.Combine(Directory.GetCurrentDirectory(), "RouteProgressCache.json");

        private class RouteProgressCache
        {
            public string FinalDestination { get; set; }
            public int TotalJumps { get; set; }
        }

        private static void LoadRouteProgressCacheIfNeeded()
        {
            if (_routeCacheLoaded)
            {
                return;
            }

            _routeCacheLoaded = true;

            try
            {
                if (File.Exists(RouteCacheFilePath))
                {
                    var json = File.ReadAllText(RouteCacheFilePath);
                    var cache = JsonConvert.DeserializeObject<RouteProgressCache>(json);

                    if (cache != null)
                    {
                        RouteFinalDestination = cache.FinalDestination;
                        TotalJumpsInRoute = cache.TotalJumps;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "EliteData LoadRouteProgressCache " + ex);
            }
        }

        private static void SaveRouteProgressCache()
        {
            try
            {
                var cache = new RouteProgressCache
                {
                    FinalDestination = RouteFinalDestination,
                    TotalJumps = TotalJumpsInRoute
                };

                File.WriteAllText(RouteCacheFilePath, JsonConvert.SerializeObject(cache));
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "EliteData SaveRouteProgressCache " + ex);
            }
        }

        // Set by NavRouteClear: the next route that loads must supply the next system itself, because
        // the game only writes FSDTarget when the target CHANGES - re-plotting toward the same next
        // system stays silent and RemainingJumpsInRoute would otherwise stay 0.
        private static bool _awaitingRouteAfterClear;
        private static DateTime _lastRouteTimestamp = DateTime.MinValue;
        // NavRoute.json can briefly still hold the old route after a clear; ignore it until it changes.
        private static DateTime? _staleRouteTimestamp;

        /// <summary>Raised when a route loaded right after a clear, so UI can switch back to its destination view.</summary>
        public static event Action RouteReplotted;

        public static void HandleNavRouteEvents(object sender, NavRouteEvent.NavRouteEventArgs info)
        {
            LoadRouteProgressCacheIfNeeded();

            if (_awaitingRouteAfterClear && info?.Route != null && info.Route.Length >= 2
                && _staleRouteTimestamp.HasValue && info.Timestamp == _staleRouteTimestamp.Value)
            {
                return; // old content still in the file
            }

            if (info?.Route == null || info.Route.Length < 2)
            {
                // Empty route (cleared, or the file caught mid-write): show no route, but keep the
                // remembered total so a re-plot of the same route continues its progress.
                RouteList = new List<RouteItem>();
            }
            else
            {
                _lastRouteTimestamp = info.Timestamp;
                RouteList = info.Route.Select(
                    x => new RouteItem
                    {
                        StarClass = x.StarClass,
                        StarPos = x.StarPos,
                        StarSystem = x.StarSystem,
                        SystemAddress = x.SystemAddress,
                    }).Skip(1).ToList();

                var newFinalDestination = RouteList.Count > 0
                    ? RouteList[RouteList.Count - 1].SystemAddress.ToString()
                    : null;

                if (newFinalDestination != RouteFinalDestination || RouteList.Count > TotalJumpsInRoute)
                {
                    // Genuinely new route (different final destination, or longer than the route we were
                    // remembering, so it cannot be a continuation) - reset the jump total
                    RouteFinalDestination = newFinalDestination;
                    TotalJumpsInRoute = RouteList.Count;
                    SaveRouteProgressCache();
                }
                // else: the SAME destination re-fired (relaunch, reopening the Galaxy Map, etc.)
                // - keep whatever TotalJumpsInRoute we already have (loaded from cache or in memory).

                if (_awaitingRouteAfterClear)
                {
                    _awaitingRouteAfterClear = false;
                    _staleRouteTimestamp = null;

                    // Next system = the one after the system we're in, or the first hop if the route
                    // starts elsewhere. Route[0] is the origin, so hop i is Route[i + 1].
                    var idx = Array.FindIndex(info.Route, r => r.StarSystem == StarSystem);
                    var nextIdx = idx >= 0 ? idx + 1 : 1;

                    if (nextIdx < info.Route.Length)
                    {
                        var next = info.Route[nextIdx];
                        FsdTargetName = next.StarSystem;
                        StarClass = next.StarClass;
                        RemainingJumpsInRoute = info.Route.Length - nextIdx;
                        RemainingJumpsAtJumpStart = null;
                    }

                    RouteReplotted?.Invoke();
                }
            }
            MarkChanged();
        }

        public static void HandleCargoEvents(object sender, CargoEvent.CargoEventArgs evt)
        {
            if (evt?.Inventory != null && evt?.Vessel == "Ship")
            {
                EliteData.LimpetCount =
                  evt.Inventory.Where(x => x.Name.ToLower().Contains("drones")).Sum(x => x.Count);
            }
        }

        public static void HandleStatusEvents(object sender, StatusFileEvent evt)
        {
            try { HandleStatusEventsCore(sender, evt); }
            finally { MarkChanged(); }
        }

        private static void HandleStatusEventsCore(object sender, StatusFileEvent evt)
        {
            StatusData.ShieldsUp = (evt.Flags & StatusFlags.ShieldsUp) != 0;
            StatusData.FlightAssistOff = (evt.Flags & StatusFlags.FlightAssistOff) != 0;
            StatusData.InWing = (evt.Flags & StatusFlags.InWing) != 0;
            StatusData.LightsOn = (evt.Flags & StatusFlags.LightsOn) != 0;
            StatusData.NightVision = (evt.Flags & StatusFlags.NightVision) != 0;
            StatusData.AltitudeFromAverageRadius = (evt.Flags & StatusFlags.AltitudeFromAverageRadius) != 0;
            StatusData.LowFuel = (evt.Flags & StatusFlags.LowFuel) != 0;
            StatusData.Overheating = (evt.Flags & StatusFlags.Overheating) != 0;
            StatusData.HasLatLong = (evt.Flags & StatusFlags.HasLatLong) != 0;
            StatusData.InMainShip = (evt.Flags & StatusFlags.InMainShip) != 0;
            StatusData.InFighter = (evt.Flags & StatusFlags.InFighter) != 0;
            StatusData.InSRV = (evt.Flags & StatusFlags.InSRV) != 0;
            StatusData.SrvDriveAssist = (evt.Flags & StatusFlags.SrvDriveAssist) != 0 && StatusData.InSRV;
            StatusData.SrvUnderShip = (evt.Flags & StatusFlags.SrvUnderShip) != 0 && StatusData.InSRV;
            StatusData.SrvTurret = (evt.Flags & StatusFlags.SrvTurret) != 0 && StatusData.InSRV;
            StatusData.SrvHandbrake = (evt.Flags & StatusFlags.SrvHandbrake) != 0 && StatusData.InSRV;
            StatusData.SrvHighBeam = (evt.Flags & StatusFlags.SrvHighBeam) != 0 && StatusData.InSRV;

            StatusData.Docked = (evt.Flags & StatusFlags.Docked) != 0;
            StatusData.Landed = (evt.Flags & StatusFlags.Landed) != 0;
            StatusData.LandingGearDown = (evt.Flags & StatusFlags.LandingGearDown) != 0;
            StatusData.CargoScoopDeployed = (evt.Flags & StatusFlags.CargoScoopDeployed) != 0;
            StatusData.SilentRunning = (evt.Flags & StatusFlags.SilentRunning) != 0;
            StatusData.ScoopingFuel = (evt.Flags & StatusFlags.ScoopingFuel) != 0;
            StatusData.IsInDanger = (evt.Flags & StatusFlags.IsInDanger) != 0;
            StatusData.BeingInterdicted = (evt.Flags & StatusFlags.BeingInterdicted) != 0;
            StatusData.HudInAnalysisMode = (evt.Flags & StatusFlags.HudInAnalysisMode) != 0;

            StatusData.FsdMassLocked = (evt.Flags & StatusFlags.FsdMassLocked) != 0;
            StatusData.FsdCharging = (evt.Flags & StatusFlags.FsdCharging) != 0;
            StatusData.FsdCooldown = (evt.Flags & StatusFlags.FsdCooldown) != 0;

            StatusData.Supercruise = (evt.Flags & StatusFlags.Supercruise) != 0;
            StatusData.FsdJump = (evt.Flags & StatusFlags.FsdJump) != 0;
            StatusData.HardpointsDeployed = (evt.Flags & StatusFlags.HardpointsDeployed) != 0 && !StatusData.Supercruise && !StatusData.FsdJump;

            StatusData.Fuel = evt.Fuel ?? new StatusFuel();

            StatusData.Cargo = evt.Cargo;

            StatusData.LegalState = evt.LegalState.ToString();

            StatusData.Firegroup = evt.Firegroup;
            StatusData.GuiFocus = evt.GuiFocus;

            StatusData.Latitude = evt.Latitude;
            StatusData.Longitude = evt.Longitude;
            StatusData.Altitude = evt.Altitude;
            StatusData.Heading = evt.Heading;
            StatusData.BodyName = evt.BodyName;
            StatusData.PlanetRadius = evt.PlanetRadius;

            StatusData.Pips[0] = evt.Pips.System;
            StatusData.Pips[1] = evt.Pips.Engine;
            StatusData.Pips[2] = evt.Pips.Weapons;

            StatusData.OnFoot = (evt.Flags2 & MoreStatusFlags.OnFoot) != 0;
            StatusData.InTaxi = (evt.Flags2 & MoreStatusFlags.InTaxi) != 0;
            StatusData.InMulticrew = (evt.Flags2 & MoreStatusFlags.InMulticrew) != 0;
            StatusData.OnFootInStation = (evt.Flags2 & MoreStatusFlags.OnFootInStation) != 0;
            StatusData.OnFootOnPlanet = (evt.Flags2 & MoreStatusFlags.OnFootOnPlanet) != 0;
            StatusData.AimDownSight = (evt.Flags2 & MoreStatusFlags.AimDownSight) != 0;
            StatusData.LowOxygen = (evt.Flags2 & MoreStatusFlags.LowOxygen) != 0;
            StatusData.LowHealth = (evt.Flags2 & MoreStatusFlags.LowHealth) != 0;
            StatusData.Cold = (evt.Flags2 & MoreStatusFlags.Cold) != 0;
            StatusData.Hot = (evt.Flags2 & MoreStatusFlags.Hot) != 0;
            StatusData.VeryCold = (evt.Flags2 & MoreStatusFlags.VeryCold) != 0;
            StatusData.VeryHot = (evt.Flags2 & MoreStatusFlags.VeryHot) != 0;

            StatusData.GlideMode = (evt.Flags2 & MoreStatusFlags.GlideMode) != 0;
            StatusData.OnFootInHangar = (evt.Flags2 & MoreStatusFlags.OnFootInHangar) != 0;
            StatusData.OnFootSocialSpace = (evt.Flags2 & MoreStatusFlags.OnFootInSocialSpace) != 0;
            StatusData.OnFootExterior = (evt.Flags2 & MoreStatusFlags.OnFootExterior) != 0;
            StatusData.BreathableAtmosphere = (evt.Flags2 & MoreStatusFlags.BreathableAtmosphere) != 0;

            StatusData.TelepresenceMulticrew = (evt.Flags2 & MoreStatusFlags.TelepresenceMulticrew) != 0;
            StatusData.PhysicalMulticrew = (evt.Flags2 & MoreStatusFlags.PhysicalMulticrew) != 0;

            StatusData.Fsdhyperdrivecharging = (evt.Flags2 & MoreStatusFlags.FsdHyperdriveCharging) != 0;
            StatusData.SuperCruiseOvercharge = (evt.Flags2 & MoreStatusFlags.SuperCruiseOvercharge) != 0;
            StatusData.SuperCruiseAssist = (evt.Flags2 & MoreStatusFlags.SuperCruiseAssist) != 0;
            StatusData.SelectedWeapon = evt.SelectedWeapon;
            StatusData.Temperature = evt.Temperature;
            StatusData.DestinationName = evt.Destination?.Name ?? string.Empty;
            StatusData.Oxygen = evt.Oxygen;
            StatusData.Health = evt.Health;
            StatusData.Gravity = evt.Gravity;
        }


        public static void HandleEliteEvents(object sender, MessageReceivedEventArgs args)
        {
            try { HandleEliteEventsCore(sender, args); }
            finally { MarkChanged(); }
        }

        private static void HandleEliteEventsCore(object sender, MessageReceivedEventArgs args)
        {
            var e = args.EventArgs;
                        var evt = ((JournalEventArgs)e).OriginalEvent.Value<string>("event");

            if (string.IsNullOrWhiteSpace(evt))
            {
                return;
            }
            if (evt == "FSSBodySignals" || evt == "SAASignalsFound")
                Logger.Instance.LogMessage(TracingLevel.INFO, $"JournalEvent: {evt}");
            switch (evt)
            {
                case "Location":
                    //When written: at startup, or when being resurrected at a station

                    var locationInfo = (LocationEvent.LocationEventArgs)e;

                    EliteData.StarSystem = locationInfo.StarSystem;
                    EliteData.RemainingJumpsAtJumpStart = null;
                    EliteData.CurrentStarPos = locationInfo.StarPos;
                    break;

                case "ApproachBody":
                    //    When written: when in Supercruise, and distance from planet drops to within the 'Orbital Cruise' zone
                    var approachBodyInfo = (ApproachBodyEvent.ApproachBodyEventArgs)e;

                    EliteData.StarSystem = approachBodyInfo.StarSystem;
                    break;

                case "LeaveBody":
                    //When written: when flying away from a planet, and distance increases above the 'Orbital Cruise' altitude
                    var leaveBodyInfo = (LeaveBodyEvent.LeaveBodyEventArgs)e;

                    EliteData.StarSystem = leaveBodyInfo.StarSystem;
                    break;

                case "Docked":
                    //    When written: when landing at landing pad in a space station, outpost, or surface settlement
                    var dockedInfo = (DockedEvent.DockedEventArgs)e;

                    EliteData.StarSystem = dockedInfo.StarSystem;
                    break;

                case "Loadout":
                    //When written: at startup, when loading from main menu, when switching ships,
                    //or after changing the ship in Outfitting
                    var loadoutInfo = (LoadoutEvent.LoadoutEventArgs)e;

                    EliteData.UnladenMass = loadoutInfo.UnladenMass;
                    EliteData.HullHealth = loadoutInfo.HullHealth;
                    EliteData.CargoCapacity = loadoutInfo.CargoCapacity;
                    StatusData.FuelCapacity = loadoutInfo.FuelCapacity?.Main ?? StatusData.FuelCapacity;

                    if (loadoutInfo.MaxJumpRange > 0)
                    {
                        EliteData.BaseJumpRange = loadoutInfo.MaxJumpRange;
                    }

                    {
                        var fsdModule = loadoutInfo.Modules?.FirstOrDefault(m => m.Item != null && m.Item.StartsWith("int_hyperdrive", StringComparison.OrdinalIgnoreCase));
                        var boosterModule = loadoutInfo.Modules?.FirstOrDefault(m => m.Item != null && m.Item.StartsWith("int_guardianfsdbooster", StringComparison.OrdinalIgnoreCase));
                        var mods = fsdModule?.Engineering?.Modifiers;

                        FsdData.Set(fsdModule?.Item,
                            mods?.FirstOrDefault(x => x.Label == ModuleAttribute.FSDOptimalMass)?.Value,
                            mods?.FirstOrDefault(x => x.Label == ModuleAttribute.MaxFuelPerJump)?.Value,
                            boosterModule?.Item);
                    }

                    break;

                case "FSDJump":
                    //When written: when jumping from one star system to another
                    var fsdJumpInfo = (FSDJumpEvent.FSDJumpEventArgs)e;

                    EliteData.StarSystem = fsdJumpInfo.StarSystem;
                    LoadRouteProgressCacheIfNeeded();
                    if (RouteFinalDestination != null && fsdJumpInfo.SystemAddress.ToString() == RouteFinalDestination)
                    {
                        TotalJumpsInRoute = 0;
                        RouteFinalDestination = null;
                        SaveRouteProgressCache();
                    }
                    EliteData.RemainingJumpsAtJumpStart = null;
                    EliteData.CurrentStarPos = fsdJumpInfo.StarPos;
                    break;

                case "HullDamage":
                    //When written: whenever hull health changes (combat damage, repair, etc.)
                    var hullDamageInfo = (HullDamageEvent.HullDamageEventArgs)e;

                    EliteData.HullHealth = hullDamageInfo.Health;
                    break;

                case "CarrierJump":

                    var carrierJumpInfo = (CarrierJumpEvent.CarrierJumpEventArgs)e;

                    EliteData.StarSystem = carrierJumpInfo.StarSystem;
                    break;

                case "SupercruiseExit":
                    //When written: leaving supercruise for normal space
                    var supercruiseExitInfo = (SupercruiseExitEvent.SupercruiseExitEventArgs)e;

                    EliteData.StarSystem = supercruiseExitInfo.StarSystem;
                    break;

                case "StartJump":
                    //When written: when a jump begins (hyperspace or supercruise entry)
                    if (((StartJumpEvent.StartJumpEventArgs)e).JumpType == JumpType.Hyperspace)
                    {
                        EliteData.RemainingJumpsAtJumpStart = EliteData.RemainingJumpsInRoute;
                        EliteData.JumpStartTime = DateTime.UtcNow;
                    }
                    break;

                case "FSDTarget":
                    //When written: when selecting a star system to jump to
                    var fsdTargetInfo = (FSDTargetEvent.FSDTargetEventArgs)e;

                    EliteData.FsdTargetName = fsdTargetInfo.Name;

                    EliteData.RemainingJumpsInRoute = fsdTargetInfo.RemainingJumpsInRoute;

                    LoadRouteProgressCacheIfNeeded();
                    if (TotalJumpsInRoute < fsdTargetInfo.RemainingJumpsInRoute)
                    {
                        TotalJumpsInRoute = fsdTargetInfo.RemainingJumpsInRoute;
                        SaveRouteProgressCache();
                    }

                    // Deliberately NOT judging here whether this target is on the tracked route: the game
                    // writes FSDTarget before NavRoute.json is loaded, so that would misread a re-plot.
                    // Every new target also writes a route file (>= 2 systems), and HandleNavRouteEvents
                    // decides new trip vs same trip by comparing final destinations.

                    EliteData.StarClass = fsdTargetInfo.StarClass;

                    break;

                case "UnderAttack":
                    //    When written: when under fire(same time as the Under Attack voice message)

                    var underAttackInfo = (UnderAttackEvent.UnderAttackEventArgs)e;

                    if (underAttackInfo.Target == "You")
                    {
                        EliteData.UnderAttack = true;
                        EliteData.LastUnderAttackEvent = DateTime.Now;
                    }

                    break;

                case "Cargo":

                    //var cargoInfo = (CargoEvent.CargoEventArgs)e;
                    /*
                    if (cargoInfo.Vessel == "Ship")
                    {
                        if (cargoInfo.Inventory == null)
                        {
                            cargoInfo = Program.JournalWatcher.ReadCargoJson();
                        }

                        if (cargoInfo.Inventory != null)
                        {
                            EliteData.LimpetCount =
                              cargoInfo.Inventory.Where(x => x.Name.ToLower().Contains("drones")).Sum(x => x.Count);
                        }
                    }
                    */
                    break;

                case "Died":

                    //var diedInfo = (DiedEvent.DiedEventArgs)e;

                    EliteData.LimpetCount = 0;

                    break;

                case "NavRouteClear":

                    EliteData.RouteList = new List<RouteItem>();
                    EliteData.RemainingJumpsInRoute = 0;
                    EliteData.RemainingJumpsAtJumpStart = null;
                    // A clear starts a new trip: restart progress so re-plotting to the same final
                    // destination doesn't count the old hops as done.
                    LoadRouteProgressCacheIfNeeded();
                    TotalJumpsInRoute = 0;
                    RouteFinalDestination = null;
                    SaveRouteProgressCache();
                    // The next route to load supplies the next system (game stays silent if unchanged).
                    _staleRouteTimestamp = _lastRouteTimestamp == DateTime.MinValue ? (DateTime?)null : _lastRouteTimestamp;
                    _awaitingRouteAfterClear = true;
                    break;

                case "Scan":
                    // Cache planet data for gravity, planet info, and nav target buttons
                    var scanEvent = ((JournalEventArgs)e).OriginalEvent;
                    var bodyName = scanEvent.Value<string>("BodyName");
                    var surfaceGravity = scanEvent.Value<double?>("SurfaceGravity");
                    var planetRadius = scanEvent.Value<double?>("Radius");
                    var atmosphere = scanEvent.Value<string>("Atmosphere") ?? scanEvent.Value<string>("AtmosphereType") ?? "";
                    var surfaceTemperature = scanEvent.Value<double?>("SurfaceTemperature") ?? 0;
                    var planetClass = scanEvent.Value<string>("PlanetClass") ?? "";
                    var terraformState = scanEvent.Value<string>("TerraformState") ?? "";
                    var landable = scanEvent.Value<bool?>("Landable") ?? false;

                    if (!string.IsNullOrEmpty(bodyName) && surfaceGravity.HasValue && planetRadius.HasValue && surfaceGravity.Value > 0)
                    {
                        // SurfaceGravity in journal is in m/s², divide by 9.81 to get g
                        EliteData.GravityCache[bodyName] = (surfaceGravity.Value / 9.81, planetRadius.Value, atmosphere, surfaceTemperature, planetClass, terraformState, landable);
                    }
                    break;

                case "FSSBodySignals":
                    {
                        var fssScan = ((JournalEventArgs)e).OriginalEvent;
                        var fssBody = fssScan.Value<string>("BodyName");
                        var signals = fssScan["Signals"];
                        if (!string.IsNullOrEmpty(fssBody) && signals != null)
                        {
                            EliteData.SignalCache.TryGetValue(fssBody, out var existing);
                            int bio = existing.BiologyCount, geo = existing.GeologyCount;
                            foreach (var sig in signals)
                            {
                                var sigType = sig.Value<string>("Type") ?? "";
                                var sigCount = sig.Value<int>("Count");
                                if (sigType.Contains("Biological")) bio = sigCount;
                                else if (sigType.Contains("Geological")) geo = sigCount;
                            }
                            EliteData.SignalCache[fssBody] = (bio, geo);
                        }
                        break;
                    }

                case "SAASignalsFound":
                    {
                        var saaScan = ((JournalEventArgs)e).OriginalEvent;
                        var saaBody = saaScan.Value<string>("BodyName");
                        var saaSignals = saaScan["Signals"];
                        if (!string.IsNullOrEmpty(saaBody) && saaSignals != null)
                        {
                            EliteData.SignalCache.TryGetValue(saaBody, out var existing);
                            int bio = existing.BiologyCount, geo = existing.GeologyCount;
                            foreach (var sig in saaSignals)
                            {
                                var sigType = sig.Value<string>("Type") ?? "";
                                var sigCount = sig.Value<int>("Count");
                                if (sigType.Contains("Biological")) bio = sigCount;
                                else if (sigType.Contains("Geological")) geo = sigCount;
                            }
                            EliteData.SignalCache[saaBody] = (bio, geo);
                        }
                        break;
                    }

            }
        }

    }
}
