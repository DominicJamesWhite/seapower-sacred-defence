using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// How the computer's ships at sea move together, whichever side it plays: jobs, gathering, retreat, refuelling and groups.
/// What they are sent to do is in CampaignWarPlan. Nothing here is drawn at random. Ships near each other with one job and
/// one destination sail as a group, at their slowest ship's speed. The mod makes each group a formation in the game.
/// </summary>
public partial class Campaign
{
    /// <summary>A job in the computer attacker's fleet.</summary>
    enum FleetJob { Main, Boats, Support, Landing, Sweep, Reserve }

    readonly Dictionary<Unit, FleetJob> jobs = new Dictionary<Unit, FleetJob>();

    /// <summary>The ships of the fleet's present sortie, with those lost: what its strength is measured against.</summary>
    readonly HashSet<Unit> sortie = new HashSet<Unit>();

    /// <summary>Whether the main force is gathering before it sails, and the war minute it began, or -1 before the war's
    /// first orders.</summary>
    bool gathering;
    int gatherMinute = -1;

    /// <summary>The area each of the attacker's submarines patrols.</summary>
    readonly Dictionary<Unit, int> subAreas = new Dictionary<Unit, int>();

    /// <summary>Whether a ship can take orders to sail: crewed, in the theatre, and not in refit or on its way home or to a
    /// supply ship for fuel.</summary>
    bool CanSail(Unit u) => !u.Sunk && u.Crew != Crew.None && !u.InRefit && !u.Refuelling && u.ArrivesDay <= Today
                            && Theatre.IsSea(u.Zone);

    /// <summary>Sends a ship to an area's middle, or to a slot in its home port.</summary>
    static void Send(Unit u, int area)
    {
        u.Destination = u.Station = area;
        (u.GoX, u.GoY) = (double.NaN, double.NaN);
    }

    static double KmApart(Unit a, Unit b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    // ---------- The attacker ----------

    /// <summary>The main force starts to gather, before it sails out.</summary>
    void Gather()
    {
        gathering = true;
        gatherMinute = WarMinute;
    }

    /// <summary>Where the main force gathers: where it has been standing, or the first area out of port on the way to its
    /// goal.</summary>
    int GatherArea => standOffArea >= 0 && standOffArea != Theatre.AttackerPort ? standOffArea : Theatre.Towards(Theatre.AttackerPort, goalArea);

    /// <summary>Whether the main force has gathered: most of it, by strength, is in the area, or it has waited long
    /// enough. With its goal next to its port, it has no need to.</summary>
    bool Gathered(List<Unit> main)
    {
        if (main.Count == 0 || GatherArea == goalArea || WarMinute - gatherMinute >= Tuning.GatherHours * 60) return true;
        double all = main.Sum(u => u.HitPoints), there = main.Where(u => u.Zone == GatherArea).Sum(u => u.HitPoints);
        return there >= Tuning.GatheredShare * all;
    }

    /// <summary>Whether a ship is whole enough to fight. One that is not goes home, and stays there until it is mended.</summary>
    static bool Fit(Unit u) => u.Strength >= Tuning.RetreatBelow;

    /// <summary>
    /// The fleet turns for home once its strength falls below a share of its full strength, counting the ships it has lost,
    /// and sails again with the ships still fit to fight: see ReadyToReturn. Supply ships do not count.
    /// </summary>
    void RetreatOrReturn(List<Unit> fleet)
    {
        sortie.UnionWith(fleet.Where(u => Fit(u) && !u.Item.IsSupply));
        sortie.RemoveWhere(u => u.Retired);
        double hp = sortie.Sum(u => u.HitPoints), left = sortie.Where(u => !u.Sunk).Sum(u => u.HitPoints - u.Damage);
        if (!retreating && hp > 0 && left / hp < Tuning.RetreatBelow)
        {
            retreating = true;
            Say("The enemy fleet turns for home to repair.", LogKind.War);
        }
        else if (retreating && ReadyToReturn(fleet))
        {
            retreating = false;
            // A fleet made good starts afresh: its losses so far are behind it, though not forgotten (Learn).
            sortie.Clear();
            phaseLost = Neighbour.ValueLost;
            sortie.UnionWith(fleet.Where(u => Fit(u) && !u.Item.IsSupply));
            Say("The enemy fleet sails again.", LogKind.War);
        }
    }

    /// <summary>
    /// Whether a fleet in retreat can sail again with its ships that are fit to fight, crewed and not in refit:
    /// <list type="bullet">
    /// <item>They are at least half of what is left of it, by hit points.</item>
    /// <item>Nearly all of them are home.</item>
    /// <item>Their light damage is mended. It does not wait for heavy damage, which takes months in dock.</item>
    /// <item>They are nearly full of weapons, or at least half full with no more in the war stock for them.</item>
    /// </list>
    /// </summary>
    bool ReadyToReturn(List<Unit> fleet)
    {
        var all = fleet.Where(u => !u.Item.IsSupply).ToList();
        var able = all.Where(u => Fit(u) && u.Crew != Crew.None && !u.InRefit && Theatre.IsSea(u.Zone)).ToList();
        double hp = able.Sum(u => u.HitPoints);
        if (hp <= 0 || hp < Tuning.RetreatBelow * all.Sum(u => u.HitPoints)) return false;
        if (able.Where(u => u.Zone == Theatre.AttackerPort).Sum(u => u.HitPoints) < Tuning.ReturnAbove * hp) return false;
        if (able.Any(u => u.Damage <= Tuning.LightDamageShare * u.HitPoints && u.Strength < Tuning.ReturnAbove)) return false;
        double full = able.Sum(u => u.FullRearmCost), armed = full <= 0 ? 1 : 1 - able.Sum(u => u.RearmCost()) / full;
        return armed >= Tuning.ReturnAbove || armed >= Tuning.RetreatBelow && !able.Any(u => CanTakeRounds(Neighbour, u));
    }

    static bool EscortType(Unit u) => u.Item.Kind is "frigate" or "destroyer" or "cruiser";

    /// <summary>The job a kind of ship has, before any warships are told off as escorts.</summary>
    static FleetJob JobOf(Unit u) => u.Item.IsCarrier || u.Item.IsSupply ? FleetJob.Support
        : u.Item.IsSweeper ? FleetJob.Sweep
        : u.Item.IsLanding ? FleetJob.Landing
        : u.Item.Kind == "boat" ? FleetJob.Boats : FleetJob.Main;

    /// <summary>A side's damaged or empty submarines (see FightingFit) go home, and give up their areas.</summary>
    void SubmarinesHome(Side side, int port)
    {
        foreach (var sub in side.Afloat.Where(u => u.Item.IsSubmarine && CanSail(u) && !FightingFit(side, u)))
        {
            subAreas.Remove(sub);
            Send(sub, port);
            LeaveGroup(sub);
        }
    }

    /// <summary>The computer attacker's ships low on fuel make for the nearest supply ship at sea, if one is nearer than port,
    /// else for port.</summary>
    void RefuelOrders(Side side)
    {
        var supply = side.Afloat.Where(u => u.Item.IsSupply && CanSail(u) && !FriendlyPort(side, u.Zone)).ToList();
        foreach (var u in side.Afloat.Where(u => u.Refuelling && !u.Sunk && Theatre.IsSea(u.Zone)).ToList())
        {
            var near = supply.Where(s => s != u).OrderBy(s => KmApart(s, u)).FirstOrDefault();
            if (near != null && KmApart(near, u) < KmToPort(side, u))
            {
                u.Destination = u.Station = near.Zone;
                (u.GoX, u.GoY) = (near.X, near.Y);
            }
            else Send(u, NearestPort(side, u.Zone));
        }
    }

    // ---------- Groups ----------

    /// <summary>A ship sails alone, at its own speed.</summary>
    static void LeaveGroup(Unit u)
    {
        u.Group = 0;
        u.FleetKnots = double.NaN;
    }

    /// <summary>
    /// Ships of the computer's with one job form groups: those out of port, near each other and bound for the same area, up
    /// to Tuning.GroupSize together. A ship keeps its group until it falls well behind or is sent elsewhere. A group sails
    /// at its slowest ship's speed. Ships in port are in no group, so each can take its berth.
    /// </summary>
    void FormUp(Side side, IEnumerable<Unit> ships, string name)
    {
        var all = ships.ToList();
        bool Named(Unit u) => side.GroupNames.GetValueOrDefault(u.Group) is string n && (n == name || u.TaskGroup != null && n == u.TaskGroup.Name);
        // A ship in port is in a group once it is bound out to sea.
        bool Stays(Unit u) => FriendlyPort(side, u.Zone) && (!Scenario.TaskGroups || FriendlyPort(side, u.Destination));
        foreach (var u in all.Where(u => Stays(u) || u.MineTarget >= 0 || u.Group > 0 && !Named(u))) LeaveGroup(u);
        // Part of a task group with another job sails as a group of its own.
        if (Scenario.TaskGroups)
            foreach (var g in all.Where(u => u.Group > 0).GroupBy(u => u.Group).Where(g => side.Afloat.Any(v => v.Group == g.Key && !all.Contains(v))).ToList())
                foreach (var u in g) LeaveGroup(u);
        var out_ = all.Where(u => !Stays(u) && u.MineTarget < 0).ToList();
        bool Same(Unit a, Unit b, double km) => a.Destination == b.Destination && KmApart(a, b) <= km;
        // The biggest ship leads, a carrier before any other.
        Unit Lead(IEnumerable<Unit> g) => g.OrderByDescending(u => u.Item.IsCarrier).ThenByDescending(u => u.Item.Displacement).ThenBy(u => u.Id).First();
        foreach (var g in out_.Where(u => u.Group > 0).GroupBy(u => u.Group).ToList())
        {
            var lead = Lead(g);
            foreach (var u in g.Where(u => u != lead && !Same(u, lead, Tuning.GroupLostKm)).ToList()) LeaveGroup(u);
        }
        var loose = new List<Unit>();
        // Task groups come together first, whatever their size, each under its own name.
        if (Scenario.TaskGroups)
            foreach (var t in out_.Where(u => u.TaskGroup != null).GroupBy(u => u.TaskGroup).OrderBy(t => t.Key.Id).ToList())
            {
                var lead = t.Any(u => u.Group > 0) ? Lead(t.Where(u => u.Group > 0)) : Lead(t);
                var with = t.Where(u => u != lead && u.Group == 0 && Same(u, lead, Tuning.GroupKm)).ToList();
                if (with.Count == 0) continue;
                // A part of the group away from the rest goes by its job's name.
                bool rest = side.Afloat.Any(v => v.Group > 0 && !t.Contains(v) && side.GroupNames.GetValueOrDefault(v.Group) == t.Key.Name);
                if (lead.Group == 0) side.FormGroup(rest ? name : t.Key.Name, with.Append(lead));
                else foreach (var u in with) u.Group = lead.Group;
            }
        foreach (var u in out_.Where(u => u.Group == 0).OrderBy(u => u.Id).ToList())
        {
            // A ship behind its own task group follows it, and joins no other.
            if (Scenario.TaskGroups && u.TaskGroup != null && out_.Any(v => v != u && v.TaskGroup == u.TaskGroup && v.Destination == u.Destination)) continue;
            var join = out_.Where(o => o.Group > 0).GroupBy(o => o.Group).FirstOrDefault(g => (g.Count() < Tuning.GroupSize || Scenario.TaskGroups && u.Item.IsSupply) && Same(u, Lead(g), Tuning.GroupKm));
            if (join != null) u.Group = join.Key;
            else loose.Add(u);
        }
        while (loose.Count > 0)
        {
            var lead = Lead(loose);
            loose.Remove(lead);
            var with = loose.Where(u => Same(u, lead, Tuning.GroupKm)).OrderBy(u => KmApart(u, lead)).ThenBy(u => u.Id).Take(Tuning.GroupSize - 1).ToList();
            loose.RemoveAll(with.Contains);
            if (with.Count > 0) side.FormGroup(name, with.Append(lead));
        }
        foreach (var g in out_.GroupBy(u => u.Group).ToList())
        {
            if (g.Key == 0 || g.Count() < 2) foreach (var u in g) LeaveGroup(u);
            else
            {
                double knots = g.Min(u => OwnKnots(u));
                foreach (var u in g) u.FleetKnots = knots;
            }
        }
    }
}
