using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// How the computer's commander handles its ships at sea, whichever side it plays. Nothing here is drawn at random.
/// <list type="bullet">
/// <item>Each of the attacker's ships has a job: main force, missile boats, carriers and supply ships, landing force or
/// sweepers. A share of the warships escorts the carriers and supply ships, and a share the landing force.</item>
/// <item>The main force gathers one area out of port before it sails for its goal. The carriers and supply ships stay an
/// area behind it. The landing force's escorts wait in port, where they guard it, until the landing ships sail.</item>
/// <item>Ships near each other with one job and one destination sail as a group, at their slowest ship's speed. The mod
/// makes each group a formation in the game.</item>
/// <item>Submarines spread out, one to an area, before any area gets a second.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>A job in the computer attacker's fleet.</summary>
    enum FleetJob { Main, Boats, Support, Landing, Sweep }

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

    /// <summary>The computer attacker's orders, every hour of war: its surface fleet and its submarines. LandingOrders
    /// sends its landing ships.</summary>
    void AttackerOrders()
    {
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface && !u.Item.IsLanding && u.ArrivesDay <= Today).ToList();
        if (gatherMinute < 0) Gather();
        GiveJobs(fleet);
        RefuelOrders(Neighbour);
        RunOperations(fleet);
        // The ships out on raids and probes have their orders.
        fleet.RemoveAll(InOperation);
        RetreatOrReturn(fleet);

        foreach (var u in fleet.Where(u => CanSail(u) && !Fit(u)))
        {
            Send(u, Theatre.AttackerPort);
            LeaveGroup(u);
        }
        var sailing = fleet.Where(u => CanSail(u) && Fit(u)).ToList();
        var main = sailing.Where(u => jobs[u] is FleetJob.Main or FleetJob.Boats).ToList();
        var sweepers = sailing.Where(u => jobs[u] == FleetJob.Sweep).ToList();
        var support = sailing.Where(u => jobs[u] == FleetJob.Support).ToList();

        // The fleet sails for its goal, but stops short of the first area on the way it knows to be mined too thickly.
        int front = sailing.Count == 0 ? Theatre.AttackerPort : sailing.OrderBy(u => Theatre.Steps(u.Zone, PlanArea)).First().Zone;
        int mined = Theatre.Route(front, PlanArea).Select(a => (int?)a).FirstOrDefault(a => SweepFirst(a.Value) != a.Value) ?? -1;
        if (MainWaits) Gather();
        if (gathering && !MainWaits && Gathered(main)) gathering = false;
        int target = retreating || MainWaits ? Theatre.AttackerPort
            : mined >= 0 ? Theatre.Towards(mined, Theatre.AttackerPort)
            : gathering ? GatherArea : PlanArea;
        int rear = Theatre.Towards(target, Theatre.AttackerPort);
        foreach (var u in main) Send(u, target);
        foreach (var u in support) Send(u, rear);
        // Held back by mines: the sweepers go ahead and clear the lane. Otherwise they follow with the supply ships.
        foreach (var u in sweepers) Send(u, !retreating && mined >= 0 ? mined : rear);

        FormUp(Neighbour, main.Where(u => jobs[u] == FleetJob.Main), "Main force");
        FormUp(Neighbour, main.Where(u => jobs[u] == FleetJob.Boats), "Missile boats");
        FormUp(Neighbour, support, "Support group");
        // The missile boats and the main force arrive together.
        var together = main.Where(u => u.FleetKnots > 0).ToList();
        if (together.Count > 0)
        {
            double knots = together.Min(u => u.FleetKnots);
            foreach (var u in together) u.FleetKnots = knots;
        }
        foreach (var u in fleet.Where(u => !CanSail(u))) LeaveGroup(u);
        SubmarineOrders();
    }

    /// <summary>The main force starts to gather, before it sails out.</summary>
    void Gather()
    {
        gathering = true;
        gatherMinute = WarMinute;
        sortie.Clear();
    }

    /// <summary>Where the main force gathers: the first area out of port on the way to its goal.</summary>
    int GatherArea => Theatre.Towards(Theatre.AttackerPort, PlanArea);

    /// <summary>Whether the main force has gathered: most of it, by strength, is in the area, or it has waited long
    /// enough. With its goal next to its port, it has no need to.</summary>
    bool Gathered(List<Unit> main)
    {
        if (main.Count == 0 || GatherArea == PlanArea || WarMinute - gatherMinute >= Tuning.GatherHours * 60) return true;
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
            Gather();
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

    /// <summary>Gives each new ship its job, and tells off escorts.</summary>
    void GiveJobs(List<Unit> fleet)
    {
        foreach (var u in jobs.Keys.Where(u => u.Sunk || u.Retired).ToList()) jobs.Remove(u);
        foreach (var u in fleet) if (!jobs.ContainsKey(u)) jobs[u] = JobOf(u);
        int escorts = Math.Min(Tuning.MaxEscorts, fleet.Count(EscortType) / Tuning.WarshipsPerEscort);
        TellOff(fleet, FleetJob.Support, fleet.Any(u => JobOf(u) == FleetJob.Support) ? escorts : 0);
        TellOff(fleet, FleetJob.Landing, WarPlan == Plan.Land && Neighbour.Afloat.Any(u => u.Item.IsLanding) ? escorts : 0);
    }

    /// <summary>Tells off warships in port as escorts for a job until it has enough, the best armed against aircraft first. A
    /// job with no ships left to escort gives its escorts back.</summary>
    void TellOff(List<Unit> fleet, FleetJob job, int wanted)
    {
        var escorts = fleet.Where(u => EscortType(u) && jobs[u] == job).ToList();
        if (wanted == 0) foreach (var u in escorts) jobs[u] = FleetJob.Main;
        foreach (var u in fleet.Where(u => EscortType(u) && jobs[u] == FleetJob.Main && u.Zone == Theatre.AttackerPort && CanSail(u) && Fit(u))
                     .OrderByDescending(u => u.Item.LoadOf(WeaponClass.AntiAir)).ThenBy(u => u.Id).Take(wanted - escorts.Count).ToList())
        {
            jobs[u] = job;
            LeaveGroup(u);
        }
    }

    /// <summary>The attacker's submarines spread over the areas round its goal and the defender's waters: each takes the area
    /// with the fewest, its goal first. A damaged one goes home to be mended.</summary>
    void SubmarineOrders()
    {
        SubmarinesHome(Neighbour, Theatre.AttackerPort);
        foreach (var u in subAreas.Keys.Where(u => u.Sunk || u.Retired).ToList()) subAreas.Remove(u);
        int waters = Theatre.DefenderWaters;
        var areas = Theatre.SeaAreas.Where(a => !Theatre.IsPort(a) && (a == PlanArea || a == waters
                || Theatre.Steps(a, PlanArea) <= Tuning.SubmarineSpreadSteps || Theatre.Steps(a, waters) <= Tuning.SubmarineSpreadSteps))
            .OrderBy(a => a == PlanArea ? 0 : a == waters ? 1 : 2).ThenBy(a => Theatre.Steps(a, Theatre.DefenderPort)).ThenBy(a => a).ToList();
        if (areas.Count == 0) areas.Add(waters);
        foreach (var sub in Neighbour.Afloat.Where(u => u.Item.IsSubmarine && CanSail(u) && Fit(u)).OrderBy(u => u.Id))
        {
            if (!subAreas.TryGetValue(sub, out int area))
                subAreas[sub] = area = areas.OrderBy(a => subAreas.Values.Count(x => x == a)).First();
            Send(sub, area);
        }
    }

    /// <summary>A side's damaged submarines, not fit to fight (see Fit), go home to be mended, and give up their areas.</summary>
    void SubmarinesHome(Side side, int port)
    {
        foreach (var sub in side.Afloat.Where(u => u.Item.IsSubmarine && CanSail(u) && !Fit(u)))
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
        foreach (var u in all.Where(u => FriendlyPort(side, u.Zone) || u.MineTarget >= 0 || u.Group > 0 && side.GroupNames.GetValueOrDefault(u.Group) != name)) LeaveGroup(u);
        var out_ = all.Where(u => !FriendlyPort(side, u.Zone) && u.MineTarget < 0).ToList();
        bool Same(Unit a, Unit b, double km) => a.Destination == b.Destination && KmApart(a, b) <= km;
        // The biggest ship leads, a carrier before any other.
        Unit Lead(IEnumerable<Unit> g) => g.OrderByDescending(u => u.Item.IsCarrier).ThenByDescending(u => u.Item.Displacement).ThenBy(u => u.Id).First();
        foreach (var g in out_.Where(u => u.Group > 0).GroupBy(u => u.Group).ToList())
        {
            var lead = Lead(g);
            foreach (var u in g.Where(u => u != lead && !Same(u, lead, Tuning.GroupLostKm)).ToList()) LeaveGroup(u);
        }
        var loose = new List<Unit>();
        foreach (var u in out_.Where(u => u.Group == 0).OrderBy(u => u.Id).ToList())
        {
            var join = out_.Where(o => o.Group > 0).GroupBy(o => o.Group).FirstOrDefault(g => g.Count() < Tuning.GroupSize && Same(u, Lead(g), Tuning.GroupKm));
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

    // ---------- The defender ----------

    /// <summary>Whether the computer defender's ships are out to meet the enemy, the war minute it last had a reason to be
    /// out, and whether the last was a landing.</summary>
    bool intercepting;
    int threatMinute;
    bool againstLanding;

    /// <summary>
    /// The computer defender sails out, every hour of war while the human attacks, against the first of these:
    /// <list type="bullet">
    /// <item>A landing ship it tracks at sea, the one nearest the objective. Its submarines make for a point between that
    /// ship and the objective, in its path. It goes whatever the odds.</item>
    /// <item>Enemy warships it tracks in its own waters or near the objective, where it is at least
    /// Tuning.SortieOdds as strong as those it tracks there. Against a stronger force only its submarines go.</item>
    /// <item>A blockade: with the objective in the enemy's hands, it goes to look for the enemy there, on the same
    /// odds. Once the blockade is half won, it goes whatever the odds.</item>
    /// </list>
    /// Its warships sail as a group, but stop short of a known enemy minefield too thick to cross. Shore sites, minelayers on a minefield, badly damaged ships, ships in refit and ships
    /// going home for fuel keep their orders, but a badly damaged submarine goes home. With no reason to be out for Tuning.DefenderGiveUpHours, all go back to their
    /// stations.
    /// </summary>
    void DefenderOrders()
    {
        SubmarinesHome(Player, Theatre.DefenderPort);
        var (ox, oy) = Theatre.Middle(Theatre.Objective);
        double FromObjective(Unit u) => (u.X - ox) * (u.X - ox) + (u.Y - oy) * (u.Y - oy);
        bool Free(Unit u) => CanSail(u) && u.PatrolZone == 0 && u.Strength >= Tuning.RetreatBelow;
        var ships = Player.Afloat.Where(u => u.Item.IsWarship && Free(u)).ToList();
        var subs = Player.Afloat.Where(u => u.Item.IsSubmarine && Free(u)).ToList();
        var tracked = Human.Afloat.Where(u => u.Item.IsSurface && Theatre.IsSea(u.Zone) && Tracked(Player, u)).ToList();

        var landing = tracked.Where(u => u.Item.IsLanding).OrderBy(FromObjective).FirstOrDefault();
        bool blockaded = WarPlan == Plan.Blockade && Controls.GetValueOrDefault(Theatre.Objective) == Control.Neighbour;
        bool desperate = blockaded && BlockadeDays >= Tuning.BlockadeDaysToWin / 2;
        var intruder = tracked.Where(u => u.Item.IsWarship && !Theatre.IsPort(u.Zone) && Near(u.Zone))
            .OrderBy(FromObjective).ThenBy(u => u.Id).FirstOrDefault();
        bool Near(int zone) => Theatre.IsDefenderCoast(zone) || Theatre.Steps(zone, Theatre.Objective) <= Tuning.SortieSteps
                               || Theatre.Steps(zone, Theatre.DefenderPort) <= Tuning.SortieSteps;
        // Strength here is worth, less damage: a rough measure, as the attacker's is when it weighs a war.
        static double Force(IEnumerable<Unit> units) => units.Sum(u => u.Item.Price * u.Strength);

        double x, y;
        bool shipsGo;
        string news;
        int threat = landing?.Zone ?? intruder?.Zone ?? Theatre.Objective;
        if (landing != null)
        {
            (x, y, shipsGo) = (landing.X, landing.Y, true);
            news = $"{DefenderName}'s ships sail to meet your landing ships.";
        }
        else if (intruder != null)
        {
            (x, y) = (intruder.X, intruder.Y);
            var force = tracked.Where(u => u.Item.IsWarship && KmApart(u, intruder) <= Tuning.GroupLostKm);
            shipsGo = desperate || Force(ships) >= Tuning.SortieOdds * Force(force);
            news = shipsGo ? $"{DefenderName}'s ships sail to meet your fleet." : null;
        }
        else if (blockaded)
        {
            (x, y) = (ox, oy);
            var force = ContactsOf(Player).Select(c => c.Unit).Where(u => u.Item.IsWarship);
            shipsGo = desperate || Force(ships) >= Tuning.SortieOdds * Force(force);
            news = shipsGo ? $"{DefenderName}'s ships sail to break your blockade." : null;
        }
        else
        {
            if (intercepting && WarMinute - threatMinute >= Tuning.DefenderGiveUpHours * 60)
            {
                intercepting = againstLanding = false;
                foreach (var u in Player.Afloat) LeaveGroup(u);
                defender.Deploy(this);
                Say($"{DefenderName}'s ships go back to their stations.", LogKind.War);
            }
            return;
        }

        threatMinute = WarMinute;
        if (news != null && (!intercepting || landing != null && !againstLanding)) Say(news, LogKind.War, threat);
        againstLanding = landing != null;
        if (shipsGo)
        {
            intercepting = true;
            // Each ship stops short of a known enemy field on its way that is too thick to cross.
            int goal = Theatre.AreaAt(x, y);
            foreach (var u in ships)
            {
                int stop = ShortOfMines(Player, u.Zone, goal);
                if (stop == goal) Station(u, goal, x, y);
                else Station(u, stop);
            }
            FormUp(Player, ships, "Sortie");
        }
        if (subs.Count == 0) return;
        intercepting = true;
        var (px, py) = landing != null ? Theatre.Berths((x + ox) / 2, (y + oy) / 2, 1)[0] : (x, y);
        foreach (var u in subs) Station(u, Theatre.AreaAt(px, py), px, py);
    }
}
