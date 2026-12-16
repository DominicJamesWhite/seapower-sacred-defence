using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Who sells what, and who dislikes whom.</summary>
public static class Suppliers
{
    /// <summary>A nation's own factories. They never refuse and never cut spare parts.</summary>
    public const string Local = "Local";

    public static readonly string[] All = { "USA", "UK", "France", "West Germany", "Israel", "USSR", "China", "Japan", "Norway", "Spain" };

    /// <summary>Pairs that dislike each other's customers.</summary>
    static readonly (string, string)[] Rivals =
    {
        ("USSR", "USA"), ("USSR", "UK"), ("USSR", "France"), ("USSR", "West Germany"), ("USSR", "Israel"),
        ("USSR", "Japan"), ("USSR", "Norway"), ("USSR", "Spain"),
    };

    public static IEnumerable<string> RivalsOf(string supplier) =>
        Rivals.Where(r => r.Item1 == supplier).Select(r => r.Item2)
            .Concat(Rivals.Where(r => r.Item2 == supplier).Select(r => r.Item1));

    public static readonly string[] West = { "USA", "UK", "France", "West Germany", "Israel", "Japan", "Norway", "Spain" };
    public static readonly string[] East = { "USSR", "China" };

    /// <summary>
    /// A supplier's view of the player on the first day. A design choice: the player's own bloc starts warm and the other
    /// bloc refuses to sell. With no alignment every supplier starts at 0.5.
    /// </summary>
    public static double StartingRelation(Alignment alignment, string supplier) => alignment switch
    {
        Alignment.West => West.Contains(supplier) ? 0.8 : -0.2,
        Alignment.East => East.Contains(supplier) ? 0.8 : -0.2,
        _ => 0.5,
    };

    /// <summary>A supplier's first view of a distant power's nation, by the power's bloc. The Chinese power is an Eastern
    /// one. Null is non-aligned.</summary>
    public static double StartingRelationOfBloc(string bloc, string supplier) => bloc switch
    {
        "West" => StartingRelation(Alignment.West, supplier),
        "East" or "China" => StartingRelation(Alignment.East, supplier),
        _ => 0.5,
    };
}
