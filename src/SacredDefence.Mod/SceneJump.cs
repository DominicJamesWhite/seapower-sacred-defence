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
    /// <summary>The shortest jump after which fires are out and leaks stopped. A design choice: an hour is longer than a
    /// fire burns unchecked in the game before it spreads or is put out.</summary>
    const int FiresOutMinutes = 60;

    internal static void Run(int minutes)
    {
        if (minutes <= 0) return;
        if (minutes >= FiresOutMinutes) DamageControl();
        Weapons(minutes * 60.0);
        try { Traffic.Jump(minutes / 60.0); }
        catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not move the merchant ships on: {e}"); }
        try { CivilLife.Jump(minutes / 60.0); }
        catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not move the boats and airliners on: {e}"); }
    }

    static void DamageControl()
    {
        int ships = 0;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllUnits.ToList())
        {
            var c = o == null || o.IsDestroyed ? null : o.Compartments;
            if (c == null || c._isSinking) continue;
            try
            {
                c.ResetFire();
                foreach (var side in new[] { c._portCompartments, c._starboardCompartments })
                    if (side != null)
                        foreach (var room in side) room._floodingRate = 0;
                ships++;
            }
            catch (Exception e) { Entry.Log.LogWarning($"Time jump: could not put out the fires of {o.name}: {e.Message}"); }
        }
        Entry.Log.LogInfo($"Time jump: fires out and leaks stopped on {ships} units.");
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
                // One still falling would have landed and lived the rest of the time.
                if (b.Deployed.Value)
                {
                    b.RemainingLife.Value = (float)Math.Max(0, b.RemainingLife.Value - seconds);
                    buoys++;
                }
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
        Physics.SyncTransforms();
        o._geoPosition = at;
    }
}
