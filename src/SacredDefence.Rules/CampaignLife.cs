using System;
using System.Linq;

namespace SacredDefence;

public enum LifeKind { Fishing, Airport, Whale }

/// <summary>A sign of civilian life at a place, from tools/life.csv: a fishing port, a civil airport or a whale.</summary>
public class Life
{
    public string Place, Name, Basis, Source;
    /// <summary>Timing, from tools/timing.csv: an airport's hours (HH:MM-HH:MM or 24h), the hours boats leave (HH-HH), the
    /// days they fish (1 Monday to 7 Sunday), and the date ranges (MM-DD..MM-DD;...) when boats fish or whales are there.
    /// Empty means no pattern.</summary>
    public string Open = "", Depart = "", Weekdays = "", Active = "", TimingSource = "";
    /// <summary>How long a fishing trip lasts; the share of days a boat fishes, in place of Tuning.FleetAtSeaShare; and the
    /// country's Eurocontrol seasonality index for an airport. NaN where no source gives one.</summary>
    public double TripHours = double.NaN, DaysOut = double.NaN, SeasonIndex = double.NaN;
    public LifeKind Kind;
    /// <summary>Where it is. A fishing row with no port has no position: its boats are already at sea.</summary>
    public double Lat, Lon;
    /// <summary>Fishing: boats, as Basis says. Airport: aircraft movements a year, or passengers a year where Basis is
    /// passengers_year.</summary>
    public double Count;
    public int Year;

    public bool HasPlace => !double.IsNaN(Lat) && !double.IsNaN(Lon);

    /// <summary>Fishing boats at sea on a day. A source that counts the fleet, not the boats out, is cut by the share at sea.</summary>
    public double BoatsAtSea => Basis == "fleet" ? Count * (double.IsNaN(DaysOut) ? Tuning.FleetAtSeaShare : DaysOut) : Count;

    /// <summary>Fishing boats on the map at once, before war cuts them.</summary>
    public int MapBoats => Math.Min(Tuning.MapBoatsPerPort, (int)Math.Ceiling(BoatsAtSea / Tuning.BoatsPerMapBoat));

    /// <summary>An airport's aircraft movements a year: as its source gives them, or from its passengers.</summary>
    public double MovementsPerYear => Basis == "passengers_year" ? Count / Tuning.PassengersPerMovement : Count;

    /// <summary>Whether boats fish, or whales are there, on this date.</summary>
    public bool InSeason(DateTime t) => Timing.InRanges(Active, t);

    /// <summary>
    /// Airliners at this airport at this time, against the day's average rate. The hour follows a sourced day: an airport
    /// open all night follows Dulles, a hub with waves of flights, and the rest follow Reagan National, which has night noise
    /// rules (a design choice). Hours the airport is shut get none, and the day's total is kept. A country with a
    /// Eurocontrol seasonality index swings round the year with it.
    /// </summary>
    public double AirFactor(DateTime t)
    {
        bool allNight = Open == "24h";
        var day = allNight ? Timing.Dulles : Timing.Reagan;
        var (from, to) = Timing.Hours(allNight ? "" : Open);
        double Share(int h) => Timing.OpenAt(from, to, h) ? day[h] : 0;
        double total = Enumerable.Range(0, 24).Sum(Share);
        double hour = total <= 0 ? 1 : Share(t.Hour) / total * 24;
        return hour * Timing.MonthFactor(SeasonIndex, t);
    }

    /// <summary>
    /// Fishing boats leaving at this time, against the day's average: none out of season or on a day they do not fish, and
    /// all of a day's departures inside the hours boats leave, where a source gives them.
    /// </summary>
    public double BoatFactor(DateTime t)
    {
        if (!InSeason(t)) return 0;
        int weekday = t.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)t.DayOfWeek;
        if (Weekdays.Length > 0 && !Weekdays.Contains(weekday.ToString())) return 0;
        if (Depart.Length == 0) return 1;
        var parts = Depart.Split('-');
        int from = int.Parse(parts[0]), to = int.Parse(parts[1]);
        int hours = (to - from + 24) % 24;
        return hours > 0 && Timing.OpenAt(from * 60, to * 60, t.Hour) ? 24.0 / hours : 0;
    }
}

/// <summary>Sourced daily and yearly patterns of civil traffic, from tools/research/civil-timing.md.</summary>
public static class Timing
{
    /// <summary>Share of a day's movements in each hour at Reagan National, Washington, 2017, worked out from the hourly
    /// counts in the Metropolitan Washington Airports Authority's 2017 noise report.</summary>
    public static readonly double[] Reagan =
        { 0.5, 0.1, 0.0, 0.0, 0.0, 0.3, 3.4, 5.7, 5.5, 6.0, 6.7, 5.3, 6.2, 5.9, 6.2, 6.6, 6.3, 6.2, 6.3, 5.6, 6.1, 4.5, 4.4, 1.9 };

    /// <summary>The same for Dulles, Washington, an international hub, 2017.</summary>
    public static readonly double[] Dulles =
        { 0.9, 0.5, 0.3, 0.1, 0.3, 1.1, 2.9, 4.4, 6.9, 3.3, 3.7, 6.5, 6.3, 4.9, 4.9, 8.3, 7.0, 9.6, 6.1, 4.4, 5.6, 3.5, 5.9, 2.5 };

    /// <summary>Opening hours as minutes after midnight, or (0, 1440) for none given.</summary>
    public static (int from, int to) Hours(string open)
    {
        if (string.IsNullOrEmpty(open) || open == "24h") return (0, 24 * 60);
        var p = open.Split('-');
        static int M(string hm) { var x = hm.Split(':'); return int.Parse(x[0]) * 60 + int.Parse(x[1]); }
        return (M(p[0]), M(p[1]));
    }

    /// <summary>Whether most of an hour lies inside opening hours, which may run past midnight.</summary>
    public static bool OpenAt(int from, int to, int hour)
    {
        if (to - from >= 24 * 60) return true;
        int mid = hour * 60 + 30;
        return from <= to ? mid >= from && mid < to : mid >= from || mid < to;
    }

    /// <summary>
    /// A month's traffic against the year's average, for a country with a Eurocontrol seasonality index: a smooth swing
    /// with its peak in mid-August and its low in mid-February, as wide as the index. The shape is a design choice that
    /// matches Greece, the one country with both ends given: August 147 and January 59 against 100, index 88.
    /// </summary>
    public static double MonthFactor(double index, DateTime t)
    {
        if (double.IsNaN(index)) return 1;
        double months = (t.DayOfYear - 227) / 365.25 * 12;
        return 1 + index / 200 * Math.Cos(2 * Math.PI * months / 12);
    }

    /// <summary>Whether a date falls in any of the ranges MM-DD..MM-DD;... Ranges may run past the new year. Empty means
    /// all year.</summary>
    public static bool InRanges(string ranges, DateTime t)
    {
        if (string.IsNullOrEmpty(ranges)) return true;
        int today = t.Month * 100 + t.Day;
        foreach (var r in ranges.Split(';'))
        {
            var p = r.Split(new[] { ".." }, StringSplitOptions.None);
            int a = MonthDay(p[0]), b = MonthDay(p[1]);
            if (a <= b ? today >= a && today <= b : today >= a || today <= b) return true;
        }
        return false;
    }

    static int MonthDay(string md) { var x = md.Split('-'); return int.Parse(x[0]) * 100 + int.Parse(x[1]); }

    /// <summary>A lane's sailings now against its yearly average: higher in its busy weeks, lower in the rest, so the
    /// year's total is kept.</summary>
    public static double LaneFactor(Lane lane, DateTime t)
    {
        foreach (var s in LifeData.LaneSeasons)
        {
            if (s.Place != lane.Place || s.Lane != lane.Index) continue;
            int busyDays = Enumerable.Range(0, 365).Count(d => InRanges(s.Active, new DateTime(2023, 1, 1).AddDays(d)));
            double share = busyDays / 365.0, average = share * s.Ratio + (1 - share);
            return (InRanges(s.Active, t) ? s.Ratio : 1) / average;
        }
        return 1;
    }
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
