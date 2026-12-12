using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Keeping ships at sea.
/// <list type="bullet">
/// <item>Refits: every ship spends about a year in refit every four years, in its home port. In peace a side can put a
/// refit off; the ship stays available but its readiness falls the longer the refit is overdue. No refit starts in war.</item>
/// <item>Age: a unit serves until its owner retires it. Past the end of its planned life it costs more to run and its
/// readiness falls, more each year.</item>
/// <item>Repair: light damage is mended in port in days. Heavy damage needs a dry dock, and takes many months. A side has
/// only a few docks, so heavily damaged ships wait their turn.</item>
/// <item>Time at sea: each ship can stay away from port only as long as its fuel lasts. Then it must go home,
/// unless a supply ship in the same area refills it. A supply ship carries only so much fuel and munitions, and loads
/// again in port.</item>
/// <item>Reloading: most launchers reload only in port. A few can be refilled at sea from a supply ship that carries munitions.</item>
/// <item>Aircraft: only part of an air arm is fit to fly on any day.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Days since the campaign began: months of peace, then days of war.</summary>
    /// <summary>The campaign's day: 30 for each month of peace, the days of peace since the last month's accounts, and
    /// the days of war. The peace clock stops when war starts, so the count runs on from there.</summary>
    public int Today => Month * Tuning.DaysPerMonth + PeaceMinute / Tuning.MinutesPerDay + WarDay;

    static bool HasRefits(Item item) => item.IsSurface || item.IsSubmarine;

    /// <summary>Days for a typical ship to sail between two areas: one an area on a map made by hand, otherwise the route's
    /// length at the typical transit speed, at least one.</summary>
    int SailDays(int from, int to)
    {
        if (Theatre.Place == null) return Theatre.Steps(from, to);
        var route = Theatre.Route(from, to);
        double km = 0;
        for (int i = 0, at = from; i < route.Count; at = route[i++]) km += Theatre.DistanceKm(at, route[i]);
        return Math.Max(1, (int)Math.Ceiling(km / (Tuning.TypicalTransitKnots * Tuning.KmPerNauticalMile * 24)));
    }

    /// <summary>Service life in years, by kind.</summary>
    public static double ServiceLifeYears(Item item) =>
        item.IsAircraft ? Tuning.AircraftLifeYears : item.Kind == "boat" ? Tuning.SmallCraftLifeYears : Tuning.ShipLifeYears;

    /// <summary>Sets a new unit's age and refit date. A starting unit has a random age between its class's newest and
    /// oldest, or up to half its life if the class has no dates, and a random point in its refit cycle. It costs what its
    /// class does at its middle age.</summary>
    void StartLife(Unit u, bool starting)
    {
        int youngest = u.Item.FirstYear > 0 ? (int)(u.Item.YoungestAge * 360) : 0;
        int oldest = u.Item.FirstYear > 0 ? (int)(u.Item.OldestAge * 360) : (int)(ServiceLifeYears(u.Item) * 360 / 2);
        int age = starting ? youngest + rng.Next(Math.Max(1, oldest - youngest)) : 0;
        u.CommissionDay = Today - age;
        u.RefitDueDay = Today + (starting ? rng.Next(Tuning.RefitIntervalDays) : Tuning.RefitIntervalDays);
        u.AgeYears = age / 360.0;
        if (starting) BoughtAt(u, u.Item.StartPrice);
    }

    /// <summary>Records what was paid for a unit at its age now, and how long it will serve.</summary>
    static void BoughtAt(Unit u, double price)
    {
        u.Cost = price;
        u.CostAgeYears = u.AgeYears;
        u.LifeYears = Math.Max(ServiceLifeYears(u.Item), u.AgeYears + Tuning.MinLifeLeftYears);
    }

    /// <summary>A ship whose refit is over leaves it, on the day it ends.</summary>
    void EndRefit(Side side, Unit u)
    {
        if (!u.InRefit || Today < u.RefitUntilDay) return;
        u.RefitUntilDay = 0;
        u.RefitDueDay = Today + Tuning.RefitIntervalDays;
        if (side == Neighbour && Distant) SendHome(u, 0);
        u.Readiness = Math.Min(u.Readiness, Tuning.NewShipReadiness);
        if (side == Human) Say($"{u.Name} leaves refit. Its crew must work up again.", LogKind.Fleet);
    }

    /// <summary>Ages units, runs refits and retires units at the end of their lives.</summary>
    void Upkeep(Side side)
    {
        foreach (var u in side.Afloat.ToList())
        {
            u.AgeYears = (Today - u.CommissionDay) / 360.0;
            // A unit past its life serves on, at a rising cost and falling readiness, until its owner retires it.
            if (side == Human && u.YearsPastLife > 0 && !u.PastLifeNoted)
            {
                u.PastLifeNoted = true;
                Say($"{u.Name}: end of planned life. Running cost up, readiness down, each year it serves on.", LogKind.Fleet);
            }
            if (!HasRefits(u.Item)) continue;
            if (u.InRefit)
            {
                EndRefit(side, u);
                continue;
            }
            u.OverdueYears = Math.Max(0, (Today - u.RefitDueDay) / 360.0);
            if (!RefitDue(u)) continue;
            // A refit starts only in harbour. The computer sends its ships home; the player is told once.
            if (!InPort(side, u))
            {
                if (side != Human) u.Destination = HomePort(side);
                else if (!u.RefitCalled) Say($"{u.Name} is due for refit. Bring it into harbour.", LogKind.Fleet, HomePort(side));
                u.RefitCalled = true;
                continue;
            }
            u.RefitCalled = false;
            u.RefitUntilDay = Today + Tuning.RefitDays;
            u.OverdueYears = 0;
            u.Zone = u.Destination = HomePort(side);
            u.PassageDaysLeft = 0;
            // A distant power's ships refit at home: the passage there and back adds to the refit.
            if (side == Neighbour && Distant)
            {
                u.RefitUntilDay += Theatre.PassageDays;
                u.Zone = u.Destination = Theatre.EntryArea;
            }
            if (side == Human) Say($"{u.Name} goes into refit for {Tuning.RefitDays / 30} months.", LogKind.Fleet);
        }
    }

    /// <summary>Whether a ship's refit is due and allowed now: in peace, on or after its day, and not put off.</summary>
    public bool RefitDue(Unit u) => HasRefits(u.Item) && !u.InRefit && Phase == Phase.Peace && Today >= u.RefitDueDay && !u.RefitDeferred;

    /// <summary>Puts off or allows a unit's refit. A refit put off keeps the ship available, at the cost of readiness.</summary>
    public string DeferRefit(Unit u, bool defer)
    {
        if (!HasRefits(u.Item)) return $"{u.Name} has no refits.";
        if (u.InRefit) return $"{u.Name} is already in refit.";
        u.RefitDeferred = defer;
        return null;
    }

    /// <summary>Mends damage. Light damage is mended in port in days. Heavy damage needs a dock: the side's docks go to its
    /// most valuable ships first, as many as its docks in action. Anywhere is true in a ceasefire, when ships rotate home.
    /// Fixed sites are mended too.</summary>
    void Repair(Side side, bool anywhere)
    {
        MendSites(side);
        var inPort = side.Afloat.Where(u => !u.Item.IsShore && !u.Item.IsAircraft && u.Damage > 0
                                            && (anywhere || InPort(side, u))).ToList();
        int docks = DocksWorking(side);
        if (side == Neighbour && Distant) inPort = SendDamagedHome(inPort);
        // Docks are at home. A foreign base mends only light damage.
        var heavy = inPort.Where(u => u.Damage > u.HitPoints * Tuning.LightDamageShare).OrderByDescending(u => u.Item.Price).ToList();
        var docked = heavy.Where(u => anywhere || (Theatre.Nav() == null ? u.Zone == HomePort(side) : InHarbourCircle(u, HomePort(side)))).Take(docks).ToList();
        foreach (var u in docked)
            u.Damage = Math.Max(0, u.Damage - u.HitPoints * Tuning.DockRepairShareOfHitPoints / Tuning.DockRepairDays);
        foreach (var u in inPort.Except(heavy))
            u.Damage = Math.Max(0, u.Damage - u.HitPoints * Tuning.LightDamageShare / Tuning.LightRepairDays);
    }

    /// <summary>
    /// Each ship away from port whose fuel is not counted uses a day of its endurance. One that has only a day left heads
    /// home. Fuel is burned each step, in Burn, and a ship low on it is sent home by FuelOrders. A
    /// supply ship alongside refills it, and rearms ships whose launchers can be refilled at sea if it carries munitions.
    /// </summary>
    void SupplyOrders(Side side)
    {
        var supply = side.Afloat.Where(u => u.Item.IsSupply && u.Crew != Crew.None && !u.InRefit).ToList();
        // A supply ship in port loads its cargo again.
        foreach (var s in supply.Where(s => InPort(side, s)))
        {
            s.FuelCargo = Fuel.CargoTonnes(s.Item);
            s.MunitionsCargo = Fuel.MunitionsTonnes(s.Item);
        }
        var low = new List<Unit>();
        var rearmed = new List<Unit>();
        foreach (var u in side.Afloat.Where(u => (u.Item.IsSurface || u.Item.IsSubmarine) && (u.Item.EnduranceDays > 0 || Fuel.Burns(u.Item))))
        {
            if (u.PassageDaysLeft > 0) { u.DaysAtSea++; continue; }
            if (InPort(side, u))
            {
                u.DaysAtSea = 0;
                u.Fuel = 1;
                u.FuelWarned = false;
                if (u.Refuelling)
                {
                    u.Refuelling = false;
                    // The human's ship waits in port for orders. The computer's defender sends its ship back to station.
                    if (side == Human) { u.Station = u.Destination; (u.GoX, u.GoY) = (double.NaN, double.NaN); }
                    else if (side == Player) u.Destination = u.Station;
                }
                continue;
            }
            var tanker = supply.FirstOrDefault(s => CanRefuel(s, u));
            if (tanker != null)
            {
                // Fuel comes out of the supply ship's cargo: what fills the ship, judged by its fuel left or, for a ship
                // that counts days at sea, by the share of its endurance used.
                double left = Fuel.Burns(u.Item) ? u.Fuel : 1 - Math.Clamp(u.DaysAtSea / Math.Max(1, u.Item.EnduranceDays), 0, 1);
                double need = Fuel.TonnesToFill(u.Item, left);
                double share = need <= tanker.FuelCargo ? 1 : tanker.FuelCargo / need;
                tanker.FuelCargo = Math.Max(0, tanker.FuelCargo - need);
                if (Fuel.Burns(u.Item)) u.Fuel += (1 - u.Fuel) * share;
                u.DaysAtSea = (int)(u.DaysAtSea * (1 - share));
                if (share >= 1)
                {
                    u.FuelWarned = false;
                    u.Refuelling = false;
                }
                if (u.Item.ReloadAtSea && tanker.MunitionsCargo > 0)
                {
                    double before = u.RearmCost();
                    tanker.MunitionsCargo -= Rearm(side, u, tanker.MunitionsCargo);
                    if (u.RearmCost() < before) rearmed.Add(u);
                }
                if (share >= 1) continue;
            }
            u.DaysAtSea++;
            double days = Fuel.Burns(u.Item) ? 0 : u.Item.EnduranceDays;
            if (days > 0 && u.DaysAtSea >= days - Tuning.FuelReserveDays && !u.Refuelling)
            {
                u.Refuelling = true;
                low.Add(u);
            }
            if (u.Refuelling) u.Destination = NearestPort(side, u.Zone);
        }
        if (side == Human && rearmed.Count > 0)
            Say($"Rearmed at sea: {Commands.Count(rearmed)}.", LogKind.Fleet, rearmed[0].Zone);
        if (side == Human)
            if (low.Count > 0)
                Say($"Low on fuel, heading for port: {string.Join(", ", low.GroupBy(u => u.Item.Name).Select(g => g.Count() == 1 ? g.First().Name : $"{g.Count()} {g.Key}"))}.", LogKind.Fuel, low[0].Zone);
    }

    /// <summary>Whether a supply ship can refuel a ship now: crewed, out of refit, alongside it and with fuel left to give.</summary>
    public bool CanRefuel(Unit supply, Unit u) =>
        supply != u && supply.Item.IsSupply && supply.Crew != Crew.None && !supply.InRefit && supply.FuelCargo > 0 && Alongside(supply, u);

    /// <summary>Picks the aircraft fit to fly today.</summary>
    void AircraftAvailability(Side side)
    {
        foreach (var u in side.Afloat.Where(u => u.Item.IsAircraft))
            u.AvailableToday = rng.NextDouble() < Tuning.AircraftAvailability;
    }
}
