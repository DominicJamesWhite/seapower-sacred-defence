using System.Collections.Generic;

namespace SacredDefence;

/// <summary>Weapon classes the campaign counts.</summary>
public enum WeaponClass { AntiShip, AntiAir, AntiSub }

/// <summary>Something a navy can buy, as written to model/catalogue.json by tools/catalogue.py.</summary>
public class Item
{
    public string Key;
    public string Name;
    /// <summary>boat, submarine, sweeper, frigate, destroyer, cruiser, battery or minefield.</summary>
    public string Kind;
    public string Supplier;
    public int BuildMonths;
    /// <summary>Millions of today's US dollars: hull plus the missiles and torpedoes it carries.</summary>
    public double Price;
    public double Displacement;
    /// <summary>Rounds carried, by weapon class.</summary>
    public Dictionary<WeaponClass, int> Load = new Dictionary<WeaponClass, int>();
    /// <summary>Average warhead power of a round, as the game rates it, by weapon class.</summary>
    public Dictionary<WeaponClass, double> Warhead = new Dictionary<WeaponClass, double>();
    /// <summary>Millions of today's dollars for one round, by weapon class.</summary>
    public Dictionary<WeaponClass, double> RoundPrice = new Dictionary<WeaponClass, double>();
    /// <summary>Range of its longest radar that can see ships, in km, as the game gives it. 0 if it has none.</summary>
    public double SurfaceRadarKm;
    /// <summary>Which of this item's figures are guesses rather than sourced.</summary>
    public List<string> Guessed = new List<string>();

    public bool IsSubmarine => Kind == "submarine";
    public bool IsBattery => Kind == "battery";
    public bool IsMinefield => Kind == "minefield";
    public bool IsSweeper => Kind == "sweeper";
    /// <summary>Surface ships, including boats and sweepers.</summary>
    public bool IsSurface => !IsSubmarine && !IsBattery && !IsMinefield;

    public int LoadOf(WeaponClass c) => Load.TryGetValue(c, out var n) ? n : 0;
    public double WarheadOf(WeaponClass c) => Warhead.TryGetValue(c, out var w) ? w : 0;
    public double RoundPriceOf(WeaponClass c) => RoundPrice.TryGetValue(c, out var p) ? p : 0;
}
