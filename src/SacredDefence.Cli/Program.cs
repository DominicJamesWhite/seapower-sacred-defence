using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence.Cli;

static class Program
{
    const string Usage = @"Sacred Defence campaign model.

    sacred sweep [runs]   run every scripted strategy against the same campaigns to the outbreak of war, and compare
    sacred play [seed [place [a|b [fleets [west|east|none [neighbour|distant [attack|defend [defcon]]]]]]]]   play one campaign by hand
    sacred fleets [all]   check each hand-made starting fleet's cost and crew against its starting value; all lists their units
    sacred classes [csv]  list what a starting navy may hold, with each class's start cost, crew and running cost
    sacred watch strategy [seed [place [a|b [fleets [west|east|none [neighbour|distant [attack|defend [defcon]]]]]]]]   print the log of one campaign played by a scripted strategy, to the outbreak of war

    fleets is the defender's starting fleet and the attacker's, in millions: 1500:6000 by default.
";

    static int Main(string[] args)
    {
        var catalogue = CatalogueFile.Load();
        switch (args.FirstOrDefault())
        {
            case "sweep":
                Sweep(catalogue, args.Length > 1 ? int.Parse(args[1]) : 500);
                return 0;
            case "watch":
                var strategy = Strategy.All.FirstOrDefault(s => s.Name == args.ElementAtOrDefault(1));
                if (strategy == null) { Console.WriteLine("Strategies: " + string.Join(", ", Strategy.All.Select(s => s.Name))); return 1; }
                var watched = RunScripted(catalogue, strategy, args.Length > 2 ? int.Parse(args[2]) : 1,
                    ScenarioFrom(args, 3));
                foreach (var line in watched.Log) Console.WriteLine(line);
                Console.WriteLine($"\nNeighbour: {watched.Doctrine}.");
                if (watched.Distant)
                    Console.WriteLine($"Distant power: {watched.DistantName} from {watched.Theatre.DistantHome}, {watched.Theatre.PassageDays} days away; " +
                                      $"{watched.Neighbour.Units.Count(u => u.ArrivesDay > 0)} of its ships sailed in from home.");
                Console.WriteLine("Your forces at the outbreak of war:");
                foreach (var g in watched.Player.Units.GroupBy(u => u.Item.Name))
                    Console.WriteLine($"  {g.Count(u => !u.Sunk)} of {g.Count()} {g.Key}");
                return 0;
            case "play":
                // play <seed> [<place> [a|b]]: a real place by name, with the player on its side A or B.
                Play.Run(catalogue, args.Length > 1 ? int.Parse(args[1]) : Environment.TickCount,
                    ScenarioFrom(args, 2));
                return 0;
            case "fleets":
                return Fleets(catalogue, args.ElementAtOrDefault(1) == "all");
            case "classes":
                Classes(catalogue, args.ElementAtOrDefault(1) == "csv");
                return 0;
            default:
                Console.Write(Usage);
                return 1;
        }
    }

    /// <summary>A place, side, starting fleets and alignment from the arguments starting at index at, or null if there is no
    /// place.</summary>
    static Scenario ScenarioFrom(string[] args, int at)
    {
        if (args.Length <= at) return null;
        var s = new Scenario { Theatre = args[at], PlayerIsA = args.ElementAtOrDefault(at + 1) == "a" };
        s.Alignment = args.ElementAtOrDefault(at + 3) switch { "west" => Alignment.West, "east" => Alignment.East, _ => Alignment.NonAligned };
        if (args.ElementAtOrDefault(at + 4) == "distant") s.Opponent = Opponent.DistantPower;
        s.PlayAttacker = args.ElementAtOrDefault(at + 5) == "attack";
        var fleets = (args.ElementAtOrDefault(at + 2) ?? "").Split(':');
        if (fleets.Length == 2 && double.TryParse(fleets[0], out double defender) && double.TryParse(fleets[1], out double attacker))
            s.WithStartingFleets(defender, attacker);
        if (int.TryParse(args.ElementAtOrDefault(at + 6), out int defcon)) s.WithDefcon(defcon);
        return s;
    }

    /// <summary>One campaign played by a scripted strategy, to the outbreak of war. The rules do not fight the war: the game
    /// fights every battle.</summary>
    public static Campaign RunScripted(List<Item> catalogue, Strategy strategy, int seed, Scenario scenario = null)
    {
        var c = new Campaign(catalogue, seed, scenario);
        // The strategy's navy is its doctrine's hand-made fleet.
        if (c.Commissioning) c.Commission(c.FleetNavy(strategy.Doctrine));
        var rng = new Random(seed * 7919 + 1);
        while (c.Phase == Phase.Peace)
        {
            strategy.Month(c, rng);
            strategy.Deploy(c);
            c.AdvanceMonth();
        }
        return c;
    }

    static void Sweep(List<Item> catalogue, int runs)
    {
        Console.WriteLine($"{runs} campaigns for each strategy, each run to the outbreak of war. The same campaigns, so the same neighbours, for each.\n");
        Console.WriteLine($"{"strategy",-12}{"delay",8}{"fleet",9}{"bought",9}{"missiles",10}{"left",8}");
        foreach (var strategy in Strategy.All)
        {
            var results = Enumerable.Range(1, runs).Select(seed => RunScripted(catalogue, strategy, seed)).ToList();
            double delay = Median(results.Select(c => c.DelayYears));
            double fleet = results.Average(c => c.Player.FleetValue);
            double bought = results.Average(c => c.Player.SpentOnUnits);
            double missiles = results.Average(c => c.Player.SpentOnMissiles);
            double left = results.Average(c => c.Player.Treasury);
            Console.WriteLine($"{strategy.Name,-12}{delay,7:0.0}y{Campaign.Money(fleet),9}{Campaign.Money(bought),9}{Campaign.Money(missiles),10}{Campaign.Money(left),8}");
        }
        Console.WriteLine(@"
delay: median years the war started after the neighbour was ready. fleet: average value of your forces at the outbreak.
bought, missiles, left: average spent on ships and batteries, spent on missiles, and money in hand at the outbreak.");
    }

    /// <summary>Every class a starting navy may hold, by supplier and kind: its start cost with its war stock, its crew,
    /// and its running cost a year at full pay.</summary>
    static void Classes(List<Item> catalogue, bool csv)
    {
        if (csv)
        {
            Console.WriteLine("key,supplier,kind,start,crew,air_wing");
            foreach (var i in catalogue.Where(i => i.Price > 0 && !i.WhatIf))
                Console.WriteLine(FormattableString.Invariant($"{i.Key},{i.Supplier},{i.Kind},{i.StartCost:0.0},{i.Crew},{i.AirWing}"));
            return;
        }
        Console.WriteLine($"{"key",-26}{"name",-34}{"kind",-11}{"supplier",-13}{"start",8}{"crew",6}{"run",7}  years");
        foreach (var i in catalogue.Where(i => i.Price > 0 && !i.WhatIf && i.Supplier != Suppliers.Local && !i.IsMinefield && i.SecondHand != "only" && !i.IsFixedSite)
                     .OrderBy(i => i.Supplier).ThenBy(i => i.Kind).ThenBy(i => i.StartCost))
            Console.WriteLine($"{i.Key,-26}{Trim(i.Name, 33),-34}{i.Kind,-11}{i.Supplier,-13}{i.StartCost,8:0}{i.Crew,6}{i.RunningCost,7:0.0}  {i.FirstYear}-{(i.LastYear > 0 ? i.LastYear.ToString() : "")}");
    }

    /// <summary>
    /// Checks every hand-made starting fleet. Returns 1 if any check fails.
    /// <list type="bullet">
    /// <item>A fleet costs no more than its starting value, and needs no more crew than the people a navy of that size
    /// has: the limits the commission command enforces. A navy at the smallest value pays a small country's wages, and
    /// larger ones full wages (Tuning.PayLevelFor).</item>
    /// <item>A fleet whose landing ships carry fewer troops than its bloc's landing group has room for the group, which an
    /// attacker gets beside it.</item>
    /// <item>A fleet spends at least 90% of its money, unless it uses at least 95% of its crews, counting those kept for a
    /// landing group.</item>
    /// <item>No kind of unit, such as submarines or patrol aircraft, has fewer than in the same doctrine and bloc's fleet
    /// at the value below. A kind may give way entirely to another, as land-based bombers to a carrier's wing.</item>
    /// <item>Each doctrine has a fleet at each value from each bloc.</item>
    /// </list>
    /// </summary>
    static int Fleets(List<Item> catalogue, bool all)
    {
        var byKey = catalogue.ToDictionary(i => i.Key);
        int failures = 0;
        var below = new Dictionary<(string, string), Dictionary<string, int>>();
        Console.WriteLine($"{"doctrine",-34}{"bloc",-7}{"value",7}{"cost",8}{"crew",12}  problems");
        foreach (var f in FleetData.All.OrderBy(f => f.IsLandingGroup ? 99 : Array.FindIndex(NavyDoctrine.All, d => d.Name == f.Doctrine)).ThenBy(f => Array.IndexOf(StartingFleet.Blocs, f.Bloc)).ThenBy(f => f.Value))
        {
            double budget = f.Value * Scenario.BudgetPerFleetValue;
            double pay = Tuning.PayLevelFor(f.Value);
            double pool = budget / (Tuning.SpendPerPerson * pay) * Tuning.SeaGoingShare;
            var problems = new List<string>();
            double cost = 0, crew = 0;
            foreach (var (key, count) in f.Units)
            {
                if (!byKey.TryGetValue(key, out var i)) { problems.Add($"no class {key}"); continue; }
                if (i.WhatIf) problems.Add($"{key} was never built");
                if (i.Supplier == Suppliers.Local || i.IsMinefield || i.SecondHand == "only" || i.IsFixedSite) problems.Add($"{key} cannot be commissioned");
                cost += i.StartCost * count;
                crew += i.Crew * count;
            }
            if (!f.IsLandingGroup && NavyDoctrine.Named(f.Doctrine) == null) problems.Add("no such doctrine");
            if (cost > f.Value + 1e-6) problems.Add("costs too much");
            if (crew > pool + 1e-6) problems.Add("needs too many crew");

            var kinds = f.Units.Where(u => byKey.ContainsKey(u.key)).GroupBy(u => byKey[u.key].Kind).ToDictionary(g => g.Key, g => g.Sum(u => u.count));
            // An attacker whose fleet's landing ships carry fewer troops than its bloc's landing group also gets the
            // group, which must fit beside it.
            double reserved = 0;
            if (!f.IsLandingGroup)
            {
                var landing = StartingFleet.Find(StartingFleet.LandingGroup, f.Bloc, f.Value);
                double Troops(StartingFleet g) => g.Units.Where(u => byKey.ContainsKey(u.key)).Sum(u => byKey[u.key].Troops * u.count);
                if (landing == null) problems.Add("no landing group at this value");
                else if (Troops(f) < Troops(landing))
                {
                    double lc = landing.Units.Where(u => byKey.ContainsKey(u.key)).Sum(u => byKey[u.key].StartCost * u.count);
                    double lw = landing.Units.Where(u => byKey.ContainsKey(u.key)).Sum(u => byKey[u.key].Crew * u.count);
                    if (cost + lc > f.Value + 1e-6 || crew + lw > pool + 1e-6) problems.Add("no room for the landing group");
                    reserved = lw;
                }
            }
            // Crews kept for the landing group count as used: a fleet short of crews once they are set aside may spend less.
            if (!f.IsLandingGroup && cost < 0.9 * f.Value && crew + reserved < 0.95 * pool) problems.Add($"leaves {Campaign.Money(f.Value - cost)} unspent");
            if (below.TryGetValue((f.Doctrine, f.Bloc), out var lower))
                foreach (var (kind, n) in lower)
                    if (kinds.TryGetValue(kind, out int now) && now < n) problems.Add($"{kind}: {now}, below {n} at the value below");
            below[(f.Doctrine, f.Bloc)] = kinds;
            if (problems.Count > 0) failures++;
            Console.WriteLine($"{Trim(f.Doctrine, 33),-34}{f.Bloc,-7}{f.Value,7:0}{cost,8:0}{crew,6:0}/{pool,-5:0}  {string.Join("; ", problems)}");
            if (all)
                foreach (var (key, count) in f.Units)
                    Console.WriteLine($"      {count,3} {(byKey.TryGetValue(key, out var i) ? i.Name : key)}");
        }
        foreach (var d in NavyDoctrine.All)
            foreach (var bloc in StartingFleet.Blocs)
                foreach (var v in StartingFleet.Values)
                    if (StartingFleet.Find(d.Name, bloc, v) == null) { Console.WriteLine($"Missing: {d.Name}, {bloc}, {v:0}"); failures++; }
        Console.WriteLine(failures == 0 ? "Every fleet passes." : $"{failures} problems.");
        return failures == 0 ? 0 : 1;
    }

    static string Trim(string s, int n) => s.Length <= n ? s : s.Substring(0, n);

    static double Median(IEnumerable<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        return sorted.Count == 0 ? 0 : sorted[sorted.Count / 2];
    }
}
