using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The two navies on the first day. Both come from the hand-made fleets (StartingFleet): each doctrine has a fleet at
/// each starting value, from each bloc.
/// <list type="bullet">
/// <item>The computer follows the doctrine chosen at setup, or one drawn from those with a fleet its suppliers sell. It
/// takes that doctrine's fleet at its starting value, from the bloc it gets on with best. Money the fleet does not cost
/// goes into its treasury.</item>
/// <item>The human commissions its own starting navy with the money it has for one: the "commission" command, once,
/// before the first day. It may start from any fleet its suppliers sell (CommissionFleets) and change it, or start from
/// nothing. Money not spent goes into the treasury.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>The human has still to commission its starting navy, and the money it has for it.</summary>
    public bool Commissioning { get; private set; }
    public double CommissionMoney { get; private set; }
    /// <summary>The doctrine the computer's navy is built to.</summary>
    public NavyDoctrine ComputerDoctrine { get; private set; }
    /// <summary>The doctrine whose fleet the human's starting navy is most like, by the value of the classes they share, or
    /// null before it commissions one.</summary>
    public string HumanDoctrine { get; private set; }
    /// <summary>The hand-made fleet the computer's navy started from, or null if none was found.</summary>
    public StartingFleet ComputerFleet { get; private set; }

    /// <summary>What the human may commission at the start: from any supplier that will sell to it, never mines. A supplier it is cool with may stop spare parts in war, as in the shop.</summary>
    public bool Commissionable(Item i) => CommissionListed(i) && Human.WillSell(i);

    /// <summary>What the commissioning page lists: everything the human could commission if its supplier would sell to it.</summary>
    public bool CommissionListed(Item i) => i.Supplier != Suppliers.Local && !i.IsMinefield && i.SecondHand != "only" && !i.IsFixedSite;

    /// <summary>The fleets the human may start from: those at its starting value whose every class its suppliers sell, by
    /// doctrine, then by bloc.</summary>
    public List<StartingFleet> CommissionFleets => StartingFleet.At(StartingFleet.ValueFor(CommissionMoney))
        .Where(f => !f.IsLandingGroup && Sells(f, Commissionable))
        .OrderBy(f => Array.FindIndex(NavyDoctrine.All, d => d.Name == f.Doctrine))
        .ThenBy(f => Array.IndexOf(StartingFleet.Blocs, f.Bloc))
        .ToList();

    /// <summary>A fleet's classes and how many, as this campaign's catalogue has them. A class not in it, such as one
    /// never built in a campaign without them, is left out.</summary>
    public List<(Item item, int count)> UnitsOf(StartingFleet fleet) => fleet.Units
        .Select(u => (item: Catalogue.FirstOrDefault(i => i.Key == u.key), u.count))
        .Where(u => u.item != null && u.count > 0)
        .ToList();

    /// <summary>A fleet's classes as a side starts with them. An attacker whose fleet's landing ships carry fewer troops
    /// than the landing group of its bloc and value also gets that group, so it can take ground.</summary>
    public List<(Item item, int count)> StartingUnits(StartingFleet fleet, bool attacker)
    {
        var units = UnitsOf(fleet);
        if (attacker && StartingFleet.Find(StartingFleet.LandingGroup, fleet.Bloc, fleet.Value) is StartingFleet landing)
        {
            var group = UnitsOf(landing);
            if (units.Sum(u => u.item.Troops * u.count) < group.Sum(u => u.item.Troops * u.count)) units.AddRange(group);
        }
        return units;
    }

    /// <summary>Whether a side may have every class of a fleet.</summary>
    bool Sells(StartingFleet fleet, Func<Item, bool> allowed) =>
        fleet.Units.All(u => Catalogue.FirstOrDefault(i => i.Key == u.key) is Item i && allowed(i));

    /// <summary>The computer navy's doctrine. A doctrine chosen at setup holds even if the navy's suppliers sell none of
    /// its fleets: it takes what they do sell of the nearest one.</summary>
    void ChooseComputerDoctrine(Func<Item, bool> playerAllowed, Func<Item, bool> neighbourAllowed)
    {
        var allowed = PlayAttacker ? playerAllowed : neighbourAllowed;
        double value = StartingFleet.ValueFor(PlayAttacker ? Scenario.PlayerStartFleet : Scenario.NeighbourStartFleet);
        ComputerDoctrine = NavyDoctrine.Named(Scenario.Doctrine) ?? DrawDoctrine(allowed, value);
        Doctrine = ComputerDoctrine.Name;
    }

    /// <summary>A doctrine drawn at random from those with a fleet at the starting value that the navy's suppliers sell
    /// whole. If there is none, any doctrine may be drawn.</summary>
    NavyDoctrine DrawDoctrine(Func<Item, bool> allowed, double value)
    {
        var fit = NavyDoctrine.All.Where(d => StartingFleet.At(value).Any(f => f.Doctrine == d.Name && Sells(f, allowed))).ToArray();
        var from = fit.Length > 0 ? fit : NavyDoctrine.All;
        return from[rng.Next(from.Length)];
    }

    /// <summary>
    /// The fleet of a doctrine a side starts from. Of the fleets at its starting value that its suppliers sell whole, it
    /// takes the one from the bloc it gets on with best, by its relations with the fleet's suppliers; a tie is drawn. If
    /// its suppliers sell none whole, it takes the one with most of its value for sale. Null if the doctrine has no fleet
    /// at that value.
    /// </summary>
    StartingFleet ChooseFleet(Side side, NavyDoctrine doctrine, Func<Item, bool> allowed, double value)
    {
        var versions = StartingFleet.At(value).Where(f => f.Doctrine == doctrine.Name).ToList();
        if (versions.Count == 0) return null;
        var whole = versions.Where(f => Sells(f, allowed)).ToList();
        if (whole.Count == 0)
            return versions.OrderByDescending(f => UnitsOf(f).Where(u => allowed(u.item)).Sum(u => u.item.StartCost * u.count)).First();
        double Liking(StartingFleet f) => UnitsOf(f).Select(u => side.RelationWith(u.item.Supplier)).DefaultIfEmpty(0).Average();
        double best = whole.Max(Liking);
        var liked = whole.Where(f => Liking(f) >= best - 1e-9).ToList();
        return liked[rng.Next(liked.Count)];
    }

    /// <summary>A fleet's units that a side may have, in the fleet's order, as many as fit in the money and people given.
    /// A fleet made for the starting value fits whole; this guards one changed by hand.</summary>
    List<(Item item, int count)> Fitted(StartingFleet fleet, bool attacker, Func<Item, bool> allowed, double money, double crews)
    {
        var list = new List<(Item item, int count)>();
        if (fleet == null) return list;
        foreach (var (item, count) in StartingUnits(fleet, attacker))
        {
            if (!allowed(item)) continue;
            int n = count;
            if (item.StartCost > 0) n = Math.Min(n, (int)Math.Floor((money + 1e-6) / item.StartCost));
            if (item.Crew > 0) n = Math.Min(n, (int)Math.Floor((crews + 1e-6) / item.Crew));
            if (n <= 0) continue;
            list.Add((item, n));
            money -= item.StartCost * n;
            crews -= item.Crew * n;
        }
        return list;
    }

    /// <summary>Both starting navies: the computer's from its doctrine's fleet, the human's left to it.</summary>
    void StartingNavies(Func<Item, bool> playerAllowed, Func<Item, bool> neighbourAllowed)
    {
        var (value, allowed, port) = PlayAttacker
            ? (Scenario.PlayerStartFleet, playerAllowed, Theatre.DefenderPort)
            : (Scenario.NeighbourStartFleet, neighbourAllowed, Theatre.AttackerPort);
        ComputerFleet = ChooseFleet(Computer, ComputerDoctrine, allowed, StartingFleet.ValueFor(value));
        double money = value;
        foreach (var (item, count) in Fitted(ComputerFleet, !PlayAttacker, allowed, value, CrewPool(Computer) - Assigned(Computer)))
        {
            for (int k = 0; k < count; k++) StartLife(AddUnit(Computer, item, 1.0, port), starting: true);
            money -= item.StartCost * count;
        }
        Computer.Treasury += Math.Max(0, money);
        Commissioning = true;
        CommissionMoney = PlayAttacker ? Scenario.NeighbourStartFleet : Scenario.PlayerStartFleet;
    }

    /// <summary>The human's starting navy from a doctrine's fleet, for the console app's scripted strategies: the fleet
    /// its suppliers sell from the bloc it gets on with best, cut to its money and people. Empty for a name that is no
    /// doctrine.</summary>
    public List<(Item item, int count)> FleetNavy(string doctrineName)
    {
        var doctrine = NavyDoctrine.Named(doctrineName);
        if (doctrine == null) return new List<(Item, int)>();
        var fleet = ChooseFleet(Human, doctrine, Commissionable, StartingFleet.ValueFor(CommissionMoney));
        return Fitted(fleet, PlayAttacker, Commissionable, CommissionMoney, CommissionCrews);
    }

    /// <summary>The human commissions its starting navy: each item and how many. Returns why not, or null.</summary>
    public string Commission(IEnumerable<(Item item, int count)> choices)
    {
        if (!Commissioning) return "The starting navy is already commissioned.";
        var list = choices.Where(c => c.count > 0).ToList();
        if (list.Any(c => !Commissionable(c.item))) return "Something chosen is not for sale to you.";
        double cost = list.Sum(c => c.item.StartCost * c.count);
        if (cost > CommissionMoney + 1e-6) return $"That costs {Money(cost)}; you have {Money(CommissionMoney)}.";
        double crews = list.Sum(c => c.item.Crew * c.count);
        if (crews > CommissionCrews + 1e-6) return $"That needs {crews:N0} crew; you have {CommissionCrews:N0}.";
        double Alike(StartingFleet f) => UnitsOf(f).Sum(u => u.item.StartCost * Math.Min(u.count, list.Where(c => c.item == u.item).Sum(c => c.count)));
        HumanDoctrine = StartingFleet.At(StartingFleet.ValueFor(CommissionMoney)).Where(f => !f.IsLandingGroup && Alike(f) > 0)
            .OrderByDescending(Alike).Select(f => f.Doctrine).FirstOrDefault();
        int port = HomePort(Human);
        foreach (var (item, count) in list)
            for (int k = 0; k < count; k++) Place(AddStarting(Human, item, port));
        StandAircraft(Human);
        // One budget: what the navy did not cost is the first money in the treasury.
        Human.Treasury += Math.Max(0, CommissionMoney - cost);
        Commissioning = false;
        OrganiseAll();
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
