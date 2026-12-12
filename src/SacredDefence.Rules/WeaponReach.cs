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
    /// <item>a warship's guns at a tracked ship within their range;</item>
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
        return tracked && i.IsWarship && i.Gun.Power > 0 && km <= i.Gun.RangeKm;
    }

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
    /// How far a unit hears another by its own sonar, in km. A sonar's rated passive range holds against a target as loud
    /// as Tuning.SonarReferenceDb, and grows or shrinks with the target's noise as sound spreads, 20 dB for each tenfold
    /// distance. A submarine also sees ships through its periscope. A surface ship may also search with active sonar,
    /// whose echo does not depend on noise.
    /// </summary>
    public static double HearsKm(Unit listener, Unit target, double knots = double.NaN)
    {
        var i = listener.Item;
        if (double.IsNaN(knots)) knots = target.Item.IsSubmarine ? Tuning.SubQuietKnots : Campaign.CruiseKnots(target);
        var n = target.Item.Noise;
        double db = n.BaseDb > 0 ? n.BaseDb + n.FlowDbPerKnot * knots : Tuning.SonarReferenceDb;
        double passive = i.SonarPassiveKm * Math.Pow(10, (db - Tuning.SonarReferenceDb) / 20);
        double km = i.IsSubmarine ? Math.Max(passive, target.Item.IsSurface ? Tuning.SubmarineHorizonKm : 0) : passive;
        if (!i.IsSubmarine) km = Math.Max(km, i.SonarActiveKm);
        return km;
    }

    /// <summary>
    /// The chance a unit's sonar finds a submarine in one try: its readiness times a best chance, times
    /// 1 - exp(-r / Tuning.SonarMarginScale), where r is how far it hears the submarine over how far away the submarine
    /// is. A sonar that hears a Foxtrot at 10 times its distance finds it at nearly the best chance; one that only just
    /// reaches it, at 39% of it.
    /// </summary>
    public static double FindChance(Unit hunter, Unit sub, double knots, double chance)
    {
        double reach = HearsKm(hunter, sub, knots), km = Math.Max(Km(hunter, sub), 0.1);
        if (reach <= 0) return 0;
        return hunter.Readiness * chance * (1 - Math.Exp(-reach / km / Tuning.SonarMarginScale));
    }
}
