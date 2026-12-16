using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Sky cover matching Sea Power's cloud presets.</summary>
public enum SkyState { Clear, Scattered, Broken, Overcast }

/// <summary>Atmospheric obscuration affecting visual sensors and air operations.</summary>
public enum WeatherObscuration { None, Rain, LowVis }

/// <summary>Eight-point compass wind direction matching Sea Power's CloudsManager.WindDirection.</summary>
public enum CompassDir { N, NE, E, SE, S, SW, W, NW }

/// <summary>Synoptic weather state for a 6-hour epoch.</summary>
public readonly struct WeatherState
{
    public readonly int SeaState;
    public readonly SkyState Sky;
    public readonly WeatherObscuration Obscuration;
    public readonly CompassDir Wind;
    public readonly int WindKnots;

    public WeatherState(int seaState, SkyState sky, WeatherObscuration obscuration, CompassDir wind, int windKnots)
    {
        SeaState = seaState;
        Sky = sky;
        Obscuration = obscuration;
        Wind = wind;
        WindKnots = windKnots;
    }

    public bool Rough => SeaState >= 6;
    public bool PoorVisibility => Obscuration == WeatherObscuration.LowVis || (Sky == SkyState.Overcast && Obscuration == WeatherObscuration.Rain);
}

/// <summary>
/// Weather, astronomical light, and war stocks.
/// <list type="bullet">
/// <item>Synoptic weather steps deterministically every 6 hours on a dedicated epoch-indexed RNG stream (isolated from
/// combat/event RNG so save replays remain deterministic across peace, war, ceasefires, and time jumps).</item>
/// <item>Sea states respect theatre fetch limits: enclosed/sheltered straits stay within SS 1–3, while open seas scale
/// smoothly through SS 1–7 from SeaStateData with gradual +/-1 transitions.</item>
/// <item>Sunrise and sunset follow the theatre's latitude and day of year.</item>
/// <item>Missiles come from a side's war stock, bought in peace. Rearming draws on it. New stock takes months to arrive.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Current sea state (1–7), kept in sync with Weather.SeaState.</summary>
    public int SeaState = 2;

    /// <summary>Current 6-hour synoptic weather state.</summary>
    public WeatherState Weather = new WeatherState(2, SkyState.Scattered, WeatherObscuration.None, CompassDir.SW, 10);

    /// <summary>The month of the year, from 0 for January.</summary>
    int MonthOfYear => (Month + WarDay / 30) % 12;

    /// <summary>Current 6-hour weather epoch since campaign start.</summary>
    public int WeatherEpoch => Math.Max(0, (Today * Tuning.MinutesPerDay + MinuteOfDay) / 360);

    Random weatherRng;
    int lastWeatherEpoch = -1;
    int lastLoggedWeatherEpoch = -1;
    readonly Dictionary<int, WeatherState> weatherCache = new Dictionary<int, WeatherState>();

    Random WeatherRng => weatherRng ??= new Random(Seed ^ 0x3EA7);

    /// <summary>Whether the theatre is fetch-limited / sheltered (no rough-sea months in SeaStateData).</summary>
    bool ShelteredTheatre => Theatre.RoughChance.All(r => r <= 0);

    /// <summary>Whether low visibility here is arid Shamal/dust haze (high wind) rather than maritime fog (calm/moderate).</summary>
    bool AridTheatre => Theatre.Place?.Name is "Strait of Hormuz" or "Bab el-Mandeb"
        or "Gulf of Suez and Strait of Tiran" or "Shatt al-Arab" or "Gulf of Sidra";

    /// <summary>Whether the theatre is a high-latitude or maritime advection-fog region.</summary>
    bool FogProneTheatre => Theatre.Place?.Name is "GIUK Gap" or "North Sea" or "Baltic Sea" or "Danish Straits"
        or "Gulf of Finland" or "Strait of Dover" or "Falkland Islands" or "La Pérouse Strait"
        or "Sea of Japan" or "Korea Strait";

    /// <summary>Theatre mean latitude in degrees (positive north, negative south).</summary>
    public double TheatreLatitude => Theatre.Place != null && Theatre.Place.Cells.Length > 0
        ? Theatre.Place.Cells.Average(c => c.Lat) : 35.0;

    static int WindForSeaState(int ss) => ss switch
    {
        <= 1 => 5,
        2 => 10,
        3 => 15,
        4 => 20,
        5 => 25,
        6 => 33,
        _ => 42,
    };

    /// <summary>Returns the deterministic synoptic weather for any 6-hour epoch (advancing the isolated weather stream as needed).</summary>
    WeatherState WeatherAtEpoch(int epoch)
    {
        if (epoch < 0) epoch = 0;
        if (weatherCache.TryGetValue(epoch, out var cached)) return cached;
        var rng = WeatherRng;
        if (lastWeatherEpoch < 0)
        {
            var initWind = (CompassDir)rng.Next(8);
            int initSs = ShelteredTheatre ? 2 : 2;
            var init = new WeatherState(initSs, SkyState.Scattered, WeatherObscuration.None, initWind, WindForSeaState(initSs));
            weatherCache[0] = init;
            lastWeatherEpoch = 0;
        }
        while (lastWeatherEpoch < epoch)
        {
            int next = lastWeatherEpoch + 1;
            var prev = weatherCache[lastWeatherEpoch];
            int month = (Month + (next / 4) / 30) % 12;
            var (rough, severe) = Theatre.RoughSeas(month);
            bool sheltered = ShelteredTheatre;

            // Sea state: smooth +/-1 transitions toward a monthly target, respecting fetch limits.
            int ss = prev.SeaState;
            if (rng.NextDouble() >= 0.72)
            {
                double roll = rng.NextDouble();
                int target;
                if (sheltered)
                    target = roll < 0.35 ? 1 : roll < 0.80 ? 2 : 3;
                else if (roll < severe)
                    target = 7;
                else if (roll < rough)
                    target = 6;
                else
                {
                    // Calm/moderate open-sea distribution weighted toward rougher seas in stormy months.
                    double u = rng.NextDouble();
                    double stormBias = Math.Min(0.45, rough * 1.5);
                    target = u < 0.12 * (1 - stormBias) ? 1
                        : u < 0.38 * (1 - stormBias) ? 2
                        : u < 0.68 * (1 - stormBias * 0.5) ? 3
                        : u < 0.90 ? 4 : 5;
                }
                if (target > ss) ss++;
                else if (target < ss) ss--;
            }

            // Wind direction: persists 1–3 days, veering +/-45 degrees on frontal shifts.
            var wind = prev.Wind;
            if (rng.NextDouble() >= 0.82)
            {
                int step = rng.NextDouble() < 0.5 ? 1 : -1;
                wind = (CompassDir)(((int)wind + step + 8) % 8);
            }

            // Sky cover: correlated with sea state and persistence.
            var sky = prev.Sky;
            if (rng.NextDouble() >= 0.65 || ss >= 6)
            {
                double sroll = rng.NextDouble();
                if (ss >= 6) sky = SkyState.Overcast;
                else if (ss == 5) sky = sroll < 0.65 ? SkyState.Overcast : SkyState.Broken;
                else if (AridTheatre) sky = sroll < 0.60 ? SkyState.Clear : sroll < 0.90 ? SkyState.Scattered : SkyState.Broken;
                else if (FogProneTheatre) sky = sroll < 0.15 ? SkyState.Clear : sroll < 0.45 ? SkyState.Scattered : sroll < 0.75 ? SkyState.Broken : SkyState.Overcast;
                else sky = sroll < 0.30 ? SkyState.Clear : sroll < 0.65 ? SkyState.Scattered : sroll < 0.88 ? SkyState.Broken : SkyState.Overcast;
            }

            // Obscuration: rain coupled with overcast/high SS; LowVis is Shamal dust in arid theatres, fog in maritime ones.
            var obs = prev.Obscuration;
            if (rng.NextDouble() >= 0.60 || ss >= 6)
            {
                double oroll = rng.NextDouble();
                if (ss >= 7) obs = WeatherObscuration.Rain;
                else if (ss == 6) obs = oroll < 0.65 ? WeatherObscuration.Rain : WeatherObscuration.None;
                else if (AridTheatre)
                {
                    double shamal = ss >= 3 ? 0.12 : 0.03;
                    obs = oroll < shamal ? WeatherObscuration.LowVis
                        : (sky == SkyState.Overcast && oroll < shamal + 0.05) ? WeatherObscuration.Rain : WeatherObscuration.None;
                }
                else
                {
                    double fogChance = ss <= 4 ? (FogProneTheatre ? 0.13 : 0.05) : 0.0;
                    double rainChance = sky == SkyState.Overcast ? (ss >= 5 ? 0.50 : 0.25) : sky == SkyState.Broken ? 0.08 : 0.0;
                    obs = oroll < fogChance ? WeatherObscuration.LowVis
                        : oroll < fogChance + rainChance ? WeatherObscuration.Rain : WeatherObscuration.None;
                }
            }

            weatherCache[next] = new WeatherState(ss, sky, obs, wind, WindForSeaState(ss));
            lastWeatherEpoch = next;
        }
        // Keep cache bounded around the current epoch.
        int minKeep = Math.Max(0, WeatherEpoch - 8);
        if (weatherCache.Count > 32)
            foreach (int k in weatherCache.Keys.Where(k => k < minKeep).ToList()) weatherCache.Remove(k);
        return weatherCache[epoch];
    }

    /// <summary>Synchronises current weather to the current 6-hour epoch. Logs major changes only.</summary>
    void SyncWeather(bool log = true)
    {
        if (Phase == Phase.Peace && !Scenario.PeaceWeather) return;
        int epoch = WeatherEpoch;
        var prev = Weather;
        var next = WeatherAtEpoch(epoch);
        Weather = next;
        SeaState = next.SeaState;
        if (!log || epoch <= lastLoggedWeatherEpoch) return;
        lastLoggedWeatherEpoch = epoch;
        if (next.SeaState != prev.SeaState && (next.SeaState >= 6 || prev.SeaState >= 6))
        {
            Say(next.SeaState >= 7 ? "A storm: severe seas (SS 7). Ships can barely fight, and small craft stay in shelter."
                : next.SeaState == 6 ? "Rough seas (SS 6). Small craft stay in shelter, ships' helicopters cannot fly and troops cannot land."
                : $"The seas moderate to SS {next.SeaState}.", LogKind.Weather);
        }
        else if (next.Obscuration != prev.Obscuration && (next.Obscuration == WeatherObscuration.LowVis || prev.Obscuration == WeatherObscuration.LowVis))
        {
            string what = AridTheatre ? "Shamal dust haze" : "Dense sea fog";
            Say(next.Obscuration == WeatherObscuration.LowVis ? $"{what} settles over the theatre, cutting visibility."
                : $"{what} lifts; visibility improves.", LogKind.Weather);
        }
    }

    /// <summary>Legacy midnight hook: delegates to epoch-indexed SyncWeather.</summary>
    void DrawWeather() => SyncWeather(log: true);

    public bool Rough => SeaState >= 6;
    public bool IsPoorVisibility => Weather.PoorVisibility;
    public bool IsDarkOrPoorVis => IsDark || IsPoorVisibility;

    /// <summary>Whether at least half of today's four 6-hour epochs were calm enough for amphibious landings.</summary>
    public bool DayMostlyCalm
    {
        get
        {
            if (SeaState >= 7) return false;
            int e = WeatherEpoch, calm = 0;
            for (int i = 0; i < 4; i++)
                if (WeatherAtEpoch(Math.Max(0, e - i)).SeaState < 6) calm++;
            return calm >= 2;
        }
    }

    /// <summary>Deterministic 1980s METOC forecast for a future offset in hours (exact 0–12h, ~80% accurate 12–24h, trend 24–48h).</summary>
    public WeatherState ForecastAt(int hoursAhead)
    {
        int targetEpoch = WeatherEpoch + Math.Max(1, (hoursAhead + 5) / 6);
        var actual = WeatherAtEpoch(targetEpoch);
        if (hoursAhead <= 12) return actual;
        // Pure deterministic hash of (Seed, targetEpoch) so forecasts cannot be save-scummed or re-rolled.
        uint h = (uint)(Seed * 2654435761L ^ targetEpoch * 2246822519L);
        h ^= h >> 15; h *= 0x85ebca6bu; h ^= h >> 13;
        if (h % 100 < 80) return actual;
        int delta = (h % 2 == 0) ? 1 : -1;
        int ss = Math.Max(1, Math.Min(ShelteredTheatre ? 3 : 7, actual.SeaState + delta));
        return new WeatherState(ss, actual.Sky, actual.Obscuration, actual.Wind, WindForSeaState(ss));
    }

    /// <summary>Whether the METOC forecast expects rough seas (SS 6+) within the next hoursAhead hours.</summary>
    public bool ForecastRough(int hoursAhead = 24)
    {
        for (int h = 6; h <= hoursAhead; h += 6)
            if (ForecastAt(h).Rough) return true;
        return false;
    }

    /// <summary>Local sunrise and sunset (with civil twilight margin) in minutes after midnight for a given date.</summary>
    public (int sunrise, int sunset) DaylightAt(DateTime dt)
    {
        if (Theatre.Place == null) return (6 * 60, 18 * 60);
        double latRad = TheatreLatitude * Math.PI / 180.0;
        double declRad = 23.44 * Math.PI / 180.0 * Math.Sin(2.0 * Math.PI * (dt.DayOfYear - 81) / 365.0);
        // -6 deg solar depression = civil twilight, keeping high-latitude twilight usable.
        double cosH = (Math.Sin(-6.0 * Math.PI / 180.0) - Math.Sin(latRad) * Math.Sin(declRad))
            / Math.Max(1e-6, Math.Cos(latRad) * Math.Cos(declRad));
        if (cosH <= -1.0) return (0, 1440);      // polar day
        if (cosH >= 1.0) return (720, 720);      // polar night
        double halfMin = Math.Acos(cosH) * (180.0 / Math.PI) * 4.0;
        int rise = Math.Max(0, Math.Min(720, (int)Math.Round(720.0 - halfMin)));
        int set = Math.Max(720, Math.Min(1440, (int)Math.Round(720.0 + halfMin)));
        return (rise, set);
    }

    /// <summary>Whether it is astronomically dark (outside civil twilight) at the given local date/time.</summary>
    public bool IsDarkAt(DateTime dt)
    {
        var (rise, set) = DaylightAt(dt);
        int min = dt.Hour * 60 + dt.Minute;
        return min < rise || min >= set;
    }

    public bool IsDark => IsDarkAt(Now);

    /// <summary>Concise METOC summary for the GOVERNMENT window.</summary>
    public string WeatherSummary()
    {
        string vis = Weather.Obscuration switch
        {
            WeatherObscuration.LowVis => AridTheatre ? "Dust haze" : "Fog",
            WeatherObscuration.Rain => "Rain",
            _ => Weather.Sky.ToString(),
        };
        return $"SS {Weather.SeaState} · {Weather.Wind} {Weather.WindKnots} kt · {vis}";
    }

    /// <summary>24–48h METOC outlook string for the GOVERNMENT window.</summary>
    public string WeatherOutlook()
    {
        int peak24 = Math.Max(ForecastAt(6).SeaState, Math.Max(ForecastAt(12).SeaState, Math.Max(ForecastAt(18).SeaState, ForecastAt(24).SeaState)));
        int ss48 = ForecastAt(48).SeaState;
        bool lowVis24 = ForecastAt(6).Obscuration == WeatherObscuration.LowVis || ForecastAt(12).Obscuration == WeatherObscuration.LowVis
            || ForecastAt(18).Obscuration == WeatherObscuration.LowVis || ForecastAt(24).Obscuration == WeatherObscuration.LowVis;
        string next24 = peak24 >= 7 ? "Storm (SS 7) within 24h"
            : peak24 == 6 ? "Gale (SS 6) within 24h"
            : lowVis24 ? $"{(AridTheatre ? "Dust haze" : "Fog")} likely in 24h (SS {peak24})"
            : $"SS {peak24} max in 24h";
        string trend = ss48 > Weather.SeaState ? "worsening" : ss48 < Weather.SeaState ? "improving" : "steady";
        return $"{next24}; 48h {trend}";
    }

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
