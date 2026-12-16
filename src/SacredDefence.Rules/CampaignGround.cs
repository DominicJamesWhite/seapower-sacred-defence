using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The ground things stand on ashore, so that no two stand on top of each other. Each has the reach of its game model
/// from its middle (Item.FootprintM and SiteModel.FootprintM, from the game's files). These take up ground:
/// <list type="bullet">
/// <item>both sides' air bases, depots, dry docks and placed shore sites;</item>
/// <item>both sides' national sites, where their models stand (Site.StandX and StandY);</item>
/// <item>the civil airfields.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>A circle of ground something stands on, in km on the map. Unit is the shore site on it, or null.</summary>
    public readonly struct Plot
    {
        public readonly string Name;
        public readonly double X, Y, Km;
        public readonly Unit Unit;

        public Plot(string name, double x, double y, double km, Unit unit = null) => (Name, X, Y, Km, Unit) = (name, x, y, km, unit);

        /// <summary>Km of clear ground between this and a circle of a given reach at a point. Below 0, they overlap.</summary>
        public double Clear(double x, double y, double km) => Apart(X, Y, x, y) - Km - km;
    }

    static double Apart(double x1, double y1, double x2, double y2) => Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));

    /// <summary>How far a shore site reaches from its middle, in km, with the ring of pieces round a battery's first
    /// launcher.</summary>
    public static double GroundKm(Item i) => i.FootprintM / 1000 + (i.Count > 1 || i.Guidance.Count > 0 ? Tuning.BatteryRingKm : 0);

    /// <summary>Everything that takes up ground now, on both sides and neither.</summary>
    public List<Plot> Ground()
    {
        var plots = Player.Afloat.Concat(Neighbour.Afloat).Where(u => u.Item.IsShore && u.SitePlaced)
            .Select(u => new Plot(u.SiteName ?? u.Name, u.X, u.Y, GroundKm(u.Item), u)).ToList();
        plots.AddRange(Sites.Where(s => !string.IsNullOrEmpty(s.Row.Model)).Select(s => new Plot(s.Row.Name, s.StandX, s.StandY, s.Model.FootprintM / 1000)));
        plots.AddRange(CivilFields());
        return plots;
    }

    double CivilFieldKm => (Catalogue.FirstOrDefault(i => i.Kind == "airfield")?.FootprintM ?? 0) / 1000;

    List<Plot> civilFields;

    /// <summary>The civil airfields the mission has, clear of the nations' own air bases.</summary>
    List<Plot> CivilFields()
    {
        if (civilFields != null) return civilFields;
        var bases = Player.Afloat.Concat(Neighbour.Afloat).Where(u => u.Item.Kind == "airfield").Select(u => (u.X, u.Y)).ToList();
        return civilFields = Life.Where(l => l.Kind == LifeKind.Airport && l.MovementsPerYear > 0 && Theatre.OnMap(l.Lat, l.Lon)).Select(l =>
        {
            var (x, y) = Theatre.KmOf(l.Lat, l.Lon);
            (x, y) = CivilFieldAt(x, y, bases);
            return new Plot(l.Name, x, y, CivilFieldKm);
        }).ToList();
    }

    /// <summary>Where an airport's civil airfield stands, in km on the map: at the airport, or, if a side's airfield is
    /// within Tuning.SharedFieldKm, Tuning.CivilFieldOffsetKm from that one, on the line from the nearest sea area through
    /// the airport, so inland.</summary>
    public (double x, double y) CivilFieldAt(double x, double y, IEnumerable<(double x, double y)> military)
    {
        var near = military.Where(m => Apart(m.x, m.y, x, y) <= Tuning.SharedFieldKm).ToList();
        if (near.Count == 0) return (x, y);
        double b = 0;
        var sea = Theatre.Areas.Where((a, i) => Theatre.IsSea(i) && !Theatre.IsPort(i)).OrderBy(a => Apart(a.X, a.Y, x, y)).ToList();
        if (sea.Count > 0) b = Math.Atan2(x - sea[0].X, y - sea[0].Y);
        return (near[0].x + Tuning.CivilFieldOffsetKm * Math.Sin(b), near[0].y + Tuning.CivilFieldOffsetKm * Math.Cos(b));
    }

    /// <summary>
    /// Stands each national site's model clear of everything placed before it: the sides' own sites, the civil airfields,
    /// and the national sites before it in the list. Some share a town's point, such as Assab's port and refinery. One
    /// that would overlap moves Tuning.SiteSpreadKm at a time until it is clear: a waterline or offshore site along the
    /// coast, any other inland, away from the nearest sea. The rules still count it at its real place.
    /// </summary>
    void StandNationalSites()
    {
        var nav = Theatre.Nav();
        var taken = Ground().Where(p => p.Unit != null).Concat(CivilFields()).ToList();
        foreach (var s in Sites.Where(s => !string.IsNullOrEmpty(s.Row.Model)))
        {
            double km = s.Model.FootprintM / 1000;
            bool Clear(double x, double y) => taken.All(p => p.Clear(x, y, km) >= 0);
            if (!Clear(s.X, s.Y))
            {
                double sea = SeaBearing(nav, s.X, s.Y);
                bool shore = s.Row.Waterline || s.Row.Offshore;
                var ways = shore ? new[] { sea + Math.PI / 2, sea - Math.PI / 2 } : new[] { sea + Math.PI, sea + Math.PI * 3 / 4, sea - Math.PI * 3 / 4 };
                var spots = Enumerable.Range(1, 10).SelectMany(k => ways.Select(b => (x: s.X + k * Tuning.SiteSpreadKm * Math.Sin(b), y: s.Y + k * Tuning.SiteSpreadKm * Math.Cos(b))));
                // A site on land stays on land, where there is a clear spot there.
                var clear = spots.Where(p => Clear(p.x, p.y)).ToList();
                var best = clear.Where(p => s.Row.Offshore || nav == null || !nav.IsSea(p.x, p.y)).Concat(clear).ToList();
                if (best.Count > 0) (s.StandX, s.StandY) = best[0];
            }
            taken.Add(new Plot(s.Row.Name, s.StandX, s.StandY, km));
        }
    }

    /// <summary>The bearing from a point to the nearest sea on the map, in radians from north: the first sea square met on
    /// rings 2 km apart, out to 20 km. North if there is none.</summary>
    static double SeaBearing(Navigation nav, double x, double y)
    {
        if (nav == null) return 0;
        for (double r = 2; r <= 20; r += 2)
            for (int k = 0; k < 16; k++)
            {
                double b = 2 * Math.PI * k / 16;
                if (nav.IsSea(x + r * Math.Sin(b), y + r * Math.Cos(b))) return b;
            }
        return 0;
    }

    /// <summary>Why one of the human's shore sites cannot stand at a point, in km on the map, or null if it can: it must be
    /// on the human's own land, clear of everything there. An enemy's bought sites are left out, so a refusal never gives
    /// one away.</summary>
    public string WhyNotStand(Unit u, double x, double y)
    {
        if (!OnHumanLand(x, y)) return "Shore sites can only stand on your own land.";
        if (!Scenario.SpacedSites) return null;
        double km = GroundKm(u.Item);
        foreach (var p in Ground())
            if (p.Unit != u && (p.Unit == null || p.Unit.Item.IsFixedSite || Human.Units.Contains(p.Unit)) && p.Clear(x, y, km) < 0)
                return $"There is no room there: {p.Name} is {Apart(p.X, p.Y, x, y):0.0} km away, and the two need {p.Km + km:0.0} km.";
        return null;
    }
}
