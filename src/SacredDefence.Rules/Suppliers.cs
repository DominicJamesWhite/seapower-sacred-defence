using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Who sells what, and who dislikes whom.</summary>
public static class Suppliers
{
    /// <summary>A nation's own factories. They never refuse and never cut spare parts.</summary>
    public const string Local = "Local";

    public static readonly string[] All = { "USA", "UK", "France", "West Germany", "Israel", "USSR", "China", "Japan" };

    /// <summary>The suppliers in a version of the shop. Japan joined in version 2. See Scenario.Shop.</summary>
    public static string[] In(int shop) => shop >= 2 ? All : All.Where(s => s != "Japan").ToArray();

    /// <summary>Pairs that dislike each other's customers. China and the USSR were split from 1960.</summary>
    static readonly (string, string)[] Rivals =
    {
        ("USSR", "USA"), ("USSR", "UK"), ("USSR", "France"), ("USSR", "West Germany"), ("USSR", "Israel"),
        ("USSR", "Japan"),
        ("USSR", "China"),
    };

    public static IEnumerable<string> RivalsOf(string supplier) =>
        Rivals.Where(r => r.Item1 == supplier).Select(r => r.Item2)
            .Concat(Rivals.Where(r => r.Item2 == supplier).Select(r => r.Item1));

    public static readonly string[] West = { "USA", "UK", "France", "West Germany", "Israel", "Japan" };

    /// <summary>
    /// A supplier's view of the player on the first day. A design choice: the player's own bloc starts warm, the other
    /// bloc refuses to sell, and China sits between. With no alignment every supplier starts at 0.5.
    /// </summary>
    public static double StartingRelation(Alignment alignment, string supplier) => alignment switch
    {
        Alignment.West => West.Contains(supplier) ? 0.8 : supplier == "USSR" ? -0.2 : 0.3,
        Alignment.East => supplier == "USSR" ? 0.8 : West.Contains(supplier) ? -0.2 : 0.1,
        _ => 0.5,
    };

    /// <summary>A supplier's first view of a bloc's nation: West and East as their alignments; China warm to itself,
    /// refused by the USSR after the split, and between with the West. Null is non-aligned. A design choice.</summary>
    public static double StartingRelationOfBloc(string bloc, string supplier) => bloc switch
    {
        "West" => StartingRelation(Alignment.West, supplier),
        "East" => StartingRelation(Alignment.East, supplier),
        "China" => supplier == "China" ? 0.8 : supplier == "USSR" ? -0.2 : 0.3,
        _ => 0.5,
    };

    /// <summary>The groups a generated neighbour buys from.</summary>
    public static readonly string[][] Blocs =
    {
        new[] { "USSR" },
        new[] { "USA", "UK", "France", "West Germany" },
        new[] { "China" },
    };
}
