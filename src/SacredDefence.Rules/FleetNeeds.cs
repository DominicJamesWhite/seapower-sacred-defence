using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// What a navy is bought for, and how far a fleet does it.
/// <list type="bullet">
/// <item>Its doctrine's roles, each sized from the war the doctrine planned for: its planned opponent, scaled to the navy's
/// budget, and its planned geography (NavyDoctrine). Each unit fills the one role where it adds most.</item>
/// <item>The needs a navy's own units create: escorts and an air wing for each carrier, air cover for each group, scouts
/// for its strikers, supply for groups far from home. And, in monthly buying, the reactions to the enemy it sees.</item>
/// </list>
/// Each is valued on a curve that rises steeply while it is nearly empty and flattens near its size (see Campaign.Worth).
/// The figures and their sources are in docs/computer-navies.md and docs/role-planner.md.
/// </summary>
public partial class Campaign
{
    /// <summary>The highest role number, for arrays indexed by role.</summary>
    const int RoleSlots = (int)Role.CoastalGuns + 1;

    /// <summary>Roles whose size has a rule. A doctrine's other roles count for nothing until their rules are
    /// derived.</summary>
    static readonly Role[] SizedRoles =
    {
        Role.AntiCarrierStrike, Role.Targeting, Role.SubmarineBarrier, Role.ConvoyEscort, Role.CarrierAir, Role.AreaAirDefence,
        Role.EarlyWarning, Role.FighterCover, Role.MissileBoats, Role.ShoreMissiles, Role.CoastalSubmarines, Role.LandStrike,
        Role.MaritimePatrol, Role.DefensiveMining, Role.MineCountermeasures, Role.AmphibiousLift, Role.Replenishment,
        Role.BaseAirDefence, Role.CoastalGuns,
    };

    /// <summary>Roles that a fleet fills as a whole, from its tally, rather than unit by unit: targeting from its scouts,
    /// defensive mining from its mines and minelayers, replenishment from its supply ships against its groups' need.</summary>
    static bool WholeFleet(Role r) => r is Role.Targeting or Role.DefensiveMining or Role.Replenishment;

    /// <summary>One planning run: whose navy, by what doctrine, what it may buy, and the figures that size its roles and
    /// needs.</summary>
    sealed class Planning
    {
        public Side Side;
        public NavyDoctrine Doctrine;
        public Func<Item, bool> Allowed;
        public Func<Item, double> Cost;
        public bool Starting;
        /// <summary>The money the navy plans with: the lump sum for a starting navy; the fleet's worth and the money in hand
        /// for monthly buying.</summary>
        public double Budget;
        /// <summary>Running costs a year the navy may take on: a share of its budget at the start, of its income in
        /// monthly buying.</summary>
        public double RunBudget;
        /// <summary>People the navy has for more crews.</summary>
        public double CrewBudget;
        /// <summary>How many times over the navy plans the doctrine's war: the built enemy's groups of surface ships over
        /// the reference threat's, or the navy's money over the reference threat's price where no enemy is built.</summary>
        public double WarScale;
        /// <summary>The planned enemy's submarines as a share of its ships and submarines, by number: what barriers,
        /// escorts and patrols hunt.</summary>
        public double SubShare;
        /// <summary>The planned enemy's anti-ship missiles and bombs, as expected hits by power, over the raid of 100
        /// Tu-16K the documented groups were built to meet (Tuning.ReferenceRaid). Air cover is sized by it.</summary>
        public double Threat;
        /// <summary>Hours the planned enemy takes to cross the patrolled sea at its cruising speed: the time a patrol has to
        /// find it.</summary>
        public double CrossingHours;
        /// <summary>The planned enemy's ships' and submarines' mean cruising speed, in knots.</summary>
        public double EnemyKnots;
        /// <summary>The share of time the planned enemy's submarines raise a mast on station: their average snorkel share,
        /// 0 for nuclear boats.</summary>
        public double EnemySnorkel;
        /// <summary>The share of a radar's reach against a mast the theatre's seas leave (Campaign.ExpectedMastClutter).</summary>
        public double Clutter;
        /// <summary>The warhead power of a P-15 Termit, carried by an Osa II: the missile the hits per ship are counted in
        /// (Tuning.HitsPerShip).</summary>
        public double RefWarhead;
        /// <summary>Each role's size and weight, by role number. A weight of 0: the doctrine does not hold that role, or
        /// its size has no rule yet.</summary>
        public readonly double[] Size = new double[RoleSlots], Weight = new double[RoleSlots];
        /// <summary>What a class costs, as the planner weighs it: its price spread over the service it has left, as a
        /// share of a new one's, and its running cost and crew turned into money at the rate of the budgets.</summary>
        public double Burden(Item i) => Cost(i) / ServiceLeft(i) + Running(i) * Budget / Math.Max(1e-9, RunBudget)
                                        + i.Crew * Budget / Math.Max(1e-9, CrewBudget);
        /// <summary>The age a class would join at: its class's middle age in a starting navy, new in monthly buying.</summary>
        public double Age(Item i) => Starting ? i.StartAge : 0;
        /// <summary>A class's yearly running cost at that age.</summary>
        public double Running(Item i) => i.RunningCostAt(Side.PayLevel, Age(i));
        /// <summary>The readiness a class can reach at that age.</summary>
        public double Ready(Item i) => i.ReadinessAt(Age(i));
        readonly Dictionary<(Item, double), double> onStation = new Dictionary<(Item, double), double>();
        /// <summary>
        /// The share of its time a ship or submarine on patrol spends on a station a distance from home: its days at sea
        /// less the trip there and back at cruising speed, over its days at sea and its wait in port to refill, times the
        /// share of the navy not in refit (RefitShare). Days at sea are its fuel's to the reserve at cruising speed where
        /// its fuel is counted, otherwise its endurance. 1 for a class with neither, less refits. A patrol too short for
        /// the trip gives none.
        /// </summary>
        public double OnStation(Item i, double km)
        {
            if (onStation.TryGetValue((i, km), out var v)) return v;
            var (days, station) = Patrol(i, km);
            return onStation[(i, km)] = (days <= 0 ? 1 : station / (days + Tuning.RefillWaitDays)) * (1 - RefitShare);
        }
        /// <summary>A patrol's days at sea, and the days of it spent on a station that distance from home. Both 0 for a
        /// class with neither fuel nor endurance.</summary>
        public (double days, double station) Patrol(Item i, double km)
        {
            double knots = i.CruiseKnots > 0 ? i.CruiseKnots : Tuning.TypicalTransitKnots;
            double days = Fuel.Burns(i) ? Fuel.Hours(i, 1 - Tuning.FuelReserveShare, knots) / 24 : i.EnduranceDays;
            double trip = 2 * km / (knots * Tuning.KmPerNauticalMile * 24);
            return (Math.Max(0, days), Math.Max(0, days - trip));
        }
        /// <summary>The share of a navy in refit: Tuning.RefitDays over a whole cycle of refit and the interval after it
        /// for monthly buying. None for a starting navy: its first refits fall due at random within the interval, and
        /// none starts in war.</summary>
        public double RefitShare;
        /// <summary>
        /// The share of a patrol a diesel boat on station lives through, against the enemy's aircraft that can see a
        /// raised mast. Snorkelling at Tuning.DieselStationKnots for its Item.SnorkelShare of the time, it is found at
        /// the rate MastRate gives for each hour of mast up, and lost at the rate a find kills. Over a patrol of T hours
        /// on station at that loss rate λ, it lives (1 - e^(-λT)) ÷ (λT) of the patrol on average. 1 for a nuclear boat
        /// or with no such aircraft.
        /// </summary>
        public double PatrolSurvival(Item i, double km)
        {
            if (!i.IsSubmarine || i.Nuclear || i.Battery == null) return 1;
            double hours = Patrol(i, km).station * 24;
            double loss = MastRate * i.SnorkelShare(Tuning.DieselStationKnots) * hours;
            return loss < 1e-9 ? 1 : (1 - Math.Exp(-loss)) / loss;
        }
        /// <summary>Kill rate an hour the enemy's mast-seeing aircraft put on one boat with its mast up all the time,
        /// over the sea it patrols (Campaign.MastSweep).</summary>
        public double MastRate;
        /// <summary>The loudness the navy's submarines listen for, in dB: the planned opponent's loudest ship at its speed,
        /// or its loudest submarine creeping, for a starting navy; the enemy's as the computer sees it in monthly
        /// buying.</summary>
        public double TargetDb;
        /// <summary>A Foxtrot's game score for submarine work at its readiness and reach: the yardstick a boat's quality
        /// is measured on (Campaign.StationKm). About 79 were built, more than any other diesel class of the period.</summary>
        public double SubRef;
        readonly Dictionary<Item, double> serviceLeft = new Dictionary<Item, double>();
        /// <summary>The service a class has left at that age, as a share of a new one's (Item.ServiceLeftAt).</summary>
        public double ServiceLeft(Item i)
        {
            if (!serviceLeft.TryGetValue(i, out var v)) serviceLeft[i] = v = Math.Max(1e-9, i.ServiceLeftAt(Age(i)));
            return v;
        }
        /// <summary>From the navy's bases to the area its planned war is fought in, in km.</summary>
        public double OperatingKm;
        public int NationalSites;
        public double TroopsToLift;
        public double ReactAir, ReactAsw, ReactMines;
        /// <summary>Protection a carrier group, or a surface group of 6 warships, should have: the documented groups
        /// scored the same way.</summary>
        public double CarrierRef, GroupRef;
        /// <summary>The targeting gap of a Kresta I cruiser, in km, and the scout score of the Hormone B helicopter that
        /// found its targets; the scout score of the Bear D, 1 for each 9 strike aircraft.</summary>
        public double GapRef, ScoutPerGapRef, ScoutPerNineStrike;
        /// <summary>Yardsticks for role measures: a Knox frigate's escort score, an E-2C's air radar range, an F-4E's
        /// anti-air score, and a Rubezh battery's anti-surface score.</summary>
        public double EscortRef, AewRef, FighterRef, BatteryRef, SamRef;
        /// <summary>The chance a striker of a class reaches its firing point against the defence the navy plans for,
        /// when its aircraft supply a share of the targeting: the planned opponent for a starting navy, the human's fleet
        /// as the computer sees it in monthly buying (Campaign.StrikeReach).</summary>
        public Func<Item, double, double> Reach;
        /// <summary>The chance an aircraft of a class lives to find that defence (Campaign.ScoutReach).</summary>
        public Func<Item, double> ScoutReach;
        public readonly Dictionary<Item, Share> Shares = new Dictionary<Item, Share>();
        public readonly Dictionary<(Item, Role, double), double> RoleValues = new Dictionary<(Item, Role, double), double>();
    }

    /// <summary>What one unit of an item adds to a fleet's tally, for its needs.</summary>
    sealed class Share
    {
        public bool Carrier, Warship, CarrierAircraft;
        public int DeckRank;
        public double AirWing, Protection, LandCover, GapScout, Scout, SafeScout, SupplyNeed, Asw;
        public string Slot;
    }

    /// <summary>What a fleet holds, as its roles and needs count it.</summary>
    sealed class Tally
    {
        public double Carriers, WingCatapult, WingShort, WingHelicopter, CarrierAircraft, Warships, Boats, Protection, LandCover, CarrierLandCover;
        public double Submarines, Strike, GapScout, Scout, SafeScout, Supply, SupplyNeed, Sweepers, Troops, Asw, Minefields, MineLoad;
        /// <summary>The weight of the weightiest role the fleet's carriers, its warships and boats, and its strikers fill:
        /// the needs these units create weigh as much as the most important role they serve. A unit in a lesser role
        /// raises the need without lowering what meeting it is worth.</summary>
        public double CarrierW, GroupW, StrikeW, StrikeN;
        public readonly Dictionary<string, double> Slots = new Dictionary<string, double>();
        /// <summary>How far each role is filled by the units put in it, by role number.</summary>
        public readonly double[] Fill = new double[RoleSlots];

        /// <summary>The share of carrier aircraft the carriers' decks hold: the wing places over the aircraft, at most
        /// all of them.</summary>
        public double AtSea => CarrierAircraft <= 0 ? 1 : Math.Min(1, (WingCatapult + WingShort + WingHelicopter) / CarrierAircraft);

        public Tally Copy()
        {
            var copy = new Tally
            {
                Carriers = Carriers, WingCatapult = WingCatapult, WingShort = WingShort, WingHelicopter = WingHelicopter, CarrierAircraft = CarrierAircraft,
                Warships = Warships, Boats = Boats, Protection = Protection, LandCover = LandCover, CarrierLandCover = CarrierLandCover,
                Submarines = Submarines, Strike = Strike, GapScout = GapScout, Scout = Scout, SafeScout = SafeScout, Supply = Supply, SupplyNeed = SupplyNeed,
                Sweepers = Sweepers, Troops = Troops, Asw = Asw, Minefields = Minefields, MineLoad = MineLoad,
                CarrierW = CarrierW, GroupW = GroupW, StrikeW = StrikeW, StrikeN = StrikeN,
            };
            foreach (var kv in Slots) copy.Slots[kv.Key] = kv.Value;
            Array.Copy(Fill, copy.Fill, RoleSlots);
            return copy;
        }

        /// <summary>Adds n of an item to the counts the needs and whole-fleet roles use.</summary>
        public void Add(Item item, Share s, double n)
        {
            if (s.Carrier)
            {
                Carriers += n;
                if (s.DeckRank == 2) WingCatapult += n * s.AirWing;
                else if (s.DeckRank == 1) WingShort += n * s.AirWing;
                else WingHelicopter += n * s.AirWing;
            }
            if (s.Warship) { Warships += n; Protection += n * s.Protection; }
            if (item.Kind == "boat") { Boats += n; Protection += n * s.Protection; }
            if (s.CarrierAircraft) { CarrierAircraft += n; CarrierLandCover += n * s.LandCover; }
            else LandCover += n * s.LandCover;
            if (s.Slot != null) Slots[s.Slot] = Slots.GetValueOrDefault(s.Slot) + n;
            if (item.IsSubmarine) Submarines += n;
            if (item.Kind == "strike") Strike += n;
            // One scout that finds a target serves every launcher aimed at it: the fleet needs scouting for its widest
            // targeting gap, not for each launcher.
            GapScout = Math.Max(GapScout, s.GapScout);
            Scout += n * s.Scout;
            SafeScout += n * s.SafeScout;
            SupplyNeed += n * s.SupplyNeed;
            Asw += n * s.Asw;
            if (item.IsSupply) Supply += n;
            if (item.IsSweeper) Sweepers += n;
            if (item.IsLanding) Troops += n * item.Troops;
            if (item.IsMinefield) Minefields += n;
            if (!item.IsAircraft) MineLoad += n * item.MineLoad;
        }

        /// <summary>Adds the weight of the role n units of an item fill to the weights their needs take. Only units in a
        /// strike role need scouting.</summary>
        public void AddWeight(Item item, Share s, double n, double w, bool striking)
        {
            if (n <= 0) return;
            if (s.Carrier) CarrierW = Math.Max(CarrierW, w);
            if (s.Warship || item.Kind == "boat") GroupW = Math.Max(GroupW, w);
            if (striking) { StrikeW = Math.Max(StrikeW, w); StrikeN += n; }
        }

        /// <summary>The weight of the weightiest role a fleet's carriers fill; its warships and boats; all three.</summary>
        public double CarrierWeight => Carriers > 0 ? CarrierW : 0;
        public double GroupWeight => Warships + Boats > 0 ? GroupW : 0;
        public double ShipWeight => Math.Max(CarrierWeight, GroupWeight);
        public double StrikeWeight => StrikeN > 0 ? StrikeW : 0;
    }

    // ---------- The planned war's figures and each item's share ----------

    /// <summary>A doctrine's reference threat: its planned opponent's list of classes, at the counts the sources give.</summary>
    List<(Item item, int count)> FixedForce(PlannedOpponent o) =>
        o.Force.Select(x => (item: Catalogue.FirstOrDefault(i => i.Key == x.key), x.count)).Where(x => x.item != null).ToList();

    readonly Dictionary<(string, int), List<(Item item, int count)>> plannedEnemies = new Dictionary<(string, int), List<(Item item, int count)>>();

    /// <summary>
    /// The navy a doctrine plans against, built by the planner as a starting navy: to the opponent's doctrine, from its
    /// suppliers, with the planning navy's own money, running money and people. The money is rounded to steps of
    /// Tuning.PlannedEnemyStep so monthly buying reuses an enemy already built. The enemy plans against its own reference
    /// threat, so the chain stops there. Its mines are left out. The fixed list if its suppliers can buy nothing.
    /// </summary>
    List<(Item item, int count)> PlannedEnemy(PlannedOpponent o, Side like, double budget, double runBudget, double crewBudget)
    {
        int step = (int)Math.Round(Math.Log(Math.Max(1, budget)) / Math.Log(Tuning.PlannedEnemyStep));
        if (plannedEnemies.TryGetValue((o.Name, step), out var cached)) return cached;
        double money = Math.Pow(Tuning.PlannedEnemyStep, step), ratio = money / Math.Max(1, budget);
        var enemy = new Side { Name = o.Name, PayLevel = like.PayLevel, BudgetPerYear = like.BudgetPerYear * ratio };
        var suppliers = new HashSet<string>(o.Suppliers);
        bool Allowed(Item i) => suppliers.Contains(i.Supplier) && i.SecondHand != "only" || i.IsMinefield && i.Supplier == Suppliers.Local;
        var p = NewPlanning(enemy, NavyDoctrine.Named(o.Doctrine), Allowed, true, money, runBudget * ratio, crewBudget * ratio, builtEnemy: false);
        double left = money;
        var force = PlanStartingNavy(p, ref left).Where(x => !x.item.IsMinefield).ToList();
        return plannedEnemies[(o.Name, step)] = force.Count > 0 ? force : FixedForce(o);
    }

    /// <summary>A force as a raid meets it: its warships in groups of about 6, each with an equal share of its fighters
    /// and anti-submarine aircraft, as EnemyDefence. Fewer than 6 warships sail as one group.</summary>
    Defence GroupOf(List<(Item item, int count)> force)
    {
        double groups = Math.Max(1, force.Where(x => x.item.IsWarship).Sum(x => x.count) / 6.0);
        var members = force.Where(x => x.item.IsWarship || x.item.IsAircraft && (x.item.LoadOf(WeaponClass.AntiAir) > 0 || x.item.LoadOf(WeaponClass.AntiSub) > 0))
                           .Select(x => new GroupDefender(x.item, x.count / groups)).ToList();
        return MakeDefence(members, null);
    }

    /// <summary>
    /// Sets up a planning run for a side. Its role sizes come from two things only, never from the other side's fleet in
    /// a starting navy:
    /// <list type="bullet">
    /// <item>the doctrine's war, grown with the navy's money: the enemy navy the planner builds with the same money
    /// (PlannedEnemy). The war plan's carrier stations, convoys, troops and groups at home are each multiplied by how
    /// many times over the enemy fields the reference threat's groups of surface ships (Planning.WarScale). The strike,
    /// air-defence and fighter roles follow the enemy's ships and missiles. A richer navy faces a richer, broader enemy,
    /// so it broadens too.</item>
    /// <item>this map, which does not grow: the distance to the objective, the sea's area, the narrowest crossings near
    /// each side's port, and the side's coast. Missile boats, coastal submarines, mines, shore batteries and the
    /// submarine barrier are sized by these, so they stop growing once the coast is covered.</item>
    /// </list>
    /// </summary>
    Planning NewPlanning(Side side, NavyDoctrine doctrine, Func<Item, bool> allowed, bool starting, double budget, double runBudget, double crewBudget, bool builtEnemy = true)
    {
        var plan = doctrine.Geography;
        var reference = FixedForce(doctrine.Opponent);
        double threatPrice = reference.Sum(x => x.count * x.item.StartCost);
        double war = threatPrice > 0 ? Math.Max(1, budget) / threatPrice : 1;
        // A starting navy plans against the enemy the planner builds with its money. A navy that is itself a planned
        // enemy plans against its reference threat, grown to its money.
        bool built = builtEnemy && starting && NavyDoctrine.Named(doctrine.Opponent.Doctrine) != null;
        var opponent = built ? PlannedEnemy(doctrine.Opponent, side, budget, runBudget, crewBudget)
            : reference.Select(x => (x.item, count: Math.Max(1, (int)Math.Round(war * x.count)))).ToList();
        // Against a built enemy, the war is as many times the reference as the enemy fields its groups of surface ships:
        // the navy plans a group of its own for each.
        double SurfaceGroups(IEnumerable<(Item item, int count)> f) => f.Where(x => x.item.IsSurface).Sum(x => x.count) / 6.0;
        if (built && SurfaceGroups(reference) > 0) war = SurfaceGroups(opponent) / SurfaceGroups(reference);
        int home = HomePort(side), away = HomePort(Enemy(side));
        var p = new Planning
        {
            Side = side, Doctrine = doctrine, WarScale = war,
            // The computer's mines come from local stock, whoever its suppliers are. A human's starting navy holds none.
            Allowed = i => (allowed(i) || side == Computer && i.IsMinefield && i.Supplier == Suppliers.Local) && !i.IsFixedSite && i.Price > 0,
            Starting = starting, Budget = Math.Max(1, budget), RunBudget = Math.Max(1, runBudget), CrewBudget = Math.Max(1, crewBudget),
            RefitShare = starting ? 0 : Tuning.RefitDays / (double)(Tuning.RefitIntervalDays + Tuning.RefitDays),

            OperatingKm = Theatre.DistanceKm(home, Theatre.Objective),
            NationalSites = SitesOf(side).Count(),
            // An attacker that plans to land on this map needs the ships to lift its troops, whatever its doctrine.
            TroopsToLift = side == Neighbour && WarPlan == Plan.Land ? TroopsNeeded * Tuning.LandingLiftMargin : 0,
            ReactAir = starting ? 0 : side.ReactAir, ReactAsw = starting ? 0 : side.ReactAsw, ReactMines = starting ? 0 : side.ReactMines,
        };
        p.Cost = starting ? i => i.StartCost : i => i.Price;
        Item Key(string key) => Catalogue.FirstOrDefault(i => i.Key == key);
        double Protection(string key) => Key(key) is Item i ? i.Scores.AntiAir * i.EscortCover : 0;
        // The CBO's 1977 carrier group (1 Leahy, 1 Belknap, 3 Spruance) and a Kiev's in 1985 (3 Kara, 1 Kresta I, 2
        // Krivak I); a US battleship group (Iowa, Ticonderoga, Kidd, Spruance, 3 Oliver Hazard Perry) and the Frunze's (1
        // Kirov, 2 Sovremenny), per 6 warships (tools/research/group-air-defence.md).
        p.CarrierRef = (Protection("usn_cg_leahy") + Protection("usn_cg_belknap") + 3 * Protection("usn_dd_spruance")
                        + 3 * Protection("wp_bpk_kara") + Protection("wp_rkr_kresta1") + 2 * Protection("wp_skr_krivak1")) / 2;
        p.GroupRef = ((Protection("usn_bb_iowa") + Protection("usn_cg_ticonderoga") + Protection("usn_ddg_kidd") + Protection("usn_dd_spruance")
                       + 3 * Protection("usn_ffg_oliver_hazard_perry")) / 7 + (Protection("wp_rkr_kirov") + 2 * Protection("wp_em_sovremenny")) / 3) / 2 * 6;
        var kresta = Key("wp_rkr_kresta1");
        p.GapRef = kresta == null ? 0 : TargetingGapKm(kresta);
        p.ScoutPerGapRef = Key("wp_ka-25ts")?.Scores.Scout ?? 0;
        p.ScoutPerNineStrike = Key("wp_tu-95rt")?.Scores.Scout ?? 0;
        p.RefWarhead = Key("wp_ptg_osa2")?.AntiShipMissile.Warhead ?? 68;
        p.AewRef = Key("usn_e-2c")?.AirRadarKm ?? 1;
        p.FighterRef = Key("usaf_f-4e")?.Scores.AntiAir ?? 1;
        p.BatteryRef = Key("wp_asc_rubezh")?.Scores.AntiSurface ?? 1;
        p.SamRef = Key("wp_sa-6_launcher") is Item sa6 ? sa6.Scores.AntiAir * sa6.Count : 1;

        double clutter = ExpectedMastClutter();
        double patrolKm2 = SeaAreaKm2();
        p.Clutter = clutter;
        // The enemy the navy plans against, as classes and counts: the planned opponent for a starting navy, the enemy's
        // fleet as the computer sees it in monthly buying.
        var enemy = starting ? opponent.Select(x => (x.item, count: (double)x.count)).ToList()
            : Enemy(side).Afloat.Where(u => !u.Sunk).GroupBy(u => u.Item).Select(g => (item: g.Key, count: side.SeenDefence * g.Count())).ToList();
        double subs = enemy.Where(x => x.item.IsSubmarine).Sum(x => x.count), surface = enemy.Where(x => x.item.IsSurface).Sum(x => x.count);
        p.SubShare = subs + surface > 0 ? subs / (subs + surface) : 0;
        p.EnemySnorkel = subs > 0 ? enemy.Where(x => x.item.IsSubmarine).Sum(x => x.count * (x.item.Nuclear || x.item.Battery == null ? 0 : x.item.SnorkelShare(Tuning.DieselStationKnots))) / subs : 0;
        var tu16 = Key("wp_tu-16k");
        double raid = tu16 != null ? Tuning.ReferenceRaid * MissileHits(tu16) : 0;
        // The threat to each group: a starting navy's planned war has its reference threat once for each time over it
        // plans the war (WarScale), and as many groups to meet it, so each group meets the reference threat once.
        p.Threat = raid > 0 ? enemy.Sum(x => x.count * MissileHits(x.item)) / raid / (starting ? war : 1) : 1;
        double movers = enemy.Where(x => x.item.IsSurface || x.item.IsSubmarine).Sum(x => x.count);
        double knots = movers > 0 ? enemy.Where(x => x.item.IsSurface || x.item.IsSubmarine).Sum(x => x.count * (x.item.CruiseKnots > 0 ? x.item.CruiseKnots : Tuning.TypicalTransitKnots)) / movers
            : Tuning.TypicalTransitKnots;
        p.EnemyKnots = knots;
        p.CrossingHours = Math.Sqrt(patrolKm2) / (knots * Tuning.KmPerNauticalMile);
        if (starting)
        {
            // A starting navy plans against its planned opponent, as a raid meets one of its groups.
            var planned = opponent.Count == 0 ? new List<Defence>() : new List<Defence> { GroupOf(opponent) };
            var reach = new Dictionary<(Item, double), double>();
            p.Reach = (i, s) => reach.TryGetValue((i, Math.Round(s, 3)), out var r) ? r : reach[(i, Math.Round(s, 3))] = StrikeReach(i, planned, 1, Math.Round(s, 3));
            p.ScoutReach = i => ScoutReach(i, planned, 1);
            var ships = opponent.Where(x => x.item.IsSurface).ToList();
            p.TargetDb = ships.Count > 0 ? MakeDefence(ships.Select(x => new GroupDefender(x.item, x.count)).ToList(), null).LoudDb
                : opponent.Where(x => x.item.IsSubmarine).Select(x => NoiseDb(x.item, x.item.QuietKnots)).DefaultIfEmpty(Tuning.SonarReferenceDb).Max();
            p.MastRate = opponent.Where(x => x.item.IsAircraft).Sum(x => x.count * MastSweep(x.item, clutter)) / patrolKm2;
        }
        else
        {
            var seen = new List<Defence> { EnemyDefence(side) };
            var reach = new Dictionary<(Item, double), double>();
            p.Reach = (i, s) => reach.TryGetValue((i, Math.Round(s, 3)), out var r) ? r : reach[(i, Math.Round(s, 3))] = StrikeReach(i, seen, side.SeenDefence, Math.Round(s, 3));
            p.ScoutReach = i => ScoutReach(i, seen, side.SeenDefence);
            p.TargetDb = seen[0].LoudDb;
            p.MastRate = side.SeenDefence * Enemy(side).Afloat.Where(u => u.Item.IsAircraft && !u.Sunk).Sum(u => MastSweep(u.Item, clutter)) / patrolKm2;
        }

        p.EscortRef = Key("usn_ff_knox") is Item knox ? EscortScore(p, knox) : 1;
        var buyable = Catalogue.Where(p.Allowed).ToList();
        var foxtrot = Key("wp_ss_foxtrot");
        p.SubRef = foxtrot != null ? SubQuality(p, foxtrot) : buyable.Where(i => i.IsSubmarine).Select(i => SubQuality(p, i)).DefaultIfEmpty(0).Max();
        foreach (var i in buyable.Concat(side.Units.Select(u => u.Item)).Concat(side.Orders.Select(o => o.Item)).Distinct())
            p.Shares[i] = ShareOf(p, i);

        // Role sizes, from the planned war.
        double warships = opponent.Where(x => x.item.IsSurface).Sum(x => x.count);
        var beams = opponent.Where(x => x.item.IsSurface && x.item.BeamM > 0).ToList();
        double beam = beams.Count > 0 ? beams.Sum(x => x.count * x.item.BeamM) / beams.Sum(x => x.count) : 10;
        double stations = war * plan.CarrierStations, convoys = war * plan.Convoys;
        // A group at home for each time over the navy plans the war, as it meets the reference threat once for each.
        double homeGroups = war, groups = stations + convoys + homeGroups;
        // This map's crossings: the narrowest ring of sea around the enemy's port, where a barrier far from home stands,
        // and around the navy's own, where its coastal submarines and mines close the approaches.
        double barrierKm = Theatre.NarrowestKm(away, home), approachKm = Theatre.NarrowestKm(home, away);
        // The navy's own coast on this map: the width of each area along it.
        bool attacker = side != Player;
        double coastKm = Theatre.SeaAreas.Where(a => attacker ? Theatre.IsAttackerCoast(a) : Theatre.IsDefenderCoast(a)).Sum(a => Theatre.Areas[a].WidthKm);
        // The coast's batteries are guns and missile launchers together: a doctrine that holds both roles splits them.
        double coastBatteries = coastKm / 100 * Tuning.BatteriesPer100KmCoast
                                / Math.Max(1, doctrine.Roles.Count(r => r is Role.ShoreMissiles or Role.CoastalGuns));
        foreach (var r in SizedRoles)
        {
            p.Size[(int)r] = r switch
            {
                // Hits that must land, in P-15 hits: Tuning.HitsPerShip for each ship of the planned opponent. The two
                // strike roles share this one requirement (StrikeWorth).
                Role.AntiCarrierStrike or Role.LandStrike => Tuning.HitsPerShip * warships,
                // A line of boats across the approaches to the navy's own port, as its coastal submarines hold.
                Role.MissileBoats => approachKm,
                Role.Targeting => 1,
                Role.SubmarineBarrier => barrierKm,
                Role.CoastalSubmarines => approachKm,
                Role.ConvoyEscort => convoys * Tuning.EscortsPerConvoy,
                Role.CarrierAir => stations * plan.CarrierWing,
                // Each planned carrier group and convoy, and each group at home, needs a documented group's protection and a
                // fighter station, as far as the planned enemy's missiles and bombs match the raid those groups were
                // built to meet; and an early-warning station.
                Role.AreaAirDefence => (stations * p.CarrierRef + (convoys + homeGroups) * p.GroupRef) * p.Threat,
                Role.FighterCover => groups * p.Threat,
                Role.EarlyWarning => groups,
                // Koopman's random search: a search effort of twice the sea's area makes the curve of the fill the chance
                // of finding the planned enemy before it crosses (RoleValue).
                Role.MaritimePatrol => 2 * patrolKm2,
                Role.ShoreMissiles or Role.CoastalGuns => coastBatteries,
                // Enough mines that each planned enemy ship crossing the channels meets one mine on average (as
                // CampaignMines.FieldHitChance), in fields.
                Role.DefensiveMining => approachKm * 1000 / beam / Tuning.MinesPerField,
                Role.MineCountermeasures => Tuning.PeaceSweepers,
                Role.AmphibiousLift => war * plan.Troops,
                Role.Replenishment => 1,
                Role.BaseAirDefence => p.NationalSites,
                _ => 0,
            };
            if (p.Size[(int)r] > 0) p.Weight[(int)r] = doctrine.Weight(r);
        }
        return p;
    }

    /// <summary>A carrier air wing by deck, as shares of the wing: a US catapult carrier's 24 fighters, 34 attack, 4 early
    /// warning, 10 anti-submarine aircraft and 6 helicopters (CBO 1982); a Kiev's 13 Yak-38 and 5 helicopters (1975)
    /// and an Invincible's 5 Sea Harriers and 9 Sea Kings, together (tools/research/carriers.md). A helicopter deck
    /// carries only helicopters.</summary>
    static readonly Dictionary<string, (double catapult, double shortDeck, double helicopter)> WingSlots = new()
    {
        ["wing fighters"] = (24 / 78.0, 0, 0),
        ["wing attack"] = (34 / 78.0, 0, 0),
        ["wing early warning"] = (4 / 78.0, 0, 0),
        ["wing anti-submarine"] = (10 / 78.0, 0, 0),
        ["wing short take-off"] = (0, 18 / 32.0, 0),
        ["wing helicopters"] = (6 / 78.0, 14 / 32.0, 1),
    };

    /// <summary>The wing place a carrier aircraft takes, by its kind and the deck it needs.</summary>
    static string SlotOf(Item i) =>
        !(i.IsAircraft && i.CarrierCapable) ? null
        : i.Kind == "helicopter" ? "wing helicopters"
        : i.DeckRank == 1 ? "wing short take-off"
        : i.Kind switch { "fighter" => "wing fighters", "strike" => "wing attack", "aew" => "wing early warning", "patrol" => "wing anti-submarine", _ => null };

    Share ShareOf(Planning p, Item i)
    {
        var s = new Share
        {
            Carrier = i.IsCarrier, DeckRank = i.DeckRank, AirWing = i.AirWing,
            Warship = IsGroupWarship(i),
            CarrierAircraft = i.IsAircraft && i.CarrierCapable,
            Slot = SlotOf(i),
            Asw = i.Scores.AntiSub * p.Ready(i),
        };
        // What a unit does counts at the readiness its age allows.
        double ready = p.Ready(i);
        if (s.Warship || i.Kind == "boat") s.Protection = i.Scores.AntiAir * i.EscortCover * ready;
        if (i.IsAircraft)
        {
            // Fighters fly out to the planned war's operating distance. Only aircraft with air-to-air missiles cover a
            // group: a bomber's tail guns do not.
            if (i.LoadOf(WeaponClass.AntiAir) > 0) s.LandCover = i.Scores.AntiAir * ready / AircraftPerStation(i, p.OperatingKm);
        }
        // Missiles that reach past where the unit locates a target itself need scouts for the gap, as a Kresta I's needed
        // a Ka-25 for its 424 km.
        if ((i.IsSurface || i.IsSubmarine || i.IsBattery) && p.GapRef > 0)
            s.GapScout = TargetingGapKm(i) / p.GapRef * p.ScoutPerGapRef;
        // Any aircraft finds ships for the fleet, by the game's scout score for it: patrol and early-warning aircraft,
        // fighters and bombers alike. It counts for targeting as often as it lives to find the enemy.
        if (i.IsAircraft)
        {
            s.Scout = i.Scores.Scout * ready;
            s.SafeScout = s.Scout * p.ScoutReach(i);
        }
        // A supply ship serves a group of about 6 ships, as one replenishment group served a US carrier group
        // (tools/research/navy-doctrines.md). A ship needs the share of one that its trip to the area and back takes of
        // its endurance.
        double enduranceKm = i.EnduranceDays * 24 * i.CruiseKnots * Tuning.KmPerNauticalMile;
        if ((s.Warship || s.Carrier) && enduranceKm > 0) s.SupplyNeed = 2 * p.OperatingKm / enduranceKm / 6;
        return s;
    }

    /// <summary>A warship's escort score against the planned enemy: the game's anti-submarine score for its share of
    /// submarines, and its anti-air score for the cover it gives other ships for the rest.</summary>
    static double EscortScore(Planning p, Item i) => i.Scores.AntiAir * i.EscortCover * (1 - p.SubShare) + i.Scores.AntiSub * p.SubShare;

    /// <summary>A submarine's game score for submarine work at its readiness and the reach it has against the defence the
    /// navy plans for.</summary>
    static double SubQuality(Planning p, Item i) => (i.Scores.AntiSurface * (1 - p.SubShare) + i.Scores.AntiSub * p.SubShare) * p.Ready(i) * p.Reach(i, 0);

    /// <summary>A unit's anti-ship missiles and bombs as hits: each round's game kill chance times its warhead power,
    /// in P-15 warheads where a reference is given, otherwise in power.</summary>
    static double MissileHits(Item i) => i.AntiShipMissile.Rounds * i.AntiShipMissile.Kill * i.AntiShipMissile.Warhead;

    /// <summary>The hits a unit's anti-ship rounds land if all reach their target, in P-15 hits: its missiles and bombs
    /// at their game kill chance, and its torpedoes at Tuning.TorpedoHitChance, each by its warhead's power over a
    /// P-15's.</summary>
    static double Hits(Planning p, Item i) =>
        (MissileHits(i) + i.Torpedo.Rounds * Tuning.TorpedoHitChance * i.Torpedo.Warhead) / Math.Max(1e-9, p.RefWarhead);

    /// <summary>
    /// The width of the submarine line a boat of a class holds a distance from home, in km: twice the range it hears the
    /// enemy at, over the paths sound takes in the theatre's water, times the share of its time on station
    /// (Planning.OnStation), the share of a patrol it lives through (Planning.PatrolSurvival), and its quality: the curve
    /// of its score over a Foxtrot's (Planning.SubRef). A Foxtrot counts 0.86 of a station, a boat with half its score
    /// 0.63, one far better nearly 1: a boat holds its station whatever its score, and a weak one sinks less of what it
    /// finds. tools/research/submarine-navies.md gives the sources.
    /// </summary>
    double StationKm(Planning p, Item i, double km)
    {
        double hears = PathKm(SpreadKm(i.SonarPassiveKm, p.TargetDb), DeepShare());
        double quality = p.SubRef > 0 ? Curve(SubQuality(p, i) / p.SubRef) : 1;
        return 2 * hears * p.OnStation(i, km) * p.PatrolSurvival(i, km) * quality;
    }

    /// <summary>
    /// What one unit of a class gives a role, at the readiness its age allows. 0 for a class that cannot do the job.
    /// <list type="bullet">
    /// <item>Anti-carrier strike and land-based strike: anti-ship rounds that arrive, its load times its chance to reach
    /// the firing point (Planning.Reach); a submarine counts for its share of time on station and the share of targets
    /// it can close (Closing).</item>
    /// <item>Missile boats: the stretch of the approaches its missiles cover from home waters.</item>
    /// <item>Submarine barrier and coastal submarines: the line it holds (StationKm), far from home or in home
    /// waters.</item>
    /// <item>Convoy escort: its escort score against a Knox frigate's.</item>
    /// <item>Carrier air: the aircraft its deck carries.</item>
    /// <item>Area air defence: the cover it gives other ships.</item>
    /// <item>Early warning and fighter cover: its air radar against an E-2C's, or its anti-air score against an F-4E's,
    /// over the aircraft it takes to keep one on station (AircraftPerStation).</item>
    /// <item>Maritime patrol: the area its surface radar sweeps, over the aircraft it takes to keep one on station.</item>
    /// <item>Shore missiles: its anti-surface score against a Rubezh battery's. Coastal guns: one gun, a share of a
    /// battery of Tuning.GunsPerBattery.</item>
    /// <item>Mine countermeasures and base air defence: one sweeper or site. Amphibious lift: the troops it carries.</item>
    /// </list>
    /// </summary>
    double RoleValue(Planning p, Item i, Role r, double scouting)
    {
        var key = (i, r, Math.Round(scouting, 3));
        if (p.RoleValues.TryGetValue(key, out var v)) return v;
        double ready = p.Ready(i);
        double air = i.CarrierCapable ? Tuning.CarrierCapNm * Tuning.KmPerNauticalMile : p.OperatingKm;
        double arrive = Hits(p, i) * ready;
        v = r switch
        {
            Role.AntiCarrierStrike => i.IsSubmarine ? arrive * p.Reach(i, scouting) * p.OnStation(i, p.OperatingKm) * Closing(p, i)
                                    : i.IsSurface && i.Kind != "boat" ? arrive * p.Reach(i, scouting) : 0,
            Role.LandStrike => i.IsAircraft && !i.CarrierCapable ? arrive * p.Reach(i, scouting) : 0,
            // The stretch of the approaches its missiles cover from a station in home waters: twice their range, times its
            // chance to reach the firing point and its share of time on station.
            Role.MissileBoats => i.Kind == "boat" && Hits(p, i) > 0
                ? 2 * i.RangeOf(WeaponClass.AntiShip) * p.Reach(i, scouting) * p.OnStation(i, Tuning.HomeWatersKm) * ready : 0,
            Role.SubmarineBarrier => i.IsSubmarine ? StationKm(p, i, p.OperatingKm) : 0,
            Role.CoastalSubmarines => i.IsSubmarine ? StationKm(p, i, Tuning.HomeWatersKm) : 0,
            Role.ConvoyEscort => IsGroupWarship(i) ? EscortScore(p, i) / p.EscortRef * ready : 0,
            Role.CarrierAir => i.IsCarrier ? i.AirWing * ready : 0,
            Role.AreaAirDefence => IsGroupWarship(i) ? i.Scores.AntiAir * i.EscortCover * ready : 0,
            Role.EarlyWarning => i.Kind == "aew" ? i.AirRadarKm / p.AewRef * ready / AircraftPerStation(i, air) : 0,
            Role.FighterCover => i.Kind == "fighter" ? i.Scores.AntiAir / p.FighterRef * ready / AircraftPerStation(i, air) : 0,
            // The area it searches while the planned enemy crosses: a lane twice its reach wide at its search speed, its
            // surface radar's against ships and its radar's against a raised mast against submarines, for the share of
            // the time they raise one.
            Role.MaritimePatrol => i.Kind == "patrol"
                ? 2 * ((1 - p.SubShare) * i.SurfaceRadarKm + p.SubShare * i.MastRadarKm * p.Clutter * p.EnemySnorkel)
                  * i.StationKnots * Tuning.KmPerNauticalMile * p.CrossingHours * ready / AircraftPerStation(i, air)
                : 0,
            Role.ShoreMissiles => i.IsBattery && i.AntiShipMissile.Rounds > 0 ? i.Scores.AntiSurface / p.BatteryRef * ready : 0,
            Role.CoastalGuns => i.IsBattery && i.AntiShipMissile.Rounds == 0 && i.Gun.Power > 0 ? ready / Tuning.GunsPerBattery : 0,
            Role.MineCountermeasures => i.IsSweeper ? ready : 0,
            Role.AmphibiousLift => i.IsLanding ? i.Troops : 0,
            // A site's defence against an SA-6 battery's: the game's air-defence score for each launcher, times the launchers.
            Role.BaseAirDefence => i.IsSamSite ? i.Scores.AntiAir * i.Count / p.SamRef * ready : 0,
            _ => 0,
        };
        if (double.IsNaN(v) || double.IsInfinity(v)) v = 0;
        return p.RoleValues[key] = v;
    }

    /// <summary>
    /// The share of the planned enemy's ships a submarine can close to attack, by the limiting lines of approach: a boat
    /// slower than its target reaches it only from within a cone ahead of it, whose half-width's sine is the boat's speed
    /// over the target's. A nuclear boat closes at its top speed; a diesel boat at its fastest snorkelling speed, which
    /// it can hold for the whole approach. 1 for a boat as fast as the target or faster.
    /// </summary>
    static double Closing(Planning p, Item i)
    {
        double knots = i.Nuclear || i.Battery == null ? i.TopKnots
            : i.Battery.SnorkelKnots > 0 ? i.Battery.SnorkelKnots : Tuning.DieselStationKnots;
        return p.EnemyKnots <= 0 ? 1 : Math.Min(1, knots / p.EnemyKnots);
    }

    /// <summary>Whether a class could ever give a role anything, by its kind and weapons alone: for drawing a doctrine
    /// by what a navy's suppliers can fill.</summary>
    static bool CanFill(Item i, Role r) => r switch
    {
        Role.AntiCarrierStrike => (i.IsSubmarine || i.IsSurface && i.Kind != "boat") && i.LoadOf(WeaponClass.AntiShip) > 0,
        Role.LandStrike => i.IsAircraft && !i.CarrierCapable && i.LoadOf(WeaponClass.AntiShip) > 0,
        Role.MissileBoats => i.Kind == "boat" && i.LoadOf(WeaponClass.AntiShip) > 0,
        Role.SubmarineBarrier or Role.CoastalSubmarines => i.IsSubmarine,
        Role.ConvoyEscort or Role.AreaAirDefence => IsGroupWarship(i),
        Role.CarrierAir => i.IsCarrier,
        Role.EarlyWarning => i.Kind == "aew",
        Role.FighterCover => i.Kind == "fighter",
        Role.MaritimePatrol or Role.Targeting => i.Kind == "patrol",
        Role.ShoreMissiles => i.IsBattery && i.AntiShipMissile.Rounds > 0,
        Role.CoastalGuns => i.IsBattery && i.AntiShipMissile.Rounds == 0 && i.Gun.Power > 0,
        Role.DefensiveMining => i.IsMinefield || !i.IsAircraft && i.MineLoad > 0,
        Role.MineCountermeasures => i.IsSweeper,
        Role.AmphibiousLift => i.IsLanding,
        Role.Replenishment => i.IsSupply,
        Role.BaseAirDefence => i.IsSamSite,
        _ => false,
    };

    /// <summary>Warships that sail in groups and escort: cruisers, destroyers and frigates. Boats fight on their own.</summary>
    static bool IsGroupWarship(Item i) => i.Kind is "cruiser" or "destroyer" or "frigate";

    /// <summary>
    /// The station rule: aircraft needed to keep one in the air over a point a distance from its base all day. Each sortie
    /// spends its time getting there and back at cruising speed, its time on station at loiter speed, and its turnaround;
    /// and only Tuning.AircraftAvailability of aircraft fly on a day. As the point nears the edge of its radius, its time
    /// on station shrinks and the number grows without limit.
    /// </summary>
    static double AircraftPerStation(Item i, double km)
    {
        double cruise = (i.CruiseKnots > 0 ? i.CruiseKnots : Tuning.TypicalTransitKnots) * Tuning.KmPerNauticalMile;
        double stationKm = 2 * (i.RadiusKm - km);
        if (stationKm <= 0) return double.PositiveInfinity;
        double station = stationKm / (i.StationKnots * Tuning.KmPerNauticalMile);
        double sortie = 2 * km / cruise + station + Tuning.TurnaroundMinutes / 60.0;
        return sortie / station / Tuning.AircraftAvailability;
    }

    Dictionary<Item, double> tastes;

    /// <summary>A campaign's taste for a class, from 1 - Tuning.ClassTaste to 1 + Tuning.ClassTaste, drawn once.</summary>
    double Taste(Item i)
    {
        tastes ??= new Dictionary<Item, double>();
        if (!tastes.TryGetValue(i, out var t))
        {
            // A hash of the key that is the same in every run, unlike string.GetHashCode.
            uint h = 2166136261;
            foreach (char ch in i.Key) h = (h ^ ch) * 16777619;
            tastes[i] = t = 1 + Tuning.ClassTaste * (2 * new Random(Seed * 31 + (int)(h & 0x7fffffff)).NextDouble() - 1);
        }
        return t;
    }

    // ---------- Worth ----------

    /// <summary>The share of the targeting past its units' own sight that a fleet's aircraft supply: the curve of the
    /// scouting that lives to find the enemy over the scouting the fleet needs. A fleet that needs none, and has some,
    /// supplies it all.</summary>
    static double Scouting(Planning p, Tally t)
    {
        double need = t.Strike / 9 * p.ScoutPerNineStrike + t.GapScout;
        return need > 0 ? Curve(t.SafeScout / need) : t.SafeScout > 0 ? 1 : 0;
    }

    /// <summary>The curve every role and need is valued on: 1 - e^(-Tuning.PlanCurve × share filled). It rises steeply
    /// while the share is low and flattens near and beyond the whole size.</summary>
    static double Curve(double share) => 1 - Math.Exp(-Tuning.PlanCurve * Math.Max(0, share));

    /// <summary>The needs a fleet's own units create, and the reactions to the enemy it sees: each one's name, weight,
    /// how much is needed, and how much the fleet has. A need a fleet's units create weighs as much as the roles those
    /// units fill; a carrier's wing places share the carriers' weight, by their shares of the wing. A landing this map's
    /// war plan calls for, and the reactions, weigh 1.</summary>
    static IEnumerable<(string name, double weight, double need, double have)> Needs(Planning p, Tally t)
    {
        yield return ("escorts", t.CarrierWeight, 6 * t.Carriers, t.Warships);
        // Warships beyond the carriers' escorts, and missile boats, fight in groups of about 6. Each group needs a
        // documented group's protection from its own ships and a fighter station overhead, as far as the planned enemy's
        // missiles and bombs match the raid those groups were built to meet. A carrier group's fighters come from its
        // wing.
        double groups = Math.Max(0, t.Warships + t.Boats - 6 * t.Carriers) / 6;
        double cover = (t.Carriers * p.CarrierRef + groups * p.GroupRef) * p.Threat;
        double coverWeight = cover + p.ReactAir > 0 ? (cover * t.ShipWeight + p.ReactAir) / (cover + p.ReactAir) : 0;
        yield return ("escort cover", coverWeight, cover + p.ReactAir, t.Protection);
        yield return ("fighter cover", t.GroupWeight, groups * p.Threat, (t.LandCover + (1 - t.AtSea) * t.CarrierLandCover) / p.FighterRef);
        yield return ("submarines", t.CarrierWeight, 2 * t.Carriers, t.Submarines);
        double wing = t.WingCatapult + t.WingShort + t.WingHelicopter;
        foreach (var (slot, share) in WingSlots.Select(kv => (kv.Key, kv.Value)))
        {
            double need = t.WingCatapult * share.catapult + t.WingShort * share.shortDeck + t.WingHelicopter * share.helicopter;
            yield return (slot, wing > 0 ? t.CarrierWeight * need / wing : 0, need, t.Slots.GetValueOrDefault(slot));
        }
        // Lift past the troops to land carries no one (Worth).
        yield return ("landing", 1, p.TroopsToLift, t.Troops);
        yield return ("anti-submarine", 1, p.ReactAsw, t.Asw);
        // Sweepers for mines in the navy's way (FleetPlanner.MinesInTheWay).
        yield return ("minesweepers", 1, p.ReactMines, t.Sweepers);
    }

    /// <summary>The share of a role that counts: all of it, except that lift past the planned landing carries no
    /// one.</summary>
    static double Counted(Role r, double share) => r == Role.AmphibiousLift ? Math.Min(1, share) : share;

    /// <summary>How far a fleet fills a role that it fills as a whole (WholeFleet). Mines count only as far as the fleet's
    /// minelayers can lay them in Tuning.MineLayingTrips.</summary>
    static double WholeFill(Planning p, Tally t, Role r) => r switch
    {
        Role.Targeting => Scouting(p, t),
        Role.DefensiveMining => Curve(Math.Min(t.Minefields, t.MineLoad * Tuning.MineLayingTrips / Tuning.MinesPerField) / p.Size[(int)r]),
        // Supply counts for the share of their time the groups would spend going home to refill without it: a carrier
        // group in full, a warship by its trip's share of its endurance.
        Role.Replenishment => t.Carriers + t.SupplyNeed > 0
            ? Curve(t.Supply / (t.Carriers + t.SupplyNeed)) * (t.Carriers + 6 * t.SupplyNeed) / (t.Carriers + t.Warships)
            : 0,
        _ => 0,
    };

    /// <summary>The two strike roles, which share one requirement: the hits that sink the planned enemy. Missile boats hold
    /// a line across the approaches instead (RoleValue).</summary>
    static readonly Role[] StrikeRoles = { Role.AntiCarrierStrike, Role.LandStrike };

    /// <summary>
    /// The worth of the strike roles together. The hits they land fill one requirement, the roles in order of their
    /// weight: each role is worth its weight times the rise in the curve its hits make, after the hits of the roles before
    /// it. So the enemy is sunk once, and a navy fills its first strike role before the others.
    /// </summary>
    static double StrikeWorth(Planning p, double[] fill, int add = -1, double v = 0)
    {
        double worth = 0, hits = 0;
        foreach (var r in StrikeRoles.Where(r => p.Weight[(int)r] > 0).OrderByDescending(r => p.Weight[(int)r]))
        {
            int k = (int)r;
            double before = Curve(hits / p.Size[k]);
            hits += fill[k] + (k == add ? v : 0);
            worth += p.Weight[k] * (Curve(hits / p.Size[k]) - before);
        }
        return worth;
    }

    /// <summary>The weight a whole-fleet role takes: its doctrine weight, or more where the units that need it serve
    /// roles that weigh more. Scouting serves the fleet's strikers; supply serves its ships.</summary>
    static double WholeWeight(Planning p, Tally t, Role r) => r switch
    {
        Role.Targeting => Math.Max(p.Weight[(int)r], t.StrikeWeight),
        Role.Replenishment => Math.Max(p.Weight[(int)r], t.ShipWeight),
        _ => p.Weight[(int)r],
    };

    /// <summary>
    /// What a fleet is worth to its planner, as it weighs one purchase against the fleet as it stands (basis): each role's
    /// weight times the curve of how far it is filled, the strike roles together (StrikeWorth), and each need's weight
    /// times the curve of how far it is met. A need counts only if the basis has it: a purchase gains nothing from meeting
    /// a need it creates itself, and one that raises a need without meeting it lowers the worth. The next purchase weighs
    /// the raised need in full.
    /// </summary>
    static double Worth(Planning p, Tally t, Tally basis)
    {
        double worth = StrikeWorth(p, t.Fill);
        foreach (var r in SizedRoles)
        {
            if (p.Weight[(int)r] <= 0 || StrikeRoles.Contains(r)) continue;
            worth += WholeFleet(r) ? WholeWeight(p, t, r) * WholeFill(p, t, r) : p.Weight[(int)r] * Curve(Counted(r, t.Fill[(int)r] / p.Size[(int)r]));
        }
        foreach (var ((name, weight, need, have), (_, _, basisNeed, _)) in Needs(p, t).Zip(Needs(p, basis), (a, b) => (a, b)))
            if (need > 0 && basisNeed > 0 && weight > 0) worth += weight * Curve((name == "landing" ? Math.Min(have, need) : have) / need);
        return worth;
    }

    /// <summary>
    /// Adds n of a class to a fleet's tally, and puts them in the role where they add most worth, if any. A purchase being
    /// weighed counts times the campaign's taste for its class; what is bought or held counts in full. An aircraft that
    /// searches for the maritime patrol role does not also scout for the fleet's strikers: it does whichever adds more.
    /// </summary>
    void AddTo(Planning p, Tally t, Item i, int n, double taste = 1)
    {
        if (!p.Shares.TryGetValue(i, out var s)) p.Shares[i] = s = ShareOf(p, i);
        double targetingBefore = s.Scout > 0 ? WholeWeight(p, t, Role.Targeting) * WholeFill(p, t, Role.Targeting) : 0;
        t.Add(i, s, n);
        double scouting = Scouting(p, t);
        int best = -1;
        double gain = 0, value = 0;
        double strikeNow = StrikeWorth(p, t.Fill);
        foreach (var r in SizedRoles)
        {
            int k = (int)r;
            if (WholeFleet(r) || p.Weight[k] <= 0) continue;
            double v = n * RoleValue(p, i, r, scouting) * taste;
            if (v <= 0) continue;
            double g = StrikeRoles.Contains(r) ? StrikeWorth(p, t.Fill, k, v) - strikeNow
                : p.Weight[k] * (Curve(Counted(r, (t.Fill[k] + v) / p.Size[k])) - Curve(Counted(r, t.Fill[k] / p.Size[k])));
            if (g > gain) (best, gain, value) = (k, g, v);
        }
        if (best == (int)Role.MaritimePatrol && s.Scout > 0)
        {
            double targetingGain = WholeWeight(p, t, Role.Targeting) * WholeFill(p, t, Role.Targeting) - targetingBefore;
            if (gain >= targetingGain) { t.Scout -= n * s.Scout; t.SafeScout -= n * s.SafeScout; }
            else best = -1;
        }
        if (best >= 0) t.Fill[best] += value;
        t.AddWeight(i, s, n, best >= 0 ? p.Weight[best] : 0, best >= 0 && (StrikeRoles.Contains((Role)best) || (Role)best == Role.MissileBoats));
    }
}
