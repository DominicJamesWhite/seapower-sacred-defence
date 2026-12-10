using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SacredDefence;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Merchant ships on the place's shipping lanes, run by the game's own civilian routes.
/// <list type="bullet">
/// <item>Each lane gets a route each way, or one for a one-way lane. The game spawns a merchant ship of a random civil type
/// at the start every so often, sails it along the lane and removes it at the end.</item>
/// <item>The spawn interval follows the lane's real sailings (tools/sailings.csv), one ship for every
/// Tuning.MerchantSailingsPerShip, times the share that sails today (Campaign.SailingShare).</item>
/// <item>The game's loader reads only aircraft and helicopter routes from a mission file, so the mod adds these routes in
/// code each time the mission loads. Ships left from a save finish their way and are removed at the end.</item>
/// <item>A fresh mission starts with ships spread along each lane, so the lanes are not empty for the first day.</item>
/// </list>
/// </summary>
static class Traffic
{
    sealed class Route
    {
        public CivilianRoute Game;
        public Lane Lane;
        public List<GeoPosition> Points;
        public double Nm;
        /// <summary>For a route to or from a commercial port: the port, and the share of its calls the route carries.</summary>
        public TradePort Port;
        public double PortShare;
    }

    /// <summary>How far off a commercial port a ship's route ends, towards the open sea. A design choice: the port's
    /// position is its harbour, which may be on land.</summary>
    const double OffPortKm = 2;
    /// <summary>A ship bound for a port this near the end of its route has arrived. A design choice, in case the last
    /// stretch runs it aground.</summary>
    const double ArrivedNm = 1.5;

    /// <summary>The speed used to size each route's cap: a civil ship at the game's telegraph 3, three fifths of its top
    /// speed. About 10 knots for the game's merchant ships.</summary>
    const double Knots = 10;

    static readonly List<Route> routes = new List<Route>();
    static bool built;
    static double rateShare = -1;
    static float nextSweep;
    /// <summary>The campaign date the rates were last set for: a lane busier in part of the year follows the date.</summary>
    static DateTime ratesOn, now;

    public static void Drop()
    {
        routes.Clear();
        built = false;
        rateShare = -1;
        ratesOn = default;
        MerchantHits.Clear();
    }

    /// <summary>Every second in the campaign mission: builds the routes once the scene has loaded, follows the share of
    /// sailings that sail, and clears away ships that have reached the end of a lane.</summary>
    public static void Tick(Campaign c)
    {
        if (!built)
        {
            if (!Singleton<SceneCreator>.InstanceExists(false) || !Singleton<SceneCreator>.Instance.IsLoadingDone
                || Globals._neutralTaskforce == null || !Singleton<MissionManager>.InstanceExists(false)) return;
            built = true;
            Build(c);
        }
        double share = c.SailingShare;
        now = c.Now;
        if (Math.Abs(share - rateShare) > 0.005 || now.Date != ratesOn)
        {
            foreach (var r in routes) SetRate(r, share);
            (rateShare, ratesOn) = (share, now.Date);
        }
        if (Time.realtimeSinceStartup >= nextSweep)
        {
            nextSweep = Time.realtimeSinceStartup + 10f;
            Sweep();
            CivilLife.Sweep();
        }
    }

    static IEnumerable<ObjectBase> Merchants() =>
        Singleton<ObjectsManager>.Instance._listOfAllObjects.Where(o => o is Vessel && o != null && !o.IsDestroyed
            && o._taskforce == Globals._neutralTaskforce && o._obp?._objectIniName?.StartsWith("civ_ms_") == true);

    static void Build(Campaign c)
    {
        var lanes = c.Lanes;
        if (lanes.Length == 0 && c.TradePorts.Length == 0) return;
        var types = Singleton<UnitMetadataProvider>.Instance.UnitData.Keys
            .Where(k => k.Item1 == "vessels" && k.Item2.StartsWith("civ_ms_")).Select(k => k.Item2).Distinct().OrderBy(t => t).ToList();
        if (types.Count == 0)
        {
            Entry.Log.LogWarning("Merchant traffic: the game lists no civ_ms_ ships.");
            return;
        }
        // A save brings its merchant ships with it, under way. Only a fresh mission needs the lanes filled.
        bool fresh = !Merchants().Any(o => o.GetNumberOfWaypoints() > 0);
        var list = Singleton<MissionManager>.Instance._civilianRoutes;
        foreach (var lane in lanes)
            foreach (bool forward in lane.OneWay ? new[] { true } : new[] { true, false })
            {
                var pts = (forward ? lane.Points : lane.Points.Reverse()).Select(p => new GeoPosition(p.lat, p.lon)).ToList();
                var game = new CivilianRoute
                {
                    _index = list.Count + 1,
                    _name = $"Merchant traffic, lane {lane.Index + 1}",
                    _spawnedUnitTaskforce = Globals._neutralTaskforce,
                    _unitsType = ObjectBase.ObjectType.Vessel,
                    _allowedUnits = types.ToList(),
                    _allowedUnitsData = string.Join(",", types),
                    _allowedNations = new List<string> { "All" },
                    _allowedNationsData = "All",
                    _allowedLoadouts = new List<string> { "all" },
                    _allowedLoadoutsData = "all",
                    _repeatable = true,
                    _radarsActive = true,
                    _startTime = GameTime.missionElapsedTime,
                };
                // The game saves each route under its own section name; the loader reads CivilianRoute1 onwards.
                game._section = $"CivilianRoute{game._index}";
                var r = new Route { Game = game, Lane = lane, Points = pts, Nm = LengthNm(pts) };
                SetPath(game, pts[0], pts.Skip(1).ToList());
                double hours = r.Nm / Knots;
                game._initialMaxUnits = game._maxUnits = (int)Math.Ceiling(hours * PerDirection(lane, 1) / 24 * 2) + 2;
                SetRate(r, c.SailingShare);
                list.Add(game);
                routes.Add(r);
                if (fresh) Fill(r, c.SailingShare);
            }
        Ports(c, types, list, fresh);
        rateShare = c.SailingShare;
        Entry.Log.LogInfo($"Merchant traffic: {routes.Count} routes on {lanes.Length} lanes and {c.TradePorts.Length} ports, {types.Count} ship types"
                          + (fresh ? $", {Merchants().Count()} ships placed." : ", ships from the save kept."));
    }

    /// <summary>
    /// Ships to and from each side's commercial ports, at the port's sourced calls. Each call is a passage in and a passage
    /// out. Ships come in from each end of each lane, an equal share from each, a design choice, and go back out the same
    /// way. A route follows the place's sea areas from the lane's end to the port, and ends OffPortKm off it.
    /// </summary>
    static void Ports(Campaign c, List<string> types, List<CivilianRoute> list, bool fresh)
    {
        var t = c.Theatre;
        GeoPosition Geo((double lat, double lon) p) => new GeoPosition(p.lat, p.lon);
        GeoPosition Centre(int a) => Geo(t.LatLonOf(t.Areas[a].X, t.Areas[a].Y));
        double Km(int a, double x, double y) => Math.Sqrt((t.Areas[a].X - x) * (t.Areas[a].X - x) + (t.Areas[a].Y - y) * (t.Areas[a].Y - y));
        var sea = Enumerable.Range(0, t.Areas.Count).Where(t.IsSea).ToList();
        if (sea.Count < 2) return;
        var ends = c.Lanes.SelectMany(l => new[] { l.Points[0], l.Points[l.Points.Length - 1] }).Distinct().ToList();
        if (ends.Count == 0)
        {
            // A place with no lanes: ships come in from the map's edge, from the sea area farthest from the middle in each
            // quarter of the compass. A design choice.
            double cx = sea.Average(a => t.Areas[a].X), cy = sea.Average(a => t.Areas[a].Y);
            ends = sea.GroupBy(a => (int)((Math.Atan2(t.Areas[a].X - cx, t.Areas[a].Y - cy) * 180 / Math.PI + 360) % 360 / 90))
                .Select(g => g.OrderByDescending(a => Km(a, cx, cy)).First())
                .Select(a => t.LatLonOf(t.Areas[a].X, t.Areas[a].Y)).ToList();
        }
        unknownTerrain = 0;
        int kept = 0;
        foreach (var port in c.TradePorts)
        {
            var (px, py) = t.KmOf(port.Lat, port.Lon);
            var harbour = new GeoPosition(port.Lat, port.Lon);
            // The last sea area on the way in: the nearest whose centre has open water all the way to the port's approach.
            int at = -1;
            GeoPosition off = default;
            foreach (int a in sea.OrderBy(a => Km(a, px, py)).Take(Approaches))
            {
                var approach = Approach(harbour, Centre(a));
                if (approach == null || !Water(Centre(a), approach.Value)) continue;
                (at, off) = (a, approach.Value);
                break;
            }
            if (at < 0)
            {
                Entry.Log.LogInfo($"Merchant traffic: no open water from the map's sea to {port.Name}, so no ships go there.");
                continue;
            }
            kept++;
            foreach (var end in ends)
            {
                var (ex, ey) = t.KmOf(end.lat, end.lon);
                var inbound = new List<GeoPosition> { Geo(end) };
                inbound.AddRange(t.Route(t.AreaAt(ex, ey), at).Select(Centre));
                inbound.Add(off);
                foreach (bool coming in new[] { true, false })
                {
                    var pts = coming ? inbound : Enumerable.Reverse(inbound).ToList();
                    var game = new CivilianRoute
                    {
                        _index = list.Count + 1,
                        _name = $"Merchant traffic, {(coming ? "to" : "from")} {port.Name}",
                        _spawnedUnitTaskforce = Globals._neutralTaskforce,
                        _unitsType = ObjectBase.ObjectType.Vessel,
                        _allowedUnits = types.ToList(),
                        _allowedUnitsData = string.Join(",", types),
                        _allowedNations = new List<string> { "All" },
                        _allowedNationsData = "All",
                        _allowedLoadouts = new List<string> { "all" },
                        _allowedLoadoutsData = "all",
                        _repeatable = true,
                        _radarsActive = true,
                        _startTime = GameTime.missionElapsedTime,
                    };
                    game._section = $"CivilianRoute{game._index}";
                    var r = new Route { Game = game, Points = pts, Nm = LengthNm(pts), Port = port, PortShare = 1.0 / ends.Count };
                    SetPath(game, pts[0], pts.Skip(1).ToList());
                    game._initialMaxUnits = game._maxUnits = (int)Math.Ceiling(r.Nm / Knots * PerDay(r, 1) / 24 * 2) + 2;
                    SetRate(r, c.SailingShare);
                    list.Add(game);
                    routes.Add(r);
                    if (fresh) Fill(r, c.SailingShare);
                }
            }
        }
        Entry.Log.LogInfo($"Merchant traffic: ships sail to {kept} of {c.TradePorts.Length} commercial ports from {ends.Count} entry points; "
                          + $"{unknownTerrain} terrain samples had no terrain loaded.");
    }

    /// <summary>How many of the nearest sea areas are tried as a port's last area on the way in.</summary>
    const int Approaches = 6;
    /// <summary>The steps, in km, at which the terrain is sampled along a port's approach.</summary>
    const double StepKm = 0.5;

    /// <summary>Whether the game's terrain at a point is under the sea. A point with no terrain loaded counts as sea.</summary>
    static bool Wet(GeoPosition p)
    {
        float h = TerrainUtils.GetHeightAt(p);
        if (h <= -9999) unknownTerrain++;
        return h < 0;
    }

    /// <summary>Points sampled where the game had no terrain loaded, for the log.</summary>
    static int unknownTerrain;

    /// <summary>Where a ship's route into a port ends: walking from the harbour towards a sea point, the first point under
    /// the sea, then OffPortKm on. Null if the walk finds no water.</summary>
    static GeoPosition? Approach(GeoPosition harbour, GeoPosition towards)
    {
        var (bearing, metres) = harbour.HeadingRangeMeters(towards);
        double km = metres / 1000;
        for (double d = 0; d < km; d += StepKm)
        {
            if (!Wet(Step(harbour, bearing, d))) continue;
            var off = Step(harbour, bearing, Math.Min(km, d + OffPortKm));
            return Wet(off) ? off : (GeoPosition?)null;
        }
        return null;
    }

    /// <summary>Whether every sampled point on the straight line between two points is under the sea.</summary>
    static bool Water(GeoPosition a, GeoPosition b)
    {
        var (bearing, metres) = a.HeadingRangeMeters(b);
        for (double d = 0; d <= metres / 1000; d += StepKm)
            if (!Wet(Step(a, bearing, d))) return false;
        return true;
    }

    static GeoPosition Step(GeoPosition from, double bearing, double km)
    {
        var p = from.GeoOffsetByDistanceOnHeading((float)(km / 1.852), (float)bearing);
        p._height = 0;
        return p;
    }

    /// <summary>The ships under way to or from a commercial port, each with whether the port is the human's.</summary>
    internal static Dictionary<ObjectBase, bool> PortBound(Campaign c)
    {
        var bound = new Dictionary<ObjectBase, bool>();
        foreach (var r in routes.Where(r => r.Port != null))
            foreach (var o in r.Game.ActiveUnits)
                if (o != null && !o.IsDestroyed) bound[o] = c.IsHumanPort(r.Port);
        return bound;
    }

    /// <summary>Ships on the map a day each way along a lane, for the share that sails.</summary>
    static double PerDirection(Lane lane, double share) =>
        lane.PerDay * share / Tuning.MerchantSailingsPerShip / (lane.OneWay ? 1 : 2);

    /// <summary>Ships a route sets out a day, for the share that sails.</summary>
    static double PerDay(Route r, double share) =>
        r.Port != null ? r.Port.PerDay / 2 * r.PortShare * share / Tuning.MerchantSailingsPerShip
                       : PerDirection(r.Lane, share) * Timing.LaneFactor(r.Lane, now);

    static void SetRate(Route r, double share)
    {
        double perDay = PerDay(r, share);
        r.Game._disabled = perDay < 1e-3;
        if (r.Game._disabled) return;
        float interval = (float)(86400 / perDay);
        r.Game._spawnInterval = new Vector2(interval * 0.5f, interval * 1.5f);
        if (r.Game._currentSpawnInterval > r.Game._spawnInterval.y || r.Game._currentSpawnInterval < r.Game._spawnInterval.x * 0.5f)
            r.Game._currentSpawnInterval = UnityEngine.Random.Range(r.Game._spawnInterval.x, r.Game._spawnInterval.y);
    }

    internal static void SetPath(CivilianRoute game, GeoPosition start, List<GeoPosition> rest)
    {
        game._spawnGeoPosition = start;
        game._waypoints = rest;
        game._waypointDefinitions = new List<WaypointData>();
        game._spawnHeading = Vector3.zero;
        if (rest.Count > 0) game._spawnHeading.y = (float)start.HeadingRangeMeters(rest[0]).heading;
    }

    /// <summary>Spreads the ships that would be under way along a lane at random points on it, each with the rest of the lane.</summary>
    static void Fill(Route r, double share)
    {
        int n = (int)Math.Round(r.Nm / Knots * PerDay(r, share) / 24);
        var (start, rest) = (r.Game._spawnGeoPosition, r.Game._waypoints);
        try
        {
            for (int i = 0; i < n; i++)
            {
                var (at, after) = PointAlong(r.Points, UnityEngine.Random.value);
                SetPath(r.Game, at, after);
                r.Game.SpawnUnit();
            }
        }
        finally { SetPath(r.Game, start, rest); }
    }

    /// <summary>The point a share of the way along a line of points, by distance, and the points after it.</summary>
    internal static (GeoPosition at, List<GeoPosition> after) PointAlong(List<GeoPosition> pts, double share)
    {
        double total = LengthNm(pts), goal = share * total, run = 0;
        for (int i = 1; i < pts.Count; i++)
        {
            double leg = Nm(pts[i - 1], pts[i]);
            if (run + leg >= goal && leg > 0)
            {
                double t = (goal - run) / leg;
                var at = new GeoPosition(pts[i - 1]._latitude + (pts[i]._latitude - pts[i - 1]._latitude) * t,
                                         pts[i - 1]._longitude + (pts[i]._longitude - pts[i - 1]._longitude) * t);
                return (at, pts.Skip(i).ToList());
            }
            run += leg;
        }
        return (pts[0], pts.Skip(1).ToList());
    }

    internal static double LengthNm(List<GeoPosition> pts)
    {
        double nm = 0;
        for (int i = 1; i < pts.Count; i++) nm += Nm(pts[i - 1], pts[i]);
        return nm;
    }

    internal static double Nm(GeoPosition a, GeoPosition b) => a.HeadingRangeMeters(b).range / 1852.0;

    /// <summary>
    /// Moves the merchant ships on through a time jump. Each sails on along its waypoints at its speed as ordered, or
    /// Knots, and leaves if that takes it past the end of its lane. Then the ships that would have set out on each lane
    /// during the jump are put where they would be: see CivilJump.
    /// </summary>
    internal static void Jump(double hours)
    {
        int moved = 0, gone = 0, added = 0;
        foreach (var o in Merchants().ToList())
        {
            double knots = o.Speed.GetDemandedSpeedInKnots(o);
            if (CivilJump.Advance(o, (knots > 1 ? knots : Knots) * hours)) moved++;
            else gone++;
        }
        foreach (var r in routes)
        {
            double knots = CivilJump.Knots(r.Game);
            var m = new CivilJump.Model { Points = r.Points, Nm = r.Nm, Knots = double.IsNaN(knots) ? Knots : knots };
            added += CivilJump.Arrivals(r.Game, m, hours);
        }
        Entry.Log.LogInfo($"Time jump: {moved} merchant ships moved on, {gone} reached the end of their lane, {added} set out.");
    }

    /// <summary>Merchant ships no route sails, as those a save brought back, leave once they reach the end of their lane.</summary>
    static void Sweep()
    {
        var sailed = new HashSet<ObjectBase>(routes.SelectMany(r => r.Game.ActiveUnits));
        foreach (var o in Merchants().Where(o => !sailed.Contains(o) && o.GetNumberOfWaypoints() < 1).ToList())
            o.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
        foreach (var r in routes.Where(r => r.Port != null))
            foreach (var o in r.Game.ActiveUnits.Where(o => o != null && !o.IsDestroyed && o.GetNumberOfWaypoints() == 1 && CivilJump.NmLeft(o) < ArrivedNm).ToList())
                o.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
    }

    /// <summary>Civilian ships and aircraft each side's forces have hit, each counted once, and how many of them the campaign
    /// has been told of.</summary>
    internal static readonly MerchantTally MerchantHits = new MerchantTally();

    internal sealed class MerchantTally
    {
        public readonly HashSet<ObjectBase> Human = new HashSet<ObjectBase>(), Computer = new HashSet<ObjectBase>();
        public int HumanReported, ComputerReported;

        public void Clear()
        {
            Human.Clear();
            Computer.Clear();
            HumanReported = ComputerReported = 0;
        }
    }

    /// <summary>Tells the campaign of civilians hit since the last step.</summary>
    public static void Report()
    {
        var t = MerchantHits;
        if (t.Human.Count > t.HumanReported) Session.RunStep($"tactical merchanthit human {t.Human.Count - t.HumanReported}");
        if (t.Computer.Count > t.ComputerReported) Session.RunStep($"tactical merchanthit computer {t.Computer.Count - t.ComputerReported}");
        (t.HumanReported, t.ComputerReported) = (t.Human.Count, t.Computer.Count);
    }

    /// <summary>A blast that reaches a civilian ship or aircraft counts it against the side whose unit fired.</summary>
    [HarmonyPatch(typeof(Blastzone), "OnHitUnit")]
    static class CivilianHit
    {
        static readonly AccessTools.FieldRef<Blastzone, ObjectBase> Platform = AccessTools.FieldRefAccess<Blastzone, ObjectBase>("_launchPlatform");

        static void Prefix(Blastzone __instance, ObjectBase hitObject)
        {
            try
            {
                if (BattleWatcher.Plan?.Campaign != true || hitObject == null || hitObject.IsDestroyed
                    || hitObject._taskforce != Globals._neutralTaskforce || Globals._neutralTaskforce == null) return;
                if (!(hitObject is Vessel) && !hitObject.IsAirUnit) return;
                var from = Platform(__instance)?._taskforce;
                if (from == Globals._playerTaskforce) MerchantHits.Human.Add(hitObject);
                else if (from == Globals._enemyTaskforce) MerchantHits.Computer.Add(hitObject);
            }
            catch (Exception e)
            {
                Entry.Log.LogWarning($"Civilian hit not counted: {e.Message}");
            }
        }
    }
}
