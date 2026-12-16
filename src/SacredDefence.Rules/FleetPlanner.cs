using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The computer's fleet planner, for its starting navy and its monthly buying alike. Each step it buys what adds most to
/// the fleet's worth for what it takes: its doctrine's roles and the needs its forces create, together (see
/// Campaign.Worth). A carrier is weighed with its air wing and escorts, as one purchase. Price decides only between
/// classes that do the same job.
/// <list type="bullet">
/// <item>A starting navy spends a lump sum, at each class's start price. It stops when nothing it can afford adds
/// worth.</item>
/// <item>Monthly buying chooses one purchase to save for, at new prices, from classes in production that it could run,
/// build and crew (see ComputerBuys).</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>A purchase the planner weighs: one class, or a carrier with its wing and escorts.</summary>
    sealed class Purchase
    {
        public readonly List<(Item item, int n)> Parts = new List<(Item, int)>();
        public double Cost, Running, Crew;
    }

    /// <summary>What a side holds and has on order, as the needs count it.</summary>
    Tally TallyOf(Planning p)
    {
        var t = new Tally();
        foreach (var u in p.Side.Afloat.Where(u => !u.Item.IsFixedSite)) AddTo(p, t, u.Item, 1);
        foreach (var o in p.Side.Orders) AddTo(p, t, o.Item, 1);
        // Mines in store and in the water count as the fields they make.
        t.Minefields += (p.Side.MinesInStock + FieldsOf(p.Side).Sum(f => f.Mines)) / (double)Tuning.MinesPerField;
        return t;
    }

    Purchase Single(Planning p, Item i, int n) =>
        new Purchase { Parts = { (i, n) }, Cost = p.Cost(i) * n, Running = p.Running(i) * n, Crew = i.Crew * n };

    static void AddPart(Planning p, Purchase buy, Item i, int n)
    {
        if (i == null || n <= 0) return;
        buy.Parts.Add((i, n));
        buy.Cost += p.Cost(i) * n;
        buy.Running += p.Running(i) * n;
        buy.Crew += i.Crew * n;
    }

    /// <summary>A carrier's air wing, by the sourced mix for its deck: each place filled by the class that does that job
    /// best for its cost. A place no class can fill is left empty.</summary>
    void AddWing(Planning p, Purchase buy, Item carrier, List<Item> buyable, double scouting)
    {
        foreach (var (slot, mix) in WingSlots.Select(kv => (kv.Key, kv.Value)))
        {
            double share = carrier.DeckRank == 2 ? mix.catapult : carrier.DeckRank == 1 ? mix.shortDeck : mix.helicopter;
            int n = (int)Math.Round(share * carrier.AirWing);
            Func<Item, double> job = slot switch
            {
                "wing fighters" => i => i.Scores.AntiAir,
                "wing attack" => i => i.Scores.AntiSurface * p.Reach(i, scouting),
                "wing early warning" => i => i.Scores.Scout,
                "wing short take-off" => i => i.Scores.AntiAir + i.Scores.AntiSurface,
                _ => i => i.Scores.AntiSub,
            };
            AddPart(p, buy, buyable.Where(i => SlotOf(i) == slot && i.FitsDeck(carrier) && job(i) > 0)
                .OrderByDescending(i => job(i) / Math.Max(1e-9, p.Burden(i))).ThenBy(i => i.Key).FirstOrDefault(), n);
        }
    }

    /// <summary>Whether a class can do a formation place's job at all, by its kind, weapons and sensors. An anti-submarine
    /// helicopter needs a sonar or sonobuoys; an anti-submarine escort needs anti-submarine weapons and a sonar.</summary>
    static bool CanDo(Item i, Job j) => j switch
    {
        Job.Carrier => i.IsCarrier,
        Job.AirDefenceEscort => IsGroupWarship(i) && i.LoadOf(WeaponClass.AntiAir) > 0 && i.EscortCover > 0,
        Job.AntiSubEscort => IsGroupWarship(i) && i.LoadOf(WeaponClass.AntiSub) > 0 && (i.SonarKm > 0 || i.SonarActiveKm > 0 || i.SonarPassiveKm > 0),
        Job.Escort => IsGroupWarship(i),
        Job.StrikeShip => i.IsWarship && !i.IsCarrier && i.Kind != "boat" && i.LoadOf(WeaponClass.AntiShip) > 0,
        Job.AttackSubmarine or Job.CoastalSubmarine => i.IsSubmarine,
        Job.MissileBoat => i.Kind == "boat" && (i.LoadOf(WeaponClass.AntiShip) > 0 || i.Torpedo.Rounds > 0),
        Job.StrikeAircraft => i.Kind == "strike" && !i.CarrierCapable && i.LoadOf(WeaponClass.AntiShip) > 0,
        Job.Fighter => i.Kind == "fighter" && i.LoadOf(WeaponClass.AntiAir) > 0,
        Job.PatrolAircraft => i.Kind == "patrol" && !i.CarrierCapable && i.SurfaceRadarKm > 0,
        Job.Reconnaissance => i.Kind == "patrol" && !i.CarrierCapable && i.Scores.Scout > 0,
        Job.EarlyWarning => i.Kind == "aew",
        Job.AntiSubHelicopter => i.Kind == "helicopter" && i.LoadOf(WeaponClass.AntiSub) > 0 && (i.SonarKm > 0 || i.SonobuoyKm > 0),
        Job.Minesweeper => i.IsSweeper,
        Job.Minefield => i.IsMinefield,
        Job.Supply => i.IsSupply,
        Job.Landing => i.IsLanding && i.Troops > 0,
        Job.ShoreMissile => i.IsBattery && i.AntiShipMissile.Rounds > 0,
        Job.CoastalGun => i.IsBattery && i.AntiShipMissile.Rounds == 0 && i.Gun.Power > 0,
        Job.SamSite => i.IsSamSite,
        _ => false,
    };

    /// <summary>How well one unit of a class does a place's job, by the measures the roles use (RoleValue). 0 for a class
    /// that cannot do it.</summary>
    double JobScore(Planning p, Item i, Job j, double scouting)
    {
        if (!CanDo(i, j)) return 0;
        double ready = p.Ready(i);
        double v = j switch
        {
            Job.Carrier => i.AirWing * ready,
            Job.AirDefenceEscort => i.Scores.AntiAir * i.EscortCover * ready,
            Job.AntiSubEscort or Job.AntiSubHelicopter => i.Scores.AntiSub * ready,
            Job.Escort => EscortScore(p, i) * ready,
            Job.StrikeShip => RoleValue(p, i, Role.AntiCarrierStrike, scouting),
            Job.AttackSubmarine => RoleValue(p, i, Role.SubmarineBarrier, scouting),
            Job.CoastalSubmarine => RoleValue(p, i, Role.CoastalSubmarines, scouting),
            Job.MissileBoat => RoleValue(p, i, Role.MissileBoats, scouting),
            Job.StrikeAircraft => RoleValue(p, i, Role.LandStrike, scouting),
            Job.Fighter => i.Scores.AntiAir * ready,
            Job.PatrolAircraft => RoleValue(p, i, Role.MaritimePatrol, scouting),
            Job.Reconnaissance => i.Scores.Scout * ready * p.ScoutReach(i),
            Job.EarlyWarning => i.AirRadarKm * ready,
            // A supply ship carries about in proportion to its size.
            Job.Supply => i.Displacement * ready,
            Job.Landing => i.Troops,
            Job.ShoreMissile => RoleValue(p, i, Role.ShoreMissiles, scouting),
            Job.CoastalGun => RoleValue(p, i, Role.CoastalGuns, scouting),
            Job.SamSite => RoleValue(p, i, Role.BaseAirDefence, scouting),
            _ => ready,
        };
        return double.IsNaN(v) || double.IsInfinity(v) ? 0 : Math.Max(0, v);
    }

    /// <summary>How much cost counts against a class's score when a place is filled, from cheapest for the job to best
    /// at any price: score ÷ burden to this power. The planner weighs each formation at each grade, so a navy with money
    /// to spare buys better ships rather than more of them.</summary>
    static readonly double[] Grades = { 1, 0.5, 0 };

    /// <summary>The classes that can fill a formation place, best first at a grade (Grades).</summary>
    IEnumerable<Item> Candidates(Planning p, Job j, List<Item> buyable, double scouting, double grade = 1) =>
        buyable.Select(i => (i, score: JobScore(p, i, j, scouting))).Where(x => x.score > 0)
               .OrderByDescending(x => x.score / Math.Pow(Math.Max(1e-9, p.Burden(x.i)), grade)).ThenBy(x => x.i.Key).Select(x => x.i);

    /// <summary>A formation led by a class: its other places each filled by the best class for the job at a grade, and a
    /// carrier's air wing. Each place holds its count times share, rounded down, but the lead at least one: a navy that
    /// cannot afford the whole formation runs a smaller one. A place no class can fill is left empty.</summary>
    Purchase FormationOf(Planning p, Formation f, Item lead, List<Item> buyable, double scouting, double grade, double share = 1)
    {
        var buy = new Purchase();
        int Part(int n) => (int)Math.Floor(n * share + 1e-9);
        AddPart(p, buy, lead, Math.Max(1, Part(f.Places[0].count)));
        if (lead.IsCarrier) AddWing(p, buy, lead, buyable, scouting);
        foreach (var (job, n) in f.Places.Skip(1))
            AddPart(p, buy, Candidates(p, job, buyable, scouting, grade).FirstOrDefault(), Part(n));
        return buy;
    }

    /// <summary>
    /// What the planner weighs: the doctrine's own formations and the shared ones (NavyDoctrine.AllFormations), each at
    /// each grade. A carrier group is weighed for each carrier, since the carrier sets the whole group. A starting navy
    /// weighs whole formations, and a formation it cannot afford at the share of it that the money buys. Monthly buying
    /// weighs one place at a time, so it fills out and replaces its formations.
    /// </summary>
    List<Purchase> Options(Planning p, List<Item> buyable, double scouting, bool groups, double money)
    {
        if (p.Doctrine == null) return buyable.Select(i => Single(p, i, i.IsAircraft ? OrderSize(i) : 1)).ToList();
        var options = new List<Purchase>();
        var seen = new HashSet<string>();
        void Add(Purchase o)
        {
            if (o.Parts.Count == 0) return;
            string key = string.Join(";", o.Parts.Select(x => x.item.Key + "x" + x.n));
            if (seen.Add(key)) options.Add(o);
        }
        foreach (var f in p.Doctrine.AllFormations)
            foreach (var grade in Grades)
            {
                var all = Candidates(p, f.Places[0].job, buyable, scouting, grade);
                foreach (var lead in (f.Places[0].job == Job.Carrier ? all : all.Take(1)).ToList())
                {
                    if (!groups)
                    {
                        Add(Single(p, lead, lead.IsAircraft ? OrderSize(lead) : 1));
                        foreach (var (job, _) in f.Places.Skip(1))
                            if (Candidates(p, job, buyable, scouting, grade).FirstOrDefault() is Item best) Add(Single(p, best, best.IsAircraft ? OrderSize(best) : 1));
                        continue;
                    }
                    var whole = FormationOf(p, f, lead, buyable, scouting, grade);
                    Add(whole);
                    if (whole.Cost > money && money > 0) Add(FormationOf(p, f, lead, buyable, scouting, grade, money / whole.Cost));
                }
            }
        return options;
    }

    /// <summary>Whether a class fills any place in a doctrine's formations: only those are bought.</summary>
    static bool HasPlace(NavyDoctrine d, Item i) => d == null || d.AllFormations.Any(f => f.Places.Any(x => CanDo(i, x.job)));

    /// <summary>What the navy has left to spend: money, running costs a year, and people.</summary>
    struct Left
    {
        public double Money, Run, Crew;
        /// <summary>What a purchase takes of what is left, each as a share, added: as one runs short, it counts for
        /// more.</summary>
        public double Taken(Purchase o) => o.Cost / Math.Max(1e-9, Money) + o.Running / Math.Max(1e-9, Run) + o.Crew / Math.Max(1e-9, Crew);
    }

    /// <summary>The purchase that adds most worth for what it takes of what the navy has left (Left.Taken). Null if none
    /// adds worth.</summary>
    Purchase BestPurchase(Planning p, Tally t, Func<Purchase, bool> fits, bool groups, Left left) =>
        BestPurchase(p, t, fits, groups, left, out _);

    /// <summary>As BestPurchase; gain is the worth it adds. Each class counts times the campaign's taste for it.</summary>
    Purchase BestPurchase(Planning p, Tally t, Func<Purchase, bool> fits, bool groups, Left left, out double gain)
    {
        gain = 0;
        var buyable = Catalogue.Where(p.Allowed).ToList();
        // Strikers fire as far as the fleet's aircraft now find their targets.
        double scouting = Scouting(p, t);
        var options = Options(p, buyable, scouting, groups, left.Money).Where(fits).ToList();
        if (options.Count == 0) return null;
        double before = Worth(p, t, t);
        Purchase best = null;
        double bestRate = 0;
        foreach (var o in options)
        {
            var after = t.Copy();
            foreach (var (i, n) in o.Parts) AddTo(p, after, i, n, Taste(i));
            double added = Worth(p, after, t) - before;
            // In monthly buying, an order counts only for the chance it arrives before the war starts.
            if (!p.Starting) added *= 1 - WarBeforeChance(o.Parts.Max(x => x.item.BuildMonths));
            double rate = added / Math.Max(1e-12, left.Taken(o));
            if (rate > bestRate) (best, bestRate, gain) = (o, rate, added);
        }
        return best;
    }

    /// <summary>
    /// A starting navy, planned: each class and how many, and the money left over. Money kept has a worth too: it buys
    /// later, from the side's income. Once it has spent Tuning.StartSpendShare of its money, the navy stops buying when
    /// saving for the best purchase it cannot yet afford adds more worth than the best one it can (SavingBeats).
    /// </summary>
    List<(Item item, int count)> PlanStartingNavy(Planning p, ref double money)
    {
        var t = TallyOf(p);
        var picks = new Dictionary<Item, int>();
        var left = new Left
        {
            Money = money, Run = Tuning.StartRunningShareMax * p.Side.BudgetPerYear - p.Side.Afloat.Sum(u => u.RunningCostPerYear),
            Crew = p.CrewBudget,
        };
        bool Runs(Purchase o) => o.Running <= left.Run + 1e-6 && o.Crew <= left.Crew + 1e-6;
        bool Fits(Purchase o) => o.Cost <= left.Money + 1e-6 && Runs(o);
        double start = money;
        bool MayKeep() => left.Money <= (1 - Tuning.StartSpendShare) * start + 1e-6;
        for (var buy = BestPurchase(p, t, Fits, true, left, out double gain); buy != null && !(MayKeep() && SavingBeats(p, t, Runs, left, buy, gain));
             buy = BestPurchase(p, t, Fits, true, left, out gain))
        {
            foreach (var (i, n) in buy.Parts)
            {
                AddTo(p, t, i, n);
                picks[i] = picks.GetValueOrDefault(i) + n;
            }
            left.Money -= buy.Cost;
            left.Run -= buy.Running;
            left.Crew -= buy.Crew;
        }
        money = left.Money;
        return picks.Select(kv => (kv.Key, kv.Value)).ToList();
    }

    /// <summary>
    /// The mines in the lane a side's ships would sweep, on their route from its home port to the area its plan needs:
    /// <list type="bullet">
    /// <item>the lane mines of the enemy's fields it knows of on that route;</item>
    /// <item>the mines the enemy could still lay there: its stock, as far as its minelayers carry it in
    /// Tuning.MineLayingTrips, across the first area on the route shallow enough for moored mines. A field across an area
    /// puts the swept lane's width over the area's width of its mines in the lane.</item>
    /// </list>
    /// </summary>
    double MinesInTheWay(Side side)
    {
        var enemy = Enemy(side);
        int area = side == Computer && !PlayAttacker ? PlanArea : Theatre.Objective;
        var route = Theatre.Route(HomePort(side), area);
        double laid = FieldsOf(enemy).Where(f => f.Known && f.Mines > 0 && f.Sectors.Any(route.Contains)).Sum(f => f.LaneMines);
        int mined = route.Where(CanMine).DefaultIfEmpty(-1).First();
        if (mined < 0) return laid;
        double carried = enemy.Afloat.Where(u => !u.Item.IsAircraft && !u.Sunk).Sum(u => (double)u.Item.MineLoad) * Tuning.MineLayingTrips;
        double layable = Math.Min(enemy.MinesInStock, carried);
        return laid + layable * Math.Min(1, Tuning.SweptLaneWidthKm / Math.Max(1e-9, Theatre.Areas[mined].WidthKm));
    }

    /// <summary>
    /// Whether keeping the money to save for a dearer purchase adds more worth than buying now. Each purchase is judged by
    /// the worth it adds for what it takes of the navy's money, running costs and people, each as a share of its
    /// whole budget. The dearer purchase is the best the navy could run and crew, at any price, among classes it could
    /// still order later (Item.CanOrder). Its worth is discounted for the years the side's income takes to make up the
    /// difference and the years it takes to build, at Tuning.ServiceDiscountRate a year.
    /// </summary>
    bool SavingBeats(Planning p, Tally t, Func<Purchase, bool> runs, Left left, Purchase buy, double gain)
    {
        var goal = BestPurchase(p, t, o => runs(o) && o.Parts.All(x => x.item.CanOrder), true, new Left { Money = p.Budget, Run = left.Run, Crew = left.Crew }, out double goalGain);
        if (goal == null || goal.Cost <= left.Money + 1e-6) return false;
        var whole = new Left { Money = p.Budget, Run = p.RunBudget, Crew = p.CrewBudget };
        double Per(Purchase o, double g) => g / Math.Max(1e-12, whole.Taken(o));
        double years = (goal.Cost - left.Money) / Math.Max(1e-9, YearlyIncome(p.Side)) + goal.Parts.Max(x => x.item.BuildMonths) / 12.0;
        return Per(goal, goalGain) * Math.Exp(-Tuning.ServiceDiscountRate * years) * (1 - WarBeforeChance(12 * years)) > Per(buy, gain);
    }

    /// <summary>
    /// The computer's estimate of the chance the war starts within a number of months: the outbreak taken as equally likely
    /// at any time in what is left of the window its tension gives (Scenario.DefconTimings), up to the latest the
    /// attacker would wait. It does not know the drawn date. 1 once the war has started.
    /// </summary>
    double WarBeforeChance(double months)
    {
        if (Phase != Phase.Peace) return 1;
        var w = Scenario.DefconTimings[Scenario.Defcon];
        double minutesPerMonth = Tuning.DaysPerMonth * Tuning.MinutesPerDay;
        double from = w.toHours > 0 ? w.fromHours * 60 / minutesPerMonth : w.fromMonths;
        double to = w.toHours > 0 ? w.toHours * 60 / minutesPerMonth : w.toMonths + Scenario.MaxDelayMonths;
        double now = PeaceMinutesSoFar / minutesPerMonth;
        from = Math.Max(from, now);
        if (to <= from) return 1;
        return Math.Clamp((now + months - from) / (to - from), 0, 1);
    }

    /// <summary>The doctrine the computer buys to: its starting navy's.</summary>
    NavyDoctrine BuyingDoctrine => ComputerDoctrine ?? NavyDoctrine.All[0];

    /// <summary>The computer's next purchase to save for: the class and count that add most worth for their cost, among
    /// those it could order, run, build and crew. Null if none adds worth.</summary>
    (Item item, int count)? PlanPurchase(Side side, Func<Item, bool> usable, double income)
    {
        double budget = side.Afloat.Where(u => !u.Item.IsFixedSite).Sum(u => u.Item.Price) + side.Orders.Sum(o => o.Item.Price) + Math.Max(0, side.Treasury);
        double runRoom = RunRoom(side, income);
        double crewRoom = CrewRoom(side);
        var p = NewPlanning(side, BuyingDoctrine, usable, false, budget, runRoom, crewRoom);
        var buy = BestPurchase(p, TallyOf(p), o => o.Parts.All(x => Sustainable(side, x.item, x.n, income)), false,
                               new Left { Money = income, Run = runRoom, Crew = crewRoom });
        return buy == null ? null : (buy.Parts[0].item, buy.Parts[0].n);
    }

    /// <summary>Running costs a year the computer could still take on: Tuning.ComputerRunningShareMax of its income, less
    /// what its fleet and orders cost to run. Never less than a hundredth of the income, so the planner still weighs it.</summary>
    double RunRoom(Side side, double income) =>
        Math.Max(income / 100, income * Tuning.ComputerRunningShareMax - side.Afloat.Sum(u => u.RunningCostPerYear) - side.Orders.Sum(o => o.Item.RunningCostAt(side.PayLevel, 0)));

    /// <summary>People the computer could still crew new units with: those spare, less the crews its orders need, and a
    /// year's intake. Never less than a hundredth of its pool, so the planner still weighs it.</summary>
    double CrewRoom(Side side) => Math.Max(side.Trained / 100, Spare(side) - side.Orders.Sum(o => o.Item.Crew) + side.Intake);

    /// <summary>The worth a used unit would add to the computer's fleet for each million of its price, spread over the
    /// service it has left at its age, or 0.</summary>
    double PlanGainPerMillion(Side side, Item item, double price, double ageYears)
    {
        double budget = side.Afloat.Where(u => !u.Item.IsFixedSite).Sum(u => u.Item.Price) + side.Orders.Sum(o => o.Item.Price) + Math.Max(0, side.Treasury);
        if (!HasPlace(BuyingDoctrine, item)) return 0;
        var p = NewPlanning(side, BuyingDoctrine, i => i == item, false, budget, RunRoom(side, YearlyIncome(side)), CrewRoom(side));
        var t = TallyOf(p);
        var basis = t.Copy();
        double before = Worth(p, t, basis);
        AddTo(p, t, item, 1);
        return Math.Max(0, Worth(p, t, basis) - before) / Math.Max(1e-9, price / Math.Max(1e-9, item.ServiceLeftAt(ageYears)));
    }

    /// <summary>
    /// The computer sees what the human holds, with the error its staff plan the war with, and raises its needs: the
    /// human's anti-ship weapons raise its air cover, the human's submarines its anti-submarine forces, and the human's
    /// mines on its route its minesweepers (MinesInTheWay). A raised need moves only Tuning.ReactionPerMonth of the way to
    /// what it sees each month, so orders do not flip from month to month.
    /// </summary>
    void React(Side side)
    {
        var human = Enemy(side);
        double error = Math.Exp(Gaussian() * Tuning.NeighbourIntelError);
        var held = human.Afloat.Where(u => !u.Item.IsFixedSite).ToList();
        double air = error * held.Where(u => u.Item.IsAircraft || u.Item.IsSurface || u.Item.IsBattery).Sum(u => u.Item.Scores.AntiSurface);
        double asw = error * held.Where(u => u.Item.IsSubmarine).Sum(u => u.Item.Scores.AntiSurface + u.Item.Scores.AntiSub);
        double mines = error * MinesInTheWay(side) / Tuning.SweptPerDay / Tuning.SweepDays;
        side.ReactAir += (air - side.ReactAir) * Tuning.ReactionPerMonth;
        side.ReactAsw += (asw - side.ReactAsw) * Tuning.ReactionPerMonth;
        side.ReactMines += (mines - side.ReactMines) * Tuning.ReactionPerMonth;
        side.SeenDefence = error;
    }
}
