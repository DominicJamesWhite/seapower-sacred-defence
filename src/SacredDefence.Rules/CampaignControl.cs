using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

public enum Control { Nobody, Contested, Player, Neighbour }

/// <summary>
/// Control of the sea is the power to destroy. A side controls an area while it can do real damage to an enemy ship that
/// enters it, and the enemy cannot do the same to its ships. Ships, shore batteries, submarines and mines in the area count,
/// and so do strike aircraft that can reach it. The other side's anti-air missiles, fighters and anti-submarine forces
/// there cut each threat down.
/// </summary>
public partial class Campaign
{
    /// <summary>Who controls each area, as last worked out.</summary>
    public readonly Dictionary<int, Control> Controls = new Dictionary<int, Control>();

    void UpdateControl()
    {
        for (int area = 0; area < Theatre.Areas.Count; area++)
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
    /// A rough measure for deciding control, not a forecast of a battle.
    /// </summary>
    public double Threat(Side side, Side enemy, int area, bool onlyAircraft = false, bool onlySubmarines = false)
    {
        var defenders = enemy.Afloat.Where(u => u.Zone == area && u.Item.IsSurface).ToList();

        // Missiles from ships and batteries in the area, and from aircraft that reach it.
        double missiles = 0, missileDamage = 0, bombDamage = 0;
        foreach (var u in side.Afloat.Where(u => !onlyAircraft && !onlySubmarines && u.Zone == area && (u.Item.IsSurface || u.Item.IsBattery)))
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
            double survive = AirSurvival(strikers.Count, enemy, area);
            foreach (var u in strikers)
            {
                int rounds = u.Item.LoadOf(WeaponClass.AntiShip);
                double perHit = u.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint;
                if (u.Item.Overfly)
                    bombDamage += rounds * Tuning.BombHitChance * u.Readiness * survive * perHit;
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

        // Torpedoes from submarines in the area, unless the enemy's anti-submarine forces there find them first.
        double hunters = defenders.Sum(u => u.RoundsOf(WeaponClass.AntiSub) * u.Readiness);
        double unseen = Math.Exp(-hunters / Tuning.SubDetectScale);
        foreach (var sub in side.Afloat.Where(u => !onlyAircraft && u.Zone == area && u.Item.IsSubmarine))
            damage += Math.Min(Tuning.TorpedoesPerAttack, sub.RoundsOf(WeaponClass.AntiShip)) * Tuning.TorpedoHitChance * sub.Readiness
                      * sub.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint * unseen;

        // Mines the player has laid. Sweepers with the enemy fleet clear a lane.
        if (side == Player && !onlyAircraft && !onlySubmarines)
        {
            int sweepers = defenders.Count(u => u.Item.IsSweeper);
            damage += (1 - Math.Exp(-Mines.GetValueOrDefault(area) / Tuning.MineDensityScale)) * Math.Exp(-0.5 * sweepers)
                      * Tuning.MineWarhead / Tuning.WarheadPerHitPoint;
        }
        return damage;
    }

    /// <summary>
    /// The share of a strike that would get through the enemy's fighters and anti-air sites over an area. Each fighter that
    /// reaches the area, and each site there, is counted as able to shoot down about one attacker.
    /// </summary>
    double AirSurvival(int strikers, Side enemy, int area)
    {
        double fighters = Ready(enemy).Where(u => u.Item.Kind == "fighter" && Reaches(enemy, u, area))
            .Sum(u => Math.Min(1, u.RoundsOf(WeaponClass.AntiAir) * Tuning.AamKillChance) * u.Readiness);
        double sites = enemy.Afloat.Where(u => u.Zone == area && u.Item.IsSamSite && u.RoundsOf(WeaponClass.AntiAir) > 0)
            .Sum(u => Tuning.SamChannelsSmall * Tuning.SamsPerAircraft * Tuning.SamKillAircraftChance * u.Readiness);
        double lost = Math.Min(strikers, fighters * (1 - Tuning.EscortShare) + sites);
        return 1 - lost / strikers;
    }
}
