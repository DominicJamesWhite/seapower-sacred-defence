using System;
using System.Collections.Generic;

namespace SacredDefence;

/// <summary>
/// The sea's temperature at each place, and how long people last in water that cold. Both from
/// tools/research/peacetime-tasks.md.
/// </summary>
public static class SeaTemperature
{
    /// <summary>Monthly mean sea surface temperature in °C for February and August, from seatemperature.info, at the town
    /// named. The site uses the past 10 years of data, about 2015–2025, not 1985. Panama uses the Caribbean side, Colón.
    /// The Spratly Islands have no figure.</summary>
    static readonly Dictionary<string, (double Feb, double Aug)> Places = new()
    {
        ["Strait of Hormuz"] = (21.8, 33.0),          // Bandar Abbas
        ["Strait of Gibraltar"] = (15.9, 21.6),       // Tarifa
        ["Strait of Sicily"] = (14.7, 25.1),          // Mazara del Vallo
        ["Strait of Otranto"] = (13.5, 26.6),         // Otranto
        ["Aegean Sea"] = (14.7, 26.7),                // Piraeus
        ["Strait of Dover"] = (8, 18),                // Dover
        ["Danish Straits"] = (3, 17.6),               // Frederikshavn
        ["Bab el-Mandeb"] = (25.9, 29),               // Aden
        ["Gulf of Suez and Strait of Tiran"] = (22.8, 29.5), // Sharm el-Sheikh
        ["Shatt al-Arab"] = (16, 32.9),               // Kuwait City
        ["Palk Strait"] = (27.5, 28.9),               // Jaffna
        ["Gulf of Tonkin"] = (19.3, 30.2),            // Haiphong
        ["Strait of Malacca"] = (28.5, 29.8),         // Malacca
        ["Sulu and Celebes Seas"] = (28.1, 28.8),     // Zamboanga
        ["Florida Straits"] = (23.7, 30.4),           // Key West, converted from °F
        ["Panama Canal"] = (27.3, 28.7),              // Colón
        ["Falkland Islands"] = (10.2, 4.7),           // Stanley
        ["Gulf of Finland"] = (0.3, 17.5),            // Helsinki
        ["Korea Strait"] = (13.5, 26.8),              // Busan
        ["Taiwan Strait"] = (15.2, 28.3),             // Xiamen
        ["La Pérouse Strait"] = (2.9, 21.2),          // Wakkanai
        ["GIUK Gap"] = (5.0, 11.5),                   // Reykjavík / Faroe Islands
        ["North Sea"] = (6.0, 15.0),                  // Aberdeen / Bergen
        ["Baltic Sea"] = (1.5, 17.5),                 // Visby
        ["Black Sea"] = (7.5, 24.5),                  // Sevastopol / Samsun
        ["Gulf of Sidra"] = (15.5, 26.8),             // Tripoli / Augusta
        ["Sea of Japan"] = (4.5, 23.0),               // Niigata / Vladivostok
        ["East China Sea"] = (18.5, 28.5),            // Naha / Zhoushan
        ["Yellow Sea"] = (4.5, 25.5),                 // Qingdao / Incheon
        ["Arabian Sea"] = (23.5, 28.0),               // Karachi / Mumbai
        ["Coral Sea"] = (28.5, 24.0),                 // Cairns / Port Moresby
    };

    /// <summary>The sea's temperature at a place on a date, or NaN if there is no figure. A cosine through the two sourced
    /// months, mid-February and mid-August, is a design choice: some places peak in another month, as Aden does in June.</summary>
    public static double At(string place, DateTime when)
    {
        if (place == null || !Places.TryGetValue(place, out var t)) return double.NaN;
        double mean = (t.Feb + t.Aug) / 2, half = (t.Aug - t.Feb) / 2;
        return mean + half * Math.Cos(2 * Math.PI * (when.DayOfYear - 227) / 365.25);
    }

    /// <summary>
    /// Hours people last in water this cold, by the US Coast Guard and National Water Safety Congress table: the low end of
    /// its expected survival time. Infinity above 26.7°C, where the table says "indefinite", and when the temperature is
    /// not known. The table leaves out cold shock and drowning.
    /// </summary>
    public static double SurvivalHours(double celsius)
    {
        if (double.IsNaN(celsius) || celsius > 26.7) return double.PositiveInfinity;
        if (celsius > 21.1) return 3;
        if (celsius > 15.6) return 2;
        if (celsius > 4.4) return 1;
        if (celsius > 0.3) return 0.5;
        return 0.25;
    }

    /// <summary>
    /// Seasonal thermocline (sonic layer) strength (0 to 1) and depth in metres, derived from this place's seasonal SST
    /// curve, local water depth, and sea-state mixing. Shallow waters (&lt;80 m) have no effective below-layer refuge.
    /// </summary>
    public static (double strength, double depthM) Layer(string place, DateTime when, double waterDepthM, int seaState)
    {
        if (waterDepthM < 80) return (0, 0);
        double sst = At(place, when);
        if (double.IsNaN(sst)) sst = 15.0;
        // Stratification strengthens as surface water warms above deep ~4–10°C water; rough seas mix the upper layer.
        double raw = Math.Clamp((sst - 6.0) / 22.0, 0.10, 0.90);
        double mix = seaState >= 7 ? 0.35 : seaState >= 6 ? 0.50 : seaState == 5 ? 0.80 : 1.0;
        double strength = raw * mix;
        double depthM = Math.Clamp(125.0 - strength * 75.0, 35.0, Math.Min(140.0, waterDepthM * 0.5));
        return (strength, depthM);
    }
}
