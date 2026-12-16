using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What an operation of the computer attacker's is for.</summary>
public enum OperationKind
{
    /// <summary>A few fast ships strike where the defender was last seen, and run.</summary>
    Raid,
    /// <summary>One or two ships look where the attacker's knowledge has gone stale.</summary>
    Probe,
    /// <summary>Ships, boats or aircraft fire on one of the enemy's national sites, and come home: see SiteRaidOrders.</summary>
    SiteRaid,
    /// <summary>Light warships or boats patrol enemy trade approaches under a blockade or exclusion zone.</summary>
    CommerceRaid,
}

/// <summary>A small operation beside the main force: its ships, where they go, and when they come back.</summary>
public class Operation
{
    public OperationKind Kind;
    public int Target;
    public List<Unit> Ships = new List<Unit>();
    /// <summary>The war minute it sailed, the one it reached its target, and the one it turned for home: -1 until then.</summary>
    public int Began, Reached = -1, Turned = -1;
    /// <summary>Why it turned for home, or null if it was lost first.</summary>
    public string Why;

    /// <summary>For a raid on a site: the site, the aircraft kept for it, the war minute it sets out, whether it has, and
    /// the point at sea its ships fire from, in km on the theatre's map. The operation is planned at Began, and its ships
    /// and aircraft wait at home until Sails.</summary>
    public Site Site;
    /// <summary>For a raid on a site: the side whose raid it is. The computer's, or in a watched campaign either.</summary>
    public Side By;
    public List<Unit> Planes = new List<Unit>();
    public int Sails = -1;
    public bool Sailed;
    public double LaunchX = double.NaN, LaunchY = double.NaN;
}

/// <summary>
/// The computer attacker's commander: what it does with its fleet beside its plan.
/// <list type="bullet">
/// <item>It looks for the enemy before the main attack, as after each ceasefire, until it has seen enough or its patience
/// runs out: see Review. Meanwhile it probes.</item>
/// <item>It raids with part of its fleet what it has seen and can beat: while the main force waits or mends, and beside
/// it.</item>
/// <item>A raid turns for home when its weapons run down, when it has lost strength, or after a time on the spot. A probe
/// turns for home once it has seen something.</item>
/// </list>
/// Its nature, boldness and patience, is drawn once from the campaign's seed, with dice of its own.
/// </summary>
public partial class Campaign
{
    /// <summary>The operations out now, and those that are over.</summary>
    public readonly List<Operation> Operations = new List<Operation>(), PastOperations = new List<Operation>();

    /// <summary>The attacking admiral's nature, each from 0 to 1.</summary>
    public double Boldness { get; private set; }
    public double Patience { get; private set; }
    Random staffDice;

    /// <summary>The war minute the main force may sail from, and the one the next raid and probe may.</summary>
    int mainFrom, raidFrom, probeFrom;
    int operationsCeasefires = -1;

    void DrawAdmiral()
    {
        staffDice = new Random(unchecked(Seed * 48271 ^ 0x0ad31));
        Boldness = staffDice.NextDouble();
        Patience = staffDice.NextDouble();
    }

    static double Between(double a, double b, double t) => a + (b - a) * t;

    /// <summary>Whether the main force still waits in port.</summary>
    bool MainWaits => WarMinute < mainFrom;

    bool InOperation(Unit u) => Operations.Any(o => o.Ships.Contains(u));

    /// <summary>The war's opening, and each time a ceasefire ends: the main force waits a while.</summary>
    void OpenCampaign()
    {
        if (operationsCeasefires == Ceasefires) return;
        operationsCeasefires = Ceasefires;
        Enter(WarPhase.Find);
        sortie.Clear();
        phaseLost = Neighbour.ValueLost;
        reviewMinute = -1;
        goalArea = -1;
        mainFrom = WarMinute + (int)(60 * Between(Tuning.MainWaitHours.least, Tuning.MainWaitHours.most, Patience)
                                        * (WarPlan == Plan.Strike ? Tuning.StrikeWaitShare : 1));
        probeFrom = WarMinute;
        raidFrom = WarMinute + (int)(60 * Between(Tuning.RaidGapHours.most, Tuning.RaidGapHours.least, Boldness) / 2);
    }

    /// <summary>Every hour of war: ends the operations that are over, turns those that are done for home, and sends new ones.</summary>
    void RunOperations(List<Unit> fleet)
    {
        if (staffDice == null) DrawAdmiral();
        OpenCampaign();
        foreach (var o in Operations.ToList())
        {
            // Raids on sites are run by SiteRaidOrders.
            if (o.Kind == OperationKind.SiteRaid) continue;
            o.Ships.RemoveAll(u => u.Retired);
            var left = o.Ships.Where(u => !u.Sunk).ToList();
            if (left.Count == 0 || o.Turned >= 0 && left.All(u => u.Zone == Theatre.AttackerPort))
            {
                Operations.Remove(o);
                PastOperations.Add(o);
                continue;
            }
            if (o.Turned < 0 && TurnsBack(o, left) is string why) (o.Turned, o.Why) = (WarMinute, why);
            foreach (var u in left.Where(CanSail)) Send(u, o.Turned >= 0 || !Fit(u) ? Theatre.AttackerPort : o.Target);
            FormUp(Neighbour, left.Where(CanSail), o.Kind == OperationKind.Raid ? "Raid" : o.Kind == OperationKind.CommerceRaid ? "Raider" : "Probe");
            foreach (var u in left.Where(u => !CanSail(u))) LeaveGroup(u);
        }

        var free = RaidPool(fleet, out double spare);

        // Fixed sites stand inland of the shore, out of reach of most ships' missiles, so raids by sea do not seek them.
        var seen = ContactsOf(Neighbour).Where(c => (c.Unit.Item.IsSurface || c.Unit.Item.IsShore) && !c.Unit.Item.IsFixedSite && Theatre.IsSea(c.Zone)).ToList();
        bool known = seen.Any(c => c.Unit.Item.IsSurface);
        if (!known && WarMinute >= probeFrom && !Operations.Any(o => o.Kind == OperationKind.Probe))
        {
            // The cheapest ships look first.
            int area = ProbeArea();
            var ships = Take(free.Where(u => HasFuelFor(u, area)).OrderBy(u => u.Item.Price).ThenBy(u => u.Id), Tuning.ProbeShips, ref spare);
            if (ships.Count > 0)
            {
                probeFrom = WarMinute + Tuning.ProbeGapHours * 60;
                Sail(OperationKind.Probe, area, ships);
                free.RemoveAll(ships.Contains);
            }
        }
        if (WarMinute >= raidFrom && !Operations.Any(o => o.Kind == OperationKind.Raid))
        {
            var concept = ConceptOf(Neighbour);
            // The area most worth it, by the value seen there and the odds for the ships that would go. Ports are too well
            // guarded. With nothing it can beat, no raid sails: probes go on looking.
            var ships = new List<Unit>();
            int target = -1;
            double best = 0;
            foreach (var g in seen.Where(c => !Theatre.IsPort(c.Zone) && Reachable(c.Zone)).GroupBy(c => c.Zone).OrderBy(g => g.Key))
            {
                double room = spare;
                var party = Take(free.Where(u => HasFuelFor(u, g.Key)), concept.RaidShips, ref room);
                if (party.Count < 2) continue;
                double odds = Assess(Neighbour, g.Key, party).Odds;
                if (odds < Asked(concept.WithdrawOdds)) continue;
                double worth = g.Sum(c => c.Unit.Item.Price) * Math.Min(2, odds);
                if (worth > best) (best, target, ships) = (worth, g.Key, party);
            }
            if (ships.Count > 0 && concept.NightRaids && !ArrivesInDark(ships, target)) ships.Clear();
            if (ships.Count > 0) spare -= ships.Sum(u => u.HitPoints);
            // With too few ships ready, it looks again the next hour.
            if (ships.Count >= 2)
            {
                Sail(OperationKind.Raid, target, ships);
                raidFrom = WarMinute + (int)(60 * Between(Tuning.RaidGapHours.most, Tuning.RaidGapHours.least, Boldness));
            }
            // Under a blockade or exclusion zone, if no warship raid launched, dispatch 2 light raiders to patrol trade lanes.
            else if (ClosureBy(Neighbour) != Closure.None && !Operations.Any(o => o.Kind == OperationKind.CommerceRaid))
            {
                int tradeArea = Theatre.SeaAreas.Where(a => !Theatre.IsPort(a) && Theatre.Areas[a].Trade && MayAttack(Neighbour, a) && Reachable(a))
                    .OrderBy(a => Theatre.Steps(Theatre.AttackerPort, a)).DefaultIfEmpty(-1).First();
                if (tradeArea >= 0)
                {
                    var light = Take(free.Where(u => u.Item.Kind is "boat" or "frigate" or "corvette" && HasFuelFor(u, tradeArea)), 2, ref spare);
                    if (light.Count >= 2)
                    {
                        Sail(OperationKind.CommerceRaid, tradeArea, light);
                        raidFrom = WarMinute + (int)(60 * Between(Tuning.RaidGapHours.most, Tuning.RaidGapHours.least, Boldness));
                    }
                }
            }
        }
        void Sail(OperationKind kind, int target, List<Unit> ships)
        {
            var o = new Operation { Kind = kind, Target = target, Ships = ships, Began = WarMinute };
            Operations.Add(o);
            foreach (var u in ships) { LeaveGroup(u); Send(u, target); sortie.Remove(u); }
        }
    }

    /// <summary>Whether ships that sail now reach an area in astronomical darkness.</summary>
    bool ArrivesInDark(List<Unit> ships, int area)
    {
        double hours = Theatre.DistanceKm(Theatre.AttackerPort, area) / (ships.Min(OwnKnots) * Tuning.KmPerNauticalMile);
        return IsDarkAt(Now.AddHours(hours));
    }

    /// <summary>The attacker's ships free to go on a raid or probe, fastest first, and the strength, in hit points, that may
    /// still go: only part of the fleet goes, never so much that the main attack is spoiled.</summary>
    List<Unit> RaidPool(List<Unit> fleet, out double spare)
    {
        double whole = fleet.Where(u => u.Item.IsWarship && Fit(u)).Sum(u => u.HitPoints);
        spare = whole * Between(Tuning.RaidShare.least, Tuning.RaidShare.most, Boldness)
                - Operations.SelectMany(o => o.Ships).Where(u => !u.Sunk).Sum(u => u.HitPoints);
        return fleet.Where(u => u.Item.IsWarship && u.Zone == Theatre.AttackerPort && CanSail(u) && Fit(u) && !InOperation(u)
                                && !hunters.ContainsKey(u) && JobNow(u) is FleetJob.Main or FleetJob.Boats
                                && !(Rough && u.Item.Kind == "boat") && FuelShare(u) is not < 0.8 && WeaponsLeft(u) >= Tuning.ReturnAbove
                                && u.RoundsOf(WeaponClass.AntiShip) > 0)
            .OrderByDescending(OwnKnots).ThenBy(u => u.Id).ToList();
    }

    /// <summary>Whether a raid or probe can go to an area: at sea, not its own port, with no known thick minefield on the way.</summary>
    bool Reachable(int area) => Theatre.IsSea(area) && area != Theatre.AttackerPort
        && !Theatre.Route(Theatre.AttackerPort, area).Any(a => SweepFirst(a) != a);

    /// <summary>Whether a ship has the fuel to go to an area and back, with some over. A ship whose fuel is not counted has.</summary>
    bool HasFuelFor(Unit u, int area) =>
        !(RangeNm(u) * 1.852 < Tuning.OperationFuel * Theatre.DistanceKm(Theatre.AttackerPort, area));

    /// <summary>The first ships of a list that the spare strength allows.</summary>
    static List<Unit> Take(IEnumerable<Unit> from, int most, ref double spare)
    {
        var take = new List<Unit>();
        foreach (var u in from)
        {
            if (take.Count >= most) break;
            if (u.HitPoints > spare) continue;
            take.Add(u);
            spare -= u.HitPoints;
        }
        return take;
    }

    /// <summary>Where a probe looks: the areas next to the goal and the defender's waters, the one left longest first.</summary>
    int ProbeArea()
    {
        var areas = Theatre.SeaAreas.Where(a => !Theatre.IsPort(a) && Reachable(a)
                && (Theatre.Steps(a, Theatre.Objective) <= 1 || Theatre.Steps(a, Theatre.DefenderWaters) <= 1)).ToList();
        if (areas.Count == 0) return Theatre.DefenderWaters;
        return areas.OrderBy(a => Operations.Concat(PastOperations).Where(o => o.Target == a).Select(o => o.Began).DefaultIfEmpty(-1).Max())
            .ThenBy(a => Theatre.Steps(a, Theatre.AttackerPort)).ThenBy(a => a).First();
    }

    /// <summary>Why an operation turns for home now, or null.</summary>
    string TurnsBack(Operation o, List<Unit> left)
    {
        double full = o.Ships.Sum(u => u.HitPoints);
        if (left.Sum(u => u.HitPoints - u.Damage) < Tuning.RaidBreakOff * full) return "strength";
        if (left.Any(u => u.Refuelling)) return "fuel";
        if (left.Average(MainWeaponsLeft) < Tuning.RaidWeapons) return "weapons";
        if (o.Reached < 0 && left.Any(u => u.Zone == o.Target)) o.Reached = WarMinute;
        if (o.Kind == OperationKind.Probe && left.Any(u => ContactsOf(Neighbour).Any(c => !c.Unit.Item.IsAircraft && WarMinute - c.Minute <= 60 && KmApart(c.Unit, u) <= Tuning.ProbeSeenKm)))
            return "contact";
        int stay = (o.Kind == OperationKind.Raid ? Tuning.RaidStayHours : Tuning.ProbeStayHours) * 60;
        if (o.Reached >= 0 && WarMinute - o.Reached >= stay) return "time";
        return WarMinute - o.Began >= Tuning.OperationHours * 60 ? "late" : null;
    }
}
