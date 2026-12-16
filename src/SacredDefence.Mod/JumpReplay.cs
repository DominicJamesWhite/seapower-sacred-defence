using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HarmonyLib;
using MapControl;
using Noesis;
using SeaPower;
using SeapowerUI;
using Geo = SeaPower.GeoPosition;

namespace SacredDefence.Mod;

/// <summary>
/// The screen over a time jump. The rules run the jump at once, then this plays it back before the scene is moved on:
/// <list type="bullet">
/// <item>A panel at the top with the date, which runs forward, and a bar filling towards the hours asked. A jump cut short
/// stops the bar there, in red.</item>
/// <item>The map goes dark, and a dot for each of the player's forces sails the track it took. Limits reached and hits
/// appear where and when they happened.</item>
/// <item>Both sides' sites stand as fixed rings, which drop at the moment of each hit. A hit on one of the player's sites
/// shows a red pin there, and a warning an amber one.</item>
/// <item>A click ends the playback. Nothing else on the screen takes a click, and no key works, until the jump is
/// done.</item>
/// </list>
/// The enemy's ships are never shown, beyond the contact that ended the jump.
/// </summary>
static class JumpReplay
{
    /// <summary>Seconds the playback of a whole jump lasts, by its hours, and seconds it rests on its end. Design choices.</summary>
    static double SecondsFor(int hours) => hours <= 6 ? 1.8 : hours <= 24 ? 3 : hours <= 168 ? 5 : 8;
    const double RestSeconds = 0.6, CutShortRestSeconds = 1.4, ShortestSeconds = 0.8;
    /// <summary>The longest one frame counts for, so a slow frame does not skip the playback on.</summary>
    const double LongestFrame = 0.05;
    const float BarWidth = 320;

    static readonly Color Dark = Color.FromArgb(0xe6, 0x18, 0x1a, 0x1d), Shade = Color.FromArgb(0x90, 0, 0, 0), Clear = Color.FromArgb(1, 0, 0, 0),
        Rail = Color.FromRgb(0x3f, 0x41, 0x47), Green = Color.FromRgb(0x63, 0xb9, 0x70), Red = Color.FromRgb(0xc0, 0x4a, 0x3c),
        Orange = Color.FromRgb(0x6b, 0x4f, 0x2a), Amber = Color.FromRgb(0x9a, 0x6c, 0x14), Blue = Color.FromRgb(0x56, 0xa8, 0xf0), White = Color.FromRgb(0xff, 0xff, 0xff), Light = Color.FromRgb(0xd7, 0xd7, 0xd7);

    /// <summary>A force's track on one map: the minute and place on the screen of each point.</summary>
    sealed class Trail
    {
        public List<(int minute, Point at)> Points;
        public int Next;
        public Canvas On;
        public Ellipse Dot;
        /// <summary>The end of the line drawn so far, and the stretches drawn, so one sailed often is drawn once.</summary>
        public Point? Drawn;
        public readonly HashSet<(int, int, int, int)> Done = new();
    }

    /// <summary>A site's ring on one map: its arc, and its health from each minute.</summary>
    sealed class SiteRing
    {
        public Ellipse Arc;
        public float Size, Thickness;
        public List<(int minute, double health)> Steps;
        public double Shown;
    }

    /// <summary>One thing that happened, on one map.</summary>
    sealed class Pin
    {
        public int Minute;
        public FrameworkElement Shown;
    }

    static Border shield;
    static Grid root;
    static TextBlock date;
    static Rectangle fill;
    static readonly List<(Grid grid, Canvas canvas)> canvases = new();
    static readonly List<Trail> trails = new();
    static readonly List<Pin> pins = new();
    static readonly List<SiteRing> rings = new();

    static DateTime from;
    static int asked, minutes;
    static double elapsed, seconds, rest;
    static bool cutShort;

    /// <summary>Whether the screen is up.</summary>
    internal static bool Showing => shield != null;

    /// <summary>Puts the screen up, with the date as the jump begins.</summary>
    internal static void Open(int hours, DateTime start)
    {
        Close();
        if (MainGameView.Instance?.Content is not Grid grid) return;
        (from, asked) = (start, hours * 60);
        date = JumpDisplay.Text("", White, 22, true);
        date.HorizontalAlignment = HorizontalAlignment.Center;
        fill = new Rectangle { Width = 0, Height = 6, Fill = new SolidColorBrush(Green), HorizontalAlignment = HorizontalAlignment.Left };
        var bar = new Grid { Width = BarWidth, Height = 6, VerticalAlignment = VerticalAlignment.Center };
        bar.Children.Add(new Rectangle { Fill = new SolidColorBrush(Rail) });
        bar.Children.Add(fill);
        var label = JumpDisplay.Text($"+{hours}h", Light, 13);
        label.Margin = new Thickness(10, 0, 0, 0);
        var line = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 0) };
        line.Children.Add(bar);
        line.Children.Add(label);
        var stack = new StackPanel();
        stack.Children.Add(date);
        stack.Children.Add(line);
        shield = new Border
        {
            // Nearly clear, so it takes every click.
            Background = new SolidColorBrush(Clear),
            Child = new Border
            {
                Background = new SolidColorBrush(Dark), Padding = new Thickness(24, 10, 24, 14), Margin = new Thickness(0, 70, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Child = stack,
            },
        };
        shield.MouseDown += (s, e) =>
        {
            elapsed = double.MaxValue;
            e.Handled = true;
        };
        Panel.SetZIndex(shield, 1000);
        Grid.SetRowSpan(shield, Math.Max(1, grid.RowDefinitions.Count));
        Grid.SetColumnSpan(shield, Math.Max(1, grid.ColumnDefinitions.Count));
        grid.Children.Add(shield);
        root = grid;
        elapsed = 0;
        Draw(0);
    }

    /// <summary>Makes ready to play back a jump the rules have run.</summary>
    internal static void Play(Campaign c, JumpReport report)
    {
        minutes = report.Minutes;
        cutShort = report.Stop != JumpStop.Done;
        seconds = Math.Max(ShortestSeconds, SecondsFor(asked / 60) * (asked <= 0 ? 1 : (double)minutes / asked));
        rest = cutShort ? CutShortRestSeconds : RestSeconds;
        elapsed = 0;
        if (shield == null) return;
        foreach (var map in MapOverlay.Maps())
            if (VisualTreeHelper.GetParent(map) is Grid grid) OnMap(c, report, map, grid);
    }

    /// <summary>Plays the next frame. Returns false once the playback is over.</summary>
    internal static bool Step(double frame)
    {
        if (shield == null || elapsed >= seconds + rest) return false;
        elapsed += Math.Min(frame, LongestFrame);
        Draw((int)(minutes * Math.Min(1, elapsed / seconds)));
        return true;
    }

    /// <summary>Takes the screen down.</summary>
    internal static void Close()
    {
        try
        {
            if (shield != null) root?.Children.Remove(shield);
            foreach (var (grid, canvas) in canvases) grid.Children.Remove(canvas);
        }
        catch (Exception e) { Entry.Log.LogWarning($"Jump playback: {e.Message}"); }
        (shield, root, date, fill) = (null, null, null, null);
        canvases.Clear();
        trails.Clear();
        pins.Clear();
        rings.Clear();
    }

    // ---------- The map ----------

    static void OnMap(Campaign c, JumpReport report, MapBase map, Grid grid)
    {
        var canvas = new Canvas { Background = new SolidColorBrush(Shade), ClipToBounds = true, IsHitTestVisible = false };
        Grid.SetRow(canvas, Grid.GetRow(map));
        Grid.SetColumn(canvas, Grid.GetColumn(map));
        Grid.SetRowSpan(canvas, Grid.GetRowSpan(map));
        Grid.SetColumnSpan(canvas, Grid.GetColumnSpan(map));
        grid.Children.Add(canvas);
        canvases.Add((grid, canvas));
        Point? On(double x, double y)
        {
            var (lat, lon) = c.Theatre.LatLonOf(x, y);
            return map.TryLocationToView(new Geo(lat, lon), out var p) ? p : null;
        }
        // The map cannot be moved while the screen is up, so each place on it is worked out once.
        foreach (var (_, ids) in BattleWatcher.Forces())
        {
            int lead = ids[0];
            var points = new List<(int minute, Point at)>();
            void Put(int minute, double x, double y)
            {
                if (On(x, y) is Point p) points.Add((minute, p));
            }
            if (BattleWatcher.KmOf(lead) is (double sx, double sy)) Put(0, sx, sy);
            if (report.Tracks.TryGetValue(lead, out var track))
                foreach (var (x, y, minute) in track) Put(minute, x, y);
            if (report.After.TryGetValue(lead, out var end)) Put(minutes, end.X, end.Y);
            if (points.Count == 0) continue;
            var t = new Trail
            {
                Points = points, On = canvas,
                Dot = new Ellipse { Width = 8, Height = 8, Fill = new SolidColorBrush(Blue) },
            };
            canvas.Children.Add(t.Dot);
            trails.Add(t);
        }
        // The sites, fixed, each ring dropping as it is hit and ending at its health after the jump.
        foreach (var s in c.Sites)
        {
            if (On(s.X, s.Y) is not Point at) continue;
            double start = report.SiteHealthBefore.TryGetValue(s.Id, out double h) ? h : c.HealthSeen(s).guess;
            const float size = 14, thickness = 3;
            var ring = NationMap.Ring(start, s.Owner == c.Human ? ShipyardModel.OwnColour : ShipyardModel.EnemyColour, size, thickness);
            Canvas.SetLeft(ring, at.X - size / 2);
            Canvas.SetTop(ring, at.Y - size / 2);
            canvas.Children.Add(ring);
            var steps = report.Events.Where(e => e.Kind == JumpEventKind.SiteHit && e.Site == s.Id && !double.IsNaN(e.Value))
                .OrderBy(e => e.Minute).Select(e => (e.Minute, e.Value)).ToList();
            if (report.SiteHealthAfter.TryGetValue(s.Id, out double end)) steps.Add((minutes, end));
            rings.Add(new SiteRing { Arc = (Ellipse)ring.Children[1], Size = size, Thickness = thickness, Steps = steps, Shown = start });
        }
        foreach (var e in report.Events.Where(e => e.Kind is JumpEventKind.SiteHit or JumpEventKind.SiteWarning))
        {
            var site = c.SiteById(e.Site);
            if (site == null || site.Owner != c.Human || On(e.X, e.Y) is not Point p) continue;
            AddPin(canvas, e.Minute, e.Kind == JumpEventKind.SiteHit ? "Site hit" : "Warning", e.Kind == JumpEventKind.SiteHit ? Red : Amber, p);
        }
        // Each kind of thing that happened to a force is shown once, where it first happened.
        var told = new HashSet<(JumpEventKind, int)>();
        foreach (var e in report.Events)
        {
            var kind = e.Kind == JumpEventKind.FuelReserve ? JumpEventKind.FuelLimit : e.Kind;
            bool limit = kind is JumpEventKind.FuelLimit or JumpEventKind.StrengthLimit or JumpEventKind.WeaponsLimit;
            if (!limit && kind is not (JumpEventKind.Hit or JumpEventKind.Lost) || e.Units.Count == 0) continue;
            if (!told.Add((kind, BattleWatcher.ForceOf(e.Units[0]).Min())) || On(e.X, e.Y) is not Point p) continue;
            AddPin(canvas, e.Minute, limit ? JumpDisplay.LabelOf(kind) : kind.ToString(), limit ? Orange : Red, p);
        }
        if (cutShort && !double.IsNaN(report.StopX) && On(report.StopX, report.StopY) is Point stop)
            AddPin(canvas, minutes, JumpDisplay.StopName(c, report), report.Stop == JumpStop.Warning ? Amber : Red, stop);
    }

    static void AddPin(Canvas canvas, int minute, string text, Color back, Point at)
    {
        var pin = new Border { Background = new SolidColorBrush(back), Padding = new Thickness(5, 1, 5, 2), Child = JumpDisplay.Text(text, White, 11, true), Visibility = Visibility.Hidden };
        Canvas.SetLeft(pin, at.X + 6);
        Canvas.SetTop(pin, at.Y - 22);
        canvas.Children.Add(pin);
        pins.Add(new Pin { Minute = minute, Shown = pin });
    }

    /// <summary>Draws a force's track on to a point, unless it is too near the last to see.</summary>
    static void Extend(Trail t, Point to)
    {
        const float near = 4;
        if (t.Drawn is not Point a) { t.Drawn = to; return; }
        if (Math.Abs(to.X - a.X) + Math.Abs(to.Y - a.Y) < near) return;
        t.Drawn = to;
        if (!t.Done.Add(((int)(a.X / near), (int)(a.Y / near), (int)(to.X / near), (int)(to.Y / near)))) return;
        t.On.Children.Insert(0, new Line { X1 = a.X, Y1 = a.Y, X2 = to.X, Y2 = to.Y, Stroke = new SolidColorBrush(Blue), StrokeThickness = 1.5f, Opacity = 0.6f });
    }

    static void Draw(int minute)
    {
        date.Text = from.AddMinutes(minute).ToString("d MMM yyyy  HH:mm", CultureInfo.InvariantCulture).ToUpperInvariant();
        fill.Width = (float)(asked <= 0 ? 0 : BarWidth * Math.Clamp((double)minute / asked, 0, 1));
        if (cutShort && minute >= minutes && elapsed > 0) fill.Fill = new SolidColorBrush(Red);
        foreach (var t in trails)
        {
            while (t.Next < t.Points.Count && t.Points[t.Next].minute <= minute) Extend(t, t.Points[t.Next++].at);
            var at = t.Points[Math.Max(0, t.Next - 1)].at;
            if (t.Next > 0 && t.Next < t.Points.Count)
            {
                var (a, b) = (t.Points[t.Next - 1], t.Points[t.Next]);
                float share = b.minute <= a.minute ? 1 : (float)(minute - a.minute) / (b.minute - a.minute);
                at = new Point(a.at.X + (b.at.X - a.at.X) * share, a.at.Y + (b.at.Y - a.at.Y) * share);
            }
            Canvas.SetLeft(t.Dot, at.X - 4);
            Canvas.SetTop(t.Dot, at.Y - 4);
        }
        foreach (var p in pins.Where(p => p.Minute <= minute && p.Shown.Visibility != Visibility.Visible)) p.Shown.Visibility = Visibility.Visible;
        foreach (var r in rings)
        {
            double health = r.Shown;
            foreach (var (at, h) in r.Steps)
                if (at <= minute) health = h;
            if (Math.Abs(health - r.Shown) < 1e-6) continue;
            r.Shown = health;
            r.Arc.StrokeDashArray = ShipyardModel.Dash(health, r.Size, r.Thickness);
        }
    }
}

/// <summary>While the screen is up, the game takes no keys: a save then would not match the campaign.</summary>
[HarmonyPatch(typeof(InputHandler), nameof(InputHandler.OnUpdate))]
static class JumpKeysPatch
{
    static bool Prefix() => !JumpReplay.Showing;
}
