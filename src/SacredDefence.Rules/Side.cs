using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Missiles for the war stock, on order from one supplier.</summary>
public class StockOrder
{
    public WeaponClass Class;
    /// <summary>The nation that makes the rounds: the supplier of the units that fire them.</summary>
    public string Supplier;
    public double Value;
    public int MonthsLeft;
}

/// <summary>One nation's navy, money and relations.</summary>
public class Side
{
    public string Name;
    /// <summary>Peacetime naval budget, in millions of today's dollars a year.</summary>
    public double BudgetPerYear;
    public double Treasury;
    /// <summary>What its people cost, as a share of a rich country's pay.</summary>
    public double PayLevel = 1;
    public List<Unit> Units = new List<Unit>();
    /// <summary>Its aircraft squadrons: Campaign.FormSquadrons.</summary>
    public List<Squadron> Squadrons = new List<Squadron>();
    public List<Order> Orders = new List<Order>();
    /// <summary>Minefields bought and not yet laid.</summary>
    public int MinesInStock;
    /// <summary>Pier-side naval fuel reserves (0 to 1 of 14-day wartime capacity): DFM for ships, JP-5 for aircraft/CVNs.
    /// Replenished daily from intact national refineries/fuel depots (Rung 2), with an emergency civil rationing floor.</summary>
    public double DfmReserve = 1.0, Jp5Reserve = 1.0;
    /// <summary>Patrol zones: areas where assigned ships and aircraft patrol, strike, guard or lay mines.</summary>
    public List<PatrolZone> PatrolZones = new List<PatrolZone>();
    public int NextPatrolZone = 1;
    /// <summary>How each supplier sees this side, from -1 to 1.</summary>
    public Dictionary<string, double> Relations = new Dictionary<string, double>();
    /// <summary>Suppliers that have stopped sending spare parts and missiles. Missiles already in store can still be used.</summary>
    public HashSet<string> SparesCut = new HashSet<string>();
    /// <summary>0 to 3. Each level costs money and narrows the error in what this side knows of the enemy.</summary>
    public int IntelLevel;

    /// <summary>Missiles and torpedoes in store, as their value in millions, by weapon class and by the supplier that
    /// makes them. A unit reloads only from its own supplier's rounds: Styx in store cannot fill an Exocet launcher.
    /// Stock on order.</summary>
    public Dictionary<(WeaponClass Class, string Supplier), double> Stock = new Dictionary<(WeaponClass, string), double>();
    public List<StockOrder> StockOrders = new List<StockOrder>();

    /// <summary>The value in store of one weapon class, from every supplier.</summary>
    public double StockOf(WeaponClass c) => Stock.Where(kv => kv.Key.Class == c).Sum(kv => kv.Value);

    /// <summary>The value in store of one weapon class from one supplier.</summary>
    public double StockOf(WeaponClass c, string supplier) => Stock.TryGetValue((c, supplier), out var v) ? v : 0;

    /// <summary>For the computer: the unit it is saving for, how many, and the month it chose it, or null.</summary>
    public Item Plan;
    public int PlanCount, PlanMonth;
    /// <summary>For the computer: what it sees of the human raises its needs for air cover, anti-submarine forces (both
    /// as game scores) and minefields to sweep. See Campaign.React.</summary>
    public double ReactAir, ReactAsw, ReactMines;
    /// <summary>For the computer: how strong it judges the human's defences, as a multiple of their true strength. Drawn
    /// each month with its usual intelligence error. See Campaign.React.</summary>
    public double SeenDefence = 1;
    /// <summary>For the computer: units past their life that its orders will replace, retired when each order arrives.</summary>
    public Dictionary<Order, Unit> Replaces = new Dictionary<Order, Unit>();
    /// <summary>Credit for used ships, paid monthly.</summary>
    public List<Debt> Debts = new List<Debt>();

    // People.
    /// <summary>People trained since the start, including those now serving and those lost.</summary>
    public double Trained;
    /// <summary>People trained each year.</summary>
    public double Intake;
    /// <summary>Crews of the starting fleet, the measure of the nation's reserve of former sailors.</summary>
    public double StartingCrews;
    /// <summary>Wartime conscripts among the people trained.</summary>
    public double Conscripts;
    public bool ReservistsRecalled;
    /// <summary>The war day the recalled reservists arrive, or 0. The war day conscripts start to arrive, or 0.</summary>
    public int ReservistsDueDay, ConscriptionFromDay;

    // Ledgers, in millions.
    public double SpentOnUnits, SpentOnRunning, SpentOnMissiles, SpentOnIntel, ValueLost;
    /// <summary>The value its national sites have lost to damage, in millions, counted as the damage happens. Repairs do
    /// not give it back.</summary>
    public double SiteValueLost;
    /// <summary>The ids of its sites in the order its crews repair them. Sites not listed come after, most valuable
    /// first.</summary>
    public List<int> RepairOrder = new List<int>();

    /// <summary>The names of the player's groups, by number. A group lives while any unit afloat belongs to it.</summary>
    public Dictionary<int, string> GroupNames = new Dictionary<int, string>();
    public int NextGroup = 1;

    /// <summary>Forms a named group of units, taking them out of any group they were in. Returns its number.</summary>
    public int FormGroup(string name, IEnumerable<Unit> units)
    {
        int id = NextGroup++;
        GroupNames[id] = name;
        foreach (var u in units) u.Group = id;
        return id;
    }

    /// <summary>The groups that still have units afloat, with their units.</summary>
    public IEnumerable<(int id, string name, List<Unit> units)> Groups =>
        Afloat.Where(u => u.Group > 0 && GroupNames.ContainsKey(u.Group)).GroupBy(u => u.Group).OrderBy(g => g.Key)
            .Select(g => (g.Key, GroupNames[g.Key], g.ToList()));

    public IEnumerable<Unit> Afloat => Units.Where(u => !u.Sunk && !u.Retired);

    /// <summary>What every unit still in service is worth now, written off over its life.</summary>
    public double FleetValue => Afloat.Sum(u => u.BookValue);

    public double RelationWith(string supplier) =>
        supplier == Suppliers.Local ? 1 : Relations.TryGetValue(supplier, out var r) ? r : 0.5;


    public bool WillSell(Item item) => RelationWith(item.Supplier) >= Tuning.RefuseBelow;

    /// <summary>Whether a supplier will send missiles now: it must be willing to sell, and must not have stopped spare parts.</summary>
    public bool WillSupply(string supplier) =>
        supplier == Suppliers.Local || RelationWith(supplier) >= Tuning.RefuseBelow && !SparesCut.Contains(supplier);

    /// <summary>Records a purchase's effect on suppliers' views.</summary>
    public void NoteBought(Item item)
    {
        if (item.Supplier == Suppliers.Local) return;
        Relations[item.Supplier] = System.Math.Min(1, RelationWith(item.Supplier) + Tuning.BuyGoodwill);
        foreach (var rival in Suppliers.RivalsOf(item.Supplier))
            Relations[rival] = System.Math.Max(-1, RelationWith(rival) - Tuning.RivalIllwill);
    }
}
