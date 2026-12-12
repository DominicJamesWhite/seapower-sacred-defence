using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What happened to one unit in a battle fought in Sea Power.</summary>
public class UnitOutcome
{
    public int UnitId;
    public bool Sunk;
    /// <summary>Share of its strength lost, from 0 to 1.</summary>
    public double DamageShare;
    /// <summary>Rounds left afterwards, by weapon class.</summary>
    public Dictionary<WeaponClass, int> Rounds = new Dictionary<WeaponClass, int>();
    public int MissilesFired;
    /// <summary>Where a ship or submarine ended the battle, in km on the theatre's map, or NaN if it was not seen.</summary>
    public double X = double.NaN, Y = double.NaN;
    /// <summary>For aircraft: whether it flew in the battle, so it must rearm before it flies again.</summary>
    public bool Flew;
    /// <summary>For the player's ships and submarines: the point the player sent it to in the tactical view, in km on the
    /// theatre's map, or NaN if its campaign orders stand.</summary>
    public double GoX = double.NaN, GoY = double.NaN;
    /// <summary>For an aircraft in the air in a time jump: the game's name for the loadout it carries, or null.</summary>
    public string Loadout;
    /// <summary>For an aircraft in the air in a time jump: the game's sensor and weapons settings, as a code the rules carry
    /// but do not read, or null.</summary>
    public string Settings;
    /// <summary>For an aircraft in the air in a time jump: its damage, as the game counts it. See Unit.AirframeDamage.</summary>
    public double AirframeDamage;
    /// <summary>For aircraft still in the air when the tactical view closes: the share of fuel left, or NaN for one on the
    /// ground. Its position is X and Y, and where it was going is GoX and GoY.</summary>
    public double Fuel = double.NaN;
}

/// <summary>What happened in one battle.</summary>
public class BattleReport
{
    public int Zone;
    public Side A, B;
    public List<Unit> Sunk = new List<Unit>();
    public int MissilesFired, MissilesHit, TorpedoesFired, TorpedoesHit;
    /// <summary>An air strike rather than a fight between fleets, and the aircraft that attacked.</summary>
    public bool Air;
    public int Sorties;
    /// <summary>For an air strike: the side whose aircraft attacked.</summary>
    public Side By;
    /// <summary>Missiles, bombs and torpedoes each side fired, and how many hit.</summary>
    readonly Dictionary<Side, int> fired = new Dictionary<Side, int>(), hit = new Dictionary<Side, int>();

    public int FiredBy(Side side) => fired.TryGetValue(side, out var n) ? n : 0;
    public int HitBy(Side side) => hit.TryGetValue(side, out var n) ? n : 0;
    public void Fire(Side side, int n) => fired[side] = FiredBy(side) + n;
    public void Hits(Side side, int n = 1) => hit[side] = HitBy(side) + n;
    /// <summary>The other side of the battle.</summary>
    public Side Other(Side side) => side == A ? B : A;

    public double LostBy(Side side) => Sunk.Where(u => side.Units.Contains(u)).Sum(u => u.BookValue);
    /// <summary>Fixed sites hit in the battle, with the damage each had before its first hit.</summary>
    public Dictionary<Unit, double> SitesBefore = new Dictionary<Unit, double>();
}

/// <summary>
/// The auto-resolve: settles a battle between the units taking part in it without Sea Power. Each unit fires only at
/// targets within its weapons' range.
/// Surface ships and found shore batteries exchange salvoes of anti-ship missiles. Anti-air missiles,
/// then guns and decoys, stop some. Submarines attack unless the enemy's anti-submarine forces find them.
/// </summary>
public static class Battle
{
    /// <summary>
    /// A battle between the units taking part in it. A side that has found the enemy fires in the first round; a side that
    /// has not fires only from the second round, once the enemy has given itself away. Submarines find targets by sonar.
    /// </summary>
    public static BattleReport Fight(int zone, ICollection<Unit> members, Side a, Side b, bool aFound, bool bFound, Random rng,
        IEnumerable<Unit> shoreFound, double weather = 1, bool rough = false, bool aMayAttack = true)
    {
        var report = new BattleReport { Zone = zone, A = a, B = b };
        Func<Unit, bool> here = u => members.Contains(u) && !u.Sunk;
        // Shore sites hide. Each side finds each enemy site at most once a battle, unless aircraft found it already.
        var found = new HashSet<Unit>(members.Where(u => u.Item.IsShore && rng.NextDouble() < Tuning.BatteryFoundChance));
        found.UnionWith(shoreFound);

        for (int round = 0; round < Tuning.BattleRounds; round++)
        {
            // Both sides fire before either takes damage.
            // A side fires only at what it can aim at within range: ships, and shore sites it has found.
            // A side held back by its government's limits only returns fire.
            var atB = (aFound && aMayAttack) || round > 0 ? Salvo(a, Targets(b, here, found), here, rng, report, weather, rough) : new List<double>();
            var atA = bFound || round > 0 ? Salvo(b, Targets(a, here, found), here, rng, report, weather, rough) : new List<double>();
            Strike(atB, b, here, found, rng, report);
            Strike(atA, a, here, found, rng, report);
        }
        if (aMayAttack) Submarines(a, b, here, rng, report);
        Submarines(b, a, here, rng, report);
        return report;
    }

    /// <summary>What a side has in the battle that the enemy can aim at: its ships, and shore sites the enemy has found.</summary>
    static List<Unit> Targets(Side side, Func<Unit, bool> here, HashSet<Unit> found) =>
        side.Afloat.Where(u => here(u) && (u.Item.IsSurface || found.Contains(u))).ToList();

    /// <summary>The distance between two units, in km on the map.</summary>
    public static double Km(Unit a, Unit b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>Whether a unit's anti-ship weapons reach a target. A unit with no known range reaches anything in the battle.</summary>
    public static bool InRange(Unit shooter, Unit target) =>
        shooter.Item.RangeOf(WeaponClass.AntiShip) <= 0 || Km(shooter, target) <= shooter.Item.RangeOf(WeaponClass.AntiShip);

    /// <summary>
    /// The warheads of the missiles one side fires that fly true. It fires no more than a few at each target.
    /// Small craft attack in groups of only a few at a time: no real missile-boat action used more than six.
    /// In rough seas small craft cannot fire, and every ship fights at the weather's share of its strength.
    /// </summary>
    static List<double> Salvo(Side side, List<Unit> targets, Func<Unit, bool> here, Random rng, BattleReport report, double weather, bool rough)
    {
        var flying = new List<double>();
        int allowed = targets.Count * Tuning.MissilesPerTarget;
        int boats = 0;
        foreach (var u in side.Afloat.Where(u => here(u) && (u.Item.IsSurface || u.Item.IsBattery)))
        {
            int rounds = u.RoundsOf(WeaponClass.AntiShip);
            if (rounds == 0 || allowed <= 0 || !targets.Any(t => InRange(u, t))) continue;
            if (u.Item.Kind == "boat" && (rough || ++boats > Tuning.BoatsTogether)) continue;
            int fired = Math.Min(Math.Min(rounds, (u.Item.LoadOf(WeaponClass.AntiShip) + 1) / 2), allowed);
            allowed -= fired;
            u.Rounds[WeaponClass.AntiShip] = rounds - fired;
            report.MissilesFired += fired;
            report.Fire(side, fired);
            for (int i = 0; i < fired; i++)
                if (rng.NextDouble() < Tuning.MissileReachChance * u.Readiness * u.Strength * (u.Item.IsShore ? 1 : weather))
                    flying.Add(u.Item.WarheadOf(WeaponClass.AntiShip));
        }
        return flying;
    }

    /// <summary>Incoming missiles meet the target side's defences, and the rest hit.</summary>
    public static void Strike(List<double> incoming, Side target, Func<Unit, bool> here, HashSet<Unit> found, Random rng, BattleReport report)
    {
        var targets = target.Afloat.Where(u => here(u) && (u.Item.IsSurface || found.Contains(u))).ToList();
        if (targets.Count == 0 || incoming.Count == 0) return;
        // Anti-air missiles each ship can guide this round.
        var shots = targets.Where(u => u.RoundsOf(WeaponClass.AntiAir) > 0)
            .Select(u => (unit: u, left: Math.Min(u.RoundsOf(WeaponClass.AntiAir),
                u.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall)))
            .ToList();
        int next = 0;
        foreach (var warhead in incoming)
        {
            bool stopped = false;
            for (int s = 0; s < Tuning.SamsPerIncoming && !stopped && shots.Any(x => x.left > 0); s++)
            {
                while (shots[next % shots.Count].left == 0) next++;
                var (unit, left) = shots[next % shots.Count];
                shots[next % shots.Count] = (unit, left - 1);
                next++;
                unit.Rounds[WeaponClass.AntiAir]--;
                stopped = rng.NextDouble() < Tuning.SamKillChance * unit.Readiness;
            }
            if (!stopped) stopped = rng.NextDouble() < Tuning.PointDefenceChance;
            if (stopped) continue;
            report.MissilesHit++;
            report.Hits(report.Other(target));
            Hit(Pick(targets.Where(u => !u.Sunk).ToList(), rng), warhead, report);
        }
    }

    /// <summary>Each submarine attacks surface ships within its torpedoes' reach, unless they find it first.</summary>
    static void Submarines(Side side, Side enemy, Func<Unit, bool> here, Random rng, BattleReport report)
    {
        foreach (var sub in side.Afloat.Where(u => here(u) && u.Item.IsSubmarine).ToList())
        {
            var targets = enemy.Afloat.Where(u => here(u) && u.Item.IsSurface && InRange(sub, u)).ToList();
            if (targets.Count == 0) continue;
            double hunters = targets.Sum(u => u.RoundsOf(WeaponClass.AntiSub) * u.Readiness);
            if (rng.NextDouble() < 1 - Math.Exp(-hunters / Tuning.SubDetectScale))
            {
                if (rng.NextDouble() < Tuning.SubKillChance)
                {
                    sub.Sunk = true;
                    side.ValueLost += sub.BookValue;
                    report.Sunk.Add(sub);
                }
                else sub.Damage += sub.HitPoints / 2;
                continue;
            }
            int fired = Math.Min(Tuning.TorpedoesPerAttack, sub.RoundsOf(WeaponClass.AntiShip));
            sub.Rounds[WeaponClass.AntiShip] = sub.RoundsOf(WeaponClass.AntiShip) - fired;
            report.TorpedoesFired += fired;
            report.Fire(side, fired);
            for (int i = 0; i < fired; i++)
            {
                var alive = targets.Where(u => !u.Sunk).ToList();
                if (alive.Count == 0) break;
                if (rng.NextDouble() >= Tuning.TorpedoHitChance * sub.Readiness) continue;
                report.TorpedoesHit++;
                report.Hits(side);
                Hit(Pick(alive, rng), sub.Item.WarheadOf(WeaponClass.AntiShip), report);
            }
        }
    }

    /// <summary>A random target, with bigger ships more likely to be picked.</summary>
    public static Unit Pick(List<Unit> targets, Random rng)
    {
        if (targets.Count == 0) return null;
        double total = targets.Sum(u => u.HitPoints), roll = rng.NextDouble() * total;
        foreach (var u in targets)
            if ((roll -= u.HitPoints) <= 0) return u;
        return targets[targets.Count - 1];
    }

    public static void Hit(Unit unit, double warhead, BattleReport report)
    {
        if (unit == null || unit.Sunk) return;
        // A fixed site is never destroyed for good: it is wrecked, and mended later.
        if (unit.Item.IsFixedSite)
        {
            report.SitesBefore.TryAdd(unit, unit.Damage);
            unit.Damage = Math.Min(unit.HitPoints, unit.Damage + warhead / Tuning.WarheadPerHitPoint);
            return;
        }
        unit.Damage += warhead / Tuning.WarheadPerHitPoint;
        if (unit.Damage < unit.HitPoints) return;
        unit.Sunk = true;
        report.Sunk.Add(unit);
        (report.A.Units.Contains(unit) ? report.A : report.B).ValueLost += unit.BookValue;
    }
}
