using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// A hand-made starting navy: the ships, aircraft and shore sites a navy of one doctrine holds on the first day, at one
/// starting value, bought from the West's suppliers or the East's. The list is in tools/fleets.csv; tools/fleets.py
/// writes it to FleetData.cs.
/// <list type="bullet">
/// <item>Each doctrine has a fleet at each starting value (Values), from each bloc (Blocs).</item>
/// <item>The computer's navy is the fleet of its doctrine at its starting value, from a bloc whose suppliers sell to it.</item>
/// <item>The human may start from any fleet its suppliers sell, and change it before commissioning, or start from
/// nothing.</item>
/// </list>
/// </summary>
public sealed class StartingFleet
{
    /// <summary>The doctrine's name (NavyDoctrine.All).</summary>
    public string Doctrine;
    /// <summary>The bloc whose suppliers build it: West or East.</summary>
    public string Bloc;
    /// <summary>The starting value it is made for, in millions of dollars. It costs no more than this.</summary>
    public double Value;
    /// <summary>Each class by its catalogue key, and how many.</summary>
    public (string key, int count)[] Units;
    /// <summary>What the fleet is based on.</summary>
    public string Note;

    /// <summary>The starting values a fleet is made for, and that each side may choose. A navy at the smallest pays a small
    /// country's wages (Tuning.PayLevelFor).</summary>
    public static readonly double[] Values = { 1500, 3000, 4500, 6000, 9000, 12000 };

    /// <summary>The name of the fleets that are a bloc's landing ships, not a doctrine's navy. An attacker whose fleet has
    /// no landing ships gets the landing group of its fleet's bloc and value, so it can take ground.</summary>
    public const string LandingGroup = "Landing group";
    public bool IsLandingGroup => Doctrine == LandingGroup;

    /// <summary>The blocs a fleet is built by.</summary>
    public static readonly string[] Blocs = { "West", "East" };

    /// <summary>The suppliers in a bloc.</summary>
    public static string[] SuppliersOf(string bloc) => bloc switch
    {
        "West" => Suppliers.West,
        "East" => Suppliers.East,
        _ => Array.Empty<string>(),
    };

    /// <summary>The starting value a navy with this much money takes its fleet from: the largest that fits, or the
    /// smallest if none does.</summary>
    public static double ValueFor(double money) => Values.Where(v => v <= money + 1e-6).DefaultIfEmpty(Values[0]).Max();

    /// <summary>Every fleet for a starting value.</summary>
    public static IEnumerable<StartingFleet> At(double value) => FleetData.All.Where(f => f.Value == value);

    /// <summary>The fleet of a doctrine, bloc and starting value, or null.</summary>
    public static StartingFleet Find(string doctrine, string bloc, double value) =>
        FleetData.All.FirstOrDefault(f => f.Doctrine == doctrine && f.Bloc == bloc && f.Value == value);
}
