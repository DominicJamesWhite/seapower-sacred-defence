using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Ships' names: each ship takes one from its nation's list as it joins, whoever built it and whatever it was
/// called before. The player can give their own another.</summary>
public partial class Campaign
{
    public const int LongestShipName = 24;

    readonly Dictionary<Side, List<string>> shipNames = new Dictionary<Side, List<string>>();

    /// <summary>The next of a navy's names that no ship of either side has had.</summary>
    string NextShipName(Side side)
    {
        if (!shipNames.TryGetValue(side, out var names))
            shipNames[side] = names = ShipNames.Shuffled(side == Player ? Theatre.Place?.PlayerNation : DistantName ?? Theatre.Place?.OpponentNation,
                Seed ^ (side == Player ? 0x6e616d65 : 0x53686970));
        for (int round = 1; ; round++)
            foreach (var name in names)
            {
                string full = round == 1 ? name : $"{name} {Roman(round)}";
                if (!NameTaken(full)) return full;
            }
    }

    bool NameTaken(string name) => Player.Units.Concat(Neighbour.Units).Any(u => string.Equals(u.ShipName, name, StringComparison.OrdinalIgnoreCase));

    static string Roman(int n) => n switch { 2 => "II", 3 => "III", 4 => "IV", 5 => "V", _ => n.ToString() };

    /// <summary>Renames a ship or submarine. Returns why not, or null.</summary>
    public string Rename(Unit unit, string name)
    {
        if (unit.ShipName == null) return "Only ships and submarines have names.";
        // The game's message log reads angle brackets as markup.
        name = string.Join(" ", (name ?? "").Replace("<", "").Replace(">", "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
        if (name.Length == 0) return "Type a name.";
        if (name.Length > LongestShipName) return $"A name can have up to {LongestShipName} letters.";
        // Only the player's own names are checked, so the answer gives away nothing about the enemy's.
        if (Human.Units.Any(u => u != unit && !u.Sunk && !u.Retired && string.Equals(u.ShipName, name, StringComparison.OrdinalIgnoreCase)))
            return $"You already have a ship called {name}.";
        unit.ShipName = name;
        return null;
    }
}
