using System;
using System.Collections.Generic;

namespace SacredDefence.Mod;

/// <summary>Short names for the mod's windows: a supplier's two-letter flag, and a class name without its kind word.</summary>
static class Names
{
    static readonly Dictionary<string, string> Flags = new Dictionary<string, string>
    {
        ["USA"] = "US", ["UK"] = "GB", ["France"] = "FR", ["West Germany"] = "DE", ["Israel"] = "IL", ["USSR"] = "SU",
        ["China"] = "CN", ["Japan"] = "JP", ["Norway"] = "NO", ["Spain"] = "ES", ["Local"] = "--",
    };

    /// <summary>Each kind of unit: its heading in a list, in the order lists show them, and its name for one unit.</summary>
    static readonly (string kind, string heading, string one)[] Kinds =
    {
        ("carrier", "Carriers", "carrier"), ("cruiser", "Cruisers", "cruiser"), ("destroyer", "Destroyers", "destroyer"),
        ("frigate", "Frigates", "frigate"), ("boat", "Missile and patrol boats", "fast attack craft"), ("sweeper", "Minesweepers", "minesweeper"),
        ("landing", "Landing ships", "landing ship"), ("supply", "Supply ships", "supply ship"), ("sealift", "Sealift ships", "sealift ship"),
        ("auxiliary", "Auxiliaries", "auxiliary"), ("intelligence", "Intelligence ships", "intelligence ship"),
        ("decoy", "Decoy ships", "decoy ship"), ("target", "Target craft", "target craft"),
        ("deterrent", "Ballistic missile submarines", "ballistic missile submarine"), ("submarine", "Submarines", "submarine"),
        ("fighter", "Fighters", "fighter"), ("strike", "Strike aircraft", "strike aircraft"), ("patrol", "Patrol aircraft", "patrol aircraft"),
        ("aew", "Airborne early warning", "early warning aircraft"), ("ew", "Jamming aircraft", "jamming aircraft"),
        ("tanker", "Tankers", "tanker"), ("transport", "Transport aircraft", "transport aircraft"),
        ("rescue", "Rescue aircraft", "rescue aircraft"), ("trainer", "Trainers", "trainer"), ("helicopter", "Helicopters", "helicopter"),
        ("battery", "Shore missile batteries", "shore missile battery"), ("samsite", "Surface-to-air missile sites", "surface-to-air missile site"),
        ("radar", "Radars", "radar"), ("airbase", "Airbases", "airbase"),
    };

    internal static int KindOrder(string kind) { int i = Array.FindIndex(Kinds, k => k.kind == kind); return i < 0 ? 99 : i; }
    internal static string KindHeading(string kind) => Array.Find(Kinds, k => k.kind == kind).heading ?? kind;
    internal static string KindName(string kind) => Array.Find(Kinds, k => k.kind == kind).one ?? kind;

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
