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
    /// <summary>The share of its sailings by tankers, or NaN if no source gives it.</summary>
    public double TankerShare = double.NaN;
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
    /// <summary>The share of its calls by tankers, or NaN if no source gives it.</summary>
    public double TankerShare = double.NaN;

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

    /// <summary>The lane ends of a place that open onto sea beyond the map, counted or not.</summary>
    public static (double lat, double lon)[] EntriesFor(string place) =>
        place == null ? Array.Empty<(double, double)>() : Entries.Where(e => e.place == place).Select(e => (e.lat, e.lon)).ToArray();
}

/// <summary>Who a merchant ship trades with, from its route: a port on the defender's coast, one on the attacker's, or
/// neither, on a lane through the place. An intruder is a ship of through traffic that sails into a declared exclusion
/// zone.</summary>
public enum Trade { Through, Defender, Attacker, Intruder }

/// <summary>A side's declared measure against shipping.</summary>
public enum Closure
{
    None,
    /// <summary>Ships bound for or leaving the enemy's ports are stopped, of every flag. Others sail on.</summary>
    Blockade,
    /// <summary>A blockade, and through traffic is kept out too. Only the declaring side's own trade sails.</summary>
    Exclusion,
}

/// <summary>
/// Merchant traffic in war, and the outside pressure it brings.
/// <list type="bullet">
/// <item>Each ship trades with the defender, the attacker or neither (Trade), by its route. The defender's and the
/// attacker's trade are each side's own: ships bound for or leaving its ports.</item>
/// <item>Sailing: in peace every normal sailing sails. In war a share of each kind stays away. A side's declared blockade
/// keeps most of the enemy's trade away while the side controls a lane area alone; an exclusion zone keeps through traffic
/// away too. Ships hit keep more of their own kind away, and a hit on through traffic keeps every kind away, as insurers
/// rate the whole area. Mines keep away the share they would sink.</item>
/// <item>Income, will and support: each side's income from trade falls with the share of its trade that does not sail,
/// and the defender's support and the attacker's will wear with that income lost, as with sites' income.</item>
/// <item>Pressure: outside powers press for a ceasefire in step with the trade that does not sail: through traffic in
/// full, the two sides' own trade at Tuning.BelligerentTradePressure. A blockade so builds less than an exclusion zone.</item>
/// <item>Blame: suppliers turn against a side that hits merchant ships, less for enemy trade under its own declared
/// blockade, and against a side whose declaration keeps ships away, each day.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Each side's declared measure against shipping.</summary>
    public Closure PlayerClosure, NeighbourClosure;
    /// <summary>The share of each kind of sailing kept away by ships hit, by Trade: through, defender, attacker.</summary>
    public readonly double[] Deterred = new double[3];
    /// <summary>Merchant ships hit by each side's forces.</summary>
    public int PlayerMerchantHits, NeighbourMerchantHits;

    /// <summary>The place's lanes that have a sourced count of sailings.</summary>
    public Lane[] Lanes => TrafficData.For(Theatre.Place?.Name);
    /// <summary>Where ships bound for the place's ports come in: the lane ends that open onto sea beyond the map.</summary>
    public (double lat, double lon)[] SeaEntries => TrafficData.EntriesFor(Theatre.Place?.Name);
    /// <summary>The place's commercial ports with their port calls, both sides'.</summary>
    public TradePort[] TradePorts => PortData.For(Theatre.Place?.Name);
    /// <summary>Whether a commercial port is the defender's: the place's PlayerIsA names the defender's coast.</summary>
    public bool IsDefenderPort(TradePort p) => Theatre.Place != null && p.SideA == Theatre.Place.PlayerIsA;
    /// <summary>Whether a commercial port is the human's: the defender's when the human defends, the attacker's when it
    /// attacks.</summary>
    public bool IsHumanPort(TradePort p) => Theatre.Place != null && IsDefenderPort(p) != PlayAttacker;
    /// <summary>Whose trade the ships to and from a port are.</summary>
    public Trade TradeOf(TradePort p) => IsDefenderPort(p) ? Trade.Defender : Trade.Attacker;
    /// <summary>A side's own trade.</summary>
    public Trade TradeOf(Side side) => side == Player ? Trade.Defender : Trade.Attacker;
    /// <summary>The side whose own trade a kind is, or null for through traffic and intruders.</summary>
    public Side OwnerOf(Trade t) => t == Trade.Defender ? Player : t == Trade.Attacker ? Neighbour : null;

    public Closure ClosureBy(Side side) => side == Player ? PlayerClosure : NeighbourClosure;

    /// <summary>Real sailings a day of each kind in a normal day of trade: lanes for through traffic, each side's ports for
    /// its trade.</summary>
    public double TradePerDay(Trade t) => t == Trade.Through || t == Trade.Intruder
        ? Lanes.Sum(l => l.PerDay)
        : TradePorts.Where(p => TradeOf(p) == t).Sum(p => p.PerDay);

    /// <summary>The share of a kind of sailing that sails today.</summary>
    public double SailingShareOf(Trade t)
    {
        if (!AtWar) return 1;
        int k = t == Trade.Intruder ? 0 : (int)t;
        return (1 - StoppedShare(t)) * (1 - Deterred[k]) * (1 - OwnTradeLost);
    }

    /// <summary>The share of all normal sailings that sail today, each kind in its real share.</summary>
    public double SailingShare
    {
        get
        {
            var kinds = new[] { Trade.Through, Trade.Defender, Trade.Attacker };
            double all = kinds.Sum(TradePerDay);
            return all <= 0 ? SailingShareOf(Trade.Through) : kinds.Sum(t => TradePerDay(t) * SailingShareOf(t)) / all;
        }
    }

    /// <summary>The share of a side's trade that sails today: its ports' trade, and for the defender whose trade passes
    /// through the place, the through traffic too. 1 where it has none on the map.</summary>
    public double TradeSailing(Side side)
    {
        var kinds = new List<Trade> { TradeOf(side) };
        if (side == Player && Theatre.SeaAreas.Any(a => Theatre.Areas[a].Trade)) kinds.Add(Trade.Through);
        double all = kinds.Sum(TradePerDay);
        return all <= 0 ? 1 : kinds.Sum(t => TradePerDay(t) * SailingShareOf(t)) / all;
    }

    /// <summary>The share of a side's income lost with its trade: Tuning.TradeIncomeShare of the share that does not sail.
    /// A distant power's income comes from home.</summary>
    public double TradeIncomeLost(Side side) => side == Neighbour && Distant ? 0 : (1 - TradeSailing(side)) * Tuning.TradeIncomeShare;

    /// <summary>The share of a kind of sailing that declarations keep away today.</summary>
    public double StoppedShare(Trade t)
    {
        double sail = 1;
        foreach (var side in new[] { Player, Neighbour }) sail *= 1 - StoppedBy(side, t);
        return 1 - sail;
    }

    /// <summary>The share of a kind of sailing a side's declaration keeps away today: Tuning.ClosureStops of what it
    /// covers, while the side controls any of the place's lane areas alone, so it can sink what sails; none while it
    /// controls none.</summary>
    public double StoppedBy(Side side, Trade t)
    {
        var closure = ClosureBy(side);
        if (closure == Closure.None || !Enforces(side)) return 0;
        bool covered = t == Trade.Through || t == Trade.Intruder ? closure == Closure.Exclusion : OwnerOf(t) == Enemy(side);
        return covered ? Tuning.ClosureStops : 0;
    }

    /// <summary>Whether a side controls any of the place's lane areas alone, so its declaration holds.</summary>
    public bool Enforces(Side side)
    {
        var holds = side == Player ? Control.Player : Control.Neighbour;
        return Theatre.Place != null && Theatre.Place.Lanes.Any(a => Controls.GetValueOrDefault(a) == holds);
    }

    /// <summary>Whether the place has shipping lanes to close.</summary>
    public bool HasLanes => Theatre.Place != null && Theatre.Place.Lanes.Length > 0;

    /// <summary>Campaign minute when an exclusion zone was first declared, or NaN if none.</summary>
    public double ExclusionDeclaredMinute { get; private set; } = double.NaN;

    /// <summary>Declares a blockade of the enemy's ports, or an exclusion zone over the place's lanes, or raises a blockade
    /// to an exclusion zone. A war measure, and it holds for the rest of the war. Returns why not, or null.</summary>
    public string Declare(Side side, Closure closure)
    {
        if (!AtWar) return "Only in war.";
        if (!HasLanes) return "This map has no shipping lanes.";
        if (closure == Closure.None || ClosureBy(side) >= closure) return "Already declared.";
        if (side == Player) PlayerClosure = closure; else NeighbourClosure = closure;
        if (closure == Closure.Exclusion && double.IsNaN(ExclusionDeclaredMinute)) ExclusionDeclaredMinute = NowMinutes;
        Say($"{(side == Human ? "Declared" : side == Neighbour ? AttackerName(true) + " declares" : DefenderName + " declares")}: "
            + (closure == Closure.Blockade ? "blockade of the enemy's ports." : "exclusion zone over the shipping lanes."), LogKind.War);
        return null;
    }

    /// <summary>A side's forces have hit merchant ships of a kind. Insurers keep more of that kind away, all kinds for
    /// through traffic, and suppliers turn against the side: less for enemy trade under its own declaration, and for
    /// intruders in its exclusion zone.</summary>
    public void MerchantHit(Side side, Trade t, int hits)
    {
        if (hits <= 0) return;
        if (side == Player) PlayerMerchantHits += hits; else NeighbourMerchantHits += hits;
        double keep = Math.Pow(1 - Tuning.DeterredPerHit, hits);
        foreach (int k in t == Trade.Through ? new[] { 0, 1, 2 } : t == Trade.Intruder ? new[] { 0 } : new[] { (int)t })
            Deterred[k] = 1 - (1 - Deterred[k]) * keep;
        double blame = t == Trade.Intruder && ClosureBy(side) == Closure.Exclusion ? Tuning.IntruderHitBlame
                     : OwnerOf(t) == Enemy(side) && ClosureBy(side) != Closure.None ? Tuning.BlockadeHitBlame : 1;
        Blame(side, hits * Tuning.MerchantHitIllwill * blame);
        string whose = t == Trade.Through ? "through traffic" : t == Trade.Intruder ? "intruders" : OwnerOf(t) == side ? "own trade" : "enemy trade";
        Say($"Merchant ships hit: {hits}, {whose}, by {(side == Human ? "your forces" : "enemy forces")}.", LogKind.War);
    }

    static string Plural(int n, string what) => n == 1 ? $"a {what}" : $"{n} {what}s";

    /// <summary>Suppliers outside the region think worse of a side.</summary>
    void Blame(Side side, double amount)
    {
        foreach (var s in Suppliers.All.Where(s => s != Suppliers.Local))
            side.Relations[s] = Math.Max(-1, side.RelationWith(s) - amount);
    }

    /// <summary>The share of normal trade that does not sail, as outside powers weigh it: through traffic in full, the two
    /// sides' own trade at Tuning.BelligerentTradePressure, each kind in its real share.</summary>
    public double TradeNotSailing
    {
        get
        {
            var kinds = new[] { Trade.Through, Trade.Defender, Trade.Attacker };
            double all = kinds.Sum(TradePerDay);
            if (all <= 0) return 1 - SailingShareOf(Trade.Through);
            return kinds.Sum(t => TradePerDay(t) * (1 - SailingShareOf(t)) * (t == Trade.Through ? 1 : Tuning.BelligerentTradePressure)) / all;
        }
    }

    /// <summary>A day of merchant traffic in war: pressure grows with the trade that does not sail, each side is blamed for
    /// the sailings its declaration keeps away, and the fear from past hits fades.</summary>
    void TradeDay()
    {
        Pressure += TradeNotSailing / Tuning.DaysToCeasefire;
        foreach (var side in new[] { Player, Neighbour })
        {
            double through = StoppedBy(side, Trade.Through), enemy = StoppedBy(side, TradeOf(Enemy(side)));
            if (through + enemy > 0) Blame(side, (through + enemy * Tuning.BlockadeHitBlame) * Tuning.MiningIllwillPerDay);
        }
        for (int k = 0; k < Deterred.Length; k++) Deterred[k] *= Math.Pow(0.5, 1.0 / Tuning.DeterredHalfLifeDays);
    }

    /// <summary>A computer attacker whose plan is a blockade declares one on the first day, if the place has lanes. It does
    /// not declare an exclusion zone: that stops through traffic too, which does not help it win and brings outside powers
    /// to force a ceasefire sooner.</summary>
    void ComputerClosesLanes()
    {
        if (!PlayAttacker && WarPlan == Plan.Blockade && NeighbourClosure == Closure.None && HasLanes) Declare(Neighbour, Closure.Blockade);
    }
}
