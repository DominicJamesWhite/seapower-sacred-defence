using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The chance a striking unit reaches the point where it fires, against a defended group. The game's scores measure what
/// a unit does once it fires, not whether it lives to fire. A unit that must close inside the defence's weapons is shot
/// at on the way in and out; one that fires from beyond them is not (tools/research/force-mix-costs.md).
/// <para>A unit fires only as far as it can locate its target: by its own radar to the horizon, by a submarine's sonar
/// or periscope, or further where the navy's aircraft find the group for it (the scouting share). Any aircraft scouts, by
/// the game's scout score for it: patrol and early-warning aircraft, fighters and bombers alike
/// (tools/research/submarine-attack.md).</para>
/// <para>A ship or aircraft: reach = e^(-Σ shots × kill rate × distance inside the defender's reach ÷ that reach), over
/// each defender, its shots shared over the raid. A submarine: the share of encounters in which it can get ahead of the
/// group, times e^(-Σ detections × kill rate), at the speed that serves it best (SubReach).</para>
/// <para>A starting navy plans against the planner's two documented carrier groups, each counted separately and the two
/// chances averaged. Monthly buying plans against the human's fleet as the computer sees it (EnemyDefence).</para>
/// </summary>
public partial class Campaign
{
    /// <summary>One defender in a group, and how many of it.</summary>
    sealed class GroupDefender
    {
        public readonly Item Item;
        public readonly double Count;
        public GroupDefender(Item item, double count) { Item = item; Count = count; }
    }

    /// <summary>A group a striker meets: its defenders, its speed, the noise of its loudest ship at that speed, and the
    /// share of its sea deep enough for a convergence zone.</summary>
    sealed class Defence
    {
        public List<GroupDefender> Members = new List<GroupDefender>();
        public double Knots, LoudDb, Deep;
    }

    List<Defence> referenceGroups;
    readonly Dictionary<(Item, double), double> reachOf = new Dictionary<(Item, double), double>();

    /// <summary>
    /// The documented carrier groups, with their anti-submarine aircraft and a direct-support attack submarine each: a
    /// US carrier with the CBO's 1977 escorts, 24 F-14A fighters, 10 S-3A, 6 SH-3H and an SH-2F on each Belknap and
    /// Spruance; and a Kiev with its 1985 escorts, 13 Yak-38 and a Ka-25 for each of 8 decks.
    /// </summary>
    List<Defence> ReferenceGroups()
    {
        if (referenceGroups != null) return referenceGroups;
        Defence Group(params (string key, int n)[] parts) => MakeDefence(parts
            .Select(x => (item: Catalogue.FirstOrDefault(i => i.Key == x.key), x.n)).Where(x => x.item != null)
            .Select(x => new GroupDefender(x.item, x.n)).ToList(), null);
        return referenceGroups = new List<Defence>
        {
            Group(("usn_cv_kitty_hawk", 1), ("usn_cg_leahy", 1), ("usn_cg_belknap", 1), ("usn_dd_spruance", 3), ("usn_f-14a", 24),
                  ("usn_s-3a", 10), ("usn_sh-3h", 6), ("usn_sh-2f", 4), ("usn_ssn_sturgeon_72", 1)),
            Group(("wp_takr_kiev", 1), ("wp_bpk_kara", 3), ("wp_rkr_kresta1", 1), ("wp_skr_krivak1", 2), ("wp_yak-38", 13),
                  ("wp_ka-25", 8), ("wp_ssn_victor1", 1)),
        }.Where(g => g.Members.Count > 0).ToList();
    }

    /// <summary>A group of defenders sailing at its warships' cruising speed, or at the carrier's if it has one.</summary>
    Defence MakeDefence(List<GroupDefender> members, double? knots)
    {
        var ships = members.Where(d => d.Item.IsSurface).ToList();
        var lead = ships.FirstOrDefault(d => d.Item.IsCarrier);
        double speed = knots ?? (lead != null && lead.Item.CruiseKnots > 0 ? lead.Item.CruiseKnots
            : ships.Where(d => d.Item.CruiseKnots > 0).Select(d => d.Item.CruiseKnots).DefaultIfEmpty(Tuning.TypicalTransitKnots).Average());
        return new Defence
        {
            Members = members,
            Knots = speed,
            LoudDb = ships.Select(d => NoiseDb(d.Item, speed)).DefaultIfEmpty(Tuning.SonarReferenceDb).Max(),
            Deep = DeepShare(),
        };
    }

    /// <summary>
    /// Share of the theatre's sea deep enough for a convergence zone: a smooth step at Tuning.ConvergenceDepthM, over
    /// Tuning.ConvergenceDepthSpreadM, averaged over its sea areas. Sound needs deep water to dive and come back up.
    /// </summary>
    double DeepShare()
    {
        var seas = Theatre.SeaAreas.ToList();
        return seas.Count == 0 ? 0 : seas.Average(a => 1 / (1 + Math.Exp(-(Theatre.Areas[a].DepthM - Tuning.ConvergenceDepthM) / Tuning.ConvergenceDepthSpreadM)));
    }

    /// <summary>The chance a unit of a class reaches its firing point against the documented carrier groups, from 0 to 1,
    /// when the navy's aircraft supply the given share of the targeting it cannot do itself.</summary>
    public double StrikeReach(Item i, double scouting = 0)
    {
        var key = (i, Math.Round(scouting, 3));
        if (!reachOf.TryGetValue(key, out var r)) reachOf[key] = r = StrikeReach(i, ReferenceGroups(), 1, key.Item2);
        return r;
    }

    /// <summary>The chance against each documented group in turn, for the console's checks.</summary>
    public double[] StrikeReachByGroup(Item i, double scouting = 0) =>
        ReferenceGroups().Select(g => StrikeReach(i, new List<Defence> { g }, 1, scouting)).ToArray();

    /// <summary>The chance a unit of a class reaches its firing point against groups of defenders, averaged over the
    /// groups, from 0 to 1. Every defender counts seen times over. 1 for a class that does not strike ships from the sea
    /// or the air.</summary>
    static double StrikeReach(Item i, List<Defence> groups, double seen, double scouting)
    {
        if (groups.Count == 0 || !(i.IsAircraft || i.IsSurface || i.IsSubmarine)) return 1;
        return groups.Average(g =>
        {
            if (i.IsSubmarine) return SubReach(i, g, seen, scouting);
            double firing = FiringKm(i, g, scouting);
            return Math.Exp(-seen * g.Members.Sum(d => i.IsAircraft ? AirHazard(i, d, firing) : SurfaceHazard(i, d, firing)));
        });
    }

    /// <summary>The chance an aircraft lives to find a group: it must come within its own sight of it.</summary>
    static double ScoutReach(Item i, List<Defence> groups, double seen) =>
        groups.Count == 0 ? 1 : groups.Average(g => Math.Exp(-seen * g.Members.Sum(d => AirHazard(i, d, OwnSightKm(i, g)))));

    /// <summary>
    /// The enemy's average group, as a raid meets it: its warships split into groups of about 6, as the documented
    /// groups sail, each with an equal share of its fighters and anti-submarine aircraft. A navy with fewer than 6 ships
    /// sails them as one group. With no ships, its aircraft alone defend.
    /// </summary>
    Defence EnemyDefence(Side side)
    {
        var held = Enemy(side).Afloat.Where(u => !u.Item.IsFixedSite).ToList();
        double groups = Math.Max(1, held.Count(u => u.Item.IsWarship) / 6.0);
        var members = held.Where(u => u.Item.IsWarship
                                      || u.Item.IsAircraft && (u.Item.LoadOf(WeaponClass.AntiAir) > 0 || u.Item.LoadOf(WeaponClass.AntiSub) > 0))
                          .GroupBy(u => u.Item).Select(g => new GroupDefender(g.Key, g.Count() / groups)).ToList();
        return MakeDefence(members, null);
    }

    // ---------- Finding the target ----------

    /// <summary>A unit's noise in dB at a speed, or Tuning.SonarReferenceDb where the game gives none.</summary>
    static double NoiseDb(Item i, double knots) =>
        i.Noise.BaseDb > 0 ? i.Noise.BaseDb + i.Noise.FlowDbPerKnot * knots : Tuning.SonarReferenceDb;

    /// <summary>How far a passive sonar rated to hear a reference noise at rated km hears a noise of db, as the rules count
    /// spreading (WeaponReach.HearsKm), before the paths sound takes limit it.</summary>
    static double SpreadKm(double ratedKm, double db) => ratedKm * Math.Pow(10, (db - Tuning.SonarReferenceDb) / 20);

    /// <summary>
    /// How far a passive sonar hears in the sea, when spreading alone would let it hear h km. Sound reaches a listener by
    /// the direct path out to Tuning.DirectPathKm, and in deep water at the first convergence zone,
    /// Tuning.ConvergenceZoneKm out. Each path's reach grows with h and levels off at the path's own reach:
    /// R_dp × (1 - e^(-h ÷ R_dp)) + deep × (R_cz - R_dp) × (1 - e^(-h ÷ R_cz)).
    /// </summary>
    static double PathKm(double h, double deep) =>
        Tuning.DirectPathKm * (1 - Math.Exp(-h / Tuning.DirectPathKm))
        + deep * (Tuning.ConvergenceZoneKm - Tuning.DirectPathKm) * (1 - Math.Exp(-h / Tuning.ConvergenceZoneKm));

    /// <summary>How far a unit locates a group's ships by itself: an aircraft by its sea-search radar to its horizon, or
    /// by eye; a submarine by its sonar or periscope; a ship or battery by its radar to its horizon. These are the war
    /// rules' own limits on sight (CampaignClock.Reach).</summary>
    static double OwnSightKm(Item i, Defence g)
    {
        if (i.IsAircraft) return i.SurfaceRadarKm > 0 ? Math.Min(i.SurfaceRadarKm, Tuning.AircraftHorizonKm) : Tuning.AircraftEyeKm;
        if (i.IsSubmarine) return Math.Max(PathKm(SpreadKm(i.SonarPassiveKm, g.LoudDb), g.Deep), Tuning.SubmarineHorizonKm);
        return Math.Min(i.SurfaceRadarKm, i.IsShore ? Tuning.ShoreHorizonKm : Tuning.ShipHorizonKm);
    }

    /// <summary>The reach of a unit's anti-ship missiles in km, or of its anti-ship rounds for an aircraft.</summary>
    static double MissileKm(Item i) => i.IsAircraft ? i.RangeOf(WeaponClass.AntiShip) : i.AntiShipMissile.Rounds > 0 ? i.AntiShipMissile.RangeKm : 0;

    /// <summary>How far a missile is fired: as far as the unit locates the target itself, and the scouting share of the
    /// rest of its reach.</summary>
    static double LocatedKm(double missileKm, double ownKm, double scouting)
    {
        double own = Math.Min(missileKm, ownKm);
        return own + scouting * (missileKm - own);
    }

    /// <summary>Where a ship or aircraft fires from: a bomber over the target; otherwise its missiles as far as they are
    /// located, or its torpedoes or guns, whichever reaches furthest.</summary>
    static double FiringKm(Item i, Defence g, double scouting)
    {
        if (i.IsAircraft) return i.Overfly ? 0 : LocatedKm(MissileKm(i), OwnSightKm(i, g), scouting);
        double torpedo = i.Torpedo.Rounds > 0 ? Math.Min(i.Torpedo.RangeKm, OwnSightKm(i, g)) : 0;
        return Math.Max(Math.Max(LocatedKm(MissileKm(i), OwnSightKm(i, g), scouting), torpedo), i.Gun.RangeKm);
    }

    /// <summary>The gap between where a unit's missiles reach and where it locates a target itself, in km: what scouts
    /// must cover for it to fire at full reach.</summary>
    double TargetingGapKm(Item i)
    {
        var g = ReferenceGroups().FirstOrDefault();
        return g == null ? 0 : Math.Max(0, MissileKm(i) - OwnSightKm(i, g));
    }

    // ---------- Ships and aircraft ----------

    /// <summary>
    /// Kill rate a defender puts on one surface attacker that fires from a distance. Each hit does the round's power ÷
    /// Tuning.WarheadPerHitPoint of damage against the attacker's hit points, so the expected share of the attacker
    /// destroyed per shot is the hit chance times that. Missiles hit at Tuning.MissileReachChance. Shells hit at the
    /// game's own chance for a gun against a target low over the sea clutter (PointValueWeaponScorer.GunShellPk), and
    /// fire for the minutes the attacker spends inside their reach at its top speed.
    /// </summary>
    static double SurfaceHazard(Item i, GroupDefender d, double firing)
    {
        double hitPoints = Tuning.HitPointsBase + i.Displacement / Tuning.TonnesPerHitPoint;
        double knots = i.TopKnots > 0 ? i.TopKnots : Tuning.TypicalTransitKnots;
        double raid = Tuning.ReferenceSurfaceRaid;
        double hazard = 0;

        double missileKm = d.Item.RangeOf(WeaponClass.AntiShip);
        if (missileKm > firing && d.Item.LoadOf(WeaponClass.AntiShip) > 0)
        {
            double shots = d.Count * d.Item.LoadOf(WeaponClass.AntiShip) / raid;
            double perShot = Tuning.MissileReachChance * d.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint / hitPoints;
            hazard += shots * perShot * 2 * (missileKm - firing) / missileKm;
        }
        double gunKm = d.Item.Gun.RangeKm;
        if (gunKm > firing && d.Item.Gun.RoundsPerMinute > 0)
        {
            double minutes = 2 * (gunKm - firing) / (knots * Tuning.KmPerNauticalMile) * 60;
            double shots = d.Count * d.Item.Gun.RoundsPerMinute * minutes / raid;
            hazard += shots * GunHitChance(knots) * d.Item.Gun.Power / Tuning.WarheadPerHitPoint / hitPoints;
        }
        return hazard;
    }

    /// <summary>The game's chance a shell hits a target low over the sea: (100 - knots ÷ 10) × 0.5, less 20 for a target in
    /// the clutter, as a percentage ÷ 10 (PointValueWeaponScorer.GunShellPk). About 2.8% for a boat at 40 knots.</summary>
    static double GunHitChance(double knots) => Math.Max(0, (100 - knots / 10) * 0.5 - 20) / 10 / 100;

    /// <summary>
    /// Kill rate a defender puts on one aircraft that comes within firing km of the group. A ship fires
    /// Tuning.SamsPerAircraft anti-air missiles at each aircraft through each of its guidance channels. A fighter fires
    /// its air-to-air load, out to its combat radius from the group. Each missile kills at the rules' chance.
    /// </summary>
    static double AirHazard(Item i, GroupDefender d, double firing)
    {
        double raid = Tuning.ReferenceAirRaid;
        if (d.Item.IsAircraft)
        {
            double reach = d.Item.RadiusKm + d.Item.RangeOf(WeaponClass.AntiAir);
            if (reach <= firing || d.Item.LoadOf(WeaponClass.AntiAir) <= 0) return 0;
            double shots = d.Count * d.Item.LoadOf(WeaponClass.AntiAir) / raid;
            return shots * -Math.Log(1 - Tuning.AamKillChance) * 2 * (reach - firing) / reach;
        }
        double samKm = d.Item.RangeOf(WeaponClass.AntiAir);
        if (samKm <= firing || d.Item.LoadOf(WeaponClass.AntiAir) <= 0) return 0;
        int channels = d.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall;
        double samShots = d.Count * Math.Min(d.Item.LoadOf(WeaponClass.AntiAir), channels * Tuning.SamsPerAircraft * raid) / raid;
        return samShots * -Math.Log(1 - Tuning.SamKillAircraftChance) * 2 * (samKm - firing) / samKm;
    }

    // ---------- Submarines ----------

    /// <summary>
    /// The chance a submarine reaches its firing point against a group, at the approach speed that serves it best.
    /// <list type="bullet">
    /// <item>It finds the group as far as it hears the group's loudest ship, sees it through the periscope, or picks up
    /// its radars by intercept receiver to the ship's horizon. It locates a target for its weapons only by sonar or
    /// periscope. Torpedoes run at their fast setting, to catch a moving group.</item>
    /// <item>A group faster than the submarine can be reached only from a wedge ahead of it, whose edges lie at asin(the
    /// submarine's speed ÷ the group's) to its course and touch the circle of the submarine's firing range: the share of
    /// encounters that lead to a firing position is sin(that angle + asin(firing range ÷ finding range)).</item>
    /// <item>A diesel boat starts the approach with its battery anywhere between Tuning.SnorkelAtCharge and full, as the
    /// game's submarines keep it, and drains it as the game does (Item.BatteryHours). Once it is flat, the boat
    /// snorkels for the rest of the approach (SnorkelHours): no faster than its snorkel speed, as loud as its diesels,
    /// and with its mast up where the group's aircraft can see it by radar (MastHazard).</item>
    /// <item>The group's ships and submarines find it by the war rules' own search chance, and its aircraft by the
    /// area they sweep over the area they search, each while it is inside their reach. Each find leads to an attack
    /// that hits at Tuning.TorpedoHitChance.</item>
    /// <item>A submarine that must surface to fire missiles stays up Tuning.SurfacedLaunchHours, where the group's
    /// aircraft search for it by radar.</item>
    /// </list>
    /// tools/research/submarine-attack.md gives the sources.
    /// </summary>
    static double SubReach(Item i, Defence g, double seen, double scouting)
    {
        double hears = PathKm(SpreadKm(i.SonarPassiveKm, g.LoudDb), g.Deep);
        double own = Math.Max(hears, Tuning.SubmarineHorizonKm);
        double finds = Math.Max(own, i.SonarKinds.Contains("intercept") ? Tuning.ShipHorizonKm : 0);
        double torpedoKm = i.Torpedo.RangeFastKm > 0 ? i.Torpedo.RangeFastKm : i.Torpedo.RangeKm;
        double torpedo = i.Torpedo.Rounds > 0 ? Math.Min(torpedoKm, own) : 0;
        double missile = i.AntiShipMissile.Rounds > 0 ? LocatedKm(i.AntiShipMissile.RangeKm, own, scouting) : 0;
        double firing = Math.Max(torpedo, missile);
        bool surfaces = missile > torpedo && Tuning.SurfacedLaunch.Contains(i.Key);
        double finding = Math.Max(finds, firing);
        double groupKmh = g.Knots * Tuning.KmPerNauticalMile;
        double top = i.TopKnots > 0 ? i.TopKnots : Tuning.SubQuietKnots;

        double best = 0;
        for (double u = 2; u <= Math.Max(2, top); u++)
        {
            double approachHours = finding / Math.Max(1e-9, groupKmh);
            double snorkel = SnorkelHours(i, u, approachHours);
            double share = approachHours > 0 ? snorkel / approachHours : 0;
            double slow = i.Battery != null && i.Battery.SnorkelKnots > 0 ? Math.Min(u, i.Battery.SnorkelKnots) : u;
            double held = u * (1 - share) + slow * share;
            double wedge = held < g.Knots ? Math.Asin(held / g.Knots) : Math.PI / 2;
            double ahead = Math.Sin(Math.Min(Math.PI / 2, wedge + Math.Asin(Math.Min(1, firing / Math.Max(1e-9, finding)))));
            // Snorkelling, the game swaps the boat's base noise for its diesels' and adds the flow noise of its speed.
            double loud = i.Battery?.SnorkelDb ?? 0;
            double hazard = g.Members.Sum(d => (1 - share) * SubHazard(i, d, u, firing, g, NoiseDb(i, u))
                                               + (share > 0 ? share * SubHazard(i, d, slow, firing, g, loud > 0 ? loud + i.Noise.FlowDbPerKnot * slow : NoiseDb(i, slow)) + MastHazard(d, g, firing, snorkel) : 0)
                                               + (surfaces ? SurfacedHazard(d, g, firing) : 0));
            best = Math.Max(best, ahead * Math.Exp(-seen * hazard));
        }
        return best;
    }

    /// <summary>
    /// Hours a diesel boat can expect to snorkel during an approach of that many hours at u knots. Its battery holds a
    /// charge c, anywhere between Tuning.SnorkelAtCharge and Tuning.FullCharge, and lasts c × Item.BatteryHours(u); it
    /// snorkels for whatever of the approach is left. Averaged over c, with a the lowest charge, b the highest, T the
    /// battery hours and c* = hours ÷ T: none when c* ≤ a; T × (c* - a)² ÷ (2 × (b - a)) between; hours - T × (a + b) ÷ 2
    /// when c* ≥ b. None for a nuclear boat.
    /// </summary>
    static double SnorkelHours(Item i, double u, double hours)
    {
        if (i.Nuclear || i.Battery == null) return 0;
        double t = i.BatteryHours(u);
        if (double.IsInfinity(t) || t <= 0) return 0;
        double a = Tuning.SnorkelAtCharge, b = Tuning.FullCharge, c = hours / t;
        if (c <= a) return 0;
        return c >= b ? hours - t * (a + b) / 2 : t * (c - a) * (c - a) / (2 * (b - a));
    }

    /// <summary>Kill rate the group's aircraft put on a submarine snorkelling for that many hours outside its firing
    /// range: each with a radar the game lets see periscopes, and an anti-submarine weapon, sweeps a lane twice its reach
    /// against a raised mast (Item.MastRadarKm) wide, as RadarSweep counts. Ships' radars see a mast only 5 to 12 km
    /// off, inside most submarines' firing range, so they are left out.</summary>
    static double MastHazard(GroupDefender d, Defence g, double firing, double hours)
    {
        var def = d.Item;
        if (!def.IsAircraft || def.MastRadarKm <= 0 || def.LoadOf(WeaponClass.AntiSub) + def.CloseAntiSub.Rounds <= 0) return 0;
        return RadarSweep(d, firing, def.MastRadarKm, hours);
    }

    /// <summary>
    /// Area an hour in km² an aircraft of a class finds raised masts in, times the kill rate of a find: the lane twice
    /// its radar's reach against a mast (Item.MastRadarKm) wide, cut by the sea's clutter, at its search speed, for the
    /// Tuning.AswAirborneShare of the time it is searching. 0 for an aircraft whose radar cannot see a mast or with no
    /// anti-submarine weapon.
    /// </summary>
    static double MastSweep(Item def, double clutter) =>
        !def.IsAircraft || def.MastRadarKm <= 0 || def.LoadOf(WeaponClass.AntiSub) + def.CloseAntiSub.Rounds <= 0 ? 0
        : Tuning.AswAirborneShare * 2 * def.MastRadarKm * clutter * def.StationKnots * Tuning.KmPerNauticalMile * KillRate;

    /// <summary>The share of a radar's reach against a mast left in a sea state: the game divides the mast's echo by
    /// 10^(sea state ÷ 10), and reach goes as the fourth root of the echo.</summary>
    static double MastClutter(int seaState) => Math.Pow(10, -seaState / 40.0);

    /// <summary>MastClutter averaged over this month's realistic sea-state distribution in the theatre.</summary>
    double ExpectedMastClutter()
    {
        var (rough, severe) = Theatre.RoughSeas(MonthOfYear);
        double calmClutter = Theatre.RoughChance.All(r => r <= 0) ? MastClutter(2) : MastClutter(3);
        return (1 - rough) * calmClutter + (rough - severe) * MastClutter(6) + severe * MastClutter(7);
    }

    /// <summary>The theatre's sea, in km²: each sea area's width squared.</summary>
    double SeaAreaKm2() => Math.Max(1, Theatre.SeaAreas.Sum(a => Theatre.Areas[a].WidthKm * Theatre.Areas[a].WidthKm));

    /// <summary>Kill rate from one find: an attack that hits at Tuning.TorpedoHitChance.</summary>
    static double KillRate => -Math.Log(1 - Tuning.TorpedoHitChance);

    /// <summary>
    /// Kill rate a defender puts on a submarine approaching at u knots to fire from firing km.
    /// <list type="bullet">
    /// <item>A ship or submarine hears it as far as its passive sonar does over the paths sound takes, or a ship's active
    /// sonar reaches. It searches every 10 minutes the submarine is inside that range, going in and coming out, with the
    /// war rules' chance: Tuning.SonarSearchChance × (1 - e^(-range ÷ (mean distance × Tuning.SonarMarginScale))).</item>
    /// <item>An aircraft sweeps a lane twice its detection range wide at its search speed, over its zone round the group:
    /// Tuning.InnerAswZoneKm for helicopters, Tuning.MiddleAswZoneKm for fixed-wing aircraft. Finds are the area swept
    /// over the zone's area (Koopman). Tuning.AswAirborneShare of them are searching at once. A dipping helicopter
    /// searches at Tuning.DippingSearchKmh.</item>
    /// </list>
    /// Only defenders with anti-submarine weapons count, or torpedoes for a submarine.
    /// </summary>
    static double SubHazard(Item i, GroupDefender d, double u, double firing, Defence g, double db)
    {
        var def = d.Item;
        double closing = (g.Knots + u) * Tuning.KmPerNauticalMile;
        if (def.IsAircraft)
        {
            if (def.LoadOf(WeaponClass.AntiSub) + def.CloseAntiSub.Rounds <= 0) return 0;
            bool helicopter = def.Kind == "helicopter";
            double zone = helicopter ? Tuning.InnerAswZoneKm : Tuning.MiddleAswZoneKm;
            double inside = 2 * Math.Max(0, zone - firing) / closing;
            double width = Math.Max(PathKm(SpreadKm(Math.Max(def.SonobuoyKm, def.SonarPassiveKm), db), g.Deep), def.SonarActiveKm);
            double speed = def.SonarKinds.Contains("dipping") ? Tuning.DippingSearchKmh : def.StationKnots * Tuning.KmPerNauticalMile;
            return d.Count * Tuning.AswAirborneShare * 2 * width * speed * inside / (Math.PI * zone * zone) * KillRate;
        }
        int rounds = def.IsSubmarine ? def.Torpedo.Rounds : def.LoadOf(WeaponClass.AntiSub) + def.CloseAntiSub.Rounds;
        if (rounds <= 0) return 0;
        double hears = Math.Max(PathKm(SpreadKm(def.SonarPassiveKm, db), g.Deep), def.IsSubmarine ? 0 : def.SonarActiveKm);
        if (hears <= firing) return 0;
        double hours = 2 * (hears - firing) / closing;
        double mean = (hears + firing) / 2;
        return d.Count * 6 * Tuning.SonarSearchChance * (1 - Math.Exp(-hears / (mean * Tuning.SonarMarginScale))) * hours * KillRate;
    }

    /// <summary>Kill rate the group's aircraft put on a submarine on the surface to fire missiles from firing km: each with
    /// a sea-search radar and a weapon sweeps a lane twice its radar's reach wide while the submarine is up, as SubHazard
    /// counts aircraft. A submarine beyond the aircraft's zone is seen only by the edge of its radar, falling to none at a
    /// radar's reach past the zone.</summary>
    static double SurfacedHazard(GroupDefender d, Defence g, double firing)
    {
        var def = d.Item;
        if (!def.IsAircraft || def.SurfaceRadarKm <= 0 || def.LoadOf(WeaponClass.AntiSub) + def.LoadOf(WeaponClass.AntiShip) <= 0) return 0;
        return RadarSweep(d, firing, Math.Min(def.SurfaceRadarKm, Tuning.AircraftHorizonKm), Tuning.SurfacedLaunchHours);
    }

    /// <summary>Kill rate from aircraft searching their zone round the group by radar for that many hours, each sweeping
    /// a lane twice the radar's reach wide at its search speed, as SubHazard counts aircraft. A submarine beyond the zone
    /// is seen only by the edge of the radar, falling to none at the radar's reach past the zone.</summary>
    static double RadarSweep(GroupDefender d, double firing, double width, double hours)
    {
        var def = d.Item;
        double zone = def.Kind == "helicopter" ? Tuning.InnerAswZoneKm : Tuning.MiddleAswZoneKm;
        double speed = def.StationKnots * Tuning.KmPerNauticalMile;
        double covered = Math.Max(0, Math.Min(1, (zone + width - firing) / width));
        return covered * d.Count * Tuning.AswAirborneShare * 2 * width * speed * hours / (Math.PI * zone * zone) * KillRate;
    }
}
