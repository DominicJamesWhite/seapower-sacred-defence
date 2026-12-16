using System;
using System.Linq;

namespace SacredDefence;

/// <summary>An airway over a place that airliners fly across without landing there, with the flights a day along it, from
/// tools/airways.csv.</summary>
public class Airway
{
    public string Place, Name, Counts, Source;
    public int Year;
    /// <summary>Flights a day along the airway, both directions together, on a day it is flown.</summary>
    public double PerDay;
    /// <summary>The dates it is flown, as ranges MM-DD..MM-DD;...; empty for all year.</summary>
    public string Active = "";
    /// <summary>Where the airway crosses the edges of the place's box, one end each.</summary>
    public (double lat, double lon) From, To;

    /// <summary>Airliners on the airway at this time, against its daily rate: none out of season, and through the day
    /// the shape of Dulles, a hub open all night, as for an airport open all night. A design choice: overflights are
    /// long-haul flights timed by the hubs at each end.</summary>
    public double AirFactor(DateTime t)
    {
        if (!Timing.InRanges(Active, t)) return 0;
        return Timing.Dulles[t.Hour] / Timing.Dulles.Sum() * 24;
    }
}

public static partial class AirwayData
{
    /// <summary>A place's airways that have a sourced count of flights.</summary>
    public static Airway[] For(string place) => place == null ? Array.Empty<Airway>() : All.Where(a => a.Place == place).ToArray();
}

public partial class Campaign
{
    /// <summary>The airways over the place.</summary>
    public Airway[] Airways => AirwayData.For(Theatre.Place?.Name);
}
