# Prices, build times and troop loads for landing ships

Six of the 11 ships have a sourced price. The other five have none: the LSM-1, the three Soviet classes and the Chinese Type 072. Amounts in the proposed rows are in millions, in the currency and year the source gives.

The US prices are shipbuilder prices. They leave out government-furnished equipment, which is the gear the Navy buys itself and hands to the yard, such as weapons and electronics. The true cost to the Navy of each US ship was higher.

## Summary

| Key | Class | Price | Currency | Year | Build months | What the months measure | Troops | Confidence |
|---|---|---|---|---|---|---|---|---|
| usn_lst_newport | Newport LST | 14.8m | USD | 1966 | 40 | contract (15 Jul 1966) to delivery of the first yard ship, Fresno | 431 | medium |
| usn_lpd_austin | Austin LPD | 24m | USD | 1965 | 41 | order to commissioning, lead ship | 900 | medium |
| usn_lha_tarawa | Tarawa LHA | 159m | USD | 1969 | 85 | contract to commissioning, lead ship | 1,703 | medium |
| usn_lka_charleston | Charleston LKA | 19.5m | USD | 1965 | 42 | contract to commissioning, lead ship | 226 | medium |
| usn_lsm_lsm1 | LSM-1 | not found | | | 2 to 3 | keel to commissioning | 54 (unclear) | low |
| rn_lpd_fearless | Fearless LPD | 11.25m | GBP | 1966 | 40 | keel to commissioning, lead ship | 400 (700 overload) | high |
| rn_lsl_roundtable | Round Table LSL | 2.0m | GBP | 1963 | 25 | order to completion, Sir Lancelot | 402 | low |
| wp_bdk_alligator | Project 1171 | not found | | | 30 | keel to service, lead ship | 313 to 440 | medium |
| wp_bdk_ropucha | Project 775 | not found | | | 9 to 18 | keel to service, series ships | 340 with 10 tanks | medium |
| wp_bdk_ivan_rogov | Project 1174 | not found | | | 57 | keel to service, lead ship | 520 with 25 tanks | medium |
| plan_lst_yukan | Type 072 | not found | | | not found | | 200 with 10 tanks | medium |

Confidence applies to the price where there is one. Otherwise it applies to the build time and troop figures.

## Proposed rows

```
usn_lst_newport,14.8,USD,1966,medium,NASSCO shipbuilder price for each of 17 ships under a $250m contract of 15 Jul 1966; excludes government-furnished equipment; the three Philadelphia Navy Yard ships cost $30.0m each (shipbuildinghistory.com LST table; Maritime Reporter 15 Jan 1969)
usn_lpd_austin,24,USD,1965,medium,Lockheed shipbuilder price for FY1965 ships LPD 14 and 15; LPD 10 was $25m (FY1963) and LPD 11-13 $23m (FY1964); excludes government-furnished equipment (shipbuildinghistory.com amphibious ships table)
usn_lha_tarawa,159,USD,1969,medium,Litton contract ceiling price per ship when the contract was cut to five ships on 28 Feb 1973; 1969 prices before escalation; excludes government-furnished equipment; final contract revenue was about $203m a ship (GAO PSAD-80-39 and GAO report of Aug 1978 to Congress)
usn_lka_charleston,19.5,USD,1965,medium,Newport News shipbuilder price for each of the four FY1965 ships ordered 11 Jun 1965; El Paso (FY1966) was $22.0m; excludes government-furnished equipment (shipbuildinghistory.com Newport News yard list)
rn_lpd_fearless,11.25,GBP,1966,high,estimated building cost of HMS Fearless; unit cost excluding aircraft and first outfits; Intrepid £10.3m (Defence Estimates 1966-67 table 3); Hansard 28 Jul 1981 gives £10.6m
rn_lsl_roundtable,2.0,GBP,1963,low,cost of each of two further ships when tenders were invited in March 1963; first ship Sir Lancelot expected to cost about £1m when ordered in Dec 1961 (historicalrfa.uk quoting contemporary announcements)
```

Not found: usn_lsm_lsm1, wp_bdk_alligator, wp_bdk_ropucha, wp_bdk_ivan_rogov, plan_lst_yukan.

## US Navy ships

### usn_lst_newport: Newport-class tank landing ship

**Price.** National Steel and Shipbuilding (NASSCO) built 17 of the 20 ships for $14.8m each. The Philadelphia Naval Shipyard built the first three for $30.0m each.

- shipbuildinghistory.com, "Landing Ships, Tank" part 4, column "$mm": LST 1182 Fresno to LST 1198 Bristol County "14.8"; Newport, Manitowoc and Sumter "30.0". https://navalmarinearchive.com/sbh/smallships/lstpart4.html
- Maritime Reporter, 15 January 1969: "The Peoria is the second in a series of 17 new tank landing ships started under a $250-million Navy contract with Nassco." $250m divided by 17 is $14.7m. https://maritimereporter.com/issues/19690115/national-steel-launches-second-lst-lays-keel-for-another-in-17-ship-program
- GAO decision B-159469, 22 March 1967: the NASSCO contract was "awarded on July 15, 1966". https://www.gao.gov/products/b-159469,b-160265
- The table gives no note on what "$mm" covers. Treat it as the shipbuilder's contract price, without government-furnished equipment. Confidence: medium.

**Second-hand price.** Australia bought two ships, ex-Saginaw and ex-Fairfax County, in 1994. Wikipedia: "procured for the combined price of A$61 million (US$40 million)". That is A$30.5m each. It cites Spurling, "The Era of Forward Defence", in Stevens (ed.), *The Royal Australian Navy* (OUP 2001), p. 275. https://en.wikipedia.org/wiki/Kanimbla-class_landing_platform_amphibious

**Build time.**

- NASSCO ships: contract 15 July 1966 to delivery of Fresno on 22 November 1969 is 40 months (shipbuildinghistory.com).
- Newport herself: keel 1 November 1966 to commissioning 7 June 1969 is 31 months (Wikipedia class table).

**Troops and load.** Wikipedia: "could carry up to 431 troops", with "capacity for 500 long tons (508 t) of vehicles, 19,000 ft2 (1,800 m2) of cargo area". FAS: "lift capacity includes 29 tanks". https://en.wikipedia.org/wiki/Newport-class_tank_landing_ship and https://man.fas.org/dod-101/sys/ship/lst-1179.htm. Confidence: medium.

### usn_lpd_austin: Austin-class amphibious transport dock

**Price.** Lockheed built seven of the 11 ships. Its prices were $23m to $25m a ship. The table gives no price for the three New York Navy Yard ships or the two Ingalls ships.

- shipbuildinghistory.com, amphibious warfare ships table, column "$mm": LPD 10 Juneau "25" (FY63); LPD 11 Coronado, 12 Shreveport and 13 Nashville "23" (FY64); LPD 14 Trenton and 15 Ponce "24" (FY65). https://navalmarinearchive.com/sbh/navalships/amphibs.html
- Lockheed's LPDs were delivered two to four years late. The yard later claimed extra money, so these are the prices agreed at the start, not what the Navy finally paid. Confidence: medium.
- The US Navy fact file gives "Unit Cost: $235-419 million." It does not say which year's dollars it uses. It is far above the 1960s contract prices, so it is likely in much later dollars. It is not used in the row. (US Navy fact file, Amphibious Transport Dock, archived 30 May 2012.)

**Build time.** Austin was ordered 21 September 1961, laid down 4 February 1963 and commissioned 6 February 1965 (FAS; shipbuildinghistory.com). That is 41 months from order and 24 months from keel. Later Lockheed ships took longer: Trenton was ordered 17 May 1965 and commissioned 12 February 1971, 69 months.

**Troops and load.** Navy fact file: "Ship's Company: 420 (24 officers, 396 enlisted), Marine Detachment: 900." FAS: "over 800 combat troops" and "2,000 tons of supplies and equipment". https://man.fas.org/dod-101/sys/ship/lpd-4.htm. Confidence: medium.

### usn_lha_tarawa: Tarawa-class amphibious assault ship

**Price.** Litton's Ingalls yard built all five ships under one fixed-price contract. GAO gives the price per ship at three dates.

- GAO report to Congress on the Secretary of the Navy's proposal to use Public Law 85-804 to modify the LHA and DD-963 contracts (August 1978): "The original LHA contract ceiling price for nine ships was about $1.2 billion - or $133 million per ship. The contract was subsequently reset by the contracting officer on February 28, 1973, and called for the delivery of only five ships at a ceiling price of about $795 million - or $159 million per ship. The ceiling price as of May 1, 1978, was about $852 million - or $170 million per ship." https://www.gao.gov/assets/106934.pdf
- GAO PSAD-80-39 (status as of 29 July 1979): the LHA contract "N00024-69-C-0283" was "awarded in 1969". Its table gives LHA estimated revenue of $1,014m for five ships: ceiling price $844m, escalation $162m and contract changes $8m. Estimated cost to Litton was $1,500m. https://gao.gov/assets/psad-80-39.pdf
- So the ceiling of $159m a ship is in 1969 prices, before escalation. With escalation and changes, Litton's revenue was about $203m a ship. Litton's cost was about $300m a ship, and the Navy paid part of the loss under Public Law 85-804.
- shipbuildinghistory.com gives "113" ($mm) for each ship, which is probably the target price rather than the ceiling. https://navalmarinearchive.com/sbh/shipyards/large/ingalls.html
- All these figures are shipbuilder prices. They exclude government-furnished equipment. Confidence: medium.

**Build time.** Tarawa: contract award 1 May 1969, keel 15 November 1971, commissioning 29 May 1976 (shipbuildinghistory.com Ingalls list; Wikipedia). That is 85 months from contract and 54 months from keel.

**Troops and load.** Wikipedia: "Onboard accommodation is provided for up to 1,703 marines." Vehicle space is "33,730 cubic feet (955 m3)" and stores space "116,900 cubic feet (3,310 m3)". https://en.wikipedia.org/wiki/Tarawa-class_amphibious_assault_ship. Confidence: medium.

### usn_lka_charleston: Charleston-class amphibious cargo ship

**Price.** Newport News built all five ships.

- shipbuildinghistory.com, Newport News yard list, column "Price ($mm)": Charleston, Durham, Mobile and St. Louis "19.5", contract award "11-Jun-65"; El Paso "22.0", contract award "22-Aug-66". https://navalmarinearchive.com/sbh/shipyards/large/newportnews.html
- Shipbuilder price, without government-furnished equipment. Confidence: medium.

**Build time.** Charleston: contract 11 June 1965, keel 5 December 1966, commissioning 14 December 1968 (shipscribe.com; shipbuildinghistory.com). That is 42 months from contract and 24 months from keel.

**Troops and load.** shipscribe.com: "31 officers and 362 enlisted plus 15/211 troops". That is 226 troops. https://shipscribe.com/usnaux2/AKA/AKA113.html. FAS gives deadweight of 8,373 tons, which includes cargo, fuel and stores. No cargo figure on its own was found. Confidence: medium.

### usn_lsm_lsm1: LSM-1-class medium landing ship

**Price.** Not found. The War Production Board history of landing craft gives only program totals, such as "a program of $750,000,000 worth of Landing Craft". It gives no price per ship. Later sales and transfers to Greece, South Korea, Taiwan and others found no price either.

**Build time.** Wikipedia ship articles give two to three months from keel to commissioning. LSM-135 was laid down 13 March 1944 and commissioned 31 May 1944. LSM-149 was laid down 4 May 1944 and commissioned 8 July 1944. Confidence: medium.

**Troops and load.** Wikipedia: "5 × medium tanks or 3 × heavy tanks (150 tons max. payload, beaching)" or "6 × LVTs or 9 × DUKWs". The infobox gives 54 troops, but the same article gives the crew as "4 officers, 54 enlisted", so the troop figure is unclear. https://en.wikipedia.org/wiki/Landing_Ship_Medium. Confidence: low for troops, medium for tanks.

## Royal Navy ships

### rn_lpd_fearless: Fearless-class assault ship

**Price.**

- Wikipedia class table, column "Estimated building cost": Fearless "£11,250,000", Intrepid "£10,300,000". It cites *Defence Estimates 1966–67*, table 3, pages 72 and 75. Its footnote says: "Unit cost, i.e. excluding cost of certain items (e.g. aircraft, First Outfits)." First outfits are the first stock of stores and spares. https://en.wikipedia.org/wiki/Fearless-class_landing_platform_dock
- Hansard, HC Deb 28 July 1981, vol 9, c449W: "HMS "Fearless" originally cost £10.6 million." https://api.parliament.uk/historic-hansard/written-answers/1981/jul/28/hms-fearless
- The two official figures are within 6% of each other. Confidence: high.

**Build time.** Fearless: keel 25 July 1962, commissioning 25 November 1965, which is 40 months. Intrepid: keel 19 December 1962, commissioning 11 March 1967, which is 51 months (Wikipedia). No order date was found.

**Troops and load.** Wikipedia: "accommodation for up to 400 troops", which could rise to 700 if no vehicles were carried. The infobox gives "15 tanks" and "27 vehicles". Confidence: medium.

### rn_lsl_roundtable: Round Table-class landing ship logistics

**Price.**

- historicalrfa.uk, RFA Sir Lancelot, quoting the December 1961 announcement: "A 6000t ocean-going twin screw military supply vessel has been ordered by the MOT ... which is expected to cost about £1million."
- The same page, March 1963: "tenders were to be invited for a further two vessels at a cost of £2 million each". https://historicalrfa.uk/rfa-sir-lancelot/
- Both are figures given before building, not final costs. The page does not name the original documents. No Hansard or Navy Estimates figure was found. Confidence: low.

**Build time.** Sir Lancelot was ordered in December 1961, laid down in March 1962 and completed on 16 January 1964. That is 25 months from order and 22 months from keel (Wikipedia; historicalrfa.uk). Later ships took longer: Sir Galahad was laid down 22 February 1965 and commissioned 17 December 1966, 22 months.

**Troops and load.** Wikipedia infobox: "402" troops. Tank deck: "12 Challenger tanks, 31 large vehicles, 56 Land Rovers or 26 cargo containers". The Challenger wording reflects later service. https://en.wikipedia.org/wiki/Round_Table-class_landing_ship_logistics. Confidence: medium.

## Soviet ships

No build cost in roubles or złoty, and no export price, was found for any Soviet landing ship. Russian Wikipedia gives no cost for Projects 1171, 775 or 1174. The CIA reading room has a paper on how the CIA estimated Soviet ship costs, but no figures for these classes. GlobalMilitary.net gives $688m for an Ivan Rogov but no source or year, so it is not used.

### wp_bdk_alligator: Project 1171 Alligator

**Price.** Not found.

**Build time.** Lead ship BDK-10 was laid down 5 February 1964 and entered service 18 August 1966, which is 30 months. BDK-62 took 17 months, from 5 August 1966 to 29 December 1967. (ru.wikipedia, Большие десантные корабли проекта 1171.)

**Troops and load.** ru.wikipedia: "до 20 основных боевых танков, или 45 БТРов, или 50 грузовых автомобилей" (up to 20 main battle tanks, or 45 armoured personnel carriers, or 50 trucks), "300—400 человек десанта" (300 to 400 troops) and "до 1000 тонн различных грузов" (up to 1,000 tonnes of cargo). Its table gives 313 troops for versions I and II and 440 for versions III and IV. https://ru.wikipedia.org/wiki/Большие_десантные_корабли_проекта_1171. Confidence: medium.

### wp_bdk_ropucha: Project 775 Ropucha

**Price.** Not found, including the 1979 transfer of BDK-119 to Yemen. ru.wikipedia says only: "Один корабль в 1979 году был передан Йемену" (one ship was handed to Yemen in 1979).

**Build time.** The Gdańsk yard built these ships fast. russianships.info gives:

- SDK-91: laid down 18.09.1975, in service 30.06.1976, 9 months.
- SDK-200: laid down 17.03.1977, in service 17.12.1977, 9 months.
- BDK-101: laid down 1.07.1980, in service 19.12.1981, 17 months.
- BDK-45: laid down 10.12.1983, in service 5.03.1985, 15 months.

https://russianships.info/eng/warships/project_775.htm. Confidence: medium.

**Troops and load.** ru.wikipedia: "10 средних танков и 340 чел" (10 medium tanks and 340 troops), or "13 средних (основных) танков", or "20 грузовых автомобилей", with cargo "до 480 тонн". The same article also says 150 troops "при всех вариантах загрузки" (with every load), so the figures conflict. The Black Sea Fleet site gives "10 main battle tanks and 340 troops or 12 PT-76 light tanks and 150 troops" and "500 tons of cargo". https://kchf.ru/eng/ship/amphibious/yamal.htm. Confidence: medium.

### wp_bdk_ivan_rogov: Project 1174 Ivan Rogov

**Price.** Not found.

**Build time.** Ivan Rogov was laid down in September 1973 and entered service 15 June 1978, 57 months. Aleksandr Nikolaev took 81 months, from March 1976 to 30 December 1982. (ru.wikipedia, Большие десантные корабли проекта 1174.)

**Troops and load.** English Wikipedia: "A typical load is one battalion of 520 marines and 25 tanks." "Up to 53 tanks or 80 armoured personnel carriers may be carried if the well deck is used for ground vehicle parking." ru.wikipedia: "50 танков ПТ-76, либо 80 БТР и БМП, либо до 120 машин" (50 PT-76 tanks, or 80 armoured vehicles, or up to 120 vehicles). Confidence: medium.

## Chinese ship

### plan_lst_yukan: Type 072 Yukan

**Price.** Not found in English or Chinese sources.

**Build time.** Not found. No keel or order date was found. English Wikipedia says the lead ship Yuntaishan was launched in 1979 and that ships entered service from about 1980 to 1995. It cites Saunders (2015) and Wertheim (2013).

**Troops and load.** English Wikipedia, citing Saunders, *Jane's Fighting Ships 2015–16*, p. 155: 200 troops and 10 tanks. The bow ramp takes a "50-ton load" and the stern ramp a "20-ton load". https://en.wikipedia.org/wiki/Type_072_landing_ship. Confidence: medium.
