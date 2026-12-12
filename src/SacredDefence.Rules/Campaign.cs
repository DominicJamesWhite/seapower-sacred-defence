using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

public enum Phase { Peace, War, Ceasefire, Over }

/// <summary>The size of a scenario. Modelling choices, not facts.</summary>
public class Scenario
{
    /// <summary>Naval budgets, in millions of today's dollars a year.</summary>
    public double PlayerBudget = 400, NeighbourBudget = 1600;
    /// <summary>The value of each navy's fleet on the first day.</summary>
    public double PlayerStartFleet = 1500, NeighbourStartFleet = 6000;
    /// <summary>If no war has started this many months after the neighbour is ready, it attacks anyway. The default is
    /// DEFCON 6's, the default tension.</summary>
    public int MaxDelayMonths = DefconTimings[6].latestMonths;
    /// <summary>The player's troops on the objective. A modelling choice: about one battalion.</summary>
    public int Garrison = 600;
    /// <summary>Dry docks able to take a frigate: Argentina had 3 or 4 (tools/research/logistics.md). The neighbour's is a
    /// guess: twice as many, for a larger navy.</summary>
    public int PlayerDocks = 3, NeighbourDocks = 6;
    /// <summary>The theatre's name, or null for one drawn at random.</summary>
    public string Theatre;
    /// <summary>For a real place: whether the player's coast is its side A. Side B by default.</summary>
    public bool PlayerIsA;
    /// <summary>Who the player fights: the nation on the facing coast, or a distant power that uses that coast's ports and
    /// airfields as its hosts. Only a real place can have a distant power.</summary>
    public Opponent Opponent = Opponent.Neighbour;
    /// <summary>Whether the human plays the attacker, the larger neighbour or the distant power, and the computer the
    /// defender. False by default: the human defends.</summary>
    public bool PlayAttacker;
    /// <summary>The human commissions its own starting navy, and the computer builds its own to a doctrine. Off for saves
    /// from before the choice, which keep their random fleets.</summary>
    public bool OwnFleet;
    /// <summary>For tests: the attacker doctrine the computer must use, by name, if it is open to it. Null: drawn.</summary>
    public string Doctrine;
    /// <summary>Whose suppliers start friendly to the human's side.</summary>
    public Alignment Alignment = Alignment.NonAligned;
    /// <summary>Whether the sea state changes each day in peace as it does in war. Off for saves from before, so they
    /// replay as they were played.</summary>
    public bool PeaceWeather = true;
    /// <summary>Whether a real place has its own chances of rough seas, from SeaStateData. Off for saves from before, whose
    /// real places had calm seas, so they replay as they were played.</summary>
    public bool SeaData = true;
    /// <summary>The rank chosen, from 0 to 4. Rank 2 is the opponent at four times the player's budget and fleet.</summary>
    public int Difficulty { get; private set; } = 2;

    /// <summary>How many times the player's budget and starting fleet the opponent has, at each rank. A design choice.</summary>
    public static readonly double[] OpponentMultiples = { 2, 3, 4, 6, 8 };

    /// <summary>The starting tension, from 6 (war is a couple of years away) to 1 (war is hours away). 6 is the
    /// default. 0 is the timing of saves from before the choice, so they replay as they were played.</summary>
    public int Defcon { get; private set; } = 6;

    /// <summary>For each starting tension, by its number. At DEFCON 1 to 3 the war starts at a time drawn at
    /// random between the hours given, whatever the odds. At DEFCON 4 to 6 the neighbour's navy is ready at a month
    /// drawn between the months given, and the neighbour attacks once it judges the war worth the cost, or the latest
    /// months after being ready whatever the odds. All are design choices.</summary>
    public static readonly (int fromHours, int toHours, int fromMonths, int toMonths, int latestMonths)[] DefconTimings =
    {
        (0, 0, 36, 96, 240),
        (2, 12, 0, 0, 0), (48, 168, 0, 0, 0), (168, 672, 0, 0, 0),
        (0, 0, 2, 6, 6), (0, 0, 9, 15, 12), (0, 0, 18, 30, 24),
    };

    /// <summary>Sets the starting tension, and the latest the neighbour attacks with it.</summary>
    public Scenario WithDefcon(int level)
    {
        Defcon = System.Math.Clamp(level, 0, DefconTimings.Length - 1);
        if (DefconTimings[Defcon].latestMonths > 0) MaxDelayMonths = DefconTimings[Defcon].latestMonths;
        return this;
    }

    /// <summary>Sets the rank, and the opponent's budget and starting fleet with it.</summary>
    public Scenario WithDifficulty(int rank)
    {
        Difficulty = System.Math.Clamp(rank, 0, OpponentMultiples.Length - 1);
        NeighbourBudget = PlayerBudget * OpponentMultiples[Difficulty];
        NeighbourStartFleet = PlayerStartFleet * OpponentMultiples[Difficulty];
        return this;
    }

    /// <summary>The rank the player chose, from 0 (Lieutenant) to 4 (Rear Admiral). A higher rank is harder: a defender
    /// faces a larger opponent, and an attacker has a smaller lead over the defender. Set PlayAttacker first.</summary>
    public int Rank => PlayAttacker ? OpponentMultiples.Length - 1 - Difficulty : Difficulty;

    /// <summary>Sets the rank the player chose. See Rank.</summary>
    public Scenario WithRank(int rank) => WithDifficulty(PlayAttacker ? OpponentMultiples.Length - 1 - rank : rank);
}

/// <summary>Who the player fights.</summary>
public enum Opponent { Neighbour, DistantPower }

/// <summary>Which bloc's suppliers start friendly to the player.</summary>
public enum Alignment { NonAligned, West, East }

/// <summary>
/// The small nation's campaign against its neighbour: monthly turns in peace, and in war a clock that runs in steps of ten minutes.
/// The player is always the defender here. The neighbour is run by the rules.
/// </summary>
public partial class Campaign
{
    public readonly Theatre Theatre;
    public readonly Side Player, Neighbour;
    public readonly List<Item> Catalogue;
    public readonly Scenario Scenario;
    readonly Random rng;
    int nextUnitId = 1;

    public Phase Phase = Phase.Peace;
    /// <summary>Months since the campaign began.</summary>
    public int Month;
    /// <summary>The month the neighbour plans to be ready. Hidden from the player.</summary>
    public readonly int EarliestWarMonth;
    /// <summary>At DEFCON 1 to 3, the minute of peace, counted from the campaign's start, at which the war starts; -1 at
    /// other levels.</summary>
    public readonly int OutbreakMinute = -1;
    /// <summary>Minutes of peace since the campaign began.</summary>
    public int PeaceMinutesSoFar => Month * Tuning.DaysPerMonth * Tuning.MinutesPerDay + PeaceMinute;
    /// <summary>Minutes until a set outbreak, or int.MaxValue if there is none.</summary>
    public int MinutesToOutbreak => OutbreakMinute < 0 || Phase != Phase.Peace ? int.MaxValue : Math.Max(0, OutbreakMinute - PeaceMinutesSoFar);

    /// <summary>Starts the war if its set time has come. Returns whether it did.</summary>
    bool Outbreak()
    {
        if (OutbreakMinute < 0 || Phase != Phase.Peace || PeaceMinutesSoFar < OutbreakMinute) return false;
        StartWar();
        return true;
    }

    /// <summary>Multiplies the neighbour's resolve. Tension events move it.</summary>
    public double Tension = 1;
    public int WarStartMonth = -1;
    /// <summary>Days since the war began, and days into the current ceasefire.</summary>
    public int WarDay, CeasefireDaysLeft, Ceasefires;
    /// <summary>The attacker's will to fight, from 1 down. At 0 it gives up.</summary>
    public double Will = 1;
    /// <summary>Outside pressure for a ceasefire, from 0 to 1.</summary>
    public double Pressure;
    /// <summary>Days in a row the attacker has held the goal zone.</summary>
    public int GoalDaysHeld;
    public bool? PlayerWon;

    // The neighbour's plans.
    public string Doctrine { get; private set; }
    public string[] NeighbourBloc { get; private set; }
    /// <summary>The bloc a neighbour leans to, in a campaign from the setup screen.</summary>
    public Alignment NeighbourAlignment { get; private set; } = Alignment.NonAligned;
    Dictionary<string, double> doctrineWeights;
    bool retreating;
    double resolveAtWarStart;


    /// <summary>Messages for the player, oldest first.</summary>
    public readonly List<string> Log = new List<string>();
    /// <summary>The same entries as Log, with what kind of news each is and where it happened.</summary>
    public readonly List<LogEntry> Entries = new List<LogEntry>();
    public readonly List<BattleReport> Battles = new List<BattleReport>();
    /// <summary>What the human believes the computer has, by kind: a low and high estimate.</summary>
    public readonly Dictionary<string, (int low, int high)> EnemyEstimate = new Dictionary<string, (int, int)>();

    static readonly Dictionary<string, Dictionary<string, double>> Doctrines = new Dictionary<string, Dictionary<string, double>>
    {
        ["Blue water"] = new Dictionary<string, double> { ["carrier"] = 0.5, ["cruiser"] = 3, ["destroyer"] = 3, ["frigate"] = 2, ["submarine"] = 1, ["sweeper"] = 0.5, ["fighter"] = 1, ["patrol"] = 0.5, ["supply"] = 0.5 },
        ["Missile boats"] = new Dictionary<string, double> { ["boat"] = 4, ["frigate"] = 1, ["submarine"] = 1, ["sweeper"] = 1, ["fighter"] = 0.5 },
        ["Submarines"] = new Dictionary<string, double> { ["submarine"] = 4, ["frigate"] = 1, ["boat"] = 1, ["sweeper"] = 0.5, ["patrol"] = 0.5 },
        ["Balanced"] = new Dictionary<string, double> { ["destroyer"] = 2, ["frigate"] = 2, ["boat"] = 1, ["submarine"] = 1.5, ["sweeper"] = 1, ["strike"] = 1, ["fighter"] = 1, ["patrol"] = 0.5, ["supply"] = 0.5 },
        // Land-based naval aviation, as the Soviet navy built it: missile bombers, scouts and fighters, with a small fleet.
        ["Naval aviation"] = new Dictionary<string, double> { ["strike"] = 4, ["fighter"] = 2, ["patrol"] = 1, ["frigate"] = 1, ["boat"] = 1, ["sweeper"] = 0.5 },
    };

    /// <summary>The number the campaign's random draws start from: the same seed and the same commands give the same campaign.</summary>
    public readonly int Seed;

    public Campaign(List<Item> catalogue, int seed, Scenario scenario = null)
    {
        Seed = seed;
        Scenario = scenario ?? new Scenario();
        Catalogue = catalogue.Where(i => i.Price > 0).ToList();
        rng = new Random(seed);
        defender = new DefenderAI(seed);
        // Drawn even when the theatre is chosen, so the rest of the campaign's draws are the same either way.
        var drawn = Theatre.All[rng.Next(Theatre.All.Length)]();
        Theatre = Scenario.Theatre == null ? drawn : Theatre.Named(Scenario.Theatre, Scenario.PlayerIsA) ?? drawn;
        if (!Scenario.SeaData && Theatre.Place != null)
        {
            Array.Clear(Theatre.RoughChance, 0, 12);
            Array.Clear(Theatre.SevereChance, 0, 12);
        }
        Player = new Side { Name = "You", BudgetPerYear = Scenario.PlayerBudget, PayLevel = Tuning.SmallCountryPayLevel };
        Neighbour = new Side { Name = "The neighbour", BudgetPerYear = Scenario.NeighbourBudget };
        foreach (var s in Suppliers.All) Player.Relations[s] = Suppliers.StartingRelation(Scenario.PlayAttacker ? Alignment.NonAligned : Scenario.Alignment, s);

        Doctrine = Doctrines.Keys.ElementAt(rng.Next(Doctrines.Count));
        doctrineWeights = Doctrines[Doctrine];
        int blocDraw = rng.Next(Suppliers.Blocs.Length);
        NeighbourBloc = Suppliers.Blocs[blocDraw];
        // A neighbour in a campaign from the setup screen leans to a bloc as the player does, and buys from every supplier
        // that will sell to it, not from one nation. A distant power still sends its own bloc's units.
        if (Scenario.OwnFleet)
        {
            NeighbourAlignment = (Alignment)blocDraw;
            foreach (var s in Suppliers.All) Neighbour.Relations[s] = Suppliers.StartingRelation(NeighbourAlignment, s);
            NeighbourBloc = Suppliers.All.Where(s => Neighbour.RelationWith(s) >= Tuning.RefuseBelow).ToArray();
        }
        ChooseDistantPower(seed);
        if (Scenario.PlayAttacker) HumanAttackerSuppliers();
        // One draw either way, so the rest of the campaign's draws do not depend on the tension.
        var timing = Scenario.DefconTimings[Scenario.Defcon];
        if (timing.toHours > 0) OutbreakMinute = rng.Next(timing.fromHours * 60, timing.toHours * 60 + 1);
        else EarliestWarMonth = rng.Next(timing.fromMonths, timing.toMonths + 1);
        ChooseAim();
        // A neighbour that plans to land buys landing ships.
        if (WarPlan == Plan.Land) doctrineWeights = new Dictionary<string, double>(doctrineWeights) { ["landing"] = 1.5 };

        Func<Item, bool> playerAllowed = i => i.SecondHand != "only" && i.Supplier != Suppliers.Local && !i.IsMinefield && Player.RelationWith(i.Supplier) >= Tuning.SparesRiskBelow;
        Func<Item, bool> neighbourAllowed = i => i.SecondHand != "only" && NeighbourBloc.Contains(i.Supplier) && (!i.IsLanding || WantsLandingShips);
        if (Scenario.OwnFleet) StartingNavies(playerAllowed, neighbourAllowed);
        else
        {
            StartingFleet(Player, Scenario.PlayerStartFleet, PlayerDefaultKinds, Theatre.DefenderPort, playerAllowed);
            StartingFleet(Neighbour, Scenario.NeighbourStartFleet, doctrineWeights, Theatre.AttackerPort, neighbourAllowed);
        }
        StartCrews(Player);
        StartCrews(Neighbour);
        StartStocks(Player);
        StartStocks(Neighbour);
        StartFixedSites();
        BuildSites();
        PlaceComputerSites();
        // Every unit has its place from the first day, so the first tactical mission finds both fleets in port.
        foreach (var u in Player.Afloat.Concat(Neighbour.Afloat)) Place(u);
        ChooseBaseOwner();
        UpdateEstimate();
        NewOffers();
        if (!Commissioning) Say($"Your navy: {Human.Afloat.Count(u => !u.Item.IsFixedSite)} ships, worth {Money(Human.FleetValue)}. Budget {Money(Human.BudgetPerYear)} a year.");
    }

    static readonly Dictionary<string, double> PlayerDefaultKinds = new Dictionary<string, double>
        { ["boat"] = 3, ["frigate"] = 1, ["submarine"] = 1, ["sweeper"] = 1, ["fighter"] = 1, ["patrol"] = 0.5 };

    void StartingFleet(Side side, double value, Dictionary<string, double> weights, int port, Func<Item, bool> allowed)
    {
        double left = value, run = Tuning.StartRunningShareMax * side.BudgetPerYear;
        for (int tries = 0; tries < 200 && left > 0; tries++)
        {
            var item = Choose(weights, i => allowed(i) && i.StartPrice <= left && i.RunningCostAt(side.PayLevel) <= run);
            if (item == null) break;
            // Aircraft come in the air arm's real unit size, or as many of one as the money allows.
            int count = item.IsAircraft ? Math.Max(1, Math.Min(OrderSize(item), (int)(left / item.StartPrice))) : 1;
            double each = item.RunningCostAt(side.PayLevel);
            if (each > 0) count = Math.Min(count, Math.Max(1, (int)(run / each)));
            for (int n = 0; n < count; n++)
            {
                left -= item.StartPrice;
                run -= each;
                StartLife(AddUnit(side, item, 1.0, port), starting: true);
            }
        }
    }

    public static int OrderSize(Item item) => item.UnitSize > 0 ? item.UnitSize : Tuning.DefaultOrderSize;

    Unit AddUnit(Side side, Item item, double readiness, int zone)
    {
        var unit = new Unit(nextUnitId++, item, readiness, zone) { LifeYears = ServiceLifeYears(item), PayLevel = side.PayLevel };
        // The human defender gives each new shore site its spot on the map.
        unit.Unplaced = item.IsShore && side == Human && PlacesSites;
        if (item.IsSurface || item.IsSubmarine) unit.ShipName = NextShipName(side);
        side.Units.Add(unit);
        return unit;
    }

    /// <summary>A random item: a kind by weight, then an item of that kind.</summary>
    Item Choose(Dictionary<string, double> weights, Func<Item, bool> allowed)
    {
        var kinds = weights.Where(w => Catalogue.Any(i => i.Kind == w.Key && allowed(i))).ToList();
        if (kinds.Count == 0) return null;
        double roll = rng.NextDouble() * kinds.Sum(k => k.Value);
        string kind = kinds.Last().Key;
        foreach (var k in kinds)
            if ((roll -= k.Value) <= 0) { kind = k.Key; break; }
        var items = Catalogue.Where(i => i.Kind == kind && allowed(i)).ToList();
        return items[rng.Next(items.Count)];
    }

    // ---------- Player actions ----------

    /// <summary>Why a side cannot order some of an item now, or null if it can.</summary>
    public string WhyNotBuy(Side side, Item item, int count = 1)
    {
        if (Phase == Phase.Over) return "The campaign is over.";
        if (item.IsFixedSite) return $"A nation cannot buy another {item.Name}.";
        if (!item.InProduction) return $"The {item.Name} is no longer built.";
        if (!item.CanOrder) return $"No build time is known for the {item.Name} yet, so it cannot be ordered.";
        if (!side.WillSell(item)) return $"{item.Supplier} refuses to sell to you.";
        if (side.Treasury < FirstPayment(item) * count)
            return count > 1 ? $"You have {Money(side.Treasury)}; the first payment on {count} is {Money(FirstPayment(item) * count)}."
                : $"You have {Money(side.Treasury)}; the first payment is {Money(FirstPayment(item))}.";
        return null;
    }

    /// <summary>What an order costs on the day it is placed: one month's share of the price. The rest is paid month by month
    /// while the yard works on it.</summary>
    public static double FirstPayment(Item item) => item.Price / Math.Max(1, item.BuildMonths);

    /// <summary>Orders an item and pays the first month's share of its price. Returns why not, or null on success.</summary>
    public string Buy(Side side, Item item)
    {
        if (WhyNotBuy(side, item) is string why) return why;
        var order = new Order { Item = item, MonthsLeft = item.BuildMonths, Price = item.Price };
        Pay(side, order, order.Instalment);
        side.NoteBought(item);
        NoteShowpiece(side, item);
        side.Orders.Add(order);
        return null;
    }

    /// <summary>Pays up to some money towards an order.</summary>
    static void Pay(Side side, Order order, double money)
    {
        money = Math.Min(money, order.Owed);
        if (money <= 0) return;
        order.Paid += money;
        side.Treasury -= money;
        side.SpentOnUnits += money;
    }

    /// <summary>What a side's orders will cost it in the coming year, at one month's share each, with its credit payments.</summary>
    public static double PaymentsPerYear(Side side) =>
        side.Orders.Sum(o => Math.Min(o.Owed, o.Instalment * 12)) + side.Debts.Sum(d => d.MonthlyPayment * Math.Min(12, d.PaymentsLeft));

    /// <summary>Sends a unit to a zone. Shore sites stay on their own side's coast. Aircraft fly from their airbase.</summary>
    public string Station(Unit unit, int zone) => Station(unit, zone, double.NaN, double.NaN);

    /// <summary>Sends a unit to a point at sea, in km on the map, inside a zone. NaN for the zone's middle.</summary>
    public string Station(Unit unit, int zone, double x, double y)
    {
        if (zone < 0 || zone >= Theatre.Zones.Length || !Theatre.IsSea(zone)) return "No such zone.";
        if (unit.Item.IsAircraft) return "Aircraft fly from your airbase. They patrol, strike and defend from there.";
        if (unit.Item.IsFixedSite) return $"{unit.Name} cannot move.";
        if (unit.Item.IsShore && PlacesSites && Human.Units.Contains(unit)) return "Shore sites are placed on the map.";
        if (unit.Item.IsShore && !Theatre.IsCoastOf(SideOf(unit) == Player, zone)) return "Shore sites can only stand on your coast or islands.";
        if (unit.InRefit) return $"{unit.Name} is in refit in its yard.";
        unit.Destination = zone;
        unit.Station = zone;
        (unit.GoX, unit.GoY) = (x, y);
        unit.Route.Clear();
        unit.Joining = false;
        if (Groupable(unit)) unit.PatrolZone = 0;
        if (Phase == Phase.Peace) unit.Zone = zone;
        return null;
    }

    // ---------- Peace ----------

    /// <summary>One month of peace. May start the war.</summary>
    /// <summary>One month of peace, run at once: ships first reach where they are bound, as a month's sailing takes them
    /// there, then the month's accounts. May start the war.</summary>
    public void AdvanceMonth()
    {
        if (Phase != Phase.Peace) return;
        PlaceAtGoals(Today + Tuning.DaysPerMonth);
        MonthAccounts();
    }

    /// <summary>
    /// Ships and submarines outside the tactical view that arrive by a day, or are already in the theatre, go straight to
    /// where they are bound: a ship delivered abroad reaches its home port, and one called home for refit reaches harbour.
    /// Ships in refit stay in their yard.
    /// </summary>
    void PlaceAtGoals(int byDay)
    {
        foreach (var side in new[] { Player, Neighbour })
            foreach (var u in side.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine) && (played == null || !played.Contains(u))
                                                     && !u.InRefit && u.ArrivesDay <= byDay).OrderBy(u => u.Id).ToList())
            {
                // Arrived during the month: from here it counts as in the theatre, so ships after it take other berths.
                u.ArrivesDay = Math.Min(u.ArrivesDay, Today);
                u.PassageDaysLeft = 0;
                var (gx, gy) = Goal(u);
                (u.X, u.Y) = (gx, gy);
                bool known = u.Destination >= 0 && u.Destination < Theatre.Areas.Count && Theatre.IsSea(u.Destination);
                u.Zone = u.PlacedIn = known ? u.Destination : Theatre.AreaAt(gx, gy);
                u.Route.Clear();
            }
    }

    /// <summary>A month's accounts in peace: money, readiness, deliveries, crews, upkeep and buying. May start the war.</summary>
    void MonthAccounts()
    {
        if (Phase != Phase.Peace) return;
        foreach (var side in new[] { Player, Neighbour })
        {
            side.Treasury += YearlyIncome(side) / 12;
            PayRunning(side, 1.0 / 12);
            DriftReadiness(side, 1.0);
            Deliver(side, monthsPassed: 1);
            if (side == Computer) PlaceComputerSites();
            DeliverStock(side, 1);
            PayDebts(side);
            FitCosts(side);
            TrainCrews(side, 1.0 / 12);
            Upkeep(side);
        }
        if (!PlayAttacker) NeighbourBuys();
        MarketMonth();
        if (!PlayAttacker)
        {
            NeighbourBuysUsed();
            TopUpStock(Neighbour, Tuning.NeighbourStockReloads, Neighbour.BudgetPerYear * Tuning.NeighbourReserveShare);
        }
        else defender.Month(this);
        PeacePolitics();
        CheckBaseRights();
        Events();
        UpdateEstimate();
        Month++;
        if (PlayAttacker) defender.Deploy(this);
        else ConsiderAttack();
        NoteWarning();
    }

    /// <summary>A side's income in peace, in millions a year: its budget, less what its damaged sites no longer bring in.</summary>
    double YearlyIncome(Side side) => (side == Player ? PlayerBudget : side.BudgetPerYear) * SiteIncomeShare(side);

    /// <summary>
    /// A side whose treasury is below zero cuts crews until its income covers its running costs, its payments for orders
    /// and credit, and the deficit spread over Tuning.DeficitRepayYears. Full crews are reduced first, then reduced crews
    /// go to reserve. Units past their life go first, then those that cost most to run for what they are worth.
    /// </summary>
    void FitCosts(Side side)
    {
        if (side.Treasury >= 0) return;
        double income = YearlyIncome(side);
        double Costs() => side.Afloat.Sum(u => u.RunningCostPerYear) + PaymentsPerYear(side) + side.IntelLevel * Tuning.IntelCostPerLevel
                          - side.Treasury / Tuning.DeficitRepayYears;
        if (Costs() <= income) return;
        double before = side.Afloat.Sum(u => u.RunningCostPerYear);
        var cut = new List<Unit>();
        foreach (var from in new[] { Crew.Full, Crew.Reduced })
            foreach (var u in side.Afloat.Where(u => u.Crew == from).OrderByDescending(u => u.YearsPastLife)
                         .ThenByDescending(u => u.RunningCostPerYear / Math.Max(1, u.BookValue)).ThenBy(u => u.Id).ToList())
            {
                if (Costs() <= income) break;
                u.Crew = from == Crew.Full ? Crew.Reduced : Crew.Reserve;
                if (!cut.Contains(u)) cut.Add(u);
            }
        if (side == Human && cut.Count > 0)
            Say($"Treasury {Money(side.Treasury)}. Crews cut, saving {Money(before - side.Afloat.Sum(u => u.RunningCostPerYear))} a year: {Commands.Count(cut)}.", LogKind.Fleet);
    }

    /// <summary>Takes a unit out of service. The human may retire its own units in harbour; the computer retires a unit
    /// past its life when a new one replaces it. Returns why not, or null.</summary>
    public string Retire(Side side, Unit u)
    {
        if (u == null || !side.Units.Contains(u) || u.Sunk || u.Retired) return "No such unit in service.";
        if (side == Human && !u.Item.IsAircraft && !u.Item.IsShore && !InPort(side, u)) return $"{u.Name} must be in harbour to retire.";
        u.Retired = true;
        u.RefitUntilDay = 0;
        if (side == Human) Say($"{u.Name} retired.", LogKind.Fleet);
        return null;
    }

    void PayRunning(Side side, double years)
    {
        double running = side.Afloat.Sum(u => u.RunningCostPerYear) * years;
        double intel = side.IntelLevel * Tuning.IntelCostPerLevel * years;
        side.Treasury -= running + intel;
        side.SpentOnRunning += running;
        side.SpentOnIntel += intel;
    }

    /// <summary>Readiness moves towards its target. A unit without spare parts loses readiness as fast as its target
    /// falls, not only at the usual rate.</summary>
    void DriftReadiness(Side side, double months)
    {
        foreach (var u in side.Afloat)
        {
            double target = u.TargetReadiness * (1 - ConscriptShare(side) * Tuning.ConscriptReadinessLoss);
            double loss = Tuning.ReadinessLossPerMonth + (u.NoSparesDays > 0 ? Tuning.SparesCutReadinessLossPerDay * Tuning.DaysPerMonth : 0);
            u.Readiness = u.Readiness < target
                ? Math.Min(target, u.Readiness + Tuning.ReadinessGainPerMonth * months)
                : Math.Max(target, u.Readiness - loss * months);
        }
    }

    /// <summary>
    /// Orders advance by the months passed. A supplier's yards build only a few hulls for one customer at once: later hull
    /// orders wait their turn, in the order they were placed. Aircraft, shore sites and mines come off production lines
    /// and do not wait.
    /// </summary>
    void Deliver(Side side, int monthsPassed)
    {
        var building = new Dictionary<string, int>();
        foreach (var order in side.Orders.ToList())
        {
            if ((order.Item.IsSurface || order.Item.IsSubmarine) && order.UsedAgeYears < 0)
            {
                int n = building.GetValueOrDefault(order.Item.Supplier);
                building[order.Item.Supplier] = n + 1;
                if (n >= Tuning.HullsBuildingPerSupplier) continue;
            }
            order.MonthsLeft -= monthsPassed;
            // The buyer pays for each month of work, and the rest on delivery.
            Pay(side, order, order.MonthsLeft > 0 ? order.Instalment * monthsPassed : order.Owed);
            if (order.MonthsLeft > 0) continue;
            side.Orders.Remove(order);
            // The computer retires the old unit this one replaces, and its crew moves to the new one.
            if (side.Replaces.Remove(order, out var replaced) && !replaced.Sunk && !replaced.Retired) Retire(side, replaced);
            if (order.Item.IsMinefield)
            {
                side.MinesInStock += Tuning.MinesPerField;
                if (side == Human) Say($"{Tuning.MinesPerField} mines delivered. {side.MinesInStock} in store.", LogKind.Delivery);
                continue;
            }
            int zone = order.Item.IsShore ? Theatre.ShoreSiteArea(side == Player)
                : side == Player ? Theatre.DefenderPort : Theatre.AttackerPort;
            // A distant power's new ships sail from home and enter the region where the passage ends.
            bool sails = side == Neighbour && Distant && (order.Item.IsSurface || order.Item.IsSubmarine);
            if (sails) zone = Theatre.EntryArea;
            var crew = BestCrew(side, order.Item);
            var unit = AddUnit(side, order.Item, Tuning.NewShipReadiness, zone);
            if (sails) SendHome(unit, 0);
            // Its new aircraft fly out from home.
            bool flies = side == Neighbour && Distant && order.Item.IsAircraft;
            if (flies) unit.ArrivesDay = Today + FerryDays(order.Item);
            // A ship bought abroad sails in from its supplier's export yard, and its crew with it.
            var yard = sails || order.Item.Supplier == Suppliers.Local || !(order.Item.IsSurface || order.Item.IsSubmarine) ? null
                : Theatre.Place?.Yards.FirstOrDefault(y => y.Supplier == order.Item.Supplier);
            if (yard != null) SailFromYard(unit, yard);
            unit.Crew = crew;
            StartLife(unit, starting: false);
            if (order.UsedAgeYears >= 0)
            {
                // A used hull comes with its years, and its refit due.
                unit.CommissionDay = Today - (int)(order.UsedAgeYears * 360);
                unit.AgeYears = order.UsedAgeYears;
                unit.RefitDueDay = Today;
                BoughtAt(unit, order.UsedPrice);
            }
            if (side == Human && yard != null)
                Say(crew == Crew.None ? $"{unit.Name} delivered at {yard.Name}. No crew: it waits there."
                    : $"{unit.Name} leaves {yard.Name}{(crew == Crew.Reduced ? " with half a crew" : "")}. It arrives in {Days(unit.ArrivesDay - Today)}.",
                    LogKind.Delivery);
            else if (side == Human && flies && crew != Crew.None)
                Say($"{unit.Name} leaves {Theatre.DistantHome}. It arrives in {Days(unit.ArrivesDay - Today)}.", LogKind.Delivery);
            else if (side == Human)
                Say(crew == Crew.None ? $"{unit.Name} delivered. No crew: it waits in port."
                    : crew == Crew.Reduced ? $"{unit.Name} enters service with half a crew."
                    : unit.Unplaced ? $"{unit.Name} enters service. Place it on your land from FLEET."
                    : $"{unit.Name} enters service.", LogKind.Delivery, unit.Zone);
        }
    }

    /// <summary>A ship bought abroad leaves the theatre and arrives where its passage from the yard ends, after the
    /// passage at Tuning.TypicalTransitKnots. It then makes for its home port.</summary>
    void SailFromYard(Unit u, PlaceYard yard)
    {
        u.ArrivesDay = Today + PassageDaysFor(yard.Nm);
        u.Zone = yard.Cell;
        u.Destination = HomePort(SideOf(u));
        u.PlacedIn = -1;
        u.Route.Clear();
    }

    static string Days(int n) => n == 1 ? "1 day" : $"{n} days";

    void NeighbourBuys()
    {
        var weights = new Dictionary<string, double>(doctrineWeights);
        // It reacts to what it sees the player buy.
        if (Player.Afloat.Count(u => u.Item.IsSubmarine) >= 2) weights["frigate"] = weights.GetValueOrDefault("frigate") + 2;
        if (Player.MinesInStock > 0) weights["sweeper"] = weights.GetValueOrDefault("sweeper") + 3;
        if (Player.Afloat.Count(u => u.Item.Kind == "boat" || u.Item.IsBattery) >= 6)
        {
            weights["destroyer"] = weights.GetValueOrDefault("destroyer") + 2;
            // Aircraft find and strike batteries and boats that ships cannot.
            weights["strike"] = weights.GetValueOrDefault("strike") + 1;
            weights["patrol"] = weights.GetValueOrDefault("patrol") + 1;
        }
        if (Player.Afloat.Count(u => u.Item.Kind == "strike") >= 6) weights["fighter"] = weights.GetValueOrDefault("fighter") + 2;
        ComputerBuys(Neighbour, BuyingRoles(weights, doctrineWeights),
            i => NeighbourBloc.Contains(i.Supplier)
                 && (!i.IsMinefield || Neighbour.Afloat.Any(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft))
                 && (!i.IsLanding || WantsLandingShips),
            Neighbour.BudgetPerYear * Tuning.NeighbourReserveShare, rng);
    }

    /// <summary>The computer defender's buying, by its doctrine's kinds of unit, keeping some money in hand.</summary>
    public void DefenderBuys(Dictionary<string, double> weights, double reserve, Random r) =>
        ComputerBuys(Player, BuyingRoles(weights, null), i => true, reserve, r);

    /// <summary>
    /// The roles the computer buys for. A doctrine chosen for its starting fleet keeps its roles. Otherwise each kind of
    /// unit is a role, with its weight as its share. Kinds weighted above the basis, as the neighbour reacts to the player,
    /// become extra roles with the extra weight.
    /// </summary>
    List<NavyRole> BuyingRoles(Dictionary<string, double> weights, Dictionary<string, double> basis)
    {
        if (ComputerDoctrine == null)
            return weights.Where(w => w.Value > 0).Select(w => new NavyRole(w.Key, w.Value, i => i.Kind == w.Key)).ToList();
        var roles = ComputerDoctrine.Roles.ToList();
        double scale = roles.Sum(r => r.Share) / Math.Max(1e-9, (basis ?? weights).Values.Sum());
        if (basis != null)
            foreach (var w in weights.Where(w => w.Value > basis.GetValueOrDefault(w.Key)))
                roles.Add(new NavyRole(w.Key, (w.Value - basis.GetValueOrDefault(w.Key)) * scale, i => i.Kind == w.Key));
        return roles;
    }

    /// <summary>
    /// The computer's buying, for either side it plays. It plans one purchase at a time and saves for it.
    /// <list type="bullet">
    /// <item>The plan fills the role furthest below its share of the fleet, by the new price of the units in it and on order.</item>
    /// <item>In that role it picks among the two classes the role prefers, or the three dearest, that it could sustain:
    /// the fleet and its orders must cost no more than Tuning.ComputerRunningShareMax of the income to run, the
    /// supplier's yard must finish its hulls within Tuning.YardYearsAhead years, and crews must be free.</item>
    /// <item>It orders once the first payment leaves the money kept in hand, and the year's payments fit the income left
    /// after running costs. Until then it saves. A plan that cannot be sustained, or waits more than Tuning.PlanWaitMonths,
    /// is dropped.</item>
    /// <item>Each order replaces the oldest unit of its kind past its life, if any: that unit is retired when the new one
    /// arrives.</item>
    /// </list>
    /// </summary>
    void ComputerBuys(Side side, List<NavyRole> roles, Func<Item, bool> allowed, double reserve, Random r)
    {
        double income = YearlyIncome(side);
        bool Usable(Item i) => allowed(i) && i.CanOrder && side.WillSell(i);
        for (int n = 0; n < Tuning.ComputerOrdersPerMonth; n++)
        {
            if (side.Plan != null && (Month - side.PlanMonth > Tuning.PlanWaitMonths || !Usable(side.Plan) || !Sustainable(side, side.Plan, side.PlanCount, income)))
                side.Plan = null;
            if (side.Plan == null && !ChoosePlan(side, roles, Usable, income, r)) return;
            var plan = side.Plan;
            int count = side.PlanCount;
            double yearly = Math.Min(plan.Price, plan.Price / Math.Max(1, plan.BuildMonths) * 12) * count;
            double free = income * (1 - Tuning.ComputerSpareShare) - side.Afloat.Sum(u => u.RunningCostPerYear) - PaymentsPerYear(side);
            if (side.Treasury - reserve < FirstPayment(plan) * count || yearly > free) return;
            var old = Replaceable(side, plan, count);
            for (int k = 0; k < count; k++)
            {
                if (Buy(side, plan) != null) break;
                if (k < old.Count) side.Replaces[side.Orders[side.Orders.Count - 1]] = old[k];
            }
            side.Plan = null;
        }
    }

    /// <summary>Chooses the computer's next purchase. Returns whether it found one.</summary>
    bool ChoosePlan(Side side, List<NavyRole> roles, Func<Item, bool> usable, double income, Random r)
    {
        double total = roles.Sum(x => x.Share);
        if (total <= 0) return false;
        // Each unit afloat or on order counts in the first role it fits, by its class's new price.
        var held = new double[roles.Count];
        foreach (var item in side.Afloat.Select(u => u.Item).Concat(side.Orders.Select(o => o.Item)))
        {
            int at = roles.FindIndex(x => x.Fits(item));
            if (at >= 0) held[at] += item.Price;
        }
        double heldTotal = Math.Max(1e-9, held.Sum());
        foreach (int at in Enumerable.Range(0, roles.Count).OrderByDescending(k => roles[k].Share / total - held[k] / heldTotal))
        {
            var role = roles[at];
            int room = role.AirWing ? WingRoom(side) : int.MaxValue;
            var options = Catalogue.Where(i => usable(i) && role.Fits(i)).Select(i => (i, n: Math.Min(room, i.IsAircraft ? OrderSize(i) : 1)))
                .Where(x => x.n > 0 && x.i.Price * x.n <= income * Tuning.MostBudgetForOneOrder && Sustainable(side, x.i, x.n, income)).ToList();
            if (options.Count == 0) continue;
            options = role.Prefer != null
                ? options.OrderByDescending(x => role.Prefer(x.i)).ThenBy(x => x.i.Key).Take(2).ToList()
                : options.OrderByDescending(x => x.i.Price).ThenBy(x => x.i.Key).Take(3).ToList();
            var pick = options[r.Next(options.Count)];
            (side.Plan, side.PlanCount, side.PlanMonth) = (pick.i, pick.n, Month);
            return true;
        }
        return false;
    }

    /// <summary>Room for more carrier aircraft in the side's carriers, afloat and on order.</summary>
    static int WingRoom(Side side)
    {
        var items = side.Afloat.Select(u => u.Item).Concat(side.Orders.Select(o => o.Item)).ToList();
        return items.Where(i => i.IsCarrier).Sum(i => i.AirWing) - items.Count(i => i.IsAircraft && i.CarrierCapable);
    }

    /// <summary>The oldest units of an item's kind past their life that new ones would replace, up to a count, leaving out
    /// those already to be replaced.</summary>
    static List<Unit> Replaceable(Side side, Item item, int count) =>
        side.Afloat.Where(u => u.Item.Kind == item.Kind && u.YearsPastLife > 0 && !side.Replaces.ContainsValue(u))
            .OrderByDescending(u => u.YearsPastLife).ThenBy(u => u.Id).Take(count).ToList();

    /// <summary>
    /// Whether the computer could sustain more of an item: the fleet with its orders and these, less the old units they
    /// replace, costs no more than Tuning.ComputerRunningShareMax of the income to run with full crews; for a hull, the
    /// supplier's yard would finish it and the hulls before it within Tuning.YardYearsAhead years; and crews will be free.
    /// </summary>
    bool Sustainable(Side side, Item item, int count, double income)
    {
        double run = side.Afloat.Where(u => !side.Replaces.ContainsValue(u)).Sum(u => u.Item.RunningCostAt(side.PayLevel) * (1 + u.YearsPastLife * Tuning.OldRunningCostPerYear))
                     + side.Orders.Sum(o => o.Item.RunningCostAt(side.PayLevel))
                     + (item.RunningCostAt(side.PayLevel) * count)
                     - Replaceable(side, item, count).Sum(u => u.RunningCostPerYear);
        if (run > income * Tuning.ComputerRunningShareMax) return false;
        if (Hull(item))
        {
            int queued = side.Orders.Where(o => Hull(o.Item) && o.UsedAgeYears < 0 && o.Item.Supplier == item.Supplier).Sum(o => o.MonthsLeft);
            if ((queued + item.BuildMonths * count) / (double)Tuning.HullsBuildingPerSupplier > Tuning.YardYearsAhead * 12) return false;
        }
        return CanCrew(side, item, count);
    }

    void Events()
    {
        if (rng.NextDouble() < Tuning.TensionEventChance)
        {
            if (rng.NextDouble() < 0.6)
            {
                Tension *= 1.2;
                if (!PlayAttacker) Signal(+1, Pick("A fishing boat is fired on near the border.", $"{Foe(true)}'s new leader makes a speech about lost islands.",
                    "Your ambassador is expelled.", "A neighbour patrol boat shadows your frigate for two days."));
            }
            else
            {
                Tension *= 0.85;
                if (!PlayAttacker) Signal(-1, Pick($"{Foe(true)}'s moderates win an election.", "Talks on fishing rights make progress.",
                    $"{Foe(true)}'s economy is in trouble; its papers talk of cuts."));
            }
        }
        if (rng.NextDouble() < Tuning.LeakChance)
        {
            bool lie = rng.NextDouble() < 0.3;
            if (rng.NextDouble() < 0.5)
            {
                if (PlayAttacker) return;
                int yearsLeft = Math.Max(0, (EarliestWarMonth - Month) / 12) + (lie ? rng.Next(-2, 3) : 0);
                Signal(0, yearsLeft <= 1
            ? $"{Foe(true)}'s foreign minister says its navy will be \"ready to defend our rights\" within a year."
            : $"{Foe(true)}'s foreign minister says its navy will be \"ready to defend our rights\" within {yearsLeft} years.");
            }
            else if (Computer.Orders.Count > 0 && !lie)
                Signal(+1, $"A defence magazine reports {Foe(false)} has ordered a {Computer.Orders[rng.Next(Computer.Orders.Count)].Item.Name}.");
            else
                Signal(+1, $"A defence magazine reports {Foe(false)} has ordered a {Catalogue[rng.Next(Catalogue.Count)].Name}.");
        }
    }

    // ---------- The neighbour's decision ----------

    /// <summary>The losses the neighbour will accept for its goal, in millions.</summary>
    public double Resolve()
    {
        double years = Math.Max(0, Month - EarliestWarMonth) / 12.0;
        return Tuning.ResolveShare * Neighbour.FleetValue * Math.Pow(1 + Tuning.ResolveGrowthPerYear, years) * Tension;
    }

    /// <summary>
    /// The neighbour's staff estimate of what an attack would cost it, in millions: the fleet risk and the site risk
    /// together. Both use the same error of its staff's.
    /// </summary>
    public double EstimatedAttackCost(double? knownError = null)
    {
        // The neighbour's own staff err; a caller that gives the error draws no chance.
        double error = knownError ?? Math.Exp(Gaussian() * Tuning.NeighbourIntelError);
        double fleet = FleetRisk(error);
        return fleet >= double.MaxValue ? fleet : fleet + SiteRisk(error);
    }

    /// <summary>
    /// The fleet risk: what the defender could do to the attacker's fleet, in millions. The neighbour imagines its fleet
    /// where its plan needs it, and asks two things: how much damage the player could do to it there each day, and how long
    /// the player's ships, batteries and submarines there would last against its own strikes. The player's aircraft fly
    /// from home, so they keep striking for the whole campaign. The loss is never more than the fleet is worth. An estimate
    /// the attacker plans with before war; it resolves nothing.
    /// </summary>
    double FleetRisk(double error)
    {
        int area = PlanArea;
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface).ToList();
        if (fleet.Count == 0) return double.MaxValue;
        var zones = fleet.ToDictionary(u => u, u => u.Zone);
        foreach (var u in fleet) u.Zone = area;
        // Mines the player could lay there during the campaign count as if already laid.
        (imaginedArea, imaginedLaneMines) = (area, MinesLayable(area, CampaignDays) * Math.Min(1, Tuning.SweptLaneWidthKm / Math.Max(0.1, Theatre.Areas[area].WidthKm)));
        double theirs = Threat(Player, Neighbour, area) * error;
        // Aircraft fly from home and submarines cannot be struck from the air: both last the whole campaign.
        double lasting = (Threat(Player, Neighbour, area, onlyAircraft: true) + Threat(Player, Neighbour, area, onlySubmarines: true)) * error;
        double ours = Threat(Neighbour, Player, area);
        foreach (var u in fleet) u.Zone = zones[u];
        imaginedArea = -1;

        double days = CampaignDays;
        // Ships and shore sites that can strike there last until the enemy's strikes destroy them. Shore sites must be found
        // first, which takes as many patrols as the chance of finding one allows.
        double toDestroy = Player.Afloat.Where(u => u.Item.IsSurface && Covers(u, area)).Sum(u => u.HitPoints)
                           + Player.Afloat.Where(u => u.Item.IsShore && Covers(u, area)).Sum(u => u.HitPoints) / Tuning.AirBatteryFindChance;
        double lasts = ours <= 0 ? days : Math.Min(days, toDestroy / ours);
        double damage = (theirs - lasting) * lasts + lasting * days;
        double hitPoints = fleet.Sum(u => u.HitPoints);
        damage = Math.Min(damage, hitPoints);
        return damage * Tuning.DamageToLossShare * fleet.Sum(u => u.BookValue) / hitPoints;
    }

    /// <summary>Days the attacker expects its campaign to take, by plan.</summary>
    double CampaignDays => WarPlan switch
    {
        Plan.Blockade => Tuning.BlockadeDaysToWin,
        Plan.Land => DaysToHold + 2 * DaysToSail(Theatre.AttackerPort, LandingArea),
        _ => Tuning.StrikeCampaignDays,
    };

    void ConsiderAttack()
    {
        // A set outbreak comes at its time, whatever the odds.
        if (OutbreakMinute >= 0) { Outbreak(); return; }
        if (Month < EarliestWarMonth) return;
        double years = (Month - EarliestWarMonth) / 12.0;
        double ratioNeeded = Tuning.AttackValueRatio / Math.Pow(1 + Tuning.ResolveGrowthPerYear, years);
        double cost = EstimatedAttackCost(), resolve = Resolve();
        bool forced = Month - EarliestWarMonth >= Scenario.MaxDelayMonths;
        if (forced || (Neighbour.FleetValue >= ratioNeeded * Player.FleetValue && cost <= resolve))
        {
            StartWar();
            return;
        }
        if (cost <= resolve * 1.5 && rng.NextDouble() < 0.3)
            Signal(+1, Pick($"{Foe(true)} calls up its naval reserves for \"exercises\".", $"Satellite photos show {Foe(false)}'s fleet fuelling in port.",
                $"{Foe(true)}'s embassy sends its families home.", $"{Foe(true)}'s warships exercise off your coast."));
    }

    /// <summary>Counts the computer's ships and aircraft of each kind as the human's intelligence sees them.</summary>
    void UpdateEstimate()
    {
        double spread = SeenSpread;
        EnemyEstimate.Clear();
        foreach (var group in Computer.Afloat.GroupBy(u => u.Item.Kind))
        {
            double s = EstimateSpread(group.Key, spread);
            double guess = group.Count() * Math.Exp(Gaussian() * s);
            EnemyEstimate[group.Key] = ((int)Math.Floor(guess * Math.Exp(-s)), (int)Math.Ceiling(guess * Math.Exp(s)));
        }
    }

    // ---------- War ----------

    /// <summary>The human attacker starts the war. The computer never attacks for it.</summary>
    public string DeclareWar()
    {
        if (!PlayAttacker) return "Only the attacker can start the war.";
        if (Phase != Phase.Peace) return "The war has already started.";
        StartWar();
        return null;
    }

    void StartWar()
    {
        Phase = Phase.War;
        WarStartMonth = Month;
        resolveAtWarStart = Resolve();
        // The attacker planned the war, so it calls up its reservists and conscripts at once.
        RecallReservists(Neighbour);
        CallUpConscripts(Neighbour);
        RallyAtWarStart();
        EndPeaceTasks();
        StartAim();
        StartRungs();
        ComputerClosesLanes();
        ComputerLaysMines();
        if (PlayAttacker)
        {
            defender.Deploy(this);
            RecallReservists(Player);
            CallUpConscripts(Player);
        }
        // The clock starts at midnight, with the first day's accounts kept at once.
        WarMinute = lastMidnight = PeaceMinuteOfDay;
        foreach (var u in Player.Afloat.Concat(Neighbour.Afloat)) Place(u);
        StartOfDay();
        Say(View($"War. {AttackerName(true)} attacks. It wants {AimDescription}.", $"War. You attack {DefenderName}. Your aim is {AimDescription}."), LogKind.War);
    }

    /// <summary>
    /// Takes the result of the tactical view, where Sea Power fought with both sides' whole forces in the theatre.
    /// <list type="bullet">
    /// <item>Each unit takes its fate, damage and rounds left.</item>
    /// <item>Ships and submarines stay where the battle left them.</item>
    /// <item>Aircraft in the air land, and aircraft that flew rearm before they fly again.</item>
    /// <item>The clock runs on by the time the tactical view ran. See CatchUp.</item>
    /// </list>
    /// </summary>
    /// <param name="id">The tactical view's number, as "tactical begin" gave it. Not read.</param>
    public void ApplyBattle(int id, IEnumerable<UnitOutcome> outcomes, int minutes = 0)
    {
        var report = new BattleReport { Zone = Theatre.Objective, A = Player, B = Neighbour };
        var units = Player.Units.Concat(Neighbour.Units).ToDictionary(u => u.Id);
        foreach (var o in outcomes)
        {
            if (!units.TryGetValue(o.UnitId, out var u) || u.Sunk) continue;
            var side = Player.Units.Contains(u) ? Player : Neighbour;
            // Only units that fired or were hit wait before they fight again.
            if (o.MissilesFired > 0 || o.Sunk || o.DamageShare * u.HitPoints > u.Damage + 1e-9 || o.Rounds.Any(kv => kv.Value < u.RoundsOf(kv.Key)))
                lastFought[u] = WarMinute;
            foreach (var kv in o.Rounds) u.Rounds[kv.Key] = Math.Min(u.Item.LoadOf(kv.Key), Math.Max(0, kv.Value));
            if (u.Item.IsAircraft && !double.IsNaN(o.Fuel) && !o.Sunk) Aloft(side, u, o);
            else if (u.Item.IsAircraft) Land(side, u, o.Flew);
            else if ((u.Item.IsSurface || u.Item.IsSubmarine) && !double.IsNaN(o.X))
            {
                (u.X, u.Y) = (o.X, o.Y);
                u.Zone = u.PlacedIn = Theatre.AreaAt(o.X, o.Y);
                if (side == Human && !double.IsNaN(o.GoX)) Station(u, Theatre.AreaAt(o.GoX, o.GoY), o.GoX, o.GoY);
            }
            if (o.Sunk)
            {
                u.Sunk = true;
                report.Sunk.Add(u);
                side.ValueLost += u.BookValue;
            }
            else u.Damage = Math.Max(u.Damage, o.DamageShare * u.HitPoints);
        }
        Flights.RemoveAll(f => f.Planes.Count == 0);
        FlyOn();
        report.MissilesFired = outcomes.Sum(o => o.MissilesFired);
        foreach (var o in outcomes.Where(o => o.MissilesFired > 0))
        {
            var unit = Player.Units.Concat(Neighbour.Units).FirstOrDefault(u => u.Id == o.UnitId);
            if (unit != null) report.Fire(Player.Units.Contains(unit) ? Player : Neighbour, o.MissilesFired);
        }
        if (report.Sunk.Count > 0 || report.MissilesFired > 0)
        {
            Battles.Add(report);
            Say(Describe(report), LogKind.Battle, report.Zone);
        }
        // A tactical view that stepped the clock as it went has nothing to catch up. One that did not, or a saved result
        // from before, runs the clock on now, with the units it played held still.
        played ??= TacticalForces();
        CatchUp(minutes);
        EndTactical();
    }

    /// <summary>Ends the war. The message is the defender's view, and the attacker's when the human attacks.</summary>
    void End(bool playerWon, string defenderView, string attackerView)
    {
        Phase = Phase.Over;
        PlayerWon = playerWon;
        KeepLedger();
        Say(View(defenderView, attackerView), LogKind.War);
    }

    /// <summary>Whether the human won, once the war is over; null before.</summary>
    public bool? HumanWon => PlayerWon == null ? null : PlayAttacker ? !PlayerWon : PlayerWon;

    /// <summary>Refills a unit's magazines from the side's war stock of its own supplier's rounds, as far as the stock goes.
    /// Rounds with no price yet reload freely. Rounds already in store can be used after the supplier stops sending more.</summary>
    void Rearm(Side side, Unit u) => Rearm(side, u, double.PositiveInfinity);

    /// <summary>The same, taking at most some tonnes of rounds, as from a supply ship. Returns the tonnes taken.</summary>
    double Rearm(Side side, Unit u, double tonnes)
    {
        double taken = 0;
        if (!StockReachable(side)) return 0;
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
        {
            int missing = u.Item.LoadOf(c) - u.RoundsOf(c);
            if (missing <= 0) continue;
            double price = u.Item.RoundPriceOf(c);
            int added = price <= 0 ? missing : Math.Min(missing, (int)(side.StockOf(c, u.Item.Supplier) / price + 1e-9));
            added = Math.Min(added, (int)((tonnes - taken) / Tuning.TonnesPerRound + 1e-9));
            if (added <= 0) continue;
            u.Rounds[c] = u.RoundsOf(c) + added;
            taken += added * Tuning.TonnesPerRound;
            if (price > 0) side.Stock[(c, u.Item.Supplier)] = Math.Max(0, side.StockOf(c, u.Item.Supplier) - added * price);
        }
        return taken;
    }

    /// <summary>Whether the side's war stock holds any round that a unit has room for.</summary>
    bool CanTakeRounds(Side side, Unit u) => StockReachable(side) &&
        Enum.GetValues(typeof(WeaponClass)).Cast<WeaponClass>()
            .Any(c => u.Item.LoadOf(c) > u.RoundsOf(c) && side.StockOf(c, u.Item.Supplier) + 1e-9 >= u.Item.RoundPriceOf(c));

    /// <summary>
    /// In war, a supplier on bad terms with a side may stop sending spare parts, either side alike. Each day without
    /// spares lowers the readiness its units work towards, and their readiness falls with it.
    /// </summary>
    void SpareParts()
    {
        foreach (var side in new[] { Player, Neighbour })
        {
            foreach (var supplier in Suppliers.All)
            {
                if (side.SparesCut.Contains(supplier) || side.RelationWith(supplier) >= Tuning.SparesRiskBelow) continue;
                if (!side.Afloat.Any(u => u.Item.Supplier == supplier)) continue;
                if (rng.NextDouble() >= Tuning.SparesCutChancePerDay) continue;
                side.SparesCut.Add(supplier);
                if (side == Human) Say($"{supplier} stops sending spare parts and missiles for its ships. Missiles in store can still be used.", LogKind.Warning);
                else Say($"{supplier} stops sending spare parts and missiles to {Foe(false)}.", LogKind.Warning);
            }
            foreach (var u in side.Afloat.Where(u => side.SparesCut.Contains(u.Item.Supplier))) u.NoSparesDays++;
        }
    }

    /// <summary>The computer's side tracks these units of the human's, as the game's sensors report them in the tactical
    /// view, every ten minutes of war.</summary>
    public void TacticalSeen(IEnumerable<int> ids)
    {
        var set = new HashSet<int>(ids);
        Spot(Computer, Human.Afloat.Where(u => set.Contains(u.Id) && !u.Sunk));
    }

    // ---------- Results ----------

    /// <summary>
    /// A battle report in a few short sentences that say whose forces did what: "Battle: G6. You fired 12. Enemy fired 40.
    /// You lost: Osa II missile boat 7, 2 Komar missile boats. Enemy lost: 3 Q-5s."
    /// </summary>
    public string Describe(BattleReport r)
    {
        var parts = new List<string> { $"Battle: {Theatre.InText(r.Zone)}." };
        foreach (var side in new[] { Human, Computer })
        {
            int fired = r.FiredBy(side);
            if (fired > 0) parts.Add($"{(side == Human ? "You" : "Enemy")} fired {fired}.");
        }
        string Lost(IEnumerable<Unit> units) => string.Join(", ", units.GroupBy(u => u.Item.Name)
            .Select(g => g.Count() == 1 ? g.First().Name : $"{g.Count()} {g.Key}{(g.Key.EndsWith("s") ? "" : "s")}"));
        var ours = r.Sunk.Where(u => Human.Units.Contains(u)).ToList();
        var theirs = r.Sunk.Where(u => Computer.Units.Contains(u)).ToList();
        if (ours.Count > 0) parts.Add($"You lost: {Lost(ours)}.");
        if (theirs.Count > 0) parts.Add($"Enemy lost: {Lost(theirs)}.");
        return string.Join(" ", parts);
    }

    /// <summary>Years the war started after the neighbour was ready.</summary>
    public double DelayYears => WarStartMonth < 0 ? 0 : Math.Max(0, WarStartMonth - EarliestWarMonth) / 12.0;

    public string When => Phase == Phase.Peace ? $"Year {Month / 12 + 1}, month {Month % 12 + 1}" : $"War day {WarMinute / Tuning.MinutesPerDay + 1}, {Clock}";

    void Say(string message, LogKind kind = LogKind.News, int zone = -1)
    {
        Log.Add($"{When}: {message}");
        Entries.Add(new LogEntry { Phase = Phase, Month = Month, WarMinute = WarMinute, Text = message, Kind = kind, Zone = zone });
    }

    /// <summary>The time of an entry, short: "D3 14:20" in war, "Y3 M2" in peace.</summary>
    public static string Short(LogEntry e) => e.Phase == Phase.Peace
        ? $"Y{e.Month / 12 + 1} M{e.Month % 12 + 1}"
        : $"D{e.WarMinute / Tuning.MinutesPerDay + 1} {e.WarMinute % Tuning.MinutesPerDay / 60:00}:{e.WarMinute % 60:00}";

    /// <summary>
    /// How far the enemy is towards its aim, as a short label, a figure and a line for the tooltip: troops ashore against
    /// those it needs, days of blockade, or the share of your forces destroyed.
    /// </summary>
    public (string label, string value, string detail) AimProgress
    {
        get
        {
            switch (WarPlan)
            {
                case Plan.Land:
                    return ("TROOPS", $"{Landed:N0}/{TroopsNeeded:N0}",
                        $"Enemy troops ashore on {LandingLabel}. With {TroopsNeeded:N0} ashore and supplied for {DaysToHold} days while it controls the waters there, the enemy wins. Held {GoalDaysHeld} days.");
                case Plan.Blockade:
                    return ("BLOCKADE", $"{BlockadeDays}/{Tuning.BlockadeDaysToWin} d",
                        $"Days the enemy has held your trade route. At {Tuning.BlockadeDaysToWin} days your economy collapses and the enemy wins.");
                default:
                    double lost = StrikeLost;
                    double share = lost / Math.Max(1, playerValueAtWarStart);
                    return ("LOSSES", $"{share:P0}/{Tuning.StrikeShareToWin:P0}",
                        $"Value of your forces and sites the enemy has destroyed, as a share of your forces. At {Tuning.StrikeShareToWin:P0}, if it lost less than it destroyed, the enemy wins.");
            }
        }
    }

    string Pick(params string[] options) => options[rng.Next(options.Length)];

    double Gaussian()
    {
        double u1 = 1 - rng.NextDouble(), u2 = rng.NextDouble();
        return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
    }

    public static string Money(double millions) =>
        Math.Abs(millions) >= 1000 ? $"${millions / 1000:0.00}bn" : Math.Abs(millions) < 0.95 && millions != 0 ? $"${millions:0.0}m" : $"${millions:0}m";
}
