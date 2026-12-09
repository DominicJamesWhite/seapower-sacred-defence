using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// The campaign being played, kept for the whole time the game runs. It is saved as its seed and every line typed,
/// with the results of battles fought in Sea Power, and loaded by playing those lines again: the rules give the same
/// campaign from the same seed and the same lines.
/// </summary>
static class Session
{
    static readonly string Folder = Path.Combine(Application.persistentDataPath, "SacredDefence");
    static string SavePath => Path.Combine(Folder, "campaign.txt");
    /// <summary>Beside the mod's DLL, or in its folder under StreamingAssets if the loader read the DLL from memory.</summary>
    static string CataloguePath
    {
        get
        {
            string dll = typeof(Session).Assembly.Location;
            string beside = string.IsNullOrEmpty(dll) ? null : Path.Combine(Path.GetDirectoryName(dll), "catalogue.json");
            return beside != null && File.Exists(beside) ? beside : Path.Combine(Application.streamingAssetsPath, "SacredDefence", "catalogue.json");
        }
    }

    /// <summary>Lines that change nothing, and are not saved.</summary>
    static readonly HashSet<string> Display = new HashSet<string> { "help", "shop", "fleet", "enemy", "map", "suppliers", "status", "fight", "quit" };

    static List<Item> catalogue;
    static readonly List<string> lines = new List<string>();
    static readonly List<string> output = new List<string>();

    internal static Commands Commands { get; private set; }

    /// <summary>Everything said so far, newest last.</summary>
    internal static IReadOnlyList<string> Output => output;
    /// <summary>Called when something new is said.</summary>
    internal static event Action Said;

    static void Say(string text)
    {
        output.Add(text);
        if (output.Count > 2000) output.RemoveRange(0, output.Count - 2000);
        Said?.Invoke();
    }

    /// <summary>The campaign saved last, or a new one if there is none.</summary>
    internal static void Open()
    {
        if (Commands != null) return;
        catalogue ??= CatalogueFile.Load(CataloguePath);
        if (File.Exists(SavePath))
        {
            try
            {
                var saved = File.ReadAllLines(SavePath);
                int seed = int.Parse(saved[0].Split(' ')[1]);
                Start(seed);
                // Played again quietly, then the last few lines of the log are shown.
                Commands.Out = _ => { };
                Commands.FightRequested = null;
                foreach (var line in saved.Skip(1).Where(l => l.Length > 0))
                {
                    lines.Add(line);
                    Commands.Run(line);
                }
                Wire();
                Say($"Campaign {seed} loaded, {lines.Count} orders played again.");
                foreach (var entry in Commands.Campaign.Log.Skip(Math.Max(0, Commands.Campaign.Log.Count - 15))) Say(entry);
                Commands.Run("status");
                return;
            }
            catch (Exception e)
            {
                Entry.Log.LogError($"Could not load the saved campaign: {e}");
                File.Move(SavePath, SavePath + ".unreadable-" + DateTime.Now.ToString("yyyyMMddHHmmss"));
            }
        }
        New(Environment.TickCount & 0x7fffffff);
    }

    internal static void New(int seed)
    {
        Start(seed);
        Wire();
        Save();
        Commands.Intro();
    }

    static void Start(int seed)
    {
        lines.Clear();
        output.Clear();
        Commands = new Commands(new Campaign(catalogue, seed), Say) { StopForBattles = true };
    }

    static void Wire()
    {
        Commands.Out = Say;
        Commands.FightRequested = zone =>
        {
            try { BattleMission.Launch(Commands.Campaign, zone); }
            catch (Exception e)
            {
                Entry.Log.LogError($"Battle launch failed: {e}");
                Say($"The battle could not be started in Sea Power: {e.Message}");
            }
        };
    }

    /// <summary>Runs a typed line and saves it if it can change the campaign.</summary>
    internal static void Run(string line)
    {
        line = line.Trim();
        if (line.Length == 0) return;
        Say("> " + line);
        if (line == "quit")
        {
            Say("Your campaign is saved after every order. Press BACK to leave.");
            return;
        }
        Commands.Run(line);
        if (!Display.Contains(line.Split(' ')[0]))
        {
            lines.Add(line);
            Save();
        }
    }

    static void Save()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllLines(SavePath, new[] { $"seed {Commands.Campaign.Seed}" }.Concat(lines));
    }
}
