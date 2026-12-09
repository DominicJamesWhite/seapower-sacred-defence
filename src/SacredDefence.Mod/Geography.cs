using System.Collections.Generic;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>Where a theatre's zones lie on the real map: each zone's outline, and the point its units are drawn at.</summary>
sealed class ZoneShape
{
    public GeoPosition[] Outline;
    public GeoPosition Anchor;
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
    /// Khor Fakkan are, for their places only: the two nations are not real.
    /// </summary>
    static readonly ZoneShape[] Strait =
    {
        // The enemy's port.
        new ZoneShape { Outline = new[] { P(26.62, 54.78), P(26.62, 54.98), P(26.45, 54.98), P(26.45, 54.78) }, Anchor = P(26.52, 54.88) },
        // Off the enemy's coast: the Gulf west of the strait, south of Qeshm.
        new ZoneShape { Outline = new[] { P(26.45, 54.98), P(26.62, 55.6), P(26.45, 55.95), P(26.05, 55.95), P(25.75, 55.4), P(25.9, 54.7), P(26.4, 54.7) }, Anchor = P(26.15, 55.3) },
        // The strait, north of the Musandam peninsula.
        new ZoneShape { Outline = new[] { P(26.45, 55.95), P(26.95, 56.15), P(26.9, 56.75), P(26.3, 56.75), P(26.42, 56.3), P(26.05, 55.95) }, Anchor = P(26.6, 56.4) },
        // Off your coast: the Gulf of Oman.
        new ZoneShape { Outline = new[] { P(26.3, 56.75), P(25.7, 57.6), P(24.6, 58.3), P(24.4, 57.0), P(25.0, 56.45), P(25.7, 56.45) }, Anchor = P(25.2, 57.1) },
        // Your port.
        new ZoneShape { Outline = new[] { P(25.42, 56.30), P(25.42, 56.44), P(25.26, 56.44), P(25.26, 56.30) }, Anchor = P(25.34, 56.40) },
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
