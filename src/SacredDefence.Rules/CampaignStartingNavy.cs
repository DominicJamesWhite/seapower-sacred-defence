using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The two navies on the first day, in a campaign started from the setup screen.
/// <list type="bullet">
/// <item>The human commissions its own starting navy, with the money a random fleet would have been worth: the
/// "commission" command, once, before the first day. Money not spent goes into the treasury.</item>
/// <item>The computer picks a doctrine its suppliers and money allow, and fills the doctrine's roles in order, each as
/// one or two classes in series.</item>
/// </list>
/// Saves from before this keep their random fleets: Scenario.OwnFleet is off for them.
/// </summary>
public partial class Campaign
{
    /// <summary>The human has still to commission its starting navy, and the money it has for it.</summary>
    public bool Commissioning { get; private set; }
    public double CommissionMoney { get; private set; }
    /// <summary>The doctrine the computer's starting fleet was built to, or null for a random fleet.</summary>
    public NavyDoctrine ComputerDoctrine { get; private set; }

    /// <summary>Most of one class a starting navy has: 12 ships, or 4 of the air arm's units of aircraft. A design choice,
    /// so a role with plenty of money buys a second class rather than a swarm of the first.</summary>
    const int MostShipsOfClass = 12, MostAircraftUnitsOfClass = 4;

    /// <summary>What the human may commission at the start: from any supplier that will sell to it, never mines, and
    /// shore sites only for the defender. A supplier it is cool with may stop spare parts in war, as in the shop.</summary>
    public bool Commissionable(Item i) => CommissionListed(i) && Human.WillSell(i);

    /// <summary>What the commissioning page lists: everything the human could commission if its supplier would sell to it.</summary>
    public bool CommissionListed(Item i) => i.Supplier != Suppliers.Local && !i.IsMinefield && i.SecondHand != "only" && Buyable(Human, i);

    /// <summary>Both starting navies in a campaign from the setup screen: the computer's by doctrine, the human's left to it.</summary>
    void StartingNavies(Func<Item, bool> playerAllowed, Func<Item, bool> neighbourAllowed)
    {
        var (computerValue, computerAllowed, computerPort) = PlayAttacker
            ? (Scenario.PlayerStartFleet, playerAllowed, Theatre.DefenderPort)
            : (Scenario.NeighbourStartFleet, neighbourAllowed, Theatre.AttackerPort);
        NavyDoctrine doctrine;
        if (PlayAttacker) doctrine = NavyDoctrine.Defender.First(d => d.Name == DefenderDoctrine);
        else
        {
            // Open doctrines: those whose core role the navy can afford from its suppliers.
            var open = NavyDoctrine.Attacker.Where(d => Catalogue.Any(i => computerAllowed(i) && d.Roles[0].Fits(i)
                                                                         && i.StartPrice <= d.Roles[0].Share * computerValue
                                                                         && i.RunningCostAt(Neighbour.PayLevel) <= Tuning.StartRunningShareMax * Scenario.NeighbourBudget / 2)).ToList();
            doctrine = open.Count > 0 ? open[rng.Next(open.Count)] : NavyDoctrine.Attacker.Last();
            if (Scenario.Doctrine != null) doctrine = open.FirstOrDefault(d => d.Name == Scenario.Doctrine) ?? doctrine;
            // A neighbour that plans to land gives a tenth of its money to landing ships, taken from every other role alike.
            if (WantsLandingShips)
                doctrine = new NavyDoctrine(doctrine.Name, doctrine.Roles
                    .Select(r => new NavyRole(r.Name, r.Share * 0.9, r.Fits, r.Prefer, r.AirWing)).Append(NavyDoctrine.Landing(0.10)).ToArray());
            Doctrine = doctrine.Name;
            doctrineWeights = doctrine.KindWeights(Catalogue.Where(computerAllowed));
        }
        ComputerDoctrine = doctrine;
        BuildToDoctrine(Computer, doctrine, computerValue, computerAllowed, computerPort);
        Commissioning = true;
        CommissionMoney = PlayAttacker ? Scenario.NeighbourStartFleet : Scenario.PlayerStartFleet;
    }

    /// <summary>
    /// Fills a doctrine's roles in order. Each role has its share of the money and whatever the roles before it left. It
    /// picks a class at random from its two best that it can afford, or from its three dearest if it prefers none, buys
    /// as many as the money and the class limit allow, then a second class with what is left. Carrier aircraft fill only
    /// the room in the carriers bought. The fleet must cost no more to run than a share of the yearly budget, divided
    /// between the roles as the money is, though the first role may have one unit that takes up to half of it all. Money left at the end tops up the classes bought, and the rest goes into the treasury.
    /// </summary>
    void BuildToDoctrine(Side side, NavyDoctrine doctrine, double value, Func<Item, bool> allowed, int port)
    {
        double carry = 0, runCarry = 0;
        double runTotal = Tuning.StartRunningShareMax * side.BudgetPerYear;
        int wingRoom = 0;
        foreach (var role in doctrine.Roles)
        {
            double money = role.Share * value + carry, run = role.Share * runTotal + runCarry;
            bool core = role == doctrine.Roles[0];
            bool CanRun(Item i) => i.RunningCostAt(side.PayLevel) <= run || (core && !side.Units.Any() && i.RunningCostAt(side.PayLevel) <= runTotal / 2);
            var used = new HashSet<Item>();
            for (int cls = 0; cls < 2; cls++)
            {
                var options = Catalogue.Where(i => allowed(i) && role.Fits(i) && i.StartPrice <= money && CanRun(i) && !used.Contains(i)).ToList();
                if (role.AirWing && wingRoom <= 0) options.Clear();
                if (options.Count == 0) break;
                options = role.Prefer != null
                    ? options.OrderByDescending(role.Prefer).ThenBy(i => i.Key).Take(2).ToList()
                    : options.OrderByDescending(i => i.StartPrice).ThenBy(i => i.Key).Take(3).ToList();
                var item = options[rng.Next(options.Count)];
                used.Add(item);
                int n = (int)(money / item.StartPrice);
                if (item.IsAircraft)
                {
                    int size = OrderSize(item);
                    n = Math.Min(n >= size ? n / size * size : n, size * MostAircraftUnitsOfClass);
                }
                else n = Math.Min(n, MostShipsOfClass);
                n = Math.Min(n, item.MostAtStart);
                if (item.RunningCostAt(side.PayLevel) > 0) n = Math.Min(n, Math.Max(1, (int)(run / item.RunningCostAt(side.PayLevel))));
                if (role.AirWing) n = Math.Min(n, wingRoom);
                for (int k = 0; k < n; k++) StartLife(AddUnit(side, item, 1.0, port), starting: true);
                money -= n * item.StartPrice;
                run -= n * item.RunningCostAt(side.PayLevel);
                if (role.AirWing) wingRoom -= n;
                if (item.IsCarrier) wingRoom += n * item.AirWing;
            }
            carry = money;
            runCarry = run;
        }
        // What the class limits left over tops up the classes already bought, dearest first, one ship or one unit of
        // aircraft each round, so the navy is worth what it should be. Carrier aircraft stay within their room.
        var classes = side.Units.Select(u => u.Item).Distinct().Where(i => !i.CarrierCapable || !i.IsAircraft).OrderByDescending(i => i.StartPrice).ToList();
        for (bool added = true; added && classes.Count > 0;)
        {
            added = false;
            foreach (var item in classes)
            {
                int n = item.IsAircraft ? OrderSize(item) : 1;
                if (n * item.StartPrice > carry || n * item.RunningCostAt(side.PayLevel) > runCarry || side.Units.Count(u => u.Item == item) + n > item.MostAtStart) continue;
                for (int k = 0; k < n; k++) StartLife(AddUnit(side, item, 1.0, port), starting: true);
                carry -= n * item.StartPrice;
                runCarry -= n * item.RunningCostAt(side.PayLevel);
                added = true;
            }
        }
        side.Treasury += carry;
    }

    /// <summary>The human commissions its starting navy: each item and how many. Returns why not, or null.</summary>
    public string Commission(IEnumerable<(Item item, int count)> choices)
    {
        if (!Commissioning) return "The starting navy is already commissioned.";
        var list = choices.Where(c => c.count > 0).ToList();
        if (list.Any(c => !Commissionable(c.item))) return "Something chosen is not for sale to you.";
        foreach (var (item, count) in list)
            if (count > item.MostAtStart) return $"Only {item.MostAtStart} of the {item.Name} were built.";
        double cost = list.Sum(c => c.item.StartPrice * c.count);
        if (cost > CommissionMoney + 1e-6) return $"That costs {Money(cost)}; you have {Money(CommissionMoney)}.";
        int port = HomePort(Human);
        foreach (var (item, count) in list)
            for (int k = 0; k < count; k++) Place(AddStarting(Human, item, port));
        // One budget: what the navy did not cost is the first money in the treasury.
        Human.Treasury += Math.Max(0, CommissionMoney - cost);
        Commissioning = false;
        StartCrews(Human);
        StartStocks(Human);
        Say($"Your navy: {Human.Afloat.Count(u => !u.Item.IsFixedSite)} ships, aircraft and shore sites, worth {Money(Human.FleetValue)}. In hand: {Money(Human.Treasury)}. Budget {Money(Human.BudgetPerYear)} a year.");
        int unplaced = Human.Afloat.Count(u => u.Unplaced);
        if (unplaced > 0) Say(unplaced == 1 ? "1 shore site waits to be placed on your land, from FLEET." : $"{unplaced} shore sites wait to be placed on your land, from FLEET.");
        return null;
    }

    Unit AddStarting(Side side, Item item, int port)
    {
        var u = AddUnit(side, item, 1.0, port);
        StartLife(u, starting: true);
        return u;
    }
}
