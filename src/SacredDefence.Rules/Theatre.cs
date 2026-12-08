namespace SacredDefence;

/// <summary>
/// The sea zones a war is fought over, in a line from the attacker's port to the defender's.
/// Fleets move one zone a day. Fleets in the same zone fight.
/// </summary>
public class Theatre
{
    public string Name;
    public string[] Zones;
    /// <summary>The attacker's port, the defender's port, and the zone the attacker must hold to win.</summary>
    public int AttackerPort, DefenderPort, Goal;
    /// <summary>Distance between the middles of neighbouring zones, in km. A modelling choice for each theatre.</summary>
    public double ZoneSpacingKm;

    /// <summary>A strait between two coasts. The attacker wins by holding the narrows.</summary>
    public static Theatre Strait() => new Theatre
    {
        Name = "The strait",
        Zones = new[] { "Enemy port", "Approaches", "The narrows", "Home waters", "Home port" },
        AttackerPort = 0,
        DefenderPort = 4,
        Goal = 2,
        // About the width of the Strait of Hormuz region from coast to coast, split into four steps.
        ZoneSpacingKm = 100,
    };

    public double DistanceKm(int a, int b) => System.Math.Abs(a - b) * ZoneSpacingKm;

    /// <summary>The next zone from one towards another.</summary>
    public int Towards(int from, int to) => from < to ? from + 1 : from > to ? from - 1 : from;

    public bool IsPort(int zone) => zone == AttackerPort || zone == DefenderPort;

    /// <summary>Zones where shore batteries can stand: those off the defender's coast.</summary>
    public bool IsCoastal(int zone) => zone >= Goal;
}
