# Naval logistics, 1960–1990

This file gives sourced figures on range at sea, refuelling, missile reloads, dry docks, repair times, munition stocks and basing rights. Every figure has a source. Where no source was found, the entry says "not found".

Some figures are worked out from two sourced numbers, such as fuel carried divided by days of steaming. These are marked "worked out" and show the sum.

Confidence means:

- **High.** An official history, a primary document or two independent references agree.
- **Medium.** One good reference work, or sources that differ a little.
- **Low.** One secondary source, a hobby site, a search-result summary, or a figure worked out from loose inputs.

Navypedia was down (HTTP 500 on every page) when this file was written. The ship figures below come mostly from English and Russian Wikipedia. A navypedia check would raise or lower several confidences.

"nm" means nautical miles. "kt" means knots.

## Summary tables

### What the game's ship files hold

The game's vessel files (`Sea Power_Data/StreamingAssets/original/vessels/*.ini`) have no keys for fuel, range or endurance. No ship in items.csv has one. The keys that bear on logistics are:

- `MaxForwardVelocity` in `[Physics]`: top speed in knots.
- `Displacement` in `[Physics]`: tons.
- `Type` in `[MainPowerSystem]`: Diesel, GasTurbine or Steam.
- `[BatterySystem]` on diesel submarines: `Capacity`, `DischargeRate` and `RechargeRate`. The file comments say `Capacity` is the battery range in metres at top submerged speed, for example "Range 15.3 miles at top underwater speed (16 knots)".
- `AssociatedMagazine` on weapon systems, which names the magazine that reloads a launcher. Six files elsewhere in the game (Kynda, Kiev) also have `CampaignMagazine`. One Knox file has `ReloadTime=450`, commented as Harpoon warm-up time. Fourteen ships have `ReloadsLowerDeck`, including Kara, Krivak I and Ticonderoga.

| Key | Displacement (t) | Top speed (kt) | Power | Battery: Capacity, DischargeRate, RechargeRate |
|---|---|---|---|---|
| wp_ptg_komar | 81 | 38 | Diesel | |
| wp_ptg_osa2 | 235 | 42 | Diesel | |
| ir_ptg_combattante_II | 275 | 36 | Diesel | |
| fgs_ptg_tiger | 265 | 36 | Diesel | |
| ins_ptg_saar_4 | 450 | 40 | Diesel | |
| plan_ptg_type_021 | 205 | 39 | Diesel | |
| wp_ss_foxtrot | 2475 | 16 | Diesel | 15300, 1.75, 1.0 |
| plan_ss_romeo | 1730 | 13 | Diesel | 15000, 1.75, 1.0 |
| fr_ss_daphne | 1038 | 16 | Diesel | 23000, 1.4, 1.0 |
| rn_ss_oberon | 2410 | 17 | Diesel | 15000, 1.475, 1.0 |
| fgs_ss_type_209-1200 | 1285 | 21.5 | Diesel | 23500, 1.46, 1.2 |
| wp_ss_kilo | 3040 | 18 | Diesel | 20500, 1.475, 1.2 |
| usn_msc_adjutant | 400 | 14 | Diesel | |
| usn_mso_aggressive | 850 | 14 | Diesel | |
| wp_msc_T43 | 590 | 21 | Diesel | |
| plan_ff_jianghu1 | 1702 | 26 | Diesel | |
| wp_skr_petya2 | 1110 | 29 | GasTurbine | |
| rn_ff_leander | 2450 | 28 | Steam | |
| rn_ff_amazon | 3250 | 37 | GasTurbine | |
| usn_ff_knox_84 | 4130 | 27 | Steam | |
| wp_skr_krivak1 | 3190 | 32 | GasTurbine | |
| usn_ffg_oliver_hazard_perry | 4100 | 29 | GasTurbine | |
| wp_bpk_kashin | 4300 | 34 | GasTurbine | |
| plan_dd_luda1 | 3670 | 38 | Steam | |
| rn_ddg_sheffield | 4250 | 30 | GasTurbine | |
| usn_dd_spruance | 8040 | 32 | GasTurbine | |
| usn_ddg_kidd | 9630 | 32 | GasTurbine | |
| wp_rkr_kresta1 | 7170 | 34 | Steam | |
| wp_bpk_kara | 8530 | 32 | GasTurbine | |
| usn_cg_ticonderoga | 9600 | 32 | GasTurbine | |

### Range and endurance by game class

"Days steaming" is range divided by speed, worked out, and shows how long the fuel lasts at that speed. "Endurance" is the stated limit from food and stores.

| Key | Class | Range | Days steaming (worked out) | Endurance | Source | Confidence |
|---|---|---|---|---|---|---|
| wp_ptg_komar | Komar (Project 183R) | 885 nm at 11.8 kt; 450 nm at 27.5 kt. en.wikipedia: 600 nm at 32 kt | 3.1 at 11.8 kt | 5 days | ru.wikipedia, en.wikipedia | medium |
| wp_ptg_osa2 | Osa (Project 205, all subtypes) | 1,800 nm at 14 kt; 800 nm at 30 kt; 500 nm at 35 kt | 5.4 at 14 kt | 5 days | en.wikipedia, ru.wikipedia agree | medium |
| ir_ptg_combattante_II | La Combattante IIa | 1,600 nm at 15 kt; 570 nm at 30 kt | 4.4 at 15 kt | not found | en.wikipedia | low |
| fgs_ptg_tiger | Tiger (Type 148) | 1,600 nm at 15 kt; 570 nm at 36 kt | 4.4 at 15 kt | not found | en.wikipedia | medium |
| ins_ptg_saar_4 | Sa'ar 4 (Reshef) | 4,000 nm at 17.5 kt; 1,650 nm at 30 kt | 9.5 at 17.5 kt | not found | en.wikipedia | medium |
| plan_ptg_type_021 | Type 021 (Huangfeng) | 800 nm at 30 kt (also given as 350 nm) | 1.1 at 30 kt | not found | en.wikipedia | low |
| wp_ss_foxtrot | Foxtrot (Project 641) | 20,000 nm at 8 kt surfaced; 11,000 nm snorkelling; 380 nm at 2 kt submerged | 104 at 8 kt | 90 days | en.wikipedia, ru.wikipedia | medium |
| plan_ss_romeo | Romeo (Project 633) | 9,000 statute miles (7,821 nm) at 9 kt | 36 at 9 kt | 60 days | en.wikipedia, ru.wikipedia | medium |
| fr_ss_daphne | Daphné | 4,300 nm at 7.5 kt snorkelling | 24 at 7.5 kt | 30 days | en.wikipedia | medium |
| rn_ss_oberon | Oberon | 10,350 nm at surface cruising speed (speed not given) | not worked out | not found | en.wikipedia | medium |
| fgs_ss_type_209-1200 | Type 209 (all variants) | 11,000 nm at 10 kt surfaced; 8,000 nm at 10 kt snorkelling; 400 nm at 4 kt submerged | 33 at 10 kt snorkelling | "variant-dependent"; not found | en.wikipedia | medium |
| wp_ss_kilo | Kilo (Project 877) | 6,000–7,500 nm at 7 kt snorkelling (ru.wikipedia: 6,500); 400 nm at 3 kt submerged | 39 at 7 kt (6,500 nm) | 45 days | en.wikipedia, ru.wikipedia agree | medium |
| usn_msc_adjutant | Adjutant | not found | | not found | | |
| usn_mso_aggressive | Aggressive | not found | | not found | | |
| wp_msc_T43 | T-43 (Project 254) | 3,800 nm at 10 kt (en.wikipedia: 3,000 nm) | 16 at 10 kt (3,800 nm) | 7 days | ru.wikipedia, en.wikipedia | medium |
| plan_ff_jianghu1 | Jianghu I (Type 053H) | 4,000 nm for the whole Type 053 family; speed not stated | | not found | en.wikipedia | low |
| wp_skr_petya2 | Petya (Project 159) | 2,000 nm at 14 kt (ru); 4,870 nm at 10 kt and 450 nm at 30 kt (en) | 6.0 at 14 kt | 10 days | ru.wikipedia, en.wikipedia | medium |
| rn_ff_leander | Leander | 4,000 nm at 15 kt | 11.1 at 15 kt | not found | en.wikipedia; navypedia via search summary | medium |
| rn_ff_amazon | Amazon (Type 21) | 4,000 nm at 17 kt; 1,200 nm at 30 kt | 9.8 at 17 kt | not found | en.wikipedia | medium |
| usn_ff_knox_84 | Knox | 4,500 nm at 20 kt | 9.4 at 20 kt | not found | en.wikipedia | medium |
| wp_skr_krivak1 | Krivak I (Project 1135) | 3,950 nm at 14 kt (ru); 4,995 nm at 14 kt (en, whole class) | 11.8 at 14 kt (3,950 nm) | 30 days | ru.wikipedia, en.wikipedia | medium |
| usn_ffg_oliver_hazard_perry | Oliver Hazard Perry | 4,500 nm at 20 kt (en); 4,200 nm at 20 kt and 5,000 nm at 18 kt (navysite.de) | 8.8 at 20 kt (4,200 nm) | not found | en.wikipedia, navysite.de | medium |
| wp_bpk_kashin | Kashin (Project 61) | 3,500 nm at 18 kt; 1,520 nm at 33 kt | 8.1 at 18 kt | 10 days (food); 30 days for the 61MP refit | en.wikipedia, ru.wikipedia agree | medium |
| plan_dd_luda1 | Luda (Type 051) | "2,970 miles"; speed and unit not stated | | not found | en.wikipedia | low |
| rn_ddg_sheffield | Sheffield (Type 42) | 4,200 nm at 13.8 kt on one Tyne engine; navypedia (search summary) 4,500 nm at 18 kt | 12.7 at 13.8 kt | not found | en.wikipedia | medium |
| usn_dd_spruance | Spruance | 6,000 nm at 20 kt | 12.5 at 20 kt | not found | en.wikipedia | medium |
| usn_ddg_kidd | Kidd | 6,000 nm at 20 kt; 3,300 nm at 30 kt | 12.5 at 20 kt | not found | en.wikipedia | medium |
| wp_rkr_kresta1 | Kresta I (Project 1134) | 5,000 nm at 18 kt (ru); 10,500 nm at 14 kt (en); 1,676–2,400 nm at full speed (ru) | 11.6 at 18 kt | not found | ru.wikipedia, en.wikipedia | medium |
| wp_bpk_kara | Kara (Project 1134B) | 7,100–7,890 nm at 18 kt (ru); 9,000 nm, speed not stated (en) | 16.4 at 18 kt (7,100 nm) | 30 days ("by water and fuel stocks") | ru.wikipedia | medium |
| usn_cg_ticonderoga | Ticonderoga | 6,000 nm at 20 kt; 3,300 nm at 30 kt | 12.5 at 20 kt | not found | en.wikipedia | medium |

Days steaming sums: Komar 885 ÷ 11.8 = 75 hours. Osa 1,800 ÷ 14 = 129 hours. Tiger and Combattante 1,600 ÷ 15 = 107 hours. Sa'ar 4 4,000 ÷ 17.5 = 229 hours. Type 021 800 ÷ 30 = 27 hours. Foxtrot 20,000 ÷ 8 = 2,500 hours. Romeo 7,821 ÷ 9 = 869 hours. Daphné 4,300 ÷ 7.5 = 573 hours. Type 209 8,000 ÷ 10 = 800 hours. Kilo 6,500 ÷ 7 = 929 hours. T-43 3,800 ÷ 10 = 380 hours. Petya 2,000 ÷ 14 = 143 hours. Leander 4,000 ÷ 15 = 267 hours. Amazon 4,000 ÷ 17 = 235 hours. Knox 4,500 ÷ 20 = 225 hours. Krivak 3,950 ÷ 14 = 282 hours. Perry 4,200 ÷ 20 = 210 hours. Kashin 3,500 ÷ 18 = 194 hours. Type 42 4,200 ÷ 13.8 = 304 hours. Spruance, Kidd and Ticonderoga 6,000 ÷ 20 = 300 hours. Kresta I 5,000 ÷ 18 = 278 hours. Kara 7,100 ÷ 18 = 394 hours. Each divided by 24 for days.

Published ranges usually keep a fuel reserve back. The real time before a ship must refuel is shorter.

### Fuel use per day

No source gives fuel burned per day directly. These rates divide fuel carried by days steaming. They are all worked out and probably a little low, because published ranges keep a reserve.

| Class | Fuel carried | Range used | Fuel a day (worked out) | Confidence |
|---|---|---|---|---|
| Oliver Hazard Perry | 587 t (plus 64 t aviation fuel) | 4,200 nm at 20 kt (8.75 days) | 67 t at 20 kt | low |
| Oliver Hazard Perry | 587 t | 5,000 nm at 18 kt (11.6 days) | 51 t at 18 kt | low |
| Spruance | 1,534 t (plus 72 t aviation fuel) | 6,000 nm at 20 kt (12.5 days) | 123 t at 20 kt | low |
| Leander | 460 t | 4,000 nm at 15 kt (11.1 days) | 41 t at 15 kt | low |
| Kashin | 940 t | 3,500 nm at 18 kt (8.1 days) | 116 t at 18 kt | low |
| Kashin | 940 t | 1,520 nm at 33 kt (1.92 days) | 490 t at 33 kt | low |
| Kresta I | 1,690 t | 5,000 nm at 18 kt (11.6 days) | 146 t at 18 kt | low |
| Full-speed burn for a Western frigate or destroyer | not found | | | |

Sums: Perry 587 ÷ 8.75 = 67 and 587 ÷ 11.6 = 51. Spruance 1,534 ÷ 12.5 = 123. Leander 460 ÷ 11.1 = 41. Kashin 940 ÷ 8.1 = 116 and 940 ÷ 1.92 = 490. Kresta I 1,690 ÷ 11.6 = 146.

The Kashin pair is the only full-speed figure. At 33 kt it burns about 4 times as much a day as at 18 kt.

### Refuelling in wartime

| Case | Figure | Confidence |
|---|---|---|
| RN, Falklands 1982: days between refuels | not found | |
| RN, Falklands: fuel-level rule (for example never below 50%) | not found | |
| RN, Falklands: tanker pumping rate | 600 long tons an hour into a warship alongside | medium |
| RN, Falklands: one fleet tanker | refuels 3 ships at once, one of them astern | medium |
| RN, Falklands: fuel carried by RFA ships | 400,000 long tons | medium |
| USN, Vietnam: carriers on Yankee Station | each carrier resupplied every 3rd day by its own fast combat support ship | medium |
| USN, Vietnam, early in the war | a 5-day resupply cycle | medium |
| USN, Vietnam: one oiler's round trip after 1966 | 3,300 miles, about 21 days | medium |
| USN, Vietnam: one oiler's workload | Ponchatoula: 484 replenishments to 503 ships in 8 months, about 2 a day (worked out) | medium |
| USN, Vietnam: gunline destroyer interval | not found | |
| USN, Gulf 1987–88: escort refuelling interval | not found | |

### Replenishment ships: prices and build times

| Ship | Price | Build time | Confidence |
|---|---|---|---|
| Rover class (RFA small fleet tanker) | £3m (Green Rover) to £7.7m (Gold Rover), year of prices not given | Green Rover: 19 months from order (Jan 1968 to Aug 1969). Gold Rover: 28 months (Nov 1971 to Mar 1974). Worked out. | low for price, medium for time |
| Ol class (RFA large fleet tanker) | not found | Olwen: 24 months from keel (Jul 1963 to Jul 1965) | medium |
| Fort Grange (RFA stores ship) | not found | ordered 1971; keel 9 Nov 1973; in service 6 Apr 1978: 53 months from keel, about 75 from order (worked out) | medium |
| Wichita (USN replenishment oiler) | not found | contract 2 Jun 1965; keel 16 Jun 1966; in service 1969: about 4 years from contract | medium |
| Cimarron (USN oiler) | $153m for 2 ships (Aug 1976), so $76.5m each (worked out); third ship option $63m (Jan 1977). Cimarron's total cost $136.7m | Cimarron: keel 18 May 1978, in service 10 Jan 1981: 32 months from keel, about 53 from contract (worked out) | high for the contract, low for the total cost |
| Boris Chilikin (Soviet oiler) | not found | 6 built 1970–1978; time each not found | medium |
| Fuqing (Chinese Type 905) | not found | first in service about 1980 | medium |

### Missile reloads at sea

"Magazine" means the ship reloads the launcher from its own stock. "Restock at sea" means a supply ship passes new missiles across while both ships are under way.

| System | Game ships | Reload | Time | Confidence |
|---|---|---|---|---|
| SS-N-2 Styx, HY-1, HY-2 | Komar, Osa II, Type 021, Luda, Jianghu I | no reloads carried; how and where boats reloaded not found | not found | low |
| SS-N-3B Shaddock | Kresta I | no reloads carried | | low |
| SS-N-14 Silex | Krivak I, Kara | no reloads mentioned; how boxes were reloaded not found | not found | low |
| SA-N-1 Goa | Kashin, Kresta I | magazine: two drums of 8 under each launcher | not found | medium |
| SA-N-3 Goblet | Kara | magazine below deck | not found | medium |
| SA-N-4 Gecko | Krivak I, Kara | magazine: 4 drums of 5 under a pop-up launcher | 16–21 seconds to reload the twin arm | medium |
| Standard SM-1 on Mk 13 | Oliver Hazard Perry | magazine of 40; restock at sea possible with extra handling gear | 1 Standard every 8 seconds; 1 Harpoon every 22 seconds; restock time not found | high for the rate, medium for restock |
| Standard on Mk 26 | Kidd, early Ticonderoga | magazine; built-in strikedown gear allows restock at sea | 2 missiles every 9 seconds; restock time not found | high |
| Standard on Mk 41 VLS | Ticonderoga from CG-52 (1986) | each launcher had a folding crane for reloading under way; the crane was judged impractical and too weak for Tomahawk; ships reloaded in port | not found | high |
| Tomahawk armoured box launcher | Spruance | harbour only | not found | medium |
| ASROC (Mk 16 on Knox, Mk 112 on Spruance) | Knox, Spruance | magazine: up to 16 reloads on Knox; 16 on Spruance | not found | medium |
| Harpoon canisters | Knox, Spruance, Perry (Perry fires Harpoon from Mk 13), Kidd, Ticonderoga | not found | not found | |
| Exocet MM38 canisters | Amazon, Leander (Exocet ships), Tiger, Combattante II | not found | not found | |
| Gabriel | Sa'ar 4 | not found | not found | |
| Sea Dart | Sheffield | magazine below the waterline; restocked at sea from RFA Fort Austin in 1982 (Coventry took 7 on 17 April) | not found | medium |
| Sea Wolf | not on a game ship in items.csv (Type 22, Batch 3 Leander) | six-round launcher reloaded by hand | not found | medium |
| Seacat | Leander, Amazon | reloaded by hand by trolley from the magazine | about 10 minutes for 4 rounds (one former crew member, on a game forum) | high for "by hand", low for the time |

### Battle-damage repair times

| Ship | Damage | Time out of service | Confidence |
|---|---|---|---|
| HMS Plymouth, 1982 | 4–5 unexploded bombs, 8 June | back on bombardment duty 14 June, about 6 days; full repair at Rosyth later | medium |
| HMS Glamorgan, 1982 | land-launched Exocet, 12 June | "out of action for 36 hours" (one source); left for home 21 June | low |
| HMS Argonaut, 1982 | 2 unexploded bombs, 21 May | "a number of days"; then sailed home | medium |
| HMS Antrim and Glasgow, 1982 | one unexploded bomb each | "some days" | medium |
| USS Stark, 1987 | 2 Exocets, 17 May 1987 | about 15 months to sea trials (17 May 1987 to 29 Aug 1988, worked out); about 10 of them in the yard | high |
| USS Samuel B. Roberts, 1988 | mine, 14 April 1988 | about 18 months (to 16 October 1989, worked out) | high |
| IRIS Sabalan, 1988 | laser-guided bomb, 18 April 1988 | about 3 years (refit 1988–1991); another source says 2 years in dock | medium |
| Stena Seaspread, 1982 | repair ship | repaired battle damage on 11 warships; routine work on 24 more ships | medium |

### Dry docks in small navies, about 1980

| Navy | Docks able to take a frigate or destroyer | Confidence |
|---|---|---|
| Argentina | 2 dry docks at Puerto Belgrano (each over 222 m); 1 floating dock at Río Santiago (160 m by 26 m, date not found); 1 ship lift at Tandanor (184 m by 32.9 m, 15,000 t) from 1979. So 3, perhaps 4 (worked out) | medium |
| Iran | not found | |
| Israel | not found | |
| Egypt | Alexandria shipyard: a graving dock of 85,000 dwt from 1965, and one of 158.5 m by 18.9 m (date not found). Naval docks not found | low |
| Pakistan | Karachi Shipyard: 2 dry docks of 26,000 dwt (1956) and 18,000 dwt (1970). Navy dockyard: 4 floating docks of 2,000–4,000 t and 1 graving dock up to 3,800 t, dates not found | low |

### Munitions running short

| Case | Figure | Confidence |
|---|---|---|
| Argentina, AM39 Exocet, 1982 | 5 held; all 5 fired by 30 May. France stopped further deliveries during the war | high |
| Argentina, MM38 Exocet, 1982 | 2 taken off the destroyer Seguí for a land launcher; one hit Glamorgan. Total stock not found | medium |
| Britain, Sea Dart, 1982 | at least 26 fired; stock left not found | medium |
| Britain, Sea Wolf, 1982 | 8 fired; stock not found | medium |
| Britain, AIM-9L, 1982 | asked the US for 300; got 100, flown to Ascension the same night as approval | high |
| Britain, artillery ammunition on land, 1982 | about 7 weeks left on 14 June; on 28 May the brigade area had 83 rounds of 105 mm | high |
| Israel, 1973 | emergency stores "almost finished"; US airlift of about 22,325 t by air and 33,210 t by sea | high for the airlift, medium for the shortage |
| Iran, 1980–88 | spare-parts shortage worst in the navy; Standard stocks not found | medium |
| Iraq, 1979–88 | 352 AM39 Exocets delivered (SIPRI) | medium |

### Basing rights

| Case | Figure | Confidence |
|---|---|---|
| Ascension, 1982 | 3,700 nm from Britain and 3,300 nm from the Falklands; US-run airfield used under a 1962 agreement; up to 400 aircraft movements a day | high |
| US airlift to Israel, 1973 | every European ally except Portugal refused landing rights; Lajes in the Azores was essential | high |
| Soviet Union, Egypt | Alexandria and Mersa Matruh used from 1967; advisers expelled 1972; last warships left Alexandria 15 April 1976 | medium |
| Soviet Union, Berbera (Somalia) | facilities from 1972; lost in 1977 | medium |
| Soviet Union, Aden and Socotra | 1971 to the late 1980s | low |
| Soviet Union, Dahlak (Ethiopia) | 1977–1991 | low |
| Soviet Union, Tartus (Syria) | from 1971 | medium |
| Soviet Union, Cam Ranh (Vietnam) | warships from 1979 | medium |
| Soviet anchorages at sea | not found | |

## Range and endurance

### Sources

- Komar: ru.wikipedia, "Ракетные катера проекта 183-Р", https://ru.wikipedia.org/wiki/Ракетные_катера_проекта_183-Р: "885 миль (11,8 уз.)", "450 миль (27,5 уз.)", "Автономность плавания 5 суток". en.wikipedia, "Komar-class missile boat", https://en.wikipedia.org/wiki/Komar-class_missile_boat: "600 nmi … at 32 knots". The two sources differ. The en.wikipedia figure at 32 kt is longer than the ru.wikipedia figure at 27.5 kt, so one is wrong.
- Osa: en.wikipedia, "Osa-class missile boat", https://en.wikipedia.org/wiki/Osa-class_missile_boat: "1,800 nmi … at 14 knots", "800 nmi … at 30 knots", "500 nmi … at 35 knots", endurance "5 days". ru.wikipedia, "Ракетные катера проекта 205", https://ru.wikipedia.org/wiki/Ракетные_катера_проекта_205: "1800 миль на 14 узлах, 800 миль на 30 узлах", "5 суток". Both give one set of figures for all subtypes, including 205U (Osa II).
- La Combattante II: en.wikipedia, "La Combattante IIa-class fast attack craft", https://en.wikipedia.org/wiki/La_Combattante_IIa-class_fast_attack_craft: "570 nautical miles … at 30 knots", "1,600 nautical miles … at 15 knots". The Iranian Kaman class article (https://en.wikipedia.org/wiki/Kaman-class_fast_attack_craft) gives no range. Low, because the IIa figures may not match Iran's boats.
- Tiger: en.wikipedia, "Tiger-class fast attack craft", https://en.wikipedia.org/wiki/Tiger-class_fast_attack_craft: "570 nmi … at 36 knots", "1,600 nmi … at 15 knots".
- Sa'ar 4: en.wikipedia, "Sa'ar 4-class missile boat", https://en.wikipedia.org/wiki/Sa%27ar_4-class_missile_boat: "4,000 nmi … at 17.5 knots", "1,650 nmi … at 30 knots". FAS gives about 2,400 km for the Reshef class (https://nuke.fas.org/guide/israel/agency/navy.htm, via a search summary), which is about 1,300 nm (worked out: 2,400 ÷ 1.852). Speed not given. The two differ a lot.
- Type 021: en.wikipedia, "Type 021 missile boat", https://en.wikipedia.org/wiki/Type_021_missile_boat: "350 nmi … or 800 nmi … at 30 knots". The article says Chinese engines "more than doubled" the range, but endurance "did not increase drastically" because there was little room for extra food.
- Foxtrot: en.wikipedia, "Foxtrot-class submarine", https://en.wikipedia.org/wiki/Foxtrot-class_submarine: "20,000 nmi … at 8 kn … surfaced", "11,000 nmi … snorkeling", "380 nmi … at 2 kn … submerged", "3-5 days submerged". ru.wikipedia, "Подводные лодки проекта 641": "Автономность плавания 90 суток".
- Romeo: en.wikipedia, "Romeo-class submarine", https://en.wikipedia.org/wiki/Romeo-class_submarine: "14,484km (9,000 miles) at 9 knots". ru.wikipedia, "Подводные лодки проекта 633": "60 суток". Worked out: 14,484 km ÷ 1.852 = 7,821 nm.
- Daphné: en.wikipedia, "Daphné-class submarine", https://en.wikipedia.org/wiki/Daphn%C3%A9-class_submarine: "4,300 nmi … at 7.5 kn … while snorkelling", "could remain at sea for 30 days".
- Oberon: en.wikipedia, "Oberon-class submarine", https://en.wikipedia.org/wiki/Oberon-class_submarine: "10,350 nautical miles … at surface cruising speed".
- Type 209: en.wikipedia, "Type 209 submarine", https://en.wikipedia.org/wiki/Type_209_submarine: "11,000 nmi … (10 kn) surfaced", "8,000 nmi … (10 kn) snorkeling", "400 nmi … (4 kn) submerged", endurance "Variant-dependent".
- Kilo: en.wikipedia, "Kilo-class submarine", https://en.wikipedia.org/wiki/Kilo-class_submarine: "6,000–7,500 nmi … at 7 kn", "400 nmi … at 3 kn", "45 days". ru.wikipedia, "Подводные лодки проекта 877 «Палтус»": "Запас хода под РДП составляет 6500 миль на 7 узлах", "45 суток".
- Adjutant and Aggressive: en.wikipedia articles give speed only.
- T-43: ru.wikipedia, "Тральщики проекта 254": "3800 миль (при скорости 10 узлов)", "7 суток". en.wikipedia, "T43-class minesweeper": "3,000 nmi … at 10 knots".
- Jianghu I: en.wikipedia, "Type 053H frigate", https://en.wikipedia.org/wiki/Type_053H_frigate: "Range: 7408km (4000nm)", for the Type 053 family, no speed.
- Petya: ru.wikipedia, "Сторожевые корабли проекта 159": "2000 морских миль (при 14 узлах)", "10 суток". en.wikipedia, "Petya-class frigate": "4,870 nautical miles … at 10 knots", "450 nautical miles … at 30 knots". No separate figures for 159A (Petya II).
- Leander: en.wikipedia, "Leander-class frigate", https://en.wikipedia.org/wiki/Leander-class_frigate: "4,000 nmi at 15 knots". navypedia via a search summary: "460 t of oil … 4000 nm at 15 kts".
- Amazon: en.wikipedia, "Type 21 frigate", https://en.wikipedia.org/wiki/Type_21_frigate: "4,000 nmi … at 17 knots", "3,500 nmi … at 18 knots", "1,200 nmi … at 30 knots".
- Knox: en.wikipedia, "Knox-class frigate", https://en.wikipedia.org/wiki/Knox-class_frigate: "4,500 nmi … at 20 kn".
- Krivak I: ru.wikipedia, "Сторожевые корабли проекта 1135": "3950 миль (на 14 узлах)", "30 суток". en.wikipedia, "Krivak-class frigate": "4,995 nmi … at 14 knots", for the whole class.
- Oliver Hazard Perry: en.wikipedia, "Oliver Hazard Perry-class frigate": "4,500 nmi … at 20 knots". navysite.de, https://www.navysite.de/ffg/ffg7class.htm: "Ship's Fuel Capacity: 587 tons", "64 tons" aviation fuel, "4,200 nm @ 20 kts", "5,000 nm @ 18 kts".
- Kashin: en.wikipedia, "Kashin-class destroyer": "3,500 nmi … at 18 kn", "10 Days". ru.wikipedia, "Большие противолодочные корабли проекта 61": "1520 миль на 33 узлах", "3500 миль на 18 узлах", "10 суток (по запасам провизии) на модернизированном пр. 61МП = 30 суток", and "Топливо хранилось в цистернах междудонного пространства ёмкостью 940 т".
- Luda: en.wikipedia, "Luda-class destroyer": "2,970 miles", with no speed and no unit.
- Sheffield: en.wikipedia, "Type 42 destroyer", https://en.wikipedia.org/wiki/Type_42_destroyer: "4,200 nmi … single Tyne RM1C/other shaft trailing at 13.8 kn".
- Spruance: en.wikipedia, "Spruance-class destroyer": "6,000 nmi … at 20 knots". Fuel 1,534 t plus 72 t aviation fuel, from a spec sheet on Scribd seen only as a search summary (low).
- Kidd: en.wikipedia, "Kidd-class destroyer": "6,000 nautical miles … at 20 knots", "3,300 nautical miles … at 30 knots".
- Kresta I: ru.wikipedia, "Большие противолодочные корабли проекта 1134": "5000 морских миль (на 18 узлах)", full and economical range "1676—2400 / 5000—5747", "Полный запас топлива для главных механизмов составлял 1690 т". en.wikipedia, "Kresta I-class cruiser": "10,500 nautical miles … at 14 knots".
- Kara: ru.wikipedia, "Большие противолодочные корабли проекта 1134Б": "7100—7890 миль на 18 узлах", "30 суток (по запасам воды и топлива)". Full fuel loads in the article's table are 1,820–1,830 t and the largest loads 1,918–2,153 t, but the table does not say which ship has which (low). en.wikipedia, "Kara-class cruiser": "9,000 nmi", no speed.
- Ticonderoga: en.wikipedia, "Ticonderoga-class cruiser": "6,000 nmi … at 20 kn … 3,300 nmi … at 30 kn".

### Notes

- Small missile boats carry fuel for about 1 to 5 days at cruise speed (Type 021 1 day at 30 kt; Komar 3 days; Tiger and Combattante 4 days; Osa 5 days). Sa'ar 4 is the exception at about 9.5 days.
- Endurance in days for Western surface ships was not found in any source checked. Jane's and Conway's give it for some classes but were not reachable online.

## Replenishment at sea

### How often ships refuelled

- **Tanker pumping rate, Falklands.** en.wikipedia, "British logistics in the Falklands War", https://en.wikipedia.org/wiki/British_logistics_in_the_Falklands_War: "an RFA tanker could refuel warships running alongside, with transfer rates of 600 long tons (610 t) per hour". Medium.
- **Ships at once.** naval-history.net, https://naval-history.net/F21-Falklands_War-Royal_Fleet_Auxiliary.htm: a fleet tanker "could replenish three ships at a time, including one astern". Medium.
- **Fuel carried.** en.wikipedia, "British logistics in the Falklands War": "400,000 long tons (410,000 t) of fuel". Medium.
- **Yankee Station carriers.** Thomas Wildenberg, *Gray Steel and Black Oil*, ch. 22, https://ibiblio.org/hyperwar/USN/GSBO/GSBO-22.html: "each carrier being serviced every third day"; earlier "a five-day replenishment routine". Medium.
- **Oiler cycle.** Same source: "The typical replenishment cycle now became 3,300 miles in length and took approximately twenty-one days." Medium.
- **Oiler workload.** Same source: Ponchatoula "conducted 484 underway replenishments to 503 ships" in 8 months. Worked out: 484 ÷ about 240 days = about 2 a day. Medium.
- **Service Squadron 3.** 656 replenishments in July 1966. NHHC, "Highlights July 1966", https://history.navy.mil/research/archives/digital-exhibits-highlights/vietnam-war/highlights-july-1966.html. Seen only as a search summary. Low.
- **Gulf 1987–88.** The US Navy turned 2 oil-service barges, Hercules and Wimbrown VII, into mobile sea bases. en.wikipedia, "Operation Earnest Will": "decided to convert two oil service barges, Hercules and Wimbrown VII, into mobile sea bases". Medium. Escort refuelling interval not found.
- **Not found:** a written fuel-level rule, and days between refuels for any frigate or destroyer. Leads: UK MoD, *The Falklands Campaign: The Lessons* (Cmnd 8758, 1982), and the US manual NWP 4-01.4.

### Replenishment ships in 1982 and about 1980

**Royal Fleet Auxiliary, 1982.** historicalrfa.uk, https://historicalrfa.uk/rfa-ships-deployed-to-support-royal-naval-and-stuft-ships-on-operation-corporate/: "Twenty two ships of the RFA fleet were deployed on Operation Corporate". naval-history.net agrees. High.

- Large fleet tankers: Olmeda, Olna (36,000 t).
- Fast fleet tankers: Tidespring, Tidepool (27,400 t).
- Small fleet tanker: Blue Rover (11,500 t).
- Support tankers: Appleleaf, Bayleaf, Brambleleaf, Pearleaf, Plumleaf (26,000 t, no flight deck).
- Fleet replenishment and stores ships: Fort Austin, Fort Grange (17,200 t), Stromness (14,000 t).
- Ammunition and stores ships: Regent, Resource (22,800 t).
- Landing ships: Sir Bedivere, Sir Galahad, Sir Geraint, Sir Lancelot, Sir Percivale, Sir Tristram.
- Helicopter support ship: Engadine.

That is 10 RFA tankers. en.wikipedia, "British logistics in the Falklands War", says "the fourteen RFA tankers were supplemented by fifteen requisitioned tankers". The count of RFA tankers conflicts (10 or 14). The 15 merchant tankers are medium.

**Other navies.**

- **Argentina, 1982.** Fleet tankers Punta Médanos and Punta Delgada. The state oil company tanker Puerto Rosales. Transports Bahía Buen Suceso and Isla de los Estados. en.wikipedia, "Argentine naval forces in the Falklands War". Medium.
- **Iran.** 2 Bandar Abbas-class replenishment ships, built in West Germany, in service April and November 1974. en.wikipedia, "Bandar Abbas-class replenishment ship". Medium. Kharg, a modified Ol-class ship from Swan Hunter, laid down 27 January 1976, held back by Britain after 1979, in service 5 October 1984. en.wikipedia, "Ol-class tanker (1965)". Medium.
- **India.** Shakti, from Bremer Vulkan, in service 21 February 1976 (en.wikipedia, "INS Shakti", medium). Deepak, in service 20 November 1967 (low).
- **Pakistan.** Dacca (A-41), ex-USNS Mission Santa Clara, handed over 17 January 1963. NHHC DANFS, https://history.navy.mil/research/histories/ship-histories/danfs/m/mission-santa-clara.html: "transferred to Pakistan 17 January 1963 and commissioned … as Dacca (A-41)". High. Nasr, a Chinese Fuqing, arrived in 1987 (en.wikipedia, "Type 905 replenishment oiler", medium).
- **Israel and Egypt.** Not found.

### Prices and build times

- **Rover class.** en.wikipedia, "Rover-class tanker": "Costs ranged from £3m for Green Rover to £7.7m for Gold Rover, last of the class." No price year given. Green Rover ordered January 1968, laid down 28 February 1968, in service 15 August 1969. Gold Rover ordered November 1971, in service 22 March 1974. Low for price, medium for dates.
- **Ol class.** en.wikipedia, "Ol-class tanker (1965)": Olwen laid down 11 July 1963, in service 12 July 1965. Price not found. Medium.
- **Fort Grange.** en.wikipedia, "Fort Rosalie-class" and "RFA Fort Grange": ordered 1971, "laid down … on 9 November 1973 … commissioned on 6 April 1978". Holds "3,500 long tons" of stores. Price not found. Medium.
- **Wichita.** en.wikipedia, "USS Wichita (AOR-1)" and "Wichita-class replenishment oiler": contract 2 June 1965, keel 16 June 1966, in service 1969, "took 24 months from keel laying to launch". Carries "160,000 barrels" of fuel and 600 t of munitions. Price not found. Medium.
- **Cimarron.** GAO report PSAD-78-64, https://www.gao.gov/products/PSAD-78-64: "awarded a $153 million contract … to construct two auxiliary oilers" (August 1976) and an "option for a third oiler at a cost of $63 million" (January 1977). High. en.wikipedia, "USS Cimarron (AO-177)": "The total cost for the ship was $136.7 million", marked "citation needed". Low. Laid down 18 May 1978, in service 10 January 1981.
- **Boris Chilikin.** en.wikipedia, "Boris Chilikin-class fleet oiler": 6 built at the Baltic Shipyard, 1970–1978. Cargo "bunker fuel - 8,250 tons, diesel - 2,050 tons, jet fuel - 1,000 tons". Price not found. Medium.
- **Fuqing.** en.wikipedia, "Type 905 replenishment oiler": 4 built at Dalian, first about 1980. Cargo "10,550 tons of fuel oil, 1000 tons of diesel". Price not found. Medium.

## Reloading missiles at sea

### Soviet and Chinese systems

- **SS-N-2 Styx and Chinese copies.** Osa boats carry only the 4 missiles in their launchers. Kashin-mod: "4 × 1 SS-N-2 'Styx' anti-ship missiles (Project 61M)" (en.wikipedia, "Kashin-class destroyer"). en.wikipedia, "P-15 Termit", says nothing on reloading. How and where boats reloaded: not found. Low.
- **SS-N-3B Shaddock on Kresta I.** warhistory.org, "Kynda-class" (2015): "The Kresta I-class vessels shipped no reloads at all." Low. For comparison, Kynda carried one reload set, loaded by hand: "manual labor, rather than loading machinery, was used to remove missiles from storage and place them in launchers", which was "extremely difficult to perform in even moderately rough seas" (en.wikipedia, "Kynda-class cruiser"). Medium.
- **SS-N-14 Silex.** en.wikipedia, "Kara-class cruiser": "Each ship carried eight 85R/UPRK-3 missiles, within two angled box launchers". No reloads mentioned. Low.
- **SA-N-1 Goa.** en.missilery.info, https://en.missilery.info/missile/m1: "two vertical drums for eight anti-aircraft guided missiles (SAM) each"; "mechanical charging was carried out by a chain pusher". Kashin held 32, Kresta I 44 (en.wikipedia, "Kresta I-class cruiser"). Reload time not found. Medium.
- **SA-N-3 Goblet.** weaponsystems.net, "M-11 Shtorm": "Below deck there is a rearranged reload system". Kara: "2 × twin M-11 Shtorm ... (80 missiles)" (en.wikipedia, "Kara-class cruiser"). Medium.
- **SA-N-4 Gecko.** en.missilery.info, https://en.missilery.info/node/12931: "The PU recharging time is in the range of 16-21 seconds." Medium.
- **Soviet supply ships.** The Lama class carried missiles to "submarines and warships of weapons for various purposes, including missiles, at sea" (Black Sea Fleet site, kchf.ru/eng/ship/auxiliary/general_ryabikov.htm). Low, because the page gives two project numbers for the same ship. No source says Berezina passed missiles across. A CIA report, "Soviet Fleet Logistics: Capabilities and Limitations" (August 1976, https://www.cia.gov/readingroom/node/2062300), was summarised in search results as saying the Soviet Navy had "virtually no capability" to restock munitions under way. The document itself was not read. Low.

### US systems

- **Mk 13.** en.wikipedia, "Mark 13 missile launcher": "1 Standard missile every 8 seconds"; 1 Harpoon every 22 seconds. The Navy Gunner's Mate manual (tpub.com/gunners/191.htm): launchers "require special strikedown handling equipment", and "For CONREP, missiles are moved between ships on appropriate riggings or highlines." High for rate, medium for restock at sea.
- **Mk 26.** en.wikipedia, "Mark 26 missile launcher": 2 missiles every 9 seconds. tpub.com/gunners/193.htm: "The Mk 26 GMLS is adaptable to all standard replenishment methods." High.
- **Mk 41.** DSIAC, "A Promising Future for US Navy Vertical Launching Systems" (dsiac.dtic.mil): "The early Mk 41 VLS designs supported a requirement to be able to replenish expended missiles while out at sea", but "the crane was ultimately determined to be impractical and, in some instances, dangerous to use". en.wikipedia, "Mark 41 Vertical Launching System", notes "The inability of these cranes to move the heavier Tomahawk missiles". seaforces.org: a "collapsible crane for reloading missiles while underway". High. Crane reload rate: one forum post says 3 cells an hour up to sea state 3. Not used: unverified.
- **Tomahawk armoured box launcher.** en.wikipedia, "Armored Box Launcher": "It can not be reloaded at sea." "The ship must return to port in order to receive and load her ABLs." Medium.
- **ASROC.** seaforces.org, Mk 16: "all Knox class frigates ... had reloading systems and up to 16 (2x8) reloads". en.wikipedia, "RUR-5 ASROC": Spruance had "a reload system holding an additional 16 assembled rounds". Medium.
- **Harpoon canisters.** FAS Mk 141 page (man.fas.org) says nothing on reloading. Not found.

### British, French and Israeli systems

- **Sea Dart.** navweaps.com, "Sea Dart": "Missiles were loaded in two stages and are stowed vertically in magazines below the waterline." Medium. HMS Coventry's crew website (hmscoventry.co.uk/d118/?p=52), 17 April 1982: "We stayed with RFA Fort Austin throughout the 17th April, taking on stores in one replenishment rendezvous and then rejoining for another, during which 7 Sea Dart missiles were loaded." Seen as a search summary; the site blocked a direct read. Medium.
- **Sea Wolf.** weaponsystems.net, "GWS-25 Sea Wolf": "Reloading is done by hand." "Additional missiles are stored in transport containers below deck." Medium.
- **Seacat.** navweaps.com, "Sea Cat": "Reloading is by hand, carrying missiles by trolley from the magazine." High. Time: about 10 minutes for 4 rounds, from a former crew member on forum.dcs.world (thread 312474). Low.
- **Exocet canisters and Gabriel.** Not found.

## Dry docks and repairs

### Dry docks

- **Argentina.** Argentine government, https://www.argentina.gob.ar/armada/intereses-maritimos/industria-naval: Puerto Belgrano has "dos diques de carena con una longitud mayor a los 222 metros" (two dry docks over 222 m long). The first opened in 1902. Río Santiago has "un dique seco flotante de 160 metros de largo y una manga de 26 m" (a floating dock 160 m long and 26 m wide), date not found. Tandanor, https://tandanor.com.ar/en/brochure/: a ship lift of "184 m x 32.9 m" lifting "15.000 tn", working since 1979. Medium.
- **Egypt.** en.wikipedia, "Alexandria Shipyard": "in 1965 a new graving dock … capacity of 85,000 dwt". marinelink (https://shipyards.marinelink.com/yard/alexandria-shipyard): a second dock of 158.5 m by 18.9 m, date not found. Low.
- **Pakistan.** Dawn (https://www.dawn.com/news/728697), via a search summary: Karachi Shipyard has "two dry docks of 26,000 DWT tons and 18,000 DWT tons constructed in 1956 and 1970". globalsecurity.org, via a search summary: the Navy dockyard has 4 floating docks of 2,000–4,000 t, 1 graving dock up to 3,800 t and a slipway up to 1,100 t. Low.
- **Iran and Israel.** Not found for 1980. Israel Shipyards opened in 1959; its present docks are larger than they were then.

### Repair times

- **USS Stark.** Hit by 2 Exocets on 17 May 1987. Temporary repairs in Bahrain, then at Ingalls, Pascagoula, from November 1987. Deseret News, 23 August 1988, https://www.deseret.com/1988/8/23/18775929/stark-fit-again/: "laid up at the yards of Ingalls … since last November", "scheduled for sea trials Aug. 29 and 30", and the cost was "under $90 million compared to an original repair estimate of $142 million". en.wikipedia, "USS Stark", gives $142m. High for the dates, medium for the cost.
- **USS Samuel B. Roberts.** Mined 14 April 1988. Temporary repairs in a Dubai dry dock. Carried home on the heavy-lift ship Mighty Servant 2 from 27 June 1988, at a cost of $1.3m. Reached Bath Iron Works 6 October 1988. A new 315-ton engine-room module was fitted. en.wikipedia, "USS Samuel B. Roberts (FFG-58)": "completed three weeks ahead of schedule at a cost of $89.5 million"; "returned to service in a 16 October 1989 ceremony". High.
- **HMS Glamorgan.** Hit at 06:37 on 12 June 1982; 14 killed. Repaired at sea the next day, then in San Carlos Water after 14 June. Sailed for home 21 June, reached Portsmouth 10 July. en.wikipedia, "HMS Glamorgan": "more extensive repairs were undertaken in the sheltered bay of San Carlos Water". Medium. "Out of action for 36 hours" comes from the en.wikipedia MM38 article, seen only as a search summary. Low.
- **HMS Plymouth.** Hit by 4–5 bombs that did not go off, 8 June 1982. Back on shore bombardment 14 June. en.wikipedia, "HMS Plymouth (F126)": "naval personnel on board … Stena Seaspread assisted in returning her to fighting order". Medium.
- **HMS Argonaut, Antrim, Glasgow.** naval-history.net, https://www.naval-history.net/F62brshipslost.htm. Argonaut: "repairs took a number of days and although declared operational, she soon sailed for the UK". Antrim: "UXB removed but damage took some days to repair". Glasgow: "damage took some days to repair and she shortly returned to UK". Medium.
- **HMS Brilliant and Broadsword.** Damaged by cannon fire and, for Broadsword, a bomb that passed through the flight deck. Repair times not found.
- **IRIS Sabalan.** Hit 18 April 1988 and towed to Bandar Abbas. en.wikipedia, "IRIS Sabalan (73)": refit 1988–1991. A globalsecurity.org summary says "two years in dock". Medium.
- **IRIS Sahand.** Sunk 18 April 1988, so no repair. High.
- **Israel.** INS Eilat was sunk on 21 October 1967 by Styx missiles from 2 Komar boats (en.wikipedia, "INS Eilat (1955)"). No Sa'ar boat was hit at Latakia in 1973, when Syria fired "eight to twelve Styx missiles" (en.wikipedia, "Battle of Latakia"). So no Israeli repair time exists for this era. INS Hanit, hit in 2006, took "months" to repair (en.wikipedia, "INS Hanit"). Medium.

### Repair ships in the Falklands

- historicalrfa.uk, "Spreading help", https://historicalrfa.uk/spreading-help/: Stena Seaspread was taken over on 10 April 1982, converted at Portsmouth in "4 and a half days" and sailed 16 April. She "assisted in repairing battle damage to 11 warships" and did routine work on 24 more ships. She sailed home 24 July. Medium.
- P&O history, https://www.pandosnco.co.uk/op_corporate_1982.htm: she reached the Tug and Repair Area on 21 May. "all war ships that received action damage were sent to her for repair"; "In almost every case these repairs were successfully carried out". She made the first Tyne engine change and the first propeller-blade change on ships at anchor. Crew of 31 plus a naval party of 162. The area was renamed the "TRALA (Tug, Repair and Logistic Area)". Medium.
- Stena Inspector sailed from Charleston on 6 June and relieved Seaspread at Port Stanley. Britain bought her in 1983 as RFA Diligence. Her repair count was not found. Medium.

## Weapon war stocks

### Falklands, 1982

- **Argentine AM39 Exocet.** en.wikipedia, "Dassault-Breguet Super Étendard": 14 aircraft ordered in 1979; "five Super Étendards and five anti-ship sea-skimming Exocet missiles were shipped" between August and November 1981. Two were fired at Sheffield (4 May), two at Atlantic Conveyor (25 May) and the last on 30 May. High.
- **Search for more.** en.wikipedia, "Exocet": "France denied deliveries of Exocet AM39s purchased by Peru". British agents posed as arms dealers. Medium.
- **After the war.** Hansard, HC Deb 25 November 1982, vol 32, c547W, https://api.parliament.uk/historic-hansard/written-answers/1982/nov/25/exocet-missiles: "the French already have sufficient components to complete their deliveries to Argentina". High.
- **Argentine MM38.** en.wikipedia, "Exocet": "Two MM38 … were removed from the old destroyer ARA Seguí" and flown to Stanley for a land launcher. One hit Glamorgan. Total MM38 stock not found. Medium.
- **Sea Dart.** en.wikipedia, "Sea Dart": "at least eighteen missiles were launched by Type 42 destroyers, six by Invincible, and two by Bristol"; "seven confirmed kills". Stock left not found. Medium.
- **Sea Wolf.** en.wikipedia, "Sea Wolf (missile)": "three confirmed "kills" and two further possibles from eight launches". Stock not found. Medium.
- **Naval gunfire.** About 8,000 rounds fired to support land forces (Hansard, HC Deb 17 January 1983, vol 35, c31W, https://api.parliament.uk/historic-hansard/written-answers/1983/jan/17/naval-guns, via a search summary). Guns were out of action "only temporarily". Medium.
- **AIM-9L Sidewinder.** FRUS 1981–88 vol XIII, https://history.state.gov/historicaldocuments/frus1981-88v13/d288: Britain asked for 300 on 13 May; "I approved the delivery of the 100 missiles", "flown to Ascension Island that same night", from US Navy stocks. High. Britain's own stock: sources give 19 and 200. Low.
- **Land ammunition.** Hansard, 6 December 1982, https://api.parliament.uk/historic-hansard/written-answers/1982/dec/06/falkland-islands-ammunition-stocks: on 14 June there was "sufficient artillery ammunition for about seven weeks". High. en.wikipedia, "British logistics in the Falklands War": on 28 May the brigade area held "just eighty-three 105 mm artillery rounds", and use at Goose Green was 5 times the plan. Medium.

### Middle East

- **US airlift to Israel, 1973.** en.wikipedia, "Operation Nickel Grass": 14 October to 14 November 1973, "approximately 22,325 tons" by air (Air & Space Forces Magazine gives 22,395 t in 567 missions), and 33,210 t by sea by 30 October. High.
- **Soviet resupply of Egypt and Syria, 1973.** Same article: 12,500–15,000 t by air and 63,000 t by sea. Medium.
- **Israeli shortage.** Israel State Archives, https://catalog.archives.gov.il/en/?p=23588, via a search summary: "The supply in the emergency stores was almost finished." Medium. Naval stocks not found. Egyptian stocks not found.
- **Iran after 1979.** en.wikipedia, "Islamic Republic of Iran Navy", via a search summary: "Lack of spare parts also plagued the navy more than other services". Harpoons were unreliable. In 1988 the patrol boat Joshan "had one Harpoon anti-ship missile" (NHHC H-Gram 018, via a search summary). Medium. Standard stocks not found.
- **Iran-Contra.** Encyclopaedia Iranica, https://www.iranicaonline.org/articles/iran-contra-affairs/: "2,004 TOW and 18 HAWK missiles", plus over 200 HAWK spare parts. A US Department of Defense release (https://www.esd.whs.mil/Portals/54/Documents/FOID/Reading%20Room/MDR_Releases/FY25/FY25_Q1/22-M-0596.pdf) gives 2,008 TOWs in 1986, in lots of 1,000 (13 February), 508 (19 May) and 500 (3 November). High.
- **Iraq's Exocets.** SIPRI, via en.wikipedia's list of SIPRI transfers to Iraq: "AM-39 Exocet … 1979-1988 … 352". Another source says over 400. France lent 5 Super Étendards; the first arrived 8 October 1983 and 4 went back in 1985. Medium.

### Time from order to delivery

| Case | Time | Confidence |
|---|---|---|
| Argentina, Super Étendard and AM39 | ordered 1979; first 5 delivered August–November 1981, about 2 years (worked out: 1981 − 1979); all 14 aircraft by 1984 | medium |
| Britain, AIM-9L, emergency transfer | asked 13 May 1982; first 100 flown out the night of approval, under 1 day | high |
| Exocet, Harpoon, Styx, Gabriel, from SIPRI order years | not found; the SIPRI register at armstrade.sipri.org needs a direct query | |

## Basing rights

- **Ascension, 1982.** naval-history.net, https://www.naval-history.net/F29-Falklands_War-Ascension_Island.htm: "4,200 miles (3,700 nautical) from Britain and 3,800 (3,300 nautical) from the Falklands". The airfield was US-run under a 1962 exchange of notes. FRUS 1981–88 vol XIII, https://history.state.gov/historicaldocuments/frus1981-88v13/d51: the notes "obliged the US to provide … logistic, administrative or operating facilities at the airfield". High. Britain "normally had to give 24 hours notice of use, but during the war this requirement was waived", and there were "up to 400 movements of all types each day" (naval-history.net). Medium. The US let Britain use 950,000 US gallons of fuel (en.wikipedia, "British logistics in the Falklands War"). Medium.
- **US airlift, 1973.** Air & Space Forces Magazine, https://www.airandspaceforces.com/article/1298nickel/: all allies refused landing and overflight rights; "The exception was Portugal." The US "could not have conducted the airlift the way it did without staging through Lajes". "The average distance from US departure points to Lajes was 3,297 miles", and Lajes to Israel 3,163 miles; 6,460 miles in all (worked out: 3,297 + 3,163). High. FRUS 1969–76 vol E-15, https://history.state.gov/historicaldocuments/frus1969-76ve15p2/d123: Portugal called it "the largest risk in their history". High.
- **Soviet Union in Egypt.** en.wikipedia, "List of Soviet Union military bases abroad": Alexandria and Mersa Matruh, 1967–1972. MERIP chronology, https://www.merip.org/1980/09/chronology-us-egyptian-military-relationship.md: Sadat moved to end the treaty on 14 March 1976; "April 15: Last five Soviet warships leave Alexandria." Medium. Sources differ: 1972 is when Egypt expelled Soviet advisers.
- **Soviet Union in Somalia.** Hansard, HC Deb 25 March 1976, vol 908, c265W, https://api.parliament.uk/historic-hansard/written-answers/1976/mar/25/soviet-navy-overseas-bases: "the Soviets have established certain naval facilities at Berbera in Somalia". Building began October 1972. The Soviet Union lost the base in 1977, when Somalia expelled its advisers (CIA reading room, via a search summary). Medium.
- **Soviet Union elsewhere.** en.wikipedia, "List of Soviet Union military bases abroad": Aden and Socotra 1971 to the late 1980s; Nokra in the Dahlak islands, Ethiopia, 1977–1991; Latakia and Tartus, Syria, from 1971. Low to medium.
- **Cam Ranh.** en.wikipedia, "Cam Ranh Base": Soviet warships from May 1979, after China attacked Vietnam in February 1979. Vietnamese press reported a 25-year agreement signed 2 May 1979. The CIA (https://www.cia.gov/readingroom/print/2017471) said "we have no evidence of a formal basing agreement." Medium.
- **Not found:** Soviet anchorages at sea in the Indian Ocean and Mediterranean; Argentina's lack of ports in 1982; French cases.

## Gaps

- Endurance in days for Western surface ships, Oberon, Type 209 and the small Western missile boats. Jane's and Conway's would have these.
- Range for the Adjutant and Aggressive minesweepers.
- A sourced speed for the Jianghu I and Luda ranges.
- Direct fuel burn per day, and any full-speed figure for a Western ship.
- Days between refuels for any warship in war, and any written fuel-level rule.
- Prices of the Ol, Fort, Wichita, Boris Chilikin and Fuqing classes.
- How Styx, SS-N-14, Harpoon, Exocet and Gabriel boxes were reloaded, and how long it took.
- Dry docks in Iran and Israel around 1980.
- Sea Dart and Sea Wolf stocks at the end of the Falklands war.
- SIPRI order-to-delivery years for missiles.
- Search results were capped for this file. Many "not found" entries were not searched for in full.

## Supply ships

This section covers six supply ships in the game. Three have a sourced price: Sacramento, the Leaf class and the T2 tanker. Kilauea, Boris Chilikin and Delvar have none.

Amounts are in the currency and year of the source. US prices are estimates or shipbuilder figures and may leave out government-furnished equipment, which is the gear the Navy buys itself and hands to the yard.

### Summary

| Key | Ship | Price | Build time | Crew | Cargo | Confidence |
|---|---|---|---|---|---|---|
| rn_ao_leaf | Leaf-class support tanker (1979–86 group) | about £5m each, worked out from a 1973 order of 4 for about £20m | Appleleaf: 37 months from keel to completion. Bayleaf: 107 months from order to service | 56, civilian RFA | cargo capacity not found; deadweight 29,999 to 34,800 t | low for price, medium for the rest |
| usn_aoe_sacramento | Sacramento-class fast combat support ship | $66m estimated, FY1961 | Sacramento: 43 months from order to commissioning, 33 from keel | 600 Navy (24 officers, 576 enlisted) | 177,000 barrels of fuel, 2,150 t of ammunition, 750 t of stores | low for price, medium for the rest |
| usn_ae_kilauea | Kilauea-class ammunition ship | not found | Kilauea: 40 months from order to commissioning, 29 from keel | 411 Navy; later 125 civilians and 55 Navy under Military Sealift Command | 6,000 t of munitions | medium |
| usn_ao_t2 | T2 tanker (Mission class, T2-SE-A2) | about $3m each, built 1943–45 | about 4 to 5 months from keel to completion | about 48, civilian | 141,200 barrels; 16,613 t deadweight | medium |
| wp_vt_boris_chilikin | Boris Chilikin (Project 1559-V) oiler | not found | Boris Butoma: 18 months from keel to service | 75 to 93 | 11,300 t of fuel, 1,000 t of water, 220 t of dry cargo | medium |
| ir_aor_delvar | Delvar-class coastal support ship | not found | not found; class completed 1978–82 | 20 | not found; 777 t deadweight | medium |

### What the game files hold

- **rn_ao_leaf.** A stand-in. The file copies `civ_ms_sealift_pacific.ini`, the medium tanker, and says "Leaf-class stand-in using the medium tanker's model, systems and performance." The variants file lists 8 hulls whose service overlapped 1980–89: Appleleaf, Bayleaf, Brambleleaf, Cherryleaf, Oakleaf, Orangeleaf, Pearleaf and Plumleaf. These come from 3 different designs. Pearleaf and Plumleaf date from 1960. Cherryleaf is a 1963 ship chartered 1973–80. The other 5 are the 1979–86 group. The figures below are for that group unless marked.
- **usn_aoe_sacramento.** 4 variants, Sacramento, Camden, Seattle and Detroit. `Displacement=53000`. The cargo hold has `AvailableLoadouts=Oil` only.
- **usn_ae_kilauea.** 8 variants, AE-26 to AE-35. `Displacement=20500`. Cargo hold `AvailableLoadouts=Munitions`.
- **usn_ao_t2.** 23 variants. Most are Mission-class T2-SE-A2 tankers. Others are Cove Tide, David E. Day, Fort Charlotte, Fort Schuyler, Hat Creek, Kettleman Hills, Paoli, Badger State, Schuylkill and Ponce de Leon. Two are Argentine: Puerto Rosales and Punta Médanos. `Displacement=16250`.
- **wp_vt_boris_chilikin.** 6 variants. `Displacement=24460`. Three oil holds.
- **ir_aor_delvar.** 7 variants. `Displacement=904`, which matches the class's gross tonnage, not its displacement. globalsecurity.org gives "approx. 1,300 tons full load". No cargo hold.

### rn_ao_leaf: Leaf-class support tanker

**Price.** John Hudson Fuel & Shipping ordered 4 merchant tankers from Cammell Laird. The Ministry of Defence chartered them later rather than buying them. Bayleaf was bought outright in 2001; no price was found.

- historicalrfa.org, "RFA Appleleaf (3)", http://www.historicalrfa.org/rfa-appleleaf-3: "30 April 1973 ordered as part of a 4-ship order valued at around £20 million". The Bayleaf page says the same. Worked out: £20m ÷ 4 = £5m each.
- Same page: "October 1973 a loan of £4,296,160 was secured with Barclays Bank for her construction costs". historicalrfa.org, "RFA Bayleaf", http://www.historicalrfa.org/rfa-bayleaf: "a loan of £4,356,169 was secured with Williams and Glynn Bank". Both loans fit a price near £5m.
- Charter rates: not found. en.wikipedia, "Leaf-class tanker", https://en.wikipedia.org/wiki/Leaf-class_tanker: the Ministry "declared its intention to charter two laid up tankers in October 1978".
- Confidence: low. One hobby source, and it is a merchant ship price.

**Build time.**

- Appleleaf: keel 5 November 1973, completed December 1976, then laid up. Bareboat chartered 8 June 1979 and "entered operational service on a 10 year charter" in September 1979 (historicalrfa.org). Worked out: November 1973 to December 1976 is 37 months.
- Bayleaf: ordered 30 April 1973. Laid down 1 February 1975 (en.wikipedia, "RFA Bayleaf (A109)", https://en.wikipedia.org/wiki/RFA_Bayleaf_(A109)) or 14 February 1975 (historicalrfa.org). Launched 27 October 1981. In service 26 March 1982. Worked out: April 1973 to March 1982 is 107 months.
- Older hulls: Pearleaf launched 15 October 1959 and completed 31 January 1960 (en.wikipedia, "Leaf-class tanker"). Keel dates not found.
- Confidence: medium.

**Crew.** 56, civilian Royal Fleet Auxiliary. en.wikipedia, "RFA Bayleaf (A109)", infobox: complement "56". The Brambleleaf article gives "56 RFA". Medium.

**What it carries and transfers.**

- Fuel. Appleleaf at Gibraltar on 1 April 1982 "loaded 6,610 metric tons of FFO and 19,530 metric tons of Diesel oil" (historicalrfa.org). Worked out: 6,610 + 19,530 = 26,140 t on one load. FFO is furnace fuel oil.
- Stores. Appleleaf was diverted to Gibraltar on 27 March 1982 "to embark general naval stores" (historicalrfa.org). en.wikipedia, "RFA Bayleaf (A109)", says the ship provided "fuel, food, fresh water, ammunition and other supplies". No other source supports ammunition. Low.
- Missiles: not found. The class had no flight deck.
- Ships at once: 3. en.wikipedia, "Leaf-class tanker": "an amidships derrick allowing a single vessel on either beam" and a single point for a vessel astern. Medium.

**Cargo capacity.** Not found. Deadweight is the upper limit: Appleleaf 33,750 t, Brambleleaf 33,257 t, Bayleaf 29,999 t, Oakleaf 34,800 t (en.wikipedia, "Leaf-class tanker"). The MoD recycling report for Brambleleaf gives "Deadweight: 33257" (https://assets.publishing.service.gov.uk/government/uploads/system/uploads/attachment_data/file/27675/RFA_Brambleleaf_Recycling.pdf). Medium.

### usn_aoe_sacramento: Sacramento-class fast combat support ship

**Price.**

- Commander Robert W. Baker, "USS Sacramento (AOE-1)", USNI Proceedings, September 1964, https://www.usni.org/magazines/proceedings/1964/september/uss-sacramento-aoe-1. Two search summaries of this article agree it says the ship was in the FY1961 budget and "authorized by the Congress at an estimated cost of 66 million dollars". The page refused a direct read. Low.
- FAS, "AOE-1 Sacramento", https://man.fas.org/dod-101/sys/ship/aoe-1.htm: "Unit Cost: $458-568 million", with no year. This looks like a late-1990s figure, not the build cost. Low. Not used.

**Build time.** shipscribe.com, "USS Sacramento (AOE 1) Class", https://www.shipscribe.com/usnaux2/AOE/AOE01.html, construction table:

| Ship | Ordered | Keel | Launched | Commissioned |
|---|---|---|---|---|
| Sacramento | 8 Aug 1960 | 30 Jun 1961 | 14 Sep 1963 | 14 Mar 1964 |
| Camden | 25 Apr 1963 | 17 Feb 1964 | 29 May 1965 | 1 Apr 1967 |
| Seattle | 19 Dec 1964 | 1 Oct 1965 | 2 Mar 1968 | 5 Apr 1969 |
| Detroit | 29 Dec 1965 | 29 Nov 1966 | 21 Jun 1969 | 28 Mar 1970 |

Worked out: Sacramento 43 months from order and about 33 from keel. Detroit 51 months from order and 40 from keel. FAS gives Seattle's order as 29 December 1964. Medium.

**Crew.** Navy, commissioned. en.wikipedia, "Sacramento-class fast combat support ship", https://en.wikipedia.org/wiki/Sacramento-class_fast_combat_support_ship: "24 officers, 576 enlisted". shipscribe.com gives accommodation for "34 officers and 602 enlisted". Medium.

**What it carries and transfers.**

- Fuel, ammunition, missiles and stores in one hull. shipscribe.com: the ship was to "transport and rapidly deliver simultaneously petroleum products, missiles, nuclear ordnance, and limited provisions and fleet freight to the force underway, servicing ships along both sides at the same time."
- Missiles at sea: yes. shipscribe.com: anti-aircraft missile stowage was set at "10% TALOS, 55% TERRIER, and 35% TARTAR". Sacramento had the automated FAST system, meant to pass one missile "every 90 seconds". FAST was dropped from 1967. With the simpler STREAM rig, "the time to transfer missiles … increased from the theoretical 90 seconds of FAST to a still acceptable five minutes." Sacramento was converted to STREAM in 1977. Medium.
- Stations. shipscribe.com: "nine replenishment stations to port and six to starboard", placed for a Forrestal-class carrier to port and smaller ships to starboard. FAS lists "four heavy and three standard lift STREAM cargo stations" and "four double and two single hose (STREAM) fuel lines".
- Ships at once: 2, one on each side (shipscribe.com, as quoted). Medium.
- Endurance of a group. FAS: one AOE "can provide integral logistic support for one conventionally-fueled, large-decked aircraft carrier" and "three gas turbine powered guided missile escort cruisers or destroyers". Medium.
- 2 CH-46 helicopters for vertical replenishment (FAS).

**Cargo capacity.**

- Fuel: 177,000 barrels. en.wikipedia class article: "177,000 US bbl (5,600,000 US gal) fuel". shipscribe.com gives the same "177,000 barrel liquid cargo capacity" for the 1958 requirement. FAS gives "LIQUID CARGO CAPACITY 8,219,387 Gallons". Tonnes not found.
- Ammunition: "2150 tons" (en.wikipedia; FAS text). FAS specifications say "ORDNANCE CAPACITY 3,000 Tons". Sources differ.
- Stores: "500 tons dry stores, 250 tons refrigerated stores" (en.wikipedia). Worked out: 750 t.
- Confidence: medium.

### usn_ae_kilauea: Kilauea-class ammunition ship

**Price.** Not found. Searches of shipbuildinghistory.com, shipscribe.com, FAS, DANFS and Wikipedia gave no figure. Leads: Navy SCN budget justifications for FY1965, FY1966 and FY1968; House and Senate Armed Services hearings on those budgets.

**Build time.** shipscribe.com, "USS Kilauea (AE 26) Class", https://www.shipscribe.com/usnaux2/AE/AE26.html:

| Ship | Ordered | Builder | Keel | Commissioned |
|---|---|---|---|---|
| Kilauea | 30 Mar 1965 | Quincy | 10 Mar 1966 | 10 Aug 1968 |
| Butte | 30 Mar 1965 | Quincy | 21 Jul 1966 | 14 Dec 1968 |
| Santa Barbara | 26 Jan 1966 | Sparrows Point | 20 Dec 1966 | 11 Jul 1970 |
| Mount Hood | 26 Jan 1966 | Sparrows Point | 8 May 1967 | 1 May 1971 |
| Flint | 8 Mar 1968 | Ingalls | 4 Aug 1969 | 20 Nov 1971 |
| Shasta | 8 Mar 1968 | Ingalls | 10 Nov 1969 | 26 Feb 1972 |
| Mount Baker | 8 Mar 1968 | Ingalls | 5 Oct 1970 | 22 Jul 1972 |
| Kiska | 8 Mar 1968 | Ingalls | 8 Apr 1971 | 16 Dec 1972 |

Worked out: Kilauea about 40 months from order and 29 from keel. Kiska 57 months from order and 20 from keel. Medium.

**Crew.**

- Navy, while commissioned: "411 (USN)" (en.wikipedia, "Kilauea-class ammunition ship", https://en.wikipedia.org/wiki/Kilauea-class_ammunition_ship). shipscribe.com gives "28 officers, 375 enlisted (AE 26)", which is 403. Medium.
- Military Sealift Command, civilian: "130 (MSC)" (en.wikipedia). FAS, https://man.fas.org/dod-101/sys/ship/tae-26.htm: "125 civilians, plus 55 naval personnel, including a helicopter detachment". Kilauea moved to MSC on 1 October 1980; the others went in 1995–98. Medium.

**What it carries and transfers.**

- Ammunition and missiles. FAS: the ships "replenish other Fleet units with bombs, bullets, missiles, mines". Medium.
- Missiles at sea: yes. The ships were "designed for the FAST … UNREP system but this had been cancelled in 1967" (shipscribe.com). The 1963 design "could be rigged either for a total of 50 TALOS, 275 TERRIER, and 230 TARTAR missiles". That is a design figure, not the built ships. Low for the missile count.
- Stations. FAS: "7 Replenishment stations for (CONREP)". shipscribe.com: "four pairs of replenishment stations … one on each side, plus two more single stations near the centerline". Ships at once: not found; the layout suggests one on each side.
- 2 helicopters, "UH-46 or MH-60" (en.wikipedia).

**Cargo capacity.** FAS: "Cargo Hold: 60,000 cu.ft./6,000 Tons of Munitions". FAS also lists "7 100,000 Gallon Fuel Tanks/ 2,500 Tons", without saying whether that is cargo or the ship's own fuel. Medium for ammunition, low for fuel.

### usn_ao_t2: T2 tanker in navy service

Most of the game's variants are Mission-class T2-SE-A2 tankers. Marinship built all 27 in 1943–45. The Navy took them over in October 1947 as civilian-crewed tankers. They later served with the Military Sea Transportation Service (MSTS) and Military Sealift Command. The figures below are for T2-SE-A1 and T2-SE-A2 ships, which had the same hull.

**Price.**

- Capt. James McNamara, "Maritime History Notes: 'Jumboized' T-2 tankers", FreightWaves, 27 October 2020, https://www.freightwaves.com/news/maritime-history-notes-jumboized-t-2-tankers: "It cost the U.S. government just over $3 million to construct each ship." The same article gives the 1946 Merchant Ship Sales Act value: "the ships were valued at $2,026,500 apiece".
- en.wikipedia, "SS Schenectady" (a T2-SE-A1), infobox: "Cost: $2,700,000".
- Confidence: medium. Two sources agree within 10%.

**Build time.**

- t2tanker.org, "A Brief History of the T2 Tanker", https://t2tanker.org/brief-history-of-t2-tanker/: "The average production time from laying of the keel to completion for sea trials was about 70 days". The record was Huntington Hills, "in just 33 days".
- Mission class, shipscribe.com, "Mission Buenaventura (T-AO 111) class", https://www.shipscribe.com/usnaux2/AOT/AOT111.html: Mission Carmel keel 1 January 1944, completed 17 May 1944. Mission San Diego keel 20 December 1943, completed 30 April 1944. Worked out: about 4.5 months each.
- Confidence: medium.

**Crew.** Civilian. shipscribe.com: "manned by civilian crews of about 9 officers and 39 men", and accommodation for "11-13 officers, 34-36 unlicensed". en.wikipedia, "Mission Buenaventura-class oiler", gives a complement of 52. Medium.

**What it carries and transfers.**

- Fuel only.
- Use: carrying fuel between ports. shipscribe.com quotes MSTS on "world-wide point-to-point transportation" of bulk fuel. Whether these ships could refuel warships under way: not found. One, Mission Santa Clara, was given "a limited conversion to a fleet (underway replenishment) oiler" in 1962 before going to Pakistan (shipscribe.com). Medium.
- Missiles and ammunition: none found.

**Cargo capacity.** t2tanker.org: "Total cargo was about 5,930,000 gallons, about 141,200 barrels." Deadweight "16,613" tons. Medium. Tonnes of fuel not found.

### wp_vt_boris_chilikin: Boris Chilikin (Project 1559-V) oiler

**Price.** Not found. A 1977 CIA paper on Soviet shipbuilding costs gives only rouble-to-dollar ratios, not ship prices (seen as a search summary). A forum figure of $68.4m has no source and is not used.

**Build time.** The Baltic Shipyard in Leningrad built 6 ships, 1970–78 (en.wikipedia, "Boris Chilikin-class fleet oiler", https://en.wikipedia.org/wiki/Boris_Chilikin-class_fleet_oiler).

- Boris Butoma: keel 27 April 1977, in service 30 October 1978. russianships.info, http://russianships.info/vspomog/1559.htm. Worked out: 18 months. Low, because the page's headings could not be read cleanly.
- Ivan Bubnov: launched 20 April 1974, in service 19 July 1975. ru.wikipedia, "Танкеры проекта 1559-В". Worked out: 15 months from launch.
- Medium overall.

**Crew.** en.wikipedia gives "75-93". ru.wikipedia, https://ru.wikipedia.org/wiki/Танкеры_проекта_1559-В, gives "93 человек" (93 people). Medium.

**What it carries and transfers.**

- Fuel, water and some stores. globalsecurity.org, https://www.globalsecurity.org/military/world/russia/1559v.htm: "They have only a minimal dry cargo/stores replenishment capability." Medium.
- Method: alongside ("траверзным способом"), which "allowed performing cargo operations in a high sea state" (globalsecurity.org). Gear: two 3 t booms and three 3.2 t cranes (ru.wikipedia, citing Kuzin and Nikolsky, 1996, p. 273).
- Missiles and ammunition: not found. No source lists ammunition as cargo.
- Ships at once: not found.

**Cargo capacity.** ru.wikipedia and en.wikipedia, both citing Kuzin and Nikolsky, *Военно-Морской флот СССР 1945–1991* (1996), p. 273:

- Fuel oil 8,250 t, diesel 2,050 t, jet fuel 1,000 t. Worked out: 11,300 t of fuel.
- Drinking water 1,000 t, boiler water 450 t, lubricating oil 250 t.
- Dry cargo 220 t and provisions 220 t (ru.wikipedia).
- Ammunition: not found.
- Medium.

### ir_aor_delvar: Delvar-class coastal support ship

The Delvar class are small coastal lighters, not fleet replenishment ships. Sources do not agree on each ship's role.

**Price.** Not found.

**Build time.** Not found for any ship. Karachi Shipyard & Engineering Works in Pakistan built the class. en.wikipedia, "Delvar-class vessel", https://en.wikipedia.org/wiki/Delvar-class_vessel, citing *IHS Jane's Fighting Ships 2015–2016*, p. 393, gives 1980–82. globalsecurity.org, https://www.globalsecurity.org/military/world/iran/delvar.htm: "Completed 1978-82". Military Periscope gives Daylam as 1978 and Souru as 1982. Medium.

**Crew.** 20 (en.wikipedia, citing Jane's; globalsecurity.org). Medium.

**What it carries and transfers.**

- Roles. globalsecurity.org: Delvar and Chiroo "munitions lighter"; Dayer and Sirjan "water tanker"; Charak and Souru "cargo lighter"; Dilim "cargo lighter / Water tanker?".
- en.wikipedia codes Delvar and Sirjan AEL (ammunition lighter). It codes Charak, Chiroo and Souru AKL (cargo lighter). It codes Deylam and Dayer AWI, a code it does not explain. Military Periscope codes Daylam AWT (water tanker).
- Sources differ on Sirjan and Chiroo.
- globalsecurity.org: "they can be used as mineplanters".
- Replenishment at sea, missiles, ships at once: not found.

**Cargo capacity.** Not found. Deadweight 777 t and gross tonnage 904 (en.wikipedia, citing Jane's). Medium.

### Proposed rows for tools/costs.csv

```
usn_aoe_sacramento,66,USD,1961,medium,estimated cost when Congress authorised AOE-1 in the FY1961 budget; seen through search summaries of Baker "USS Sacramento (AOE-1)" USNI Proceedings Sep 1964
rn_ao_leaf,5,GBP,1973,medium,merchant tanker price; 4-ship order of 30 Apr 1973 by John Hudson Fuel & Shipping valued at about £20m; construction loans of £4.30m and £4.36m; MoD chartered rather than bought (historicalrfa.org Appleleaf and Bayleaf pages)
usn_ao_t2,3,USD,1944,medium,"just over $3 million" each to build 1943-45 (FreightWaves 27 Oct 2020); SS Schenectady $2.7m (Wikipedia infobox)
```

Not found: usn_ae_kilauea, wp_vt_boris_chilikin, ir_aor_delvar.

### Gaps in supply ships

- Kilauea price. Leads: Navy SCN budget books and Armed Services hearings for FY1965, FY1966 and FY1968.
- A Sacramento price read directly from the 1964 Proceedings article or a budget document.
- Leaf charter rates. Lead: Hansard written answers, 1978–86.
- Fuel capacity in tonnes for the Leaf class, Sacramento and the T2.
- Ships served at once for Kilauea and Boris Chilikin.
- Any price, build dates or cargo figure for the Delvar class. Lead: Jane's Fighting Ships of the early 1980s.

## Cruising speeds, second pass

A ship's economical cruising speed is the speed at which its longest published range is given. "nm" means nautical miles and "kt" means knots.

Navypedia pages were read on the mirror at myownonpmirror.com, because navypedia.org returned errors. Navypedia gives range as "Endurance, nm(kts)", for example "9600(16)" means 9,600 nm at 16 kt. Navypedia does not cite sources on its pages.

| Key | Class | Range at speed | Cruising speed (kt) | Source | Confidence |
|---|---|---|---|---|---|
| rn_ss_oberon | Oberon (1957 design) | 9,000 nm at 12 kt surfaced (Navypedia). 10,350 nm "at surface cruising speed", speed not given (en.wikipedia) | 12 | Navypedia, "Oberon submarines (1957)", https://myownonpmirror.com/ships/uk/brit_ss_oberon60.html; en.wikipedia, "Oberon-class submarine" | low |
| usn_msc_adjutant | Bluebird and Adjutant coastal minesweepers | 2,500 nm at 10 kt | 10 | Navypedia, "Bluebird coastal minesweepers (1953–1961)", https://myownonpmirror.com/ships/usa/us_ms_bluebird.html | medium |
| usn_mso_aggressive | Aggressive ocean minesweepers | 2,400 nm at 12 kt | 12 | Navypedia, "Aggressive ocean minesweepers (1953–1958)", https://myownonpmirror.com/ships/usa/us_ms_aggressive.html | medium |
| plan_ff_jianghu1 | Jianghu I (Type 053H) | 3,000 nm at 18 kt (Navypedia). 4,000 nm for the whole Type 053 family, speed not given (en.wikipedia) | 18 | Navypedia, "Changsha frigates (project 053H, 1974–1980)", https://myownonpmirror.com/ships/china/ch_es_changsha.html; en.wikipedia, "Type 053H frigate" | low |
| plan_dd_luda1 | Luda (Type 051) | 2,970 nm at 18 kt (Navypedia). en.wikipedia gives the same "2,970 miles" with no speed | 18 | Navypedia, "Jinan destroyers (1971–1987)", https://myownonpmirror.com/ships/china/ch_dd_jinan.html; en.wikipedia, "Luda-class destroyer" | medium |
| usn_cv_forrestal_75 | Forrestal | 8,600 nm at 18 kt (GAO, all conventional carriers). Navypedia 12,000 nm at 20 kt. seaforces.org 8,000 nm at 20 kt | 18 | GAO/NSIAD-98-1 (1998), table III.3, cited in carriers.md; Navypedia and seaforces.org, cited in carriers.md | high for GAO |
| usn_cv_kitty_hawk | Kitty Hawk | 8,600 nm at 18 kt (GAO, all conventional carriers). Navypedia 12,000 nm at 20 kt | 18 | GAO/NSIAD-98-1 (1998), table III.3; Navypedia; both cited in carriers.md | high for GAO |
| usn_cv_america_79 | America | 8,600 nm at 18 kt (GAO, all conventional carriers). Navypedia 12,000 nm at 20 kt for the Kitty Hawk class | 18 | GAO/NSIAD-98-1 (1998), table III.3; Navypedia; both cited in carriers.md | high for GAO |
| usn_cvn_enterprise | Enterprise | No range limit from fuel. Navy presence planning uses a "standard fixed transit speed of 14 knots" for all carriers. GAO's West Coast to Persian Gulf example uses "a sustained speed of 28 knots" | 14 (standard transit); 28 (sustained high-speed transit) | GAO/NSIAD-98-1 (1998), section 2.1.3.2, footnote 15, and executive summary 0:4.1, https://www.govinfo.gov/content/pkg/GAOREPORTS-NSIAD-98-1/html/GAOREPORTS-NSIAD-98-1.htm | high |
| usn_cvn_nimitz | Nimitz | No range limit from fuel. Same GAO figures: 14 kt standard transit, 28 kt sustained in the Persian Gulf example. Stuart Slade: a nuclear carrier's sustained speed "is close to the ships maximum speed (say 30 knots)" | 14 (standard transit); 28 (sustained high-speed transit) | GAO/NSIAD-98-1 (1998), as for Enterprise; Slade, "Speed Thrills III", NavWeaps, https://navweaps.com/index_tech/tech-028.php | high for GAO; low for Slade |
| rn_cv_centaur | Hermes | 7,000 nm at 18 kt | 18 | en.wikipedia infobox, cited in carriers.md | medium |
| rn_cvs_invincible | Invincible | 7,000 nm at 18 kt | 18 | en.wikipedia infobox and Navypedia, cited in carriers.md | medium |
| ara_cv_veinticinco_de_mayo | Veinticinco de Mayo | 12,000 nm at 14 kt | 14 | Secondi and en.wikipedia "Colossus-class aircraft carrier", cited in carriers.md | medium |
| wp_takr_kiev | Kiev (Project 1143) | 8,000 nm at 18 kt (7,160 nm at 18 kt for Novorossiysk) | 18 | Navypedia, cited in carriers.md | medium |
| wp_pkr_moskva | Moskva (Project 1123) | 4,900 nm at 19.5 kt (ru.wikipedia). 6,000 nm at 18 kt (Navypedia). 9,000 nm at 15 kt (en.wikipedia) | 19.5 (ru.wikipedia); 18 (Navypedia); 15 (en.wikipedia) | cited in carriers.md | medium |
| usn_lst_newport | Newport | 2,500 nm at 14 kt (en.wikipedia). 14,250 nm at 14 kt (Navypedia). The ranges differ a lot; the speed agrees | 14 | en.wikipedia, "Newport-class tank landing ship"; Navypedia, "Newport tank landing ships (1969–1972)", https://myownonpmirror.com/ships/usa/us_aws_newport.html | medium for speed; low for range |
| usn_lka_charleston | Charleston | 9,600 nm at 16 kt | 16 | Navypedia, "Charleston amphibious cargo ships", https://myownonpmirror.com/ships/usa/us_aws_charleston.html. en.wikipedia and FAS give no range | low |
| usn_lpd_austin | Austin | 7,700 nm at 20 kt | 20 | Navypedia, "Austin amphibious transport-docks (1965–1971)", https://myownonpmirror.com/ships/usa/us_aws_austin.html. en.wikipedia and FAS give no range | low |
| usn_lha_tarawa | Tarawa | 10,000 nm at 20 kt. Both sources agree | 20 | en.wikipedia, "Tarawa-class amphibious assault ship"; Navypedia, https://myownonpmirror.com/ships/usa/us_aws_tarawa.html | medium |
| rn_lsl_roundtable | Round Table (Sir Lancelot) | 8,000 nm at 15 kt (Navypedia). 9,200 nm at 15 kt for Sir Lancelot (en.wikipedia) | 15 | Navypedia, "Sir Lancelot logistic landing ships (1964–1968)", https://myownonpmirror.com/ships/uk/brit_aws_sir_lancelot.html; en.wikipedia, "RFA Sir Lancelot (L3029)" | medium |
| rn_lpd_fearless | Fearless | 5,000 nm at 20 kt | 20 | Navypedia, "Fearless assault ships (1965–1967)", https://myownonpmirror.com/ships/uk/brit_aws_fearless.html. en.wikipedia gives no range | low |
| wp_bdk_ropucha | Ropucha (Project 775) | 6,000 nm at 12 kt and 3,500 nm at 16 kt (ru.wikipedia). 6,100 nm at 15 kt (en.wikipedia) | 12 (ru.wikipedia); 15 (en.wikipedia) | ru.wikipedia, "Большие десантные корабли проекта 775"; en.wikipedia, "Ropucha-class landing ship" | medium |
| wp_bdk_alligator | Alligator (Project 1171) | 4,800 nm at 16 kt. ru.wikipedia and Navypedia agree | 16 | ru.wikipedia, "Большие десантные корабли проекта 1171"; Navypedia, "BDK-10 (project 1171)", https://myownonpmirror.com/ships/russia/ru_ls_bdk10.html | medium |
| wp_bdk_ivan_rogov | Ivan Rogov (Project 1174) | 7,500 nm at 14.5 kt (ru.wikipedia). 7,500 nm at 14 kt (en.wikipedia). 12,500 nm at 14 kt (Navypedia) | 14 | ru.wikipedia, "Большие десантные корабли проекта 1174"; en.wikipedia, "Ivan Rogov-class landing ship"; Navypedia, https://myownonpmirror.com/ships/russia/ru_ls_ivan_rogov.html | medium |
| plan_lst_yukan | Yukan (Type 072) | 3,000 nm at 14 kt. en.wikipedia and Navypedia agree | 14 | en.wikipedia, "Type 072 landing ship"; Navypedia, "Yuntaishan tank landing ships (project 072)", https://myownonpmirror.com/ships/china/ch_ls_yuntaishan.html | medium |
| usn_aoe_sacramento | Sacramento | "10.000 at 17 knots" and "6.000 at 25 knots", in miles of unstated kind. The page gives no source. Wikipedia, FAS and shipscribe.com give no range | 17 | Los Barcos de Eugenio, "TAOE-1 Sacramento", https://www.losbarcosdeeugenio.com/barcos/en/us/usn_TAOE1.html | low |
| rn_ao_leaf | Leaf (support tanker) | not found. Speeds only: 14 kt (en.wikipedia infobox); 15 kt, 16.5 kt maximum, for the 1979–1984 ships (rfanostalgia.org) | not found | en.wikipedia, "Leaf-class tanker"; ships.rfanostalgia.org, "3rd Leafs" | — |

Notes:

- The Oberon figure of 12 kt is also Navypedia's top surfaced speed. The range at 12 kt is what Navypedia prints, but a true economical speed is probably lower. The Wikipedia figure of 10,350 nm gives no speed.
- The GAO figures for conventional carriers are from the 1990s and apply to all conventional carriers.
- For nuclear carriers, 14 kt is a planning speed, not a fuel limit. GAO says both carrier types "can transit to crisis areas at the same top speed".
- The Sacramento figure is from one unsourced web page. Treat it as a lead, not a fact.
- Navypedia and en.wikipedia ranges for the Newport differ by a factor of almost 6. One is probably wrong.

Not found: rn_ao_leaf. Leads: Jane's Fighting Ships of the early 1980s, and historicalrfa.org ship pages.
