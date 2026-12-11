using System;
using System.Collections.Generic;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// The game's own pictures for a unit, as its Task Force builder shows them: the side-profile silhouette from ui/profiles,
/// found as the game's profile converter finds it, and the nation's flag from the game's flag table. Also opens the game's
/// own unit reference window, as the builder's Unit Reference button does.
/// </summary>
static class Art
{
    static readonly Dictionary<string, TextureSource> profiles = new();

    /// <summary>The game's suppliers, by the mod's names, as the game's flag table names them.</summary>
    static readonly Dictionary<string, string> Nations = new()
    {
        ["USA"] = "USA", ["UK"] = "UK", ["France"] = "France", ["West Germany"] = "Germany", ["Israel"] = "Israel",
        ["USSR"] = "Soviet", ["China"] = "China", ["Japan"] = "Japan",
        ["Norway"] = "Norway", ["Spain"] = "Spain",
    };

    /// <summary>A unit type's silhouette, or null if the game has none.</summary>
    internal static TextureSource Profile(string iniRef)
    {
        if (string.IsNullOrEmpty(iniRef)) return null;
        string key = iniRef.ToLowerInvariant().Replace("/", "_");
        if (profiles.TryGetValue(key, out var found)) return found;
        TextureSource art = null;
        try
        {
            var names = new List<string> { key };
            foreach (var source in IniHandler.GetCopySources(key)) names.Add(source);
            foreach (var name in names)
            {
                art = Singleton<ResourceLoader>.Instance.getNoesisTextureSourceResource($"ui/profiles/{name}.png", suppressError: true, preMultipliedAlpha: true);
                if (art != null) break;
            }
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"No silhouette for {iniRef}: {e.Message}");
        }
        profiles[key] = art;
        return art;
    }

    /// <summary>A supplier's flag, or the game's unknown flag.</summary>
    internal static TextureSource Flag(string supplier)
    {
        try
        {
            return Utils.GetFlagForNation(Nations.TryGetValue(supplier ?? "", out var n) ? n : "Unknown");
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"No flag for {supplier}: {e.Message}");
            return null;
        }
    }

    /// <summary>Opens the game's unit reference window for a type in a mission, with its browsing tree.</summary>
    internal static void OpenReference(string iniRef)
    {
        if (string.IsNullOrEmpty(iniRef) || MainGameView.Instance == null) return;
        try
        {
            var model = new SeapowerUI.ViewModels.ObjectInformationViewModel(MainGameView.Instance, iniRef, 0, true, null);
            WindowHostCommands.OpenWindowCommand.Execute(model, MainGameView.Instance);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"The game's reference for {iniRef} did not open: {e.Message}");
        }
    }
}
