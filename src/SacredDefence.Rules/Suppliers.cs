using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Who sells what, and who dislikes whom.</summary>
public static class Suppliers
{
    /// <summary>A nation's own factories. They never refuse and never cut spare parts.</summary>
    public const string Local = "Local";

    public static readonly string[] All = { "USA", "UK", "France", "West Germany", "Israel", "USSR", "China" };

    /// <summary>Pairs that dislike each other's customers. China and the USSR were split from 1960.</summary>
    static readonly (string, string)[] Rivals =
    {
        ("USSR", "USA"), ("USSR", "UK"), ("USSR", "France"), ("USSR", "West Germany"), ("USSR", "Israel"),
        ("USSR", "China"),
    };

    public static IEnumerable<string> RivalsOf(string supplier) =>
        Rivals.Where(r => r.Item1 == supplier).Select(r => r.Item2)
            .Concat(Rivals.Where(r => r.Item2 == supplier).Select(r => r.Item1));

    /// <summary>The groups a generated neighbour buys from.</summary>
    public static readonly string[][] Blocs =
    {
        new[] { "USSR" },
        new[] { "USA", "UK", "France", "West Germany" },
        new[] { "China" },
    };
}
