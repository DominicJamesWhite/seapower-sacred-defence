using System;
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
    /// <summary>Second-hand: "only" if the price is already that of a second-hand sale, so it
    /// is sold no other way and so never in a starting navy, "no" if never offered, or empty.</summary>
    public string SecondHand = "";
    public int BuildMonths;
    /// <summary>Millions of today's US dollars, new: hull plus the missiles and torpedoes it carries.</summary>
    public double Price;
    /// <summary>The missiles' and torpedoes' part of the price. It does not fall with age.</summary>
    public double Armament;
    /// <summary>The years the first and last of the class entered service, or 0 if not known, as for shore sites.</summary>
    public int FirstYear, LastYear;
    /// <summary>How many were built, or 0 if not known.</summary>
    public int Built;
    /// <summary>Whether it was still being built when the campaign starts.</summary>
    public bool InProduction = true;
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
    /// <summary>How far its radars see a submarine's raised mast in a calm sea, in km: the game's radar equation against
    /// the game's echo of 0.01 m² for a mast, for radars the game lets see periscopes. 0 if it has none.</summary>
    public double MastRadarKm;
    /// <summary>A diesel-electric submarine's battery, as the game gives it. Null for a vessel with none.</summary>
    public BatteryFigures Battery;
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
    /// <summary>What fixed sites on land its weapons can hit, from the game's weapon files: the best of its rounds.</summary>
    public LandReach LandAttack;
    /// <summary>Aircraft in the air arm's basic unit, or 0 if no size was found. The enemy orders in units this size.</summary>
    public int UnitSize;
    /// <summary>Mines it can carry and lay in one trip.</summary>
    public int MineLoad;
    /// <summary>Troops a landing ship carries in a normal load.</summary>
    public int Troops;
    /// <summary>The ship's beam in metres, from the game's file. It is the width of water in which the ship hits a contact mine.</summary>
    public double BeamM;
    /// <summary>For a land unit, the game's damage points: the warhead power that destroys it. 0 for others.</summary>
    public double DamagePoints;
    /// <summary>For a land unit, how far its game model reaches from its middle, in metres: one launcher of a battery the
    /// mod lays out piece by piece. 0 for others.</summary>
    public double FootprintM;
    /// <summary>For an airfield, the most aircraft the game lets it hold. It drops any more.</summary>
    public int AirCapacity;
    /// <summary>For an aircraft type, the game's own squadrons of it: each one's key in the game, which sets its markings, and
    /// its name. Those of the type's own nation come first.</summary>
    public List<(string key, string name)> Squadrons = new List<(string, string)>();
    /// <summary>The game's key for aircraft of the type in no named squadron.</summary>
    public string PlainSquadron = "Squadron1";
    /// <summary>People it needs: its crew, and for an aircraft its ground crew too.</summary>
    public int Crew;
    /// <summary>A submarine's speed on station, in knots: Tuning.DieselStationKnots for a diesel boat, where it snorkels
    /// least, otherwise Tuning.SubQuietKnots.</summary>
    public double QuietKnots => !Nuclear && Battery != null ? Tuning.DieselStationKnots : Tuning.SubQuietKnots;
    /// <summary>Yearly cost to run with a full crew at a rich country's pay, in millions of today's dollars, and how much of
    /// that is pay.</summary>
    public double RunningCost, Pay;
    /// <summary>Yearly cost to run for a side whose pay is this share of a rich country's. See Side.PayLevel.</summary>
    public double RunningCostAt(double payLevel) => RunningCost - Pay * (1 - payLevel);
    /// <summary>Yearly cost to run one of an age: Tuning.AgeRunningGrowth more or less for each year past or short of half
    /// its life.</summary>
    public double RunningCostAt(double payLevel, double ageYears) =>
        RunningCostAt(payLevel) * Math.Pow(1 + Tuning.AgeRunningGrowth, ageYears - Campaign.ServiceLifeYears(this) / 2);
    /// <summary>The readiness one of an age can reach: Tuning.OldReadinessLossPerYear less for each year past its life.</summary>
    public double ReadinessAt(double ageYears) =>
        Math.Max(0, 1 - Tuning.OldReadinessLossPerYear * Math.Max(0, ageYears - Campaign.ServiceLifeYears(this)));
    /// <summary>
    /// The service one of an age has left, as a share of a new one's, with each year discounted at
    /// Tuning.ServiceDiscountRate: (1 - e^(-r × years left)) ÷ (1 - e^(-r × life)). Years left come from a Weibull
    /// survival curve with mean equal to the class's life and shape Tuning.RetirementShape, so an old unit still has a few
    /// years and the share never reaches zero.
    /// </summary>
    public double ServiceLeftAt(double ageYears)
    {
        double life = Campaign.ServiceLifeYears(this), r = Tuning.ServiceDiscountRate;
        return (1 - Math.Exp(-r * YearsLeftAt(ageYears, life))) / (1 - Math.Exp(-r * life));
    }

    /// <summary>Expected years left for a unit of an age on a Weibull curve of mean life: the area under the survival
    /// curve past its age, over the share that survive to it.</summary>
    static double YearsLeftAt(double age, double life)
    {
        double k = Tuning.RetirementShape, scale = life / Gamma(1 + 1 / k), a = Math.Pow(age / scale, k);
        // S(age + u) ÷ S(age) by Simpson's rule out to 10 scales, where it is too small to matter.
        const int steps = 400;
        double h = 10 * scale / steps, sum = 0;
        for (int j = 0; j <= steps; j++)
        {
            double f = Math.Exp(a - Math.Pow((age + j * h) / scale, k));
            sum += f * (j == 0 || j == steps ? 1 : j % 2 == 1 ? 4 : 2);
        }
        return sum * h / 3;
    }

    /// <summary>The gamma function, by Lanczos's approximation.</summary>
    static double Gamma(double x)
    {
        double[] g = { 676.5203681218851, -1259.1392167224028, 771.32342877765313, -176.61502916214059,
                       12.507343278686905, -0.13857109526572012, 9.9843695780195716e-6, 1.5056327351493116e-7 };
        x -= 1;
        double sum = 0.99999999999980993, t = x + 7.5;
        for (int j = 0; j < g.Length; j++) sum += g[j] / (x + j + 1);
        return Math.Sqrt(2 * Math.PI) * Math.Pow(t, x + 0.5) * Math.Exp(-t) * sum;
    }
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

    /// <summary>Its torpedoes that can hit a ship: every torpedo on a submarine, anti-ship torpedoes on anything else.
    /// They are also counted in the anti-ship class. Warhead is the most powerful torpedo's own Power, not an average.</summary>
    public RoundGroup Torpedo = new RoundGroup();
    /// <summary>Its anti-ship rounds that are not torpedoes: missiles, and an aircraft's bombs. They are also counted in
    /// the anti-ship class. Warhead is the average Power.</summary>
    public RoundGroup AntiShipMissile = new RoundGroup();
    /// <summary>Its close-in anti-submarine weapons, which the anti-sub class leaves out: RBU, Limbo, Squid, Hedgehog
    /// and depth charges, from ships and aircraft. Warhead is the average Power.</summary>
    public RoundGroup CloseAntiSub = new RoundGroup();
    /// <summary>The game's chance that one of its anti-air missiles kills what it reaches: KillProbability times the
    /// launch, seeker and warhead reliability, averaged over the anti-air load. 0 with none.</summary>
    public double AntiAirKill;
    /// <summary>The longest active and passive ranges of its own sonars, in km, from the game's sensors.ini.</summary>
    public double SonarActiveKm, SonarPassiveKm;
    /// <summary>Kinds of its own sonar: "hull", "towed", "vds", "dipping" and "intercept" (one that hears only active
    /// sonars). Empty with none.</summary>
    public List<string> SonarKinds = new List<string>();
    /// <summary>The longest sonar range of any sonobuoy it carries, in km: for an aircraft, in any stock loadout of the era.</summary>
    public double SonobuoyKm;
    /// <summary>What a vessel sounds like to a sonar, from its game file. All 0 for aircraft and land units.</summary>
    public NoiseFigures Noise = new NoiseFigures();
    /// <summary>Its chaff, decoys, jammers and close-in weapons, from the game's files.</summary>
    public SoftKillFigures SoftKill = new SoftKillFigures();
    /// <summary>Its best gun for firing at ships. All 0 with none.</summary>
    public GunFigures Gun = new GunFigures();
    /// <summary>The rounds it fires at fixed sites on land, apart from its anti-ship load.</summary>
    public LandLoad Land = new LandLoad();
    /// <summary>For an aircraft whose anti-ship load is bombs: how many it drops in one pass. 0 otherwise.</summary>
    public int Stick;
    /// <summary>A vessel driven by a reactor, from its game file.</summary>
    public bool Nuclear;

    /// <summary>
    /// Hours a diesel-electric submarine runs on a full battery at that speed, as Sea Power drains it
    /// (Submarine.updateCurrentPowerSystemInUse): range in nautical miles = capacity ÷ speed × top speed ×
    /// (top speed ÷ speed)^(1 ÷ discharge rate) ÷ 1000, over the speed, with the speed rounded to a whole knot. A Kobben
    /// runs 1.2 hours at 17 knots, 57 hours at 4 and 368 at 2. Infinite for a vessel with no battery, or stopped.
    /// </summary>
    public double BatteryHours(double knots)
    {
        var b = Battery;
        double v = Math.Round(Math.Abs(knots));
        if (b == null || v <= 0 || b.Capacity <= 0) return double.PositiveInfinity;
        double top = b.SubmergedKnots > 0 ? b.SubmergedKnots : TopKnots;
        return b.Capacity / v * top * Math.Pow(top / v, 1 / b.DischargeRate) / 1000 / v;
    }

    /// <summary>Hours it snorkels to fill a flat battery. The game charges at the recharge rate each second, doubled at
    /// Standard speed or slower, which covers every speed the game lets a submarine snorkel at. A Kobben takes 2.3 hours.</summary>
    public double ChargeHours => Battery == null || Battery.RechargeRate <= 0 ? 0 : Battery.Capacity / (2 * Battery.RechargeRate) / 3600;

    /// <summary>
    /// The share of its time a diesel-electric submarine going at that speed spends snorkelling. The game's submarines
    /// run their battery down and snorkel until it is full again, so the share is the charge hours over the battery and
    /// charge hours together. A Kobben snorkels under 1% of the time at 2 knots, 4% at 4 and 21% at 8. 0 for a nuclear
    /// submarine or one with no battery.
    /// </summary>
    public double SnorkelShare(double knots)
    {
        if (Battery == null || Nuclear) return 0;
        double battery = BatteryHours(knots), charge = ChargeHours;
        return double.IsInfinity(battery) || charge <= 0 ? 0 : charge / (battery + charge);
    }
    /// <summary>Whether it can be ordered or bought second-hand during the campaign. False for nuclear-powered vessels:
    /// none was exported between 1960 and 1985. A starting navy may still have one, as it stands for decades of buying.</summary>
    public bool ForSale = true;
    /// <summary>Speed on station, in knots. The game gives loiter the same range as cruise, so time on station is the
    /// range over this speed.</summary>
    public double LoiterKnots;
    /// <summary>Speed over a patrol station, in knots: the loiter speed, or the cruising speed if the game gives none, as
    /// for helicopters.</summary>
    public double StationKnots => LoiterKnots > 0 ? LoiterKnots : CruiseKnots > 0 ? CruiseKnots : Tuning.TypicalTransitKnots;
    /// <summary>For a carrier: the aircraft its game file says it operates.</summary>
    public List<string> Operates = new List<string>();
    /// <summary>Game units one item stands for, such as the launchers of a battery (tools/items.csv, count).</summary>
    public int Count = 1;
    /// <summary>For a launcher that cannot guide its own missiles: the game's radar units it needs within half a nautical
    /// mile, in its own task force, to fire.</summary>
    public List<string> Guidance = new List<string>();
    /// <summary>For a carrier, its deck; for a carrier aircraft, the deck it needs: helicopter, short (VTOL) or catapult,
    /// from the game's files. A carrier's deck is the most demanding its own aircraft need.</summary>
    public string Deck = "";
    static readonly string[] Decks = { "helicopter", "short", "catapult" };
    /// <summary>Whether a carrier's deck can take this aircraft: it needs no more than the deck has.</summary>
    public bool FitsDeck(Item carrier) => DeckRank <= carrier.DeckRank;
    /// <summary>How demanding its deck is: 0 for helicopter, 1 for short, 2 for catapult.</summary>
    public int DeckRank => Array.IndexOf(Decks, Deck);
    /// <summary>The game's own capability scores for it.</summary>
    public GameScores Scores = new GameScores();
    /// <summary>For a ship: how much of its air defence also guards a ship it escorts from the game's escort station, 0 to
    /// 1. Each anti-air weapon covers part of an attack's path to the guarded ship, averaged over bearings, as a share of
    /// what the same weapon would cover aboard that ship; the shares are weighted by each weapon's kills. Multiply by
    /// the anti-air score for the protection an escort gives.</summary>
    public double EscortCover;

    /// <summary>Submarines, including ballistic missile submarines.</summary>
    public bool IsSubmarine => Kind is "submarine" or "deterrent";
    public bool IsDeterrent => Kind == "deterrent";
    public bool IsBattery => Kind == "battery";
    public bool IsMinefield => Kind == "minefield";
    public bool IsSweeper => Kind == "sweeper";
    /// <summary>Surface ships, including boats, sweepers and support ships.</summary>
    public bool IsSurface => IsWarship || Kind is "sweeper" or "landing" or "supply" or "intelligence" or "sealift" or "auxiliary" or "decoy" or "target";
    public bool IsCarrier => Kind == "carrier";
    /// <summary>Somewhere aircraft fly from: a bought airbase, or one of the nation's own air bases.</summary>
    public bool IsAirbase => Kind is "airbase" or "airfield";
    public bool IsSupply => Kind == "supply";
    public bool IsLanding => Kind == "landing";
    /// <summary>Surface ships that fight: not sweepers, landing ships or support ships.</summary>
    public bool IsWarship => Kind is "boat" or "frigate" or "destroyer" or "cruiser" or "carrier";
    public bool IsAircraft => Kind is "strike" or "fighter" or "patrol" or "aew" or "helicopter" or "ew" or "tanker" or "transport" or "rescue" or "trainer";
    /// <summary>Helicopters of any kind, including transport and rescue helicopters, from the game's type.</summary>
    public bool IsRotary => IsAircraft && (Kind == "helicopter" || (Type ?? "").Contains("Helicopter"));
    public bool IsSamSite => Kind == "samsite";
    public bool IsRadarSite => Kind == "radar";
    public bool IsDepot => Kind == "depot";
    public bool IsDocks => Kind == "docks";
    /// <summary>The nation's own military sites, which it starts with and cannot buy: air bases, the ammunition depot and
    /// dry docks.</summary>
    public bool IsFixedSite => Kind is "airfield" or "depot" or "docks";
    /// <summary>Things that stand on land: shore batteries, anti-air sites, radars, airbases and the fixed sites.</summary>
    /// <summary>A shore site built into the ground where it stands, which cannot move once placed: a gun turret on a
    /// concrete base or in a fort, or a gun in a revetment (tools/research/shore-installations.md).</summary>
    public bool Emplaced => Key is "fin_100_56_TK" or "swe_ersta" or "nv_130mm_coastal_artillery";
    public bool IsShore => IsBattery || IsSamSite || IsRadarSite || IsAirbase || IsFixedSite;
    /// <summary>A class that was never built: the game's what-ifs and fictions. tools/ages.csv gives it a year but none
    /// built.</summary>
    public bool WhatIf => FirstYear > 0 && Built == 0;
    /// <summary>Whether it can be ordered: it needs a sourced or marked build time, and must be for sale.</summary>
    public bool CanOrder => BuildMonths > 0 && InProduction && ForSale;

    /// <summary>Ages of the newest and the oldest of the class when the campaign starts, in years, and the middle.</summary>
    public double YoungestAge => FirstYear == 0 ? 0 : Math.Max(0, Tuning.StartYear - LastYear);
    public double OldestAge => FirstYear == 0 ? 0 : Math.Max(0, Tuning.StartYear - FirstYear);
    public double StartAge => (YoungestAge + OldestAge) / 2;

    /// <summary>The share of its value the hull or airframe loses each year.</summary>
    double LossPerYear => !IsAircraft ? Tuning.ShipLossPerYear
        : IsLargeAircraft ? Tuning.LargeAircraftLossPerYear : Tuning.AircraftLossPerYear;

    /// <summary>Bombers, patrol and early-warning aircraft, which serve and lose value as large aircraft do.</summary>
    public bool IsLargeAircraft => IsAircraft && (Type == "Bomber" || Kind is "patrol" or "aew");

    /// <summary>What one of an age is worth, in millions of today's dollars: the hull loses the same share of its value
    /// every year, and the weapons aboard none. A price that is already a second-hand one does not fall.</summary>
    public double ValueAt(double ageYears) => IsShore || SecondHand == "only" ? Price
        : Armament + (Price - Armament) * Math.Pow(1 - LossPerYear, Math.Max(0, ageYears));

    /// <summary>What one costs in a starting navy, at the middle age of its class.</summary>
    public double StartPrice => ValueAt(StartAge);

    /// <summary>What its war stock costs on the first day: Tuning.StartingStockReloads refills of its magazines, at new
    /// prices.</summary>
    public double StartStockPrice => Tuning.StartingStockReloads
        * (LoadOf(WeaponClass.AntiShip) * RoundPriceOf(WeaponClass.AntiShip) + LoadOf(WeaponClass.AntiAir) * RoundPriceOf(WeaponClass.AntiAir)
           + LoadOf(WeaponClass.AntiSub) * RoundPriceOf(WeaponClass.AntiSub));

    /// <summary>What one costs a starting navy: its price at the middle age of its class, and its war stock.</summary>
    public double StartCost => StartPrice + StartStockPrice;

    /// <summary>How far it flies to attack or search and still come home, in km.</summary>
    public double RadiusKm => CruiseRangeKm * Tuning.RadiusShareOfRange;

    public int LoadOf(WeaponClass c) => Load.TryGetValue(c, out var n) ? n : 0;
    public double WarheadOf(WeaponClass c) => Warhead.TryGetValue(c, out var w) ? w : 0;
    public double RangeOf(WeaponClass c) => RangeKm.TryGetValue(c, out var r) ? r : 0;
    public double RoundPriceOf(WeaponClass c) => RoundPrice.TryGetValue(c, out var p) ? p : 0;
}

/// <summary>Scores from the game's own point-value calculator, read from its cache.</summary>
public class GameScores
{
    public int Points;
    public double AntiAir, AntiSurface, AntiSub, Scout, ElectronicWarfare, Land, Hosting;
}

/// <summary>Rounds of one kind an item carries, from the load that has the most of them. Figures the game does not
/// give for a kind stay 0.</summary>
public class RoundGroup
{
    /// <summary>How many it carries.</summary>
    public int Rounds;
    /// <summary>How far the longest-reaching one goes, in km: a missile's longest launch range, a torpedo's run at its
    /// slowest speed.</summary>
    public double RangeKm;
    /// <summary>For torpedoes: the longest run at the fastest speed setting, in km.</summary>
    public double RangeFastKm;
    /// <summary>Warhead power as the game rates it (WarheadData Power).</summary>
    public double Warhead;
    /// <summary>The game's chance that one round kills what it reaches: KillProbability times its launch, seeker and
    /// warhead reliability, averaged.</summary>
    public double Kill;
    /// <summary>The game's AntiCountermeasuresBonus, averaged: taken from the chance that chaff or a decoy spoofs the
    /// round. 1 means it cannot be spoofed, the game's value when the file gives none. It can be below 0.</summary>
    public double AntiCountermeasures;
    /// <summary>The game's AntiJammerBonus, averaged: taken from the chance that a jammer jams the round.</summary>
    public double AntiJammer;
}

/// <summary>What a vessel sounds like to a sonar, from the SensorData of its game file. Sea Power's SonarContactMath
/// adds these up as the noise the sonar hears.</summary>
public class NoiseFigures
{
    /// <summary>BaseNoise: sound level in dB at 1 m, at rest. A Los Angeles 124, a Foxtrot 134, a Knox 145.</summary>
    public double BaseDb;
    /// <summary>FlowNoise: dB added for each knot of speed.</summary>
    public double FlowDbPerKnot;
    /// <summary>CavitationNoise: dB added once the screws cavitate.</summary>
    public double CavitationDb;
}

/// <summary>An item's defences that turn a missile or torpedo aside, or shoot it down close in, from the game's files.</summary>
public class SoftKillFigures
{
    /// <summary>The best SpoofChance of its chaff, 0 to 1, or 0 with none. The game spoofs a missile with this chance
    /// less the missile's AntiCountermeasuresBonus (Missile.CalculateHitChance).</summary>
    public double Chaff;
    /// <summary>The best SpoofChance of its noisemakers and towed decoys, against torpedoes, or 0 with none.</summary>
    public double Decoy;
    /// <summary>The best JamChance of its defensive jammers, 0 to 1, or 0 with none. The game jams a radar-guided
    /// missile with this chance less its AntiJammerBonus, when the jammer covers the missile's radar band.</summary>
    public double Jam;
    /// <summary>Close-in weapon mounts, such as Phalanx or AK-630. Not counted for aircraft.</summary>
    public int CiwsMounts;
    /// <summary>The best MissileInterceptChance weapons.ini gives its close-in weapons, as a share, or 0 where it gives none.</summary>
    public double CiwsIntercept;
}

/// <summary>An item's best gun for firing at ships: the one with the most powerful shell that can hit a ship.</summary>
public class GunFigures
{
    /// <summary>The shell's MaxRange, in km.</summary>
    public double RangeKm;
    /// <summary>The shell's warhead Power. A 127 mm shell 5, a 152 mm 7.4; an Exocet 39.</summary>
    public double Power;
    /// <summary>Shells a minute from every mount firing that shell: FireRate times barrels.</summary>
    public int RoundsPerMinute;
    /// <summary>Mounts firing that shell.</summary>
    public int Mounts;
    /// <summary>Shells of that kind in their magazines.</summary>
    public int Shells;
}

/// <summary>The rounds an item fires at fixed sites on land. Only rounds that can hit land count, never torpedoes. For
/// an aircraft, the stock loadout of the era with the best land reach. Anti-radiation missiles drop out when other land
/// rounds are in the same load.</summary>
public class LandLoad
{
    /// <summary>Rounds that can hit a site on the shore.</summary>
    public int Rounds;
    /// <summary>Of those, the rounds that can hit a site inland too.</summary>
    public int InlandRounds;
    /// <summary>Average warhead Power.</summary>
    public double Warhead;
    /// <summary>The longest range of these rounds, in km.</summary>
    public double RangeKm;
    /// <summary>All bombs, so the aircraft flies over the site.</summary>
    public bool Bombs;
    /// <summary>All anti-radiation missiles: they hit only a site with a radar.</summary>
    public bool RadarOnly;
    /// <summary>What sites these rounds can reach. The same as the item's LandAttack.</summary>
    public LandReach Reach;
    /// <summary>For bombs: how many the aircraft drops in one pass.</summary>
    public int Stick;
    /// <summary>For an aircraft: the game's stock loadout these rounds come from.</summary>
    public string Loadout = "";
}

/// <summary>A diesel-electric submarine's battery and snorkel, from its game file.</summary>
public class BatteryFigures
{
    /// <summary>Capacity, in the game's units: a thousand of them carry it one nautical mile at top submerged speed.</summary>
    public double Capacity;
    /// <summary>DischargeRate: lower values give more range at low speed.</summary>
    public double DischargeRate;
    /// <summary>RechargeRate: capacity regained each second while snorkelling, doubled at Standard speed or slower.</summary>
    public double RechargeRate;
    /// <summary>Top speed submerged, in knots.</summary>
    public double SubmergedKnots;
    /// <summary>The fastest it may snorkel, in knots.</summary>
    public double SnorkelKnots;
    /// <summary>Its noise while its diesels run, in dB at 1 m. A Kobben's 151 against 128 on its battery.</summary>
    public double SnorkelDb;
}
