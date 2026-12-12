using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using Noesis;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// Things the mod adds to every map open in the Tactical View: lines drawn in the map, and pins in a panel over it, placed
/// by latitude and longitude. A click on a pin is the pin's, and any other is the map's.
/// </summary>
sealed class MapOverlay
{
    readonly Action<MapBase, MapControl.MapPanel> fill;
    readonly MapRenderable lines;
    readonly List<MapSourceSet> linesOn = new();
    readonly Dictionary<MapBase, MapControl.MapPanel> panels = new();

    internal MapOverlay(MapRenderable lines, Action<MapBase, MapControl.MapPanel> fill) => (this.lines, this.fill) = (lines, fill);

    /// <summary>Every second: keeps the lines and pins on the maps the game has open.</summary>
    internal void Tick()
    {
        var view = Globals._mainGameViewModel;
        foreach (var map in new[] { view?.Map, view?.SecondMap }.Where(m => m?.Overlay != null))
            if (!linesOn.Contains(map.Sources))
            {
                map.Sources.Add(lines);
                linesOn.Add(map.Sources);
            }
        if (MainGameView.Instance == null) return;
        var found = Maps();
        foreach (var gone in panels.Keys.Where(m => !found.Contains(m)).ToList()) Unpin(gone);
        foreach (var map in found.Where(m => !panels.ContainsKey(m)))
        {
            if (!(VisualTreeHelper.GetParent(map) is Grid grid)) continue;
            var panel = new MapControl.MapPanel { ClipToBounds = true, ParentMap = map };
            grid.Children.Add(panel);
            panels[map] = panel;
            fill(map, panel);
        }
    }

    /// <summary>The maps open in the Tactical View.</summary>
    internal static List<MapBase> Maps()
    {
        var view = Globals._mainGameViewModel;
        var found = new List<MapBase>();
        if (MainGameView.Instance != null) Find(MainGameView.Instance, found);
        found.RemoveAll(m => m.DataContext is not MapViewModel model || model != view?.Map?.DisplayMap && model != view?.SecondMap?.DisplayMap);
        return found;
    }

    /// <summary>Draws the lines and makes the pins again.</summary>
    internal void Redraw()
    {
        lines.MarkDirty();
        foreach (var p in panels)
        {
            p.Value.Children.Clear();
            fill(p.Key, p.Value);
        }
    }

    /// <summary>Takes everything off the maps.</summary>
    internal void Drop()
    {
        try
        {
            foreach (var sources in linesOn) sources.Remove(lines);
            foreach (var map in panels.Keys.ToList()) Unpin(map);
        }
        catch (Exception e) { Entry.Log.LogWarning($"Map overlay: {e.Message}"); }
        linesOn.Clear();
        panels.Clear();
    }

    void Unpin(MapBase map)
    {
        var panel = panels[map];
        panels.Remove(map);
        panel.Children.Clear();
        panel.ParentMap = null;
        if (panel.Parent is Grid grid) grid.Children.Remove(panel);
    }

    static void Find(Visual root, List<MapBase> found)
    {
        if (root is MapBase map) { found.Add(map); return; }
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
            if (VisualTreeHelper.GetChild(root, i) is Visual child) Find(child, found);
    }
}
