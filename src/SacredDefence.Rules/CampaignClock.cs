using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>One enemy unit a side has seen: where, and when.</summary>
public class Contact
{
    public Unit Unit;
    public int Zone;
    public double X, Y;
    /// <summary>The war minute it was last seen, and the share of its strength it had then.</summary>
    public int Minute;
    public double Strength = 1;
}

/// <summary>
/// The war runs on a clock, in steps of ten minutes.
/// <list type="bullet">
/// <item>Each step, ships sail towards their orders at their cruising speed, both sides search, and aircraft fly. The
/// rules fight no battle: in the game a time jump stops where a fight starts, and the game fights it.</item>
/// <item>Each hour, the enemy's commanders and the player's minelayers give their orders.</item>
/// <item>Each midnight, the day's accounts are kept: money, upkeep, weather, politics, repairs, control of the sea, the
/// enemy's aim and will, and ceasefires.</item>
/// </list>
/// Chances that were daily before the clock, such as finding a fleet, are spread over the day's steps, so a day holds the
/// same chance as before.
/// </summary>
public partial class Campaign
{
    /// <summary>Minutes since the war began, ceasefires included.</summary>
    public int WarMinute;
    /// <summary>The war minute whose midnight accounts were last kept.</summary>
    int lastMidnight;
    /// <summary>What each side has seen of the other's units.</summary>
    readonly Dictionary<Side, Dictionary<Unit, Contact>> contacts = new Dictionary<Side, Dictionary<Unit, Contact>>();
    /// <summary>What the attacker had lost when the day began.</summary>
    double lostBeforeToday;
    /// <summary>Swept mines not yet counted whole, by area.</summary>

    public bool AtWar => Phase == Phase.War || Phase == Phase.Ceasefire;

    /// <summary>The campaign's local date and time: it starts on 1 January 1985.</summary>
    public DateTime Now => new DateTime(1985, 1, 1).AddDays(Today).AddMinutes(MinuteOfDay);

    /// <summary>The time of day, in minutes after midnight. Peace starts at Tuning.StartMinuteOfDay; a war starts at the
    /// time of day it is declared.</summary>
    public int MinuteOfDay => Phase == Phase.Peace ? PeaceMinuteOfDay : WarMinute % Tuning.MinutesPerDay;

    int PeaceMinuteOfDay => (PeaceMinute + Tuning.StartMinuteOfDay) % Tuning.MinutesPerDay;

    /// <summary>The time of day as hours and minutes.</summary>
    public string Clock => $"{MinuteOfDay / 60:00}:{MinuteOfDay % 60:00}";

    /// <summary>
    /// Runs the war on by one step of ten minutes, or keeps midnight's accounts when midnight comes. Returns false, and does
    /// nothing, when not at war or while the tactical view is open. Nothing fights in these steps: the game fights every
    /// battle.
    /// </summary>
    public bool Step()
    {
        if (!AtWar || InTactical) return false;
        // Midnight's accounts take a step of their own, which takes no time.
        if (WarMinute % Tuning.MinutesPerDay == 0 && WarMinute != lastMidnight)
        {
            lastMidnight = WarMinute;
            if (Phase == Phase.War) EndOfDay();
            if (AtWar) StartOfDay();
            return true;
        }
        if (Phase == Phase.War) WarStep();
        SiteStep();
        WarMinute += Tuning.StepMinutes;
        SyncWeather();
        return true;
    }

    /// <summary>The units in the tactical view while it is open, or null. They move, search and fight there, so the campaign
    /// leaves them alone.</summary>
    HashSet<Unit> played;

    /// <summary>Whether the tactical view is open, and the battle it was opened for: 0 for a visit with no battle.</summary>
    public bool InTactical => played != null;
    public int TacticalBattle;

    /// <summary>Everything that goes into the tactical view: both sides' ships, submarines and shore sites in the theatre,
    /// their flights in the air, and their aircraft ready to fly.</summary>
    public HashSet<Unit> TacticalForces()
    {
        var all = new HashSet<Unit>();
        foreach (var side in new[] { Player, Neighbour })
        {
            all.UnionWith(Fighters(side));
            all.UnionWith(Grounded(side));
        }
        all.UnionWith(Flights.SelectMany(f => f.Planes));
        return all;
    }

    /// <summary>Opens the tactical view. The clock then runs only by TacticalStep, as the tactical view's time passes.</summary>
    public void BeginTactical(int battle)
    {
        played = TacticalForces();
        TacticalBattle = battle;
        rearmedInView.Clear();
        mendedInView.Clear();
        tacticalBase = played.ToDictionary(u => u, u => new Dictionary<WeaponClass, int>(u.Rounds));
    }

    /// <summary>Each unit's rounds when it entered the tactical view. The tactical view reports rounds as a share of these.</summary>
    Dictionary<Unit, Dictionary<WeaponClass, int>> tacticalBase;

    /// <summary>A unit's rounds of a kind when it entered the tactical view, or now if it is not in it.</summary>
    public int BaseRoundsOf(Unit u, WeaponClass c) =>
        tacticalBase != null && tacticalBase.TryGetValue(u, out var r) ? r.GetValueOrDefault(c) : u.RoundsOf(c);

    /// <summary>
    /// Damage and the share left of each kind of round, in WeaponClass's order, as the tactical view reports them while it
    /// runs. The tactical view is right for the units in it: its damage and rounds replace the campaign's.
    /// </summary>
    Random dcRng;
    Random DcRng => dcRng ??= new Random(Seed ^ 0xDC01);

    /// <summary>Deterministic jump-time damage control resolution for ships that jumped with active fire or flooding.
    /// Scaled by jumped minutes and preserved via DcDamageFloor so TacticalState does not erase surviving DC damage.</summary>
    public void TacticalDc(int minutes, IEnumerable<(int id, double fire, double floodRate)> active)
    {
        if (played == null || minutes <= 0) return;
        double scale = Math.Clamp(minutes / 180.0, 0.25, 1.0);
        var byId = played.ToDictionary(u => u.Id);
        foreach (var (id, fire, floodRate) in active)
        {
            if (!byId.TryGetValue(id, out var u) || u.Sunk || (fire <= 0 && floodRate <= 0)) continue;
            double hullLeft = Math.Clamp(1.0 - u.Damage / Math.Max(1.0, u.HitPoints), 0.1, 1.0);
            double dcCap = Math.Clamp(u.Readiness * hullLeft * (u.Crew == Crew.Reduced ? 0.5 : 1.0), 0.15, 1.0);
            double variance = 0.75 + DcRng.NextDouble() * 0.5;
            double extraHp = u.HitPoints * Math.Min(0.65, (fire * 0.14 + floodRate * 0.35) / dcCap * variance * scale);
            u.Damage += extraHp;
            u.DcDamageFloor = Math.Max(u.DcDamageFloor, u.Damage);
            var owner = Player.Units.Contains(u) ? Player : Neighbour;
            if (u.Damage >= u.HitPoints)
            {
                u.Sunk = true;
                owner.ValueLost += u.BookValue;
                Say($"{u.Name} succumbed to fires and flooding during damage control.", LogKind.War, u.Zone);
            }
            else if (owner == Human && extraHp >= u.HitPoints * 0.05)
                Say($"{u.Name} brought fires and flooding under control after taking further damage ({1 - u.Strength:P0} total).", LogKind.War, u.Zone);
        }
    }

    /// <summary>Updates functional subsystem casualty bitmasks reported from Sea Power.</summary>
    public void TacticalSubsystems(IEnumerable<(int id, int mask)> list)
    {
        if (played == null) return;
        var byId = played.ToDictionary(u => u.Id);
        foreach (var (id, mask) in list)
            if (byId.TryGetValue(id, out var u) && !u.Sunk) u.SubsystemMask = mask;
    }

    /// <summary>The tactical view reports chaff countermeasure shares for ships whose chaff changed.</summary>
    public void TacticalChaff(IEnumerable<(int id, double share)> list)
    {
        if (played == null) return;
        var byId = played.ToDictionary(u => u.Id);
        foreach (var (id, share) in list)
            if (byId.TryGetValue(id, out var u) && !u.Sunk) u.ChaffLeft = Math.Clamp(share, 0, 1);
    }

    public void TacticalState(IEnumerable<(int id, double damage, double[] left)> states)
    {
        if (played == null) return;
        var byId = played.ToDictionary(u => u.Id);
        foreach (var (id, damage, left) in states)
        {
            if (!byId.TryGetValue(id, out var u) || u.Sunk) continue;
            double before = u.Damage;
            if (u.Item.IsFixedSite)
            {
                // The game places a site whole, whatever its damage: only what it does there is added.
                double hit = Math.Clamp(damage, 0, 1) * u.HitPoints;
                u.Damage = Math.Min(u.HitPoints, u.Damage + Math.Max(0, hit - u.SceneHit));
                u.SceneHit = Math.Max(u.SceneHit, hit);
                // The game destroys aircraft on a wrecked airfield itself, and reports them lost.
                SiteDamaged(u, before);
            }
            else u.Damage = Math.Max(u.DcDamageFloor, Math.Clamp(damage, 0, 1) * u.HitPoints);
            if (u.Damage > before) u.Mended = 0;
            foreach (WeaponClass cls in Enum.GetValues(typeof(WeaponClass)))
                if (u.Item.LoadOf(cls) > 0) u.Rounds[cls] = (int)Math.Round(BaseRoundsOf(u, cls) * Math.Clamp(left[(int)cls], 0, 1));
        }
    }

    /// <summary>Units in the tactical view that port or a supply ship has rearmed, and those it has mended, since the last
    /// step or jump began. The mod does the same to them in the game: see TakeServiced.</summary>
    readonly HashSet<Unit> rearmedInView = new HashSet<Unit>(), mendedInView = new HashSet<Unit>();

    /// <summary>The units serviced, each with whether it was mended and the share of each kind of round it now holds, in
    /// WeaponClass's order, or null if it took none. Each is given once.</summary>
    public List<(int id, bool mended, double[] left)> TakeServiced()
    {
        var classes = (WeaponClass[])Enum.GetValues(typeof(WeaponClass));
        var list = rearmedInView.Union(mendedInView).Where(u => !u.Sunk).OrderBy(u => u.Id).Select(u => (u.Id, mendedInView.Contains(u),
            rearmedInView.Contains(u) ? classes.Select(c => u.Item.LoadOf(c) > 0 ? (double)u.RoundsOf(c) / u.Item.LoadOf(c) : 1).ToArray() : null)).ToList();
        rearmedInView.Clear();
        mendedInView.Clear();
        return list;
    }

    /// <summary>A unit has taken rounds. In the tactical view, its shares are from then on of a full load.</summary>
    void NoteRearmed(Unit u)
    {
        if (played == null || !played.Contains(u)) return;
        rearmedInView.Add(u);
        if (tacticalBase == null || !tacticalBase.TryGetValue(u, out var full)) return;
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
            if (u.Item.LoadOf(c) > 0) full[c] = u.Item.LoadOf(c);
    }

    /// <summary>Mends some of a ship's damage, in hit points. The game can only mend a ship whole, so one in the tactical view
    /// keeps its damage until the work is done.</summary>
    void Mend(Unit u, double hitPoints)
    {
        if (played == null || !played.Contains(u)) { u.Damage = Math.Max(0, u.Damage - hitPoints); return; }
        u.Mended += hitPoints;
        if (u.Mended < u.Damage) return;
        u.Damage = u.Mended = 0;
        mendedInView.Add(u);
    }

    /// <summary>Minutes of the tactical view's time since the last month of peace ended.</summary>
    public int PeaceMinute;

    /// <summary>Units lost in the tactical view, as it reports them: sunk or destroyed, counted against their side.</summary>
    public void TacticalLost(IEnumerable<int> ids)
    {
        var units = Player.Units.Concat(Neighbour.Units).ToDictionary(u => u.Id);
        foreach (int id in ids)
        {
            if (!units.TryGetValue(id, out var u) || u.Sunk) continue;
            var side = Player.Units.Contains(u) ? Player : Neighbour;
            // A fixed site is wrecked, not lost: it is mended later.
            if (u.Item.IsFixedSite)
            {
                double before = u.Damage;
                u.Damage = u.HitPoints;
                SiteDamaged(u, before);
                continue;
            }
            u.Sunk = true;
            side.ValueLost += u.BookValue;
            played?.Remove(u);
            Say(side == Human ? $"{u.Name} lost." : u.Item.IsAircraft ? $"Enemy {u.Item.Name} shot down." : $"Enemy {u.Item.Name} sunk.", LogKind.Battle, u.Zone);
        }
    }

    /// <summary>Closes the tactical view, as when it fails to open.</summary>
    public void EndTactical()
    {
        played = null;
        tacticalBase = null;
    }

    /// <summary>
    /// Ten minutes of the tactical view's time, in the campaign. First its ships and submarines are moved to where the
    /// tactical view has them. Then the campaign does what the tactical view does not:
    /// <list type="bullet">
    /// <item>midnight's accounts, if midnight comes, which count days at sea;</item>
    /// <item>the enemy's orders, every hour;</item>
    /// <item>ships on a long passage, which are not in the tactical view.</item>
    /// </list>
    /// No battles start. Returns the enemy's ships in the tactical view whose orders changed, so they can be given their new
    /// route there. Ships and submarines that enter service during the step join the tactical view, in TacticalArrivals.
    /// In peace, a month's accounts are kept every DaysPerMonth days of the tactical view's time, and they may start the war.
    /// </summary>
    public List<Unit> TacticalStep(IEnumerable<(int id, double x, double y)> positions)
    {
        var changed = new List<Unit>();
        TacticalMineHits = new List<(Unit, PatrolZone)>();
        TacticalArrivals = new List<Unit>();
        TacticalDepartures = new List<Unit>();
        rearmedInView.Clear();
        mendedInView.Clear();
        if (played == null || Phase == Phase.Over) return changed;
        var byId = played.ToDictionary(u => u.Id);
        double stepHours = Tuning.StepMinutes / 60.0;
        var reported = new HashSet<Unit>();
        foreach (var (id, x, y) in positions)
        {
            if (!byId.TryGetValue(id, out var u) || u.Sunk || !(u.Item.IsSurface || u.Item.IsSubmarine)) continue;
            double km = Math.Sqrt((x - u.X) * (x - u.X) + (y - u.Y) * (y - u.Y));
            (u.X, u.Y) = (x, y);
            u.Zone = u.PlacedIn = Theatre.AreaAt(x, y);
            Burn(Player.Units.Contains(u) ? Player : Neighbour, u, km, stepHours);
            reported.Add(u);
        }
        // Ships in the tactical view that sent no position, as in a catch-up, are taken to have stayed where they were.
        foreach (var u in played.Where(u => !reported.Contains(u) && u.Item.IsSurface))
            Burn(Player.Units.Contains(u) ? Player : Neighbour, u, 0, stepHours);

        var enemy = played.Where(u => Computer.Units.Contains(u) && (u.Item.IsSurface || u.Item.IsSubmarine)).ToList();
        var before = enemy.ToDictionary(u => u, u => (u.Destination, u.GoX, u.GoY, u.FleetKnots, u.Group));
        // The human's ships the rules send home for fuel in this step get a route there too, and so do those on
        // their way whose goal in the harbour changes, as from the anchorage to a berth once rearmed.
        var sentHome = played.Where(u => Human.Units.Contains(u) && !u.Refuelling).ToList();
        var homeward = played.Where(u => Human.Units.Contains(u) && (u.Refuelling || u.Item.MineLoad > 0)).ToDictionary(u => u, u => Goal(u));
        if (WarMinute % Tuning.MinutesPerDay == 0 && WarMinute != lastMidnight)
        {
            lastMidnight = WarMinute;
            if (Phase == Phase.War) EndOfDay();
            if (AtWar) StartOfDay();
        }
        if (Phase == Phase.War)
        {
            if (WarMinute % 60 == 0)
            {
                Reembark();
                if (!PlayAttacker)
                {
                    AttackerOrders();
                    LandingOrders();
                }
                if (ComputerDefends) DefenderOrders();
                JoinOrders();
                PatrolOrders();
                MinelayingOrders();
            }
            double hours = Tuning.StepMinutes / 60.0;
            Move(Player, hours);
            Move(Neighbour, hours);
            FuelOrders(Player);
            FuelOrders(Neighbour);
            Sweep((double)Tuning.StepMinutes / Tuning.MinutesPerDay);
            LayMines();
            StepLanding(hours);
        }
        if (AtWar) SiteStep();
        if (AtWar) WarMinute += Tuning.StepMinutes;
        else if (Phase == Phase.Peace)
        {
            PeaceStep(Tuning.StepMinutes);
            PeaceTasks(Tuning.StepMinutes);
        }
        SyncWeather();
        FormWatched();
        changed.AddRange(TakeTaskRetasked());
        changed.AddRange(sentHome.Where(u => u.Refuelling && !u.Sunk && played.Contains(u)));
        foreach (var (u, goal) in homeward)
            if ((u.Refuelling || u.MineTarget >= 0) && !u.Sunk && played.Contains(u) && (!Same(Goal(u).x, goal.x) || !Same(Goal(u).y, goal.y))) changed.Add(u);
        SyncPlayed();
        foreach (var u in enemy)
        {
            var (d, x, y, knots, group) = before[u];
            if (u.Destination != d || !Same(u.GoX, x) || !Same(u.GoY, y) || !Same(u.FleetKnots, knots) || u.Group != group) changed.Add(u);
        }
        return changed.Distinct().ToList();
    }

    /// <summary>Ships, submarines and shore sites that left service since the tactical view last stepped leave it, and those
    /// that entered service join it, in TacticalDepartures and TacticalArrivals. A shore site that is moving leaves, and
    /// joins again once it is set up.</summary>
    void SyncPlayed()
    {
        var serving = new HashSet<Unit>(Fighters(Player).Concat(Fighters(Neighbour)));
        foreach (var u in played.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine || u.Item.IsShore) && !u.Sunk && !serving.Contains(u)).ToList())
        {
            played.Remove(u);
            TacticalDepartures.Add(u);
        }
        foreach (var side in new[] { Player, Neighbour })
            foreach (var u in Fighters(side).Where(u => (u.Item.IsSurface || u.Item.IsSubmarine || u.Item.IsShore) && !played.Contains(u)).ToList())
            {
                Place(u);
                played.Add(u);
                if (tacticalBase != null) tacticalBase[u] = new Dictionary<WeaponClass, int>(u.Rounds);
                TacticalArrivals.Add(u);
            }
    }

    /// <summary>
    /// Skips the rest of a month of peace in the tactical view, to the month's accounts, which may start the war.
    /// <list type="bullet">
    /// <item>Ships in the tactical view take the points given: the end of their orders there, as the mod finds them.</item>
    /// <item>Ships outside it that are on their way, or that arrive from a passage within the month, reach the end of
    /// their orders: a berth if they are bound for their home port.</item>
    /// <item>The clock keeps its time of day, so it stays with the game's sun: it skips whole days, to the same time of
    /// day early in the next month.</item>
    /// </list>
    /// Returns the enemy's ships in the tactical view whose orders changed, as TacticalStep does.
    /// </summary>
    /// <summary>
    /// Jumps the tactical view's time ahead by some hours, run by the campaign's rules, as the game cannot run ahead.
    /// <list type="bullet">
    /// <item>Each ship in the tactical view starts at the point given. A human's ship given a goal, the end of its orders
    /// there, sails for it; the computer's ships follow the campaign's orders.</item>
    /// <item>In war, ships sail, search, lay and meet mines, and refuel in the war's ten-minute steps. In peace they sail
    /// in steps of Tuning.PeaceJumpMinutes, burn fuel, and head home when it runs low.</item>
    /// <item>The aircraft in the air in the game become the rules' flights, each keeping its task as a standing one, and
    /// the air staff flies them through the jump in ten-minute steps: see AirFromGame. A flight turning for home is relieved
    /// by ready aircraft. Out of war nobody strikes or fights, and the computer's aircraft only search.</item>
    /// <item>The month's accounts and each midnight's are kept as the jump crosses them.</item>
    /// <item>A jump stops when the phase changes: the war starts, a ceasefire starts or ends, or the war ends. In war it
    /// also stops when one of the human's ships is hit, when the human first tracks an enemy ship it did not track as the
    /// jump began, at a battle with a unit not already in contact then, or when a strike nears its target or a patrol
    /// nears enemy fighters. Both sides listen for submarines by sonar, as SearchSubmarines does. Whatever follows is the
    /// game's to fight.</item>
    /// <item>After those, in war, it stops when intelligence warns of a raid on one of the human's sites, when one of its
    /// sites loses health, or when one of its ships or submarines first comes within reach of an enemy site that its
    /// weapons can hit and its rung opens. The human's forces never fire on a site in a jump.</item>
    /// </list>
    /// Returns the minutes jumped.
    /// </summary>
    /// <summary>Extra DC damage share (extraHp / HitPoints) accrued during the last jump, by unit id, for localized
    /// compartment sync in Sea Power.</summary>
    public readonly Dictionary<int, double> JumpDcDamage = new Dictionary<int, double>();
    /// <summary>Post-jump battery % and snorkel state for diesel-electric submarines, by unit id.</summary>
    public readonly Dictionary<int, (double batteryPct, bool snorkeling)> JumpSubBattery = new Dictionary<int, (double, bool)>();
    /// <summary>Diesel-electric submarines snorkeling on the current jump step (incurring indiscretion risk).</summary>
    readonly HashSet<int> snorkelingNow = new HashSet<int>();

    public int Jump(int minutes, IEnumerable<ShipInGame> positions, IEnumerable<AircraftInGame> air = null)
    {
        TacticalArrivals = new List<Unit>();
        TacticalDepartures = new List<Unit>();
        if (played == null || Phase == Phase.Over) return 0;
        rearmedInView.Clear();
        mendedInView.Clear();
        JumpDcDamage.Clear();
        JumpSubBattery.Clear();
        snorkelingNow.Clear();
        var byId = played.ToDictionary(u => u.Id);
        ownOrders.Clear();
        onSheet.Clear();
        // Precompute deterministic 3-hour DC damage budgets for ships entering the jump with active fire/flooding.
        var dcBudgets = new List<(Unit unit, double totalExtraHp, double appliedHp)>();
        var subStates = new List<(Unit unit, double battery, bool snorkeling)>();
        foreach (var s in positions)
        {
            if (!byId.TryGetValue(s.Id, out var u) || u.Sunk || !(u.Item.IsSurface || u.Item.IsSubmarine)) continue;
            if (u.Item.IsSubmarine && !u.Item.Nuclear && !double.IsNaN(s.BatteryPct))
                subStates.Add((u, Math.Clamp(s.BatteryPct, 5.0, 100.0), s.Snorkeling));
            if (s.Fire > 0 || s.FloodRate > 0)
            {
                double hullLeft = Math.Clamp(1.0 - u.Damage / Math.Max(1.0, u.HitPoints), 0.1, 1.0);
                double dcCap = Math.Clamp(u.Readiness * hullLeft * (u.Crew == Crew.Reduced ? 0.5 : 1.0), 0.15, 1.0);
                double variance = 0.75 + DcRng.NextDouble() * 0.5;
                double totalExtraHp = u.HitPoints * Math.Min(0.65, (s.Fire * 0.14 + s.FloodRate * 0.35) / dcCap * variance);
                dcBudgets.Add((u, totalExtraHp, 0));
            }
            (u.X, u.Y) = (s.X, s.Y);
            u.Zone = u.PlacedIn = Theatre.AreaAt(s.X, s.Y);
            if (!Human.Units.Contains(u)) continue;
            if (s.Route.Count == 0)
            {
                // With no waypoints it stays where it is, unless the rules have it on its way: home, or to a minefield.
                if (!u.Refuelling && u.PatrolZone == 0 && u.MineTarget < 0 && !FriendlyPort(Human, u.Destination)) Hold(u);
                continue;
            }
            ownOrders.Add(u);
            // The human's ship sails its waypoints in the tactical view in order, at the speed ordered there.
            var (gx, gy) = s.Route[0];
            u.Destination = u.Station = Theatre.AreaAt(gx, gy);
            (u.GoX, u.GoY) = (gx, gy);
            u.Route.Clear();
            foreach (var (rx, ry) in s.Route.Skip(1)) u.Route.Add((Theatre.AreaAt(rx, ry), rx, ry));
            u.Joining = false;
            u.OrderedKnots = s.Knots;
        }
        var startPhase = Phase;
        var sides = new[] { Player, Neighbour };
        // Units already in contact as the jump starts, as in a stand-off, and enemy ships the human already tracks: they do
        // not stop it again.
        var standing = new HashSet<Unit>();
        var trackedAtStart = new HashSet<Unit>();
        if (Phase == Phase.War)
        {
            FindBattles();
            standing.UnionWith(fights.SelectMany(e => e.Units));
            fights.Clear();
            SearchSubmarines(Human, Computer);
            trackedAtStart.UnionWith(Computer.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine) && Tracked(Human, u)));
        }
        // The human's ships already within reach of an open enemy site as the jump starts: they do not stop it again.
        var reachAtStart = new HashSet<(Unit, Site)>(SiteReach());
        string Jumped(int m) => $"Time jumped {(m + 30) / 60} h.";
        var wasJumping = jumping;
        jumping = true;
        airStop = null;
        airStopX = double.NaN;
        airStopY = double.NaN;
        airStopWhere = null;
        StartReport(minutes);
        if (air != null) AirFromGame(air);
        int done = 0;
        try
        {
            for (int step = Tuning.StepMinutes; done < minutes; done += step)
            {
                if (Phase != startPhase) break;
                jumpMinute = done;
                // In war a jump runs in the war's ten-minute steps, to find contact. In peace nothing happens between ships,
                // so it runs a day at a time.
                // While a probe sails for the defender's waters, the steps are short, so the jump stops near their edge.
                // A jump in peace stops at a set outbreak or an open distress deadline.
                int toDistress = OpenDistress is Distress od && od.DueMinute > NowMinutes
                    ? Math.Max(1, (int)Math.Ceiling(od.DueMinute - NowMinutes))
                    : int.MaxValue;
                step = AtWar ? Tuning.StepMinutes : Math.Max(1, Math.Min(Math.Min(Math.Min(ProbeSailing ? 30 : Tuning.PeaceJumpMinutes, minutes - done), MinutesToOutbreak), toDistress));
                // Update SSK battery and snorkeling state for this step; snorkeling boats incur indiscretion risk in SearchSubmarines.
                snorkelingNow.Clear();
                if (subStates.Count > 0)
                {
                    double subHrs = step / 60.0;
                    for (int i = 0; i < subStates.Count; i++)
                    {
                        var (su, batt, snork) = subStates[i];
                        if (su.Sunk) continue;
                        double k = su.Zone == su.Destination ? Math.Max(2.0, su.Item.QuietKnots) : Math.Max(4.0, Knots(su));
                        if (snork)
                        {
                            batt = Math.Min(95.0, batt + 25.0 * subHrs);
                            if (batt >= 90.0) snork = false;
                        }
                        else
                        {
                            batt = Math.Max(10.0, batt - (0.8 + 0.06 * k * k) * subHrs);
                            if (batt <= 30.0) snork = true;
                        }
                        if (snork) snorkelingNow.Add(su.Id);
                        subStates[i] = (su, batt, snork);
                    }
                }
                // Resolve active DC incrementally over the first 180 minutes of the jump so doomed ships stop sailing
                // when they succumb, without falsely waking the player on minor incremental DC damage.
                Unit dcSunk = null;
                if (dcBudgets.Count > 0 && done < 180)
                {
                    int dcMins = Math.Min(step, 180 - done);
                    for (int i = dcBudgets.Count - 1; i >= 0; i--)
                    {
                        var (du, totalExtra, applied) = dcBudgets[i];
                        if (du.Sunk) { dcBudgets.RemoveAt(i); continue; }
                        double slice = totalExtra * (dcMins / 180.0);
                        du.Damage += slice;
                        du.DcDamageFloor = Math.Max(du.DcDamageFloor, du.Damage);
                        applied += slice;
                        JumpDcDamage[du.Id] = JumpDcDamage.GetValueOrDefault(du.Id) + slice / Math.Max(1.0, du.HitPoints);
                        if (du.Damage >= du.HitPoints)
                        {
                            du.Sunk = true;
                            var owner = Player.Units.Contains(du) ? Player : Neighbour;
                            owner.ValueLost += du.BookValue;
                            Say($"{du.Name} succumbed to fires and flooding during damage control.", LogKind.War, du.Zone);
                            if (owner == Human && dcSunk == null) dcSunk = du;
                            dcBudgets.RemoveAt(i);
                        }
                        else dcBudgets[i] = (du, totalExtra, applied);
                    }
                }
                if (AtWar)
                {
                    if (WarMinute % Tuning.MinutesPerDay == 0 && WarMinute != lastMidnight)
                    {
                        lastMidnight = WarMinute;
                        if (Phase == Phase.War) EndOfDay();
                        if (AtWar) StartOfDay();
                        if (Phase != startPhase) break;
                    }
                    bool war = Phase == Phase.War;
                    if (war && WarMinute % 60 == 0)
                    {
                        Reembark();
                        if (!PlayAttacker)
                        {
                            AttackerOrders();
                            LandingOrders();
                        }
                        if (ComputerDefends) DefenderOrders();
                        JoinOrders();
                        PatrolOrders();
                        MinelayingOrders();
                    }
                    StepLanding(Tuning.StepMinutes / 60.0);
        if (WarMinute % 60 == 0) FollowStanding();
                    double hours = Tuning.StepMinutes / 60.0, share = (double)Tuning.StepMinutes / Tuning.MinutesPerDay;
                    var hurt = Human.Afloat.Where(u => !u.Item.IsAircraft && !u.Sunk).ToDictionary(u => u, u => u.Damage);
                    var siteHealth = SitesOf(Human).ToDictionary(s => s, s => s.Health);
                    Move(Player, hours);
                    Move(Neighbour, hours);
                    FuelOrders(Player);
                    FuelOrders(Neighbour);
                    if (war)
                    {
                        Sweep(share);
                        LayMines();
                        Search(Player, Neighbour, share);
                        Search(Neighbour, Player, share);
                        SearchSubmarines(Human, Computer);
                        SearchSubmarines(Computer, Human);
                        FindBattles();
                    }
                    AirStep();
                    SiteStep();
                    WarMinute += Tuning.StepMinutes;
                    // The jump stops, in this order, when one of the human's ships is hit, as by a mine (or sinks to DC); when the human
                    // first tracks an enemy ship; or at a battle with a unit not in contact as the jump began, as when an
                    // unseen submarine fires. The battle is fought in the game.
                    var hit = dcSunk ?? hurt.Keys.FirstOrDefault(u => u.Sunk || u.Damage > hurt[u] + 1e-9);
                    var seen = war ? Computer.Afloat.FirstOrDefault(u => (u.Item.IsSurface || u.Item.IsSubmarine) && !trackedAtStart.Contains(u) && Tracked(Human, u)) : null;
                    var fresh = fights.FirstOrDefault(e => e.Units.Any(u => !standing.Contains(u)));
                    // An enemy ship come to fire on one of the human's sites: the game fights it.
                    var raider = raidersInReach.FirstOrDefault();
                    seen ??= raider;
                    fights.Clear();
                    // Then, after those, when intelligence warns of a raid on one of the human's sites, when one of its
                    // sites loses health, or when one of its forces first comes within reach of an open enemy site. The
                    // deputy answers none of them: the human decides.
                    var warned = warnedThisStep.FirstOrDefault();
                    var struck = siteHealth.Keys.FirstOrDefault(s => s.Health < siteHealth[s] - 1e-9);
                    var reach = war ? SiteReach().FirstOrDefault(p => !reachAtStart.Contains(p)) : default;
                    jumpMinute = done + step;
                    NoteChanges();
                    if (hit == null && seen == null && fresh == null && airStop == null && (warned != null || struck != null || reach.Item1 != null))
                    {
                        done += Tuning.StepMinutes;
                        var site = warned?.Site ?? struck ?? reach.Item2;
                        LastJump.Stop = warned != null ? JumpStop.Warning : struck != null ? JumpStop.SiteHit : JumpStop.InReach;
                        LastJump.StopSite = site;
                        LastJump.StopWarning = warned;
                        LastJump.StopUnit = warned == null && struck == null ? reach.Item1 : null;
                        (LastJump.StopX, LastJump.StopY) = (site.X, site.Y);
                        Say(LastJump.Stop switch
                        {
                            JumpStop.Warning => $"Warning: {site.Name}. {Jumped(done)}",
                            JumpStop.SiteHit => $"{site.Name} {(site.Destroyed ? "destroyed" : "hit")}. {Jumped(done)}",
                            _ => $"{reach.Item1.Name} in reach of {site.Name}. {Jumped(done)}",
                        }, LogKind.War, Theatre.AreaAt(site.X, site.Y));
                        break;
                    }
                    if (hit != null || seen != null || fresh != null || airStop != null)
                    {
                        done += Tuning.StepMinutes;
                        var what = hit ?? seen;
                        LastJump.Stop = hit != null ? JumpStop.Hit : seen != null || fresh != null ? JumpStop.Contact : JumpStop.AirContact;
                        LastJump.StopUnit = what ?? fresh?.Units.FirstOrDefault(u => Computer.Units.Contains(u) && Tracked(Human, u));
                        if (what != null) (LastJump.StopX, LastJump.StopY) = (what.X, what.Y);
                        else if (fresh != null) (LastJump.StopX, LastJump.StopY) = (fresh.X, fresh.Y);
                        else if (airStop != null)
                        {
                            (LastJump.StopX, LastJump.StopY) = (airStopX, airStopY);
                            LastJump.StopLabel = airStopWhere;
                        }
                        if (hit != null)
                            Say($"{hit.Name} {(hit.Sunk ? "lost" : "hit")} near {Theatre.Zones[Theatre.AreaAt(hit.X, hit.Y)]}. {Jumped(done)}", LogKind.War, hit.Zone);
                        else if (seen != null)
                            Say($"Contact: enemy {(seen.Item.IsSubmarine ? "submarine" : "ship")} near {Theatre.Zones[seen.Zone]}. {Jumped(done)}", LogKind.War, seen.Zone);
                        else if (fresh != null)
                            Say($"Contact near {Theatre.Zones[fresh.Zone]}. {Jumped(done)}", LogKind.War, fresh.Zone);
                        else
                            Say($"{airStop} {Jumped(done)}", LogKind.Battle);
                        break;
                    }
                    if (OpenDistress is Distress warOd && !warOd.Closed && NowMinutes >= warOd.DueMinute)
                    {
                        CloseDistress(warOd, timedOut: true);
                        done += Tuning.StepMinutes;
                        LastJump.Stop = JumpStop.SeaTask;
                        LastJump.StopX = warOd.X;
                        LastJump.StopY = warOd.Y;
                        LastJump.StopLabel = warOd.Name;
                        Say($"Distress call closed ({warOd.Name}). {Jumped(done)}", LogKind.Sea);
                        break;
                    }
                }
                else
                {
                    FollowStanding();
                    foreach (var side in sides) Move(side, step / 60.0);
                    for (int m = 0; m < step; m += Tuning.StepMinutes) AirStep();
                    PeaceStep(step);
                    jumpMinute = done + step;
                    NoteChanges();
                    // A distress call, a probe setting out or one reaching the defender's waters stops the jump.
                    if (dcSunk != null)
                    {
                        done += step;
                        LastJump.Stop = JumpStop.Hit;
                        LastJump.StopUnit = dcSunk;
                        (LastJump.StopX, LastJump.StopY) = (dcSunk.X, dcSunk.Y);
                        break;
                    }
                    if (Phase == startPhase && (PeaceTasks(step) ?? ProbeArrived()) is string why)
                    {
                        done += step;
                        LastJump.Stop = JumpStop.SeaTask;
                        if (OpenDistress is Distress odStop && !double.IsNaN(odStop.X))
                        {
                            LastJump.StopX = odStop.X;
                            LastJump.StopY = odStop.Y;
                            LastJump.StopLabel = odStop.Name;
                        }
                        Say($"{why} {Jumped(done)}", LogKind.Sea);
                        break;
                    }
                }
            }
        }
        finally
        {
            snorkelingNow.Clear();
            foreach (var (su, batt, snork) in subStates)
                if (!su.Sunk) JumpSubBattery[su.Id] = (batt, snork);
            if (done > 0)
                foreach (var (du, _, applied) in dcBudgets)
                    if (!du.Sunk && Human.Units.Contains(du) && applied >= du.HitPoints * 0.05)
                        Say(done >= 180
                            ? $"{du.Name} brought fires and flooding under control after taking further damage ({1 - du.Strength:P0} total)."
                            : $"{du.Name} took further fire/flooding damage while fighting casualties ({1 - du.Strength:P0} total).", LogKind.War, du.Zone);
            jumping = wasJumping;
            foreach (var u in played) u.OrderedKnots = double.NaN;
            // Arrived, sunk and withdrawn ships are noted too when the last step changed the phase.
            NoteChanges();
            if (Phase != startPhase && LastJump.Stop == JumpStop.Done) LastJump.Stop = JumpStop.Phase;
            EndReport(Math.Min(done, minutes));
        }
        SyncPlayed();
        // Every ship is given its route again after a jump.
        TakeTaskRetasked();
        return Math.Min(done, minutes);
    }

    /// <summary>
    /// Moves the peace clock on by some minutes, with the business of peace, as in war:
    /// <list type="bullet">
    /// <item>Ships low on fuel head for port (FuelOrders).</item>
    /// <item>On each new day, a ship whose fuel is not counted uses a day of its endurance at sea, and every ship
    /// refills in port or from a supply ship alongside (SupplyOrders), and refits due to end that day end.</item>
    /// <item>At the end of a month, the month's accounts (AdvanceMonth), which may start the war.</item>
    /// </list>
    /// </summary>
    void PeaceStep(int minutes)
    {
        FuelOrders(Player);
        FuelOrders(Neighbour);
        int day = Tuning.MinutesPerDay, before = PeaceMinute;
        PeaceMinute += minutes;
        SyncWeather();
        if (Outbreak()) return;
        for (int days = PeaceMinute / day - before / day; days > 0; days--)
        {
            SupplyOrders(Player);
            SupplyOrders(Neighbour);
            foreach (var side in new[] { Player, Neighbour })
                foreach (var u in side.Afloat.Where(u => u.InRefit).ToList()) EndRefit(side, u);
        }
        if (PeaceMinute < Tuning.DaysPerMonth * day) return;
        PeaceMinute -= Tuning.DaysPerMonth * day;
        // Ships have sailed through the month step by step, so only the accounts are left.
        MonthAccounts();
    }

    /// <summary>Whether a jump is running: ships in the tactical view are moved by the rules, not by the game.</summary>
    bool jumping;

    public List<Unit> SkipMonth(IEnumerable<(int id, double x, double y)> positions)
    {
        var changed = new List<Unit>();
        TacticalArrivals = new List<Unit>();
        TacticalDepartures = new List<Unit>();
        if (played == null || Phase != Phase.Peace) return changed;
        var byId = played.ToDictionary(u => u.Id);
        foreach (var (id, x, y) in positions)
        {
            if (!byId.TryGetValue(id, out var u) || u.Sunk || !(u.Item.IsSurface || u.Item.IsSubmarine)) continue;
            (u.X, u.Y) = (x, y);
            u.Zone = u.PlacedIn = Theatre.AreaAt(x, y);
            u.Route.Clear();
        }
        PlaceAtGoals(Today + Tuning.DaysPerMonth);
        var enemy = played.Where(u => Computer.Units.Contains(u) && (u.Item.IsSurface || u.Item.IsSubmarine)).ToList();
        var before = enemy.ToDictionary(u => u, u => (u.Destination, u.GoX, u.GoY, u.FleetKnots, u.Group));
        PeaceMinute %= Tuning.MinutesPerDay;
        MonthAccounts();
        SyncWeather(log: false);
        SyncPlayed();
        foreach (var u in enemy)
        {
            var (d, x, y, knots, group) = before[u];
            if (u.Destination != d || !Same(u.GoX, x) || !Same(u.GoY, y) || !Same(u.FleetKnots, knots) || u.Group != group) changed.Add(u);
        }
        return changed;
    }

    /// <summary>Ships and submarines that entered service in the last TacticalStep, now in the tactical view, and those that
    /// left it: gone into refit, left with no crew, retired or sold. A ship back from refit arrives again.</summary>
    public List<Unit> TacticalArrivals = new List<Unit>();
    public List<Unit> TacticalDepartures = new List<Unit>();

    static bool Same(double a, double b) => double.IsNaN(a) ? double.IsNaN(b) : Math.Abs(a - b) < 1e-6;

    /// <summary>Runs the clock on by the game minutes a tactical view ran that did not step the clock as it went, to the
    /// nearest step.</summary>
    void CatchUp(int minutes)
    {
        for (int steps = (minutes + Tuning.StepMinutes / 2) / Tuning.StepMinutes; steps > 0 && AtWar; steps--)
            TacticalStep(Array.Empty<(int, double, double)>());
    }

    void WarStep()
    {
        double share = (double)Tuning.StepMinutes / Tuning.MinutesPerDay;
        StepLanding(Tuning.StepMinutes / 60.0);
        if (WarMinute % 60 == 0)
        {
            Reembark();
            if (!PlayAttacker)
            {
                AttackerOrders();
                LandingOrders();
            }
            if (ComputerDefends) DefenderOrders();
            JoinOrders();
            PatrolOrders();
            MinelayingOrders();
        }
        double hours = Tuning.StepMinutes / 60.0;
        Move(Player, hours);
        Move(Neighbour, hours);
        FuelOrders(Player);
        FuelOrders(Neighbour);
        Sweep(share);
        LayMines();
        Search(Player, Neighbour, share);
        Search(Neighbour, Player, share);
        SearchSubmarines(Player, Neighbour);
        SearchSubmarines(Neighbour, Player);
        AirStep();
    }

    // ---------- Midnight ----------

    /// <summary>The first accounts of a day of war or ceasefire: money, upkeep, readiness, deliveries, and in a ceasefire,
    /// repairs. In war, the weather, politics and supply.</summary>
    void StartOfDay()
    {
        WarDay++;
        foreach (var side in new[] { Player, Neighbour })
        {
            // Each side's income falls with the income its damaged sites no longer bring in, and with its trade that does not
            // sail; the defender's also while the attacker controls its trade's way.
            side.Treasury += (side == Player ? PlayerBudget : side.BudgetPerYear) * Tuning.WarBudgetFactor / 365 * SiteIncomeShare(side)
                             * (1 - TradeIncomeLost(side)) * (side == Player ? TradeShare : 1);
            PayRunning(side, 1.0 / 365);
            DriftReadiness(side, 1.0 / 30);
            if (WarDay % 30 == 0) { Deliver(side, 1); DeliverStock(side, 1); PayDebts(side); FitCosts(side); if (side == Computer) PlaceComputerSites(); }
            TrainCrews(side, 1.0 / 365);
            Upkeep(side);
            AircraftAvailability(side);
        }
        if (!PlayAttacker && WarDay % 30 == 0) NeighbourBuys();
        if (ComputerDefends)
        {
            if (WarDay % 30 == 0) defender.Deploy(this);
            defender.Air(this);
        }
        SpareParts();
        SitesDay();

        if (Phase == Phase.Ceasefire)
        {
            foreach (var side in new[] { Player, Neighbour })
            {
                Repair(side, anywhere: true);
                foreach (var u in side.Afloat) { u.DaysAtSea = 0; u.Fuel = 1; u.ChaffLeft = 1; Rearm(side, u); }
            }
            if (--CeasefireDaysLeft > 0) return;
            Phase = Phase.War;
            Pressure = 0;
            Say("The ceasefire ends. The war resumes.", LogKind.War);
        }

        lostBeforeToday = Neighbour.ValueLost;
        DrawWeather();
        WarPolitics();
        CheckBaseRights();
        NeutralShipping();
        TradeDay();
        SupplyOrders(Player);
        SupplyOrders(Neighbour);
        AssignCarriers(Player);
        AssignCarriers(Neighbour);
    }

    /// <summary>The last accounts of a day of war: repairs, rearming in port, control of the sea, landings, the enemy's aim
    /// and will, and the end of the war or a ceasefire.</summary>
    void EndOfDay()
    {
        foreach (var side in new[] { Player, Neighbour })
        {
            Repair(side, anywhere: false);
            foreach (var u in side.Afloat.Where(u => !u.Item.IsAircraft && (AtAnchorage(side, u) || u.Item.IsShore)))
                Rearm(side, u);
        }

        // Every plan needs control of the sea: the power to destroy there, while the player has none.
        UpdateControl();
        Land();
        bool met = AimMet(out string how);
        // The attacker's will falls with the day's losses: its ships' value lost, and on its own, the change since the last
        // day's end in the will its damaged economic sites take (SiteWillLoss), which repairs give back.
        Will -= (Tuning.WillLossPerDay + (Neighbour.ValueLost - lostBeforeToday) / Math.Max(1, resolveAtWarStart * 2))
                * (WarPlan == Plan.Strike ? Tuning.StrikeWillFactor : 1)
                + SiteWillLoss - siteLostBeforeToday
                + TradeIncomeLost(Neighbour) * Tuning.WillWearPerIncomeLost;
        siteLostBeforeToday = SiteWillLoss;

        if (met) End(false, $"{how} You have lost the war.", $"{how} You have won the war.");
        else if (Will <= 0) End(true, $"{AttackerName(true)} gives up. You have won the war.", "Your government gives up the war. You have lost the war.");
        else if (!Neighbour.Afloat.Any(u => u.Item.IsWarship) && Neighbour.Orders.Count == 0)
            End(true, $"{AttackerName(true)} has no warships left. You have won the war.", "You have no warships left. You have lost the war.");
        else if (Pressure >= 1)
        {
            // The last forced ceasefire ends the war as it stands. The attacker has not met its aim, so it has lost.
            Ceasefires++;
            if (Ceasefires >= Tuning.CeasefiresToEndWar)
            {
                End(true, $"Outside powers impose a lasting ceasefire. {AttackerName(true)} has not got what it wanted. You have won the war.",
                    "Outside powers impose a lasting ceasefire before you met your aim. You have lost the war.");
                return;
            }
            Phase = Phase.Ceasefire;
            CeasefireDaysLeft = Tuning.CeasefireDays;
            LandAllFlights();
            Say($"Outside pressure forces a ceasefire for {Tuning.CeasefireDays} days. Both sides repair and rearm. If pressure forces another, the war ends as it stands.", LogKind.War);
        }
    }

    // ---------- Movement ----------

    /// <summary>A unit whose zone was changed by an order, not by sailing, moves to the middle of its new zone.</summary>
    void Place(Unit u)
    {
        if (u.PlacedIn == u.Zone) return;
        // A ship placed at its home port takes its berth.
        if (u.Zone == HomePort(SideOf(u)) && BerthFor(u) is (double, double) berth) (u.X, u.Y) = berth;
        else if (u.Zone >= 0 && u.Zone < Theatre.Areas.Count && u.Zone != Theatre.Passage)
            (u.X, u.Y) = Theatre.Middle(u.Zone);
        u.PlacedIn = u.Zone;
    }

    /// <summary>Where a unit is going in its destination: the point it was sent to there, or the area's middle. Ships sent
    /// back to their station by the rules, to refuel or lay mines, go to the middle.</summary>
    (double x, double y) Goal(Unit u)
    {
        var goal = u.Destination == u.Station && !double.IsNaN(u.GoX) ? (u.GoX, u.GoY) : HarbourGoal(u) ?? Theatre.Middle(u.Destination);
        return Allowed(SideOf(u), u, goal);
    }

    /// <summary>
    /// The points a ship will sail through to carry out its orders, in km on the map: the middle of each area on its route,
    /// then the point it was sent to. Empty if it is there already. The route stops short of a long passage, which a ship
    /// starts only from the campaign view.
    /// </summary>
    public List<(double x, double y)> PathOf(Unit u) => PathAndStops(u).path;

    /// <summary>A ship's route, as PathOf gives it, with where each stop is in it: the index of the point that ends the leg
    /// to its destination, then of each point that ends a leg to a stop after it.</summary>
    public (List<(double x, double y)> path, List<int> stops) PathAndStops(Unit u)
    {
        var path = PathTo(u, u.Destination);
        var stops = new List<int>();
        if (path.Count > 0) stops.Add(path.Count - 1);
        if (u.Route.Count == 0) return (path, stops);
        // Each stop after the destination, from the end of the leg before it.
        var (x, y, zone) = (u.X, u.Y, u.Zone);
        (u.X, u.Y, u.Zone) = path.Count > 0 ? (path[^1].x, path[^1].y, u.Destination) : (u.X, u.Y, u.Zone);
        try
        {
            foreach (var (z, sx, sy) in u.Route)
            {
                var leg = PathBetween(u.Zone, u.X, u.Y, z, sx, sy, ClosedWaters(SideOf(u)));
                path.AddRange(leg);
                if (leg.Count > 0)
                {
                    (u.X, u.Y) = leg[^1];
                    stops.Add(path.Count - 1);
                }
                u.Zone = z;
            }
        }
        finally { (u.X, u.Y, u.Zone) = (x, y, zone); }
        return (path, stops);
    }

    /// <summary>The points from a place in one area to a point in another, through the middles of the areas between.</summary>
    List<(double x, double y)> PathBetween(int from, double fx, double fy, int to, double tx, double ty, Realm barred = Realm.Open)
    {
        var path = new List<(double, double)>();
        if (double.IsNaN(tx)) (tx, ty) = (Theatre.Areas[to].X, Theatre.Areas[to].Y);
        if (Theatre.Nav() is Navigation nav) return Math.Abs(fx - tx) + Math.Abs(fy - ty) < 0.5 ? path : nav.Path(fx, fy, tx, ty, barred);
        int at = from;
        for (int legs = 0; at != to && legs < 40; legs++)
        {
            int next = Theatre.Towards(at, to);
            if (next == at || Theatre.DaysBetween(at, next) > 1) return path;
            path.Add((Theatre.Areas[next].X, Theatre.Areas[next].Y));
            at = next;
        }
        if (Math.Abs(fx - tx) + Math.Abs(fy - ty) >= 0.5) path.Add((tx, ty));
        return path;
    }

    /// <summary>The points a ship would sail through if ordered to an area, without giving the order: for a preview.</summary>
    public List<(double x, double y)> PathTo(Unit u, int destination)
    {
        var path = new List<(double, double)>();
        if (u.Item.IsAircraft || u.Item.IsShore || u.Crew == Crew.None || u.InRefit || !Theatre.IsSea(u.Zone)) return path;
        if (destination < 0 || destination >= Theatre.Areas.Count) return path;
        var (goX, goY) = destination == u.Destination ? Goal(u) : (Theatre.Areas[destination].X, Theatre.Areas[destination].Y);
        if (Theatre.Nav() is Navigation nav)
            return Math.Abs(u.X - goX) + Math.Abs(u.Y - goY) < 0.5 ? path : nav.Path(u.X, u.Y, goX, goY, ClosedWaters(SideOf(u)));
        int at = u.Zone;
        for (int legs = 0; at != destination && legs < 40; legs++)
        {
            int next = Theatre.Towards(at, destination);
            if (next == at || Theatre.DaysBetween(at, next) > 1) return path;
            path.Add((Theatre.Areas[next].X, Theatre.Areas[next].Y));
            at = next;
        }
        if (Math.Abs(u.X - goX) + Math.Abs(u.Y - goY) >= 0.5) path.Add((goX, goY));
        return path;
    }

    /// <summary>The points a ship would sail through if ordered to a point on the map, without giving the order: for a
    /// preview.</summary>
    public List<(double x, double y)> PathToPoint(Unit u, double x, double y)
    {
        if (u.Item.IsAircraft || u.Item.IsShore || u.Crew == Crew.None || u.InRefit || !Theatre.IsSea(u.Zone)) return new List<(double, double)>();
        return PathBetween(u.Zone, u.X, u.Y, Theatre.AreaAt(x, y), x, y, ClosedWaters(SideOf(u)));
    }

    /// <summary>A unit's speed on passage, in knots: its cruising speed, or the typical one if none is known.</summary>
    public static double CruiseKnots(Unit u) => Knots(u);

    /// <summary>A unit's speed on passage, in knots: its cruising speed, or the typical one if none is known.</summary>
    static double Knots(Unit u) => u.OrderedKnots > 0.5 ? u.OrderedKnots : u.FleetKnots > 0.5 ? u.FleetKnots : OwnKnots(u);

    /// <summary>A unit's own cruising speed, whatever speed it is ordered to or its group sails at.</summary>
    static double OwnKnots(Unit u) => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots;

    static double KmPerDay(Unit u) => Knots(u) * Tuning.KmPerNauticalMile * 24;

    /// <summary>Moves a unit up to some km towards a point. Returns the km it has left over once there.</summary>
    static double Advance(Unit u, double x, double y, double km)
    {
        double dx = x - u.X, dy = y - u.Y, d = Math.Sqrt(dx * dx + dy * dy);
        if (d <= km) { (u.X, u.Y) = (x, y); return km - d; }
        u.X += dx / d * km;
        u.Y += dy / d * km;
        return 0;
    }

    double KmTo(Unit u, int area) => Math.Sqrt(Math.Pow(Theatre.Areas[area].X - u.X, 2) + Math.Pow(Theatre.Areas[area].Y - u.Y, 2));

    /// <summary>
    /// Ships sail towards their orders for some hours at their cruising speed. They pass from area to area along the
    /// shortest route, entering an area once nearer its middle than the last one's. A long passage takes a ship off the map
    /// until it arrives, and it sets out only with fuel for it, or with a supply ship alongside. Small craft shelter in
    /// rough seas. The attacker's ships may hit mines as they enter an area.
    /// </summary>
    void Move(Side side, double hours)
    {
        foreach (var u in side.Afloat)
        {
            if (u.Item.IsAircraft || played != null && played.Contains(u) && !jumping) continue;
            Place(u);
            if (u.Item.IsShore) continue;
            var (x, y) = (u.X, u.Y);
            double sailed = MoveOne(side, u, hours);
            Burn(side, u, double.IsNaN(sailed) ? Math.Sqrt((u.X - x) * (u.X - x) + (u.Y - y) * (u.Y - y)) : sailed, hours);
        }
        if (AtWar) MineChecks(side);
    }

    /// <summary>Moves one ship for some hours. Returns the km it sailed on a real place's map, or NaN on a map of areas only,
    /// where the distance is measured from where it started.</summary>
    double MoveOne(Side side, Unit u, double hours)
    {
        {
            if (u.Crew == Crew.None || u.InRefit || u.ArrivesDay > Today) return 0;
            if (Fuel.Burns(u.Item) && u.Fuel <= 0) return 0;
            bool passage = Theatre.Passage >= 0 && u.Zone == Theatre.Passage;
            var (goX, goY) = Goal(u);
            if (!passage && u.Route.Count > 0 && !u.Refuelling && u.Zone == u.Destination && Math.Abs(u.X - goX) + Math.Abs(u.Y - goY) < 0.01)
            {
                NextStop(u);
                (goX, goY) = Goal(u);
            }
            if (!passage && u.Zone == u.Destination && Math.Abs(u.X - goX) + Math.Abs(u.Y - goY) < 0.01) return 0;
            if (!passage && Rough && u.Item.Kind == "boat") return 0;
            double speedFactor = (!passage && SeaState == 5 && u.Item.Kind == "boat" ? 0.75 : 1.0)
                * (u.PropulsionDamaged ? 0.5 : 1.0);
            double km = Knots(u) * speedFactor * Tuning.KmPerNauticalMile * hours;
            if (!passage && Theatre.Nav() is Navigation nav) return Sail(side, u, nav, goX, goY, km);
            for (int legs = 0; km > 1e-6 && legs < 20 && !u.Sunk; legs++)
            {
                if (Theatre.Passage >= 0 && u.Zone == Theatre.Passage)
                {
                    km = Advance(u, Theatre.Areas[u.PassageTo].X, Theatre.Areas[u.PassageTo].Y, km);
                    u.PassageDaysLeft = (int)Math.Ceiling(KmTo(u, u.PassageTo) / KmPerDay(u));
                    if (u.PassageDaysLeft == 0) u.Zone = u.PlacedIn = u.PassageTo;
                    continue;
                }
                if (u.Zone == u.Destination)
                {
                    km = Advance(u, goX, goY, km);
                    break;
                }
                int next = Theatre.Towards(u.Zone, u.Destination);
                if (next == u.Zone) break;
                if (Theatre.DaysBetween(u.Zone, next) > 1)
                {
                    // A long passage starts from the middle of the area, with fuel for it.
                    km = Advance(u, Theatre.Areas[u.Zone].X, Theatre.Areas[u.Zone].Y, km);
                    if (km <= 0) break;
                    double days = Theatre.DistanceKm(u.Zone, next) / KmPerDay(u);
                    bool escorted = u.Item.IsSupply || side.Afloat.Any(s => CanRefuel(s, u));
                    if (!escorted && !CanStayOut(u, days)) break;
                    u.PassageTo = next;
                    u.PassageDaysLeft = (int)Math.Ceiling(days);
                    u.Zone = u.PlacedIn = Theatre.Passage;
                    continue;
                }
                km = Advance(u, Theatre.Areas[next].X, Theatre.Areas[next].Y, km);
                if (KmTo(u, next) < KmTo(u, u.Zone))
                {
                    u.Zone = u.PlacedIn = next;
                }
            }
        }
        return double.NaN;
    }

    /// <summary>Each ship's route round the land to the point it is heading for, kept until the point changes. Not saved:
    /// a save replays the campaign, which rebuilds the routes the same way.</summary>
    readonly Dictionary<Unit, (double goX, double goY, Realm barred, List<(double x, double y)> points)> routes = new();

    /// <summary>
    /// Sails a ship some km along its route round the land on a real place's map. Its area is the one whose middle is
    /// nearest, checked every few km, so it passes through each area on the way. The attacker's surface ships may hit
    /// mines as they enter an area. On arrival it is in the area it was sent to. Returns the km sailed.
    /// </summary>
    double Sail(Side side, Unit u, Navigation nav, double goX, double goY, double km)
    {
        var barred = ClosedWaters(side);
        if (!routes.TryGetValue(u, out var route) || !Same(route.goX, goX) || !Same(route.goY, goY) || route.barred != barred
            || route.points.Count > 0 && !nav.Clear(u.X, u.Y, route.points[0].x, route.points[0].y))
        {
            route = (goX, goY, barred, nav.Path(u.X, u.Y, goX, goY, barred));
            routes[u] = route;
        }
        double sailed = 0;
        while (km > 1e-6 && route.points.Count > 0 && !u.Sunk)
        {
            var (fx, fy) = (u.X, u.Y);
            var (px, py) = route.points[0];
            double left = Advance(u, px, py, km);
            double leg = km - left;
            sailed += leg;
            if (Math.Abs(u.X - px) + Math.Abs(u.Y - py) < 1e-6) route.points.RemoveAt(0);
            // The areas passed on this leg, every 5 km.
            int samples = Math.Max(1, (int)Math.Ceiling(leg / 5));
            for (int i = 1; i <= samples && !u.Sunk; i++)
            {
                double t = (double)i / samples;
                int area = route.points.Count == 0 && i == samples ? u.Destination : Theatre.AreaAt(fx + (u.X - fx) * t, fy + (u.Y - fy) * t);
                if (area == u.Zone) continue;
                u.Zone = u.PlacedIn = area;
            }
            km = left;
        }
        if (route.points.Count == 0)
        {
            (u.X, u.Y) = (goX, goY);
            u.Zone = u.PlacedIn = u.Destination;
            routes.Remove(u);
        }
        return sailed;
    }

    // ---------- Fuel ----------

    /// <summary>The share of fuel left, or of days at sea for a ship whose fuel is not counted; NaN if neither applies.</summary>
    public static double FuelShare(Unit u) =>
        u.Item.IsAircraft ? (u.Flight != null ? u.Flight.FuelLeft : double.NaN)
        : Fuel.Burns(u.Item) ? u.Fuel
        : (u.Item.IsSurface || u.Item.IsSubmarine) && u.Item.EnduranceDays > 0 ? Math.Clamp(1 - u.DaysAtSea / u.Item.EnduranceDays, 0, 1)
        : double.NaN;

    /// <summary>How far a ship can sail at its cruising speed before it is down to its reserve, in nautical miles; NaN for a
    /// ship whose fuel is not counted.</summary>
    public static double RangeNm(Unit u) =>
        Fuel.Burns(u.Item) ? Fuel.Hours(u.Item, u.Fuel - Tuning.FuelReserveShare, Knots(u)) * Knots(u) : double.NaN;

    /// <summary>What the fuel left lasts, one line each: at cruising speed, stopped, and the range to the reserve.</summary>
    public static List<string> FuelLasts(Unit u)
    {
        var lines = new List<string>();
        if (u.Item.IsAircraft && u.Flight != null)
        {
            var f = u.Flight;
            double km = f.FuelLeft * 2 * f.Planes.Min(p => p.Item.RadiusKm);
            lines.Add($"{km / (f.Knots * Tuning.KmPerNauticalMile) * 60:0} min at {f.Knots:0} kn");
            double loiter = f.Planes.Min(p => p.Item.StationKnots);
            if (loiter < f.Knots) lines.Add($"{km / (loiter * Tuning.KmPerNauticalMile) * 60:0} min at {loiter:0} kn");
        }
        else if (Fuel.Burns(u.Item))
        {
            lines.Add($"{Fuel.Hours(u.Item, u.Fuel, Knots(u)) / 24:0.0} days at {Knots(u):0} kn");
            lines.Add($"{Fuel.Hours(u.Item, u.Fuel, 0) / 24:0.0} days stopped");
            lines.Add($"Range {Math.Max(0, RangeNm(u)):N0} nm to the reserve");
        }
        else if (u.Item.EnduranceDays > 0)
            lines.Add($"{Math.Max(0, u.Item.EnduranceDays - u.DaysAtSea):0} days at sea left");
        return lines;
    }

    /// <summary>
    /// A ship at sea burns fuel for the hours gone, at the speed it made over them: km sailed ÷ hours. A ship stopped burns its
    /// hotel load. Ships in a friendly port, laid up or in refit burn nothing.
    /// </summary>
    void Burn(Side side, Unit u, double km, double hours)
    {
        if (!Fuel.Burns(u.Item) || u.Sunk || u.Crew == Crew.None || u.InRefit || InPort(side, u)) return;
        double knots = km / Tuning.KmPerNauticalMile / hours;
        u.Fuel = Math.Max(0, u.Fuel - Fuel.ShareAnHour(u.Item, knots) * hours);
    }

    /// <summary>Whether a ship has fuel to stay at sea some more days at its cruising speed and still keep its reserve.</summary>
    bool CanStayOut(Unit u, double days)
    {
        if (!Fuel.Burns(u.Item))
            return u.Item.EnduranceDays <= 0 || days <= u.Item.EnduranceDays - u.DaysAtSea;
        return Fuel.Hours(u.Item, u.Fuel - Tuning.FuelReserveShare, Knots(u)) >= days * 24;
    }

    /// <summary>The km a ship must sail to the nearest friendly port: on a real map by sea, round the land; otherwise to its
    /// area's middle, then along the route.</summary>
    double KmToPort(Side side, Unit u)
    {
        int port = NearestPort(side, u.Zone);
        if (Theatre.Nav() is Navigation nav)
        {
            var (px, py) = Theatre.Middle(port);
            double sea = nav.KmBySea(u.X, u.Y, px, py);
            if (!double.IsInfinity(sea)) return sea;
        }
        double km = Math.Sqrt(Math.Pow(Theatre.Areas[u.Zone].X - u.X, 2) + Math.Pow(Theatre.Areas[u.Zone].Y - u.Y, 2));
        for (int at = u.Zone, legs = 0; at != port && legs < 100; legs++)
        {
            int next = Theatre.Towards(at, port);
            if (next == at) break;
            km += Theatre.DistanceKm(at, next);
            at = next;
        }
        return km;
    }

    /// <summary>
    /// The fuel a ship keeps back: enough to reach the nearest friendly port at its cruising speed, and FuelReserveShare more.
    /// </summary>
    public double ReserveFuel(Side side, Unit u)
    {
        if (!Fuel.Burns(u.Item) || u.Zone == Theatre.Passage) return 0;
        double knots = Knots(u);
        double hours = KmToPort(side, u) / Tuning.KmPerNauticalMile / knots;
        return Fuel.ShareAnHour(u.Item, knots) * hours + Tuning.FuelReserveShare;
    }

    /// <summary>Each step, ships whose fuel has fallen to their reserve head for the nearest friendly port.</summary>
    void FuelOrders(Side side)
    {
        var low = new List<Unit>();
        var warn = new List<Unit>();
        foreach (var u in side.Afloat.Where(u => Fuel.Burns(u.Item) && !u.Refuelling && !u.Sunk && u.Zone != Theatre.Passage && !InPort(side, u)))
        {
            double reserve = ReserveFuel(side, u);
            if (u.Fuel > reserve)
            {
                // The player hears in good time that a ship will soon have to turn for home.
                double perHour = Fuel.ShareAnHour(u.Item, Knots(u));
                if (side == Human && !u.FuelWarned && perHour > 0 && (u.Fuel - reserve) / perHour <= Tuning.FuelWarningHours)
                {
                    u.FuelWarned = true;
                    warn.Add(u);
                }
                continue;
            }
            // A supply ship alongside fills it up at midnight.
            if (side.Afloat.Any(s => CanRefuel(s, u))) continue;
            u.Refuelling = true;
            u.Destination = NearestPort(side, u.Zone);
            low.Add(u);
        }
        if (side == Human && warn.Count > 0)
            Say($"Fuel for {Tuning.FuelWarningHours} hours more, then home: {string.Join(", ", warn.GroupBy(u => u.Item.Name).Select(g => g.Count() == 1 ? g.First().Name : $"{g.Count()} {g.Key}"))}.", LogKind.Fuel, warn[0].Zone);
        if (side == Human && low.Count > 0)
            Say($"Low on fuel, heading for port: {string.Join(", ", low.GroupBy(u => u.Item.Name).Select(g => g.Count() == 1 ? g.First().Name : $"{g.Count()} {g.Key}"))}.", LogKind.Fuel, low[0].Zone);
    }

    // ---------- Searching ----------

    /// <summary>
    /// How far a unit sees ships: its sea-search radar, cut by the horizon from its height. A submarine hears ships by its
    /// passive sonar, out to its rated range, or sees them to its periscope's horizon if that is further. An aircraft with
    /// no sea-search radar searches by eye.
    /// </summary>
    static double Reach(Unit u)
    {
        if (u.Item.IsAircraft) return u.Item.SurfaceRadarKm > 0 ? Math.Min(u.Item.SurfaceRadarKm, Tuning.AircraftHorizonKm) : Tuning.AircraftEyeKm;
        if (u.Item.IsSubmarine) return Math.Max(Tuning.SubmarineHorizonKm, u.Item.SonarPassiveKm);
        double reach = Math.Min(u.Item.SurfaceRadarKm, u.Item.IsShore ? Tuning.ShoreHorizonKm : Tuning.ShipHorizonKm);
        return u.SensorsDamaged ? reach * 0.5 : reach;
    }

    /// <summary>
    /// A side looks for the enemy's surface ships. Every ship, submarine and shore site it has, and every flight in the air,
    /// searches from where it is, out to its reach. Each step, an enemy ship within a searcher's reach is seen with the
    /// searcher's readiness as the chance. The defender's coast watchers also report ships off its coast, with a chance a day
    /// spread over the day's steps. Diesel submarines' masts are searched for apart (SearchMasts).
    /// </summary>
    void Search(Side side, Side enemy, double share)
    {
        SearchMasts(side, enemy);
        var targets = enemy.Afloat.Where(u => u.Item.IsSurface && Theatre.IsSea(u.Zone)).ToList();
        if (targets.Count == 0) return;
        var eyes = new List<(double x, double y, double reach, double chance)>();
        foreach (var u in side.Afloat)
        {
            if (u.Item.IsAircraft || !Theatre.IsSea(u.Zone) || u.Crew == Crew.None) continue;
            double reach = Reach(u);
            if (reach > 0 && u.Readiness > 0) eyes.Add((u.X, u.Y, reach, u.Readiness));
        }
        foreach (var f in Flights.Where(f => f.Side == side))
            foreach (var plane in f.Planes.Where(p => !p.Sunk))
                eyes.Add((f.X, f.Y, Reach(plane), plane.Readiness));
        double coastChance = IsDarkOrPoorVis ? Tuning.CoastWatchChance * 0.5 : Tuning.CoastWatchChance;
        double coastMiss = Math.Pow(1 - coastChance, share);
        foreach (var t in targets)
        {
            double miss = 1;
            foreach (var (x, y, reach, chance) in eyes)
                if ((t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y) <= reach * reach) miss *= 1 - chance;
            if (side == Player && CoastWatchersSee(t)) miss *= coastMiss;
            if (miss < 1 && rng.NextDouble() >= miss) Spot(side, new[] { t });
        }
    }

    /// <summary>
    /// A side looks for the enemy's diesel submarines' masts this step. A submarine snorkels for the share of its time its
    /// speed calls for (Item.SnorkelShare), and creeps on station at Item.QuietKnots. Each ship and each aircraft in the
    /// air whose radar the game lets see periscopes sweeps a lane twice its reach against a mast (Item.MastRadarKm)
    /// wide, cut by the sea's clutter (MastClutter), at its search speed, across the area it is in. It finds a
    /// snorkelling submarine in that area with chance 1 - e^(-snorkel share × area swept ÷ the area's size × its
    /// readiness), the same rate the planner foresees (Planning.PatrolSurvival).
    /// </summary>
    void SearchMasts(Side side, Side enemy)
    {
        var targets = enemy.Afloat.Where(u => u.Item.IsSubmarine && u.Item.Battery != null && !u.Item.Nuclear && !u.Sunk
                                              && Theatre.IsSea(u.Zone) && u.ArrivesDay <= Today).ToList();
        if (targets.Count == 0) return;
        double hours = Tuning.StepMinutes / 60.0, clutter = MastClutter(SeaState);
        // Each eye: the area it searches and the km² it sweeps this step, times its readiness.
        var eyes = new List<(int zone, double swept)>();
        foreach (var u in side.Afloat.Where(u => !u.Item.IsAircraft && u.Item.MastRadarKm > 0 && Theatre.IsSea(u.Zone)
                                                 && u.Crew != Crew.None && u.Readiness > 0))
            eyes.Add((u.Zone, 2 * u.Item.MastRadarKm * clutter * u.Item.CruiseKnots * Tuning.KmPerNauticalMile * hours * u.Readiness));
        foreach (var f in Flights.Where(f => f.Side == side))
            foreach (var plane in f.Planes.Where(p => !p.Sunk && p.Item.MastRadarKm > 0))
                eyes.Add((f.Zone, 2 * plane.Item.MastRadarKm * clutter * plane.Item.StationKnots * Tuning.KmPerNauticalMile * hours * plane.Readiness));
        if (eyes.Count == 0) return;
        foreach (var t in targets)
        {
            double share = t.Item.SnorkelShare(t.Zone == t.Destination ? t.Item.QuietKnots : Knots(t));
            if (share <= 0) continue;
            double size = Math.Max(1, Theatre.Areas[t.Zone].WidthKm * Theatre.Areas[t.Zone].WidthKm);
            double swept = eyes.Where(e => e.zone == t.Zone).Sum(e => e.swept);
            if (swept > 0 && rng.NextDouble() < 1 - Math.Exp(-share * swept / size)) Spot(side, new[] { t });
        }
    }

    /// <summary>
    /// A side listens for the enemy's submarines at sea, every step of war away from the tactical view, where the game's
    /// sensors do this. Each of its ships and submarines with a sonar listens: see WeaponReach.HearsKm. A ship also searches with
    /// active sonar. A submarine on station creeps at Item.QuietKnots; one on its way is louder, at its transit speed.
    /// A diesel submarine is louder still for the share of the time it snorkels (WeaponReach.FindChance).
    /// Each step, each listener finds an enemy submarine with Tuning.SonarSearchChance times its readiness as the chance,
    /// less as the submarine lies further beyond its hearing. Aircraft hunt submarines in the air staff's rules.
    /// </summary>
    void SearchSubmarines(Side side, Side enemy)
    {
        var targets = enemy.Afloat.Where(u => u.Item.IsSubmarine && Theatre.IsSea(u.Zone) && !u.Sunk && u.ArrivesDay <= Today).ToList();
        if (targets.Count == 0) return;
        var ears = side.Afloat.Where(u => !u.Item.IsAircraft && !u.Item.IsShore && (u.Item.SonarActiveKm > 0 || u.Item.SonarPassiveKm > 0)
                                          && Theatre.IsSea(u.Zone) && u.Crew != Crew.None && !u.InRefit && u.Readiness > 0 && u.ArrivesDay <= Today).ToList();
        foreach (var t in targets)
        {
            double depthM = Theatre.Areas[t.Zone].DepthM;
            var (layerStrength, _) = SeaTemperature.Layer(Theatre.Place?.Name, Now, depthM, SeaState);
            bool snork = snorkelingNow.Contains(t.Id);
            double knots = t.Zone == t.Destination ? t.Item.QuietKnots : Knots(t), miss = 1;
            if (snork) knots = Math.Max(knots, 12.0); // Diesel snorkeling is acoustically loud.
            foreach (var u in ears)
            {
                miss *= 1 - WeaponReach.FindChance(u, t, knots, Tuning.SonarSearchChance, depthM, layerStrength, SeaState, Knots(u));
                // Radar detection of an exposed snorkel mast by nearby surface ships (clutter-degraded in rough seas).
                if (snork && u.Item.IsSurface && u.Item.MastRadarKm > 0)
                {
                    double dx = u.X - t.X, dy = u.Y - t.Y;
                    double reach = u.Item.MastRadarKm * (SeaState >= 5 ? 0.7 : 1.0);
                    if (dx * dx + dy * dy <= reach * reach) miss *= 1 - Math.Clamp(0.25 * u.Readiness, 0.05, 0.35);
                }
            }
            if (snork)
            {
                // Airborne maritime patrol / ASW flights in the area have a radar find chance against a snorkel mast.
                foreach (var f in Flights)
                    if (f.Side == side && Theatre.AreaAt(f.X, f.Y) == t.Zone && f.Mission == Mission.Patrol)
                        miss *= 1 - 0.18;
            }
            if (miss < 1 && rng.NextDouble() >= miss) Spot(side, new[] { t });
        }
    }

    /// <summary>Whether the player's coast watchers can see an enemy ship: on a real map, within the range the game lets it
    /// be identified by eye of the player's land; otherwise in an area off the player's coast.</summary>
    bool CoastWatchersSee(Unit t) => Theatre.Nav() is Navigation nav
        ? nav.KmFromDefenderLand(t.X, t.Y) <= t.Item.VisualIdKm
        : Theatre.IsDefenderCoast(t.Zone);

    /// <summary>A side sees enemy units now, where they are.</summary>
    void Spot(Side side, IEnumerable<Unit> units)
    {
        if (!contacts.TryGetValue(side, out var seen)) contacts[side] = seen = new Dictionary<Unit, Contact>();
        foreach (var u in units)
        {
            if (!seen.TryGetValue(u, out var c)) seen[u] = c = new Contact { Unit = u };
            (c.Zone, c.X, c.Y, c.Minute, c.Strength) = (u.Zone, u.X, u.Y, WarMinute, u.Strength);
        }
    }

    bool Fresh(Contact c) => !c.Unit.Sunk && WarMinute - c.Minute <= Tuning.ContactMinutes;

    /// <summary>The enemy units a side has seen lately, with where and when it last saw each.</summary>
    public IEnumerable<Contact> ContactsOf(Side side) =>
        contacts.TryGetValue(side, out var seen) ? seen.Values.Where(Fresh) : Enumerable.Empty<Contact>();

    /// <summary>Whether a side has a current track on an enemy unit: seen this step or the last, good enough to fire at.</summary>
    bool Tracked(Side side, Unit enemy) =>
        contacts.TryGetValue(side, out var seen) && seen.TryGetValue(enemy, out var c) && !enemy.Sunk && WarMinute - c.Minute <= Tuning.StepMinutes;

    // ---------- Where fights start ----------

    /// <summary>The fights found in this step of a time jump. The rules do not fight them: the jump stops, and the game
    /// fights them. Cleared at the end of each step.</summary>
    readonly List<Engagement> fights = new List<Engagement>();
    int nextBattleId = 1;
    /// <summary>The war minute each unit last fought, as the game reports it.</summary>
    readonly Dictionary<Unit, int> lastFought = new Dictionary<Unit, int>();

    /// <summary>Whether a unit can open fire: it has anti-ship rounds, a warship's or coastal battery's gun or anti-submarine weapons, a crew,
    /// and is not sheltering or held back.</summary>
    bool CanOpenFire(Side side, Unit u) =>
        (u.Item.IsSurface || u.Item.IsBattery || u.Item.IsSubmarine) && Theatre.IsSea(u.Zone)
        && (u.RoundsOf(WeaponClass.AntiShip) > 0 || WeaponReach.FiresGuns(u.Item) || WeaponReach.AntiSubReach(u) > 0)
        && u.Crew != Crew.None && !u.InRefit && !(Rough && u.Item.Kind == "boat");

    /// <summary>Units that can take part in a battle: ships, submarines and shore sites at sea, not on passage.</summary>
    public IEnumerable<Unit> Fighters(Side side) =>
        side.Afloat.Where(u => !u.Item.IsAircraft && Theatre.IsSea(u.Zone) && u.Crew != Crew.None && !u.InRefit && u.ArrivesDay <= Today && !SiteAway(u));

    /// <summary>
    /// Finds where fights start, into fights. A fight starts when a unit that can fire has a current track on an enemy ship
    /// or submarine within the reach of a weapon that can hit it: see WeaponReach.Reaches. A tracked submarine is a target
    /// for ships with anti-submarine weapons and for submarines. Others join it: see Joins. Units that fought lately in the
    /// game do not start another fight between them for a while. The rules fight none of them: a time jump stops at the
    /// first, and the game fights it.
    /// </summary>
    void FindBattles()
    {
        var busy = new HashSet<Unit>(fights.SelectMany(e => e.Units));
        foreach (var (side, enemy) in new[] { (Player, Neighbour), (Neighbour, Player) })
        {
            var targets = enemy.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine) && Theatre.IsSea(u.Zone) && Tracked(side, u)).ToList();
            if (targets.Count == 0) continue;
            foreach (var shooter in side.Afloat.Where(u => CanOpenFire(side, u)).ToList())
            {
                if (busy.Contains(shooter)) continue;
                var target = targets.FirstOrDefault(t => !busy.Contains(t) && WeaponReach.Reaches(shooter, t, true)
                    && MayAttackAt(side, t.X, t.Y)
                    && !(Recent(shooter) && Recent(t)));
                if (target == null) continue;
                var e = Engage(shooter, target, busy);
                fights.Add(e);
                busy.UnionWith(e.Units);
            }
        }
    }

    bool Recent(Unit u) => lastFought.TryGetValue(u, out int at) && WarMinute - at < Tuning.BattleGapMinutes;

    /// <summary>A fight between a shooter and its target, with everyone within reach of either.</summary>
    Engagement Engage(Unit shooter, Unit target, HashSet<Unit> busy)
    {
        var members = new HashSet<Unit> { shooter, target };
        var free = Fighters(Player).Concat(Fighters(Neighbour)).Where(u => !busy.Contains(u) && !members.Contains(u)).ToList();
        for (bool grew = true; grew;)
        {
            grew = false;
            foreach (var u in free.ToList())
            {
                bool ours = Player.Units.Contains(u);
                if (!members.Any(m => Joins(u, m, Player.Units.Contains(m) == ours))) continue;
                members.Add(u);
                free.Remove(u);
                grew = true;
            }
        }
        double x = (shooter.X + target.X) / 2, y = (shooter.Y + target.Y) / 2;
        return new Engagement { Id = nextBattleId++, X = x, Y = y, Zone = Theatre.AreaAt(x, y), Minute = WarMinute, Units = members.ToList() };
    }

    /// <summary>
    /// Whether a unit joins a fight through one of its members:
    /// <list type="bullet">
    /// <item>a friend in formation with it, within Tuning.FormationKm, or one whose anti-air missiles cover it;</item>
    /// <item>an enemy that can fire on it, or that it can fire on, with a weapon that reaches and a track by the firer's
    /// side (WeaponReach.Reaches). A submarine reaches only as far as its torpedoes run, or its missiles with a track.</item>
    /// </list>
    /// Weapon range alone does not draw a unit in, so a fight does not chain across hundreds of km.
    /// </summary>
    bool Joins(Unit u, Unit member, bool friends)
    {
        if (friends) return WeaponReach.Km(u, member) <= Tuning.FormationKm || WeaponReach.Defends(u, member);
        var us = Player.Units.Contains(u) ? Player : Neighbour;
        var them = us == Player ? Neighbour : Player;
        return WeaponReach.Reaches(u, member, Tracked(us, member)) || WeaponReach.Reaches(member, u, Tracked(them, u));
    }
}

/// <summary>Where a fight starts or is fought: its middle, and every unit taking part.</summary>
public class Engagement
{
    public int Id;
    /// <summary>Its middle, in km on the map, the area there, and the war minute it began.</summary>
    public double X, Y;
    public int Zone, Minute;
    public List<Unit> Units;
}
