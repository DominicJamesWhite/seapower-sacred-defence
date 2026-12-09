using System.Collections.Generic;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>Where a theatre's zones lie on the real map: each zone's outline, and the point its units are drawn at.</summary>
sealed class ZoneShape
{
    public GeoPosition[] Outline;
    public GeoPosition Anchor;
    /// <summary>Where the zone's name is written.</summary>
    public GeoPosition Label;
    /// <summary>For a home port: the naval base, and the airfield its aircraft fly from.</summary>
    public GeoPosition? Base, Airfield;
    /// <summary>Points on the shore where each side's shore sites stand, in the order they are used.</summary>
    public GeoPosition[] OurShore = new GeoPosition[0], TheirShore = new GeoPosition[0];
}

/// <summary>
/// The theatres placed on real waters. The rules know zones only as names, links, widths and depths; this says where
/// to draw them. Outlines are rough areas of sea, drawn by hand, and may cross the shore.
/// </summary>
static class Geography
{
    static GeoPosition P(double lat, double lon) => new GeoPosition(lat, lon);

    /// <summary>
    /// The strait map on the Strait of Hormuz. Its depths match: the enemy's side is the shallow Persian Gulf, the
    /// strait is about 40 km wide, and your side is the deep Gulf of Oman. The ports stand where Bandar Lengeh and
    /// Khor Fakkan are, for their places only: the two nations are not real. Shore sites stand on real headlands and
    /// islands: Qeshm, Hengam, Larak and the Tunbs on the enemy's side, the Musandam peninsula and the coast south of
    /// it on yours.
    /// </summary>
    static readonly ZoneShape[] Strait =
    {
        // The enemy's port.
        new ZoneShape
        {
            Outline = new[] { P(26.62, 54.78), P(26.62, 54.98), P(26.45, 54.98), P(26.45, 54.78) }, Anchor = P(26.52, 54.88), Label = P(26.70, 54.88),
            Base = P(26.5633, 54.8913), Airfield = P(26.532, 54.825),
            TheirShore = new[] { P(26.59, 54.94), P(26.55, 54.80), P(26.60, 54.70) },
        },
        // Off the enemy's coast: the Gulf west of the strait, south of Qeshm.
        new ZoneShape
        {
            Outline = new[] { P(26.45, 54.98), P(26.62, 55.6), P(26.45, 55.95), P(26.05, 55.95), P(25.75, 55.4), P(25.9, 54.7), P(26.4, 54.7) },
            Anchor = P(26.15, 55.3), Label = P(25.95, 55.25),
            TheirShore = new[] { P(26.26, 55.31), P(26.24, 55.15), P(26.70, 55.70), P(26.64, 55.88) },
        },
        // The strait, north of the Musandam peninsula.
        new ZoneShape
        {
            Outline = new[] { P(26.45, 55.95), P(26.95, 56.15), P(26.9, 56.75), P(26.3, 56.75), P(26.42, 56.3), P(26.05, 55.95) },
            Anchor = P(26.6, 56.4), Label = P(26.62, 56.62),
            OurShore = new[] { P(26.20, 56.25), P(26.33, 56.41), P(26.14, 56.15), P(26.38, 56.47) },
            TheirShore = new[] { P(26.86, 56.36), P(26.95, 56.27), P(27.06, 56.46) },
        },
        // Off your coast: the Gulf of Oman.
        new ZoneShape
        {
            Outline = new[] { P(26.3, 56.75), P(25.7, 57.6), P(24.6, 58.3), P(24.4, 57.0), P(25.0, 56.45), P(25.7, 56.45) },
            Anchor = P(25.2, 57.1), Label = P(25.0, 57.3),
            OurShore = new[] { P(25.62, 56.27), P(25.94, 56.42), P(25.07, 56.36), P(25.27, 56.36) },
        },
        // Your port.
        new ZoneShape
        {
            Outline = new[] { P(25.42, 56.30), P(25.42, 56.44), P(25.26, 56.44), P(25.26, 56.30) }, Anchor = P(25.34, 56.40), Label = P(25.46, 56.55),
            Base = P(25.345, 56.36), Airfield = P(25.11, 56.32),
            OurShore = new[] { P(25.38, 56.36), P(25.30, 56.37) },
        },
    };

    static readonly Dictionary<string, ZoneShape[]> ByTheatre = new Dictionary<string, ZoneShape[]> { ["A strait"] = Strait };

    /// <summary>The zones' shapes, in the theatre's own order, or null if the theatre has no map yet.</summary>
    internal static ZoneShape[] Of(Theatre theatre) => ByTheatre.TryGetValue(theatre.Name, out var zones) ? zones : null;

    /// <summary>Where the map opens: the middle of all the zones' anchors.</summary>
    internal static GeoPosition Centre(ZoneShape[] zones)
    {
        double lat = 0, lon = 0;
        foreach (var z in zones) { lat += z.Anchor._latitude; lon += z.Anchor._longitude; }
        return P(lat / zones.Length, lon / zones.Length);
    }

    /// <summary>The zone a point falls in, or -1. Ports are tested first, as they lie inside larger zones' edges.</summary>
    internal static int ZoneAt(ZoneShape[] zones, GeoPosition at)
    {
        int found = -1;
        double smallest = double.MaxValue;
        for (int i = 0; i < zones.Length; i++)
        {
            if (!Inside(zones[i].Outline, at)) continue;
            double size = Size(zones[i].Outline);
            if (size < smallest) { smallest = size; found = i; }
        }
        return found;
    }

    static bool Inside(GeoPosition[] outline, GeoPosition at)
    {
        bool inside = false;
        for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
        {
            double yi = outline[i]._latitude, xi = outline[i]._longitude, yj = outline[j]._latitude, xj = outline[j]._longitude;
            if ((yi > at._latitude) != (yj > at._latitude) && at._longitude < (xj - xi) * (at._latitude - yi) / (yj - yi) + xi) inside = !inside;
        }
        return inside;
    }

    static double Size(GeoPosition[] outline)
    {
        double area = 0;
        for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
            area += outline[j]._longitude * outline[i]._latitude - outline[i]._longitude * outline[j]._latitude;
        return System.Math.Abs(area / 2);
    }
}
