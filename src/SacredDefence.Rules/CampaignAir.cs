using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The air war, one day at a time. Aircraft fly from their side's port, where its airbase is, and reach any zone within
/// their radius. Each day:
/// <list type="number">
/// <item>Fighters split between escorting a strike and patrolling over their own ships.</item>
/// <item>Patrol aircraft search one zone each, for ships, shore sites and submarines. Enemy fighters there may shoot them down.</item>
/// <item>Strike aircraft attack the most valuable zone found. Escorts fight the enemy's fighters, then the survivors fight
/// the strike. Anti-air sites fire at every attacker, and ships fire at aircraft that must fly over them to bomb.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Enemy shore sites each side's aircraft found today, and can be struck.</summary>
    readonly Dictionary<Side, HashSet<Unit>> shoreFoundBy = new Dictionary<Side, HashSet<Unit>>();

    /// <summary>Shore sites either side found from the air today: both sides' finds, since a battle only shoots at the enemy's.</summary>
    IEnumerable<Unit> ShoreFound => shoreFoundBy.Values.SelectMany(s => s);

    void AirDay(Dictionary<Side, HashSet<int>> found)
    {
        shoreFoundBy[Player] = new HashSet<Unit>();
        shoreFoundBy[Neighbour] = new HashSet<Unit>();
        var cap = new Dictionary<Side, (int zone, List<Unit> fighters, bool warned)>();
        var escorts = new Dictionary<Side, List<Unit>>();
        foreach (var side in new[] { Player, Neighbour })
        {
            var fighters = Ready(side).Where(u => u.Item.Kind == "fighter").ToList();
            bool strikes = Ready(side).Any(Striker);
            int escortCount = strikes ? (int)Math.Round(fighters.Count * Tuning.EscortShare) : 0;
            escorts[side] = fighters.Take(escortCount).ToList();
            int zone = CapZone(side);
            var patrol = fighters.Skip(escortCount).Where(u => Reaches(side, u, zone)).ToList();
            cap[side] = (zone, patrol, Warned(side, zone));
        }

        foreach (var side in new[] { Player, Neighbour })
            Patrols(side, Enemy(side), found[side], cap[Enemy(side)]);

        foreach (var side in new[] { Player, Neighbour })
            StrikeBest(side, Enemy(side), found[side], escorts[side], cap[Enemy(side)]);
    }

    Side Enemy(Side side) => side == Player ? Neighbour : Player;
    int HomePort(Side side) => side == Player ? Theatre.DefenderPort : Theatre.AttackerPort;

    /// <summary>A side's aircraft that can fly today: not in reserve.</summary>
    IEnumerable<Unit> Ready(Side side) => side.Afloat.Where(u => u.Item.IsAircraft && u.Crew != Crew.Reserve && u.Crew != Crew.None && u.AvailableToday);

    /// <summary>Aircraft that attack ships: strike aircraft, and helicopters armed against ships.</summary>
    static bool Striker(Unit u) => u.Item.Kind == "strike" || (u.Item.Kind == "helicopter" && u.Item.LoadOf(WeaponClass.AntiShip) > 0);

    /// <summary>Aircraft that search: patrol aircraft, radar aircraft, and helicopters with no weapons against ships.</summary>
    static bool Searcher(Unit u) => u.Item.Kind == "patrol" || u.Item.Kind == "aew" || (u.Item.Kind == "helicopter" && u.Item.LoadOf(WeaponClass.AntiShip) == 0);

    bool Reaches(Side side, Unit u, int zone) => u.Item.RadiusKm >= Theatre.DistanceKm(HomePort(side), zone);

    /// <summary>Where a side's fighters patrol: over its most valuable ships at sea, or over its own coast if none are out.</summary>
    int CapZone(Side side)
    {
        var atSea = side.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsShore) && !Theatre.IsPort(u.Zone)).ToList();
        if (atSea.Count == 0) return Theatre.Objective;
        return atSea.GroupBy(u => u.Zone).OrderByDescending(g => g.Sum(u => u.Item.Price)).First().Key;
    }

    /// <summary>Whether a side's radars see raids coming into a zone: a radar aircraft that reaches it, a ground radar in range, or a ship there with an air-search radar.</summary>
    bool Warned(Side side, int zone) =>
        Ready(side).Any(u => u.Item.Kind == "aew" && Reaches(side, u, zone))
        || side.Afloat.Any(u => u.Item.IsRadarSite && u.Item.AirRadarKm >= Theatre.DistanceKm(u.Zone, zone))
        || side.Afloat.Any(u => u.Item.IsSurface && u.Zone == zone && u.Item.AirRadarKm > 0);

    /// <summary>
    /// Patrol aircraft search the zones they can reach, nearest the objective first. Each searches one zone a day.
    /// They find ships by radar, shore sites by chance, and submarines with their anti-submarine weapons.
    /// </summary>
    void Patrols(Side side, Side enemy, HashSet<int> found, (int zone, List<Unit> fighters, bool warned) enemyCap)
    {
        int enemyPort = HomePort(enemy);
        var zones = Enumerable.Range(0, Theatre.Zones.Length).Where(z => !Theatre.IsPort(z))
            .OrderBy(z => Theatre.Steps(z, Theatre.Objective)).ThenBy(z => Theatre.Steps(z, enemyPort)).ToList();
        int next = 0;
        foreach (var plane in Ready(side).Where(Searcher).ToList())
        {
            var reachable = zones.Where(z => Reaches(side, plane, z)).ToList();
            if (reachable.Count == 0) continue;
            int zone = reachable[next++ % reachable.Count];
            var report = new BattleReport { Zone = zone, A = Player, B = Neighbour, Air = true };
            // A radar that sees from the next area towards home searches from there, out of the enemy's way.
            double radar = plane.Item.SurfaceRadarKm > 0 ? Math.Min(plane.Item.SurfaceRadarKm, Tuning.AircraftHorizonKm) : Tuning.AircraftEyeKm;
            int back = Theatre.Towards(zone, HomePort(side));
            int flies = radar >= Theatre.DistanceKm(zone, back) ? back : zone;
            if (flies == enemyCap.zone)
                AirCombat(enemyCap.fighters, new List<Unit> { plane }, enemy, side, enemyCap.warned ? 1 : Tuning.UnwarnedInterceptChance, report);
            if (plane.Sunk)
            {
                Record(report);
                continue;
            }

            if (enemy.Afloat.Any(u => u.Zone == zone && u.Item.IsSurface)
                && rng.NextDouble() < 1 - Math.Exp(-radar * plane.Readiness / Tuning.ZoneSearchKm))
                found.Add(zone);
            foreach (var site in enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsShore))
                if (rng.NextDouble() < Tuning.AirBatteryFindChance * plane.Readiness)
                    shoreFoundBy[side].Add(site);
            HuntSubmarines(plane, side, enemy, zone, report);
            Record(report);
        }
    }

    /// <summary>An aircraft with anti-submarine weapons may find and attack each enemy submarine in its zone.</summary>
    void HuntSubmarines(Unit plane, Side side, Side enemy, int zone, BattleReport report)
    {
        foreach (var sub in enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsSubmarine).ToList())
        {
            int weapons = plane.RoundsOf(WeaponClass.AntiSub);
            if (weapons == 0) return;
            if (rng.NextDouble() >= 1 - Math.Exp(-weapons * plane.Readiness / Tuning.SubDetectScale)) continue;
            int fired = Math.Min(2, weapons);
            plane.Rounds[WeaponClass.AntiSub] = weapons - fired;
            side.SpentOnMissiles += fired * plane.Item.RoundPriceOf(WeaponClass.AntiSub);
            report.TorpedoesFired += fired;
            if (rng.NextDouble() < Tuning.SubKillChance) Lose(sub, enemy, report);
            else sub.Damage += sub.HitPoints / 2;
        }
    }

    /// <summary>A side's strike aircraft attack the zone where they found the most enemy value.</summary>
    void StrikeBest(Side side, Side enemy, HashSet<int> found, List<Unit> escorts, (int zone, List<Unit> fighters, bool warned) enemyCap)
    {
        var strikers = Ready(side).Where(u => Striker(u) && u.RoundsOf(WeaponClass.AntiShip) > 0).ToList();
        if (strikers.Count == 0) return;
        int best = -1;
        double bestValue = 0;
        for (int zone = 0; zone < Theatre.Zones.Length; zone++)
        {
            if (Theatre.IsPort(zone)) continue;
            double value = (found.Contains(zone) ? enemy.Afloat.Where(u => u.Zone == zone && u.Item.IsSurface).Sum(u => u.Item.Price) : 0)
                           + shoreFoundBy[side].Where(u => u.Zone == zone && !u.Sunk).Sum(u => u.Item.Price);
            if (value > bestValue && strikers.Any(u => Reaches(side, u, zone))) { best = zone; bestValue = value; }
        }
        if (best < 0) return;

        var package = strikers.Where(u => Reaches(side, u, best)).ToList();
        var escort = escorts.Where(u => Reaches(side, u, best)).ToList();
        var report = new BattleReport { Zone = best, A = Player, B = Neighbour, Air = true, Sorties = package.Count };

        // Each escort pairs off with one defending fighter, and the two fire at each other at once.
        // Defenders left over go for the strike aircraft.
        if (best == enemyCap.zone && enemyCap.fighters.Count > 0)
        {
            double meet = enemyCap.warned ? 1 : Tuning.UnwarnedInterceptChance;
            var defenders = enemyCap.fighters.Where(u => !u.Sunk && rng.NextDouble() < meet).ToList();
            var paired = Math.Min(escort.Count, defenders.Count);
            var lostEscorts = new List<Unit>();
            var lostDefenders = new List<Unit>();
            for (int i = 0; i < paired; i++)
            {
                if (Shoots(escort[i], side)) lostDefenders.Add(defenders[i]);
                if (Shoots(defenders[i], enemy)) lostEscorts.Add(escort[i]);
            }
            foreach (var u in lostDefenders) Lose(u, enemy, report);
            foreach (var u in lostEscorts) Lose(u, side, report);
            AirCombat(defenders.Skip(paired).ToList(), package, enemy, side, 1, report);
        }

        // Anti-air sites fire at every attacker. Ships fire only at aircraft that fly over them to drop bombs:
        // missile carriers launch from beyond the ships' own missiles.
        var sites = enemy.Afloat.Where(u => u.Zone == best && u.Item.IsSamSite).ToList();
        SurfaceToAir(sites, package.Where(u => !u.Sunk).ToList(), enemy, side, report);
        var ships = enemy.Afloat.Where(u => u.Zone == best && u.Item.IsSurface).ToList();
        SurfaceToAir(ships, package.Where(u => !u.Sunk && u.Item.Overfly).ToList(), enemy, side, report);

        var targetSet = new HashSet<Unit>(shoreFoundBy[side]);
        var missiles = new List<double>();
        foreach (var plane in package.Where(u => !u.Sunk))
        {
            int rounds = plane.RoundsOf(WeaponClass.AntiShip);
            plane.Rounds[WeaponClass.AntiShip] = 0;
            side.SpentOnMissiles += rounds * plane.Item.RoundPriceOf(WeaponClass.AntiShip);
            double warhead = plane.Item.WarheadOf(WeaponClass.AntiShip);
            if (plane.Item.Overfly)
            {
                // Bombs: each may hit a ship or a found site below. Point defence does not stop a bomb.
                for (int i = 0; i < rounds; i++)
                {
                    if (rng.NextDouble() >= Tuning.BombHitChance * plane.Readiness) continue;
                    var targets = enemy.Afloat.Where(u => u.Zone == best && (u.Item.IsSurface || targetSet.Contains(u))).ToList();
                    if (targets.Count == 0) break;
                    report.MissilesHit++;
                    Battle.Hit(Battle.Pick(targets, rng), warhead, report);
                }
                report.MissilesFired += rounds;
                continue;
            }
            report.MissilesFired += rounds;
            for (int i = 0; i < rounds; i++)
                if (rng.NextDouble() < Tuning.MissileReachChance * plane.Readiness)
                    missiles.Add(warhead);
        }
        Battle.Strike(missiles, enemy, best, targetSet, rng, report);
        Record(report);
    }

    /// <summary>
    /// Fighters shoot at enemy aircraft. Each engages as many targets as the tuning allows, with two missiles each while
    /// its missiles last, or one target with its guns if it has none.
    /// </summary>
    void AirCombat(List<Unit> shooters, List<Unit> targets, Side shooterSide, Side targetSide, double engageChance, BattleReport report)
    {
        foreach (var f in shooters.Where(u => !u.Sunk))
        {
            if (rng.NextDouble() >= engageChance) continue;
            for (int engagement = 0; engagement < Tuning.EngagementsPerFighter; engagement++)
            {
                var alive = targets.Where(u => !u.Sunk).ToList();
                if (alive.Count == 0) return;
                var target = alive[rng.Next(alive.Count)];
                int missiles = Math.Min(Tuning.AamsPerTarget, f.RoundsOf(WeaponClass.AntiAir));
                if (missiles == 0)
                {
                    if (engagement == 0 && rng.NextDouble() < Tuning.GunKillChance * f.Readiness) Lose(target, targetSide, report);
                    break;
                }
                f.Rounds[WeaponClass.AntiAir] -= missiles;
                shooterSide.SpentOnMissiles += missiles * f.Item.RoundPriceOf(WeaponClass.AntiAir);
                for (int m = 0; m < missiles && !target.Sunk; m++)
                    if (rng.NextDouble() < Tuning.AamKillChance * f.Readiness) Lose(target, targetSide, report);
            }
        }
    }

    /// <summary>Ships or sites fire anti-air missiles at aircraft, each guiding as many at once as it has channels.</summary>
    void SurfaceToAir(List<Unit> defenders, List<Unit> aircraft, Side defenderSide, Side aircraftSide, BattleReport report)
    {
        foreach (var d in defenders)
        {
            int channels = d.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall;
            foreach (var plane in aircraft.Where(u => !u.Sunk).Take(channels))
            {
                int shots = Math.Min(Tuning.SamsPerAircraft, d.RoundsOf(WeaponClass.AntiAir));
                if (shots == 0) break;
                d.Rounds[WeaponClass.AntiAir] -= shots;
                defenderSide.SpentOnMissiles += shots * d.Item.RoundPriceOf(WeaponClass.AntiAir);
                for (int s = 0; s < shots && !plane.Sunk; s++)
                    if (rng.NextDouble() < Tuning.SamKillAircraftChance * d.Readiness) Lose(plane, aircraftSide, report);
            }
        }
    }

    /// <summary>One fighter's attack on one enemy aircraft: two missiles if it has them, else its guns. True if it kills.</summary>
    bool Shoots(Unit f, Side side)
    {
        int missiles = Math.Min(Tuning.AamsPerTarget, f.RoundsOf(WeaponClass.AntiAir));
        if (missiles == 0) return rng.NextDouble() < Tuning.GunKillChance * f.Readiness;
        f.Rounds[WeaponClass.AntiAir] -= missiles;
        side.SpentOnMissiles += missiles * f.Item.RoundPriceOf(WeaponClass.AntiAir);
        for (int m = 0; m < missiles; m++)
            if (rng.NextDouble() < Tuning.AamKillChance * f.Readiness) return true;
        return false;
    }

    static void Lose(Unit unit, Side side, BattleReport report)
    {
        if (unit.Sunk) return;
        unit.Sunk = true;
        side.ValueLost += unit.Item.Price;
        report.Sunk.Add(unit);
    }

    void Record(BattleReport report)
    {
        if (report.MissilesFired + report.TorpedoesFired == 0 && report.Sunk.Count == 0) return;
        Battles.Add(report);
        Say(Describe(report));
    }
}
