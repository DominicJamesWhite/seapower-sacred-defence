using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// Shows each side's invented nation in the campaign mission. Every unit of the two sides, aircraft launched later
/// included, takes its side's nation name. The game then shows the side's flag on the bottom bar and its name in alerts.
/// Each ship's mast flag is repainted on that ship's own copy of the material, so two ships of one class can fly
/// different flags. Of the merchant ships trading with a side, Tuning.OwnFlagTradeShare fly its flag; the rest keep the
/// foreign flag the game painted, as ships under flags of convenience or chartered abroad. Radio voices keep the nation of the unit's builder, as the game has no voices for invented nations.
/// </summary>
static class NationFlags
{
    /// <summary>The nation each changed unit had before, for its radio voice.</summary>
    static readonly Dictionary<ObjectBase, string> builtBy = new();
    /// <summary>By invented nation, in lower case: the builder's nation of the first unit given it, for a side's voice.</summary>
    static readonly Dictionary<string, string> voiceOf = new();

    internal static void Tick(Campaign c)
    {
        string humanName = c.PlayAttacker ? c.AttackerName(true) : c.DefenderName, humanFlag = c.PlayAttacker ? c.AttackerFlag : c.DefenderFlag;
        string computerName = c.PlayAttacker ? c.DefenderName : c.AttackerName(true), computerFlag = c.PlayAttacker ? c.DefenderFlag : c.AttackerFlag;
        builtBy.Keys.Where(o => o == null).ToList().ForEach(o => builtBy.Remove(o));
        flown.Keys.Where(o => o == null || o.IsDestroyed).ToList().ForEach(o => flown.Remove(o));
        Apply(Globals._playerTaskforce, humanName, humanFlag);
        Apply(Globals._enemyTaskforce, computerName, computerFlag);
        Apply(TradeSides.Find(TradeSides.HumanTrade), humanName, humanFlag, FliesOwnFlag);
        Apply(TradeSides.Find(TradeSides.ComputerTrade), computerName, computerFlag, FliesOwnFlag);
    }

    /// <summary>Merchant ships of a side's trade that have been given a flag: their own nation's, or the one the game
    /// painted, which stands for a foreign or convenience flag.</summary>
    static readonly Dictionary<ObjectBase, bool> flown = new();

    /// <summary>Whether a merchant ship of a side's trade flies that side's flag: Tuning.OwnFlagTradeShare of them, each
    /// drawn once.</summary>
    static bool FliesOwnFlag(ObjectBase o)
    {
        if (!flown.TryGetValue(o, out bool own))
            flown[o] = own = UnityEngine.Random.value < Tuning.OwnFlagTradeShare;
        return own;
    }

    static void Apply(Taskforce side, string name, string flag, Func<ObjectBase, bool> which = null)
    {
        if (side == null || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(flag)) return;
        string key = name.ToLowerInvariant();
        UI_Parameters.NationToFlagDictionary[key] = SetupScreen.FlagOf(flag);
        var words = Singleton<LanguageResourceHandler>.Instance.LanguageDictionary;
        if (words != null) words["nations" + key] = name;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllObjects)
        {
            if (o == null || o.IsDestroyed || o._taskforce != side || !o.isUnit() || o.Nation.Value == name || which != null && !which(o)) continue;
            builtBy[o] = o.Nation.Value;
            if (!voiceOf.ContainsKey(key)) voiceOf[key] = o.Nation.Value;
            o.Nation.Value = name;
            PaintMast(o, flag);
        }
    }

    /// <summary>Puts the flag on the unit's mast, if its class has one.</summary>
    static void PaintMast(ObjectBase o, string flag)
    {
        try
        {
            var obp = o._obp;
            if (obp == null || string.IsNullOrEmpty(obp._variantsFile)) return;
            var ini = Utils.openIniFile(obp._variantsFolder, obp._variantsFile, logErrors: false);
            string mast = ini?.readValue("General", "NationFlagReference", "", performLogging: false);
            if (string.IsNullOrEmpty(mast) || !obp._objectsDictionary.TryGetValue(mast, out var part)) return;
            var renderer = part.GetComponent<UnityEngine.MeshRenderer>();
            if (renderer == null) return;
            obp.MaterialForWrite(renderer.sharedMaterial)?.SetTexture("_MainTex", SetupScreen.FlagTextureOf(flag));
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"No mast flag for {o._obp?._objectIniName}: {e.Message}");
        }
    }

    /// <summary>The builder's nation, for a unit's radio voice.</summary>
    [HarmonyPatch(typeof(ObjectBase), nameof(ObjectBase.getVoiceoverNation))]
    static class UnitVoice
    {
        static readonly AccessTools.FieldRef<ObjectBase, int> slot = AccessTools.FieldRefAccess<ObjectBase, int>("_voiceoverProfileSlot");

        static void Postfix(ObjectBase __instance, ref string __result)
        {
            if (!builtBy.TryGetValue(__instance, out var nation)) return;
            int s = slot(__instance);
            __result = s < 0 || !Singleton<VoiceMessage>.InstanceExists() ? nation : Singleton<VoiceMessage>.Instance.ResolveVoiceProfile(nation, s);
        }
    }

    /// <summary>The builder's nation, for a side's radio voice.</summary>
    [HarmonyPatch(typeof(Taskforce), nameof(Taskforce.VoiceoverNation), MethodType.Getter)]
    static class SideVoice
    {
        static void Postfix(ref string __result)
        {
            if (__result != null && voiceOf.TryGetValue(__result.ToLowerInvariant(), out var nation)) __result = nation;
        }
    }
}
