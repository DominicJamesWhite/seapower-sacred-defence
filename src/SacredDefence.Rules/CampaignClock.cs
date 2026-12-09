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
    /// <summary>The war minute it was last seen.</summary>
    public int Minute;
}

/// <summary>
/// The war runs on a clock, in steps of ten minutes.
/// <list type="bullet">
/// <item>Each step, ships sail towards their orders at their cruising speed, both sides search, aircraft fly, and fleets
/// that meet may fight. A battle stops the clock until it is settled.</item>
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
    /// <summary>The war minute of the last battle in each area.</summary>
    readonly Dictionary<int, int> lastBattle = new Dictionary<int, int>();
    /// <summary>What each side has seen of the other's units.</summary>
    readonly Dictionary<Side, Dictionary<Unit, Contact>> contacts = new Dictionary<Side, Dictionary<Unit, Contact>>();
    /// <summary>What the attacker had lost when the day began.</summary>
    double lostBeforeToday;
    /// <summary>Swept mines not yet counted whole, by area.</summary>
    readonly Dictionary<int, double> sweptCarry = new Dictionary<int, double>();

    public bool AtWar => Phase == Phase.War || Phase == Phase.Ceasefire;

    /// <summary>The time of day, in minutes after midnight.</summary>
    public int MinuteOfDay => WarMinute % Tuning.MinutesPerDay;

    /// <summary>The time of day as hours and minutes.</summary>
    public string Clock => $"{MinuteOfDay / 60:00}:{MinuteOfDay % 60:00}";

    /// <summary>
    /// Runs the war on by one step of ten minutes, or keeps midnight's accounts when midnight comes. Returns false, and does
    /// nothing, when not at war or while a battle waits to be settled: settle each in PendingBattles, by AutoBattle or by
    /// ApplyBattle, then step again.
    /// </summary>
    public bool Step()
    {
        if (!AtWar || PendingBattles.Count > 0) return false;
        // Midnight's accounts take a step of their own, which takes no time.
        if (WarMinute % Tuning.MinutesPerDay == 0 && WarMinute != lastMidnight)
        {
            lastMidnight = WarMinute;
            if (Phase == Phase.War) EndOfDay();
            if (AtWar) StartOfDay();
            return true;
        }
        if (Phase == Phase.War) WarStep();
        WarMinute += Tuning.StepMinutes;
        return true;
    }

    /// <summary>Runs the war on to the next midnight's accounts, settling every battle with the auto-resolve.</summary>
    public void AdvanceDay()
    {
        int day = WarDay;
        while (AtWar && WarDay == day)
        {
            foreach (int zone in PendingBattles.ToList()) AutoBattle(zone);
            Step();
        }
    }

    void WarStep()
    {
        double share = (double)Tuning.StepMinutes / Tuning.MinutesPerDay;
        if (WarMinute % 60 == 0)
        {
            AttackerOrders();
            LandingOrders();
            MinelayingOrders();
        }
        double hours = Tuning.StepMinutes / 60.0;
        Move(Player, hours);
        Move(Neighbour, hours);
        Sweep(share);
        LayMines();
        Search(Player, Neighbour, share);
        Search(Neighbour, Player, share);
        AirStep();
        FindBattles();
    }

    // ---------- Midnight ----------

    /// <summary>The first accounts of a day of war or ceasefire: money, upkeep, readiness, deliveries, and in a ceasefire,
    /// repairs. In war, the weather, politics and supply.</summary>
    void StartOfDay()
    {
        WarDay++;
        foreach (var side in new[] { Player, Neighbour })
        {
            side.Treasury += (side == Player ? PlayerBudget : side.BudgetPerYear) * Tuning.WarBudgetFactor / 365 * (side == Player ? TradeShare * (1 - OwnTradeLost * Tuning.BlockadeIncomeLoss) : 1);
            PayRunning(side, 1.0 / 365);
            DriftReadiness(side, 1.0 / 30);
            if (WarDay % 30 == 0) { Deliver(side, 1); DeliverStock(side, 1); PayDebts(side); }
            TrainCrews(side, 1.0 / 365);
            Upkeep(side);
            AircraftAvailability(side);
        }
        if (WarDay % 30 == 0) NeighbourBuys();
        SpareParts();

        if (Phase == Phase.Ceasefire)
        {
            foreach (var side in new[] { Player, Neighbour })
            {
                Repair(side, anywhere: true);
                foreach (var u in side.Afloat) { u.DaysAtSea = 0; Rearm(side, u); }
            }
            if (--CeasefireDaysLeft > 0) return;
            Phase = Phase.War;
            Pressure = 0;
            Say("The ceasefire ends. The war resumes.");
        }

        lostBeforeToday = Neighbour.ValueLost;
        DrawWeather();
        WarPolitics();
        CheckBaseRights();
        NeutralShipping();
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
            foreach (var u in side.Afloat.Where(u => !u.Item.IsAircraft && (FriendlyPort(side, u.Zone) || u.Item.IsShore)))
                Rearm(side, u);
        }

        // Every plan needs control of the sea: the power to destroy there, while the player has none.
        UpdateControl();
        Land();
        bool met = AimMet(out string how);
        Will -= (Tuning.WillLossPerDay + (Neighbour.ValueLost - lostBeforeToday) / Math.Max(1, resolveAtWarStart * 2))
                * (WarPlan == Plan.Strike ? Tuning.StrikeWillFactor : 1);
        Pressure += 1.0 / Tuning.DaysToCeasefire;

        if (met) End(false, $"{how} You have lost the war.");
        else if (Will <= 0) End(true, "The neighbour gives up. You have won the war.");
        else if (!Neighbour.Afloat.Any(u => u.Item.IsWarship) && Neighbour.Orders.Count == 0)
            End(true, "The neighbour has no warships left. You have won the war.");
        else if (Pressure >= 1)
        {
            Phase = Phase.Ceasefire;
            CeasefireDaysLeft = Tuning.CeasefireDays;
            Ceasefires++;
            Will = Math.Min(1, Will + Tuning.WillRecovery);
            LandAllFlights();
            Say($"Outside pressure forces a ceasefire for {Tuning.CeasefireDays} days. Both sides repair and rearm.");
        }
    }

    // ---------- Movement ----------

    /// <summary>A unit whose zone was changed by an order, not by sailing, moves to the middle of its new zone.</summary>
    void Place(Unit u)
    {
        if (u.PlacedIn == u.Zone) return;
        if (u.Zone >= 0 && u.Zone < Theatre.Areas.Count && u.Zone != Theatre.Passage)
            (u.X, u.Y) = (Theatre.Areas[u.Zone].X, Theatre.Areas[u.Zone].Y);
        u.PlacedIn = u.Zone;
    }

    /// <summary>Where a unit is going in its destination: the point it was sent to there, or the area's middle. Ships sent
    /// back to their station by the rules, to refuel or lay mines, go to the middle.</summary>
    (double x, double y) Goal(Unit u) => u.Destination == u.Station && !double.IsNaN(u.GoX)
        ? (u.GoX, u.GoY) : (Theatre.Areas[u.Destination].X, Theatre.Areas[u.Destination].Y);

    /// <summary>A unit's speed on passage, in knots: its cruising speed, or the typical one if none is known.</summary>
    static double Knots(Unit u) => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots;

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
            if (u.Item.IsAircraft) continue;
            Place(u);
            if (u.Item.IsShore) continue;
            if (u.Crew == Crew.None || u.InRefit) continue;
            bool passage = Theatre.Passage >= 0 && u.Zone == Theatre.Passage;
            var (goX, goY) = Goal(u);
            if (!passage && u.Zone == u.Destination && Math.Abs(u.X - goX) + Math.Abs(u.Y - goY) < 0.01) continue;
            if (!passage && Rough && u.Item.Kind == "boat") continue;
            double km = Knots(u) * Tuning.KmPerNauticalMile * hours;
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
                    bool escorted = u.Item.IsSupply || side.Afloat.Any(s => s.Item.IsSupply && s != u && s.Zone == u.Zone);
                    if (!escorted && u.Item.EnduranceDays > 0 && days > u.Item.EnduranceDays - u.DaysAtSea) break;
                    u.PassageTo = next;
                    u.PassageDaysLeft = (int)Math.Ceiling(days);
                    u.Zone = u.PlacedIn = Theatre.Passage;
                    continue;
                }
                km = Advance(u, Theatre.Areas[next].X, Theatre.Areas[next].Y, km);
                if (KmTo(u, next) < KmTo(u, u.Zone))
                {
                    u.Zone = u.PlacedIn = next;
                    if (side == Neighbour && u.Item.IsSurface) MineCheck(u);
                }
            }
        }
    }

    // ---------- Searching ----------

    /// <summary>
    /// How far a unit sees ships: its sea-search radar, cut by the horizon from its height. A submarine sees to its
    /// periscope's horizon. An aircraft with no sea-search radar searches by eye.
    /// </summary>
    static double Reach(Unit u)
    {
        if (u.Item.IsAircraft) return u.Item.SurfaceRadarKm > 0 ? Math.Min(u.Item.SurfaceRadarKm, Tuning.AircraftHorizonKm) : Tuning.AircraftEyeKm;
        if (u.Item.IsSubmarine) return Tuning.SubmarineHorizonKm;
        return Math.Min(u.Item.SurfaceRadarKm, u.Item.IsShore ? Tuning.ShoreHorizonKm : Tuning.ShipHorizonKm);
    }

    /// <summary>
    /// A side looks for the enemy's surface ships. Every ship, submarine and shore site it has, and every flight in the air,
    /// searches from where it is, out to its reach. Each step, an enemy ship within a searcher's reach is seen with the
    /// searcher's readiness as the chance. The defender's coast watchers also report ships off its coast, with a chance a day
    /// spread over the day's steps.
    /// </summary>
    void Search(Side side, Side enemy, double share)
    {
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
        double coastMiss = Math.Pow(1 - Tuning.CoastWatchChance, share);
        foreach (var t in targets)
        {
            double miss = 1;
            foreach (var (x, y, reach, chance) in eyes)
                if ((t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y) <= reach * reach) miss *= 1 - chance;
            if (side == Player && Theatre.IsDefenderCoast(t.Zone)) miss *= coastMiss;
            if (miss < 1 && rng.NextDouble() >= miss) Spot(side, new[] { t });
        }
    }

    /// <summary>A side sees enemy units now, where they are.</summary>
    void Spot(Side side, IEnumerable<Unit> units)
    {
        if (!contacts.TryGetValue(side, out var seen)) contacts[side] = seen = new Dictionary<Unit, Contact>();
        foreach (var u in units)
        {
            if (!seen.TryGetValue(u, out var c)) seen[u] = c = new Contact { Unit = u };
            (c.Zone, c.X, c.Y, c.Minute) = (u.Zone, u.X, u.Y, WarMinute);
        }
    }

    /// <summary>A side learns that enemy ships it saw in an area have left it.</summary>
    void Forget(Side side, int zone)
    {
        if (!contacts.TryGetValue(side, out var seen)) return;
        foreach (var c in seen.Values.Where(c => c.Zone == zone && c.Unit.Zone != zone).ToList()) seen.Remove(c.Unit);
    }

    bool Fresh(Contact c) => !c.Unit.Sunk && WarMinute - c.Minute <= Tuning.ContactMinutes;

    /// <summary>The enemy units a side has seen lately, with where and when it last saw each.</summary>
    public IEnumerable<Contact> ContactsOf(Side side) =>
        contacts.TryGetValue(side, out var seen) ? seen.Values.Where(Fresh) : Enumerable.Empty<Contact>();

    /// <summary>Whether a side has lately seen an enemy surface ship that is in an area now.</summary>
    bool HasFound(Side side, int zone) => ContactsOf(side).Any(c => c.Unit.Zone == zone && c.Zone == zone && c.Unit.Item.IsSurface);

    /// <summary>Who has found whom in an area: the player, then the enemy.</summary>
    public (bool player, bool enemy) FoundIn(int zone) => (HasFound(Player, zone), HasFound(Neighbour, zone));

    // ---------- Battles ----------

    /// <summary>Areas where fleets meet and a battle is due, until each is settled. The clock waits for them.</summary>
    public readonly List<int> PendingBattles = new List<int>();

    /// <summary>
    /// Where both sides have ships or sites in an area, they fight once either has found the other, or at once if a
    /// submarine is there. Fleets that stay together fight at most once a day in each area, as they did before the clock.
    /// </summary>
    void FindBattles()
    {
        var ours = Player.Afloat.Where(u => !u.Item.IsAircraft && Theatre.IsSea(u.Zone)).ToLookup(u => u.Zone);
        foreach (var theirs in Neighbour.Afloat.Where(u => !u.Item.IsAircraft && Theatre.IsSea(u.Zone)).ToLookup(u => u.Zone))
        {
            int zone = theirs.Key;
            if (!ours.Contains(zone)) continue;
            if (lastBattle.TryGetValue(zone, out int last) && WarMinute - last < Tuning.BattleGapMinutes) continue;
            var (weFind, theyFind) = FoundIn(zone);
            bool submarines = theirs.Any(u => u.Item.IsSubmarine) || ours[zone].Any(u => u.Item.IsSubmarine);
            if (!weFind && !theyFind && !submarines) continue;
            PendingBattles.Add(zone);
            lastBattle[zone] = WarMinute;
        }
    }
}
