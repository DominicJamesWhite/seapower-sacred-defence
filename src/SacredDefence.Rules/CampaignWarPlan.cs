using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Where the computer attacker's campaign has got to.</summary>
public enum WarPhase
{
    /// <summary>The main force waits while scouts, submarines and aircraft look for the enemy.</summary>
    Find,
    /// <summary>Raids, strikes and submarines wear the enemy down. The main force stands as far forward as is safe.</summary>
    Weaken,
    /// <summary>The main force gathers and sails to take control.</summary>
    Advance,
    /// <summary>The main force is in place: it meets what contests the area, and landings follow.</summary>
    Hold,
    /// <summary>The fleet goes home to repair and rearm.</summary>
    Withdraw,
}

/// <summary>
/// The computer attacker's plan for its war, in phases (docs/war-staff.md). Every few hours the staff make a new estimate
/// (Assess) and decide whether to go on, wait or pull back, by the odds and the stake their doctrine's concept accepts
/// (WarConcept). Each ship has a task in the phase: carriers and their screen, main force, reserve, hunting group,
/// landing force or sweepers.
/// </summary>
public partial class Campaign
{
    /// <summary>The phase the attacker's campaign is in.</summary>
    public WarPhase AttackPhase { get; private set; } = WarPhase.Find;
    /// <summary>The value the attacker had lost when its fleet last sailed whole, from port after a refit or at the start, and
    /// the war minute of its last review.</summary>
    double phaseLost;
    int reviewMinute = -1;
    /// <summary>Where the main force is to fight, where it stands while it waits, and where the carriers stand.</summary>
    int goalArea = -1, standOffArea = -1, carrierArea = -1;

    /// <summary>The ships hunting a submarine, and the one each hunts.</summary>
    readonly Dictionary<Unit, Unit> hunters = new Dictionary<Unit, Unit>();

    void Enter(WarPhase next)
    {
        if (AttackPhase == next) return;
        AttackPhase = next;
        if (next == WarPhase.Advance) Gather();
    }

    /// <summary>The job a ship has, or would be given.</summary>
    FleetJob JobNow(Unit u) => jobs.TryGetValue(u, out var job) ? job : JobOf(u);

    /// <summary>The computer attacker's orders, every hour of war: its surface fleet and its submarines. LandingOrders
    /// sends its landing ships.</summary>
    void AttackerOrders()
    {
        var concept = ConceptOf(Neighbour);
        var fleet = Neighbour.Afloat.Where(u => u.Item.IsSurface && !u.Item.IsLanding && u.ArrivesDay <= Today).ToList();
        if (gatherMinute < 0) Gather();
        if (Computer == Neighbour) Organise(Neighbour);
        GiveJobs(fleet, concept);
        RefuelOrders(Neighbour);
        RunOperations(fleet);
        // The ships out on raids and probes have their orders.
        fleet.RemoveAll(InOperation);

        var fit = fleet.Where(u => CanSail(u) && FightingFit(Neighbour, u)).ToList();
        foreach (var u in fleet.Where(u => CanSail(u) && !fit.Contains(u)))
        {
            Send(u, Theatre.AttackerPort);
            LeaveGroup(u);
        }
        RetreatOrReturn(fleet.Where(u => jobs[u] != FleetJob.Reserve).ToList());
        Review(fit, concept);

        Hunt(Neighbour, fit.Where(u => jobs[u] is FleetJob.Main or FleetJob.Reserve).ToList(), concept.HuntShips);
        fit.RemoveAll(hunters.ContainsKey);
        var main = fit.Where(u => jobs[u] is FleetJob.Main or FleetJob.Boats).ToList();
        var support = fit.Where(u => jobs[u] == FleetJob.Support).ToList();
        var sweepers = fit.Where(u => jobs[u] == FleetJob.Sweep).ToList();
        var reserve = fit.Where(u => jobs[u] == FleetJob.Reserve).ToList();

        // Ships ready in port while the main force is out wait until a few can sail together, unless no more are coming.
        if ((AttackPhase is WarPhase.Advance or WarPhase.Hold) && !gathering)
        {
            var late = main.Where(u => u.Zone == Theatre.AttackerPort).ToList();
            bool more = fleet.Any(u => (jobs[u] is FleetJob.Main or FleetJob.Boats) && !fit.Contains(u) && !hunters.ContainsKey(u) && u.Zone == Theatre.AttackerPort);
            if (late.Count < main.Count && late.Count < Tuning.ReinforceShips && more)
            {
                foreach (var u in late) Send(u, Theatre.AttackerPort);
                main.RemoveAll(late.Contains);
            }
        }

        bool home = AttackPhase is WarPhase.Find or WarPhase.Withdraw;
        int wanted = home ? Theatre.AttackerPort : AttackPhase == WarPhase.Weaken ? standOffArea : goalArea;
        // The fleet stops short of the first area on the way it knows to be mined too thickly.
        int front = main.Concat(support).Select(u => u.Zone).DefaultIfEmpty(Theatre.AttackerPort).OrderBy(z => Theatre.Steps(z, wanted)).First();
        int mined = home ? -1 : Theatre.Route(front, wanted).Select(a => (int?)a).FirstOrDefault(a => SweepFirst(a.Value) != a.Value) ?? -1;
        if (gathering && (main.Count < Tuning.ReinforceShips && support.Any(u => u.Item.IsCarrier) || Gathered(main))) gathering = false;
        int target = mined >= 0 ? Theatre.Towards(mined, Theatre.AttackerPort) : AttackPhase == WarPhase.Advance && gathering ? GatherArea : wanted;
        int rear = Theatre.Towards(target, Theatre.AttackerPort);
        bool carriers = support.Any(u => u.Item.IsCarrier);
        int back = home ? Theatre.AttackerPort : mined < 0 && carriers && carrierArea >= 0 ? carrierArea : rear;

        // Too few to fight alone, the ships that hunt and raid wait with the carriers, whose group is the main force.
        bool carriersLead = carriers && main.Count < Tuning.ReinforceShips;
        foreach (var u in main) Send(u, carriersLead ? back : target);
        foreach (var u in support) Send(u, back);
        // Held back by mines: the sweepers go ahead and clear the lane. Otherwise they follow with the supply ships.
        foreach (var u in sweepers) Send(u, mined >= 0 ? mined : rear);
        ReserveOrders(reserve);

        FormUp(Neighbour, main.Where(u => jobs[u] == FleetJob.Main), "Main force");
        FormUp(Neighbour, main.Where(u => jobs[u] == FleetJob.Boats), "Missile boats");
        FormUp(Neighbour, support, carriers ? "Carrier group" : "Support group");
        FormUp(Neighbour, reserve, "Reserve");
        // The missile boats and the main force arrive together.
        var together = main.Where(u => u.FleetKnots > 0).ToList();
        if (together.Count > 0)
        {
            double knots = together.Min(u => u.FleetKnots);
            foreach (var u in together) u.FleetKnots = knots;
        }
        foreach (var u in fleet.Where(u => !CanSail(u))) LeaveGroup(u);
        SpreadGroups(Neighbour);
        SubmarineOrders(concept);
    }

    /// <summary>
    /// The staff's review, every Tuning.ReviewHours, or Tuning.NewsReviewMinutes after the last if there is news:
    /// <list type="bullet">
    /// <item>Each review moves the campaign on by one phase at most, so a new estimate is made in between.</item>
    /// <item>Find ends once enough of the enemy has been seen, or the admiral's patience runs out.</item>
    /// <item>Weaken ends once the odds at the goal meet those the concept asks, and the likely loss is within its stake.</item>
    /// <item>Advance and Hold end if the odds fall too low: back to Weaken. If the stake is lost, the fleet goes home to
    /// refit, as it does when badly damaged (RetreatOrReturn).</item>
    /// <item>While the force is out, what it loses is set against what the staff expected, and they learn from it.</item>
    /// </list>
    /// A commander short of time asks for less: see Urgency.
    /// </summary>
    void Review(List<Unit> fit, WarConcept concept)
    {
        if (retreating) Enter(WarPhase.Withdraw);
        else if (AttackPhase == WarPhase.Withdraw) Enter(WarPhase.Weaken);
        int since = reviewMinute < 0 ? Tuning.ReviewHours * 60 : WarMinute - reviewMinute;
        if (goalArea >= 0 && standOffArea >= 0 && since < (news ? Tuning.NewsReviewMinutes : Tuning.ReviewHours * 60)) return;
        reviewMinute = WarMinute;

        var force = fit.Where(u => jobs[u] is FleetJob.Main or FleetJob.Boats or FleetJob.Support).ToList();
        var main = force.Where(u => jobs[u] != FleetJob.Support).ToList();
        int quarry = Quarry(Neighbour, force, PlanArea, WarPlan == Plan.Strike ? Tuning.StrikeLeashKm : Tuning.SortieKm, Asked(concept.AdvanceOdds));
        goalArea = quarry >= 0 ? quarry : PlanArea;
        var carriers = force.Where(u => u.Item.IsCarrier).ToList();
        carrierArea = carriers.Count == 0 ? -1 : CarrierArea(Neighbour, carriers, goalArea);

        var there = Assess(Neighbour, goalArea, force);
        double stake = (concept.Stake + (1 - concept.Stake) * Urgency) * Will;
        double risk = WillCost(force.Sum(u => u.BookValue) * there.LossOver(there.FightDays));
        bool out_ = AttackPhase is WarPhase.Advance or WarPhase.Hold && !gathering;
        // Only time spent near the enemy teaches anything: an empty sea is no sign that it is weak.
        bool met = ContactsOf(Neighbour).Any(c => !c.Unit.Item.IsAircraft && !c.Unit.Item.IsFixedSite && Theatre.DistanceKm(c.Zone, goalArea) <= Tuning.SortieKm);
        Follow(Neighbour, force, out_, met ? there.LossOver(Math.Min(since, Tuning.ReviewHours * 60) / (double)Tuning.MinutesPerDay) : 0);
        switch (AttackPhase)
        {
            case WarPhase.Find:
                if (ShareSeen(Neighbour, 24) >= Tuning.FindShare || !MainWaits) Enter(WarPhase.Weaken);
                break;
            case WarPhase.Weaken:
                if (force.Count > 0 && there.Odds >= Asked(concept.AdvanceOdds) && risk <= stake) Enter(WarPhase.Advance);
                break;
            case WarPhase.Advance:
            case WarPhase.Hold:
                if (WillCost(Neighbour.ValueLost - phaseLost) > stake)
                {
                    retreating = true;
                    Enter(WarPhase.Withdraw);
                    Say("The enemy fleet turns for home to refit.", LogKind.War);
                }
                else if (there.Odds < Asked(concept.WithdrawOdds)) Enter(WarPhase.Weaken);
                else if (AttackPhase == WarPhase.Advance && !gathering && Arrived(main, force)) Enter(WarPhase.Hold);
                break;
        }
        if (AttackPhase is WarPhase.Find or WarPhase.Weaken || standOffArea < 0) standOffArea = StandOff(main.Count > 0 ? main : force);
    }

    /// <summary>Whether most of a force, by strength, is in an area. A force of none is not.</summary>
    static bool InPlace(List<Unit> force, int area) =>
        force.Count > 0 && force.Where(u => u.Zone == area).Sum(u => u.HitPoints) >= 0.5 * force.Sum(u => u.HitPoints);

    /// <summary>Whether the attacker's force is where it means to fight: the main force at the goal, or if that is too few
    /// ships to fight alone, the carriers where they strike from.</summary>
    bool Arrived(List<Unit> main, List<Unit> force) =>
        main.Count >= Tuning.ReinforceShips || carrierArea < 0 ? InPlace(main.Count > 0 ? main : force, goalArea)
            : InPlace(force.Where(u => JobNow(u) == FleetJob.Support).ToList(), carrierArea);

    /// <summary>For each side, the ships of the force it has out, with the strength each sailed with, and the share of it the
    /// staff have expected to lose so far.</summary>
    readonly Dictionary<Side, (Dictionary<Unit, double> sailed, double expected)> outings = new Dictionary<Side, (Dictionary<Unit, double>, double)>();

    /// <summary>Keeps count of what a side's force out to fight loses, against what its staff expect to lose before the next
    /// count. When it comes back, they learn from the difference.</summary>
    void Follow(Side side, ICollection<Unit> force, bool out_, double expect)
    {
        bool had = outings.TryGetValue(side, out var o);
        if (out_)
        {
            if (!had) o = (new Dictionary<Unit, double>(), 0);
            foreach (var u in force) if (!o.sailed.ContainsKey(u)) o.sailed[u] = Math.Max(0, u.HitPoints - u.Damage);
            outings[side] = (o.sailed, 1 - (1 - o.expected) * (1 - expect));
        }
        else if (had)
        {
            double all = o.sailed.Values.Sum(), left = o.sailed.Sum(p => p.Key.Sunk ? 0 : Math.Min(p.Value, p.Key.HitPoints - p.Key.Damage));
            if (all > 0) Learn(side, o.expected, 1 - left / all);
            outings.Remove(side);
        }
    }

    /// <summary>
    /// The area where a side has lately seen the enemy ships most worth a fight for a force, by their price, or -1. Only
    /// areas within some km of its goal count, not ports, and only where the odds are at least those asked.
    /// </summary>
    int Quarry(Side side, List<Unit> force, int around, double km, double asked)
    {
        if (force.Count == 0) return -1;
        return ContactsOf(side).Where(c => c.Unit.Item.IsSurface && Theatre.IsSea(c.Zone) && !Theatre.IsPort(c.Zone)
                && Theatre.DistanceKm(c.Zone, around) <= km && Theatre.Steps(around, c.Zone) < 1000 && MayAttack(side, c.Zone))
            .GroupBy(c => c.Zone).Select(g => (zone: g.Key, worth: g.Sum(c => c.Unit.Item.Price), odds: Assess(side, g.Key, force).Odds))
            .Where(q => q.odds >= asked).OrderByDescending(q => q.worth).ThenBy(q => q.zone).Select(q => q.zone).DefaultIfEmpty(-1).First();
    }

    /// <summary>The furthest area on the way to the goal where the force expects to lose little in a day.</summary>
    int StandOff(List<Unit> force)
    {
        int at = Theatre.AttackerPort;
        foreach (int a in Theatre.Route(Theatre.AttackerPort, goalArea))
        {
            if (a == goalArea || Assess(Neighbour, a, force).LossShare > Tuning.StandOffLoss) break;
            at = a;
        }
        return at;
    }

    /// <summary>
    /// Where a side's carriers stand to fight for an area: of the sea areas their strike aircraft reach it from with fuel
    /// to spare, the one where the enemy could do them least harm, then the furthest from it. Carriers with no strike
    /// aircraft go by their other aircraft, and those with none stand one area behind.
    /// </summary>
    int CarrierArea(Side side, List<Unit> carriers, int goal)
    {
        var wing = side.Afloat.Where(u => u.Item.IsAircraft && carriers.Any(c => c.Id == u.CarrierId)).ToList();
        var strikers = wing.Where(Striker).ToList();
        if (strikers.Count > 0) wing = strikers;
        if (wing.Count == 0) return Theatre.Towards(goal, HomePort(side));
        double reach = wing.Min(u => u.Item.RadiusKm) * Tuning.CarrierReachShare;
        var areas = Theatre.SeaAreas.Where(a => a != goal && !Theatre.IsPort(a) && Theatre.DistanceKm(a, goal) <= reach
                                                && Theatre.Steps(HomePort(side), a) < 1000).ToList();
        if (areas.Count == 0) return Theatre.Towards(goal, HomePort(side));
        // Harm is compared in steps, so a small difference does not move the carriers.
        return areas.Select(a => (a, harm: Math.Round(Assess(side, a, carriers).LossShare / Tuning.StandOffLoss)))
            .OrderBy(x => x.harm).ThenByDescending(x => Theatre.DistanceKm(x.a, goal)).ThenBy(x => x.a).First().a;
    }

    /// <summary>How far from a place a side goes to meet the enemy, in km: Tuning.SortieKm, but never more than half the way
    /// to the enemy's port, so on a small map it does not cross to the other side.</summary>
    double PatrolKm(int place, int enemyPort) => Math.Min(Tuning.SortieKm, 0.5 * Theatre.DistanceKm(place, enemyPort));

    /// <summary>The sea areas of a barrier before a port: those about Tuning.BarrierKm out, but no more than
    /// Tuning.BarrierShare of the way to the enemy's port, the nearest to the enemy's way in first.</summary>
    List<int> BarrierBefore(int port, int enemyPort)
    {
        double out_ = Math.Min(Tuning.BarrierKm, Tuning.BarrierShare * Theatre.DistanceKm(port, enemyPort));
        var sea = Theatre.SeaAreas.Where(a => !Theatre.IsPort(a) && Theatre.Steps(port, a) < 1000 && Theatre.DistanceKm(a, enemyPort) < Theatre.DistanceKm(port, enemyPort)).ToList();
        if (sea.Count == 0) return sea;
        double width = Math.Max(1, sea.Average(a => Theatre.Areas[a].WidthKm));
        var line = sea.Where(a => Math.Abs(Theatre.DistanceKm(a, port) - out_) <= width).ToList();
        if (line.Count == 0) line = sea.OrderBy(a => Math.Abs(Theatre.DistanceKm(a, port) - out_)).Take(1).ToList();
        return line.OrderBy(a => Theatre.DistanceKm(a, enemyPort)).ThenBy(a => a).ToList();
    }

    /// <summary>The sea areas within Tuning.SubmarineSpreadKm of a place, the nearest first, none a port.</summary>
    List<int> SpreadRound(int place) => Theatre.SeaAreas.Where(a => !Theatre.IsPort(a) && Theatre.Steps(place, a) < 1000
            && (a == place || Theatre.DistanceKm(a, place) <= PatrolOrSpread(place)))
        .OrderBy(a => Theatre.DistanceKm(a, place)).ThenBy(a => a).ToList();

    /// <summary>On a small map a spread takes in at most a third of the way between the two ports.</summary>
    double PatrolOrSpread(int place) => Math.Min(Tuning.SubmarineSpreadKm, Math.Max(Theatre.Areas[place].WidthKm * 1.5, Theatre.DistanceKm(Theatre.AttackerPort, Theatre.DefenderPort) / 3));

    /// <summary>The reserve guards its own waters: it meets enemy ships seen near its port at even odds or better, and
    /// waits in port otherwise.</summary>
    void ReserveOrders(List<Unit> reserve)
    {
        int near = Quarry(Neighbour, reserve, Theatre.AttackerPort, PatrolKm(Theatre.AttackerPort, Theatre.DefenderPort), 1);
        foreach (var u in reserve) Send(u, near >= 0 ? near : Theatre.AttackerPort);
    }

    // ---------- Jobs ----------

    /// <summary>
    /// Gives each ship its job: the carriers' screens, the landing force's escorts, then the reserve. What is left is the
    /// main force, which also hunts and raids. If that is too few ships to fight alone, they wait with the carriers, whose
    /// group is then the main force. A commander short of time commits the reserve.
    /// </summary>
    void GiveJobs(List<Unit> fleet, WarConcept concept)
    {
        foreach (var u in jobs.Keys.Where(u => u.Sunk || u.Retired).ToList()) jobs.Remove(u);
        foreach (var u in fleet) if (!jobs.ContainsKey(u)) jobs[u] = JobOf(u);
        int carriers = fleet.Count(u => u.Item.IsCarrier), able = fleet.Count(EscortType);
        int landing = WarPlan == Plan.Land && Neighbour.Afloat.Any(u => u.Item.IsLanding) ? Math.Min(Tuning.MaxEscorts, able / Tuning.WarshipsPerEscort) : 0;
        int screen = carriers > 0 ? Math.Min(able - landing, carriers * concept.Screen)
            : fleet.Any(u => u.Item.IsSupply) ? Math.Min(Tuning.MaxEscorts, able / Tuning.WarshipsPerEscort) : 0;
        if (carriers > 0)
        {
            // Ships to hunt and raid are kept back before the screen is full, and for a landing a force for the beach, as
            // long as half the escorts stay with the carriers.
            int keep = Math.Max(concept.HuntShips, WarPlan == Plan.Land ? Tuning.ReinforceShips : 0);
            screen = Math.Min(screen, Math.Max((able - landing + 1) / 2, able - landing - keep));
        }
        TellOff(fleet, FleetJob.Support, screen);
        TellOff(fleet, FleetJob.Landing, landing);

        if (Urgency > Tuning.CommitReserveAt)
        {
            foreach (var u in fleet.Where(u => jobs[u] == FleetJob.Reserve)) jobs[u] = JobOf(u);
            return;
        }
        var pool = fleet.Where(u => jobs[u] is FleetJob.Main or FleetJob.Boats or FleetJob.Reserve).ToList();
        double want = concept.ReserveShips * pool.Sum(u => u.HitPoints), have = pool.Where(u => jobs[u] == FleetJob.Reserve).Sum(u => u.HitPoints);
        // The reserve takes its share of the fleet's air defence, and otherwise the ships with the fewest missiles against
        // ships.
        double airWanted = concept.ReserveShips * pool.Sum(u => u.Item.LoadOf(WeaponClass.AntiAir)), air = pool.Where(u => jobs[u] == FleetJob.Reserve).Sum(u => u.Item.LoadOf(WeaponClass.AntiAir));
        var free = pool.Where(u => jobs[u] != FleetJob.Reserve && u.Zone == Theatre.AttackerPort && !InOperation(u) && !hunters.ContainsKey(u)).ToList();
        // Whole task groups stay back together, as long as they fit the share.
        if (Scenario.TaskGroups)
        {
            foreach (var g in free.Where(u => u.TaskGroup != null).GroupBy(u => u.TaskGroup).OrderBy(g => g.Sum(u => u.Item.LoadOf(WeaponClass.AntiShip)) / (double)g.Count()).ThenBy(g => g.Key.Id).ToList())
            {
                double hp = g.Sum(u => u.HitPoints);
                // A group part of which is out, or on another job, is not split further.
                if (have + hp > want || pool.Any(u => u.TaskGroup == g.Key && !g.Contains(u) && jobs[u] != FleetJob.Reserve)) continue;
                foreach (var u in g)
                {
                    jobs[u] = FleetJob.Reserve;
                    LeaveGroup(u);
                }
                have += hp;
            }
            return;
        }
        while (true)
        {
            var next = free.Where(u => have + u.HitPoints <= want && (u.Item.LoadOf(WeaponClass.AntiAir) == 0 || air + u.Item.LoadOf(WeaponClass.AntiAir) <= airWanted))
                .OrderByDescending(u => u.Item.LoadOf(WeaponClass.AntiAir)).ThenBy(u => u.Item.LoadOf(WeaponClass.AntiShip)).ThenBy(u => u.Id).FirstOrDefault();
            if (next == null) break;
            free.Remove(next);
            jobs[next] = FleetJob.Reserve;
            LeaveGroup(next);
            have += next.HitPoints;
            air += next.Item.LoadOf(WeaponClass.AntiAir);
        }
    }

    /// <summary>Tells off warships in port as escorts for a job until it has enough: a third of them the best armed
    /// against aircraft, the rest the best against submarines, as in a carrier group of 2 and 4. A job that needs fewer
    /// gives those in port back.</summary>
    void TellOff(List<Unit> fleet, FleetJob job, int wanted)
    {
        var escorts = fleet.Where(u => EscortType(u) && jobs[u] == job).ToList();
        foreach (var u in escorts.Where(u => wanted == 0 || u.Zone == Theatre.AttackerPort).OrderByDescending(u => u.Id)
                     .Take(Math.Max(0, escorts.Count - wanted)).ToList())
        {
            jobs[u] = FleetJob.Main;
            escorts.Remove(u);
        }
        int need = wanted - escorts.Count;
        if (need <= 0) return;
        var free = fleet.Where(u => EscortType(u) && (jobs[u] is FleetJob.Main or FleetJob.Reserve) && u.Zone == Theatre.AttackerPort
                                    && CanSail(u) && Fit(u) && !InOperation(u) && !hunters.ContainsKey(u)).ToList();
        if (Scenario.TaskGroups)
        {
            // Carriers keep the escorts of their own task groups. Otherwise whole groups go, the smallest that is enough.
            bool WithCharge(Unit u) => u.TaskGroup != null && fleet.Any(v => v.TaskGroup == u.TaskGroup && (v.Item.IsCarrier || v.Item.IsSupply) && job == FleetJob.Support);
            foreach (var g in free.GroupBy(u => u.TaskGroup).OrderByDescending(g => g.Any(WithCharge)).ThenByDescending(g => g.Count() <= need)
                         .ThenBy(g => Math.Abs(g.Count() - need)).ThenBy(g => g.Key?.Id ?? int.MaxValue).ToList())
                foreach (var u in g)
                {
                    if (need <= 0) return;
                    jobs[u] = job;
                    LeaveGroup(u);
                    need--;
                }
            return;
        }
        var chosen = free.OrderByDescending(u => u.Item.LoadOf(WeaponClass.AntiAir)).ThenBy(u => u.Id).Take((need + 2) / 3).ToList();
        chosen.AddRange(free.Except(chosen).OrderByDescending(u => u.Item.Scores.AntiSub).ThenBy(u => u.Id).Take(need - chosen.Count).ToList());
        foreach (var u in chosen)
        {
            jobs[u] = job;
            LeaveGroup(u);
        }
    }

    // ---------- Submarines and hunting them ----------

    /// <summary>
    /// The attacker's submarines. A damaged or empty one goes home. The concept's reserve bars the way to its own port, and
    /// its share goes ahead of the carriers. The rest spread over the areas round the goal and the defender's waters, one
    /// to an area, keeping out of the one their own surface ships fight in, where each would be a danger to the other. One
    /// within Tuning.LikelyKm of a ship lately seen goes for it.
    /// </summary>
    void SubmarineOrders(WarConcept concept)
    {
        SubmarinesHome(Neighbour, Theatre.AttackerPort);
        foreach (var u in subAreas.Keys.Where(u => u.Sunk || u.Retired).ToList()) subAreas.Remove(u);
        var subs = Neighbour.Afloat.Where(u => u.Item.IsSubmarine && CanSail(u) && FightingFit(Neighbour, u)).OrderBy(u => u.Id).ToList();
        if (subs.Count == 0) return;
        int own = AttackPhase is WarPhase.Advance or WarPhase.Hold ? goalArea : -1, waters = Theatre.DefenderWaters;

        // Those with the carriers: the area between them and the goal.
        int withCarriers = carrierArea < 0 || AttackPhase is WarPhase.Find or WarPhase.Withdraw ? 0
            : Math.Min(subs.Count / 2, concept.CarrierSubs * Neighbour.Afloat.Count(u => u.Item.IsCarrier));
        if (withCarriers > 0)
        {
            int ahead = Theatre.Towards(carrierArea, goalArea);
            if (ahead == own) ahead = carrierArea;
            foreach (var sub in subs.Take(withCarriers)) { subAreas.Remove(sub); Send(sub, ahead); }
            subs = subs.Skip(withCarriers).ToList();
        }

        // The barrier before its own port.
        var barrier = BarrierBefore(Theatre.AttackerPort, Theatre.DefenderPort);
        int back = barrier.Count == 0 || Urgency > Tuning.CommitReserveAt ? 0 : (int)Math.Round(concept.ReserveSubs * subs.Count);
        for (int i = 0; i < back; i++) { subAreas.Remove(subs[i]); Send(subs[i], barrier[i % barrier.Count]); }
        subs = subs.Skip(back).ToList();

        var areas = new[] { PlanArea, waters }.Where(a => !Theatre.IsPort(a)).Concat(SpreadRound(PlanArea)).Concat(SpreadRound(waters)).Distinct().Where(a => a != own).ToList();
        if (areas.Count == 0) areas.Add(waters);
        foreach (var sub in subs)
            if (!subAreas.TryGetValue(sub, out int area) || !areas.Contains(area))
                subAreas[sub] = areas.OrderBy(a => subAreas.Count(x => x.Key != sub && x.Value == a)).First();

        var prey = ContactsOf(Neighbour).Where(c => c.Unit.Item.IsSurface && areas.Contains(c.Zone) && MayAttack(Neighbour, c.Zone))
            .OrderByDescending(c => c.Unit.Item.Price).ThenBy(c => c.Unit.Id).Select(c => c.Zone).Distinct().ToList();
        var chasing = new HashSet<Unit>();
        foreach (int zone in prey)
        {
            // One already there does, before another is sent.
            var near = subs.Where(u => !chasing.Contains(u) && (u.Zone == zone || Theatre.DistanceKm(u.Zone, zone) <= Tuning.LikelyKm))
                .OrderBy(u => u.Zone == zone ? 0 : 1).ThenBy(u => u.Id).FirstOrDefault();
            if (near == null) continue;
            chasing.Add(near);
            Send(near, zone);
        }
        foreach (var sub in subs.Where(u => !chasing.Contains(u))) Send(sub, subAreas[sub]);
    }

    /// <summary>
    /// Sends a group of a side's ships after each enemy submarine lately found near them, up to Tuning.HuntsAtOnce: those
    /// with anti-submarine weapons left, the best hunters first. A hunt ends when the trail is cold, the submarine is sunk
    /// or the hunters are unfit. No group goes where it expects heavy loss.
    /// </summary>
    void Hunt(Side side, List<Unit> ships, int size)
    {
        var trail = ContactsOf(side).Where(c => c.Unit.Item.IsSubmarine && Theatre.IsSea(c.Zone) && c.Zone != HomePort(Enemy(side))
                                                && WarMinute - c.Minute <= Tuning.HuntHours * 60).ToDictionary(c => c.Unit, c => c);
        foreach (var u in hunters.Keys.Where(u => side.Units.Contains(u)).ToList())
            if (!trail.ContainsKey(hunters[u]) || !ships.Contains(u))
            {
                hunters.Remove(u);
                LeaveGroup(u);
            }
        foreach (var c in trail.Values.OrderByDescending(c => c.Minute).ThenBy(c => c.Unit.Id))
        {
            var group = ships.Where(u => hunters.TryGetValue(u, out var sub) && sub == c.Unit).ToList();
            if (group.Count == 0)
            {
                if (ships.Where(hunters.ContainsKey).Select(u => hunters[u]).Distinct().Count() >= Tuning.HuntsAtOnce) continue;
                group = ships.Where(u => !hunters.ContainsKey(u) && u.RoundsOf(WeaponClass.AntiSub) > 0 && KmTo(u, c.X, c.Y) <= Tuning.HuntKm)
                    .OrderByDescending(Hunting).ThenBy(u => u.Id).Take(size).ToList();
                if (group.Count == 0 || Assess(side, c.Zone, group).LossShare > 2 * Tuning.StandOffLoss) continue;
                foreach (var u in group)
                {
                    hunters[u] = c.Unit;
                    LeaveGroup(u);
                }
            }
            foreach (var u in group)
            {
                u.Destination = u.Station = c.Zone;
                (u.GoX, u.GoY) = (c.X, c.Y);
            }
        }
        FormUp(side, ships.Where(hunters.ContainsKey), "Hunting group");
    }

    // ---------- Landing ----------

    /// <summary>
    /// Whether the landing ships should sail, or sail on: the main force is in place, and the staff expect to control the
    /// landing area alone, as a landing needs. Ships on their way are called back only if the danger is clearly greater
    /// than that. A commander short of time takes more of a chance.
    /// </summary>
    bool LandingClear(bool underWay)
    {
        if (retreating || gathering || AttackPhase is not (WarPhase.Advance or WarPhase.Hold)) return false;
        if (underWay ? Rough : (Rough || ForecastRough(24))) return false;
        var force = Neighbour.Afloat.Where(u => u.Item.IsSurface && !u.Item.IsLanding && CanSail(u) && FightingFit(Neighbour, u) && !InOperation(u)
                                                && JobNow(u) is FleetJob.Main or FleetJob.Boats or FleetJob.Support).ToList();
        var main = force.Where(u => JobNow(u) != FleetJob.Support && !hunters.ContainsKey(u)).ToList();
        // The force must have arrived. One that has left the beach after a ship it has seen still covers the landing.
        if (force.Count == 0 || !underWay && AttackPhase != WarPhase.Hold && !Arrived(main, force)) return false;
        var there = Assess(Neighbour, LandingArea, force);
        return there.Ours >= DamageToControl(there.TheirHull)
               && there.Theirs < DamageToControl(there.OurHull) * (1 + Tuning.LandingChance * Urgency) * (underWay ? 2 : 1);
    }

    // ---------- The defender ----------

    /// <summary>Whether the computer defender's ships are out to meet the enemy, and the war minute it last had a reason
    /// to be.</summary>
    bool intercepting;
    int threatMinute;
    /// <summary>The ships out on the defender's present sortie.</summary>
    readonly HashSet<Unit> sortieOut = new HashSet<Unit>();
    /// <summary>The war minute the present sortie's likely losses were last counted to, or -1.</summary>
    int sortieMinute = -1;

    /// <summary>The escorts of a force that stay with its carriers, the best armed against aircraft first. Enough ships are
    /// left to hunt and to sortie, as long as half stay.</summary>
    List<Unit> ScreenOf(List<Unit> force, WarConcept concept)
    {
        int carriers = force.Count(u => u.Item.IsCarrier);
        if (carriers == 0) return new List<Unit>();
        // With task groups, a carrier's screen is its own group.
        if (Scenario.TaskGroups) return force.Where(u => EscortType(u) && u.TaskGroup != null && force.Any(c => c.Item.IsCarrier && c.TaskGroup == u.TaskGroup)).ToList();
        var able = force.Where(EscortType).OrderByDescending(u => u.Item.LoadOf(WeaponClass.AntiAir)).ThenBy(u => u.Id).ToList();
        return able.Take(Math.Min(carriers * concept.Screen, Math.Max((able.Count + 1) / 2, able.Count - concept.HuntShips))).ToList();
    }

    /// <summary>
    /// Where each of the computer defender's ships and submarines waits, by its concept's stance and the odds there now. A
    /// fleet that would be beaten where it stands falls back: from the objective to home waters, and from there to port.
    /// Submarines have an area each, as far as there are areas. In peace, ships wait in home waters and submarines round the
    /// objective.
    /// </summary>
    internal Dictionary<Unit, int> DefenderStations(List<Unit> units)
    {
        var at = new Dictionary<Unit, int>();
        var concept = ConceptOf(Player);
        int home = Theatre.DefenderWaters, objective = Theatre.Objective;
        var ships = units.Where(u => u.Item.IsSurface).ToList();
        var subs = units.Where(u => u.Item.IsSubmarine).OrderBy(u => u.Id).ToList();
        if (!AtWar)
        {
            foreach (var u in ships) at[u] = home;
            Spread(subs, SpreadRound(objective));
            return at;
        }
        var fighting = ships.Where(u => u.Item.IsWarship && !u.Item.IsCarrier).ToList();
        bool Stands(int area)
        {
            var e = Assess(Player, area, fighting);
            return e.Odds >= concept.WithdrawOdds || e.LossShare <= Tuning.StandOffLoss;
        }
        int station = concept.Stance == Stance.Forward && Stands(objective) ? objective : Stands(home) ? home : Theatre.DefenderPort;
        foreach (var u in ships) at[u] = station;
        var carriers = ships.Where(u => u.Item.IsCarrier).ToList();
        if (carriers.Count > 0)
        {
            int stand = CarrierArea(Player, carriers, objective);
            foreach (var u in carriers.Concat(ScreenOf(ships, concept)).Concat(ships.Where(u => u.Item.IsSupply))) at[u] = stand;
        }
        int forward = (int)Math.Round(concept.ForwardSubs * subs.Count);
        Spread(subs.Take(forward).ToList(), BarrierBefore(Theatre.AttackerPort, Theatre.DefenderPort));
        bool barrier = concept.Stance is Stance.Bastion or Stance.Barrier;
        Spread(subs.Skip(forward).ToList(), barrier ? BarrierBefore(Theatre.DefenderPort, Theatre.AttackerPort) : SpreadRound(objective));
        return at;

        // One to an area, the first areas first, and none where the surface ships are if there is another.
        void Spread(List<Unit> boats, List<int> areas)
        {
            var apart = areas.Where(a => !AtWar || !ships.Any(s => at.TryGetValue(s, out int z) && z == a)).ToList();
            if (apart.Count == 0) apart = areas.Count > 0 ? areas : new List<int> { objective };
            for (int i = 0; i < boats.Count; i++) at[boats[i]] = apart[i % apart.Count];
        }
    }

    /// <summary>
    /// The computer defender's orders, every hour of war:
    /// <list type="bullet">
    /// <item>Damaged and empty ships and submarines go home.</item>
    /// <item>It sails against the first of these it has lately seen: landing ships out of port and nearer its shores than
    /// the enemy's port is; enemy warships in its waters or near the objective; a blockade.</item>
    /// <item>It goes only at the odds its concept asks: less against a landing and as a blockade nears its end, and
    /// whatever the odds once landing ships are off its shores. Half its ships go if they are enough.</item>
    /// <item>If the odds turn bad, the ships are called back. With nothing to meet for Tuning.DefenderGiveUpHours, all go
    /// back to their stations. The stations are worked out again every Tuning.ReviewHours, and as soon as a threat appears
    /// that the ships will not meet, so the fleet falls back from one it cannot face.</item>
    /// <item>The nearest submarines go for the enemy at any odds, each to an area of its own beside the one the ships fight in:
    /// Tuning.SubmarinesPerThreat of them, or half against a landing, into its path. The rest keep their stations. Ships at
    /// their stations hunt submarines. Carriers and their screens stay out of it.</item>
    /// </list>
    /// </summary>
    void DefenderOrders()
    {
        var concept = ConceptOf(Player);
        Organise(Player);
        SubmarinesHome(Player, Theatre.DefenderPort);
        var ours = Player.Afloat.Where(u => (u.Item.IsWarship || u.Item.IsSubmarine) && CanSail(u) && u.PatrolZone == 0).ToList();
        var fit = ours.Where(u => FightingFit(Player, u)).ToList();
        var hurt = ours.Where(u => u.Item.IsWarship && !fit.Contains(u)).ToList();
        if (Spectate) defender.Home(this, hurt);
        else
            foreach (var u in hurt)
            {
                Send(u, Theatre.DefenderPort);
                LeaveGroup(u);
            }
        // Ships and submarines mended or rearmed go back to their stations.
        mending.RemoveWhere(u => u.Sunk || u.Retired);
        bool back = mending.Overlaps(fit);
        mending.ExceptWith(fit);
        mending.UnionWith(ours.Except(fit));
        if (!intercepting && (back || WarMinute - stationMinute >= Tuning.ReviewHours * 60)) Restation();
        // Computer defender sweeps known enemy minefields after Restation so MCM orders are never overwritten.
        if (!Rough)
        {
            var knownEnemyFields = FieldsOf(Neighbour).Where(f => f.Known && f.LaneMines > 0.5 && f.Sectors.Count > 0).ToList();
            if (knownEnemyFields.Count > 0)
            {
                var defSweepers = Player.Afloat.Where(u => u.Item.IsSweeper && CanSail(u) && FightingFit(Player, u) && u.PatrolZone == 0).ToList();
                if (defSweepers.Count > 0)
                {
                    var priorityField = knownEnemyFields.OrderBy(f => Theatre.Steps(Theatre.DefenderPort, f.Sectors[0])).First();
                    var (cx, cy) = Centre(priorityField);
                    int targetArea = Theatre.AreaAt(cx, cy);
                    foreach (var sw in defSweepers)
                    {
                        sw.Destination = targetArea;
                        (sw.GoX, sw.GoY) = (cx, cy);
                    }
                }
            }
        }
        var screen = ScreenOf(fit, concept);
        var ships = fit.Where(u => u.Item.IsWarship && !u.Item.IsCarrier && !screen.Contains(u)).ToList();
        var subs = fit.Where(u => u.Item.IsSubmarine).ToList();

        int[] shores = { Theatre.Objective, Theatre.DefenderWaters };
        double ToShore(int zone) => shores.Min(s => Theatre.DistanceKm(zone, s));
        bool Off(int zone, int place) => zone == place || Theatre.DistanceKm(zone, place) <= PatrolKm(place, Theatre.AttackerPort);
        bool OffShore(int zone) => shores.Contains(zone);
        var seen = ContactsOf(Player).Where(c => c.Unit.Item.IsSurface && Theatre.IsSea(c.Zone) && !Theatre.IsPort(c.Zone)).ToList();
        var landing = seen.Where(c => c.Unit.Item.IsLanding && (OffShore(c.Zone) || ToShore(c.Zone) < ToShore(Theatre.AttackerPort)))
            .OrderBy(c => ToShore(c.Zone)).ThenByDescending(c => c.Minute).ThenBy(c => c.Unit.Id).FirstOrDefault();
        var intruder = seen.Where(c => c.Unit.Item.IsWarship && (Off(c.Zone, Theatre.DefenderPort) || shores.Any(s => Off(c.Zone, s))))
            .OrderBy(c => ToShore(c.Zone)).ThenBy(c => c.Unit.Id).FirstOrDefault();
        bool blockaded = WarPlan == Plan.Blockade && Controls.GetValueOrDefault(Theatre.Objective) == Control.Neighbour;

        var threat = landing ?? intruder;
        if (threat == null && !blockaded)
        {
            threatened = false;
            if (intercepting && WarMinute - threatMinute >= Tuning.DefenderGiveUpHours * 60) StandDown();
            // Watched, the ships sail only on standing orders, and the game's AI hunts what it finds.
            if (!intercepting) HuntFromStations(Spectate ? new List<Unit>() : ships, concept);
            FormDefender();
            return;
        }
        threatMinute = WarMinute;
        var (x, y) = threat != null ? (threat.X, threat.Y) : Theatre.Middle(Theatre.Objective);
        int zone = threat?.Zone ?? Theatre.Objective;
        // Landing ships make for the nearer shore, as far as anyone can tell. Submarines wait in their path, and so do ships
        // that would otherwise cross to the enemy's side.
        var (px, py) = (x, y);
        if (landing != null)
        {
            var (sx, sy) = Theatre.Middle(shores.OrderBy(s => Theatre.DistanceKm(zone, s)).First());
            (px, py) = Theatre.Berths((x + sx) / 2, (y + sy) / 2, 1).DefaultIfEmpty((x, y)).First();
            if (!shores.Any(s => Off(zone, s)))
            {
                (x, y) = (px, py);
                zone = Theatre.AreaAt(x, y);
            }
        }

        double asked = intercepting ? concept.WithdrawOdds : concept.AdvanceOdds;
        if (landing != null) asked *= OffShore(landing.Zone) ? 0 : Tuning.LandingOddsShare;
        else if (intruder == null) asked *= Math.Max(0, 1 - (double)BlockadeDays / Tuning.BlockadeDaysToWin);
        if (intercepting) ships = ships.Where(sortieOut.Contains).ToList();
        ships = ships.OrderBy(u => KmTo(u, x, y)).ThenBy(u => u.Id).ToList();
        var fight = Assess(Player, zone, ships);
        bool go = ships.Count > 0 && fight.Odds >= asked;
        if (go && !intercepting && ships.Count >= 2 * Tuning.ReinforceShips)
        {
            var half = ships.Take((ships.Count + 1) / 2).ToList();
            if (Assess(Player, zone, half).Odds >= 2 * Math.Max(asked, 0.5)) ships = half;
        }
        if (go)
        {
            if (!intercepting)
                Say(landing != null ? View($"Your ships sail to meet {AttackerName(false)}'s landing ships.", $"{DefenderName}'s ships sail to meet your landing ships.")
                    : intruder != null ? View($"Your ships sail to meet {AttackerName(false)}'s fleet.", $"{DefenderName}'s ships sail to meet your fleet.")
                    : View("Your ships sail to break the blockade.", $"{DefenderName}'s ships sail to break your blockade."), LogKind.War, zone);
            intercepting = true;
            sortieOut.Clear();
            sortieOut.UnionWith(ships);
            foreach (var u in ships) hunters.Remove(u);
            int since = sortieMinute < 0 ? 0 : Math.Min(60, WarMinute - sortieMinute);
            sortieMinute = WarMinute;
            Follow(Player, ships, true, threat != null ? fight.LossOver(since / (double)Tuning.MinutesPerDay) : 0);
            if (Spectate) defender.Sortie(this, ships, x, y);
            else
            {
                // Each ship stops short of a known enemy field on its way that is too thick to cross.
                foreach (var u in ships)
                {
                    int stop = ShortOfMines(Player, u.Zone, zone);
                    if (stop == zone) Station(u, zone, x, y);
                    else Station(u, stop);
                }
                FormUp(Player, ships, "Sortie");
            }
        }
        else if (intercepting) StandDown();
        // A threat the ships will not meet: they may have to fall back from it.
        else if (!threatened) Restation();
        threatened = true;

        int wanted = landing != null ? (int)Math.Ceiling(Tuning.SubmarinesPerLanding * subs.Count) : Tuning.SubmarinesPerThreat;
        var sent = subs.OrderBy(u => subsOut.Contains(u) ? 0 : 1).ThenBy(u => KmTo(u, px, py)).ThenBy(u => u.Id).Take(wanted).ToList();
        if (sent.Count == 0) return;
        int at = Theatre.AreaAt(px, py);
        // The area itself if no ships go there, then those round it, the nearest the enemy's port first: its way out.
        var areas = Theatre.SeaAreas.Where(a => !Theatre.IsPort(a) && (a == at || Theatre.Areas[at].Links.Contains(a)) && !(go && a == zone))
            .OrderBy(a => a == at ? 0 : 1).ThenBy(a => Theatre.DistanceKm(a, Theatre.AttackerPort)).ThenBy(a => a).ToList();
        if (areas.Count == 0) areas.Add(at);
        subsOut.UnionWith(sent);
        for (int i = 0; i < sent.Count; i++)
        {
            int area = areas[i % areas.Count];
            var (sx, sy) = area == at ? (px, py) : Theatre.Middle(area);
            if (Spectate) defender.Sortie(this, new List<Unit> { sent[i] }, sx, sy);
            else Station(sent[i], area, sx, sy);
        }
    }

    /// <summary>The computer defender's ships at their stations sail in their task groups, as those on a sortie do.</summary>
    void FormDefender()
    {
        if (!Scenario.TaskGroups || Spectate) return;
        FormUp(Player, Player.Afloat.Where(u => u.Item.IsSurface && CanSail(u) && u.PatrolZone == 0 && !hunters.ContainsKey(u) && !sortieOut.Contains(u)).ToList(), "Patrol group");
        SpreadGroups(Player);
    }

    /// <summary>The defender's ships and submarines gone home to be mended or rearmed.</summary>
    readonly HashSet<Unit> mending = new HashSet<Unit>();

    /// <summary>The defender's submarines that have left their stations for a threat.</summary>
    readonly HashSet<Unit> subsOut = new HashSet<Unit>();

    /// <summary>Whether a threat is in sight, and the war minute the stations were last worked out.</summary>
    bool threatened;
    int stationMinute = -1;

    /// <summary>Works out the defender's stations again, and sends there the ships and submarines with nothing else to do.</summary>
    void Restation()
    {
        stationMinute = WarMinute;
        defender.Deploy(this);
    }

    /// <summary>Whether a ship is hunting a submarine.</summary>
    internal bool IsHunting(Unit u) => hunters.ContainsKey(u);

    /// <summary>Whether the commanders act on news that came between their hourly orders.</summary>
    bool news;

    /// <summary>
    /// News from the tactical view, between its steps: where each side run by the computer now tracks enemy ships and
    /// submarines, or that its own were hit. Its commanders give orders at once, as they do each hour. Returns the
    /// computer's units in the tactical view whose orders changed, as TacticalStep does.
    /// </summary>
    public List<Unit> TacticalReact(IEnumerable<(bool computer, int id, double x, double y)> tracks)
    {
        if (played == null || Phase != Phase.War) return new List<Unit>();
        var byId = played.Where(u => !u.Sunk).ToDictionary(u => u.Id);
        foreach (var (computer, id, x, y) in tracks)
        {
            var viewer = computer ? Computer : Human;
            if (!byId.TryGetValue(id, out var u) || viewer.Units.Contains(u)) continue;
            Spot(viewer, new[] { u });
            var c = contacts[viewer][u];
            (c.X, c.Y, c.Zone) = (x, y, Theatre.AreaAt(x, y));
        }
        var ours = played.Where(u => Computer.Units.Contains(u) && (u.Item.IsSurface || u.Item.IsSubmarine)).ToList();
        var before = ours.ToDictionary(u => u, u => (u.Destination, u.GoX, u.GoY, u.FleetKnots, u.Group));
        news = true;
        try
        {
            if (!PlayAttacker)
            {
                AttackerOrders();
                LandingOrders();
            }
            if (ComputerDefends) DefenderOrders();
        }
        finally { news = false; }
        return ours.Where(u =>
        {
            var (d, x, y, knots, group) = before[u];
            return u.Destination != d || !Same(u.GoX, x) || !Same(u.GoY, y) || !Same(u.FleetKnots, knots) || u.Group != group;
        }).ToList();
    }

    /// <summary>
    /// Whether a ship of the computer's should sail as fast as it can: to meet a threat, to reach a submarine's last known
    /// place, or to get away from enemy ships near it on its way home. Close to a submarine it slows down, to hear.
    /// </summary>
    internal bool Hurries(Unit u)
    {
        if (Phase != Phase.War || !u.Item.IsSurface) return false;
        var side = SideOf(u);
        if (hunters.TryGetValue(u, out var sub)) return ContactOn(side, sub) is Contact c && KmTo(u, c.X, c.Y) > Tuning.HuntSlowKm;
        if (sortieOut.Contains(u)) return true;
        return u.Destination == HomePort(side) && u.Zone != u.Destination
               && ContactsOf(side).Any(c => c.Unit.Item.IsWarship && KmTo(u, c.X, c.Y) <= Tuning.HurryHomeKm);
    }

    /// <summary>Whether a ship or submarine of the defender's has orders that its station does not override: it hunts a
    /// submarine, is out to meet a threat, or is gone home to be mended or rearmed.</summary>
    internal bool IsAway(Unit u) => hunters.ContainsKey(u) || subsOut.Contains(u) || sortieOut.Contains(u) || mending.Contains(u);

    /// <summary>Ships at their stations go after submarines found near them, and go back once the hunt is over.</summary>
    void HuntFromStations(List<Unit> ships, WarConcept concept)
    {
        var before = ships.Where(hunters.ContainsKey).ToList();
        Hunt(Player, ships, concept.HuntShips);
        bool done = before.Any(u => !hunters.ContainsKey(u));
        bool quiet = subsOut.Count > 0 && WarMinute - threatMinute >= Tuning.DefenderGiveUpHours * 60;
        if (quiet) subsOut.Clear();
        if (done || quiet) Restation();
    }

    /// <summary>The defender's ships go back to their stations.</summary>
    void StandDown()
    {
        intercepting = false;
        Follow(Player, sortieOut, false, 0);
        sortieMinute = -1;
        sortieOut.Clear();
        subsOut.Clear();
        foreach (var u in Player.Afloat.Where(u => !hunters.ContainsKey(u))) LeaveGroup(u);
        Restation();
        Say(View("Your ships go back to their stations.", $"{DefenderName}'s ships go back to their stations."), LogKind.War);
    }
}
