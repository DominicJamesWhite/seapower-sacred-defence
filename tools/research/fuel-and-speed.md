# Fuel use and speed

This file gives sourced figures on how a warship's fuel use changes with speed, and the rule the campaign builds from them. Figures worked out from sourced numbers are marked "worked out" and show the sum.

Confidence means:

- **High.** A primary document, or two independent references agree.
- **Medium.** One good reference, or sources that differ a little.
- **Low.** One secondary source, a hobby site, or a search-result summary.

"nm" means nautical miles. "kt" means knots. "GPH" means US gallons of fuel an hour.

## What the game does

Sea Power gives fuel only to aircraft and helicopters. Every one of the 143 unit files with a `MaxFuel` key is an aircraft. Ships burn nothing in a mission. The campaign has to count ships' fuel itself, in the campaign view and in the tactical view.

## Sourced figures

### DDG 51 Arleigh Burke class: fuel by the hour at set speeds

Source: Brown, Kline, Rosenthal and Washburn, "Steaming on Convex Hulls", *Interfaces* 37(4), 2007, pages 342–352. Naval Postgraduate School. Its figure 2 comes from sea trials for a Naval Sea Systems Command fuel-conservation programme. Confidence: high.

| Speed | Plant | Fuel | Page |
|---|---|---|---|
| 12 kt | trail shaft, one engine | 800 GPH, 66.6 gallons per nm. The most fuel-efficient speed. | 344 |
| 27 kt | split plant, two engines | 3,500 GPH | 344 |
| 28 kt | full power, four engines | 4,500 GPH | 344 |
| 29 kt | full power | 5,100 GPH | 344 |

The trial curves assume an average electrical load of 2,000 kW over 24 hours, and add 8 GPH for each 100 kW more (page 344). That load is the ship's hotel load: power for everything but propulsion. It burns fuel at any speed, even stopped.

The same paper gives LHD 1 Wasp at 4 kt burning 1,100 GPH, against 1,500 GPH at 12 kt (page 347). A ship barely moving still burns most of what it burns at a moderate speed.

### Spruance class: range at two speeds

- 6,000 nm at 20 kt. Sources: [FAS](https://man.fas.org/dod-101/sys/ship/dd-963.htm), [NavSource](https://www.navsource.net/archives/05/963.htm). Confidence: high.
- 3,300 nm at 30 kt. Sources: [Wikipedia talk page](https://wikipedia.com/wiki/Talk:Spruance-class_destroyer), [cmano-db](https://cmano-db.com/cw/ship/834/). Confidence: low.

### Oliver Hazard Perry class: range at two speeds

- 4,500 nm at 20 kt. Sources: [Wikipedia](https://en.wikipedia.org/wiki/Oliver_Hazard_Perry-class_frigate), [DestroyerHistory](https://destroyerhistory.org/coldwar/oliverhazardperryclass/). Confidence: medium. [FAS](https://man.fas.org/dod-101/sys/ship/ffg-7.htm) gives 4,200 nm instead.
- 5,000 nm at 18 kt, for the lead ship. Source: [Wikipedia, USS Oliver Hazard Perry](https://en.wikipedia.org/wiki/USS_Oliver_Hazard_Perry). Confidence: low.

## The rule

Fuel burned in an hour is a fixed hotel load plus propulsion. Propulsion power rises with the cube of speed: for a conventional frigate hull, a GE Aerospace study ([The cost of speed](https://www.geaerospace.com/sites/default/files/GE-cost-of-speed.pdf)) uses a "nominal cubic load curve".

    fuel an hour = H + k × speed³

Only the ratio H / k matters. Write it as V₀³: V₀ is the speed at which propulsion burns as much as the hotel load.

**DDG 51, worked out.** From 800 GPH at 12 kt and 4,500 GPH at 28 kt:

- k = (4,500 − 800) / (28³ − 12³) = 3,700 / 20,224 = 0.183
- H = 800 − 0.183 × 1,728 = 484 GPH
- V₀³ = 484 / 0.183 = 2,645, so V₀ = 13.8 kt.

Check at 29 kt: 484 + 0.183 × 24,389 = 4,947 GPH, against 5,100 measured.

**Spruance, worked out.** Range is fuel divided by fuel per nm, and fuel per nm is (V₀³ + V³) / V. From 6,000 nm at 20 kt and 3,300 nm at 30 kt:

- (V₀³ + 27,000) / 30 = (6,000 / 3,300) × (V₀³ + 8,000) / 20
- V₀³ = 2,983, so V₀ = 14.4 kt.

**Perry, as a check.** With V₀³ = 2,800, the rule turns 4,500 nm at 20 kt into 5,070 nm at 18 kt. The lead ship's figure is 5,000 nm.

The section "Ranges by class" gives V₀ for 25 more classes. The usable results run from 11.4 to 16.4 kt, centred near 14 kt. Plant type does not separate them. The campaign uses this rule:

- A class with two or more published ranges uses its own figures, with fuel an hour interpolated between them. This also handles combined plants, where one cubic curve does not fit.
- Outside its published speeds, a class follows the cubic curve through its slowest or fastest figure. It takes V₀ from those two figures, or 14 kt if they give no V₀ between 8 and 20 kt.
- A class with one published range uses V₀ = 14 kt. This is a guess, based on the middle of the measured and worked-out values.
- A class with no published range takes one from its endurance in items.csv at its cruising speed. This is a guess too.

tools/fuel.csv holds the figures used. src/SacredDefence.Rules/Fuel.cs applies the rule.

What the rule means in play:

- A ship's tank holds its range at its cruising speed: endurance in days × 24 × cruising speed.
- At cruising speed it lasts its endurance.
- A ship stopped or on station still burns its hotel load. For a ship that cruises at 18 kt, that is 2,744 / (2,744 + 5,832) = 32% of its burn at cruise.
- A sprint costs more for each mile. For a ship that cruises at 18 kt, 30 kt burns (2,744 + 27,000) / 30 against (2,744 + 5,832) / 18 a mile: 2.1 times as much.

Endurance in items.csv is already the shorter of range and stores. Stores, such as food, still run out by days.

## Not covered

- Submarines. Diesel submarines charge batteries by snorting, which this rule does not describe. Nuclear submarines need no fuel. They keep counting days at sea.
- Refuelling at sea, which logistics.md covers.

## Ranges by class

Published ranges at two or more speeds for the classes in items.csv, and the V0 each pair gives. Several Low figures come from search-engine summaries rather than pages opened; the table says which.

### How V0 is worked out

The fuel model is fuel per hour = H + k·V³. H is the hotel load. k·V³ is propulsion. V0 = (H/k)^(1/3) is the speed at which propulsion burns as much as the hotel load.

Fuel per nautical mile is proportional to (V0³ + V³)/V. Range is the inverse of that. Two ranges R1 at V1 and R2 at V2 (V1 slower) give:

V0³ = (R2·V2² − R1·V1²) / (R1/V1 − R2/V2)

- The bottom of that fraction is the difference in hours of steaming. It is always positive.
- The top is positive only if range falls more slowly than 1/V² between the two speeds. If range falls faster than 1/V², V0³ comes out negative. A negative result means the two figures cannot both fit the cubic model.
- The best-range speed in this model is 0.79 × V0. A ship whose "economical speed" is 14 kn should have V0 near 18 kn.

For three or more figures, the table gives every pair and a best fit. The fit uses least squares on log range. "Error" is the typical misfit of the fit in log range: 0.01 is a near-perfect fit, 0.1 is about 10%.

Worked example (Spruance, 6,000 nm at 20 kn and 3,300 nm at 30 kn):

- Top: 3,300 × 30² − 6,000 × 20² = 2,970,000 − 2,400,000 = 570,000
- Bottom: 6,000/20 − 3,300/30 = 300 − 110 = 190
- V0³ = 3,000, so V0 = 14.4 kn

Check against measured data (DDG 51 sea trials, 800 gallons an hour at 12 kn and 4,500 at 28 kn, NPS "Steaming on Convex Hulls", 2007): k = 3,700/(28³ − 12³) = 0.183, H = 800 − 0.183 × 1,728 = 484, V0 = (484/0.183)^(1/3) = 13.8 kn.

### Confidence levels

- **High**: a primary document, an official history, or two independent references that agree.
- **Medium**: one good reference work, or sources that differ a little.
- **Low**: one secondary or hobby source, a search-engine summary, or a single wiki page.

Note that ru.wikipedia, kchf.ru and russianships.info often copy the same Soviet data sheet. When they agree, that counts as one good reference (Medium), not two independent ones.

### Table

| Class | Plant | Range figures (speed, source, confidence) | V0 worked out |
|---|---|---|---|
| **Komar** (Project 183R) | Diesel: 4 × M-50F, 4,800 hp, 4 shafts | 885 nm at 11.8 kn; 480 nm at 26 kn; 450 nm at 27.5 kn ([kchf.ru](https://kchf.ru/eng/ship/warfarecorvettes/rk14.htm)). 885 nm at 11.8 kn and 450 nm at 27.5 kn also in [ru.wikipedia](https://ru.wikipedia.org/wiki/Ракетные_катера_проекта_183-Р). Medium. Conflict: [en.wikipedia](https://en.wikipedia.org/wiki/Komar-class_missile_boat) gives 600 nm at 32 kn (Low). | Pairs: 11.8/26 → 15.3; 11.8/27.5 → 15.5; 26/27.5 → 19.6 (speeds too close to trust). **Fit 15.4 kn, error 0.008.** Using en.wiki's 600 nm at 32 kn instead gives 20.6 (Low). |
| **Osa II** (Project 205) | Diesel: 3 × M-503G 4,000 hp (Osa I) or M-504B 5,000 hp (Osa II), 3 shafts | 1,800 nm at 14 kn; 800 nm at 30 kn ([ru.wikipedia](https://ru.wikipedia.org/wiki/Ракетные_катера_проекта_205), [kchf.ru](https://kchf.ru/eng/ship/warfarecorvettes/r4.htm), [en.wikipedia](https://en.wikipedia.org/wiki/Osa-class_missile_boat)). Medium. 500 nm at 35 kn (en.wikipedia only). Low. No source splits Osa I from Osa II. | 14/30 → 15.3; 14/35 → 13.1; 30/35 → **negative** (range falls too fast near top speed). **Fit 14.1 kn, error 0.08.** Trust the 14/30 pair: 15.3. |
| **La Combattante II** | Diesel: 4 × MTU (MD872 in Greek boats), 4 shafts | 2,000 nm at 15 kn, Greek Kymothoi class ([navypedia mirror](https://myownonpmirror.com/ships/greece/gr_cf_kymothoi.html)). Medium. The [La Combattante IIa page](https://en.wikipedia.org/wiki/La_Combattante_IIa-class_fast_attack_craft) gives 1,600 nm at 15 kn and 570 nm at 30 kn for the IIa class, which includes some French-built II boats. Low. | IIa figures: 15/30 → **12.0 kn** (Low). For the II alone: one figure only. |
| **Tiger** (Type 148) | Diesel: 4 × MTU 16V 538 TB90, 4 shafts | 1,600 nm at 15 kn; 570 nm at 36 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Tiger-class_fast_attack_craft)). Low. Conflict: the IIa page gives the same 570 nm at 30 kn. | 15/36 → **16.1 kn**. With 570 nm at 30 kn it would be 12.0. Speed of the high figure is uncertain. |
| **Sa'ar 4** (Reshef) | Diesel: 4 × MTU 16V 538, 4 shafts | 4,000 nm at 17.5 kn; 1,650 nm at 30 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Sa%27ar_4-class_missile_boat)). Seaforces gives 17 kn and navypedia 17.5 kn for the low figure (seen in search summary only). Medium. | 17.5/30 → **11.4 kn**. |
| **Type 021** (Huangfeng) | Diesel: 3 × M503 copies, 3 shafts | 800 nm at 30 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Type_021_missile_boat)). The same page also gives "350 nm", most likely the combat radius. Low. | One figure only. |
| **Adjutant** (MSC) | Diesel: 2 Packard or 2 GM 8-268A, 2 shafts | 2,500 nm at 10 kn ([navypedia mirror](https://myownonpmirror.com/ships/usa/us_ms_bluebird.html)). Medium. | One figure only. |
| **Aggressive** (MSO) | Diesel: 4 × Waukesha, 2,400 bhp, 2 shafts | Not found. [Wikipedia](https://en.wikipedia.org/wiki/Aggressive-class_minesweeper) and [FAS](https://man.fas.org/dod-101/sys/ship/mso-422.htm) give speed only. | Not found. |
| **T-43** (Project 254) | Diesel: 2 × 9D, 2,200 hp, 2 shafts | 3,200 nm at 10 kn (254 and 254K), 3,500 nm at 10 kn (254M), 3,800 nm at 10 kn (254A) ([russianships.info](https://russianships.info/eng/warships/project_254.htm)). 3,800 nm at 10 kn also in [ru.wikipedia](https://ru.wikipedia.org/wiki/Тральщики_проекта_254). Medium. [en.wikipedia](https://en.wikipedia.org/wiki/T43-class_minesweeper) gives 3,000 nm at 10 kn. The 254KS communications conversion has four figures (5,000 at 9.7, 4,000 at 12.7, 2,500 at 13.7, 2,300 at 15 kn) on the same page. | Minesweeper: one speed only. 254KS figures are **inconsistent**: pairs give −11 to +12 kn, and the drop from 12.7 to 13.7 kn is far too steep. Do not use. |
| **Jianghu I** (Type 053H) | Diesel: 2 × 12E390V | 4,000 nm at an unstated speed ([en.wikipedia](https://en.wikipedia.org/wiki/Type_053H_frigate), Type 053 family infobox). Low. GlobalMilitary gives 4,000 km at 15 kn (search summary). Low. | One figure only, speed unknown. |
| **Petya II** (Project 159A) | CODAG, three shafts: 2 × M-2B gas turbines (30,000 hp) on the wing shafts; 1 × 61B diesel (6,000 hp) on the centre shaft for cruising | Set A: 4,870 nm at 10 kn; 450 nm at 30 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Petya-class_frigate)). Low. Set B: 2,000 nm at 14 kn; 1,500 nm at 16.5 kn; 800 nm at 18 kn, same for 159 and 159A ([russianships.info](https://russianships.info/eng/warships/project_159.htm)). 2,000 nm at 14 kn also in [ru.wikipedia](https://ru.wikipedia.org/wiki/Сторожевые_корабли_проекта_159). Medium for 2,000 at 14; Low for the rest. | **Inconsistent.** Set A gives V0³ = −174. Set B pairs give 6.8, then negative. A diesel cruise engine and gas-turbine boost cannot share one k. Set B's 800 nm at 18 kn looks like a diesel-only limit. |
| **Leander** | Steam: 2 Babcock & Wilcox boilers, 2 geared turbines, 30,000 shp, 2 shafts | 4,000 nm at 15 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Leander-class_frigate), [seaforces](https://www.seaforces.org/marint/Royal-Navy/Frigate/Leander-Type-12I-class.htm)). Medium. No full-speed figure found. | One figure only. |
| **Type 21** (Amazon) | COGOG, 2 shafts: 2 × Tyne cruise (8,500 shp, 18 kn); 2 × Olympus boost (50,000 shp) | 4,000 nm at 17 kn; 3,500 nm at 18 kn; 1,200 nm at 30 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Type_21_frigate)). Low. | **Inconsistent.** Every pair is negative (−7 to −8 kn). Range falls faster than 1/V² from 17 to 30 kn. That fits a switch from Tynes to the thirstier Olympus, not one cubic curve. |
| **Knox** | Steam: 2 × 1,200 psi boilers, 1 geared turbine, 35,000 shp, 1 shaft | 4,500 nm at 20 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Knox-class_frigate); NavSource agrees per search summary). Medium. | One figure only. |
| **Krivak I** (Project 1135) | COGAG, 2 shafts: 2 × M-60 or M-62 cruise turbines (6,000 hp each); 2 × M-3 or M-8K boost turbines (17,000–18,000 hp each), in one M-7 unit | 4,000 nm at 14 kn; 3,515 nm at 18 kn; 3,155 nm at 24 kn; 1,240 nm at 32 kn ([russianships.info](https://russianships.info/eng/warships/project_1135.htm), repeated with citation in [en.wikipedia Poryvistyy](https://en.wikipedia.org/wiki/Soviet_frigate_Poryvistyy)). Medium. Conflict: 3,950 nm at 14 kn ([ru.wikipedia](https://ru.wikipedia.org/wiki/Сторожевые_корабли_проекта_1135)); 4,995 nm at 14 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Krivak-class_frigate)). | Pairs from 9.4 to 22.0; 24/32 is **negative**. **Fit 14.2 kn, error 0.17 (poor).** The 24 kn figure is too high for the curve: probably the last speed on cruise turbines. Treat as two regimes. |
| **Oliver Hazard Perry** | Gas turbine: 2 × LM2500, 41,000 shp, 1 shaft | 4,500 nm at 20 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Oliver_Hazard_Perry-class_frigate)). Medium. Conflict: 4,200 nm at 20 kn ([FAS](https://man.fas.org/dod-101/sys/ship/ffg-7.htm)). 5,000 nm at 18 kn for the lead ship (from the brief; not rechecked). Low. | 18/20 → 15.1 kn. **Low**: the two speeds are only 2 kn apart and the figures come from different sources. A 300 nm change in either figure moves V0 a lot. |
| **Kashin** (Project 61) | Gas turbine, COGAG: 2 × M-3 units, each 2 × 18,000 hp, 72,000 hp total, 2 shafts | 3,500 nm at 18 kn; 3,100 nm at 24 kn; 2,000 nm at 30 kn; 1,520 nm at 34 kn ([russianships.info](https://russianships.info/eng/warships/project_61.htm)). [ru.wikipedia](https://ru.wikipedia.org/wiki/Большие_противолодочные_корабли_проекта_61) gives 3,500 nm at 18 kn and 1,520 nm at 33 kn. Medium. Project 61M: 4,640 nm at 18 kn. | 18/30 → 17.3; 18/34 → 16.1; 18/24 → 21.5; 24/34 and 30/34 **negative**. **Fit 16.4 kn, error 0.07.** Above 24 kn, range falls faster than the cubic model allows. |
| **Luda** (Type 051) | Steam: 2 turbines, 72,000 shp | 2,970 nm at an unstated speed ([en.wikipedia](https://en.wikipedia.org/wiki/Type_051_destroyer)). Low. GlobalMilitary pairs it with 15 kn (search summary). Low. | One figure only. |
| **Type 42** (Sheffield) | COGOG, 2 shafts: 2 × Olympus TM3B (50,000 shp); 2 × Tyne RM1C (5,340 shp) | 4,200 nm at 13.8 kn on one Tyne with the other shaft trailing ([en.wikipedia](https://en.wikipedia.org/wiki/Type_42_destroyer), [seaforces](https://www.seaforces.org/marint/Royal-Navy/Destroyer/Sheffield-Type-42-class.htm)). Medium. 4,000 nm at 18 kn for D87 Newcastle ([losbarcosdeeugenio](https://www.losbarcosdeeugenio.com/barcos/en/uk/rn_D87.html)). Low. Seaforces also says the class burned 15 tonnes an hour of diesel at top speed. | 13.8/18 → 18.2 kn. **Low**: different engine modes and different sources. |
| **Spruance** | Gas turbine, COGAG: 4 × LM2500, 80,000 shp, 2 shafts | 6,000 nm at 20 kn ([FAS](https://man.fas.org/dod-101/sys/ship/dd-963.htm), [en.wikipedia](https://en.wikipedia.org/wiki/Spruance-class_destroyer)). High. 3,300 nm at 30 kn (from the brief: Wikipedia talk page, cmano-db). Low. | 20/30 → **14.4 kn** (worked example above). |
| **Kidd** | As Spruance | 6,000 nm at 20 kn; 3,300 nm at 30 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Kidd-class_destroyer)). Low for the 30 kn figure. | **14.4 kn**. The figures are the same as Spruance's and are probably copied. |
| **Kresta I** (Project 1134) | Steam: 4 × KVN-98/64 boilers, 2 × TV-12 geared turbines, 90,000–92,000 hp, 2 shafts | 10,500 nm at 14 kn; 5,000 nm at 18 kn; 2,400 nm at 32 kn ([russianships.info](https://russianships.info/eng/warships/project_1134.htm)). The 10,500 nm at 14 kn figure is also in [en.wikipedia](https://en.wikipedia.org/wiki/Kresta_I-class_cruiser). [ru.wikipedia](https://ru.wikipedia.org/wiki/Большие_противолодочные_корабли_проекта_1134) gives 5,000–5,747 nm at 17.8–18.0 kn and 1,676–2,400 nm at 34.3 kn. Medium for 18 and 32–34 kn; Low for 10,500 nm at 14 kn. | 14/18 **negative**: range doubling for a 4 kn drop is impossible in this model. 18/32 → 16.0; ru.wiki low ends → 11.9; high ends → 15.7. **Use 12–16 kn.** Treat 10,500 nm at 14 kn as a different fuel load or a mistake. |
| **Kara** (Project 1134B) | Gas turbine, COGAG: 2 × M-5 units, each 2 × M-8E boost (20,000 hp) and 1 × M-62 cruise (6,000 hp), 2 shafts | 7,100 nm at 18.05 kn; 3,000 nm at 32 kn; 2,230 nm at 33 kn ([russianships.info](https://russianships.info/eng/warships/project_1134b.htm)). [ru.wikipedia](https://ru.wikipedia.org/wiki/Большие_противолодочные_корабли_проекта_1134Б) gives 7,100–7,890 nm at 18 kn. Medium. [en.wikipedia](https://en.wikipedia.org/wiki/Kara-class_cruiser) gives 9,000 nm with no speed. | 18/32 → **13.6 kn**; 18/33 → 7.1; 32/33 **absurd** (−29). A 26% drop in range for 1 kn is not credible. Use 13.6, Medium-Low. |
| **Ticonderoga** | Gas turbine, COGAG: 4 × LM2500, 80,000 shp, 2 shafts | 6,000 nm at 20 kn; 3,300 nm at 30 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Ticonderoga-class_cruiser), [seaforces](https://www.seaforces.org/usnships/cg/Ticonderoga-class.htm)). Medium for 20 kn; Low for 30 kn. | **14.4 kn**. Same figures as Spruance. The heavier cruiser should do a little worse, so these are probably copied. |
| **Forrestal** | Steam: 8 boilers, 4 geared turbines, 260,000–280,000 shp, 4 shafts | 8,000 nm at 20 kn; 4,000 nm at 30 kn ([seaforces](https://www.seaforces.org/usnships/cv/Forrestal-class.htm)). Low. Conflict: 12,000 nm at 20 kn ([navypedia mirror](https://myownonpmirror.com/ships/usa/us_cv_forrestal.html)). Medium. | Seaforces pair: 20/30 → **11.4 kn** (Low). Navypedia's 12,000 nm with seaforces' 4,000 nm gives a **negative** result, so those two do not mix. |
| **Kitty Hawk** | Steam: 8 × 1,200 psi boilers, 4 Westinghouse geared turbines, 280,000 shp, 4 shafts | 12,000 nm, speed not stated ([seaforces](https://www.seaforces.org/usnships/cv/Kitty-Hawk-class.htm); [en.wikipedia](https://en.wikipedia.org/wiki/Kitty_Hawk-class_aircraft_carrier) says 12,000 "mi"). Naval Encyclopedia pairs 12,000 with 20 kn (search summary). Low. | One figure only. |
| **America** | As Kitty Hawk | No separate figure found. Sources treat her as a Kitty Hawk. | One figure only (use Kitty Hawk). |
| **Hermes** (Centaur class) | Steam: 4 Admiralty 3-drum boilers, 2 geared turbines, 76,000 shp, 2 shafts | 7,000 nm at 18 kn ([en.wikipedia](https://en.wikipedia.org/wiki/HMS_Hermes_(R12)); seaforces agrees per search summary). Medium. 6,000 nm at 20 kn ([Centaur-class article](https://en.wikipedia.org/wiki/Centaur-class_aircraft_carrier) and Naval Encyclopedia, search summary only). Low. | 18/20 → 11.4 kn. **Low**: the two figures come from different sources, and 2 kn apart is too close. |
| **Invincible** | Gas turbine, COGAG: 4 × Olympus TM3B, 100,000 shp, 2 shafts | 7,000 nm at 18 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Invincible-class_aircraft_carrier); GlobalSecurity agrees per search summary). Medium. A Flickr caption says 5,000 nm (ignore). | One figure only. |
| **Veinticinco de Mayo** (ex-Venerable, Colossus class) | Steam: geared turbines, 2 shafts | 12,000 nm at 14 kn (HMS Venerable article, search summary). Low. Conflict: about 8,030 nm at 14 kn, with sources ranging 7,300–12,000 (search summary). Low. | One speed only. |
| **Kiev** (Project 1143) | Steam: 8 boilers, 4 × TV-12-3 turbines, 180,000 hp, 4 shafts | 8,000 nm at 18 kn; 4,000 nm at 31 kn ([russianships.info](https://russianships.info/eng/warships/project_1143.htm)). Minsk 8,590 nm at 19 kn; Novorossiysk 7,160 nm at 18 kn (same page). Navypedia gives 8,000 nm at 18 kn (search summary). Medium. | 18/31 → **15.8 kn**. |
| **Moskva** (Project 1123) | Steam: 4 × KVN-98/64 boilers, 2 × TV-12 turbines, 90,000 hp, 2 shafts | Set A: 9,000 nm at 15 kn; 6,000 nm at 18 kn; 4,000 nm at 28.5 kn ([russianships.info](https://russianships.info/eng/warships/project_1123.htm)). 9,000 nm at 15 kn also in [en.wikipedia](https://en.wikipedia.org/wiki/Moskva-class_helicopter_carrier). Set B: 4,900 nm at 19.5 kn; 3,750 nm at 24 kn; 2,710 nm at 29 kn ([ru.wikipedia](https://ru.wikipedia.org/wiki/Противолодочные_крейсера_проекта_1123)). The sets conflict. Medium. | Set B: **fit 13.9 kn, error 0.008**, a very clean fit. Set A: 15/18 **negative**, 15/28.5 → 13.9, 18/28.5 → 18.9. Both sets agree near 14 kn when the 15/18 pair is left out. |
| **Newport** (LST) | Diesel: 6 × GM 16-645-E5 or Alco 16-251, 16,500 bhp, 2 shafts | 2,500 nm at 14 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Newport-class_tank_landing_ship)). Conflict: 14,250 nm at 14 kn ([navypedia mirror](https://myownonpmirror.com/ships/usa/us_aws_newport.html)). Low (sources differ by almost 6 times). | One speed only. |
| **Charleston** (LKA) | Steam: 2 Combustion Engineering boilers, 1 geared turbine set, 1 shaft | 9,600 nm at 16 kn ([navypedia mirror](https://myownonpmirror.com/ships/usa/us_aws_charleston.html)). Medium. | One figure only. |
| **Austin** (LPD) | Steam: 2 boilers, 2 De Laval geared turbines, 24,000 shp, 2 shafts | 7,700 nm at 20 kn ([navypedia mirror](https://myownonpmirror.com/ships/usa/us_aws_austin.html)). Medium. | One figure only. |
| **Tarawa** (LHA) | Steam: 2 Combustion Engineering boilers, 2 Westinghouse turbines, 70,000 shp, 2 shafts | 10,000 nm at 20 kn ([en.wikipedia](https://en.wikipedia.org/wiki/Tarawa-class_amphibious_assault_ship), [navypedia mirror](https://myownonpmirror.com/ships/usa/us_aws_tarawa.html)). Medium-High. | One figure only. |
| **Round Table** (Sir Lancelot, LSL) | Diesel: 2 × Sulzer (Sir Lancelot) or 2 × Mirrlees Monarch, 9,400 bhp, 2 shafts | 8,000 nm at 15 kn for the class (seaforces, search summary). 9,200 nm at 15 kn for Sir Lancelot (Wikipedia, search summary). Low. | One speed only. |
| **Fearless** (LPD) | Steam: 2 turbines, 22,000 shp, 2 shafts | 5,000 nm at 20 kn (seaforces and the HMS Intrepid Wikipedia article, search summary). Low. | One figure only. |
| **Ropucha** (Project 775) | Diesel: 2 × Zgoda-Sulzer 16ZVB40/48, 2 × 9,600 hp, 2 shafts | Set A: 4,000 nm at 12 kn; 3,500 nm at 16 kn; 3,400 nm at 18 kn ([russianships.info](https://russianships.info/eng/warships/project_775.htm)). Set B: 6,000 nm at 12 kn; 3,500 nm at 16 kn ([ru.wikipedia](https://ru.wikipedia.org/wiki/Большие_десантные_корабли_проекта_775)). [en.wikipedia](https://en.wikipedia.org/wiki/Ropucha-class_landing_ship) gives 6,100 nm at 15 kn. The sources conflict. Low-Medium. | Set A: **fit 15.1 kn, error 0.03.** Set B: 12/16 → 4.8 kn, which is low for a big ship. en.wiki's 6,100 nm at 15 kn suits neither set. |
| **Alligator** (Project 1171) | Diesel: 2 × 58A (later 58A-3, 58A-4), 2 × 4,500 hp, 2 shafts | 9,150 nm at 9 kn; 7,654 nm at 16.3 kn; 6,312 nm at 17.3 kn ([russianships.info](https://russianships.info/eng/warships/project_1171.htm)). Conflict: 4,800 nm at 16 kn, or 4,400 nm for groups I–II ([ru.wikipedia](https://ru.wikipedia.org/wiki/Большие_десантные_корабли_проекта_1171)). Low-Medium. | 9/16.3 → 13.3; 9/17.3 → 12.1; 16.3/17.3 **negative**. **Fit 12.6 kn, error 0.05.** ru.wiki's 4,800 nm at 16 kn is far lower than russianships' 7,654 nm at 16.3 kn. |
| **Ivan Rogov** (Project 1174) | Gas turbine: 2 × M-12 (M-12A) units, 2 × 18,000 hp, 2 shafts | 7,500 nm at 14.38 kn; 5,140 nm at 21.3 kn ([russianships.info](https://russianships.info/eng/warships/project_1174.htm)). [ru.wikipedia](https://ru.wikipedia.org/wiki/Большие_десантные_корабли_проекта_1174) gives 7,500 nm at 14.5 kn on maximum fuel and 4,000 nm at 18 kn on normal fuel. Medium. | 14.38/21.3 → **14.1 kn**. Do not pair ru.wiki's two figures: they use different fuel loads. |
| **Yukan** (Type 072) | Diesel: 2 × 12E390, 2 × 9,600 hp, 2 shafts | 3,000 nm at 14 kn (Wikipedia, search summary). Low. | One figure only. |
| **Sacramento** (AOE) | Steam: 4 boilers, 2 GE turbines, 100,000 shp, 2 shafts | 10,000 nm at 17 kn; 6,000 nm at 25 kn ([losbarcosdeeugenio](https://www.losbarcosdeeugenio.com/barcos/en/us/usn_TAOE1.html)). Low. [FAS](https://man.fas.org/dod-101/sys/ship/aoe-1.htm) gives a fuel rate of 9,527 gallons an hour "with all boilers at 100%". | 17/25 → **13.5 kn** (Low). |
| **Leaf** class tanker (RFA) | Diesel: 1 × Doxford, or 2 × Crossley-Pielstick (Appleleaf), or 1 × B&W (Oakleaf); 1 shaft | Not found. [Wikipedia](https://en.wikipedia.org/wiki/Leaf-class_tanker) gives speed only (14–15 kn). | Not found. |

### Counts

- 44 classes asked for (counting America separately).
- 25 classes have figures at two or more speeds. Komar, Osa, Type 21, Petya II, Kashin, Krivak I, Kresta I, Kara, Moskva, Ropucha and Alligator each have three or four in at least one source.
- 19 classes give a usable V0. La Combattante II, Forrestal and Sacramento are among them, but their figures are Low.
- 3 classes give a V0 from weak pairs: Perry, Hermes and Type 42.
- 3 classes are inconsistent: Type 21, Petya II, and T-43 (only its communications variant has several speeds).
- 17 classes have figures at one speed only, or no speed.
- 2 classes have nothing: Aggressive and Leaf.

### V0 by plant type

| Plant | Classes and V0 (kn) | Spread |
|---|---|---|
| Steam | Forrestal 11.4 (Low), Hermes 11.4 (Low), Sacramento 13.5 (Low), Moskva 13.9, Kresta I 12–16, Kiev 15.8 | 11.4–15.8 |
| Gas turbine, one type of engine or COGAG | DDG 51 13.8 (measured), Kara 13.6, Ivan Rogov 14.1, Krivak I 14.2 (poor fit), Spruance, Kidd and Ticonderoga 14.4, Perry 15.1 (Low), Kashin 16.4 | 13.6–16.4 |
| Combined, cruise and boost engines of different types (COGOG, CODAG) | Type 21 negative, Petya II negative, Type 42 18.2 (Low) | Model does not fit |
| Diesel | Sa'ar 4 11.4, La Combattante IIa 12.0, Alligator 12.6, Osa 14.1 (15.3 from the best pair), Ropucha 15.1, Komar 15.4, Tiger 16.1 | 11.4–16.1 |

The usable results bunch between 11 and 16 kn whatever the plant. The middle is about 14 kn, the same as the measured DDG 51 value of 13.8 kn. Plant type does not separate the results. The steam carriers sit at the low end, but those figures are the weakest.

Combined plants with a separate cruise engine break the model. Below the changeover speed the ship runs on a small, efficient engine. Above it the big boost engine burns more per unit of power. Range then falls faster than any single cubic curve allows. Krivak I and Kashin show the same effect above about 24 kn, though they still give a fair fit overall. A two-regime model would fit these ships better: one k for cruise engines and a larger k for boost.

### V0 by navy

| Navy | V0 (kn) | Spread |
|---|---|---|
| Soviet | Alligator 12.6, Kresta I 12–16, Kara 13.6, Moskva 13.9, Ivan Rogov 14.1, Osa 14.1, Krivak I 14.2, Ropucha 15.1, Komar 15.4, Kiev 15.8, Kashin 16.4 | 12.6–16.4 |
| US | Forrestal 11.4, Sacramento 13.5, DDG 51 13.8, Spruance, Kidd and Ticonderoga 14.4, Perry 15.1 | 11.4–15.1 |
| British | Hermes 11.4 (Low); Type 21 and Type 42 do not fit | No reliable value |
| West German | Tiger 16.1 | One class |
| Israeli | Sa'ar 4 11.4 | One class |
| French-built (Greek) | La Combattante IIa 12.0 | One class |
| Chinese and Argentine | None found | — |

Soviet figures come in sets of three or four from one data sheet, so they fit more cleanly. Western figures are usually one speed, or a rounded pair like 6,000 at 20 and 3,300 at 30.

### Figures trusted least

- **Type 21**: three figures from one wiki page. Every pair is negative.
- **Petya II**: two sets of figures that disagree. Neither fits.
- **Kresta I, 10,500 nm at 14 kn**: twice the 18 kn range, which no cubic curve allows. It is probably a different fuel load.
- **Moskva, 9,000 nm at 15 kn and 6,000 nm at 18 kn**: the pair is negative. The ru.wikipedia set fits far better.
- **Kara, 2,230 nm at 33 kn**: a 26% drop from the 32 kn figure for 1 kn more speed.
- **Forrestal**: seaforces says 8,000 nm at 20 kn, navypedia says 12,000 nm. V0 depends on which is right.
- **Spruance, Kidd and Ticonderoga, 3,300 nm at 30 kn**: one figure that appears to be copied across three classes. No primary source was found.
- **Perry, Hermes and Type 42**: each pair mixes sources, and the speeds are only 2–4 kn apart.
- **Newport**: 2,500 nm and 14,250 nm at the same 14 kn. One of them is wrong.
- **Ropucha and Alligator**: russianships.info and ru.wikipedia differ by up to 50% at the same speed.
- **T-43 communications variant**: the four figures are not consistent with each other.
- **Sacramento**: one hobby site.

