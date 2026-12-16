using System.Linq;

namespace SacredDefence;

/// <summary>Where a defender of a doctrine keeps its forces in war, until it has a reason to sail.</summary>
public enum Stance
{
    /// <summary>Ships in home waters under shore cover, most submarines in a barrier before them, a few forward.</summary>
    Bastion,
    /// <summary>Ships at the objective while the odds allow, submarines off the enemy's port.</summary>
    Forward,
    /// <summary>Submarines across the enemy's way in, ships behind them hunting what gets through.</summary>
    Barrier,
    /// <summary>Ships and boats in home waters, submarines at the objective: all strike together at what comes.</summary>
    Ambush,
}

/// <summary>
/// How a navy of one doctrine means to fight: what it commits, what it holds back, what it risks and when it breaks off.
/// The concepts and their reasons are in docs/war-staff.md. The sources give the shape of each; the figures are design
/// choices unless a source is named.
/// </summary>
public sealed class WarConcept
{
    public string Doctrine;
    /// <summary>The chance of a landing plan where the map allows one, against 1 for a blockade or a strike.</summary>
    public double LandingWill;
    /// <summary>The shares of its warships and of its submarines an attacker keeps in its own waters.</summary>
    public double ReserveShips, ReserveSubs;
    /// <summary>The odds (Estimate.Odds) at which it sends its main force forward, and below which it pulls it back.</summary>
    public double AdvanceOdds, WithdrawOdds;
    /// <summary>The share of the will it has left that it will stake on one advance.</summary>
    public double Stake;
    /// <summary>Escorts for each carrier, filled before the main force.</summary>
    public int Screen;
    /// <summary>Submarines that sail with each carrier.</summary>
    public int CarrierSubs;
    /// <summary>Ships in a raid, and in a group that hunts a submarine.</summary>
    public int RaidShips, HuntShips;
    /// <summary>Whether its raids are timed to arrive in the dark.</summary>
    public bool NightRaids;
    /// <summary>Aircraft it wants for a strike, as a multiple of the number its staff expect to need.</summary>
    public double StrikeMass;
    /// <summary>Emission control in the tactical view (Emissions in the mod). Whether one ship of a group searches the air for
    /// the rest while enemy strike aircraft could reach it and no radar aircraft of its own is up.</summary>
    public bool RadarPicket;
    /// <summary>Minutes between short surface radar sweeps, to place an enemy ship a group knows of but cannot fire at.</summary>
    public int SweepMinutes;
    /// <summary>How near a submarine on its plot a ship uses active sonar, in km.</summary>
    public double ActiveSonarKm;
    public Stance Stance;
    /// <summary>As a defender, the share of its submarines sent to the enemy's port.</summary>
    public double ForwardSubs;
    /// <summary>Air doctrine in the tactical view (AirControl in the mod). Max distance from a defended base or carrier
    /// a fighter may commit, in nm (also clamped by the aircraft's own combat radius), and max distance from its CAP station.</summary>
    public double FighterLeashNm, CapCommitNm;
    /// <summary>Safety margin kept outside a known enemy SAM engagement zone (radar-horizon capped), in nm.</summary>
    public double SamBufferNm;
    /// <summary>Inner defense ring around a friendly carrier or air base, in nm, where fighters override SAM avoidance
    /// against inbound bombers, strikers and anti-ship missiles.</summary>
    public double InnerDefenseNm;
    /// <summary>Beyond 60% of the leash, only commit to hostile fighters within this target aspect (degrees off nose toward
    /// the defended asset). Airborne early warning, patrol and bomber contacts are exempt.</summary>
    public double CommitAspectDeg;
    /// <summary>Whether short-range-only fighters hold back from offensive fighter engagements (and BVR-Winchester fighters
    /// RTB) while BVR-armed friendlies are already airborne in sector.</summary>
    public bool HoldWvrWhenBvrAvailable;
    /// <summary>Whether fighters prioritize bombers, strikers and recon/AEW over escort fighters, capping commits on escorts.</summary>
    public bool PrioritizeBombers;

    public static readonly WarConcept[] All =
    {
        // "Virtually all" major ships and three-quarters of attack submarines held back (navy-roles.md, 1). An attacker
        // must commit more to win a local war, so half. Strikes came in mass (navy-doctrines.md, section 2).
        // Air: Soviet PVO/VMF GCI-controlled perimeter — disciplined leash, bomber/recon priority, BVR-first.
        new() { Doctrine = "Bastion defence", LandingWill = 0.5, ReserveShips = 0.5, ReserveSubs = 0.5, AdvanceOdds = 1.5, WithdrawOdds = 0.8, Stake = 0.25,
                Screen = 5, CarrierSubs = 1, RaidShips = 3, HuntShips = 3, StrikeMass = 1.5, RadarPicket = true, SweepMinutes = 20, ActiveSonarKm = 20,
                Stance = Stance.Bastion, ForwardSubs = 0.25,
                FighterLeashNm = 115, CapCommitNm = 45, SamBufferNm = 10, InnerDefenseNm = 30, CommitAspectDeg = 95,
                HoldWvrWhenBvrAvailable = true, PrioritizeBombers = true },
        // 6 escorts and 2 submarines for a carrier (navy-doctrines.md, section 1). "Forward pressure" (navy-roles.md, 5).
        // Air: US Navy Outer Air Battle — deep BARCAP leash (clamped by aircraft range), BVR-first Skate discipline, archer priority.
        new() { Doctrine = "Forward Maritime Strategy", LandingWill = 1, ReserveShips = 0, ReserveSubs = 0, AdvanceOdds = 1.2, WithdrawOdds = 0.7, Stake = 0.35,
                Screen = 6, CarrierSubs = 2, RaidShips = 4, HuntShips = 2, StrikeMass = 1.2, RadarPicket = false, SweepMinutes = 30, ActiveSonarKm = 10,
                Stance = Stance.Forward, ForwardSubs = 0.75,
                FighterLeashNm = 180, CapCommitNm = 60, SamBufferNm = 12, InnerDefenseNm = 35, CommitAspectDeg = 100,
                HoldWvrWhenBvrAvailable = true, PrioritizeBombers = true },
        // An Invincible with 2 Type 42 and 2 frigates (NavyDoctrine). Barriers and hunting groups first.
        // Air: RN/NATO GIUK economy of force — conservative SAM buffer, protect fleet & MPA, kill recon/bombers.
        new() { Doctrine = "Eastern Atlantic anti-submarine", LandingWill = 1, ReserveShips = 0.2, ReserveSubs = 0.25, AdvanceOdds = 1.3, WithdrawOdds = 0.8, Stake = 0.25,
                Screen = 4, CarrierSubs = 1, RaidShips = 3, HuntShips = 4, StrikeMass = 1.2, RadarPicket = true, SweepMinutes = 30, ActiveSonarKm = 8,
                Stance = Stance.Barrier, ForwardSubs = 0.25,
                FighterLeashNm = 85, CapCommitNm = 40, SamBufferNm = 15, InnerDefenseNm = 30, CommitAspectDeg = 95,
                HoldWvrWhenBvrAvailable = true, PrioritizeBombers = true },
        // A navy built to stop a landing: it commits little far from home, and all of it near home.
        // Air: Tight littoral coastal air defense — short leash, defend home waters and chokepoints.
        new() { Doctrine = "Baltic approaches", LandingWill = 0.25, ReserveShips = 0.3, ReserveSubs = 0.3, AdvanceOdds = 1.5, WithdrawOdds = 0.9, Stake = 0.2,
                Screen = 4, CarrierSubs = 0, RaidShips = 6, HuntShips = 2, NightRaids = true, StrikeMass = 1.2, RadarPicket = false, SweepMinutes = 15, ActiveSonarKm = 10,
                Stance = Stance.Ambush, ForwardSubs = 0,
                FighterLeashNm = 70, CapCommitNm = 35, SamBufferNm = 8, InnerDefenseNm = 25, CommitAspectDeg = 100,
                HoldWvrWhenBvrAvailable = true, PrioritizeBombers = true },
        // Saar boats fought in groups of 5 or 6 (NavyDoctrine), by night (group-air-defence.md).
        // Air: Aggressive air-superiority / littoral strike preservation — contests fighter sweeps, respects SAM WEZs, BVR-first.
        new() { Doctrine = "Electronic missile-boat war", LandingWill = 0.25, ReserveShips = 0.2, ReserveSubs = 0, AdvanceOdds = 1.2, WithdrawOdds = 0.9, Stake = 0.3,
                Screen = 4, CarrierSubs = 0, RaidShips = 6, HuntShips = 2, NightRaids = true, StrikeMass = 1.2, RadarPicket = false, SweepMinutes = 10, ActiveSonarKm = 10,
                Stance = Stance.Ambush, ForwardSubs = 0.3,
                FighterLeashNm = 100, CapCommitNm = 50, SamBufferNm = 8, InnerDefenseNm = 30, CommitAspectDeg = 115,
                HoldWvrWhenBvrAvailable = true, PrioritizeBombers = false },
    };

    public static WarConcept Of(string doctrine) => All.FirstOrDefault(c => c.Doctrine == doctrine) ?? All[0];
}
