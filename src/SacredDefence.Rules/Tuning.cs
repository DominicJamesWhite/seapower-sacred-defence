namespace SacredDefence;

/// <summary>
/// Modelling assumptions. None of these is a researched fact: each is a setting to tune until the campaign
/// plays well. Sourced figures (prices, build times, magazines) come from the catalogue, never from here.
/// </summary>
public static class Tuning
{
    // ---------- Money ----------

    /// <summary>Share of the full crew a ship keeps when reduced, and in reserve; it pays the same share of its running cost.
    /// A laid-up ship with no crew pays the reserve share for upkeep.</summary>
    public const double ReducedCrewShare = 0.5, ReserveCrewShare = 0.15;
    /// <summary>Yearly cost of each intelligence level, in millions.</summary>
    public const double IntelCostPerLevel = 15;
    /// <summary>Wartime budgets rise by this factor.</summary>
    public const double WarBudgetFactor = 1.5;

    // ---------- People ----------

    /// <summary>Yearly naval budget, in millions of today's dollars, for each person a navy keeps at pay level 1: the median
    /// defence spending per serviceman of 10 rich nations in 1979, $42,300, times 4.65 for today's dollars (Military
    /// Balance 1979-80; tools/research/manpower-and-surplus.md). A side's pay level scales it.</summary>
    public const double SpendPerPerson = 0.197;
    /// <summary>Share of a navy's people who serve in crews, the rest ashore: the US Navy's sea-to-shore rotation of about
    /// 3 years to 2 (CBO, early 1980s; low confidence). No figure was found for a whole navy.</summary>
    public const double SeaGoingShare = 0.6;
    /// <summary>People trained each year beyond those who leave, as a share of the crew pool. A choice: the pace at which a
    /// navy can grow.</summary>
    public const double IntakeShareOfPool = 0.10;
    /// <summary>Share of a sunk unit's crew lost with it. A guess from the Falklands: about 30% on the Belgrano, 7% on Sheffield
    /// and Coventry, 12% on Ardent.</summary>
    public const double CrewLostWhenSunk = 0.1;
    /// <summary>Reservists recalled in war, as a share of the starting fleet's crews, and the days they take to report. A guess.</summary>
    public const double ReservistShare = 0.3;
    public const int ReservistDays = 14;
    /// <summary>Conscription multiplies the yearly intake by this, after basic training: a Soviet recruit had 9 weeks
    /// (tools/research/crews.md). The factor is a choice.</summary>
    public const double ConscriptIntakeFactor = 3;
    public const int ConscriptTrainingDays = 63;
    /// <summary>Readiness lost when every crew member is a conscript. Each crew loses its share of this. A choice.</summary>
    public const double ConscriptReadinessLoss = 0.4;

    // ---------- Upkeep ----------

    /// <summary>Days between refits and days a refit takes: US ships were overhauled every 3 to 5 years, for about a year
    /// (tools/research/running-costs.md). The model counts 360 days a year.</summary>
    public const int RefitIntervalDays = 4 * 360, RefitDays = 360;
    /// <summary>Readiness lost for each year a refit is overdue. A choice.</summary>
    public const double OverdueReadinessLossPerYear = 0.2;
    /// <summary>What a small country pays its people, as a share of a rich country's pay. The middle price level of
    /// countries with under half the US income per head was 44% of the US level in 1990 (World Bank, worked out:
    /// tools/research/running-costs.md). That pay follows the cost of living is a choice.</summary>
    public const double SmallCountryPayLevel = 0.44;
    /// <summary>A navy whose starting fleet is this or less, in millions, belongs to a small country and pays its wages,
    /// whichever side it is on. A design choice.</summary>
    public const double SmallNavyFleet = 1500;
    /// <summary>The share of a rich country's pay a navy pays, by its starting fleet.</summary>
    public static double PayLevelFor(double startFleet) => startFleet <= SmallNavyFleet ? SmallCountryPayLevel : 1;
    /// <summary>Service lives in years. Ships 30: hull and machinery (CBO, 1981). Small craft 23: Osa boats built 1960 to
    /// 1973 were mostly gone by about 1990 (worked out, middle of 17 to 30). Aircraft 15: the US planning figure (CBO, 1982).
    /// Bombers, patrol and early-warning aircraft 30: the Tu-16's median life of about 26 years, from the share still held
    /// in 1979, times 1.15 for the mean (tools/research/manpower-and-surplus.md).</summary>
    public const double ShipLifeYears = 30, SmallCraftLifeYears = 23, AircraftLifeYears = 15, LargeAircraftLifeYears = 30;
    /// <summary>The computer's starting fleet costs at most this share of its yearly budget to run, so a fleet of cheap old
    /// ships does not bankrupt it. A design choice.</summary>
    public const double StartRunningShareMax = 0.6;
    /// <summary>The year the campaign starts in, at 1 January.</summary>
    public const int StartYear = 1985;
    /// <summary>The share of its value a ship or submarine loses each year. Second-hand sales of US Perry and Dutch
    /// Kortenaer frigates fit 8.4%, with a likely range of 5.9% to 11.1% (tools/research/depreciation.md).</summary>
    public const double ShipLossPerYear = 0.084;
    /// <summary>The same for fighters, strike aircraft and helicopters, and for bombers, patrol and early warning aircraft:
    /// the US government's rates for its own (tools/research/depreciation.md).</summary>
    public const double AircraftLossPerYear = 0.0825, LargeAircraftLossPerYear = 0.066;
    /// <summary>Damage up to this share of a ship's hit points is light, and mended in port in this many days: HMS Plymouth
    /// was back in action about 6 days after bomb damage in 1982. The share is a choice.</summary>
    public const double LightDamageShare = 0.25, LightRepairDays = 6;
    /// <summary>Heavy damage is mended in a dock at this share of hit points in this many days: USS Stark took about 15
    /// months. That she lost about half her strength is a guess.</summary>
    public const double DockRepairShareOfHitPoints = 0.5, DockRepairDays = 450;
    /// <summary>Days of endurance a ship whose fuel is not counted keeps in hand: about the trip home.</summary>
    public const double FuelReserveDays = 1;
    /// <summary>The player is warned this many hours of cruising before a ship must turn for home for fuel.</summary>
    public const int FuelWarningHours = 12;
    /// <summary>Ships on patrol stay this long in each area of their patrol zone before sailing to the next. A design choice,
    /// not a measured figure: half a day lets a patrol cover two areas a day.</summary>
    public const int PatrolDwellMinutes = 12 * 60;
    /// <summary>The share of a full load of fuel a ship keeps in hand beyond the trip to the nearest friendly port. A modelling
    /// choice: published ranges already keep a reserve.</summary>
    public const double FuelReserveShare = 0.1;
    /// <summary>Share of aircraft fit to fly on any day: the US Navy's mission-capable rate in 1980 was reported as 59%
    /// (tools/research/running-costs.md, low confidence).</summary>
    public const double AircraftAvailability = 0.6;

    // ---------- Weather, coordination and stocks ----------

    /// <summary>Chance each day keeps yesterday's sea state, so that storms last a few days. A choice.</summary>
    public const double WeatherPersistence = 0.7;
    /// <summary>War stock on the first day, as reloads of the starting fleet. A choice.</summary>
    public const double StartingStockReloads = 1;
    /// <summary>The war stock the neighbour keeps, as reloads of its fleet. A choice.</summary>
    public const double NeighbourStockReloads = 1;
    /// <summary>Months from ordering missiles to their arrival. A guess: no source was found for missile delivery times.</summary>
    public const int StockDeliveryMonths = 6;

    // ---------- Industry ----------

    /// <summary>Hulls one supplier builds for one customer at once; later orders wait. Bath Iron Works had three Perry-class
    /// frigates on its building ways at its peak (tools/research/limits-other.md). One yard per customer is a choice.</summary>
    public const int HullsBuildingPerSupplier = 3;

    // ---------- Politics ----------

    /// <summary>Support for the navy at the start, and how far it drifts back each month in peace. Choices.</summary>
    public const double SupportStart = 0.5, SupportDriftPerMonth = 0.05;
    /// <summary>The most extra budget the player may ask for, and the support it costs each month per unit of extra:
    /// at the full 50% extra, about 0.04 a month. Choices.</summary>
    public const double MaxBudgetExtra = 0.5, SupportCostPerExtraPerMonth = 0.08;
    /// <summary>Below this, the extra budget is withdrawn and the base budget cut by the second share. Choices.</summary>
    public const double SupportFloor = 0.2, BudgetCutWhenSupportFails = 0.1;
    /// <summary>A contract at least this large, in millions, is a showpiece, and raises support by the second. Choices.</summary>
    public const double ShowpiecePrice = 500, ShowpieceSupport = 0.1;
    /// <summary>Being attacked raises the defender's support; each share of its starting crews lost raises it by the second.
    /// Britain's government gained support after its losses in 1982; Argentina's leader said after the Belgrano that
    /// "all that remained was to fight" (tools/research/limits-other.md). The sizes are choices.</summary>
    public const double RallyAtWarStart = 0.2, RallyPerCrewShareLost = 0.5;
    /// <summary>Outside pressure for a ceasefire added at each rung of the escalation ladder, as a share of the pressure from
    /// all trade stopped. The highest rung either side holds sets it. Rung 1 keeps the old weapons-free figure of 0.5.
    /// Design choices.</summary>
    public static readonly double[] RungPressure = { 0, 0.5, 1, 2 };
    /// <summary>How far each supplier's view of a side falls each day it holds each rung. Rung 1 keeps the old weapons-free
    /// figure. Design choices.</summary>
    public static readonly double[] RungIllwillPerDay = { 0, 0.002, 0.004, 0.008 };
    /// <summary>Days the computer takes to match a rung the human has climbed to: drawn from 1 to 3. A design choice.</summary>
    public const int RungMatchDaysLeast = 1, RungMatchDaysMost = 3;
    /// <summary>A computer admiral bolder than the first climbs to rung 2 by itself once its will falls below the second.
    /// Design choices.</summary>
    public const double RungBoldness = 0.6, RungClimbWill = 0.5;

    // ---------- National sites (docs/stakes-and-loops.md) ----------

    /// <summary>A site's value, in millions: its share of income and will together, times its owner's yearly budget, times
    /// this many years. A design choice: about what two years without it would cost.</summary>
    public const double SiteValueYears = 2;
    /// <summary>A hit on a site's part does the warhead's power times a draw between these: the game's blast damage to a
    /// system (Blastzone, Utils.RandomFloat(damage * 0.5, damage * 1.2)) at a direct hit.</summary>
    public static readonly (double least, double most) SiteHitDamage = (0.5, 1.2);
    /// <summary>A site's part is destroyed once its damage reaches this share of its integrity: the game's Destroyed damage
    /// tier, at 1% integrity left (BaseSystem.SetCurrentDamageType).</summary>
    public const double SitePartLostAt = 0.99;
    /// <summary>A site is destroyed when its destroyed parts pass this share of its damage points: the game destroys a land
    /// unit above 99% damage (LandUnit).</summary>
    public const double SiteWreckedAbove = 0.99;
    /// <summary>Every damaged site but the first in its side's repair order mends at this share of the full rate. A design
    /// choice.</summary>
    public const double SiteRepairOthers = 0.25;
    /// <summary>The defender's support rises by the will weight a civil site loses, times this. A design choice: no source
    /// puts a number on it. Britain's support hardened in 1982.</summary>
    public const double RallyPerCivilLoss = 0.5;
    /// <summary>The defender's support falls each day by the share of its income its sites have lost, times this. A design
    /// choice: half the income lost costs about 0.15 support a month.</summary>
    public const double SupportWearPerIncomeLost = 0.01;
    /// <summary>A hit on a civil site adds outside pressure for a ceasefire: this much for a whole site's health, and
    /// suppliers' views of the side that hit it fall by the second. Design choices, beside a merchant ship hit's 0.02.</summary>
    public const double CivilHitPressure = 0.1, CivilHitIllwill = 0.05;
    /// <summary>A blockade day counts when the defender's sites bring in less than this share of their income. A design
    /// choice.</summary>
    public const double RuinedIncomeShare = 0.5;
    /// <summary>For the attacker's sum before war: the days of raids on its sites it expects before its forces stop them,
    /// and the share of the defender's ships and submarines it expects to get through to their launch points. Design
    /// choices.</summary>
    public const double SiteRaidDays = 1, SiteRaidGetThrough = 0.5;
    /// <summary>For the score: points for each share of the human's sites' value kept, from 0 to 1. A design choice.</summary>
    public const double ScorePerSitesKept = 100;

    // ---------- Attacks on sites, warnings and cover (docs/stakes-and-loops.md) ----------

    /// <summary>The computer's raids on the enemy's sites: see SiteRaidOrders. All are design choices.
    /// <list type="bullet">
    /// <item>The hours between raids, from the boldest admiral to the least bold.</item>
    /// <item>The hours a raid is planned before it sets out. It is as long as the longest warning, so every warning can
    /// come before the raid sets out. Its ships wait at home meanwhile; its aircraft fly other missions.</item>
    /// <item>The most aircraft in a raid, besides its escorts.</item>
    /// </list></summary>
    public static readonly (double least, double most) SiteRaidGapHours = (24, 96);
    public const int SiteRaidPrepareHours = 48, SiteRaidPlanes = 4;
    /// <summary>How long the computer's air staff in the tactical view may strike a site after a raid on it sets out: the
    /// 12 hours a warning's window runs past the raid's arrival, and the flight there. A design choice.</summary>
    public const int SiteRaidLiveHours = 18;
    /// <summary>The air staffs and the computer's raids pass over a site with less than this share of its health left: it
    /// carries little now. A design choice.</summary>
    public const double SiteRaidLeastHealth = 0.2;
    /// <summary>The air staff weighs a national site the enemy's rung opens at this share of its value left when it chooses
    /// where its fighters guard, beside the price of its ships there. A design choice.</summary>
    public const double GuardSiteWeight = 0.25;
    /// <summary>A force on Cover patrols a square this many km across its station. Design choice.</summary>
    public const double CoverRadiusKm = 10;
    /// <summary>With no distance given, a force on Cover stands this share of its longest anti-air missile range from the
    /// site, so its missiles still reach over the site as it moves about its patrol square. Derived: the same share of a
    /// range LaunchPoint keeps for ships firing on a site. A force with no anti-air missiles stands CoverRadiusKm off,
    /// so its square reaches the site.</summary>
    public const double CoverReachShare = 0.8;

    /// <summary>
    /// Warnings of the enemy's raids on the human's sites, by intelligence level 0 to 3: the table in docs/stakes-and-loops.md,
    /// "Warning of the enemy's targets". Starting points, to be tuned in play.
    /// <list type="bullet">
    /// <item>The chance a planned raid is warned.</item>
    /// <item>The hours of warning before it sets out, least and most.</item>
    /// <item>False warnings for each true one. A bold admiral plants more: the rate is multiplied by 0.5 plus its boldness.</item>
    /// </list>
    /// </summary>
    public static readonly double[] WarningChance = { 0, 0.3, 0.55, 0.8 };
    public static readonly (double least, double most)[] WarningLeadHours = { (0, 0), (6, 12), (12, 24), (24, 48) };
    public static readonly double[] FalseWarningsPerTrue = { 0, 0.5, 0.25, 0.125 };
    public const double FalseWarningBase = 0.5;
    /// <summary>A warning's window runs from when the raid sets out to this many hours after it should arrive. A design
    /// choice.</summary>
    public const int WarningSlackHours = 12;

    // ---------- Bases ----------

    /// <summary>A foreign base's owner grants basing rights while its view of the player is at least this. A choice.</summary>
    public const double BaseRightsAbove = 0.3;

    // ---------- Movement ----------

    public const double KmPerNauticalMile = 1.852;

    /// <summary>How close a supply ship must be to refuel or rearm a ship at sea, in nm: Sea Power's default SupplyRange
    /// (SupplySystem.cs), as no ship in the game sets its own.</summary>
    public const double SupplyRangeNm = 0.2;

    /// <summary>The radius of the harbour of a port with no berths in the data, such as a foreign base: a ship inside it,
    /// at sea, is in port. It holds as many ships as it has clear 2 km squares; the rest wait outside. A design choice.</summary>
    public const double HarbourRadiusNm = 5;

    /// <summary>The width of a berth or anchorage slot, drawn as a square on the map: a little less than the 0.5 nm
    /// between the game's height points, on which tools/places.py lays the slots out. A design choice.</summary>
    public const double HarbourSlotNm = 0.4;

    /// <summary>Hours the computer defender keeps its ships out after it last tracked a landing ship, before they go back
    /// to their stations. A design choice.</summary>
    public const int DefenderGiveUpHours = 6;
    /// <summary>The computer defender meets warships within this many km of the objective, its home waters or its port, and
    /// the attacker's main force leaves its goal by as many to meet a ship it has seen. A Harpoon's reach: from there a
    /// ship can fire on the place itself.</summary>
    public const double SortieKm = 120;
    /// <summary>How near its own lanes and waters a navy's unseen ships are taken to be, in km. A design choice.</summary>
    public const double LikelyKm = 60;
    /// <summary>How far from a port a submarine barrier lies, in km, at most this share of the way to the enemy's port.
    /// Design choices.</summary>
    public const double BarrierKm = 80, BarrierShare = 0.4;

    /// <summary>The speed submarines sail round their patrol at, in knots. A design choice: slow enough to listen, fast enough
    /// to cover ground.</summary>
    public const double SubPatrolKnots = 6;

    // ---------- The war staff (docs/war-staff.md) ----------

    /// <summary>Hours between the attacker's reviews of its plan, and the days of loss it expects an advance to cost before
    /// it decides. Design choices.</summary>
    public const int ReviewHours = 6, AdvanceDays = 3;
    /// <summary>Minutes between reviews when news comes in. A design choice.</summary>
    public const int NewsReviewMinutes = 30;
    /// <summary>How near a submarine's last known place a hunter slows down to listen, and how near enemy warships make a
    /// ship hurry home, in km. A ship in a hurry sails at this share of its top speed. Design choices.</summary>
    public const double HuntSlowKm = 25, HurryHomeKm = 100, HurryShare = 0.9;
    /// <summary>The share of the enemy's surface fleet, by hit points, the attacker wants to have seen in a day before it
    /// moves on from finding it. A design choice.</summary>
    public const double FindShare = 0.5;
    /// <summary>The share of itself a force may expect to lose in a day where it waits. A design choice.</summary>
    public const double StandOffLoss = 0.05;
    /// <summary>How much of the odds it asks a commander gives up when out of time, and how pressed it must be to commit its
    /// reserve: see Urgency. Design choices.</summary>
    public const double UrgentOddsCut = 0.5, CommitReserveAt = 0.5;
    /// <summary>How far a strike plan's main force goes from the defender's waters after ships it has seen, in km. A design
    /// choice: about 7 hours at 15 knots.</summary>
    public const double StrikeLeashKm = 200;
    /// <summary>The share of their strike aircraft's radius that carriers keep within, so strikes have fuel to form up and
    /// fight. A design choice.</summary>
    public const double CarrierReachShare = 0.7;
    /// <summary>The fewest ships that sail as a force of their own: fewer join the carriers, or wait in port for more. A
    /// design choice.</summary>
    public const int ReinforceShips = 3;
    /// <summary>Hunts for submarines: how many at once, how far ships go, and how old a trail they follow, in hours. Design
    /// choices.</summary>
    public const int HuntsAtOnce = 2, HuntHours = 3;
    public const double HuntKm = 150;
    /// <summary>How much more danger than control allows a commander out of time accepts for its landing ships. A design
    /// choice.</summary>
    public const double LandingChance = 4;
    /// <summary>The share of its usual odds a defender asks against landing ships on their way. A design choice.</summary>
    public const double LandingOddsShare = 0.4;
    /// <summary>What a side's staff learn from a fight: the least share of a force, lost or expected lost, that teaches
    /// anything, and the most their error can grow to, either way. Design choices.</summary>
    public const double LessonLeast = 0.05, LessonMost = 4;
    /// <summary>Submarines a defender sends against a force it has seen, and the share of them it sends against a landing.
    /// Design choices.</summary>
    public const int SubmarinesPerThreat = 2;
    public const double SubmarinesPerLanding = 0.5;
    /// <summary>The most aircraft the air staff thinks of sending, before its concept's mass: twice the 100 of a Soviet strike
    /// on a carrier group (tools/research/navy-doctrines.md).</summary>
    public const int StrikeMostPlanes = 200;
    /// <summary>The share of its strike arm in reach that a side sends at least, when a target calls for more aircraft than
    /// it could ever send. A design choice.</summary>
    public const double StrikeArmShare = 0.7;
    /// <summary>The hours of the night that raids by boat aim to arrive in. A design choice: about nightfall and dawn at
    /// middle latitudes, whatever the season.</summary>
    public static readonly (int from, int to) NightHours = (20, 5);

    /// <summary>The computer attacker's main force gathers until this share of it, by strength, is there, or for these
    /// hours at most. Design choices.</summary>
    public const double GatheredShare = 0.8;
    public const int GatherHours = 24;
    /// <summary>One in this many of its frigates, destroyers and cruisers escorts its landing ships, and as many its supply
    /// ships if it has no carrier, up to MaxEscorts for each. Carriers' screens are in WarConcept. Design choices.</summary>
    public const int WarshipsPerEscort = 4, MaxEscorts = 4;
    /// <summary>The computer's ships form groups of up to this many. A ship joins a group within the first distance of its
    /// leader, and leaves it beyond the second, in km. Design choices.</summary>
    public const int GroupSize = 8;
    public const double GroupKm = 40, GroupLostKm = 80;
    /// <summary>How far apart the computer's task groups stand when several are sent to one place, in km: far enough to be
    /// groups of their own, near enough for their missiles to cover each other. A design choice.</summary>
    public const double GroupApartKm = 18;
    /// <summary>The attacking admiral's raids and probes: see CampaignOperations. All are design choices.
    /// <list type="bullet">
    /// <item>The hours the main force waits before it attacks, from the least patient admiral to the most, and the share of
    /// that for a plan of strikes, whose time is short.</item>
    /// <item>The hours between raids, from the boldest admiral to the least, and between probes.</item>
    /// <item>The share of the fleet that may be out on them, from the least bold to the boldest, and the most ships in a
    /// probe. A raid's are in WarConcept.</item>
    /// <item>The hours each stays at its target, and the most it may be out before it turns for home.</item>
    /// <item>The share of strength or weapons left below which it turns for home, and how near a probe must be to what it
    /// sees.</item>
    /// <item>The fuel a ship needs to go, as a multiple of the distance one way.</item>
    /// </list></summary>
    public static readonly (double least, double most) MainWaitHours = (12, 96), RaidGapHours = (36, 120), RaidShare = (0.3, 0.5);
    public const double StrikeWaitShare = 0.5, RaidBreakOff = 0.6, RaidWeapons = 0.4, ProbeSeenKm = 100, OperationFuel = 2.5;
    public const int ProbeGapHours = 48, ProbeShips = 2, RaidStayHours = 8, ProbeStayHours = 6, OperationHours = 96;
    /// <summary>The computer's submarines patrol areas within this many km of the place they are sent to: its goal or the
    /// defender's waters for the attacker, the objective or a port for the defender. A design choice.</summary>
    public const double SubmarineSpreadKm = 120;

    /// <summary>The step a time jump in peace runs in, in minutes: two hours. Nothing happens between ships in peace, but
    /// ships burn fuel: a short step keeps a fast boat from burning past its reserve within one step. A design choice.</summary>
    public const int PeaceJumpMinutes = 120;

    /// <summary>The radius of a home port's anchorage, drawn on the map, as tools/places.py lays its slots out: every
    /// slot lies within it. A design choice.</summary>
    public const double AnchorageRadiusNm = 1;

    /// <summary>How far from a harbour's first slot, in km east or north, a ship is checked for holding one of its slots:
    /// wider than any harbour tools/places.py lays out, which spans at most 60 nm.</summary>
    public const double HarbourSearchKm = 120;

    /// <summary>How close to its group's leader a ship sailing to join counts as joined, in nm. A guess, chosen by the
    /// user.</summary>
    public const double JoinedNm = 5;
    /// <summary>The speed used to time trips a whole force makes, such as minelaying: 15 knots, about the middle of the
    /// sourced cruising speeds (7 to 20 knots). A choice.</summary>
    public const double TypicalTransitKnots = 15;

    /// <summary>Hours a ferry flight spends on the ground between legs, to refuel and rest the crew. A choice.</summary>
    public const double FerryStopHours = 12;

    // ---------- Second-hand market (tools/research/second-hand-west.md and second-hand-east.md) ----------

    /// <summary>Offers each supplier may make in a year, from none up to this. A choice.</summary>
    public const int UsedOffersPerSupplierMax = 2;
    /// <summary>How many times likelier a hull no longer built new is to be offered than one still in production. Carriers
    /// are no likelier. A choice, so the market sells mostly old ships.</summary>
    public const int UsedOldHullWeight = 4;
    /// <summary>The youngest hull offered. A choice.</summary>
    public const double UsedMinAgeYears = 8;
    /// <summary>The largest Soviet discount found was 63%, for Egypt, Syria and Algeria; 60% here. Credit over 10 years at
    /// 2%, as India had.</summary>
    public const double UsedMaxDiscount = 0.6, UsedCreditRate = 0.02;
    public const int UsedCreditYears = 10;
    /// <summary>Months from the deal to handover for a hull taken as it stands. A ship handed over the day its old crew
    /// left came at once; a month here for the paperwork, a choice.</summary>
    public const int UsedHandoverMonths = 1;
    /// <summary>Training with the seller for a crew new to its ships: the first Soviet-trained crews took 6 to 18 months.</summary>
    public const int UsedNewSupplierTrainingMonths = 12;
    /// <summary>The chance each month that the neighbour looks at the market. A choice.</summary>
    public const double NeighbourUsedChance = 0.25;

    // ---------- Readiness ----------

    /// <summary>The readiness each crew level settles at.</summary>
    public const double FullReadiness = 1.0, ReducedReadiness = 0.6, ReserveReadiness = 0.2;
    /// <summary>How far readiness moves towards its level each month, up and down.</summary>
    public const double ReadinessGainPerMonth = 0.08, ReadinessLossPerMonth = 0.05;
    /// <summary>Readiness of a new ship, before its crew has worked up.</summary>
    public const double NewShipReadiness = 0.5;

    // ---------- Damage and the planning estimates ----------
    // Mines do damage in hit points. The other figures here feed the planning estimates (CampaignControl, SiteRisk,
    // RaidGetsThrough): sums the player and the computer plan with. They resolve no fight: the game fights every battle.

    /// <summary>Hits a hull takes before sinking: a base plus one per this many tonnes.</summary>
    public const double HitPointsBase = 0.5, TonnesPerHitPoint = 3000;
    /// <summary>Hit points of a shore site whose model gives no damage points. Others take theirs from the model: see
    /// Unit.HitPoints.</summary>
    public const double BatteryHitPoints = 1.0;
    /// <summary>Damage from one hit is the game's warhead power divided by this.</summary>
    public const double WarheadPerHitPoint = 50;
    /// <summary>Chance a missile flies true and finds its target, before defences, at full readiness.</summary>
    public const double MissileReachChance = 0.7;
    /// <summary>Chance one anti-air missile kills one incoming missile, at full readiness.</summary>
    public const double SamKillChance = 0.4;
    /// <summary>Anti-air missiles a ship can guide at once per round: more for a ship with a big magazine.</summary>
    public const int SamChannelsLarge = 4, SamChannelsSmall = 2, LargeMagazine = 20;
    /// <summary>Chance guns and decoys stop a missile that got past the anti-air missiles.</summary>
    public const double PointDefenceChance = 0.1;
    /// <summary>Salvo exchanges the estimates count in a day's fighting.</summary>
    public const int BattleRounds = 2;
    /// <summary>Torpedoes a submarine fires in one attack, and the chance each hits.</summary>
    public const int TorpedoesPerAttack = 4;
    public const double TorpedoHitChance = 0.4;
    /// <summary>Chance an enemy force finds a submarine: 1 - exp(-hunting / this), where hunting adds up the game's
    /// anti-submarine scores of its hunters (see Campaign.Hunting). A Knox frigate scores 24.</summary>
    public const double SubDetectScale = 30;
    /// <summary>The noise, in dB at 1 m, against which a sonar's rated passive range holds. A choice: a warship at low
    /// speed, such as a Knox (145 dB at rest) or a Foxtrot snorkelling.</summary>
    public const double SonarReferenceDb = 140;
    /// <summary>How the chance to find a submarine grows with a sonar's margin: the share of the best chance is
    /// 1 - exp(-margin / this), where the margin is how far the sonar hears the submarine over its distance. A choice.</summary>
    public const double SonarMarginScale = 2;
    /// <summary>Chance a sonar at full readiness finds a submarine within its reach in one 10-minute step of searching. A
    /// choice: a submarine well within a sonar's reach is found in about 3 hours on average.</summary>
    public const double SonarSearchChance = 0.05;
    /// <summary>A nuclear submarine's speed on station, in knots: slow, to stay quiet. A choice.</summary>
    public const double SubQuietKnots = 5;
    /// <summary>A diesel submarine's speed on station, in knots: the speed at which it snorkels least. A Kobben at 2
    /// knots snorkels under 1% of the time, at 5 knots 11 times as long. Snorkel boats crept at 2 to 3 knots on battery
    /// in 1944 (OEG Report 51). A choice (tools/research/patrol-exposure.md).</summary>
    public const double DieselStationKnots = 2;
    /// <summary>Ships of one side within this many km of a unit in a fight join it: a group in formation. A choice: ships
    /// in a group stand 2 nm apart in the tactical view.</summary>
    public const double FormationKm = 10;

    // ---------- The clock ----------

    public const int MinutesPerDay = 1440;

    /// <summary>The time of day a campaign starts, in minutes after midnight: noon, so the first view is in daylight. A

    /// design choice.</summary>

    public const int StartMinuteOfDay = 12 * 60;
    /// <summary>Days in a month of peace. The model counts 360 days a year.</summary>
    public const int DaysPerMonth = 30;
    /// <summary>Minutes of war in one step of the clock.</summary>
    public const int StepMinutes = 10;
    /// <summary>How long a side keeps acting on what it saw of an enemy ship. A modelling choice: in 6 hours a ship at 15
    /// knots has sailed 170 km, about five areas, and where it was seen no longer says where it is.</summary>
    public const int ContactMinutes = 360;
    /// <summary>Units that fought each other in the game do not start another fight between them in this time, so they do
    /// not stop a time jump again, unless a new unit comes within reach. A modelling choice.</summary>
    public const int BattleGapMinutes = 360;
    /// <summary>Time on the ground between landing and flying again: refuelling, rearming and checks. A modelling choice,
    /// to be checked when the war is rebalanced: it gives a short-range jet two or three sorties a day, and a patrol
    /// aircraft one long patrol.</summary>
    public const int TurnaroundMinutes = 240;

    // ---------- Scouting ----------

    /// <summary>The horizon limits radar against ships: the furthest a ship, a shore site and a submarine at periscope depth can see, in km.</summary>
    public const double ShipHorizonKm = 35, ShoreHorizonKm = 50, SubmarineHorizonKm = 15;
    /// <summary>Chance each day that coast watchers report an enemy fleet in a zone off the defender's coast.</summary>
    public const double CoastWatchChance = 0.2;

    // ---------- Air ----------

    /// <summary>An aircraft's combat radius as a share of the game's cruise range: out, back, a reserve and time over the target.</summary>
    public const double RadiusShareOfRange = 0.35;
    /// <summary>The furthest an aircraft's radar sees ships from patrol height, in km. Without a sea-search radar it searches by eye to the second figure.</summary>
    public const double AircraftHorizonKm = 300, AircraftEyeKm = 20;
    /// <summary>Chance one patrol sortie over a coastal zone finds each enemy shore battery there. Trucks hide among the coast's clutter.</summary>
    public const double AirBatteryFindChance = 0.15;
    /// <summary>Chance one air-to-air missile kills its target at full readiness, as the estimates count it.</summary>
    public const double AamKillChance = 0.25;
    /// <summary>Share of the fighters ready on the ground that a side sends with a strike as it sets out. The rest guard.</summary>
    public const double EscortShare = 0.5;
    /// <summary>Chance one anti-air missile kills an aircraft at full readiness. Aircraft dodge and jam better than missiles.</summary>
    public const double SamKillAircraftChance = 0.2;
    /// <summary>Anti-air missiles a site or ship fires at each aircraft at most.</summary>
    public const int SamsPerAircraft = 2;
    /// <summary>Chance one bomb dropped from overhead hits a ship, at full readiness.</summary>
    public const double BombHitChance = 0.25;
    /// <summary>How far from a strike's aim point its aircraft take their targets, in nautical miles: Sea Power's own
    /// strike radius (AirStrike, 10 NM).</summary>
    public const double StrikeTargetNm = 10;
    /// <summary>How far from where they wait fighters on guard cover, in km: about the reach of a fighter directed by a
    /// ground or airborne radar. A patrol nearing enemy fighters within this stops a time jump. A modelling choice.</summary>
    public const double GuardRadiusKm = 100;
    /// <summary>Half the side of the box a patrol flies round on station, in km, as the mod flies it in the game. It looks
    /// for submarines within this and its sonobuoys' or sonar's reach.</summary>
    public const double PatrolBoxKm = 15;
    /// <summary>Longest a strike's flight waits over the target for the rest of its package, in minutes. A modelling
    /// choice: about the fuel a strike keeps in hand.</summary>
    public const int FormUpMinutes = 30;
    /// <summary>The damage of a typical strike, for weighing targets alike: this many hits of this warhead, an Exocet's
    /// power in Sea Power. A modelling choice.</summary>
    public const int StrikeWorthHits = 2;
    public const double StrikeWorthWarhead = 39;
    /// <summary>Aircraft the enemy orders at once when no real unit size was found.</summary>
    public const int DefaultOrderSize = 6;

    // ---------- Mines ----------

    /// <summary>The game's sea_mine warhead power.</summary>
    public const double MineWarhead = 80;
    /// <summary>Mines one sweeper clears from a lane in a day. Wonsan, 10 October 1950: 4 sweepers destroyed 18 mines on the
    /// first day. tools/research/mines.md.</summary>
    public const double SweptPerDay = 4.5;
    /// <summary>Width of the lane an attacker sweeps and keeps to, in km: 1,000 yards, as off Kuwait in 1991. Korea used
    /// 1,500 to 3,000 yards. tools/research/mines.md.</summary>
    public const double SweptLaneWidthKm = 0.91;
    /// <summary>Beam of a merchant ship, in metres, for the chance the player's own trade meets its mines: the median beam of
    /// the game's 29 merchant ship files (civ_ms_*) that give one, from 12.8 m to 51.8 m.</summary>
    public const double MerchantBeamM = 25;
    /// <summary>The deepest water a moored mine can be laid in, in metres: the cable of the Soviet Model 1908 mine, in service
    /// until the 1960s. tools/research/mines.md.</summary>
    public const double MooredMineMaxDepthM = 110;
    /// <summary>A computer fleet stops short of a known enemy minefield while a ship's chance of a hit crossing it is above
    /// this, and waits for its sweepers to clear the lane, if it has any. A choice for how the enemy behaves.</summary>
    public const double AcceptableMineRisk = 0.05;
    /// <summary>The known risk of a hit per crossing at which about two thirds of merchant ship owners keep their ships away
    /// from a field. At Haiphong in 1972, 36 mines kept all 27 merchant ships in port. A reasoned starting value.</summary>
    public const double MineRiskShunned = 0.02;
    /// <summary>Merchant sailings a day through a field on a trade area, at a place with no sourced lanes: the median of the
    /// 23 sourced lanes, which run from 0.2 to 240 a day.</summary>
    public const double MerchantSailingsPerDay = 54;
    /// <summary>Each supplier's view of the player falls by this much a day for each unit of neutral shipping lost to its mines.</summary>
    public const double MiningIllwillPerDay = 0.01;
    /// <summary>Mines in one minefield item.</summary>
    public const int MinesPerField = 50;

    // ---------- Shore sites ----------

    /// <summary>
    /// Hours each shore site takes to pack up before a move, and to set up at its new spot, by catalogue key, from
    /// tools/research/shore-relocation.md. Figures marked "design choice" have no source. A kind not listed uses the
    /// design choice of 1 hour each way.
    /// </summary>
    static readonly System.Collections.Generic.Dictionary<string, (double down, double up)> SiteHours = new()
    {
        ["arg_itb_exocet"] = (1, 3),           // set-up: Stanley 1982, about 3 hours; pack-up: design choice
        ["pla_hy-2_launcher"] = (2, 2),        // pack-up: CIA 1987, under 2 hours; set-up: design choice
        ["wp_silkworm_launcher"] = (2, 2),     // as the HY-2
        ["wp_asc_rubezh"] = (0.25, 0.1),       // set-up: 5 minutes, secondary websites only; pack-up: design choice
        ["wp_sam_site_sa-2"] = (4, 4),         // US Army Worldwide Equipment Guide, 2001: under 4 hours each way
        ["wp_sam_site_sa-3"] = (1.67, 2),      // same guide: 100 and 120 minutes
        ["wp_sa-6_launcher"] = (0.1, 0.1),     // set-up: same guide, 5 minutes or less; pack-up: design choice
        ["usa_mim-23_launcher"] = (0.5, 0.75), // Improved Hawk: 30 and 45 minutes
        ["raf_rapier_launcher"] = (0.25, 0.25),// set-up: at least 15 minutes, uncited; pack-up: design choice
        ["fr_sam_roland_launcher"] = (0.05, 0.05), // Roland 2: 3 minutes each way, uncited
        ["usa_radar_tps-43"] = (0.5, 1),       // AN/TPS-43E: Westinghouse brochure
        ["wp_cross_slot"] = (12, 24),          // no source for this Chinese radar: design choice
        ["nato_small_airbase"] = (0, 0),       // an airbase is placed once and never moves
    };

    public static double SiteSetUpHours(Item i) => SiteHours.TryGetValue(i.Key, out var h) ? h.up : 1;
    public static double SiteTakeDownHours(Item i) => SiteHours.TryGetValue(i.Key, out var h) ? h.down : 1;

    /// <summary>A fixed site works while its damage is under this share of its hit points. A plain starting value.</summary>
    public const double SiteWorksBelow = 0.5;

    /// <summary>Days a fixed site takes to be repaired from destroyed to whole, by kind. Plain starting values inside the
    /// ranges in tools/research/infrastructure-stakes.md: a runway is mended in 4 to 48 hours when lightly hit and days
    /// when wrecked; an export terminal, the nearest kind to a depot or dock, in 3 to 5 weeks.</summary>
    public static double SiteRepairDays(Item i) => i.Kind switch
    {
        "airfield" => 2,
        "depot" => 28,
        "docks" => 28,
        _ => 0,
    };

    // ---------- War ----------

    /// <summary>Days with no merchant sailings before outside pressure forces a ceasefire, and how long a ceasefire lasts.
    /// Pressure grows in step with the share of sailings that do not sail, so half the trade stopped takes twice as long.
    /// Choices.</summary>
    public const int DaysToCeasefire = 45, CeasefireDays = 60;
    /// <summary>The forced ceasefire that ends the war. The defender wins unless the attacker has met its aim by then. A
    /// choice: imposed ceasefires froze the result of limited wars, or pushed the side seen as the aggressor to give way,
    /// as at Suez in 1956.</summary>
    public const int CeasefiresToEndWar = 2;
    /// <summary>The share of the sailings it covers that a declared blockade or exclusion zone keeps away: 154 ships crossed the Strait of Hormuz in March 2026,
    /// after Iran declared it closed, about 5% of normal. tools/research/merchant-traffic.md.</summary>
    public const double ClosureStops = 0.95;
    /// <summary>The share of sailings each merchant ship hit keeps away, and the days for that fear to halve. Choices: no
    /// source gives a figure for one hit. In 1987 traffic carried on through 163 attacks, and Lloyd's raised its war risk
    /// premium by half after 20 ships were hit in six days. tools/research/merchant-traffic.md.</summary>
    public const double DeterredPerHit = 0.01, DeterredHalfLifeDays = 30;
    /// <summary>How much each supplier's view of a side falls for each merchant ship its forces hit. A choice.</summary>
    public const double MerchantHitIllwill = 0.02;
    /// <summary>The share of MerchantHitIllwill a hit on the enemy's trade costs under the side's own declared blockade or
    /// exclusion zone, and a hit on an intruder in its exclusion zone. The law of blockade allows force against a ship
    /// that runs a declared, effective blockade (San Remo Manual, 1994). Plain starting values.</summary>
    public const double BlockadeHitBlame = 0.25, IntruderHitBlame = 0.5;
    /// <summary>How much outside powers weigh the two sides' own trade that does not sail, against through traffic, which
    /// is theirs. A plain starting value.</summary>
    public const double BelligerentTradePressure = 0.5;
    /// <summary>The share of a side's income that comes with its trade: lost in step with the share of its trade that does
    /// not sail. A plain starting value.</summary>
    public const double TradeIncomeShare = 0.5;
    /// <summary>How much the attacker's will falls each day for all its income lost, as SupportWearPerIncomeLost does the
    /// defender's support. A plain starting value.</summary>
    public const double WillWearPerIncomeLost = 0.01;
    /// <summary>The share of the merchant ships trading with a side that fly its own flag. The rest fly foreign flags,
    /// many of them flags of convenience: in 1985 Liberia held about 14% of world tonnage and Panama about 10%. A plain
    /// starting value.</summary>
    public const double OwnFlagTradeShare = 0.5;
    /// <summary>The most merchant ships at sea at once on the map in a normal day of trade, so the busiest places do not
    /// fill the game with ships and slow it. Below it each map ship is one real ship. A choice: about what the busiest
    /// place, the Strait of Malacca, showed when each map ship stood for 20 sailings.</summary>
    public const double MerchantShipsAtSeaMost = 15;
    /// <summary>The fewest merchant ships at sea at once on a map while trade sails, however thin its real traffic. A
    /// quieter map shows all its ships more often, each lane and port in its real share. A design choice: every map shows
    /// some shipping.</summary>
    public const double MerchantShipsAtSeaLeast = 1;
    /// <summary>Share of a fishing fleet at sea on a day, where a source counts only the fleet. A design choice: no source
    /// gives it.</summary>
    public const double FleetAtSeaShare = 0.5;
    /// <summary>Real fishing boats at sea each one on the map stands for. A design choice, as for merchant ships.</summary>
    public const double BoatsPerMapBoat = 80;
    /// <summary>Most fishing boats on the map from one port or ground at once. A design choice, to keep the game quick:
    /// Palk Bay alone has over 9,500 boats.</summary>
    public const int MapBoatsPerPort = 3;
    /// <summary>A fishing trip's length where no source gives one: steaming out, fishing and steaming home. A design
    /// choice: small-scale fishing is defined as trips of under 24 hours.</summary>
    public const double DefaultTripHours = 12;
    /// <summary>Airliners in the air over the map at once, on average, on the busiest maps. A map whose real airliners
    /// in the air are fewer shows them all; a busier one shows each airliner for several real ones. A design choice, as
    /// for merchant ships.</summary>
    public const double AirlinersInAirMost = 8;
    /// <summary>The fewest airliners an hour a map shows, all its airports and airways together, however quiet it is. A
    /// quieter map shows all its flights more often, each in its real share. A design choice: every map shows some air
    /// traffic.</summary>
    public const double AirlinersPerHourLeast = 1;
    /// <summary>Passengers for each aircraft movement, for an airport whose source counts only passengers: the median of
    /// the 24 airports in tools/research/signs-of-life.md whose sources give both, from 42 (Chios) to 182 (Taoyuan).</summary>
    public const double PassengersPerMovement = 126;
    /// <summary>Share of civil flights that still fly in war. Dubai International, which normally handles about 1,200 flights
    /// a day, handled 22 on 2 March 2026 during the Gulf war (Airnav Radar, 2026).</summary>
    public const double WarFlightShare = 22.0 / 1200;
    /// <summary>Whales on the map at a place where a source records them. A design choice: no source counts whales seen at
    /// once.</summary>
    public const int WhalesPerPlace = 2;
    /// <summary>Days the attacker must keep its landed troops supplied to win, on top of the days the defender's ships take
    /// to sail there from its home port.</summary>
    public const int DaysToHoldGoal = 14;
    /// <summary>The share of landed troops lost each day the attacker does not control the waters off them. A choice: troops
    /// cut off from supply and under fire wear down; at 3% a day a force halves in about 3 weeks. Argentina's garrison on
    /// the Falklands, cut off from early May 1982, surrendered in mid June.</summary>
    public const double CutOffTroopLossPerDay = 0.03;
    /// <summary>Attacking troops needed for each defender: the old rule of thumb that an attack needs three to one.</summary>
    public const int AttackerTroopsPerDefender = 3;
    /// <summary>The attacker buys landing ships until it can lift this many times the troops it needs, to allow for losses.</summary>
    public const double LandingLiftMargin = 1.5;
    /// <summary>Days of blockade, in all, that ruin the defender's economy; and the share of its income lost on each.</summary>
    public const int BlockadeDaysToWin = 60;
    public const double BlockadeIncomeLoss = 0.5;
    /// <summary>A strike wins when it has destroyed this share of the defender's forces. The attacker's will falls this many times faster.</summary>
    public const double StrikeShareToWin = 0.25, StrikeWillFactor = 2;
    /// <summary>Days the attacker expects a strike campaign to take, when it weighs the cost.</summary>
    public const int StrikeCampaignDays = 14;
    /// <summary>Days of war before a strike can meet its aim. A choice: a government does not give way within hours of the
    /// first blow, and a week lets the defender hit back.</summary>
    public const int StrikeMinWarDays = 7;
    /// <summary>A side controls an area while the damage it could do there in a day, in hit points, is at least this, and the
    /// enemy's is less. Half a hit point is enough to disable a small warship.</summary>
    public const double ControlThreat = 0.5;
    /// <summary>The share of a side's ships in an area that the enemy must be able to destroy in a day to deny it control. A
    /// design choice, the same as StandOffLoss: a fleet controls water where it expects to lose no more than it would
    /// accept while waiting.</summary>
    public const double ControlLoss = 0.05;
    /// <summary>Hours of sailing at cruising speed within which a ship or submarine counts towards control of an area it is
    /// not in. A choice: the six hours between battles, so a ship can answer a threat before the next.</summary>
    public const double ReachHours = 6;
    /// <summary>The attacker's will to fight falls by this much each day of war.</summary>
    public const double WillLossPerDay = 0.004;
    /// <summary>The attacker's fleet, or any ship of it, goes home to repair below the first share of its strength. The fleet
    /// sails again once its fit ships are home, mended of light damage and armed, each to the second share.</summary>
    public const double RetreatBelow = 0.5, ReturnAbove = 0.85;
    /// <summary>Chance per day that a supplier on bad terms stops sending spare parts, and the readiness lost each day after.</summary>
    public const double SparesCutChancePerDay = 1.0 / 60, SparesCutReadinessLossPerDay = 0.004;

    // ---------- The neighbour ----------

    /// <summary>The losses the neighbour will accept, as a share of its fleet's value, and how fast that grows each year.</summary>
    public const double ResolveShare = 0.15, ResolveGrowthPerYear = 0.12;
    /// <summary>The neighbour only attacks with a fleet worth at least this many times the player's.</summary>
    public const double AttackValueRatio = 1.5;
    /// <summary>Share of expected damage that ends in a sinking, for the neighbour's cost estimate.</summary>
    public const double DamageToLossShare = 0.6;
    /// <summary>How wrong the computer's view of the human is: the spread of a log-normal error. The neighbour's sum before
    /// war uses it, and so does the computer's judgement of a site's air cover when it plans a raid.</summary>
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

    // ---------- Peacetime tasks: rescue, probes and shadowing (tools/research/peacetime-tasks.md) ----------

    /// <summary>Vessels that sink on the map in a year of peace, on average, each a distress call. US fishing fleets lost
    /// 216 of about 31,000 vessels a year in 1982-87 (tools/research/peacetime-tasks.md). At that rate, the fishing fleets
    /// counted for 16 of the places (tools/life.csv) lose from 0.1 to 150 a year, with a median of 3. One rate for every
    /// place is a design choice: the largest fleets are mostly small boats inshore, no work for a navy.</summary>
    public const double DistressCallsPerYear = 3;
    /// <summary>Hours until the coast guard reaches a distress call: Transport Canada gives its rescue response to a distress
    /// beacon as 90 minutes to 2 hours (TP 13822, 2003). The upper end is used everywhere.</summary>
    public const double CoastGuardHours = 2;
    /// <summary>Support gained when the player's ships pick up survivors. A design choice: no source puts a number on it.</summary>
    public const double RescueSupport = 0.03;
    /// <summary>Probes of the defender's waters a year: US warships entered the Black Sea "two or three times a year" in the
    /// 1980s. The upper end.</summary>
    public const double ProbesPerYear = 3;
    /// <summary>Days a probing ship has to reach the defender's waters before it gives up and goes home. A design choice.</summary>
    public const double ProbeGiveUpDays = 3;
    /// <summary>The territorial sea: 12 nm, from the UN Convention on the Law of the Sea, in km.</summary>
    public const double TerritorialSeaKm = 12 * 1.852;
    /// <summary>Support lost when a probe leaves the defender's waters unchallenged. A design choice: no source puts a
    /// number on it.</summary>
    public const double UnchallengedProbeSupport = 0.05;
    /// <summary>Tension grows by this factor at an incident at sea: the same as a tension event, a design choice.</summary>
    public const double IncidentTension = 1.2;
    /// <summary>Hours a side's forces must hold a live track on one rival warship to learn from it. A design choice.</summary>
    public const double ShadowHoursToStudy = 6;
    /// <summary>Months a lesson from shadowing lasts: while it does, the estimate of that kind of ship is twice as close.
    /// A design choice.</summary>
    public const int StudyMonths = 12;

    // ---------- Buying, age and supply ----------

    /// <summary>The computer's fleet with its orders may cost at most this share of its income to run with full crews. A
    /// choice: a little above the 0.6 its starting fleet may cost, so it can grow slowly.</summary>
    public const double ComputerRunningShareMax = 0.7;
    /// <summary>Share of its income the computer leaves free of running costs and payments, for missiles and intelligence. A
    /// choice.</summary>
    public const double ComputerSpareShare = 0.1;
    /// <summary>The computer orders no hull its supplier's yard could not finish, after the hulls before it, within this many
    /// years. A choice: India's 1970s frigate programme took about 3 years a ship.</summary>
    public const double YardYearsAhead = 3;
    /// <summary>The computer drops a planned purchase it has saved for this many months without placing. A choice.</summary>
    public const int PlanWaitMonths = 24;
    /// <summary>Orders the computer may place in one month. A choice.</summary>
    public const int ComputerOrdersPerMonth = 3;

    // ---------- The computer's fleet planner (FleetPlanner, FleetNeeds) ----------

    /// <summary>How steeply the worth of a need or an arm rises as it is covered: 1 - e^(-this × share covered). At 2, a
    /// need half met has 63% of the worth of one fully met, and one fully met 86%. A choice.</summary>
    public const double PlanCurve = 2;
    /// <summary>Hits that put a warship out of action: 1.8, from the anti-ship missile record (tools/research/navy-doctrines.md).
    /// Counted in hits of a P-15 Termit's warhead.</summary>
    public const double HitsPerShip = 1.8;
    /// <summary>The raid the documented carrier and surface groups were built to meet: 100 aircraft, as Soviet naval
    /// aviation planned, here Tu-16K missile bombers.</summary>
    public const double ReferenceRaid = 100;
    /// <summary>The share of its money a starting navy spends before it may keep the rest to save for a dearer purchase.
    /// A design choice.</summary>
    public const double StartSpendShare = 0.8;
    /// <summary>Budget steps at which the planner builds a planned enemy's navy: each step is this many times the last, so
    /// monthly buying reuses one already built. A plain starting value.</summary>
    public const double PlannedEnemyStep = 1.25;
    /// <summary>Escorts for each convoy of 40 to 60 ships (CBO 1977, tools/research/navy-doctrines.md).</summary>
    public const double EscortsPerConvoy = 14;
    /// <summary>Guns in a coastal battery: "a battery is usually 4 guns or launchers" (tools/research/coastal-defence.md);
    /// Soviet 130 mm batteries had 4 (tools/research/shore-installations.md).</summary>
    public const double GunsPerBattery = 4;
    /// <summary>The distance from a home port to the station of a coastal submarine, in km: its home approaches. A plain
    /// starting value.</summary>
    public const double HomeWatersKm = 100;
    /// <summary>How far one campaign's taste for a class can raise or lower its worth to its arm, so navies of one
    /// doctrine differ. A choice.</summary>
    public const double ClassTaste = 0.15;
    /// <summary>Minesweepers a navy keeps before it sees any mines in its way: a couple, as a design choice. Navies of
    /// 1960–85 kept from 0.2 to 0.8 for each fast attack boat or submarine, the most where they faced Soviet mines
    /// (tools/research/coastal-defence.md).</summary>
    public const double PeaceSweepers = 2;
    /// <summary>Days the computer plans for its sweepers to clear the mines in its way, once it holds the sea: it buys
    /// enough sweepers to clear them in this time at Tuning.SweptPerDay each. Wonsan, October 1950: 15 days from the start
    /// of sweeping to a channel for large ships (tools/research/mines.md).</summary>
    public const double SweepDays = 15;
    /// <summary>Distance of a carrier's fighters from it, in nautical miles: the game's CAP stations
    /// (InstantActionConfig.ini, [FormationRules]).</summary>
    public const double CarrierCapNm = 50;
    /// <summary>Share of the way a raised need moves each month towards what the computer sees of the human. A choice:
    /// slow, so orders do not flip from month to month.</summary>
    public const double ReactionPerMonth = 0.1;
    /// <summary>A side in deficit cuts crews until it would repay the deficit in this many years. A choice.</summary>
    public const double DeficitRepayYears = 2;
    /// <summary>Growth in running cost for each year of a unit's age, from half its life: a sourced running cost is taken
    /// as the cost at mid-life, a design choice. 2% a year: the CBO found US aircraft operating costs grew 1% to 3% a year
    /// with age (2001), and 2% to 4% after allowing for budget growth (2018). No figure was found for ships; they use the
    /// same (tools/research/force-mix-costs.md).</summary>
    public const double AgeRunningGrowth = 0.02;
    /// <summary>Readiness target lost for each year a unit serves past its planned life, as a share. A guess.</summary>
    public const double OldReadinessLossPerYear = 0.05;
    /// <summary>Real discount rate a year on the service a unit gives: 10%, the rate US defence investments used from
    /// 1972 (OMB Circular A-94).</summary>
    public const double ServiceDiscountRate = 0.10;
    /// <summary>Shape of the Weibull curve for when units retire. 1.4: retirements spread widely around the planned life
    /// rather than bunching at it; fits of military and civil fleets fall between 1.1 and 1.6 (low confidence,
    /// tools/research/manpower-and-surplus.md).</summary>
    public const double RetirementShape = 1.4;
    /// <summary>Aircraft in the raid a planner weighs a strike aircraft in: about 100 bombers against each US carrier,
    /// as Soviet naval aviation planned (Tokarev, 2014).</summary>
    public const double ReferenceAirRaid = 100;
    /// <summary>How far sound reaches a deep submarine by the direct path, in km: 10 nautical miles. A design choice,
    /// guided by the 5 nautical miles or less that surface sonars heard by it (Proceedings, 1981)
    /// (tools/research/submarine-attack.md).</summary>
    public const double DirectPathKm = 18.5;
    /// <summary>Days a ship back from patrol waits in port to refill: half a day on average, as the war rules refill ships
    /// in port at midnight.</summary>
    public const double RefillWaitDays = 0.5;
    /// <summary>Distance of the first convergence zone, in km, where sound that dived deep comes back to the surface: about
    /// 50 to 55 km (FAS).</summary>
    public const double ConvergenceZoneKm = 55;
    /// <summary>Sea depth, in metres, at which a convergence zone forms, and the spread of the smooth step about it. A
    /// convergence zone needs water deep enough for sound to turn back up: about 370 m below the depth where sound is
    /// fastest (FAS). The figures are a design choice.</summary>
    public const double ConvergenceDepthM = 2000, ConvergenceDepthSpreadM = 300;
    /// <summary>The lowest and highest charge a diesel submarine's battery holds as it patrols: the game's submarines start
    /// snorkelling below a quarter of a full charge and stop when it is full (Submarine.cs).</summary>
    public const double SnorkelAtCharge = 0.25, FullCharge = 1;
    /// <summary>Search speed of a dipping-sonar helicopter, in km/h: one dip about every 20 minutes, 5 km apart. A design
    /// choice.</summary>
    public const double DippingSearchKmh = 15;
    /// <summary>Radius of a carrier group's inner and middle anti-submarine zones, in km: helicopters out to 37 km, and
    /// fixed-wing aircraft out to 140 km (Siegrist, Submarine Review, 1990, on Soviet views of US groups).</summary>
    public const double InnerAswZoneKm = 37, MiddleAswZoneKm = 140;
    /// <summary>Share of a group's anti-submarine aircraft in the air and searching at once. A design choice: no source
    /// was found.</summary>
    public const double AswAirborneShare = 0.25;
    /// <summary>Hours a submarine that must surface to fire missiles stays up: about 30 minutes, while its missiles fly and
    /// take their mid-course correction, as the Echo II did.</summary>
    public const double SurfacedLaunchHours = 0.5;
    /// <summary>Submarines that must surface to fire their anti-ship missiles: the Echo II with its P-6.</summary>
    public static readonly System.Collections.Generic.HashSet<string> SurfacedLaunch = new System.Collections.Generic.HashSet<string> { "wp_ssgn_echo2" };
    /// <summary>Shore batteries a defender wants for each 100 km of its coast: 1.45, the middle of the 1.2 to 1.7 that
    /// Yugoslavia, Albania, Sweden and Norway held, one every 60 to 85 km (tools/research/coastal-defence.md).</summary>
    public const double BatteriesPer100KmCoast = 1.45;
    /// <summary>Fast attack boats a defender wants for its coast: scale × coast km ^ power, a fit to 13 navies from Iraq
    /// in 1980 (12 boats, 58 km) to Norway in 1981 (39 boats, 3,419 km). Boats grow slowly with the coast: about 15 for
    /// 50 km and 30 for 3,000 km (tools/research/coastal-defence.md).</summary>
    public const double CoastBoatsScale = 7.27, CoastBoatsPower = 0.178;
    /// <summary>Trips the planner counts on a navy's minelayers making to lay its mines: mines past what its minelayers
    /// carry in this many trips add nothing. A design choice: about a week's laying when war starts within days.</summary>
    public const double MineLayingTrips = 4;
    /// <summary>Ships, boats or submarines in the raid a planner weighs a striker from the sea in: 3, as the P-4 boats
    /// that attacked Maddox on 2 August 1964 and the Frunze group's 3 ships. A design choice.</summary>
    public const double ReferenceSurfaceRaid = 3;

    /// <summary>Fuel and munitions in tonnes that supply ships carry for others, by catalogue key. Sacramento: 177,000
    /// barrels (about 24,000 t) and 2,150 t of munitions (US Navy fact file). Kilauea: 6,000 t of munitions (FAS). Boris
    /// Chilikin: 8,250 t fuel oil, 2,050 t diesel, 1,000 t jet fuel, and 220 t of dry stores, taken as munitions
    /// (Wikipedia, GlobalSecurity). Leaf: 33,750 t deadweight, of which 30,000 t is taken as cargo. Kazbek: 11,000 t, a
    /// guess from its 16,250 t displacement. Don: a guess, 1,000 t fuel and 300 t of torpedoes for its submarines.</summary>
    public static readonly System.Collections.Generic.Dictionary<string, (double fuel, double munitions)> SupplyCargo = new()
    {
        ["usn_aoe_sacramento"] = (24000, 2150),
        ["usn_ae_kilauea"] = (0, 6000),
        ["wp_vt_boris_chilikin"] = (11300, 220),
        ["rn_ao_leaf"] = (30000, 0),
        ["wp_vt_kazbek"] = (11000, 0),
        ["wp_pb_don"] = (1000, 300),
    };
    /// <summary>For a supply ship with no figure above: fuel and munitions cargo as shares of its displacement, from the
    /// Sacramento (24,000 t and 2,150 t of 53,000 t).</summary>
    public const double OilerCargoShare = 0.45, MunitionsCargoShare = 0.04;
    /// <summary>A ship's full load of fuel as a share of its displacement. A guess: a frigate of about 4,000 t carries
    /// several hundred tonnes.</summary>
    public const double FuelShareOfDisplacement = 0.15;
    /// <summary>Displacement taken for a ship the catalogue gives none, in tonnes. A guess: a frigate's.</summary>
    public const double UnknownDisplacementTonnes = 4000;
    /// <summary>Tonnes of supply-ship cargo one missile or torpedo takes, with its container. A guess: a Harpoon weighs
    /// 0.69 t.</summary>
    public const double TonnesPerRound = 1;
    /// <summary>How far apart the computer stood shore sites placed at one spot, in km, in saves from before
    /// Scenario.SpacedSites.</summary>
    public const double ComputerSiteSpacingKm = 1.5;
    /// <summary>Aircraft in a squadron of a type with no sourced unit size, by kind. The sourced ones run from 8 to 12 for
    /// fighters and strike aircraft, with 18 for the Japanese F-1, 10 and 11 for bombers, 9 for the P-3C, 6 and 9 for
    /// helicopters, and 4 for the E-2C and EA-6B (tools/items.csv). Design choices from those.</summary>
    public const int FighterSquadron = 12, BomberSquadron = 10, PatrolSquadron = 9, HelicopterSquadron = 8, SupportSquadron = 4;
    /// <summary>Squadrons of one type that share an air base, as a wing or a Soviet regiment of three does. A design
    /// choice.</summary>
    public const int SquadronsPerWing = 3;
    /// <summary>How far a national site moves at a time, in km, where something else stands at its place. A design
    /// choice.</summary>
    public const double SiteSpreadKm = 1.5;
    /// <summary>How far a battery's other launchers and its radar stand from its first launcher, in km: 0.05 nm. The game
    /// links a launcher to a guidance radar within 0.5 nm.</summary>
    public const double BatteryRingKm = 0.0926;
    /// <summary>A civil airport this near a side's airfield, in km, shares it in life. Its civil airfield stands
    /// CivilFieldOffsetKm away instead, inland. Design choices.</summary>
    public const double SharedFieldKm = 5, CivilFieldOffsetKm = 6;
    /// <summary>Clear ground the computer leaves between its shore sites and anything else, in km, where there is room. A
    /// design choice.</summary>
    public const double SiteGapKm = 0.5;
    /// <summary>How far apart a computer's anti-air sites stand from each other: this share of the shorter one's missile
    /// range, and at most AntiAirApartKm. Their cover overlaps, but one raid does not find them all together. Design
    /// choices.</summary>
    public const double AntiAirApartShare = 0.25, AntiAirApartKm = 10;
    /// <summary>How far apart a computer's shore batteries stand from each other, in km, where there is room: half a Soviet
    /// coastal missile regiment's area, which was up to 20 to 40 km wide (coastal-defence.md). A design choice.</summary>
    public const double BatteryApartKm = 15;
    /// <summary>Launchers in a shore missile battery, all at one firing position: Iran ordered its Silkworms as 12
    /// batteries of 4 launchers (tools/research/coastal-defence.md). Coastal guns stand GunsPerBattery together.</summary>
    public const int LaunchersPerBattery = 4;
    /// <summary>How far each launcher or gun of a battery stands from the middle of its position, east or west and north or
    /// south, in km: so 0.4 km from the next. A design choice.</summary>
    public const double LauncherOffsetKm = 0.2;
    /// <summary>What the water a computer's shore batteries watch is worth: the approaches to its naval base, to each other
    /// port, each area of the war's objective, and each area of a shipping lane. Soviet coastal missiles defended "the
    /// approaches which led to major harbors and naval bases" (coastal-defence.md). The weights are design choices.</summary>
    public const double WatchNavalBase = 4, WatchPort = 2, WatchObjective = 2, WatchLane = 0.5;
    /// <summary>The approaches to a port, in km from it, and how far apart the points that stand for them lie. Design
    /// choices.</summary>
    public const double ApproachFromKm = 8, ApproachToKm = 35, ApproachStepKm = 6;
    /// <summary>The share of its range a shore battery is counted on to cover, so a ship at the edge cannot step out of
    /// reach at once. A design choice.</summary>
    public const double BatteryReachShare = 0.8;
    /// <summary>A battery on an island smaller than this, in km², is cut off and easily found, so a position there is worth
    /// SmallIslandShare of one on the mainland, unless one of the side's ports is on the island. Design choices.</summary>
    public const double SmallIslandKm2 = 100, SmallIslandShare = 0.4;
    /// <summary>How far apart a computer's bought airbases stand from any air base, and from any civil airport, in km: the
    /// spacing tools/places.py gives the air bases it places. Design choices.</summary>
    public const double AirbaseApartKm = 30, AirbaseFromAirportKm = 10;
    /// <summary>How far ahead the mod looks for a computer aircraft about to enter closed airspace, in seconds of flight:
    /// a design choice, about the time a fast jet takes to turn round, so it turns back near the border.</summary>
    public const double BorderLookAheadAirSeconds = 60;
    /// <summary>How far ahead the mod looks for a computer ship about to enter closed waters, in seconds of sailing: a
    /// design choice, about the time a warship takes to turn round.</summary>
    public const double BorderLookAheadSeaSeconds = 300;
}
