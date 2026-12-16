using System;
using System.Text;
using SeaPower;
using SeaPower.LiveMap;

namespace SacredDefence.Mod;

/// <summary>
/// Merchant ships as game sides, by whose trade they are:
/// <list type="bullet">
/// <item>Each side's own trade, ships bound for or leaving its ports, is a civilian side of its own, friendly to that
/// side's navy. Once identified, a navy's own trade shows in the game's friendly colour.</item>
/// <item>Through traffic stays on the game's neutral side, with fishing boats, airliners and the rest.</item>
/// <item>A side that declares a blockade turns hostile to the enemy's trade: once identified those ships show as hostile,
/// and the game's own AI engages them on weapons free.</item>
/// <item>While any side has declared an exclusion zone, through traffic that sails in anyway joins a side of its own,
/// Intruders, hostile to each side that declared one.</item>
/// </list>
/// The relations are written into the mission, and set again in the running game whenever a declaration changes them.
/// </summary>
static class TradeSides
{
    /// <summary>The sides' names in the mission file: the human's trade, the computer's trade, and intruders.</summary>
    internal const string HumanTrade = "Trade1", ComputerTrade = "Trade2", Intruders = "Intruders";

    /// <summary>The sides, as the mission's [Sides] section lists them after the three the game always has.</summary>
    internal static void WriteSides(StringBuilder ini)
    {
        ini.AppendLine($"Side4={HumanTrade}|Civilian");
        // The human's own trade is friendly, and would show in the colour of its own warships. It takes the game's colour
        // for friendly units the player does not command, so the two can be told apart.
        try
        {
            var allied = MapPalette.Day.ColorOf(MapColor.Allied);
            ini.AppendLine($"Side4MapColor={allied.R:X2}{allied.G:X2}{allied.B:X2}");
        }
        catch (Exception e) { Entry.Log.LogWarning($"Trade sides: no allied colour for own trade: {e.Message}"); }
        ini.AppendLine($"Side5={ComputerTrade}|Civilian");
        ini.AppendLine($"Side6={Intruders}|Civilian");
    }

    /// <summary>The sides' names as the player sees them, for the mission's [Language_en] section.</summary>
    internal static void WriteNames(StringBuilder ini)
    {
        ini.AppendLine($"{HumanTrade}=Own trade");
        ini.AppendLine($"{ComputerTrade}=Enemy trade");
        ini.AppendLine($"{Intruders}=Intruders");
    }

    /// <summary>The relations of the trade sides, for the mission's [Relations] section.</summary>
    internal static void WriteRelations(Campaign c, StringBuilder ini)
    {
        foreach (var (a, b, state) in Wanted(c)) ini.AppendLine($"{a},{b}={state}");
        foreach (var t in new[] { HumanTrade, ComputerTrade, Intruders })
            ini.AppendLine($"Neutral,{t}=Neutral");
        ini.AppendLine($"{HumanTrade},{ComputerTrade}=Neutral");
        ini.AppendLine($"{HumanTrade},{Intruders}=Neutral");
        ini.AppendLine($"{ComputerTrade},{Intruders}=Neutral");
    }

    /// <summary>The relations between each navy and the trade sides, from the campaign's declarations.</summary>
    static (string a, string b, RelationsState state)[] Wanted(Campaign c)
    {
        var human = c.AtWar ? c.ClosureBy(c.Human) : Closure.None;
        var computer = c.AtWar ? c.ClosureBy(c.Computer) : Closure.None;
        return new[]
        {
            ("Taskforce1", HumanTrade, RelationsState.Friendly),
            ("Taskforce2", ComputerTrade, RelationsState.Friendly),
            ("Taskforce1", ComputerTrade, human != Closure.None ? RelationsState.Hostile : RelationsState.Neutral),
            ("Taskforce2", HumanTrade, computer != Closure.None ? RelationsState.Hostile : RelationsState.Neutral),
            ("Taskforce1", Intruders, human == Closure.Exclusion ? RelationsState.Hostile : RelationsState.Neutral),
            ("Taskforce2", Intruders, computer == Closure.Exclusion ? RelationsState.Hostile : RelationsState.Neutral),
        };
    }

    internal static Taskforce Find(string name) =>
        Singleton<TaskforceManager>.InstanceExists(false) ? Singleton<TaskforceManager>.Instance.FindByName(name) : null;

    /// <summary>The side a kind of ship spawns in. Falls back to the neutral side if the mission has no trade sides.</summary>
    internal static Taskforce For(Campaign c, Trade t)
    {
        var tf = t switch
        {
            Trade.Defender or Trade.Attacker => Find(c.OwnerOf(t) == c.Human ? HumanTrade : ComputerTrade),
            Trade.Intruder => Find(Intruders),
            _ => null,
        };
        return tf ?? Globals._neutralTaskforce;
    }

    /// <summary>Whose trade a ship on a side is.</summary>
    internal static Trade TradeOf(Campaign c, Taskforce tf)
    {
        string name = tf?._nameInMissionFile;
        return name == HumanTrade ? c.TradeOf(c.Human) : name == ComputerTrade ? c.TradeOf(c.Computer) : name == Intruders ? Trade.Intruder : Trade.Through;
    }

    /// <summary>Whether any side has declared an exclusion zone, so through traffic that still sails is intruding.</summary>
    internal static bool Excluding(Campaign c) => c.AtWar && (c.PlayerClosure == Closure.Exclusion || c.NeighbourClosure == Closure.Exclusion);

    /// <summary>Each second of a campaign's mission: sets the relations the declarations call for, if the game's differ.</summary>
    internal static void Tick(Campaign c)
    {
        try
        {
            if (!Singleton<TaskforceManager>.InstanceExists(false)) return;
            var relations = Singleton<TaskforceManager>.Instance.Relations;
            foreach (var (a, b, state) in Wanted(c))
            {
                Taskforce x = Find(a), y = Find(b);
                if (x == null || y == null || relations.Get(x, y) == state) continue;
                relations.Set(x, y, state);
                Entry.Log.LogInfo($"Trade sides: {a} and {b} now {state}.");
            }
        }
        catch (Exception e) { Entry.Log.LogWarning($"Trade sides: {e.Message}"); }
    }
}
