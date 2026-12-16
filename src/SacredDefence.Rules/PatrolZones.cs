using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What a patrol zone is for. The names are Sea Power's own.</summary>
public enum ZoneType
{
    /// <summary>Fighters guard the zone's areas, or the task force it follows.</summary>
    CombatAirPatrol,
    /// <summary>Patrol aircraft search the zone's areas. Ships sail between them.</summary>
    MaritimePatrol,
    /// <summary>Strike aircraft attack ships seen in the zone, with fighters as escorts. Ships sail between its areas.</summary>
    AntiSurface,
    /// <summary>Minelayers take mines from the home port to the zone's areas once war starts.</summary>
    Minefield,
}

/// <summary>A patrol zone: a set of areas, and what the ships and aircraft assigned to it do there.</summary>
public class PatrolZone
{
    public int Id;
    public string Name;
    public ZoneType Type;
    /// <summary>The areas it covers, as indexes into the theatre's zones, in the order ships patrol them.</summary>
    public List<int> Sectors = new List<int>();
    /// <summary>For a combat air patrol: the task force it follows, or 0. Its fighters then guard the area the task force is
    /// in, wherever it goes.</summary>
    public int Parent;
    /// <summary>For a minefield: its corners in km, the mines in it, the mines in the lane the enemy sweeps through it,
    /// whether it is known, from a hit, from sweeping or from a declaration, and whether its side has declared it.</summary>
    public List<(double x, double y)> Corners = new List<(double x, double y)>();
    public double Mines, LaneMines;
    public bool Known, Declared;
}

/// <summary>
/// The player's orders for forces: task forces and submarine groups, routes, holding, returning to base, patrol zones, the
/// Air Staff, strikes, recalls and cancelled purchases.
/// <list type="bullet">
/// <item>Surface ships form task forces, and submarines submarine groups. The two never mix. A ship that joins a group in
/// another area sails to the group's leader, and takes up the group's orders when it reaches the leader's area.</item>
/// <item>Ships assigned to a patrol zone sail from area to area of it, staying a while in each, and go home for fuel in turn.
/// A task force patrols together, following its leader.</item>
/// <item>The player's aircraft fly only when told to: assigned to a patrol zone, sent on a strike, or handed to the Air
/// Staff. Others stay on the ground.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    // ---------- Task forces and submarine groups ----------

    /// <summary>Ships that can be in a task force or submarine group.</summary>
    public static bool Groupable(Unit u) => u.Item.IsSurface || u.Item.IsSubmarine;

    /// <summary>What a group of these units is called: "Task Force" for ships, "Submarine Group" for submarines.</summary>
    public static string GroupWord(IEnumerable<Unit> units) => units.Any() && units.All(u => u.Item.IsSubmarine) ? "Submarine Group" : "Task Force";

    /// <summary>Why these units cannot be in one group, or null if they can.</summary>
    static string WhyNotTogether(IEnumerable<Unit> units)
    {
        var list = units.ToList();
        if (list.Count == 0) return "No ships given.";
        if (list.Any(u => !Groupable(u))) return "Only ships and submarines form groups.";
        if (list.Any(u => u.Item.IsSubmarine) && list.Any(u => !u.Item.IsSubmarine)) return "Submarines and surface ships cannot share a group.";
        return null;
    }

    /// <summary>The ship a group follows: its lowest-numbered member that is not still joining, or its lowest-numbered member.</summary>
    public Unit Leader(int group)
    {
        var members = Human.Afloat.Where(u => u.Group == group).OrderBy(u => u.Id).ToList();
        return members.FirstOrDefault(u => !u.Joining) ?? members.FirstOrDefault();
    }

    /// <summary>A ship takes up its leader's orders: its destination, the point there, its stops and its patrol zone.</summary>
    void FollowLeader(Unit u, Unit lead)
    {
        u.Joining = false;
        if (lead == null || lead == u) return;
        u.Destination = lead.Destination;
        u.Station = lead.Station;
        (u.GoX, u.GoY) = (lead.GoX, lead.GoY);
        u.Route = new List<(int, double, double)>(lead.Route);
        u.PatrolZone = lead.PatrolZone;
        u.PatrolLeg = lead.PatrolLeg;
        u.PatrolSince = lead.PatrolSince;
    }

    /// <summary>A ship becomes part of a group: at once if in the leader's area or in peace, else it sails to join.</summary>
    void Enlist(Unit u, int group)
    {
        u.Group = group;
        var lead = Leader(group);
        if (lead == null || lead == u) { u.Joining = false; return; }
        if (Phase == Phase.Peace || u.Zone == lead.Zone)
        {
            if (Phase == Phase.Peace) u.Zone = lead.Zone;
            FollowLeader(u, lead);
            return;
        }
        u.Joining = true;
        u.Route.Clear();
        u.PatrolZone = 0;
        u.Destination = u.Station = lead.Zone;
        (u.GoX, u.GoY) = (double.NaN, double.NaN);
    }

    /// <summary>Makes a task force or submarine group of ships. The first ship leads; the others join it. Returns why not, or
    /// null, with the group's number.</summary>
    public string FormGroup(List<Unit> units, string name, out int id)
    {
        id = 0;
        var why = WhyNotTogether(units);
        if (why != null) return why;
        if (string.IsNullOrWhiteSpace(name)) name = $"{GroupWord(units)} {Human.NextGroup}";
        id = Human.FormGroup(name, Enumerable.Empty<Unit>());
        units[0].Group = id;
        units[0].Joining = false;
        foreach (var u in units.Skip(1)) Enlist(u, id);
        return null;
    }

    /// <summary>Adds ships to a group. Ships elsewhere sail to join it.</summary>
    public string JoinGroup(int group, List<Unit> units)
    {
        if (!Human.GroupNames.ContainsKey(group) || Leader(group) == null) return "No such group.";
        var why = WhyNotTogether(units.Concat(Human.Afloat.Where(u => u.Group == group)));
        if (why != null) return why;
        foreach (var u in units.Where(u => u.Group != group)) Enlist(u, group);
        return null;
    }

    /// <summary>Moves every ship of one group into another, which keeps its name.</summary>
    public string MergeGroups(int from, int into)
    {
        if (from == into) return "A group cannot merge into itself.";
        var units = Human.Afloat.Where(u => u.Group == from).ToList();
        if (units.Count == 0) return "No such group.";
        return JoinGroup(into, units);
    }

    /// <summary>Takes ships out of their groups into a new one of their own, holding where they are. One ship's group takes
    /// its name.</summary>
    public string Detach(List<Unit> units, out int id)
    {
        id = 0;
        var why = WhyNotTogether(units);
        if (why != null) return why;
        foreach (var u in units) Hold(u);
        return FormGroup(units, units.Count == 1 ? units[0].Name : null, out id);
    }

    /// <summary>Ends a group. Its ships hold where they are, unassigned.</summary>
    public string Disband(int group)
    {
        var units = Human.Afloat.Where(u => u.Group == group).ToList();
        if (units.Count == 0) return "No such group.";
        foreach (var u in units)
        {
            u.Group = 0;
            Hold(u);
        }
        return null;
    }

    // ---------- Movement orders ----------

    /// <summary>A ship stops where it is, dropping its route, patrol and joining.</summary>
    public string Hold(Unit u)
    {
        if (!Groupable(u)) return $"{u.Name} is not a ship.";
        u.Route.Clear();
        u.PatrolZone = 0;
        u.PatrolSince = -1;
        u.Joining = false;
        u.Refuelling = false;
        u.Destination = u.Station = u.Zone;
        bool placed = AtWar && u.Zone != Theatre.Passage && u.PlacedIn == u.Zone;
        (u.GoX, u.GoY) = placed ? (u.X, u.Y) : (double.NaN, double.NaN);
        return null;
    }

    /// <summary>A ship sails for the nearest port that can mend it: home for heavy damage, else the nearest friendly port.</summary>
    public string ReturnToBase(Unit u)
    {
        if (!Groupable(u)) return $"{u.Name} is not a ship.";
        int port = u.Damage > u.HitPoints * Tuning.LightDamageShare ? HomePort(SideOf(u)) : NearestPort(SideOf(u), u.Zone);
        u.Route.Clear();
        u.PatrolZone = 0;
        u.Joining = false;
        u.Destination = u.Station = port;
        (u.GoX, u.GoY) = (double.NaN, double.NaN);
        if (Phase == Phase.Peace) u.Zone = port;
        return null;
    }

    /// <summary>Adds a stop to a ship's route, after its destination and any stops already given. A ship with nowhere to go
    /// sails for it at once.</summary>
    public string AddStop(Unit u, int zone, double x, double y)
    {
        if (zone < 0 || zone >= Theatre.Zones.Length || !Theatre.IsSea(zone)) return "No such zone.";
        if (!Groupable(u)) return $"{u.Name} is not a ship.";
        bool idle = u.Route.Count == 0 && u.Destination == u.Zone && !u.Joining;
        if (idle || Phase == Phase.Peace)
        {
            Station(u, zone, x, y);
            return null;
        }
        u.PatrolZone = 0;
        u.Route.Add((zone, x, y));
        return null;
    }

    /// <summary>A ship that has reached its destination takes the next stop of its route.</summary>
    void NextStop(Unit u)
    {
        if (u.Route.Count == 0) return;
        var (zone, x, y) = u.Route[0];
        u.Route.RemoveAt(0);
        u.Destination = u.Station = zone;
        (u.GoX, u.GoY) = (x, y);
    }

    /// <summary>Each hour, ships joining a group follow its leader, and take up its orders once in its area.</summary>
    void JoinOrders()
    {
        foreach (var u in Human.Afloat.Where(u => u.Joining).ToList())
        {
            var lead = Leader(u.Group);
            if (u.Group == 0 || lead == null || lead == u) { u.Joining = false; continue; }
            if (Theatre.Nav() != null)
            {
                // On a real map it sails to the leader itself, and has joined within JoinedNm of it.
                double km = Math.Sqrt((u.X - lead.X) * (u.X - lead.X) + (u.Y - lead.Y) * (u.Y - lead.Y));
                if (km <= Tuning.JoinedNm * Tuning.KmPerNauticalMile) FollowLeader(u, lead);
                else if (!u.Refuelling)
                {
                    u.Destination = u.Station = lead.Zone;
                    (u.GoX, u.GoY) = (lead.X, lead.Y);
                }
            }
            else if (u.Zone == lead.Zone) FollowLeader(u, lead);
            else if (!u.Refuelling) u.Destination = u.Station = lead.Zone;
        }
    }

    // ---------- Patrol zones ----------

    /// <summary>A side's patrol zone by its number: the human's, unless another side is named. Each side numbers its own.</summary>
    public PatrolZone ZoneById(int id, Side side = null) => (side ?? Human).PatrolZones.FirstOrDefault(z => z.Id == id);

    /// <summary>The name Sea Power gives a new zone of a type.</summary>
    static string ZoneName(ZoneType type, int n) => type switch
    {
        ZoneType.CombatAirPatrol => $"CAP Zone {n}",
        ZoneType.MaritimePatrol => $"Patrol Zone {n}",
        ZoneType.AntiSurface => $"ASuW Zone {n}",
        _ => $"Minefield {n}",
    };

    /// <summary>Why a zone of this type cannot cover these areas, or null.</summary>
    string WhyNotSectors(ZoneType type, List<int> sectors)
    {
        if (sectors.Any(s => s < 0 || s >= Theatre.Zones.Length || !Theatre.IsSea(s))) return "No such zone.";
        if (type == ZoneType.Minefield && sectors.Any(s => !CanMine(s))) return "Some of those areas are too deep for moored mines, or are ports.";
        return null;
    }

    /// <summary>Makes a patrol zone over some areas. Returns why not, or null, with its number.</summary>
    public string NewZone(ZoneType type, List<int> sectors, string name, out int id, Side side = null)
    {
        id = 0;
        var owner = side ?? Human;
        var why = WhyNotSectors(type, sectors);
        if (why == null && type == ZoneType.Minefield) return NewMinefield(owner, SquareIn(sectors[0]), name, out id, sectors.Distinct().ToList());
        if (why != null) return why;
        var z = new PatrolZone { Id = owner.NextPatrolZone++, Type = type, Sectors = sectors.Distinct().ToList() };
        z.Name = string.IsNullOrWhiteSpace(name) ? ZoneName(type, z.Id) : name;
        owner.PatrolZones.Add(z);
        id = z.Id;
        return null;
    }

    /// <summary>Gives a zone new areas.</summary>
    public string SetZoneSectors(int id, List<int> sectors)
    {
        var z = ZoneById(id);
        if (z == null) return "No such patrol zone.";
        if (z.Type == ZoneType.Minefield) return "A minefield cannot be moved. Mark a new one.";
        var why = WhyNotSectors(z.Type, sectors);
        if (why != null) return why;
        z.Sectors = sectors.Distinct().ToList();
        foreach (var u in Human.Afloat.Where(u => u.PatrolZone == id)) u.PatrolLeg = 0;
        return null;
    }

    /// <summary>Sets the task force a combat air patrol follows, or 0 for none.</summary>
    public string SetZoneParent(int id, int group)
    {
        var z = ZoneById(id);
        if (z == null) return "No such patrol zone.";
        if (z.Type != ZoneType.CombatAirPatrol) return "Only a combat air patrol can follow a task force.";
        if (group != 0 && Leader(group) == null) return "No such group.";
        z.Parent = group;
        return null;
    }

    /// <summary>Deletes a zone. Its aircraft become idle and its ships hold where they are.</summary>
    public string DeleteZone(int id)
    {
        var z = ZoneById(id);
        if (z == null) return "No such patrol zone.";
        foreach (var u in Human.Afloat.Where(u => u.PatrolZone == id).ToList())
        {
            if (u.Item.IsAircraft) u.PatrolZone = 0;
            else Hold(u);
        }
        Human.PatrolZones.Remove(z);
        return null;
    }

    /// <summary>The areas a zone covers now: a following combat air patrol covers its task force's area.</summary>
    public List<int> SectorsOf(PatrolZone z)
    {
        if (z.Type == ZoneType.CombatAirPatrol && z.Parent > 0)
        {
            var lead = Leader(z.Parent);
            return lead != null && Theatre.IsSea(lead.Zone) && lead.Zone != Theatre.Passage ? new List<int> { lead.Zone } : new List<int>();
        }
        return z.Sectors.Where(s => Theatre.IsSea(s)).ToList();
    }

    /// <summary>Assigns a ship or aircraft to a patrol zone, if its type suits the zone.</summary>
    public string Assign(Unit u, int id)
    {
        var z = ZoneById(id, SideOf(u));
        if (z == null) return "No such patrol zone.";
        if (u.Item.IsAircraft)
        {
            bool fits = z.Type switch
            {
                ZoneType.CombatAirPatrol => u.Item.IsAircraft && u.Item.LoadOf(WeaponClass.AntiAir) > 0,
                ZoneType.MaritimePatrol => Searcher(u),
                ZoneType.AntiSurface => AttacksShips(u) || u.Item.LoadOf(WeaponClass.AntiAir) > 0,
                _ => false,
            };
            if (!fits) return $"Can not assign {u.Name} to {z.Name}. Type mismatch.";
            var sectors = SectorsOf(z);
            if (sectors.Count > 0 && !sectors.Any(s => Reaches(SideOf(u), u, s))) return $"{z.Name} is beyond {u.Name}'s reach from its bases.";
            u.PatrolZone = id;
            u.AirStaff = false;
            return null;
        }
        if (!Groupable(u)) return $"Can not assign {u.Name} to {z.Name}. Type mismatch.";
        if (z.Type == ZoneType.CombatAirPatrol) return $"Can not assign {u.Name} to {z.Name}. Only aircraft fly a combat air patrol.";
        if (z.Type == ZoneType.Minefield && u.Item.MineLoad <= 0) return $"Can not assign {u.Name} to {z.Name}. It cannot lay mines.";
        u.Route.Clear();
        u.PatrolZone = id;
        u.MineTarget = -1;
        if (z.Type == ZoneType.Minefield) return null;
        u.PatrolSince = -1;
        u.PatrolLeg = z.Sectors.Count == 0 ? 0 : z.Sectors.Select((s, i) => (s, i)).OrderBy(p => Theatre.Steps(u.Zone, p.s)).First().i;
        if (Phase == Phase.Peace && z.Sectors.Count > 0)
        {
            u.Zone = u.Destination = u.Station = z.Sectors[u.PatrolLeg];
            (u.GoX, u.GoY) = (double.NaN, double.NaN);
        }
        return null;
    }

    /// <summary>Hands an aircraft to the Air Staff, which chooses its missions.</summary>
    public string HandToAirStaff(Unit u)
    {
        if (!u.Item.IsAircraft) return $"{u.Name} is not an aircraft.";
        u.PatrolZone = 0;
        u.AirStaff = true;
        return null;
    }

    /// <summary>Stands an aircraft down: no patrol zone, not the Air Staff's. It stays on the ground.</summary>
    public string StandDown(Unit u)
    {
        if (!u.Item.IsAircraft) return $"{u.Name} is not an aircraft.";
        u.PatrolZone = 0;
        u.AirStaff = false;
        return null;
    }

    /// <summary>Whether an aircraft of the player's has no orders: on the ground, in no patrol zone, not the Air Staff's.</summary>
    public static bool Idle(Unit u) => u.Item.IsAircraft && u.PatrolZone == 0 && !u.AirStaff;

    /// <summary>
    /// Each hour, ships assigned to a patrol or anti-surface zone sail to its areas in turn, staying in each for
    /// PatrolDwellMinutes. A group follows its leader's turn. Ships refuelling, joining or on a passage wait.
    /// </summary>
    void PatrolOrders()
    {
        foreach (var side in new[] { Player, Neighbour })
        foreach (var z in side.PatrolZones.Where(z => (z.Type == ZoneType.MaritimePatrol || z.Type == ZoneType.AntiSurface) && z.Sectors.Count > 0))
        {
            var ships = side.Afloat.Where(u => u.PatrolZone == z.Id && Groupable(u) && !u.Refuelling && !u.Joining
                                                 && u.Zone != Theatre.Passage && u.Crew != Crew.None && !u.InRefit).ToList();
            foreach (var set in ships.GroupBy(u => u.Group > 0 ? u.Group : -u.Id))
            {
                var lead = set.OrderBy(u => u.Id).First();
                lead.PatrolLeg = Math.Clamp(lead.PatrolLeg, 0, z.Sectors.Count - 1);
                int target = z.Sectors[lead.PatrolLeg];
                if (lead.Zone == target)
                {
                    if (lead.PatrolSince < 0) lead.PatrolSince = WarMinute;
                    else if (z.Sectors.Count > 1 && WarMinute - lead.PatrolSince >= Tuning.PatrolDwellMinutes)
                    {
                        lead.PatrolLeg = (lead.PatrolLeg + 1) % z.Sectors.Count;
                        lead.PatrolSince = -1;
                        target = z.Sectors[lead.PatrolLeg];
                    }
                }
                foreach (var u in set)
                {
                    if (u != lead) (u.PatrolLeg, u.PatrolSince) = (lead.PatrolLeg, lead.PatrolSince);
                    if (u.Destination == target) continue;
                    u.Destination = u.Station = target;
                    (u.GoX, u.GoY) = (double.NaN, double.NaN);
                }
            }
        }
    }

    /// <summary>
    /// The player's aircraft assigned to patrol zones fly their zone's mission when ready:
    /// <list type="bullet">
    /// <item>Combat air patrol: fighters go to the zone's areas no guard is over now, shared evenly.</item>
    /// <item>Maritime patrol: each searcher goes to an area of the zone no other patrol's radar covers.</item>
    /// <item>Anti-surface: strike aircraft attack the area of the zone with the most valuable ships seen, with the zone's
    /// fighters as escorts. With nothing seen, they wait.</item>
    /// </list>
    /// Aircraft with nothing to do wait on the ground, in reserve.
    /// </summary>
    void ZoneFlights(Side side, List<Unit> grounded)
    {
        foreach (var z in side.PatrolZones)
        {
            var planes = grounded.Where(u => u.PatrolZone == z.Id && u.Flight == null).ToList();
            if (planes.Count == 0) continue;
            var sectors = SectorsOf(z);
            if (sectors.Count == 0) continue;
            switch (z.Type)
            {
                case ZoneType.CombatAirPatrol:
                {
                    var open = sectors.Where(s => !Flights.Any(f => f.Side == side && f.Mission == Mission.Guard && f.Station == s && !f.Homeward)).ToList();
                    if (open.Count == 0) break;
                    int each = (planes.Count + open.Count - 1) / open.Count;
                    foreach (int s in open)
                    {
                        var take = planes.Where(u => u.Flight == null && Reaches(side, u, s)).Take(each).ToList();
                        if (take.Count > 0) Launch(side, Mission.Guard, s, take);
                    }
                    break;
                }
                case ZoneType.MaritimePatrol:
                    foreach (var plane in planes)
                    {
                        int s = SearchIn(side, plane, sectors);
                        if (s >= 0) Launch(side, Mission.Patrol, s, new List<Unit> { plane });
                    }
                    break;
                case ZoneType.AntiSurface:
                {
                    var strikers = planes.Where(u => AttacksShips(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
                    if (strikers.Count == 0) break;
                    int best = -1;
                    double bestValue = 0;
                    foreach (int s in sectors)
                    {
                        if (!MayAttack(side, s) || Flights.Any(f => f.Side == side && f.Mission == Mission.Strike && f.Target == s && !f.Homeward)) continue;
                        double value = Worth(side, s);
                        if (value > bestValue && strikers.Any(u => Reaches(side, u, s))) { best = s; bestValue = value; }
                    }
                    if (best < 0) break;
                    Launch(side, Mission.Strike, best, planes.Where(u => (strikers.Contains(u) || AirFighter(u)) && Reaches(side, u, best)).ToList());
                    break;
                }
            }
        }
    }

    /// <summary>The first of some areas that a patrol reaches and no other patrol of its side covers with its radar, or -1.</summary>
    int SearchIn(Side side, Unit plane, IEnumerable<int> order)
    {
        var covered = Flights.Where(f => f.Side == side && f.Mission == Mission.Patrol && !f.Homeward && f.Planes.Count > 0)
            .Select(f => (station: f.Station, reach: f.Planes.Max(Reach))).ToList();
        foreach (int z in order)
            if (!covered.Any(c => Theatre.DistanceKm(c.station, z) <= c.reach) && Reaches(side, plane, z)) return z;
        return -1;
    }

    // ---------- Strikes and recalls ----------

    /// <summary>Sends the ready aircraft among these on a strike on an area now, with any fighters among them as escorts.
    /// Returns why not, or null, with the number sent.</summary>
    public string StrikeNow(List<Unit> planes, int zone, out int sent)
    {
        sent = 0;
        if (Phase != Phase.War) return "Strikes fly only in war.";
        if (zone < 0 || zone >= Theatre.Zones.Length || !Theatre.IsSea(zone)) return "No such zone.";
        if (!MayAttack(Human, zone)) return "Your rules of engagement do not allow attacks there.";
        var ready = Grounded(Human).Where(planes.Contains).Where(u => Reaches(Human, u, zone)).ToList();
        var strikers = ready.Where(u => AttacksShips(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        if (strikers.Count == 0) return "None of those aircraft is ready, armed against ships and in reach.";
        var go = ready.Where(u => strikers.Contains(u) || AirFighter(u)).ToList();
        Launch(Human, Mission.Strike, zone, go);
        sent = go.Count;
        return null;
    }

    /// <summary>What a strike now on a sector would be: the aircraft ready, those of them in reach, the distance from the
    /// nearest base in km, and the hours out at the slowest aircraft's cruising speed. For a preview; it changes nothing.</summary>
    public (int ready, int inReach, double km, double hours) StrikePreview(List<Unit> planes, int zone)
    {
        var ready = Grounded(Human).Where(planes.Contains).ToList();
        var reach = ready.Where(u => Reaches(Human, u, zone)).ToList();
        var pool = reach.Count > 0 ? reach : planes;
        if (pool.Count == 0) return (0, 0, double.NaN, double.NaN);
        double km = pool.Max(u => AirBases(Human, u).Select(b => Theatre.DistanceKm(b, zone)).DefaultIfEmpty(double.NaN).Min());
        double knots = pool.Min(u => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots);
        return (ready.Count, reach.Count, km, km / (knots * Tuning.KmPerNauticalMile));
    }

    /// <summary>The points a ship would sail through if a stop in an area were added after its route: for a preview.</summary>
    public List<(double x, double y)> PathWithStop(Unit u, int zone, double x = double.NaN, double y = double.NaN)
    {
        bool idle = u.Route.Count == 0 && u.Destination == u.Zone && !u.Joining;
        if (idle || Phase == Phase.Peace) return double.IsNaN(x) ? PathTo(u, zone) : PathToPoint(u, x, y);
        var path = PathOf(u);
        int from = u.Route.Count > 0 ? u.Route[^1].zone : u.Destination;
        var (fx, fy) = path.Count > 0 ? path[^1] : (u.X, u.Y);
        path.AddRange(PathBetween(from, fx, fy, zone, x, y));
        return path;
    }

    /// <summary>Turns a flight for home.</summary>
    public string Recall(int flight)
    {
        var f = Flights.FirstOrDefault(x => x.Id == flight && x.Side == Human);
        if (f == null) return "No such flight.";
        f.OnStation = false;
        f.Homeward = true;
        return null;
    }

    // ---------- Cancelling a purchase ----------

    /// <summary>
    /// Cancels a new ship or other item on order. What was paid beyond the work done comes back. A second-hand ship cannot be
    /// cancelled: it has been paid for or is on credit.
    /// </summary>
    public string CancelOrder(Order order, out double refund)
    {
        refund = 0;
        if (!Human.Orders.Contains(order)) return "No such order.";
        if (order.UsedAgeYears >= 0) return "A second-hand ship cannot be cancelled.";
        double done = 1 - Math.Clamp((double)order.MonthsLeft / Math.Max(1, order.Item.BuildMonths), 0, 1);
        refund = Math.Max(0, order.Paid - order.Price * done);
        Human.Orders.Remove(order);
        Human.Treasury += refund;
        Human.SpentOnUnits -= refund;
        return null;
    }
}
