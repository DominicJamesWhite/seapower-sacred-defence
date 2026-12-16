using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What a flight of aircraft is sent to do.</summary>
public enum Mission
{
    /// <summary>Attack enemy ships or shore sites in an area, then come home.</summary>
    Strike,
    /// <summary>Search an area for ships, shore sites and submarines for as long as the fuel allows.</summary>
    Patrol,
    /// <summary>Fighters wait over an area for as long as the fuel allows, to meet enemy aircraft that come.</summary>
    Guard,
}

/// <summary>Aircraft in the air together, on one mission from one base.</summary>
public class Flight
{
    public int Id;
    public Side Side;
    public Mission Mission;
    /// <summary>The area it is sent to, and the area it flies to: the same, except for a patrol whose radar reaches the
    /// target from one area nearer home.</summary>
    public int Target, Station;
    /// <summary>For a strike on a real map, the point it aims at: where its target was last seen. NaN otherwise.</summary>
    public double AimX = double.NaN, AimY = double.NaN;
    /// <summary>Optional moving anchor unit (e.g. carrier/task group leader) and km offset for relative CAP/ASW patrols.</summary>
    public int AnchorUnitId;
    public double AnchorDx, AnchorDy;
    public List<Unit> Planes = new List<Unit>();
    /// <summary>Where it is, in km on the theatre's map, and the area below it.</summary>
    public double X, Y;
    public int Zone;
    /// <summary>The area it flew from, and the carrier, if it flew from one.</summary>
    public int Base, CarrierId;
    /// <summary>The speed of its slowest aircraft, in knots.</summary>
    public double Knots;
    /// <summary>Whether it is over its station, or flying home. Neither: it is on its way out.</summary>
    public bool OnStation, Homeward;
    /// <summary>Minutes its fuel allows over its station, and the war minute it must leave.</summary>
    public int StationMinutes, StationUntil;
    /// <summary>Km flown since take-off, counting time on station at cruising speed. A full load of fuel flies twice the
    /// radius of its shortest-legged aircraft.</summary>
    public double KmFlown;

    /// <summary>Launched by the player's Air Staff, not by a patrol zone or a strike order.</summary>
    public bool AirStaff;

    /// <summary>A standing task, flown on from the tactical view or relieving one that was: when it turns for home, ready
    /// aircraft of the same types from its base take its place, if any. Strikes are never relieved.</summary>
    public bool Standing;

    /// <summary>The game's name for the loadout its aircraft carry, as they flew in the tactical view, or null for one the
    /// air staff launched, which the game fits for its mission. A relief carries the loadout of the flight it relieves.</summary>
    public string Loadout;

    /// <summary>The game's sensor and weapons settings of its aircraft, as they flew in the tactical view, as a code the
    /// rules carry but do not read; null for one the air staff launched. A relief carries those of the flight it relieves.</summary>
    public string Settings;

    /// <summary>For a flight from the tactical view: the waypoints it still has to pass on its way out, in order, before its
    /// aim point, and how many it has passed since the jump began.</summary>
    public List<(double x, double y)> Route = new List<(double, double)>();
    public int Passed;

    /// <summary>For a strike on a national site: the site's id. 0 for a strike on ships and shore sites in an area.</summary>
    public int SiteId;

    /// <summary>For a strike sent from several bases at once: a number its flights share, so they reach the target together
    /// and attack as one. 0 for a strike from one base.</summary>
    public int Package;
    /// <summary>Whether the flights of its strike package have been given speeds that bring them to the target together.</summary>
    public bool Formed;

    /// <summary>The share of a full load of fuel left in its shortest-legged aircraft, from 0 to 1.</summary>
    public double FuelLeft => Planes.Count == 0 ? 0 : Math.Clamp(1 - KmFlown / (2 * Planes.Min(u => u.Item.RadiusKm)), 0, 1);
}

/// <summary>An aircraft in the air in the tactical view as a time jump starts, as the mod reports it.</summary>
public class AircraftInGame
{
    /// <summary>1 for the human's side, 2 for the computer's.</summary>
    public int Side;
    public string Type;
    /// <summary>Where it is, in km on the theatre's map.</summary>
    public double X, Y;
    /// <summary>Its waypoints, in order: the last is where it is going. Empty for none.</summary>
    public List<(double x, double y)> Route = new List<(double, double)>();
    /// <summary>The share of a full load of fuel it has left, from 0 to 1.</summary>
    public double Fuel;
    /// <summary>The game's name for its loadout, and its settings as the mod codes them: carried, not read.</summary>
    public string Loadout, Settings;
    /// <summary>Its damage, as the game counts it: carried, not read.</summary>
    public double Damage;
    /// <summary>Ordered back to its base.</summary>
    public bool Homeward;
    /// <summary>The mod's own number for it: carried, not read. -1 for none.</summary>
    public int Ref = -1;
    /// <summary>Campaign UnitId of the carrier or airbase it launched from, or 0.</summary>
    public int HomeId;
    /// <summary>Optional moving anchor unit id and km offset for carrier-relative waypoints.</summary>
    public int AnchorUnitId;
    public double AnchorDx, AnchorDy;
}

/// <summary>A ship in the tactical view as a time jump starts, as the mod reports it.</summary>
public class ShipInGame
{
    public int Id;
    public double X, Y;
    /// <summary>For the human's ship: its waypoints in the tactical view, in order, the last the end of its orders. Empty for
    /// none.</summary>
    public List<(double x, double y)> Route = new List<(double, double)>();
    /// <summary>For the human's ship: the speed ordered there, in knots, or NaN.</summary>
    public double Knots = double.NaN;
    /// <summary>Active fires and flooding rate on the ship as the jump begins (0 if none).</summary>
    public double Fire, FloodRate;
    /// <summary>For diesel-electric submarines: battery charge % (0–100, or NaN) and whether snorkeling at jump start.</summary>
    public double BatteryPct = double.NaN;
    public bool Snorkeling;
}

/// <summary>
/// The air war, on the clock. Each side's air staff sends aircraft out as flights from their bases, and each flight flies at
/// its aircraft's cruising speed, works over its station at their loiter speed and comes home, where its aircraft rearm and are made ready again.
/// <list type="bullet">
/// <item>Strike aircraft fly at the most valuable enemy ships or shore sites seen lately, the computer's only in the
/// numbers the target's defences call for, with a share of the fighters ready
/// as they set out as escorts. Each aircraft takes one target near the aim point, for the game's attack order.</item>
/// <item>Patrol aircraft search areas, nearest the objective first, for as long as their fuel allows over the area.</item>
/// <item>Every other aircraft carrying air-to-air rounds, of any kind, guards the side's most valuable ships, over the area
/// within Tuning.GuardRadiusKm.</item>
/// </list>
/// The rules fight nothing in the air. In a time jump, a strike nearing its target, or a patrol nearing enemy fighters,
/// stops the jump, and the game fights it. Away from the game, a strike that reaches its target turns for home.
/// The player's aircraft fly only when assigned to a patrol zone, sent on a strike, or handed to the Air Staff.
/// </summary>
public partial class Campaign
{
    /// <summary>Flights in the air now.</summary>
    public readonly List<Flight> Flights = new List<Flight>();
    int nextFlightId = 1;

    /// <summary>The air's own clock, in minutes: it runs on with each air step, in peace and war, so flights keep time in
    /// both. Aircraft turnarounds and time on station count in it.</summary>
    public int AirMinute;

    /// <summary>Whether aircraft strike and guard: only in war, not in peace or a ceasefire.</summary>
    bool AirFights => Phase == Phase.War;

    /// <summary>Why a jump stops for the air, or null: a strike nearing its target, or a patrol nearing enemy fighters.
    /// The game fights what follows.</summary>
    string airStop;
    double airStopX = double.NaN, airStopY = double.NaN;
    string airStopWhere;

    Side Enemy(Side side) => side == Player ? Neighbour : Player;
    public int HomePort(Side side) => side == Player ? Theatre.DefenderPort : Theatre.AttackerPort;

    /// <summary>A side's aircraft fit to fly today: not in reserve, and arrived in the region.</summary>
    IEnumerable<Unit> Ready(Side side) => side.Afloat.Where(u => u.Item.IsAircraft && u.Crew != Crew.Reserve && u.Crew != Crew.None && u.AvailableToday && u.ArrivesDay <= Today
                                                       && !(Rough && u.Item.IsRotary) && CanTakeOff(side, u));

    /// <summary>Aircraft whose task is to attack ships: strike aircraft, and helicopters armed against ships and not against
    /// submarines.</summary>
    static bool Striker(Unit u) => u.Item.Kind == "strike"
                                   || (u.Item.Kind == "helicopter" && u.Item.LoadOf(WeaponClass.AntiShip) > 0 && u.Item.LoadOf(WeaponClass.AntiSub) == 0);

    /// <summary>Aircraft that search: patrol aircraft, radar aircraft, and helicopters armed against submarines or not
    /// against ships. An anti-submarine helicopter with a missile, such as a Lynx, still hunts submarines.</summary>
    static bool Searcher(Unit u) => u.Item.Kind == "patrol" || u.Item.Kind == "aew"
                                    || (u.Item.Kind == "helicopter" && (u.Item.LoadOf(WeaponClass.AntiSub) > 0 || u.Item.LoadOf(WeaponClass.AntiShip) == 0));

    /// <summary>Aircraft that can attack ships when sent on a strike: any but radar aircraft with a load against ships. A
    /// fighter with an Exocet, or a patrol aircraft with Harpoons, fires them when tasked.</summary>
    static bool AttacksShips(Unit u) => u.Item.IsAircraft && u.Item.Kind != "aew" && u.Item.LoadOf(WeaponClass.AntiShip) > 0;

    /// <summary>Aircraft that can guard and escort now: any carrying air-to-air rounds, whatever its kind. An F/A-18A or
    /// a Sea Harrier guards when no strike needs it.</summary>
    static bool AirFighter(Unit u) => u.Item.IsAircraft && u.RoundsOf(WeaponClass.AntiAir) > 0;

    /// <summary>The distance from a unit to a point, in km on the map.</summary>
    static double KmTo(Unit u, double x, double y) => Math.Sqrt((u.X - x) * (u.X - x) + (u.Y - y) * (u.Y - y));

    /// <summary>The distance from a flight to a point, in km on the map.</summary>
    static double KmTo(Flight f, double x, double y) => Math.Sqrt((f.X - x) * (f.X - x) + (f.Y - y) * (f.Y - y));

    /// <summary>
    /// Where a side's fighters patrol: the area most worth guarding, or over the objective if there is none. An area is worth
    /// the price of the side's ships and shore sites at sea there, and its national sites there that the enemy's rung
    /// opens, at their value left times Tuning.GuardSiteWeight.
    /// </summary>
    int CapZone(Side side)
    {
        var worth = new Dictionary<int, double>();
        foreach (var u in side.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsShore) && !Theatre.IsPort(u.Zone) && Theatre.IsSea(u.Zone)))
            worth[u.Zone] = worth.GetValueOrDefault(u.Zone) + u.Item.Price;
        foreach (var s in SitesOf(side).Where(s => s.Health > 0 && MayAttackSite(Enemy(side), s)))
        {
            int zone = Theatre.AreaAt(s.X, s.Y);
            worth[zone] = worth.GetValueOrDefault(zone) + s.Value * s.Health * Tuning.GuardSiteWeight;
        }
        if (worth.Count == 0) return Theatre.Objective;
        return worth.OrderByDescending(p => p.Value).First().Key;
    }

    double KmBetween(double x, double y, int area) => Math.Sqrt(Math.Pow(Theatre.Areas[area].X - x, 2) + Math.Pow(Theatre.Areas[area].Y - y, 2));

    /// <summary>A side's fighters on guard now within Tuning.GuardRadiusKm of a point.</summary>
    List<Unit> GuardsNear(Side side, double x, double y) =>
        Flights.Where(f => f.Side == side && f.Mission == Mission.Guard && f.OnStation && KmTo(f, x, y) <= Tuning.GuardRadiusKm)
            .SelectMany(f => f.Planes).Where(u => !u.Sunk).ToList();

    // ---------- The air staff ----------

    void AirStep()
    {
        StandAircraft(Player);
        StandAircraft(Neighbour);
        KnowAirBases();
        // The air staffs plan every half hour.
        if (AirMinute % 30 == 0)
        {
            AirStaff(Player);
            AirStaff(Neighbour);
        }
        foreach (var f in Flights.ToList()) Fly(f);
        airBases = null;
        AirMinute += Tuning.StepMinutes;
    }

    /// <summary>Sends out the aircraft that are on the ground and ready: first those the player has given orders, then strikes,
    /// guards and patrols.</summary>
    void AirStaff(Side side)
    {
        // Aircraft kept for a raid on a site that has not yet set out wait for it.
        var grounded = Ready(side).Where(u => u.Flight == null && u.ReadyMinute <= AirMinute && !KeptForRaid(u)).ToList();
        if (grounded.Count == 0) return;

        // Out of war, the player's aircraft fly only the standing tasks they flew in the tactical view, and the computer's
        // only search. Nobody strikes or guards.
        if (!AirFights)
        {
            if (side == Human) return;
            foreach (var plane in grounded.Where(Searcher))
            {
                int zone = SearchArea(side, plane);
                if (zone >= 0) Launch(side, Mission.Patrol, zone, new List<Unit> { plane });
            }
            return;
        }

        // The player's aircraft fly only when told to: their patrol zones first, then those handed to the Air Staff.
        ZoneFlights(side, grounded);
        var free = grounded.Where(u => u.Flight == null && (side != Human || u.AirStaff && u.PatrolZone == 0)).ToList();
        // Air staffs strike only ships and shore sites here. The computer strikes national sites only in its planned raids
        // (see SiteRaidOrders), and the human's only when the human orders it (see StrikeSiteNow).
        var strikers = free.Where(u => Striker(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        int target = strikers.Count == 0 ? -1 : BestTarget(side, strikers);
        int needed = target < 0 || side == Human && !Spectate ? 0 : StrikersNeeded(side, target, SeenIn(side, target), strikers);
        if (target >= 0)
        {
            // Escorts are chosen as the strike sets out, from the fighters ready then.
            var escorts = EscortFighters(side);
            var go = strikers.Where(u => Reaches(side, u, target)).ToList();
            // The computer sends what the target needs, and keeps the rest for the next.
            if (needed > 0) go = go.OrderBy(u => u.Id).Take(needed).ToList();
            var ewEscort = free.Where(u => u.Item.Kind == "ew" && Reaches(side, u, target)).OrderBy(u => u.Id).Take(2);
            var package = go.Concat(free.Where(u => escorts.Contains(u) && Reaches(side, u, target))).Concat(ewEscort).ToList();
            Launch(side, Mission.Strike, target, package);
            if (side == Human && package.Count > 0) Say($"Air Staff: strike on {Theatre.Zones[target]}, {Commands.Count(package)}.", LogKind.Battle, target);
        }

        // Every fighter not sent as an escort guards.
        int cap = CapZone(side);
        Launch(side, Mission.Guard, cap, free.Where(u => u.Flight == null && AirFighter(u) && Reaches(side, u, cap)).ToList());

        foreach (var plane in free.Where(u => u.Flight == null && Searcher(u)))
        {
            int zone = SearchArea(side, plane);
            if (zone >= 0) Launch(side, Mission.Patrol, zone, new List<Unit> { plane });
        }
        if (side == Human)
            foreach (var u in free.Where(u => u.Flight != null)) u.Flight.AirStaff = true;
    }

    /// <summary>The fighters a side sends with a strike setting out now: Tuning.EscortShare of its aircraft on the ground
    /// and ready that carry air-to-air rounds and are not armed to strike, by number, lowest id first. None are held back for strikes that have not set out: the rest guard.</summary>
    HashSet<Unit> EscortFighters(Side side)
    {
        var fighters = Ready(side).Where(u => AirFighter(u) && !(Striker(u) && u.RoundsOf(WeaponClass.AntiShip) > 0) && u.Flight == null && u.ReadyMinute <= AirMinute && !KeptForRaid(u)
                                               && (side != Human || u.AirStaff && u.PatrolZone == 0))
            .OrderBy(u => u.Id).ToList();
        return new HashSet<Unit>(fighters.Take((int)Math.Round(fighters.Count * Tuning.EscortShare)));
    }

    /// <summary>
    /// The human orders aircraft to strike an enemy national site the human's rung opens. Those ready, able to hit it and in
    /// reach go, with any fighters among them as escorts. The Air Staff never strikes a site on its own. Returns why not,
    /// or null, with the number sent.
    /// </summary>
    public string StrikeSiteNow(List<Unit> planes, int siteId, out int sent)
    {
        sent = 0;
        var s = SiteById(siteId);
        if (s == null) return "No such site.";
        if (s.Owner == Human) return "That is your own site.";
        if (Phase != Phase.War) return "Strikes fly only in war.";
        if (!MayAttackSite(Human, s)) return $"Climb to rung {s.Rung} first.";
        var ready = Grounded(Human).Where(planes.Contains).Where(u => CanReach(Human, u, s)).ToList();
        var strikers = ready.Where(u => AttacksShips(u) && CanHit(u.Item, s) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        if (strikers.Count == 0) return "None of those aircraft is ready, able to hit it and in reach.";
        var go = ready.Where(u => strikers.Contains(u) || AirFighter(u)).ToList();
        LaunchSiteStrike(Human, s, go);
        sent = go.Count;
        return null;
    }

    /// <summary>The damage of a typical strike, in the rules' hit points: Tuning.StrikeWorthHits hits of
    /// Tuning.StrikeWorthWarhead.</summary>
    static double StrikeDamage => Tuning.StrikeWorthHits * Tuning.StrikeWorthWarhead / Tuning.WarheadPerHitPoint;

    /// <summary>What a typical strike on a ship would destroy, in millions: its price times the share of it the strike's
    /// damage sinks, up to all of it. A frigate is lost whole; a carrier loses a small share.</summary>
    public double StrikeWorth(Unit ship) => ship.Item.Price * Math.Min(1, StrikeDamage / Math.Max(1e-9, ship.HitPoints - ship.Damage));

    /// <summary>What a typical strike on a national site would destroy, in millions: its value times the share of its health
    /// the strike's warheads take of its model's damage points, as the game counts a land unit's damage. Weighed so
    /// against StrikeWorth of a ship, a site and a fleet compare alike.</summary>
    public double StrikeWorth(Site s)
    {
        double points = s.Model?.DamagePoints ?? 0;
        double share = points > 0 ? Tuning.StrikeWorthHits * Tuning.StrikeWorthWarhead / points : 1;
        return s.Value * Math.Min(s.Health, share);
    }

    /// <summary>The value of what a side has lately seen of the enemy in an area: ships last seen there, and shore sites.
    /// The enemy's fixed sites are always known, and count while they are in action, with the aircraft on the ground at an air base.</summary>
    double Worth(Side side, int zone) =>
        ContactsOf(side).Where(c => c.Zone == zone && (c.Unit.Item.IsSurface || c.Unit.Item.IsShore) && !c.Unit.Item.IsFixedSite).Sum(c => c.Unit.Item.Price)
        + FixedSites(Enemy(side)).Where(u => u.Zone == zone && u.SiteWorks).Sum(u => u.Item.Price
            + Enemy(side).Afloat.Where(p => p.Item.IsAircraft && p.AtSite == u.Id && p.Flight == null && p.CarrierId == 0).Sum(p => p.Item.Price));

    /// <summary>The enemy's ships and shore sites a side has lately seen in an area, with the fixed sites it knows of.</summary>
    List<Unit> SeenIn(Side side, int zone) =>
        ContactsOf(side).Where(c => c.Zone == zone && (c.Unit.Item.IsSurface || c.Unit.Item.IsShore)).Select(c => c.Unit)
            .Union(FixedSites(Enemy(side)).Where(u => u.Zone == zone && u.SiteWorks)).ToList();

    /// <summary>The fewest aircraft a side sends to strike some targets: those it needs (StrikersNeeded), or
    /// Tuning.StrikeArmShare of its strike aircraft fit today that reach them, if that is fewer.</summary>
    public int StrikeLeast(Side side, int area, ICollection<Unit> targets, ICollection<Unit> strikers)
    {
        int arm = Ready(side).Count(u => Striker(u) && Reaches(side, u, area));
        return Math.Min(StrikersNeeded(side, area, targets, strikers), Math.Max(1, (int)Math.Ceiling(arm * Tuning.StrikeArmShare)));
    }

    /// <summary>The area most worth striking that some striker reaches and no strike is already flying to, or -1.</summary>
    int BestTarget(Side side, List<Unit> strikers)
    {
        int best = -1;
        double bestValue = 0;
        foreach (int zone in ContactsOf(side).Select(c => c.Zone).Distinct())
        {
            if (Theatre.IsPort(zone) || !Theatre.IsSea(zone) || !MayAttack(side, zone)) continue;
            if (Flights.Any(f => f.Side == side && f.Mission == Mission.Strike && f.Target == zone && !f.Homeward)) continue;
            double value = Worth(side, zone);
            if (value <= bestValue) continue;
            var able = strikers.Where(u => Reaches(side, u, zone)).ToList();
            // The computer waits until enough aircraft are ready for what it has seen there, and meanwhile strikes lesser
            // targets it has enough for. If its whole air arm is too small, it goes with most of it.
            if (able.Count == 0 || (side != Human || Spectate) && able.Count < StrikeLeast(side, zone, SeenIn(side, zone), able)) continue;
            (best, bestValue) = (zone, value);
        }
        return best;
    }

    /// <summary>The area nearest the objective, then nearest the enemy's port, that a patrol reaches and no other patrol of
    /// its side covers with its radar, or -1.</summary>
    int SearchArea(Side side, Unit plane)
    {
        // Waters another patrol's radar already covers need no second patrol.
        var covered = Flights.Where(f => f.Side == side && f.Mission == Mission.Patrol && !f.Homeward && f.Planes.Count > 0)
            .Select(f => (f.Station, f.Planes.Max(Reach)));
        return SearchArea(side, plane, covered);
    }

    /// <summary>The area a patrol aircraft of a type next searches in the tactical view, with others of its side sent to some
    /// areas already, or -1.</summary>
    public int SearchArea(Side side, string type, IEnumerable<int> sent)
    {
        var plane = side.Afloat.FirstOrDefault(u => u.Item.IsAircraft && u.Item.Key == type);
        return plane == null ? -1 : SearchArea(side, plane, sent.Select(a => (a, Reach(plane))));
    }

    int SearchArea(Side side, Unit plane, IEnumerable<(int station, double reach)> searching)
    {
        if (!searchOrder.TryGetValue(side, out var order))
        {
            int enemyPort = HomePort(Enemy(side));
            searchOrder[side] = order = Theatre.SeaAreas.Where(z => !Theatre.IsPort(z))
                .OrderBy(z => Theatre.Steps(z, Theatre.Objective)).ThenBy(z => Theatre.Steps(z, enemyPort)).ToList();
        }
        var covered = searching.ToList();
        foreach (int z in order)
            if (!covered.Any(c => Theatre.DistanceKm(c.station, z) <= c.reach) && Reaches(side, plane, z)) return z;
        return -1;
    }

    /// <summary>The areas each side's patrols search, in the order they search them.</summary>
    readonly Dictionary<Side, List<int>> searchOrder = new Dictionary<Side, List<int>>();

    /// <summary>The base nearest an area that an aircraft can fly from now, and the carrier, if that is one.</summary>
    (int area, Unit carrier) NearestBase(Side side, Unit u, int zone)
    {
        var carrier = u.CarrierId > 0 ? side.Afloat.FirstOrDefault(c => c.Id == u.CarrierId && Theatre.IsSea(c.Zone)) : null;
        int best = AirBases(side, u).OrderBy(b => Theatre.DistanceKm(b, zone)).DefaultIfEmpty(HomePort(side)).First();
        return (best, carrier != null && carrier.Zone == best ? carrier : null);
    }

    /// <summary>Sends aircraft out on a mission, one flight from each base they fly from. The flights of a strike from
    /// several bases form one package: see Form.</summary>
    void Launch(Side side, Mission mission, int zone, List<Unit> planes)
    {
        int first = Flights.Count;
        foreach (var group in planes.Where(u => u.Flight == null).GroupBy(u => NearestBase(side, u, zone)).ToList())
        {
            var (baseArea, carrier) = group.Key;
            var f = new Flight
            {
                Id = nextFlightId++, Side = side, Mission = mission, Target = zone, Station = zone, Base = baseArea,
                CarrierId = carrier?.Id ?? 0, Knots = group.Min(u => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots),
            };
            (f.X, f.Y) = carrier != null ? (carrier.X, carrier.Y) : (Theatre.Areas[baseArea].X, Theatre.Areas[baseArea].Y);
            f.Planes.AddRange(group);
            if (mission == Mission.Strike && Theatre.Nav() != null
                && ContactsOf(side).Where(c => c.Zone == zone).OrderByDescending(c => c.Minute).FirstOrDefault() is Contact seen)
                (f.AimX, f.AimY) = (seen.X, seen.Y);
            if (mission == Mission.Patrol && !group.Any(u => u.RoundsOf(WeaponClass.AntiSub) > 0))
            {
                // A radar that sees the target from further back searches from as far towards home as it can, out of the
                // enemy's way. An aircraft armed against submarines flies over the area itself, as it hunts them there.
                double radar = group.Max(Reach);
                for (int back = Theatre.Towards(f.Station, baseArea); back != f.Station && radar >= Theatre.DistanceKm(zone, back); back = Theatre.Towards(back, baseArea))
                    f.Station = back;
            }
            // Fuel for the way out and back, and what is left over for time over the station.
            double radius = group.Min(u => u.Item.RadiusKm), outKm = KmBetween(f.X, f.Y, f.Station);
            double spareKm = 2 * (radius - outKm);
            f.StationMinutes = mission == Mission.Strike ? 0
                : Math.Max(Tuning.StepMinutes, (int)(spareKm / (LoiterOf(f) * Tuning.KmPerNauticalMile) * 60));
            f.Zone = Theatre.AreaAt(f.X, f.Y);
            foreach (var u in group) u.Flight = f;
            Flights.Add(f);
        }
        if (mission == Mission.Strike && Flights.Count - first > 1)
            foreach (var f in Flights.Skip(first)) f.Package = Flights[first].Id;
    }

    /// <summary>The flights of a strike's package that are still on their way out or waiting over the target, itself
    /// included.</summary>
    List<Flight> PackageOf(Flight f) =>
        f.Package == 0 ? new List<Flight> { f } : Flights.Where(o => o.Package == f.Package && !o.Homeward && o.Planes.Count > 0).ToList();

    /// <summary>
    /// The flights of a strike from several bases form up: each is given a speed, no faster than its cruising speed, that
    /// brings it to the target as the slowest arrives. Done once, as they first fly, when their aim point is known.
    /// </summary>
    void Form(Flight f)
    {
        if (f.Formed) return;
        var package = PackageOf(f);
        var legs = package.Select(o => (flight: o, km: Math.Max(0, KmTo(o, Goal(o).x, Goal(o).y)))).ToList();
        double hours = legs.Max(l => l.km / (l.flight.Knots * Tuning.KmPerNauticalMile));
        foreach (var (o, km) in legs)
        {
            o.Formed = true;
            if (hours > 0 && km > 0) o.Knots = Math.Min(o.Knots, km / hours / Tuning.KmPerNauticalMile);
        }
    }

    /// <summary>A flight's speed over its station, in knots: the loiter speed of its slowest aircraft there. Fuel lasts
    /// longest at that speed.</summary>
    static double LoiterOf(Flight f) => f.Planes.Count == 0 ? f.Knots : f.Planes.Min(u => u.Item.StationKnots);

    /// <summary>A flight's cruising speed: that of its slowest aircraft, in knots.</summary>
    static double CruiseOf(Flight f) => f.Planes.Count == 0 ? f.Knots : f.Planes.Min(u => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots);

    // ---------- In the air ----------

    /// <summary>One step of a flight: out to its station, its work there, and home.</summary>
    void Fly(Flight f)
    {
        f.Planes.RemoveAll(u => u.Sunk);
        if (f.Planes.Count == 0)
        {
            Flights.Remove(f);
            return;
        }
        if (f.Package != 0 && !f.Homeward) Form(f);
        double km = f.Knots * Tuning.KmPerNauticalMile * Tuning.StepMinutes / 60;
        // Over its station it flies at loiter speed, and burns fuel for that distance only.
        f.KmFlown += f.OnStation && AirMinute < f.StationUntil ? LoiterOf(f) * Tuning.KmPerNauticalMile * Tuning.StepMinutes / 60 : km;
        // On its way out, a flight from the tactical view first passes its waypoints there, in order.
        while (!f.OnStation && !f.Homeward && f.Route.Count > 0 && km > 1e-6)
        {
            var (rx, ry) = f.Route[0];
            km = FlyTo(f, rx, ry, km);
            if (Math.Abs(f.X - rx) + Math.Abs(f.Y - ry) < 0.01)
            {
                f.Route.RemoveAt(0);
                f.Passed++;
            }
        }
        if (!f.OnStation && !f.Homeward && f.Route.Count == 0 && km > 1e-6)
        {
            var (gx, gy) = Goal(f);
            // In a jump in war, a strike, or a patrol that would meet enemy fighters, stops short of its station, and so
            // does the jump: the game fights it.
            if (jumping && AirFights && Math.Sqrt((gx - f.X) * (gx - f.X) + (gy - f.Y) * (gy - f.Y)) <= km
                && (f.Mission == Mission.Strike || f.Mission == Mission.Patrol && GuardsNear(Enemy(f.Side), gx, gy).Count > 0))
            {
                f.KmFlown -= km;
                string where = f.SiteId > 0 ? SiteById(f.SiteId)?.Name ?? Theatre.Zones[f.Station] : Theatre.Zones[f.Station];
                if (airStop == null)
                {
                    airStop = f.Mission == Mission.Strike
                        ? (f.Side == Human ? $"Your air strike nears {where}." : $"Enemy air strike nears {where}.")
                        : (f.Side == Human ? $"Your patrol nears enemy fighters over {where}." : $"Enemy patrol nears your fighters over {where}.");
                    (airStopX, airStopY, airStopWhere) = (gx, gy, where);
                }
                return;
            }
            km = FlyTo(f, gx, gy, km);
            if (Math.Abs(f.X - gx) + Math.Abs(f.Y - gy) < 0.01) Arrive(f);
        }
        else if (f.OnStation && f.Mission == Mission.Strike) StrikeWhenFormed(f);
        else if (f.OnStation)
        {
            // Its time over the station ran out at the start of this step: it spends the step flying home.
            if (AirMinute >= f.StationUntil)
            {
                (f.OnStation, f.Homeward) = (false, true);
                if (f.Standing) Relieve(f);
            }
            else if (f.Mission == Mission.Patrol) Search(f);
        }
        if (f.Homeward && f.Planes.Count > 0)
        {
            var (x, y) = HomeOf(f);
            FlyTo(f, x, y, km);
            if (Math.Abs(f.X - x) + Math.Abs(f.Y - y) < 0.01) LandFlight(f);
        }
        f.Zone = Theatre.AreaAt(f.X, f.Y);
    }

    static double FlyTo(Flight f, double x, double y, double km)
    {
        double dx = x - f.X, dy = y - f.Y, d = Math.Sqrt(dx * dx + dy * dy);
        if (d <= km) { (f.X, f.Y) = (x, y); return km - d; }
        f.X += dx / d * km;
        f.Y += dy / d * km;
        return 0;
    }

    /// <summary>Where a flight lands: its carrier, if still afloat; its base, if still the side's; otherwise its home port.</summary>
    public (double x, double y) HomeOf(Flight f)
    {
        if (f.CarrierId > 0)
        {
            var carrier = f.Side.Afloat.FirstOrDefault(c => c.Id == f.CarrierId && Theatre.IsSea(c.Zone));
            if (carrier != null) return (carrier.X, carrier.Y);
            f.CarrierId = 0;
            f.Base = LandingBase(f);
        }
        else if (!AirBases(f.Side, f.Planes[0]).Contains(f.Base)) f.Base = LandingBase(f);
        return (Theatre.Areas[f.Base].X, Theatre.Areas[f.Base].Y);
    }

    /// <summary>A flight's aircraft land, rearm from the war stock and are made ready to fly again.</summary>
    void LandFlight(Flight f)
    {
        var carrier = f.CarrierId > 0 ? f.Side.Afloat.FirstOrDefault(c => c.Id == f.CarrierId) : null;
        foreach (var u in f.Planes)
        {
            u.Flight = null;
            u.Zone = carrier?.Zone ?? f.Base;
            int nmcm = u.AirframeDamage > 0.01 ? (int)Math.Ceiling(Math.Clamp(u.AirframeDamage, 0.05, 1.0) * 360) : 0;
            u.ReadyMinute = AirMinute + Math.Max(Tuning.TurnaroundMinutes, nmcm);
            u.AirframeDamage = 0;
            u.GameRef = -1;
            Rearm(f.Side, u);
        }
        Flights.Remove(f);
    }

    /// <summary>An aircraft back from a battle fought in Sea Power: out of its flight, at its base, and rearming if it flew.</summary>
    void Land(Side side, Unit u, bool flew)
    {
        if (u.Flight != null)
        {
            var f = u.Flight;
            (f.X, f.Y) = HomeOf(f);
            var carrier = f.CarrierId > 0 ? side.Afloat.FirstOrDefault(c => c.Id == f.CarrierId) : null;
            u.Zone = carrier?.Zone ?? f.Base;
            f.Planes.Remove(u);
            u.Flight = null;
            flew = true;
        }
        if (!flew) return;
        int nmcm = u.AirframeDamage > 0.01 ? (int)Math.Ceiling(Math.Clamp(u.AirframeDamage, 0.05, 1.0) * 360) : 0;
        u.ReadyMinute = AirMinute + Math.Max(Tuning.TurnaroundMinutes, nmcm);
        u.AirframeDamage = 0;
        u.GameRef = -1;
        Rearm(side, u);
    }

    /// <summary>Aircraft still in the air as the tactical view closes, waiting to be formed into flights by FlyOn: each with
    /// what the battle's outcome says of it, and for a time jump what the mod reported of it.</summary>
    readonly List<(Side side, Unit plane, UnitOutcome o, AircraftInGame g)> aloft = new List<(Side, Unit, UnitOutcome, AircraftInGame)>();

    void Aloft(Side side, Unit u, UnitOutcome o)
    {
        if (u.Flight != null)
        {
            u.Flight.Planes.Remove(u);
            u.Flight = null;
        }
        aloft.Add((side, u, o, null));
    }

    /// <summary>
    /// Aircraft still in the air as the tactical view closes become flights again. Those of one type flying together, within
    /// 10 km and bound for the same area, form one flight.
    /// <list type="bullet">
    /// <item>Its mission follows its kind: patrol aircraft patrol, strike aircraft strike, and fighters guard.</item>
    /// <item>It flies to the area it was going to in the tactical view, or stays over the one it is in.</item>
    /// <item>Its fuel left decides how long it can stay there before it must fly home.</item>
    /// <item>In a time jump, aircraft must also share their waypoints and whether they were ordered home to form one flight.
    /// The flight passes the waypoints in order, then flies to the last one itself, not to its area's middle, and stays
    /// where it is if it had none. One ordered home flies home.</item>
    /// </list>
    /// </summary>
    void FlyOn(bool standing = false)
    {
        static string RouteKey(AircraftInGame g) => g == null ? "" : (g.Homeward ? "h" : "") + string.Join(";", g.Route.Select(p => $"{p.x:0.#},{p.y:0.#}"));
        foreach (var group in aloft.GroupBy(a => (a.side, a.plane.Item.Key, a.o.Loadout, a.o.Settings, Math.Round(a.o.X / 10), Math.Round(a.o.Y / 10),
                     Theatre.AreaAt(double.IsNaN(a.o.GoX) ? a.o.X : a.o.GoX, double.IsNaN(a.o.GoY) ? a.o.Y : a.o.GoY), RouteKey(a.g))).ToList())
        {
            var (side, _, loadout, settings, _, _, station, _) = group.Key;
            var planes = group.Select(a => a.plane).ToList();
            foreach (var a in group) (a.plane.AirframeDamage, a.plane.GameRef) = (a.o.AirframeDamage, a.g?.Ref ?? -1);
            var first = group.First().o;
            var game = group.First().g;
            var lead = planes[0];
            var mission = Searcher(lead) ? Mission.Patrol : Striker(lead) ? Mission.Strike : Mission.Guard;
            var (baseArea, carrier) = NearestBase(side, lead, station);
            var f = new Flight
            {
                Id = nextFlightId++, Side = side, Mission = mission, Target = station, Station = station, Base = baseArea,
                CarrierId = carrier?.Id ?? 0, X = first.X, Y = first.Y, Knots = planes.Min(u => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots),
            };
            if (game != null)
            {
                // From the tactical view: its waypoints there, then the last one, or where it is.
                (f.AimX, f.AimY) = game.Route.Count > 0 ? game.Route[^1] : (f.X, f.Y);
                f.Route.AddRange(game.Route.Take(Math.Max(0, game.Route.Count - 1)));
                if (game.AnchorUnitId > 0)
                    (f.AnchorUnitId, f.AnchorDx, f.AnchorDy) = (game.AnchorUnitId, game.AnchorDx, game.AnchorDy);
            }
            f.Zone = Theatre.AreaAt(f.X, f.Y);
            f.Planes.AddRange(planes);
            foreach (var u in planes) u.Flight = f;
            // Fuel left, as km it can still fly, less the way to the station and home from it.
            double fuel = group.Min(a => Math.Clamp(a.o.Fuel, 0, 1));
            double rangeKm = fuel * 2 * planes.Min(u => u.Item.RadiusKm);
            f.KmFlown = 2 * planes.Min(u => u.Item.RadiusKm) - rangeKm;
            var (hx, hy) = HomeOf(f);
            var (sx, sy) = Goal(f);
            double outKm = 0, px = f.X, py = f.Y;
            foreach (var (rx, ry) in f.Route.Append((sx, sy)))
            {
                outKm += Math.Sqrt((rx - px) * (rx - px) + (ry - py) * (ry - py));
                (px, py) = (rx, ry);
            }
            double spareKm = rangeKm - outKm - Math.Sqrt(Math.Pow(hx - sx, 2) + Math.Pow(hy - sy, 2));
            f.StationMinutes = mission == Mission.Strike ? 0 : Math.Max(0, (int)(spareKm / (LoiterOf(f) * Tuning.KmPerNauticalMile) * 60));
            if (game is { Homeward: true } || spareKm < 0 || (mission != Mission.Strike && f.StationMinutes < Tuning.StepMinutes))
            {
                f.Homeward = true;
                f.Route.Clear();
            }
            else if (game != null ? f.Route.Count == 0 && outKm < 0.01 && mission != Mission.Strike : f.Zone == station && mission != Mission.Strike)
            {
                (f.X, f.Y) = (sx, sy);
                f.OnStation = true;
                f.StationUntil = AirMinute + f.StationMinutes;
            }
            // Manual player-launched flights default to One-Shot; only Patrol Zone / Air Staff flights (and computer flights) auto-relieve.
            f.Standing = standing && (side != Human || planes.Any(u => u.PatrolZone > 0 || u.AirStaff));
            f.Loadout = loadout;
            f.Settings = settings;
            Flights.Add(f);
        }
        aloft.Clear();
    }

    /// <summary>
    /// A time jump takes over the aircraft the game was flying. The rules' own flights stood still while the game flew
    /// them, so they are dropped, and each aircraft in the air in the game becomes part of a flight again, as at the end of
    /// a battle: see FlyOn. Each keeps its task as a standing one. Each aircraft reported is matched to an aircraft of its
    /// side and type, in order of id.
    /// </summary>
    void AirFromGame(IEnumerable<AircraftInGame> air)
    {
        foreach (var f in Flights)
            foreach (var u in f.Planes) u.Flight = null;
        Flights.Clear();
        aloft.Clear();
        // Reset GameRef for all aircraft; keep NMCM readiness timers intact for aircraft already grounded for repair.
        foreach (var u in Player.Units.Concat(Neighbour.Units).Where(u => u.Item.IsAircraft))
        {
            u.GameRef = -1;
            if (u.ReadyMinute <= AirMinute) u.AirframeDamage = 0;
        }
        foreach (var g in air.GroupBy(a => (a.Side, a.Type)))
        {
            var side = g.Key.Side == 1 ? Human : Computer;
            var pool = side.Afloat.Where(u => u.Item.IsAircraft && u.Item.Key == g.Key.Type).OrderBy(u => u.Id).ToList();
            var used = new HashSet<Unit>();
            foreach (var a in g)
            {
                // Match to an aircraft belonging to the same carrier or airbase first, preserving unit-to-base identity.
                Unit u = a.HomeId > 0
                    ? pool.FirstOrDefault(p => !used.Contains(p) && (p.CarrierId == a.HomeId || p.AtSite == a.HomeId))
                    : null;
                u ??= pool.FirstOrDefault(p => !used.Contains(p));
                if (u == null) continue;
                used.Add(u);
                var (gx, gy) = a.Route.Count > 0 ? a.Route[^1] : (double.NaN, double.NaN);
                aloft.Add((side, u, new UnitOutcome { UnitId = u.Id, X = a.X, Y = a.Y, GoX = gx, GoY = gy, Fuel = a.Fuel, Loadout = a.Loadout, Settings = a.Settings, AirframeDamage = a.Damage }, a));
            }
        }
        FlyOn(standing: true);
    }

    /// <summary>Reconciles aircraft that could not be spawned onto a deck after a time jump, returning them to grounded
    /// so Campaign.Flights never diverges from the live scene.</summary>
    public void TacticalAirGround(IEnumerable<int> ids)
    {
        var set = new HashSet<int>(ids);
        if (set.Count == 0) return;
        foreach (var f in Flights.ToList())
        {
            for (int i = f.Planes.Count - 1; i >= 0; i--)
            {
                var u = f.Planes[i];
                if (!set.Contains(u.Id)) continue;
                u.Flight = null;
                u.GameRef = -1;
                f.Planes.RemoveAt(i);
            }
            if (f.Planes.Count == 0) Flights.Remove(f);
        }
    }

    /// <summary>Ready aircraft of the same types, preferring the same carrier/base first, take over a standing task from a
    /// flight turning for home: as many as it had, or as many as are ready.</summary>
    void Relieve(Flight f)
    {
        if (f.Mission == Mission.Strike) return;
        var ready = Ready(f.Side).Where(u => u.Flight == null && u.ReadyMinute <= AirMinute).ToList();
        int homeCarrier = f.CarrierId;
        int homeSite = f.Planes.Count > 0 ? f.Planes[0].AtSite : 0;
        var relief = new List<Unit>();
        foreach (var key in f.Planes.Select(u => u.Item.Key))
        {
            // Prefer relief from the same carrier/airbase; fall back to another base only if home deck cannot supply one.
            Unit u = ready.FirstOrDefault(p => p.Item.Key == key && !relief.Contains(p) && Reaches(f.Side, p, f.Target)
                && (homeCarrier > 0 ? p.CarrierId == homeCarrier : homeSite > 0 && p.AtSite == homeSite));
            u ??= ready.FirstOrDefault(p => p.Item.Key == key && !relief.Contains(p) && Reaches(f.Side, p, f.Target));
            if (u != null) relief.Add(u);
        }
        if (relief.Count == 0) return;
        int before = Flights.Count;
        Launch(f.Side, f.Mission, f.Target, relief);
        // The relief flies to where the flight it relieves was, with its loadout, settings, and anchor.
        foreach (var g in Flights.Skip(before))
        {
            (g.Standing, g.Loadout, g.Settings, g.AimX, g.AimY) = (true, f.Loadout, f.Settings, f.AimX, f.AimY);
            (g.AnchorUnitId, g.AnchorDx, g.AnchorDy) = (f.AnchorUnitId, f.AnchorDx, f.AnchorDy);
        }
    }

    /// <summary>A side's aircraft on the ground and ready to fly: not in the air, not rearming, and fit to fly today.</summary>
    public IEnumerable<Unit> Grounded(Side side) => Ready(side).Where(u => u.Flight == null && u.ReadyMinute <= AirMinute);

    /// <summary>Where a flight is going: its station, or home once it has turned for home.</summary>
    public (double x, double y) Heading(Flight f) => f.Homeward ? HomeOf(f) : Goal(f);

    /// <summary>Where a flight is flying out to: its station's middle, or its aim point. A strike whose aircraft all fire
    /// missiles stops at its launch point instead: on the line from the aim point to where it is, at StandOffKm.</summary>
    (double x, double y) Goal(Flight f) => AllowedInAir(f.Side, AimedGoal(f));

    (double x, double y) AimedGoal(Flight f)
    {
        if (f.AnchorUnitId > 0)
        {
            var anchor = f.Side.Afloat.FirstOrDefault(u => u.Id == f.AnchorUnitId && !u.Sunk);
            if (anchor != null)
            {
                double ax = anchor.X + f.AnchorDx, ay = anchor.Y + f.AnchorDy;
                f.Station = f.Target = Theatre.AreaAt(ax, ay);
                return (ax, ay);
            }
        }
        if (double.IsNaN(f.AimX)) return (Theatre.Areas[f.Station].X, Theatre.Areas[f.Station].Y);
        if (f.Mission != Mission.Strike) return (f.AimX, f.AimY);
        double standOff = StandOffKm(f), d = KmTo(f, f.AimX, f.AimY);
        if (standOff <= 0) return (f.AimX, f.AimY);
        if (d <= standOff) return (f.X, f.Y);
        return (f.AimX + (f.X - f.AimX) / d * standOff, f.AimY + (f.Y - f.AimY) / d * standOff);
    }

    /// <summary>
    /// How far from its aim point a strike launches, in km: the shortest launch range among the aircraft of its package
    /// that will fire, so all of them can. 0 if any of them drops bombs, which needs it over the target. For a strike on
    /// a national site the land load counts, for any other the load against ships.
    /// </summary>
    double StandOffKm(Flight f)
    {
        var armed = PackageOf(f).SelectMany(o => o.Planes).Where(u => !u.Sunk && AttacksShips(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        if (armed.Count == 0) return 0;
        if (f.SiteId > 0)
            return armed.Any(u => u.Item.Land.Bombs || u.Item.Land.RangeKm <= 0) ? 0 : armed.Min(u => u.Item.Land.RangeKm);
        return armed.Any(u => u.Item.Overfly || u.Item.RangeOf(WeaponClass.AntiShip) <= 0) ? 0 : armed.Min(u => u.Item.RangeOf(WeaponClass.AntiShip));
    }

    /// <summary>Every flight lands at once, as when a ceasefire begins.</summary>
    void LandAllFlights()
    {
        foreach (var f in Flights.ToList())
        {
            f.Planes.RemoveAll(u => u.Sunk);
            if (f.Planes.Count == 0) { Flights.Remove(f); continue; }
            (f.X, f.Y) = HomeOf(f);
            LandFlight(f);
        }
    }

    /// <summary>A flight reaches its station. A strike waits there for the rest of its package, then turns for home.
    /// Patrols and guards stay for as long as their fuel allows.</summary>
    void Arrive(Flight f)
    {
        if (f.Mission == Mission.Strike)
        {
            (f.OnStation, f.StationUntil) = (true, AirMinute + Tuning.FormUpMinutes);
            StrikeWhenFormed(f);
            return;
        }
        f.OnStation = true;
        f.StationUntil = AirMinute + f.StationMinutes;
    }

    /// <summary>
    /// A strike over its target waits until every flight of its package still flying out has arrived, or until it has
    /// waited Tuning.FormUpMinutes. All the package's flights over the target then turn for home. The rules do not fight
    /// the attack: in a time jump the strike stops the jump before it arrives, and the game fights it.
    /// </summary>
    void StrikeWhenFormed(Flight f)
    {
        var package = PackageOf(f);
        if (package.Any(o => !o.OnStation) && AirMinute < f.StationUntil) return;
        var over = package.Where(o => o.OnStation).ToList();
        foreach (var o in over)
        {
            (o.OnStation, o.Homeward) = (false, true);
            o.Knots = CruiseOf(o);
        }
    }

    /// <summary>
    /// A patrol works over its target area for one step. Its radar searches for ships wherever it flies, as every flight's
    /// does. Over the area itself it also looks for shore sites, which hide among the coast's clutter, and looks for
    /// submarines where it flies. Over its whole time on station each has the chance a patrol sortie always had.
    /// </summary>
    void Search(Flight f)
    {
        var side = f.Side;
        var enemy = Enemy(side);
        int zone = f.Target;
        double share = Math.Min(1, (double)Tuning.StepMinutes / Math.Max(Tuning.StepMinutes, f.StationMinutes));
        foreach (var plane in f.Planes.Where(u => !u.Sunk))
        {
            foreach (var site in enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsShore).ToList())
                if (rng.NextDouble() < 1 - Math.Pow(1 - Tuning.AirBatteryFindChance * plane.Readiness, share))
                    Spot(side, new[] { site });
            PatrolForSubmarines(f, plane, side, enemy, share);
        }
    }

    /// <summary>
    /// An aircraft with anti-submarine weapons may find each enemy submarine within its search radius of where it flies:
    /// the box it flies round, Tuning.PatrolBoxKm, and the reach of its sonobuoys or dipping sonar. It only looks: the
    /// rules attack nothing. In a time jump, a submarine of the human's that the computer's aircraft find, and did not
    /// track before, stops the jump, so the game fights the attack.
    /// </summary>
    void PatrolForSubmarines(Flight f, Unit plane, Side side, Side enemy, double share)
    {
        double radius = Tuning.PatrolBoxKm + Math.Max(plane.Item.SonobuoyKm, plane.Item.SonarKm);
        foreach (var sub in enemy.Afloat.Where(u => u.Item.IsSubmarine && !u.Sunk && u.ArrivesDay <= Today && Theatre.IsSea(u.Zone)
                                                    && KmTo(u, f.X, f.Y) <= radius).ToList())
        {
            double hunting = Hunting(plane);
            if (hunting <= 0) return;
            if (rng.NextDouble() >= 1 - Math.Exp(-hunting / Tuning.SubDetectScale * share)) continue;
            if (jumping && side != Human && !Tracked(side, sub) && airStop == null)
            {
                airStop = $"Enemy patrol finds your submarine near {Theatre.Zones[sub.Zone]}.";
                (airStopX, airStopY, airStopWhere) = (sub.X, sub.Y, sub.ShipName ?? sub.Name);
            }
            Spot(side, new[] { sub });
        }
    }

    /// <summary>The enemy's shore sites a side has seen lately, and its fixed sites, which both sides know: what its
    /// strikes can aim at.</summary>
    HashSet<Unit> ShoreFoundBy(Side side) => new HashSet<Unit>(ContactsOf(side).Select(c => c.Unit).Where(u => u.Item.IsShore)
        .Concat(FixedSites(Enemy(side))));

    /// <summary>What a strike can take as targets: enemy ships, and shore sites its side has seen, within
    /// Tuning.StrikeTargetNm of its aim point, or without one in its target area.</summary>
    List<Unit> StrikeTargets(Flight f, HashSet<Unit> found)
    {
        double near = Tuning.StrikeTargetNm * Tuning.KmPerNauticalMile;
        bool aimed = !double.IsNaN(f.AimX);
        return Enemy(f.Side).Afloat.Where(u => !u.Sunk && (u.Item.IsSurface || found.Contains(u))
                                              && (aimed ? KmTo(u, f.AimX, f.AimY) <= near : u.Zone == f.Target)).ToList();
    }

    /// <summary>
    /// For the tactical view: the target each aircraft of a strike on ships takes, so the game can give it an attack order.
    /// Each takes one target within Tuning.StrikeTargetNm of the aim point, bigger ships more often, as Sea Power's own
    /// strikes share out their targets. Aircraft with nothing to attack, or a strike on a national site, have none.
    /// </summary>
    public Dictionary<Unit, Unit> StrikeAims(Flight f)
    {
        var aims = new Dictionary<Unit, Unit>();
        if (f.Mission != Mission.Strike || f.SiteId > 0) return aims;
        var targets = StrikeTargets(f, ShoreFoundBy(f.Side));
        if (targets.Count == 0) return aims;
        foreach (var plane in f.Planes.Where(u => !u.Sunk && AttacksShips(u) && u.RoundsOf(WeaponClass.AntiShip) > 0))
            aims[plane] = PickTarget(targets);
        return aims;
    }

    /// <summary>A random target, with bigger ships more likely to be picked.</summary>
    Unit PickTarget(List<Unit> targets)
    {
        if (targets.Count == 0) return null;
        double total = targets.Sum(u => u.HitPoints), roll = rng.NextDouble() * total;
        foreach (var u in targets)
            if ((roll -= u.HitPoints) <= 0) return u;
        return targets[targets.Count - 1];
    }
}
