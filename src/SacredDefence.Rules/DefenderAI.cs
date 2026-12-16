using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The computer's defender, when the human attacks or watches (Scenario.Spectate). It buys to its navy's doctrine
/// (Campaign.Doctrine). Each month it asks for money while support allows, buys within its means, and stations its
/// forces; in war it restations them every 30 days and hands idle aircraft to the Air Staff every day.
/// <para>When the human watches, the defender is the human's own side. It then commands as a player does: its ships sail
/// only on standing orders (the XO), its aircraft fly only for the Air Staff, and it places its own shore sites.</para>
/// </summary>
public class DefenderAI
{
    /// <summary>The radius of a surface force's patrol and a submarine force's, in km. Design choices: about a day's
    /// steaming round the station for a surface force, and a wider box for submarines.</summary>
    public const double SurfaceKm = 30, SubmarineKm = 45;

    /// <summary>Keeps a reserve of six months' running costs, tops up its war stock, and buys as the computer does: one
    /// planned purchase at a time, by its doctrine, saving for it (Campaign.ComputerBuys).</summary>
    public void Month(Campaign c)
    {
        var side = c.Player;
        c.AskBudget(c.Support >= 0.6 ? 0.25 : c.Support < 0.4 ? 0 : c.BudgetExtra);
        double reserve = side.Afloat.Sum(u => u.RunningCostPerYear) / 2 + 50;
        c.TopUpStock(side, 1, reserve);
        c.DefenderBuys(reserve);
    }

    /// <summary>Shore sites by what each is for (Campaign.PlaceSites), ships and submarines where the doctrine's stance puts them
    /// (Campaign.DefenderStations), minelayers to a minefield nearest the objective, aircraft to the Air Staff. Watched, the
    /// ships take standing orders instead: see Standing.</summary>
    public void Deploy(Campaign c)
    {
        var side = c.Player;
        if (c.Spectate) c.PlaceHumanSites();
        // Ships wait where the doctrine's stance puts them. Those due for refit go home to harbour, where it starts.
        var stations = c.DefenderStations(side.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine) && !c.RefitDue(u)).ToList());
        if (!c.Spectate)
            foreach (var u in side.Afloat.Where(u => !u.Item.IsAircraft && !u.Item.IsFixedSite))
                if (!u.SitePlaced && !c.IsAway(u))
                    c.Station(u, c.RefitDue(u) ? c.Theatre.DefenderPort : stations.TryGetValue(u, out int place) ? place : c.Theatre.Objective);
        var field = side.PatrolZones.FirstOrDefault(z => z.Type == ZoneType.Minefield);
        var area = Enumerable.Range(0, c.Theatre.Areas.Count).Where(c.CanMine).OrderBy(a => c.Theatre.Steps(a, c.Theatre.Objective)).DefaultIfEmpty(-1).First();
        if (field == null && area >= 0 && c.NewZone(ZoneType.Minefield, new List<int> { area }, null, out int id, side) == null)
            field = c.ZoneById(id, side);
        if (field != null)
        {
            var layers = c.MinelayersFor(side);
            foreach (var u in side.Afloat.Where(u => u.PatrolZone == field.Id && !layers.Contains(u))) (u.PatrolZone, u.MineTarget) = (0, -1);
            foreach (var u in layers) c.Assign(u, field.Id);
        }
        if (c.Spectate) Standing(c);
        Air(c);
    }

    /// <summary>Ships with no mines left to lay go back to the other forces: to the station of their kind, or watched, to the
    /// standing orders their kind has now, so a force out to meet the enemy is not called back.</summary>
    internal void DoneLaying(Campaign c, List<Unit> ships)
    {
        foreach (var u in ships) (u.PatrolZone, u.MineTarget) = (0, -1);
        if (!c.Spectate)
        {
            var stations = c.DefenderStations(c.Player.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine) && !c.RefitDue(u)).ToList());
            foreach (var u in ships) c.Station(u, stations.TryGetValue(u, out int place) ? place : c.Theatre.DefenderPort);
            return;
        }
        foreach (var u in ships)
        {
            var mate = c.Player.Afloat.FirstOrDefault(v => !ships.Contains(v) && v.Standing != null && !v.Standing.GoingHome && v.Standing.Task != StandingTask.Port
                                                           && v.Item.IsSubmarine == u.Item.IsSubmarine && v.Item.IsWarship == u.Item.IsWarship);
            if (mate == null)
            {
                Standing(c);
                return;
            }
            u.Standing = mate.Standing;
            c.Resheeted(new[] { u });
        }
    }

    public void Air(Campaign c)
    {
        foreach (var u in c.Player.Afloat.Where(Campaign.Idle).ToList()) c.HandToAirStaff(u);
    }

    /// <summary>
    /// The watched defender's standing orders, as a player would give them:
    /// <list type="bullet">
    /// <item>Ships due for refit go to port.</item>
    /// <item>Warships and submarines patrol where the doctrine's stance puts them (Campaign.DefenderStations): those in one
    /// area form one force.</item>
    /// <item>Other surface ships, such as supply and landing ships, escort the warships, or stay in port without them.</item>
    /// </list>
    /// A force keeps its sheet, and so its place in the patrol and whether it is going home, while its orders stay the same.
    /// Minelayers on a minefield and ships in reserve are left alone.
    /// </summary>
    void Standing(Campaign c)
    {
        var ships = c.Player.Afloat.Where(u => Campaign.Groupable(u) && u.PatrolZone == 0 && u.ArrivesDay <= c.Today
                                               && u.Crew != Crew.None && u.Crew != Crew.Reserve).ToList();
        var refit = ships.Where(c.RefitDue).ToList();
        Give(c, refit, StandingTask.Port, 0, 0, 0, null);
        if (c.Scenario.TaskGroups)
        {
            StandingByGroup(c, ships.Except(refit).Where(u => !c.IsAway(u)).ToList());
            return;
        }
        var rest = ships.Except(refit).Where(u => !c.IsAway(u)).ToList();
        var warships = rest.Where(u => u.Item.IsWarship).ToList();
        var stations = c.DefenderStations(rest);
        foreach (var force in stations.Where(s => s.Key.Item.IsWarship || s.Key.Item.IsSubmarine).GroupBy(s => (s.Value, s.Key.Item.IsSubmarine)).OrderBy(g => g.Key))
        {
            var (x, y) = c.Theatre.Middle(force.Key.Value);
            Patrol(c, force.Select(s => s.Key).ToList(), x, y, force.Key.IsSubmarine ? SubmarineKm : SurfaceKm);
        }
        var others = rest.Where(u => u.Item.IsSurface && !u.Item.IsWarship).ToList();
        if (warships.Count > 0) Give(c, others, StandingTask.Escort, 0, 0, 0, warships);
        else Give(c, others, StandingTask.Port, 0, 0, 0, null);
    }

    /// <summary>
    /// The watched defender's standing orders by task group. Each group has a patrol of its own, at the station most of its
    /// ships have, beside the other groups there. Supply and landing ships go with their group; those in none, and groups
    /// with no warship, stay in port. Submarines patrol alone.
    /// </summary>
    void StandingByGroup(Campaign c, List<Unit> ships)
    {
        c.Organise(c.Player);
        var stations = c.DefenderStations(ships);
        foreach (var sub in ships.Where(u => u.Item.IsSubmarine && stations.ContainsKey(u)))
        {
            var (x, y) = c.Theatre.Middle(stations[sub]);
            Patrol(c, new List<Unit> { sub }, x, y, SubmarineKm);
        }
        var surface = ships.Where(u => u.Item.IsSurface).ToList();
        var groups = surface.GroupBy(u => u.TaskGroup == null ? (0, u.Id) : (1, u.TaskGroup.Id)).Select(g => g.ToList()).ToList();
        Give(c, groups.Where(g => !g.Any(u => u.Item.IsWarship)).SelectMany(g => g).ToList(), StandingTask.Port, 0, 0, 0, null);
        foreach (var area in groups.Where(g => g.Any(u => u.Item.IsWarship))
                     .GroupBy(g => g.GroupBy(u => stations[u]).OrderByDescending(s => s.Any(u => u.Item.IsCarrier)).ThenByDescending(s => s.Count()).ThenBy(s => s.Key).First().Key))
        {
            int k = 0;
            var (x, y) = c.Theatre.Middle(area.Key);
            foreach (var g in area.OrderBy(g => g[0].TaskGroup?.Id ?? int.MaxValue).ThenBy(g => g[0].Id))
            {
                var (px, py) = c.PlaceRound(x, y, k++);
                Patrol(c, g, px, py, SurfaceKm);
            }
        }
    }

    /// <summary>Damaged and empty ships of the watched defender's go to port.</summary>
    internal void Home(Campaign c, List<Unit> ships) => Give(c, ships.Where(Campaign.Groupable).ToList(), StandingTask.Port, 0, 0, 0, null);

    /// <summary>In war, the watched defender's force sails to a threat: its patrol moves there.</summary>
    internal void Sortie(Campaign c, List<Unit> ships, double x, double y)
    {
        double km = ships.Any(u => u.Item.IsSubmarine) ? SubmarineKm : SurfaceKm;
        if (!c.Scenario.TaskGroups)
        {
            Patrol(c, ships.Where(Campaign.Groupable).ToList(), x, y, km);
            return;
        }
        // Each task group sails as one, to a place of its own beside the others.
        int k = 0;
        foreach (var g in ships.Where(Campaign.Groupable).GroupBy(u => u.TaskGroup == null ? (0, u.Id) : (1, u.TaskGroup.Id)).OrderByDescending(g => g.Key.Item1).ThenBy(g => g.Key.Item2).ToList())
        {
            var (px, py) = c.PlaceRound(x, y, k++);
            Patrol(c, g.ToList(), px, py, km);
        }
    }

    /// <summary>A patrol round a point, moved to the nearest clear sea.</summary>
    void Patrol(Campaign c, List<Unit> ships, double x, double y, double km)
    {
        if (ships.Count == 0) return;
        var berth = c.Theatre.Berths(x, y, 1);
        if (berth.Count > 0) (x, y) = berth[0];
        Give(c, ships, StandingTask.Patrol, x, y, km, null);
    }

    /// <summary>
    /// Gives ships one sheet, unless they have it already. Ships that join a force whose orders are the same take its sheet,
    /// so the force does not start its patrol again. Ships going home at a limit keep their sheet. Those given a new sheet
    /// are told to the tactical view.
    /// </summary>
    static void Give(Campaign c, List<Unit> ships, StandingTask task, double x, double y, double km, List<Unit> escort)
    {
        // A force going home at one of its limits goes on home: it sails again once made good.
        if (task != StandingTask.Port) ships = ships.Where(u => u.Standing?.GoingHome != true).ToList();
        if (ships.Count == 0) return;
        bool Same(StandingOrders o) => o != null && o.Task == task && Math.Abs(o.X - x) < 1 && Math.Abs(o.Y - y) < 1 && Math.Abs(o.RadiusKm - km) < 1
                                       && (escort == null || o.Escorted.SequenceEqual(escort.Select(u => u.Id)));
        var kept = ships.Select(u => u.Standing).FirstOrDefault(Same);
        if (kept != null)
        {
            var joining = ships.Where(u => u.Standing != kept).ToList();
            foreach (var u in joining) u.Standing = kept;
            c.Resheeted(joining);
            return;
        }
        if (c.GiveStanding(ships, task, x, y, km, escort) == null) c.Resheeted(ships);
    }
}
