using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MapControl;
using SeaPower;
using SeaPower.LiveMap;
using SeapowerUI;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// A light tint over each side's land and 12 nm territorial sea on the 2D map, from Territory in the rules:
/// <list type="bullet">
/// <item>The human's side, defender or attacker, is in the map's friendly colour and the computer's in its hostile colour,
/// so the tint follows the map's day and night themes as unit markers do. Sea is tinted more lightly than land.</item>
/// <item>The tint is drawn as the game draws its play area: below every other drawing, and never picked by a click.</item>
/// <item>It is one entry, "Territory", in the map's own Map Features menu, beside the play area. It is on whenever a
/// campaign's mission loads, as the game's own map features are, and the entry is taken away when the mission ends.</item>
/// </list>
/// </summary>
sealed class TerritoryTint : MapRenderable
{
    const string FeatureName = "SACRED_DEFENCE_TERRITORY";
    const string FeatureLabel = "Territory";
    /// <summary>The geometry layer: below the play area's 64 and the game's other drawings at 128.</summary>
    const byte Layer = 32;
    /// <summary>How strongly land and sea are tinted, from 0 to 1. Design choices, to keep the map beneath readable.</summary>
    const float LandOpacity = 0.16f, SeaOpacity = 0.08f;

    static TerritoryTint shown;
    static MapFeature feature;
    static readonly List<MapSourceSet> addedTo = new();

    readonly List<(Waters waters, List<GeoPosition> corners)> shapes;
    /// <summary>Whether the human plays the defender, whose land and sea are then the friendly ones.</summary>
    readonly bool humanDefends;

    TerritoryTint(List<(Waters, List<GeoPosition>)> shapes, bool humanDefends) => (this.shapes, this.humanDefends) = (shapes, humanDefends);

    /// <summary>Each second of a campaign's mission: puts the tint on the map once the map is there.</summary>
    internal static void Tick(Campaign c)
    {
        var view = Globals._mainGameViewModel;
        var maps = new[] { view?.Map, view?.SecondMap }.Where(m => m?.Overlay != null).Select(m => m.Sources).ToList();
        if (maps.Count == 0) return;
        if (shown == null)
        {
            var t = c.Theatre;
            var made = Territory.Shapes(t.Place)
                .Select(s => (s.Waters, s.Corners.Select(p => t.LatLonOf(p.x, p.y)).Select(p => new GeoPosition(p.lat, p.lon)).ToList()))
                .ToList();
            if (made.Count == 0) return;
            shown = new TerritoryTint(made, !c.PlayAttacker);
            AddFeature();
            Entry.Log.LogInfo($"Territory: {made.Count} shapes, {made.Sum(s => s.Item2.Count)} corners.");
        }
        foreach (var sources in maps.Where(s => !addedTo.Contains(s)))
        {
            sources.Add(shown);
            addedTo.Add(sources);
        }
    }

    /// <summary>At the end of a mission: takes the tint off the map and its entry out of the menu.</summary>
    internal static void Drop()
    {
        if (shown != null)
            foreach (var sources in addedTo) sources.Remove(shown);
        addedTo.Clear();
        shown = null;
        Unfeature(feature);
        feature = null;
    }

    static void AddFeature() => feature = Feature(FeatureName, FeatureLabel, "Territory");

    /// <summary>Adds an entry to the game's Map Features menu, or finds it if it is there, and returns it, or null if it
    /// cannot. The game makes its features itself, so the entry is made through the same constructor, and given its label
    /// in place of one from the game's language files.</summary>
    internal static MapFeature Feature(string name, string label, string logAs)
    {
        try
        {
            var state = MapDisplayState.Tactical;
            var found = state.Features.All.FirstOrDefault(f => f.Name == name);
            if (found != null) return found;
            found = (MapFeature)Activator.CreateInstance(typeof(MapFeature), BindingFlags.Instance | BindingFlags.NonPublic, null,
                new object[] { state, name, true }, null);
            typeof(MapFeature).GetField("<DisplayName>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(found, label);
            state.Features.All.Add(found);
            return found;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"{logAs}: could not add the map feature, so it cannot be turned off: {e.Message}");
            return null;
        }
    }

    /// <summary>Takes an entry out of the game's Map Features menu.</summary>
    internal static void Unfeature(MapFeature f)
    {
        if (f != null) MapDisplayState.Tactical.Features.All.Remove(f);
    }

    protected override void Render(MapRenderContext ctx)
    {
        bool visible = feature?.Enabled ?? true;
        var palette = ctx.Palette;
        var none = palette.Stroke(MapColor.None, 0f);
        foreach (var (waters, corners) in shapes)
        {
            bool defenders = waters == Waters.DefenderLand || waters == Waters.DefenderSea;
            bool own = defenders == humanDefends;
            bool land = waters == Waters.DefenderLand || waters == Waters.AttackerLand;
            var fill = palette.Fill(own ? MapColor.Friendly : MapColor.Hostile);
            float opacity = land ? LandOpacity : SeaOpacity;
            fill.A *= opacity;
            fill.NightA *= opacity;
            ctx.Polygon(Layer).Stroke(in none).Fill(in fill).Pickable(false).Visible(visible).Vertices(corners);
        }
    }
}
