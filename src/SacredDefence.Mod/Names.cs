using System;
using System.Collections.Generic;

namespace SacredDefence.Mod;

/// <summary>Short names for the mod's windows: a supplier's two-letter flag, and a class name without its kind word.</summary>
static class Names
{
    static readonly Dictionary<string, string> Flags = new Dictionary<string, string>
    {
        ["USA"] = "US", ["UK"] = "GB", ["France"] = "FR", ["West Germany"] = "DE", ["Israel"] = "IL", ["USSR"] = "SU",
        ["China"] = "CN", ["Japan"] = "JP", ["Local"] = "--",
    };

    internal static string Flag(string supplier) => Flags.TryGetValue(supplier ?? "", out var f) ? f : "--";

    /// <summary>A class name without the kind word: "Oliver Hazard Perry frigate" becomes "Oliver Hazard Perry".</summary>
    internal static string ShortClass(Item item)
    {
        string name = item.Name;
        foreach (var tail in new[] { " missile boat", " nuclear carrier", " helicopter cruiser", " carrier", " frigate", " destroyer", " cruiser",
                     " submarine", " minesweeper", " dock landing ship", " tank landing ship", " landing ship", " assault ship",
                     " cargo ship", " fast combat support ship", " support tanker" })
            if (name.EndsWith(tail, StringComparison.Ordinal)) return name.Substring(0, name.Length - tail.Length);
        return name;
    }
}
