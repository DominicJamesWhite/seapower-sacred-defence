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
/// aircraft that fly overhead and against missiles, and its anti-submarine ships, submarines and aircraft.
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

    /// <summary>The damage a day that denies an area to ships of some total hull: enough to hurt one ship
    /// (Tuning.ControlThreat), or Tuning.ControlLoss of them if that is more. A strong force holds an area under fire that
    /// would turn a lone ship away.</summary>
    public static double DamageToControl(double hull) => Math.Max(Tuning.ControlThreat, Tuning.ControlLoss * hull);

    public Control ControlOf(int area)
    {
        double Hull(Side s) => s.Afloat.Where(u => u.Zone == area && u.Item.IsSurface).Sum(u => Math.Max(0, u.HitPoints - u.Damage));
        bool player = Threat(Player, Neighbour, area) >= DamageToControl(Hull(Neighbour));
        bool neighbour = Threat(Neighbour, Player, area) >= DamageToControl(Hull(Player));
        return player && neighbour ? Control.Contested : player ? Control.Player : neighbour ? Control.Neighbour : Control.Nobody;
    }

    /// <summary>What is taken to be true of both sides' units, for Threat: the truth (Truth), or what one side believes
    /// (Seen).</summary>
    sealed class Picture
    {
        /// <summary>The chance that a ship, submarine or battery can strike at the area, and that an aircraft is fit and can
        /// reach it.</summary>
        public Func<Unit, double> Covers, Flies;
        /// <summary>The target side's ships in the area, each with the chance it is there.</summary>
        public List<(Unit ship, double chance)> Present;
        /// <summary>The share of a unit's strength left, and its rounds of a kind.</summary>
        public Func<Unit, double> Strength;
        public Func<Unit, WeaponClass, int> Rounds;
        /// <summary>The side whose belief it is, or null for the truth. It knows its own minefields, and of the enemy's only
        /// those it has found.</summary>
        public Side Viewer;
    }

    /// <summary>Both sides as they are.</summary>
    Picture Truth(Side side, Side enemy, int area)
    {
        var ready = new HashSet<Unit>(Ready(side).Concat(Ready(enemy)));
        return new Picture
        {
            Covers = u => Covers(u, area) ? 1 : 0,
            Flies = u => ready.Contains(u) && Reaches(SideOf(u), u, area) ? 1 : 0,
            Present = enemy.Afloat.Where(u => u.Zone == area && u.Item.IsSurface).Select(u => (u, 1.0)).ToList(),
            Strength = u => u.Strength,
            Rounds = (u, c) => u.RoundsOf(c),
        };
    }

    /// <summary>
    /// The damage, in hit points, a side could do in one day to enemy ships in an area, after the enemy's defences there.
    /// A rough measure for deciding control, not a forecast of a battle: an estimate that resolves nothing.
    /// </summary>
    public double Threat(Side side, Side enemy, int area, bool onlyAircraft = false, bool onlySubmarines = false) =>
        Threat(side, enemy, area, Truth(side, enemy, area), onlyAircraft, onlySubmarines);

    /// <summary>The same, with both sides as a picture has them. Defences wear an attack down by degrees: shots are spread at
    /// random over what they are fired at, so a few missiles may get through a strong defence, and many are thinned by a
    /// weak one.</summary>
    double Threat(Side side, Side enemy, int area, Picture view, bool onlyAircraft = false, bool onlySubmarines = false)
    {
        var defenders = view.Present;

        // Missiles from ships and batteries that cover the area, and from aircraft that reach it.
        double missiles = 0, missileDamage = 0, bombDamage = 0;
        if (!onlyAircraft && !onlySubmarines)
            foreach (var u in side.Afloat.Where(u => u.Item.IsSurface || u.Item.IsBattery))
            {
                int rounds = view.Rounds(u, WeaponClass.AntiShip);
                double chance = rounds <= 0 ? 0 : view.Covers(u);
                if (chance <= 0) continue;
                double flying = Math.Min(rounds, (u.Item.LoadOf(WeaponClass.AntiShip) + 1) / 2) * Tuning.BattleRounds
                                * Tuning.MissileReachChance * u.Readiness * view.Strength(u);
                flying = Math.Min(flying, rounds) * chance;
                missiles += flying;
                missileDamage += flying * u.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint;
            }
        var strikers = onlySubmarines ? new List<(Unit plane, double chance)>()
            : side.Afloat.Where(Striker).Select(u => (plane: u, chance: view.Flies(u))).Where(p => p.chance > 0).ToList();
        if (strikers.Count > 0)
        {
            var survives = AirSurvival(strikers, side, enemy, area, u => u.Item.Overfly ? 0 : u.Item.RangeOf(WeaponClass.AntiShip), view);
            // Aircraft that fly overhead to bomb also meet the anti-air missiles of the ships and sites there.
            double bombers = strikers.Where(p => p.plane.Item.Overfly).Sum(p => p.chance * survives(p.plane));
            double overheadShare = bombers <= 0 ? 0 : Math.Exp(-AntiAirKills(enemy, area, defenders, view) / Math.Max(1, bombers));
            foreach (var (u, chance) in strikers)
            {
                double survive = survives(u) * chance, overhead = survive * overheadShare;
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
        double damage = missileDamage * MissileLeak(missiles, SamShots(defenders, view)) + bombDamage;
        if (!onlyAircraft && !onlySubmarines) damage += GunDamage(side, area, defenders, view);

        // Torpedoes from submarines that cover the area, unless the enemy's anti-submarine forces find them first: its
        // surface ships there, its submarines that cover the area, and its searching aircraft that reach it.
        if (!onlyAircraft)
        {
            double hunters = defenders.Sum(d => Hunting(d.ship, view) * d.chance)
                             + enemy.Afloat.Where(u => u.Item.IsSubmarine).Sum(u => view.Covers(u) * Hunting(u, view))
                             + enemy.Afloat.Where(u => u.Item.IsAircraft && Searcher(u)).Sum(u => view.Flies(u) * Hunting(u, view));
            double unseen = Math.Exp(-hunters / Tuning.SubDetectScale);
            foreach (var sub in side.Afloat.Where(u => u.Item.IsSubmarine))
                damage += Math.Min(Tuning.TorpedoesPerAttack, view.Rounds(sub, WeaponClass.AntiShip)) * Tuning.TorpedoHitChance * sub.Readiness
                          * sub.Item.WarheadOf(WeaponClass.AntiShip) / Tuning.WarheadPerHitPoint * unseen * view.Covers(sub);
        }

        // Mines the side has laid in the enemy's lane.
        if (!onlyAircraft && !onlySubmarines)
            damage += MineHitChance(side, area, FleetBeamM(enemy), knownOnly: view.Viewer != null && side != view.Viewer) * Tuning.MineWarhead / Tuning.WarheadPerHitPoint;
        return damage;
    }

    /// <summary>The anti-air missiles some ships can fire at missiles in a day's fighting, as far as their channels and rounds
    /// allow.</summary>
    static double SamShots(List<(Unit ship, double chance)> ships, Picture view) => ships.Sum(d =>
        Math.Min(view.Rounds(d.ship, WeaponClass.AntiAir), (d.ship.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall) * Tuning.BattleRounds)
        * d.ship.Readiness * view.Strength(d.ship) * d.chance);

    /// <summary>The share of some missiles that gets through some anti-air shots, then point defence. Each missile meets the
    /// shots ÷ the missiles, and each shot kills with Tuning.SamKillChance.</summary>
    static double MissileLeak(double missiles, double shots) =>
        Math.Pow(1 - Tuning.SamKillChance, shots / Math.Max(1, missiles)) * (1 - Tuning.PointDefenceChance);

    /// <summary>
    /// The damage, in hit points, a side's guns could do to enemy ships passing through an area. Each warship there, or
    /// able to sail there (Covers), and each coastal battery in the area fires every shell a minute its guns give
    /// (Item.Gun) while an enemy ship crosses its range: twice the range ÷ the ship's speed, at most the shells it holds.
    /// Each shell hits at the game's chance against a ship at that speed (GunHitChance). Guns reach only the share of the
    /// area inside their range, over the area's size, its width squared: a circle of that radius round a ship, a half
    /// circle from the shore for a battery. In a wide area most enemy ships are out of gun range; in a 20 km area of a
    /// real map, none is. Shells are not shot down.
    /// </summary>
    double GunDamage(Side side, int area, List<(Unit ship, double chance)> defenders, Picture view)
    {
        double knots = defenders.Where(d => d.ship.Item.CruiseKnots > 0).Select(d => d.ship.Item.CruiseKnots).DefaultIfEmpty(Tuning.TypicalTransitKnots).Average();
        double size = Math.Max(1, Theatre.Areas[area].WidthKm * Theatre.Areas[area].WidthKm);
        double damage = 0;
        foreach (var u in side.Afloat.Where(u => WeaponReach.FiresGuns(u.Item) && !u.Sunk && (u.Item.IsBattery || u.Item.IsSurface)))
        {
            // A battery's guns reach only the area it stands in.
            double chance = u.Item.IsBattery && u.Zone != area ? 0 : view.Covers(u);
            if (chance <= 0) continue;
            var g = u.Item.Gun;
            double minutes = 2 * g.RangeKm / (knots * Tuning.KmPerNauticalMile) * 60;
            double shells = Math.Min(g.Shells, g.RoundsPerMinute * minutes);
            double reach = Math.Min(1, Math.PI * g.RangeKm * g.RangeKm * (u.Item.IsBattery ? 0.5 : 1) / size);
            damage += shells * GunHitChance(knots) * g.Power / Tuning.WarheadPerHitPoint * u.Readiness * view.Strength(u) * reach * chance;
        }
        return damage;
    }

    /// <summary>How well a unit hunts submarines: the game's anti-submarine score for it, times its readiness and the share
    /// of its anti-submarine weapons it still has. A submarine's torpedoes are its anti-ship rounds.</summary>
    static double Hunting(Unit u) => Hunting(u, u.RoundsOf);

    static double Hunting(Unit u, Picture view) => Hunting(u, c => view.Rounds(u, c));

    static double Hunting(Unit u, Func<WeaponClass, int> rounds)
    {
        var c = u.Item.LoadOf(WeaponClass.AntiSub) > 0 ? WeaponClass.AntiSub : WeaponClass.AntiShip;
        int load = u.Item.LoadOf(c);
        double stock = load > 0 ? Math.Min(1, (double)rounds(c) / load) : 1;
        return u.Item.Scores.AntiSub * u.Readiness * stock;
    }

    /// <summary>
    /// Whether a ship, battery or submarine can strike at an area: it is in the area, or the area's middle is within its
    /// reach of the middle of its own. A ship's or battery's reach is its anti-ship missiles' range; a ship's or
    /// submarine's is also the distance it sails at cruising speed in Tuning.ReachHours. Ships on a long passage reach
    /// nothing.
    /// </summary>
    bool Covers(Unit u, int area) => CoversFrom(u, u.Zone, area);

    /// <summary>The same, for a unit taken to be in some area.</summary>
    bool CoversFrom(Unit u, int from, int area)
    {
        if (from == area) return true;
        if (from < 0 || from >= Theatre.Areas.Count || from == Theatre.Passage || area == Theatre.Passage) return false;
        double reach = u.Item.IsSubmarine ? 0 : u.Item.RangeOf(WeaponClass.AntiShip);
        if (!u.Item.IsShore) reach = Math.Max(reach, OwnKnots(u) * Tuning.KmPerNauticalMile * Tuning.ReachHours);
        return Theatre.DistanceKm(from, area) <= reach;
    }

    /// <summary>
    /// The share of a strike that would get through the enemy's fighters over an area. Each enemy fighter that reaches the
    /// area and stays to guard it, rather than escort its own side's strikes, is counted as able to shoot down about one
    /// attacker. Each of the striking side's own fighters that reaches the area keeps about one of them busy. Kills fall at
    /// random over the strike, so some aircraft may meet two fighters and others none. An estimate for planning; it resolves
    /// nothing.
    /// </summary>
    double AirSurvival(int strikers, Side side, Side enemy, int area, Picture view = null) =>
        Math.Exp(-GuardKills(side, enemy, area, view ?? Truth(side, enemy, area)) / Math.Max(1, strikers));

    /// <summary>
    /// Each striker's share of a strike that gets through the enemy's fighters over an area, as AirSurvival counts them,
    /// when each fires from its own range. The guards reach as far past the area as their radius leaves them, plus their
    /// air-to-air missiles' range. A striker meets them for the share of that reach it must fly into: all of it to fly
    /// overhead, none to fire from beyond it (tools/research/force-mix-costs.md).
    /// </summary>
    Func<Unit, double> AirSurvival(List<(Unit plane, double chance)> strikers, Side side, Side enemy, int area, Func<Unit, double> firingKm, Picture view)
    {
        double kills = GuardKills(side, enemy, area, view);
        var bases = (HasOwnAirBases(enemy) ? enemy.Afloat.Where(AirSiteWorks).Select(b => b.Zone) : new[] { HomePort(enemy) }).DefaultIfEmpty(HomePort(enemy)).ToList();
        double fromBase = bases.Min(b => Theatre.DistanceKm(b, area));
        var guards = enemy.Afloat.Where(u => AirFighter(u)).Select(u => (plane: u, weight: view.Flies(u) * FighterKills(u))).Where(g => g.weight > 0).ToList();
        double all = guards.Sum(g => g.weight);
        double reach = all <= 0 ? 0 : guards.Sum(g => g.weight * (g.plane.Item.RangeOf(WeaponClass.AntiAir)
            + Math.Max(0, g.plane.Item.RadiusKm - (g.plane.CarrierId > 0 ? 0 : fromBase)))) / all;
        double n = Math.Max(1, strikers.Sum(p => p.chance));
        return u => Math.Exp(-kills * (reach <= 0 ? 1 : Math.Max(0, reach - firingKm(u)) / reach) / n);
    }

    /// <summary>Attackers the enemy's guarding fighters over an area could shoot down, less those the striking side's
    /// escorts keep busy.</summary>
    double GuardKills(Side side, Side enemy, int area, Picture view)
    {
        double Fighters(Side s) => s.Afloat.Where(u => AirFighter(u)).Sum(u => view.Flies(u) * FighterKills(u));
        return Math.Max(0, Fighters(enemy) * (1 - Tuning.EscortShare) - Fighters(side) * Tuning.EscortShare);
    }

    /// <summary>Attackers one fighter could shoot down: about one, fewer with few missiles or low readiness.</summary>
    static double FighterKills(Unit u) => Math.Min(1, u.RoundsOf(WeaponClass.AntiAir) * Tuning.AamKillChance) * u.Readiness;

    /// <summary>The share of a raid on an area's sites that would get through: past the defending side's fighters, as
    /// AirSurvival counts them, and over its anti-air sites there.</summary>
    double AirSurvival(int strikers, Side enemy, int area)
    {
        var side = Enemy(enemy);
        var view = Truth(side, enemy, area);
        double survive = AirSurvival(strikers, side, enemy, area, view);
        return survive * Math.Exp(-AntiAirKills(enemy, area, new List<(Unit, double)>(), view) / Math.Max(1, strikers * survive));
    }

    /// <summary>Aircraft the anti-air missiles of a side's ships and sites in an area could shoot down in a day, when the
    /// aircraft fly overhead: each fires up to Tuning.SamsPerAircraft at each aircraft, through each of its channels, as far
    /// as its rounds go.</summary>
    double AntiAirKills(Side side, int area, List<(Unit ship, double chance)> ships, Picture view)
    {
        double Kills(Unit u, int channels) =>
            Math.Min(view.Rounds(u, WeaponClass.AntiAir), channels * Tuning.SamsPerAircraft) * Tuning.SamKillAircraftChance * u.Readiness * view.Strength(u);
        return ships.Sum(d => d.chance * Kills(d.ship, d.ship.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall))
               + side.Afloat.Where(u => u.Zone == area && u.Item.IsSamSite).Sum(u => Kills(u, Tuning.SamChannelsSmall));
    }
}
