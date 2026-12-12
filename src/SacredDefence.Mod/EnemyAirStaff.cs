using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// The computer's air staff in the tactical view. The game's flight deck AI still flies its fighters, radar aircraft and
/// helicopters. Every ten game minutes of war, this plans what that AI does poorly:
/// <list type="bullet">
/// <item>Strikes: on the most valuable group of ships or sites the computer tracks, flown from as many bases and carriers as
/// it needs. The game's own strikes come from one base, at the first target it finds. A ship and a site are weighed
/// alike, by what a typical strike would destroy of each: see Campaign.StrikeWorth. The human's national sites count only
/// under a raid the rules have set out.</item>
/// <item>Searches: patrol aircraft go to the areas the campaign's rules search, each to a different one. The game's own
/// patrols stay near their base.</item>
/// </list>
/// </summary>
static class EnemyAirStaff
{
    /// <summary>The game's own reach of an air strike and the circle its targets are in, in nautical miles.</summary>
    const double StrikeNm = 300, TargetNm = 10;
    /// <summary>The furthest a base joins a strike from, in nautical miles from the base nearest the target, where the game
    /// has the whole strike form up. A modelling choice.</summary>
    const double AssembleNm = 150;
    const double UnitsPerNm = 27.559496;
    /// <summary>Game seconds before a base sends another strike: the game's own wait.</summary>
    const double StrikeWait = 2400;
    /// <summary>Game seconds the game's own strikes are held off. Longer than the ten minutes between plans, and short enough
    /// that they come back if this fails.</summary>
    const double HoldOff = 900;
    /// <summary>Game seconds an area counts as searched, and the most searches at once. Modelling choices.</summary>
    const double SearchWait = 3 * 3600;
    const int MaxSearches = 3;
    /// <summary>Laps of its box a search flies, and half the box's side in km, as AirJump has for a patrol.</summary>
    const int Laps = 8;
    const double BoxKm = 15;
    /// <summary>The worth of an airfield that is not a campaign unit, such as a friendly foreign base, in $ million. A
    /// modelling choice: about that of a frigate. The campaign's own air bases are worth their price.</summary>
    const double AirfieldWorth = 100;

    /// <summary>The loadouts the game strikes with, by the kind of strike, in its own names.</summary>
    static readonly string[] MissileLoadouts = { "AntiShip", "AntiShipPrecision", "StrikePrecision", "Attack", "AttackLongRange", "GuidedStrike" };
    static readonly string[] BombLoadouts = { "Strike", "StrikeHeavy", "StrikeLongRange", "StrikePrecision" };

    /// <summary>When each base may send its next strike, in game seconds.</summary>
    static readonly Dictionary<ObjectBase, double> nextStrike = new Dictionary<ObjectBase, double>();
    /// <summary>When each area was last sent a search, in game seconds.</summary>
    static readonly Dictionary<int, double> searched = new Dictionary<int, double>();

    internal static void Drop()
    {
        nextStrike.Clear();
        searched.Clear();
    }

    /// <summary>Plans strikes and searches. Runs after each ten-minute step of war.</summary>
    internal static void Step(Campaign c, BattlePlan plan)
    {
        var side = Globals._enemyTaskforce;
        if (side == null) return;
        var bases = Singleton<ObjectsManager>.Instance._listOfAllUnits.Where(o => o != null && !o.IsDestroyed && o._taskforce == side
            && o._ai != null && o._geoPosition != null && Formations.AirBase(o) && !o._obp._flightDeck._aiDisabled && !o._obp._flightDeck.Inoperable.Value).ToList();
        try { Strike(c, side, bases); }
        catch (Exception e) { Entry.Log.LogWarning($"The enemy's air strikes: {e}"); }
        try { Search(c, plan, side, bases); }
        catch (Exception e) { Entry.Log.LogWarning($"The enemy's air searches: {e}"); }
    }

    static double Nm(ObjectBase a, GeoPosition b) => a._geoPosition.GetDistance(b) / UnitsPerNm;

    // ---------- Strikes ----------

    /// <summary>Sends one strike at the best target that can be reached. The bases not in it are free for the next plan.</summary>
    static void Strike(Campaign c, Taskforce side, List<ObjectBase> bases)
    {
        double now = GameTime.missionElapsedTime;
        foreach (var b in bases) b._ai._airstrikeAllowedTime = now + HoldOff;
        var ready = bases.Where(b => nextStrike.GetValueOrDefault(b, 0) <= now).ToList();
        if (ready.Count == 0) return;

        var units = c.Human.Units.ToDictionary(u => u.Id);
        var worth = BattleWatcher.LiveUnits().Where(u => u.side == 1 && units.ContainsKey(u.id)).GroupBy(u => u.unit)
            .ToDictionary(g => g.Key, g => c.StrikeWorth(units[g.First().id]));
        // The human's national sites under a raid the rules have set out, worth what a strike would destroy of them. Only
        // those, so that every strike on a site follows a raid the human could be warned of.
        var raided = new HashSet<Site>(c.SitesUnderAirRaid());
        foreach (var (unit, site) in NationalSites.OpenTo(c, c.Computer))
            if (raided.Contains(site)) worth[unit] = c.StrikeWorth(site);
        double Worth(ObjectBase o) => worth.TryGetValue(o, out double w) ? w : o.HasRole(ObjectBaseParameters.UnitRoles.Airfield) ? AirfieldWorth : 0;

        // What the computer knows: where it last had each, not where each really is.
        var known = side.PlottingTable.LocalVehicles.ToList().Where(v => v.Key != null && !v.Key.IsDestroyed && v.Value != null
                && v.Key.isUnit() && !v.Key.IsAirUnit && !v.Key.isSubmerged() && v.Value.IsClassified && !v.Value.IsDormant.Value && v.Value.PositionEstimate.HasValue
                && side.RelationshipTo(v.Key._taskforce) == RelationsState.Hostile)
            .Select(v => (target: v.Key, at: v.Value.PositionEstimate.Value.Item1, worth: Worth(v.Key))).ToList();
        // At rung 0 the computer's side may not start a fight in the human's waters, as in a time jump.
        bool Open(GeoPosition at) { var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude); return c.MayAttackAt(c.Computer, x, y); }
        var targets = known.Where(k => k.worth > 0 && !side._taskforceAirstrikeTargets.Contains(k.target) && Open(k.at)).Select(k =>
        {
            var near = known.Where(o => o.target == k.target || o.at.GetDistance(k.at) <= TargetNm * UnitsPerNm).ToList();
            return (k.target, k.at, near.Count, worth: near.Sum(o => o.worth));
        }).OrderByDescending(t => t.worth).ThenByDescending(t => Worth(t.target)).ToList();

        foreach (var t in targets)
        {
            var reach = ready.Where(b => Nm(b, t.at) <= StrikeNm).OrderBy(b => Nm(b, t.at)).ToList();
            if (reach.Count == 0) continue;
            bool ship = t.target is Vessel;
            var (loadout, missile) = Loadout(reach, ship);
            if (loadout == null) continue;

            // The nearest bases, until they have enough aircraft between them: two for each target, and two more.
            int wanted = 2 * t.Count + 2, have = 0;
            var from = new List<ObjectBase>();
            foreach (var b in reach)
            {
                int n = Count(b, loadout);
                if (n == 0 || from.Count > 0 && Nm(b, from[0]._geoPosition) > AssembleNm) continue;
                from.Add(b);
                have += n;
                if (have >= wanted) break;
            }
            var strike = new AirStrike
            {
                _type = missile ? AirStrike.Type.Missile : AirStrike.Type.Bomb,
                _participatingAirBases = from,
                _airstrikeRadius = (float)(TargetNm * UnitsPerNm),
                _targetGeoPos = t.at,
                _allowPartial = true,
                _allowLarge = true,
                _additionalAttackAircraft = 2,
            };
            strike._initialTargets.Add(t.target);
            strike._forceloadouts.Add(loadout);
            side._airStrikes.Add(strike);
            strike.init();
            foreach (var b in from) nextStrike[b] = now + StrikeWait;
            Entry.Log.LogInfo($"The enemy's air staff: strike on {t.target.getUIDAndName()} and {t.Count - 1} near it, worth {t.worth:0}, with {loadout} from {from.Count} of {bases.Count} bases.");
            return;
        }
    }

    /// <summary>How many aircraft a base can send on a strike with a loadout.</summary>
    static int Count(ObjectBase b, string loadout) =>
        b.FlightDeckGetUnitAndNumberForLoadout(loadout, VehicleTypeOnBoard.PermittedUsage.Airstrike)
            .Where(v => v.Item1._type != VehicleType.Helicopter).Sum(v => v.Item2);

    /// <summary>The loadout the most aircraft at some bases can fly with, and whether it is of missiles. Ships are attacked
    /// with missiles if there are any, and shore targets with bombs.</summary>
    static (string loadout, bool missile) Loadout(List<ObjectBase> bases, bool ship)
    {
        string Best(IEnumerable<string> names) => names.Select(n => (n, count: bases.Sum(b => Count(b, n))))
            .Where(x => x.count > 0).OrderByDescending(x => x.count).Select(x => x.n).FirstOrDefault();
        var missile = Best(ship ? MissileLoadouts : MissileLoadouts.Skip(2));
        var bomb = Best(BombLoadouts);
        bool useMissile = ship ? missile != null : bomb == null;
        return useMissile ? (missile, true) : (bomb, false);
    }

    // ---------- Searches ----------

    /// <summary>Sends one patrol aircraft to search the next area, and has those in the air use their radar.</summary>
    static void Search(Campaign c, BattlePlan plan, Taskforce side, List<ObjectBase> bases)
    {
        double now = GameTime.missionElapsedTime;
        foreach (int area in searched.Where(s => now - s.Value >= SearchWait || now < s.Value).Select(s => s.Key).ToList()) searched.Remove(area);
        var types = new HashSet<string>(c.Computer.Afloat.Where(u => u.Item.IsAircraft && u.Item.Kind == "patrol").Select(u => u.Item.Key));
        if (types.Count == 0) return;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllUnits)
            if (o is Aircraft { _isInFlight: true } && !o.IsDestroyed && o._taskforce == side && types.Contains(o._obp?._objectIniName) && !o.IsSurfaceSearchRadarsOn.Value)
                o.EnableRadars(RadarParameters.Role.Surface);
        if (searched.Count >= MaxSearches) return;

        foreach (string type in types.OrderBy(t => t))
        {
            int area = c.SearchArea(c.Computer, type, searched.Keys);
            if (area < 0) continue;
            var (x, y) = c.Theatre.Middle(area);
            var (lat, lon) = plan.LatLonOf(x, y);
            var at = new GeoPosition(lat, lon);
            foreach (var b in bases.OrderBy(b => Nm(b, at)))
            {
                if (!(b._obp._flightDeck.GetVehicleByName(type) is VehicleTypeOnBoard v) || v.Numbers < 1) continue;
                if (!b.FlightDeckLaunchUnit(type, new LaunchTaskParameters { _missionType = FlightDeckTask.MissionType.Recon, _waypoints = Box(plan, x, y) })) continue;
                searched[area] = now;
                Entry.Log.LogInfo($"The enemy's air staff: {type} from {b.getUIDAndName()} searches area {area + 1}.");
                return;
            }
        }
    }

    /// <summary>Laps of a box round a point, at a patrol aircraft's height. The game sends the aircraft home when its fuel runs
    /// low.</summary>
    static List<GeoPosition> Box(BattlePlan plan, double x, double y)
    {
        double height = BattleMission.Altitude("patrol") * AirJump.UnityPerFoot;
        var points = new List<GeoPosition>();
        for (int lap = 0; lap < Laps; lap++)
            foreach (var (dx, dy) in new[] { (0.0, BoxKm), (BoxKm, 0.0), (0.0, -BoxKm), (-BoxKm, 0.0) })
            {
                var (lat, lon) = plan.LatLonOf(x + dx, y + dy);
                points.Add(new GeoPosition(lat, lon, height));
            }
        return points;
    }
}
