using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>A shipping lane of a place, with the merchant sailings along it, from tools/sailings.csv.</summary>
public class Lane
{
    public string Place, Counts, Source;
    public int Index, Year;
    /// <summary>Merchant sailings a day along the lane, both directions together unless it is one way.</summary>
    public double PerDay;
    /// <summary>Ships use the lane only in the order of its points, as in one lane of a traffic separation scheme.</summary>
    public bool OneWay;
    public (double lat, double lon)[] Points;
}

/// <summary>One of a side's main commercial ports at a place, with its sourced trading-ship port calls a year.</summary>
public class TradePort
{
    public string Place, Name, Counts, Source;
    /// <summary>Whether the port is on side A's coast, as in tools/places.py.</summary>
    public bool SideA;
    public double Lat, Lon, CallsYear;
    public int Year;

    /// <summary>Passages a day, in and out together: each call is one passage in and one out.</summary>
    public double PerDay => CallsYear * 2 / 365;
}

public static partial class PortData
{
    /// <summary>A place's commercial ports that have a sourced count of port calls.</summary>
    public static TradePort[] For(string place) => place == null ? Array.Empty<TradePort>() : All.Where(p => p.Place == place).ToArray();
}

public static partial class TrafficData
{
    /// <summary>A place's lanes that have a sourced count of sailings.</summary>
    public static Lane[] For(string place) => place == null ? Array.Empty<Lane>() : All.Where(l => l.Place == place).ToArray();
}

/// <summary>
/// Merchant traffic in war, and the outside pressure it brings.
/// <list type="bullet">
/// <item>Sailing: in peace every normal sailing sails. In war a share stays away: ships hit near the lanes keep some
/// away, a closed lane keeps most away, and mines keep away the share they would sink.</item>
/// <item>Pressure: outside powers press for a ceasefire in step with the share of sailings that do not sail. A war that
/// leaves trade alone builds none.</item>
/// <item>Blame: suppliers turn against the side that hits merchant ships or closes the lanes.</item>
/// <item>Income: the defender's trade passes along the lanes, so its income falls with the share that does not sail.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>The side that has declared the place's shipping lanes closed, or null.</summary>
    public Side LanesClosedBy;
    /// <summary>The share of sailings kept away by ships hit near the lanes.</summary>
    public double Deterred;
    /// <summary>Merchant ships hit by each side's forces, and by the human's.</summary>
    public int PlayerMerchantHits, NeighbourMerchantHits;

    /// <summary>The place's lanes that have a sourced count of sailings.</summary>
    public Lane[] Lanes => TrafficData.For(Theatre.Place?.Name);
    /// <summary>The place's commercial ports with their port calls, both sides'.</summary>
    public TradePort[] TradePorts => PortData.For(Theatre.Place?.Name);
    /// <summary>Whether a commercial port is the human's.</summary>
    public bool IsHumanPort(TradePort p) => Theatre.Place != null && p.SideA == Theatre.Place.PlayerIsA;

    /// <summary>The share of normal merchant sailings that sail today.</summary>
    public double SailingShare => !AtWar ? 1
        : (LanesClosedBy != null ? 1 - Tuning.ClosureStops : 1) * (1 - Deterred) * (1 - OwnTradeLost);

    /// <summary>Declares the shipping lanes closed, a war measure. Most merchant ships stay away at once, but outside
    /// pressure grows fast and suppliers turn against the side that closed them.</summary>
    public string CloseLanes(Side side)
    {
        if (!AtWar) return "Shipping lanes can only be closed in war.";
        if (LanesClosedBy != null) return LanesClosedBy == side ? "You have already closed the shipping lanes." : "The enemy has already closed the shipping lanes.";
        LanesClosedBy = side;
        Say(side == Human ? "You declare the shipping lanes closed. Most merchant ships stay away. Outside powers protest."
                          : $"{(side == Neighbour ? AttackerName(true) : DefenderName)} declares the shipping lanes closed. Most merchant ships stay away.",
            LogKind.War);
        return null;
    }

    /// <summary>A side's forces have hit merchant ships. Insurers keep more ships away, and suppliers turn against it.</summary>
    public void MerchantHit(Side side, int hits)
    {
        if (hits <= 0) return;
        if (side == Player) PlayerMerchantHits += hits; else NeighbourMerchantHits += hits;
        Deterred = 1 - (1 - Deterred) * Math.Pow(1 - Tuning.DeterredPerHit, hits);
        Blame(side, hits * Tuning.MerchantHitIllwill);
        Say(side == Human ? $"Your forces hit {Plural(hits, "merchant ship")}. Insurers raise their rates; suppliers protest."
                          : $"Enemy forces hit {Plural(hits, "merchant ship")}. Insurers raise their rates.", LogKind.War);
    }

    static string Plural(int n, string what) => n == 1 ? $"a {what}" : $"{n} {what}s";

    /// <summary>Suppliers outside the region think worse of a side.</summary>
    void Blame(Side side, double amount)
    {
        foreach (var s in Suppliers.All.Where(s => s != Suppliers.Local))
            side.Relations[s] = Math.Max(-1, side.RelationWith(s) - amount);
    }

    /// <summary>A day of merchant traffic in war: pressure grows with the sailings that do not sail, the side that closed
    /// the lanes is blamed, and the fear from past hits fades.</summary>
    void TradeDay()
    {
        Pressure += (1 - SailingShare) / Tuning.DaysToCeasefire;
        if (LanesClosedBy != null) Blame(LanesClosedBy, Tuning.ClosureStops * Tuning.MiningIllwillPerDay);
        Deterred *= Math.Pow(0.5, 1.0 / Tuning.DeterredHalfLifeDays);
    }

    /// <summary>A computer attacker whose plan is a blockade closes the lanes on the first day, as Iran's Revolutionary
    /// Guard declared the Strait of Hormuz closed within hours of the first strikes in 2026.</summary>
    void ComputerClosesLanes()
    {
        if (!PlayAttacker && WarPlan == Plan.Blockade && LanesClosedBy == null) CloseLanes(Neighbour);
    }
}
