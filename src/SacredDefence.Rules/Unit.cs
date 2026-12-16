using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>How fully a unit is crewed. None: laid up in port, waiting for people.</summary>
public enum Crew { Full, Reduced, Reserve, None }

/// <summary>One ship, submarine, aircraft or shore site in service.</summary>
public class Unit
{
    public int Id;
    public Item Item;
    public Crew Crew = Crew.Full;
    /// <summary>0 to 1: how well the crew and equipment perform.</summary>
    public double Readiness;
    /// <summary>Hits taken, in hit points. The unit sinks when this reaches its hit points.</summary>
    public double Damage;
    /// <summary>Repairs done so far, in hit points, on a ship in the tactical view, which keeps its damage until they are
    /// finished: see Campaign.Mend.</summary>
    public double Mended;
    public bool Sunk;
    /// <summary>The zone it is in, as an index into the theatre's zones.</summary>
    public int Zone;
    /// <summary>The zone it is ordered to. In war it sails there at its cruising speed, from area to area.</summary>
    public int Destination;
    /// <summary>Where it is, in km on the theatre's map, as the areas' middles are given. In war it moves every ten minutes.</summary>
    public double X, Y;
    /// <summary>The point in its destination it is ordered to, in km on the map, or NaN for the area's middle.</summary>
    public double GoX = double.NaN, GoY = double.NaN;
    /// <summary>The area its position was last set in. When its zone is changed by an order, it moves to the new area's middle.</summary>
    public int PlacedIn = -1;
    /// <summary>The zone the player stationed it in. Minelaying trips take it away and bring it back.</summary>
    public int Station;
    /// <summary>Mines it carries to lay.</summary>
    public int MinesAboard;
    /// <summary>The campaign day it entered service; before the start for a starting unit. Its age in years.</summary>
    public int CommissionDay;
    public double AgeYears;
    /// <summary>The day its next refit is due, and the day its refit ends, or 0 when not in refit.</summary>
    public int RefitDueDay, RefitUntilDay;
    /// <summary>The player has put its refit off. Years its refit is overdue.</summary>
    public bool RefitDeferred;
    /// <summary>Whether the player has been told the ship must come into harbour for its refit.</summary>
    public bool RefitCalled;
    public double OverdueYears;
    /// <summary>Days since it last left port or met a supply ship, and whether it is heading home for fuel.</summary>
    public int DaysAtSea;
    public bool Refuelling;
    /// <summary>For a ship whose fuel is counted: the share of a full load left, from 0 to 1.</summary>
    public double Fuel = 1;
    /// <summary>Share of chaff countermeasure rounds remaining (0 to 1). Tracked separately from torpedo decoys.</summary>
    public double ChaffLeft = 1;
    /// <summary>Whether this unit carries chaff and is running critically low (&lt;25%).</summary>
    public bool LowChaff => Item.SoftKill.Chaff > 0 && ChaffLeft < 0.25;
    /// <summary>Minimum damage floor from jump-time DC resolution so TacticalState does not overwrite surviving DC damage.</summary>
    public double DcDamageFloor;
    /// <summary>Bitmask of functional subsystem casualties reported from Sea Power:
    /// 1=Propulsion, 2=Sensors, 4=Weapons, 8=FlightDeck, 16=UnderwaterHull.</summary>
    public int SubsystemMask;
    public bool PropulsionDamaged => (SubsystemMask & 1) != 0;
    public bool SensorsDamaged => (SubsystemMask & 2) != 0;
    public bool WeaponsDamaged => (SubsystemMask & 4) != 0;
    public bool FlightDeckDamaged => (SubsystemMask & 8) != 0;
    public bool UnderwaterHullHit => (SubsystemMask & 16) != 0;
    /// <summary>Left service at the end of its life.</summary>
    public bool Retired;
    /// <summary>On a long passage: the area it is bound for and the days left. Its zone is the theatre's passage meanwhile.</summary>
    public int PassageTo, PassageDaysLeft;
    /// <summary>For the human defender's shore site on a real map: waiting for the player to give it a spot. Out of action
    /// until then.</summary>
    public bool Unplaced;
    /// <summary>For a shore site: it stands where the player put it, at X and Y, not at a spot the map picks.</summary>
    public bool SitePlaced;
    /// <summary>For a fixed site: its real name, such as an air base's.</summary>
    public string SiteName;
    /// <summary>For an aircraft based on land: the Id of the air base it stands at, or 0 for none.</summary>
    public int AtSite;
    /// <summary>For an aircraft: the squadron it serves in, or null.</summary>
    public Squadron Squadron;
    /// <summary>For a fixed site in the tactical view: the damage the game has done to it there so far, in hit points.
    /// Each report adds only what is new, so a site already damaged when the scene opened keeps that damage.</summary>
    public double SceneHit;
    /// <summary>For a shore site: the campaign minute, as Campaign.NowMinutes counts, until which it is packing up, moving or
    /// setting up. Out of action until then.</summary>
    public double SettingUpUntil;
    /// <summary>For a distant power's ship away from the region, at home or on passage: the day it arrives. It is out of the
    /// theatre until then.</summary>
    public int ArrivesDay;
    /// <summary>For carrier aircraft: the id of the carrier it flies from, or 0.</summary>
    public int CarrierId;
    /// <summary>What was paid for it, in millions of today's dollars, its age then, and its service life in years.</summary>
    public double Cost;
    public double CostAgeYears;
    public double LifeYears = 30;
    /// <summary>What its people cost, as Side.PayLevel of the side it serves.</summary>
    public double PayLevel = 1;

    /// <summary>
    /// What it is worth now: what was paid, falling with its age as Item.ValueAt does.
    /// </summary>
    public double BookValue => Cost * Math.Min(1, Item.ValueAt(AgeYears) / Math.Max(1e-9, Item.ValueAt(CostAgeYears)));

    /// <summary>The player's task force or submarine group it belongs to, or 0 for none: then it is unassigned.</summary>
    public int Group;
    /// <summary>For a surface ship of the computer's: the task group it serves in for good, or null. Group is the formation it
    /// sails in now.</summary>
    public TaskGroup TaskGroup;
    /// <summary>For aircraft: fit to fly today.</summary>
    public bool AvailableToday = true;
    /// <summary>For aircraft: the flight it is in while airborne, and the war minute it can fly again after landing.</summary>
    public Flight Flight;
    public int ReadyMinute;
    /// <summary>For an aircraft in the air across a time jump: the damage it carries from the tactical view, as the game
    /// counts it, its gun damage taken. The rules carry it but do not read it, and landing clears it, as in the game.</summary>
    public double AirframeDamage;
    /// <summary>For an aircraft in the air across a time jump: the mod's own number for the aircraft it was in the tactical
    /// view, or -1. The rules carry it but do not read it, and landing clears it.</summary>
    public int GameRef = -1;
    /// <summary>For the human's ship in a time jump: the speed ordered in the tactical view, in knots, which it sails at
    /// through the jump in place of its cruising speed. NaN for none.</summary>
    public double OrderedKnots = double.NaN;
    /// <summary>For the computer's ship sailing in a group: the group's speed, in knots. NaN for none.</summary>
    public double FleetKnots = double.NaN;
    /// <summary>The patrol zone it is assigned to, by number, or 0 for none.</summary>
    public int PatrolZone;
    /// <summary>For the player's aircraft: handed to the Air Staff, which chooses its missions. An aircraft in no patrol zone
    /// and not handed to the Air Staff is idle: it stays on the ground. The enemy's aircraft are always the Air Staff's.</summary>
    public bool AirStaff;
    /// <summary>For the human's ship: what it does in a time jump once its own orders are done, or null for nothing. Ships of a
    /// force share one.</summary>
    public StandingOrders Standing;
    /// <summary>Sailing to join its task force or submarine group. It takes up the group's orders once in the same area as
    /// the group's leader.</summary>
    public bool Joining;
    /// <summary>Stops after its destination, in order: each an area and a point in it, or NaN for the area's middle.</summary>
    public List<(int zone, double x, double y)> Route = new List<(int, double, double)>();
    /// <summary>On a patrol: the index of the area of its zone it is bound for, and the war minute it reached it, or -1.</summary>
    public int PatrolLeg, PatrolSince = -1;
    /// <summary>For a minelayer: the area it is taking its mines to, or -1.</summary>
    public int MineTarget = -1;
    /// <summary>The player has been warned that its fuel is running down.</summary>
    public bool FuelWarned;

    public bool InRefit => RefitUntilDay > 0;

    /// <summary>Rounds left, by weapon class.</summary>
    public Dictionary<WeaponClass, int> Rounds = new Dictionary<WeaponClass, int>();

    public Unit(int id, Item item, double readiness, int zone)
    {
        Id = id;
        Item = item;
        Readiness = readiness;
        Zone = zone;
        Destination = zone;
        Station = zone;
        Cost = item.Price;
        Rearm();
        FuelCargo = SacredDefence.Fuel.CargoTonnes(item);
        MunitionsCargo = SacredDefence.Fuel.MunitionsTonnes(item);
    }

    /// <summary>A ship's or submarine's own name, or null for aircraft and shore sites, which go by number.</summary>
    public string ShipName;

    public string Name => ShipName != null ? $"{ShipName} ({Item.Name})" : SiteName != null ? $"{SiteName} ({Item.Name})" : $"{Item.Name} {Id}";

    public double HitPoints => Item.IsAircraft ? 1
        : Item.IsShore ? (Item.DamagePoints > 0 ? Item.DamagePoints / Tuning.WarheadPerHitPoint : Tuning.BatteryHitPoints)
        : Tuning.HitPointsBase + Item.Displacement / Tuning.TonnesPerHitPoint;

    /// <summary>For a fixed site: whether it works, its damage being under Tuning.SiteWorksBelow of its hit points.</summary>
    public bool SiteWorks => Damage < HitPoints * Tuning.SiteWorksBelow;

    /// <summary>Share of its strength left, from 1 when undamaged to 0 when sunk.</summary>
    public double Strength => Sunk ? 0 : Math.Max(0, 1 - Damage / HitPoints);

    public int RoundsOf(WeaponClass c) => Rounds.TryGetValue(c, out var n) ? n : 0;

    /// <summary>Fills every magazine. Returns the rounds added, by class.</summary>
    public Dictionary<WeaponClass, int> Rearm()
    {
        var added = new Dictionary<WeaponClass, int>();
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
        {
            added[c] = Item.LoadOf(c) - RoundsOf(c);
            Rounds[c] = Item.LoadOf(c);
        }
        return added;
    }

    /// <summary>What it costs to fill every magazine.</summary>
    public double RearmCost()
    {
        double cost = 0;
        foreach (WeaponClass c in Enum.GetValues(typeof(WeaponClass)))
            cost += (Item.LoadOf(c) - RoundsOf(c)) * Item.RoundPriceOf(c);
        return cost;
    }

    /// <summary>What it would cost to fill every magazine from empty.</summary>
    public double FullRearmCost => Enum.GetValues(typeof(WeaponClass)).Cast<WeaponClass>().Sum(c => Item.LoadOf(c) * Item.RoundPriceOf(c));

    /// <summary>Days since its supplier stopped sending spare parts, or 0 while they still come.</summary>
    public int NoSparesDays;

    /// <summary>For a supply ship: fuel and munitions it carries for other ships, in tonnes. Both are refilled in port.</summary>
    public double FuelCargo, MunitionsCargo;

    /// <summary>Whether the human has been told it has reached the end of its planned life.</summary>
    public bool PastLifeNoted;

    /// <summary>Years it has served past the end of its planned life, or 0.</summary>
    public double YearsPastLife => Math.Max(0, AgeYears - LifeYears);

    /// <summary>The readiness its crew works towards: none in refit, less for a refit overdue, a smaller crew, years past
    /// its life and days without spare parts.</summary>
    public double TargetReadiness => InRefit ? 0 : Math.Max(0, 1 - OverdueYears * Tuning.OverdueReadinessLossPerYear)
        * Math.Max(0, 1 - YearsPastLife * Tuning.OldReadinessLossPerYear)
        * Math.Max(0, 1 - NoSparesDays * Tuning.SparesCutReadinessLossPerDay) * Crew switch
    {
        Crew.Full => Tuning.FullReadiness,
        Crew.Reduced => Tuning.ReducedReadiness,
        Crew.Reserve => Tuning.ReserveReadiness,
        _ => 0,
    };

    /// <summary>Yearly running cost at its crew level, higher for each year past its life. A laid-up unit costs what one in
    /// reserve does.</summary>
    public double RunningCostPerYear => Item.IsFixedSite ? 0 : Item.RunningCostAt(PayLevel) * Math.Pow(1 + Tuning.AgeRunningGrowth, AgeYears - LifeYears / 2) * Crew switch
    {
        Crew.Full => 1.0,
        Crew.Reduced => Tuning.ReducedCrewShare,
        _ => Tuning.ReserveCrewShare,
    };
}

/// <summary>A unit on order.</summary>
public class Order
{
    public Item Item;
    public int MonthsLeft;
    /// <summary>For a used hull, its age in years and what was paid for it in all; otherwise -1 and 0.</summary>
    public double UsedAgeYears = -1, UsedPrice;
    /// <summary>For a new unit: its price, and how much of it has been paid. The buyer pays a share each month the yard
    /// works on it, and the rest on delivery. A used hull is paid for when bought, so both are 0.</summary>
    public double Price, Paid;

    /// <summary>One month's payment: the price spread over the build time.</summary>
    public double Instalment => Price / Math.Max(1, Item.BuildMonths);

    /// <summary>What is still to be paid.</summary>
    public double Owed => Math.Max(0, Price - Paid);
}
