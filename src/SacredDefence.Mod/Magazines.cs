using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// The rounds in a unit's launchers and their magazines, by what they are for: against ships, aircraft or submarines, in
/// WeaponClass's order. The kinds match those in the catalogue (weapon_class in tools/catalogue.py), so a share reported to
/// the campaign is of the rounds the campaign counts. Shells, decoys, noisemakers and anti-submarine mortars are in none.
/// </summary>
static class Magazines
{
    /// <summary>What a round is for, as an index in WeaponClass's order, or -1.</summary>
    static int ClassOf(Ammunition round, bool submarine)
    {
        var p = round?._ap;
        if (p == null) return -1;
        if (p._type == Ammunition.Type.Torpedo && submarine) return (int)WeaponClass.AntiShip;
        if (p._type != Ammunition.Type.Missile && p._type != Ammunition.Type.Torpedo && p._type != Ammunition.Type.ASROC) return -1;
        return p._targetType switch
        {
            // A land-attack missile, such as the Tomahawk TLAM-C, cannot hit a ship.
            Ammunition.Target.ASuW => p._canNotAttackTypes != null && p._canNotAttackTypes.Contains(ObjectBase.ObjectType.Vessel) ? -1 : (int)WeaponClass.AntiShip,
            Ammunition.Target.AAW => (int)WeaponClass.AntiAir,
            Ammunition.Target.ASW => (int)WeaponClass.AntiSub,
            _ => -1,
        };
    }

    static IEnumerable<WeaponSystemLauncher> Launchers(ObjectBase unit) =>
        unit?._obp?._launcherWeapons?.OfType<WeaponSystemLauncher>() ?? Enumerable.Empty<WeaponSystemLauncher>();

    static IEnumerable<WeaponMagazineSystem> Stores(ObjectBase unit) =>
        Launchers(unit).Where(l => l._vwp?._associatedMagazine != null).Select(l => l._vwp._associatedMagazine).Distinct();

    /// <summary>Share of chaff countermeasure rounds left on a unit (0 to 1), or 1 if the unit has no chaff launchers.</summary>
    internal static double ChaffShare(ObjectBase unit)
    {
        var chaff = unit?._obp?._chaffWeapons;
        if (chaff == null || chaff.Count == 0) return 1;
        int now = 0, full = 0;
        var seenMags = new HashSet<WeaponMagazineSystem>();
        foreach (var w in chaff)
        {
            if (w == null) continue;
            foreach (var kv in w._loadedAmmunitionCount) now += kv.Value;
            if (w._containers != null)
                foreach (var c in w._containers) full += c._initialAmmoCount;
            if (w._vwp?._associatedMagazine is WeaponMagazineSystem m && seenMags.Add(m))
            {
                foreach (var kv in m.GetMagazineContent()) now += kv.Value;
                foreach (var kv in m._initialAmmoCount) full += kv.Value;
            }
        }
        return full > 0 ? Math.Clamp((double)now / full, 0, 1) : 1;
    }

    /// <summary>The rounds of each kind a unit holds now.</summary>
    internal static int[] Count(ObjectBase unit)
    {
        var count = new int[3];
        bool submarine = unit is Submarine;
        foreach (var l in Launchers(unit))
            foreach (var kv in l._loadedAmmunitionCount)
                if (kv.Value > 0 && ClassOf(unit.getAmmunitionByName(kv.Key), submarine) is int k && k >= 0) count[k] += kv.Value;
        foreach (var m in Stores(unit))
            foreach (var kv in m.GetMagazineContent())
                if (ClassOf(kv.Key, submarine) is int k && k >= 0) count[k] += kv.Value;
        return count;
    }

    /// <summary>
    /// Fills a unit's weapons to a share of each kind it started with. With every kind full, the game rearms the ship whole,
    /// decoys and shells with it. Otherwise rounds go into magazines, from where its launchers reload, and into launchers
    /// that have none. Nothing is ever taken out.
    /// </summary>
    internal static void Fill(ObjectBase unit, int[] start, double[] left)
    {
        if (left.All(s => s >= 0.999)) { unit.RearmAll(); return; }
        // Always refill chaff dispensers in port/UNREP even during partial missile reloads.
        if (unit?._obp?._chaffWeapons != null)
            foreach (var w in unit._obp._chaffWeapons)
                if (w != null && !w.IsDestroyed) w.RefillAmmo();
        bool submarine = unit is Submarine;
        var now = Count(unit);
        for (int k = 0; k < 3; k++)
        {
            int need = (int)Math.Floor(start[k] * left[k] + 1e-6) - now[k];
            foreach (var m in Stores(unit))
                foreach (var a in m._ammunitionList.Where(a => a != null && ClassOf(a, submarine) == k).ToList())
                {
                    int add = Math.Min(need, m._initialAmmoCount[a] - a._ap._magazineAmmoCount);
                    if (add <= 0) continue;
                    m.increaseAmmunitionCount(a, add);
                    need -= add;
                }
            foreach (var l in Launchers(unit).Where(l => l._vwp?._associatedMagazine == null))
                foreach (var c in l._containers.Where(c => ClassOf(c._initialAmmunition, submarine) == k))
                {
                    int add = Math.Min(need, c._initialAmmoCount - c._weapons.Count);
                    if (add <= 0) continue;
                    c.LoadAmmo(add);
                    need -= add;
                }
        }
    }
}
