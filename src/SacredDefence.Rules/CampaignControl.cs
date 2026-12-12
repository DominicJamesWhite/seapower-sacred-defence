using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

public enum Control { Nobody, Contested, Player, Neighbour }

/// <summary>
/// Control of the sea is the power to destroy. A side controls an area while it can do real damage to an enemy ship that
/// enters it, and the enemy cannot do the same to its ships. Ships and shore batteries count wherever they can hit the
/// area from: within their anti-ship missiles' range of it, or a few hours' sailing. Submarines count within a few hours'
/// sailing, mines in the area, and strike aircraft that can reach it. The other side's defences cut each threat down:
/// its fighters, less those the striking side's own fighters keep busy, its ships' and sites' anti-air missiles against
/// aircraft that fly overhead and against missiles, and its anti-submarine forces.
/// These are estimates the player and the computer plan with. They resolve no fight: the game fights every battle.
/// </summary>
public partial class Campaign
{
    /// <summary>Who controls each area, as last worked out.</summary>
    public readonly Dictionary<int, Control> Controls = new Dictionary<int, Control>();

    void UpdateControl()
    {
        foreach (int area in Theatre.SeaAreas)
            Controls[area] = ControlOf(area);
    }

    public Control ControlOf(int area)
    {
        bool player = Threat(Player, Neighbour, area) >= Tuning.ControlThreat;
        bool neighbour = Threat(Neighbour, Player, area) >= Tuning.ControlThreat;
        return player && neighbour ? Control.Contested : player ? Control.Player : neighbour ? Control.Neighbour : Control.Nobody;
    }

    /// <summary>
    /// The damage, in hit points, a side could do in one day to enemy ships in an area, after the enemy's defences there.
    /// A rough measure for deciding control, not a forecast of a battle: an estimate that resolves nothing.
    /// </summary>
    public double Threat(Side side, Side enemy, int area, bool onlyAircraft = false, bool onlySubmarines = false)
    {
        var defenders = enemy.Afloat.Where(u => u.Zone == area && u.Item.IsSurface).ToList();

        // Missiles from ships and batteries that cover the area, and from aircraft that reach it.
        double missiles = 0, missileDamage = 0, bombDamage = 0;
        foreach (var u in side.Afloat.Where(u => !onlyAircraft && !onlySubmarines && (u.Item.IsSurface || u.Item.IsBattery) && Covers(u, area)))
        {
            int rounds = u.RoundsOf(WeaponClass.AntiShip);
            double flying = Math.Min(rounds, (u.Item.LoadOf(WeaponClass.AntiShip) + 1) / 2) * Tuning.BattleRounds
                            * Tuning.MissileReachChance * u.Readiness * u.Strength;
            flying = Math.Min(flying, rounds);
            missiles += flying;
            missileDamage += flying * u.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint;
        }
        var strikers = onlySubmarines ? new List<Unit>() : Ready(side).Where(u => Striker(u) && Reaches(side, u, area)).ToList();
        if (strikers.Count > 0)
        {
            double survive = AirSurvival(strikers.Count, side, enemy, area);
            // Aircraft that fly overhead to bomb also meet the anti-air missiles of the ships and sites there.
            int bombers = strikers.Count(u => u.Item.Overfly);
            double overhead = bombers == 0 ? 0 : survive * Math.Max(0, 1 - AntiAirKills(enemy, area, defenders) / (bombers * Math.Max(1e-9, survive)));
            foreach (var u in strikers)
            {
                int rounds = u.Item.LoadOf(WeaponClass.AntiShip);
                double perHit = u.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint;
                if (u.Item.Overfly)
                    bombDamage += rounds * Tuning.BombHitChance * u.Readiness * overhead * perHit;
                else
                {
                    double flying = rounds * Tuning.MissileReachChance * u.Readiness * survive;
                    missiles += flying;
                    missileDamage += flying * perHit;
                }
            }
        }
        double interceptions = defenders.Sum(u => Math.Min(u.RoundsOf(WeaponClass.AntiAir),
            (u.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall) * Tuning.BattleRounds)
            * Tuning.SamKillChance * u.Readiness);
        double leak = missiles <= 0 ? 0 : Math.Max(0, missiles - interceptions) / missiles * (1 - Tuning.PointDefenceChance);
        double damage = missileDamage * leak + bombDamage;

        // Torpedoes from submarines that cover the area, unless the enemy's anti-submarine forces there find them first.
        double hunters = defenders.Sum(u => u.RoundsOf(WeaponClass.AntiSub) * u.Readiness);
        double unseen = Math.Exp(-hunters / Tuning.SubDetectScale);
        foreach (var sub in side.Afloat.Where(u => !onlyAircraft && u.Item.IsSubmarine && Covers(u, area)))
            damage += Math.Min(Tuning.TorpedoesPerAttack, sub.RoundsOf(WeaponClass.AntiShip)) * Tuning.TorpedoHitChance * sub.Readiness
                      * sub.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint * unseen;

        // Mines the side has laid in the enemy's lane.
        if (!onlyAircraft && !onlySubmarines)
            damage += MineHitChance(side, area, FleetBeamM(enemy)) * Tuning.MineWarhead / Tuning.WarheadPerHitPoint;
        return damage;
    }

    /// <summary>
    /// Whether a ship, battery or submarine can strike at an area: it is in the area, or the area's middle is within its
    /// reach of the middle of its own. A ship's or battery's reach is its anti-ship missiles' range; a ship's or
    /// submarine's is also the distance it sails at cruising speed in Tuning.ReachHours. Ships on a long passage reach
    /// nothing.
    /// </summary>
    bool Covers(Unit u, int area)
    {
        if (u.Zone == area) return true;
        if (u.Zone < 0 || u.Zone >= Theatre.Areas.Count || u.Zone == Theatre.Passage || area == Theatre.Passage) return false;
        double reach = u.Item.IsSubmarine ? 0 : u.Item.RangeOf(WeaponClass.AntiShip);
        if (!u.Item.IsShore) reach = Math.Max(reach, u.Item.CruiseKnots * Tuning.KmPerNauticalMile * Tuning.ReachHours);
        return Theatre.DistanceKm(u.Zone, area) <= reach;
    }

    /// <summary>
    /// The share of a strike that would get through the enemy's fighters over an area. Each enemy fighter that reaches the
    /// area and stays to guard it, rather than escort its own side's strikes, is counted as able to shoot down about one
    /// attacker. Each of the striking side's own fighters that reaches the area keeps about one of them busy. An estimate
    /// for planning; it resolves nothing.
    /// </summary>
    double AirSurvival(int strikers, Side side, Side enemy, int area)
    {
        double Fighters(Side s) => Ready(s).Where(u => u.Item.Kind == "fighter" && Reaches(s, u, area))
            .Sum(u => Math.Min(1, u.RoundsOf(WeaponClass.AntiAir) * Tuning.AamKillChance) * u.Readiness);
        double guards = Fighters(enemy) * (1 - Tuning.EscortShare), escorts = Fighters(side) * Tuning.EscortShare;
        double lost = Math.Min(strikers, Math.Max(0, guards - escorts));
        return 1 - lost / strikers;
    }

    /// <summary>The share of a raid on an area's sites that would get through: past the defending side's fighters, as
    /// AirSurvival counts them, and over its anti-air sites there.</summary>
    double AirSurvival(int strikers, Side enemy, int area)
    {
        double survive = AirSurvival(strikers, enemy == Player ? Neighbour : Player, enemy, area);
        return survive * Math.Max(0, 1 - AntiAirKills(enemy, area, new List<Unit>()) / (strikers * Math.Max(1e-9, survive)));
    }

    /// <summary>Aircraft the anti-air missiles of a side's ships and sites in an area could shoot down in a day, when the
    /// aircraft fly overhead: each fires up to Tuning.SamsPerAircraft at each aircraft, through each of its channels, as far
    /// as its rounds go.</summary>
    double AntiAirKills(Side side, int area, List<Unit> ships)
    {
        double Kills(Unit u, int channels) =>
            Math.Min(u.RoundsOf(WeaponClass.AntiAir), channels * Tuning.SamsPerAircraft) * Tuning.SamKillAircraftChance * u.Readiness;
        return ships.Where(u => u.RoundsOf(WeaponClass.AntiAir) > 0)
                   .Sum(u => Kills(u, u.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall))
               + side.Afloat.Where(u => u.Zone == area && u.Item.IsSamSite && u.RoundsOf(WeaponClass.AntiAir) > 0)
                   .Sum(u => Kills(u, Tuning.SamChannelsSmall));
    }
}
