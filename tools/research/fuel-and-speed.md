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

The campaign uses **V₀ = 14 kt** for every surface ship. This is a modelling choice. It rests on two gas-turbine ships and one check, all American. Steam and diesel ships, and small craft, may differ. No figures were found for them.

What the rule means in play:

- A ship's tank holds its range at its cruising speed: endurance in days × 24 × cruising speed.
- At cruising speed it lasts its endurance.
- A ship stopped or on station still burns its hotel load. For a ship that cruises at 18 kt, that is 2,744 / (2,744 + 5,832) = 32% of its burn at cruise.
- A sprint costs more for each mile. For a ship that cruises at 18 kt, 30 kt burns (2,744 + 27,000) / 30 against (2,744 + 5,832) / 18 a mile: 2.1 times as much.

Endurance in items.csv is already the shorter of range and stores. Stores, such as food, still run out by days.

## Not covered

- Submarines. Diesel submarines charge batteries by snorting, which this rule does not describe. Nuclear submarines need no fuel. They keep counting days at sea.
- Refuelling at sea, which logistics.md covers.
