using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Aircraft across a time jump. The game cannot run ahead, so the campaign's rules fly the air through the jump:
/// <list type="bullet">
/// <item>Before it, each aircraft in the air in the game is reported to the rules, with its waypoints, whether it is
/// ordered home, its fuel, its loadout, its radar, sonar and weapons settings, and its damage. The rules fly it on as part
/// of a flight with a standing task, through its waypoints in order, and relieve it when it turns for home.</item>
/// <item>The mod keeps the rest of what the game knows of it: see Kept.</item>
/// <item>After it, every aircraft lands on its base or carrier at once, with the call the game makes at the end of a Task
/// Force mission. Then each aircraft the rules have in the air is taken off its base's deck and put in the air where the
/// rules have it, with its fuel, loadout, settings and damage, flying its task. One that was in the air before the jump
/// takes back all the mod kept of it. One on a strike is given its target and weapons free: see Attack.</item>
/// </list>
/// </summary>
static class AirJump
{
    /// <summary>The height in the game's units of a height in feet, as the game reads mission files.</summary>
    internal const double UnityPerFoot = 0.004535709973424673;

    /// <summary>Half the side of the square a flight on station flies round, in km. A modelling choice: about the size of a
    /// patrol box, and small for a helicopter, which works close in.</summary>
    const double BoxKm = 15, HelicopterBoxKm = 5;

    /// <summary>Laps of its box a flight on station is given. More than its fuel allows: the game sends it home at bingo
    /// fuel.</summary>
    const int Laps = 8;

    /// <summary>
    /// What the game knew of an aircraft in the air as a jump began, for the aircraft that takes its place after it:
    /// <list type="bullet">
    /// <item>The state of each of its systems, as the game writes it to a save: rounds left on each pylon, gun and chaff
    /// and flare dispenser, each sensor and jammer on or off, and each system's damage.</item>
    /// <item>Its waypoints, with each one's own orders, and any loop on the last.</item>
    /// <item>Its speed order, the height ordered, its current order and that order's target.</item>
    /// <item>Its name and callsign, and its home base.</item>
    /// </list>
    /// </summary>
    sealed class Kept
    {
        public ObjectBase Old, New, Home;
        public List<WaypointData> Waypoints;
        /// <summary>For each waypoint, whether it is a fixed point the rules fly through; one relative to a unit or a
        /// patrol zone is not.</summary>
        public List<bool> Fixed;
        public SpeedRequest Speed;
        public float DesiredAltitude, Height;
        public global::SeaPower.Order.Type Order;
        public ObjectBase Target;
        public string Name, ObjectName, ShortName, Identifier;
        public bool NameOverride;
        public int CallsignIndex, CallsignNumber;
        public Bomb.SonobuoyDeployState Sonobuoys;
        public int SystemCount;
    }

    /// <summary>A "Ready" (alert/standby) aircraft task snapshotted from a flight deck before LandAll().</summary>
    sealed class KeptReady
    {
        public ObjectBase Host;
        public string VehicleName, LoadoutName, SquadronName;
        public int Count, CallsignIndex;
        public FlightDeckTask.MissionType MissionType;
        public string PatrolZoneId;
        public List<GeoPosition> Waypoints;
        public double RemainingSeconds;
    }

    static readonly List<KeptReady> keptReady = new List<KeptReady>();

    /// <summary>The aircraft kept in the last jump, by the number reported to the rules.</summary>
    static readonly List<Kept> kept = new List<Kept>();
    /// <summary>The systems' state of each aircraft kept, in the game's own save format, held in memory.</summary>
    static IniHandler systems;
    const string SystemsFile = "SacredDefenceTimeJump";

    /// <summary>Whether an object is an aircraft or helicopter in flight.</summary>
    static bool Flying(ObjectBase o) => o is Aircraft { _isInFlight: true } || o is Helicopter { _isInFlight: true };

    /// <summary>The share of a full load of fuel an aircraft has left: its range left over its full range, which is how the
    /// game keeps fuel.</summary>
    internal static double Fuel(ObjectBase o) =>
        o._obp._maxRangeInKm > 0 ? Math.Clamp(o.RangeInKm.Value / o._obp._maxRangeInKm, 0, 1) : 0.5;

    /// <summary>Gives an aircraft a share of a full load of fuel, as range left.</summary>
    internal static void SetFuel(ObjectBase o, double share)
    {
        if (o._obp._maxRangeInKm > 0) o.RangeInKm.Value = (float)(Math.Clamp(share, 0.05, 1) * o._obp._maxRangeInKm);
    }

    /// <summary>The jump command's words for each side's aircraft in the air: see Commands' "jump".</summary>
    internal static List<string> Report(BattlePlan plan)
    {
        kept.Clear();
        systems = new IniHandler(SystemsFile);
        var parts = new List<string>();
        var liveByObj = new Dictionary<ObjectBase, int>();
        foreach (var (id, _, u) in BattleWatcher.LiveUnits()) liveByObj[u] = id;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllObjects.ToList())
        {
            if (o == null || o.IsDestroyed || o._obp == null || o._geoPosition == null || !Flying(o)) continue;
            int side = o._taskforce == Globals._playerTaskforce ? 1 : o._taskforce == Globals._enemyTaskforce ? 2 : 0;
            if (side == 0) continue;
            var k = Keep(o);
            int idx = kept.Count;
            var (x, y) = plan.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
            var points = k.Waypoints.Where((w, i) => k.Fixed[i]).Select(w => plan.KmOf(w._geoposition._latitude, w._geoposition._longitude)).ToList();
            var (gx, gy) = points.Count > 0 ? points[^1] : (double.NaN, double.NaN);
            string before = string.Join(";", points.Take(points.Count - 1).Select(p => FormattableString.Invariant($"{p.x:0.##};{p.y:0.##}")));
            string loadout = Uri.EscapeDataString(o._obp._loadoutVariant ?? "");
            int home = k.Order == global::SeaPower.Order.Type.ReturnToBase ? 1 : 0;
            parts.Add(FormattableString.Invariant($"a{side}:{o._obp._objectIniName}:{x:0.##}:{y:0.##}:{gx:0.##}:{gy:0.##}:{Fuel(o):0.###}:{loadout}:{Settings(o)}:{o._ciwsDamageTaken:0.###}:{idx}:{home}:{before}"));
            if (o._homeBase != null && liveByObj.TryGetValue(o._homeBase, out int homeId))
                parts.Add($"ah{idx}:{homeId}");
            // Report carrier/ship-relative waypoint anchor so CAP/ASW tracks its moving ship across the jump.
            var rel = k.Waypoints.FirstOrDefault(w => w._isRelative && w._parentObject != null && !w._parentObject.IsDestroyed && w._parentObject._geoPosition != null);
            if (rel != null && liveByObj.TryGetValue(rel._parentObject, out int anchorId))
            {
                var (px, py) = plan.KmOf(rel._parentObject._geoPosition._latitude, rel._parentObject._geoPosition._longitude);
                var (wx, wy) = rel._geoposition != null ? plan.KmOf(rel._geoposition._latitude, rel._geoposition._longitude) : (px, py);
                parts.Add(FormattableString.Invariant($"aa{idx}:{anchorId}:{wx - px:0.##}:{wy - py:0.##}"));
            }
            kept.Add(k);
        }
        return parts;
    }

    /// <summary>Keeps what the game knows of an aircraft: see Kept.</summary>
    static Kept Keep(ObjectBase o)
    {
        var k = new Kept
        {
            Old = o, Home = o._homeBase, Waypoints = new List<WaypointData>(), Fixed = new List<bool>(),
            Speed = o.Speed.Request, DesiredAltitude = o.DesiredAltitude.Value, Height = (float)o._geoPosition._height,
            Order = o.CurrentOrder.Value?.OrderType ?? global::SeaPower.Order.Type.None, Target = o.CurrentOrder.Value?.TargetUnit,
            Name = o.Name.Value, ObjectName = o._obp._objectName, ShortName = o._obp._shortName, Identifier = o._obp._aircraftIdentifier,
            NameOverride = o._obp._nameOverride, CallsignIndex = o._obp._callsignIndex, CallsignNumber = o._obp._callsignNumber,
            Sonobuoys = o.SonoDeployState.Value, SystemCount = o._obp._systems.Count,
        };
        try
        {
            foreach (var w in o.ExportWaypoints())
            {
                k.Waypoints.Add(w);
                k.Fixed.Add(ShipOrders.IsFixed(w));
            }
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not keep the waypoints of {o.name}: {e.Message}"); }
        try
        {
            var list = o._obp._systems;
            for (int i = 0; i < list.Count; i++) list[i].SaveStateToFile(systems, $"Aircraft{kept.Count}System{i}");
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not keep the systems of {o.name}: {e.Message}"); }
        return k;
    }

    /// <summary>Gives the aircraft that takes the place of a kept one all that was kept of it, but for its waypoints and its
    /// order, which Fly and Orders give.</summary>
    static void Restore(Kept k, int index, ObjectBase made)
    {
        try
        {
            var list = made._obp._systems;
            if (list.Count == k.SystemCount)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    string section = $"Aircraft{index}System{i}";
                    if (systems.doesSectionExist(section)) list[i].LoadStateFromFile(systems, section);
                }
                made.UpdateAmmoCount();
                made._currentLoadoutCapabilities = made.GetLoadoutCapabilities();
            }
            else Entry.Log.LogWarning($"{made.name} has {list.Count} systems where the one it replaces had {k.SystemCount}: its stores are full.");
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not give {made.name} its systems' state: {e.Message}"); }
        try
        {
            (made._obp._objectName, made._obp._shortName, made._obp._nameOverride) = (k.ObjectName, k.ShortName, k.NameOverride);
            (made._obp._aircraftIdentifier, made._obp._callsignIndex, made._obp._callsignNumber) = (k.Identifier, k.CallsignIndex, k.CallsignNumber);
            if (!string.IsNullOrEmpty(k.Name)) made.setName(k.Name);
            made.SonoDeployState.Value = k.Sonobuoys;
            made._desiredAltitudeToSet = k.DesiredAltitude;
            made.DesiredAltitude.Value = k.DesiredAltitude;
            if (k.Speed.Kind != SpeedKind.None) made.SetSpeedCommand(in k.Speed);
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not give {made.name} its name, height and speed: {e.Message}"); }
    }

    /// <summary>An aircraft's settings as the player or the game left them, as four digits: air search radar on (1) or off
    /// (0), surface search radar on or off, active sonar on or off, and its weapons status as the game numbers it.</summary>
    static string Settings(ObjectBase o) =>
        $"{(o.IsAirSearchRadarsOn.Value ? 1 : 0)}{(o.IsSurfaceSearchRadarsOn.Value ? 1 : 0)}{(o.IsActiveSonarsOn.Value ? 1 : 0)}{(int)o.WeaponState.Value}";

    /// <summary>Gives an aircraft the settings Settings coded, with the game's own switches.</summary>
    static void Apply(ObjectBase o, string code)
    {
        if (code == null || code.Length < 4 || !code.All(char.IsDigit)) return;
        try
        {
            if (code[0] == '1') o.EnableRadars(RadarParameters.Role.Air); else o.DisableRadars(RadarParameters.Role.Air);
            if (code[1] == '1') o.EnableRadars(RadarParameters.Role.Surface); else o.DisableRadars(RadarParameters.Role.Surface);
            if (code[2] == '1') o.EnableActiveSonars(voiceover: false); else o.DisableActiveSonars(voiceover: false);
            o.SetWeaponStatus((ObjectBase.WeaponStatus)(code[3] - '0'));
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not set the settings of {o.name}: {e.Message}"); }
    }

    /// <summary>Snapshots all "Ready" (alert/standby, launchAllowed == false) tasks on operational flight decks before
    /// LandAll() aborts deck tasks, so QRA/Readied aircraft stay Ready after the jump.</summary>
    internal static void KeepReady()
    {
        keptReady.Clear();
        double now = GameTime.missionElapsedTime;
        foreach (var unit in Singleton<ObjectsManager>.Instance._listOfAllUnits.ToList())
        {
            var deck = unit == null || unit.IsDestroyed ? null : unit._obp?._flightDeck;
            if (deck == null || deck.Inoperable.Value) continue;
            var tasks = deck.FlightDeckTasks.Concat(deck._flightDeckTasksToAdd).Where(t => t != null).Distinct();
            foreach (var t in tasks.OfType<PendingLaunchTask>())
            {
                if (t._isCancelled || t.launchAllowed || t.VehicleType == null || t.LaunchCount <= 0) continue;
                string loadoutName = t._loadoutIndex >= 0 && t._loadoutIndex < t.VehicleType.Loadouts.Count
                    ? t.VehicleType.Loadouts[t._loadoutIndex]?.Name : null;
                string sqName = t._squadronIndex >= 0 && t._squadronIndex < t.VehicleType.Squadrons.Count
                    ? t.VehicleType.Squadrons[t._squadronIndex]?._name : t.Squadron;
                double rem = Math.Max(0.0, t._duration - Math.Max(0.0, now - t._startTime));
                keptReady.Add(new KeptReady
                {
                    Host = unit,
                    VehicleName = t.VehicleType._fileName,
                    LoadoutName = loadoutName,
                    SquadronName = sqName,
                    Count = t.LaunchCount,
                    CallsignIndex = t._callsignIndex,
                    MissionType = t._ltp?._missionType ?? FlightDeckTask.MissionType.None,
                    PatrolZoneId = t._ltp?._patrolZoneID,
                    Waypoints = t._ltp?._waypoints != null ? new List<GeoPosition>(t._ltp._waypoints) : null,
                    RemainingSeconds = rem,
                });
            }
        }
    }

    /// <summary>Restores snapshotted "Ready" (alert/standby) aircraft onto their decks after FlyFlights(), advancing
    /// their ready-up timers by the jumped duration.</summary>
    internal static void RestoreReady(double jumpedSeconds)
    {
        int restored = 0;
        foreach (var r in keptReady)
        {
            try
            {
                var deck = r.Host == null || r.Host.IsDestroyed ? null : r.Host._obp?._flightDeck;
                if (deck == null || deck.Inoperable.Value) continue;
                var veh = deck.GetVehicleByName(r.VehicleName);
                if (veh == null) continue;
                var sq = veh.Squadrons.FirstOrDefault(s => s._name == r.SquadronName && s.Numbers > 0)
                    ?? veh.Squadrons.FirstOrDefault(s => s.Numbers > 0);
                if (sq == null || sq.Numbers <= 0) continue;
                var loadout = veh.Loadouts.FirstOrDefault(l => l.Name == r.LoadoutName) ?? veh.Loadouts.FirstOrDefault();
                if (loadout == null) continue;
                int count = Math.Min(r.Count, sq.Numbers);
                if (count <= 0) continue;
                int vehIdx = deck._vehiclesOnBoard.IndexOf(veh);
                int loadIdx = veh.Loadouts.IndexOf(loadout);
                int sqIdx = veh.Squadrons.IndexOf(sq);
                if (vehIdx < 0 || loadIdx < 0 || sqIdx < 0) continue;
                int csIdx = sq.Callsigns != null && sq.Callsigns.Count > 0 ? Math.Clamp(r.CallsignIndex, 0, sq.Callsigns.Count - 1) : 0;
                string callsign = sq.Callsigns != null && sq.Callsigns.Count > 0 ? sq.Callsigns[csIdx] : sq._name;
                float readyUp = (float)Math.Max(0.0, r.RemainingSeconds - jumpedSeconds);
                var ltp = new LaunchTaskParameters
                {
                    _vehicleIndex = vehIdx,
                    _loadoutIndex = loadIdx,
                    _squadronIndex = sqIdx,
                    _callsignIndex = csIdx,
                    _launchCount = count,
                    _missionType = r.MissionType,
                    _patrolZoneID = r.PatrolZoneId,
                    _waypoints = r.Waypoints != null ? new List<GeoPosition>(r.Waypoints) : new List<GeoPosition>(),
                    _skipReadyUp = readyUp <= 0.1f,
                };
                if (deck.createLaunchTask(veh, loadout, sq, callsign, ltp, allowLaunch: false, readyUpTime: readyUp) != null)
                    restored += count;
            }
            catch (Exception e) { Entry.Log.LogWarning($"Could not restore Ready {r.VehicleName} on {r.Host?.name}: {e.Message}"); }
        }
        keptReady.Clear();
        if (restored > 0) Entry.Log.LogInfo($"Time jump: restored {restored} Ready/Alert aircraft on flight decks.");
    }

    /// <summary>Lands every aircraft on its base or carrier at once, on both sides, with the game's own call: refuelled, its
    /// stores back in the magazine. Airliners, which belong to no base, keep flying.</summary>
    internal static void LandAll()
    {
        foreach (var unit in Singleton<ObjectsManager>.Instance._listOfAllUnits.ToList())
        {
            var deck = unit == null || unit.IsDestroyed ? null : unit._obp?._flightDeck;
            if (deck == null || deck.Inoperable.Value) continue;
            try { deck.RecoverAll(instant: true, abortAllTasks: true); }
            catch (Exception e) { Entry.Log.LogWarning($"Could not land the aircraft of {unit.name}: {e.Message}"); }
        }
    }

    /// <summary>Puts the rules' flights in the air. Each aircraft comes off the deck of its side's base or carrier nearest
    /// where the rules have it land, which holds one of its type; with none there, it stays on the ground.</summary>
    internal static void FlyFlights(Campaign c, BattlePlan plan)
    {
        var objects = Singleton<ObjectsManager>.Instance;
        var bases = objects._listOfAllUnits.Where(o => o != null && !o.IsDestroyed && o._obp?._flightDeck != null
                                                       && !o._obp._flightDeck.Inoperable.Value && o._geoPosition != null).ToList();
        int flown = 0;
        var groundedIds = new List<int>();
        var live = Live();
        bool Holds(ObjectBase o, Taskforce tf, string type) => o != null && !o.IsDestroyed && o._taskforce == tf && o._obp?._flightDeck is FlightDeck d
                                                               && !d.Inoperable.Value && d.GetVehicleByName(type) is VehicleTypeOnBoard v && v.Squadrons.Any(s => s.Numbers > 0);
        foreach (var f in c.Flights.ToList())
        {
            var tf = f.Side == c.Human ? Globals._playerTaskforce : Globals._enemyTaskforce;
            var (hx, hy) = c.HomeOf(f);
            var (gx, gy) = c.Heading(f);
            double KmFromHome(ObjectBase o)
            {
                var (x, y) = plan.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
                return (x - hx) * (x - hx) + (y - hy) * (y - hy);
            }
            double KmFrom(ObjectBase o, (double x, double y)? at)
            {
                if (at is not (double ax, double ay)) return 0;
                var (x, y) = plan.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
                return (x - ax) * (x - ax) + (y - ay) * (y - ay);
            }
            var aims = f.Homeward ? new Dictionary<Unit, Unit>() : c.StrikeAims(f);
            var spawned = new List<ObjectBase>();
            foreach (var u in f.Planes.Where(u => !u.Sunk))
            {
                // One that was in the air before the jump goes back to its own base or carrier, if it can.
                var k = u.GameRef >= 0 && u.GameRef < kept.Count ? kept[u.GameRef] : null;
                var home = k != null && Holds(k.Home, tf, u.Item.Key) ? k.Home
                    : bases.Where(o => Holds(o, tf, u.Item.Key)).OrderBy(o => KmFrom(o, c.HomeOfPlane(u))).ThenBy(KmFromHome).FirstOrDefault();
                if (home != null && Fly(c, plan, f, u, home, tf, gx, gy, k, out var made))
                {
                    flown++;
                    spawned.Add(made);
                    if (f.Mission == Mission.Strike && !f.Homeward) Attack(c, f, made, aims.GetValueOrDefault(u), live);
                }
                else groundedIds.Add(u.Id);
            }
            // Recreate Sea Power air formation when multiple aircraft belong to the same flight.
            if (spawned.Count > 1)
            {
                try
                {
                    var leader = spawned[0];
                    var form = new UnitFormation(new UnitFormationParameters
                    {
                        _name = $"Flight {f.Id}",
                        _leaderObject = leader,
                        _pattern = UnitFormation.FormationPattern.Vic,
                        _spacing = 0.15f,
                    });
                    for (int i = 1; i < spawned.Count; i++) form.AddUnit(spawned[i], isLeader: false);
                }
                catch (Exception e) { Entry.Log.LogWarning($"Could not form Flight {f.Id}: {e.Message}"); }
            }
        }
        if (groundedIds.Count > 0)
            Session.RunStep("tactical airground " + string.Join(",", groundedIds));
        Orders();
        kept.Clear();
        systems = null;
        Entry.Log.LogInfo($"Time jump: {flown} aircraft put in the air as the rules fly them" + (groundedIds.Count > 0 ? $", {groundedIds.Count} grounded and reconciled with rules." : "."));
    }

    /// <summary>Takes one aircraft off a deck and puts it in the air: where its flight is, at its cruising height, with its
    /// fuel and loadout, heading for its task.</summary>
    static bool Fly(Campaign c, BattlePlan plan, Flight f, Unit u, ObjectBase home, Taskforce tf, double gx, double gy, Kept k, out ObjectBase made)
    {
        made = null;
        var deck = home._obp._flightDeck;
        var type = deck.GetVehicleByName(u.Item.Key);
        var squadron = type.Squadrons.FirstOrDefault(s => s.Numbers > 0 && s._name == BattleMission.SquadronKey(u)) ?? type.Squadrons.First(s => s.Numbers > 0);
        bool helicopter = type._type == VehicleType.Helicopter;
        // At the height it flew at before the jump, or its cruising height.
        double height = k != null && k.Height > 0 ? k.Height : BattleMission.Altitude(u.Item) * UnityPerFoot;
        var (lat, lon) = plan.LatLonOf(f.X, f.Y);
        var at = new GeoPosition(lat, lon, height);
        float bearing = (float)((Math.Atan2(gx - f.X, gy - f.Y) * 180 / Math.PI + 360) % 360);
        string loadout = LoadoutFor(type, f, gx, gy);
        var objects = Singleton<ObjectsManager>.Instance;
        var centre = Singleton<SceneCreator>.Instance.GeoCenterPosition;
        try
        {
            made = helicopter
                ? objects.createHelicopter(squadron._name, loadout, null, null, u.Item.Key, objects._listOfAllObjects.Count + 1, centre, at, new Vector3(0, bearing, 0), tf)
                : objects.createAircraft(squadron._name, loadout, null, null, u.Item.Key, objects._listOfAllObjects.Count + 1, centre, at, new Vector3(0, bearing, 0), tf,
                                         createMinimapSymbol: true, loadWeaponSystems: true);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not put a {u.Item.Key} in the air: {e.Message}");
            return false;
        }
        if (made == null) return false;

        // Off the deck: the counts AddVehicle raises, lowered by one.
        squadron.Numbers -= 1;
        type.Numbers -= 1;
        deck.AircraftCurrentlyOnBoard -= 1;
        made.Rebase(home);
        // As the game readies an aircraft it loads in the air.
        if (made is Aircraft plane)
        {
            plane.setTelegraph(2);
            plane._velocityInKnots = plane.SpeedCommand.Value.GetDemandedSpeedInKnots(plane);
            if (plane._obp._codeAnimations.TryGetValue("Gear_Extend", out var gear)) gear.setClosedState();
            plane.ImmediateStartEngines();
        }
        else if (made._obp._codeAnimations.TryGetValue("Gear_Extend", out var gear)) gear.setClosedState();
        SetFuel(made, f.FuelLeft);
        Apply(made, f.Settings);
        // The damage it carries: the same type has the same toughness, so the game's own figure carries over as it is.
        if (u.AirframeDamage > 0)
        {
            made._ciwsDamageTaken = (float)u.AirframeDamage;
            made.UpdateGunDamageState();
        }
        if (k != null)
        {
            Restore(k, kept.IndexOf(k), made);
            k.New = made;
        }

        if (f.Homeward)
        {
            made.setOrder(global::SeaPower.Order.Type.ReturnToBase, home, displayOrderText: false);
            return true;
        }
        var (imported, loops) = k != null ? Waypoints(k, f, made) : (false, false);
        if (loops) return true;
        // On the way out, it flies to its station; patrols and guards then fly round it.
        // Round any airspace closed to it: Campaign.AirPathOf.
        if (!f.OnStation && !imported)
            foreach (var (px, py) in c.AirPathOf(f)) Waypoint(made, plan, px, py, height, "Campaign task");
        if (f.Mission != Mission.Strike)
        {
            double box = helicopter ? HelicopterBoxKm : BoxKm;
            for (int lap = 0; lap < Laps; lap++)
                foreach (var (dx, dy) in new[] { (0.0, box), (box, 0.0), (0.0, -box), (-box, 0.0) })
                    Waypoint(made, plan, gx + dx, gy + dy, height, "Campaign station");
        }
        return true;
    }

    /// <summary>
    /// Gives an aircraft the waypoints left of those it had before the jump, each with its own orders: those after the ones
    /// its flight passed in the rules. One on station that has passed them all flies the loop on its last, if it had one.
    /// A patrol or guard whose waypoints do not loop then flies round its station, as one the air staff sent. Returns whether it was given any, and whether the last loops.
    /// </summary>
    static (bool given, bool loops) Waypoints(Kept k, Flight f, ObjectBase made)
    {
        try
        {
            int passed = f.OnStation ? k.Fixed.Count(x => x) : f.Passed, start = 0;
            for (int i = 0, n = 0; i < k.Waypoints.Count && n < passed; i++)
                if (k.Fixed[i] && ++n == passed) start = i + 1;
            var left = k.Waypoints.Skip(start).ToList();
            if (left.Count == 0 && k.Waypoints.Count > 0 && k.Waypoints[^1]._waypointsData is { Count: > 0 } loop) left = loop.ToList();
            if (left.Count == 0) return (false, false);
            made.ImportWaypoints(left);
            return (true, left[^1]._waypointsData is { Count: > 0 });
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not give {made.name} its waypoints back: {e.Message}");
            return (false, false);
        }
    }

    /// <summary>Gives each aircraft back the order it had before the jump, at the same target, if it is still there: an
    /// aircraft target is the one that took its place. An aircraft ordered home was given that already.</summary>
    static void Orders()
    {
        var now = kept.Where(k => k.New != null).ToDictionary(k => k.Old, k => k.New);
        foreach (var k in kept)
        {
            if (k.New == null || k.New.IsDestroyed || k.Target == null) continue;
            if (k.Order is global::SeaPower.Order.Type.None or global::SeaPower.Order.Type.ReturnToBase or global::SeaPower.Order.Type.ChangeCourse) continue;
            if (k.New.CurrentOrder.Value?.OrderType == global::SeaPower.Order.Type.ReturnToBase) continue;
            var target = now.TryGetValue(k.Target, out var made) ? made : k.Target;
            if (target == null || target.IsDestroyed) continue;
            try { k.New.setOrder(k.Order, target, displayOrderText: false); }
            catch (Exception e) { Entry.Log.LogWarning($"Could not give {k.New.name} its order back: {e.Message}"); }
        }
    }

    /// <summary>The game's units the mod follows, by the rules' unit id.</summary>
    static Dictionary<int, ObjectBase> Live()
    {
        var live = new Dictionary<int, ObjectBase>();
        foreach (var (id, _, unit) in BattleWatcher.LiveUnits()) live[id] = unit;
        return live;
    }

    /// <summary>
    /// Gives an aircraft of a strike the rules fly its attack, as the game's own strikes do (BombingRun and MissileAttack
    /// set the AI's target to destroy): its target, if the game has it, and weapons free unless the human set its weapons in
    /// the tactical view. A strike on ships takes the target the rules choose for it, near the aim point; a strike on a
    /// national site takes the site. Without a target, weapons free lets it attack what it finds there.
    /// </summary>
    internal static void Attack(Campaign c, Flight f, ObjectBase made, Unit aim, Dictionary<int, ObjectBase> live)
    {
        if (made == null || made.IsDestroyed) return;
        try
        {
            ObjectBase target = null;
            if (f.SiteId > 0) target = NationalSites.OpenTo(c, f.Side).FirstOrDefault(p => p.site.Id == f.SiteId).unit;
            else if (aim != null) target = live.GetValueOrDefault(aim.Id);
            if (f.Settings == null) made.SetWeaponStatus(ObjectBase.WeaponStatus.Free);
            if (target == null || target.IsDestroyed) return;
            made._ai._objectToDestroy = target;
            made._ai._ignoreDatalinksTillEngage = true;
            // The game's auto-engage skips missiles when more than 5 nm inside MinLaunchRange, whereas an explicit
            // EngageTask (as MissileAttack gives) makes the aircraft fly out past minimum range and launch.
            if (made is Aircraft && made._geoPosition != null && target._geoPosition != null
                && target.GetMapVehicle(made._taskforce) is Vehicle mv && !mv.IsDormant.Value && mv.PositionEstimate.HasValue)
            {
                double distNm = made._geoPosition.GetDistance(target._geoPosition) / 27.559496;
                foreach (var kv in made.AmmunitionAmountDictionary)
                {
                    if (kv.Value < 1) continue;
                    var ap = made.getAmmunitionByName(kv.Key)?._ap;
                    if (ap == null || ap._type != Ammunition.Type.Missile || ap._minLaunchRangeInMiles <= 5f) continue;
                    if (distNm >= ap._minLaunchRangeInMiles - 5f) continue;
                    if (made.DoesAmmoMatchTarget(kv.Key, target, out _))
                        made.AddEngageTask(new EngageTask(kv.Key, target, made, kv.Value));
                }
            }
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not give {made.name} its attack: {e.Message}"); }
    }

    /// <summary>
    /// Gives each aircraft of a strike that starts in the air in the tactical view its attack, as Attack does after a jump.
    /// Called once the mission's aircraft have appeared, with each paired to the rules' unit it stands for.
    /// </summary>
    internal static void Attack(Campaign c, IEnumerable<(ObjectBase made, int unitId)> planes)
    {
        if (c == null) return;
        var live = Live();
        var flights = new Dictionary<Flight, Dictionary<Unit, Unit>>();
        foreach (var (made, id) in planes)
        {
            var f = c.Flights.FirstOrDefault(x => x.Planes.Any(u => u.Id == id));
            if (f == null || f.Mission != Mission.Strike || f.Homeward) continue;
            if (!flights.TryGetValue(f, out var aims)) flights[f] = aims = c.StrikeAims(f);
            Attack(c, f, made, aims.GetValueOrDefault(f.Planes.First(u => u.Id == id)), live);
        }
    }

    static void Waypoint(ObjectBase o, BattlePlan plan, double x, double y, double height, string name)
    {
        var (lat, lon) = plan.LatLonOf(x, y);
        o.setWaypointTask(new GeoPosition(lat, lon, height), name, WaypointData.WaypointHeightState.Number);
    }

    /// <summary>
    /// The loadout an aircraft flies with, by its game name:
    /// <list type="bullet">
    /// <item>The one its flight carried in the game, or carried by the flight it relieves, if the deck has it.</item>
    /// <item>Otherwise the deck's loadout in service this year that best fits the flight's task: air-to-air missiles for a
    /// guard; anti-ship missiles, then guided weapons, then bombs and rockets for a strike; sonobuoys and anti-submarine
    /// weapons for a patrol. Among equals, the deck's first.</item>
    /// <item>With none in service, the type's standard loadout.</item>
    /// </list>
    /// </summary>
    static string LoadoutFor(VehicleTypeOnBoard type, Flight f, double gx, double gy)
    {
        var loadouts = type.Loadouts?.ToList() ?? new List<Loadout>();
        if (f.Loadout != null && loadouts.Any(l => l.Name == f.Loadout)) return f.Loadout;
        int year = Singleton<SeaPower.Environment>.InstanceExists() ? Singleton<SeaPower.Environment>.Instance.Year : int.MaxValue;
        var usable = loadouts.Where(l => !l._isCivilian && l.ServiceEntryYear <= year).ToList();
        if (usable.Count == 0) return "";
        if (f.Mission == Mission.Strike)
        {
            bool land = f.SiteId > 0;
            double tx = double.IsNaN(f.AimX) ? gx : f.AimX, ty = double.IsNaN(f.AimY) ? gy : f.AimY;
            double distNm = Math.Sqrt((tx - f.X) * (tx - f.X) + (ty - f.Y) * (ty - f.Y)) / 1.852;
            var matching = usable.Where(l => EnemyAirStaff.StrikeMinRangeNm(l, land).HasValue).ToList();
            if (matching.Count > 0)
            {
                usable = matching;
                var inRange = usable.Where(l => EnemyAirStaff.StrikeMinRangeNm(l, land) is double m && (m <= 5 || distNm >= m + 5)).ToList();
                if (inRange.Count > 0) usable = inRange;
            }
        }
        int Fit(Loadout l)
        {
            var k = l._loadoutCapabilities;
            return f.Mission switch
            {
                Mission.Guard => (k._hasLRAAM ? 4 : 0) + (k._hasMRAAM ? 3 : 0) + (k._hasSRAAM ? 2 : 0) + (k._hasGun ? 1 : 0)
                                 - (k._hasBombs || k._hasAShM ? 2 : 0),
                Mission.Strike => (k._hasAShM ? 8 : 0) + (k._hasLRAGM || k._hasMRAGM || k._hasSRAGM ? 4 : 0) + (k._hasASuWTorpedoes ? 4 : 0)
                                  + (k._hasBombs || k._hasCluster || k._hasRockets ? 2 : 0),
                _ => (k._hasSonobuoys ? 4 : 0) + (k._hasASWTorpedoes || k._hasASWMissiles ? 2 : 0),
            };
        }
        int best = usable.Max(Fit);
        return usable.First(l => Fit(l) == best).Name;
    }
}
