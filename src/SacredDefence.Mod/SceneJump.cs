using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// The scene's own clocks across a time jump, which the game cannot run ahead:
/// <list type="bullet">
/// <item>After a jump of FiresOutMinutes or more, each ship's fires are out and its leaks stopped, as its damage control
/// teams would have done. The water already in it and its structural damage stay. A ship already sinking is left to
/// sink.</item>
/// <item>Each sonobuoy in the water has the time jumped taken off its life, and the game removes one whose life runs out.</item>
/// <item>Every other weapon in flight is gone: no missile, torpedo, decoy or shell flies for an hour.</item>
/// <item>Merchant ships, fishing boats and airliners move on along their routes, as Traffic.Jump and CivilLife.Jump
/// describe.</item>
/// </list>
/// </summary>
static class SceneJump
{
    /// <summary>The jump duration after which all fires are out and leaks stopped, aligned with CampaignClock's
    /// 180-minute DC resolution window. Shorter jumps apply localized DC damage and proportionally reduce flooding and
    /// burning compartments.</summary>
    const int FiresOutMinutes = 180;

    internal static void Run(Campaign c, int minutes, Dictionary<ObjectBase, double> dcDamageDeltas = null)
    {
        if (minutes <= 0) return;
        DamageControl(minutes, dcDamageDeltas);
        AdvanceReloads(minutes * 60.0);
        Weapons(minutes * 60.0);
        try
        {
            if (c != null) Traffic.SyncForJump(c);
            Traffic.Jump(c, minutes / 60.0);
        }
        catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not move the merchant ships on: {e}"); }
        try
        {
            if (c != null && BattleWatcher.Plan != null) CivilLife.SyncForJump(c, BattleWatcher.Plan);
            CivilLife.Jump(minutes / 60.0);
        }
        catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not move the boats and airliners on: {e}"); }
        Physics.SyncTransforms();
    }

    /// <summary>Advances in-progress launcher reload timers by the jumped seconds so magazines/launchers do not stay
    /// frozen while GameTime.missionElapsedTime does not advance.</summary>
    static void AdvanceReloads(double seconds)
    {
        if (seconds <= 0) return;
        int advanced = 0;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllUnits.ToList())
        {
            var launchers = o == null || o.IsDestroyed ? null : o._obp?._launcherWeapons;
            if (launchers == null) continue;
            foreach (var l in launchers)
            {
                if (l == null || !l._isReloading || l._remainingReloadTime <= 0f) continue;
                l._remainingReloadTime = (float)Math.Max(0.0, l._remainingReloadTime - seconds);
                advanced++;
            }
        }
        if (advanced > 0) Entry.Log.LogInfo($"Time jump: advanced {advanced} launcher reload timer(s).");
    }

    static void DamageControl(int minutes, Dictionary<ObjectBase, double> dcDamageDeltas)
    {
        bool full = minutes >= FiresOutMinutes;
        double progress = Math.Clamp(minutes / (double)FiresOutMinutes, 0.0, 1.0);
        int ships = 0;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllUnits.ToList())
        {
            var c = o == null || o.IsDestroyed ? null : o.Compartments;
            if (c == null || c._isSinking) continue;
            try
            {
                double deltaShare = 0;
                bool hadDelta = dcDamageDeltas != null && dcDamageDeltas.TryGetValue(o, out deltaShare) && deltaShare > 0.001 && c._maxTotalIntegrity > 1f;
                if (hadDelta) ApplyLocalizedDcDamage(c, deltaShare);
                if (full)
                {
                    c.ResetFire();
                    foreach (var side in new[] { c._portCompartments, c._starboardCompartments })
                        if (side != null)
                            foreach (var room in side) room._floodingRate = 0;
                    ships++;
                }
                else
                {
                    bool touched = hadDelta;
                    if (c._currentFires != null)
                    {
                        var burning = new List<int>();
                        for (int i = 0; i < c._currentFires.Length; i++)
                            if (c._currentFires[i] != DamageValues.FireType.No) burning.Add(i);
                        int clear = Math.Min(burning.Count, (int)Math.Floor(burning.Count * progress));
                        for (int i = 0; i < clear; i++) c._currentFires[burning[i]] = DamageValues.FireType.No;
                        if (clear > 0) touched = true;
                    }
                    float keep = (float)(1.0 - progress);
                    foreach (var side in new[] { c._portCompartments, c._starboardCompartments })
                        if (side != null)
                            foreach (var room in side)
                                if (room != null && room._floodingRate > 0.001f)
                                {
                                    room._floodingRate *= keep;
                                    touched = true;
                                }
                    if (touched) ships++;
                }
            }
            catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not resolve damage control on {o.name}: {e.Message}"); }
        }
        Entry.Log.LogInfo(full
            ? $"Time jump: fires out and leaks stopped on {ships} units."
            : $"Time jump: partial damage control ({progress:P0}) applied on {ships} units.");
    }

    /// <summary>Applies surviving in-jump DC integrity loss to burning/flooding compartments and their immediate neighbors,
    /// clamped above a safe survival floor so Sea Power's hull state matches rules DcDamageFloor without sinking a survivor.</summary>
    static void ApplyLocalizedDcDamage(Compartments c, double deltaShare)
    {
        var port = c._portCompartments;
        var stbd = c._starboardCompartments;
        int n = Math.Max(port?.Length ?? 0, stbd?.Length ?? 0);
        if (n == 0) return;
        var affected = new HashSet<int>();
        for (int i = 0; i < n; i++)
        {
            bool fire = c._currentFires != null && i < c._currentFires.Length && c._currentFires[i] != DamageValues.FireType.No;
            bool floodP = port != null && i < port.Length && port[i] != null && port[i]._floodingRate > 0.001f && port[i].CurrentFloodingType != DamageValues.FloodingType.No;
            bool floodS = stbd != null && i < stbd.Length && stbd[i] != null && stbd[i]._floodingRate > 0.001f && stbd[i].CurrentFloodingType != DamageValues.FloodingType.No;
            if (fire || floodP || floodS) affected.Add(i);
        }
        if (affected.Count == 0) return;
        var targets = new List<FloodingCompartment>();
        void AddIndex(int idx)
        {
            if (idx < 0 || idx >= n) return;
            if (port != null && idx < port.Length && port[idx] != null) targets.Add(port[idx]);
            if (stbd != null && idx < stbd.Length && stbd[idx] != null) targets.Add(stbd[idx]);
        }
        foreach (int idx in affected) AddIndex(idx);
        foreach (int idx in affected.ToList())
        {
            if (!affected.Contains(idx - 1)) AddIndex(idx - 1);
            if (!affected.Contains(idx + 1)) AddIndex(idx + 1);
        }
        float currentTotal = 0;
        foreach (var arr in new[] { port, stbd })
            if (arr != null)
                foreach (var r in arr) if (r != null) currentTotal += r._currentIntegrity;
        float floor = 0.15f * c._maxTotalIntegrity;
        float toTake = Math.Min((float)(deltaShare * c._maxTotalIntegrity), Math.Max(0f, currentTotal - floor));
        if (toTake <= 0.1f) return;
        float remaining = toTake;
        foreach (var r in targets.Distinct())
        {
            if (remaining <= 0.1f) break;
            float roomFloor = 0.05f * r._maxIntegrity;
            float avail = Math.Max(0f, r._currentIntegrity - roomFloor);
            if (avail <= 0.1f) continue;
            float cut = Math.Min(avail, remaining);
            r._currentIntegrity -= cut;
            r._lowestIntegrity = Math.Min(r._lowestIntegrity, r._currentIntegrity);
            remaining -= cut;
        }
    }

    static void Weapons(double seconds)
    {
        var objects = Singleton<ObjectsManager>.Instance;
        var mines = new HashSet<ObjectBase>(objects._listOfAllMines.Where(m => m != null));
        int buoys = 0, gone = 0;
        foreach (var w in objects._listOfAllWeapons.ToList())
        {
            if (w == null || w.IsDestroyed || mines.Contains(w)) continue;
            if (w is Bomb b && b._ap?._type == Ammunition.Type.Sonobuoy)
            {
                // Age both deployed and still-falling sonobuoys; destroy mid-air ones whose life runs out.
                b.RemainingLife.Value = (float)Math.Max(0, b.RemainingLife.Value - seconds);
                if (!b.Deployed.Value && b.RemainingLife.Value <= 0f)
                    try { b.destroyObject(keepInFlightEffectAlive: false, score: false); }
                    catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not expire falling buoy {w.name}: {e.Message}"); }
                buoys++;
                continue;
            }
            if (w._flightStage == WeaponBase.FlightStage.None) continue;
            try
            {
                w.destroyObject(keepInFlightEffectAlive: false, score: false);
                gone++;
            }
            catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not end the flight of {w.name}: {e.Message}"); }
        }
        Entry.Log.LogInfo($"Time jump: {buoys} sonobuoys aged, {gone} weapons in flight ended.");
    }

    static readonly System.Reflection.MethodInfo deleteVehicleMethod =
        HarmonyLib.AccessTools.Method(typeof(PlottingTable), "DeleteVehicleForObject", new[] { typeof(ObjectBase) });

    /// <summary>Prunes obsolete PlottingTable tracks for mobile enemy vessels/submarines after a jump (when displaced >5 nm
    /// or aged past 60m for surface / 20m for submarines), leaving fixed shore sites and national sites intact.</summary>
    internal static void PruneStaleTracks(double jumpedMinutes)
    {
        if (jumpedMinutes <= 0 || deleteVehicleMethod == null) return;
        int pruned = 0;
        const double UnitsPerNm = 27.559496;
        foreach (var (viewer, foe) in new[] { (Globals._playerTaskforce, Globals._enemyTaskforce), (Globals._enemyTaskforce, Globals._playerTaskforce) })
        {
            var table = viewer?.PlottingTable;
            if (table?.LocalVehicles == null) continue;
            foreach (var kv in table.LocalVehicles.ToList())
            {
                var (o, v) = (kv.Key, kv.Value);
                if (o == null || o._taskforce != foe || !(o is Vessel || o is Submarine)) continue;
                bool expired = o is Submarine ? jumpedMinutes >= 20.0 : jumpedMinutes >= 60.0;
                bool displaced = !expired && v != null && v.PositionEstimate.HasValue && o._geoPosition != null
                    && o._geoPosition.GetDistance(v.PositionEstimate.Value.Item1) / UnitsPerNm > 5.0;
                if (!expired && !displaced) continue;
                try { deleteVehicleMethod.Invoke(table, new object[] { o }); pruned++; }
                catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not prune track for {o.name}: {e.Message}"); }
            }
        }
        if (pruned > 0) Entry.Log.LogInfo($"Time jump: pruned {pruned} stale PlottingTable track(s).");
    }
}

/// <summary>
/// Civilian units on the game's civilian routes across a time jump. A unit on a route is modelled as setting out from its
/// start, sailing or flying at its speed, and, for a fishing boat, stopping on its ground for a time on the way.
/// <list type="bullet">
/// <item>A ship or boat under way moves on as far as it would have gone in the time jumped, and is removed if that takes
/// it past its route's end. An airliner past its route's end is removed; one not past it stays where it is.</item>
/// <item>Units that would have set out during the jump, at the route's rate now, are put where they would be, up to the
/// route's cap.</item>
/// </list>
/// </summary>
static class CivilJump
{
    /// <summary>A route as the model sees it: its points, the point a unit stops at and for how long, and its speed.</summary>
    internal sealed class Model
    {
        public List<GeoPosition> Points;
        /// <summary>The index of the point a unit stops at, or -1, and the hours it stops there.</summary>
        public int StopAt = -1;
        public double StopHours;
        public double Knots;
        public double Nm;

        /// <summary>Hours from setting out to the route's end.</summary>
        public double Hours => Nm / Knots + (StopAt >= 0 ? StopHours : 0);

        double NmTo(int point)
        {
            double nm = 0;
            for (int i = 1; i <= point; i++) nm += Traffic.Nm(Points[i - 1], Points[i]);
            return nm;
        }

        /// <summary>Where a unit is some hours after setting out: nm along the route, or NaN while stopped, with the hours
        /// of its stop left.</summary>
        public (double nm, double stopLeft) At(double hours)
        {
            if (StopAt < 0) return (hours * Knots, 0);
            double toStop = NmTo(StopAt), reach = toStop / Knots;
            if (hours < reach) return (hours * Knots, 0);
            if (hours < reach + StopHours) return (double.NaN, reach + StopHours - hours);
            return (toStop + (hours - reach - StopHours) * Knots, 0);
        }

        /// <summary>Hours since setting out of a unit that has nm of the route left, on its way after its stop or not.</summary>
        public double Age(double nmLeft, bool afterStop) =>
            (Nm - nmLeft) / Knots + (StopAt >= 0 && afterStop ? StopHours : 0);

        /// <summary>Whether a unit some hours after setting out is on its way after its stop.</summary>
        public bool PastStop(double hours) => StopAt >= 0 && hours >= NmTo(StopAt) / Knots + StopHours;

        /// <summary>Hours since setting out of a unit stopped with some hours of its stop left.</summary>
        public double AgeStopped(double stopLeft) => NmTo(StopAt) / Knots + StopHours - stopLeft;

        /// <summary>The point nm along the route, and the points after it.</summary>
        public (GeoPosition at, List<GeoPosition> after) Along(double nm) => Traffic.PointAlong(Points, Nm > 0 ? Math.Clamp(nm / Nm, 0, 1) : 0);
    }

    /// <summary>A unit's waypoints left, in order.</summary>
    internal static List<GoToWaypointTask> Tasks(ObjectBase o) =>
        o._userRoot?.TaskViewModels?.Select(t => t?.Task).OfType<GoToWaypointTask>().ToList() ?? new List<GoToWaypointTask>();

    /// <summary>The nm a unit has left to sail: to its next waypoint, then from each to the next.</summary>
    internal static double NmLeft(ObjectBase o)
    {
        var at = o._geoPosition;
        double nm = 0;
        foreach (var t in Tasks(o))
        {
            var next = t._waypointGeoPos.value;
            nm += Traffic.Nm(at, next);
            at = next;
        }
        return nm;
    }

    /// <summary>Speeds found by Knots, by route.</summary>
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<CivilianRoute, object> speeds = new();

    /// <summary>The speed of the units on a route, in knots, if it is known without setting one out: of those there now, or
    /// as found before. NaN otherwise.</summary>
    internal static double KnownKnots(CivilianRoute game)
    {
        var now = game.ActiveUnits.Where(Alive).Select(o => (double)o.Speed.GetDemandedSpeedInKnots(o)).Where(k => k > 1).ToList();
        if (now.Count > 0) return now.Average();
        return speeds.TryGetValue(game, out var found) ? (double)found : double.NaN;
    }

    /// <summary>The speed of the units on a route, in knots, as the game orders it: KnownKnots, or that of one set out to see,
    /// and taken away again. NaN if neither gives one. Setting one out is slow: the game builds the whole ship.</summary>
    internal static double Knots(CivilianRoute game)
    {
        double known = KnownKnots(game);
        if (!double.IsNaN(known)) return known;
        var probe = Spawn(game);
        if (probe == null) return double.NaN;
        double knots = probe.Speed.GetDemandedSpeedInKnots(probe);
        probe.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
        if (!(knots > 1)) return double.NaN;
        speeds.Add(game, knots);
        return knots;
    }

    internal static bool Alive(ObjectBase o) => o != null && !o.IsDestroyed;

    /// <summary>Sets a unit out on a route from where its path now starts, and returns it, or null.</summary>
    internal static ObjectBase Spawn(CivilianRoute game)
    {
        int before = game.ActiveUnits.Count;
        if (!game.SpawnUnit() || game.ActiveUnits.Count <= before) return null;
        return game.ActiveUnits[game.ActiveUnits.Count - 1];
    }

    /// <summary>How many units set out on a route during some hours, at its rate now: the whole number expected, and one
    /// more by chance for the part left over.</summary>
    internal static int SetOut(CivilianRoute game, double hours)
    {
        if (game._disabled || game._spawnInterval.y <= 0) return 0;
        double expected = hours * 3600 / ((game._spawnInterval.x + game._spawnInterval.y) / 2);
        int n = (int)Math.Floor(expected);
        return n + (UnityEngine.Random.value < expected - n ? 1 : 0);
    }

    /// <summary>Room left under a route's cap.</summary>
    internal static int Room(CivilianRoute game) => Math.Max(0, game._maxUnits - game.ActiveUnits.Count(Alive));

    /// <summary>Moves a ship on some nm along its own waypoints, or removes it if that takes it past the last. Returns
    /// whether it is still there.</summary>
    internal static bool Advance(ObjectBase o, double nm)
    {
        var pts = new List<GeoPosition> { o._geoPosition };
        pts.AddRange(Tasks(o).Select(t => t._waypointGeoPos.value));
        double total = Traffic.LengthNm(pts);
        if (nm >= total)
        {
            o.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
            return false;
        }
        var (at, after) = Traffic.PointAlong(pts, nm / total);
        Move(o, at, after.Count);
        return true;
    }

    /// <summary>Puts on a route the units that would have set out on it during some hours, each where it would be now, up
    /// to the route's cap, and hands each to a call with its model and the hours since it set out. The model is made from a
    /// speed. How many set out is worked out from the speed given, so the route's real speed is found only if any did.
    /// Returns how many.</summary>
    internal static int Arrivals(CivilianRoute game, Func<double, Model> model, double guess, double hours, Action<ObjectBase, Model, double> placed = null)
    {
        double known = KnownKnots(game);
        var m = model(double.IsNaN(known) ? guess : known);
        int n = Math.Min(SetOut(game, Math.Min(hours, m.Hours)), Room(game)), made = 0;
        if (n <= 0) return 0;
        known = Knots(game);
        if (!double.IsNaN(known)) m = model(known);
        double window = Math.Min(hours, m.Hours);
        var (start, rest) = (game._spawnGeoPosition, game._waypoints);
        try
        {
            for (int i = 0; i < n; i++)
            {
                double age = UnityEngine.Random.value * window;
                var (nm, _) = m.At(age);
                if (!double.IsNaN(nm) && nm >= m.Nm) continue;
                var (at, after) = double.IsNaN(nm) ? (m.Points[m.StopAt], m.Points.Skip(m.StopAt + 1).ToList()) : m.Along(nm);
                if (after.Count == 0) continue;
                Traffic.SetPath(game, at, after);
                var o = Spawn(game);
                if (o == null) continue;
                made++;
                placed?.Invoke(o, m, age);
            }
        }
        finally { Traffic.SetPath(game, start, rest); }
        return made;
    }

    /// <summary>Puts a ship at a point at once, facing the next, with only the waypoints left after it: the last of those it
    /// had.</summary>
    internal static void Move(ObjectBase o, GeoPosition at, int waypointsLeft)
    {
        var tasks = Tasks(o);
        var root = o._userRoot;
        foreach (var t in tasks.Take(Math.Max(0, tasks.Count - waypointsLeft))) root.DeleteTask(t);
        var to = Utils.longLatToLocalV3(at, Globals._currentCenterTile);
        to.y = o.transform.position.y;
        o.transform.position = to;
        var next = Tasks(o).FirstOrDefault();
        if (next != null)
        {
            float heading = (float)at.HeadingRangeMeters(next._waypointGeoPos.value).heading;
            o.transform.rotation = Quaternion.Euler(0, Utils.TrueHeadingToUnityYaw(heading, at), 0);
        }
        o._geoPosition = at;
    }
}
