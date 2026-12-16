using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Surface ships that serve together: a formation of their navy's doctrine, such as a carrier battle group.</summary>
public class TaskGroup
{
    public int Id;
    /// <summary>The formation's name and its number in the navy, such as Surface strike group 2.</summary>
    public string Name;
    public Formation Formation;
}

/// <summary>
/// The computer's surface ships serve in task groups, on either side it plays:
/// <list type="bullet">
/// <item>Each group is one of the formations the navy's doctrine buys by (NavyDoctrine.Formations), or one any navy may
/// have (NavyDoctrine.Shared), filled with the ships that do each place's job best.</item>
/// <item>A ship stays with its group for good. Losses are made up from ships with no group, such as new ones.</item>
/// <item>Ships left over join a group of their own sort.</item>
/// <item>At sea the ships of a group sail together, as one formation in the tactical view (FormUp). Groups bound for one
/// area each take a place of their own in it (SpreadGroups).</item>
/// </list>
/// Submarines work alone.
/// </summary>
public partial class Campaign
{
    readonly Dictionary<Side, List<TaskGroup>> taskGroups = new Dictionary<Side, List<TaskGroup>>();
    int nextTaskGroup = 1;

    /// <summary>A side's task groups that still have ships, with their ships.</summary>
    public IEnumerable<(TaskGroup group, List<Unit> ships)> TaskGroupsOf(Side side) =>
        side.Afloat.Where(u => u.TaskGroup != null).GroupBy(u => u.TaskGroup).OrderBy(g => g.Key.Id).Select(g => (g.Key, g.OrderBy(u => u.Id).ToList()));

    /// <summary>The sort of work a ship does, so it only joins a group of its own sort.</summary>
    static int SortOf(Item i) => i.IsSweeper ? 1 : i.IsLanding ? 2 : i.Kind == "boat" ? 3 : i.IsSupply ? 4 : 0;

    static bool ForShips(Formation f) => f.Places.All(p => p.job is Job.Carrier or Job.AirDefenceEscort or Job.AntiSubEscort or Job.Escort or Job.StrikeShip
        or Job.MissileBoat or Job.Minesweeper or Job.Supply or Job.Landing or Job.AttackSubmarine) && f.Places[0].job is not (Job.AttackSubmarine or Job.Supply);

    /// <summary>How well a ship does a place's job beside others of the navy.</summary>
    static double Suits(Item i, Job j) => j switch
    {
        Job.AirDefenceEscort => i.Scores.AntiAir * i.EscortCover,
        Job.AntiSubEscort => i.Scores.AntiSub,
        Job.StrikeShip or Job.MissileBoat => i.Scores.AntiSurface,
        Job.Landing => i.Troops,
        _ => i.Displacement,
    };

    /// <summary>Whether the computer commands a side: its own, or both in a watched campaign.</summary>
    public bool ComputerRuns(Side side) => side == Computer || Spectate;

    /// <summary>Puts the ships of each side the computer commands in task groups, at the start and as ships arrive.</summary>
    void OrganiseAll()
    {
        if (Commissioning) return;
        foreach (var side in new[] { Player, Neighbour })
            if (ComputerRuns(side)) Organise(side);
    }

    /// <summary>Puts a computer side's surface ships in task groups, as far as they are not in one.</summary>
    internal void Organise(Side side)
    {
        if (!Scenario.TaskGroups) return;
        var loose = side.Afloat.Where(u => u.Item.IsSurface && u.TaskGroup == null && u.ArrivesDay <= Today).OrderBy(u => u.Id).ToList();
        if (!taskGroups.TryGetValue(side, out var groups)) taskGroups[side] = groups = new List<TaskGroup>();
        var ships = side.Afloat.Where(u => u.TaskGroup != null).GroupBy(u => u.TaskGroup).ToDictionary(g => g.Key, g => g.ToList());
        // A group down to one ship is broken up, unless that is a carrier. Its ship goes where it is needed.
        foreach (var g in groups.Where(g => !ships.TryGetValue(g, out var left) || left.Count < 2 && !left[0].Item.IsCarrier).ToList())
        {
            if (ships.TryGetValue(g, out var last)) foreach (var u in last) { u.TaskGroup = null; loose.Add(u); }
            groups.Remove(g);
            ships.Remove(g);
        }
        if (loose.Count == 0) return;

        void Join(Unit u, TaskGroup g)
        {
            u.TaskGroup = g;
            loose.Remove(u);
            if (!ships.TryGetValue(g, out var list)) ships[g] = list = new List<Unit>();
            list.Add(u);
        }
        // The places of a formation its ships do not fill, each ship in the first place it can do.
        List<Job> Open(Formation f, List<Unit> with)
        {
            var open = f.Places.Where(p => p.job != Job.AttackSubmarine).SelectMany(p => Enumerable.Repeat(p.job, p.count)).ToList();
            foreach (var u in with)
            {
                int at = open.FindIndex(j => CanDo(u.Item, j));
                if (at >= 0) open.RemoveAt(at);
            }
            return open;
        }
        // Boats and sweepers go with their own class, which has the same speed and range.
        Unit Best(Job j, Unit lead) => loose.Where(u => CanDo(u.Item, j) && (u.Item.IsCarrier == (j == Job.Carrier)))
            .OrderByDescending(u => j is Job.MissileBoat or Job.Minesweeper && lead != null && u.Item == lead.Item).ThenByDescending(u => Suits(u.Item, j)).ThenBy(u => u.Id).FirstOrDefault();

        foreach (var g in groups.ToList())
            foreach (var j in Open(g.Formation, ships[g]))
                if (Best(j, ships[g][0]) is Unit u) Join(u, g);

        var doctrine = NavyDoctrine.Named(side == Computer ? Doctrine : HumanDoctrine ?? Doctrine);
        // Every carrier leads a group first, then the doctrine's formations in its own order, then those any navy has.
        var formations = (doctrine?.Formations ?? Array.Empty<Formation>()).Concat(NavyDoctrine.All.SelectMany(d => d.Formations).Where(f => f.Places[0].job == Job.Carrier))
            .Concat(NavyDoctrine.Shared).Where(ForShips).ToList();
        foreach (var f in formations.Where(f => f.Places[0].job == Job.Carrier).Concat(formations.Where(f => f.Places[0].job != Job.Carrier)))
            while (Best(f.Places[0].job, null) is Unit lead)
            {
                var taken = new List<Unit> { lead };
                loose.Remove(lead);
                foreach (var j in Open(f, taken))
                    if (Best(j, lead) is Unit u) { taken.Add(u); loose.Remove(u); }
                int places = f.Places.Where(p => p.job != Job.AttackSubmarine).Sum(p => p.count);
                // Too few to make the formation: its ships stay free for another.
                if (!lead.Item.IsCarrier && (taken.Count < 2 || 2 * taken.Count < places))
                {
                    loose.AddRange(taken);
                    loose.Sort((a, b) => a.Id.CompareTo(b.Id));
                    break;
                }
                int n = 1;
                while (groups.Any(g => g.Name == $"{f.Name} {n}")) n++;
                var group = new TaskGroup { Id = nextTaskGroup++, Name = $"{f.Name} {n}", Formation = f };
                groups.Add(group);
                ships[group] = new List<Unit>();
                foreach (var u in taken) Join(u, group);
            }

        // The rest join the smallest group of their sort. Supply ships go with a warship group that has none, carriers' first.
        foreach (var u in loose.ToList())
        {
            int sort = SortOf(u.Item);
            var fits = groups.Where(g => ships[g].Count < Tuning.GroupSize
                && (sort == 4 ? SortOf(ships[g][0].Item) == 0 && ships[g].All(v => !v.Item.IsSupply) : SortOf(ships[g][0].Item) == sort)).ToList();
            var to = fits.OrderByDescending(g => sort == 4 && ships[g].Any(v => v.Item.IsCarrier)).ThenBy(g => ships[g].Count).ThenBy(g => g.Id).FirstOrDefault();
            if (to != null) Join(u, to);
        }
    }

    /// <summary>
    /// Groups bound for the middle of one area each take a place of their own there: the first in the middle, the next on
    /// rings round it Tuning.GroupApartKm apart, in the same area with clear sea between.
    /// </summary>
    void SpreadGroups(Side side)
    {
        if (!Scenario.TaskGroups || Theatre.Nav() is not Navigation nav) return;
        var bound = side.Afloat.Where(u => u.Item.IsSurface && u.TaskGroup != null && double.IsNaN(u.GoX) && !Theatre.IsPort(u.Destination)
                                           && u.Destination != Theatre.Passage && !hunters.ContainsKey(u)).ToList();
        foreach (var area in bound.GroupBy(u => u.Destination))
        {
            int k = 0;
            foreach (var g in area.GroupBy(u => u.TaskGroup).OrderBy(g => g.Key.Id))
            {
                var (x, y) = PlaceInArea(nav, Theatre.Middle(area.Key), k++, area.Key);
                foreach (var u in g) (u.GoX, u.GoY) = (x, y);
            }
        }
    }

    /// <summary>The place of a group by its number among those round one point: 0 the point itself, then 6 to a ring. A place
    /// on land, behind land or outside the area, if one is given, is passed over.</summary>
    (double x, double y) PlaceInArea(Navigation nav, (double x, double y) middle, int number, int area = -1)
    {
        if (number == 0) return middle;
        int found = 0;
        for (int ring = 1; ring <= 4; ring++)
            for (int i = 0; i < 6 * ring; i++)
            {
                double b = 2 * Math.PI * i / (6 * ring), r = ring * Tuning.GroupApartKm;
                var p = (x: middle.x + r * Math.Sin(b), y: middle.y + r * Math.Cos(b));
                if (!Theatre.OnMapKm(p.x, p.y) || !nav.IsSea(p.x, p.y) || !nav.Clear(middle.x, middle.y, p.x, p.y) || area >= 0 && Theatre.AreaAt(p.x, p.y) != area) continue;
                if (++found == number) return p;
            }
        return middle;
    }

    /// <summary>The place of a force by its number among those round one point at sea.</summary>
    internal (double x, double y) PlaceRound(double x, double y, int number) =>
        Theatre.Nav() is Navigation nav ? PlaceInArea(nav, (x, y), number) : (x, y);

    /// <summary>Watched, the defender's ships that follow one sheet at sea sail as a group.</summary>
    void FormWatched()
    {
        if (!Spectate || !Scenario.TaskGroups) return;
        foreach (var sheet in Human.Afloat.Where(u => u.Item.IsSurface && u.Standing != null && Theatre.IsSea(u.Zone) && u.Zone != Theatre.Passage).GroupBy(u => u.Standing).ToList())
            FormUp(Human, sheet, "Task force");
    }
}
