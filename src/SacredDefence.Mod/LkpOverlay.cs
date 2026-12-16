using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using Noesis;
using SeaPower;
using SeaPower.LiveMap;
using Geo = SeaPower.GeoPosition;

namespace SacredDefence.Mod;

/// <summary>
/// Chart-table grease-pencil Last Known Position (LKP) datum pins for recent campaign-rules contacts that Sea Power's
/// native PlottingTable does not currently display (e.g. contacts discovered during a time jump or whose stale
/// PlottingTable track was pruned).
/// <list type="bullet">
/// <item>Capped at 2 hours for submarines and 3 hours for surface ships.</item>
/// <item>Suppressed automatically whenever Sea Power already holds a live or dormant PlottingTable track for the unit,
/// avoiding overlapping double symbols.</item>
/// <item>Draws only a compact pin + age tag by default; the expanding uncertainty circle appears only on hover or click.</item>
/// </list>
/// </summary>
static class LkpOverlay
{
    const int SurfaceMaxMinutes = 180;
    const int SubMaxMinutes = 120;
    const int AirThreatMaxMinutes = 20;
    const double SurfaceAssumedKnots = 18.0, SubAssumedKnots = 8.0;
    const double SurfaceMaxRadiusNm = 40.0, SubMaxRadiusNm = 15.0;
    const double KmPerNm = 1.852;

    static readonly Color PinBg = Color.FromRgb(0x3a, 0x22, 0x22);
    static readonly Color PinBorder = Color.FromRgb(0xc8, 0x5a, 0x4b);
    static readonly Color AirBg = Color.FromRgb(0x52, 0x24, 0x1e);
    static readonly Color White = Color.FromRgb(0xf0, 0xf0, 0xf0);

    sealed class Datum
    {
        public int UnitId;
        public bool IsSub;
        public double X, Y;
        public int AgeMinutes;
        public double RadiusNm;
        public string Label;
    }

    sealed class LkpLines : MapRenderable
    {
        public List<Geo> Ring;

        protected override void Render(MapRenderContext ctx)
        {
            if (Ring == null || Ring.Count < 3) return;
            var stroke = ctx.Palette.Stroke(MapColor.Hostile, 1.5f, 0.75f);
            (stroke.DashLength, stroke.GapLength) = (6, 4);
            ctx.Polyline(100).Stroke(in stroke).Pickable(false).Vertices(Ring);
        }
    }

    static MapOverlay overlay;
    static LkpLines lines;
    static List<Datum> datums = new();
    static int hoveredId = -1, selectedId = -1;
    static double airX = double.NaN, airY = double.NaN;
    static int airStartWarMinute = -1;
    static string lastSignature = "";
    static float nextRefresh;

    static Campaign C => Session.Commands?.Campaign;

    /// <summary>Called after a time jump completes to immediately refresh LKP pins and record any AirContact stop.</summary>
    internal static void OnJump(Campaign c)
    {
        if (c == null) return;
        if (c.LastJump is { Stop: JumpStop.AirContact } rep && !double.IsNaN(rep.StopX))
        {
            (airX, airY) = (rep.StopX, rep.StopY);
            airStartWarMinute = c.WarMinute;
        }
        lastSignature = "";
        Refresh(c);
    }

    /// <summary>Called once a second while the campaign mission runs.</summary>
    internal static void Tick(Campaign c)
    {
        if (c == null) return;
        try
        {
            if (c.Phase != Phase.War)
            {
                if (datums.Count > 0 || !double.IsNaN(airX)) Clear();
                return;
            }
            if (UnityEngine.Time.realtimeSinceStartup >= nextRefresh)
            {
                nextRefresh = UnityEngine.Time.realtimeSinceStartup + 3f;
                Refresh(c);
            }
            overlay?.Tick();
        }
        catch (Exception e) { Entry.Log.LogWarning($"LKP overlay: {e.Message}"); }
    }

    static void Refresh(Campaign c)
    {
        if (c == null || c.Phase != Phase.War) { Clear(); return; }
        if (!double.IsNaN(airX) && c.WarMinute - airStartWarMinute > AirThreatMaxMinutes)
            (airX, airY) = (double.NaN, double.NaN);

        // Map live enemy campaign unit ids to their Sea Power ObjectBase so we can suppress pins already on PlottingTable.
        var enemyObjs = new Dictionary<int, ObjectBase>();
        foreach (var (id, side, o) in BattleWatcher.LiveUnits())
            if (side == 2) enemyObjs[id] = o;
        var table = Globals._playerTaskforce?.PlottingTable?.LocalVehicles;

        var next = new List<Datum>();
        foreach (var ct in c.ContactsOf(c.Human))
        {
            var u = ct.Unit;
            if (u == null || u.Sunk || !(u.Item.IsSurface || u.Item.IsSubmarine)) continue;
            bool isSub = u.Item.IsSubmarine;
            int age = Math.Max(0, c.WarMinute - ct.Minute);
            if (age > (isSub ? SubMaxMinutes : SurfaceMaxMinutes)) continue;
            // Suppress LKP pin if Sea Power already holds ANY (live or dormant) PlottingTable track for this unit.
            if (table != null && enemyObjs.TryGetValue(u.Id, out var obj) && table.ContainsKey(obj)) continue;

            double radiusNm = Math.Clamp((age / 60.0) * (isSub ? SubAssumedKnots : SurfaceAssumedKnots), 2.0, isSub ? SubMaxRadiusNm : SurfaceMaxRadiusNm);
            string ageTag = age < 1 ? "NOW" : age < 60 ? $"{age}m" : $"{age / 60}h{(age % 60 > 0 ? $" {age % 60}m" : "")}";
            next.Add(new Datum
            {
                UnitId = u.Id,
                IsSub = isSub,
                X = ct.X,
                Y = ct.Y,
                AgeMinutes = age,
                RadiusNm = radiusNm,
                Label = $"{(isSub ? "SUB" : "SURF")} · {ageTag}",
            });
        }

        string sig = string.Join("|", next.Select(d => $"{d.UnitId}:{d.X:0.#}:{d.Y:0.#}:{d.Label}"))
            + (double.IsNaN(airX) ? "" : $"|AIR:{airX:0.#}:{airY:0.#}");
        if (sig == lastSignature) return;
        lastSignature = sig;
        datums = next;
        if (selectedId >= 0 && datums.All(d => d.UnitId != selectedId)) selectedId = -1;
        if (hoveredId >= 0 && datums.All(d => d.UnitId != hoveredId)) hoveredId = -1;

        if (datums.Count == 0 && double.IsNaN(airX))
        {
            if (lines != null) { lines.Ring = null; lines.MarkDirty(); }
            overlay?.Redraw();
            return;
        }
        lines ??= new LkpLines();
        overlay ??= new MapOverlay(lines, (map, panel) => FillPins(panel));
        UpdateRing();
        overlay.Redraw();
    }

    static void UpdateRing()
    {
        if (lines == null) return;
        int activeId = hoveredId >= 0 ? hoveredId : selectedId;
        var d = activeId >= 0 ? datums.FirstOrDefault(x => x.UnitId == activeId) : null;
        if (d == null || C == null)
        {
            lines.Ring = null;
            lines.MarkDirty();
            return;
        }
        var pts = new List<Geo>();
        double km = d.RadiusNm * KmPerNm;
        for (int i = 0; i <= 32; i++)
        {
            double ang = 2.0 * Math.PI * i / 32.0;
            pts.Add(At(d.X + km * Math.Cos(ang), d.Y + km * Math.Sin(ang)));
        }
        lines.Ring = pts;
        lines.MarkDirty();
    }

    static void FillPins(MapControl.MapPanel panel)
    {
        if (C == null) return;
        foreach (var d in datums)
        {
            var datum = d;
            var btn = MakePin(datum.Label, PinBg, PinBorder, () =>
            {
                selectedId = selectedId == datum.UnitId ? -1 : datum.UnitId;
                LookAt(datum.X, datum.Y);
                UpdateRing();
            });
            btn.ToolTip = $"Last known position ({(datum.IsSub ? "Submarine" : "Surface")}), ~{datum.AgeMinutes}m old.\nMax uncertainty radius: ~{datum.RadiusNm:0} nm. Click to center & pin ring.";
            btn.MouseEnter += (s, e) => { hoveredId = datum.UnitId; UpdateRing(); };
            btn.MouseLeave += (s, e) => { if (hoveredId == datum.UnitId) { hoveredId = -1; UpdateRing(); } };
            Put(panel, btn, datum.X, datum.Y);
        }
        if (!double.IsNaN(airX))
        {
            var btn = MakePin("AIR THREAT", AirBg, PinBorder, () =>
            {
                LookAt(airX, airY);
                (airX, airY) = (double.NaN, double.NaN);
                lastSignature = "";
                Refresh(C);
            });
            btn.ToolTip = "Jump stopped for inbound air contact near this location. Click to center & dismiss.";
            Put(panel, btn, airX, airY);
        }
    }

    static Button MakePin(string text, Color bg, Color border, Action onClick)
    {
        var b = new Button
        {
            Focusable = false,
            Content = new TextBlock
            {
                Text = text,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(White),
            },
            Background = new SolidColorBrush(bg),
            BorderBrush = new SolidColorBrush(border),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(5, 2, 5, 2),
        };
        b.Click += (s, e) => { try { onClick(); } catch { } };
        return b;
    }

    static void Put(MapControl.MapPanel panel, FrameworkElement e, double x, double y)
    {
        e.HorizontalAlignment = HorizontalAlignment.Center;
        e.VerticalAlignment = VerticalAlignment.Center;
        MapControl.MapPanel.SetPosition(e, At(x, y));
        panel.Children.Add(e);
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

    static void Clear()
    {
        datums.Clear();
        hoveredId = selectedId = -1;
        (airX, airY) = (double.NaN, double.NaN);
        lastSignature = "";
        if (lines != null) { lines.Ring = null; lines.MarkDirty(); }
        overlay?.Redraw();
    }

    internal static void Drop()
    {
        overlay?.Drop();
        overlay = null;
        lines = null;
        datums.Clear();
        hoveredId = selectedId = -1;
        (airX, airY) = (double.NaN, double.NaN);
        airStartWarMinute = -1;
        lastSignature = "";
    }
}
