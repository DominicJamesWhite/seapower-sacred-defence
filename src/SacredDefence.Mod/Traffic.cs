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
/// <item>Each lane gets a route each way, or one for a one-way lane. The game spawns a merchant ship at the start every so
/// often, sails it along the lane and removes it at the end. Tankers and other trading ships each have their own route,
/// in the share a source gives for the lane or port (tools/research/tankers.md), or the place's own where none does.</item>
/// <item>The spawn interval follows the lane's real sailings (tools/sailings.csv) and the ports' calls (tools/ports.csv),
/// times the share of its kind of trade that sails today (Campaign.SailingShareOf). Each ship on the map is one real ship, until the map would
/// have more than Tuning.MerchantShipsAtSeaMost at sea at once; then each stands for as many as keeps it to that.</item>
/// <item>Each lane and port keeps its real share of the map's ships. A map with fewer than
/// Tuning.MerchantShipsAtSeaLeast at sea shows all of them more often, to that many.</item>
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
        /// <summary>The share of the lane's or port's ships this route carries: its tankers or the rest.</summary>
        public double Share = 1;
        /// <summary>Whose trade the route's ships are: through traffic on a lane, a side's own to and from its ports.</summary>
        public Trade Trade;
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
    /// <summary>Real ships each ship on the map stands for: 1, more on a map so busy it would pass
    /// Tuning.MerchantShipsAtSeaMost at sea at once, or less on one so quiet it would have fewer than
    /// Tuning.MerchantShipsAtSeaLeast.</summary>
    static double perShip = 1;
    static bool built;
    /// <summary>The sailing shares the rates were last set for, as text.</summary>
    static string rateShares;
    /// <summary>Whether lane ships last spawned as intruders.</summary>
    static bool intruding;
    static float nextSweep;
    /// <summary>The campaign date the rates were last set for: a lane busier in part of the year follows the date.</summary>
    static DateTime ratesOn, now;

    public static void Drop()
    {
        routes.Clear();
        perShip = 1;
        built = false;
        rateShares = null;
        intruding = false;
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
        now = c.Now;
        string shares = Shares(c);
        if (shares != rateShares || now.Date != ratesOn)
        {
            foreach (var r in routes) SetRate(r, c.SailingShareOf(r.Trade));
            (rateShares, ratesOn) = (shares, now.Date);
        }
        // Through ships that set out after an exclusion zone is declared are intruders. Those already under way keep their
        // side and finish their passage, as a declared zone gives notice: Britain announced the Falklands Maritime
        // Exclusion Zone on 7 April 1982 to take effect on 12 April.
        if (TradeSides.Excluding(c) != intruding)
        {
            intruding = !intruding;
            foreach (var r in routes.Where(r => r.Trade == Trade.Through))
                r.Game._spawnedUnitTaskforce = TradeSides.For(c, intruding ? Trade.Intruder : Trade.Through);
        }
        if (Time.realtimeSinceStartup >= nextSweep)
        {
            nextSweep = Time.realtimeSinceStartup + 10f;
            Sweep();
            CivilLife.Sweep();
        }
    }

    /// <summary>Each kind of trade's sailing share, as text, to tell when one changes.</summary>
    static string Shares(Campaign c) =>
        FormattableString.Invariant($"{c.SailingShareOf(Trade.Through):0.000}|{c.SailingShareOf(Trade.Defender):0.000}|{c.SailingShareOf(Trade.Attacker):0.000}");

    /// <summary>The merchant ships on the map: those on any civilian side, the trade sides as well as the neutral one.</summary>
    static IEnumerable<ObjectBase> Merchants() =>
        Singleton<ObjectsManager>.Instance._listOfAllObjects.Where(o => o is Vessel && o != null && !o.IsDestroyed
            && o._taskforce?.IsCivilian == true && o._obp?._objectIniName?.StartsWith("civ_ms_") == true);

    static void Build(Campaign c)
    {
        now = c.Now;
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
        Kinds(c, types);
        foreach (var lane in lanes)
            foreach (bool forward in lane.OneWay ? new[] { true } : new[] { true, false })
            {
                var pts = (forward ? lane.Points : lane.Points.Reverse()).Select(p => new GeoPosition(p.lat, p.lon)).ToList();
                AddRoutes(list, $"Merchant traffic, lane {lane.Index + 1}", pts, lane.TankerShare, TradeSides.For(c, Trade.Through), r => (r.Lane, r.Trade) = (lane, Trade.Through));
            }
        Ports(c, types, list);
        Scale();
        foreach (var r in routes)
        {
            r.Game._initialMaxUnits = r.Game._maxUnits = (int)Math.Ceiling(r.Nm / Knots * PerDay(r, 1) / 24 * 2) + 2;
            SetRate(r, c.SailingShareOf(r.Trade));
        }
        if (fresh) Fill(c);
        rateShares = Shares(c);
        Entry.Log.LogInfo($"Merchant traffic: {routes.Count} routes on {lanes.Length} lanes and {c.TradePorts.Length} ports, {types.Count} ship types, "
                          + $"{routes.Sum(RealAtSea):0.0} real ships at sea, each map ship for {perShip:0.0}"
                          + (fresh ? $", {Merchants().Count()} ships placed." : ", ships from the save kept."));
    }

    /// <summary>The game's tankers, and its other trading ships. Liners and ferries are left out: the counts are of
    /// trading ships.</summary>
    static readonly string[] TankerTypes = { "civ_ms_ritina", "civ_ms_sealift_pacific" }, NotTrading = { "civ_ms_ivan_franko", "civ_ms_roro_ferry" };
    static List<string> tankers = new(), cargo = new();
    /// <summary>The tanker share for a lane or port no source gives: the place's own, from those it does give, weighted
    /// by their ships; NaN if none.</summary>
    static double placeTankers = double.NaN;

    static void Kinds(Campaign c, List<string> types)
    {
        tankers = types.Where(t => TankerTypes.Contains(t)).ToList();
        cargo = types.Where(t => !TankerTypes.Contains(t) && !NotTrading.Contains(t)).ToList();
        var known = c.Lanes.Where(l => !double.IsNaN(l.TankerShare)).Select(l => (l.PerDay, l.TankerShare))
            .Concat(c.TradePorts.Where(p => !double.IsNaN(p.TankerShare)).Select(p => (p.PerDay, p.TankerShare))).ToList();
        double total = known.Sum(k => k.PerDay);
        placeTankers = total > 0 ? known.Sum(k => k.PerDay * k.TankerShare) / total : double.NaN;
    }

    /// <summary>Adds a route along the points for each kind of ship it carries, tankers and the rest, each with its share.
    /// With no share known at all, one route carries every type.</summary>
    static void AddRoutes(List<CivilianRoute> list, string name, List<GeoPosition> pts, double tankerShare, Taskforce side, Action<Route> set)
    {
        double share = double.IsNaN(tankerShare) ? placeTankers : tankerShare;
        var kinds = double.IsNaN(share) || tankers.Count == 0 || cargo.Count == 0
            ? new[] { (name, tankers.Concat(cargo).ToList(), 1.0) }
            : new[] { (name, cargo, 1 - share), (name + ", tankers", tankers, share) };
        foreach (var (label, types, part) in kinds)
        {
            if (part <= 0) continue;
            var game = new CivilianRoute
            {
                _index = list.Count + 1,
                _name = label,
                _spawnedUnitTaskforce = side,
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
            var r = new Route { Game = game, Points = pts, Nm = LengthNm(pts), Share = part };
            set(r);
            SetPath(game, pts[0], pts.Skip(1).ToList());
            list.Add(game);
            routes.Add(r);
        }
    }

    /// <summary>
    /// Ships to and from each side's commercial ports, at the port's sourced calls. Each call is a passage in and a passage
    /// out. Ships come in from each lane end that opens onto sea beyond the map, an equal share from each, a design choice,
    /// and go back out the same way. A lane end at a port is not one. A route follows the place's sea areas from the lane's end to the port, and ends OffPortKm off it.
    /// </summary>
    static void Ports(Campaign c, List<string> types, List<CivilianRoute> list)
    {
        var t = c.Theatre;
        GeoPosition Geo((double lat, double lon) p) => new GeoPosition(p.lat, p.lon);
        GeoPosition Centre(int a) => Geo(t.LatLonOf(t.Areas[a].X, t.Areas[a].Y));
        double Km(int a, double x, double y) => Math.Sqrt((t.Areas[a].X - x) * (t.Areas[a].X - x) + (t.Areas[a].Y - y) * (t.Areas[a].Y - y));
        var sea = Enumerable.Range(0, t.Areas.Count).Where(t.IsSea).ToList();
        if (sea.Count < 2) return;
        var ends = c.SeaEntries.ToList();
        if (ends.Count == 0)
        {
            // A place with no lane end open to the sea beyond (Palk Strait): ships come in from the map's edge, from the sea area farthest from the middle in each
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
                    AddRoutes(list, $"Merchant traffic, {(coming ? "to" : "from")} {port.Name}", pts, port.TankerShare, TradeSides.For(c, c.TradeOf(port)),
                        r => (r.Port, r.PortShare, r.Trade) = (port, 1.0 / ends.Count, c.TradeOf(port)));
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

    /// <summary>Real ships a route carries a day, in a normal day of trade.</summary>
    static double RealPerDay(Route r) => r.Share *
        (r.Port != null ? r.Port.PerDay / 2 * r.PortShare
                        : r.Lane.PerDay / (r.Lane.OneWay ? 1 : 2) * Timing.LaneFactor(r.Lane, now));

    /// <summary>Real ships under way on a route at once, in a normal day of trade.</summary>
    static double RealAtSea(Route r) => r.Nm / Knots / 24 * RealPerDay(r);

    /// <summary>Ships a route sets out a day on the map, for the share that sails.</summary>
    static double PerDay(Route r, double share) => RealPerDay(r) / perShip * share;

    /// <summary>Sets how many real ships each map ship stands for: enough to keep the map to
    /// Tuning.MerchantShipsAtSeaMost at sea, and few enough to give it Tuning.MerchantShipsAtSeaLeast.</summary>
    static void Scale()
    {
        double real = routes.Sum(RealAtSea);
        perShip = Math.Max(1, real / Tuning.MerchantShipsAtSeaMost);
        if (real > 0 && real < Tuning.MerchantShipsAtSeaLeast) perShip = real / Tuning.MerchantShipsAtSeaLeast;
    }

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

    /// <summary>Puts the ships that would be under way on the map at random points on its routes, each with the rest of
    /// its route: each on a route chosen by its share of the ships at sea. The whole number expected, and one more by
    /// chance for the part left over; at least one while trade sails.</summary>
    static void Fill(Campaign c)
    {
        var list = routes.Where(r => !r.Game._disabled).ToList();
        var atSea = list.Select(r => r.Nm / Knots * PerDay(r, c.SailingShareOf(r.Trade)) / 24).ToList();
        double total = atSea.Sum();
        if (total <= 0) return;
        int n = (int)Math.Floor(total);
        if (UnityEngine.Random.value < total - n) n++;
        n = Math.Max(1, n);
        for (int i = 0; i < n; i++)
        {
            double pick = UnityEngine.Random.value * total;
            int k = 0;
            while (k < list.Count - 1 && pick > atSea[k]) pick -= atSea[k++];
            var r = list[k];
            var (start, rest) = (r.Game._spawnGeoPosition, r.Game._waypoints);
            try
            {
                var (at, after) = PointAlong(r.Points, UnityEngine.Random.value);
                SetPath(r.Game, at, after);
                r.Game.SpawnUnit();
            }
            finally { SetPath(r.Game, start, rest); }
        }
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
    /// <summary>Updates traffic rates and exclusion-zone taskforces to post-jump campaign state before Jump spawns arrivals.</summary>
    internal static void SyncForJump(Campaign c)
    {
        if (!built || c == null) return;
        now = c.Now;
        string shares = Shares(c);
        if (shares != rateShares || now.Date != ratesOn)
        {
            foreach (var r in routes) SetRate(r, c.SailingShareOf(r.Trade));
            (rateShares, ratesOn) = (shares, now.Date);
        }
        if (TradeSides.Excluding(c) != intruding)
        {
            intruding = !intruding;
            foreach (var r in routes.Where(r => r.Trade == Trade.Through))
                r.Game._spawnedUnitTaskforce = TradeSides.For(c, intruding ? Trade.Intruder : Trade.Through);
        }
    }

    internal static void Jump(Campaign c, double hours)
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
            var route = r;
            bool checkExcl = c != null && r.Trade == Trade.Through && TradeSides.Excluding(c) && !double.IsNaN(c.ExclusionDeclaredMinute);
            // Only spawn Intruder arrivals for the portion of the jump after the exclusion zone took effect.
            double effectiveHours = checkExcl ? Math.Max(0, Math.Min(hours, (c.NowMinutes - c.ExclusionDeclaredMinute) / 60.0)) : hours;
            if (effectiveHours <= 0) continue;
            added += CivilJump.Arrivals(r.Game, knots => new CivilJump.Model { Points = route.Points, Nm = route.Nm, Knots = knots }, Knots, effectiveHours);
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

    /// <summary>Civilian ships and aircraft each side's forces have hit, each counted once with whose trade it was, and how
    /// many of each the campaign has been told of.</summary>
    internal static readonly MerchantTally MerchantHits = new MerchantTally();

    internal sealed class MerchantTally
    {
        public readonly Dictionary<ObjectBase, (bool human, Trade trade)> Hit = new();
        public readonly Dictionary<(bool human, Trade trade), int> Reported = new();

        public void Clear()
        {
            Hit.Clear();
            Reported.Clear();
        }
    }

    /// <summary>Tells the campaign of civilians hit since the last step, by the side that hit them and their trade.</summary>
    public static void Report()
    {
        var t = MerchantHits;
        foreach (var g in t.Hit.Values.GroupBy(v => v).ToList())
        {
            int told = t.Reported.TryGetValue(g.Key, out int n) ? n : 0, count = g.Count();
            if (count <= told) continue;
            Session.RunStep($"tactical merchanthit {(g.Key.human ? "human" : "computer")} {g.Key.trade.ToString().ToLowerInvariant()} {count - told}");
            t.Reported[g.Key] = count;
        }
    }

    /// <summary>A blast that reaches a civilian ship or aircraft counts it against the side whose unit fired, with whose
    /// trade it was by its side.</summary>
    [HarmonyPatch(typeof(Blastzone), "OnHitUnit")]
    static class CivilianHit
    {
        static readonly AccessTools.FieldRef<Blastzone, ObjectBase> Platform = AccessTools.FieldRefAccess<Blastzone, ObjectBase>("_launchPlatform");

        static void Prefix(Blastzone __instance, ObjectBase hitObject)
        {
            try
            {
                var c = Session.Commands?.Campaign;
                if (BattleWatcher.Plan?.Campaign != true || c == null || hitObject == null || hitObject.IsDestroyed
                    || hitObject._taskforce?.IsCivilian != true || hitObject is LandUnit || MerchantHits.Hit.ContainsKey(hitObject)) return;
                if (!(hitObject is Vessel) && !hitObject.IsAirUnit) return;
                var from = Platform(__instance)?._taskforce;
                var trade = TradeSides.TradeOf(c, hitObject._taskforce);
                if (from == Globals._playerTaskforce) MerchantHits.Hit[hitObject] = (true, trade);
                else if (from == Globals._enemyTaskforce) MerchantHits.Hit[hitObject] = (false, trade);
            }
            catch (Exception e)
            {
                Entry.Log.LogWarning($"Civilian hit not counted: {e.Message}");
            }
        }
    }
}
