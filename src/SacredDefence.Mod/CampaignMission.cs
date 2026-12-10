using System;
using System.IO;
using HarmonyLib;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Tells when the mission starting is the campaign mission, or a game save of it: see CampaignSaves. Its time runs at the
/// game's own speeds, up to the limit in config.ini, as every mission's does. The time panel's jump buttons move it on
/// further: see JumpButtons.
/// </summary>
[HarmonyPatch(typeof(GameTime), nameof(GameTime.OnStart))]
static class CampaignMission
{
    /// <summary>Whether the mission running now is the campaign mission.</summary>
    internal static bool InCampaign;

    static void Prefix(bool isDynamicCampaign)
    {
        try
        {
            string path = Globals.currentMissionFilePath;
            InCampaign = !isDynamicCampaign && path != null
                         && (Path.GetFileName(path) == BattleMission.CampaignFile || CampaignSaves.Resume(path));
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Campaign mission: {e}");
        }
    }
}
