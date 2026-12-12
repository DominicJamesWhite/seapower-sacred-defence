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

    // ---------- War stocks ----------

    /// <summary>What it costs to fill every magazine of a side's units from one supplier once, in one weapon class.</summary>
    static double OneReload(Side side, WeaponClass c, string supplier) =>
        side.Afloat.Where(u => u.Item.Supplier == supplier).Sum(u => u.Item.LoadOf(c) * u.Item.RoundPriceOf(c));

    /// <summary>The suppliers whose units a side has afloat.</summary>
    static IEnumerable<string> FleetSuppliers(Side side) => side.Afloat.Select(u => u.Item.Supplier).Distinct();

    void StartStocks(Side side)
    {
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
            foreach (var s in FleetSuppliers(side))
                side.Stock[(c, s)] = OneReload(side, c, s) * Tuning.StartingStockReloads;
    }

    /// <summary>
    /// Orders missiles of a weapon class for the war stock, by value. The money is split between the suppliers whose units
    /// fire that class, by what one reload of each supplier's units costs. A supplier that refuses to sell or has stopped
    /// spare parts sends nothing, and its share is not spent. The rounds arrive after the delivery time.
    /// </summary>
    public string OrderStock(Side side, WeaponClass c, double value)
    {
        if (value <= 0) return "Nothing to order.";
        if (side.Treasury < value) return $"You have {Money(side.Treasury)}.";
        var shares = FleetSuppliers(side).Select(s => (s, reload: OneReload(side, c, s))).Where(x => x.reload > 0).ToList();
        double total = shares.Sum(x => x.reload);
        if (total <= 0) return "No unit of yours fires that kind of weapon.";
        var open = shares.Where(x => side.WillSupply(x.s)).ToList();
        if (open.Count == 0) return $"No supplier will send them: {string.Join(", ", shares.Select(x => x.s))}.";
        foreach (var (s, reload) in open) OrderStock(side, c, s, value * reload / total);
        var shut = shares.Where(x => !side.WillSupply(x.s)).Select(x => x.s).ToList();
        return shut.Count == 0 || side != Human ? null : $"Ordered, except from {string.Join(", ", shut)}, which will not send them.";
    }

    /// <summary>Orders missiles of a weapon class from one supplier, by value. Returns why not, or null.</summary>
    public string OrderStock(Side side, WeaponClass c, string supplier, double value)
    {
        if (value <= 0) return "Nothing to order.";
        if (!side.WillSupply(supplier)) return $"{supplier} will not send them.";
        if (side.Treasury < value) return $"You have {Money(side.Treasury)}.";
        side.Treasury -= value;
        side.SpentOnMissiles += value;
        side.StockOrders.Add(new StockOrder { Class = c, Supplier = supplier, Value = value, MonthsLeft = Tuning.StockDeliveryMonths });
        return null;
    }

    /// <summary>Tops a side's stock up to a number of reloads of its current fleet, supplier by supplier, as far as money
    /// allows and suppliers will send.</summary>
    public void TopUpStock(Side side, double reloads, double keep)
    {
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
            foreach (var s in FleetSuppliers(side).ToList())
            {
                if (!side.WillSupply(s)) continue;
                double coming = side.StockOrders.Where(o => o.Class == c && o.Supplier == s).Sum(o => o.Value);
                double want = OneReload(side, c, s) * reloads - side.StockOf(c, s) - coming;
                if (want > 0) OrderStock(side, c, s, Math.Min(want, Math.Max(0, side.Treasury - keep)));
            }
    }

    void DeliverStock(Side side, int months)
    {
        foreach (var o in side.StockOrders.ToList())
        {
            o.MonthsLeft -= months;
            if (o.MonthsLeft > 0) continue;
            side.StockOrders.Remove(o);
            side.Stock[(o.Class, o.Supplier)] = side.StockOf(o.Class, o.Supplier) + o.Value;
        }
    }
}
