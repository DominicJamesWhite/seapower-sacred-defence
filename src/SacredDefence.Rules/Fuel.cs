using System;
using System.Collections.Generic;

namespace SacredDefence;

/// <summary>
/// How fast a surface ship burns its fuel at a given speed, from its published ranges. tools/research/fuel-and-speed.md
/// gives the rule and its sources.
/// <list type="bullet">
/// <item>Between two published speeds, fuel an hour is interpolated in a straight line.</item>
/// <item>Below the slowest or above the fastest, it follows fuel an hour = H + k × speed³ through that point. H is the
/// hotel load, burned even when stopped. V0 = (H / k)^(1/3) is the speed at which propulsion burns as much as H.</item>
/// <item>A ship with two or more published ranges takes V0 from its slowest and fastest. Otherwise V0 is GuessV0.</item>
/// </list>
/// </summary>
public static class Fuel
{
    /// <summary>V0 in knots for a ship with one published range, or whose figures give no sensible V0. A guess: the middle of
    /// the measured and worked-out values, which run from 11.4 to 16.4 knots.</summary>
    public const double GuessV0 = 14;

    static readonly Dictionary<Item, double> v0s = new Dictionary<Item, double>();

    /// <summary>Whether the ship's fuel is counted. Nuclear ships, submarines and ships with no figures count days at sea.
    /// Supply ships draw on the fuel they carry for others, so theirs is not counted either.</summary>
    public static bool Burns(Item i) => i.FuelPoints.Count > 0 && !i.IsSupply;

    /// <summary>Fuel a supply ship carries for other ships, in tonnes: its class's figure in Tuning.SupplyCargo, or for a
    /// class with none, Tuning.OilerCargoShare of its displacement. 0 for any other ship. Sea Power gives no figure: its
    /// supply systems are switched off in the vessel files.</summary>
    public static double CargoTonnes(Item i) =>
        !i.IsSupply ? 0
        : Tuning.SupplyCargo.TryGetValue(i.Key, out var c) ? c.fuel
        : (i.Displacement > 0 ? i.Displacement : Tuning.UnknownDisplacementTonnes) * Tuning.OilerCargoShare;

    /// <summary>Munitions a supply ship carries for other ships, in tonnes, found as for fuel. 0 for a ship that cannot pass
    /// munitions at sea.</summary>
    public static double MunitionsTonnes(Item i) =>
        !i.IsSupply || !i.TransfersMunitions ? 0
        : Tuning.SupplyCargo.TryGetValue(i.Key, out var c) ? c.munitions
        : (i.Displacement > 0 ? i.Displacement : Tuning.UnknownDisplacementTonnes) * Tuning.MunitionsCargoShare;

    /// <summary>Tonnes of fuel a ship takes to fill up from a share of a full load: its full load is Tuning.FuelShareOfDisplacement
    /// of its displacement, or of Tuning.UnknownDisplacementTonnes where the catalogue gives none.</summary>
    public static double TonnesToFill(Item i, double share) =>
        Math.Max(0, 1 - share) * (i.Displacement > 0 ? i.Displacement : Tuning.UnknownDisplacementTonnes) * Tuning.FuelShareOfDisplacement;

    /// <summary>The share of a full load the ship burns in an hour at a speed in knots.</summary>
    public static double ShareAnHour(Item i, double knots)
    {
        var p = i.FuelPoints;
        knots = Math.Max(0, knots);
        if (knots <= p[0].Knots) return Cubic(p[0], V0(i), knots);
        if (knots >= p[p.Count - 1].Knots) return Cubic(p[p.Count - 1], V0(i), knots);
        for (int k = 0; k + 1 < p.Count; k++)
            if (knots <= p[k + 1].Knots)
            {
                double t = (knots - p[k].Knots) / (p[k + 1].Knots - p[k].Knots);
                return PerHour(p[k]) + (PerHour(p[k + 1]) - PerHour(p[k])) * t;
            }
        return PerHour(p[p.Count - 1]);
    }

    /// <summary>Hours the ship can steam on some share of a full load at a speed.</summary>
    public static double Hours(Item i, double share, double knots) => Math.Max(0, share) / ShareAnHour(i, knots);

    /// <summary>A published range at a speed is a full load burned in range ÷ speed hours.</summary>
    static double PerHour((double Knots, double Nm) p) => p.Knots / p.Nm;

    static double Cubic((double Knots, double Nm) at, double v0, double knots)
    {
        double c = v0 * v0 * v0;
        return PerHour(at) * (c + knots * knots * knots) / (c + at.Knots * at.Knots * at.Knots);
    }

    /// <summary>
    /// V0 from the slowest and fastest published ranges: V0³ = (R2·V2² − R1·V1²) / (R1/V1 − R2/V2). Figures that give a
    /// negative V0³, or a V0 outside 8 to 20 knots, cannot both fit the curve, so GuessV0 is used.
    /// </summary>
    public static double V0(Item i)
    {
        lock (v0s)
        {
            if (v0s.TryGetValue(i, out var known)) return known;
            double v0 = GuessV0;
            var p = i.FuelPoints;
            if (p.Count >= 2)
            {
                var (v1, r1) = p[0];
                var (v2, r2) = p[p.Count - 1];
                double cube = (r2 * v2 * v2 - r1 * v1 * v1) / (r1 / v1 - r2 / v2);
                if (cube > 0 && Math.Cbrt(cube) is var root && root >= 8 && root <= 20) v0 = root;
            }
            return v0s[i] = v0;
        }
    }
}
