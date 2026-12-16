using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What a side's staff think would happen to a force of its own in an area.</summary>
public struct Estimate
{
    /// <summary>Damage, in hit points, the side could do there in a day, and the enemy could do to the force.</summary>
    public double Ours, Theirs;
    /// <summary>The hit points left in the force, and in the enemy ships believed able to fight there.</summary>
    public double OurHull, TheirHull;

    /// <summary>The damage a day to each side, as a multiple of its hull. Against an enemy with no ships there, only
    /// aircraft, mines or batteries, the side does not wear it down: it counts as one fleet a day.</summary>
    double LossRate => OurHull <= 0 ? (Theirs > 0 ? 100 : 0) : Theirs / OurHull;
    double KillRate => TheirHull <= 0 ? 1 : Ours / TheirHull;

    /// <summary>The share of the force it would lose in some days. Hits fall at random, so some fall on ships already
    /// wrecked, and the share nears all of it but never passes it.</summary>
    public double LossOver(double days) => 1 - Math.Exp(-LossRate * days);
    public double LossShare => LossOver(1);

    /// <summary>The days a fight would last: until most of the enemy's ships there are gone, at most
    /// Tuning.AdvanceDays.</summary>
    public double FightDays => TheirHull <= 0 || KillRate <= 0 ? Tuning.AdvanceDays : Math.Min(Tuning.AdvanceDays, 2 / KillRate);

    /// <summary>How much faster the enemy would be worn down than the force: above 1, the force wins a fight to the end.
    /// The comparison is Hughes's salvo exchange, from Fleet Tactics (1986). It is not capped when both would be
    /// destroyed, so a lopsided fight shows as one.</summary>
    public double Odds => LossRate <= 1e-6 ? 100 : Math.Min(100, KillRate / LossRate);

    /// <summary>Whether the side would control the area alone, as ControlOf judges it.</summary>
    public bool Held => Ours >= Campaign.DamageToControl(TheirHull) && Theirs < Campaign.DamageToControl(OurHull);
}

/// <summary>
/// The estimate of the situation that every decision of the computer's commanders starts from, on either side.
/// <list type="bullet">
/// <item>It uses the same sums as control of the sea (Threat), so the plan and its outcome are judged alike.</item>
/// <item>An enemy unit seen in the last Tuning.ContactMinutes is where it was seen, as damaged as it was then. One not
/// seen may be anywhere its navy is likely to be, and counts whole, for the share of those areas it could strike from.</item>
/// <item>The enemy's air bases are known. Its carriers are where they were seen, or may be. Its aircraft count for the
/// share usually fit to fly. Its rounds are taken as full, as nobody can count them. Only its known minefields count.</item>
/// <item>The number of enemy units comes from intelligence, as before the war, with an error of the staff's that
/// experience corrects (Learn). Ships sunk are known to be sunk.</item>
/// <item>Its own rounds, damage and readiness are known: a ship without missiles adds nothing.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    readonly Dictionary<Side, double> staffError = new Dictionary<Side, double>();

    /// <summary>How far a side's staff misjudge the enemy's strength: drawn once from the seed with dice of its own, then
    /// corrected by what its fights cost it.</summary>
    double StaffError(Side side)
    {
        if (staffError.TryGetValue(side, out double e)) return e;
        var dice = new Random(unchecked(Seed * 69621 ^ (side == Player ? 0x51a7 : 0x7e03)));
        double u1 = 1 - dice.NextDouble(), u2 = dice.NextDouble();
        return staffError[side] = Math.Exp(Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2) * Tuning.NeighbourIntelError);
    }

    /// <summary>
    /// A side learns from a fight: if a force lost more than its staff expected, they rate the enemy higher from then on, and
    /// lower if it lost less. Each lesson moves their error half the way, on a log scale, and by at most half or double the
    /// loss expected. Shares are of the force's strength when it sailed. Nothing is learned from a force that expected and
    /// met almost nothing.
    /// </summary>
    void Learn(Side side, double expected, double lost)
    {
        if (Math.Max(expected, lost) < Tuning.LessonLeast) return;
        double ratio = Math.Clamp((lost + Tuning.LessonLeast) / (expected + Tuning.LessonLeast), 0.5, 2);
        staffError[side] = Math.Clamp(StaffError(side) * Math.Sqrt(ratio), 1 / Tuning.LessonMost, Tuning.LessonMost);
    }

    /// <summary>How the computer fights on a side: the concept of its doctrine. In a watched campaign the defender's
    /// doctrine is that of the fleet it commissioned (HumanDoctrine).</summary>
    public WarConcept ConceptOf(Side side) => WarConcept.Of(side == Computer ? Doctrine : HumanDoctrine ?? Doctrine);

    /// <summary>The areas a side's ships are likely to be in when unseen: its port, and those within
    /// Tuning.LikelyKm of its own waters, the objective, or the way between.</summary>
    List<int> LikelyAreas(Side of)
    {
        if (likely.TryGetValue(of, out var known)) return known;
        int port = HomePort(of);
        var way = new HashSet<int>(Theatre.Route(port, Theatre.Objective)) { port, Theatre.Objective };
        if (of == Player) way.Add(Theatre.DefenderWaters);
        return likely[of] = Theatre.SeaAreas.Where(a => way.Any(w => w == a || Theatre.DistanceKm(a, w) <= Tuning.LikelyKm)).ToList();
    }
    readonly Dictionary<Side, List<int>> likely = new Dictionary<Side, List<int>>();

    /// <summary>A side's fresh contact on an enemy unit, or null.</summary>
    Contact ContactOn(Side viewer, Unit u) =>
        contacts.TryGetValue(viewer, out var seen) && seen.TryGetValue(u, out var c) && Fresh(c) ? c : null;

    /// <summary>The chance, as a side sees it, that an enemy unit can strike at an area.</summary>
    double ChanceCovers(Side viewer, Unit u, int area)
    {
        if (ContactOn(viewer, u) is Contact c) return CoversFrom(u, c.Zone, area) ? 1 : 0;
        // Fixed sites are always known.
        if (u.Item.IsFixedSite) return CoversFrom(u, u.Zone, area) ? 1 : 0;
        var enemy = Enemy(viewer);
        var areas = u.Item.IsShore ? Theatre.SeaAreas.Where(a => Theatre.IsCoastOf(enemy == Player, a)).ToList() : LikelyAreas(enemy);
        return areas.Count == 0 ? 0 : (double)areas.Count(a => CoversFrom(u, a, area)) / areas.Count;
    }

    /// <summary>The chance, as a side sees it, that an enemy aircraft is fit and can reach an area: from its known air bases,
    /// or from its carrier where that was seen or may be.</summary>
    double ChanceFlies(Side viewer, Unit u, int area)
    {
        var enemy = Enemy(viewer);
        if (u.Crew == Crew.Reserve || u.Crew == Crew.None || u.ArrivesDay > Today) return 0;
        double radius = u.Item.RadiusKm;
        if (u.CarrierId == 0)
            return (HasOwnAirBases(enemy) ? enemy.Afloat.Where(AirSiteWorks).Select(b => b.Zone) : new[] { HomePort(enemy) })
                .Any(b => Theatre.DistanceKm(b, area) <= radius) ? Tuning.AircraftAvailability : 0;
        var carrier = enemy.Afloat.FirstOrDefault(c => c.Id == u.CarrierId);
        if (carrier == null) return 0;
        if (ContactOn(viewer, carrier) is Contact seen) return Theatre.DistanceKm(seen.Zone, area) <= radius ? Tuning.AircraftAvailability : 0;
        var areas = LikelyAreas(enemy);
        return areas.Count == 0 ? 0 : Tuning.AircraftAvailability * areas.Count(a => Theatre.DistanceKm(a, area) <= radius) / areas.Count;
    }

    /// <summary>Whether a side's staff think enemy strike aircraft could reach an area: at least one fit to fly, likely.</summary>
    internal bool FacesAirAttack(Side side, int area) => Enemy(side).Afloat.Where(u => u.Item.IsAircraft && Striker(u)).Sum(u => ChanceFlies(side, u, area)) >= 1;

    /// <summary>What a side believes about the units of both sides, for Threat: see Picture. Its own units are as they are,
    /// and the enemy's as the class comment says.</summary>
    Picture Seen(Side viewer, int area)
    {
        bool Mine(Unit u) => viewer.Units.Contains(u);
        var ready = new HashSet<Unit>(Ready(viewer));
        return new Picture
        {
            Covers = u => Mine(u) ? Covers(u, area) ? 1 : 0 : ChanceCovers(viewer, u, area),
            Flies = u => Mine(u) ? ready.Contains(u) && Reaches(viewer, u, area) ? 1 : 0 : ChanceFlies(viewer, u, area),
            Strength = u => Mine(u) ? u.Strength : ContactOn(viewer, u)?.Strength ?? 1,
            Rounds = (u, c) => Mine(u) ? u.RoundsOf(c) : u.Item.LoadOf(c),
            Viewer = viewer,
        };
    }

    /// <summary>A side's estimate for a force of its ships in an area, as if the force were there now.</summary>
    Estimate Assess(Side side, int area, ICollection<Unit> force)
    {
        var enemy = Enemy(side);
        var ships = force.Where(u => u.Item.IsSurface && !u.Sunk).ToList();
        var inForce = new HashSet<Unit>(force);
        var view = Seen(side, area);
        // Each enemy ship's chance to be in reach is worked out once.
        var chance = enemy.Afloat.Where(u => !u.Item.IsAircraft).ToDictionary(u => u, u => view.Covers(u));
        double Reach(Unit u) => chance.TryGetValue(u, out double p) ? p : inForce.Contains(u) || !u.Item.IsSurface && Covers(u, area) ? 1 : 0;
        view.Covers = Reach;
        double error = StaffError(side);

        view.Present = chance.Where(p => p.Key.Item.IsSurface && p.Value > 0).Select(p => (p.Key, p.Value)).ToList();
        double ours = Threat(side, enemy, area, view);
        view.Present = ships.Select(u => (u, 1.0)).ToList();
        double theirs = Threat(enemy, side, area, view) * error;
        return new Estimate
        {
            Ours = ours, Theirs = theirs,
            OurHull = ships.Sum(u => Math.Max(0, u.HitPoints - u.Damage)),
            TheirHull = chance.Where(p => p.Key.Item.IsSurface).Sum(p => p.Value * p.Key.HitPoints * view.Strength(p.Key)) * error,
        };
    }

    /// <summary>The share of the enemy's surface fleet, by hit points, that a side has seen within some hours.</summary>
    double ShareSeen(Side side, int hours)
    {
        var ships = Enemy(side).Afloat.Where(u => u.Item.IsWarship && Theatre.IsSea(u.Zone)).ToList();
        double all = ships.Sum(u => u.HitPoints);
        if (all <= 0) return 1;
        if (!contacts.TryGetValue(side, out var seen)) return 0;
        return ships.Where(u => seen.TryGetValue(u, out var c) && WarMinute - c.Minute <= hours * 60).Sum(u => u.HitPoints) / all;
    }

    // ---------- Time and will ----------

    /// <summary>The share of the attacker's whole will that losing some value of its forces costs it: see EndOfDay.</summary>
    double WillCost(double value) => value / Math.Max(1, resolveAtWarStart * 2) * (WarPlan == Plan.Strike ? Tuning.StrikeWillFactor : 1);

    /// <summary>
    /// How pressed for time the attacker is, from 0 to 1: the days its plan still needs, over the days before its will runs
    /// out or outside powers end the war, whichever is sooner. At 1, waiting any longer loses the war, so it stakes all it has.
    /// </summary>
    double Urgency
    {
        get
        {
            double perDay = Tuning.WillLossPerDay * (WarPlan == Plan.Strike ? Tuning.StrikeWillFactor : 1);
            // Will lost to fighting and damage so far is taken to go on at the same rate.
            if (WarDay > 0) perDay = Math.Max(perDay, (1 - Will) / WarDay);
            double left = Will / Math.Max(1e-9, perDay);
            if (PressurePerDay > 0) left = Math.Min(left, (Tuning.CeasefiresToEndWar - Ceasefires - Pressure) / PressurePerDay);
            double needed = WarPlan switch
            {
                Plan.Blockade => Tuning.BlockadeDaysToWin - BlockadeDays,
                Plan.Land => DaysToHold - GoalDaysHeld + 2 * DaysToSail(Theatre.AttackerPort, LandingArea),
                _ => Tuning.StrikeCampaignDays,
            };
            return left <= 0 ? 1 : Math.Clamp(needed / left, 0, 1);
        }
    }

    /// <summary>Urgency from 0 to 1 for either side: attacker uses its war-clock urgency, defender scales up when its
    /// sites or homeland are under immediate threat.</summary>
    public double SideUrgency(Side side) => side == Neighbour ? Urgency : Math.Clamp(1.0 - Support, 0.25, 1.0);

    /// <summary>The odds a commander asks for, from those its concept sets: down to half when out of time.</summary>
    double Asked(double odds) => odds * (1 - Tuning.UrgentOddsCut * Urgency);

    // ---------- Ships fit to fight ----------

    /// <summary>Ships and submarines of the computer's gone home for weapons, and those gone home to be mended. The first
    /// sail again once nearly full, or at once if the war stock has no more for them and they still carry a fair load. The
    /// second sail again once mended.</summary>
    readonly HashSet<Unit> rearming = new HashSet<Unit>(), laidUp = new HashSet<Unit>();

    /// <summary>Whether a ship or submarine is whole enough and armed enough to fight. It is out of weapons once its main
    /// ones, those against ships, or against submarines if it has none, are nearly gone, whatever else it carries.</summary>
    bool FightingFit(Side side, Unit u)
    {
        if (!Fit(u)) laidUp.Add(u);
        else if (u.Damage <= 0.01 * u.HitPoints) laidUp.Remove(u);
        double left = MainWeaponsLeft(u);
        if (left < Tuning.RaidWeapons) rearming.Add(u);
        else if (left >= Tuning.ReturnAbove || FriendlyPort(side, u.Zone) && !CanTakeRounds(side, u)) rearming.Remove(u);
        return !laidUp.Contains(u) && !rearming.Contains(u);
    }

    /// <summary>The share of its main weapons a unit has left: those against ships, else those against submarines, else
    /// those against aircraft. A unit with none counts as full.</summary>
    static double MainWeaponsLeft(Unit u)
    {
        foreach (var c in new[] { WeaponClass.AntiShip, WeaponClass.AntiSub, WeaponClass.AntiAir })
            if (u.Item.LoadOf(c) > 0) return (double)u.RoundsOf(c) / u.Item.LoadOf(c);
        return 1;
    }

    // ---------- Air strikes ----------

    /// <summary>
    /// The aircraft a side's staff think a strike on some ships and sites needs: the fewest whose missiles or bombs, after the
    /// enemy's fighters, anti-air missiles and point defence, do Tuning.StrikeWorthHits hits on each of up to three of them,
    /// times the mass its concept asks for. The defences are worked out as in Threat.
    /// </summary>
    public int StrikersNeeded(Side side, int area, ICollection<Unit> targets, ICollection<Unit> strikers)
    {
        var able = strikers.Where(u => u.Item.LoadOf(WeaponClass.AntiShip) > 0).ToList();
        if (able.Count == 0 || targets.Count == 0) return 0;
        var view = Seen(side, area);
        var ships = targets.Where(u => u.Item.IsSurface).Select(u => (u, 1.0)).ToList();
        double hits = Math.Min(3, targets.Count) * Tuning.StrikeWorthHits;
        double load = able.Average(u => u.Item.LoadOf(WeaponClass.AntiShip) * u.Readiness);
        bool overhead = able.Count(u => u.Item.Overfly) * 2 > able.Count;
        double guards = GuardKills(side, Enemy(side), area, view) * StaffError(side);
        double shots = SamShots(ships, view), overheadKills = overhead ? AntiAirKills(Enemy(side), area, ships, view) : 0;
        // Opportunistic EW aircraft in reach degrade radar-guided SAM/interceptor lethality by up to 22%,
        // scaled by EW score vs defender AAW quality (never reading ASM/torpedo AntiJammer).
        double ewScale = EwSuppressionFactor(side, Enemy(side), area, ships);
        guards *= ewScale;
        shots *= ewScale;
        overheadKills *= ewScale;
        int n = 2;
        for (; n < Tuning.StrikeMostPlanes; n++)
        {
            double through = n * Math.Exp(-(guards + overheadKills) / n) * load;
            double landed = overhead ? through * Tuning.BombHitChance
                : through * Tuning.MissileReachChance * MissileLeak(through * Tuning.MissileReachChance, shots);
            if (landed >= hits) break;
        }
        return (int)Math.Ceiling(n * ConceptOf(side).StrikeMass);
    }

    /// <summary>Multiplier (0.78–1.0) on enemy radar-guided air defences when the attacker has ready EW aircraft that can
    /// reach the area, scaled by EW platform quality vs defender AAW quality (capped so EW never becomes an auto-win).</summary>
    double EwSuppressionFactor(Side attacker, Side defender, int area, List<(Unit u, double p)> ships)
    {
        var ew = Ready(attacker).Where(u => u.Item.Kind == "ew" && Reaches(attacker, u, area)).ToList();
        if (ew.Count == 0) return 1.0;
        double ewPower = Math.Min(1.0, ew.Max(u => u.Item.Scores.ElectronicWarfare * u.Readiness) / 40.0);
        if (ewPower <= 0) ewPower = 0.6;
        double defQuality = ships.Count > 0 ? Math.Clamp(ships.Average(s => s.u.Item.AntiAirKill), 0.2, 0.9) : 0.5;
        double reduction = Math.Clamp(0.22 * ewPower * (1.2 - 0.5 * defQuality), 0.05, 0.22);
        return 1.0 - reduction;
    }

    /// <summary>For the tactical view: the fewest aircraft the computer's air staff sends to strike some units round a point,
    /// and how many it wants. Zero for both if none of them is a unit of the campaign's.</summary>
    public (int least, int wanted) StrikeSize(Side side, double x, double y, ICollection<int> targets)
    {
        int area = Theatre.AreaAt(x, y);
        var units = Enemy(side).Afloat.Where(u => targets.Contains(u.Id) && (u.Item.IsSurface || u.Item.IsShore)).ToList();
        var strikers = Ready(side).Where(u => Striker(u) && Reaches(side, u, area)).ToList();
        if (units.Count == 0 || strikers.Count == 0) return (0, 0);
        return (StrikeLeast(side, area, units, strikers), StrikersNeeded(side, area, units, strikers));
    }
}
