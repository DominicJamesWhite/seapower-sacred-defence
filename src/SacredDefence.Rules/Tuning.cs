namespace SacredDefence;

/// <summary>
/// Modelling assumptions. None of these is a researched fact: each is a setting to tune until the campaign
/// plays well. Sourced figures (prices, build times, magazines) come from the catalogue, never from here.
/// </summary>
public static class Tuning
{
    // ---------- Money ----------

    /// <summary>Yearly cost of crews, fuel and repairs at full readiness, as a share of purchase price.</summary>
    public const double RunningCostShare = 0.05;
    /// <summary>Share of the full running cost paid with a reduced crew, and in reserve.</summary>
    public const double ReducedCrewCost = 0.5, ReserveCost = 0.15;
    /// <summary>Yearly cost of each intelligence level, in millions.</summary>
    public const double IntelCostPerLevel = 15;
    /// <summary>Wartime budgets rise by this factor.</summary>
    public const double WarBudgetFactor = 1.5;

    // ---------- Readiness ----------

    /// <summary>The readiness each crew level settles at.</summary>
    public const double FullReadiness = 1.0, ReducedReadiness = 0.6, ReserveReadiness = 0.2;
    /// <summary>How far readiness moves towards its level each month, up and down.</summary>
    public const double ReadinessGainPerMonth = 0.08, ReadinessLossPerMonth = 0.05;
    /// <summary>Readiness of a new ship, before its crew has worked up.</summary>
    public const double NewShipReadiness = 0.5;

    // ---------- Battle ----------

    /// <summary>Hits a hull takes before sinking: a base plus one per this many tonnes.</summary>
    public const double HitPointsBase = 0.5, TonnesPerHitPoint = 3000;
    /// <summary>A shore battery's hit points.</summary>
    public const double BatteryHitPoints = 1.0;
    /// <summary>Damage from one hit is the game's warhead power divided by this.</summary>
    public const double WarheadPerHitPoint = 50;
    /// <summary>Chance a missile flies true and finds its target, before defences, at full readiness.</summary>
    public const double MissileReachChance = 0.7;
    /// <summary>Chance one anti-air missile kills one incoming missile, at full readiness.</summary>
    public const double SamKillChance = 0.4;
    /// <summary>Anti-air missiles fired at each incoming missile, at most.</summary>
    public const int SamsPerIncoming = 2;
    /// <summary>Anti-air missiles a ship can guide at once per round: more for a ship with a big magazine.</summary>
    public const int SamChannelsLarge = 4, SamChannelsSmall = 2, LargeMagazine = 20;
    /// <summary>Chance guns and decoys stop a missile that got past the anti-air missiles.</summary>
    public const double PointDefenceChance = 0.1;
    /// <summary>Salvo exchanges in one battle.</summary>
    public const int BattleRounds = 2;
    /// <summary>Chance the enemy finds a shore battery during one battle, so it can be shot at.</summary>
    public const double BatteryFoundChance = 0.2;
    /// <summary>Torpedoes a submarine fires in one attack, and the chance each hits.</summary>
    public const int TorpedoesPerAttack = 4;
    public const double TorpedoHitChance = 0.4;
    /// <summary>Chance an enemy force finds a submarine: 1 - exp(-anti-submarine rounds / this).</summary>
    public const double SubDetectScale = 30;
    /// <summary>Chance a found submarine is sunk.</summary>
    public const double SubKillChance = 0.5;

    // ---------- Scouting ----------

    /// <summary>The horizon limits radar against ships: the furthest a ship, a shore site and a surfaced submarine can see, in km.</summary>
    public const double ShipHorizonKm = 35, ShoreHorizonKm = 50, SubmarineHorizonKm = 15;
    /// <summary>Chance a unit finds an enemy fleet in its zone each day: 1 - exp(-radar reach / this).</summary>
    public const double ZoneSearchKm = 60;
    /// <summary>Chance each day that coast watchers report an enemy fleet in a zone off the defender's coast.</summary>
    public const double CoastWatchChance = 0.2;
    /// <summary>Chance each day that a submarine reports an enemy fleet in its zone.</summary>
    public const double SubmarineReportChance = 0.3;

    // ---------- Mines ----------

    /// <summary>Chance a ship entering a mined zone hits a mine: 1 - exp(-mines / this).</summary>
    public const double MineDensityScale = 400;
    /// <summary>The game's sea_mine warhead power.</summary>
    public const double MineWarhead = 80;
    /// <summary>Mines one sweeper clears in a day.</summary>
    public const int SweptPerDay = 10;
    /// <summary>Mines in one minefield item.</summary>
    public const int MinesPerField = 50;

    // ---------- War ----------

    /// <summary>Days of outside pressure before a ceasefire is forced, and how long a ceasefire lasts.</summary>
    public const int DaysToCeasefire = 45, CeasefireDays = 60;
    /// <summary>Days the attacker must hold its goal zone to win.</summary>
    public const int DaysToHoldGoal = 14;
    /// <summary>The attacker's will to fight falls each day, and recovers by this much in a ceasefire. The recovery must stay below
    /// the loss between ceasefires (DaysToCeasefire x WillLossPerDay), or a war can run for ever.</summary>
    public const double WillLossPerDay = 0.004, WillRecovery = 0.1;
    /// <summary>The attacker retreats to repair below this share of its fleet's strength, and returns above the second.</summary>
    public const double RetreatBelow = 0.5, ReturnAbove = 0.85;
    /// <summary>Damage repaired per day in port.</summary>
    public const double RepairPerDay = 0.03;
    /// <summary>Chance per day that a supplier on bad terms stops sending spare parts, and the readiness lost each day after.</summary>
    public const double SparesCutChancePerDay = 1.0 / 60, SparesCutReadinessLossPerDay = 0.004;

    // ---------- The neighbour ----------

    /// <summary>The earliest month the neighbour plans to be ready, chosen at random between these.</summary>
    public const int EarliestWarMonthMin = 36, EarliestWarMonthMax = 96;
    /// <summary>The losses the neighbour will accept, as a share of its fleet's value, and how fast that grows each year.</summary>
    public const double ResolveShare = 0.15, ResolveGrowthPerYear = 0.12;
    /// <summary>The neighbour only attacks with a fleet worth at least this many times the player's.</summary>
    public const double AttackValueRatio = 1.5;
    /// <summary>Share of expected damage that ends in a sinking, for the neighbour's cost estimate.</summary>
    public const double DamageToLossShare = 0.6;
    /// <summary>How wrong the neighbour's view of the player is: the spread of a log-normal error.</summary>
    public const double NeighbourIntelError = 0.25;
    /// <summary>Share of its budget the neighbour keeps in hand rather than spending.</summary>
    public const double NeighbourReserveShare = 0.1;

    // ---------- Intelligence and events ----------

    /// <summary>Spread of the player's error about enemy numbers at intelligence level 0; halves at level 1, and so on.</summary>
    public const double IntelError = 0.5;
    /// <summary>Monthly chances of a tension event and of a leak.</summary>
    public const double TensionEventChance = 0.03, LeakChance = 0.04;

    // ---------- Suppliers ----------

    /// <summary>Change in a supplier's view of the player when the player buys from it, and from one of its rivals.</summary>
    public const double BuyGoodwill = 0.05, RivalIllwill = 0.03;
    /// <summary>A supplier refuses to sell below this, and may stop spare parts in war below the second.</summary>
    public const double RefuseBelow = 0.0, SparesRiskBelow = 0.3;
}
