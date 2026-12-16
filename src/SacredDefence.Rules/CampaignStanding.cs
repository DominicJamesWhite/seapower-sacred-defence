using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What a force does in a time jump once its own orders are done.</summary>
public enum StandingTask
{
    /// <summary>Stay where it is.</summary>
    Hold,
    /// <summary>Sail round a point.</summary>
    Patrol,
    /// <summary>Stay with another ship.</summary>
    Escort,
    /// <summary>Go home and stay there.</summary>
    Port,
    /// <summary>Patrol a station on the line from one of the human's sites to the enemy's nearest base.</summary>
    Cover,
}

/// <summary>A force's standing orders: ships that share one sheet are one force.</summary>
public class StandingOrders
{
    public StandingTask Task;
    /// <summary>For a patrol: its middle and radius, in km on the theatre's map. For cover: its station, and the square
    /// it patrols round it.</summary>
    public double X, Y, RadiusKm;
    /// <summary>For cover: the site's id, and the station's distance from it in km.</summary>
    public int SiteId;
    public double CoverKm;
    /// <summary>For an escort: the ships of the force it stays with, the one it follows first. It follows the next when that
    /// one is lost.</summary>
    public List<int> Escorted = new List<int>();
    /// <summary>The force goes home when any of its ships falls to one of these shares: of its fuel, of its strength, or of
    /// its weapons. 0 for never, NaN for the fleet's own limit.</summary>
    public double FuelLimit = double.NaN, StrengthLimit = double.NaN, WeaponsLimit = double.NaN;

    /// <summary>Whether the force is on its way home, or in port making good, because of a limit.</summary>
    public bool GoingHome;
    /// <summary>The corner of the patrol it is making for.</summary>
    public int Leg;

    /// <summary>A sheet of its own with the same orders. The list of ships escorted is never changed, so both may share it.</summary>
    public StandingOrders Copy() => (StandingOrders)MemberwiseClone();
}

/// <summary>How a force's standing orders stand.</summary>
public class StandingState
{
    /// <summary>Whether they cannot be carried out: the ships escorted are lost, or the patrol is out of reach.</summary>
    public bool Failed;
    /// <summary>The ship escorted, lost or not.</summary>
    public Unit Charge;
    /// <summary>The days the force can stay on patrol before fuel sends it home. NaN if fuel does not limit it.</summary>
    public double Days = double.NaN;
    /// <summary>Where fuel turns the force back before it reaches its patrol, if it does.</summary>
    public (double x, double y)? TurnsBack;
}

/// <summary>What happened in a time jump.</summary>
public enum JumpEventKind
{
    /// <summary>The force began to follow its standing orders, its own orders done.</summary>
    TookOver,
    /// <summary>The force turned for home at a limit.</summary>
    FuelLimit, StrengthLimit, WeaponsLimit,
    /// <summary>The force is made good, and sails again.</summary>
    Sailed,
    /// <summary>A ship went home for fuel on the rules' own reserve, with no sheet or below its sheet's limit.</summary>
    FuelReserve,
    /// <summary>A ship was damaged, or lost.</summary>
    Hit, Lost,
    /// <summary>A ship joined the fleet, or went into refit or came out.</summary>
    Arrived, RefitStarted, RefitEnded,
    /// <summary>The warning level changed.</summary>
    Warning,
    /// <summary>The war began, stopped or ended.</summary>
    Phase,
    /// <summary>A site lost health: its id is in Site, its health after in Value.</summary>
    SiteHit,
    /// <summary>Intelligence warned of a raid on a site: the warning is in WarningId, the site in Site, and the hours from
    /// then to the window's start and end in Value and Limit.</summary>
    SiteWarning,
    /// <summary>One of the human's sites was mended to whole health.</summary>
    SiteRepaired,
}

/// <summary>Something that happened in a time jump, as figures for the display.</summary>
public class JumpEvent
{
    public JumpEventKind Kind;
    /// <summary>When, and how many minutes after the jump began.</summary>
    public DateTime When;
    public int Minute;
    /// <summary>The ships it happened to, by number, and where.</summary>
    public List<int> Units = new List<int>();
    public double X, Y;
    /// <summary>The figure and what it was measured against, such as 28% of fuel against a limit of 30%. NaN for none.</summary>
    public double Value = double.NaN, Limit = double.NaN;
    /// <summary>For a change: what it was and what it became.</summary>
    public string Was, Became;
    /// <summary>For an event at a site: its id, and for a warning, the warning's id. 0 for none.</summary>
    public int Site, WarningId;
}

/// <summary>Why a time jump ended.</summary>
public enum JumpStop
{
    Done, Hit, Contact, AirContact, Phase, SeaTask,
    /// <summary>Intelligence warned of a raid on one of the human's sites.</summary>
    Warning,
    /// <summary>One of the human's sites lost health.</summary>
    SiteHit,
    /// <summary>One of the human's ships came within reach of an open enemy site.</summary>
    InReach,
}

/// <summary>How a ship stood as a jump began or ended.</summary>
public struct ShipState
{
    public double X, Y, Fuel, Strength, Weapons;
    public bool InPort, InRefit;
}

/// <summary>A time jump, as figures for the display.</summary>
public class JumpReport
{
    public DateTime From, To;
    public int AskedMinutes, Minutes;
    public JumpStop Stop;
    /// <summary>What ended it: the ship hit, or the enemy unit seen, if any, and where.</summary>
    public Unit StopUnit;
    public double StopX = double.NaN, StopY = double.NaN;
    /// <summary>Short location or unit label for stops without a StopUnit/StopSite (e.g. AirContact, SeaTask).</summary>
    public string StopLabel;
    public double TreasuryBefore, TreasuryAfter;
    /// <summary>The human side's own standing at home as the jump began and ended, from 0 to 1: the attacker's will to
    /// fight when the human attacks, the government's support when it defends.</summary>
    public double HomeBefore, HomeAfter;
    /// <summary>For a stop at a site: the site, and the warning if one ended it.</summary>
    public Site StopSite;
    public SiteWarning StopWarning;
    /// <summary>Each site's health as the jump began and ended, by id, both sides', as the human sees it: the computer's
    /// sites by its intelligence's best guess (Campaign.HealthSeen).</summary>
    public Dictionary<int, double> SiteHealthBefore = new Dictionary<int, double>(), SiteHealthAfter = new Dictionary<int, double>();
    /// <summary>The share of its sites' income the human's sites brought in as the jump began and ended.</summary>
    public double IncomeShareBefore, IncomeShareAfter;
    /// <summary>Where each ship went, every few km and where it stopped, by number, with minutes since the jump began.</summary>
    public Dictionary<int, List<(double x, double y, int minute)>> Tracks = new Dictionary<int, List<(double x, double y, int minute)>>();
    public List<JumpEvent> Events = new List<JumpEvent>();
    public Dictionary<int, ShipState> Before = new Dictionary<int, ShipState>(), After = new Dictionary<int, ShipState>();
}

/// <summary>
/// Standing orders: what the human's forces do in a time jump, when the human is away. A force follows its sheet only:
/// <list type="bullet">
/// <item>The human's own orders come first. The sheet takes over once a ship reaches the end of its waypoints.</item>
/// <item>At a limit for fuel, strength or weapons, the whole force goes home, makes good, and sails again.</item>
/// <item>It never fights. A new contact or a hit ends the jump, and the human takes over: see Jump.</item>
/// </list>
/// Nothing here is drawn at random.
/// </summary>
public partial class Campaign
{
    /// <summary>Ships still carrying out the human's own orders in this jump, and those the sheets have taken over.</summary>
    readonly HashSet<Unit> ownOrders = new HashSet<Unit>(), onSheet = new HashSet<Unit>();

    /// <summary>Minutes since the jump began.</summary>
    int jumpMinute;

    /// <summary>The limits at which the human's forces go home, as shares, for each force without one of its own.</summary>
    public double FleetFuelLimit { get; private set; } = 0.3;
    public double FleetStrengthLimit { get; private set; } = 0.75;
    public double FleetWeaponsLimit { get; private set; } = 0.25;

    /// <summary>A force's limits: its own, or the fleet's.</summary>
    public (double fuel, double strength, double weapons) LimitsOf(StandingOrders o) =>
        (o == null || double.IsNaN(o.FuelLimit) ? FleetFuelLimit : o.FuelLimit,
         o == null || double.IsNaN(o.StrengthLimit) ? FleetStrengthLimit : o.StrengthLimit,
         o == null || double.IsNaN(o.WeaponsLimit) ? FleetWeaponsLimit : o.WeaponsLimit);

    /// <summary>The last time jump, or null before the first.</summary>
    public JumpReport LastJump { get; private set; }

    /// <summary>The human's ships the computer gave new standing orders while watched (Spectate), not yet taken by the mod.</summary>
    readonly List<Unit> resheeted = new List<Unit>();

    internal void Resheeted(IEnumerable<Unit> ships) => resheeted.AddRange(ships);

    /// <summary>The ids of the human's ships the computer gave new standing orders since the last call, so the tactical view
    /// can have them follow at once.</summary>
    public List<int> TakeResheeted()
    {
        var ids = resheeted.Where(u => !u.Sunk).Select(u => u.Id).Distinct().ToList();
        resheeted.Clear();
        return ids;
    }

    /// <summary>Whether the sheets steered a ship in the last jump, so its waypoints from before it no longer hold.</summary>
    public bool OnSheet(Unit u) => onSheet.Contains(u);

    /// <summary>The ships of a force: those sharing a ship's sheet, or the ship alone.</summary>
    public List<Unit> ForceOf(Unit u) =>
        u.Standing == null ? new List<Unit> { u } : Human.Afloat.Where(v => v.Standing == u.Standing).OrderBy(v => v.Id).ToList();

    /// <summary>Gives ships one sheet between them, with a task. They keep the first one's limits. Returns why not, or null.</summary>
    public string GiveStanding(List<Unit> units, StandingTask task, double x = 0, double y = 0, double radiusKm = 0, List<Unit> escort = null)
    {
        if (units.Count == 0 || units.Any(u => !Groupable(u) || !Human.Units.Contains(u))) return "Only ships and submarines.";
        if (task == StandingTask.Escort && (escort == null || escort.Count == 0 || escort.Any(u => units.Contains(u) || !Groupable(u)))) return "No such ship.";
        if (task == StandingTask.Patrol && Theatre.Nav() is Navigation nav && !nav.IsSea(x, y)) return "Not at sea.";
        var o = units[0].Standing?.Copy() ?? new StandingOrders();
        (o.Task, o.X, o.Y, o.RadiusKm, o.GoingHome, o.Leg) = (task, x, y, radiusKm, false, 0);
        o.Escorted = escort?.Select(u => u.Id).ToList() ?? new List<int>();
        foreach (var u in units) u.Standing = o;
        return null;
    }

    /// <summary>
    /// Gives ships one sheet to cover one of the human's sites: a patrol of Tuning.CoverRadiusKm round a station on the line
    /// from the site to the enemy's nearest base, at a distance in km. With no distance, CoverKmOf: a picket whose anti-air
    /// missiles still reach over the site, so raids pass it on the way in. It patrols as Patrol does, with the same limits.
    /// Returns why not, or null.
    /// </summary>
    public string GiveCover(List<Unit> units, int siteId, double km = double.NaN)
    {
        var s = SiteById(siteId);
        if (s == null || s.Owner != Human) return "Not one of your sites.";
        if (double.IsNaN(km) || km <= 0) km = CoverKmOf(units);
        if (CoverStation(s, km) is not (double x, double y)) return "No station at sea.";
        var why = GiveStanding(units, StandingTask.Patrol, x, y, Tuning.CoverRadiusKm);
        if (why != null) return why;
        var o = units[0].Standing;
        (o.Task, o.SiteId, o.CoverKm) = (StandingTask.Cover, s.Id, km);
        return null;
    }

    /// <summary>How far from a site a force covers it with no distance given: Tuning.CoverReachShare of its longest anti-air
    /// missile range, or Tuning.CoverRadiusKm with no anti-air missiles.</summary>
    public static double CoverKmOf(IEnumerable<Unit> units)
    {
        double reach = units.Select(u => u.Item.LoadOf(WeaponClass.AntiAir) > 0 ? u.Item.RangeOf(WeaponClass.AntiAir) : 0).DefaultIfEmpty(0).Max();
        return reach <= 0 ? Tuning.CoverRadiusKm : reach * Tuning.CoverReachShare;
    }

    /// <summary>The enemy's base nearest a site: its home port, or one of its airbases.</summary>
    (double x, double y) EnemyBaseNear(Site s)
    {
        var enemy = Enemy(s.Owner);
        var bases = new List<(double x, double y)> { Theatre.Middle(HomePort(enemy)) };
        bases.AddRange(enemy.Afloat.Where(u => u.Item.IsAirbase && Theatre.IsSea(u.Zone)).Select(u => (u.X, u.Y)));
        return bases.OrderBy(b => (b.x - s.X) * (b.x - s.X) + (b.y - s.Y) * (b.y - s.Y)).First();
    }

    /// <summary>
    /// Where a force covering a site stands: on the line from the site to the enemy's nearest base, a distance from the
    /// site, but no further than the base. If that point is on land, the nearest point at sea along the line, towards the
    /// site first, then beyond. Null if the line never crosses the sea.
    /// </summary>
    public (double x, double y)? CoverStation(Site s, double km)
    {
        var (bx, by) = EnemyBaseNear(s);
        double dx = bx - s.X, dy = by - s.Y, length = Math.Sqrt(dx * dx + dy * dy);
        if (length < 1e-6) return null;
        (dx, dy) = (dx / length, dy / length);
        double want = Math.Min(km, length);
        var nav = Theatre.Nav();
        bool Sea(double t) => nav == null || nav.IsSea(s.X + dx * t, s.Y + dy * t);
        for (double back = 0; back <= length; back += 1)
        {
            foreach (double t in new[] { want - back, want + back })
                if (t >= 0 && t <= length && Sea(t)) return (s.X + dx * t, s.Y + dy * t);
        }
        return null;
    }

    /// <summary>Sets the limits at which a force goes home, as shares from 0 to 1, 0 for never, NaN for the fleet's.</summary>
    public string LimitStanding(List<Unit> units, double fuel, double strength, double weapons)
    {
        if (units.Count == 0 || units.Any(u => !Groupable(u) || !Human.Units.Contains(u))) return "Only ships and submarines.";
        var o = units[0].Standing?.Copy() ?? new StandingOrders();
        (o.FuelLimit, o.StrengthLimit, o.WeaponsLimit) = (Math.Clamp(fuel, 0, 1), Math.Clamp(strength, 0, 1), Math.Clamp(weapons, 0, 1));
        foreach (var u in units) u.Standing = o;
        return null;
    }

    /// <summary>Sets the limits at which every force without limits of its own goes home.</summary>
    public void LimitFleet(double fuel, double strength, double weapons) =>
        (FleetFuelLimit, FleetStrengthLimit, FleetWeaponsLimit) = (Math.Clamp(fuel, 0, 1), Math.Clamp(strength, 0, 1), Math.Clamp(weapons, 0, 1));

    /// <summary>The ship an escort stays with: the first of those it escorts still afloat, or null.</summary>
    Unit ChargeOf(StandingOrders o) => o.Escorted.Select(id => Human.Afloat.FirstOrDefault(u => u.Id == id)).FirstOrDefault(u => u != null);

    /// <summary>How a force's standing orders stand: those of its first ship. The fuel is counted at the force's cruising
    /// speed by the shortest way. The ships' waypoints in the game are not counted.</summary>
    public StandingState StateOf(List<Unit> ships)
    {
        var s = new StandingState();
        var o = ships.Count == 0 ? null : ships[0].Standing;
        if (o?.Task == StandingTask.Escort)
        {
            s.Charge = ChargeOf(o);
            s.Failed = s.Charge == null;
            s.Charge ??= Human.Units.FirstOrDefault(u => o.Escorted.Contains(u.Id));
        }
        var sailing = ships.Where(u => u.Crew != Crew.None && !u.InRefit && u.Zone != Theatre.Passage).ToList();
        if (o?.Task is not (StandingTask.Patrol or StandingTask.Cover) || sailing.Count == 0 || Theatre.Nav() is not Navigation nav) return s;
        double knots = sailing.Min(OwnKnots), kmAnHour = knots * Tuning.KmPerNauticalMile;
        double limit = LimitsOf(o).fuel;
        foreach (var u in sailing)
        {
            double share = FuelShare(u);
            if (double.IsNaN(share)) continue;
            var port = Theatre.Middle(NearestPort(Human, Theatre.AreaAt(o.X, o.Y)));
            var from = (x: u.X, y: u.Y);
            // One in port, or going home, fills up first.
            if (o.GoingHome || u.Refuelling) (from, share) = (Theatre.Middle(NearestPort(Human, u.Zone)), 1);
            else if (InPort(Human, u)) share = 1;
            double hours = u.Item.EnduranceDays * 24 * (share - limit);
            if (Fuel.Burns(u.Item))
            {
                double reserve = Tuning.FuelReserveShare + Fuel.ShareAnHour(u.Item, knots) * nav.KmBySea(o.X, o.Y, port.Item1, port.Item2) / kmAnHour;
                hours = Fuel.Hours(u.Item, share - Math.Max(limit, reserve), knots);
            }
            hours = Math.Max(0, hours);
            double days = (hours - nav.KmBySea(from.x, from.y, o.X, o.Y) / kmAnHour) / 24;
            if (days >= s.Days) continue;
            s.Days = Math.Max(0, days);
            s.Failed = days <= 0;
            s.TurnsBack = null;
            if (!s.Failed || double.IsInfinity(days)) continue;
            double km = hours * kmAnHour;
            var at = from;
            foreach (var (x, y) in nav.Path(from.x, from.y, o.X, o.Y))
            {
                double leg = Math.Sqrt((x - at.x) * (x - at.x) + (y - at.y) * (y - at.y));
                if (leg > km && leg > 0) { at = (at.x + (x - at.x) * km / leg, at.y + (y - at.y) * km / leg); break; }
                (at, km) = ((x, y), km - leg);
            }
            s.TurnsBack = at;
        }
        return s;
    }

    /// <summary>
    /// The human's formations as the game has them, each with its leader first. A formation becomes one group, under its
    /// leader's sheet. A ship in none is alone, with a sheet of its own.
    /// </summary>
    public void TakeFormations(List<List<int>> formations)
    {
        // Watched, the computer forms the human's ships up itself: FormWatched.
        if (Spectate && Scenario.TaskGroups) return;
        var byId = Human.Afloat.Where(Groupable).ToDictionary(u => u.Id);
        var sets = formations.Select(f => f.Where(byId.ContainsKey).Select(id => byId[id]).ToList()).Where(f => f.Count > 1).ToList();
        var grouped = new HashSet<Unit>(sets.SelectMany(f => f));
        foreach (var f in sets)
        {
            // The same ships in one group already: the group stays as it is.
            int id = f[0].Group;
            if (id == 0 || f.Any(u => u.Group != id) || Human.Afloat.Any(u => u.Group == id && !f.Contains(u)))
                Human.FormGroup($"{GroupWord(f)} {Human.NextGroup}", f);
            var sheet = f[0].Standing;
            if (sheet != null && Human.Afloat.Any(u => u.Standing == sheet && !f.Contains(u))) sheet = sheet.Copy();
            foreach (var u in f)
            {
                u.Joining = false;
                u.Standing = sheet;
            }
        }
        foreach (var u in byId.Values.Where(u => !grouped.Contains(u)))
        {
            u.Group = 0;
            u.Joining = false;
            if (u.Standing != null && Human.Afloat.Any(v => v != u && v.Standing == u.Standing)) u.Standing = u.Standing.Copy();
        }
    }

    /// <summary>The share of a ship's weapons left, by price; 1 for a ship with none.</summary>
    static double WeaponsLeft(Unit u) => u.FullRearmCost <= 0 ? 1 : 1 - u.RearmCost() / u.FullRearmCost;

    ShipState StateOf(Unit u) => new ShipState
    {
        X = u.X, Y = u.Y, Fuel = FuelShare(u), Strength = u.Strength, Weapons = WeaponsLeft(u), InPort = InPort(Human, u), InRefit = u.InRefit,
    };

    JumpEvent Note(JumpEventKind kind, IEnumerable<Unit> units, double value = double.NaN, double limit = double.NaN)
    {
        // Sheets followed in the tactical view, with the human there, are not part of a jump's report.
        if (followingLive || LastJump == null) return null;
        var list = units.ToList();
        var e = new JumpEvent { Kind = kind, When = Now, Minute = jumpMinute, Units = list.Select(u => u.Id).ToList(), Value = value, Limit = limit };
        if (list.Count > 0) (e.X, e.Y) = (list[0].X, list[0].Y);
        LastJump.Events.Add(e);
        return e;
    }

    /// <summary>The corners of a patrol: a square round its middle, each at sea and no long way round from it.</summary>
    List<(double x, double y)> PatrolCorners(StandingOrders o)
    {
        var all = new[] { (o.X, o.Y + o.RadiusKm), (o.X + o.RadiusKm, o.Y), (o.X, o.Y - o.RadiusKm), (o.X - o.RadiusKm, o.Y) };
        if (o.RadiusKm <= 0) return new List<(double, double)> { (o.X, o.Y) };
        var nav = Theatre.Nav();
        var corners = all.Where(p => nav == null || nav.IsSea(p.Item1, p.Item2) && nav.KmBySea(o.X, o.Y, p.Item1, p.Item2) <= 2 * o.RadiusKm).ToList();
        return corners.Count > 0 ? corners : new List<(double, double)> { (o.X, o.Y) };
    }

    static bool At(Unit u, double x, double y) => Math.Abs(u.X - x) + Math.Abs(u.Y - y) < 1;

    bool EndOfOrders(Unit u)
    {
        var (x, y) = Goal(u);
        return u.Route.Count == 0 && u.Zone == u.Destination && At(u, x, y);
    }

    void SailTo(Unit u, double x, double y)
    {
        u.Destination = u.Station = Theatre.AreaAt(x, y);
        (u.GoX, u.GoY) = (x, y);
        u.Route.Clear();
        u.PatrolZone = 0;
    }

    void SailHome(Unit u)
    {
        u.Destination = u.Station = NearestPort(Human, u.Zone);
        (u.GoX, u.GoY) = (double.NaN, double.NaN);
        u.Route.Clear();
        u.PatrolZone = 0;
    }

    bool followingLive;

    /// <summary>
    /// In the tactical view, the human's forces follow their sheets as soon as their own orders run out, as they do in a
    /// jump: each ship given has no waypoints left in the game, and is where it is given. A force follows its sheet once
    /// every ship of it in the tactical view is given. Returns the ships whose sheet sends them somewhere, to be given waypoints.
    /// </summary>
    public List<Unit> FollowLive(List<(int id, double x, double y)> idle)
    {
        var moved = new List<Unit>();
        if (played == null) return moved;
        var byId = played.Where(u => Human.Units.Contains(u)).ToDictionary(u => u.Id);
        var given = new HashSet<Unit>();
        foreach (var (id, x, y) in idle)
        {
            if (!byId.TryGetValue(id, out var u) || u.Sunk) continue;
            (u.X, u.Y) = (x, y);
            u.Zone = u.PlacedIn = Theatre.AreaAt(x, y);
            given.Add(u);
        }
        var forces = given.Where(u => u.Standing != null).Select(u => u.Standing).Distinct().ToList();
        ownOrders.Clear();
        followingLive = true;
        try
        {
            FollowStanding(force => force.Any(given.Contains) && force.Where(played.Contains).All(given.Contains));
        }
        finally { followingLive = false; }
        FormWatched();
        foreach (var u in given.Where(u => u.Standing != null && forces.Contains(u.Standing)))
            if (PathOf(u).Count > 0) moved.Add(u);
        return moved;
    }

    /// <summary>The human's forces follow their sheets, every hour of a jump in war and every step of one in peace.</summary>
    void FollowStanding()
    {
        FollowStanding(null);
        FormWatched();
    }

    void FollowStanding(Func<List<Unit>, bool> only)
    {
        foreach (var force in Human.Afloat.Where(u => u.Standing != null && u.Standing.Task != StandingTask.Hold && Groupable(u)).GroupBy(u => u.Standing).ToList())
        {
            if (only != null && !only(force.ToList())) continue;
            var o = force.Key;
            var ships = force.Where(u => u.Crew != Crew.None && !u.InRefit && u.ArrivesDay <= Today && u.Zone != Theatre.Passage && u.PatrolZone == 0 && u.MineTarget < 0).OrderBy(u => u.Id).ToList();
            if (ships.Count == 0) continue;
            // A ship the human ordered to stop stays stopped.
            int own = ownOrders.RemoveWhere(u => ships.Contains(u) && !(u.OrderedKnots < 0.5) && (u.Refuelling || EndOfOrders(u)));
            if (ships.Any(ownOrders.Contains)) continue;
            if (own > 0) Note(JumpEventKind.TookOver, ships);
            onSheet.UnionWith(ships);
            double knots = ships.Min(OwnKnots);
            // Submarines at their patrol go slowly, to hear and not be heard.
            if (o.Task == StandingTask.Patrol && !o.GoingHome && ships.All(u => u.Item.IsSubmarine && KmTo(u, o.X, o.Y) <= o.RadiusKm * 1.5 + 5))
                knots = Math.Min(knots, Tuning.SubPatrolKnots);
            foreach (var u in ships) u.OrderedKnots = knots;

            if (o.Task == StandingTask.Port)
            {
                foreach (var u in ships) SailHome(u);
                continue;
            }
            if (!o.GoingHome) o.GoingHome = AtLimit(o, ships);
            else if (ships.All(u => MadeGood(o, u)))
            {
                o.GoingHome = false;
                Note(JumpEventKind.Sailed, ships);
            }
            if (o.GoingHome)
            {
                foreach (var u in ships) SailHome(u);
                continue;
            }
            var ready = ships.Where(u => !u.Refuelling).ToList();
            if (o.Task == StandingTask.Escort)
            {
                var charge = ChargeOf(o);
                if (charge == null || !Theatre.IsSea(charge.Zone) || charge.Zone == Theatre.Passage) continue;
                foreach (var u in ready)
                    if (InPort(Human, charge)) SailHome(u);
                    else SailTo(u, charge.X, charge.Y);
                continue;
            }
            var corners = PatrolCorners(o);
            o.Leg %= corners.Count;
            if (ready.Count > 0 && ready.All(u => At(u, corners[o.Leg].x, corners[o.Leg].y))) o.Leg = (o.Leg + 1) % corners.Count;
            foreach (var u in ready) SailTo(u, corners[o.Leg].x, corners[o.Leg].y);
        }
    }

    /// <summary>Whether a force has a ship at one of its limits, which sends it home.</summary>
    bool AtLimit(StandingOrders o, List<Unit> ships)
    {
        bool Under(JumpEventKind kind, double limit, Func<Unit, double> share)
        {
            if (limit <= 0) return false;
            var worst = ships.Where(u => !double.IsNaN(share(u))).OrderBy(share).FirstOrDefault();
            if (worst == null || share(worst) > limit) return false;
            Note(kind, ships.OrderBy(u => u != worst), share(worst), limit);
            return true;
        }
        var (fuel, strength, weapons) = LimitsOf(o);
        return Under(JumpEventKind.StrengthLimit, strength, u => u.Strength)
            || Under(JumpEventKind.WeaponsLimit, Phase == Phase.Peace ? 0 : weapons, WeaponsLeft)
            || Under(JumpEventKind.FuelLimit, fuel, FuelShare);
    }

    /// <summary>Whether a ship that went home is in port, refuelled, and clear of its limits by a tenth, so it does not turn
    /// for home again at once. The tenth is a design choice.</summary>
    bool MadeGood(StandingOrders o, Unit u)
    {
        const double clear = 0.1;
        double fuel = FuelShare(u);
        var (_, strength, weapons) = LimitsOf(o);
        return InPort(Human, u) && !u.Refuelling
            && (double.IsNaN(fuel) || fuel >= 0.95)
            && (strength <= 0 || u.Strength >= Math.Min(1 - 1e-9, strength + clear))
            && (Phase == Phase.Peace || weapons <= 0 || WeaponsLeft(u) >= Math.Min(1 - 1e-9, weapons + clear));
    }

    // ---------- The jump's report ----------

    /// <summary>The human side's own standing at home, from 0 to 1: Will when the human attacks, Support when it
    /// defends.</summary>
    public double HumanHome => PlayAttacker ? Will : Support;

    (Phase phase, WarningLevel warning, HashSet<int> serving, HashSet<int> refit, HashSet<int> refuelling, HashSet<int> sunk, Dictionary<int, double> damage) seenLast;
    /// <summary>Each site's health at the last step of a jump, and the warnings already noted.</summary>
    Dictionary<int, double> sitesSeen = new Dictionary<int, double>();
    readonly HashSet<int> warningsSeen = new HashSet<int>();

    void StartReport(int minutes)
    {
        jumpMinute = 0;
        LastJump = new JumpReport
        {
            From = Now, AskedMinutes = minutes, TreasuryBefore = Human.Treasury, HomeBefore = HumanHome,
            SiteHealthBefore = Sites.ToDictionary(s => s.Id, s => HealthSeen(s).guess), IncomeShareBefore = SiteIncomeShare(Human),
        };
        foreach (var u in Human.Afloat.Where(Groupable)) LastJump.Before[u.Id] = StateOf(u);
        warningsSeen.Clear();
        warningsSeen.UnionWith(Warnings.Select(w => w.Id));
        LookForReport();
    }

    void LookForReport()
    {
        var ships = Human.Units.Where(u => Groupable(u)).ToList();
        seenLast = (Phase, LastWarning,
            new HashSet<int>(ships.Where(u => !u.Sunk && !u.Retired && u.ArrivesDay <= Today).Select(u => u.Id)),
            new HashSet<int>(ships.Where(u => u.InRefit).Select(u => u.Id)),
            new HashSet<int>(ships.Where(u => u.Refuelling).Select(u => u.Id)),
            new HashSet<int>(ships.Where(u => u.Sunk).Select(u => u.Id)),
            ships.ToDictionary(u => u.Id, u => u.Damage));
        sitesSeen = Sites.ToDictionary(s => s.Id, s => s.Health);
    }

    /// <summary>How far a ship sails, in km, between the points kept of its track.</summary>
    const double TrackKm = 5;

    /// <summary>Notes what changed since the last step of a jump.</summary>
    void NoteChanges()
    {
        var was = seenLast;
        foreach (var u in Human.Units.Where(u => Groupable(u)).ToList())
        {
            if (u.Sunk) { if (!was.sunk.Contains(u.Id)) Note(JumpEventKind.Lost, new[] { u }); continue; }
            if (u.Retired || u.ArrivesDay > Today) continue;
            if (Theatre.IsSea(u.Zone) && u.Zone != Theatre.Passage)
            {
                if (!LastJump.Tracks.TryGetValue(u.Id, out var track)) LastJump.Tracks[u.Id] = track = new List<(double x, double y, int minute)>();
                double km = track.Count == 0 ? TrackKm : Math.Abs(track[^1].x - u.X) + Math.Abs(track[^1].y - u.Y);
                // A ship that has not moved since the last point: the last of two points there is kept up to the time.
                if (km < 0.01 && track.Count > 1 && Math.Abs(track[^2].x - u.X) + Math.Abs(track[^2].y - u.Y) < 0.01) track[^1] = (u.X, u.Y, jumpMinute);
                else if (km < 0.01 || km >= TrackKm) track.Add((u.X, u.Y, jumpMinute));
            }
            if (!was.serving.Contains(u.Id)) { Note(JumpEventKind.Arrived, new[] { u }); continue; }
            if (was.damage.TryGetValue(u.Id, out double d) && u.Damage > d + 1e-9) Note(JumpEventKind.Hit, new[] { u }, u.Strength);
            if (u.InRefit != was.refit.Contains(u.Id)) Note(u.InRefit ? JumpEventKind.RefitStarted : JumpEventKind.RefitEnded, new[] { u });
            if (u.Refuelling && !was.refuelling.Contains(u.Id)) Note(JumpEventKind.FuelReserve, new[] { u }, FuelShare(u));
        }
        if (LastWarning != was.warning)
        {
            var e = Note(JumpEventKind.Warning, Enumerable.Empty<Unit>());
            (e.Was, e.Became) = (was.warning.ToString(), LastWarning.ToString());
        }
        if (Phase != was.phase)
        {
            var e = Note(JumpEventKind.Phase, Enumerable.Empty<Unit>());
            (e.Was, e.Became) = (was.phase.ToString(), Phase.ToString());
        }
        foreach (var s in Sites)
        {
            if (!sitesSeen.TryGetValue(s.Id, out double health)) continue;
            if (s.Health < health - 1e-9) NoteSite(JumpEventKind.SiteHit, s).Value = HealthSeen(s).guess;
            else if (s.Owner == Human && health < 1 && s.Health >= 1) NoteSite(JumpEventKind.SiteRepaired, s);
        }
        foreach (var w in Warnings.Where(w => warningsSeen.Add(w.Id)))
        {
            var e = NoteSite(JumpEventKind.SiteWarning, w.Site);
            (e.WarningId, e.Value, e.Limit) = (w.Id, Math.Max(0, w.From - WarMinute) / 60.0, (w.Until - WarMinute) / 60.0);
        }
        LookForReport();
    }

    JumpEvent NoteSite(JumpEventKind kind, Site s)
    {
        var e = Note(kind, Enumerable.Empty<Unit>());
        (e.Site, e.X, e.Y) = (s.Id, s.X, s.Y);
        return e;
    }

    /// <summary>The human's ships and submarines at sea within reach of an enemy site their weapons can hit and its rung
    /// opens, each with the site.</summary>
    IEnumerable<(Unit, Site)> SiteReach() =>
        Human.Afloat.Where(u => Groupable(u) && Theatre.IsSea(u.Zone) && u.Zone != Theatre.Passage && !InPort(Human, u))
            .SelectMany(u => SitesInReach(Human, u).Select(s => (u, s)));

    void EndReport(int minutes)
    {
        LastJump.To = Now;
        LastJump.Minutes = minutes;
        LastJump.TreasuryAfter = Human.Treasury;
        LastJump.HomeAfter = HumanHome;
        LastJump.SiteHealthAfter = Sites.ToDictionary(s => s.Id, s => HealthSeen(s).guess);
        LastJump.IncomeShareAfter = SiteIncomeShare(Human);
        foreach (var u in Human.Afloat.Where(Groupable)) LastJump.After[u.Id] = StateOf(u);
    }
}
