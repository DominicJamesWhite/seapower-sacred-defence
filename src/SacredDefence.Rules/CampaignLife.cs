using System;
using System.Linq;

namespace SacredDefence;

public enum LifeKind { Fishing, Airport, Whale }

/// <summary>A sign of civilian life at a place, from tools/life.csv: a fishing port, a civil airport or a whale.</summary>
public class Life
{
    public string Place, Name, Basis, Source;
    public LifeKind Kind;
    /// <summary>Where it is. A fishing row with no port has no position: its boats are already at sea.</summary>
    public double Lat, Lon;
    /// <summary>Fishing: boats, as Basis says. Airport: aircraft movements a year.</summary>
    public double Count;
    public int Year;

    public bool HasPlace => !double.IsNaN(Lat) && !double.IsNaN(Lon);

    /// <summary>Fishing boats at sea on a day. A source that counts the fleet, not the boats out, is cut by the share at sea.</summary>
    public double BoatsAtSea => Basis == "fleet" ? Count * Tuning.FleetAtSeaShare : Count;

    /// <summary>Fishing boats on the map at once, before war cuts them.</summary>
    public int MapBoats => Math.Min(Tuning.MapBoatsPerPort, (int)Math.Ceiling(BoatsAtSea / Tuning.BoatsPerMapBoat));

    /// <summary>Airliners on the map a day, arriving and leaving together, before war cuts them.</summary>
    public double MapFlightsPerDay => Count / 365 / Tuning.MovementsPerMapFlight;
}

public static partial class LifeData
{
    public static Life[] For(string place) => place == null ? Array.Empty<Life>() : All.Where(l => l.Place == place).ToArray();
}

public partial class Campaign
{
    /// <summary>This place's fishing ports, airports and whales.</summary>
    public Life[] Life => LifeData.For(Theatre.Place?.Name);

    /// <summary>The share of fishing boats that go out. In war it follows the share of merchant sailings: a design choice,
    /// as no source gives the fall in fishing in a war.</summary>
    public double FishingShare => SailingShare;

    /// <summary>The share of civil flights that fly. In war it falls to the share Dubai kept in March 2026.</summary>
    public double FlightShare => AtWar ? Tuning.WarFlightShare : 1;
}
