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

    public double LostBy(Side side) => Sunk.Where(u => side.Units.Contains(u)).Sum(u => u.Item.Price);
}

/// <summary>
/// The auto-resolve: settles a battle between two sides in one zone without Sea Power.
/// Surface ships and found shore batteries exchange salvoes of anti-ship missiles. Anti-air missiles,
/// then guns and decoys, stop some. Submarines attack unless the enemy's anti-submarine forces find them.
/// </summary>
public static class Battle
{
    /// <summary>
    /// A battle between two sides in one zone. A side that has found the enemy fires in the first round; a side that
    /// has not fires only from the second round, once the enemy has given itself away. Submarines find targets by sonar.
    /// </summary>
    public static BattleReport Fight(int zone, Side a, Side b, bool aFound, bool bFound, Random rng, IEnumerable<Unit> shoreFound,
        double weather = 1, bool rough = false, bool aMayAttack = true)
    {
        var report = new BattleReport { Zone = zone, A = a, B = b };
        // Shore sites hide. Each side finds each enemy site at most once a battle, unless aircraft found it already.
        var found = new HashSet<Unit>(a.Afloat.Concat(b.Afloat)
            .Where(u => u.Zone == zone && u.Item.IsShore && rng.NextDouble() < Tuning.BatteryFoundChance));
        found.UnionWith(shoreFound);

        for (int round = 0; round < Tuning.BattleRounds; round++)
        {
            // Both sides fire before either takes damage.
            // A side fires only when the enemy has something there it can aim at: a ship, or a shore site it has found.
            // A side held back by its government's limits only returns fire.
            var atB = (aFound && aMayAttack) || round > 0 ? Salvo(a, Targets(b, zone, found), zone, rng, report, weather, rough) : new List<double>();
            var atA = bFound || round > 0 ? Salvo(b, Targets(a, zone, found), zone, rng, report, weather, rough) : new List<double>();
            Strike(atB, b, zone, found, rng, report);
            Strike(atA, a, zone, found, rng, report);
        }
        if (aMayAttack) Submarines(a, b, zone, rng, report);
        Submarines(b, a, zone, rng, report);
        return report;
    }

    /// <summary>What a side has in a zone that the enemy can aim at: its ships, and shore sites the enemy has found.</summary>
    static int Targets(Side side, int zone, HashSet<Unit> found) =>
        side.Afloat.Count(u => u.Zone == zone && (u.Item.IsSurface || found.Contains(u)));

    /// <summary>
    /// The warheads of the missiles one side fires that fly true. It fires no more than a few at each target.
    /// Small craft attack in groups of only a few at a time: no real missile-boat action used more than six.
    /// In rough seas small craft cannot fire, and every ship fights at the weather's share of its strength.
    /// </summary>
    static List<double> Salvo(Side side, int targets, int zone, Random rng, BattleReport report, double weather, bool rough)
    {
        var flying = new List<double>();
        int allowed = targets * Tuning.MissilesPerTarget;
        int boats = 0;
        foreach (var u in side.Afloat.Where(u => u.Zone == zone && (u.Item.IsSurface || u.Item.IsBattery)))
        {
            int rounds = u.RoundsOf(WeaponClass.AntiShip);
            if (rounds == 0 || allowed <= 0) continue;
            if (u.Item.Kind == "boat" && (rough || ++boats > Tuning.BoatsTogether)) continue;
            int fired = Math.Min(Math.Min(rounds, (u.Item.LoadOf(WeaponClass.AntiShip) + 1) / 2), allowed);
            allowed -= fired;
            u.Rounds[WeaponClass.AntiShip] = rounds - fired;
            report.MissilesFired += fired;
            for (int i = 0; i < fired; i++)
                if (rng.NextDouble() < Tuning.MissileReachChance * u.Readiness * u.Strength * (u.Item.IsShore ? 1 : weather))
                    flying.Add(u.Item.WarheadOf(WeaponClass.AntiShip));
        }
        return flying;
    }

    /// <summary>Incoming missiles meet the target side's defences, and the rest hit.</summary>
    public static void Strike(List<double> incoming, Side target, int zone, HashSet<Unit> found, Random rng, BattleReport report)
    {
        var targets = target.Afloat.Where(u => u.Zone == zone && (u.Item.IsSurface || found.Contains(u))).ToList();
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
            Hit(Pick(targets.Where(u => !u.Sunk).ToList(), rng), warhead, report);
        }
    }

    /// <summary>Each submarine attacks surface ships in its zone, unless they find it first.</summary>
    static void Submarines(Side side, Side enemy, int zone, Random rng, BattleReport report)
    {
        foreach (var sub in side.Afloat.Where(u => u.Zone == zone && u.Item.IsSubmarine).ToList())
        {
            var targets = enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsSurface).ToList();
            if (targets.Count == 0) return;
            double hunters = targets.Sum(u => u.RoundsOf(WeaponClass.AntiSub) * u.Readiness);
            if (rng.NextDouble() < 1 - Math.Exp(-hunters / Tuning.SubDetectScale))
            {
                if (rng.NextDouble() < Tuning.SubKillChance)
                {
                    sub.Sunk = true;
                    side.ValueLost += sub.Item.Price;
                    report.Sunk.Add(sub);
                }
                else sub.Damage += sub.HitPoints / 2;
                continue;
            }
            int fired = Math.Min(Tuning.TorpedoesPerAttack, sub.RoundsOf(WeaponClass.AntiShip));
            sub.Rounds[WeaponClass.AntiShip] = sub.RoundsOf(WeaponClass.AntiShip) - fired;
            report.TorpedoesFired += fired;
            for (int i = 0; i < fired; i++)
            {
                var alive = targets.Where(u => !u.Sunk).ToList();
                if (alive.Count == 0) break;
                if (rng.NextDouble() >= Tuning.TorpedoHitChance * sub.Readiness) continue;
                report.TorpedoesHit++;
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
        unit.Damage += warhead / Tuning.WarheadPerHitPoint;
        if (unit.Damage < unit.HitPoints) return;
        unit.Sunk = true;
        report.Sunk.Add(unit);
        (report.A.Units.Contains(unit) ? report.A : report.B).ValueLost += unit.Item.Price;
    }
}
