using System;

namespace SacredDefence;

/// <summary>
/// How far each unit's weapons and sonar reach. The rules use these to find where a fight would start, so that a time
/// jump stops there and the game fights it. They decide no fight.
/// </summary>
public static class WeaponReach
{
    /// <summary>The distance between two units, in km on the map.</summary>
    public static double Km(Unit a, Unit b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    // ---------- What each unit carries ----------

    /// <summary>Whether an item's anti-ship load is described only by the older totals, with no split into missiles and
    /// torpedoes. It then counts as missiles.</summary>
    static bool Unsplit(Item i) => i.AntiShipMissile.Rounds == 0 && i.Torpedo.Rounds == 0;

    /// <summary>Range of a unit's anti-ship missiles, in km. 0 with none.</summary>
    public static double MissileRange(Item i) => Unsplit(i) ? i.RangeOf(WeaponClass.AntiShip) : i.AntiShipMissile.RangeKm;

    /// <summary>
    /// Missiles a unit has left. Missiles and torpedoes share one count of anti-ship rounds, so each kind is capped by both
    /// that count and the number of its own kind the unit carries.
    /// </summary>
    static int MissilesLeft(Unit u) => Math.Min(u.RoundsOf(WeaponClass.AntiShip), Unsplit(u.Item) ? int.MaxValue : u.Item.AntiShipMissile.Rounds);

    /// <summary>Torpedoes a unit has left that can hit a ship.</summary>
    static int TorpedoesLeft(Unit u) => Math.Min(u.RoundsOf(WeaponClass.AntiShip), u.Item.Torpedo.Rounds);

    /// <summary>Rounds a unit has left that can hit a shore site.</summary>
    static int LandLeft(Unit u) => Math.Min(MissilesLeft(u), u.Item.Land.Rounds);

    /// <summary>Whether a unit's land-attack rounds can hit a shore site: an anti-radiation missile only one with a radar.</summary>
    static bool CanHitShore(Item i, Unit site) => i.Land.Rounds > 0 && i.LandAttack != LandReach.None
        && (!i.Land.RadarOnly || site.Item.SurfaceRadarKm > 0 || site.Item.AirRadarKm > 0);

    /// <summary>
    /// Whether a unit can fire on a target with any of its weapons, given whether its side tracks the target:
    /// <list type="bullet">
    /// <item>anti-ship missiles at a tracked ship within their range;</item>
    /// <item>land-attack rounds at a tracked shore site within their range;</item>
    /// <item>torpedoes at a ship within their run, which a submarine may also find by its own sonar;</item>
    /// <item>a warship's or a coastal battery's guns at a tracked ship within their range;</item>
    /// <item>anti-submarine weapons, or a submarine's torpedoes, at a tracked submarine within reach.</item>
    /// </list>
    /// </summary>
    public static bool Reaches(Unit shooter, Unit target, bool tracked)
    {
        var i = shooter.Item;
        if (shooter.Sunk || target.Sunk || i.IsAircraft) return false;
        double km = Km(shooter, target);
        if (target.Item.IsSubmarine)
            return tracked && (km <= AntiSubReach(shooter) || i.IsSubmarine && TorpedoesLeft(shooter) > 0 && km <= i.Torpedo.RangeKm);
        if (target.Item.IsShore)
            return tracked && !i.IsSubmarine && LandLeft(shooter) > 0 && CanHitShore(i, target) && km <= i.Land.RangeKm;
        if (!target.Item.IsSurface) return false;
        if (tracked && MissilesLeft(shooter) > 0 && km <= MissileRange(i)) return true;
        if (TorpedoesLeft(shooter) > 0 && km <= i.Torpedo.RangeKm && (tracked || i.IsSubmarine && km <= HearsKm(shooter, target))) return true;
        return tracked && FiresGuns(i) && km <= i.Gun.RangeKm;
    }

    /// <summary>Whether a class fires its guns at ships: a warship, or a coastal battery, with a gun the game lets hit a
    /// ship.</summary>
    public static bool FiresGuns(Item i) => (i.IsWarship || i.IsBattery) && i.Gun.Power > 0;

    /// <summary>How far a unit can attack a submarine it knows of, in km: the longest of its anti-submarine weapons' reach
    /// and its sonar, as it can close in on a contact. 0 with no anti-submarine weapon.</summary>
    public static double AntiSubReach(Unit u)
    {
        var i = u.Item;
        if (u.RoundsOf(WeaponClass.AntiSub) <= 0 && i.CloseAntiSub.Rounds <= 0) return 0;
        return Math.Max(Math.Max(i.RangeOf(WeaponClass.AntiSub), i.CloseAntiSub.RangeKm), Math.Max(i.SonarActiveKm, i.SonarPassiveKm));
    }

    /// <summary>Whether a ship or anti-air site covers another unit with its anti-air missiles.</summary>
    public static bool Defends(Unit u, Unit friend) =>
        (u.Item.IsSurface || u.Item.IsSamSite) && u.RoundsOf(WeaponClass.AntiAir) > 0 && Km(u, friend) <= u.Item.RangeOf(WeaponClass.AntiAir);

    // ---------- Sonar ----------

    /// <summary>
    /// How far a unit hears another by its own sonar, in km. Applies spherical spreading, direct-path vs. deep-water
    /// convergence zone caps (matching FleetReach), seasonal thermocline cross-layer attenuation (12 dB passive / 24 dB
    /// two-way active for hull sonars; VDS/towed exempt), towed-array flow-noise degradation above 10 knots, and
    /// sea-state ambient noise floor (+2 dB per SS above 3).
    /// </summary>
    public static double HearsKm(Unit listener, Unit target, double knots = double.NaN, bool snorkelling = false,
        double depthM = 500, double layerStrength = 0, int seaState = 2, double listenerKnots = double.NaN)
    {
        var i = listener.Item;
        if (double.IsNaN(knots)) knots = target.Item.IsSubmarine ? target.Item.QuietKnots : Campaign.CruiseKnots(target);
        var n = target.Item.Noise;
        var b = target.Item.Battery;
        double db = snorkelling && b != null && b.SnorkelDb > 0 ? b.SnorkelDb + n.FlowDbPerKnot * Math.Min(knots, b.SnorkelKnots > 0 ? b.SnorkelKnots : knots)
            : n.BaseDb > 0 ? n.BaseDb + n.FlowDbPerKnot * knots : Tuning.SonarReferenceDb;
        // Ambient sea-state noise floor degrades passive detection in rough seas.
        double ambientPenalty = Math.Max(0, seaState - 3) * 2.0;
        bool hasBelowLayer = i.SonarKinds.Contains("vds") || i.SonarKinds.Contains("towed");
        bool hasTowed = i.SonarKinds.Contains("towed");
        // Flow noise blinds 1980s towed arrays above ~10 knots (optimal listening is 6–9 kn).
        double flowPenalty = hasTowed && !double.IsNaN(listenerKnots) && listenerKnots > 10 ? (listenerKnots - 10) * 1.5 : 0;
        // Cross-layer attenuation when a surface hull sonar listens for a below-layer submarine.
        bool crossLayer = !i.IsSubmarine && target.Item.IsSubmarine && !snorkelling && layerStrength > 0 && !hasBelowLayer;
        double passiveLayerLoss = crossLayer ? 12.0 * layerStrength : 0;
        double passive = i.SonarPassiveKm * Math.Pow(10, (db - Tuning.SonarReferenceDb - ambientPenalty - flowPenalty - passiveLayerLoss) / 20);
        // Physical acoustic propagation cap: direct path (~18.5 km) in shallow/medium water, CZ (~55 km) only in deep water (>=2000 m).
        double maxAcousticKm = depthM >= 2000.0 ? Tuning.ConvergenceZoneKm : Tuning.DirectPathKm;
        if (i.SonarPassiveKm > 0) passive = Math.Min(passive, maxAcousticKm);
        double km = i.IsSubmarine ? Math.Max(passive, target.Item.IsSurface ? Tuning.SubmarineHorizonKm : 0) : passive;
        if (!i.IsSubmarine && i.SonarActiveKm > 0)
        {
            // Two-way active sonar loses roughly 2x (~24 dB) across a strong summer thermocline.
            double activeLayerLoss = crossLayer ? 24.0 * layerStrength : 0;
            double active = Math.Min(i.SonarActiveKm * Math.Pow(10, -activeLayerLoss / 20), Tuning.DirectPathKm);
            km = Math.Max(km, active);
        }
        return km;
    }

    /// <summary>
    /// The chance a unit's sonar finds a submarine in one try, incorporating local water depth, thermocline layer,
    /// sea state, and hunter listening speed.
    /// </summary>
    public static double FindChance(Unit hunter, Unit sub, double knots, double chance,
        double depthM = 500, double layerStrength = 0, int seaState = 2, double hunterKnots = double.NaN)
    {
        double km = Math.Max(Km(hunter, sub), 0.1);
        double Try(bool snorkelling)
        {
            double reach = HearsKm(hunter, sub, knots, snorkelling, depthM, layerStrength, seaState, hunterKnots);
            return reach <= 0 ? 0 : hunter.Readiness * chance * (1 - Math.Exp(-reach / km / Tuning.SonarMarginScale));
        }
        double share = sub.Item.SnorkelShare(knots);
        return (1 - share) * Try(false) + (share > 0 ? share * Try(true) : 0);
    }
}
