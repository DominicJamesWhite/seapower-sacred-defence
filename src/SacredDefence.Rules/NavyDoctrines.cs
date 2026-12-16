using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The jobs a navy is bought for, numbered as in tools/research/navy-roles.md. Coastal guns are split from shore anti-ship
/// missiles. The strategic deterrent (1) and self-defence against missiles (12) are not roles here: no ballistic-missile
/// submarine is in the catalogue, and self-defence is part of every ship's chance to survive.
/// </summary>
public enum Role
{
    DeterrentProtection = 2, AntiCarrierStrike = 3, Targeting = 4, SubmarineBarrier = 5, SeaLaneAttack = 6, ConvoyEscort = 7,
    CarrierAir = 8, AreaAirDefence = 9, EarlyWarning = 10, FighterCover = 11, SurfaceAction = 13, MissileBoats = 14,
    ShoreMissiles = 15, CoastalSubmarines = 16, LandStrike = 17, MaritimePatrol = 18, OffensiveMining = 19,
    DefensiveMining = 20, MineCountermeasures = 21, AmphibiousLift = 22, Replenishment = 23, BaseAirDefence = 24,
    CoastalGuns = 25,
}

/// <summary>The job a place in a formation needs done. Each place takes the class that does its job best for its cost
/// (Campaign.JobScore); a class that cannot do the job cannot fill it.</summary>
public enum Job
{
    Carrier, AirDefenceEscort, AntiSubEscort, Escort, StrikeShip, AttackSubmarine, CoastalSubmarine, MissileBoat,
    StrikeAircraft, Fighter, PatrolAircraft, Reconnaissance, EarlyWarning, AntiSubHelicopter, Minesweeper, Minefield,
    Supply, Landing, ShoreMissile, CoastalGun, SamSite,
}

/// <summary>
/// A formation a navy buys whole: its places, each a job and how many. The first place leads it: the planner weighs one
/// formation for each class that can lead it. A carrier brings the air wing its deck carries (Campaign.WingSlots).
/// </summary>
public sealed class Formation
{
    public string Name;
    public (Job job, int count)[] Places;
    public string Source;
}

/// <summary>
/// The enemy a doctrine plans against. The planner builds its navy with the planning navy's own money, to its doctrine
/// and from its suppliers (Campaign.PlannedEnemy), never from the player's fleet. Its fixed list is the reference threat:
/// the force the sources give, which the enemy's own planning uses, and which stands in if its suppliers can buy nothing.
/// </summary>
public sealed class PlannedOpponent
{
    public string Name;
    /// <summary>The doctrine the planner builds the enemy's navy to, with the planning navy's own money, and the suppliers
    /// that equip it. A richer navy so faces a richer enemy, and a richer enemy is a broader one.</summary>
    public string Doctrine;
    public string[] Suppliers;
    public (string key, int count)[] Force;
    /// <summary>Where the force comes from, or why it was chosen.</summary>
    public string Source;
}

/// <summary>
/// What a doctrine's war plan commits at once, whatever the map: carrier groups at sea, convoys escorted and troops
/// landed. Distances, the sea to search and the crossings to bar come from the map (Campaign.NewPlanning).
/// </summary>
public sealed class PlannedGeography
{
    public string Name;
    /// <summary>Carrier groups it keeps at sea, and the aircraft each carries.</summary>
    public double CarrierStations, CarrierWing;
    /// <summary>Convoys it escorts at sea at once.</summary>
    public double Convoys;
    /// <summary>Troops its planned landing puts ashore.</summary>
    public double Troops;
    public string Source;
}

/// <summary>
/// A navy's doctrine: the war it planned for. Its roles, in order of priority, its planned opponent and its planned
/// geography. The computer's planner sizes each role from these, and buys the purchase that adds most worth for what it
/// takes (see Campaign.Worth). One list serves both sides. The research is in tools/research/navy-roles.md.
/// </summary>
public sealed class NavyDoctrine
{
    public string Name;
    /// <summary>The navy and years it is based on.</summary>
    public string Basis;
    /// <summary>Its role order is a reading of the force a navy bought, from secondary or partial sources, not a stated
    /// plan.</summary>
    public bool Weak;
    public PlannedOpponent Opponent;
    public PlannedGeography Geography;
    /// <summary>Roles by priority: the first is most important.</summary>
    public Role[] Roles;
    /// <summary>The formations the navy buys, whole. Their worth is what their units add to the doctrine's roles.</summary>
    public Formation[] Formations;

    /// <summary>
    /// Roles in a general order of importance, for the roles a doctrine does not list: a navy with money past its
    /// doctrine covers first what keeps its ships alive and its waters watched, then the rest. A design choice.
    /// </summary>
    static readonly Role[] GeneralOrder =
    {
        Role.AreaAirDefence, Role.FighterCover, Role.MaritimePatrol, Role.ConvoyEscort, Role.MineCountermeasures,
        Role.CoastalSubmarines, Role.MissileBoats, Role.ShoreMissiles, Role.LandStrike, Role.EarlyWarning,
        Role.BaseAirDefence, Role.Targeting, Role.Replenishment, Role.DefensiveMining, Role.SubmarineBarrier,
        Role.CoastalGuns, Role.AntiCarrierStrike, Role.CarrierAir, Role.AmphibiousLift,
    };

    /// <summary>
    /// The weight of a role: 1 ÷ k for the role at priority k. Roles the doctrine does not list follow its own, in the
    /// general order (GeneralOrder): the first gets half the weight of the doctrine's last role, and each after it half
    /// the one before. Together they weigh less than the doctrine's last role, so they never outweigh the doctrine, and a
    /// navy spends on them only what its own roles leave.
    /// </summary>
    public double Weight(Role r)
    {
        int k = Array.IndexOf(Roles, r);
        if (k >= 0) return 1.0 / (k + 1);
        int j = Array.IndexOf(GeneralOrder.Where(x => !Roles.Contains(x)).ToArray(), r);
        return j < 0 ? 0 : 1.0 / Roles.Length * Math.Pow(0.5, j + 1);
    }

    // ---------- Planned opponents ----------

    static readonly PlannedOpponent UsCarrierGroup = new()
    {
        Name = "US carrier group", Doctrine = "Forward Maritime Strategy", Suppliers = new[] { "USA" },
        Force = new[] { ("usn_cv_kitty_hawk", 1), ("usn_cg_leahy", 1), ("usn_cg_belknap", 1), ("usn_dd_spruance", 3), ("usn_f-14a", 24),
                        ("usn_s-3a", 10), ("usn_sh-3h", 6), ("usn_sh-2f", 4), ("usn_ssn_sturgeon_72", 1) },
        Source = "CBO 1977 escorts; air wing as in tools/research/group-air-defence.md",
    };

    static readonly PlannedOpponent KievGroup = new()
    {
        Name = "Soviet surface group", Doctrine = "Bastion defence", Suppliers = new[] { "USSR" },
        Force = new[] { ("wp_takr_kiev", 1), ("wp_bpk_kara", 3), ("wp_rkr_kresta1", 1), ("wp_skr_krivak1", 2), ("wp_yak-38", 13),
                        ("wp_ka-25", 8), ("wp_ssn_victor1", 1) },
        Source = "a Kiev group in 1985 (tools/research/group-air-defence.md)",
    };

    static readonly PlannedOpponent SovietSubmarines = new()
    {
        Name = "Soviet submarine force", Doctrine = "Bastion defence", Suppliers = new[] { "USSR" },
        Force = new[] { ("wp_ssn_victor1", 7), ("wp_ss_tango", 7), ("wp_ss_foxtrot", 7) },
        Source = "CIA 1978: 21 Northern Fleet torpedo submarines on the sea lanes; the split between classes is a reading",
    };

    static readonly PlannedOpponent SovietLanding = new()
    {
        Name = "Soviet landing force", Doctrine = "Forward Maritime Strategy", Suppliers = new[] { "USSR" },
        Force = new[] { ("wp_bdk_ropucha", 6), ("wp_bdk_alligator", 2), ("wp_skr_krivak1", 2), ("wp_mpk_grisha3", 4), ("wp_ptg_osa2", 8) },
        Source = "a Baltic or Northern Fleet landing group: landing ships, their escorts and missile boats; counts are a reading",
    };

    static readonly PlannedOpponent ArabBoats = new()
    {
        Name = "Arab missile boats", Doctrine = "Electronic missile-boat war", Suppliers = new[] { "USSR" },
        Force = new[] { ("wp_ptg_osa1", 8), ("wp_ptg_osa2", 4), ("wp_ptg_komar", 8) },
        Source = "Egypt and Syria in 1973 (tools/research/navy-roles.md, doctrine 17)",
    };

    // ---------- Planned geography ----------

    static readonly PlannedGeography Barents = new()
    {
        Name = "Barents Sea bastion",
        Source = "Bear Island to North Cape; the Barents Sea's area",
    };

    static readonly PlannedGeography ForwardNorth = new()
    {
        Name = "Norwegian Sea, forward", CarrierStations = 1, CarrierWing = 78, Troops = 2_000,
        Source = "for each Soviet surface group: one carrier group, as 4 carriers met the Northern Fleet's groups [S2]; and a Marine amphibious unit of about 2,000",
    };

    static readonly PlannedGeography EasternAtlantic = new()
    {
        Name = "Eastern Atlantic", CarrierStations = 1, CarrierWing = 14, Convoys = 2,
        Source = "the Greenland–Iceland–UK gap; an Invincible's 5 Sea Harriers and 9 Sea Kings; convoys assumed",
    };

    static readonly PlannedGeography BalticApproaches = new()
    {
        Name = "Baltic approaches",
        Source = "the Fehmarn Belt 18 km, Great Belt 16, Sound 4; West Germany's coast (tools/research/coastal-defence.md)",
    };

    static readonly PlannedGeography IsraelCoast = new()
    {
        Name = "Eastern Mediterranean",
        Source = "Israel's coast (tools/research/coastal-defence.md); Haifa to Latakia and Port Said",
    };

    // ---------- Doctrines ----------

    /// <summary>Every doctrine, for both sides (tools/research/navy-roles.md, "Proposed doctrine list").</summary>
    public static readonly NavyDoctrine[] All =
    {
        new() { Name = "Bastion defence", Basis = "USSR, 1982", Opponent = UsCarrierGroup, Geography = Barents,
                Roles = new[] { Role.DeterrentProtection, Role.SubmarineBarrier, Role.AntiCarrierStrike, Role.Targeting, Role.MaritimePatrol, Role.MineCountermeasures, Role.OffensiveMining },
                Formations = new Formation[]
                {
                    new() { Name = "Submarine brigade", Places = new[] { (Job.AttackSubmarine, 6) }, Source = "Northern Fleet submarine brigades of 6 to 8 boats" },
                    new() { Name = "Missile-carrying aviation regiment", Places = new[] { (Job.StrikeAircraft, 30) }, Source = "a naval aviation regiment of 3 squadrons of about 10" },
                    new() { Name = "Surface strike group", Places = new[] { (Job.StrikeShip, 1), (Job.AirDefenceEscort, 1), (Job.AntiSubEscort, 1) }, Source = "a missile cruiser with a Sovremenny and an Udaloy, 1980s" },
                    new() { Name = "Reconnaissance squadron", Places = new[] { (Job.Reconnaissance, 10) }, Source = "a Tu-95RT squadron, about 10 aircraft" },
                    new() { Name = "Anti-submarine aviation squadron", Places = new[] { (Job.PatrolAircraft, 12) }, Source = "an Il-38 squadron, about 12 aircraft" },
                    new() { Name = "Anti-submarine ship brigade", Places = new[] { (Job.AntiSubEscort, 4) }, Source = "a brigade of small anti-submarine ships" },
                    new() { Name = "Minesweeper division", Places = new[] { (Job.Minesweeper, 6) }, Source = "a minesweeper division" },
                } },
        new() { Name = "Forward Maritime Strategy", Basis = "USA, 1981–86", Opponent = KievGroup, Geography = ForwardNorth,
                Roles = new[] { Role.CarrierAir, Role.AreaAirDefence, Role.EarlyWarning, Role.DeterrentProtection, Role.SurfaceAction, Role.AmphibiousLift, Role.Replenishment },
                Formations = new Formation[]
                {
                    new() { Name = "Carrier battle group", Places = new[] { (Job.Carrier, 1), (Job.AirDefenceEscort, 2), (Job.AntiSubEscort, 4), (Job.AttackSubmarine, 1), (Job.Supply, 1) }, Source = "CBO 1977 carrier group; mid-1980s air wing" },
                    new() { Name = "Amphibious ready group", Places = new[] { (Job.Landing, 4) }, Source = "an assault ship, a dock landing ship, a tank landing ship and a cargo ship for a Marine unit" },
                    new() { Name = "Surface action group", Places = new[] { (Job.StrikeShip, 1), (Job.AirDefenceEscort, 1), (Job.AntiSubEscort, 2) }, Source = "a battleship group, 1980s" },
                    new() { Name = "Attack submarine pair", Places = new[] { (Job.AttackSubmarine, 2) }, Source = "two attack submarines forward" },
                    new() { Name = "Patrol squadron", Places = new[] { (Job.PatrolAircraft, 9) }, Source = "a US Navy patrol squadron of 9 aircraft" },
                    new() { Name = "Mine countermeasures group", Places = new[] { (Job.Minesweeper, 4) }, Source = "4 ocean minesweepers" },
                    new() { Name = "Underway replenishment group", Places = new[] { (Job.Supply, 2) }, Source = "an oiler and an ammunition ship" },
                } },
        new() { Name = "Eastern Atlantic anti-submarine", Basis = "UK, 1981", Opponent = SovietSubmarines, Geography = EasternAtlantic,
                Roles = new[] { Role.SubmarineBarrier, Role.ConvoyEscort, Role.MaritimePatrol, Role.CarrierAir, Role.AreaAirDefence },
                Formations = new Formation[]
                {
                    new() { Name = "Submarine squadron", Places = new[] { (Job.AttackSubmarine, 4) }, Source = "a Royal Navy submarine squadron" },
                    new() { Name = "Anti-submarine carrier group", Places = new[] { (Job.Carrier, 1), (Job.AirDefenceEscort, 2), (Job.AntiSubEscort, 2), (Job.Supply, 1) }, Source = "an Invincible with 2 Type 42 and 2 anti-submarine frigates" },
                    new() { Name = "Escort group", Places = new[] { (Job.Escort, 4), (Job.Supply, 1) }, Source = "a frigate squadron with its tanker" },
                    new() { Name = "Patrol squadron", Places = new[] { (Job.PatrolAircraft, 6) }, Source = "a Nimrod squadron" },
                    new() { Name = "Mine countermeasures squadron", Places = new[] { (Job.Minesweeper, 6) }, Source = "a minesweeper squadron" },
                } },
        new() { Name = "Baltic approaches", Basis = "West Germany and Denmark, 1982", Opponent = SovietLanding, Geography = BalticApproaches,
                Roles = new[] { Role.MissileBoats, Role.CoastalSubmarines, Role.DefensiveMining, Role.LandStrike, Role.MineCountermeasures },
                Formations = new Formation[]
                {
                    new() { Name = "Fast attack craft squadron", Places = new[] { (Job.MissileBoat, 10) }, Source = "a Bundesmarine squadron of 10 boats" },
                    new() { Name = "Submarine squadron", Places = new[] { (Job.CoastalSubmarine, 6) }, Source = "a Bundesmarine submarine squadron" },
                    new() { Name = "Mine barrier", Places = new[] { (Job.Minefield, 10) }, Source = "fields across a Danish strait" },
                    new() { Name = "Naval strike wing", Places = new[] { (Job.StrikeAircraft, 24) }, Source = "a naval air wing's strike squadrons" },
                    new() { Name = "Mine countermeasures squadron", Places = new[] { (Job.Minesweeper, 8) }, Source = "a minesweeper squadron" },
                    new() { Name = "Patrol squadron", Places = new[] { (Job.PatrolAircraft, 6) }, Source = "a Breguet Atlantic squadron" },
                    new() { Name = "Destroyer squadron", Places = new[] { (Job.AirDefenceEscort, 3) }, Source = "3 Lütjens destroyers" },
                    new() { Name = "Coastal air defence", Places = new[] { (Job.SamSite, 2) }, Source = "2 batteries at the naval bases" },
                } },
        new() { Name = "Electronic missile-boat war", Basis = "Israel, 1973", Opponent = ArabBoats, Geography = IsraelCoast,
                Roles = new[] { Role.MissileBoats, Role.CoastalSubmarines, Role.FighterCover },
                Formations = new Formation[]
                {
                    new() { Name = "Missile boat flotilla", Places = new[] { (Job.MissileBoat, 6) }, Source = "Israeli Saar boats in 1973 fought in groups of about 5 or 6" },
                    new() { Name = "Submarine flotilla", Places = new[] { (Job.CoastalSubmarine, 3) }, Source = "Israel's 3 submarines" },
                    new() { Name = "Fighter squadron", Places = new[] { (Job.Fighter, 18) }, Source = "an air force squadron of about 18" },
                } },
    };

    /// <summary>
    /// Formations any navy may buy, for the roles its doctrine does not list or lists low. They are valued at the
    /// doctrine's weight for the roles they fill (Weight), so a navy buys them only once its own roles are well covered.
    /// Their sizes are typical squadrons and groups of the period, a design choice.
    /// </summary>
    public static readonly Formation[] Shared =
    {
        new() { Name = "Air-defence escort group", Places = new[] { (Job.AirDefenceEscort, 2) } },
        new() { Name = "Anti-submarine escort group", Places = new[] { (Job.AntiSubEscort, 3) } },
        new() { Name = "Missile boat squadron", Places = new[] { (Job.MissileBoat, 6) } },
        new() { Name = "Submarine squadron", Places = new[] { (Job.CoastalSubmarine, 4) } },
        new() { Name = "Patrol squadron", Places = new[] { (Job.PatrolAircraft, 6) } },
        new() { Name = "Fighter squadron", Places = new[] { (Job.Fighter, 12) } },
        new() { Name = "Strike squadron", Places = new[] { (Job.StrikeAircraft, 12) } },
        new() { Name = "Early-warning flight", Places = new[] { (Job.EarlyWarning, 3) } },
        new() { Name = "Anti-submarine helicopter flight", Places = new[] { (Job.AntiSubHelicopter, 6) } },
        new() { Name = "Coastal air defence", Places = new[] { (Job.SamSite, 2) } },
        new() { Name = "Shore missile battery", Places = new[] { (Job.ShoreMissile, 2) } },
        new() { Name = "Coastal gun battery", Places = new[] { (Job.CoastalGun, 4) } },
        new() { Name = "Mine countermeasures squadron", Places = new[] { (Job.Minesweeper, 4) } },
        new() { Name = "Mine barrier", Places = new[] { (Job.Minefield, 10) } },
        new() { Name = "Replenishment ship", Places = new[] { (Job.Supply, 1) } },
        new() { Name = "Landing squadron", Places = new[] { (Job.Landing, 2) } },
    };

    /// <summary>A doctrine's own formations, then the shared ones.</summary>
    public IEnumerable<Formation> AllFormations => (Formations ?? Array.Empty<Formation>()).Concat(Shared);

    /// <summary>The doctrine of a name, or null.</summary>
    public static NavyDoctrine Named(string name) => All.FirstOrDefault(d => d.Name == name);
}
