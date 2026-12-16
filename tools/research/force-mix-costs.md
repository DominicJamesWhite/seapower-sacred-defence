# Why navies did not stock mostly cheap old types

The fleet planner buys whatever gives the most game score for its cost. Old types win because their price has fallen close to zero while their game score has not. A 1944 P-4 torpedo boat costs about $0.35m in a starting navy and scores 6.6 for anti-surface work. An Osa II costs about $16m and scores 19.5. So one navy came out with 128 P-4s, another with 209 Tu-16K bombers.

Real forces held old types for six reasons, ranked here by how much they mattered. The first reason matters most by far. The game's score measures what a unit does once it fires. It does not measure whether the unit lives long enough to fire.

Old types were not always rare. Poor navies with cheap labour kept many. China held dozens of P-4 and P-6 torpedo boats into the 1980s. Soviet naval aviation still had 125 Tu-16 bombers beside 129 Tu-22M in 1990. The planner should reproduce this: old types where the defence they face is weak and pay is low, few where the defence is strong.

## The reasons, ranked

| Rank | Reason | Effect on the mix | Already in the rules |
|---|---|---|---|
| 1 | Survival before effect: old types must close inside the enemy's weapons to fire | Large: cuts the worth of outranged types by 10 times or more against a defended target | Partly, in `Campaign.Threat` and `AirSurvival`, but the planner does not use it |
| 2 | Running cost rises, and readiness falls, with age | Moderate: 1.5 to 2 times the running cost for a type 25 years old | Only past the end of life, and starting units are never past it |
| 3 | Years of service left | Moderate in monthly buying, small when war comes soon | No: the planner ignores age except in price |
| 4 | Few survivors of old classes remain to buy | Moderate for very old types | No: the limit is the number ever built |
| 5 | Crews | Binds rich navies; small boats use few crew | Crews limit monthly buying; the planner does not weigh them |
| 6 | Support for each class: spares, schools, tools | Small: favours fewer classes, not newer ones | No |
| 7 | Air bases | Small | No |

## 1. Survival before effect

### Evidence

- **Gulf of Tonkin, 2 August 1964.** Three P-4 boats attacked the destroyer Maddox. No torpedo came closer than about 90 metres. All three boats were damaged, with 4 killed. Maddox took one bullet.
- **Latakia, 1973.** Israeli missile boats sank 5 Syrian vessels: an Osa, two Komars, a torpedo boat and a minesweeper. Israel lost none. The Syrian Styx outranged the Israeli Gabriel, but the Israeli boats decoyed the Styx and closed.
- **Soviet carrier strikes.** Soviet naval aviation planned to send about 100 Tu-16 and Tu-22M bombers against each US carrier. It expected to lose half of them, whatever the strike achieved. The two Tu-16R scouts that led each strike were expected to be lost outright.
- **Falklands, 1982.** Argentina sent 54 A-4 Skyhawks, a 1950s design, against British ships. It lost 22, or 41%. They still sank ships, because British air defence had short reach and no airborne early warning. Thirteen bombs hit but did not explode.

The pattern: an old type delivers damage only where the defence cannot reach it first. Against a weak defence it does well. Against a strong one it dies first.

### What operations research says

- **Static scores fail for this reason.** The US Army's weapon effectiveness indices and weighted unit values (WEI/WUV) added up weapon scores as a straight sum. Critics found they ignored how weapons interact in battle, and the Army stopped using them officially. The game's own scores work the same way, so capability per dollar from them has the same flaw.
- **Scores must depend on the situation.** RAND's situational force scoring (Allen, 1992) adjusts each weapon's score to the situation it fights in, for this reason.
- **Numbers matter, if they can fire.** Hughes's salvo model (1995) finds that numbers are the most reliably useful force attribute in missile combat. But a unit adds to the salvo only if it reaches launch range. Cheap mass is right for missile boats that fire first. It is wrong for torpedo boats that must close to 7 km against a ship whose gun reaches 23 km.
- **Soviet scoring.** Soviet staff scored every weapon against a T-55 tank valued at 1.0. CIA analysts read the scores as weighting firepower, then survivability, then mobility.

### Proposed formula

Value each class by the damage it delivers before it is lost, against a reference defence. Multiply the game's score by the chance the unit reaches its own release point:

`Effective(i, arm) = ArmCapability(i, arm) × Reach(i) × Ready(i)`

`Reach(i) = exp(−Σ over defenders d of n_d × κ_d × x_d ÷ R_d)`

where:

- `R_d` is how far defender d reaches against i:
  - against a ship or boat: the defender's `Gun.RangeKm` or `RangeOf(AntiShip)`, whichever is longer
  - against an aircraft: a ship's or anti-air site's `RangeOf(AntiAir)`; for a fighter, its station distance (`Tuning.CarrierCapNm` × 1.852 for a carrier fighter) plus its own `RangeOf(AntiAir)`
- `R_i` is where i releases its weapon: its `RangeOf(AntiShip)` (or `RangeOf(AntiAir)` for a fighter meeting fighters). It is 0 for an aircraft with `Overfly` set, which must fly over the target.
- `x_d = 2 × max(0, R_d − R_i)` is the distance i travels inside d's reach, going in and coming out. The `max` is continuous, so no threshold appears. A smooth version, `s × ln(1 + e^((R_d − R_i) ÷ s))`, works if a smooth slope is wanted.
- `n_d` is the shots d gets at an attacker that crosses its whole reach, shared over the raid:
  - an anti-air ship or site: channels (`Tuning.SamChannelsLarge` or `SamChannelsSmall`, by `LargeMagazine`) × `Tuning.SamsPerAircraft`, divided by the raid size
  - a fighter: its `LoadOf(AntiAir)`, divided by the raid size
  - a gun: `Gun.RoundsPerMinute` × the minutes the attacker spends inside its reach, at `TopKnots` for a ship
- `κ_d = −ln(1 − p_d)` turns a kill chance per shot into a rate. `p_d` is `Tuning.SamKillAircraftChance` for anti-air missiles and `Tuning.AamKillChance` for air-to-air missiles. For a gun firing at a boat, it is the hit chance × `Gun.Power` ÷ (`Tuning.WarheadPerHitPoint` × the attacker's hit points from `Unit.HitPoints`).
- The raid size is how many of the arm the navy already holds, from the planner's `Tally`. More attackers share out the defence's shots, so each survives better. This is the real effect of mass. It also stops the formula from ruling out cheap types altogether.

**The reference defence:**

- **Starting navy:** the documented groups the planner already scores for air cover, in `NewPlanning`: the CBO carrier group, the Kiev group and the battleship and Frunze groups. A carrier group adds its wing's 24 fighters, from `WingSlots`.
- **Monthly buying:** the human's fleet as the computer sees it, with the error `React` already applies.

**Calibration check:** a raid of 100 Tu-16K against the CBO carrier group should lose about half (Tokarev). A P-4 against one Spruance should get close to zero. These are checks, not limits.

The same `Reach` should feed the air-cover and land-cover terms in `ShareOf`, so a MiG-17 with guns only counts for little against fighters that fire missiles. The same correction belongs in `Threat` and `AirSurvival`. Today those give a Tu-16K and a Tu-22M the same chance against fighters, whatever their launch range.

**Gap:** the rules have no hit chance for guns. The game's shell data may give one; if not, a figure must be found.

## 2. Running cost and readiness with age

### Evidence

- The CBO (2001) found US aircraft operating costs grew 1% to 3% a year with age. Its 2018 work found 2% to 4% a year after allowing for budget growth, and 3% to 6% without.
- A CNA study found 0.8% to 1.4% a year more labour hours, and 0.9% to 3.4% a year more material, per year of age.
- RAND found older airliners' total maintenance costs fairly stable. So the effect is real but modest.
- No figure was found for ships.

### Proposed formula

`Run(i, a) = i.RunningCostAt(pay) × (1 + g)^(a − L ÷ 2)`

- `a` is the unit's age: `Item.StartAge` for a starting navy, 0 for a new order.
- `L` is `ServiceLifeYears(i)`.
- `g = 0.02`, from the CBO's two studies. The ship rate is a design choice: use the same figure until one is found.
- `L ÷ 2` assumes each class's sourced running cost was measured at mid-life. This is a design choice.

`Run` replaces `RunningCostAt` in `Planning.Burden`, in the running-cost room checks and in `Unit.RunningCostPerYear`. It replaces `Tuning.OldRunningCostPerYear`, which charges extra only past the end of life.

For readiness, keep the existing `Tuning.OldReadinessLossPerYear` (0.05 a year past life, a guess). But `BoughtAt` in `CampaignUpkeep.cs` must stop resetting a starting unit's life to its age plus `Tuning.MinLifeLeftYears`. Today a P-4 aged 35 starts with 5 years of life left and no age penalty at all. With its real life of 23 years, it is 12 years past life: running cost 60% higher and readiness 0.4. The planner should use the same readiness:

`Ready(i) = max(0, 1 − Tuning.OldReadinessLossPerYear × max(0, a − L))`

## 3. Years of service left

### Evidence

Navies plan over a class's life. A unit with 4 years left gives a fifth of the service of a new one. Its low price partly reflects this, as second-hand prices fall with age (depreciation.md). But geometric depreciation never reaches zero, so a hull past its life keeps a few percent of its price, and nothing marks its short future.

The US government discounted defence investments at 10% a year in real terms from 1972 (OMB Circular A-94), and at 7% from 1992.

### Proposed formula

Weigh capability by the discounted years it will serve, against a new unit:

`Life(i) = (1 − e^(−r × Λ(a))) ÷ (1 − e^(−r × L))`

- `r = 0.10`, from OMB Circular A-94 (1972).
- `Λ(a)` is the expected years left for a unit of age `a`. Take it from a Weibull survival curve, `S(t) = exp(−(t ÷ λ)^k)`, with mean life `L`: `λ = L ÷ Γ(1 + 1/k)` and `Λ(a) = ∫ from a to ∞ of S(t) dt ÷ S(a)`.
- `k = 3` gives wear-out: few retire young and most go near their life. The shape is a design choice; no source was found.

This replaces `Tuning.MinLifeLeftYears`, a guess, with a smooth figure. A P-4 aged 35 has about 4.5 years left, so `Life` is about 0.4.

In a starting navy at defcon 1 or 2, the war comes within days. Service life then matters little to the outcome. Apply `Life` in full to monthly buying. For a starting navy, a design choice is needed: a shorter horizon, or none.

**Large aircraft:** `Tuning.AircraftLifeYears` is 15 years for every aircraft. That is the US planning figure for fighters. The Tu-16 served the Soviet Union from 1954 to 1993. Bombers and patrol aircraft need their own, longer life. No sourced planning figure was found. As an option, derive both lives from the depreciation rates already in `Tuning`.

## 4. Few survivors left to buy

### Evidence

`Item.MostAtStart` lets one navy hold as many as were ever built: 8,045 MiG-17s and 336 P-4s. By 1985 most of these had been lost, retired or scrapped, and the rest were spread over many owners.

### Proposed formula

Count survivors from the same survival curve as reason 3:

`MostAtStart = Built × mean of S(a) for a from YoungestAge to OldestAge`

This keeps the real limit, the number that exist, but counts only those still afloat or flying. With `k = 3`:

- P-4 (336 built, ages 30 to 41, life 23 years): about 27 left
- Tu-16K (216 built, ages 22 to 27, life 15 years): about 11 left. A longer life for bombers would raise this.

Only part of the survivors would be for sale to one buyer. No figure was found for that share; leave it at 1.

## 5. Crews

Crews are covered in crews.md. The planner should treat crews as a third budget, beside money and running costs. In `BestPurchase`, the rate's denominator becomes:

`o.Cost ÷ moneyLeft + o.Running ÷ runLeft + o.Crew ÷ crewLeft`

- `o.Crew` is the sum of `Item.Crew` over the purchase.
- `crewLeft` is the people the navy can still man.

As one budget runs short, purchases that use it count for more. Pay already enters through `Item.Pay` and `Side.PayLevel`, which makes old, crew-heavy types cheaper for poor navies. That matches the real pattern.

Crews alone will not stop P-4s. A P-4 needs 7 people for a score of 6.6, and an Osa II needs 29 for 19.5.

## 6. Support for each class

Each class needs its own spares, test equipment, school and trained maintainers. This favours buying many of a few classes. It does not penalise old classes as such, except that spares for out-of-production types grow scarce.

A US Air Force cost report gives initial spares as about 10% of flyaway cost, as an illustration only (low confidence: the exact report was not pinned down). No sourced fixed cost for adding a class was found.

### Proposed formula

The first purchase of a class the navy does not yet hold costs `f × Price` more, with `f = 0.10`. This is a real one-time cost, not a limit. Its size is a design choice until a better source is found.

## 7. Air bases

Each base supports only so many aircraft. The one case found is North Vietnam in 1972, with about 22 fighters a base (docs/computer-navies.md). That is too thin for a rule. A smooth model could cut sorties per aircraft as aircraft per base rise, but no sourced curve was found. Leave this out until one is.

## How the parts combine

The planner's measure of a class within an arm becomes:

`Effective(i, arm) × Life(i) ÷ Burden(i)`

where `Burden` uses `Run(i, a)` for running cost and includes the first-of-class cost. This replaces `ArmCapability(i, arm) ÷ Burden(i)` in `BestPurchase`, `CarrierGroup` and `NewPlanning`'s cheapest-cost table. The crews budget enters the rate in `BestPurchase`. The survivor count replaces `Built` in `MostAtStart`.

None of these is a cap. Each one changes a cost or a value through the mechanism behind it.

## Gaps

- Hit chance for guns firing at boats and aircraft.
- A Weibull shape for ship and aircraft retirement.
- Running-cost growth with age for ships.
- Service life for bombers and patrol aircraft.
- The share of an old class's survivors offered to one buyer.
- A fixed cost for adding a class.

## Sources

- Gulf of Tonkin incident: https://en.wikipedia.org/wiki/Gulf_of_Tonkin_incident
- Battle of Latakia: https://en.wikipedia.org/wiki/Battle_of_Latakia
- Argentine air forces in the Falklands War, A-4 numbers and losses: https://en.wikipedia.org/wiki/Argentine_air_forces_in_the_Falklands_War
- Tokarev, M., "Kamikazes: The Soviet Legacy", Naval War College Review 67(1), 2014: https://digital-commons.usnwc.edu/nwc-review/vol67/iss1/7 ; reprinted at https://cimsec.org/kamikazes-the-legacy-of-soviet-naval-aviation-pt-1/ and https://cimsec.org/kamikazes-the-legacy-of-soviet-naval-aviation-pt-2/
- Soviet naval aviation in 1990: https://en.wikipedia.org/wiki/Soviet_Naval_Aviation
- Hughes, W., "A salvo model of warships in missile combat used to evaluate their staying power", Naval Research Logistics 42(2), 1995: https://ideas.repec.org/a/wly/navres/v42y1995i2p267-289.html
- Ben-Haim, Y., on WEI/WUV and its critics, 2018: https://info-gap.technion.ac.il/files/2018/05/mil-eff006.pdf
- The Dupuy Institute on WEI/WUV: https://dupuyinstitute.org/tag/wei-wuv/
- Allen, P., Situational Force Scoring, RAND N-3423, 1992: https://www.rand.org/pubs/notes/N3423.html
- CIA, Soviet combat potential scores, 1977: https://cia.gov/readingroom/docs/1977-09-02.pdf
- CBO, The Effects of Aging on the Costs of Operating and Maintaining Military Equipment, 2001: https://webarchive.library.unt.edu/eot2008/20090113224032/https://www.cbo.gov/ftpdocs/29xx/doc2982/AgingCostsOM.pdf
- CBO, Operating Costs and Aging of Air Force Aircraft, 2018 briefing: https://www.slideshare.net/slideshow/operating-costs-and-aging-of-air-force-aircraft/103614527
- CNA, aircraft age and maintenance: https://www.cna.org/CNA_files/PDF/D0000289.A2.pdf
- RAND, Older Commercial Aircraft Have Relatively Stable Total Maintenance Costs: https://www.rand.org/pubs/research_briefs/RB206.html
- OMB Circular A-94, discount rates: https://www.whitehouse.gov/wp-content/uploads/legacy_drupal_files/omb/circulars/A94/a094.pdf
- Initial spares as a share of flyaway cost (low confidence): https://apps.dtic.mil/sti/pdfs/ADA261470.pdf
- Chinese navy small craft: https://www.globalsecurity.org/military/world/china/navy.htm
- Tupolev Tu-16 service dates: https://en.wikipedia.org/wiki/Tupolev_Tu-16
