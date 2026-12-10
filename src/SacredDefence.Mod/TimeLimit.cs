using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// How fast the campaign mission's time can run: up to x5000, the game's top step, in peace, and up to x3000 in war, as the
/// game's own dynamic campaign allows. Every other mission keeps the limit in config.ini, x100 by default.
/// <list type="bullet">
/// <item>The game sets its limit as a mission starts. It skips config.ini when it starts the dynamic campaign, and this
/// starts the campaign mission the same way.</item>
/// <item>A game save of the campaign mission counts as the campaign mission: see CampaignSaves.</item>
/// <item>The game's speed buttons stop one step below the limit's step. In peace the limit is set past the last step, so
/// the buttons reach x5000.</item>
/// </list>
/// </summary>
[HarmonyPatch(typeof(GameTime), nameof(GameTime.OnStart))]
static class TimeLimit
{
    const float PeaceLimit = 5000f, WarLimit = 3000f;

    /// <summary>Whether the mission running now is the campaign mission.</summary>
    internal static bool InCampaign;

    static readonly AccessTools.FieldRef<float> Max = AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(GameTime), "_maxTimeCompression"));
    static readonly AccessTools.FieldRef<int> MaxIndex = AccessTools.StaticFieldRefAccess<int>(AccessTools.Field(typeof(GameTime), "_maxTimeCompressionIndex"));
    static readonly AccessTools.FieldRef<int> Current = AccessTools.StaticFieldRefAccess<int>(AccessTools.Field(typeof(GameTime), "_currentTimeScaleIndex"));
    static readonly AccessTools.FieldRef<List<float>> Steps = AccessTools.StaticFieldRefAccess<List<float>>(AccessTools.Field(typeof(GameTime), "_timeScaleValues"));

    static void Prefix(ref bool isDynamicCampaign)
    {
        try
        {
            string path = Globals.currentMissionFilePath;
            InCampaign = !isDynamicCampaign && path != null
                         && (Path.GetFileName(path) == BattleMission.CampaignFile || CampaignSaves.Resume(path));
            if (InCampaign) isDynamicCampaign = true;
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Time limit: {e}");
        }
    }

    static void Postfix()
    {
        if (!InCampaign) return;
        try { Apply(Session.Commands?.Campaign?.Phase == Phase.Peace); }
        catch (Exception e) { Entry.Log.LogError($"Time limit: {e}"); }
    }

    /// <summary>Sets the limit for peace or for war. In war, time running faster than x3000 slows to it.</summary>
    internal static void Apply(bool peace)
    {
        if (!InCampaign) return;
        var steps = Steps();
        if (peace)
        {
            Max() = PeaceLimit;
            MaxIndex() = steps.Count;
            return;
        }
        Max() = WarLimit;
        int index = steps.FindIndex(v => v > WarLimit);
        MaxIndex() = index < 0 ? steps.Count : index;
        if (GameTime.TimeCompression > WarLimit) GameTime.SetTimeCompression(WarLimit);
    }

    /// <summary>The game's maximum speed shortcut goes to the limit's own step. In peace that is past the last step, so it
    /// goes to the last step instead.</summary>
    [HarmonyPatch(typeof(GameTime), nameof(GameTime.SetMaxTimeCompression))]
    static class Top
    {
        static bool Prefix()
        {
            if (!InCampaign || MaxIndex() < Steps().Count) return true;
            GameTime.SetTimeCompression(Steps()[Steps().Count - 1]);
            return false;
        }
    }
}
