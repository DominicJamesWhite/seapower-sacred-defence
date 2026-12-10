using System;
using System.IO;
using HarmonyLib;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// The campaign mission runs up to x3000, as the game's own dynamic campaign does. The game reads its tactical limit from
/// config.ini, x100 by default, unless it is starting the dynamic campaign. This starts the campaign mission the same way.
/// Every other mission keeps the config.ini limit.
/// </summary>
[HarmonyPatch(typeof(GameTime), nameof(GameTime.OnStart))]
static class TimeLimit
{
    static void Prefix(ref bool isDynamicCampaign)
    {
        try
        {
            string path = Globals.currentMissionFilePath;
            if (!isDynamicCampaign && path != null && Path.GetFileName(path) == BattleMission.CampaignFile) isDynamicCampaign = true;
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Time limit: {e}");
        }
    }
}
