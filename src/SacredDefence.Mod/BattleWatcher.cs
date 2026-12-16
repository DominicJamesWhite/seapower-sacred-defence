using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Follows a battle fought in Sea Power. Once the mission has loaded, it finds the unit the game made for each campaign
/// ship, submarine and shore site. Then once a second it notes:
/// <list type="bullet">
/// <item>whether each is sunk, how damaged it is, how many missiles and torpedoes it has left, and where it is;</item>
/// <item>how many aircraft of each type each side has left, in the air and on its airfields and carriers, and how many
/// have flown.</item>
/// </list>
/// When the player is back at the main menu, it hands the last notes to the campaign as a "result" order and opens the
/// campaign map again.
/// </summary>
public class BattleWatcher : MonoBehaviour
{
    internal static BattlePlan Plan;
    internal static BattleWatcher Instance { get; private set; }

    void Awake() => Instance = this;

    /// <summary>Follows a game save of the campaign mission as it loads: the units the game makes are found again by type,
    /// and the campaign's clock carries on from the save's time.</summary>
    internal static void Resume(BattlePlan plan)
    {
        Plan = plan;
        var w = Instance;
        if (w == null) return;
        w.watched = null;
        w.inMission = false;
        w.fuelled = true;
        w.stepped = double.NaN;
        w.quietSteps = 0;
        w.held.Clear();
        w.aircraftLeft.Clear();
        w.flown.Clear();
        w.airborne.Clear();
        w.missing.Clear();
        w.airLost.Clear();
        EnemyAirStaff.Drop();
        AirControl.Drop();
        Spectator.Drop();
        Emissions.Drop();
        Formations.Drop();
        HeloControl.Drop();
        SubControl.Drop();
        Reactions.Drop();
        Shipyard.Drop();
        JumpButtons.Drop();
        JumpDisplay.Drop();
        LkpOverlay.Drop();
        StandingMap.Drop();
        StandingColumn.Drop();
        Traffic.Drop();
        Minefields.Drop();
        TerritoryTint.Drop();
        MapAreas.Drop();
        BorderWatch.Drop();
        CivilLife.Drop();
        SeaTasks.Drop();
        NationalSites.Drop();
    }

    sealed class Watched
    {
        public Placed Placed;
        public ObjectBase Unit;
        public int StartRounds;
        /// <summary>Rounds against ships, aircraft and submarines, in WeaponClass's order: at the start, and now.</summary>
        public int[] StartByClass = new int[3], ByClass = new int[3];
        public bool Sunk;
        public double Damage;
        /// <summary>The game has worked out its integrity. Until then, as while a mission waits paused, it reads as 1%.</summary>
        public bool Assessed;
        public int Rounds;
        public double Lat = double.NaN, Lon = double.NaN;
        /// <summary>The last waypoint it has left, if any.</summary>
        public double WaypointLat = double.NaN, WaypointLon = double.NaN;
        public bool Ordered;
        /// <summary>Its loss has been reported to the campaign.</summary>
        public bool Reported;
        /// <summary>The damage and share of rounds left last reported to the campaign. Below zero: none yet.</summary>
        public double ReportedDamage = -1, ReportedLeft = -1;
        public string ReportedClasses;
        public double ReportedChaff = 1;
        public int ReportedSubs;
        /// <summary>The game second it last fired a missile, torpedo or rocket.</summary>
        public double FiredAt = double.NegativeInfinity;
        public double Left => StartRounds > 0 ? (double)Rounds / StartRounds : 1;
    }

    List<Watched> watched;

    /// <summary>The scene's pieces of each campaign unit, first placed first. A ship is one piece. A battery is its
    /// launchers, all of the first piece's type, and the radar units that guide them.</summary>
    List<List<Watched>> Pieces() => watched.GroupBy(w => w.Placed.UnitId).Select(g => g.ToList()).ToList();

    static IEnumerable<Watched> Launchers(List<Watched> g) => g.Where(w => w.Placed.Type == g[0].Placed.Type);

    /// <summary>Whether a unit is out of the war: every launcher lost, or every radar that guides them.</summary>
    static bool Gone(List<Watched> g)
    {
        var radars = g.Where(w => w.Placed.Type != g[0].Placed.Type).ToList();
        return Launchers(g).All(w => w.Sunk) || radars.Count > 0 && radars.All(w => w.Sunk);
    }

    /// <summary>A unit's damage: the mean of its pieces', a lost piece counting as wholly damaged.</summary>
    static double DamageOf(List<Watched> g) => g.Average(w => w.Sunk ? 1.0 : w.Damage);

    /// <summary>A unit's share left of its rounds against ships, aircraft and submarines, as the campaign reads them. A kind it
    /// never had counts as full.</summary>
    static string ClassesOf(List<Watched> g) => string.Join(":", Enumerable.Range(0, 3).Select(k =>
    {
        int start = Launchers(g).Sum(w => w.StartByClass[k]);
        return FormattableString.Invariant($"{(start > 0 ? Math.Min(1, (double)Launchers(g).Sum(w => w.Sunk ? 0 : w.ByClass[k]) / start) : 1):0.###}");
    }));

    /// <summary>A unit's share of rounds left: its launchers' rounds together.</summary>
    static double LeftOf(List<Watched> g)
    {
        int start = Launchers(g).Sum(w => w.StartRounds);
        return start > 0 ? (double)Launchers(g).Sum(w => w.Rounds) / start : 1;
    }
    /// <summary>By side and aircraft type: how many are left, and every aircraft seen in the air.</summary>
    readonly Dictionary<(int, string), int> aircraftLeft = new Dictionary<(int, string), int>();
    readonly Dictionary<(int, string), HashSet<ObjectBase>> flown = new Dictionary<(int, string), HashSet<ObjectBase>>();
    /// <summary>By side and aircraft type: how many were missing at the last step, and how many have been reported lost.</summary>
    readonly Dictionary<(int, string), int> missing = new Dictionary<(int, string), int>(), airLost = new Dictionary<(int, string), int>();
    /// <summary>By side and aircraft type, those in the air at the last count: where each is, the last waypoint it has, and
    /// its share of fuel left.</summary>
    readonly Dictionary<(int, string), List<(double lat, double lon, double goLat, double goLon, double fuel)>> airborne =
        new Dictionary<(int, string), List<(double, double, double, double, double)>>();

    /// <summary>Game seconds the mission has run, and the game second of the last contact. Contact: either side holds a live
    /// track on an enemy ship, submarine or land unit, a weapon is in the air, or an air strike is under way.</summary>
    double elapsed, lastContact;
    /// <summary>The game second the campaign's clock last stepped.</summary>
    double stepped;
    const double StepSeconds = 600;
    /// <summary>Game minutes without contact before the contact-broken icon shows. A modelling choice.</summary>
    const double QuietMinutes = 30;
    bool inMission;
    float nextCheck, missionSeenAt;

    void Update()
    {
        if (Plan == null || Time.realtimeSinceStartup < nextCheck) return;
        nextCheck = Time.realtimeSinceStartup + 1f;
        // During a jump the campaign is ahead of the scene.
        if (jumping && Singleton<MissionManager>.InstanceExists(false)) return;
        try { Tick(); }
        catch (Exception e)
        {
            Entry.Log.LogError($"Battle watcher: {e}");
        }
    }

    void Tick()
    {
        if (Singleton<MissionManager>.InstanceExists(false))
        {
            if (!inMission) { missionSeenAt = Time.realtimeSinceStartup; pausedAtStart = false; harboursChecked = false; floated.Clear(); }
            inMission = true;
            // The campaign mission opens paused, as Survivors' runs do: the game's own pause, which the player lifts the
            // usual way. It is held until the scene has loaded.
            if (Plan.Campaign && !pausedAtStart)
            {
                if (!GameTime.IsPaused()) GameTime.Pause();
                pausedAtStart = Singleton<SceneCreator>.InstanceExists(false) && Singleton<SceneCreator>.Instance.IsLoadingDone;
            }
            // The mission's units appear over the first seconds of loading.
            if (watched == null || watched.Any(w => w.Unit == null && !w.Sunk && Time.realtimeSinceStartup - missionSeenAt < 60f)) Match();
            Refloat();
            Note();
            NameShips();
            if (!fuelled && Time.realtimeSinceStartup - missionSeenAt < 60f) FuelAircraft();
            CountAircraft();
            elapsed = GameTime.missionElapsedTime;
            if (double.IsNaN(stepped)) stepped = Math.Floor(elapsed / StepSeconds) * StepSeconds;
            if (Plan.Campaign) { Shipyard.Tick(); JumpButtons.Tick(); JumpDisplay.Tick(); StandingMap.Tick(); StandingColumn.Refresh(); if (Session.Commands.Campaign != null) { LkpOverlay.Tick(Session.Commands.Campaign); Traffic.Tick(Session.Commands.Campaign); NationFlags.Tick(Session.Commands.Campaign); Minefields.Tick(Session.Commands.Campaign, Plan); TerritoryTint.Tick(Session.Commands.Campaign); MapAreas.Tick(Session.Commands.Campaign); TradeSides.Tick(Session.Commands.Campaign); BorderWatch.Tick(Session.Commands.Campaign, Plan); CivilLife.Tick(Session.Commands.Campaign, Plan); SeaTasks.Tick(Session.Commands.Campaign, Plan); NationalSites.Tick(Session.Commands.Campaign, Plan, Time.realtimeSinceStartup - missionSeenAt); } }
            // Checked every second, so units that appear later, such as aircraft just launched, hold their fire too.
            if (Session.Commands.Campaign.Phase != Phase.War) HoldFire();
            else
            {
                Hostile();
                if (held.Count > 0) ResumeFire();
                FreeComputer();
                LimitFire(Session.Commands.Campaign);
            }
            if (InContact()) lastContact = elapsed;
            if (Plan.Campaign) Spectator.Tick(this, Session.Commands.Campaign);
            while (elapsed - stepped >= StepSeconds)
            {
                stepped += StepSeconds;
                StepCampaign();
            }
            if (Plan.Campaign)
            {
                React(Session.Commands.Campaign);
                FormUpSoon(Session.Commands.Campaign);
                Emissions.Tick(Session.Commands.Campaign);
                SubControl.Tick(Session.Commands.Campaign);
            }
            Session.SaveIfDirty();
            return;
        }
        if (!inMission || !MenuButton.AtMainMenu) return;
        if (!(Singleton<MenuSystemViewModel>.Instance.CurrentWindow is MainMenuView)) return;
        Finish();
    }

    bool fuelled, pausedAtStart;

    /// <summary>
    /// Gives each aircraft that starts in the air the fuel its flight had left in the campaign, by type and side, once the
    /// mission's aircraft have appeared. The game starts them with full tanks.
    /// </summary>
    void FuelAircraft()
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        var flying = objects.Where(o => o != null && !o.IsDestroyed && o._obp != null && o._obp._maxRangeInKm > 0
            && (o is Aircraft { _isInFlight: true } || o is Helicopter { _isInFlight: true })).ToList();
        int expected = Plan.Aircraft.Count(p => p.Airborne);
        if (expected == 0) { fuelled = true; return; }
        if (flying.Count < expected) return;
        foreach (var g in Plan.Aircraft.Where(p => p.Airborne).GroupBy(p => (p.Side, p.Type)))
        {
            var taskforce = g.Key.Side == 1 ? Globals._playerTaskforce : Globals._enemyTaskforce;
            var shares = g.Select(p => p.Fuel).ToList();
            var planes = flying.Where(o => o._taskforce == taskforce && o._obp._objectIniName == g.Key.Type).Take(shares.Count).ToList();
            for (int i = 0; i < planes.Count; i++)
                AirJump.SetFuel(planes[i], shares[i]);
            // A strike the rules flew attacks once the game has it.
            AirJump.Attack(Session.Commands?.Campaign, planes.Zip(g.Select(p => p.UnitId), (o, id) => (o, id)));
        }
        fuelled = true;
    }

    /// <summary>Pairs each placed unit with an unclaimed unit of the same type on the same side.</summary>
    void Match()
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        watched ??= Plan.Units.Select(p => new Watched { Placed = p }).ToList();
        var claimed = new HashSet<ObjectBase>(watched.Where(w => w.Unit != null).Select(w => w.Unit));
        foreach (var w in watched.Where(w => w.Unit == null))
        {
            var side = w.Placed.Side == 1 ? Globals._playerTaskforce : Globals._enemyTaskforce;
            var unit = objects.FirstOrDefault(o => o != null && !claimed.Contains(o) && o._taskforce == side && o._obp?._objectIniName == w.Placed.Type);
            if (unit == null) continue;
            claimed.Add(unit);
            w.Unit = unit;
            w.StartRounds = w.Rounds = Rounds(unit);
            w.StartByClass = Magazines.Count(unit);
            w.ByClass = Magazines.Count(unit);
            Order(w);
        }
    }

    /// <summary>Ships and submarines already checked against the game's terrain by Refloat.</summary>
    readonly HashSet<Watched> floated = new HashSet<Watched>();
    /// <summary>Whether the home ports' berths have been checked against the game's terrain in this mission.</summary>
    bool harboursChecked;

    /// <summary>
    /// Keeps the home ports' berths and the ships at sea in the game's own terrain, once the scene has loaded.
    /// <list type="bullet">
    /// <item>The berths come from the game's height tiles, but the game draws its terrain reprojected for the mission's
    /// map, and there some berths are on land. Each berth and anchorage slot the game puts on land or in water under
    /// ShipDepthM is dropped from the rules for the rest of the campaign, and the berth squares on the map move to the
    /// berths left.</item>
    /// <item>A ship or submarine on land or in such water moves to a free berth of its home port if it is near it, or else
    /// to the nearest point the game says is deep enough.</item>
    /// </list>
    /// </summary>
    void Refloat()
    {
        if (watched == null || !Singleton<SceneCreator>.InstanceExists(false) || !Singleton<SceneCreator>.Instance.IsLoadingDone) return;
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        if (!harboursChecked)
        {
            if (!CheckHarbours(c)) return;
            harboursChecked = true;
        }
        var taken = new List<GeoPosition>();
        foreach (var w in watched)
        {
            if (w.Unit == null || w.Sunk || floated.Contains(w) || !(w.Unit is Vessel || w.Unit is Submarine)) continue;
            var at = w.Unit._geoPosition;
            if (!Deep(at, ShipDepthM, out bool unknown))
            {
                if (unknown) continue;
                var to = FreeBerth(c, w, taken) ?? NearestDeep(at, ShipDepthM, taken);
                if (to is GeoPosition p)
                {
                    PutAt(w, p);
                    taken.Add(p);
                    Entry.Log.LogInfo(FormattableString.Invariant($"Refloated {w.Unit.name}: {at._latitude:0.#####}, {at._longitude:0.#####} is on land or under {ShipDepthM} m deep in the game's terrain, so it is at {p._latitude:0.#####}, {p._longitude:0.#####}, {at.HeadingRangeMeters(p).Item2:0} m away."));
                }
                else Entry.Log.LogWarning(FormattableString.Invariant($"{w.Unit.name} is on land or in shallow water at {at._latitude:0.#####}, {at._longitude:0.#####}, with no water {ShipDepthM} m deep within {RefloatNm} nm."));
            }
            floated.Add(w);
        }
        if (Plan.Campaign)
            foreach (var site in watched.Where(w => !w.Sunk).GroupBy(w => w.Placed.UnitId).Where(g => g.All(w => w.Unit is LandUnit)))
                SiteGround.Settle(c, site.Key, site.Select(w => (LandUnit)w.Unit).ToList());
    }

    /// <summary>
    /// Checks every berth and anchorage slot of both home ports against the game's terrain, and drops from the rules
    /// those on land or in shallow water. False while the game has no terrain loaded at a slot, to try again, unless
    /// the scene has been up a minute.
    /// </summary>
    bool CheckHarbours(Campaign c)
    {
        var bad = new List<(double lat, double lon)>();
        bool waited = Time.realtimeSinceStartup - missionSeenAt > 60f;
        foreach (var side in new[] { c.Human, c.Computer })
        {
            if (c.Theatre.HarbourOf(c.HomePort(side)) is not Theatre.Harbour h) continue;
            int before = bad.Count;
            foreach (var slot in h.Berths.Concat(h.AnchorageSlots))
            {
                var (lat, lon) = c.Theatre.LatLonOf(slot.x, slot.y);
                if (Deep(new GeoPosition(lat, lon), ShipDepthM, out bool unknown)) continue;
                if (unknown && !waited) return false;
                if (!unknown) bad.Add((lat, lon));
            }
            if (bad.Count > before)
                Entry.Log.LogInfo($"Harbour of {c.Theatre.Zones[c.HomePort(side)]}: {bad.Count - before} of {h.Berths.Count + h.AnchorageSlots.Count} slots are on land or under {ShipDepthM} m deep in the game's terrain, and are dropped.");
        }
        if (bad.Count == 0) return true;
        Session.RunQuietly("tactical shallow " + string.Join(" ", bad.Select(p => FormattableString.Invariant($"{p.lat:F6}:{p.lon:F6}"))));
        return true;
    }

    /// <summary>The first berth of a ship's home port, of those its side uses, that no other ship of the mission is in and
    /// no point already taken is in. Null if the ship is not near its home port or every such berth is in use.</summary>
    GeoPosition? FreeBerth(Campaign c, Watched w, List<GeoPosition> taken)
    {
        var side = w.Placed.Side == 1 ? c.Human : c.Computer;
        if (c.Theatre.HarbourOf(c.HomePort(side)) is not Theatre.Harbour h) return null;
        var (x, y) = c.Theatre.KmOf(w.Unit._geoPosition._latitude, w.Unit._geoPosition._longitude);
        if (Math.Abs(x - h.Berths[0].x) > Tuning.HarbourSearchKm || Math.Abs(y - h.Berths[0].y) > Tuning.HarbourSearchKm) return null;
        var others = watched.Where(o => o != w && o.Unit != null && !o.Sunk && (o.Unit is Vessel || o.Unit is Submarine))
            .Select(o => c.Theatre.KmOf(o.Unit._geoPosition._latitude, o.Unit._geoPosition._longitude))
            .Concat(taken.Select(t => c.Theatre.KmOf(t._latitude, t._longitude))).ToList();
        foreach (var b in h.Berths.Take(c.BerthCount(side, h)))
        {
            if (others.Any(o => Math.Abs(o.x - b.x) <= Campaign.SlotHalfKm && Math.Abs(o.y - b.y) <= Campaign.SlotHalfKm)) continue;
            var (lat, lon) = c.Theatre.LatLonOf(b.x, b.y);
            return new GeoPosition(lat, lon);
        }
        return null;
    }

    /// <summary>The depth of water a ship, a submarine or a berth needs at its point and round it, in metres: a design choice.</summary>
    const float ShipDepthM = 10;
    /// <summary>How far Refloat looks for deep water, in nm, in steps of RefloatStepNm.</summary>
    const float RefloatNm = 5, RefloatStepNm = 0.05f;
    /// <summary>How far round a point the water must also be deep, in nm: about a ship's length.</summary>
    const float HullNm = 0.08f;

    /// <summary>Whether the game's terrain has at least some depth of water at a point and at four points a hull's length
    /// round it. Unknown is set where the game has no terrain loaded there yet.</summary>
    static bool Deep(GeoPosition at, float metres, out bool unknown)
    {
        unknown = false;
        for (int i = -1; i < 4; i++)
        {
            var p = i < 0 ? at : at.GeoOffsetByDistanceOnHeading(HullNm, i * 90f);
            float h = TerrainUtils.GetRealHeightInMetersAt(p);
            if (h <= -9999) { unknown = true; return false; }
            if (h > -metres) return false;
        }
        return true;
    }

    /// <summary>The nearest point to a start with deep water by Deep, looking outwards in rings, and kept a hull's
    /// length from points already taken. Null if there is none within RefloatNm.</summary>
    static GeoPosition? NearestDeep(GeoPosition from, float metres, List<GeoPosition> taken)
    {
        for (float nm = RefloatStepNm; nm <= RefloatNm; nm += RefloatStepNm)
        {
            int steps = Math.Max(8, (int)Math.Ceiling(2 * Math.PI * nm / RefloatStepNm));
            for (int k = 0; k < steps; k++)
            {
                var p = from.GeoOffsetByDistanceOnHeading(nm, 360f * k / steps);
                p._height = 0;
                if (taken.Any(t => t.HeadingRangeMeters(p).Item2 < HullNm * 2 * 1852)) continue;
                if (Deep(p, metres, out _)) return p;
            }
        }
        return null;
    }

    /// <summary>Puts a unit at a point at once. A submarine keeps its depth. Its campaign route, if any, is kept.</summary>
    static void PutAt(Watched w, GeoPosition at)
    {
        try
        {
            float depth = w.Unit.transform.position.y;
            var to = Utils.longLatToLocalV3(at, Globals._currentCenterTile);
            if (w.Unit is Submarine) to.y = depth;
            w.Unit.transform.position = to;
            Physics.SyncTransforms();
            w.Unit._geoPosition = at;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not move unit {w.Placed.UnitId} off the land: {e.Message}");
        }
    }

    /// <summary>Gives a ship or submarine its campaign route as waypoints, at its cruising speed.</summary>
    static void Order(Watched w)
    {
        if (w.Ordered || !w.Placed.Leads || w.Placed.Path.Count == 0) return;
        w.Ordered = true;
        try
        {
            for (int i = 0; i < w.Placed.Path.Count; i++)
            {
                var (lat, lon) = w.Placed.Path[i];
                w.Unit.setWaypointTask(new GeoPosition(lat, lon), $"Campaign {i + 1}");
            }
            // A submarine too: it starts stopped, and waypoints alone do not move it. The game's AI changes its submarines'
            // speed as it sees fit.
            if (w.Unit is Vessel || w.Unit is Submarine)
            {
                var speed = new ConstantSpeed((float)w.Placed.Knots, w.Unit);
                w.Unit.SetSpeedCommand(in speed);
            }
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not give unit {w.Placed.UnitId} its route: {e.Message}");
        }
    }

    /// <summary>The last waypoint a unit has left, or null if it has none.</summary>
    static GeoPosition? LastWaypoint(ObjectBase unit)
    {
        var tasks = unit._userRoot?.TaskViewModels;
        if (tasks == null) return null;
        var last = tasks.Select(t => t?.Task).OfType<GoToWaypointTask>().LastOrDefault();
        if (last?._waypointGeoPos == null) return null;
        return last._waypointGeoPos.value;
    }

    /// <summary>Sunk, damage and rounds left for each unit still in the scene. A unit gone from the scene keeps its last note.</summary>
    void Note()
    {
        foreach (var w in watched)
        {
            if (w.Unit == null) continue;
            if (w.Unit.IsDestroyed) w.Sunk = true;
            var c = w.Unit.Compartments;
            if (c != null)
            {
                // The game's starting value for the sum of its compartments is 1, and a whole ship's runs to thousands.
                w.Assessed |= c._maxTotalIntegrity > 1f && c.TotalIntegrity > 1f;
                if (w.Assessed) w.Damage = Math.Max(w.Damage, 1.0 - Math.Min(c.IntegrityPercentage, 100f - c.FloodingPercentage) / 100.0);
            }
            // A land unit has no compartments: its damage is the share of its damage points its destroyed systems held.
            else if (w.Unit is LandUnit land && land._totalDamagePoints > 0.1f && !w.Sunk)
                w.Damage = Math.Max(w.Damage, Math.Min(1.0, land._landUnitOverallDamage / land._totalDamagePoints));
            int rounds = Rounds(w.Unit);
            if (rounds < w.Rounds) w.FiredAt = GameTime.missionElapsedTime;
            w.Rounds = rounds;
            w.ByClass = Magazines.Count(w.Unit);
            if (!w.Sunk && w.Unit._geoPosition != null) (w.Lat, w.Lon) = (w.Unit._geoPosition._latitude, w.Unit._geoPosition._longitude);
            if (!w.Sunk)
            {
                var waypoint = LastWaypoint(w.Unit);
                (w.WaypointLat, w.WaypointLon) = waypoint.HasValue ? (waypoint.Value._latitude, waypoint.Value._longitude) : (double.NaN, double.NaN);
            }
        }
    }

    /// <summary>
    /// Ten minutes of the tactical view's time, in the campaign: it learns where each ship is, runs its clock on, and any
    /// enemy ship it gives new orders is sent on its new route here.
    /// </summary>
    void StepCampaign()
    {
        if (watched == null) return;
        var plan = Plan;
        var at = watched.Where(w => !w.Sunk && !double.IsNaN(w.Lat)).Select(w =>
        {
            var (x, y) = plan.KmOf(w.Lat, w.Lon);
            return FormattableString.Invariant($"{w.Placed.UnitId}:{x:0.##}:{y:0.##}");
        });
        var c = Session.Commands.Campaign;
        if (c == null) return;
        int logBefore = c.Entries.Count;
        var phaseBefore = c.Phase;
        var weatherBefore = c.Weather;
        // Units lost since the last step are counted against their side at once, so the campaign's accounts and the
        // war's end can follow them.
        var units = Pieces();
        var lost = units.Where(g => Gone(g) && !g[0].Reported).ToList();
        foreach (var g in lost) g[0].Reported = true;
        var lostIds = lost.Select(g => g[0].Placed.UnitId).Concat(AircraftLost(plan)).ToList();
        if (lostIds.Count > 0) Session.RunStep("tactical lost " + string.Join(",", lostIds));
        Traffic.Report();
        if (plan.Campaign) SeaTasks.Step(c);
        // Damage and rounds of units whose state changed since the last report. The first report sends every unit.
        var changed = units.Where(g => !Gone(g) && g.Any(w => w.Unit != null)
                                       && (Math.Abs(DamageOf(g) - g[0].ReportedDamage) >= 0.01 || Math.Abs(LeftOf(g) - g[0].ReportedLeft) >= 0.001 || ClassesOf(g) != g[0].ReportedClasses)).ToList();
        if (changed.Count > 0)
        {
            Session.RunStep("tactical state " + string.Join(" ", changed.Select(g =>
                FormattableString.Invariant($"{g[0].Placed.UnitId}:{Math.Min(1, DamageOf(g)):0.###}:{LeftOf(g):0.###}") + ":" + ClassesOf(g))));
            foreach (var g in changed) (g[0].ReportedDamage, g[0].ReportedLeft, g[0].ReportedClasses) = (DamageOf(g), LeftOf(g), ClassesOf(g));
        }
        var chaffChanged = units.Where(g => !Gone(g) && g[0].Unit is Vessel && Math.Abs(Magazines.ChaffShare(g[0].Unit) - g[0].ReportedChaff) >= 0.05).ToList();
        if (chaffChanged.Count > 0)
        {
            Session.RunStep("tactical chaff " + string.Join(" ", chaffChanged.Select(g =>
                FormattableString.Invariant($"{g[0].Placed.UnitId}:{Magazines.ChaffShare(g[0].Unit):0.###}"))));
            foreach (var g in chaffChanged) g[0].ReportedChaff = Magazines.ChaffShare(g[0].Unit);
        }
        var subsChanged = units.Where(g => !Gone(g) && g[0].Unit is Vessel && SubsystemMask(g[0].Unit) != g[0].ReportedSubs).ToList();
        if (subsChanged.Count > 0)
        {
            Session.RunStep("tactical subs " + string.Join(" ", subsChanged.Select(g => $"{g[0].Placed.UnitId}:{SubsystemMask(g[0].Unit)}")));
            foreach (var g in subsChanged) g[0].ReportedSubs = SubsystemMask(g[0].Unit);
        }
        // Damage to national sites, as for ships.
        if (plan.Campaign) NationalSites.Report(c);
        // In war the campaign learns which of the human's ships the computer's side tracks, from the game's own sensors.
        if (c.Phase == Phase.War) Session.RunStep(("tactical seen " + string.Join(",", SeenBy(Globals._enemyTaskforce, 1))).TrimEnd());
        // Watched, the computer commands the defender too, and learns what that side tracks.
        if (c.Phase == Phase.War && c.Spectate) Session.RunStep(("tactical watched " + string.Join(",", SeenBy(Globals._playerTaskforce, 2))).TrimEnd());
        // In peace the campaign learns where ships are once a game day, which keeps the save short. In war, every step.
        bool report = c.Phase != Phase.Peace || ++quietSteps >= StepsPerDay;
        if (report) quietSteps = 0;
        Session.RunStep(report ? ("tactical step " + string.Join(" ", at)).TrimEnd() : "tactical step");
        AfterStep(c, plan, logBefore, phaseBefore, weatherBefore);
        Follow(c, plan, null);
        // Watched, the computer gives the defender's forces new standing orders: they follow them at once.
        if (c.Spectate && c.TakeResheeted() is { Count: > 0 } resheeted) FollowNow(resheeted);
    }

    /// <summary>Where and when each of the human's ships last asked to follow its standing orders.</summary>
    readonly Dictionary<int, (double lat, double lon, double at)> followed = new Dictionary<int, (double lat, double lon, double at)>();

    /// <summary>A force was given a new task: its waypoints are cleared and it follows the task at once.</summary>
    internal static void FollowNow(List<int> ids)
    {
        var c = Session.Commands?.Campaign;
        if (Instance?.watched == null || c == null || Plan == null) return;
        foreach (var w in Instance.watched.Where(w => w.Placed.Side == 1 && !w.Sunk && w.Unit != null && ids.Contains(w.Placed.UnitId)))
        {
            ClearWaypoints(w.Unit);
            Instance.followed.Remove(w.Placed.UnitId);
        }
        Instance.Follow(c, Plan, ids);
    }

    /// <summary>
    /// The human's ships with standing orders, other than Hold, that have no waypoints left in the game follow their
    /// sheets now, as in a time jump (Campaign.FollowLive). A ship in formation counts as out of waypoints when its leader
    /// is. A ship that has not moved since it last asked asks again only after a game hour, so a force in port or on
    /// station does not ask at every step. Those whose sheet sends them somewhere get waypoints for it.
    /// </summary>
    void Follow(Campaign c, BattlePlan plan, List<int> now)
    {
        if (watched == null || c.Phase == Phase.Over) return;
        var units = c.Human.Units.ToDictionary(u => u.Id);
        var ours = watched.Where(w => w.Placed.Side == 1 && !w.Sunk && w.Unit != null && !w.Unit.IsDestroyed && !double.IsNaN(w.Lat)
                                      && (w.Unit is Vessel || w.Unit is Submarine) && units.ContainsKey(w.Placed.UnitId)).ToList();
        bool NoWaypoints(Watched w)
        {
            var lead = !Formations.Steers(w.Unit) && w.Unit.Formation != null
                ? ours.FirstOrDefault(o => o.Unit.Formation == w.Unit.Formation && !o.Unit.IsFormationWingman) ?? w : w;
            return lead.Unit.GetNumberOfWaypoints() == 0;
        }
        var idle = new List<Watched>();
        foreach (var w in ours)
        {
            var u = units[w.Placed.UnitId];
            if (u.Standing == null || u.Standing.Task == StandingTask.Hold || !NoWaypoints(w)) continue;
            if (now == null && followed.TryGetValue(u.Id, out var last) && Math.Abs(last.lat - w.Lat) + Math.Abs(last.lon - w.Lon) < 1e-5
                && elapsed - last.at < 3600) continue;
            idle.Add(w);
        }
        if (idle.Count == 0) return;
        foreach (var w in idle) followed[w.Placed.UnitId] = (w.Lat, w.Lon, elapsed);
        Session.RunStep("tactical follow " + string.Join(" ", idle.Select(w =>
        {
            var (x, y) = plan.KmOf(w.Lat, w.Lon);
            return FormattableString.Invariant($"{w.Placed.UnitId}:{x:0.##}:{y:0.##}");
        })));
        foreach (var u in Session.Commands.Retasked)
        {
            var w = ours.FirstOrDefault(x => x.Placed.UnitId == u.Id && x.Placed.Leads);
            if (w == null) continue;
            w.Placed.Path.Clear();
            foreach (var (px, py) in c.PathOf(u)) w.Placed.Path.Add(plan.LatLonOf(px, py));
            if (u.OrderedKnots > 0.5) w.Placed.Knots = u.OrderedKnots;
            ClearWaypoints(w.Unit);
            w.Ordered = false;
            Order(w);
        }
        Session.Commands.Retasked = new List<Unit>();
        StandingMap.Refresh();
    }

    /// <summary>Does in the game what port or a supply ship has done in the campaign: refills a ship's weapons, as far as the
    /// war stock went, and mends it once the work is done.</summary>
    void Service(Campaign c)
    {
        foreach (var (id, mended, left) in c.TakeServiced())
            foreach (var w in watched.Where(w => w.Placed.UnitId == id && w.Unit != null && !w.Sunk && !w.Unit.IsDestroyed))
                try
                {
                    if (mended)
                    {
                        w.Unit.RepairAll();
                        w.Damage = 0;
                    }
                    if (left != null) Magazines.Fill(w.Unit, w.StartByClass, left);
                    w.Rounds = Rounds(w.Unit);
                    w.ByClass = Magazines.Count(w.Unit);
                }
                catch (Exception e) { Entry.Log.LogWarning($"Could not service unit {id}: {e.Message}"); }
    }

    /// <summary>Returns (activeFires, activeFloodRate) on a live unit using Sea Power's actual DamageValues enums
    /// (never _firesCount, which is the hull's total fire-slot capacity).</summary>
    internal static (int fires, double floodRate) ActiveFireAndFlood(ObjectBase o)
    {
        var comp = o == null || o.IsDestroyed ? null : o.Compartments;
        if (comp == null || comp._isSinking) return (0, 0);
        int fires = comp._currentFires != null ? comp._currentFires.Count(f => f != DamageValues.FireType.No) : 0;
        double floodRate = 0;
        foreach (var sideRooms in new[] { comp._portCompartments, comp._starboardCompartments })
            if (sideRooms != null)
                foreach (var room in sideRooms)
                    if (room._floodingRate > 0.001f && room.CurrentFloodingType != DamageValues.FloodingType.No)
                        floodRate += room._floodingRate;
        return (fires, floodRate);
    }

    /// <summary>Functional subsystem casualty bitmask for a ship: 1=Propulsion, 2=Sensors, 4=Weapons, 8=FlightDeck, 16=UnderwaterHull.</summary>
    static int SubsystemMask(ObjectBase o)
    {
        if (o == null || o.IsDestroyed || o._obp == null) return 0;
        int mask = 0;
        if (o._obp._systems != null)
            foreach (var sys in o._obp._systems)
            {
                if (sys == null || !sys.IsDestroyed) continue;
                string n = (sys._sectionName ?? "").ToLowerInvariant();
                if (n.Contains("prop") || n.Contains("engine") || n.Contains("boiler") || n.Contains("turbine") || n.Contains("rudder") || n.Contains("shaft"))
                    mask |= 1;
            }
        var radars = o._obp._airSearchRadars.Concat(o._obp._surfaceSearchRadars).ToList();
        if (radars.Count > 0 && radars.All(r => r == null || r.IsDestroyed)) mask |= 2;
        if (o._obp._launcherWeapons != null && o._obp._launcherWeapons.Count > 0 && o._obp._launcherWeapons.Any(w => w != null && w.IsDestroyed)) mask |= 4;
        if (o._obp._flightDeck != null && o._obp._flightDeck.Inoperable.Value) mask |= 8;
        if (o.Compartments != null && o.Compartments.FloodingPercentage >= 10f) mask |= 16;
        return mask;
    }

    /// <summary>What follows a step of the campaign's clock in the tactical view: news, war, weather, ships that leave
    /// or join, new aircraft, and new routes for the enemy's ships whose orders changed.</summary>
    void AfterStep(Campaign c, BattlePlan plan, int logBefore, Phase phaseBefore, WeatherState weatherBefore)
    {
        News(c, logBefore, phaseBefore);
        ApplyWeather(weatherBefore, c.Weather);
        foreach (var (u, _) in c.TacticalMineHits)
            if (watched.FirstOrDefault(x => x.Placed.UnitId == u.Id && x.Unit != null && !x.Sunk) is Watched w) Minefields.Explode(w.Unit);
        Service(c);
        foreach (var u in c.TacticalDepartures) Depart(plan, u);
        foreach (var u in c.TacticalArrivals) Arrive(c, plan, u);
        LandDeliveries(c, plan);
        if (plan.Campaign) NationalSites.Sync(c, plan);
        if (plan.Campaign) Shipyard.Refresh();
        GiveOrders(c, plan);
        // Apply 10-minute sprint-and-drift speed leg flips for live towed-array ASW hunters.
        if (c.Phase == Phase.War)
            foreach (var u in c.Computer.Afloat.Where(u => c.IsHunting(u) && u.Item.SonarKinds.Contains("towed")))
            {
                var w = watched?.FirstOrDefault(x => x.Placed.UnitId == u.Id && x.Placed.Leads && x.Unit is Vessel && !x.Sunk);
                if (w != null && !Fighting(w))
                {
                    double k = KnotsFor(c, u);
                    if (Math.Abs(w.Placed.Knots - k) >= 1.0)
                    {
                        w.Placed.Knots = k;
                        var speed = new ConstantSpeed((float)k, w.Unit);
                        w.Unit.SetSpeedCommand(in speed);
                    }
                }
            }
    }

    /// <summary>Live-synchronises Sea Power's tactical atmosphere (sea state, clouds, rain/fog, wind direction) whenever
    /// the 6-hour synoptic weather transitions.</summary>
    static void ApplyWeather(WeatherState before, WeatherState now)
    {
        try
        {
            if (Singleton<SeaPower.Environment>.InstanceExists())
            {
                var env = Singleton<SeaPower.Environment>.Instance;
                if (now.SeaState != before.SeaState) env.setSeaState(Math.Max(1, now.SeaState));
                if (now.Sky != before.Sky) env.setCloudsCoverage(now.Sky.ToString());
                if (now.Obscuration != before.Obscuration)
                {
                    env.IsFog = now.Obscuration == WeatherObscuration.LowVis;
                    env.IsRaining = now.Obscuration == WeatherObscuration.Rain;
                }
            }
            if (now.Wind != before.Wind && Singleton<CloudsManager>.InstanceExists())
                Singleton<CloudsManager>.Instance.CurrentWindDirection = (CloudsManager.WindDirection)(int)now.Wind;
        }
        catch (Exception e) { Entry.Log.LogWarning($"Weather sync: {e.Message}"); }
    }

    /// <summary>The computer's ships whose new orders wait until they are out of the fight they are in.</summary>
    readonly HashSet<int> waiting = new HashSet<int>();

    /// <summary>Game seconds after a ship last fired during which it still counts as fighting. A design choice.</summary>
    const double FightSeconds = 180;

    /// <summary>Whether a ship is in a fight now: a weapon is coming at it, or it or a ship in its formation fired
    /// lately.</summary>
    bool Fighting(Watched w)
    {
        double now = GameTime.missionElapsedTime;
        bool One(Watched x) => now - x.FiredAt < FightSeconds || x.Unit._incomingWeapons.Any(i => i != null && !i.IsDestroyed);
        if (One(w)) return true;
        var formation = w.Unit.Formation;
        return formation != null && watched.Any(x => x != w && x.Unit != null && !x.Sunk && !x.Unit.IsDestroyed && x.Unit.Formation == formation && One(x));
    }

    /// <summary>
    /// Gives the units the campaign has new orders for their routes, and has the computer's air staff plan. A ship of the
    /// computer's in a fight fights on: its new orders wait until the fight is over, unless they are to go home.
    /// </summary>
    void GiveOrders(Campaign c, BattlePlan plan)
    {
        var orders = Session.Commands.Retasked.ToList();
        Session.Commands.Retasked = new List<Unit>();
        if (c.Phase == Phase.War || c.Scenario.TaskGroups) orders = orders.Union(FormSide(c, c.Computer, 2)).ToList();
        if (c.Phase != Phase.War) waiting.Clear();
        // Watched, the computer forms up the human's ships too.
        if (c.Spectate && c.Scenario.TaskGroups) orders = orders.Union(FormSide(c, c.Human, 1)).ToList();
        formedAt = elapsed;
        foreach (var u in orders) GiveOrder(c, plan, u);
        if (c.Phase == Phase.War) EnemyAirStaff.Step(c, plan);
    }

    /// <summary>The game second the formations were last matched to the groups, and how often they are between the campaign's
    /// steps, in game seconds: so ships form up soon after they clear harbour.</summary>
    double formedAt = double.NegativeInfinity;
    const double FormSeconds = 120;

    void FormUpSoon(Campaign c)
    {
        if (watched == null || !c.Scenario.TaskGroups || c.Phase == Phase.Over || elapsed - formedAt < FormSeconds && elapsed >= formedAt) return;
        if (!Singleton<SceneCreator>.InstanceExists(false) || !Singleton<SceneCreator>.Instance.IsLoadingDone) return;
        // Ships still to appear would be left out, as the mission loads.
        if (watched.Any(w => w.Unit == null && !w.Sunk) && Time.realtimeSinceStartup - missionSeenAt < 60f) return;
        formedAt = elapsed;
        var leading = FormSide(c, c.Computer, 2);
        if (c.Spectate) leading.AddRange(FormSide(c, c.Human, 1));
        foreach (var u in leading) GiveOrder(c, Plan, u);
    }

    void GiveOrder(Campaign c, BattlePlan plan, Unit u)
    {
        waiting.Remove(u.Id);
        var w = watched.FirstOrDefault(x => x.Placed.UnitId == u.Id && x.Placed.Leads && x.Unit != null && !x.Sunk);
        if (w == null) return;
        bool computer = w.Placed.Side == 2;
        if (computer && c.Phase == Phase.War && w.Unit is Vessel && u.Destination != c.HomePort(c.Computer) && Fighting(w))
        {
            waiting.Add(u.Id);
            return;
        }
        // Do not overwrite a carrier's wind-over-deck heading while its flight deck is actively launching or recovering.
        if (computer && u.Item.IsCarrier && w.Unit._obp?._flightDeck is FlightDeck deck
            && (deck.LaunchInProgress || (deck.FlightDeckTasks != null && deck.FlightDeckTasks.Count > 0)))
        {
            waiting.Add(u.Id);
            return;
        }
        w.Placed.Path.Clear();
        foreach (var (px, py) in c.PathOf(u)) w.Placed.Path.Add(plan.LatLonOf(px, py));
        if (computer) w.Placed.Knots = KnotsFor(c, u);
        ClearWaypoints(w.Unit);
        w.Ordered = false;
        Order(w);
    }

    /// <summary>The speed a ship of the computer's is ordered to sail at: sprint-and-drift (7.5 kn listen / 19 kn sprint)
    /// for towed-array ASW hunters, cruising speed normally, or near top speed in a hurry.</summary>
    static double KnotsFor(Campaign c, Unit u)
    {
        if (c.IsHunting(u) && u.Item.SonarKinds.Contains("towed"))
        {
            // 20-minute quiet listening leg (7.5 kn, optimal for 1980s towed arrays) + 10-minute sprint leg (19 kn).
            bool drift = (c.WarMinute % 30) < 20;
            return drift ? 7.5 : Math.Min(19.0, u.Item.TopKnots > 0 ? u.Item.TopKnots : 19.0);
        }
        double cruise = Campaign.CruiseKnots(u);
        if (!c.Hurries(u)) return cruise;
        var group = u.Group == 0 ? new List<Unit> { u } : c.Computer.Afloat.Where(v => v.Group == u.Group).ToList();
        return Math.Max(cruise, Tuning.HurryShare * group.Min(v => v.Item.TopKnots > 0 ? v.Item.TopKnots : Campaign.CruiseKnots(v)));
    }

    /// <summary>Between steps: ships out of a fight take the orders that waited, and news from the plot or of a hit goes to the
    /// commanders at once, who give new orders.</summary>
    void React(Campaign c)
    {
        if (watched == null || c.Phase != Phase.War) return;
        foreach (int id in waiting.ToList())
        {
            var w = watched.FirstOrDefault(x => x.Placed.UnitId == id && x.Unit != null && !x.Sunk);
            var u = c.Computer.Afloat.FirstOrDefault(x => x.Id == id);
            if (w == null || u == null) waiting.Remove(id);
            else if (!Fighting(w)) GiveOrder(c, Plan, u);
        }
        string line = Reactions.News(c, elapsed, Pieces().Where(g => !Gone(g)).Select(g => (g[0].Placed.UnitId, g[0].Placed.Side, DamageOf(g))).ToList());
        if (line == null) return;
        int logBefore = c.Entries.Count;
        var phaseBefore = c.Phase;
        Session.RunStep(line);
        News(c, logBefore, phaseBefore);
        GiveOrders(c, Plan);
        if (c.Spectate && c.TakeResheeted() is { Count: > 0 } resheeted) FollowNow(resheeted);
    }

    /// <summary>Puts the ships of a side the computer commands in formations by their campaign groups. Returns the ships that have begun to lead or
    /// to sail alone, which need a route of their own.</summary>
    List<Unit> FormSide(Campaign c, Side side, int number)
    {
        var units = side.Units.ToDictionary(u => u.Id);
        var ships = watched.Where(w => w.Placed.Side == number && w.Unit is Vessel && !w.Sunk && !w.Unit.IsDestroyed && units.ContainsKey(w.Placed.UnitId))
            .Select(w => (watched: w, unit: units[w.Placed.UnitId])).ToList();
        Formations.Match(c, side, ships.Select(s => (s.unit, s.watched.Unit)).ToList());
        var leading = new List<Unit>();
        foreach (var (w, u) in ships)
        {
            bool leads = Formations.Steers(w.Unit);
            if (leads && !w.Placed.Leads) leading.Add(u);
            w.Placed.Leads = leads;
        }
        return leading;
    }

    /// <summary>Gives each ship in the scene its campaign name, as the game does one that a mission names.</summary>
    internal static void NameShips()
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        var names = c.Human.Units.Concat(c.Computer.Units).Where(u => u.ShipName != null).ToDictionary(u => u.Id, u => u.ShipName);
        foreach (var (id, _, unit) in LiveUnits())
        {
            if (!names.TryGetValue(id, out var name) || unit._obp == null || unit._obp._objectName == name) continue;
            unit._obp._objectName = unit._obp._shortName = name;
            unit._obp._nameOverride = unit._obp._shortNameOverride = true;
            unit.setName(name);
        }
    }

    /// <summary>The units in the scene now, by campaign id: side 1 is the human's, 2 the computer's.</summary>
    internal static IEnumerable<(int id, int side, ObjectBase unit)> LiveUnits() =>
        Instance?.watched == null ? Enumerable.Empty<(int, int, ObjectBase)>()
            : Instance.watched.Where(w => w.Unit != null && !w.Sunk && !w.Unit.IsDestroyed).Select(w => (w.Placed.UnitId, w.Placed.Side, w.Unit)).ToList();

    /// <summary>Runs a line the mod writes between steps, and shows its news in the game's message log at once.</summary>
    internal static void Report(string line)
    {
        var c = Session.Commands?.Campaign;
        if (c == null || Instance == null) return;
        int before = c.Entries.Count;
        Session.RunStep(line);
        Instance.News(c, before, c.Phase);
        Shipyard.Refresh();
    }

    /// <summary>Whether time can be jumped now: in the campaign mission, once its units are found, and not once the war is
    /// over.</summary>
    internal static bool CanJump => Plan is { Campaign: true } && Instance is { inMission: true, watched: not null }
                                    && Session.Commands?.Campaign is Campaign { Phase: not Phase.Over, InTactical: true };

    /// <summary>Whether the player has an active engagement in war now (strictly FoW-safe: player-known contacts only).</summary>
    internal static bool InContactNow => Session.Commands?.Campaign?.Phase == Phase.War && PlayerEngagements().Count > 0;

    /// <summary>
    /// Jumps time ahead by some hours, run by the campaign's rules: see Campaign.Jump. It may stop early, at a battle in
    /// war or a change of phase.
    /// <list type="bullet">
    /// <item>The human's ships sail their orders in the game: a leading or lone ship through its waypoints in order at the
    /// speed ordered, a ship in a formation beside its leader. The computer's ships follow the campaign's orders.</item>
    /// <item>Afterwards each ship is put where the rules have it, with the rest of its route as waypoints. The human's
    /// leading ships take back the waypoints they have left, with each one's own orders, and their speed order: see
    /// ShipOrders. Ships at one
    /// point, or on land, each take a clear sea square near it: Theatre.Berths. A ship in a harbour slot stays in it.
    /// Shore sites stay where they stand.</item>
    /// <item>Ships the rules lost, as to mines, leave the scene. The game's clock and date move on by the time jumped.</item>
    /// <item>The rules fly the aircraft through the jump; afterwards they are in the air where the rules have them: see
    /// AirJump.</item>
    /// <item>The scene's own clocks move on: fires, leaks, sonobuoys, weapons in flight and civilian traffic. See
    /// SceneJump.</item>
    /// <item>It takes several frames, with the game paused and a screen over it that plays the jump back: see
    /// JumpReplay.</item>
    /// </list>
    /// </summary>
    internal void Jump(int hours)
    {
        if (jumping || !CanJump || Session.Commands?.Campaign == null) return;
        if (BlockingWeapons().Count > 0)
        {
            Globals._mainGameViewModel?.RaiseAlert("Campaign: Weapons in flight — let salvos resolve.");
            return;
        }
        if (InContactNow)
        {
            Globals._mainGameViewModel?.RaiseAlert("Campaign: Active engagement — break contact or resolve fight.");
            return;
        }
        // FoW-honest anti-exploit: if an undetected enemy lethal weapon is in flight, do not delete it via SceneJump.
        if (AnyLethalWeaponInFlight())
        {
            Globals._mainGameViewModel?.RaiseAlert("Campaign: Contact / battle imminent — jump aborted.");
            return;
        }
        jumping = true;
        StartCoroutine(Frames(Jumping(hours)));
    }

    /// <summary>Whether a jump is under way.</summary>
    bool jumping;
    internal bool IsJumping => jumping;
    /// <summary>Game minutes since the two sides were last in contact.</summary>
    internal double QuietForMinutes => QuietFor;

    /// <summary>Runs a jump over several frames, and ends it if it fails.</summary>
    System.Collections.IEnumerator Frames(System.Collections.IEnumerator jump)
    {
        while (true)
        {
            try
            {
                if (!jump.MoveNext()) break;
            }
            catch (Exception e)
            {
                Entry.Log.LogError($"Time jump: {e}");
                break;
            }
            yield return jump.Current;
        }
        jumping = false;
    }

    /// <summary>A jump: the screen goes up and the game is paused, the rules run, the screen plays the jump back, and the
    /// scene is moved on.</summary>
    System.Collections.IEnumerator Jumping(int hours)
    {
        bool ours = !GameTime.IsPaused();
        var plan = Plan;
        try
        {
            if (ours) GameTime.Pause();
            var start = Singleton<SeaPower.Environment>.InstanceExists() ? Singleton<SeaPower.Environment>.Instance.DateTime : Session.Commands.Campaign.Now;
            try { JumpReplay.Open(hours, start); }
            catch (Exception e) { Entry.Log.LogError($"Jump playback: {e}"); JumpReplay.Close(); }
            // The frame that draws it.
            yield return null;
            yield return null;
            if (!Same(plan)) yield break;
            var moveOn = RunJump(hours);
            if (moveOn == null) yield break;
            while (Same(plan) && Playing()) yield return null;
            yield return null;
            if (Same(plan)) moveOn();
        }
        finally
        {
            JumpReplay.Close();
            if (ours && Same(plan)) GameTime.UnPause();
        }
    }

    /// <summary>Whether the mission a jump began in is still running.</summary>
    static bool Same(BattlePlan plan) => Plan == plan && Singleton<MissionManager>.InstanceExists(false);

    static bool Playing()
    {
        try { return JumpReplay.Step(Time.unscaledDeltaTime); }
        catch (Exception e)
        {
            Entry.Log.LogError($"Jump playback: {e}");
            return false;
        }
    }

    /// <summary>Runs the rules for a jump. Returns the call that then moves the scene on, or null if there is no jump.</summary>
    Action RunJump(int hours)
    {
        var c = Session.Commands?.Campaign;
        var plan = Plan;
        if (c == null || plan == null || watched == null || !CanJump) return null;
        Note();
        var units = c.Player.Units.Concat(c.Neighbour.Units).ToDictionary(u => u.Id);
        var live = watched.Where(w => !w.Sunk && w.Unit != null && !w.Unit.IsDestroyed && !double.IsNaN(w.Lat)
                                      && units.ContainsKey(w.Placed.UnitId)).ToList();
        var leading = live.ToDictionary(w => w, w => w.Placed.Leads);
        SyncForces(live);
        Watched LeaderOf(Watched w) =>
            units[w.Placed.UnitId].Group is int g && g > 0
                ? live.Where(l => l.Placed.Leads && l.Placed.Side == w.Placed.Side && units[l.Placed.UnitId].Group == g)
                    .OrderByDescending(l => l.Unit.IsFormationLeader).FirstOrDefault() : null;
        // The human's leading ships' orders: kept to give back afterwards, and reported to the rules.
        var orders = live.Where(w => w.Placed.Side == 1 && w.Placed.Leads).ToDictionary(w => w, w => ShipOrders.Keep(w.Unit, plan));
        var parts = new List<string>();
        foreach (var w in live)
        {
            var (x, y) = plan.KmOf(w.Lat, w.Lon);
            string part = FormattableString.Invariant($"{w.Placed.UnitId}:{x:0.##}:{y:0.##}");
            if (w.Placed.Side == 1)
            {
                // A ship in a formation sails its leader's route, beside it, at its speed.
                var lead = w.Placed.Leads ? w : LeaderOf(w);
                if (lead != null && orders.TryGetValue(lead, out var o) && o.Points.Count > 0)
                {
                    var (lx, ly) = plan.KmOf(lead.Lat, lead.Lon);
                    var points = o.Stopped ? new List<(double x, double y)> { (lx, ly) } : o.Points;
                    var (gx, gy) = (points[^1].x + x - lx, points[^1].y + y - ly);
                    string before = string.Join(";", points.Take(points.Count - 1).Select(p => FormattableString.Invariant($"{p.x + x - lx:0.##};{p.y + y - ly:0.##}")));
                    part += FormattableString.Invariant($":{gx:0.##}:{gy:0.##}:{(o.Stopped ? 0 : o.Knots):0.#}:{before}");
                }
            }
            parts.Add(part);
        }
        int logBefore = c.Entries.Count;
        var phaseBefore = c.Phase;
        var weatherBefore = c.Weather;
        // Damage the game did to national sites since the last step counts before the rules run on.
        NationalSites.Report(c);
        // Snapshot active fires/flooding and SSK battery/snorkel states before jumping.
        var preSnorkeling = new HashSet<int>();
        foreach (var w in live)
        {
            var (fires, floodRate) = ActiveFireAndFlood(w.Unit);
            if (fires > 0 || floodRate > 0.001)
                parts.Add(FormattableString.Invariant($"dc{w.Placed.UnitId}:{fires}:{floodRate:0.###}"));
            if (w.Unit is Submarine sub && units.TryGetValue(w.Placed.UnitId, out var su) && !su.Item.Nuclear)
            {
                float batt = sub.BatteryChargePercentage != null ? sub.BatteryChargePercentage.Value : 100f;
                bool snork = sub.isSnorkelMastOut();
                if (snork) preSnorkeling.Add(w.Placed.UnitId);
                parts.Add(FormattableString.Invariant($"sub{w.Placed.UnitId}:{batt:0.#}:{(snork ? 1 : 0)}"));
            }
        }
        // Sync human live tracks into rules before jumping so Campaign.Jump does not wake the player for contacts
        // already tracked on the tactical map.
        if (c.Phase == Phase.War)
            Session.RunStep(("tactical watched " + string.Join(",", SeenBy(Globals._playerTaskforce, 2))).TrimEnd());
        var timer = System.Diagnostics.Stopwatch.StartNew();
        parts.AddRange(AirJump.Report(plan));
        JumpDisplay.Begin(c, orders.Keys.Select(w => new JumpDisplay.Force
        {
            Lead = w.Placed.UnitId, Ships = ForceOf(w.Placed.UnitId), Goal = orders[w].Points.Count > 0 && !orders[w].Stopped ? orders[w].Points[^1] : null,
        }).ToList());
        var lastJump = c.LastJump;
        Session.RunStep($"tactical jump {hours * 60} " + string.Join(" ", parts));
        long rulesMs = timer.ElapsedMilliseconds;
        if (c.LastJump != lastJump)
            try { JumpReplay.Play(c, c.LastJump); }
            catch (Exception e) { Entry.Log.LogError($"Jump playback: {e}"); }
        return MoveOn;

        void MoveOn()
        {
            timer.Restart();
            var laps = new List<string>();
            long lapped = 0;
            void Lap(string what)
            {
                laps.Add($"{what} {timer.ElapsedMilliseconds - lapped}");
                lapped = timer.ElapsedMilliseconds;
            }
            AdvanceClock(Session.Commands.Jumped);
            if (Session.Commands.Jumped > 0)
            {
                var dcDeltas = new Dictionary<ObjectBase, double>();
                foreach (var w in live)
                    if (w.Unit != null && !w.Unit.IsDestroyed && c.JumpDcDamage.TryGetValue(w.Placed.UnitId, out double delta) && delta > 0.001)
                        dcDeltas[w.Unit] = delta;
                SceneJump.Run(c, Session.Commands.Jumped, dcDeltas);
                Lap("civilians");
                AirJump.KeepReady();
                AirJump.LandAll();
                EnemyAirStaff.Advance(Session.Commands.Jumped * 60.0);
                AirControl.OnJump(Session.Commands.Jumped * 60.0);
                Lap("landing");
                AirJump.FlyFlights(c, plan);
                AirJump.RestoreReady(Session.Commands.Jumped * 60.0);
                Lap("flying");
            }

            // Ships the rules lost leave the scene; the rest go where the rules have them.
            foreach (var w in live.Where(w => units[w.Placed.UnitId].Sunk).ToList())
            {
                w.Sunk = w.Reported = true;
                Depart(plan, units[w.Placed.UnitId]);
            }
            var nav = c.Theatre.Nav();
            bool Sea(double x, double y) => nav == null || nav.IsSea(x, y) || c.IsHarbourSlot(x, y);
            var taken = new HashSet<(double x, double y)>();
            // Only ships and submarines are put back: a shore site stays where it stands, as the rules never move one, and a
            // site on land would otherwise be given a clear sea square.
            foreach (var spot in live.Where(w => !w.Sunk && (units[w.Placed.UnitId].Item.IsSurface || units[w.Placed.UnitId].Item.IsSubmarine)).GroupBy(w =>
                     {
                         var u = units[w.Placed.UnitId];
                         return (Math.Round(u.X * 2) / 2, Math.Round(u.Y * 2) / 2);
                     }))
            {
                var list = spot.OrderBy(w => w.Placed.UnitId).ToList();
                var first = units[list[0].Placed.UnitId];
                var points = list.Count == 1 && Sea(first.X, first.Y)
                    ? new List<(double x, double y)> { (first.X, first.Y) }
                    : c.Theatre.Berths(spot.Key.Item1, spot.Key.Item2, list.Count, taken);
                for (int i = 0; i < list.Count; i++)
                {
                    var w = list[i];
                    MoveTo(plan, w, points[i].x, points[i].y);
                    if (!w.Placed.Leads) continue;
                    // The human's ship takes back the waypoints it has left, with their own orders, and its speed.
                    // One its standing orders steered has new waypoints, theirs.
                    if (orders.TryGetValue(w, out var kept) && kept.HasWaypoints && !c.OnSheet(units[w.Placed.UnitId]))
                    {
                        w.Ordered = true;
                        kept.Restore(w.Unit, c, units[w.Placed.UnitId], plan);
                        FaceNextWaypoint(w.Unit);
                        continue;
                    }
                    foreach (var (px, py) in c.PathOf(units[w.Placed.UnitId])) w.Placed.Path.Add(plan.LatLonOf(px, py));
                    w.Ordered = false;
                    Order(w);
                    FaceNextWaypoint(w.Unit);
                }
            }
            // Place formation wingmen at their Formation station offsets around their leader (validated for sea/depth).
            var leadersByForm = live.Where(w => !w.Sunk && w.Unit is Vessel && w.Unit.Formation != null && !w.Unit.IsFormationWingman)
                .GroupBy(w => w.Unit.Formation).ToDictionary(g => g.Key, g => g.First());
            foreach (var w in live.Where(w => !w.Sunk && w.Unit is Vessel && w.Unit.Formation != null && w.Unit.IsFormationWingman))
            {
                if (!leadersByForm.TryGetValue(w.Unit.Formation, out var lead)) continue;
                try
                {
                    var station = w.Unit.Formation.GetStationForUnit(w.Unit);
                    if (station == null || lead.Unit._geoPosition == null) continue;
                    var offset = lead.Unit.transform.rotation * station.StationPosition;
                    float distNm = (float)(Math.Sqrt(offset.x * offset.x + offset.z * offset.z) / 27.559496);
                    float bearing = (float)((Math.Atan2(offset.x, offset.z) * 180.0 / Math.PI + 360.0) % 360.0);
                    var at = distNm > 0.01f ? lead.Unit._geoPosition.GeoOffsetByDistanceOnHeading(distNm, bearing) : lead.Unit._geoPosition;
                    var (kx, ky) = plan.KmOf(at._latitude, at._longitude);
                    if (!Sea(kx, ky) || !Deep(at, ShipDepthM, out _)) continue;
                    var worldPos = Utils.longLatToLocalV3(at, Globals._currentCenterTile);
                    worldPos.y = w.Unit.transform.position.y;
                    w.Unit.transform.position = worldPos;
                    w.Unit.transform.rotation = lead.Unit.transform.rotation;
                    w.Unit._geoPosition = at;
                    (w.Lat, w.Lon) = (at._latitude, at._longitude);
                }
                catch (Exception e) { Entry.Log.LogWarning($"Could not place wingman {w.Placed.UnitId} on station: {e.Message}"); }
            }
            // Apply post-jump SSK battery charge and snorkel state without overriding non-snorkeling player depth.
            foreach (var w in live.Where(w => !w.Sunk && w.Unit is Submarine))
            {
                if (!c.JumpSubBattery.TryGetValue(w.Placed.UnitId, out var sb)) continue;
                var sub = (Submarine)w.Unit;
                try
                {
                    if (sub.BatterySystem != null && sub.BatterySystem.MaxCapacity > 0f)
                        sub.BatterySystem.CapacityLeft = Math.Clamp((float)(sb.batteryPct / 100.0), 0.05f, 1f) * sub.BatterySystem.MaxCapacity;
                    if (preSnorkeling.Contains(w.Placed.UnitId) && !sb.snorkeling && sub.isSnorkelMastOut())
                        sub.setSnorkelMastOutState(false);
                    // Clamp submerged position to safe bathymetry so a sub never emerges underground in shallow straits.
                    float seaFloor = TerrainUtils.GetRealHeightInMetersAt(sub._geoPosition);
                    if (seaFloor > -9000f && seaFloor < -10f)
                    {
                        float maxDepthUnity = Math.Max(0f, (-seaFloor - 8f) * 0.01488f); // ~100ft/m safety keel clearance
                        if (sub.transform.position.y < -maxDepthUnity)
                        {
                            var pos = sub.transform.position;
                            pos.y = -maxDepthUnity;
                            sub.transform.position = pos;
                        }
                    }
                }
                catch (Exception e) { Entry.Log.LogWarning($"Could not sync SSK {w.Placed.UnitId} battery: {e.Message}"); }
            }
            Physics.SyncTransforms();
            if (Session.Commands.Jumped > 0) SceneJump.PruneStaleTracks(Session.Commands.Jumped);
            // The ships moved by the jump are checked against the game's terrain again.
            floated.Clear();
            Lap("ships");
            // Outside a jump, a ship in formation takes orders of its own again, such as to go home for fuel.
            foreach (var w in live.Where(w => w.Placed.Side == 1)) w.Placed.Leads = leading[w];
            if (c.LastJump != lastJump) JumpDisplay.End(c, hours);
            LkpOverlay.OnJump(c);
            AfterStep(c, plan, logBefore, phaseBefore, weatherBefore);
            Session.SaveIfDirty();
            Lap("rest");
            Entry.Log.LogInfo($"Time jump: scene, in ms: {string.Join(", ", laps)}");
            Entry.Log.LogInfo($"Time jump: +{hours}h asked, {Session.Commands.Jumped / 60.0:0.#} h jumped, {c.Phase}; rules {rulesMs} ms, game {timer.ElapsedMilliseconds} ms");
        }
    }

    /// <summary>Tells the rules which of the human's ships sail in formation in the game, as the player may form and break
    /// formations there at any time. Each formation is one force in a jump.</summary>
    static void SyncForces(List<Watched> live)
    {
        var ours = live.Where(w => w.Placed.Side == 1 && (w.Unit is Vessel || w.Unit is Submarine)).ToList();
        bool commanded = Session.Commands?.Campaign is { Spectate: true, Scenario: { TaskGroups: true } };
        foreach (var w in ours) w.Placed.Leads = commanded ? Formations.Steers(w.Unit) : !w.Unit.IsFormationWingman;
        var forces = ours.Where(w => w.Unit.Formation != null).GroupBy(w => w.Unit.Formation).Where(g => g.Count() > 1)
            .Select(g => string.Join(",", g.OrderByDescending(w => w.Placed.Leads).Select(w => w.Placed.UnitId)));
        Session.RunStep(("tactical forces " + string.Join(" ", forces)).TrimEnd());
    }

    /// <summary>Where a campaign unit is in the scene, in km on the theatre's map, or null if it is not there.</summary>
    internal static (double x, double y)? KmOf(int id)
    {
        var w = Instance?.watched?.FirstOrDefault(x => x.Placed.UnitId == id && !x.Sunk && !double.IsNaN(x.Lat));
        return w == null ? null : Plan.KmOf(w.Lat, w.Lon);
    }

    /// <summary>The campaign number of one of the human's ships or submarines in the scene, or null for anything else.</summary>
    internal static int? IdOf(ObjectBase unit) => unit == null ? null
        : Instance?.watched?.FirstOrDefault(w => w.Placed.Side == 1 && !w.Sunk && w.Unit == unit && (unit is Vessel || unit is Submarine))?.Placed.UnitId;

    /// <summary>The human's forces in the scene: each formation, its leader first, with its name, and each ship in none.</summary>
    internal static List<(string name, List<int> ids)> Forces()
    {
        var ours = (Instance?.watched ?? new List<Watched>())
            .Where(w => w.Placed.Side == 1 && !w.Sunk && w.Unit != null && (w.Unit is Vessel || w.Unit is Submarine)).ToList();
        return ours.GroupBy(w => (object)w.Unit.Formation ?? w).Select(g =>
            (g.Count() > 1 ? g.First().Unit.Formation?.Name : null, g.OrderBy(w => w.Unit.IsFormationWingman).Select(w => w.Placed.UnitId).ToList())).ToList();
    }

    /// <summary>The campaign numbers of a ship and those in formation with it, itself first.</summary>
    internal static List<int> ForceOf(int id)
    {
        var all = Instance?.watched;
        var ids = new List<int> { id };
        var unit = all?.FirstOrDefault(w => w.Placed.UnitId == id && w.Unit != null && !w.Sunk)?.Unit;
        if (unit?.Formation == null) return ids;
        ids.AddRange(all.Where(w => w.Placed.Side == 1 && w.Placed.UnitId != id && !w.Sunk && w.Unit != null && (w.Unit is Vessel || w.Unit is Submarine)
                                    && w.Unit.Formation == unit.Formation).Select(w => w.Placed.UnitId));
        return ids;
    }

    /// <summary>Moves the game's clock and date on by some minutes, and its sky with them.</summary>
    static void AdvanceClock(int minutes)
    {
        if (minutes <= 0 || !Singleton<SeaPower.Environment>.InstanceExists()) return;
        var env = Singleton<SeaPower.Environment>.Instance;
        var to = env.DateTime.AddMinutes(minutes);
        env.Year = to.Year;
        env.Month = to.Month;
        env.Day = to.Day;
        env.Hour = to.Hour;
        env.Minutes = to.Minute;
        env.UpdateHourMinSecVal();
        if (Singleton<DynamicSky>.InstanceExists()) Singleton<DynamicSky>.Instance.ForceUpdate();
    }

    /// <summary>Orients a ship or submarine toward its first remaining waypoint, if it has one.</summary>
    static void FaceNextWaypoint(ObjectBase unit)
    {
        try
        {
            var next = unit?._userRoot?.TaskViewModels?.Select(t => t?.Task).OfType<GoToWaypointTask>().FirstOrDefault()?._waypointGeoPos?.value;
            if (!next.HasValue || unit._geoPosition == null) return;
            float heading = (float)unit._geoPosition.HeadingRangeMeters(next.Value).heading;
            unit.transform.rotation = Quaternion.Euler(0, Utils.TrueHeadingToUnityYaw(heading, unit._geoPosition), 0);
        }
        catch { }
    }

    /// <summary>Puts a unit at a point at once, stopped, with its waypoints and route cleared. A submarine keeps its depth.</summary>
    static void MoveTo(BattlePlan plan, Watched w, double x, double y)
    {
        try
        {
            var (lat, lon) = plan.LatLonOf(x, y);
            var at = new GeoPosition(lat, lon);
            ClearWaypoints(w.Unit);
            float depth = w.Unit.transform.position.y;
            var to = Utils.longLatToLocalV3(at, Globals._currentCenterTile);
            if (w.Unit is Submarine) to.y = depth;
            w.Unit.transform.position = to;
            Physics.SyncTransforms();
            w.Unit._geoPosition = at;
            (w.Lat, w.Lon) = (lat, lon);
            (w.WaypointLat, w.WaypointLon) = (double.NaN, double.NaN);
            w.Placed.Path.Clear();
            if (w.Unit is Vessel vessel)
            {
                var stop = new ConstantSpeed(0f, vessel);
                vessel.SetSpeedCommand(in stop);
            }
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not move unit {w.Placed.UnitId} for the time jump: {e.Message}");
        }
    }

    /// <summary>
    /// Aircraft the campaign has that the mission does not, such as new deliveries, join a land airfield of their side
    /// through the game's own AddVehicle. That works only where the airfield already holds a squadron of the type. Others
    /// wait for the mission to be built again.
    /// </summary>
    void LandDeliveries(Campaign c, BattlePlan plan)
    {
        var known = new HashSet<int>(plan.Aircraft.Select(a => a.UnitId));
        List<FlightDeck> decks = null;
        foreach (var (side, tf) in new[] { (c.Human, 1), (c.Computer, 2) })
            foreach (var u in c.Grounded(side).Where(u => u.CarrierId == 0 && !known.Contains(u.Id)))
            {
                decks ??= Singleton<ObjectsManager>.Instance._listOfAllObjects
                    .Where(o => o is LandUnit && o != null && !o.IsDestroyed && o._obp?._flightDeck?._vehiclesOnBoard != null).Select(o => o._obp._flightDeck).ToList();
                // Its squadron's base first, then the nearest to it.
                var home = c.HomeOfPlane(u);
                double Far(FlightDeck d)
                {
                    var (x, y) = plan.KmOf(d._baseObject._geoPosition._latitude, d._baseObject._geoPosition._longitude);
                    return home is (double hx, double hy) ? (x - hx) * (x - hx) + (y - hy) * (y - hy) : 0;
                }
                var deck = decks.OrderBy(Far).FirstOrDefault(d => (d._baseObject._taskforce == Globals._playerTaskforce ? 1 : d._baseObject._taskforce == Globals._enemyTaskforce ? 2 : 0) == tf
                                                     && d._vehiclesOnBoard.Any(v => v._fileName == u.Item.Key));
                if (deck == null || !deck.AddVehicle(u.Item.Key, BattleMission.SquadronKey(u), 1, logErrors: false)) continue;
                plan.Aircraft.Add(new Placed { UnitId = u.Id, Type = u.Item.Key, Side = tf });
                Entry.Log.LogInfo($"Delivered: {u.Name} joins {deck._baseObject.getUIDAndName()}.");
            }
    }

    /// <summary>
    /// Aircraft lost since the last step, by campaign id. An aircraft type with fewer left than the mission began with has
    /// lost the difference, once it has been short at two steps running: a count taken as an aircraft moves between a deck
    /// and the air may miss it. The ids are taken in the order the end of the mission takes them, airborne ones first.
    /// </summary>
    List<int> AircraftLost(BattlePlan plan)
    {
        var ids = new List<int>();
        // At high speed several steps may run on one count: one count cannot confirm itself.
        if (aircraftLeft.Count == 0 || counts == countUsed) return ids;
        countUsed = counts;
        foreach (var type in plan.Aircraft.GroupBy(a => (a.Side, a.Type)))
        {
            var planes = type.OrderByDescending(a => a.Airborne).ToList();
            int short_ = Math.Max(0, planes.Count - aircraftLeft.GetValueOrDefault(type.Key));
            int sure = Math.Min(short_, missing.GetValueOrDefault(type.Key));
            missing[type.Key] = short_;
            int done = airLost.GetValueOrDefault(type.Key);
            if (sure <= done) continue;
            ids.AddRange(planes.Skip(done).Take(sure - done).Select(a => a.UnitId));
            airLost[type.Key] = sure;
        }
        return ids;
    }

    /// <summary>
    /// In war, the two sides are hostile, as the mission editor's relations set them. Checked every second, since the war
    /// can start between the clock's steps, as when the player declares it, and a game save from peace loads neutral.
    /// </summary>
    static void Hostile()
    {
        try
        {
            if (!Singleton<TaskforceManager>.InstanceExists(false)) return;
            var relations = Singleton<TaskforceManager>.Instance.Relations;
            if (relations.Get(Globals._playerTaskforce, Globals._enemyTaskforce) == RelationsState.Hostile) return;
            relations.Set(Globals._playerTaskforce, Globals._enemyTaskforce, RelationsState.Hostile);
            Entry.Log.LogInfo("The war makes the two sides hostile.");
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"The war could not make the two sides hostile: {e.Message}");
        }
    }

    int quietSteps;
    const int StepsPerDay = 144;

    /// <summary>Weapon settings held while a ceasefire or the war's end stops the fighting, to give back when it resumes.</summary>
    readonly Dictionary<ObjectBase, ObjectBase.WeaponStatus> held = new Dictionary<ObjectBase, ObjectBase.WeaponStatus>();

    /// <summary>
    /// The campaign's news from a step, in the game's alert log: only what matters in a fight, which is the war itself,
    /// deliveries, the weather and politics. Fleet and fuel notes wait for the campaign view's log.
    /// </summary>
    void News(Campaign c, int logBefore, Phase phaseBefore)
    {
        try
        {
            foreach (var entry in c.Entries.Skip(logBefore))
                if (entry.Kind is LogKind.War or LogKind.Delivery or LogKind.Weather or LogKind.Politics or LogKind.Sea)
                    Globals._mainGameViewModel?.RaiseAlert("Campaign: " + entry.Text);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Campaign news in the tactical view: {e.Message}");
        }
    }

    /// <summary>While a ceasefire lasts, or once the war is over, every unit on both sides holds its fire. When a ceasefire
    /// ends, each takes back the setting it had.</summary>
    void HoldFire()
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        foreach (var o in objects)
        {
            if (o == null || o.IsDestroyed || (o._taskforce != Globals._playerTaskforce && o._taskforce != Globals._enemyTaskforce)) continue;
            if (!held.ContainsKey(o))
            {
                bool loaded = Loaded(o);
                held[o] = loaded ? ObjectBase.WeaponStatus.Free : o._weaponStatus;
                if (loaded && o._ai != null) o._ai._goesActiveOnAlert = true;
            }
            o._weaponStatus = ObjectBase.WeaponStatus.Hold;
        }
    }

    /// <summary>Whether a computer's ship, submarine or site is on hold from a game save made while the fighting was
    /// stopped. The game never holds the fire of one itself. Such a save also stops it raising the alarm when attacked.</summary>
    static bool Loaded(ObjectBase o) =>
        o._taskforce == Globals._enemyTaskforce && !o.IsAirUnit && o._weaponStatus == ObjectBase.WeaponStatus.Hold;

    /// <summary>In war, any of the computer's units still on hold from a game save may fire.</summary>
    static void FreeComputer()
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        foreach (var o in objects)
        {
            if (o == null || o.IsDestroyed || o._ai == null || !Loaded(o)) continue;
            o._weaponStatus = ObjectBase.WeaponStatus.Free;
            o._ai._goesActiveOnAlert = true;
        }
    }

    /// <summary>As the game saves the campaign mission, units take back the settings they had before the fighting stopped,
    /// or before the limit on firing tightened them, so the save does not keep either as their own. The next tick holds or
    /// limits their fire again.</summary>
    internal static void BeforeSave()
    {
        Instance?.ResumeFire();
        Instance?.FreeLimited();
    }

    /// <summary>Units the limit on firing has set weapons tight, to set weapons free again when it no longer holds.</summary>
    readonly HashSet<ObjectBase> limited = new HashSet<ObjectBase>();

    /// <summary>
    /// In war, a side below rung 1 may not start a fight in the enemy's waters, and no side may start one in a third
    /// country's waters, as in a time jump (Campaign.MayAttackAt). The game sets fire per unit, not per target, so this is
    /// the nearest it can come:
    /// <list type="bullet">
    /// <item>A weapons-free unit is set weapons tight while it is where its side may not start a fight, or while the nearest
    /// enemy unit it has identified is. The game's AI engages the nearest unit it has identified first
    /// (ActionTask_CheckForTargets). Weapons tight still lets it fire at what attacks it.</item>
    /// <item>It goes back to weapons free once neither holds.</item>
    /// <item>A unit set to hold or weapons tight by its own commander is left alone.</item>
    /// </list>
    /// A unit ordered by hand to attack a target still fires.
    /// </summary>
    void LimitFire(Campaign c)
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null || c == null) return;
        foreach (var o in objects)
        {
            if (o == null || o.IsDestroyed || !o.isUnit() || o._geoPosition == null
                || (o._taskforce != Globals._playerTaskforce && o._taskforce != Globals._enemyTaskforce)) continue;
            var side = o._taskforce == Globals._playerTaskforce ? c.Human : c.Computer;
            bool keep = !MayFireAt(c, side, o) || NearestFoe(o) is ObjectBase foe && !MayFireAt(c, side, foe);
            if (keep && o._weaponStatus == ObjectBase.WeaponStatus.Free)
            {
                o._weaponStatus = ObjectBase.WeaponStatus.Tight;
                limited.Add(o);
            }
            else if (!keep && limited.Remove(o) && o._weaponStatus == ObjectBase.WeaponStatus.Tight)
                o._weaponStatus = ObjectBase.WeaponStatus.Free;
        }
        limited.RemoveWhere(o => o == null || o.IsDestroyed);
    }

    /// <summary>Whether a side may start a fight where an object is.</summary>
    static bool MayFireAt(Campaign c, Side side, ObjectBase o)
    {
        var (x, y) = c.Theatre.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
        return c.MayAttackAt(side, x, y);
    }

    /// <summary>The nearest hostile unit an object's side has identified, or null.</summary>
    static ObjectBase NearestFoe(ObjectBase o)
    {
        ObjectBase best = null;
        double bestDistance = double.MaxValue;
        foreach (var v in o._taskforce.PlottingTable.LocalVehicles)
        {
            var k = v.Key;
            if (k == null || k.IsDestroyed || !k.isUnit() || v.Value == null || !v.Value.Identified.Value || k._geoPosition == null
                || o._taskforce.RelationshipTo(k._taskforce) != RelationsState.Hostile) continue;
            double d = o._geoPosition.GetDistance(k._geoPosition);
            if (d < bestDistance) (best, bestDistance) = (k, d);
        }
        return best;
    }

    /// <summary>Sets every unit the limit on firing tightened back to weapons free.</summary>
    void FreeLimited()
    {
        foreach (var o in limited)
            if (o != null && !o.IsDestroyed && o._weaponStatus == ObjectBase.WeaponStatus.Tight) o._weaponStatus = ObjectBase.WeaponStatus.Free;
        limited.Clear();
    }

    /// <summary>Holds fire again at once after a save, if the fighting is stopped.</summary>
    internal static void AfterSave()
    {
        if (Instance != null && Session.Commands?.Campaign is Campaign { Phase: not Phase.War }) Instance.HoldFire();
    }

    void ResumeFire()
    {
        foreach (var kv in held)
            if (kv.Key != null && !kv.Key.IsDestroyed) kv.Key._weaponStatus = kv.Value;
        held.Clear();
    }

    /// <summary>A ship or submarine that enters service during the tactical view: made in its port, stopped, with the game's
    /// own calls for units that appear mid-mission.</summary>
    void Arrive(Campaign c, BattlePlan plan, Unit u)
    {
        if (u.Item.IsShore) { ArriveSite(c, plan, u); return; }
        try
        {
            int side = c.Human.Units.Contains(u) ? 1 : 2;
            var tf = side == 1 ? Globals._playerTaskforce : Globals._enemyTaskforce;
            // A clear sea square near its spot, past those the side's other ships there would take: Theatre.Berths.
            var own = side == 1 ? c.Human : c.Computer;
            int before = own.Afloat.Count(o => o != u && (o.Item.IsSurface || o.Item.IsSubmarine)
                                               && Math.Abs(o.X - u.X) < 0.5 && Math.Abs(o.Y - u.Y) < 0.5);
            // A ship in a harbour slot, as a new local build is, stays exactly there.
            var (bx, by) = c.InHarbourSlot(u) ? (u.X, u.Y) : c.Theatre.Berths(u.X, u.Y, before + 1)[before];
            var (lat, lon) = plan.LatLonOf(bx, by);
            var at = new GeoPosition(lat, lon);
            var objects = Singleton<ObjectsManager>.Instance;
            var centre = Singleton<SceneCreator>.Instance.GeoCenterPosition;
            ObjectBase made = u.Item.IsSubmarine
                ? objects.createSubmarine("Variant1", "default", u.Item.Key, objects._listOfAllObjects.Count + 1, centre, at, 0, Vector3.zero, tf)
                : objects.createShip("Variant1", "default", u.Item.Key, objects._listOfAllObjects.Count + 1, centre, at, 0, Vector3.zero, tf);
            if (made == null) return;
            made.transform.position = Utils.longLatToLocalV3(at, Globals._currentCenterTile);
            Physics.SyncTransforms();
            made._geoPosition = at;
            var placed = new Placed { UnitId = u.Id, Type = u.Item.Key, Side = side, Leads = true, Knots = Campaign.CruiseKnots(u), GoalLat = lat, GoalLon = lon };
            plan.Units.Add(placed);
            var w = new Watched { Placed = placed, Unit = made, StartRounds = Rounds(made), Rounds = Rounds(made), StartByClass = Magazines.Count(made), ByClass = Magazines.Count(made) };
            watched.Add(w);
            // A ship that enters from the map's edge, as a distant power's does after its passage, sails on for its
            // destination, such as its host port.
            if (u.Destination != u.Zone)
            {
                foreach (var (px, py) in c.PathOf(u)) placed.Path.Add(plan.LatLonOf(px, py));
                if (placed.Path.Count > 0) (placed.GoalLat, placed.GoalLon) = placed.Path[placed.Path.Count - 1];
                Order(w);
            }
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not bring unit {u.Id} into the tactical view: {e.Message}");
        }
    }

    /// <summary>A shore site that enters the tactical view: where the player placed it, or where the map puts it, made with
    /// the game's own call for land units. A battery arrives whole, as the mission file places it: BattleMission.BatteryPieces.</summary>
    void ArriveSite(Campaign c, BattlePlan plan, Unit u)
    {
        try
        {
            int side = c.Human.Units.Contains(u) ? 1 : 2;
            var tf = side == 1 ? Globals._playerTaskforce : Globals._enemyTaskforce;
            var at = u.SitePlaced ? new GeoPosition(plan.LatLonOf(u.X, u.Y).lat, plan.LatLonOf(u.X, u.Y).lon)
                : Geography.ShoreSpot(c, u) ?? new GeoPosition(plan.LatLonOf(u.X, u.Y).lat, plan.LatLonOf(u.X, u.Y).lon);
            // It may have moved: its new spot is checked for water afresh.
            SiteGround.Forget(u.Id);
            ArrivePiece(plan, u, u.Item.Key, at, side, tf);
            foreach (var (type, spot) in BattleMission.BatteryPieces(u.Item, at)) ArrivePiece(plan, u, type, spot, side, tf);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not bring site {u.Id} into the tactical view: {e.Message}");
        }
    }

    /// <summary>Makes one piece of a shore site at a point, and watches it under the site's unit.</summary>
    void ArrivePiece(BattlePlan plan, Unit u, string type, GeoPosition at, int side, Taskforce tf)
    {
        // Stand it on the ground, as the game's own spawner does: the terrain height there, never below sea level.
        // Height 0 puts a site on high ground underground.
        float ground = TerrainUtils.GetHeightAt(at);
        at._height = ground > 0f ? ground : 0f;
        var objects = Singleton<ObjectsManager>.Instance;
        var centre = Singleton<SceneCreator>.Instance.GeoCenterPosition;
        var made = objects.createLandUnit("Variant1", "default", type, objects._listOfAllObjects.Count + 1, centre, at, 0, Vector3.zero, tf);
        if (made == null)
        {
            Entry.Log.LogWarning($"Could not bring {type} of site {u.Id} into the tactical view.");
            return;
        }
        // The game snaps a land unit to the ground on its first frames only with a height correction set. A mission
        // file's "low" sets it; this call does not, so set it as the game does for its own background land units.
        made._altitudeCorrection = ObjectBase.AltitudeCorrection.Low;
        var placed = new Placed { UnitId = u.Id, Type = type, Side = side, GoalLat = at._latitude, GoalLon = at._longitude };
        plan.Units.Add(placed);
        watched.Add(new Watched { Placed = placed, Unit = made, StartRounds = Rounds(made), Rounds = Rounds(made), StartByClass = Magazines.Count(made), ByClass = Magazines.Count(made) });
    }

    /// <summary>A unit that leaves service during the tactical view, as a ship for a refit or a shore site that moves: every
    /// piece of it is taken out of the scene with the game's own call, and no longer watched, so it is not counted lost. It
    /// arrives again when it is back.</summary>
    void Depart(BattlePlan plan, Unit u)
    {
        foreach (var w in watched.Where(x => x.Placed.UnitId == u.Id).ToList())
        {
            watched.Remove(w);
            plan.Units.Remove(w.Placed);
            try
            {
                if (w.Unit != null && !w.Unit.IsDestroyed) w.Unit.despawnObject();
            }
            catch (Exception e)
            {
                Entry.Log.LogWarning($"Could not take unit {u.Id} out of the tactical view: {e.Message}");
            }
        }
    }

    /// <summary>Takes away a unit's waypoints.</summary>
    internal static void ClearWaypoints(ObjectBase unit)
    {
        var root = unit._userRoot;
        if (root?.TaskViewModels == null) return;
        foreach (var task in root.TaskViewModels.Select(t => t?.Task).OfType<GoToWaypointTask>().ToList()) root.DeleteTask(task);
    }

    /// <summary>The campaign ids of the ships, submarines and shore sites of a side, 1 the human's or 2 the computer's, that a
    /// task force holds a live track on.</summary>
    IEnumerable<int> SeenBy(Taskforce viewer, int side)
    {
        var tracks = viewer?.PlottingTable?.Vehicles;
        if (tracks == null || watched == null) yield break;
        var byObject = watched.Where(w => w.Unit != null && !w.Sunk && w.Placed.Side == side).ToDictionary(w => w.Unit, w => w.Placed.UnitId);
        foreach (var v in tracks)
            if (v?.Object != null && v.HasLiveTrack && byObject.TryGetValue(v.Object, out int id)) yield return id;
    }

    /// <summary>Whether a weapon in the scene is lethal ordnance currently in flight (excludes mines, sonobuoys,
    /// chaff, noisemakers, decoys, and fuel tanks).</summary>
    internal static bool IsLethalInFlight(WeaponBase w, HashSet<ObjectBase> mines)
    {
        if (w == null || w.IsDestroyed || (mines != null && mines.Contains(w))) return false;
        if (w._flightStage == WeaponBase.FlightStage.None) return false;
        var t = w._ap?._type ?? Ammunition.Type.Unknown;
        return t is not (Ammunition.Type.Noisemaker or Ammunition.Type.Chaff or Ammunition.Type.Sonobuoy
            or Ammunition.Type.MOSS or Ammunition.Type.Fueltank or Ammunition.Type.None or Ammunition.Type.Unknown);
    }

    /// <summary>All lethal in-flight weapons visible to the player (friendly ordnance or live-tracked hostile
    /// ordnance). FoW-safe: never exposes undetected enemy weapons.</summary>
    internal static List<WeaponBase> BlockingWeapons()
    {
        var list = new List<WeaponBase>();
        var objects = Singleton<ObjectsManager>.Instance;
        if (objects?._listOfAllWeapons == null) return list;
        var mines = new HashSet<ObjectBase>(objects._listOfAllMines?.Where(m => m != null) ?? Enumerable.Empty<ObjectBase>());
        var playerTf = Globals._playerTaskforce;
        var tracks = playerTf?.PlottingTable?.LocalVehicles;
        foreach (var w in objects._listOfAllWeapons)
        {
            if (!IsLethalInFlight(w, mines)) continue;
            if (w._taskforce == playerTf) { list.Add(w); continue; }
            if (tracks != null && tracks.TryGetValue(w, out var v) && v != null && v.HasLiveTrack) list.Add(w);
        }
        return list;
    }

    /// <summary>The first lethal in-flight weapon visible to the player, or null.</summary>
    internal static WeaponBase BlockingWeapon() => BlockingWeapons().FirstOrDefault();

    /// <summary>Player-known active engagements in war (Tier 1 UI hard-block). Strictly FoW-safe: inspects only
    /// _playerTaskforce's own strikes and live tracks. Includes:
    /// - active player air strikes;
    /// - live-tracked enemy ships/subs/mobile land units within weapon reach of any friendly unit (or vice versa);
    /// - close-in live-tracked hostile ASW helicopters (&lt;= 15 km of a friendly sub) or hostile aircraft within
    ///   intercept/SAM range (&lt;= 40 km of friendly air or SAM reach of a friendly SAM unit).</summary>
    internal static List<(ObjectBase target, string label)> PlayerEngagements()
    {
        var list = new List<(ObjectBase, string)>();
        var (engagements, _) = ClassifyPlayerContacts();
        list.AddRange(engagements);
        return list;
    }

    /// <summary>Player-known distant/shadowing surface or submarine contacts outside weapon reach (Tier 2 advisory).
    /// Strictly FoW-safe.</summary>
    internal static List<(ObjectBase target, string label)> PlayerShadows()
    {
        var (_, shadows) = ClassifyPlayerContacts();
        return shadows;
    }

    static (List<(ObjectBase target, string label)> engaged, List<(ObjectBase target, string label)> shadows) ClassifyPlayerContacts()
    {
        var engaged = new List<(ObjectBase, string)>();
        var shadows = new List<(ObjectBase, string)>();
        var c = Session.Commands?.Campaign;
        var playerTf = Globals._playerTaskforce;
        var enemyTf = Globals._enemyTaskforce;
        if (c == null || c.Phase != Phase.War || playerTf == null || enemyTf == null) return (engaged, shadows);

        if (playerTf._airStrikes != null && playerTf._airStrikes.Count > 0)
            engaged.Add((null, "Friendly air strike in progress"));

        var tracks = playerTf.PlottingTable?.Vehicles;
        if (tracks == null) return (engaged, shadows);

        var catalogue = c.Catalogue;
        var fixedSites = new HashSet<ObjectBase>(Instance?.watched == null || catalogue == null ? Enumerable.Empty<ObjectBase>()
            : Instance.watched.Where(w => w.Unit != null && catalogue.Any(i => i.Key == w.Placed.Type && i.IsFixedSite)).Select(w => w.Unit));

        var unitsById = c.Player.Units.Concat(c.Neighbour.Units).ToDictionary(u => u.Id);
        var unitOfObj = new Dictionary<ObjectBase, Unit>();
        var friendlyUnits = new List<(ObjectBase obj, Unit unit)>();
        if (Instance?.watched != null)
        {
            foreach (var w in Instance.watched)
            {
                if (w.Sunk || w.Unit == null || w.Unit.IsDestroyed) continue;
                if (unitsById.TryGetValue(w.Placed.UnitId, out var u) && !u.Sunk)
                {
                    unitOfObj[w.Unit] = u;
                    if (w.Placed.Side == 1) friendlyUnits.Add((w.Unit, u));
                }
            }
        }
        var friendlyAir = new List<ObjectBase>();
        var friendlySubs = new List<ObjectBase>();
        var allUnits = Singleton<ObjectsManager>.Instance?._listOfAllUnits;
        if (allUnits != null)
        {
            foreach (var o in allUnits)
            {
                if (o == null || o.IsDestroyed || o._taskforce != playerTf) continue;
                if (o is Aircraft || o is Helicopter) friendlyAir.Add(o);
                else if (o is Submarine) friendlySubs.Add(o);
            }
        }

        const double UnitsPerKm = 27.559496 / 1.852;
        static double KmBetween(ObjectBase a, ObjectBase b) =>
            a?._geoPosition != null && b?._geoPosition != null ? a._geoPosition.GetDistance(b._geoPosition) / UnitsPerKm : double.PositiveInfinity;

        foreach (var v in tracks)
        {
            var o = v?.Object;
            if (o == null || o.IsDestroyed || o._taskforce != enemyTf || !v.HasLiveTrack) continue;
            if (fixedSites.Contains(o) || NationalSites.IsSite(o)) continue;

            string label = o is Submarine ? "Submarine contact"
                : o is Helicopter ? "Helicopter contact"
                : o is Aircraft ? "Air contact"
                : "Surface contact";
            if (o is Aircraft || o is Helicopter)
            {
                bool closeAir = false;
                if (o is Helicopter && friendlySubs.Any(s => KmBetween(o, s) <= 15.0)) closeAir = true;
                if (!closeAir && friendlyAir.Any(a => KmBetween(o, a) <= 40.0)) closeAir = true;
                if (!closeAir)
                {
                    foreach (var (fo, fu) in friendlyUnits)
                    {
                        if (fu.RoundsOf(WeaponClass.AntiAir) <= 0) continue;
                        double samKm = fu.Item.RangeOf(WeaponClass.AntiAir);
                        if (samKm > 0 && KmBetween(o, fo) <= samKm) { closeAir = true; break; }
                    }
                }
                if (closeAir) engaged.Add((o, label));
                continue;
            }

            // Surface ship, submarine, or mobile land unit: engaged if within weapon reach of any friendly unit (or vice versa).
            bool inReach = false;
            unitOfObj.TryGetValue(o, out var eu);
            foreach (var (fo, fu) in friendlyUnits)
            {
                double km = KmBetween(fo, o);
                if (eu != null)
                {
                    // Temporarily test reach using actual live scene separation via range properties.
                    double origFx = fu.X, origFy = fu.Y, origEx = eu.X, origEy = eu.Y;
                    fu.X = 0; fu.Y = 0; eu.X = km; eu.Y = 0;
                    bool reaches = WeaponReach.Reaches(fu, eu, tracked: true) || WeaponReach.Reaches(eu, fu, tracked: true);
                    fu.X = origFx; fu.Y = origFy; eu.X = origEx; eu.Y = origEy;
                    if (reaches) { inReach = true; break; }
                }
                else if (km <= 25.0)
                {
                    inReach = true;
                    break;
                }
            }
            if (inReach) engaged.Add((o, label));
            else shadows.Add((o, label));
        }
        return (engaged, shadows);
    }

    /// <summary>Whether any lethal weapon (including undetected enemy ordnance) is currently in flight.</summary>
    internal static bool AnyLethalWeaponInFlight()
    {
        var objects = Singleton<ObjectsManager>.Instance;
        if (objects?._listOfAllWeapons == null) return false;
        var mines = new HashSet<ObjectBase>(objects._listOfAllMines?.Where(m => m != null) ?? Enumerable.Empty<ObjectBase>());
        return objects._listOfAllWeapons.Any(w => IsLethalInFlight(w, mines));
    }

    /// <summary>Whether the two sides are in contact now: a lethal weapon or air strike in flight, or a live track on an
    /// enemy ship, submarine or land unit other than a national site.</summary>
    static bool InContact()
    {
        // Both sides know where each other's fixed sites are, so a track on one is no contact. A weapon or strike in
        // flight at one is, on the first test below.
        var objects = Singleton<ObjectsManager>.Instance;
        var mines = new HashSet<ObjectBase>(objects?._listOfAllMines?.Where(m => m != null) ?? Enumerable.Empty<ObjectBase>());
        var catalogue = Session.Commands?.Campaign?.Catalogue;
        var fixedSites = new HashSet<ObjectBase>(Instance?.watched == null || catalogue == null ? Enumerable.Empty<ObjectBase>()
            : Instance.watched.Where(w => w.Unit != null && catalogue.Any(i => i.Key == w.Placed.Type && i.IsFixedSite)).Select(w => w.Unit));
        foreach (var (side, enemy) in new[] { (Globals._playerTaskforce, Globals._enemyTaskforce), (Globals._enemyTaskforce, Globals._playerTaskforce) })
        {
            if (side == null) continue;
            if (side._airStrikes.Count > 0 || side._taskforceWeapons.Any(w => w is WeaponBase wb && IsLethalInFlight(wb, mines))) return true;
            var tracks = side.PlottingTable?.Vehicles;
            if (tracks == null) continue;
            foreach (var v in tracks)
            {
                var o = v?.Object;
                if (o == null || o.IsDestroyed || o._taskforce != enemy || o is Aircraft || o is Helicopter || fixedSites.Contains(o)) continue;
                // Both sides know every national site all the time. A site counts only through a weapon or strike in
                // flight against it, which the first check catches.
                if (NationalSites.IsSite(o)) continue;
                if (v.HasLiveTrack) return true;
            }
        }
        return false;
    }

    /// <summary>Game minutes since the two sides were last in contact.</summary>
    double QuietFor => (elapsed - lastContact) / 60;

    Texture2D icon;
    GUIStyle figure, tip;

    /// <summary>A small icon, top centre, while contact is broken: a ring with a slash through it, and the minutes since contact.
    /// Its tooltip says what it means. It only informs: the player ends the mission when they choose.</summary>
    void OnGUI()
    {
        if (Plan == null || Plan.Campaign || !inMission || QuietFor < QuietMinutes) return;
        float scale = Screen.height / 1080f, size = 22 * scale;
        icon ??= Ring(32);
        figure ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft };
        figure.fontSize = Mathf.RoundToInt(14 * scale);
        figure.normal.textColor = new Color(0.843f, 0.843f, 0.843f);
        var at = new Rect(Screen.width / 2f - 40 * scale, 64 * scale, size, size);
        GUI.DrawTexture(at, icon);
        var text = new Rect(at.xMax + 6 * scale, at.y, 60 * scale, size);
        GUI.Label(text, $"{QuietFor:0} min", figure);
        if (!new Rect(at.x, at.y, text.xMax - at.x, size).Contains(Event.current.mousePosition)) return;
        tip ??= new GUIStyle(GUI.skin.box) { wordWrap = true, alignment = TextAnchor.UpperLeft };
        tip.fontSize = Mathf.RoundToInt(13 * scale);
        tip.padding = new RectOffset(8, 8, 6, 6);
        tip.normal.textColor = figure.normal.textColor;
        var box = new Rect(at.x, at.yMax + 6 * scale, 300 * scale, 58 * scale);
        GUI.Box(box, $"Contact broken {QuietFor:0} min ago.\nEnd the mission from the pause menu to go back.", tip);
    }

    /// <summary>A ring with a slash through it, in the game's light grey.</summary>
    static Texture2D Ring(int n)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        var on = new Color(0.58f, 0.604f, 0.631f, 1f);
        float c = (n - 1) / 2f, outer = n / 2f - 1, inner = outer - 2.5f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x - c, dy = y - c, r = Mathf.Sqrt(dx * dx + dy * dy);
                bool ring = r <= outer && r >= inner;
                bool slash = Mathf.Abs(dx - dy) < 1.8f && r <= outer;
                t.SetPixel(x, y, ring || slash ? on : Color.clear);
            }
        t.Apply();
        return t;
    }

    /// <summary>How many times the aircraft have been counted, and the count the losses were last worked out from.</summary>
    int counts, countUsed;

    /// <summary>Counts each side's aircraft by type: those in the air, and those aboard its airfields and ships that still
    /// stand. The game takes an aircraft off its base's total as soon as it is called to launch, so those being readied, on
    /// deck or landing are counted from the flight deck's tasks.</summary>
    void CountAircraft()
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        var left = new Dictionary<(int, string), int>();
        var inAir = new Dictionary<(int, string), List<(double, double, double, double, double)>>();
        foreach (var o in objects)
        {
            if (o == null || o.IsDestroyed || o._obp == null) continue;
            int side = o._taskforce == Globals._playerTaskforce ? 1 : o._taskforce == Globals._enemyTaskforce ? 2 : 0;
            if (side == 0) continue;
            if (o is Aircraft { _isInFlight: true } || o is Helicopter { _isInFlight: true })
            {
                var key = (side, o._obp._objectIniName);
                left[key] = left.GetValueOrDefault(key) + 1;
                if (!flown.TryGetValue(key, out var seen)) flown[key] = seen = new HashSet<ObjectBase>();
                seen.Add(o);
                if (o._geoPosition != null)
                {
                    var go = LastWaypoint(o);
                    double fuel = AirJump.Fuel(o);
                    if (!inAir.TryGetValue(key, out var list)) inAir[key] = list = new List<(double, double, double, double, double)>();
                    list.Add((o._geoPosition._latitude, o._geoPosition._longitude, go?._latitude ?? double.NaN, go?._longitude ?? double.NaN, fuel));
                }
            }
            var deck = o._obp._flightDeck;
            if (deck?._vehiclesOnBoard == null) continue;
            foreach (var v in deck._vehiclesOnBoard)
                if (v != null && v.Numbers > 0) left[(side, v._fileName)] = left.GetValueOrDefault((side, v._fileName)) + v.Numbers;
            var onDeck = new HashSet<ObjectBase>();
            foreach (var t in deck.FlightDeckTasks.Concat(deck._flightDeckTasksToAdd).Where(t => t != null).Distinct())
            {
                if (t is PendingLaunchTask waiting && waiting.LaunchCount > 0 && waiting.VehicleType != null)
                    left[(side, waiting.VehicleType._fileName)] = left.GetValueOrDefault((side, waiting.VehicleType._fileName)) + waiting.LaunchCount;
                var plane = t.Vehicle;
                if (plane == null || plane.IsDestroyed || plane._obp == null || plane is Aircraft { _isInFlight: true } || plane is Helicopter { _isInFlight: true } || !onDeck.Add(plane)) continue;
                left[(side, plane._obp._objectIniName)] = left.GetValueOrDefault((side, plane._obp._objectIniName)) + 1;
            }
        }
        // An empty count means the scene is going: keep the last one.
        if (left.Count == 0 && aircraftLeft.Count > 0) return;
        aircraftLeft.Clear();
        counts++;
        foreach (var kv in left) aircraftLeft[kv.Key] = kv.Value;
        airborne.Clear();
        foreach (var kv in inAir) airborne[kv.Key] = kv.Value;
    }

    /// <summary>Rounds in a unit's launchers and their magazines: missiles, torpedoes and rockets, but not shells.</summary>
    static int Rounds(ObjectBase unit)
    {
        var launchers = unit._obp?._launcherWeapons;
        if (launchers == null) return 0;
        int loaded = launchers.Where(l => l != null).Sum(l => l._loadedAmmunitionCount.Values.Sum());
        int stored = launchers.Where(l => l?._vwp?._associatedMagazine != null).Select(l => l._vwp._associatedMagazine).Distinct().Sum(m => m.getTotalAmmunitionCount());
        return loaded + stored;
    }

    /// <summary>
    /// Where the player sent one of their ships in the tactical view, in km on the map, or NaN if its campaign orders stand.
    /// <list type="bullet">
    /// <item>A ship with waypoints left goes to the last of them, if the player moved it more than 2 km.</item>
    /// <item>A ship with none left stays where it is, unless it is within 5 km of where its campaign orders sent it.</item>
    /// </list>
    /// </summary>
    static (double, double) NewOrder(BattlePlan plan, Watched w)
    {
        const double MovedKm = 2, ArrivedKm = 5;
        var goal = plan.KmOf(w.Placed.GoalLat, w.Placed.GoalLon);
        if (!double.IsNaN(w.WaypointLat))
        {
            var point = plan.KmOf(w.WaypointLat, w.WaypointLon);
            return Km(point, goal) > MovedKm ? point : (double.NaN, double.NaN);
        }
        var here = plan.KmOf(w.Lat, w.Lon);
        return Km(here, goal) > ArrivedKm ? here : (double.NaN, double.NaN);
    }

    static double Km((double x, double y) a, (double x, double y) b) => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));

    void Finish()
    {
        var plan = Plan;
        EnemyAirStaff.Drop();
        AirControl.Drop();
        Spectator.Drop();
        Emissions.Drop();
        Formations.Drop();
        HeloControl.Drop();
        SubControl.Drop();
        Reactions.Drop();
        Shipyard.Drop();
        var list = watched ?? new List<Watched>();
        Traffic.Drop();
        Minefields.Drop();
        JumpDisplay.Drop();
        LkpOverlay.Drop();
        EngageErrors.Drop();
        StandingMap.Drop();
        StandingColumn.Drop();
        TerritoryTint.Drop();
        MapAreas.Drop();
        BorderWatch.Drop();
        CivilLife.Drop();
        Plan = null;
        watched = null;
        waiting.Clear();
        inMission = false;

        var parts = list.Select(w =>
        {
            var o = new UnitOutcome
            {
                UnitId = w.Placed.UnitId,
                Sunk = w.Sunk,
                DamageShare = Math.Min(1, w.Damage),
                MissilesFired = Math.Max(0, w.StartRounds - w.Rounds),
            };
            if (!double.IsNaN(w.Lat)) (o.X, o.Y) = plan.KmOf(w.Lat, w.Lon);
            if (w.Placed.Side == 1 && !double.IsNaN(w.Lat)) (o.GoX, o.GoY) = NewOrder(plan, w);
            double left = w.StartRounds > 0 ? (double)w.Rounds / w.StartRounds : 1;
            return Commands.Encode(o, left);
        }).ToList();
        // Aircraft are counted by type: those missing at the end are lost, and as many as were seen in the air have flown.
        // Those in the air at the start are counted lost and flown first.
        int aircraftLost = 0;
        foreach (var type in plan.Aircraft.GroupBy(a => (a.Side, a.Type)))
        {
            var planes = type.OrderByDescending(a => a.Airborne).ToList();
            int lost = aircraftLeft.Count == 0 ? 0 : Math.Max(0, planes.Count - aircraftLeft.GetValueOrDefault(type.Key));
            int flew = Math.Min(planes.Count, flown.TryGetValue(type.Key, out var seen) ? seen.Count : 0);
            // Of those not lost, as many as are still in the air stay in the air in the campaign.
            var up = airborne.TryGetValue(type.Key, out var u) ? u : new List<(double, double, double, double, double)>();
            for (int i = 0; i < planes.Count; i++)
            {
                var o = new UnitOutcome { UnitId = planes[i].UnitId, Sunk = i < lost, Flew = i < flew || planes[i].Airborne };
                int a = i - lost;
                if (!o.Sunk && a < up.Count)
                {
                    var (lat, lon, goLat, goLon, fuel) = up[a];
                    (o.X, o.Y) = plan.KmOf(lat, lon);
                    if (!double.IsNaN(goLat)) (o.GoX, o.GoY) = plan.KmOf(goLat, goLon);
                    o.Fuel = fuel;
                    o.Flew = true;
                }
                parts.Add(Commands.Encode(o, 1));
            }
            if (type.Key.Side == 1) aircraftLost += lost;
        }
        aircraftLeft.Clear();
        flown.Clear();
        airborne.Clear();
        missing.Clear();
        airLost.Clear();
        Entry.Log.LogInfo($"Battle {plan.Battle} near {plan.Zone + 1} over: {list.Count(w => w.Sunk)} sunk, {list.Count(w => w.Unit == null)} never found in the scene.");
        // The last part of a step counts as a whole one if it is at least half.
        if (elapsed - stepped >= StepSeconds / 2) { Plan = plan; watched = list; StepCampaign(); Plan = null; watched = null; }
        elapsed = lastContact = stepped = 0;
        held.Clear();
        // Damage to national sites since the last step, from the last look at them.
        NationalSites.Report(Session.Commands.Campaign);
        NationalSites.Drop();
        Session.Run($"result {plan.Battle} " + string.Join(" ", parts));
    }
}
