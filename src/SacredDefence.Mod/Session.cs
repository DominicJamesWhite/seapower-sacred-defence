using System;
using System.Collections.Generic;
using System.Globalization;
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

    /// <summary>Whether a saved campaign exists to continue.</summary>
    internal static bool HasSave => File.Exists(SavePath);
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
    static readonly HashSet<string> Display = new HashSet<string> { "help", "shop", "fleet", "enemy", "map", "suppliers", "status", "fight", "tactical", "quit", "groups", "used", "flights" };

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

    /// <summary>The campaign saved last, if there is one and it can be read.</summary>
    internal static void Open()
    {
        if (Commands != null) return;
        catalogue ??= CatalogueFile.Load(CataloguePath);
        if (!File.Exists(SavePath)) throw new FileNotFoundException("There is no saved campaign.");
        try
        {
            var saved = File.ReadAllLines(SavePath);
            int seed = int.Parse(saved[0].Split(' ')[1]);
            var chosen = ReadHeader(saved, out int header);
            if (chosen.Theatre == null || !Theatre.Places.Contains(chosen.Theatre))
                throw new InvalidDataException($"The saved campaign's theatre ({chosen.Theatre ?? "drawn at random"}) has no map.");
            Start(seed, chosen);
            // Played again quietly, then the last few lines of the log are shown.
            Commands.Out = _ => { };
            Commands.FightRequested = null;
            foreach (var line in saved.Skip(header).Where(l => l.Length > 0))
            {
                lines.Add(line);
                Commands.Run(line);
            }
            Wire();
            // A tactical view the game closed without a result, as in a crash, ends where its last step left it.
            // A game save of the campaign mission carries on the tactical view it was saved in.
            if (Commands.Campaign.InTactical && !resuming) Run($"result {Commands.Campaign.TacticalBattle}");
            Say($"Campaign {seed} loaded, {lines.Count} orders played again.");
            foreach (var entry in Commands.Campaign.Log.Skip(Math.Max(0, Commands.Campaign.Log.Count - 15))) Say(entry);
            Commands.Run("status");
        }
        catch (Exception e)
        {
            Commands = null;
            Entry.Log.LogWarning($"The saved campaign was put aside: {e.Message}");
            File.Move(SavePath, SavePath + ".unreadable-" + DateTime.Now.ToString("yyyyMMddHHmmss"));
            throw;
        }
    }

    /// <summary>Ends the campaign open now, if any, and starts a new one with the choices made on the setup screen.</summary>
    internal static void New(Scenario chosen)
    {
        catalogue ??= CatalogueFile.Load(CataloguePath);
        Start(Environment.TickCount & 0x7fffffff, chosen);
        Wire();
        Save();
        Commands.Intro();
    }

    static Scenario scenario;
    static bool resuming;

    static void Start(int seed, Scenario chosen)
    {
        lines.Clear();
        output.Clear();
        scenario = chosen;
        Commands = new Commands(new Campaign(catalogue, seed, chosen), Say);
    }

    /// <summary>The save's first lines: the seed, then the choices made on the setup screen.</summary>
    static IEnumerable<string> Header(int seed) => new[]
    {
        $"seed {seed}", $"theatre {scenario.Theatre}", $"side {(scenario.PlayerIsA ? "a" : "b")}",
        FormattableString.Invariant($"fleets {scenario.PlayerStartFleet} {scenario.NeighbourStartFleet}"), $"align {scenario.Alignment}", $"opponent {scenario.Opponent}",
        $"role {(scenario.PlayAttacker ? "attacker" : "defender")}",
        $"tension {scenario.Defcon}", $"weather {(scenario.SeaData ? "seas" : scenario.PeaceWeather ? "daily" : "war")}",
    }.Concat(scenario.SpareMinelayers ? new[] { "minelayers few" } : Array.Empty<string>()).Concat(scenario.SpacedSites ? new[] { "sites spaced" } : Array.Empty<string>()).Concat(scenario.Squadrons ? new[] { "squadrons on" } : Array.Empty<string>()).Concat(scenario.TaskGroups ? new[] { "taskgroups on" } : Array.Empty<string>()).Concat(scenario.Spectate ? new[] { "watch on" } : Array.Empty<string>());

    /// <summary>The choices in a save's header, and how many lines the header takes. Saves from before the setup screen
    /// have only a theatre line: their player is on side B, with a $1.5bn fleet against $6bn.</summary>
    static Scenario ReadHeader(string[] saved, out int length)
    {
        var s = new Scenario { PeaceWeather = false, SeaData = false, SpareMinelayers = false, SpacedSites = false, Squadrons = false, TaskGroups = false }.WithDefcon(0);
        length = 1;
        for (; length < saved.Length; length++)
        {
            var parts = saved[length].Split(new[] { ' ' }, 2);
            if (parts.Length < 2) break;
            if (parts[0] == "theatre") s.Theatre = parts[1];
            else if (parts[0] == "side") s.PlayerIsA = parts[1] == "a";
            else if (parts[0] == "rank") s.WithSavedRank(int.Parse(parts[1]));
            else if (parts[0] == "fleets")
            {
                var v = parts[1].Split(' ');
                s.WithStartingFleets(double.Parse(v[0], CultureInfo.InvariantCulture), double.Parse(v[1], CultureInfo.InvariantCulture));
            }
            else if (parts[0] == "align") s.Alignment = (Alignment)Enum.Parse(typeof(Alignment), parts[1]);
            else if (parts[0] == "opponent") s.Opponent = (Opponent)Enum.Parse(typeof(Opponent), parts[1]);
            else if (parts[0] == "role") s.PlayAttacker = parts[1] == "attacker";
            // Saves with no tension line, or the earlier defcon line, keep the timing they were played with.
            else if (parts[0] == "tension") s.WithDefcon(int.Parse(parts[1]));
            else if (parts[0] == "defcon") { }
            else if (parts[0] == "weather") (s.PeaceWeather, s.SeaData) = (parts[1] != "war", parts[1] == "seas");
            // The computer plays both sides: see Scenario.Spectate.
            else if (parts[0] == "minelayers") s.SpareMinelayers = parts[1] == "few";
            else if (parts[0] == "sites") s.SpacedSites = parts[1] == "spaced";
            else if (parts[0] == "squadrons") s.Squadrons = parts[1] == "on";
            else if (parts[0] == "taskgroups") s.TaskGroups = parts[1] == "on";
            else if (parts[0] == "watch") s.Spectate = parts[1] == "on";
            else break;
        }
        return s;
    }

    static void Wire()
    {
        Commands.Out = Say;
    }

    /// <summary>Runs an order and returns what was said in answer, without the echo of the order itself.</summary>
    internal static List<string> Answer(string line)
    {
        int before = output.Count;
        Run(line);
        return output.Skip(Math.Min(before + 1, output.Count)).ToList();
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

    /// <summary>
    /// Runs the war on by some minutes of the map's clock, and saves it. Back-to-back runs are saved as one line, so a long
    /// war does not fill the save with a line for every ten minutes. They give the same campaign when played again, since
    /// a battle stops a run and its result is saved after it.
    /// </summary>
    internal static void Tick(int minutes)
    {
        Commands.Run($"clock {minutes}");
        if (lines.Count > 0 && lines[lines.Count - 1].StartsWith("clock ") && int.TryParse(lines[lines.Count - 1].Substring(6), out int before))
            lines[lines.Count - 1] = $"clock {before + minutes}";
        else lines.Add($"clock {minutes}");
        dirty = true;
    }

    static bool dirty;
    static float savedAt;

    /// <summary>Saves the clock's runs at most once a second, and at once when asked.</summary>
    internal static void SaveIfDirty(bool now = false)
    {
        if (!dirty || !now && Time.realtimeSinceStartup - savedAt < 1f) return;
        Save();
    }

    /// <summary>
    /// Runs a line the mod writes while the campaign mission runs, without showing it, and saves it within a second. A step
    /// with no positions joins the steps before it on one line.
    /// </summary>
    internal static void RunStep(string line)
    {
        Commands.Run(line);
        string last = lines.Count > 0 ? lines[lines.Count - 1] : "";
        if (line == "tactical step" && last == "tactical step") lines[lines.Count - 1] = "tactical steps 2";
        else if (line == "tactical step" && last.StartsWith("tactical steps ") && int.TryParse(last.Substring(15), out int n))
            lines[lines.Count - 1] = $"tactical steps {n + 1}";
        else lines.Add(line);
        dirty = true;
    }

    /// <summary>A copy of the campaign as saved now, kept beside a game save of the campaign mission.</summary>
    internal static void CopyTo(string path)
    {
        SaveIfDirty(now: true);
        File.Copy(SavePath, path, overwrite: true);
    }

    /// <summary>Takes the campaign from a copy kept beside a game save, as the save loads, and opens it.</summary>
    internal static void RestoreFrom(string path)
    {
        Directory.CreateDirectory(Folder);
        File.Copy(path, SavePath, overwrite: true);
        Commands = null;
        resuming = true;
        try { Open(); }
        finally { resuming = false; }
    }

    /// <summary>Runs and saves a line the mod writes, without showing it.</summary>
    internal static void RunQuietly(string line)
    {
        Commands.Run(line);
        lines.Add(line);
        Save();
    }

    static void Save()
    {
        dirty = false;
        savedAt = Time.realtimeSinceStartup;
        Directory.CreateDirectory(Folder);
        File.WriteAllLines(SavePath, Header(Commands.Campaign.Seed).Concat(lines));
    }
}
