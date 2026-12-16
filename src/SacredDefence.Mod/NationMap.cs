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
/// Both sides' national sites on the map:
/// <list type="bullet">
/// <item>Always: on each site, in the style of MapMarks, a thin outline round the game's own marker, blue for the player's
/// and red for the enemy's, and beside it a line picture of its kind and up to three damage bars. The outline is dashed
/// when its health is an estimate, and slashed through when the site is out of action. A warned site's outline is
/// doubled, with a bar beside it for the warning's window.</item>
/// <item>While NATION is open: the map dims under the sites, and each mark grows and shows its name and its value as a
/// share of its nation. A click opens the site's card. The chosen site of the player's shows its air cover: a ring for each anti-air site and ship that
/// would fire for it, and a dashed line from each fighter base that reaches it.</item>
/// <item>While SHIPYARD is open: a dashed line from the home port to each enemy site the unit under the pointer, or else
/// the one chosen, would reach.</item>
/// </list>
/// </summary>
static class NationMap
{
    const int Corners = 64;
    /// <summary>The span of time a warning bar on the map shows, in hours, and its width. A design choice.</summary>
    const double BarHours = 48, BarWidth = 44;

    static readonly Color Track = Color.FromRgb(0x3f, 0x41, 0x47), White = Color.FromRgb(0xff, 0xff, 0xff), Shade = Color.FromArgb(0xa0, 0x0c, 0x0d, 0x0f),
        LabelBack = Color.FromArgb(0xd0, 0x18, 0x1a, 0x1d);

    static Lines lines;
    static MapOverlay overlay;
    static string seen;
    static readonly Dictionary<MapBase, Rectangle> dims = new();
    /// <summary>The enemy sites the unit previewed in SHIPYARD would reach, by its key.</summary>
    static string reachKey;
    static List<Site> reach = new();

    static Campaign C => Session.Commands?.Campaign;

    static Geo At(double x, double y)
    {
        var (lat, lon) = C.Theatre.LatLonOf(x, y);
        return new Geo(lat, lon);
    }

    /// <summary>Every second of a campaign's mission.</summary>
    internal static void Tick()
    {
        try
        {
            var c = C;
            if (c == null || c.Sites.Count == 0) return;
            lines ??= new Lines();
            overlay ??= new MapOverlay(lines, (map, panel) => Fill(panel));
            overlay.Tick();
            Dim(Shipyard.IsOpen("NATION"));
            string sign = Sign(c);
            if (sign == seen) return;
            seen = sign;
            overlay.Redraw();
        }
        catch (Exception e) { Entry.Log.LogWarning($"Sites on the map: {e.Message}"); }
    }

    /// <summary>Draws again at once, as when a site is chosen.</summary>
    internal static void Redraw()
    {
        seen = null;
        Tick();
    }

    /// <summary>What is drawn, as text, to tell when it changes.</summary>
    static string Sign(Campaign c)
    {
        var item = Shipyard.IsOpen("SHIPYARD") ? Shipyard.Model.PreviewItem : null;
        string key = item?.Key;
        if (key != reachKey)
        {
            reachKey = key;
            reach = item == null ? new List<Site>() : c.SitesReachedBy(item);
        }
        return string.Join("|", c.Sites.Select(s => FormattableString.Invariant($"{s.Id}:{c.HealthSeen(s).guess:0.00}:{c.WarningOn(s)?.Id}:{(c.WarningOn(s) is SiteWarning w ? (w.From - c.WarMinute) / 30 : 0)}")))
               + $"|{Shipyard.IsOpen("NATION")}|{Shipyard.Model.SelectedSite}|{key}|{c.Phase}";
    }

    internal static void Drop()
    {
        overlay?.Drop();
        foreach (var d in dims) (VisualTreeHelper.GetParent(d.Value) as Panel)?.Children.Remove(d.Value);
        dims.Clear();
        (overlay, lines, seen, reachKey) = (null, null, null, null);
        reach = new List<Site>();
    }

    internal static void LookAt(double x, double y)
    {
        var map = Globals._mainGameViewModel?.Map?.DisplayMap;
        if (map != null && C != null) map.Center = At(x, y);
    }

    /// <summary>Dims each map under the sites while NATION is open: a shade over the map, below the mod's pins.</summary>
    static void Dim(bool on)
    {
        var maps = on ? MapOverlay.Maps() : new List<MapBase>();
        foreach (var gone in dims.Keys.Where(m => !maps.Contains(m)).ToList())
        {
            (VisualTreeHelper.GetParent(dims[gone]) as Panel)?.Children.Remove(dims[gone]);
            dims.Remove(gone);
        }
        foreach (var map in maps.Where(m => !dims.ContainsKey(m)))
        {
            if (VisualTreeHelper.GetParent(map) is not Grid grid) continue;
            var shade = new Rectangle { Fill = new SolidColorBrush(Shade), IsHitTestVisible = false };
            Grid.SetRow(shade, Grid.GetRow(map));
            Grid.SetColumn(shade, Grid.GetColumn(map));
            Grid.SetRowSpan(shade, Grid.GetRowSpan(map));
            Grid.SetColumnSpan(shade, Grid.GetColumnSpan(map));
            grid.Children.Insert(grid.Children.IndexOf(map) + 1, shade);
            dims[map] = shade;
        }
    }

    // ---------- Lines ----------

    sealed class Lines : MapRenderable
    {
        protected override void Render(MapRenderContext ctx)
        {
            var c = C;
            if (c == null) return;
            void Line(MapStroke stroke, params Geo[] points) => ctx.Polyline(110).Stroke(in stroke).Pickable(false).Vertices(points.ToList());
            void Circle(MapStroke stroke, double x, double y, double km) =>
                Line(stroke, Enumerable.Range(0, Corners + 1).Select(i => 2 * Math.PI * i / Corners).Select(a => At(x + km * Math.Sin(a), y + km * Math.Cos(a))).ToArray());
            if (Shipyard.IsOpen("NATION") && c.SiteById(Shipyard.Model.SelectedSite) is Site s && s.Owner == c.Human)
            {
                var cover = c.CoverOf(s);
                var ring = ctx.Palette.Stroke(MapColor.Friendly, 1.5f, 0.8f);
                foreach (var u in cover.AirDefence) Circle(ring, u.X, u.Y, u.Item.RangeOf(WeaponClass.AntiAir));
                foreach (var u in cover.Ships) Circle(ring, BattleWatcher.KmOf(u.Id)?.x ?? u.X, BattleWatcher.KmOf(u.Id)?.y ?? u.Y, u.Item.RangeOf(WeaponClass.AntiAir));
                var air = ctx.Palette.Stroke(MapColor.Friendly, 1f, 0.7f);
                (air.DashLength, air.GapLength) = (6, 4);
                foreach (var (area, _) in cover.FighterBases)
                {
                    var (bx, by) = c.Theatre.Middle(area);
                    Line(air, At(bx, by), At(s.X, s.Y));
                }
            }
            if (reach.Count > 0)
            {
                var (hx, hy) = c.Theatre.Middle(c.HomePort(c.Human));
                var to = ctx.Palette.Stroke(MapColor.Friendly, 1.5f, 0.8f);
                (to.DashLength, to.GapLength) = (8, 4);
                foreach (var site in reach) Line(to, At(hx, hy), At(site.X, site.Y));
            }
        }
    }

    // ---------- Pins ----------

    static void Fill(MapControl.MapPanel panel)
    {
        var c = C;
        if (c == null) return;
        bool nation = Shipyard.IsOpen("NATION");
        foreach (var s in c.Sites)
        {
            bool own = s.Owner == c.Human;
            var w = own ? c.WarningOn(s) : null;
            bool big = nation || reach.Contains(s);
            var pin = Pin(c, s, w, big, nation, s.Id == Shipyard.Model.SelectedSite && nation);
            pin.HorizontalAlignment = HorizontalAlignment.Left;
            pin.VerticalAlignment = VerticalAlignment.Top;
            // The outline's middle stands on the site.
            float half = big ? 15 : 11;
            pin.Margin = new Thickness(-half, -half, 0, 0);
            MapControl.MapPanel.SetPosition(pin, At(s.X, s.Y));
            panel.Children.Add(pin);
        }
    }

    /// <summary>A health ring: a dark track and the health share of a ring in the side's colour, starting at the top.</summary>
    internal static Grid Ring(double health, Color colour, float size, float thickness)
    {
        var g = new Grid { Width = size, Height = size };
        g.Children.Add(new Ellipse { Width = size, Height = size, Stroke = new SolidColorBrush(Track), StrokeThickness = thickness });
        g.Children.Add(Arc(health, colour, size, thickness));
        return g;
    }

    internal static Ellipse Arc(double health, Color colour, float size, float thickness) => new Ellipse
    {
        Width = size, Height = size, Stroke = new SolidColorBrush(colour), StrokeThickness = thickness,
        StrokeDashArray = ShipyardModel.Dash(health, size, thickness),
        RenderTransformOrigin = new Point(0.5f, 0.5f), RenderTransform = new RotateTransform { Angle = -90 },
    };

    static FrameworkElement Pin(Campaign c, Site s, SiteWarning w, bool big, bool label, bool chosen)
    {
        bool own = s.Owner == c.Human;
        var colour = own ? MapMarks.Own : MapMarks.Enemy;
        var (low, guess, high) = c.HealthSeen(s);
        float size = big ? 30 : 22;
        // The outline round the game's own marker for the site: dashed when its health is an estimate, doubled for a
        // warning, white when chosen, and slashed through when the site is out of action.
        var mark = new Grid { Width = size, Height = size };
        if (w != null)
        {
            var outer = MapMarks.Outline(size / 2 + 4, colour, false, 1.2);
            outer.Margin = new Thickness(-4);
            mark.Children.Add(outer);
        }
        mark.Children.Add(MapMarks.Outline(size / 2, chosen ? MapMarks.Chosen : colour, high - low > 0.005, chosen ? 2 : 1.4));
        if (s.Destroyed) mark.Children.Add(MapMarks.Slash(size, colour));
        var side = new StackPanel { Margin = new Thickness(4, 0, 0, 0), VerticalAlignment = VerticalAlignment.Top };
        var top = new StackPanel { Orientation = Orientation.Horizontal };
        top.Children.Add(MapMarks.Picture(MapMarks.PictureOf(s.Kind), colour, big ? 14 : 12));
        if (!s.Destroyed && MapMarks.Damage(guess, colour) is FrameworkElement bars)
        {
            bars.Margin = new Thickness(4, 0, 0, 0);
            bars.VerticalAlignment = VerticalAlignment.Center;
            top.Children.Add(bars);
        }
        side.Children.Add(top);
        if (w != null)
        {
            // The window, from now to BarHours ahead: the track, and the window in the side's colour.
            double from = Math.Clamp((w.From - c.WarMinute) / 60.0 / BarHours, 0, 1), until = Math.Clamp((w.Until - c.WarMinute) / 60.0 / BarHours, 0, 1);
            var bar = new Canvas { Width = (float)BarWidth, Height = 4, Margin = new Thickness(0, 3, 0, 0), Background = new SolidColorBrush(Track), HorizontalAlignment = HorizontalAlignment.Left };
            var window = new Rectangle { Width = (float)Math.Max(2, (until - from) * BarWidth), Height = 4, Fill = new SolidColorBrush(colour) };
            Canvas.SetLeft(window, (float)(from * BarWidth));
            bar.Children.Add(window);
            side.Children.Add(bar);
        }
        if (label)
        {
            var text = MapMarks.Label(s.Name, $"{ShipyardModel.ShareOf(s) * 100:0}% of the nation");
            text.Margin = new Thickness(0, 2, 0, 0);
            text.HorizontalAlignment = HorizontalAlignment.Left;
            side.Children.Add(text);
        }
        var stack = new StackPanel { Orientation = Orientation.Horizontal, Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)) };
        stack.Children.Add(mark);
        stack.Children.Add(side);
        // With NATION closed, the pin only shows: clicks pass through to the game's own marker for the site below it. With
        // NATION open the map is in site mode, and a click on the pin opens the site's card.
        stack.IsHitTestVisible = label;
        stack.ToolTip = ShipyardModel.SiteTip(c, s, s.Health) + (w == null ? "" : "\n\nWARNING\n" + ShipyardModel.SiteWarningTip(c, w));
        int id = s.Id;
        stack.MouseLeftButtonDown += (o, e) =>
        {
            try { Shipyard.ShowSite(id); }
            catch (Exception ex) { Entry.Log.LogError($"Sites on the map: {ex}"); }
            e.Handled = true;
        };
        return stack;
    }

    // ---------- A Combat Air Patrol zone over a site ----------

    /// <summary>
    /// Makes one of the game's Combat Air Patrol zones over one of the player's sites, as the game's own patrol zone tool
    /// makes one: a zone of the player's task force, its middle on the site, an octagon CapKm across from the middle, and
    /// the game's default patrol waypoints. The player then gives it aircraft or an airbase in the game's own way. Returns
    /// the zone's name, or why not.
    /// </summary>
    internal static string MakeCap(Campaign c, Site s)
    {
        try
        {
            var tf = Globals._playerTaskforce;
            if (tf == null || !Singleton<MissionManager>.InstanceExists(false)) return "—";
            var zone = new SeaPower.PatrolZone(tf, Singleton<MissionManager>.Instance.GetNextPatrolZoneName(), SeaPower.PatrolZone.ZoneType.CAP);
            zone.SetCenter(At(s.X, s.Y));
            for (int i = 0; i < 8; i++)
            {
                double a = 2 * Math.PI * i / 8;
                zone.AddAreaPoint(At(s.X + ShipyardModel.CapKm * Math.Sin(a), s.Y + ShipyardModel.CapKm * Math.Cos(a)));
            }
            zone.CreateDefaultWaypoints();
            tf._patrolZones.Add(zone);
            zone.NotifyCreated();
            return zone._zoneName;
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Combat Air Patrol zone over a site: {e}");
            return "—";
        }
    }
}
