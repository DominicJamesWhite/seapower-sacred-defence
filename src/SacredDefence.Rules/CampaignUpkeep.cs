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
        item.IsLargeAircraft ? Tuning.LargeAircraftLifeYears : item.IsAircraft ? Tuning.AircraftLifeYears
        : item.Kind == "boat" ? Tuning.SmallCraftLifeYears : Tuning.ShipLifeYears;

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

    /// <summary>Records what was paid for a unit at its age now. Its life is its class's: a unit bought old may already be
    /// past it, and serves on at a rising cost and falling readiness.</summary>
    static void BoughtAt(Unit u, double price)
    {
        u.Cost = price;
        u.CostAgeYears = u.AgeYears;
        u.LifeYears = ServiceLifeYears(u.Item);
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
        var inPort = side.Afloat.Where(u => !u.Item.IsShore && !u.Item.IsAircraft && (u.Damage > 0 || u.SubsystemMask != 0)
                                            && (anywhere || InPort(side, u))).ToList();
        int docks = DocksWorking(side);
        if (side == Neighbour && Distant) inPort = SendDamagedHome(inPort);
        // Tier 2 Dry Dock: required for propulsion/underwater hull casualties or >50% hull damage.
        // Tier 1 Alongside Pier: repairs topside sensors/weapons/flight deck and light hull damage (<=50%) without a dock.
        var heavy = inPort.Where(u => u.UnderwaterHullHit || u.PropulsionDamaged || u.Damage - u.Mended > u.HitPoints * 0.50)
            .OrderByDescending(u => u.Item.Price).ToList();
        var docked = heavy.Where(u => anywhere || (Theatre.Nav() == null ? u.Zone == HomePort(side) : InHarbourCircle(u, HomePort(side)))).Take(docks).ToList();
        foreach (var u in docked)
        {
            Mend(u, u.HitPoints * Tuning.DockRepairShareOfHitPoints / Tuning.DockRepairDays);
            if (u.Damage <= 0) { u.SubsystemMask = 0; u.DcDamageFloor = 0; }
        }
        foreach (var u in inPort.Except(heavy))
        {
            Mend(u, u.HitPoints * Tuning.LightDamageShare / Tuning.LightRepairDays);
            if (u.Damage <= 0) { u.SubsystemMask &= ~(2 | 4 | 8); u.DcDamageFloor = 0; }
        }
    }

    /// <summary>Returns (workingDocks, dockedUnitIds, queuedUnitIds) for display in FLEET.</summary>
    public (int docks, HashSet<int> docked, HashSet<int> queued) DryDockStatus(Side side)
    {
        int docks = DocksWorking(side);
        var heavy = side.Afloat.Where(u => !u.Item.IsShore && !u.Item.IsAircraft && (u.Damage > 0 || u.SubsystemMask != 0)
            && InPort(side, u) && (u.UnderwaterHullHit || u.PropulsionDamaged || u.Damage - u.Mended > u.HitPoints * 0.50))
            .OrderByDescending(u => u.Item.Price).ToList();
        var atHome = heavy.Where(u => Theatre.Nav() == null ? u.Zone == HomePort(side) : InHarbourCircle(u, HomePort(side))).ToList();
        var docked = new HashSet<int>(atHome.Take(docks).Select(u => u.Id));
        var queued = new HashSet<int>(heavy.Select(u => u.Id).Except(docked));
        return (docks, docked, queued);
    }

    /// <summary>
    /// Each ship away from port whose fuel is not counted uses a day of its endurance. One that has only a day left heads
    /// home. Fuel is burned each step, in Burn, and a ship low on it is sent home by FuelOrders. A
    /// supply ship alongside refills it, and rearms ships whose launchers can be refilled at sea if it carries munitions.
    /// </summary>
    void SupplyOrders(Side side)
    {
        // Update pier-side DFM (ship) and JP-5 (aviation) reserves from intact national refineries/fuel depots (Rung 2).
        UpdateFuelReserves(side);
        var supply = side.Afloat.Where(u => u.Item.IsSupply && u.Crew != Crew.None && !u.InRefit).ToList();
        // A supply ship in port loads its cargo again, scaled by available DFM reserve.
        foreach (var s in supply.Where(s => InPort(side, s)))
        {
            s.FuelCargo = Fuel.CargoTonnes(s.Item) * Math.Max(0.25, side.DfmReserve);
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
                u.Fuel = Math.Min(1, u.Fuel + Math.Max(0.35, side.DfmReserve));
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
                // Soviet/Eastern astern refuelling transfers slower in SS 4 than NATO alongside CONREP.
                bool eastern = tanker.Item.Supplier is "USSR" or "China";
                double maxTransfer = eastern && SeaState >= 4 ? 0.55 : 1.0;
                double left = Fuel.Burns(u.Item) ? u.Fuel : 1 - Math.Clamp(u.DaysAtSea / Math.Max(1, u.Item.EnduranceDays), 0, 1);
                double need = Fuel.TonnesToFill(u.Item, left) * maxTransfer;
                double share = need <= 1e-6 ? 1 : (need <= tanker.FuelCargo ? maxTransfer : (tanker.FuelCargo / need) * maxTransfer);
                tanker.FuelCargo = Math.Max(0, tanker.FuelCargo - need);
                if (Fuel.Burns(u.Item)) u.Fuel = Math.Min(1, u.Fuel + (1 - u.Fuel) * share);
                u.DaysAtSea = (int)(u.DaysAtSea * (1 - share));
                if (share >= 0.99 || (Fuel.Burns(u.Item) && u.Fuel >= 0.75))
                {
                    u.FuelWarned = false;
                    u.Refuelling = false;
                }
                if (u.Item.ReloadAtSea && tanker.MunitionsCargo > 0 && SeaState <= 4)
                {
                    double before = u.RearmCost();
                    tanker.MunitionsCargo -= Rearm(side, u, tanker.MunitionsCargo);
                    if (u.RearmCost() < before) rearmed.Add(u);
                }
                if (share >= 0.99 || (Fuel.Burns(u.Item) && u.Fuel >= 0.75)) continue;
            }
            else if (side == Human && supply.Any(s => s != u && s.FuelCargo > 0 && Alongside(s, u)))
            {
                var blocked = supply.First(s => s != u && s.FuelCargo > 0 && Alongside(s, u));
                int maxSs = blocked.Item.Supplier is "USSR" or "China" ? 4 : 5;
                if (SeaState > maxSs)
                    Say($"{u.Name} cannot refuel from {blocked.Name} in SS {SeaState} (limit SS {maxSs}).", LogKind.Fuel, u.Zone);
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

    /// <summary>Returns daily net change (inflow - burn) for DFM and JP-5 reserves, plus daily inflow rate.</summary>
    public (double dfmNet, double jp5Net, double inflow) FuelFlow(Side side)
    {
        if (Phase != Phase.War || (side == Neighbour && Distant)) return (0, 0, 0.10);
        var fuelSites = SitesOf(side).Where(s => s.Row.Kind is SiteKind.Refinery or SiteKind.Fuel or SiteKind.Terminal).ToList();
        double supplyHealth = fuelSites.Count > 0 ? fuelSites.Average(s => s.Health) : 1.0;
        var surface = side.Afloat.Where(u => u.Item.IsSurface && Fuel.Burns(u.Item)).ToList();
        double seaShare = surface.Count > 0 ? (double)surface.Count(u => !InPort(side, u)) / surface.Count : 0;
        var air = side.Afloat.Where(u => u.Item.IsAircraft).ToList();
        double airShare = air.Count > 0 ? (double)air.Count(u => u.AvailableToday && (u.AirStaff || u.PatrolZone > 0 || side != Human)) / air.Count : 0;
        double shipBurn = 0.015 + 0.075 * seaShare;
        double airBurn = 0.015 + 0.075 * airShare;
        double inflow = 0.085 * supplyHealth + 0.015;
        return (inflow - shipBurn, inflow - airBurn, inflow);
    }

    /// <summary>Updates separate DFM (ship) and JP-5 (aviation) pier-side reserves proportionally to active fleet/air
    /// tempo, fed by intact Rung-2 national fuel infrastructure with a 20% emergency civil rationing floor.</summary>
    void UpdateFuelReserves(Side side)
    {
        if (Phase != Phase.War) { side.DfmReserve = 1.0; side.Jp5Reserve = 1.0; return; }
        if (side == Neighbour && Distant) { side.DfmReserve = 1.0; side.Jp5Reserve = 1.0; return; }
        double dfmBefore = side.DfmReserve, jp5Before = side.Jp5Reserve;
        var (dfmNet, jp5Net, _) = FuelFlow(side);
        side.DfmReserve = Math.Clamp(side.DfmReserve + dfmNet, 0.20, 1.0);
        side.Jp5Reserve = Math.Clamp(side.Jp5Reserve + jp5Net, 0.20, 1.0);
        if (side == Human)
        {
            if (dfmBefore >= 0.35 && side.DfmReserve < 0.35)
                Say("DFM ship fuel reserves have fallen below 35%: port refuelling and oiler loading are slowed.", LogKind.War);
            if (jp5Before >= 0.35 && side.Jp5Reserve < 0.35)
                Say("JP-5 aviation fuel reserves have fallen below 35%: daily air sortie availability is throttled.", LogKind.War);
        }
    }

    /// <summary>Whether a supply ship can refuel a ship now: crewed, out of refit, alongside it, with fuel left to give,
    /// and within doctrinal sea-state limits (NATO CONREP SS &lt;= 5; Soviet/Eastern astern fueling SS &lt;= 4).</summary>
    public bool CanRefuel(Unit supply, Unit u)
    {
        int maxSs = supply.Item.Supplier is "USSR" or "China" ? 4 : 5;
        return SeaState <= maxSs && supply != u && supply.Item.IsSupply && supply.Crew != Crew.None && !supply.InRefit
            && supply.FuelCargo > 0 && Alongside(supply, u);
    }

    /// <summary>Picks the aircraft fit to fly today, throttled when JP-5 aviation fuel reserves run low.
    /// An inoperable carrier flight deck grounds its fixed-wing aircraft completely.</summary>
    void AircraftAvailability(Side side)
    {
        double jp5Scale = side.Jp5Reserve < 0.35 ? 0.55 + side.Jp5Reserve : 1.0;
        foreach (var u in side.Afloat.Where(u => u.Item.IsAircraft))
        {
            bool carrierDeckHurt = u.CarrierId > 0 && side.Afloat.FirstOrDefault(c => c.Id == u.CarrierId) is Unit cv && cv.FlightDeckDamaged;
            if (carrierDeckHurt && !u.Item.IsRotary) { u.AvailableToday = false; continue; }
            double rate = Tuning.AircraftAvailability * jp5Scale * (carrierDeckHurt ? 0.5 : 1.0);
            u.AvailableToday = rng.NextDouble() < rate;
        }
    }
}
