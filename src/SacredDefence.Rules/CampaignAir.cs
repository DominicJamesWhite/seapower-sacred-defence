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
}

/// <summary>
/// The air war, on the clock. Each side's air staff sends aircraft out as flights from their bases, and each flight flies at
/// its aircraft's cruising speed, does its work and comes home, where its aircraft rearm and are made ready again.
/// <list type="bullet">
/// <item>Strike aircraft attack the most valuable enemy ships or shore sites seen lately, with fighters as escorts.</item>
/// <item>Patrol aircraft search areas, nearest the objective first, for as long as their fuel allows over the area.</item>
/// <item>The other fighters guard the side's most valuable ships, and meet enemy aircraft that come while they are there.</item>
/// <item>Anti-air sites fire at every attacker, and ships fire at aircraft that must fly over them to bomb.</item>
/// </list>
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

    /// <summary>Whether aircraft fight: only in war, not in peace or a ceasefire.</summary>
    bool AirFights => Phase == Phase.War;

    /// <summary>Why a jump stops for the air, or null: a strike nearing its target, or a patrol nearing enemy fighters.
    /// The game fights what follows.</summary>
    string airStop;

    /// <summary>Enemy shore sites either side has seen lately: both sides' finds, since a battle only shoots at the enemy's.</summary>
    IEnumerable<Unit> ShoreFound => ContactsOf(Player).Concat(ContactsOf(Neighbour)).Select(c => c.Unit).Where(u => u.Item.IsShore)
        .Concat(FixedSites(Player)).Concat(FixedSites(Neighbour));

    Side Enemy(Side side) => side == Player ? Neighbour : Player;
    public int HomePort(Side side) => side == Player ? Theatre.DefenderPort : Theatre.AttackerPort;

    /// <summary>A side's aircraft fit to fly today: not in reserve, and arrived in the region.</summary>
    IEnumerable<Unit> Ready(Side side) => side.Afloat.Where(u => u.Item.IsAircraft && u.Crew != Crew.Reserve && u.Crew != Crew.None && u.AvailableToday && u.ArrivesDay <= Today
                                                       && !(Rough && u.Item.Kind == "helicopter") && CanTakeOff(side, u));

    /// <summary>Aircraft that attack ships: strike aircraft, and helicopters armed against ships.</summary>
    static bool Striker(Unit u) => u.Item.Kind == "strike" || (u.Item.Kind == "helicopter" && u.Item.LoadOf(WeaponClass.AntiShip) > 0);

    /// <summary>Aircraft that search: patrol aircraft, radar aircraft, and helicopters with no weapons against ships.</summary>
    static bool Searcher(Unit u) => u.Item.Kind == "patrol" || u.Item.Kind == "aew" || (u.Item.Kind == "helicopter" && u.Item.LoadOf(WeaponClass.AntiShip) == 0);

    /// <summary>Where a side's fighters patrol: over its most valuable ships at sea, or over the objective if none are out.</summary>
    int CapZone(Side side)
    {
        var atSea = side.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsShore) && !Theatre.IsPort(u.Zone) && Theatre.IsSea(u.Zone)).ToList();
        if (atSea.Count == 0) return Theatre.Objective;
        return atSea.GroupBy(u => u.Zone).OrderByDescending(g => g.Sum(u => u.Item.Price)).First().Key;
    }

    double KmBetween(double x, double y, int area) => Math.Sqrt(Math.Pow(Theatre.Areas[area].X - x, 2) + Math.Pow(Theatre.Areas[area].Y - y, 2));

    /// <summary>Whether a side's radars see raids coming into a zone: a radar aircraft over its station within its radar's
    /// reach, a ground radar in range, or a ship there with an air-search radar.</summary>
    bool Warned(Side side, int zone) =>
        Flights.Any(f => f.Side == side && f.OnStation && f.Planes.Any(p => !p.Sunk && p.Item.Kind == "aew" && p.Item.AirRadarKm >= KmBetween(f.X, f.Y, zone)))
        || side.Afloat.Any(u => u.Item.IsRadarSite && u.Item.AirRadarKm >= Theatre.DistanceKm(u.Zone, zone))
        || side.Afloat.Any(u => u.Item.IsSurface && u.Zone == zone && u.Item.AirRadarKm > 0);

    /// <summary>A side's fighters guarding an area now.</summary>
    List<Unit> GuardsOver(Side side, int zone) =>
        Flights.Where(f => f.Side == side && f.Mission == Mission.Guard && f.OnStation && f.Station == zone)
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
        var grounded = Ready(side).Where(u => u.Flight == null && u.ReadyMinute <= AirMinute).ToList();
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
        var escorts = EscortFighters(side);
        var strikers = free.Where(u => Striker(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        int target = strikers.Count == 0 ? -1 : BestTarget(side, strikers);
        if (target >= 0)
        {
            var package = strikers.Where(u => Reaches(side, u, target)).Concat(free.Where(u => escorts.Contains(u) && Reaches(side, u, target))).ToList();
            Launch(side, Mission.Strike, target, package);
            if (side == Human && package.Count > 0) Say($"Air Staff: strike on {Theatre.Zones[target]}, {Commands.Count(package)}.", LogKind.Battle, target);
        }

        int cap = CapZone(side);
        Launch(side, Mission.Guard, cap, free.Where(u => u.Flight == null && u.Item.Kind == "fighter" && !escorts.Contains(u) && Reaches(side, u, cap)).ToList());

        foreach (var plane in free.Where(u => u.Flight == null && Searcher(u)))
        {
            int zone = SearchArea(side, plane);
            if (zone >= 0) Launch(side, Mission.Patrol, zone, new List<Unit> { plane });
        }
        if (side == Human)
            foreach (var u in free.Where(u => u.Flight != null)) u.Flight.AirStaff = true;
    }

    /// <summary>The fighters a side keeps for escorting strikes, if it has strike aircraft: a share of them, by number.</summary>
    HashSet<Unit> EscortFighters(Side side)
    {
        var staff = side.Afloat.Where(u => side != Human || u.AirStaff && u.PatrolZone == 0).ToList();
        var fighters = staff.Where(u => u.Item.Kind == "fighter").OrderBy(u => u.Id).ToList();
        bool strikes = staff.Any(Striker);
        return new HashSet<Unit>(fighters.Take(strikes ? (int)Math.Round(fighters.Count * Tuning.EscortShare) : 0));
    }

    /// <summary>The value of what a side has lately seen of the enemy in an area: ships last seen there, and shore sites.
    /// The enemy's fixed sites are always known, and count while they are in action, with the aircraft on the ground at an air base.</summary>
    double Worth(Side side, int zone) =>
        ContactsOf(side).Where(c => c.Zone == zone && (c.Unit.Item.IsSurface || c.Unit.Item.IsShore) && !c.Unit.Item.IsFixedSite).Sum(c => c.Unit.Item.Price)
        + FixedSites(Enemy(side)).Where(u => u.Zone == zone && u.SiteWorks).Sum(u => u.Item.Price
            + Enemy(side).Afloat.Where(p => p.Item.IsAircraft && p.AtSite == u.Id && p.Flight == null && p.CarrierId == 0).Sum(p => p.Item.Price));

    /// <summary>The area most worth striking that some striker reaches and no strike is already flying to, or -1.</summary>
    int BestTarget(Side side, List<Unit> strikers)
    {
        int best = -1;
        double bestValue = 0;
        foreach (int zone in ContactsOf(side).Select(c => c.Zone).Distinct())
        {
            if (Theatre.IsPort(zone) || !Theatre.IsSea(zone) || side == Player && !PlayerMayAttack(zone)) continue;
            if (Flights.Any(f => f.Side == side && f.Mission == Mission.Strike && f.Target == zone && !f.Homeward)) continue;
            double value = Worth(side, zone);
            if (value > bestValue && strikers.Any(u => Reaches(side, u, zone))) { best = zone; bestValue = value; }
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

    /// <summary>Sends aircraft out on a mission, one flight from each base they fly from.</summary>
    void Launch(Side side, Mission mission, int zone, List<Unit> planes)
    {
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
            if (mission == Mission.Patrol)
            {
                // A radar that sees the target from further back searches from as far towards home as it can, out of the
                // enemy's way.
                double radar = group.Max(Reach);
                for (int back = Theatre.Towards(f.Station, baseArea); back != f.Station && radar >= Theatre.DistanceKm(zone, back); back = Theatre.Towards(back, baseArea))
                    f.Station = back;
            }
            // Fuel for the way out and back, and what is left over for time over the station.
            double radius = group.Min(u => u.Item.RadiusKm), outKm = KmBetween(f.X, f.Y, f.Station);
            double spareKm = 2 * (radius - outKm);
            f.StationMinutes = mission == Mission.Strike ? 0
                : Math.Max(Tuning.StepMinutes, (int)(spareKm / (f.Knots * Tuning.KmPerNauticalMile) * 60));
            f.Zone = Theatre.AreaAt(f.X, f.Y);
            foreach (var u in group) u.Flight = f;
            Flights.Add(f);
        }
    }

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
        double km = f.Knots * Tuning.KmPerNauticalMile * Tuning.StepMinutes / 60;
        f.KmFlown += km;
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
                && (f.Mission == Mission.Strike || f.Mission == Mission.Patrol && GuardsOver(Enemy(f.Side), f.Station).Count > 0))
            {
                f.KmFlown -= km;
                string where = Theatre.Zones[f.Station];
                airStop ??= f.Mission == Mission.Strike
                    ? (f.Side == Human ? $"Your air strike nears {where}." : $"Enemy air strike nears {where}.")
                    : (f.Side == Human ? $"Your patrol nears enemy fighters over {where}." : $"Enemy patrol nears your fighters over {where}.");
                return;
            }
            km = FlyTo(f, gx, gy, km);
            if (Math.Abs(f.X - gx) + Math.Abs(f.Y - gy) < 0.01) Arrive(f);
        }
        else if (f.OnStation)
        {
            if (f.Mission == Mission.Patrol) Search(f);
            if (AirMinute >= f.StationUntil)
            {
                (f.OnStation, f.Homeward) = (false, true);
                if (f.Standing) Relieve(f);
            }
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
            u.ReadyMinute = AirMinute + Tuning.TurnaroundMinutes;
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
        u.ReadyMinute = AirMinute + Tuning.TurnaroundMinutes;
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
            f.StationMinutes = mission == Mission.Strike ? 0 : Math.Max(0, (int)(spareKm / (f.Knots * Tuning.KmPerNauticalMile) * 60));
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
            f.Standing = standing;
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
        // An aircraft not in the air in the game is on its deck, where the game keeps no damage.
        foreach (var u in Player.Units.Concat(Neighbour.Units).Where(u => u.Item.IsAircraft)) (u.AirframeDamage, u.GameRef) = (0, -1);
        foreach (var g in air.GroupBy(a => (a.Side, a.Type)))
        {
            var side = g.Key.Side == 1 ? Human : Computer;
            var pool = side.Afloat.Where(u => u.Item.IsAircraft && u.Item.Key == g.Key.Type).OrderBy(u => u.Id).ToList();
            foreach (var (a, u) in g.Zip(pool, (a, u) => (a, u)))
            {
                var (gx, gy) = a.Route.Count > 0 ? a.Route[^1] : (double.NaN, double.NaN);
                aloft.Add((side, u, new UnitOutcome { UnitId = u.Id, X = a.X, Y = a.Y, GoX = gx, GoY = gy, Fuel = a.Fuel, Loadout = a.Loadout, Settings = a.Settings, AirframeDamage = a.Damage }, a));
            }
        }
        FlyOn(standing: true);
    }

    /// <summary>Ready aircraft of the same types, from the bases that reach the station, take over a standing task from a
    /// flight turning for home: as many as it had, or as many as are ready.</summary>
    void Relieve(Flight f)
    {
        if (f.Mission == Mission.Strike) return;
        var ready = Ready(f.Side).Where(u => u.Flight == null && u.ReadyMinute <= AirMinute).ToList();
        var relief = new List<Unit>();
        foreach (var key in f.Planes.Select(u => u.Item.Key))
            if (ready.FirstOrDefault(u => u.Item.Key == key && !relief.Contains(u) && Reaches(f.Side, u, f.Target)) is Unit u) relief.Add(u);
        if (relief.Count == 0) return;
        int before = Flights.Count;
        Launch(f.Side, f.Mission, f.Target, relief);
        // The relief flies to where the flight it relieves was, with its loadout and settings.
        foreach (var g in Flights.Skip(before)) (g.Standing, g.Loadout, g.Settings, g.AimX, g.AimY) = (true, f.Loadout, f.Settings, f.AimX, f.AimY);
    }

    /// <summary>A side's aircraft on the ground and ready to fly: not in the air, not rearming, and fit to fly today.</summary>
    public IEnumerable<Unit> Grounded(Side side) => Ready(side).Where(u => u.Flight == null && u.ReadyMinute <= AirMinute);

    /// <summary>Where a flight is going: its station, or home once it has turned for home.</summary>
    public (double x, double y) Heading(Flight f) => f.Homeward ? HomeOf(f) : Goal(f);

    /// <summary>Where a flight is flying out to: its aim point, or its station's middle.</summary>
    (double x, double y) Goal(Flight f) => double.IsNaN(f.AimX) ? (Theatre.Areas[f.Station].X, Theatre.Areas[f.Station].Y) : (f.AimX, f.AimY);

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

    /// <summary>A flight reaches its station. A strike attacks and turns for home. A patrol may meet the enemy's fighters
    /// guarding there. Patrols and guards then stay for as long as their fuel allows.</summary>
    void Arrive(Flight f)
    {
        if (f.Mission == Mission.Strike)
        {
            if (AirFights) Strike(f);
            f.Homeward = true;
            return;
        }
        if (f.Mission == Mission.Patrol && AirFights)
        {
            var enemy = Enemy(f.Side);
            var guards = GuardsOver(enemy, f.Station);
            if (guards.Count > 0)
            {
                var report = new BattleReport { Zone = f.Station, A = Player, B = Neighbour, Air = true };
                AirCombat(guards, f.Planes, enemy, f.Side, Warned(enemy, f.Station) ? 1 : Tuning.UnwarnedInterceptChance, report);
                Record(report);
                f.Planes.RemoveAll(u => u.Sunk);
                if (f.Planes.Count == 0) return;
            }
        }
        f.OnStation = true;
        f.StationUntil = AirMinute + f.StationMinutes;
    }

    /// <summary>
    /// A patrol works over its target area for one step. Its radar searches for ships wherever it flies, as every flight's
    /// does. Over the area itself it also looks for shore sites, which hide among the coast's clutter, and hunts submarines
    /// with its anti-submarine weapons. Over its whole time on station each has the chance a patrol sortie always had.
    /// </summary>
    void Search(Flight f)
    {
        var side = f.Side;
        var enemy = Enemy(side);
        int zone = f.Target;
        double share = Math.Min(1, (double)Tuning.StepMinutes / Math.Max(Tuning.StepMinutes, f.StationMinutes));
        var report = new BattleReport { Zone = zone, A = Player, B = Neighbour, Air = true };
        foreach (var plane in f.Planes.Where(u => !u.Sunk))
        {
            foreach (var site in enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsShore).ToList())
                if (rng.NextDouble() < 1 - Math.Pow(1 - Tuning.AirBatteryFindChance * plane.Readiness, share))
                    Spot(side, new[] { site });
            // In a jump the game would fight any attack, so patrols there only look.
            if (!jumping) HuntSubmarines(plane, side, enemy, zone, report, share);
        }
        Record(report);
    }

    /// <summary>An aircraft with anti-submarine weapons may find and attack each enemy submarine in its zone.</summary>
    void HuntSubmarines(Unit plane, Side side, Side enemy, int zone, BattleReport report, double share)
    {
        foreach (var sub in enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsSubmarine).ToList())
        {
            int weapons = plane.RoundsOf(WeaponClass.AntiSub);
            if (weapons == 0) return;
            if (rng.NextDouble() >= 1 - Math.Exp(-weapons * plane.Readiness / Tuning.SubDetectScale * share)) continue;
            int fired = Math.Min(2, weapons);
            plane.Rounds[WeaponClass.AntiSub] = weapons - fired;
            report.TorpedoesFired += fired;
            report.Fire(side, fired);
            if (rng.NextDouble() < Tuning.SubKillChance)
            {
                report.Hits(side);
                Lose(sub, enemy, report);
            }
            else sub.Damage += sub.HitPoints / 2;
        }
    }

    /// <summary>
    /// A strike reaches its target area. Its escorts pair off with the enemy's guarding fighters, and the guards left over
    /// go for the strike aircraft. Anti-air sites fire at every attacker, and ships at aircraft that fly over them to bomb.
    /// The rest attack what is there: ships, and shore sites the side has seen. With nothing there, they bring their
    /// weapons home.
    /// </summary>
    void Strike(Flight f)
    {
        var side = f.Side;
        var enemy = Enemy(side);
        int best = f.Target;
        // Shore sites the side has seen, and the enemy's fixed sites, which both sides know.
        var targetSet = new HashSet<Unit>(ContactsOf(side).Select(c => c.Unit).Where(u => u.Item.IsShore).Concat(FixedSites(enemy)));
        // With an aim point, a missile finds targets within its seeker's range of it, a bomb within the aircraft's own sight.
        // Without one, anything in the target area.
        bool aimed = !double.IsNaN(f.AimX);
        double Sight(Unit plane) => plane.Item.Overfly || plane.Item.SeekerKm <= 0 ? Reach(plane) : plane.Item.SeekerKm;
        bool Within(Unit u, double km) => (u.X - f.AimX) * (u.X - f.AimX) + (u.Y - f.AimY) * (u.Y - f.AimY) <= km * km;
        var armed = f.Planes.Where(u => Striker(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        double widest = armed.Count == 0 ? 0 : armed.Max(Sight);
        double missileSight = armed.Where(u => !u.Item.Overfly).Select(Sight).DefaultIfEmpty(0).Max();
        Func<Unit, bool> there = aimed ? u => Within(u, widest) : u => u.Zone == best;
        if (!enemy.Afloat.Any(u => there(u) && (u.Item.IsSurface || targetSet.Contains(u))))
        {
            // The crews report the area empty: ships seen there have gone.
            Forget(side, best);
            return;
        }

        var package = f.Planes.Where(u => Striker(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        var escort = f.Planes.Where(u => !package.Contains(u)).ToList();
        var report = new BattleReport { Zone = best, A = Player, B = Neighbour, Air = true, Sorties = package.Count, By = side };

        var guards = GuardsOver(enemy, best);
        if (guards.Count > 0)
        {
            double meet = Warned(enemy, best) ? 1 : Tuning.UnwarnedInterceptChance;
            var defenders = guards.Where(u => rng.NextDouble() < meet).ToList();
            int paired = Math.Min(escort.Count, defenders.Count);
            var lostEscorts = new List<Unit>();
            var lostDefenders = new List<Unit>();
            for (int i = 0; i < paired; i++)
            {
                if (Shoots(escort[i], side)) lostDefenders.Add(defenders[i]);
                if (Shoots(defenders[i], enemy)) lostEscorts.Add(escort[i]);
            }
            foreach (var u in lostDefenders) Lose(u, enemy, report);
            foreach (var u in lostEscorts) Lose(u, side, report);
            AirCombat(defenders.Skip(paired).ToList(), package, enemy, side, 1, report);
        }

        var sites = enemy.Afloat.Where(u => u.Zone == best && u.Item.IsSamSite).ToList();
        SurfaceToAir(sites, package.Where(u => !u.Sunk).ToList(), enemy, side, report);
        var ships = enemy.Afloat.Where(u => u.Zone == best && u.Item.IsSurface).ToList();
        SurfaceToAir(ships, package.Where(u => !u.Sunk && u.Item.Overfly).ToList(), enemy, side, report);

        var missiles = new List<double>();
        foreach (var plane in package.Where(u => !u.Sunk))
        {
            int rounds = plane.RoundsOf(WeaponClass.AntiShip);
            plane.Rounds[WeaponClass.AntiShip] = 0;
            double warhead = plane.Item.WarheadOf(WeaponClass.AntiShip);
            report.MissilesFired += rounds;
            report.Fire(side, rounds);
            if (plane.Item.Overfly)
            {
                // Bombs: each may hit a ship or a seen site below. Point defence does not stop a bomb.
                for (int i = 0; i < rounds; i++)
                {
                    if (rng.NextDouble() >= Tuning.BombHitChance * plane.Readiness) continue;
                    var targets = enemy.Afloat.Where(u => (aimed ? Within(u, Sight(plane)) : u.Zone == best) && (u.Item.IsSurface || targetSet.Contains(u))).ToList();
                    if (targets.Count == 0) break;
                    report.MissilesHit++;
                    report.Hits(side);
                    Battle.Hit(Battle.Pick(targets, rng), warhead, report);
                }
                continue;
            }
            for (int i = 0; i < rounds; i++)
                if (rng.NextDouble() < Tuning.MissileReachChance * plane.Readiness)
                    missiles.Add(warhead);
        }
        Battle.Strike(missiles, enemy, aimed ? u => Within(u, missileSight) : u => u.Zone == best, targetSet, rng, report);
        Record(report);
    }

    // ---------- Air combat ----------

    /// <summary>
    /// Fighters shoot at enemy aircraft. Each engages as many targets as the tuning allows, with two missiles each while
    /// its missiles last, or one target with its guns if it has none.
    /// </summary>
    void AirCombat(List<Unit> shooters, List<Unit> targets, Side shooterSide, Side targetSide, double engageChance, BattleReport report)
    {
        foreach (var f in shooters.Where(u => !u.Sunk))
        {
            if (rng.NextDouble() >= engageChance) continue;
            for (int engagement = 0; engagement < Tuning.EngagementsPerFighter; engagement++)
            {
                var alive = targets.Where(u => !u.Sunk).ToList();
                if (alive.Count == 0) return;
                var target = alive[rng.Next(alive.Count)];
                int missiles = Math.Min(Tuning.AamsPerTarget, f.RoundsOf(WeaponClass.AntiAir));
                if (missiles == 0)
                {
                    if (engagement == 0 && rng.NextDouble() < Tuning.GunKillChance * f.Readiness) Lose(target, targetSide, report);
                    break;
                }
                f.Rounds[WeaponClass.AntiAir] -= missiles;
                for (int m = 0; m < missiles && !target.Sunk; m++)
                    if (rng.NextDouble() < Tuning.AamKillChance * f.Readiness) Lose(target, targetSide, report);
            }
        }
    }

    /// <summary>Ships or sites fire anti-air missiles at aircraft, each guiding as many at once as it has channels.</summary>
    void SurfaceToAir(List<Unit> defenders, List<Unit> aircraft, Side defenderSide, Side aircraftSide, BattleReport report)
    {
        foreach (var d in defenders)
        {
            int channels = d.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall;
            foreach (var plane in aircraft.Where(u => !u.Sunk).Take(channels))
            {
                int shots = Math.Min(Tuning.SamsPerAircraft, d.RoundsOf(WeaponClass.AntiAir));
                if (shots == 0) break;
                d.Rounds[WeaponClass.AntiAir] -= shots;
                for (int s = 0; s < shots && !plane.Sunk; s++)
                    if (rng.NextDouble() < Tuning.SamKillAircraftChance * d.Readiness) Lose(plane, aircraftSide, report);
            }
        }
    }

    /// <summary>One fighter's attack on one enemy aircraft: two missiles if it has them, else its guns. True if it kills.</summary>
    bool Shoots(Unit f, Side side)
    {
        int missiles = Math.Min(Tuning.AamsPerTarget, f.RoundsOf(WeaponClass.AntiAir));
        if (missiles == 0) return rng.NextDouble() < Tuning.GunKillChance * f.Readiness;
        f.Rounds[WeaponClass.AntiAir] -= missiles;
        for (int m = 0; m < missiles; m++)
            if (rng.NextDouble() < Tuning.AamKillChance * f.Readiness) return true;
        return false;
    }

    static void Lose(Unit unit, Side side, BattleReport report)
    {
        if (unit.Sunk) return;
        unit.Sunk = true;
        side.ValueLost += unit.BookValue;
        report.Sunk.Add(unit);
    }

    void Record(BattleReport report)
    {
        SitesHit(report);
        if (report.MissilesFired + report.TorpedoesFired == 0 && report.Sunk.Count == 0) return;
        Battles.Add(report);
        Say(Describe(report), LogKind.Battle, report.Zone);
    }
}
