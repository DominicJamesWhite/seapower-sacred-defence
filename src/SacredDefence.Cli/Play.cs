using System;
using System.Collections.Generic;

namespace SacredDefence.Cli;

/// <summary>One campaign played by hand in the terminal. In war the clock runs and fleets move, but nothing fights: the
/// game fights every battle.</summary>
static class Play
{
    public static void Run(List<Item> catalogue, int seed, Scenario scenario = null)
    {
        var commands = new Commands(new Campaign(catalogue, seed, scenario), Console.WriteLine);
        commands.Intro();
        while (commands.Campaign.Phase != Phase.Over)
        {
            Console.Write(Environment.NewLine + commands.Prompt + "> ");
            var line = Console.ReadLine();
            if (line == null || !commands.Run(line)) return;
        }
    }
}
