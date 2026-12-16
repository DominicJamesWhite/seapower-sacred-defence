using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using SeaPower;
using SeapowerUI.ViewModels;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Minefields on the game's map, drawn with the game's own polygon drawings:
/// <list type="bullet">
/// <item>The player's fields are blue. The enemy's are red once known: once one of its mines is hit or its field swept.</item>
/// <item>MARK FIELD hands the player the game's polygon tool. The finished shape becomes a field, and the chosen
/// minelayer is given to it.</item>
/// <item>A ship the rules say hits a mine meets the game's own sea mine, set off at its side, so the game does the
/// damage.</item>
/// </list>
/// </summary>
static class Minefields
{
    /// <summary>The drawing of each field shown, by side and field number.</summary>
    static readonly Dictionary<(bool human, int id), PolygonDrawing> drawn = new();
    /// <summary>Separate green Q-route corridor overlay across a swept enemy field (keeps the field itself red).</summary>
    static readonly Dictionary<int, PolygonDrawing> qRoutes = new();

    /// <summary>The polygon tool handed to the player, and the minelayer that will lay the field it makes.</summary>
    static PolygonInteractionState marking;
    static int markingFor = -1;

    static MainGameViewModel View => Globals._mainGameViewModel;
    static MapDrawingLayer Layer => View?.Map?.DrawingLayer ?? View?.Drawings;

    /// <summary>Hands the player the game's polygon tool to mark a field for a minelayer.</summary>
    internal static void Mark(int unitId)
    {
        var layer = Layer;
        if (View?.StateManager == null || layer == null) return;
        marking = new PolygonInteractionState(View.StateManager, layer);
        markingFor = unitId;
        View.StateManager.PushSingleState(marking);
    }

    internal static void Tick(Campaign c, BattlePlan plan)
    {
        try
        {
            Finish(c, plan);
            Draw(c, plan);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Minefields: {e.Message}");
        }
    }

    /// <summary>Once the polygon tool closes, a closed shape becomes a field. A shape the player gave up on is ignored.</summary>
    static void Finish(Campaign c, BattlePlan plan)
    {
        if (marking == null || View.StateManager.CurrentState.Value == marking) return;
        var shape = marking.Polygon;
        int unit = markingFor;
        marking = null;
        markingFor = -1;
        if (shape == null || !Layer.Graphics.Contains(shape)) return;
        shape.Update();
        if (shape.Locations.Count < 3) { Layer.Graphics.Remove(shape); return; }
        var before = Campaign.FieldsOf(c.Human).Select(f => f.Id).ToHashSet();
        var said = Session.Answer("minefield " + (unit >= 0 ? unit.ToString() : "-") + " " + string.Join(" ",
            shape.Locations.Select(p => FormattableString.Invariant($"{p._latitude:0.#####}:{p._longitude:0.#####}"))));
        var made = Campaign.FieldsOf(c.Human).FirstOrDefault(f => !before.Contains(f.Id));
        if (made == null)
        {
            Layer.Graphics.Remove(shape);
            Shipyard.Say(said.LastOrDefault() ?? "");
            return;
        }
        shape.ColorPreset = DrawingColorPreset.Blue;
        drawn[(true, made.Id)] = shape;
        Shipyard.Say(said.LastOrDefault() ?? "");
    }

    /// <summary>Draws each field that should be seen, and takes away drawings of fields that are gone.</summary>
    static void Draw(Campaign c, BattlePlan plan)
    {
        var layer = Layer;
        if (layer == null) return;
        var shown = Campaign.FieldsOf(c.Human).Select(f => (key: (true, f.Id), f))
            .Concat(Campaign.FieldsOf(c.Computer).Where(f => f.Known).Select(f => (key: (false, f.Id), f)))
            .Where(s => s.f.Corners.Count >= 3).ToList();
        foreach (var key in drawn.Keys.Except(shown.Select(s => s.key)).ToList())
        {
            layer.Graphics.Remove(drawn[key]);
            drawn.Remove(key);
        }
        foreach (var id in qRoutes.Keys.Where(id => !shown.Any(s => !s.key.Item1 && s.f.Id == id && s.f.LaneMines <= 1.0 && s.f.Mines > 0)).ToList())
        {
            layer.Graphics.Remove(qRoutes[id]);
            qRoutes.Remove(id);
        }
        foreach (var (key, f) in shown)
        {
            if (!drawn.TryGetValue(key, out var d) || !layer.Graphics.Contains(d))
            {
                var corners = f.Corners.Select(p => plan.LatLonOf(p.x, p.y)).Select(p => new GeoPosition(p.lat, p.lon)).ToList();
                // A save keeps the map's drawings, so a field drawn before is found again rather than drawn twice.
                d = layer.Graphics.OfType<PolygonDrawing>().FirstOrDefault(g => Same(g.Locations, corners));
                if (d == null)
                {
                    d = new PolygonDrawing { Locations = corners };
                    layer.Graphics.Add(d);
                }
                d.ColorPreset = key.Item1 ? DrawingColorPreset.Blue : DrawingColorPreset.Red;
                drawn[key] = d;
            }
            // Keep enemy minefields red and draw a distinct green Q-route strip through the centre once swept.
            if (!key.Item1 && f.LaneMines <= 1.0 && f.Mines > 0 && !qRoutes.ContainsKey(f.Id))
            {
                double cx = f.Corners.Average(p => p.x), cy = f.Corners.Average(p => p.y);
                double dx = f.Corners.Max(p => p.x) - f.Corners.Min(p => p.x);
                double dy = f.Corners.Max(p => p.y) - f.Corners.Min(p => p.y);
                double halfLen = Math.Max(1.0, Math.Max(dx, dy) * 0.45);
                double halfW = 0.45; // ~0.9 km swept Q-route width
                bool horiz = dx >= dy;
                var strip = horiz
                    ? new[] { (cx - halfLen, cy - halfW), (cx + halfLen, cy - halfW), (cx + halfLen, cy + halfW), (cx - halfLen, cy + halfW) }
                    : new[] { (cx - halfW, cy - halfLen), (cx + halfW, cy - halfLen), (cx + halfW, cy + halfLen), (cx - halfW, cy + halfLen) };
                var qd = new PolygonDrawing
                {
                    Locations = strip.Select(p => plan.LatLonOf(p.Item1, p.Item2)).Select(p => new GeoPosition(p.lat, p.lon)).ToList(),
                    ColorPreset = DrawingColorPreset.Green,
                };
                layer.Graphics.Add(qd);
                qRoutes[f.Id] = qd;
            }
        }
    }

    static bool Same(List<GeoPosition> a, List<GeoPosition> b) =>
        a.Count == b.Count && a.Zip(b, (p, q) => Math.Abs(p._latitude - q._latitude) < 1e-3 && Math.Abs(p._longitude - q._longitude) < 1e-3).All(x => x);

    /// <summary>Sets off the game's sea mine at the side of a ship.</summary>
    internal static void Explode(ObjectBase ship)
    {
        try
        {
            var objects = Singleton<ObjectsManager>.Instance;
            var centre = Singleton<SceneCreator>.Instance.GeoCenterPosition;
            var at = ship._geoPosition;
            var mine = objects.createShip("Variant1", "default", "sea_mine", objects._listOfAllObjects.Count + 1, centre, at, 0, Vector3.zero, Globals._neutralTaskforce);
            if (mine is not Vessel v) return;
            v.transform.position = ship.transform.position;
            v._geoPosition = at;
            v.ExplodeMine();
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not set off a mine at {ship?.name}: {e.Message}");
        }
    }

    /// <summary>Forgets the drawings and any marking under way, as the mission ends.</summary>
    internal static void Drop()
    {
        drawn.Clear();
        qRoutes.Clear();
        marking = null;
        markingFor = -1;
    }
}
