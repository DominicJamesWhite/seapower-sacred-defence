using System;
using System.Collections.Generic;
using System.Linq;
using SacredDefence;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Signs of civilian life at the place, from tools/life.csv, run by the game's own civilian routes as merchant ships are:
/// <list type="bullet">
/// <item>Fishing boats sail from a named fishing port out to a fishing ground, stop there to fish, and sail home. Boats
/// with no named port come in from the outer sea areas and leave there. A trip lasts as long as a source says, or
/// Tuning.DefaultTripHours. Their kinds suit the region.</item>
/// <item>Airliners fly to and from each civil airport on the map, along a few fixed bearings, from and to a point
/// CivilLife.RouteKm away.</item>
/// <item>Whales of the kind a source records swim near the place it names. The game moves them itself.</item>
/// <item>In war, fewer boats sail and far fewer airliners fly: Campaign.FishingShare and Campaign.FlightShare.</item>
/// </list>
/// A boat or airliner hit counts against the side that fired, as a merchant ship does (Traffic.CivilianHit).
/// </summary>
static class CivilLife
{
    sealed class Route
    {
        public CivilianRoute Game;
        public List<GeoPosition> Points;
        public bool Air;
        /// <summary>For an airliner route: the civil airfield it lands at or takes off from, or null if the map has none.</summary>
        public ObjectBase Field;
        public SacredDefence.Life Life;
        /// <summary>Hours a boat stops on its ground.</summary>
        public double FishingHours;
        /// <summary>Units this route keeps on the map a day before war cuts them.</summary>
        public double PerDay;
    }

    /// <summary>A fishing boat's speed for sizing its route: a design choice near a small boat's cruise.</summary>
    const double BoatKnots = 8;
    /// <summary>How far out a fishing ground lies from its port, and how far out an airliner appears. Design choices.</summary>
    const double GroundKm = 40, RouteKm = 250;
    /// <summary>Fixed bearings each airport's airliners use, one route each way on each. A design choice.</summary>
    const int AirBearings = 3;
    /// <summary>How far out an arriving airliner's last waypoint lies, on its bearing, before it turns in to land. A
    /// design choice: it then comes in from its own side, not from overhead.</summary>
    const double ApproachKm = 30;
    /// <summary>How near its airport the mission's civil airfield must be to be taken for it.</summary>
    const double FieldSearchKm = 15;

    static readonly List<Route> routes = new List<Route>();
    static bool built;
    static double boatShare = -1, flightShare = -1;
    /// <summary>The campaign hour the rates were last set for: they follow the hour of the day and the date.</summary>
    static DateTime ratesAt;
    static DateTime now;

    internal static void Drop()
    {
        routes.Clear();
        built = false;
        boatShare = flightShare = -1;
        ratesAt = default;
        whales.Clear();
        identified.Clear();
        fishing.Clear();
        outbound.Clear();
    }

    internal static void Tick(Campaign c, BattlePlan plan)
    {
        if (!built)
        {
            if (!Singleton<SceneCreator>.InstanceExists(false) || !Singleton<SceneCreator>.Instance.IsLoadingDone
                || Globals._neutralTaskforce == null || !Singleton<MissionManager>.InstanceExists(false)) return;
            built = true;
            try { Build(c, plan); }
            catch (Exception e) { Entry.Log.LogWarning($"Signs of life: {e}"); }
        }
        now = c.Now;
        var hour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
        Fish();
        if (Time.realtimeSinceStartup >= nextIdentify)
        {
            nextIdentify = Time.realtimeSinceStartup + 2f;
            Identify(c);
            Unhome();
        }
        if (hour != ratesAt || Math.Abs(c.FishingShare - boatShare) > 0.005 || Math.Abs(c.FlightShare - flightShare) > 0.005)
        {
            (boatShare, flightShare) = (c.FishingShare, c.FlightShare);
            foreach (var r in routes) SetRate(r);
            if (hour.Date != ratesAt.Date) Whales(c, plan);
            ratesAt = hour;
        }
    }

    static void Build(Campaign c, BattlePlan plan)
    {
        // A save brings back the airliner routes, as the game reloads aircraft routes, so they are made afresh here.
        Singleton<MissionManager>.Instance._civilianRoutes.RemoveAll(r => r._name != null && (r._name.StartsWith("Airliners ") || r._name.StartsWith("Fishing boats")));
        var life = c.Life;
        if (life.Length == 0) return;
        now = c.Now;
        var t = c.Theatre;
        var sea = Sea(t);
        if (sea.Count < 3) return;
        GeoPosition At(int a) { var (lat, lon) = plan.LatLonOf(t.Areas[a].X, t.Areas[a].Y); return new GeoPosition(lat, lon); }
        double Km(int a, double x, double y) => AreaKm(t, a, x, y);
        int Nearest(double x, double y) => sea.OrderBy(a => Km(a, x, y)).First();
        bool OnMap(Life l) => OnMapOf(t, sea, l);
        // The outer sea areas, a quarter of them, where boats with no port come and go.
        double cx = sea.Average(a => t.Areas[a].X), cy = sea.Average(a => t.Areas[a].Y);
        var outer = sea.OrderByDescending(a => Km(a, cx, cy)).Take(Math.Max(1, sea.Count / 4)).ToList();
        var rnd = new System.Random(c.Seed ^ 0x5eed);
        bool fresh = !Civilians().Any(o => o.GetNumberOfWaypoints() > 0 && o._obp._objectIniName.StartsWith("civ_fv_"));

        var boats = BoatTypes(c.Theatre.Place?.Name);
        foreach (var l in life.Where(l => l.Kind == LifeKind.Fishing && l.MapBoats > 0 && (!l.HasPlace || OnMap(l))))
        {
            int home = l.HasPlace ? Nearest(t.KmOf(l.Lat, l.Lon).x, t.KmOf(l.Lat, l.Lon).y) : -1;
            int n = Math.Min(l.MapBoats, 4);
            for (int i = 0; i < n; i++)
            {
                int start = home >= 0 ? home : outer[rnd.Next(outer.Count)];
                var near = sea.Where(a => a != start && Km(a, t.Areas[start].X, t.Areas[start].Y) <= GroundKm).ToList();
                if (near.Count < 2) near = sea.Where(a => a != start).OrderBy(a => Km(a, t.Areas[start].X, t.Areas[start].Y)).Take(4).ToList();
                int end = home >= 0 ? home : outer[rnd.Next(outer.Count)];
                // Out to one ground, stop there to fish, and home. The stop takes what the trip leaves after steaming.
                var pts = new List<GeoPosition> { At(start), At(near[rnd.Next(near.Count)]), At(end) };
                double steaming = Traffic.LengthNm(pts) / BoatKnots;
                double trip = double.IsNaN(l.TripHours) ? Tuning.DefaultTripHours : l.TripHours;
                double hours = Math.Max(trip, steaming);
                var r = Add($"Fishing boats, {(l.HasPlace ? l.Name : "at sea")} {i + 1}", ObjectBase.ObjectType.Vessel, boats, pts,
                    perDay: (double)l.MapBoats / n * 24 / Math.Max(1, hours), cap: (int)Math.Ceiling((double)l.MapBoats / n) + 1, life: l);
                r.FishingHours = hours - steaming;
                if (fresh && l.InSeason(now)) Fill(r, (double)l.MapBoats / n * c.FishingShare);
            }
        }

        var jets = AirlinerTypes();
        foreach (var l in life.Where(l => l.Kind == LifeKind.Airport && l.MapFlightsPerDay > 0 && OnMap(l)))
        {
            var airport = new GeoPosition(l.Lat, l.Lon);
            var deck = FieldNear(airport);
            var field = deck?._geoPosition ?? airport;
            double first = rnd.NextDouble() * 360;
            for (int i = 0; i < AirBearings; i++)
            {
                double bearing = first + i * 360.0 / AirBearings;
                var far = Away(field, bearing, RouteKm);
                double perDay = l.MapFlightsPerDay / AirBearings / 2;
                var to = Add($"Airliners to {l.Name} {i + 1}", ObjectBase.ObjectType.Aircraft, jets, new List<GeoPosition> { far, field }, perDay, cap: 3, air: true, life: l);
                var from = Add($"Airliners from {l.Name} {i + 1}", ObjectBase.ObjectType.Aircraft, jets, new List<GeoPosition> { field, far }, perDay, cap: 3, air: true, life: l);
                if (deck == null) continue;
                // Arrivals fly in on their bearing and land; departures take off and fly out. The game's own civilian
                // routes do both: DespawnAt lands a unit at the end of its route, SpawnFrom launches it from a deck.
                to.Field = from.Field = deck;
                Traffic.SetPath(to.Game, far, new List<GeoPosition> { Away(field, bearing, ApproachKm) });
                (to.Game._destinationObj, to.Game._requiresDestinationObj) = (deck, true);
                (from.Game._homeBase, from.Game._requiresHomeBase) = (deck, true);
            }
        }

        whales = life.Where(l => l.Kind == LifeKind.Whale && OnMap(l)).Select(l => (l, At(Nearest(t.KmOf(l.Lat, l.Lon).x, t.KmOf(l.Lat, l.Lon).y)))).ToList();
        whaleRnd = rnd;
        Whales(c, plan);

        (boatShare, flightShare) = (c.FishingShare, c.FlightShare);
        Entry.Log.LogInfo($"Signs of life: {routes.Count(r => !r.Air)} fishing routes, {routes.Count(r => r.Air)} airliner routes, "
                          + $"{routes.Where(r => r.Field != null).Select(r => r.Field).Distinct().Count()} civil airfields"
                          + (fresh ? $", {Civilians().Count(o => o._obp._objectIniName.StartsWith("civ_fv_"))} boats placed." : "."));
    }

    /// <summary>An airliner's speed, in knots, until one is seen. A modelling choice.</summary>
    const double AirlinerKnots = 450;

    /// <summary>
    /// Moves the boats and airliners on through a time jump: see CivilJump.
    /// <list type="bullet">
    /// <item>A boat on its way out reaches its ground and fishes there if the time allows, and sails home after its full
    /// fishing time. A boat fishing fishes for what is left of its time first. One past the end of its trip has gone home.</item>
    /// <item>An airliner that would have reached the end of its route has gone. One that would not stays where it is: at
    /// their speed, none but those on the shortest jumps.</item>
    /// <item>Boats and airliners that would have set out during the jump are put where they would be.</item>
    /// </list>
    /// </summary>
    internal static void Jump(double hours)
    {
        double clock = GameTime.missionElapsedTime;
        int moved = 0, gone = 0, added = 0;
        foreach (var r in routes)
        {
            var route = r;
            CivilJump.Model Model(double kn) => new CivilJump.Model
            {
                Points = route.Points, Nm = Traffic.LengthNm(route.Points), Knots = kn,
                StopAt = !route.Air && route.FishingHours > 0 ? 1 : -1, StopHours = route.FishingHours,
            };
            double guess = r.Air ? AirlinerKnots : BoatKnots, knots = CivilJump.KnownKnots(r.Game);
            if (double.IsNaN(knots)) knots = guess;
            var m = Model(knots);
            foreach (var o in r.Game.ActiveUnits.Where(CivilJump.Alive).ToList())
            {
                if (r.Air)
                {
                    if (CivilJump.NmLeft(o) <= knots * hours)
                    {
                        o.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
                        gone++;
                    }
                    continue;
                }
                double age = m.StopAt >= 0 && fishing.TryGetValue(o, out double until) && until > 0
                    ? m.AgeStopped(Math.Max(0, (until - clock) / 3600))
                    : m.Age(CivilJump.NmLeft(o), afterStop: m.StopAt >= 0 && CivilJump.Tasks(o).Count <= 1);
                if (Place(o, m, age + hours, clock)) moved++;
                else gone++;
            }
            added += CivilJump.Arrivals(r.Game, Model, guess, hours, r.Air ? null : (o, model, age) => Place(o, model, age, clock, moved: false));
        }
        Entry.Log.LogInfo($"Time jump: {moved} boats moved on, {gone} boats and airliners done, {added} set out.");
    }

    /// <summary>Puts a boat where the model has it some hours after setting out, fishing or sailing, and notes which for
    /// Fish. One past the end of its trip is removed; returns false then. A boat just set out is in place already.</summary>
    static bool Place(ObjectBase o, CivilJump.Model m, double age, double clock, bool moved = true)
    {
        if (age >= m.Hours)
        {
            o.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
            return false;
        }
        var (nm, stopLeft) = m.At(age);
        outbound.Remove(o);
        if (double.IsNaN(nm))
        {
            if (moved) CivilJump.Move(o, m.Points[m.StopAt], m.Points.Count - 1 - m.StopAt);
            o.setTelegraph(0);
            fishing[o] = clock + stopLeft * 3600;
            return true;
        }
        if (moved)
        {
            var (at, after) = m.Along(nm);
            CivilJump.Move(o, at, after.Count);
        }
        if (m.PastStop(age))
        {
            o.setTelegraph(3);
            fishing[o] = -1;
        }
        else
        {
            fishing.Remove(o);
            if (m.StopAt >= 0) outbound.Add(o);
        }
        return true;
    }

    /// <summary>Whale places on the map, each with the sea point its whales start from.</summary>
    static List<(SacredDefence.Life life, GeoPosition at)> whales = new();
    static System.Random whaleRnd = new System.Random();

    /// <summary>Boats stopped on their ground, with the game time, in seconds, at which each heads home.</summary>
    static readonly Dictionary<ObjectBase, double> fishing = new();
    /// <summary>Boats seen still on their way out, so a boat that reaches its ground fishes for the whole time.</summary>
    static readonly HashSet<ObjectBase> outbound = new();
    /// <summary>How near its ground a boat found after a load must be to count as fishing there. A design choice: a
    /// stopped boat barely drifts, and one sailing home at 8 knots is past this in 15 minutes.</summary>
    const double OnGroundNm = 2;

    /// <summary>
    /// A boat that reaches its ground stops there (All Stop) for its fishing time, then sails home on its route at the
    /// civil routes' Telegraph 3. This runs every tick, so the mod, not the route, ends the stop. The timers are not
    /// saved: after a load, a boat on its ground fishes for a random part of the time, and one away from it sails on home. Stopped, not trawling slowly, is a design choice: the game's routes cannot circle a ground.
    /// </summary>
    static void Fish()
    {
        double clock = GameTime.missionElapsedTime;
        foreach (var r in routes.Where(r => !r.Air && r.FishingHours > 0))
            foreach (var boat in r.Game.ActiveUnits.ToList())
            {
                if (boat == null || boat.IsDestroyed) continue;
                int left = boat.GetNumberOfWaypoints();
                if (left >= 2) { outbound.Add(boat); continue; }
                if (left != 1) continue;
                if (fishing.TryGetValue(boat, out double until))
                {
                    if (until > 0 && clock >= until) { boat.setTelegraph(3); fishing[boat] = -1; }
                    continue;
                }
                bool arrived = outbound.Remove(boat);
                if (!arrived && (boat._geoPosition == null || Traffic.Nm(boat._geoPosition, r.Points[1]) > OnGroundNm))
                {
                    // Not seen sailing out and away from its ground: it was sailing home when the mission was saved.
                    fishing[boat] = -1;
                    continue;
                }
                fishing[boat] = clock + r.FishingHours * 3600 * (arrived ? 1 : UnityEngine.Random.value);
                boat.setTelegraph(0);
            }
        foreach (var gone in fishing.Keys.Where(b => b == null || b.IsDestroyed).ToList()) fishing.Remove(gone);
        outbound.RemoveWhere(b => b == null || b.IsDestroyed);
    }

    /// <summary>Whales are there in their sourced months. They are saved with the mission, so each day only the
    /// difference is made up: whales added as their season starts, and taken away as it ends.</summary>
    static void Whales(Campaign c, BattlePlan plan)
    {
        var objects = Singleton<ObjectsManager>.Instance;
        foreach (var (l, at) in whales)
        {
            var here = objects._listOfAllObjects.OfType<Biologic>().Where(b => b != null && !b.IsDestroyed && b._obp?._objectIniName == l.Name).ToList();
            if (!l.InSeason(now))
            {
                foreach (var b in here) b.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
                continue;
            }
            for (int i = here.Count; i < Tuning.WhalesPerPlace; i++)
                objects.createBiologic($"Variant{1 + whaleRnd.Next(4)}", l.Name, objects._listOfAllObjects.Count + 1,
                    Singleton<SceneCreator>.Instance.GeoCenterPosition, at, 2, new Vector3(0, (float)(whaleRnd.NextDouble() * 360), 0), Globals._neutralTaskforce);
        }
    }

    static Route Add(string name, ObjectBase.ObjectType type, List<string> types, List<GeoPosition> pts, double perDay, int cap, bool air = false, SacredDefence.Life life = null)
    {
        var list = Singleton<MissionManager>.Instance._civilianRoutes;
        var game = new CivilianRoute
        {
            _index = list.Count == 0 ? 1 : list.Max(x => x._index) + 1,
            _name = name,
            _spawnedUnitTaskforce = Globals._neutralTaskforce,
            _unitsType = type,
            _allowedUnits = types.ToList(),
            _allowedUnitsData = string.Join(",", types),
            _allowedNations = new List<string> { "All" },
            _allowedNationsData = "All",
            _allowedLoadouts = new List<string> { "all" },
            _allowedLoadoutsData = "all",
            _repeatable = true,
            _radarsActive = air,
            _startTime = GameTime.missionElapsedTime,
        };
        game._section = $"CivilianRoute{game._index}";
        game._initialMaxUnits = game._maxUnits = cap;
        Traffic.SetPath(game, pts[0], pts.Skip(1).ToList());
        var r = new Route { Game = game, Points = pts, Air = air, PerDay = perDay, Life = life };
        SetRate(r);
        list.Add(game);
        routes.Add(r);
        return r;
    }

    static void SetRate(Route r)
    {
        double time = r.Life == null ? 1 : r.Air ? r.Life.AirFactor(now) : r.Life.BoatFactor(now);
        double perDay = r.PerDay * time * (r.Air ? flightShare < 0 ? 1 : flightShare : boatShare < 0 ? 1 : boatShare);
        r.Game._disabled = perDay < 1e-3 || r.Game._allowedUnits.Count == 0;
        if (r.Game._disabled) return;
        float interval = (float)(86400 / perDay);
        r.Game._spawnInterval = new Vector2(interval * 0.5f, interval * 1.5f);
        if (r.Game._currentSpawnInterval > r.Game._spawnInterval.y || r.Game._currentSpawnInterval < r.Game._spawnInterval.x * 0.5f)
            r.Game._currentSpawnInterval = UnityEngine.Random.Range(r.Game._spawnInterval.x, r.Game._spawnInterval.y);
    }

    /// <summary>Places a fresh mission's boats on their grounds, so the sea is not empty for the first hours.</summary>
    static void Fill(Route r, double boats)
    {
        var (start, rest) = (r.Game._spawnGeoPosition, r.Game._waypoints);
        try
        {
            for (int i = 0; i < (int)Math.Round(boats); i++)
            {
                // Boats spend most of a trip on their ground, so a fresh mission finds them there, part way through.
                var (at, after) = r.FishingHours > 0 ? (r.Points[1], r.Points.Skip(2).ToList()) : Traffic.PointAlong(r.Points, UnityEngine.Random.value);
                Traffic.SetPath(r.Game, at, after);
                r.Game.SpawnUnit();
            }
        }
        finally { Traffic.SetPath(r.Game, start, rest); }
    }

    /// <summary>A point a distance away on a bearing, on a flat map, which is near enough over a few hundred km.</summary>
    static GeoPosition Away(GeoPosition from, double bearing, double km)
    {
        double b = bearing * Math.PI / 180;
        double lat = from._latitude + km * Math.Cos(b) / 111.32;
        double lon = from._longitude + km * Math.Sin(b) / (111.32 * Math.Cos(from._latitude * Math.PI / 180));
        return new GeoPosition(lat, lon);
    }

    /// <summary>The game's fishing boats that suit a place: dhows in the Arabian seas, sampans and crab boats in East Asia,
    /// stern trawlers in the South Atlantic and the game's general fishing boats and side trawlers elsewhere. A design
    /// choice.</summary>
    static List<string> BoatTypes(string place)
    {
        string[] kinds = place switch
        {
            "Strait of Hormuz" or "Bab el-Mandeb" or "Gulf of Suez and Strait of Tiran" or "Shatt al-Arab" or "Palk Strait" => new[] { "civ_fv_dhow" },
            "Northern Limit Line" => new[] { "civ_fv_crabboat" },
            "Gulf of Tonkin" or "Strait of Malacca" or "Sulu and Celebes Seas" or "Spratly Islands" or "Taiwan Strait" or "Korea Strait" => new[] { "civ_fv_sampan", "civ_fv_fishingboat_" },
            "Falkland Islands" => new[] { "civ_fv_sterntrawler_" },
            _ => new[] { "civ_fv_fishingboat_", "civ_fv_sidetrawler" },
        };
        var all = Singleton<UnitMetadataProvider>.Instance.UnitData.Keys.Where(k => k.Item1 == "vessels").Select(k => k.Item2).Distinct().ToList();
        var types = all.Where(n => kinds.Any(k => n.StartsWith(k))).OrderBy(n => n).ToList();
        return types.Count > 0 ? types : all.Where(n => n.StartsWith("civ_fv_")).ToList();
    }

    static List<string> Types(string folder, string[] names)
    {
        var data = Singleton<UnitMetadataProvider>.Instance.UnitData;
        return names.Where(n => data.ContainsKey((folder, n))).ToList();
    }

    /// <summary>The game's airliners the routes fly, those the game has.</summary>
    internal static List<string> AirlinerTypes() => Types("aircraft", new[] { "civ_707", "civ_dc-10", "civ_tu-154", "civ_il-62", "civ_il-18" });

    static List<int> Sea(Theatre t) => Enumerable.Range(0, t.Areas.Count).Where(a => t.IsSea(a) && !t.IsPort(a)).ToList();

    static double AreaKm(Theatre t, int a, double x, double y) =>
        Math.Sqrt((t.Areas[a].X - x) * (t.Areas[a].X - x) + (t.Areas[a].Y - y) * (t.Areas[a].Y - y));

    /// <summary>Whether a place is on the map: within two area spacings of a sea area.</summary>
    static bool OnMapOf(Theatre t, List<int> sea, SacredDefence.Life l)
    {
        double spacing = sea.Select(a => sea.Where(b => b != a).Min(b => AreaKm(t, b, t.Areas[a].X, t.Areas[a].Y))).OrderBy(d => d).ElementAt(sea.Count / 2);
        var (x, y) = t.KmOf(l.Lat, l.Lon);
        return sea.Min(a => AreaKm(t, a, x, y)) <= 2 * spacing;
    }

    /// <summary>The civil airports on the map that airliners fly to, each with its place.</summary>
    internal static List<(SacredDefence.Life life, GeoPosition at)> Airports(Campaign c, BattlePlan plan)
    {
        var t = c.Theatre;
        var sea = Sea(t);
        if (sea.Count < 3) return new List<(SacredDefence.Life, GeoPosition)>();
        return c.Life.Where(l => l.Kind == LifeKind.Airport && l.MapFlightsPerDay > 0 && OnMapOf(t, sea, l))
            .Select(l => (l, new GeoPosition(l.Lat, l.Lon))).ToList();
    }

    /// <summary>Where the mission puts an airport's civil airfield: at the airport, or, if a side's airfield stands within
    /// sharedKm of it, offsetKm from that one, on the line from the nearest sea area through the airport, so inland.</summary>
    internal static GeoPosition CivilFieldAt(Campaign c, BattlePlan plan, GeoPosition airport, List<GeoPosition> military, double sharedKm, double offsetKm)
    {
        var near = military.Where(m => airport.HeadingRangeMeters(m).range / 1000 <= sharedKm).ToList();
        if (near.Count == 0) return airport;
        var t = c.Theatre;
        var sea = Sea(t);
        var (x, y) = t.KmOf(airport._latitude, airport._longitude);
        double bearing = 0;
        if (sea.Count > 0)
        {
            int a = sea.OrderBy(s => AreaKm(t, s, x, y)).First();
            var (lat, lon) = plan.LatLonOf(t.Areas[a].X, t.Areas[a].Y);
            bearing = new GeoPosition(lat, lon).HeadingRangeMeters(airport).heading;
        }
        return Away(near[0], bearing, offsetKm);
    }

    /// <summary>The neutral airfield nearest an airport, within FieldSearchKm, or null.</summary>
    static ObjectBase FieldNear(GeoPosition airport) =>
        Singleton<ObjectsManager>.Instance._listOfAllObjects
            .Where(o => o is LandUnit && o != null && !o.IsDestroyed && o._taskforce == Globals._neutralTaskforce
                        && o._obp?._flightDeck != null && o._geoPosition != null
                        && airport.HeadingRangeMeters(o._geoPosition).range / 1000 <= FieldSearchKm)
            .OrderBy(o => airport.HeadingRangeMeters(o._geoPosition).range).FirstOrDefault();

    static float nextIdentify;
    /// <summary>The map contact each civilian was last identified on, for each side, so each is done once.</summary>
    static readonly Dictionary<(ObjectBase, Taskforce), Vehicle> identified = new();

    /// <summary>
    /// Civilian traffic a side expects is identified as soon as that side's sensors pick it up, in peace and in war, as the
    /// game's own CAP does when a contact answers its call (Utils.RevealContactToObject, "Comms", identify). Anything else
    /// stays unknown until the side identifies it.
    /// </summary>
    static void Identify(Campaign c)
    {
        var bound = Traffic.PortBound(c);
        foreach (var tf in new[] { Globals._playerTaskforce, Globals._enemyTaskforce })
        {
            var host = tf?._taskforceUnits?.FirstOrDefault(u => u != null && !u.IsDestroyed && u._geoPosition != null);
            if (host == null) continue;
            foreach (var o in Civilians())
            {
                if (!Expected(o, tf, bound)) continue;
                var seen = o.GetMapVehicle(tf);
                if (seen == null || seen.Identified.Value) continue;
                if (identified.TryGetValue((o, tf), out var done) && done == seen) continue;
                try
                {
                    Utils.RevealContactToObject(host, o, "Comms", 3);
                    identified[(o, tf)] = seen;
                }
                catch (Exception e)
                {
                    Entry.Log.LogWarning($"Civilian not identified: {e.Message}");
                    return;
                }
            }
        }
        foreach (var k in identified.Keys.Where(k => k.Item1 == null || k.Item1.IsDestroyed).ToList()) identified.Remove(k);
    }

    /// <summary>Whether a side expects a civilian. Every side expects airliners, which fly filed flight plans and answer
    /// radar with civil transponder codes. A side expects a merchant ship bound for or leaving one of its own ports, whose
    /// agents and port authorities know it is coming. It checks every other ship itself: through traffic, the other
    /// side's port traffic and fishing boats.</summary>
    static bool Expected(ObjectBase o, Taskforce tf, Dictionary<ObjectBase, bool> bound) =>
        o.IsAirUnit || bound.TryGetValue(o, out bool human) && human == (tf == Globals._playerTaskforce);

    /// <summary>An airliner that took off from a civil airfield belongs to it, and the game would fly it back there at the
    /// end of its route. Once in the air it is let go, so it leaves the map instead.</summary>
    static void Unhome()
    {
        foreach (var o in Civilians())
            if (o is Aircraft { _isInFlight: true } && o._homeBase != null && o.GetNumberOfWaypoints() > 0
                && o.CurrentOrder.Value?.OrderType != global::SeaPower.Order.Type.ReturnToBase)
                o._homeBase = null;
    }

    /// <summary>The neutral boats, airliners and whales. Land units are left out: a closed national site, such as an oil rig
    /// or a bridge, stands on the neutral side with a civ_ model.</summary>
    static IEnumerable<ObjectBase> Civilians() =>
        Singleton<ObjectsManager>.Instance._listOfAllObjects.Where(o => o != null && !o.IsDestroyed && o._taskforce == Globals._neutralTaskforce
                                                                        && !(o is LandUnit) && o._obp?._objectIniName?.StartsWith("civ_") == true);

    /// <summary>Boats and airliners no route runs, as those a save brought back, leave once they reach their last point.</summary>
    internal static void Sweep()
    {
        var sailed = new HashSet<ObjectBase>(routes.SelectMany(r => r.Game.ActiveUnits));
        // An airliner coming in to land has no waypoints left and no route: the game has handed it to its airfield.
        foreach (var o in Civilians().Where(o => !o._obp._objectIniName.StartsWith("civ_ms_") && !sailed.Contains(o) && o.GetNumberOfWaypoints() < 1
                                                 && o.CurrentOrder.Value?.OrderType != global::SeaPower.Order.Type.ReturnToBase).ToList())
            o.destroyObject(keepInFlightEffectAlive: false, score: false, TacView.TCEvent.LeftArea);
    }
}
