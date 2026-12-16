using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence.Cli;

/// <summary>A scripted player: what it buys each month, and where it sends its forces when war starts.</summary>
class Strategy
{
    public string Name;
    public string Description;
    /// <summary>The doctrine its starting navy is planned to (NavyDoctrine.All).</summary>
    public string Doctrine = "Electronic missile-boat war";
    /// <summary>Kinds it buys, by weight.</summary>
    public Dictionary<string, double> Buys = new Dictionary<string, double>();
    /// <summary>Most expensive first, rather than at random.</summary>
    public bool Biggest;
    /// <summary>Surface ships wait at the enemy's objective when war starts, rather than off the home coast.</summary>
    public bool Forward;

    public static readonly Strategy[] All =
    {
        new Strategy { Name = "hoard", Description = "buys nothing and keeps the money" },
        new Strategy { Name = "prestige", Description = "buys the biggest warships it can afford and meets the enemy at its objective",
            Buys = { ["cruiser"] = 1, ["destroyer"] = 2, ["frigate"] = 2 }, Biggest = true, Forward = true, Doctrine = "Eastern Atlantic anti-submarine" },
        new Strategy { Name = "denial", Description = "buys missile boats, shore batteries, mines and submarines, and waits under the batteries",
            Buys = { ["boat"] = 3, ["battery"] = 3, ["minefield"] = 2, ["submarine"] = 1 }, Doctrine = "Baltic approaches" },
        new Strategy { Name = "submarines", Description = "buys submarines and sends them to the enemy's objective",
            Buys = { ["submarine"] = 1 }, Doctrine = "Bastion defence" },
        new Strategy { Name = "balanced", Description = "buys a mix of frigates, boats, submarines and batteries",
            Buys = { ["frigate"] = 2, ["boat"] = 2, ["submarine"] = 1, ["battery"] = 1, ["minefield"] = 1, ["supply"] = 0.5 } },
        new Strategy { Name = "air", Description = "buys fighters, strike and patrol aircraft and anti-air sites, with a few boats",
            Buys = { ["fighter"] = 3, ["strike"] = 3, ["patrol"] = 1, ["samsite"] = 1, ["boat"] = 1 }, Doctrine = "Bastion defence" },
    };

    /// <summary>Spends down to a reserve of six months' running costs, up to three orders a month.</summary>
    public void Month(Campaign c, Random rng)
    {
        if (Buys.Count == 0) return;
        // Asks for more money while support is high, and gives it back before support runs low.
        c.AskBudget(c.Support >= 0.6 ? 0.25 : c.Support < 0.4 ? 0 : c.BudgetExtra);
        double reserve = c.Player.Afloat.Sum(u => u.RunningCostPerYear) / 2 + 50;
        c.TopUpStock(c.Player, 1, reserve);
        for (int n = 0; n < 3; n++)
        {
            double money = c.Player.Treasury - reserve;
            var options = c.Catalogue.Where(i => Buys.ContainsKey(i.Kind) && i.CanOrder && i.Price <= money && c.Player.WillSell(i)
                                                 && Campaign.CanCrew(c.Player, i)).ToList();
            if (options.Count == 0) return;
            Item pick;
            if (Biggest) pick = options.OrderByDescending(i => i.Price).First();
            else
            {
                var kinds = options.Select(i => i.Kind).Distinct().ToList();
                double roll = rng.NextDouble() * kinds.Sum(k => Buys[k]);
                string kind = kinds.Last();
                foreach (var k in kinds)
                    if ((roll -= Buys[k]) <= 0) { kind = k; break; }
                var ofKind = options.Where(i => i.Kind == kind).ToList();
                pick = ofKind[rng.Next(ofKind.Count)];
            }
            c.Buy(c.Player, pick);
        }
    }

    /// <summary>Places forces: shore sites by what each is for, submarines and mines at the enemy's objective, surface ships where the strategy says.
    /// Minelayers are assigned to a minefield nearest the objective. Aircraft stay at the airbase, handed to the Air Staff.</summary>
    public void Deploy(Campaign c)
    {
        c.PlaceHumanSites();
        foreach (var u in c.Player.Afloat.Where(u => !u.Item.IsAircraft))
            c.Station(u, c.RefitDue(u) ? c.Theatre.DefenderPort
                : u.Item.IsShore || u.Item.IsSubmarine ? c.Theatre.Objective : Forward ? c.Theatre.Objective : c.Theatre.DefenderWaters);
        var field = c.Player.PatrolZones.FirstOrDefault(z => z.Type == ZoneType.Minefield);
        // The minefield goes in the area nearest the objective that can be mined.
        var area = Enumerable.Range(0, c.Theatre.Areas.Count).Where(c.CanMine).OrderBy(a => c.Theatre.Steps(a, c.Theatre.Objective)).DefaultIfEmpty(-1).First();
        if (field == null && area >= 0 && c.NewZone(ZoneType.Minefield, new List<int> { area }, null, out int id) == null)
            field = c.ZoneById(id);
        if (field != null)
            foreach (var u in c.Player.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft)) c.Assign(u, field.Id);
        Air(c);
    }

    /// <summary>Hands every idle aircraft to the Air Staff.</summary>
    public void Air(Campaign c)
    {
        foreach (var u in c.Player.Afloat.Where(Campaign.Idle).ToList()) c.HandToAirStaff(u);
    }
}
