using System;
using System.IO;
using HarmonyLib;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Game saves of the campaign mission. The game writes the mission's whole state, and has no place for a mod's own. So
/// each save of the campaign mission gets a copy of the campaign beside it, with ".sacred" after its name. Loading that
/// save takes the campaign back from the copy, so the two match. See CampaignMission, which starts the load.
/// </summary>
[HarmonyPatch(typeof(SaveLoadManager), nameof(SaveLoadManager.SaveGame))]
static class CampaignSaves
{
    internal static string CopyOf(string save) => save + ".sacred";

    static void Prefix()
    {
        if (!CampaignMission.InCampaign) return;
        try { BattleWatcher.BeforeSave(); }
        catch (Exception e) { Entry.Log.LogWarning($"Units' weapon settings were not given back before the save: {e.Message}"); }
    }

    static void Postfix(string __result)
    {
        if (!CampaignMission.InCampaign) return;
        try { BattleWatcher.AfterSave(); }
        catch (Exception e) { Entry.Log.LogWarning($"Fire was not held again after the save: {e.Message}"); }
        if (string.IsNullOrEmpty(__result)) return;
        try { Session.CopyTo(CopyOf(__result)); }
        catch (Exception e) { Entry.Log.LogError($"The campaign was not copied beside the game save: {e.Message}"); }
    }

    /// <summary>A game save with a copy of the campaign beside it, as it starts to load: the campaign is taken from the copy,
    /// and the watcher follows the mission again.</summary>
    internal static bool Resume(string path)
    {
        if (path == null || !File.Exists(CopyOf(path))) return false;
        try
        {
            Session.RestoreFrom(CopyOf(path));
            BattleWatcher.Resume(BattleMission.CampaignPlan(Session.Commands.Campaign, out _));
            Entry.Log.LogInfo($"Campaign taken from {CopyOf(path)}.");
            return true;
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"The campaign beside this save could not be loaded: {e}");
            return false;
        }
    }
}
