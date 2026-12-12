using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The computer's defender, when the human attacks. It plays one of three of the console app's scripted strategies,
/// drawn for each campaign: denial, balanced or air, the three that won most often in its sweeps. Each month it asks for
/// money while support allows, buys within its means, and stations its forces; in war it restations them every 30
/// days and hands idle aircraft to the Air Staff every day.
/// </summary>
public class DefenderAI
{
    public readonly string Name;
    readonly Dictionary<string, double> buys;
    readonly Random rng;

    static readonly (string name, Dictionary<string, double> buys)[] Doctrines =
    {
        ("denial", new Dictionary<string, double> { ["boat"] = 3, ["battery"] = 3, ["minefield"] = 2, ["submarine"] = 1 }),
        ("balanced", new Dictionary<string, double> { ["frigate"] = 2, ["boat"] = 2, ["submarine"] = 1, ["battery"] = 1, ["minefield"] = 1, ["supply"] = 0.5 }),
        ("air", new Dictionary<string, double> { ["fighter"] = 3, ["strike"] = 3, ["patrol"] = 1, ["samsite"] = 1, ["boat"] = 1 }),
    };

    public DefenderAI(int seed)
    {
        rng = new Random(seed * 7919 + 1);
        (Name, buys) = Doctrines[new Random(seed ^ 0x51d3).Next(Doctrines.Length)];
    }

    /// <summary>Keeps a reserve of six months' running costs, tops up its war stock, and buys as the computer does: one
    /// planned unit at a time, by its doctrine, saving for it (Campaign.ComputerBuys).</summary>
    public void Month(Campaign c)
    {
        var side = c.Player;
        c.AskBudget(c.Support >= 0.6 ? 0.25 : c.Support < 0.4 ? 0 : c.BudgetExtra);
        double reserve = side.Afloat.Sum(u => u.RunningCostPerYear) / 2 + 50;
        c.TopUpStock(side, 1, reserve);
        c.DefenderBuys(buys, reserve, rng);
    }

    /// <summary>Shore sites and submarines at the objective, surface ships in home waters, minelayers to a minefield
    /// nearest the objective, aircraft to the Air Staff.</summary>
    public void Deploy(Campaign c)
    {
        var side = c.Player;
        // Ships due for refit go home to harbour, where it starts.
        foreach (var u in side.Afloat.Where(u => !u.Item.IsAircraft && !u.Item.IsFixedSite))
            if (!u.SitePlaced) c.Station(u, c.RefitDue(u) ? c.Theatre.DefenderPort : u.Item.IsShore || u.Item.IsSubmarine ? c.Theatre.Objective : c.Theatre.DefenderWaters);
        var field = side.PatrolZones.FirstOrDefault(z => z.Type == ZoneType.Minefield);
        var area = Enumerable.Range(0, c.Theatre.Areas.Count).Where(c.CanMine).OrderBy(a => c.Theatre.Steps(a, c.Theatre.Objective)).DefaultIfEmpty(-1).First();
        if (field == null && area >= 0 && c.NewZone(ZoneType.Minefield, new List<int> { area }, null, out int id, side) == null)
            field = c.ZoneById(id, side);
        if (field != null)
            foreach (var u in side.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft)) c.Assign(u, field.Id);
        Air(c);
    }

    public void Air(Campaign c)
    {
        foreach (var u in c.Player.Afloat.Where(Campaign.Idle).ToList()) c.HandToAirStaff(u);
    }
}
