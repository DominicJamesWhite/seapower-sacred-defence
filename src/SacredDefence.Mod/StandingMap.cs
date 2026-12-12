using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using Noesis;
using SeaPower;
using SeaPower.LiveMap;
using SeapowerUI.ViewModels;
using Geo = SeaPower.GeoPosition;

namespace SacredDefence.Mod;

/// <summary>
/// Standing orders on the map:
/// <list type="bullet">
/// <item>A circle for each patrol, with a label: the force, the radius, and the days its fuel lasts there. A click on the
/// label opens the force's menu. The dot in the middle drags the patrol, and the one on its edge its radius.</item>
/// <item>A thin dashed line from a force to its patrol, and a thick line from an escort to the ship it stays with.</item>
/// <item>For cover: the patrol round its station, with a dashed line from the station to the site it covers. Its label names
/// the site and the station's distance. Its dots do not drag: the station follows from the site and the distance.</item>
/// <item>Red for an order that cannot be carried out: a cross where fuel turns the force back, or where the ship escorted
/// was lost.</item>
/// </list>
/// Forces that hold or go to port have none: the Formation Manager shows them. The mod draws the circles itself. The game's
/// own patrol zone would steer the ships outside time jumps too.
/// </summary>
static class StandingMap
{
    /// <summary>The smallest patrol radius, in km.</summary>
    internal const double LeastKm = 1;
    const int Corners = 96;

    static readonly Color Blue = Color.FromRgb(0x1f, 0x3a, 0x57), Red = Color.FromRgb(0xc0, 0x4a, 0x3c), White = Color.FromRgb(0xff, 0xff, 0xff);

    /// <summary>One force's order as drawn.</summary>
    sealed class Drawn
    {
        public StandingMenu.Force Force;
        public StandingState State;
        public bool Patrol;
        /// <summary>For cover: the site's name and place, and the station's distance from it in km.</summary>
        public bool Cover;
        public string SiteName;
        public double SiteX, SiteY, CoverKm;
        /// <summary>Where the force is, and the ship it escorts.</summary>
        public (double x, double y) At, Charge;
        /// <summary>The patrol's middle and radius.</summary>
        public double X, Y, Km;

        public string Label => (Cover ? $"{Force.Name}  {SiteName}  {CoverKm / Tuning.KmPerNauticalMile:0} nm" : $"{Force.Name}  {Km / Tuning.KmPerNauticalMile:0} nm")
                               + (double.IsNaN(State.Days) ? "" : $"  {State.Days:0.#} d");
    }

    static List<Drawn> drawn = new();
    static string seen;
    static Drawn dragged;
    static Lines lines;
    static MapOverlay overlay;

    /// <summary>The patrol being drawn with the map tool, if any.</summary>
    static (double x, double y, double km)? preview;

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
            if (C == null) return;
            lines ??= new Lines();
            overlay ??= new MapOverlay(lines, Fill);
            Refresh();
            overlay.Tick();
        }
        catch (Exception e) { Entry.Log.LogWarning($"Standing orders on the map: {e.Message}"); }
    }

    /// <summary>Draws the orders again if anything in them has changed.</summary>
    internal static void Refresh()
    {
        if (C == null || overlay == null || dragged != null) return;
        var now = new List<Drawn>();
        foreach (var f in StandingMenu.Forces().Where(f => f.Task is StandingTask.Patrol or StandingTask.Escort or StandingTask.Cover))
        {
            var o = f.Orders;
            var d = new Drawn
            {
                Force = f, State = C.StateOf(f.Ships), At = BattleWatcher.KmOf(f.Lead) ?? (f.Ships[0].X, f.Ships[0].Y),
                X = o.X, Y = o.Y, Km = Math.Max(LeastKm, o.RadiusKm), Patrol = o.Task is StandingTask.Patrol or StandingTask.Cover,
                Cover = o.Task == StandingTask.Cover,
            };
            if (d.Cover && C.SiteById(o.SiteId) is Site site) (d.SiteName, d.SiteX, d.SiteY, d.CoverKm) = (site.Name, site.X, site.Y, o.CoverKm);
            if (!d.Patrol)
            {
                if (d.State.Charge == null) continue;
                d.Charge = BattleWatcher.KmOf(d.State.Charge.Id) ?? (d.State.Charge.X, d.State.Charge.Y);
            }
            now.Add(d);
        }
        string sign = string.Join("|", now.Select(d => FormattableString.Invariant(
            $"{d.Label} {d.Patrol} {d.State.Failed} {d.State.TurnsBack?.x:0} {d.State.TurnsBack?.y:0} {d.At.x:0.#} {d.At.y:0.#} {d.X:0.##} {d.Y:0.##} {d.Km:0.##} {d.Charge.x:0.#} {d.Charge.y:0.#} {string.Join(",", d.Force.Ids)}")));
        if (sign == seen) return;
        seen = sign;
        drawn = now;
        overlay.Redraw();
    }

    internal static void Preview((double x, double y, double km)? ring)
    {
        preview = ring;
        lines?.MarkDirty();
    }

    internal static void Drop()
    {
        overlay?.Drop();
        (overlay, lines, dragged, seen, preview) = (null, null, null, null, null);
        drawn = new List<Drawn>();
    }

    sealed class Lines : MapRenderable
    {
        protected override void Render(MapRenderContext ctx)
        {
            if (C == null) return;
            void Line(MapStroke stroke, params Geo[] points) => ctx.Polyline(100).Stroke(in stroke).Pickable(false).Vertices(points.ToList());
            void Circle(MapStroke stroke, double x, double y, double km)
            {
                // Closed by coming back to the first point. A line, so it has no inside to fill.
                var points = Enumerable.Range(0, Corners + 1).Select(i => 2 * Math.PI * i / Corners).Select(a => At(x + km * Math.Sin(a), y + km * Math.Cos(a)));
                Line(stroke, points.ToArray());
            }
            foreach (var d in drawn)
            {
                var colour = d.State.Failed ? MapColor.Hostile : MapColor.Friendly;
                if (!d.Patrol)
                {
                    var thick = ctx.Palette.Stroke(colour, 4f, 0.6f);
                    if (d.State.Failed) (thick.DashLength, thick.GapLength) = (6, 4);
                    Line(thick, At(d.At.x, d.At.y), At(d.Charge.x, d.Charge.y));
                    continue;
                }
                Circle(ctx.Palette.Stroke(colour, 1.5f), d.X, d.Y, d.Km);
                if (d.Cover && d.SiteName != null)
                {
                    var toSite = ctx.Palette.Stroke(colour, 1f, 0.8f);
                    (toSite.DashLength, toSite.GapLength) = (8, 4);
                    Line(toSite, At(d.X, d.Y), At(d.SiteX, d.SiteY));
                }
                double km = Km(d.At, (d.X, d.Y));
                if (km <= d.Km) continue;
                var thin = ctx.Palette.Stroke(colour, 1f, 0.6f);
                (thin.DashLength, thin.GapLength) = (4, 4);
                Line(thin, At(d.At.x, d.At.y), At(d.X + (d.At.x - d.X) * d.Km / km, d.Y + (d.At.y - d.Y) * d.Km / km));
            }
            if (preview is (double px, double py, double pkm)) Circle(ctx.Palette.Stroke(MapColor.Friendly, 1.5f), px, py, pkm);
        }
    }

    static double Km((double x, double y) a, (double x, double y) b) => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));

    // ---------- The pins ----------

    static void Add(MapControl.MapPanel panel, FrameworkElement e, double x, double y, VerticalAlignment v = VerticalAlignment.Center)
    {
        e.HorizontalAlignment = HorizontalAlignment.Center;
        e.VerticalAlignment = v;
        MapControl.MapPanel.SetPosition(e, At(x, y));
        panel.Children.Add(e);
    }

    static void Fill(MapBase map, MapControl.MapPanel panel)
    {
        if (C == null) return;
        foreach (var d in drawn)
        {
            (double x, double y)? cross = !d.State.Failed ? null : d.Patrol ? d.State.TurnsBack : d.Charge;
            if (cross != null)
            {
                var x = JumpDisplay.Text("✕", Red, 18, true);
                x.IsHitTestVisible = false;
                Add(panel, x, cross.Value.x, cross.Value.y);
            }
            if (!d.Patrol) continue;
            var ring = d;
            var label = JumpDisplay.Plain(JumpDisplay.Text(d.Label, White, 11), d.State.Failed ? Red : Blue, () => StandingMenu.Open(ring.Force.Lead));
            Add(panel, label, d.X, d.Y + d.Km, VerticalAlignment.Bottom);
            if (d.Cover) continue;
            var middle = Dot();
            var edge = Dot();
            Add(panel, middle, d.X, d.Y);
            Add(panel, edge, d.X + d.Km, d.Y);
            void Place()
            {
                MapControl.MapPanel.SetPosition(label, At(ring.X, ring.Y + ring.Km));
                MapControl.MapPanel.SetPosition(middle, At(ring.X, ring.Y));
                MapControl.MapPanel.SetPosition(edge, At(ring.X + ring.Km, ring.Y));
                lines?.MarkDirty();
            }
            Drag(map, middle, ring, (x, y) => { (ring.X, ring.Y) = (x, y); Place(); });
            Drag(map, edge, ring, (x, y) => { ring.Km = Math.Max(LeastKm, Km((x, y), (ring.X, ring.Y))); Place(); });
        }
    }

    static Ellipse Dot() => new Ellipse { Width = 9, Height = 9, Fill = new SolidColorBrush(White), Stroke = new SolidColorBrush(Blue), StrokeThickness = 1.5f };

    /// <summary>Lets a dot be dragged. Once it is let go, the force is given the patrol as it then is.</summary>
    static void Drag(MapBase map, Ellipse dot, Drawn ring, Action<double, double> moved)
    {
        bool hasMoved = false;
        void Done()
        {
            if (dragged != ring) return;
            dragged = null;
            // Drawn again whether the rules take the order or not, as a middle on land is refused.
            seen = null;
            if (hasMoved) StandingMenu.Order(ring.Force, StandingMenu.Patrol(ring.X, ring.Y, ring.Km));
        }
        dot.MouseLeftButtonDown += (s, e) =>
        {
            (dragged, hasMoved) = (ring, false);
            dot.CaptureMouse();
            e.Handled = true;
        };
        dot.MouseMove += (s, e) =>
        {
            if (dragged != ring || !dot.IsMouseCaptured || C == null) return;
            if (!map.TryViewToGeoPosition(e.GetPosition(map), out var at)) return;
            var (x, y) = C.Theatre.KmOf(at._latitude, at._longitude);
            hasMoved = true;
            moved(x, y);
            e.Handled = true;
        };
        // Letting go gives up the mouse, as does a drag the game cuts short.
        dot.MouseLeftButtonUp += (s, e) =>
        {
            if (dragged != ring) return;
            dot.ReleaseMouseCapture();
            Done();
            e.Handled = true;
        };
        dot.LostMouseCapture += (s, e) => Done();
    }
}

/// <summary>
/// The map tool that draws a patrol, as the game's ring tool does:
/// <list type="bullet">
/// <item>The first left click sets the middle, at sea. The second sets the radius.</item>
/// <item>A right or middle click, or Escape, ends the tool.</item>
/// </list>
/// </summary>
sealed class RingPicker : InteractionState, IDisposable
{
    readonly InteractionStateManager manager;
    readonly Action<double, double, double> done;
    (double x, double y)? middle;

    RingPicker(InteractionStateManager manager, Action<double, double, double> done)
    {
        (this.manager, this.done) = (manager, done);
        CursorName = "drawcircle";
    }

    /// <summary>Hands the player the tool. The middle and radius come in km on the theatre's map.</summary>
    internal static void Start(Action<double, double, double> done)
    {
        var states = Globals._mainGameViewModel?.StateManager;
        if (states == null) return;
        states.PushSingleState(new RingPicker(states, done));
    }

    public override HitTestResultBehavior MouseAction(object v, RoutedEventArgs args, Geo at, MapBase map, ref bool handled)
    {
        var c = Session.Commands?.Campaign;
        if (c?.Theatre.Place == null) return base.MouseAction(v, args, at, map, ref handled);
        var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude);
        bool sea = c.Theatre.Nav()?.IsSea(x, y) != false;
        double km = middle is (double mx, double my) ? Math.Max(StandingMap.LeastKm, Math.Sqrt((x - mx) * (x - mx) + (y - my) * (y - my))) : 0;
        if (args is MouseButtonEventArgs click)
        {
            if (click.LeftButton == MouseButtonState.Pressed)
            {
                if (middle is (double cx, double cy))
                {
                    manager.PopState<RingPicker>();
                    done(cx, cy, km);
                }
                else if (sea) middle = (x, y);
                handled = true;
                return HitTestResultBehavior.Stop;
            }
            if (click.RightButton == MouseButtonState.Pressed || click.MiddleButton == MouseButtonState.Pressed)
            {
                manager.PopState<RingPicker>(normal: false);
                handled = true;
                return HitTestResultBehavior.Stop;
            }
        }
        else if (middle is (double px, double py))
        {
            CursorName = "dot";
            StandingMap.Preview((px, py, km));
        }
        else CursorName = sea ? "drawcircle" : "unavailable";
        return base.MouseAction(v, args, at, map, ref handled);
    }

    public override bool KeyAction(KeyEventArgs args)
    {
        if (args.Key != Key.Escape) return base.KeyAction(args);
        manager.PopState<RingPicker>(normal: false);
        return true;
    }

    /// <summary>The game calls this as the tool closes.</summary>
    public void Dispose() => StandingMap.Preview(null);
}
