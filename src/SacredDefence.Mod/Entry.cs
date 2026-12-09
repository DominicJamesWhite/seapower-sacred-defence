using System;
using System.Linq;
using HarmonyLib;
using AnchorChain;
using BepInEx.Logging;
using UnityEngine;

namespace SacredDefence.Mod;

[ACPlugin(Guid, "Sacred Defence", "0.1.0")]
public class Entry : IAnchorChainMod
{
    public const string Guid = "com.dominicjameswhite.sacreddefence";

    internal static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("SacredDefence");

    public void TriggerEntryPoint()
    {
        try
        {
            var host = new GameObject("SacredDefence");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<MenuButton>();
            host.AddComponent<BattleWatcher>();
            host.AddComponent<MapClock>();
        }
        catch (Exception e)
        {
            Log.LogError($"Failed to initialise: {e}");
            return;
        }
        // One patch class at a time, so a hook that no longer fits the game costs only its own feature.
        var harmony = new Harmony(Guid);
        int failed = 0;
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(Entry).Assembly)
                     .Where(t => t.GetCustomAttributes(typeof(HarmonyPatch), false).Length > 0))
        {
            try { harmony.CreateClassProcessor(type).Patch(); }
            catch (Exception e)
            {
                failed++;
                Log.LogError($"Patch {type.FullName} failed: {e.Message}");
            }
        }
        Log.LogInfo(failed == 0 ? "Loaded." : $"Loaded with {failed} failed patch(es).");
    }
}
