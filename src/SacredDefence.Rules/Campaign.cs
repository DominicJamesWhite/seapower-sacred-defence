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
}

/// <summary>
/// The small nation's campaign against its neighbour: monthly turns in peace, daily turns in war.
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
    public readonly string Doctrine;
    public readonly string[] NeighbourBloc;
    Dictionary<string, double> doctrineWeights;
    bool retreating;
    double resolveAtWarStart;

    /// <summary>Mines laid by the player, by zone.</summary>
    public readonly Dictionary<int, int> Mines = new Dictionary<int, int>();
    /// <summary>Mines the attacker knows about, by zone.</summary>
    readonly HashSet<int> knownMines = new HashSet<int>();

    /// <summary>Messages for the player, oldest first.</summary>
    public readonly List<string> Log = new List<string>();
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
        Catalogue = catalogue.Where(i => i.Price > 0).ToList();
        Scenario = scenario ?? new Scenario();
        rng = new Random(seed);
        // Drawn even when the theatre is chosen, so the rest of the campaign's draws are the same either way.
        var drawn = Theatre.All[rng.Next(Theatre.All.Length)]();
        Theatre = Scenario.Theatre == null ? drawn : Theatre.All.Select(make => make()).FirstOrDefault(t => t.Name == Scenario.Theatre) ?? drawn;
        Player = new Side { Name = "You", BudgetPerYear = Scenario.PlayerBudget };
        Player.MineZone = Enumerable.Range(0, Theatre.Areas.Count).Where(CanMine).OrderBy(a => Theatre.Steps(a, Theatre.Objective)).DefaultIfEmpty(Theatre.Objective).First();
        Neighbour = new Side { Name = "The neighbour", BudgetPerYear = Scenario.NeighbourBudget };
        foreach (var s in Suppliers.All) Player.Relations[s] = 0.5;

        Doctrine = Doctrines.Keys.ElementAt(rng.Next(Doctrines.Count));
        doctrineWeights = Doctrines[Doctrine];
        NeighbourBloc = Suppliers.Blocs[rng.Next(Suppliers.Blocs.Length)];
        EarliestWarMonth = rng.Next(Tuning.EarliestWarMonthMin, Tuning.EarliestWarMonthMax + 1);
        ChooseAim();
        // A neighbour that plans to land buys landing ships.
        if (WarPlan == Plan.Land) doctrineWeights = new Dictionary<string, double>(doctrineWeights) { ["landing"] = 1.5 };

        StartingFleet(Player, Scenario.PlayerStartFleet, PlayerDefaultKinds, Theatre.DefenderPort,
            i => i.Supplier != Suppliers.Local && !i.IsMinefield);
        StartingFleet(Neighbour, Scenario.NeighbourStartFleet, doctrineWeights, Theatre.AttackerPort,
            i => NeighbourBloc.Contains(i.Supplier) && (!i.IsLanding || WantsLandingShips));
        StartCrews(Player);
        StartCrews(Neighbour);
        StartStocks(Player);
        StartStocks(Neighbour);
        ChooseBaseOwner();
        UpdateEstimate();
        NewOffers();
        Say($"Your navy: {Player.Afloat.Count()} ships, worth {Money(Player.FleetValue)}. Budget {Money(Player.BudgetPerYear)} a year.");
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

    static int OrderSize(Item item) => item.UnitSize > 0 ? item.UnitSize : Tuning.DefaultOrderSize;

    Unit AddUnit(Side side, Item item, double readiness, int zone)
    {
        var unit = new Unit(nextUnitId++, item, readiness, zone) { LifeYears = ServiceLifeYears(item) };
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

    /// <summary>Orders an item. Returns why not, or null on success.</summary>
    public string Buy(Side side, Item item)
    {
        if (Phase == Phase.Over) return "The campaign is over.";
        if (!item.CanOrder) return $"No build time is known for the {item.Name} yet, so it cannot be ordered.";
        if (!side.WillSell(item)) return $"{item.Supplier} refuses to sell to you.";
        if (side.Treasury < item.Price) return $"You have {Money(side.Treasury)}; it costs {Money(item.Price)}.";
        side.Treasury -= item.Price;
        side.SpentOnUnits += item.Price;
        side.NoteBought(item);
        NoteShowpiece(side, item);
        side.Orders.Add(new Order { Item = item, MonthsLeft = item.BuildMonths });
        return null;
    }

    /// <summary>Sends a unit to a zone. Shore sites stay on the defender's coast. Aircraft fly from their airbase.</summary>
    public string Station(Unit unit, int zone)
    {
        if (zone < 0 || zone >= Theatre.Zones.Length || !Theatre.IsSea(zone)) return "No such zone.";
        if (unit.Item.IsAircraft) return "Aircraft fly from your airbase. They patrol, strike and defend from there.";
        if (unit.Item.IsShore && !Theatre.IsDefenderCoast(zone)) return "Shore sites can only stand on your coast or islands.";
        unit.Destination = zone;
        unit.Station = zone;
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
        NeighbourBuys();
        MarketMonth();
        NeighbourBuysUsed();
        TopUpStock(Neighbour, Tuning.NeighbourStockReloads, Neighbour.BudgetPerYear * Tuning.NeighbourReserveShare);
        PeacePolitics();
        CheckBaseRights();
        Events();
        UpdateEstimate();
        Month++;
        ConsiderAttack();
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
                if (side == Player) Say($"{Tuning.MinesPerField} mines have arrived.");
                continue;
            }
            int zone = side == Player
                ? order.Item.IsShore ? Theatre.ShoreSiteArea : Theatre.DefenderPort
                : Theatre.AttackerPort;
            var crew = BestCrew(side, order.Item);
            var unit = AddUnit(side, order.Item, Tuning.NewShipReadiness, zone);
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
            if (side == Player)
                Say(crew == Crew.None ? $"{unit.Name} has been delivered, but there is no one to crew it. It waits in port."
                    : crew == Crew.Reduced ? $"{unit.Name} has entered service with half a crew."
                    : $"{unit.Name} has entered service.");
        }
    }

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
            var item = Choose(weights, i => NeighbourBloc.Contains(i.Supplier) && i.CanOrder && !i.IsShore && !i.IsMinefield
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
                Say(Pick("A fishing boat is fired on near the border.", "The neighbour's new leader makes a speech about lost islands.",
                    "Your ambassador is expelled.", "A neighbour patrol boat shadows your frigate for two days."));
            }
            else
            {
                Tension *= 0.85;
                Say(Pick("The neighbour's moderates win an election.", "Talks on fishing rights make progress.",
                    "The neighbour's economy is in trouble; its papers talk of cuts."));
            }
        }
        if (rng.NextDouble() < Tuning.LeakChance)
        {
            bool lie = rng.NextDouble() < 0.3;
            if (rng.NextDouble() < 0.5)
            {
                int yearsLeft = Math.Max(0, (EarliestWarMonth - Month) / 12) + (lie ? rng.Next(-2, 3) : 0);
                Say($"The neighbour's foreign minister tells a newspaper the navy will be \"ready to defend our rights\" within {Math.Max(1, yearsLeft)} years.");
            }
            else if (Neighbour.Orders.Count > 0 && !lie)
                Say($"A defence magazine reports the neighbour has ordered a {Neighbour.Orders[rng.Next(Neighbour.Orders.Count)].Item.Name}.");
            else
                Say($"A defence magazine reports the neighbour has ordered a {Catalogue[rng.Next(Catalogue.Count)].Name}.");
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
    public double EstimatedAttackCost()
    {
        int area = PlanArea;
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface).ToList();
        if (fleet.Count == 0) return double.MaxValue;
        var zones = fleet.ToDictionary(u => u, u => u.Zone);
        foreach (var u in fleet) u.Zone = area;
        // Mines the player could lay there during the campaign count as if already laid.
        double lane = LaneMines.GetValueOrDefault(area);
        LaneMines[area] = lane + MinesLayable(area, CampaignDays) * LaneShare(area);
        double error = Math.Exp(Gaussian() * Tuning.NeighbourIntelError);
        double theirs = Threat(Player, Neighbour, area) * error;
        // Aircraft fly from home and submarines cannot be struck from the air: both last the whole campaign.
        double lasting = (Threat(Player, Neighbour, area, onlyAircraft: true) + Threat(Player, Neighbour, area, onlySubmarines: true)) * error;
        double ours = Threat(Neighbour, Player, area);
        foreach (var u in fleet) u.Zone = zones[u];
        LaneMines[area] = lane;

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
            Say(Pick("The neighbour calls up its naval reserves for \"exercises\".", "Satellite photos show the neighbour's fleet fuelling in port.",
                "The neighbour's embassy sends its families home.", "Neighbour warships exercise off your coast."));
    }

    void UpdateEstimate()
    {
        double spread = Tuning.IntelError / Math.Pow(2, Player.IntelLevel);
        EnemyEstimate.Clear();
        foreach (var group in Neighbour.Afloat.GroupBy(u => u.Item.Kind))
        {
            double guess = group.Count() * Math.Exp(Gaussian() * spread);
            EnemyEstimate[group.Key] = ((int)Math.Floor(guess * Math.Exp(-spread)), (int)Math.Ceiling(guess * Math.Exp(spread)));
        }
    }

    // ---------- War ----------

    void StartWar()
    {
        Phase = Phase.War;
        WarStartMonth = Month;
        resolveAtWarStart = Resolve();
        // The attacker planned the war, so it calls up its reservists and conscripts at once.
        RecallReservists(Neighbour);
        CallUpConscripts(Neighbour);
        RallyAtWarStart();
        StartAim();
        Say($"WAR. The neighbour attacks after {Month / 12} years and {Month % 12} months. It wants {AimDescription}.");
    }

    /// <summary>One day of war or ceasefire, with every battle settled by the auto-resolve.</summary>
    public void AdvanceDay()
    {
        if (!BeginDay()) return;
        foreach (int zone in PendingBattles.ToList()) AutoBattle(zone);
        EndDay();
    }

    /// <summary>Areas where fleets meet today and a battle is due, until each is settled.</summary>
    public readonly List<int> PendingBattles = new List<int>();
    Dictionary<Side, HashSet<int>> foundToday;
    bool dayOpen;
    double lostBeforeToday;

    /// <summary>Who has found whom in an area today: the player, then the enemy.</summary>
    public (bool player, bool enemy) FoundIn(int zone) => (foundToday[Player].Contains(zone), foundToday[Neighbour].Contains(zone));

    /// <summary>
    /// The first part of a day of war: money, upkeep, orders, movement, searching and the air war. It leaves the day's
    /// battles in PendingBattles. Each must then be settled, by AutoBattle or by ApplyBattle with the result of a battle
    /// fought in Sea Power, before EndDay. Returns false if there are no battles to settle: in a ceasefire, or when not at war.
    /// </summary>
    public bool BeginDay()
    {
        PendingBattles.Clear();
        if (Phase != Phase.War && Phase != Phase.Ceasefire) return false;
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
            if (--CeasefireDaysLeft <= 0)
            {
                Phase = Phase.War;
                Pressure = 0;
                Say("The ceasefire ends. The war resumes.");
            }
            return false;
        }

        lostBeforeToday = Neighbour.ValueLost;
        DrawWeather();
        WarPolitics();
        CheckBaseRights();
        AttackerOrders();
        LandingOrders();
        MinelayingOrders();
        SupplyOrders(Player);
        SupplyOrders(Neighbour);
        Move(Player);
        Move(Neighbour);
        Sweep();
        LayMines();
        NeutralShipping();
        // Ships and aircraft search first. Aircraft then strike what was found, before the fleets fight.
        var found = foundToday = new Dictionary<Side, HashSet<int>> { [Player] = new HashSet<int>(), [Neighbour] = new HashSet<int>() };
        foreach (int zone in Theatre.SeaAreas)
        {
            if (Finds(Player, Neighbour, zone)) found[Player].Add(zone);
            if (Finds(Neighbour, Player, zone)) found[Neighbour].Add(zone);
        }
        AssignCarriers(Player);
        AssignCarriers(Neighbour);
        AirDay(found);
        foreach (int zone in Theatre.SeaAreas)
        {
            bool mine = Player.Afloat.Any(u => u.Zone == zone && !u.Item.IsAircraft), theirs = Neighbour.Afloat.Any(u => u.Zone == zone && !u.Item.IsAircraft);
            if (!mine || !theirs) continue;
            bool weFind = found[Player].Contains(zone), theyFind = found[Neighbour].Contains(zone);
            bool submarines = Player.Afloat.Concat(Neighbour.Afloat).Any(u => u.Zone == zone && u.Item.IsSubmarine);
            if (!weFind && !theyFind && !submarines) continue;
            PendingBattles.Add(zone);
        }
        dayOpen = true;
        return true;
    }

    /// <summary>Settles a pending battle with the auto-resolve.</summary>
    public void AutoBattle(int zone)
    {
        if (!PendingBattles.Remove(zone)) return;
        var (weFind, theyFind) = FoundIn(zone);
        var report = Battle.Fight(zone, Player, Neighbour, weFind, theyFind, rng, ShoreFound, WeatherFactor, Rough, PlayerMayAttack(zone));
        if (report.MissilesFired + report.TorpedoesFired == 0 && report.Sunk.Count == 0) return;
        Battles.Add(report);
        Say(Describe(report));
    }

    /// <summary>Settles a pending battle with the result of a battle fought in Sea Power: each unit's fate, damage and rounds.</summary>
    public void ApplyBattle(int zone, IEnumerable<UnitOutcome> outcomes)
    {
        if (!PendingBattles.Remove(zone)) return;
        var report = new BattleReport { Zone = zone, A = Player, B = Neighbour };
        var units = Player.Units.Concat(Neighbour.Units).ToDictionary(u => u.Id);
        foreach (var o in outcomes)
        {
            if (!units.TryGetValue(o.UnitId, out var u) || u.Sunk) continue;
            foreach (var kv in o.Rounds) u.Rounds[kv.Key] = Math.Min(u.Item.LoadOf(kv.Key), Math.Max(0, kv.Value));
            if (o.Sunk)
            {
                u.Sunk = true;
                report.Sunk.Add(u);
                (Player.Units.Contains(u) ? Player : Neighbour).ValueLost += u.BookValue;
            }
            else u.Damage = Math.Max(u.Damage, o.DamageShare * u.HitPoints);
        }
        report.MissilesFired = outcomes.Sum(o => o.MissilesFired);
        Battles.Add(report);
        Say("Fought in Sea Power. " + Describe(report));
    }

    /// <summary>The last part of a day of war, once its battles are settled: repair, rearm, control, landings, will and the end.</summary>
    public void EndDay()
    {
        if (!dayOpen) return;
        dayOpen = false;
        foreach (int zone in PendingBattles.ToList()) AutoBattle(zone);
        foreach (var side in new[] { Player, Neighbour })
        {
            Repair(side, anywhere: false);
            foreach (var u in side.Afloat.Where(u => FriendlyPort(side, u.Zone) || u.Item.IsShore))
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
            Say($"Outside pressure forces a ceasefire for {Tuning.CeasefireDays} days. Both sides repair and rearm.");
        }
    }

    /// <summary>
    /// Whether a side's ships and shore sites find the enemy's surface ships in a zone today. Each of its units there
    /// searches with its radar, limited by the horizon. Submarines report what they meet, and the defender's coast
    /// watchers watch its own coast. Aircraft search separately.
    /// </summary>
    public bool Finds(Side side, Side enemy, int zone)
    {
        if (!enemy.Afloat.Any(u => u.Zone == zone && u.Item.IsSurface)) return false;
        double miss = 1;
        foreach (var u in side.Afloat.Where(u => u.Zone == zone && !u.Item.IsAircraft))
        {
            double horizon = u.Item.IsShore ? Tuning.ShoreHorizonKm : u.Item.IsSubmarine ? Tuning.SubmarineHorizonKm : Tuning.ShipHorizonKm;
            double reach = Math.Min(u.Item.SurfaceRadarKm, horizon) * u.Readiness;
            miss *= Math.Exp(-reach / Tuning.ZoneSearchKm);
            if (u.Item.IsSubmarine) miss *= 1 - Tuning.SubmarineReportChance * u.Readiness;
        }
        if (side == Player && Theatre.IsDefenderCoast(zone)) miss *= 1 - Tuning.CoastWatchChance;
        return rng.NextDouble() >= miss;
    }

    void End(bool playerWon, string message)
    {
        Phase = Phase.Over;
        PlayerWon = playerWon;
        Say(message);
    }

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
        foreach (var supplier in Suppliers.All)
        {
            if (Player.SparesCut.Contains(supplier) || Player.RelationWith(supplier) >= Tuning.SparesRiskBelow) continue;
            if (!Player.Afloat.Any(u => u.Item.Supplier == supplier)) continue;
            if (rng.NextDouble() >= Tuning.SparesCutChancePerDay) continue;
            Player.SparesCut.Add(supplier);
            Say($"{supplier} stops sending spare parts and missiles for its ships.");
        }
        foreach (var u in Player.Afloat.Where(u => Player.SparesCut.Contains(u.Item.Supplier)))
            u.Readiness = Math.Max(0, u.Readiness - Tuning.SparesCutReadinessLossPerDay);
    }

    /// <summary>The neighbour's fleet advances on the goal, retreats to repair when hurt, and sends submarines ahead.</summary>
    void AttackerOrders()
    {
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface && !u.Item.IsLanding).ToList();
        double hp = fleet.Sum(u => u.HitPoints), left = fleet.Sum(u => u.HitPoints - u.Damage);
        double share = hp == 0 ? 0 : left / hp;
        bool armed = fleet.All(u => u.RearmCost() == 0);
        if (!retreating && share < Tuning.RetreatBelow)
        {
            retreating = true;
            Say("The neighbour's fleet turns for home to repair.");
        }
        else if (retreating && share >= Tuning.ReturnAbove && armed && fleet.All(u => u.Zone == Theatre.AttackerPort))
        {
            retreating = false;
            Say("The neighbour's fleet sails again.");
        }
        // The fleet sails for its goal, but stops short of the first area on the way it knows to be mined too thickly.
        int front = fleet.Count == 0 ? Theatre.AttackerPort : fleet.OrderBy(u => Theatre.Steps(u.Zone, PlanArea)).First().Zone;
        int mined = Theatre.Route(front, PlanArea).Select(a => (int?)a).FirstOrDefault(a => SweepFirst(a.Value) != a.Value) ?? -1;
        int target = retreating ? Theatre.AttackerPort : mined >= 0 ? Theatre.Towards(mined, Theatre.AttackerPort) : PlanArea;
        foreach (var u in fleet) u.Destination = target;
        // Held back by mines: the sweepers go ahead and clear the lane.
        if (!retreating && mined >= 0)
            foreach (var s in fleet.Where(u => u.Item.IsSweeper)) s.Destination = mined;
        foreach (var sub in Neighbour.Afloat.Where(u => u.Item.IsSubmarine)) sub.Destination = Theatre.DefenderWaters;
    }

    void Move(Side side)
    {
        foreach (var u in side.Afloat.Where(u => (u.Zone != u.Destination || u.PassageDaysLeft > 0) && !u.Item.IsShore && !u.Item.IsAircraft
                                          && u.Crew != Crew.None && !u.InRefit).ToList())
        {
            // A ship on a long passage sails on whatever the weather.
            if (u.PassageDaysLeft > 0)
            {
                if (--u.PassageDaysLeft == 0) u.Zone = u.PassageTo;
                continue;
            }
            if (Rough && u.Item.Kind == "boat") continue;
            // A day's sailing at cruising speed, across as many areas as it reaches. On a map with no real distances
            // (areas a day apart), one area a day.
            double km = Theatre.Place == null ? 0 : u.Item.CruiseKnots * Tuning.KmPerNauticalMile * 24;
            bool first = true;
            while (u.Zone != u.Destination)
            {
                int next = Theatre.Towards(u.Zone, u.Destination);
                int days = Theatre.DaysBetween(u.Zone, next);
                if (days > 1)
                {
                    if (!first) break;
                    // A ship sets out on a long passage only with fuel for it, or with a supply ship alongside.
                    bool escorted = u.Item.IsSupply || side.Afloat.Any(s => s.Item.IsSupply && s != u && s.Zone == u.Zone);
                    if (!escorted && u.Item.EnduranceDays > 0 && days > u.Item.EnduranceDays - u.DaysAtSea) break;
                    (u.PassageTo, u.PassageDaysLeft, u.Zone) = (next, days - 1, Theatre.Passage);
                    break;
                }
                double step = Theatre.DistanceKm(u.Zone, next);
                if (!first && step > km) break;
                km -= step;
                first = false;
                u.Zone = next;
                if (side == Neighbour && u.Item.IsSurface) MineCheck(u);
                if (u.Sunk) break;
            }
        }
    }

    // ---------- Results ----------

    public string Describe(BattleReport r)
    {
        var parts = new List<string> { r.Air ? (r.Sorties > 0 ? $"Air strike on {Theatre.Zones[r.Zone]}:" : $"Air patrol over {Theatre.Zones[r.Zone]}:") : $"Battle in {Theatre.Zones[r.Zone]}:" };
        if (r.Sorties > 0) parts.Add($"{r.Sorties} aircraft attacked.");
        if (r.MissilesFired > 0) parts.Add($"{r.MissilesFired} missiles fired, {r.MissilesHit} hit.");
        if (r.TorpedoesFired > 0) parts.Add($"{r.TorpedoesFired} torpedoes fired, {r.TorpedoesHit} hit.");
        string Lost(IEnumerable<Unit> units) => string.Join(", ", units.GroupBy(u => u.Item.Name)
            .Select(g => g.Count() == 1 ? g.First().Name : $"{g.Count()} {g.Key}"));
        var ours = r.Sunk.Where(u => Player.Units.Contains(u)).ToList();
        var theirs = r.Sunk.Where(u => Neighbour.Units.Contains(u)).ToList();
        if (theirs.Any(u => !u.Item.IsAircraft)) parts.Add($"Enemy sunk or destroyed: {Lost(theirs.Where(u => !u.Item.IsAircraft))}.");
        if (theirs.Any(u => u.Item.IsAircraft)) parts.Add($"Enemy aircraft shot down: {Lost(theirs.Where(u => u.Item.IsAircraft))}.");
        if (ours.Any(u => !u.Item.IsAircraft)) parts.Add($"You lost: {Lost(ours.Where(u => !u.Item.IsAircraft))}.");
        if (ours.Any(u => u.Item.IsAircraft)) parts.Add($"Your aircraft shot down: {Lost(ours.Where(u => u.Item.IsAircraft))}.");
        return string.Join(" ", parts);
    }

    /// <summary>Years the war started after the neighbour was ready.</summary>
    public double DelayYears => WarStartMonth < 0 ? 0 : Math.Max(0, WarStartMonth - EarliestWarMonth) / 12.0;

    public string When => Phase == Phase.Peace ? $"Year {Month / 12 + 1}, month {Month % 12 + 1}" : $"War day {WarDay}";

    void Say(string message) => Log.Add($"{When}: {message}");

    string Pick(params string[] options) => options[rng.Next(options.Length)];

    double Gaussian()
    {
        double u1 = 1 - rng.NextDouble(), u2 = rng.NextDouble();
        return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
    }

    public static string Money(double millions) =>
        Math.Abs(millions) >= 1000 ? $"${millions / 1000:0.00}bn" : $"${millions:0}m";
}
