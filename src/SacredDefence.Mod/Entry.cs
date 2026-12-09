using System;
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
            Log.LogInfo("Loaded.");
        }
        catch (Exception e)
        {
            Log.LogError($"Failed to initialise: {e}");
        }
    }
}
