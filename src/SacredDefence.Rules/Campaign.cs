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
    /// <summary>If no war has started this many months after the neighbour is ready, it attacks anyway.</summary>
    public int MaxDelayMonths = 240;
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
    /// <summary>The version of the shop: which ships and suppliers a campaign has. A save keeps the version it began with, as
    /// a longer list would change its random draws. Version 2 added 56 ships and Japan.</summary>
    public int Shop = LatestShop;
    public const int LatestShop = 2;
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
    /// <summary>The suppliers in this campaign's version of the shop.</summary>
    public readonly string[] Sellers;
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
    /// <summary>What the player believes the neighbour has, by kind: a low and high estimate.</summary>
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
        Catalogue = catalogue.Where(i => i.Price > 0 && i.Shop <= Scenario.Shop).ToList();
        Sellers = Suppliers.In(Scenario.Shop);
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
        Player = new Side { Name = "You", Sellers = Sellers, BudgetPerYear = Scenario.PlayerBudget };
        Neighbour = new Side { Name = "The neighbour", Sellers = Sellers, BudgetPerYear = Scenario.NeighbourBudget };
        foreach (var s in Sellers) Player.Relations[s] = Suppliers.StartingRelation(Scenario.PlayAttacker ? Alignment.NonAligned : Scenario.Alignment, s);

        Doctrine = Doctrines.Keys.ElementAt(rng.Next(Doctrines.Count));
        doctrineWeights = Doctrines[Doctrine];
        int blocDraw = rng.Next(Suppliers.Blocs.Length);
        NeighbourBloc = Suppliers.Blocs[blocDraw];
        // A neighbour in a campaign from the setup screen leans to a bloc as the player does, and buys from every supplier
        // that will sell to it, not from one nation. A distant power still sends its own bloc's units.
        if (Scenario.OwnFleet)
        {
            NeighbourAlignment = (Alignment)blocDraw;
            foreach (var s in Sellers) Neighbour.Relations[s] = Suppliers.StartingRelation(NeighbourAlignment, s);
            NeighbourBloc = Sellers.Where(s => Neighbour.RelationWith(s) >= Tuning.RefuseBelow).ToArray();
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

        Func<Item, bool> playerAllowed = i => i.Supplier != Suppliers.Local && !i.IsMinefield && Player.RelationWith(i.Supplier) >= Tuning.SparesRiskBelow;
        Func<Item, bool> neighbourAllowed = i => NeighbourBloc.Contains(i.Supplier) && (!i.IsLanding || WantsLandingShips);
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
        // Every unit has its place from the first day, so the first tactical mission finds both fleets in port.
        foreach (var u in Player.Afloat.Concat(Neighbour.Afloat)) Place(u);
        ChooseBaseOwner();
        UpdateEstimate();
        NewOffers();
        if (!Commissioning) Say($"Your navy: {Human.Afloat.Count()} ships, worth {Money(Human.FleetValue)}. Budget {Money(Human.BudgetPerYear)} a year.");
    }

    static readonly Dictionary<string, double> PlayerDefaultKinds = new Dictionary<string, double>
        { ["boat"] = 3, ["frigate"] = 1, ["submarine"] = 1, ["sweeper"] = 1, ["fighter"] = 1, ["patrol"] = 0.5 };

    void StartingFleet(Side side, double value, Dictionary<string, double> weights, int port, Func<Item, bool> allowed)
    {
        double left = value;
        for (int tries = 0; tries < 200 && left > 0; tries++)
        {
            var item = Choose(weights, i => allowed(i) && i.Price <= left);
            if (item == null) break;
            // Aircraft come in the air arm's real unit size, or as many of one as the money allows.
            int count = item.IsAircraft ? Math.Max(1, Math.Min(OrderSize(item), (int)(left / item.Price))) : 1;
            for (int n = 0; n < count; n++)
            {
                left -= item.Price;
                StartLife(AddUnit(side, item, 1.0, port), starting: true);
            }
        }
    }

    public static int OrderSize(Item item) => item.UnitSize > 0 ? item.UnitSize : Tuning.DefaultOrderSize;

    Unit AddUnit(Side side, Item item, double readiness, int zone)
    {
        var unit = new Unit(nextUnitId++, item, readiness, zone) { LifeYears = ServiceLifeYears(item) };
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
        if (!item.CanOrder) return $"No build time is known for the {item.Name} yet, so it cannot be ordered.";
        if (!side.WillSell(item)) return $"{item.Supplier} refuses to sell to you.";
        if (!Buyable(side, item)) return "Shore sites and mines are for the defender's coast only.";
        if (side.Treasury < item.Price * count)
            return count > 1 ? $"You have {Money(side.Treasury)}; {count} cost {Money(item.Price * count)}." : $"You have {Money(side.Treasury)}; it costs {Money(item.Price)}.";
        return null;
    }

    /// <summary>Orders an item. Returns why not, or null on success.</summary>
    public string Buy(Side side, Item item)
    {
        if (WhyNotBuy(side, item) is string why) return why;
        side.Treasury -= item.Price;
        side.SpentOnUnits += item.Price;
        side.NoteBought(item);
        NoteShowpiece(side, item);
        side.Orders.Add(new Order { Item = item, MonthsLeft = item.BuildMonths });
        return null;
    }

    /// <summary>Whether a side may buy a kind of item at all: shore sites and mines only go on the defender's coast and in
    /// its waters, so the attacker buys neither.</summary>
    public bool Buyable(Side side, Item item) => side == Player || !item.IsShore;

    /// <summary>Sends a unit to a zone. Shore sites stay on the defender's coast. Aircraft fly from their airbase.</summary>
    public string Station(Unit unit, int zone) => Station(unit, zone, double.NaN, double.NaN);

    /// <summary>Sends a unit to a point at sea, in km on the map, inside a zone. NaN for the zone's middle.</summary>
    public string Station(Unit unit, int zone, double x, double y)
    {
        if (zone < 0 || zone >= Theatre.Zones.Length || !Theatre.IsSea(zone)) return "No such zone.";
        if (unit.Item.IsAircraft) return "Aircraft fly from your airbase. They patrol, strike and defend from there.";
        if (unit.Item.IsShore && PlacesSites && Human.Units.Contains(unit)) return "Shore sites are placed on the map.";
        if (unit.Item.IsShore && !Theatre.IsDefenderCoast(zone)) return "Shore sites can only stand on your coast or islands.";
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
    public void AdvanceMonth()
    {
        if (Phase != Phase.Peace) return;
        foreach (var side in new[] { Player, Neighbour })
        {
            side.Treasury += (side == Player ? PlayerBudget : side.BudgetPerYear) / 12;
            PayRunning(side, 1.0 / 12);
            DriftReadiness(side, 1.0);
            Deliver(side, monthsPassed: 1);
            DeliverStock(side, 1);
            PayDebts(side);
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

    void PayRunning(Side side, double years)
    {
        double running = side.Afloat.Sum(u => u.RunningCostPerYear) * years;
        double intel = side.IntelLevel * Tuning.IntelCostPerLevel * years;
        side.Treasury -= running + intel;
        side.SpentOnRunning += running;
        side.SpentOnIntel += intel;
    }

    void DriftReadiness(Side side, double months)
    {
        foreach (var u in side.Afloat)
        {
            double target = u.TargetReadiness * (1 - ConscriptShare(side) * Tuning.ConscriptReadinessLoss);
            u.Readiness = u.Readiness < target
                ? Math.Min(target, u.Readiness + Tuning.ReadinessGainPerMonth * months)
                : Math.Max(target, u.Readiness - Tuning.ReadinessLossPerMonth * months);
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
            if (order.MonthsLeft > 0) continue;
            side.Orders.Remove(order);
            if (order.Item.IsMinefield)
            {
                side.MinesInStock += Tuning.MinesPerField;
                if (side == Human) Say($"{Tuning.MinesPerField} mines delivered. {side.MinesInStock} in store.", LogKind.Delivery);
                continue;
            }
            int zone = side == Player
                ? order.Item.IsShore ? Theatre.ShoreSiteArea : Theatre.DefenderPort
                : Theatre.AttackerPort;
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
                unit.Cost = order.UsedPrice;
                unit.CostAgeYears = order.UsedAgeYears;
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
        double reserve = Neighbour.BudgetPerYear * Tuning.NeighbourReserveShare;
        for (int n = 0; n < 3; n++)
        {
            var item = Choose(weights, i => NeighbourBloc.Contains(i.Supplier) && i.CanOrder && !i.IsShore
                                            && (!i.IsMinefield || Neighbour.Afloat.Any(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft))
                                            && (!i.IsLanding || WantsLandingShips)
                                            && i.Price * (i.IsAircraft ? OrderSize(i) : 1) <= Neighbour.Treasury - reserve
                                            && CanCrew(Neighbour, i, i.IsAircraft ? OrderSize(i) : 1));
            if (item == null) break;
            for (int k = item.IsAircraft ? OrderSize(item) : 1; k > 0; k--) Buy(Neighbour, item);
        }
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
    /// The neighbour's staff estimate of what an attack would cost it, in millions. It imagines its fleet where its plan
    /// needs it, and asks two things: how much damage the player could do to it there each day, and how long the player's
    /// ships, batteries and submarines there would last against its own strikes. The player's aircraft fly from home, so
    /// they keep striking for the whole campaign. The loss is never more than the fleet is worth.
    /// </summary>
    public double EstimatedAttackCost(double? knownError = null)
    {
        int area = PlanArea;
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface).ToList();
        if (fleet.Count == 0) return double.MaxValue;
        var zones = fleet.ToDictionary(u => u, u => u.Zone);
        foreach (var u in fleet) u.Zone = area;
        // Mines the player could lay there during the campaign count as if already laid.
        (imaginedArea, imaginedLaneMines) = (area, MinesLayable(area, CampaignDays) * Math.Min(1, Tuning.SweptLaneWidthKm / Math.Max(0.1, Theatre.Areas[area].WidthKm)));
        // The neighbour's own staff err; a caller that gives the error draws no chance.
        double error = knownError ?? Math.Exp(Gaussian() * Tuning.NeighbourIntelError);
        double theirs = Threat(Player, Neighbour, area) * error;
        // Aircraft fly from home and submarines cannot be struck from the air: both last the whole campaign.
        double lasting = (Threat(Player, Neighbour, area, onlyAircraft: true) + Threat(Player, Neighbour, area, onlySubmarines: true)) * error;
        double ours = Threat(Neighbour, Player, area);
        foreach (var u in fleet) u.Zone = zones[u];
        imaginedArea = -1;

        double days = CampaignDays;
        // Ships and shore sites there last until the enemy's strikes destroy them. Shore sites must be found first, which takes
        // as many patrols as the chance of finding one allows.
        double toDestroy = Player.Afloat.Where(u => u.Zone == area && u.Item.IsSurface).Sum(u => u.HitPoints)
                           + Player.Afloat.Where(u => u.Zone == area && u.Item.IsShore).Sum(u => u.HitPoints) / Tuning.AirBatteryFindChance;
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
        Plan.Land => Tuning.DaysToHoldGoal + 2 * SailDays(Theatre.AttackerPort, Theatre.Objective),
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

    void UpdateEstimate()
    {
        double spread = Tuning.IntelError / Math.Pow(2, Player.IntelLevel);
        EnemyEstimate.Clear();
        foreach (var group in Neighbour.Afloat.GroupBy(u => u.Item.Kind))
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

    /// <summary>Settles a waiting battle with the auto-resolve.</summary>
    public void AutoBattle(int id)
    {
        var e = PendingBattles.FirstOrDefault(x => x.Id == id);
        if (e == null) return;
        PendingBattles.Remove(e);
        var report = Battle.Fight(e.Zone, e.Units, Player, Neighbour, e.PlayerFound, e.EnemyFound, rng, ShoreFound, WeatherFactor, Rough, PlayerMayAttackAt(e.X, e.Y));
        if (report.MissilesFired + report.TorpedoesFired == 0 && report.Sunk.Count == 0) return;
        Battles.Add(report);
        Say(Describe(report), LogKind.Battle, report.Zone);
    }

    /// <summary>
    /// Settles the waiting battles with the result of a battle fought in Sea Power. The mission held both sides' whole
    /// forces in the theatre, so it settles every battle that was waiting.
    /// <list type="bullet">
    /// <item>Each unit takes its fate, damage and rounds left.</item>
    /// <item>Ships and submarines stay where the battle left them.</item>
    /// <item>Aircraft in the air land, and aircraft that flew rearm before they fly again.</item>
    /// <item>The clock runs on by the time the tactical view ran. See CatchUp.</item>
    /// </list>
    /// </summary>
    public void ApplyBattle(int id, IEnumerable<UnitOutcome> outcomes, int minutes = 0)
    {
        // Battle 0 is a visit to the tactical view with no battle waiting.
        var e = PendingBattles.FirstOrDefault(x => x.Id == id);
        if (e == null && id != 0) return;
        PendingBattles.Clear();
        var report = new BattleReport { Zone = e?.Zone ?? Theatre.Objective, A = Player, B = Neighbour };
        var units = Player.Units.Concat(Neighbour.Units).ToDictionary(u => u.Id);
        foreach (var o in outcomes)
        {
            if (!units.TryGetValue(o.UnitId, out var u) || u.Sunk) continue;
            var side = Player.Units.Contains(u) ? Player : Neighbour;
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
        Say(View(defenderView, attackerView), LogKind.War);
    }

    /// <summary>Whether the human won, once the war is over; null before.</summary>
    public bool? HumanWon => PlayerWon == null ? null : PlayAttacker ? !PlayerWon : PlayerWon;

    /// <summary>Refills a unit's magazines from the side's war stock, as far as the stock goes. Rounds with no price yet
    /// reload freely. A supplier that has stopped sending spares stops its missiles too.</summary>
    void Rearm(Side side, Unit u)
    {
        if (side == Player && Player.SparesCut.Contains(u.Item.Supplier)) return;
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
        {
            int missing = u.Item.LoadOf(c) - u.RoundsOf(c);
            if (missing <= 0) continue;
            double price = u.Item.RoundPriceOf(c);
            int added = price <= 0 ? missing : Math.Min(missing, (int)(side.Stock.GetValueOrDefault(c) / price + 1e-9));
            if (added <= 0) continue;
            u.Rounds[c] = u.RoundsOf(c) + added;
            side.Stock[c] = Math.Max(0, side.Stock.GetValueOrDefault(c) - added * price);
        }
    }

    void SpareParts()
    {
        foreach (var supplier in Sellers)
        {
            if (Player.SparesCut.Contains(supplier) || Player.RelationWith(supplier) >= Tuning.SparesRiskBelow) continue;
            if (!Player.Afloat.Any(u => u.Item.Supplier == supplier)) continue;
            if (rng.NextDouble() >= Tuning.SparesCutChancePerDay) continue;
            Player.SparesCut.Add(supplier);
            if (!PlayAttacker) Say($"{supplier} stops sending spare parts and missiles for its ships.", LogKind.Warning);
        }
        foreach (var u in Player.Afloat.Where(u => Player.SparesCut.Contains(u.Item.Supplier)))
            u.Readiness = Math.Max(0, u.Readiness - Tuning.SparesCutReadinessLossPerDay);
    }

    /// <summary>The neighbour's fleet advances on the goal, retreats to repair when hurt, and sends submarines ahead.</summary>
    /// <summary>The computer's side tracks these units of the human's, as the game's sensors report them in the tactical
    /// view, every ten minutes of war.</summary>
    public void TacticalSeen(IEnumerable<int> ids)
    {
        var set = new HashSet<int>(ids);
        Spot(Computer, Human.Afloat.Where(u => set.Contains(u.Id) && !u.Sunk));
    }

    void AttackerOrders()
    {
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface && !u.Item.IsLanding && u.ArrivesDay <= Today).ToList();
        double hp = fleet.Sum(u => u.HitPoints), left = fleet.Sum(u => u.HitPoints - u.Damage);
        double share = hp == 0 ? 0 : left / hp;
        bool armed = fleet.All(u => u.RearmCost() == 0);
        if (!retreating && share < Tuning.RetreatBelow)
        {
            retreating = true;
            Say("The enemy fleet turns for home to repair.", LogKind.War);
        }
        else if (retreating && share >= Tuning.ReturnAbove && armed && fleet.All(u => u.Zone == Theatre.AttackerPort))
        {
            retreating = false;
            Say("The enemy fleet sails again.", LogKind.War);
        }
        // The fleet sails for its goal, but stops short of the first area on the way it knows to be mined too thickly.
        int front = fleet.Count == 0 ? Theatre.AttackerPort : fleet.OrderBy(u => Theatre.Steps(u.Zone, PlanArea)).First().Zone;
        int mined = Theatre.Route(front, PlanArea).Select(a => (int?)a).FirstOrDefault(a => SweepFirst(a.Value) != a.Value) ?? -1;
        int target = retreating ? Theatre.AttackerPort : mined >= 0 ? Theatre.Towards(mined, Theatre.AttackerPort) : PlanArea;
        foreach (var u in fleet) u.Destination = target;
        // Held back by mines: the sweepers go ahead and clear the lane.
        if (!retreating && mined >= 0)
            foreach (var s in fleet.Where(u => u.Item.IsSweeper)) s.Destination = mined;
        foreach (var sub in Neighbour.Afloat.Where(u => u.Item.IsSubmarine && u.ArrivesDay <= Today)) sub.Destination = Theatre.DefenderWaters;
    }

    /// <summary>Whether the computer defender's ships are out to meet a landing, and the war minute it last tracked one.</summary>
    bool intercepting;
    int landingSeenMinute;

    /// <summary>
    /// The computer defender meets a landing, every hour of war while the human attacks.
    /// <list type="bullet">
    /// <item>Once it tracks one of the human's landing ships at sea, its warships make for the one nearest the objective,
    /// and its submarines for a point between that ship and the objective, in its path.</item>
    /// <item>Shore sites, minelayers on a minefield, ships in refit and ships going home for fuel keep their orders.</item>
    /// <item>Once it has tracked no landing ship for Tuning.DefenderGiveUpHours, its forces go back to their stations.</item>
    /// </list>
    /// </summary>
    void DefenderOrders()
    {
        var (ox, oy) = Theatre.Middle(Theatre.Objective);
        var target = Human.Afloat.Where(u => u.Item.IsLanding && !u.Sunk && Theatre.IsSea(u.Zone) && Tracked(Player, u))
            .OrderBy(u => (u.X - ox) * (u.X - ox) + (u.Y - oy) * (u.Y - oy)).FirstOrDefault();
        if (target == null)
        {
            if (intercepting && WarMinute - landingSeenMinute >= Tuning.DefenderGiveUpHours * 60)
            {
                intercepting = false;
                defender.Deploy(this);
                Say($"{DefenderName}'s ships go back to their stations.", LogKind.War);
            }
            return;
        }
        landingSeenMinute = WarMinute;
        if (!intercepting) Say($"{DefenderName}'s ships sail to meet your landing ships.", LogKind.War, target.Zone);
        intercepting = true;
        bool Free(Unit u) => !u.InRefit && !u.Refuelling && u.Crew != Crew.None && u.ArrivesDay <= Today && u.PatrolZone == 0 && Theatre.IsSea(u.Zone);
        foreach (var u in Player.Afloat.Where(u => u.Item.IsWarship && Free(u)).ToList())
            Station(u, Theatre.AreaAt(target.X, target.Y), target.X, target.Y);
        var (px, py) = Theatre.Berths((target.X + ox) / 2, (target.Y + oy) / 2, 1)[0];
        foreach (var u in Player.Afloat.Where(u => u.Item.IsSubmarine && Free(u)).ToList())
            Station(u, Theatre.AreaAt(px, py), px, py);
    }

    // ---------- Results ----------

    /// <summary>
    /// A battle report in a few short sentences that say whose forces did what: "Enemy air strike: G6, 28 aircraft.
    /// You fired 12, 4 hit. Enemy fired 40, 9 hit. You lost: Osa II missile boat 7, 2 Komar missile boats. Enemy lost: 3 Q-5s."
    /// </summary>
    public string Describe(BattleReport r)
    {
        string place = Theatre.InText(r.Zone);
        string head = r.Air
            ? r.Sorties > 0 ? $"{(r.By == Human ? "Your" : "Enemy")} air strike: {place}, {r.Sorties} aircraft." : $"Air fight: {place}."
            : $"Battle: {place}.";
        var parts = new List<string> { head };
        foreach (var side in new[] { Human, Computer })
        {
            int fired = r.FiredBy(side), hit = r.HitBy(side);
            if (fired > 0) parts.Add($"{(side == Human ? "You" : "Enemy")} fired {fired}, {hit} hit.");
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
                        $"Enemy troops ashore on {Theatre.ObjectiveLabel}. With {TroopsNeeded:N0} ashore and supplied for {Tuning.DaysToHoldGoal} days, the enemy wins. Held {GoalDaysHeld} days.");
                case Plan.Blockade:
                    return ("BLOCKADE", $"{BlockadeDays}/{Tuning.BlockadeDaysToWin} d",
                        $"Days the enemy has held your trade route. At {Tuning.BlockadeDaysToWin} days your economy collapses and the enemy wins.");
                default:
                    double lost = Player.ValueLost - playerLostAtWarStart;
                    double share = lost / Math.Max(1, playerValueAtWarStart);
                    return ("LOSSES", $"{share:P0}/{Tuning.StrikeShareToWin:P0}",
                        $"Share of your forces the enemy has destroyed. At {Tuning.StrikeShareToWin:P0}, if it lost less than it destroyed, the enemy wins.");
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
