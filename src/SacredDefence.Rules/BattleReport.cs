using System.Collections.Generic;

namespace SacredDefence;

/// <summary>What happened to one unit in a battle fought in Sea Power.</summary>
public class UnitOutcome
{
    public int UnitId;
    public bool Sunk;
    /// <summary>Share of its strength lost, from 0 to 1.</summary>
    public double DamageShare;
    /// <summary>Rounds left afterwards, by weapon class.</summary>
    public Dictionary<WeaponClass, int> Rounds = new Dictionary<WeaponClass, int>();
    public int MissilesFired;
    /// <summary>Where a ship or submarine ended the battle, in km on the theatre's map, or NaN if it was not seen.</summary>
    public double X = double.NaN, Y = double.NaN;
    /// <summary>For aircraft: whether it flew in the battle, so it must rearm before it flies again.</summary>
    public bool Flew;
    /// <summary>For the player's ships and submarines: the point the player sent it to in the tactical view, in km on the
    /// theatre's map, or NaN if its campaign orders stand.</summary>
    public double GoX = double.NaN, GoY = double.NaN;
    /// <summary>For an aircraft in the air in a time jump: the game's name for the loadout it carries, or null.</summary>
    public string Loadout;
    /// <summary>For an aircraft in the air in a time jump: the game's sensor and weapons settings, as a code the rules carry
    /// but do not read, or null.</summary>
    public string Settings;
    /// <summary>For an aircraft in the air in a time jump: its damage, as the game counts it. See Unit.AirframeDamage.</summary>
    public double AirframeDamage;
    /// <summary>For aircraft still in the air when the tactical view closes: the share of fuel left, or NaN for one on the
    /// ground. Its position is X and Y, and where it was going is GoX and GoY.</summary>
    public double Fuel = double.NaN;
}

/// <summary>What Sea Power reported of a battle it fought: the units each side lost and the missiles each side fired.</summary>
public class BattleReport
{
    public int Zone;
    public Side A, B;
    public List<Unit> Sunk = new List<Unit>();
    public int MissilesFired;
    /// <summary>Missiles each side fired.</summary>
    readonly Dictionary<Side, int> fired = new Dictionary<Side, int>();

    public int FiredBy(Side side) => fired.TryGetValue(side, out var n) ? n : 0;
    public void Fire(Side side, int n) => fired[side] = FiredBy(side) + n;
}
