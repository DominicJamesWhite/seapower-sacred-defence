using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Missiles for the war stock, on order.</summary>
public class StockOrder
{
    public WeaponClass Class;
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
    public List<Unit> Units = new List<Unit>();
    public List<Order> Orders = new List<Order>();
    /// <summary>Minefields bought and not yet laid.</summary>
    public int MinesInStock;
    /// <summary>Patrol zones: areas where assigned ships and aircraft patrol, strike, guard or lay mines.</summary>
    public List<PatrolZone> PatrolZones = new List<PatrolZone>();
    public int NextPatrolZone = 1;
    /// <summary>How each supplier sees this side, from -1 to 1.</summary>
    public Dictionary<string, double> Relations = new Dictionary<string, double>();
    /// <summary>Suppliers that have stopped sending spare parts.</summary>
    public HashSet<string> SparesCut = new HashSet<string>();
    /// <summary>0 to 3. Each level costs money and narrows the error in what this side knows of the enemy.</summary>
    public int IntelLevel;

    /// <summary>Missiles and torpedoes in store, by weapon class, as their value in millions. Stock on order.</summary>
    public Dictionary<WeaponClass, double> Stock = new Dictionary<WeaponClass, double>();
    public List<StockOrder> StockOrders = new List<StockOrder>();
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

    /// <summary>The suppliers in this campaign's version of the shop.</summary>
    public string[] Sellers = Suppliers.All;

    public bool WillSell(Item item) => RelationWith(item.Supplier) >= Tuning.RefuseBelow;

    /// <summary>Records a purchase's effect on suppliers' views.</summary>
    public void NoteBought(Item item)
    {
        if (item.Supplier == Suppliers.Local) return;
        Relations[item.Supplier] = System.Math.Min(1, RelationWith(item.Supplier) + Tuning.BuyGoodwill);
        foreach (var rival in Suppliers.RivalsOf(item.Supplier).Where(r => Sellers.Contains(r) && Sellers.Contains(item.Supplier)))
            Relations[rival] = System.Math.Max(-1, RelationWith(rival) - Tuning.RivalIllwill);
    }
}
