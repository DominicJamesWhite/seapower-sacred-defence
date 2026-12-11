using System.Collections.Generic;

namespace SacredDefence;

/// <summary>Weapon classes the campaign counts.</summary>
public enum WeaponClass { AntiShip, AntiAir, AntiSub }

/// <summary>Something a navy can buy, as written to model/catalogue.json by tools/catalogue.py.</summary>
public class Item
{
    public string Key;
    public string Name;
    /// <summary>At sea: boat, submarine, sweeper, frigate, destroyer, cruiser, landing, supply, battery or minefield.
    /// In the air: strike, fighter, patrol, aew or helicopter. On land: samsite, radar or airbase.</summary>
    public string Kind;
    /// <summary>The game's type code, such as DD, FFG or Fighter, from its English name files.</summary>
    public string Type = "";
    public string Supplier;
    /// <summary>The version of the shop that first sold it. A campaign sells only what its own version does. See Scenario.Shop.</summary>
    public int Shop = 1;
    /// <summary>Second-hand: "price" if the price is already that of a second-hand sale, "no" if never offered, or empty.</summary>
    public string SecondHand = "";
    public int BuildMonths;
    /// <summary>Millions of today's US dollars: hull plus the missiles and torpedoes it carries.</summary>
    public double Price;
    public double Displacement;
    /// <summary>Rounds carried, by weapon class.</summary>
    public Dictionary<WeaponClass, int> Load = new Dictionary<WeaponClass, int>();
    /// <summary>Average warhead power of a round, as the game rates it, by weapon class.</summary>
    public Dictionary<WeaponClass, double> Warhead = new Dictionary<WeaponClass, double>();
    /// <summary>Millions of today's dollars for one round, by weapon class.</summary>
    public Dictionary<WeaponClass, double> RoundPrice = new Dictionary<WeaponClass, double>();
    /// <summary>How far its longest-reaching round of each class goes, in km, as the game gives it: a missile's longest
    /// launch range, a torpedo's run.</summary>
    public Dictionary<WeaponClass, double> RangeKm = new Dictionary<WeaponClass, double>();
    /// <summary>Range of its longest radar that can see ships, in km, as the game gives it. 0 if it has none.</summary>
    public double SurfaceRadarKm;
    /// <summary>The longest active or passive range of the unit's sonars, in km, from the game's sensors.ini.</summary>
    public double SonarKm;
    /// <summary>The longest seeker range of its anti-ship missiles, in km, from the game's weapon files. 0 for bombs only.</summary>
    public double SeekerKm;
    /// <summary>How far away it can be identified by eye, in km: the game's VisualIdentificationRange, or its fallback of
    /// 15 nm.</summary>
    public double VisualIdKm;
    /// <summary>Range of its longest radar that can see aircraft, in km, as the game gives it. 0 if it has none.</summary>
    public double AirRadarKm;
    /// <summary>An aircraft's range at cruise speed, in km, as the game gives it.</summary>
    public double CruiseRangeKm;
    /// <summary>An aircraft whose anti-ship weapons are bombs, so it must fly over its target.</summary>
    public bool Overfly;
    /// <summary>Aircraft in the air arm's basic unit, or 0 if no size was found. The enemy orders in units this size.</summary>
    public int UnitSize;
    /// <summary>Mines it can carry and lay in one trip.</summary>
    public int MineLoad;
    /// <summary>Troops a landing ship carries in a normal load.</summary>
    public int Troops;
    /// <summary>The ship's beam in metres, from the game's file. It is the width of water in which the ship hits a contact mine.</summary>
    public double BeamM;
    /// <summary>People it needs: its crew, and for an aircraft its ground crew too.</summary>
    public int Crew;
    /// <summary>Yearly cost to run with a full crew, in millions of today's dollars.</summary>
    public double RunningCost;
    /// <summary>Days it can stay away from port without supply, for a ship whose fuel is not counted.</summary>
    public double EnduranceDays;
    /// <summary>For a surface ship: published ranges in nautical miles at set speeds in knots, slowest first. Empty for
    /// submarines, nuclear ships and ships with no figures: they count days at sea instead. See Fuel.</summary>
    public List<(double Knots, double Nm)> FuelPoints = new List<(double Knots, double Nm)>();
    /// <summary>For a ship: its top speed in knots, from the game, and its economical cruising speed, from the sources.</summary>
    public double TopKnots, CruiseKnots;
    /// <summary>Its missile launchers can be refilled at sea from a supply ship that carries munitions.</summary>
    public bool ReloadAtSea;
    /// <summary>A supply ship that can pass munitions at sea, not only fuel.</summary>
    public bool TransfersMunitions;
    /// <summary>For a carrier: aircraft its air wing holds. For an aircraft: whether it can fly from a carrier.</summary>
    public int AirWing;
    public bool CarrierCapable;
    /// <summary>Which of this item's figures are guesses rather than sourced.</summary>
    public List<string> Guessed = new List<string>();

    public bool IsSubmarine => Kind == "submarine";
    public bool IsBattery => Kind == "battery";
    public bool IsMinefield => Kind == "minefield";
    public bool IsSweeper => Kind == "sweeper";
    /// <summary>Surface ships, including boats and sweepers.</summary>
    public bool IsSurface => Kind is "boat" or "sweeper" or "frigate" or "destroyer" or "cruiser" or "carrier" or "landing" or "supply";
    public bool IsCarrier => Kind == "carrier";
    public bool IsAirbase => Kind == "airbase";
    public bool IsSupply => Kind == "supply";
    public bool IsLanding => Kind == "landing";
    /// <summary>Surface ships that fight: not sweepers or landing ships.</summary>
    public bool IsWarship => IsSurface && !IsSweeper && !IsLanding && !IsSupply;
    public bool IsAircraft => Kind is "strike" or "fighter" or "patrol" or "aew" or "helicopter";
    public bool IsSamSite => Kind == "samsite";
    public bool IsRadarSite => Kind == "radar";
    /// <summary>Things that stand on the coast: shore batteries, anti-air sites, radars and airbases.</summary>
    public bool IsShore => IsBattery || IsSamSite || IsRadarSite || IsAirbase;
    /// <summary>Whether it can be ordered: it needs a sourced or marked build time.</summary>
    public bool CanOrder => BuildMonths > 0;

    /// <summary>How far it flies to attack or search and still come home, in km.</summary>
    public double RadiusKm => CruiseRangeKm * Tuning.RadiusShareOfRange;

    public int LoadOf(WeaponClass c) => Load.TryGetValue(c, out var n) ? n : 0;
    public double WarheadOf(WeaponClass c) => Warhead.TryGetValue(c, out var w) ? w : 0;
    public double RangeOf(WeaponClass c) => RangeKm.TryGetValue(c, out var r) ? r : 0;
    public double RoundPriceOf(WeaponClass c) => RoundPrice.TryGetValue(c, out var p) ? p : 0;
}
