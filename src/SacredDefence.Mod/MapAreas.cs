using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using Noesis;
using SeaPower;
using SeaPower.LiveMap;
using SeapowerUI;
using Geo = SeaPower.GeoPosition;

namespace SacredDefence.Mod;

/// <summary>
/// Harbours and shipping on the map, in the style of MapMarks, as one entry, "Harbours and shipping", in the game's Map
/// Features menu:
/// <list type="bullet">
/// <item>Each side's home harbour: a thin outline round the berths the side uses, in its colour, and a dashed one round its
/// anchorage, and the port's name by the berths.</item>
/// <item>Each commercial port: a small green outline with a crane, its name and its calls a day today.</item>
/// <item>Each place where shipping comes onto the map: a pair of green arrows, in and out, and its ships a day today.</item>
/// </list>
/// Outlines on the sea are drawn below the game's own drawings and never picked by a click. Labels show only: clicks pass
/// through them to the map.
/// </summary>
static class MapAreas
{
    const string FeatureName = "SACRED_DEFENCE_HARBOURS", FeatureLabel = "Harbours and shipping";
    /// <summary>The geometry layer: above the territory tint and the play area, below the game's other drawings at 128.</summary>
    const byte Layer = 100;
    /// <summary>How far an outline stands off the slots it surrounds, as a share of a slot's width. A design choice.</summary>
    const double Pad = 1.6;
    /// <summary>The size of a port's outline and of an entry's arrows on screen, in pixels. Design choices.</summary>
    const float PortSize = 18, EntrySize = 18;

    static MapOverlay overlay;
    static Lines lines;
    static MapFeature feature;
    static string seen;

    static bool Visible => feature?.Enabled ?? true;

    /// <summary>Each second of a campaign's mission.</summary>
    internal static void Tick(Campaign c)
    {
        try
        {
            if (c.Theatre.Place == null) return;
            if (overlay == null)
            {
                lines = new Lines();
                overlay = new MapOverlay(lines, (map, panel) => Fill(c, panel));
                feature = TerritoryTint.Feature(FeatureName, FeatureLabel, "Harbours and shipping");
            }
            overlay.Tick();
            string sign = Sign(c);
            if (sign == seen) return;
            seen = sign;
            overlay.Redraw();
        }
        catch (Exception e) { Entry.Log.LogWarning($"Harbours and shipping: {e.Message}"); }
    }

    internal static void Drop()
    {
        overlay?.Drop();
        TerritoryTint.Unfeature(feature);
        (overlay, lines, feature, seen) = (null, null, null, null);
    }

    /// <summary>What is drawn, as text, to tell when it changes.</summary>
    static string Sign(Campaign c) =>
        string.Join("|", Harbours(c).Select(h => h.berths.Count))
        + FormattableString.Invariant($"|{c.SailingShareOf(Trade.Through):0.00}|{c.SailingShareOf(Trade.Defender):0.00}|{c.SailingShareOf(Trade.Attacker):0.00}|{Visible}");

    // ---------- What is drawn ----------

    sealed class HarbourMarks
    {
        internal bool own;
        internal string name;
        internal List<(double x, double y)> berths, anchorage;
    }

    static IEnumerable<HarbourMarks> Harbours(Campaign c)
    {
        foreach (var side in new[] { c.Human, c.Computer })
        {
            int port = c.HomePort(side);
            if (c.Theatre.HarbourOf(port) is not Theatre.Harbour h) continue;
            var sites = port == c.Theatre.DefenderPort ? c.Theatre.Place.DefenderPorts : c.Theatre.Place.AttackerPorts;
            // The enemy's outline is round all its berths: the number it uses would give away the size of its navy.
            int count = side == c.Human ? c.BerthCount(side, h) : h.Berths.Count;
            yield return new HarbourMarks
            {
                own = side == c.Human,
                name = sites.Length > 0 ? sites[0].Name : c.Theatre.Zones[port],
                berths = h.Berths.Take(count).ToList(),
                anchorage = h.AnchorageSlots.Count > 0 ? h.AnchorageSlots : new List<(double, double)> { h.Anchorage },
            };
        }
    }

    /// <summary>Ships a day today across each place shipping comes onto the map: every counted lane that ends there, and
    /// an equal share of the ports' traffic for each such place.</summary>
    static List<(double lat, double lon, double perDay)> Entries(Campaign c)
    {
        var entries = c.SeaEntries;
        var ports = c.TradePorts.Sum(p => p.PerDay * c.SailingShareOf(c.TradeOf(p))) / Math.Max(1, entries.Length);
        static bool Same((double lat, double lon) a, (double lat, double lon) b) => Math.Abs(a.lat - b.lat) < 1e-4 && Math.Abs(a.lon - b.lon) < 1e-4;
        return entries.Select(e => (e.lat, e.lon,
            c.Lanes.Where(l => Same(l.Points[0], e) || Same(l.Points[^1], e)).Sum(l => l.PerDay) * c.SailingShareOf(Trade.Through) + ports)).ToList();
    }

    // ---------- Outlines on the sea ----------

    sealed class Lines : MapRenderable
    {
        protected override void Render(MapRenderContext ctx)
        {
            var c = Session.Commands?.Campaign;
            if (c?.Theatre.Place == null) return;
            bool visible = Visible;
            foreach (var h in Harbours(c))
            {
                var colour = h.own ? MapColor.Friendly : MapColor.Hostile;
                var solid = ctx.Palette.Stroke(colour, 1.2f, 0.8f);
                var dashed = ctx.Palette.Stroke(colour, 1.2f, 0.8f);
                (dashed.DashLength, dashed.GapLength) = (5, 4);
                if (h.berths.Count > 0) ctx.Polyline(Layer).Stroke(in solid).Pickable(false).Visible(visible).Vertices(Around(c, h.berths));
                ctx.Polyline(Layer).Stroke(in dashed).Pickable(false).Visible(visible).Vertices(Around(c, h.anchorage));
            }
        }
    }

    /// <summary>A closed outline round some slots, standing off them by Pad slot widths: the hull of points spaced unevenly
    /// round each slot, so it reads as a drawn area, never as one of the game's unit shapes.</summary>
    static List<Geo> Around(Campaign c, List<(double x, double y)> slots)
    {
        double r = Campaign.SlotHalfKm * 2 * Pad;
        double[] k = { 1, 0.85, 0.95, 0.8, 1, 0.9, 0.82, 0.97 };
        var points = slots.SelectMany(s => k.Select((f, i) =>
        {
            double a = 2 * Math.PI * i / k.Length + 0.3;
            return (x: s.x + r * f * Math.Cos(a), y: s.y + r * f * Math.Sin(a));
        })).ToList();
        var hull = Hull(points);
        if (hull.Count == 0) return new List<Geo>();
        hull.Add(hull[0]);
        return hull.Select(p => { var (lat, lon) = c.Theatre.LatLonOf(p.x, p.y); return new Geo(lat, lon); }).ToList();
    }

    /// <summary>The convex hull of some points, in order round it.</summary>
    static List<(double x, double y)> Hull(List<(double x, double y)> points)
    {
        var p = points.Distinct().OrderBy(q => q.x).ThenBy(q => q.y).ToList();
        if (p.Count < 3) return p;
        static double Cross((double x, double y) o, (double x, double y) a, (double x, double y) b) =>
            (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
        var hull = new List<(double x, double y)>();
        foreach (var pass in new[] { p, Enumerable.Reverse(p).ToList() })
        {
            int start = hull.Count;
            foreach (var q in pass)
            {
                while (hull.Count >= start + 2 && Cross(hull[^2], hull[^1], q) <= 0) hull.RemoveAt(hull.Count - 1);
                hull.Add(q);
            }
            hull.RemoveAt(hull.Count - 1);
        }
        return hull;
    }

    // ---------- Pins ----------

    static void Fill(Campaign c, MapControl.MapPanel panel)
    {
        if (!Visible || c.Theatre.Place == null) return;
        var t = c.Theatre;
        foreach (var h in Harbours(c))
        {
            var colour = h.own ? MapMarks.Own : MapMarks.Enemy;
            if (h.berths.Count == 0) continue;
            Pin(panel, t, Corner(h.berths), null, colour, h.name, null);
        }
        foreach (var p in c.TradePorts)
        {
            var mark = new Grid { Width = PortSize, Height = PortSize };
            mark.Children.Add(MapMarks.Outline(PortSize / 2, MapMarks.Neutral, false, 1.2));
            var crane = MapMarks.Picture("crane", MapMarks.Neutral, 10);
            crane.HorizontalAlignment = HorizontalAlignment.Center;
            crane.VerticalAlignment = VerticalAlignment.Center;
            mark.Children.Add(crane);
            var (x, y) = t.KmOf(p.Lat, p.Lon);
            Pin(panel, t, (x, y), mark, MapMarks.Neutral, p.Name, MapMarks.PerDay(p.CallsYear / 365 * c.SailingShareOf(c.TradeOf(p))).Replace("a day", "calls a day"));
        }
        var place = t.Place;
        var middle = (x: place.Mask[0].Length * place.MaskKm / 2, y: place.Mask.Length * place.MaskKm / 2);
        foreach (var (lat, lon, perDay) in Entries(c))
        {
            var (x, y) = t.KmOf(lat, lon);
            var arrows = MapMarks.Picture("entry", MapMarks.Neutral, EntrySize);
            // The picture's arrow in points to the right: turn it to point at the map's middle. Screen y runs down.
            arrows.RenderTransformOrigin = new Point(0.5f, 0.5f);
            arrows.RenderTransform = new RotateTransform { Angle = (float)(Math.Atan2(-(middle.y - y), middle.x - x) * 180 / Math.PI) };
            Pin(panel, t, (x, y), arrows, MapMarks.Neutral, "Shipping", MapMarks.PerDay(perDay).Replace("a day", "ships a day"));
        }
    }

    /// <summary>The top right of some slots, where a harbour's label stands, in km.</summary>
    static (double x, double y) Corner(List<(double x, double y)> slots)
    {
        double r = Campaign.SlotHalfKm * 2 * Pad;
        return (slots.Max(s => s.x) + r, slots.Max(s => s.y) + r);
    }

    /// <summary>A pin at a point: a mark with its middle on the point, if there is one, and the label to its right.</summary>
    static void Pin(MapControl.MapPanel panel, Theatre t, (double x, double y) at, FrameworkElement mark, Color colour, string name, string value)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, IsHitTestVisible = false };
        float size = mark == null ? 0 : (float)Math.Max(mark.Width, mark.Height);
        if (mark != null)
        {
            mark.Width = size;
            mark.Height = size;
            row.Children.Add(mark);
        }
        var label = MapMarks.Label(name, value);
        label.Margin = new Thickness(mark == null ? 0 : 4, 0, 0, 0);
        label.VerticalAlignment = VerticalAlignment.Top;
        row.Children.Add(label);
        row.HorizontalAlignment = HorizontalAlignment.Left;
        row.VerticalAlignment = VerticalAlignment.Top;
        row.Margin = new Thickness(-size / 2, mark == null ? -8 : -size / 2, 0, 0);
        var (lat, lon) = t.LatLonOf(at.x, at.y);
        MapControl.MapPanel.SetPosition(row, new Geo(lat, lon));
        panel.Children.Add(row);
    }
}
