using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// One role in a navy's doctrine: what kind of unit fills it, which of those it prefers, and its share of the money.
/// </summary>
public sealed class NavyRole
{
    public string Name;
    public double Share;
    public Func<Item, bool> Fits;
    /// <summary>Higher is better: the role picks among its two best classes that it can afford. Null: any.</summary>
    public Func<Item, double> Prefer;
    /// <summary>Carrier aircraft: bought only up to the room in the carriers' air wings.</summary>
    public bool AirWing;

    public NavyRole(string name, double share, Func<Item, bool> fits, Func<Item, double> prefer = null, bool airWing = false)
        => (Name, Share, Fits, Prefer, AirWing) = (name, share, fits, prefer, airWing);
}

/// <summary>
/// A navy's doctrine: the roles it fills, each with a share of the money. The computer's starting fleet picks a doctrine
/// and fills its roles in order, buying each role as one or two classes in series, as real navies built ships. The roles'
/// shares are design choices.
/// </summary>
public sealed class NavyDoctrine
{
    public string Name;
    public NavyRole[] Roles;

    public NavyDoctrine(string name, params NavyRole[] roles) => (Name, Roles) = (name, roles);

    static double Get(Dictionary<WeaponClass, double> d, WeaponClass c) => d.TryGetValue(c, out var v) ? v : 0;
    static int Get(Dictionary<WeaponClass, int> d, WeaponClass c) => d.TryGetValue(c, out var v) ? v : 0;

    // ---------- Roles ----------

    static NavyRole Carriers(double s) => new("Carriers", s, i => i.IsCarrier, i => i.AirWing);
    static NavyRole CarrierAir(double s) => new("Carrier air wing", s, i => i.CarrierCapable && i.IsAircraft, airWing: true);
    static NavyRole MissileShips(double s) => new("Missile cruisers and destroyers", s,
        i => i.Kind is "cruiser" or "destroyer" && Get(i.RangeKm, WeaponClass.AntiShip) >= 100, i => Get(i.RangeKm, WeaponClass.AntiShip));
    // Escorts and boats are chosen by kind. The catalogue's weapon load only orders them, because some ships, such as the
    // Jianghu and Luda, carry no load the catalogue counts and would otherwise never be bought.
    static NavyRole AirDefence(double s) => new("Air-defence escorts", s,
        i => i.Kind is "cruiser" or "destroyer" or "frigate", i => (Get(i.Load, WeaponClass.AntiAir) > 0 ? 1000 : 0) + i.AirRadarKm);
    static NavyRole AswEscorts(double s) => new("Anti-submarine escorts", s,
        i => i.Kind is "destroyer" or "frigate", i => (Get(i.Load, WeaponClass.AntiSub) > 0 ? 1000 : 0) + i.SonarKm);
    static NavyRole MissileBoats(double s) => new("Missile boats", s, i => i.Kind == "boat", i => Get(i.Load, WeaponClass.AntiShip) > 0 ? 1 : 0);
    static NavyRole Submarines(double s) => new("Submarines", s, i => i.IsSubmarine);
    // Aircraft with anti-ship missiles come before bombers, which must fly over the ships they attack.
    static NavyRole LongRangeStrike(double s) => new("Long-range strike aircraft", s, i => i.Kind == "strike",
        i => (Get(i.RangeKm, WeaponClass.AntiShip) > 0 && !i.Overfly ? 100000 : 0) + i.CruiseRangeKm);
    static NavyRole Strike(double s) => new("Strike aircraft", s, i => i.Kind == "strike");
    static NavyRole Fighters(double s) => new("Fighters", s, i => i.Kind == "fighter");
    static NavyRole Patrol(double s) => new("Maritime patrol aircraft", s, i => i.Kind == "patrol", i => i.CruiseRangeKm);
    static NavyRole EarlyWarning(double s) => new("Airborne early warning", s, i => i.Kind == "aew");
    static NavyRole Sweepers(double s) => new("Minesweepers", s, i => i.IsSweeper);
    static NavyRole Supply(double s) => new("Supply ships", s, i => i.IsSupply);
    static NavyRole Batteries(double s) => new("Shore missile batteries", s, i => i.IsBattery);
    static NavyRole SamSites(double s) => new("Surface-to-air missile sites", s, i => i.IsSamSite);
    internal static NavyRole Landing(double s) => new("Landing ships", s, i => i.IsLanding, i => i.Troops);

    /// <summary>Doctrines for an attacker, the larger navy. The first role is its core: a doctrine is open to a navy only
    /// if it can afford one unit of that role with that role's share. Every attacker keeps surface-to-air sites to cover
    /// its national sites, and coastal navies keep shore missile batteries. Their 5% shares are design choices: no source
    /// gives the share of a navy's money spent on shore sites. The other roles were scaled down to make room.</summary>
    public static readonly NavyDoctrine[] Attacker =
    {
        // Carrier navy: CBO 1977 buying costs, carrier 24%, air wing 43%, escorts 33% (tools/research/navy-doctrines.md).
        new("Blue-water carrier navy", Carriers(0.24), CarrierAir(0.38), AirDefence(0.17), AswEscorts(0.11), Supply(0.05), SamSites(0.05)),
        new("Blue-water missile navy", MissileShips(0.38), Submarines(0.19), AswEscorts(0.14), Patrol(0.10), Supply(0.10), Sweepers(0.04), SamSites(0.05)),
        // Long-range air: 70-80 of about 100 aircraft in a Soviet strike carried missiles (tools/research/navy-doctrines.md).
        new("Long-range air power", LongRangeStrike(0.62), Fighters(0.19), Patrol(0.09), EarlyWarning(0.05), SamSites(0.05)),
        // Coastal navies also kept shore missile batteries: the Soviet Navy's coastal missile troops, and the Styx-family
        // batteries of Iran, Iraq, Egypt, Syria and North Korea.
        new("Missile-boat navy", MissileBoats(0.40), AswEscorts(0.14), Submarines(0.13), Fighters(0.14), Sweepers(0.09), Batteries(0.05), SamSites(0.05)),
        new("Submarine navy", Submarines(0.50), AswEscorts(0.13), Patrol(0.14), MissileBoats(0.09), Sweepers(0.04), Batteries(0.05), SamSites(0.05)),
        new("Balanced fleet", AirDefence(0.18), AswEscorts(0.18), MissileBoats(0.13), Submarines(0.13), Fighters(0.13), Strike(0.09), Sweepers(0.06), Batteries(0.05), SamSites(0.05)),
    };

    /// <summary>Doctrines for the computer's defender, by the names its buying plan uses (DefenderAI).</summary>
    public static readonly NavyDoctrine[] Defender =
    {
        new("denial", MissileBoats(0.35), Batteries(0.30), Submarines(0.25), Sweepers(0.10)),
        new("balanced", AswEscorts(0.25), MissileBoats(0.25), Submarines(0.20), Batteries(0.15), Sweepers(0.10), Supply(0.05)),
        new("air", Fighters(0.30), Strike(0.25), SamSites(0.15), EarlyWarning(0.10), Patrol(0.10), MissileBoats(0.10)),
    };

    /// <summary>The doctrine's weight for each kind of unit, for the monthly buying that follows: the shares of the roles
    /// that kind fills.</summary>
    public Dictionary<string, double> KindWeights(IEnumerable<Item> catalogue)
    {
        var weights = new Dictionary<string, double>();
        foreach (var r in Roles)
        {
            var kinds = catalogue.Where(r.Fits).Select(i => i.Kind).Distinct().ToList();
            foreach (var k in kinds) weights[k] = weights.GetValueOrDefault(k) + r.Share * 10 / kinds.Count;
        }
        return weights;
    }
}
