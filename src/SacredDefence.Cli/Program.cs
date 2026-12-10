using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence.Cli;

static class Program
{
    const string Usage = @"Sacred Defence campaign model.

    sacred sweep [runs]   run every scripted strategy against the same campaigns, and compare
    sacred play [seed [place [a|b [rank [west|east|none [neighbour|distant [attack|defend [defcon]]]]]]]]   play one campaign by hand
    sacred watch strategy [seed [place [a|b [rank [west|east|none [neighbour|distant [attack|defend [defcon]]]]]]]]   print the log of one campaign played by a scripted strategy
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
                Console.WriteLine("Your forces at the end:");
                foreach (var g in watched.Player.Units.GroupBy(u => u.Item.Name))
                    Console.WriteLine($"  {g.Count(u => !u.Sunk)} of {g.Count()} {g.Key}");
                return 0;
            case "play":
                // play <seed> [<place> [a|b]]: a real place by name, with the player on its side A or B.
                Play.Run(catalogue, args.Length > 1 ? int.Parse(args[1]) : Environment.TickCount,
                    ScenarioFrom(args, 2));
                return 0;
            default:
                Console.Write(Usage);
                return 1;
        }
    }

    /// <summary>One campaign played by a scripted strategy, to its end.</summary>
    /// <summary>A place, side, rank and alignment from the arguments starting at index at, or null if there is no place.</summary>
    static Scenario ScenarioFrom(string[] args, int at)
    {
        if (args.Length <= at) return null;
        var s = new Scenario { Theatre = args[at], PlayerIsA = args.ElementAtOrDefault(at + 1) == "a" };
        s.Alignment = args.ElementAtOrDefault(at + 3) switch { "west" => Alignment.West, "east" => Alignment.East, _ => Alignment.NonAligned };
        if (args.ElementAtOrDefault(at + 4) == "distant") s.Opponent = Opponent.DistantPower;
        s.PlayAttacker = args.ElementAtOrDefault(at + 5) == "attack";
        if (int.TryParse(args.ElementAtOrDefault(at + 2), out int rank)) s.WithRank(rank);
        if (int.TryParse(args.ElementAtOrDefault(at + 6), out int defcon)) s.WithDefcon(defcon);
        return s;
    }

    public static Campaign RunScripted(List<Item> catalogue, Strategy strategy, int seed, Scenario scenario = null)
    {
        var c = new Campaign(catalogue, seed, scenario);
        var rng = new Random(seed * 7919 + 1);
        while (c.Phase == Phase.Peace)
        {
            strategy.Month(c, rng);
            strategy.Deploy(c);
            c.AdvanceMonth();
        }
        strategy.Deploy(c);
        c.RecallReservists(c.Player);
        c.CallUpConscripts(c.Player);
        if (strategy.Forward) c.LiftLimits();
        while ((c.Phase == Phase.War || c.Phase == Phase.Ceasefire) && c.WarDay < 5000)
        {
            if (c.WarDay % 30 == 0) strategy.Deploy(c);
            strategy.Air(c);
            c.AdvanceDay();
        }
        return c;
    }

    static void Sweep(List<Item> catalogue, int runs)
    {
        Console.WriteLine($"{runs} campaigns for each strategy. The same campaigns, so the same neighbours, for each.\n");
        Console.WriteLine($"{"strategy",-12}{"won",6}{"delay",8}{"war days",10}{"exchange",10}{"ceasefires",12}{"bought",9}{"missiles",10}{"left",8}");
        var byDoctrine = new Dictionary<string, Dictionary<string, (int won, int n)>>();
        var byTheatre = new Dictionary<string, Dictionary<string, (int won, int n)>>();
        var byPlan = new Dictionary<string, Dictionary<string, (int won, int n)>>();
        foreach (var strategy in Strategy.All)
        {
            var results = Enumerable.Range(1, runs).Select(seed => RunScripted(catalogue, strategy, seed)).ToList();
            double won = results.Count(c => c.PlayerWon == true) / (double)runs;
            double delay = Median(results.Select(c => c.DelayYears));
            double days = Median(results.Select(c => (double)c.WarDay));
            double exchange = results.Sum(c => c.Neighbour.ValueLost) / Math.Max(1, results.Sum(c => c.Player.ValueLost));
            double ceasefires = results.Average(c => c.Ceasefires);
            double bought = results.Average(c => c.Player.SpentOnUnits);
            double missiles = results.Average(c => c.Player.SpentOnMissiles);
            double left = results.Average(c => c.Player.Treasury);
            Console.WriteLine($"{strategy.Name,-12}{won,6:P0}{delay,7:0.0}y{days,10:0}{exchange,10:0.00}{ceasefires,12:0.0}{Campaign.Money(bought),9}{Campaign.Money(missiles),10}{Campaign.Money(left),8}");
            byDoctrine[strategy.Name] = results.GroupBy(c => c.Doctrine)
                .ToDictionary(g => g.Key, g => (g.Count(c => c.PlayerWon == true), g.Count()));
            byPlan[strategy.Name] = results.GroupBy(c => c.WarPlan.ToString())
                .ToDictionary(g => g.Key, g => (g.Count(c => c.PlayerWon == true), g.Count()));
            byTheatre[strategy.Name] = results.GroupBy(c => c.Theatre.Name)
                .ToDictionary(g => g.Key, g => (g.Count(c => c.PlayerWon == true), g.Count()));
        }
        Console.WriteLine(@"
won: share of campaigns the player won. delay: median years the war started after the neighbour was ready.
war days: median length of the war. exchange: value the enemy lost for each dollar of value you lost.
bought, missiles, left: average spent on ships and batteries, spent on missiles, and money in hand at the end.");

        Table("Share won, by the neighbour's doctrine:", byDoctrine);
        Table("Share won, by map:", byTheatre);
        Table("Share won, by the enemy's plan:", byPlan);
    }

    static void Table(string title, Dictionary<string, Dictionary<string, (int won, int n)>> rows)
    {
        Console.WriteLine("\n" + title);
        var columns = rows.Values.SelectMany(d => d.Keys).Distinct().OrderBy(d => d).ToList();
        Console.WriteLine($"{"strategy",-12}" + string.Concat(columns.Select(d => $"{d,17}")));
        foreach (var (name, d) in rows)
            Console.WriteLine($"{name,-12}" + string.Concat(columns.Select(k => d.TryGetValue(k, out var x) ? $"{(double)x.won / x.n,17:P0}" : $"{"",17}")));
    }

    static double Median(IEnumerable<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        return sorted.Count == 0 ? 0 : sorted[sorted.Count / 2];
    }
}
