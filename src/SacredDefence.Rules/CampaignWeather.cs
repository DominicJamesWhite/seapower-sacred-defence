using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Weather and stocks.
/// <list type="bullet">
/// <item>Each day, in peace and war, has a sea state, drawn from how often rough seas occur in the theatre in that month. In rough seas
/// (sea state 6, waves over 4 m) small craft cannot sail or fight, helicopters cannot fly from ships, troops cannot land,
/// and ships fight at 70% of their strength. In severe seas (sea state 7, waves over 6 m) ships fight at 5%.</item>
/// <item>Missiles come from a side's war stock, bought in peace. Rearming draws on it. New stock takes months to arrive.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Today's sea state at sea: 0 for moderate or calmer, 6 for rough, 7 for severe.</summary>
    public int SeaState;

    /// <summary>The month of the year, from 0 for January.</summary>
    int MonthOfYear => (Month + WarDay / 30) % 12;

    Random weatherRng;
    /// <summary>Peace draws its weather apart from the campaign's other draws, so the months the console runs give the
    /// same campaign.</summary>
    Random PeaceWeatherRng => weatherRng ??= new Random(Seed ^ 0x3EA7);

    /// <summary>Draws the day's sea state. In peace it uses its own draws.</summary>
    void DrawWeather()
    {
        var rng = Phase == Phase.Peace ? PeaceWeatherRng : this.rng;
        // Weather lasts: each day keeps yesterday's sea state by chance, or draws afresh. This leaves the share of rough days
        // unchanged.
        int was = SeaState;
        if (rng.NextDouble() < Tuning.WeatherPersistence) return;
        var (rough, severe) = Theatre.RoughSeas(MonthOfYear);
        double roll = rng.NextDouble();
        SeaState = roll < severe ? 7 : roll < rough ? 6 : 0;
        if (SeaState != was)
            Say(SeaState == 7 ? "A storm: severe seas. Ships can barely fight, and small craft stay in shelter."
                : SeaState == 6 ? "Rough seas. Small craft stay in shelter, ships' helicopters cannot fly and troops cannot land."
                : "The seas calm.", LogKind.Weather);
    }

    public bool Rough => SeaState >= 6;

    /// <summary>The share of its strength a ship fights with in today's seas, from a Royal Navy table of fighting
    /// capability lost by sea state (tools/research/limits-other.md).</summary>
    public double WeatherFactor => SeaState >= 7 ? 1 - Tuning.SevereSeaLoss : SeaState >= 6 ? 1 - Tuning.RoughSeaLoss : 1;

    // ---------- War stocks ----------

    /// <summary>What it costs to fill every magazine of a side's units once, by weapon class.</summary>
    static double OneReload(Side side, WeaponClass c) => side.Afloat.Sum(u => u.Item.LoadOf(c) * u.Item.RoundPriceOf(c));

    void StartStocks(Side side)
    {
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
            side.Stock[c] = OneReload(side, c) * Tuning.StartingStockReloads;
    }

    /// <summary>Orders missiles for the war stock, by value. They arrive after the delivery time.</summary>
    public string OrderStock(Side side, WeaponClass c, double value)
    {
        if (value <= 0) return "Nothing to order.";
        if (side.Treasury < value) return $"You have {Money(side.Treasury)}.";
        side.Treasury -= value;
        side.SpentOnMissiles += value;
        side.StockOrders.Add(new StockOrder { Class = c, Value = value, MonthsLeft = Tuning.StockDeliveryMonths });
        return null;
    }

    /// <summary>Tops a side's stock up to a number of reloads of its current fleet, as far as money allows.</summary>
    public void TopUpStock(Side side, double reloads, double keep)
    {
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
        {
            double coming = side.StockOrders.Where(o => o.Class == c).Sum(o => o.Value);
            double want = OneReload(side, c) * reloads - side.Stock.GetValueOrDefault(c) - coming;
            if (want > 0) OrderStock(side, c, Math.Min(want, Math.Max(0, side.Treasury - keep)));
        }
    }

    void DeliverStock(Side side, int months)
    {
        foreach (var o in side.StockOrders.ToList())
        {
            o.MonthsLeft -= months;
            if (o.MonthsLeft > 0) continue;
            side.StockOrders.Remove(o);
            side.Stock[o.Class] = side.Stock.GetValueOrDefault(o.Class) + o.Value;
        }
    }
}
