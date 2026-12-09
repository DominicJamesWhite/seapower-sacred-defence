using System.Collections.Generic;
using System.Linq;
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
/// Where a theatre's zones lie on the real map, from the cells of its place: each a hexagon of sea.
/// </summary>
static class Geography
{
    static GeoPosition P(double lat, double lon) => new GeoPosition(lat, lon);

    static readonly Dictionary<string, ZoneShape[]> Built = new Dictionary<string, ZoneShape[]>();

    /// <summary>The zones' shapes, in the theatre's own order, or null if the theatre has no real place yet.</summary>
    internal static ZoneShape[] Of(Theatre theatre)
    {
        if (theatre.Place == null) return null;
        if (!Built.TryGetValue(theatre.Name, out var zones)) Built[theatre.Name] = zones = FromPlace(theatre.Place);
        return zones;
    }

    /// <summary>Each cell as a hexagon around its middle, with the ports and airfields at their real places.</summary>
    static ZoneShape[] FromPlace(PlaceCells place)
    {
        double kx = 111.32 * System.Math.Cos(place.Lat0 * System.Math.PI / 180), ky = 110.57;
        var zones = new ZoneShape[place.Cells.Length];
        for (int i = 0; i < zones.Length; i++)
        {
            var c = place.Cells[i];
            var outline = new GeoPosition[6];
            for (int k = 0; k < 6; k++)
            {
                // Pointy-topped: corners at 30 degrees, then every 60.
                double a = System.Math.PI / 180 * (30 + 60 * k);
                outline[k] = P(c.Lat + place.SizeKm * System.Math.Sin(a) / ky, c.Lon + place.SizeKm * System.Math.Cos(a) / kx);
            }
            zones[i] = new ZoneShape { Outline = outline, Anchor = P(c.Lat, c.Lon), Label = P(c.Lat, c.Lon) };
        }
        void Mark(PlaceSite[] ports, PlaceSite[] airfields)
        {
            foreach (var s in ports) zones[s.Cell].Base ??= P(s.Lat, s.Lon);
            foreach (var s in airfields)
            {
                var port = ports.FirstOrDefault();
                zones[port?.Cell ?? s.Cell].Airfield ??= P(s.Lat, s.Lon);
            }
        }
        Mark(place.AttackerPorts, place.AttackerAirfields);
        Mark(place.DefenderPorts, place.DefenderAirfields);
        return zones;
    }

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
