# Manpower and surplus old types, about 1980

This file gives sourced figures for two limits on the computer's starting navy that the model does not have yet:

- how many people a navy has, and how many of them go to sea or fly
- how many of an out-of-production class still existed around 1980, and how many changed hands each year

Each part ends with a proposed way for the fleet planner (src/SacredDefence.Rules/FleetPlanner.cs) to use the figures.

"Worked out" means the figure comes from two or more sourced numbers. The sum is shown. Confidence means:

- **High.** A primary document, or two independent references that agree.
- **Medium.** One good reference work, or sources that differ a little.
- **Low.** A secondary or hobby source, a scan with reading errors, or a figure worked out from loose inputs.

Money in "today's dollars" uses the factor in tools/catalogue.py: NOW ÷ CPI[1979] = 337.511 ÷ 72.6 = 4.65.

## Summary

| Figure | Value | Confidence | Proposed use |
|---|---|---|---|
| Defence spending per serviceman, rich nations, 1979 | median $42,300 (range $36,700–$60,700); $197,000 in today's dollars | medium | Cost of one person at pay level 1 |
| Defence spending per serviceman, other nations, 1979 | median $7,700 (middle half $4,000–$11,000); $36,000 in today's dollars | medium | Cost of one person at low pay levels |
| Navy as a share of all armed forces | median 9% (range 1%–28%) | medium | Check only |
| Navy people per 1,000 population | median 0.71 (range 0.04–2.4) | medium | Not used: sides have no population |
| Maintainers per fighter, US Air Force | 18 (F-15, 1989); 20 (fighter squadron authorisation, 2025) | medium | Confirms the 19 ground crew in tools/catalogue.py |
| Aircrews per fighter, US Air Force | 1.25 | medium | Multiply aircrew in Item.Crew by 1.25 |
| Naval air arm people per aircraft, 1979 | 41–68 per aircraft (USSR, China, Japan, India) | low to medium | Overhead for aircraft |
| Air force people per combat aircraft, 1979 | median 110 (range 20–625) | medium | Overhead check for land-based air |
| US Navy sea-to-shore rotation | about 3 years at sea to 2 ashore | low | Share of people in sea-going crews |
| Share of built still in service in 1979, WWII destroyers and submarines (age 33–36) | 23%–43% | medium | Survival curve for ships |
| Share of built still in service in 1979, Soviet small combat craft (age 17–29) | 20%–51% | medium | Survival curve for boats |
| Share of built still in service in 1979, MiG-17 (age 24) | 12% | medium | Survival curve for fighters |
| Share of built still in service in 1979, Tu-16 (age 21) | 61% | medium | Survival curve for bombers |
| Largest single holder's share of a type's survivors | 15%–42%, median about 28% | medium | Share of survivors one navy can hold |
| US ships and craft transferred abroad, late 1940s to 1976 | about 3,900, so about 140 a year | high | Second-hand flow for monthly buying |

## 1. Manpower

### How the model counts people now

- `Campaign.StartCrews` (src/SacredDefence.Rules/CampaignCrews.cs) sets the pool from the starting fleet. The pool is the fleet's crews plus a margin (`Tuning.StartingSpareCrewShare`). The yearly intake is a share of the starting crews (`Tuning.IntakeShareOfStartingCrews`).
- So the pool follows the fleet. Nothing limits the fleet by people. A navy of 128 P-4 boats gets a pool sized for 128 P-4 boats.
- `Campaign.CanCrew` checks spare people, people trained before delivery, and crews for other orders. It applies only to monthly buying.
- `Item.Crew` is the ship's company for a ship. For an aircraft it is the aircrew plus 19 ground crew. tools/catalogue.py sets `GROUND_CREW_PER_AIRCRAFT = 19`, from a modern US carrier air wing of about 1,500 people for 74 to 78 aircraft. A MiG-17 counts 1 + 19 = 20 people.
- `Item.Crew` counts no shore staff, training pipeline, headquarters or base people.

### Navy and air force personnel, 1979

Source: The Military Balance 1979-1980 (IISS), forces as of 1 July 1979, read in a hobby transcription at http://samlib.ru/t/temezhnikow_e_a/mb1979.shtml. The scan has reading errors. Three dollar figures are garbled in the scan and were read as shown ("read as"): Japan "510.08 bn" as $10.08bn, Cuba "51.17 bn" as $1.17bn, Chile "5726 m" as $726m. Confidence: medium for each row, low for the "read as" rows.

"Theatre" marks nations with a coast on one of the game's places (tools/ports.csv). Navy figures include naval air and marines where the source says so (see notes below the table). "Defence spending per serviceman" is defence spending divided by all armed forces (worked out). It covers equipment and running costs as well as pay.

| Nation | Population (m) | Defence spending ($m, 1979 or near) | All forces | Navy | Navy share of forces | Navy per 1,000 people | Defence spending per serviceman ($ thousand) | Air force | Air force combat aircraft | Air force people per combat aircraft |
|---|---|---|---|---|---|---|---|---|---|---|
| USA (theatre) | 220.3 | 122,700 | 2,022,000 | 524,200 | 26% | 2.38 | 60.7 | 563,000 | not given |  |
| USSR (theatre) | 261.3 | not given | 3,658,000 | 433,000 | 12% | 1.66 | not given | 475,000 | not given |  |
| UK (theatre) | 55.96 | 17,560 | 322,900 | 72,900 | 23% | 1.30 | 54.4 | 86,310 | 540 | 160 |
| France (theatre) | 53.75 | 21,510 | 509,300 | 70,250 | 14% | 1.31 | 42.2 | 103,650 | 477 | 217 |
| China (theatre) | 958 | 12,900 | 4,360,000 | 360,000 | 8% | 0.38 | 3.0 | 400,000 | 4700 | 85 |
| West Germany (theatre) | 61.6 | 19,690 | 495,000 | 36,500 | 7% | 0.59 | 39.8 | 106,000 | 480 | 221 |
| Italy (theatre) | 57.2 | 6,110 | 365,000 | 42,000 | 12% | 0.73 | 16.7 | 69,000 | 311 | 222 |
| Netherlands | 14.1 | 4,960 | 114,820 | 16,850 | 15% | 1.20 | 43.2 | 19,000 | 170 | 112 |
| Spain (theatre) | 37.34 | 3,370 | 321,000 | 40,000 | 12% | 1.07 | 10.5 | 41,000 | 168 | 244 |
| Greece (theatre) | 9.49 | 1,520 | 184,600 | 17,000 | 9% | 1.79 | 8.2 | 22,600 | 259 | 87 |
| Turkey (theatre) | 44.4 | 2,590 | 566,000 | 45,000 | 8% | 1.01 | 4.6 | 51,000 | 303 | 168 |
| Denmark (theatre) | 5.14 | 1,420 | 34,650 | 6,100 | 18% | 1.19 | 41.0 | 7,150 | 113 | 63 |
| Norway | 4.09 | 1,430 | 39,000 | 9,000 | 23% | 2.20 | 36.7 | 10,000 | 119 | 84 |
| Sweden (theatre) | 8.32 | 3,330 | 65,900 | 11,800 | 18% | 1.42 | 50.5 | 9,600 | 432 | 22 |
| Finland (theatre) | 4.78 | 523 | 39,900 | 2,500 | 6% | 0.52 | 13.1 | 3,000 | 59 | 51 |
| Poland (theatre) | 35.33 | 3,490 | 317,500 | 22,500 | 7% | 0.64 | 11.0 | 85,000 | not given |  |
| East Germany (theatre) | 16.7 | 4,760 | 159,000 | 16,000 | 10% | 0.96 | 29.9 | 36,000 | not given |  |
| Yugoslavia | 22.11 | 2,810 | 259,000 | 25,000 | 10% | 1.13 | 10.8 | 44,000 | 332 | 133 |
| Albania (theatre) | 2.77 | 170 | 43,000 | 3,000 | 7% | 1.08 | 4.0 | 10,000 | 100 | 100 |
| Portugal | 9.84 | 587 | 60,500 | 14,000 | 23% | 1.42 | 9.7 | 9,500 | 24 | 396 |
| Egypt (theatre) | 40.46 | 2,170 | 395,000 | 20,000 | 5% | 0.49 | 5.5 | 25,000 | 563 | 44 |
| Israel (theatre) | 3.82 | 1,620 | 165,600 | 6,600 | 4% | 1.73 | 9.8 | 21,000 | 576 | 36 |
| Iran (theatre) | 39.33 | 9,940 | 415,000 | 30,000 | 7% | 0.76 | 24.0 | 100,000 | 447 | 224 |
| Iraq (theatre) | 12.73 | 2,020 | 222,000 | 4,000 | 2% | 0.31 | 9.1 | 28,000 | 339 | 83 |
| Saudi Arabia (theatre) | 7.984 | 14,180 | 44,500 | 1,500 | 3% | 0.19 | 318.7 | 8,000 | 178 | 45 |
| Libya (theatre) | 2.87 | 448 | 42,000 | 3,000 | 7% | 1.05 | 10.7 | 4,000 | 201 | 20 |
| Syria | 8.37 | 2,040 | 227,500 | 2,500 | 1% | 0.30 | 9.0 | 25,000 | 389 | 64 |
| Tunisia (theatre) | 6.39 | 145 | 22,300 | 2,600 | 12% | 0.41 | 6.5 | 1,700 | not given |  |
| Morocco (theatre) | 19.34 | 916 | 98,000 | 2,000 | 2% | 0.10 | 9.3 | 6,000 | 72 | 83 |
| Algeria | 19.07 | 605 | 88,800 | 3,800 | 4% | 0.20 | 6.8 | 7,000 | 260 | 27 |
| Oman (theatre) | 0.87 | 688 | 19,200 | 900 | 5% | 1.03 | 35.8 | 2,100 | not given |  |
| UAE (theatre) | 0.905 | 750 | 25,150 | 900 | 4% | 0.99 | 29.8 | 750 | not given |  |
| Yemen AR (theatre) | 7.5 | 79 | 36,600 | 600 | 2% | 0.08 | 2.2 | 1,000 | not given |  |
| Yemen PDR (theatre) | 1.87 | not given | 20,800 | 500 | 2% | 0.27 | not given | 1,300 | not given |  |
| Ethiopia (theatre) | 30.27 | 526 | 221,600 | 2,000 | 1% | 0.07 | 2.4 | 4,600 | 100 | 46 |
| Somalia (theatre) | 3.53 | 32 | 46,500 | 500 | 1% | 0.14 | 0.7 | 1,000 | 25 | 40 |
| India (theatre) | 652.82 | 3,720 | 1,096,000 | 46,000 | 4% | 0.07 | 3.4 | 100,000 | 620 | 161 |
| Pakistan | 80.17 | 1,050 | 429,000 | 12,000 | 3% | 0.15 | 2.4 | 17,000 | 256 | 66 |
| Sri Lanka (theatre) | 14.42 | 27 | 13,700 | 2,600 | 19% | 0.18 | 1.9 | 2,200 | 8 | 275 |
| Bangladesh | 84.47 | 115 | 76,500 | 3,500 | 5% | 0.04 | 1.5 | 3,000 | 27 | 111 |
| Indonesia (theatre) | 150.83 | 1,470 | 239,000 | 39,000 | 16% | 0.26 | 6.2 | 20,000 | 32 | 625 |
| Malaysia (theatre) | 13.31 | 693 | 64,500 | 6,000 | 9% | 0.45 | 10.7 | 6,000 | 32 | 188 |
| Singapore (theatre) | 2.38 | 410 | 36,000 | 3,000 | 8% | 1.26 | 11.4 | 3,000 | 131 | 23 |
| Philippines (theatre) | 47.68 | 793 | 103,000 | 22,000 | 21% | 0.46 | 7.7 | 16,000 | 85 | 188 |
| Thailand | 46.54 | 940 | 216,000 | 25,000 | 12% | 0.54 | 4.4 | 43,000 | 168 | 256 |
| Vietnam (theatre) | 50.25 | not given | 1,023,000 | 3,000 | 0% | 0.06 | not given | 20,000 | 495 | 40 |
| Taiwan (theatre) | 17.5 | 1,670 | 539,000 | 35,000 | 6% | 2.00 | 3.1 | 65,000 | 388 | 168 |
| South Korea (theatre) | 37.76 | 3,220 | 619,000 | 47,000 | 8% | 1.24 | 5.2 | 32,000 | 254 | 126 |
| North Korea (theatre) | 17.58 | 1,200 | 652,000 | 27,000 | 4% | 1.54 | 1.8 | 45,000 | 565 | 80 |
| Japan (theatre) | 115.81 | 10,080 (read as) | 241,000 | 42,000 | 17% | 0.36 | 41.8 | 44,000 | 361 | 122 |
| Australia | 14.36 | 2,970 | 70,261 | 16,530 | 24% | 1.15 | 42.3 | 21,821 | 116 | 188 |
| New Zealand | 3.19 | 313 | 12,739 | 2,827 | 22% | 0.89 | 24.6 | 4,242 | 34 | 125 |
| Cuba (theatre) | 9.87 | 1,170 (read as) | 189,000 | 9,000 | 5% | 0.91 | 6.2 | 20,000 | 183 | 109 |
| Colombia (theatre) | 26.52 | 215 | 67,500 | 8,000 | 12% | 0.30 | 3.2 | 4,500 | 18 | 250 |
| Venezuela | 13.54 | 706 | 41,500 | 8,000 | 19% | 0.59 | 17.0 | 5,500 | 98 | 56 |
| Argentina (theatre) | 26.74 | 1,660 | 132,900 | 32,900 | 25% | 1.23 | 12.5 | 20,000 | 210 | 95 |
| Chile (theatre) | 11.06 | 726 (read as) | 85,000 | 24,000 | 28% | 2.17 | 8.5 | 11,000 | 84 | 131 |
| Peru | 17.53 | 406 | 92,000 | 12,000 | 13% | 0.68 | 4.4 | 10,000 | 138 | 72 |
| Brazil | 120 | 2,090 | 281,000 | 49,000 | 17% | 0.41 | 7.4 | 50,000 | 142 | 352 |
| Mexico | 69.2 | 518 | 100,000 | 15,000 | 15% | 0.22 | 5.2 | 5,000 | not given |  |

Notes on what the navy figures include, as written in the source:

- **USA.** "Navy: 524,200 (25,290 women)". The Marine Corps, 184,000, is separate.
- **USSR.** "Navy: 433,000, incl 59,000 Naval Air Force, 12,000 Naval Infantry and 8,000 Coast Artillery and Rocket Troops".
- **UK.** "72,900, incl Fleet Air Arm and Royal Marines".
- **France.** "70,250, incl Naval Air and 19,200 conscripts".
- **China.** "360,000 (incl 38,000 naval air and 38,000 marines)".
- **Italy.** "42,000, incl 1,500 air arm, 1,000 Marines and 23,000 conscripts".
- **Netherlands.** "16,850 ... incl 2,920 Marines and 1,800 naval air arm".
- **Spain.** "40,000 (10,000 Marines, 32,000 conscripts)".
- **Japan.** "42,000 incl. Naval Air (12,000)".
- **India.** "46,000 incl. Naval Air Force (2,000)".
- **Indonesia.** "39,000 incl. Naval Air (1,000) and 12,000 Marines".
- **Argentina.** "32,900 (12,000 conscripts) incl. Naval Air Force (4,000) and Marines (9,000)".
- **Brazil.** "49,000 ... 13,500 Naval Air, Marines and Auxiliary Corps".
- **Chile.** "24,000 ... incl. Naval Air (500) and Marines (3,800)".
- **Iran.** "30,000 (incl. naval air and 3 Marine bns)". The 1981-82 edition gives 10,000 after the revolution (tools/research/crews.md).
- **Taiwan, South Korea.** Marines are listed apart: 39,000 and 20,000.
- **Not found.** Nicaragua and Panama, which border the San Andrés and Panama Canal places.

Later figures for nine of these navies, from The Military Balance 1981-82, are in tools/research/crews.md under "Navy size, 1981".

### Ratios for a side with no named nation

Worked out from the table above. Confidence: medium.

- **Defence spending per serviceman, rich nations.** USA, UK, France, West Germany, Netherlands, Denmark, Norway, Sweden, Australia and Japan: median $42,300 in 1979 dollars, range $36,700 to $60,700. In today's dollars, $42,300 × 4.65 = about $197,000.
- **Defence spending per serviceman, other nations.** Median $7,700, middle half $4,000 to $11,000. In today's dollars, about $36,000. The outlier is Saudi Arabia at $318,700, with a large budget and a small force.
- **Navy share of all armed forces.** Median 9%. It is high in island and coastal nations: Chile 28%, Argentina 25%, Australia 24%, UK 23%. It is low in land powers: Syria 1%, Iraq 2%, India 4%.
- **Navy people per 1,000 population.** Median 0.71. Range 0.04 (Bangladesh) to 2.38 (USA).
- **What one person costs in pay alone.** The Royal Navy spent about £9,500 a person in 1981-82 on pay, allowances, food and clothing (Hansard, 9 June 1981; tools/catalogue.py `PERSON_COST`). That is a little under half the UK's $54,400 of defence spending per serviceman.
- **Navy spending per sailor.** Not found. Navies hold more capital per person than armies, so navy spending per sailor is likely above the all-forces figure. No source gives the size of the gap.

### Aircrew and ground crew per aircraft

| Case | Figure | Source | Confidence |
|---|---|---|---|
| F-15 maintainers per aircraft, 1989 | 18 | Peter Grier, "R&M Is Serious Stuff", Air Force Magazine, November 1989, p. 96: "The ATF will need eight maintenance personnel per aircraft; the F-15 requires eighteen." | medium |
| F-15 squadron deployment | 18 C-141 loads for an F-15 squadron, against 6 to 8 planned for the ATF | same article | medium |
| US Air Force fighter squadron, authorised manning | "1.25 aircrews and 20 maintenance personnel for every PMAI jet". A 24-aircraft squadron: 30 pilots and 480 maintainers. PMAI is the primary mission aircraft inventory. | Air & Space Forces Magazine, 13 November 2025, quoting Lt Gen (ret.) David Deptula | medium; a current figure, not one for 1980 |
| Soviet Naval Air Force, 1979 | 59,000 people for "some 870 combat aircraft", plus about 275 anti-submarine helicopters and 280 transports and trainers. 59,000 ÷ 870 = 68 per combat aircraft; 59,000 ÷ about 1,425 aircraft = 41 per aircraft (worked out). | Military Balance 1979-80 | medium |
| Chinese naval air, 1979 | 38,000 people for "about 800 shore-based combat aircraft": 48 per aircraft (worked out) | Military Balance 1979-80 | medium |
| Japanese naval air, 1979 | 12,000 people for 125 P-2J, P2V-7 and S2F-1, 18 PS-1, 7 KV-107 and 61 HSS-2: 211 aircraft, so 57 per aircraft (worked out) | Military Balance 1979-80 | medium |
| Indian naval air, 1979 | 2,000 people for 25 Sea Hawk and 12 Alizé: 54 per combat aircraft (worked out); helicopters not listed | Military Balance 1979-80 | low |
| Argentine naval air, 1979 | 4,000 people for "34 combat aircraft", plus 31 helicopters: 118 per combat aircraft, about 62 per aircraft (worked out) | Military Balance 1979-80 | low |
| Air forces, 1979 | median 110 people per combat aircraft; range 20 (Libya) to 625 (Indonesia). Covers bases, air defence troops, training and transport. | table above, worked out | medium |
| Aircrew per aircraft, Soviet, Warsaw Pact or small air forces | not found | | |

What the figures show:

- The 19 ground crew per aircraft in tools/catalogue.py matches the US maintainer figures: 18 for the F-15, 20 in a fighter squadron today.
- The model counts one aircrew per aircraft. The US Air Force authorises 1.25.
- Whole naval air arms had 41 to 68 people per aircraft, two to three times what `Item.Crew` counts. The rest are base, training and staff people.

### Shore and training overhead

- **US Navy rotation.** A Congressional Budget Office paper of the early 1980s says the sea-to-shore rotation "averages about 3:2—that is, three years of sea duty followed by two years of shore duty". Seen only as a search excerpt (CBO doc5070). Confidence: low. It covers sailors in rotation only. It leaves out recruits, students and people in shore-only trades.
- **Navy people per major hull, 1981.** 522 to 3,714 (tools/research/crews.md). This counts every person and divides by submarines, destroyers, frigates, corvettes and larger ships only, so it is not an overhead ratio.
- **Share of a whole navy serving in sea-going crews.** Not found for any navy.

### Proposed use in the planner

1. **Pool from money.** Give each side a starting pool of people from its yearly naval budget:

   `People = BudgetPerYear ÷ CostPerPerson`

   `CostPerPerson = $197,000 × PayLevel`, in today's dollars a year. The $197,000 is the rich-nation median of defence spending per serviceman. At the small-country pay level of 0.44 it gives $87,000, within the range of the other nations' figures (Iran $24,000 × 4.65 = $112,000; Venezuela $17,000 × 4.65 = $79,000).

   - The player, with $400 million and pay level 0.44, gets about 4,600 people. That is close to Denmark (6,100) or Malaysia (6,000).
   - The neighbour, with $1,600 million and pay level 1, gets about 8,100 people.

2. **People in units.** Only part of the pool can serve in units. Give the share of the pool that `Item.Crew` may use as a figure to be measured, not guessed:
   - Take the nine 1981 navies in tools/research/crews.md.
   - Add up `Item.Crew` over their real fleets, using the catalogue's classes.
   - Divide by their personnel.

   Until that is done, the US rotation gives 3 ÷ 5 = 0.6 as an upper figure.

3. **People as a third budget.** In `BestPurchase`, add people to the rate's denominator, as tools/research/force-mix-costs.md proposes: `Cost ÷ moneyLeft + Running ÷ runLeft + Crew ÷ crewLeft`. As people run short, crew-heavy purchases count for more. This is smooth and has no cut-off.

4. **Aircraft.** Count aircrew × 1.25 + 19 for each aircraft. Leave base and training people to the share in step 2.

5. **What this does not fix.** People will not stop a navy buying 128 P-4 boats. 128 × 7 = 896 people, well inside a pool of 4,600. The survival limit in part 2 does that.

## 2. Surplus of old types

### Built and still in service, 1979

"Held in 1979" adds every holding of the type listed in The Military Balance 1979-80, all nations (same source as part 1). The Military Balance lists active forces and some reserves, so it undercounts ships in reserve. "Middle build year" is the middle of the class's build years in model/catalogue.json, or in the source named. Age is 1979 minus that year (worked out).

| Type | Built | Middle build year | Age in 1979 | Held in 1979 | Share still held | Confidence |
|---|---|---|---|---|---|---|
| P-4 torpedo boat | 336 (catalogue) | 1950 | 29 | 97, of which 30 Chinese | 29%; 20% without China | medium |
| P-6 torpedo boat | 421 (catalogue) | 1955 | 24 | 216, of which 70 Chinese | 51%; 35% without China | medium |
| Komar missile boat | 110 (catalogue) | 1962 | 17 | 55, without China's 80 "Komar and Hoku" | 50% | medium |
| MiG-17 and licence copies, without China | 9,882: 10,649 in all, less 767 J-5 (en.wikipedia) | 1955 | 24 | 1,145 | 12% | medium |
| Tu-16 | 1,507 or 1,509 (en.wikipedia) | 1958 | 21 | 913: USSR Long-Range Aviation 445, Naval Air 445, Egypt 23 | 61% | medium |
| Gearing destroyer | 98 (en.wikipedia) | 1946 | 33 | 36, plus US Naval Reserve Force ships the source does not list | 37% or more | medium |
| Fletcher destroyer | 175 (en.wikipedia) | 1943 | 36 | 41 | 23% | medium |
| Allen M. Sumner destroyer | 58, not confirmed by a source; the catalogue counts 33 FRAM II ships | 1944 | 35 | 25 | 43% | low |
| GUPPY submarine conversions | 85 (en.wikipedia, counted from the variant lists) | 1944 | 35 | 30, plus 3 unconverted Balao | 35% | medium |
| P-2 Neptune, Lockheed-built | 1,095: 1,177 less 82 Kawasaki P-2J (en.wikipedia) | 1953 | 26 | 37 named, plus some of Japan's 125 "P-2J, P2V-7, S2F-1" | 3% or more | low |
| Battle destroyer | 26 (en.wikipedia) | 1946 | 33 | 2: Iran 1, Pakistan 1 | 8% | medium |
| Z-class destroyer | 8 (catalogue) | 1944 | 35 | 1: Egypt | 13% | medium |
| A-4 Skyhawk | 2,960 (en.wikipedia), built until 1979 | not useful: built over 25 years | | about 600 named, plus US Navy trainers not counted | 20% or more | low |

Holdings behind the table, as listed in the source:

- **P-4.** Bulgaria 8, Romania 7, Egypt 4, Syria 8, Yemen AR 3, Tanzania 4, Zaire 3, China 30, North Korea 12, Vietnam 6, Cuba 12.
- **P-6.** USSR 15, Algeria 10, Egypt 20, Iraq 10, Yemen PDR 2, Guinea 2, Somalia 4, Tanzania 3, China 70, North Korea 62, Vietnam 6, Cuba 12.
- **Komar.** Algeria 6, Egypt 4, Syria 6, Indonesia 9 (2 in reserve), North Korea 10, Vietnam 2, Cuba 18. The Soviet Navy lists none.
- **MiG-17.** USSR 140 (air defence fighters and trainers), Bulgaria 88, Czechoslovakia 30, East Germany 35, Poland 192 (and some of 378 "MiG-17/-21/-21U"), Romania 70, Albania 30, Algeria 30, Egypt 90, Morocco 12 in storage, Sudan 12, Syria 50, Yemen AR 3, Yemen PDR 37, Afghanistan 80, Angola 15, Ethiopia 17, Guinea 10, Mali 8, Nigeria 3, Somalia 15, Uganda 10, Pakistan 24 trainers, Sri Lanka 4, Vietnam 110, Cuba 30. Left out: China's "About 3,700 MiG-17/F-4/-5", which mixes in other types, and the mixed MiG-15/-17 counts of Congo (10) and North Korea (40).
- **Gearing.** USA 1 active, Greece 5, Spain 5, Turkey 5, Taiwan 10, South Korea 4, Pakistan 2, Argentina 1, Brazil 2, Ecuador 1.
- **Fletcher.** West Germany 4, Greece 6, Spain 5, Turkey 5, Taiwan 4, South Korea 3, Argentina 3, Brazil 5, Chile 2, Mexico 2, Peru 2.
- **Sumner.** Greece 1, Turkey 1, Taiwan 8, South Korea 2, Argentina 3, Brazil 5, Chile 2, Colombia 1, Venezuela 2.
- **GUPPY.** Greece 2, Italy 2, Spain 3, Turkey 10, Taiwan 2, Argentina 2, Brazil 5, Peru 2, Venezuela 2. Unconverted Balao: Greece 1, Spain 1, Chile 1.
- **P-2.** France 10 SP-2H, Netherlands 13, Argentina 10 SP-2H, Chile 4 SP-2E. The US Naval Reserve retired its last Neptunes in 1978; the Netherlands its last seven in March 1982; Japan its P-2J in 1984 (en.wikipedia).

### Survival with age

A Weibull survival curve gives the share of a class still in service at age `a`: `S(a) = exp(−(a ÷ λ)^k)`. `λ` sets the scale and `k` the shape. With `k = 1` the risk of retirement is the same each year. With `k = 3` few retire young and most go near the same age. tools/research/force-mix-costs.md proposes this curve with `k = 3` as a design choice.

The table gives the median life, the age at which half are gone, that each 1979 point implies for three shapes (worked out: `median = a × (ln 2 ÷ ln(1 ÷ S))^(1/k)`).

| Type | Age | Share still held | Median life, k = 1 | k = 1.5 | k = 3 |
|---|---|---|---|---|---|
| P-4 (without China) | 29 | 20% | 12 | 17 | 22 |
| P-4 (with China) | 29 | 29% | 16 | 20 | 24 |
| P-6 (without China) | 24 | 35% | 16 | 18 | 21 |
| P-6 (with China) | 24 | 51% | 25 | 25 | 24 |
| Komar (without China) | 17 | 50% | 17 | 17 | 17 |
| MiG-17 (without China) | 24 | 12% | 8 | 11 | 16 |
| Tu-16 | 21 | 61% | 29 | 26 | 23 |
| Gearing | 33 | 37% | 23 | 26 | 29 |
| Fletcher | 36 | 23% | 17 | 22 | 28 |
| Sumner | 35 | 43% | 29 | 31 | 33 |
| GUPPY | 35 | 35% | 23 | 27 | 31 |
| P-2 (Lockheed, without Japan) | 26 | 3% | 5 | 9 | 15 |

What the points show (worked out, confidence low because each type gives one point):

- **Shape.** Only the Soviet boats give points at different ages: Komar at 17, P-6 at 24, P-4 at 29. A straight-line fit of `ln(−ln S)` against `ln a` gives `k` of about 1.6 without China's boats and about 1.1 with them. So world-wide survival is closer to a steady yearly loss than to a sharp wear-out. Second-hand buyers keep ships long after their first navy retires them, which spreads retirements out.
- **WWII destroyers and submarines.** Median life about 26 to 31 years at `k = 3`, or 23 to 31 at `k = 1.5`. This fits the model's `Tuning.ShipLifeYears` of 30.
- **Soviet small combat craft.** Median life about 17 to 25 years. This fits `Tuning.SmallCraftLifeYears` of 23.
- **Fighters.** MiG-17: median about 11 to 16 years. This fits `Tuning.AircraftLifeYears` of 15.
- **Bombers.** Tu-16: median about 23 to 29 years, well above 15. tools/research/force-mix-costs.md also notes this.
- **Patrol aircraft.** P-2: median about 9 to 15 years, but the count of P-2s held is incomplete.
- **No study of warship survival by age was found.** One Australian analysis says only that warships "are typically in-service for 30–35 years" (James Mugg and Alastair Cooper, ASPI, 13 April 2017).

### Who held the survivors

Worked out from the holdings above. Confidence: medium.

| Type | Largest holder | Its share of the survivors |
|---|---|---|
| Fletcher | Greece, 6 of 41 | 15% |
| Gearing | Taiwan, 10 of 36 | 28% |
| GUPPY and Balao | Turkey, 10 of 33 | 30% |
| Komar (without China) | Cuba, 18 of 55 | 33% |
| P-6 (without China) | North Korea, 62 of 146 | 42% |
| P-4 (without China) | Cuba, 12 of 67 (also North Korea, 12) | 18% |
| MiG-17 (without China) | Poland, 192 of 1,145 | 17% |
| Tu-16 | USSR, 890 of 913 | 97% (the builder) |

Leaving out the builder's own holdings, the largest single holder had 15% to 42% of a type's survivors, median about 28%.

### Second-hand flows per year

| Case | Figure | Source | Confidence |
|---|---|---|---|
| All US ships and craft | "about 3,900 ships and small craft" granted, loaned, leased or sold to 56 countries from the late 1940s to 1976; about 2,600 still held by 49 countries in 1976. 3,900 ÷ about 28 years = about 140 a year (worked out). | 1976 Senate hearing, in tools/research/second-hand-west.md | high |
| Gearing | about 58 to 10 navies, from about 1971 to 1983: about 4 to 5 a year (worked out) | en.wikipedia, counted from its operator list | medium |
| Fletcher | 53 to 14 navies; most loans were in 1957 to 1962, and many loans became sales in 1976 | en.wikipedia, counted from its table; tools/research/second-hand-west.md | medium |
| Balao | 46 to 12 navies: Turkey 17, Spain 5, Brazil 5, Argentina 4, Italy 3, Greece 2, Netherlands 2, Venezuela 2, Chile 2, Peru 2, Canada 1, Taiwan 1 | en.wikipedia | medium |
| A-4 Skyhawk | Indonesia 16 (offered 1978) and 15 more (1982); Malaysia 80 refurbished (bought 1982, delivered 1984–85); New Zealand 10 from Australia (1984). About 121 in 1979 to 1985, about 20 a year (worked out). | en.wikipedia | medium |
| Komar and P-6 | Egypt 8 used Komars (1962–67); Syria 4 used Komars (1963); Cuba 18 used Komars and 16 used P-6 (1962–66); Indonesia 14 used P-6 (1961–62) | SIPRI, in tools/research/second-hand-east.md | high |
| P-2 Neptune | Netherlands 12 to Portugal (1960); Argentina at least 16 from 1958, 8 of them ex-RAF | en.wikipedia | medium |
| MiG-17, Tu-16 | second-hand counts by year not found | | |

### Proposed use in the planner

1. **Survivors, not the number built.** Replace `Item.MostAtStart`:

   `MostAtStart = Built × mean of S(a) over the class's ages at the start`

   - Use `S(a) = exp(−(a ÷ λ)^k)` with `λ = L ÷ Γ(1 + 1/k)`, where `L` is the class's mean life.
   - Take `k = 1.5`, the middle of the boat fit, in place of the design choice of 3.
   - Take `L` by kind. At `k = 1.5` the mean life is about 1.15 times the median. The medians above give: ships about 30, boats about 23, fighters and helicopters about 15, bombers and patrol aircraft about 30 (the Tu-16's median of 26 × 1.15). These match the model's present lives, except that large aircraft need their own life in place of the single `Tuning.AircraftLifeYears`.

   Examples, for a start in 1985, as in tools/research/force-mix-costs.md (worked out):

   - P-4, ages 30 to 41, `L = 23`: 20% of 336, about 66 boats. The 1979 count was 67 without China, six years earlier.
   - MiG-17, ages 27 to 33, `L = 15`: 9% of 8,045, about 725 aircraft.
   - With `k = 3` the same sums give 29 P-4 boats and 39 MiG-17s. The choice of `k` matters most for the oldest classes.

2. **One navy's share of the survivors.** Multiply by the largest holder's share, about 0.28. This is the measured share one navy held, not an invented cap. The limits then come to about 66 × 0.28 = 18 P-4 boats and about 200 MiG-17s. North Korea held 42% of the P-6 boats outside China, so the share could also be drawn at random around 0.28 for each navy.

3. **Monthly buying of old types.** Let out-of-production classes come on the market at a rate from the flows above. Example: each year, a class offers `Survivors × r` units for sale, with `r` from the US figure. The US held about 2,600 transferred ships in 1976 after transferring about 140 a year, so `r` is about 140 ÷ (2,600 + 140) = 5% of survivors a year (worked out, low confidence).

## Gaps, each with a fix

- **Navy spending per sailor.** Not found. Fix: find the navy's share of the defence budget in the UK Statement on the Defence Estimates 1980 or the US DoD Annual Report FY1981, and divide by navy personnel. Both are public.
- **Share of a navy serving in sea-going crews.** Not found. Fix: measure it from the catalogue, as in step 2 of part 1's proposal.
- **Aircrew ratios outside the US.** Not found. Fix: use the US 1.25 for all until a Soviet or European figure is found. Search the CIA reading room for Soviet regiment manning.
- **Survival points.** Each type gives one point, and the Military Balance misses ships in reserve. Fix: add a second point from The Military Balance 1984-85 or 1989-90 for the same types. Two years per type would fix `k` for each kind.
- **China's holdings.** China built its own P-4, P-6, Komar and MiG-17 copies. Its counts cannot be split from the Soviet-built boats. Fix: keep China out of the fits, as above, and count Chinese-built classes, such as the J-5, as their own classes.
- **Built counts.** The catalogue's MiG-17 figure (8,045) counts Soviet production only. The P-6 figure (421) may leave out variants. Fix: note in tools/items.csv which builders each "built" figure covers.

## Sources

- The Military Balance 1979-1980, International Institute for Strategic Studies, 1979. Hobby transcription: http://samlib.ru/t/temezhnikow_e_a/mb1979.shtml.
- Peter Grier, "R&M Is Serious Stuff", Air Force Magazine, November 1989: https://www.airandspaceforces.com/MagazineArchive/Documents/1989/November%201989/1189serious.pdf.
- "Air Force's New Fighter Math Doesn't Add Up for Critics", Air & Space Forces Magazine, 13 November 2025: https://www.airandspaceforces.com/air-force-fighters-force-structure-manning-readiness-issues.
- Congressional Budget Office, early-1980s paper on Navy manpower (doc5070), seen as a search excerpt only: https://webarchive.library.unt.edu/eot2008/20090111204020/http://www.cbo.gov/ftpdocs/50xx/doc5070/doc21a.pdf.
- James Mugg and Alastair Cooper, "RAN warship lifetimes", The Strategist (ASPI), 13 April 2017: https://www.aspistrategist.org.au/ran-warship-lifetimes/.
- en.wikipedia: Mikoyan-Gurevich MiG-17, Tupolev Tu-16, Douglas A-4 Skyhawk, Lockheed P-2 Neptune, Fletcher-class destroyer, Gearing-class destroyer, Battle-class destroyer, Balao-class submarine, Greater Underwater Propulsion Power Program.
- tools/research/crews.md, tools/research/second-hand-east.md, tools/research/second-hand-west.md, tools/research/force-mix-costs.md, tools/catalogue.py.
