using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence.Cli;

static class Program
{
    const string Usage = @"Sacred Defence campaign model.

    sacred sweep [runs]   run every scripted strategy against the same campaigns to the outbreak of war, and compare
    sacred play [seed [place [a|b [rank [west|east|none [neighbour|distant [attack|defend [defcon]]]]]]]]   play one campaign by hand
    sacred watch strategy [seed [place [a|b [rank [west|east|none [neighbour|distant [attack|defend [defcon]]]]]]]]   print the log of one campaign played by a scripted strategy, to the outbreak of war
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
            default:
                Console.Write(Usage);
                return 1;
        }
    }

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

    /// <summary>One campaign played by a scripted strategy, to the outbreak of war. The rules do not fight the war: the game
    /// fights every battle.</summary>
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

    static double Median(IEnumerable<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        return sorted.Count == 0 ? 0 : sorted[sorted.Count / 2];
    }
}
