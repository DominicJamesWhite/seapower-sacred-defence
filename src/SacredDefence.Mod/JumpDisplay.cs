using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using Noesis;
using SeaPower;
using SeaPower.LiveMap;
using SeapowerUI;
using SeapowerUI.ViewModels;
using Geo = SeaPower.GeoPosition;

namespace SacredDefence.Mod;

/// <summary>
/// What a time jump shows once it ends. Figures only, never sentences.
/// <list type="bullet">
/// <item>A bar under the button pressed: how much of the jump was run. Green for all of it, red for a jump cut short.</item>
/// <item>Lamps under the buttons. A red one is what ended the jump, until it is clicked or the next jump: amber for a warning
/// of a raid on a site. A click on a site's lamp opens its card in NATION. An orange one is
/// a limit in a force's standing orders that sent it home, with a count, until it is clicked twice or the force is given
/// new orders. A grey row holds deliveries, refits, repairs finished, hits on enemy sites, money, support and income. A jump
/// in which nothing happened lights none.</item>
/// <item>On the map: each force's wake since it was last given orders, with a dashed ring where it was then, and a pin for
/// each lamp that has a place. After a jump in which nothing happened the wakes go after a few seconds.</item>
/// <item>Clicking an orange lamp or its pin opens the one order behind it, to change it there.</item>
/// </list>
/// Nothing here is saved.
/// </summary>
static class JumpDisplay
{
    /// <summary>Seconds the wakes stay after a jump in which nothing happened, and how far a force's last waypoint must
    /// move to count as a new order. Design choices.</summary>
    const float WakeSeconds = 8;
    const double NewOrderKm = 2;
    /// <summary>How near an older part of its own wake, in km, a repeated trip must come to be drawn once.</summary>
    const double RepeatKm = 4;

    static readonly Color Red = Color.FromRgb(0xc0, 0x4a, 0x3c), Orange = Color.FromRgb(0x6b, 0x4f, 0x2a), OrangeLine = Color.FromRgb(0xd5, 0xa8, 0x76),
        Dark = Color.FromRgb(0x24, 0x26, 0x29), Track = Color.FromRgb(0x3f, 0x41, 0x47), Grey = Color.FromRgb(0x94, 0x9a, 0xa1),
        Light = Color.FromRgb(0xd7, 0xd7, 0xd7), White = Color.FromRgb(0xff, 0xff, 0xff), Blue = Color.FromRgb(0x4f, 0x9e, 0xe3),
        Amber = Color.FromRgb(0x9a, 0x6c, 0x14);

    /// <summary>A force as a jump begins: its leading ship, all its ships, and where its waypoints in the game end.</summary>
    internal sealed class Force
    {
        public int Lead;
        public List<int> Ships;
        public (double x, double y)? Goal;
    }

    /// <summary>A limit that sent a force home.</summary>
    sealed class Mark
    {
        public JumpEventKind Kind;
        public int Lead;
        public string Name;
        public double X, Y, Value, Limit;
        public int Count;
    }

    /// <summary>Where a force has been since it was last given orders, in km on the theatre's map.</summary>
    sealed class Wake
    {
        public readonly List<(double x, double y)> Points = new();
        public (double x, double y)? Goal;
        public string Sheet;
    }

    static readonly Dictionary<int, Wake> wakes = new();
    static readonly List<Mark> marks = new();
    static List<Force> forces = new();
    static JumpReport report;
    static Mark open;
    static bool stopLit, wakesShown;
    static float wakesUntil;

    static Campaign C => Session.Commands?.Campaign;

    // ---------- A jump ----------

    /// <summary>As a jump begins. A force given new orders since the last one starts a new wake, and its lamps go out.</summary>
    internal static void Begin(Campaign c, List<Force> now)
    {
        forces = now;
        open = null;
        foreach (var gone in wakes.Keys.Where(id => now.All(f => f.Lead != id)).ToList()) wakes.Remove(gone);
        foreach (var f in now)
        {
            var u = ShipOf(c, f.Lead);
            if (u == null) continue;
            string sheet = Sheet(u);
            if (wakes.TryGetValue(f.Lead, out var w) && w.Sheet == sheet
                && (f.Goal == null || w.Goal is (double, double) g && Km(g, f.Goal.Value) <= NewOrderKm)) continue;
            if (w != null) marks.RemoveAll(m => m.Lead == f.Lead);
            wakes[f.Lead] = new Wake { Sheet = sheet, Goal = f.Goal };
            if (BattleWatcher.KmOf(f.Lead) is (double, double) at) wakes[f.Lead].Points.Add(at);
        }
    }

    /// <summary>As a jump ends: takes in its report and shows it.</summary>
    internal static void End(Campaign c, int hours)
    {
        report = c.LastJump;
        if (report == null) return;
        stopLit = report.Stop != JumpStop.Done;
        foreach (var f in forces)
        {
            var u = ShipOf(c, f.Lead);
            if (u == null || !wakes.TryGetValue(f.Lead, out var w)) continue;
            if (report.Tracks.TryGetValue(f.Lead, out var track)) w.Points.AddRange(track.Select(p => (p.x, p.y)));
            if (report.After.TryGetValue(f.Lead, out var s)) w.Points.Add((s.X, s.Y));
            // The waypoints the rules gave it are not new orders.
            var path = c.PathOf(u);
            if ((f.Goal == null || c.OnSheet(u)) && path.Count > 0) w.Goal = path[path.Count - 1];
            w.Sheet = Sheet(u);
        }
        int before = marks.Sum(m => m.Count);
        foreach (var e in report.Events)
        {
            if (e.Units.Count == 0) continue;
            var kind = e.Kind == JumpEventKind.FuelReserve ? JumpEventKind.FuelLimit : e.Kind;
            if (kind is not (JumpEventKind.FuelLimit or JumpEventKind.StrengthLimit or JumpEventKind.WeaponsLimit)) continue;
            var u = ShipOf(c, e.Units[0]);
            if (u == null) continue;
            // Its standing orders sent it home already, which is counted.
            if (e.Kind == JumpEventKind.FuelReserve && Sheeted(u) && c.LimitsOf(u.Standing).fuel > 0) continue;
            var force = forces.FirstOrDefault(f => f.Ships.Contains(u.Id));
            int lead = force?.Lead ?? u.Id;
            var m = marks.FirstOrDefault(x => x.Kind == kind && x.Lead == lead);
            if (m == null) marks.Add(m = new Mark { Kind = kind, Lead = lead, Value = e.Value });
            m.Name = Name(ShipOf(c, lead) ?? u, force?.Ships.Count ?? 1);
            m.Count++;
            (m.X, m.Y, m.Limit) = (e.X, e.Y, double.IsNaN(e.Limit) ? Tuning.FuelReserveShare : e.Limit);
            if (!double.IsNaN(e.Value)) m.Value = Math.Min(m.Value, e.Value);
        }
        bool quiet = !stopLit && marks.Sum(m => m.Count) == before;
        wakesShown = true;
        wakesUntil = quiet ? UnityEngine.Time.realtimeSinceStartup + WakeSeconds : float.MaxValue;
        JumpButtons.ShowRun(hours, report.AskedMinutes <= 0 ? 0 : (double)report.Minutes / report.AskedMinutes, report.Stop == JumpStop.Done);
        Redraw();
    }

    static Unit ShipOf(Campaign c, int id) => c.Human.Units.FirstOrDefault(u => u.Id == id);

    static bool Sheeted(Unit u) => u.Standing != null && u.Standing.Task is StandingTask.Patrol or StandingTask.Escort or StandingTask.Cover;

    static string Name(Unit u, int ships) => (u.ShipName ?? u.Name) + (ships > 1 ? $" +{ships - 1}" : "");

    /// <summary>A ship's standing orders as text, to tell when they change.</summary>
    static string Sheet(Unit u) => u.Standing is not StandingOrders o ? ""
        : FormattableString.Invariant($"{o.Task} {o.X:0.#} {o.Y:0.#} {o.RadiusKm:0.#} {o.SiteId} {o.CoverKm:0.#} {string.Join(",", o.Escorted)} {o.FuelLimit:0.##} {o.StrengthLimit:0.##} {o.WeaponsLimit:0.##}");

    static double Km((double x, double y) a, (double x, double y) b) => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));

    /// <summary>The player's ship nearest the contact that ended the jump, and the contact's bearing and range from it. Null
    /// if a contact did not end it, or its place is not known.</summary>
    static (int ship, double bearing, double nm)? Nearest()
    {
        var c = C;
        if (c == null || report == null || double.IsNaN(report.StopX) || report.Stop != JumpStop.Contact || report.After.Count == 0) return null;
        var near = report.After.OrderBy(s => Km((s.Value.X, s.Value.Y), (report.StopX, report.StopY))).First();
        var a = c.Theatre.LatLonOf(near.Value.X, near.Value.Y);
        var b = c.Theatre.LatLonOf(report.StopX, report.StopY);
        double bearing = Math.Atan2((b.lon - a.lon) * Math.Cos((a.lat + b.lat) / 2 * Math.PI / 180), b.lat - a.lat) * 180 / Math.PI;
        return (near.Key, (bearing + 360) % 360, Km((near.Value.X, near.Value.Y), (report.StopX, report.StopY)) / Tuning.KmPerNauticalMile);
    }

    static string ForceName(int id)
    {
        var f = forces.FirstOrDefault(x => x.Ships.Contains(id));
        var u = C == null ? null : ShipOf(C, f?.Lead ?? id);
        return u == null ? "" : Name(u, f?.Ships.Count ?? 1);
    }

    // ---------- The lamps ----------

    static StackPanel lamps;

    /// <summary>The panel of lamps, for the time panel.</summary>
    internal static StackPanel Lamps()
    {
        lamps = new StackPanel();
        Redraw();
        return lamps;
    }

    /// <summary>Holds the lamps to the buttons' width, so a long ship name does not widen the time panel.</summary>
    internal static void Fit(float width)
    {
        if (lamps != null && width > 0 && Math.Abs(lamps.MaxWidth - width) > 0.5f) lamps.MaxWidth = width;
    }

    static SolidColorBrush Brush(Color c) => new SolidColorBrush(c);

    internal static TextBlock Text(string text, Color colour, float size = 12, bool bold = false) => new TextBlock
    {
        Text = text, FontSize = size, Foreground = Brush(colour), FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
        VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis,
    };

    internal static Button Plain(object content, Color back, Action click)
    {
        var b = new Button
        {
            Focusable = false, Content = content, Background = Brush(back), HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Padding = new Thickness(6, 3, 6, 3), Margin = new Thickness(0, 0, 0, 2),
        };
        b.Click += (s, e) =>
        {
            try { click(); }
            catch (Exception ex) { Entry.Log.LogError($"Jump display: {ex}"); }
        };
        return b;
    }

    static Button Lamp(string label, string value, Color back, Action click)
    {
        var line = new DockPanel();
        var left = Text(label, White, bold: true);
        DockPanel.SetDock(left, Dock.Left);
        line.Children.Add(left);
        var right = Text(value, White);
        right.TextAlignment = TextAlignment.Right;
        right.Margin = new Thickness(8, 0, 0, 0);
        line.Children.Add(right);
        return Plain(line, back, click);
    }

    internal static string LabelOf(JumpEventKind k) => k == JumpEventKind.FuelLimit ? "Fuel" : k == JumpEventKind.StrengthLimit ? "Strength" : "Weapons";

    /// <summary>What ended a jump, in a word or two.</summary>
    internal static string StopName(Campaign c, JumpReport r) => r.Stop switch
    {
        JumpStop.Hit => r.StopUnit?.Sunk == true ? "Lost" : "Hit",
        JumpStop.Contact => r.StopUnit?.Item.IsSubmarine == true ? "Submarine" : "Contact",
        JumpStop.AirContact => "Air contact",
        JumpStop.SeaTask => "Sea task",
        JumpStop.Warning => "Warning",
        JumpStop.SiteHit => r.StopSite?.Destroyed == true ? "Site lost" : "Site hit",
        JumpStop.InReach => "In reach",
        _ => c.Phase switch { Phase.War => "War", Phase.Ceasefire => "Ceasefire", Phase.Over => "War over", _ => "Peace" },
    };

    static (string label, string value) StopLabel(Campaign c) => (StopName(c, report), report.Stop switch
    {
        JumpStop.Hit => report.StopUnit == null ? "" : report.StopUnit.ShipName ?? report.StopUnit.Name,
        JumpStop.Contact => Nearest() is (int ship, _, _) ? ForceName(ship) : "",
        JumpStop.Warning or JumpStop.SiteHit or JumpStop.InReach => report.StopSite?.Name ?? "",
        JumpStop.AirContact or JumpStop.SeaTask => report.StopLabel ?? "",
        _ => "",
    });

    /// <summary>Whether the jump ended at a site: a warning, a hit on one of the player's, or a ship in reach of the enemy's.</summary>
    static bool AtSite => report != null && report.StopSite != null && report.Stop is JumpStop.Warning or JumpStop.SiteHit or JumpStop.InReach;

    /// <summary>The colour of the lamp for what ended the jump: amber for a warning, red for the rest.</summary>
    static Color StopColour => report?.Stop == JumpStop.Warning ? Amber : Red;

    /// <summary>The words on the pin where a jump ended at a site: the warning's window, the site's health, or the ship in
    /// reach.</summary>
    static string SitePin(Campaign c)
    {
        var s = report.StopSite;
        return report.Stop switch
        {
            JumpStop.Warning when report.StopWarning is SiteWarning w =>
                $"{s.Name}  {ShipyardModel.WindowText((w.From - c.WarMinute) / 60.0, (w.Until - c.WarMinute) / 60.0)}",
            JumpStop.SiteHit => $"{s.Name}  {c.HealthSeen(s).guess * 100:0}%",
            _ => report.StopUnit == null ? s.Name : $"{report.StopUnit.ShipName ?? report.StopUnit.Name}  {s.Name}",
        };
    }

    /// <summary>The routine facts of the last jump, if any: deliveries, refits and the warning level. Money, and support or will, join
    /// them, or a lamp, but do not light the row themselves, as they change in every jump.</summary>
    static List<(string text, string tip)> Routine()
    {
        var all = new List<(string, string)>();
        if (report == null) return all;
        int Of(JumpEventKind k) => report.Events.Where(e => e.Kind == k).SelectMany(e => e.Units).Distinct().Count();
        int made = Of(JumpEventKind.Arrived), into = Of(JumpEventKind.RefitStarted), done = Of(JumpEventKind.RefitEnded);
        if (made > 0) all.Add(($"New {made}", "Ships delivered"));
        if (into > 0) all.Add(($"Refit {into}", "Ships into refit"));
        if (done > 0) all.Add(($"Refitted {done}", "Ships out of refit"));
        var c = C;
        int Sites(JumpEventKind k, Side side) => c == null ? 0 : report.Events.Where(e => e.Kind == k && c.SiteById(e.Site)?.Owner == side).Select(e => e.Site).Distinct().Count();
        int mended = Sites(JumpEventKind.SiteRepaired, c?.Human), struck = Sites(JumpEventKind.SiteHit, c?.Computer);
        if (mended > 0) all.Add(($"Repaired {mended}", "Sites repaired"));
        if (struck > 0) all.Add(($"Enemy sites hit {struck}", "Enemy sites hit"));
        var warning = report.Events.Where(e => e.Kind == JumpEventKind.Warning).ToList();
        if (warning.Count > 0 && warning[0].Was != warning[warning.Count - 1].Became)
            all.Add(($"{warning[0].Was} → {warning[warning.Count - 1].Became}", "Warning level"));
        if (all.Count == 0 && !stopLit && marks.Count == 0) return all;
        double money = report.TreasuryAfter - report.TreasuryBefore;
        if (Math.Abs(money) >= 0.5) all.Add(($"{(money < 0 ? "−" : "+")}${Math.Abs(money):#,0}m", "Funds"));
        int was = (int)Math.Round(report.HomeBefore * 100), now = (int)Math.Round(report.HomeAfter * 100);
        if (was != now) all.Add(($"{was} → {now}%", c?.PlayAttacker == true ? "Will to fight" : "Support"));
        if (c != null && c.SitesOf(c.Human).Any())
            all.Add(($"Income {report.IncomeShareAfter * 100:0}%", $"INCOME AGAINST PEACE\nSTART  {report.IncomeShareBefore * 100:0}%\nEND  {report.IncomeShareAfter * 100:0}%"));
        return all;
    }

    /// <summary>Shows a change to standing orders.</summary>
    internal static void Refresh()
    {
        if (report != null) Redraw();
    }

    /// <summary>Draws the lamps, pins and wakes again.</summary>
    static void Redraw()
    {
        try
        {
            DrawLamps();
            DrawWakes();
            overlay?.Redraw();
        }
        catch (Exception e) { Entry.Log.LogError($"Jump display: {e}"); }
    }

    static void DrawLamps()
    {
        if (lamps == null) return;
        lamps.Children.Clear();
        var c = C;
        if (c == null || report == null) return;
        if (stopLit)
        {
            var (label, value) = StopLabel(c);
            lamps.Children.Add(Lamp(label, value, StopColour, SeeStop));
        }
        foreach (var m in marks)
        {
            var mark = m;
            lamps.Children.Add(Lamp(LabelOf(m.Kind), m.Name + (m.Count > 1 ? $"  ×{m.Count}" : ""), Orange, () => Toggle(mark)));
            if (m == open) lamps.Children.Add(OrderRow(c, m));
        }
        var routine = Routine();
        if (routine.Count > 0)
        {
            var row = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var (text, tip) in routine)
            {
                var t = Text(text, Light, 11);
                t.ToolTip = tip;
                t.Margin = new Thickness(0, 0, 10, 0);
                row.Children.Add(t);
            }
            lamps.Children.Add(new Border { Background = Brush(Dark), Padding = new Thickness(6, 3, 0, 3), Child = row });
        }
        lamps.Margin = new Thickness(0, 0, 0, lamps.Children.Count > 0 ? 3 : 0);
    }

    /// <summary>The red lamp or its pin clicked: the map goes to it, and the lamp goes out.</summary>
    static void SeeStop()
    {
        if (report != null && !double.IsNaN(report.StopX)) LookAt(report.StopX, report.StopY);
        if (AtSite) Shipyard.ShowSite(report.StopSite.Id);
        stopLit = false;
        Settle();
        Redraw();
    }

    /// <summary>An orange lamp or its pin clicked: the map goes to it and its order opens. Clicked again, the lamp goes
    /// out.</summary>
    static void Toggle(Mark m)
    {
        if (open == m)
        {
            open = null;
            marks.Remove(m);
            Settle();
        }
        else
        {
            open = m;
            LookAt(m.X, m.Y);
        }
        Redraw();
    }

    /// <summary>With every lamp out, the wakes go after a few seconds.</summary>
    static void Settle()
    {
        if (!stopLit && marks.Count == 0) wakesUntil = UnityEngine.Time.realtimeSinceStartup + WakeSeconds;
    }

    static void LookAt(double x, double y)
    {
        var map = Globals._mainGameViewModel?.Map?.DisplayMap;
        if (map != null && C != null) map.Center = At(x, y);
    }

    static Geo At(double x, double y)
    {
        var (lat, lon) = C.Theatre.LatLonOf(x, y);
        return new Geo(lat, lon);
    }

    /// <summary>The one order behind a lamp: the lowest the force fell to, against the limit, with buttons to change it.</summary>
    static FrameworkElement OrderRow(Campaign c, Mark m)
    {
        var u = ShipOf(c, m.Lead);
        bool sheeted = u != null && !u.Sunk && Sheeted(u);
        double limit = sheeted ? LimitOf(c, u.Standing, m.Kind) : m.Limit;
        double value = double.IsNaN(m.Value) ? 0 : Math.Clamp(m.Value, 0, 1);

        const float wide = 90;
        var bar = new Canvas { Width = wide, Height = 12, Margin = new Thickness(0, 4, 8, 4), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
        void Piece(double left, double width, float top, float height, Color colour)
        {
            var r = new Rectangle { Width = (float)Math.Max(1, width), Height = height, Fill = Brush(colour) };
            Canvas.SetLeft(r, (float)left);
            Canvas.SetTop(r, top);
            bar.Children.Add(r);
        }
        Piece(0, wide, 4, 5, Track);
        Piece(0, wide * value, 4, 5, value <= limit ? OrangeLine : Grey);
        Piece(Math.Clamp(wide * limit - 1, 0, wide - 2), 2, 0, 12, White);

        var line = new DockPanel();
        if (sheeted)
        {
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            DockPanel.SetDock(buttons, Dock.Right);
            Button Step(string text, double by)
            {
                var b = Plain(Text(text, Light, 13, true), Track, () => Change(c, m, by));
                b.Margin = new Thickness(0);
                return b;
            }
            buttons.Children.Add(Step("−", -0.05));
            var n = Text($"{limit * 100:0}%", White, 13, true);
            n.Width = 40;
            n.TextAlignment = TextAlignment.Center;
            buttons.Children.Add(n);
            buttons.Children.Add(Step("+", 0.05));
            line.Children.Add(buttons);
        }
        line.Children.Add(bar);
        var box = new StackPanel();
        box.Children.Add(Text($"Home: {LabelOf(m.Kind).ToLowerInvariant()}  {value * 100:0} / {limit * 100:0}%{(sheeted && !OwnLimit(c, u.Standing, m.Kind) ? "  ALL" : "")}", Light, 11));
        box.Children.Add(line);
        return new Border
        {
            Background = Brush(Dark), BorderBrush = Brush(OrangeLine), BorderThickness = new Thickness(1), Padding = new Thickness(6, 3, 6, 3),
            Margin = new Thickness(0, 0, 0, 2), Child = box,
        };
    }

    /// <summary>A limit's place in StandingMenu's list of them.</summary>
    static int Which(JumpEventKind k) => k == JumpEventKind.FuelLimit ? 0 : k == JumpEventKind.StrengthLimit ? 1 : 2;

    static double LimitOf(Campaign c, StandingOrders o, JumpEventKind k)
    {
        var (_, own, fleet) = StandingMenu.Limits(c, o)[Which(k)];
        return double.IsNaN(own) ? fleet : own;
    }

    static bool OwnLimit(Campaign c, StandingOrders o, JumpEventKind k) => !double.IsNaN(StandingMenu.Limits(c, o)[Which(k)].own);

    /// <summary>Moves a limit up or down: the force's own if it has one, or else the fleet's.</summary>
    static void Change(Campaign c, Mark m, double by)
    {
        var u = ShipOf(c, m.Lead);
        if (u == null || u.Sunk || !Sheeted(u)) return;
        if (!OwnLimit(c, u.Standing, m.Kind)) StandingMenu.StepFleet(Which(m.Kind), by);
        else if (StandingMenu.ForceOf(m.Lead) is StandingMenu.Force f)
            StandingMenu.Limit(f, Which(m.Kind), StandingMenu.Step(LimitOf(c, u.Standing, m.Kind), by));
    }

    // ---------- The wakes ----------

    static WakeLines lines;
    static MapOverlay overlay;

    /// <summary>The wakes as map lines, and a line from the player's nearest ship to the contact that ended the jump.</summary>
    sealed class WakeLines : MapRenderable
    {
        internal List<List<Geo>> Wakes = new();
        internal List<Geo> Contact;

        protected override void Render(MapRenderContext ctx)
        {
            var wake = ctx.Palette.Stroke(MapColor.Friendly, 2f, 0.6f);
            foreach (var line in Wakes) ctx.Polyline(100).Stroke(in wake).Pickable(false).Vertices(line);
            if (Contact == null) return;
            var to = ctx.Palette.Stroke(MapColor.Hostile, 1.5f);
            (to.DashLength, to.GapLength) = (6, 4);
            ctx.Polyline(100).Stroke(in to).Pickable(false).Vertices(Contact);
        }
    }

    static void DrawWakes()
    {
        if (C == null) return;
        lines ??= new WakeLines();
        overlay ??= new MapOverlay(lines, (map, panel) => FillPins(panel));
        lines.Wakes = !wakesShown ? new List<List<Geo>>()
            : wakes.Values.SelectMany(w => Once(w.Points)).Select(l => l.Select(p => At(p.x, p.y)).ToList()).ToList();
        lines.Contact = null;
        if (stopLit && Nearest() is (int ship, _, _))
        {
            var s = report.After[ship];
            lines.Contact = new List<Geo> { At(s.X, s.Y), At(report.StopX, report.StopY) };
        }
        lines.MarkDirty();
    }

    /// <summary>A wake as lines, with each stretch sailed more than once drawn once.</summary>
    static List<List<(double x, double y)>> Once(List<(double x, double y)> points)
    {
        var all = new List<List<(double x, double y)>>();
        // The step of the wake at which it was first in each square of the map.
        var first = new Dictionary<(int, int), int>();
        List<(double x, double y)> line = null;
        int step = 0;
        void End()
        {
            if (line != null && line.Count > 1) all.Add(line);
            line = null;
        }
        for (int i = 1; i < points.Count; i++)
        {
            var (a, b) = (points[i - 1], points[i]);
            int parts = (int)Math.Ceiling(Km(a, b) / (RepeatKm / 2));
            for (int k = 1; k <= parts; k++, step++)
            {
                (double x, double y) p = (a.x + (b.x - a.x) * k / parts, a.y + (b.y - a.y) * k / parts);
                (int x, int y) cell = ((int)Math.Floor(p.x / RepeatKm), (int)Math.Floor(p.y / RepeatKm));
                bool again = false;
                for (int dx = -1; dx <= 1 && !again; dx++)
                    for (int dy = -1; dy <= 1 && !again; dy++)
                        again = first.TryGetValue((cell.x + dx, cell.y + dy), out int at) && step - at > 8;
                if (!first.ContainsKey(cell)) first[cell] = step;
                if (again) { End(); continue; }
                line ??= new List<(double, double)> { (a.x + (b.x - a.x) * (k - 1) / parts, a.y + (b.y - a.y) * (k - 1) / parts) };
                line.Add(p);
            }
        }
        End();
        return all;
    }

    // ---------- The pins ----------

    static void Put(MapControl.MapPanel panel, FrameworkElement e, double x, double y, VerticalAlignment v)
    {
        e.HorizontalAlignment = HorizontalAlignment.Center;
        e.VerticalAlignment = v;
        MapControl.MapPanel.SetPosition(e, At(x, y));
        panel.Children.Add(e);
    }

    static void FillPins(MapControl.MapPanel panel)
    {
        if (C == null) return;
        if (wakesShown)
            foreach (var w in wakes.Values.Where(w => w.Points.Count > 1))
                Put(panel, new Ellipse { Width = 16, Height = 16, Stroke = Brush(Blue), StrokeThickness = 1.5f, StrokeDashArray = "2 2", IsHitTestVisible = false },
                    w.Points[0].x, w.Points[0].y, VerticalAlignment.Center);
        if (stopLit && report != null && !double.IsNaN(report.StopX))
        {
            string text = AtSite ? SitePin(C) : Nearest() is (_, double bearing, double nm) ? $"{bearing:000}°  {nm:0} nm" : StopLabel(C).label;
            Put(panel, Plain(Text(text, White, 12, true), StopColour, SeeStop), report.StopX, report.StopY, VerticalAlignment.Bottom);
        }
        foreach (var m in marks)
        {
            var mark = m;
            string text = $"{LabelOf(m.Kind)} {m.Value * 100:0} / {m.Limit * 100:0}" + (m.Count > 1 ? $"  ×{m.Count}" : "");
            Put(panel, Plain(Text(text, White, 11), Orange, () => Toggle(mark)), m.X, m.Y, VerticalAlignment.Bottom);
        }
    }

    /// <summary>Every second of the campaign mission: keeps the wakes and pins on the maps the game has open.</summary>
    internal static void Tick()
    {
        if (report == null) return;
        try
        {
            if (wakesShown && UnityEngine.Time.realtimeSinceStartup > wakesUntil)
            {
                wakesShown = false;
                Redraw();
            }
            overlay?.Tick();
        }
        catch (Exception e) { Entry.Log.LogWarning($"Jump display: {e.Message}"); }
    }

    /// <summary>Forgets everything when the mission closes.</summary>
    internal static void Drop()
    {
        overlay?.Drop();
        wakes.Clear();
        marks.Clear();
        forces = new List<Force>();
        (report, open, lamps, lines, overlay) = (null, null, null, null, null);
        stopLit = wakesShown = false;
    }
}
