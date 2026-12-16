# Shore installations: prices, build times, crews and counts

This file gives sourced figures for the game's coastal guns, anti-aircraft missile (SAM) sites, shore anti-ship missile batteries and radars, so they can become catalogue rows. It also covers two things the game lacks: fixed seabed sonar arrays (SOSUS) and controlled minefields fired from the shore.

Amounts are in the currency and year the source gives. Confidence follows `tools/costs.csv`:

- **high**: a cited figure for that exact item.
- **medium**: commonly quoted, or derived from a cited total.
- **low**: an analogue or an estimate by ratio.
- **guess**: no source; a best guess to make the item buyable.

Two sources carry most of the prices:

- **CIA price catalogue.** CIA, *Exports of Communist Military Equipment to Less Developed Countries: A Catalog of Prices*, ER H 70-3, February 1970 (CIA-RDP79S01091A000200030011-5). It lists Soviet export list prices in US dollars, by year of agreement and buyer. It warns that the prices "bear no known relation to production costs". The mod already uses Soviet export prices, for example the SA-2 site and the Komar boat.
- **SIPRI register.** The SIPRI Arms Transfers Database gives order years, delivery years, numbers and some deal values. It also gives a trend-indicator value (TIV) for each system. SIPRI bases the TIV on unit production costs, in 1990 US dollars, but it is a measure of volume, not a price paid. Below, a TIV is used only to scale a sourced price to a similar system, and every such figure is marked low.

Related files, not repeated here:

- `tools/research/coastal-defence.md`: coastal orders of battle, batteries per 100 km of coast, the Soviet coastal missile regiment, SAM sites at ports and cities.
- `tools/research/prices-radars.md`: the AN/TPS-43 price.
- `tools/research/prices-weapons-2.md`: missile prices and delivery times for SA-2, SA-3, SA-6, Hawk, Rapier and Roland.
- `tools/research/build-times.md`: build times for the Exocet, HY-2 and Silkworm shore batteries.
- `tools/research/crews.md`: SA-6 battery crew.

## Summary

- **Proposed prices:** 31 units.
  - High, 4: SA-2 modernised site, P-35, P-15 and SON-9 radars.
  - Medium, 5: ERSTA gun, Skyguard, P-10, FPS-6 and TPS-63.
  - Low, 17: priced from an analogue or scaled by SIPRI's TIV.
  - Guess, 5: the 4.5-inch gun, and the HY-1, HY-3, HY-4 and Redut launchers. No source gives a price for any of them.
- **Build times:** SIPRI order and delivery years give 12 months for most Soviet systems, 12 for Nike, 36 for SA-11 and 60 for the ERSTA gun.
- **Game models differ in scale.** Guns, missile launchers and short-range SAM vehicles are one weapon each. The Nike, SA-5, SA-10, SA-11 and SA-2 sites are whole batteries or battalions. The SA-5 site holds two battalions.
- **Three "radar" units have no radar.** The NATO early-warning stations and Cobra Dane carry only crew eyes. They are targets, not sensors.
- **Best new counts:**
  - Sweden: 90 guns of 7.5 cm, 18 of 12 cm, 6 of 10.5 cm and about 100 controlled-mine units.
  - Finland: 56 turret guns of 100 mm in 14 batteries.
  - Norway: 10 controlled minefields, 16 turret guns of 75 mm and 8 of 120 mm.
  - USSR: 19 Redut battalions in 1988.
  - Yugoslavia: 85 SM-4-1 130 mm coastal guns and 7 Rubezh launchers.
  - East Germany: 10 Rubezh launchers.
  - Japan: 6 Nike and 8 Hawk groups.
  - West Germany: 36 Hawk batteries.
- **SOSUS:** the US had 22 installations by 1974 and 36 by 1981. Each shore station had about 100 people. Arrays heard noisy boats at hundreds of miles. A 1980 account gives a fix within 50 nautical miles.
- **Controlled minefields:** a group of 4 to 8 mines was fired by hand or automatically from a shore station. One mine was enough to disable a ship.

## What the game models

Each game unit is one land unit ini file in `StreamingAssets/original/land_units`. Nations come from each unit's `_variants.ini` file.

### Coastal and field guns

| Key | Weapon in the ini | Barrels | Rounds | Nations in the game |
|---|---|---|---|---|
| nv_130mm_coastal_artillery | 130 mm B-13 in a shielded mount, in a revetment | 1 | 200 | Vietnam |
| nv_coastal_artillery | British 4.5-inch (113 mm) QF gun | 1 | 200 | Vietnam |
| fin_100_56_TK | 100 mm D-10 gun in a T-55 turret on a fixed base | 1 | 200 | Finland |
| swe_ersta | 120 mm ERSTA turret gun | 1 | 800 | Norway |
| arg_arty_mod_56 | 105 mm OTO Melara Model 56 pack howitzer | 1 | 100 | Argentina, Italy |

Each gun ini is one gun. The mod should count guns, and size batteries by the nation's guns per battery.

### Surface-to-air missiles

| Key | What the ini holds | Missiles on hand | Nations in the game |
|---|---|---|---|
| usa_sam_site_nike_hercules | 12 launchers; TPS-27 and HIPAR search radars; 2 target-tracking and 4 missile-tracking radars; 2 guns of 75 mm | 36 | US |
| wp_sam_site_sa-5 | 12 launchers; 2 Square Pair guidance radars; Bar Lock and Tall King search radars | 36 | USSR |
| wp_sa-5_launcher | 1 launcher; no radar; no magazine | 0 | USSR |
| wp_sam_site_sa-10 | 12 tubes; 2 Tin Shield search radars and 1 Big Bird radar, which the game uses to guide the missiles | none listed | USSR |
| wp_sa-10_tel | 1 launcher vehicle; no radar | 0 | USSR |
| wp_sa-4_launcher | 1 launcher; no radar | 0 | USSR, East Germany, Czechoslovakia, Poland |
| wp_sa-8_launcher | 1 vehicle with its own search and tracking radar | 18 (6 on the vehicle, 12 on a loader) | USSR, Poland, Syria, India |
| wp_sam_site_sa-11 | 9 launchers with their own radars; Tube Arm and Flat Face B search radars; 3 ZU-23 guns | 48 | USSR |
| wp_sam_site_sa-11_small | 3 launchers; Tube Arm radar | 16 | USSR |
| wp_sa-11_launcher | 1 launcher with its own radar | 4 | USSR |
| wp_sa-13_launcher | 1 vehicle with a range-only radar | 8 | USSR, Poland, Syria, India |
| jsdf_sam_type81 | 1 Type 81 launcher; no radar | 12 (4 on the launcher, 8 on a loader) | Japan |
| nato_sam_skyguard | 1 launcher with Aspide missiles and its own Mk 95 radar | 8 | Egypt, Greece, Italy, Taiwan, Spain, Switzerland, Thailand |
| wp_sam_site_sa-2_modernized | 6 launchers; Spoon Rest search and Fan Song E guidance radars | 18 | USSR, Poland, Syria, India |

The game also has separate radar units that complete the launcher-only items: `wp_sa-4_pathand`, `wp_sa-5_squarepair`, `wp_sa-10_flaplid` and `wp_sa-11_radar`.

### Shore anti-ship missiles

| Key | What the ini holds | Missiles | Nations in the game |
|---|---|---|---|
| pla_hy-1_launcher | 1 launcher; no radar | 4 HY-1 | China, Iran, Iraq, North Korea |
| pla_hy-3_launcher | 1 launcher; no radar | 2 HY-3 | China |
| pla_hy-4_launcher | 1 launcher; no radar | 4 HY-4 | China, Iran |
| wp_asc_redut | 1 Redut (SSC-1B Sepal) launcher with its own Plinth Net radar | 1 SS-N-3B | USSR |

### Radars

| Key | What the ini holds | Nations in the game |
|---|---|---|
| wp_p-14_radar | Tall King search radar and a radar-signal receiver | USSR |
| wp_p-35_radar | Bar Lock search radar and a receiver | USSR |
| wp_p-15_radar | Flat Face A search radar and a receiver | USSR |
| wp_p-18_radar | Spoon Rest search radar and a receiver | USSR |
| wp_p-19_radar | Flat Face B search radar and a receiver | USSR |
| wp_p-10_radar | Knife Rest search radar and a receiver | USSR |
| nato_fps-20_radar | AN/FPS-20 search radar | US, Philippines |
| nato_fps-6_radar | AN/FPS-6 height-finding radar | US, Philippines |
| nato_tps-27_radar | AN/TPS-27 3D search radar | US, UK, West Germany, Belgium, Denmark, Italy, Spain |
| usa_radar_tps-63 | AN/TPS-63 search radar | US, Israel, Egypt, Jordan, Kuwait, Morocco, South Korea, Turkey |
| nato_ewr_station | Buildings only: no radar, only crew eyes | NATO nations |
| nato_large_ewr_station | Buildings only: no radar | US, UK |
| us_cobra_dane_ewr | Buildings only: no radar | US |
| wp_son-9 | Fire Can gun-laying radar | USSR, Vietnam |

### Anti-aircraft guns

| Key | Weapon | Barrels |
|---|---|---|
| nato_aaa_gdf | Oerlikon GDF twin 35 mm | 2 |
| wp_aaa_61K | 37 mm 61-K | 1 |
| nv_s-60 | 57 mm S-60 | 1 |
| nv_ks-19 | 100 mm KS-19 | 1 |
| nv_bofors | 40 mm Bofors L/60 | 1 |
| usa_aaa_vulcan | 20 mm M168 Vulcan | 1 |

## Per-unit table

Build months are from order to first delivery, from SIPRI order and delivery years unless marked. "One item" says what one catalogue item stands for.

### Coastal and field guns

| Key | What it is | Price (millions) | Year | Currency | Confidence | Build months | Crew | One item | Source |
|---|---|---|---|---|---|---|---|---|---|
| nv_130mm_coastal_artillery | Soviet 130 mm B-13 naval gun on a shore mount. 1,199 built 1935–54. Used by the USSR, China, Poland, Egypt, Indonesia and Finland. No source names Vietnam | 0.0497 | 1967 | USD | low | 12 | 11 | 1 gun. Soviet batteries had 4 | Price: CIA catalogue, M-46 130 mm field gun, Iraq. SIPRI gives the SM-4-1 130 mm coastal gun the same TIV (0.65) as the M-46. Build: SIPRI SM-4-1 orders, 0–12 months for 8 buyers. Crew: B-13 "1+10" (Wikipedia). Battery: batteries No. 22 and 317 each had "four 130mm B-13" (TracesOfWar) |
| nv_coastal_artillery | British 4.5-inch (113 mm) QF gun on a shore mount | 0.0497 | 1967 | USD | guess | 12, guess | 11, guess | 1 gun | No source shows 4.5-inch shore guns in Vietnam. Price, build and crew as the 130 mm gun |
| fin_100_56_TK | T-55 turret with a 100 mm D-10 gun on a concrete base. Finland bought 56 turrets; in service 1969–2012 | 0.103 | 1967 | USD | low | 12, guess | 9 | 1 turret. Finnish batteries had 4 | Price: CIA catalogue, T-54 tank, Morocco; the whole tank whose turret it reuses, so a ceiling. Crew: "1 + 8"; make-up: "14 sea fortresses, each one equipped with 4 such turrets" (Wikipedia, 100 56 TK) |
| swe_ersta | Bofors 12 cm m/70 ERSTA automatic turret gun. Sweden 18 (1976–2000), Norway 8 (1989–2001) | 10.9 | 1981 | USD | medium | 60 | 12 | 1 gun. Batteries of 3 (Sweden), 2 or 3 (Norway) | Price: Norway's "NOK500 m deal (incl installation; offsets 100%)" for 8 (SIPRI), at 5.73 kroner to the dollar, the 1981 average (OECD via FRED): 500 ÷ 8 ÷ 5.73. Build: ordered 1981, delivered 1986–89 (SIPRI). Crew: 12 a gun, 3 in the turret (Wikipedia, 12 cm m/70) |
| arg_arty_mod_56 | OTO Melara 105 mm Model 56 pack howitzer. More than 2,500 built from 1957. Argentina bought 84 in 1970 | 0.034 | 1967 | USD | low | 12 | 7 | 1 gun | Price: M-46 price × SIPRI TIV ratio 0.45 ÷ 0.65. Build: Argentina ordered 1970, delivered 1971–72; Australia and Bangladesh 0–12 months (SIPRI). Crew: 7 (Wikipedia) |

### Surface-to-air missiles

SIPRI ratios for Soviet systems scale the SA-2 battalion price already in `tools/costs.csv` ($2.9m in 1966) by TIV over the S-75's TIV of 17.87. Western systems scale the Hawk battery ($30m in 1979, TIV 25).

| Key | What it is | Price (millions) | Year | Currency | Confidence | Build months | Crew | One item | Source |
|---|---|---|---|---|---|---|---|---|---|
| usa_sam_site_nike_hercules | MIM-14 Nike Hercules battery. US Army 1958–83; Norway, Denmark, Greece, Turkey, West Germany, Netherlands, Belgium, Italy, Japan, Taiwan, South Korea | 42 | 1979 | USD | low | 12 | 109 | 1 battery of 12 launchers (the common US layout of 3 sections) | Price: Hawk battery × TIV 35 ÷ 25. Build: Norway, Denmark, Greece, Turkey, Japan, South Korea 12 months; West Germany 24; Netherlands 48 (SIPRI). Crew: "The site had a crew of 109 officers and men" (Wikipedia, Project Nike); medium |
| wp_sam_site_sa-5 | S-200 (SA-5) site of 2 battalions. From 1967; exported 1982–88 to Syria, Libya, East Germany, Poland, Czechoslovakia, North Korea, India | 11.4 | 1966 | USD | low | 12 | not found | 1 site = 2 battalions of 6 launchers and 1 Square Pair each | Price: 2 × SA-2 battalion × 35 ÷ 17.87. Make-up: a battalion has "6 пусковых установок" and one guidance radar (ru.wikipedia, С-200). Build: Syria 0 months, Libya, Poland, Czechoslovakia, India 12, East Germany 24, North Korea 36 (SIPRI) |
| wp_sa-5_launcher | One S-200 launcher | none | | | | | | Not for sale alone | Part of a site; the game gives it no radar and no missiles |
| wp_sam_site_sa-10 | S-300P (SA-10) site. In service from about 1979–82; first export Bulgaria 1988 | 6.1 | 1966 | USD | low | 12 | not found | 1 site of 12 tubes (3 launchers of 4) | Price: SA-2 battalion × 37.5 ÷ 17.87. Build: Bulgaria ordered 1988, delivered 1989 (SIPRI). The game site carries its own Big Bird radar, which guides its missiles |
| wp_sa-10_tel | One S-300P launcher vehicle | none | | | | | | Not for sale alone | Part of a site |
| wp_sa-4_launcher | 2K11 Krug (SA-4) twin launcher. East Germany, Czechoslovakia, Poland, Bulgaria, Hungary | 5.7 | 1966 | USD | low | 12 | not found | Sell as a battery: 3 launchers and 1 `wp_sa-4_pathand` radar | Price per battery: SA-2 battalion × 35 ÷ 17.87; SIPRI's unit of count for Krug is not stated, so this may be per launcher or per battery. Make-up: "Each battery has three twin launchers, one PAT HAND radar, and one loader vehicle" (FM 100-2-3, 1991). Build: 0–24 months for 5 buyers (SIPRI) |
| wp_sa-8_launcher | 9K33 Osa (SA-8) vehicle with its own radar. From 1971; Algeria, Angola, Bulgaria, Czechoslovakia, East Germany, Iraq, Syria, India | 1.6 | 1966 | USD | low | 18 | 3 | 1 vehicle. Batteries of 4 | Price: SA-2 battalion × 10 ÷ 17.87. Make-up: "five batteries of 4 TELARs each" (FM 100-2-3). Crew: 3 (FM 100-2-3); Wikipedia gives 5 for the later Osa-AKM. Build: 0–48 months, middle 18 (SIPRI) |
| wp_sam_site_sa-11 | 9K37 Buk (SA-11) battalion. From 1980; Syria 1983, Yugoslavia 1987 | 8.1 | 1966 | USD | low | 36 | 24 on the launchers; rest not found | 1 battalion: 6 launchers with radars and 3 loader-launchers, as the game's 9 | Price: SA-2 battalion × 50 ÷ 17.87, using the later Buk-1M TIV. Make-up and crew of 4 a launcher (Wikipedia, Buk). Build: Syria 1983→1986, Yugoslavia 1987→1990 (SIPRI) |
| wp_sam_site_sa-11_small | Buk battery | 2.7 | 1966 | USD | low | 36 | 8 on the launchers | 1 battery: 2 launchers with radars and 1 loader-launcher | One third of the battalion |
| wp_sa-11_launcher | One Buk launcher | none | | | | | | Not for sale alone | Use the battery or battalion |
| wp_sa-13_launcher | 9K35 Strela-10 (SA-13) vehicle. From 1976; 11 buyers 1984–86 | 0.2 | 1966 | USD | low | 12 | 3 | 1 vehicle. Platoons of 4 | Price: SA-2 battalion × 1.25 ÷ 17.87. Make-up: "A platoon of four SA-13 TELARs" (FM 100-2-3). Build: 0–12 months for 11 buyers (SIPRI) |
| jsdf_sam_type81 | Type 81 (Tan-SAM) short-range SAM, Toshiba, from 1981. Japan only | 6.6 | 1982 | USD | low | 10, guess | 15 a fire unit | 1 fire unit, count 2: 2 launchers and 1 radar vehicle | Price: as the Roland fire unit in `tools/costs.csv`, a short-range SAM fire unit of the same years. Make-up: one radar and fire-control vehicle and two launchers (ja.wikipedia). Crew: "a total crew of fifteen men" (en.wikipedia) |
| nato_sam_skyguard | Oerlikon Skyguard radar with Sparrow or Aspide launchers (Greek Velos, Egyptian Amoun, Italian Spada) | 4.9 | 1983 | USD | medium | 12 | not found | 1 Skyguard system. The real system also has 2 twin 35 mm guns and a second launcher | Price: Greece, 20 systems, "Part of $98 m deal" (SIPRI). Build: Greece 1983→1984; Egypt and Taiwan 24–36 (SIPRI) |
| wp_sam_site_sa-2_modernized | S-75M (SA-2) battalion | 1.625 | 1961 | USD | high | 18, guess | 60, guess | 1 battalion of 6 launchers | Price: "SA-2 firing battalion 1,625,000 1961 Indonesia. Price includes six launchers per battalion, fire control, and radar but does not include missiles" (CIA catalogue). Build and crew: as `wp_sam_site_sa-2` |

The SA-2 figure differs from the existing `wp_sam_site_sa-2` row ($2.9m in 1966, which keeps spares). Both are sourced; the CIA list price is the cleaner match for a site without missiles.

### Shore anti-ship missiles

| Key | What it is | Price (millions) | Year | Currency | Confidence | Build months | Crew | One item | Source |
|---|---|---|---|---|---|---|---|---|---|
| pla_hy-1_launcher | Chinese copy of the Soviet P-15 (Styx) on a shore launcher. North Korea ordered 6 systems in 1968 | 1 | 1985 | USD | guess | 12 | 8, guess | 1 launcher. Batteries of 4 | Price: as the HY-2 launcher in `tools/costs.csv`; no source. Build: North Korea ordered 1968, delivered 1969–71 (SIPRI). Battery: "12 batteries of 4 launchers each" (CIA, Iran's Silkworm, 1987) |
| pla_hy-3_launcher | HY-3 (C-301) ramjet missile on a shore launcher. "does not appear to have been deployed in significant numbers" (ausairpower) | 1 | 1985 | USD | guess | none | 8, guess | 1 launcher | No source. Service date not found |
| pla_hy-4_launcher | HY-4 (C-201) missile on a shore launcher. "exported during the 1990s", Iran "a major recipient" (ausairpower) | 1 | 1985 | USD | guess | none | 8, guess | 1 launcher | No source. Mainly after 1985 |
| wp_asc_redut | 4K44 Redut (SSC-1B Sepal) self-propelled launcher with the P-35 missile. Adopted 1966; Syria 6, Vietnam 1 | 1 | 1980 | SUR | guess | 12 | 5 | 1 launcher. Batteries of 3, battalions of 15–18 | Price: as the Rubezh row in `tools/costs.csv`; SIPRI gives both the same TIV of 15. Crew: "commander, driver, 3 operators" (missilery.info). Make-up: "batteries of 3 AP, five - six batteries (15 - 18 AP) make up a battalion" (missilery.info). Build: Vietnam 1979→1980, Syria 1986→1987 (SIPRI) |

### Radars

| Key | What it is | Price (millions) | Year | Currency | Confidence | Build months | Crew | One item | Source |
|---|---|---|---|---|---|---|---|---|---|
| wp_p-14_radar | P-14 Lena (Tall King) VHF early-warning radar. 731 built 1959–76 | 0.336 | 1966 | USD | low | 12 | 5 | 1 radar | Price: as the P-35, a large early-warning radar of the same years (CIA catalogue). Crew: "operated by a crew of five" (Wikipedia, P-14). Build: East Germany, Syria, Yugoslavia 12 months; Egypt 24 (SIPRI) |
| wp_p-35_radar | P-35 Saturn (Bar Lock) search radar | 0.336 | 1966 | USD | high | 12 | 8 | 1 radar | Price: $335,714, Iraq 1966 (CIA catalogue, table 3). Crew: "Экипаж — 8 чел." (ru.wikipedia). Build: 0–24 months for 7 buyers (SIPRI) |
| wp_p-15_radar | P-15 (Flat Face A) low-level search radar, from 1955 | 0.089 | 1966 | USD | high | 12 | 20, guess | 1 radar | Price: $89,034, Iraq 1966 (CIA catalogue). Build: 0–24 months for 15 buyers (SIPRI) |
| wp_p-18_radar | P-18 (Spoon Rest D) VHF search radar, from 1971 | 0.089 | 1966 | USD | low | 12 | 7 | 1 radar | Price: as the P-15, a small mobile search radar. Crew: "Расчет — 7 чел." (ru.wikipedia) |
| wp_p-19_radar | P-19 (Flat Face B), from 1974 | 0.089 | 1966 | USD | low | 12 | 20, guess | 1 radar | Price: as the P-15; SIPRI lists the P-19 as a P-15 version. Build: P-19 deliveries 0–24 months (SIPRI) |
| wp_p-10_radar | P-10 (Knife Rest) VHF search radar, from 1953 | 0.0643 | 1960 | USD | medium | 12 | 20, guess | 1 radar | Price: P-8 (Knife Rest A), its predecessor: $64,316, Iraq 1960 (CIA catalogue). Build: Egypt, North Korea 12 months (SIPRI) |
| wp_son-9 | SON-9 (Fire Can) gun-laying radar | 0.145 | 1960 | USD | high | 12 | 20, guess | 1 radar. It directs 4 to 8 guns | Price: $145,160, Iraq 1960 (CIA catalogue). Build: 0–12 months for most of 30 buyers (SIPRI) |
| nato_fps-20_radar | AN/FPS-20 long-range search radar, Bendix; over 200 deployed | 1.9 | 1977 | USD | low | 12 | 20, guess | 1 radar | Price: FAA ARSR-3 long-range radar, "27 radar units at $51 million" (GAO, 28 Nov 1977). Build: Japan, India, South Korea 0–12 months (SIPRI) |
| nato_fps-6_radar | AN/FPS-6 height finder, General Electric; about 450 built 1953–60 | 0.206 | 1955 | USD | medium | 12 | 20, guess | 1 radar | Price: 36 sets for $7,421,700 in 1955, a ceiling because the contract grew (GAO B-133251, Dec 1959). Build: 12 months for most buyers (SIPRI) |
| nato_tps-27_radar | AN/TPS-27 3D search radar, Westinghouse, 1960s | 2.8 | 1980 | USD | low | 6, guess | 20, guess | 1 radar | Price and build: as the TPS-43 in `tools/costs.csv`, its replacement |
| usa_radar_tps-63 | AN/TPS-63 search radar, Westinghouse, production from 1978 | 5.0 | 1981 | USD | medium | 18 | 20, guess | 1 radar | Price: Jordan 5 radars, "$25 m deal" (SIPRI). Egypt's 34 for $190m in 1985 gives $5.6m. Build: 12–48 months for 6 buyers, middle 18 (SIPRI) |
| nato_ewr_station | NATO early-warning station | 1.3 | 1965 | GBP | medium | 21 | 89 | A fixed national site, not a radar for sale | NADGE "budgeted at £110M" for about 85 stations (Marconi radar history). Build: Norwegian stations installed from 1960, handed over end of 1961. Crew: US coastal stations "4 officers and 85 enlisted men" (Alaska AC&W history). The NADGE year is not stated; 1965 is the middle of the programme |
| nato_large_ewr_station | Ballistic missile early-warning station (BMEWS) such as Fylingdales | 43 | 1960 | GBP | medium | 39 | not found | A fixed national site | £43m planned, UK share about £8m (Hansard, 25 Mar 1960). Build: work began 1960, opened 17 Sep 1963 |
| us_cobra_dane_ewr | AN/FPS-108 Cobra Dane, Shemya | 39.6 | 1973 | USD | medium | 48 | not found | A fixed national site | "A contract for $39.6 million was awarded to Raytheon in July 1973" (Radartutorial). In operation 1977 |

Radar crews marked "20, guess" keep the mod's present guess: "one radar running all day in shifts". The sourced crews above are for one shift on the set. A full US coastal station of the 1950s had 89 people for one radar.

### Anti-aircraft guns

No navy-planning or coastal-defence source found counts anti-aircraft guns per port or base. The only port cases are in `coastal-defence.md`: Kharg Island in 1984 had 8 twin 35 mm batteries, and Port Stanley in 1982 had 2 batteries of 6 guns of 35 mm. The guns do not need a sizing rule of their own. If they are sold, these prices exist:

| Key | Price | Source |
|---|---|---|
| nv_s-60 | $87,000 in 1962, with fire-control radars; $35,700 in 1961 without | CIA catalogue, Indonesia |
| nv_ks-19 | $52,080 in 1961 | CIA catalogue, Indonesia |
| wp_aaa_61K | probably $8,365 to $10,737, 1958–62 | CIA catalogue; the gun's name is lost in the scan |
| nato_aaa_gdf | not found | Swiss parliament records not reached |

## Counts by nation

Figures new to this file. `coastal-defence.md` holds the earlier counts. "Secondary" marks encyclopaedia, museum and specialist web sources.

### Coastal guns

| Nation | Count | Year | Source |
|---|---|---|---|
| Sweden | 90 turret guns of 7.5 cm in 30 batteries of 3 | built 1962–75 | sv.wikipedia, 7,5 cm tornpjäs m/57 (secondary) |
| Sweden | 18 ERSTA 12 cm guns in 6 batteries of 3: Söderarm, Landsort, Slite, Ystad, Trelleborg, Holmögadd | 1977–83 | sv.wikipedia, 12 cm m/70 (secondary) |
| Sweden | 6 turret guns of 10.5 cm in 3 batteries of 2: Arholma, Bodskär, Nåttarö | 1960–68 | en.wikipedia, Bofors 105 mm coastal gun (secondary) |
| Sweden | 6 turret guns of 15.2 cm: 3 at Bungenäs, 3 at Hemsö | 1950s | hhogman.se (secondary) |
| Sweden | "about 60 new modern fortress" built from the 1950s | | hhogman.se (secondary) |
| Norway | 32 gun forts with ex-German guns, 5 torpedo batteries and 10 controlled minefields | late 1950s–60s | Store norske leksikon (secondary) |
| Norway | 16 Bofors 75 mm turret guns at 6 forts | 1972–83 | Store norske leksikon |
| Norway | 8 ERSTA 120 mm guns in 3 forts, ready 1989, 1992 and 1994; the 1978 plan was 23 guns in 9 batteries | 1981 order | Store norske leksikon; SIPRI |
| Finland | 56 turret guns of 100 mm in 14 batteries of 4 | from 1968–69 | en.wikipedia, 100 56 TK (secondary) |
| Finland | 130 mm turret batteries on 9 islands; gun count not given | 1984–90 | fi.wikipedia, 130 53 TK (secondary) |
| Finland | 20 M-46 130 mm guns (Finnish m/54) | 1965 order | SIPRI |
| Denmark | Stevnsfort: 2 twin 150 mm turrets. Langelandsfort: 4 single 150 mm guns | Cold War | navalgazing.net (secondary) |
| Yugoslavia | 85 SM-4-1 130 mm coastal guns, with 22 Burun fire-control radars | 1960 order | SIPRI |
| Egypt | 48 SM-4-1 130 mm coastal guns | 1962 order | SIPRI |
| Syria | 36 SM-4-1 (second-hand) | 1973 order | SIPRI |
| Romania 32, Poland 20, North Korea 12, China 10, Bulgaria 4, South Yemen 36 | SM-4-1 130 mm coastal guns | 1956–80 | SIPRI |
| USSR | Vladivostok: "90 guns in 20 batteries" | 1970s | en.wikipedia, B-13 (secondary) |
| China | "19 artillery battalions with 343 … artillery pieces" at 13 bases and ports, 4 estuaries, 3 straits and 18 islands | 1955 | en.wikipedia, PLAN Coastal Defense Force (secondary) |
| Albania | 33 coastal defence positions plus 15 probable, each with 4 bunkers | 1976 | NPIC (CIA photo-intelligence centre) |

### Coastal missiles

| Nation | Count | Year | Source |
|---|---|---|---|
| USSR | 19 Redut battalions: Baltic 6, Black Sea 5, North 3, Pacific 5 | 1988 | missilery.info (secondary) |
| USSR | 7 Sepal support sites: Pacific 3, Baltic 2, North 1, Black Sea 1. Each stores "at least eight translaunchers" | 1977 | NPIC, CIA-RDP78T05698A000100010013-2 |
| East Germany | Coastal Missile Regiment 18: 12 Rubezh launchers planned, "10 Raketenkomplexe mit je zwei Raketen" by 1990 | 1983–90 | de.wikipedia (secondary); SIPRI 3 ordered 1983 |
| Poland | 9 Sopka systems | 1963 order | SIPRI |
| Bulgaria | 6 Sopka (1962), 1 Rubezh (1984) | | SIPRI |
| Yugoslavia | 7 Rubezh | 1983 order | SIPRI |
| Syria | 6 Rubezh (1984), 6 Redut with 120 missiles (1986) | | SIPRI |
| Libya | 3 Rubezh | 1982 order | SIPRI |
| India 5, Algeria 4, Cuba 2, South Yemen 2, Romania 1 | Rubezh | 1980–88 | SIPRI |
| Egypt | 4 Sopka (1963); 6 Otomat coastal systems (1978) | | SIPRI |
| Cuba | 4 Sopka battalions operational, crates for 12 more; 2 launchers and 8 missiles a battalion | 1963 | CIA, CIA-RDP79T00429A001100010034-7 |
| North Korea | 6 HY-1 systems (1968), 9 second-hand Sopka (1968) | | SIPRI |
| North Korea | 2 coastal missile regiments, one for each fleet, at 13 hardened sites | undated | Bermudez via defencetalk (secondary) |
| China | "Seven cruise missile coastal defense sites" in the Bohai Gulf and around Shanghai | 1973 | NPIC, CIA-RDP78T05162A000300010069-3 |
| Iraq | 2 Silkworm batteries (8 launchers) from China | 1983 | CIA, China's Stake in the Iran–Iraq War, 1987 |
| Iraq | 2 sites under construction at Al Faw, each with 2 firing areas of 2 positions | 1982 | NPIC, CIA-RDP83T00574R000102030001-0 |
| Iran | 7 HY-2 systems and 75 missiles | 1986 order | SIPRI |
| Finland | 2 RBS-15K coastal systems, "$50 m deal" | 1988 | SIPRI |
| Qatar 4, Thailand 2 | Exocet coastal systems | 1980, 1983 | SIPRI |
| Saudi Arabia | 2 Otomat coastal systems | 1984 | SIPRI |

### SAM sites and batteries

| Nation | Count | Year | Source |
|---|---|---|---|
| Japan | 6 Nike Hercules groups and 8 Hawk groups | 1985 | CIA World Factbook 1985 |
| Japan | Nike groups formed 1964, 1966, 1970, 1972, 1973, 1979; 17 Nike systems ordered 1966 | | ja.wikipedia, ナイキJ (secondary); SIPRI |
| West Germany | 36 Hawk batteries in 9 battalions; near Kiel, battalion 39 at Eckernförde and battalion 38 at Heide, 4 sites each | 1967–93 | de.wikipedia, MIM-23 HAWK (secondary) |
| West Germany | 70 Nike batteries: 26 US, 24 German, 12 Dutch, 8 Belgian; about 40 active in 1984 | | de.wikipedia, MIM-14 (secondary) |
| Denmark | 1 Hawk battery at Stevnsfort, "in the eighties" | 1980s | navalgazing.net (secondary) |
| Turkey | 72 Rapier systems for airfields; 4 Nike batteries due from West Germany | 1988 | CIA, NI IIM 88-10006 |
| Nike systems ordered | Turkey 10, Taiwan 12, Italy 12, West Germany 24, Netherlands 8, Belgium 8, France 8, Norway 4, Denmark 4, Greece 4, South Korea 10, Spain 1 | 1954–76 | SIPRI |
| S-200 systems ordered | Syria 11, Libya 6 (possibly up to 15), North Korea 4, East Germany 4, Poland 3, Czechoslovakia 2 | 1982–85 | SIPRI |
| Skyguard SAM systems ordered | Egypt 18 (1982), Greece 20 (1983), Taiwan 24 (1983); Spain 6 Spada (1985) | | SIPRI |
| US port defence | Nike batteries per area: Los Angeles 16, San Francisco 12, Boston 12, Oahu 4, Washington and Baltimore 13, New York about 24 | 1950s–60s | en.wikipedia, List of Nike missile sites (secondary) |

### Radars

| Nation | Count | Year | Source |
|---|---|---|---|
| Japan | 28 FPS-20 and 28 FPS-6 | 1957 order | SIPRI |
| South Korea | 10 FPS-20 and 10 FPS-6 | 1957 order | SIPRI |
| Spain | 7 FPS-20 and 7 FPS-6 | 1960 order | SIPRI |
| Thailand | 4 FPS-20 and 4 FPS-6 | 1957 order | SIPRI |
| Egypt | 50 TPS-63 in three orders | 1981–85 | SIPRI |
| Saudi Arabia 28, Morocco 8, Jordan 5, Venezuela 2, Mexico 2 | TPS-63 | 1977–88 | SIPRI |
| Syria | 20 P-14 (1965), 20 P-35 (1969) | | SIPRI |
| Poland | 100 P-35, built under licence | 1962–77 | SIPRI |
| Vietnam | 40 P-15 and 40 P-10 | 1964 order | SIPRI |
| Vietnam | 750 SON-9 for its gun batteries | 1961 order | SIPRI |
| USSR and allies | 1,200–1,500 heavy radars and 4,000–4,500 smaller ones at about 2,200 sites | 1961 | NIE 11-3-61, FRUS 1961–63 vol VII–IX supplement, doc 237 |

## Sizing rules

### Guns and launchers per battery

- Soviet 130 mm coastal guns: 4 a battery (TracesOfWar). Vladivostok averaged 4.5 (90 guns in 20 batteries).
- SM-4-1 guns per fire-control radar: about 4 (Yugoslavia: 22 Burun radars "for use with 85 SM-4-1", SIPRI).
- Finland: 4 turrets a fortress. Sweden: 3 guns a battery for 7.5 cm and 12 cm, 2 for 10.5 cm. Norway: 2 or 3 for 120 mm; the 1978 plan gave 2.6 (23 guns in 9 batteries).
- Redut: 3 launchers a battery, 15–18 a battalion (missilery.info). Sepal battalion load 15–18 missiles (Breyer, DTIC ADA135554).
- Rubezh: 4 launchers a battery in Soviet service (missilery.info); 2 a battery in East Germany (de.wikipedia).
- Sopka: 2 launchers and 8 missiles a battalion (CIA, Cuba 1963).
- Chinese shore missiles: 4 launchers a battery (CIA 1987).
- SON-9: one radar directs 4 to 8 guns (Wikipedia, Fire Can).

### Coast and straits

- **Cuba, 1963.** The CIA judged 4 Sopka battalions "only scant defense to key areas". The plan was 16 battalions. Cuba's coast is about 3,700 km, so the plan gave one battalion per about 230 km (derived).
- **Strait cover.** The SSC-3's range of about 50 nautical miles covers "the strait (approximately 20 nm wide)" near Korsakov (CIA, CIA-RDP84T00171R000202570001-6). One battery covers a strait up to its missile range wide.
- **Site layout.** A Samlet site had 4 launch positions against 2 at a Styx site (NPIC 1973). Iraq's Al Faw sites had 2 firing areas of 2 positions each.
- **Radar chains.** DEW Line main and auxiliary sites stood about 160 km apart. Mid-Canada Line sites stood about 50 km apart. US gap-filler radars reached about 105 km (Searching the Skies, FAS). Soviet radars saw aircraft at about 250 km under nearly all conditions (NIE 11-3-61). A low-flying aircraft is seen only at about 32 km (Forecast International, TPS-63).
  - Derived rule: space coastal radars at about the low-level detection range against the planned threat. Against ships and low aircraft that means a radar every 30 to 60 km. Against high aircraft, one every 150 to 250 km.

### SAM batteries per port or base

- "No fixed number of Nike batteries" per defended area: from 2 at Barksdale to 22 at Chicago (en.wikipedia, List of Nike missile sites).
- Nike Hercules needed "about half as many batteries" as Nike Ajax for the same area.
- US ports: 4 batteries for Oahu, 12 for Boston and San Francisco, 16 for Los Angeles, about 24 for New York.
- Kiel had 4 Hawk sites of one battalion; Copenhagen 1 Nike group and 1 Hawk group (`coastal-defence.md`).
- Derived rule: 4 batteries for a naval base or a small port, 12 or more for a major port city. Long-range systems such as Nike need about half as many as short-range ones.

## Units not in the game

### Fixed seabed sonar arrays (SOSUS)

**What it did.** Seabed hydrophone arrays were cabled to a shore station, a Naval Facility (NAVFAC). Analysts picked out the steady tones of submarine machinery. When two or more arrays held a contact, the crossed bearings gave "an approximate location" (Wikipedia). SOSUS "cued operational forces to probability areas" that "could be very large, particularly when they were relatively distant from the nearest array". There was "a fairly high false alarm rate" (Cote).

**Range and accuracy.**
- Early detection of cavitation came "at ranges of roughly 100 miles" (Cote).
- Narrowband processing gave ranges "that could extend clear across entire ocean basins under some circumstances" (Cote).
- A 1980 account gives a fix "within a radius of 50 nautical miles or less" (Merrill, *Submarine Review*, 2007).
- Quieter boats defeated it. By the mid-1980s the Akula "could elude SOSUS" (Cote). No range against quiet boats was found.

**Hardware.**
- One Barbados array: 40 hydrophones over the last 1,800 feet of cable, at 5,000 to 6,000 feet depth.
- Early cable kept arrays within about 100 nautical miles of shore; cable from 1962 reached about 900 (Flicker lecture slides).

**Cost.**
- Whole system: $16 billion invested by 1994 for building and running it (Merrill).
- Running cost: more than $300m a year at the peak in the late 1980s (Merrill). Derived: about $8m a year for each of 36 installations.
- One shore station: $1.5m allotted in 1960 for the Fort Miles station (search summary of markturner.net; low). Array and cable cost not found.

**Build time.** Barbados: work began November 1956, commissioned 1 October 1957, about 11 months. Ramey: building began 1953, commissioned September 1954. The first test array worked about 16 months after the 1950 contract.

**Personnel.** "100 or more personnel at each facility" (Merrill). Barbados: 12 officers and 88 enlisted. Cape Hatteras 1963: 122 Navy staff. Brawdy, a larger joint station: about 400.

**Who had it.**
- US: 22 installations by 1974, 36 by 1981 (Cote; Merrill). Stations included Bermuda, Argentia, Keflavik, Brawdy, Adak, Midway and Guam.
- Allies with facilities by 1981: UK, Turkey, Japan, Norway, Iceland, the Azores, Italy, Denmark and Gibraltar (Merrill). Canada ran Shelburne.
- Japan: "about 30 passive hydrophone arrays, connected to some 14 or more shore stations", including lines across the Soya, Tsugaru and Tsushima straits (Ball, ANU Press).
- USSR: fixed systems named Volkhov (1956–57), Liman (from 1959–60), Agam (from 1966) and Dnestr (1974–93) (korabel.ru, secondary). No ranges.
- Sweden used hydrophone buoys and magnetic loops in harbour channels, not ocean arrays (Riksdag 1983 commission report).

**Proposed model.** A listening line is a fixed site bought with a position and a bearing.
1. It covers a band of sea out to a range that depends on the target's noise. Use the game's noise in dB: the line hears a boat at the range where its noise, less spreading loss, equals the noise of a snorkelling diesel heard at about 160 km (100 miles, Cote). Quieter boats are heard at shorter range, with no cut-off.
2. A detection gives the owner a fix, not a track. Its error grows with range from the line: about 90 km (50 nautical miles) at the far edge, from the 1980 account.
3. The fix cues the owner's patrol aircraft. `patrol-exposure.md` already proposes multiplying the aircraft's search rate by the ratio of the line's area to the area left after a cue.
4. One item is one shore station with its arrays: 100 crew, about 12 months to build.
5. Price: no sourced figure for a station and its arrays. Use the derived running cost of about $8m a year (1988) as the running cost, and mark the purchase price a gap.

### Controlled minefields

**What they were.** Mines laid in a channel were cabled to a mine station ashore. The station fired them "antingen manuellt eller automatiskt" (either by hand or automatically). Early stations fired when the chief sighted the target along the mine line by eye. Later fields used detection loops, hydrophones, radar and TV cameras (Gotland coastal artillery history, archived).

**Size of one field.**
- Sweden, system M1: one detection loop covered "en grupp med upp till åtta minor" (a group of up to 8 mines).
- Sweden, mobile system M6: 6 mines on a line, 20 m apart, of 60 or 105 kg; radar, laser and TV sensors; it could track and engage 2 targets at once (DigitaltMuseum memoir).
- Norway, Rauøy in the Oslofjord: 2 mine lines with over 33 tonnes of TNT. Moored mines of 227 kg and bottom mines of 908 kg, fired by hand "i grupper med miner (4-6 miner)" (milforum.no, from Fredrikstad Blad 2022).
- US Army, to 1946: groups of 19 mines about 30 m apart, so one group closed about 580 m of channel. Each mine held 91 kg of TNT. One casemate controlled 150 to 300 mines (Wikipedia).
- Swedish mine charges: K 6 265 kg, K 9 200 kg, K 10 200–600 kg, K 12 100 kg.

**Effect.** "En mina har tillräckligt med verkan för att oskadliggöra ett fartyg" (one mine is enough to disable a ship) (Kustartilleriet 1985). Most fixed fields were laid in peacetime. In one real firing at Alnön, two mines were fired by hand and only one went off (Riksdag 1983).

**Cost.** Norway's modernisation project 6077-IDA cost NOK 1.3 billion for 6 installations: 3 torpedo batteries and 3 minefields, about 1970–85 (*Forsvarets Forum*, 2000). Derived: about NOK 217m an installation. The year of the kroner is not stated.

**Personnel.** Rauøy, 1977–83: "5 offiserer og noen få menige" (5 officers and a few enlisted). Finnish mine units were about platoon size (Suomenlinna coastal artillery regiment document).

**Who had them.**
- Sweden: "ca 100 st minspärrtroppar" (about 100 mine-barrier units), most laid in peacetime (Swedish Naval Historical Society, 2023).
- Norway: 10 controlled minefields in the late 1950s–60s; 3 left in 1999 (Store norske leksikon).
- Denmark: Langeland and Lindormen-class minelayers laid controlled fields; covered by the Stevns and Langeland forts (USNI *Proceedings*, 1968).
- Finland: observation mines fired from shore stations.
- US: about 27 harbour commands with fields around 1940. Harbour-defence mining passed to the Navy about 1949.
- USSR and Yugoslavia: not found.

**Proposed model.** A controlled minefield is a fixed site placed across a channel.
1. One item is one mine group: 6 mines, the middle of the Swedish and Norwegian groups of 4 to 8, with a shore station.
2. It closes a width of channel equal to its mines times their spacing: 6 × 20 m = 120 m for the Swedish M6 spacing, or up to 580 m for a US group of 19.
3. When a ship crosses the line, the station fires. The chance of a hit is the chance the station sees the ship (its sensor against the ship and the weather) times the chance a mine lies within the ship's damage width. No sweeping applies while the station works, because the mines are fired only at chosen targets. Sweepers can cut the cables.
4. A hit uses the game's mine damage. One mine disables a merchant ship or a small warship.
5. The field is safe to own ships, because the station chooses its targets. This is its main difference from a contact minefield.
6. Crew: 10 (Rauøy's 5 officers and a few enlisted; guess for the enlisted). Build: not found.

## Gaps and proposed fixes

| Gap | Proposed fix |
|---|---|
| No price for any Soviet SAM except the SA-2 | Read the CIA reports on Soviet arms to Syria and Libya, 1983–86, which may value S-200 and SA-8 deliveries. Until then, use the TIV-scaled rows above |
| Soviet export prices in the CIA catalogue are 1960s list prices; they rose about 70% in roubles from 1973 to 1979 (CIA, 8 Feb 1980) | Keep the year of each price as given. If 1980s systems look cheap, scale them by that 70% rise and mark them derived |
| No price for the Nike Hercules battery | Search the DSAA "Foreign Military Sales Facts" series on DTIC for Nike case values, and Norwegian and Danish budget papers for their four batteries |
| No price for the Type 81 SAM | Search the Diet record (kokkai.ndl.go.jp) for "短SAM" in the 1979–82 budget committees |
| No crew for SA-5, SA-10, SA-11 battalion, Skyguard or most radars | Read FM 100-2-3 tables for SA-5 and SA-10 battalions; read the Belarusian P-18 training manual (libeldoc.bsuir.by, Ermak 2023), which gives crew norms and radar spacing |
| No price for the HY-1, HY-3, HY-4, Silkworm and Redut launchers | Read the CIA reports on Chinese arms sales to Iran and Iraq in full (C00332022) for contract totals, and divide by launchers |
| The 4.5-inch gun in Vietnam has no source | Replace the Vietnamese gun with a sourced type, the SM-4-1 or M-46 130 mm, or keep the unit with the 130 mm figures as a guess |
| HY-3 and HY-4 service dates | Search Chinese sources for 鹰击-3 and 海鹰-4 岸舰导弹 service years; leave both unbuyable before their date |
| Swedish controlled-mine station crews, costs and laying time | Read Fransén, *Svenska sjöminor under 200 år*, and Lars Hansson's book on ERSTA for the Swedish gun cost |
| Norwegian minefield detail | Read the Lekven thesis at the Norwegian Defence University College (fhs.brage.unit.no) |
| SOSUS cost of one station and its arrays | Read the IUSS Caesar Alumni Association station histories (iusscaa.org) and Whitman, "SOSUS: the secret weapon of undersea surveillance", *Undersea Warfare*, 2005, through an archived copy |
| Soviet fixed arrays: ranges and counts | Search CIA reading room documents for "hydroacoustic" with "Kola" and "Kamchatka" |
| Coastal gun counts for Greece, Turkey, Argentina, Chile and Soviet fixed batteries | Borrow The Military Balance 1980–82 on archive.org (lending only), and read NPIC photo reports by place name, such as "Dardanelles" |
| Spacing of Soviet and Nordic coastal radars | Use the derived rule above until the P-18 manual or a Swedish source turns up |
| Suppliers Sweden, Finland, Italy and Switzerland are not catalogue suppliers | Add them to the supplier list, or sell their guns and Skyguard from a present supplier: Norway for ERSTA, USSR for the Finnish turret, Spain or Italy for Skyguard |
| NOK is not a currency in `tools/costs.csv` | The ERSTA row is converted to US dollars at the 1981 market rate, as `tools/catalogue.py` does for buyers' currencies |

## Proposed rows

These are proposals, not yet in the CSV files.

### tools/costs.csv

```
# Shore installations. Sources and checks: tools/research/shore-installations.md.
nv_130mm_coastal_artillery,0.0497,USD,1967,low,"M-46 130 mm field gun export list price, Iraq (CIA ER H 70-3, Feb 1970); SIPRI gives the SM-4-1 coastal gun the same TIV"
nv_coastal_artillery,0.0497,USD,1967,guess,"as the 130 mm coastal gun; no source shows 4.5-inch shore guns in Vietnam"
fin_100_56_TK,0.103,USD,1967,low,"T-54 tank export list price, Morocco (CIA ER H 70-3); the whole tank whose turret and gun it reuses, so a ceiling"
swe_ersta,10.9,USD,1981,medium,"Norway 8 guns for NOK500m incl installation (SIPRI) at 5.73 NOK to the dollar, the 1981 average (OECD via FRED)"
arg_arty_mod_56,0.034,USD,1967,low,"M-46 price scaled by SIPRI TIV 0.45 / 0.65; no price found"
usa_sam_site_nike_hercules,42,USD,1979,low,"Hawk battery $30m (FRUS 1977-80 vol XVIII doc 32) scaled by SIPRI TIV 35 / 25; no Nike price found"
wp_sam_site_sa-5,11.4,USD,1966,low,"two battalions; SA-2 battalion $2.9m scaled by SIPRI TIV 35 / 17.87 each; no price found"
wp_sam_site_sa-10,6.1,USD,1966,low,"SA-2 battalion $2.9m scaled by SIPRI TIV 37.5 / 17.87; no price found"
wp_sa-4_launcher,5.7,USD,1966,low,"battery of 3 launchers and a radar; SA-2 battalion scaled by SIPRI TIV 35 / 17.87; no price found"
wp_sa-8_launcher,1.6,USD,1966,low,"SA-2 battalion scaled by SIPRI TIV 10 / 17.87; no price found"
wp_sam_site_sa-11,8.1,USD,1966,low,"battalion; SA-2 battalion scaled by SIPRI TIV 50 / 17.87 (Buk-1M); no price found"
wp_sam_site_sa-11_small,2.7,USD,1966,low,"battery; one third of the SA-11 battalion estimate"
wp_sa-13_launcher,0.2,USD,1966,low,"SA-2 battalion scaled by SIPRI TIV 1.25 / 17.87; no price found"
jsdf_sam_type81,6.6,USD,1982,low,"as the Roland fire unit in costs.csv, a short-range SAM fire unit of the same years; no Type 81 price found"
nato_sam_skyguard,4.9,USD,1983,medium,"Greece 20 Skyguard/Sparrow (Velos) systems, part of a $98m deal (SIPRI)"
wp_sam_site_sa-2_modernized,1.625,USD,1961,high,"SA-2 firing battalion, Indonesia: price includes six launchers, fire control and radar but not missiles (CIA ER H 70-3)"
pla_hy-1_launcher,1,USD,1985,guess,as the HY-2 launcher; no source found
pla_hy-3_launcher,1,USD,1985,guess,as the HY-2 launcher; no source found
pla_hy-4_launcher,1,USD,1985,guess,as the HY-2 launcher; no source found
wp_asc_redut,1,SUR,1980,guess,"as the Rubezh launcher; SIPRI gives both the same TIV of 15; no source found"
wp_p-14_radar,0.336,USD,1966,low,"as the P-35 export list price, a large early-warning radar of the same years (CIA ER H 70-3)"
wp_p-35_radar,0.336,USD,1966,high,"P-35 export list price, Iraq (CIA ER H 70-3, table 3)"
wp_p-15_radar,0.089,USD,1966,high,"P-15 export list price, Iraq (CIA ER H 70-3, table 3)"
wp_p-18_radar,0.089,USD,1966,low,"as the P-15, a small mobile search radar (CIA ER H 70-3)"
wp_p-19_radar,0.089,USD,1966,low,"as the P-15; SIPRI lists the P-19 as a P-15 version"
wp_p-10_radar,0.0643,USD,1960,medium,"P-8 Knife Rest A, the P-10's predecessor, export list price, Iraq (CIA ER H 70-3)"
wp_son-9,0.145,USD,1960,high,"SON-9 export list price, Iraq (CIA ER H 70-3, table 3)"
nato_fps-20_radar,1.9,USD,1977,low,"FAA ARSR-3 long-range radar, 27 for $51m (GAO 28 Nov 1977); no FPS-20 price found"
nato_fps-6_radar,0.206,USD,1955,medium,"36 sets for $7421700, a ceiling as the contract grew (GAO B-133251 Dec 1959)"
nato_tps-27_radar,2.8,USD,1980,low,"as the TPS-43, its replacement"
usa_radar_tps-63,5.0,USD,1981,medium,"Jordan 5 radars, $25m deal (SIPRI); Egypt 34 for $190m in 1985"
```

### tools/items.csv

Columns: key, name, kind, supplier, build_months, measure, count, loadouts, unit_size, troops, mines, crew, crew_measure, then the empty columns that land rows leave blank.

```
nv_130mm_coastal_artillery,130 mm coastal gun,battery,USSR,12,order,,,,,,11,source,,,,,,,,,
nv_coastal_artillery,4.5-inch coastal gun,battery,UK,12,guess,,,,,,11,guess,,,,,,,,,
fin_100_56_TK,100 mm turret coastal gun,battery,USSR,12,guess,,,,,,9,source,,,,,,,,,
swe_ersta,ERSTA 120 mm coastal gun,battery,Norway,60,order,,,,,,12,source,,,,,,,,,
arg_arty_mod_56,105 mm pack howitzer,battery,Spain,12,order,,,,,,7,source,,,,,,,,,
usa_sam_site_nike_hercules,Nike Hercules battery,samsite,USA,12,order,,,,,,109,source,,,,,,,,,
wp_sam_site_sa-5,SA-5 site,samsite,USSR,12,order,,,,,,,,,,,,,,,,
wp_sam_site_sa-10,SA-10 site,samsite,USSR,12,order,,,,,,,,,,,,,,,,
wp_sa-4_launcher,SA-4 battery,samsite,USSR,12,order,3,,,,,,,,,,,,,,,
wp_sa-8_launcher,SA-8 vehicle,samsite,USSR,18,order,,,,,,3,source,,,,,,,,,
wp_sam_site_sa-11,SA-11 battalion,samsite,USSR,36,order,,,,,,,,,,,,,,,,
wp_sam_site_sa-11_small,SA-11 battery,samsite,USSR,36,order,,,,,,,,,,,,,,,,
wp_sa-13_launcher,SA-13 vehicle,samsite,USSR,12,order,,,,,,3,source,,,,,,,,,
jsdf_sam_type81,Type 81 fire unit,samsite,Japan,10,guess,2,,,,,15,source,,,,,,,,,
nato_sam_skyguard,Skyguard missile system,samsite,Spain,12,order,,,,,,,,,,,,,,,,
wp_sam_site_sa-2_modernized,SA-2 site (modernised),samsite,USSR,18,guess,,,,,,60,guess,,,,,,,,,
pla_hy-1_launcher,HY-1 shore launcher,battery,China,12,order,,,,,,8,guess,,,,,,,,,
pla_hy-3_launcher,HY-3 shore launcher,battery,China,,,,,,,,8,guess,,,,,,,,,
pla_hy-4_launcher,HY-4 shore launcher,battery,China,,,,,,,,8,guess,,,,,,,,,
wp_asc_redut,Redut shore launcher,battery,USSR,12,order,,,,,,5,source,,,,,,,,,
wp_p-14_radar,P-14 radar,radar,USSR,12,order,,,,,,5,source,,,,,,,,,
wp_p-35_radar,P-35 radar,radar,USSR,12,order,,,,,,8,source,,,,,,,,,
wp_p-15_radar,P-15 radar,radar,USSR,12,order,,,,,,20,guess,,,,,,,,,
wp_p-18_radar,P-18 radar,radar,USSR,12,order,,,,,,7,source,,,,,,,,,
wp_p-19_radar,P-19 radar,radar,USSR,12,order,,,,,,20,guess,,,,,,,,,
wp_p-10_radar,P-10 radar,radar,USSR,12,order,,,,,,20,guess,,,,,,,,,
wp_son-9,SON-9 gun radar,radar,USSR,12,order,,,,,,20,guess,,,,,,,,,
nato_fps-20_radar,FPS-20 radar,radar,USA,12,order,,,,,,20,guess,,,,,,,,,
nato_fps-6_radar,FPS-6 height finder,radar,USA,12,order,,,,,,20,guess,,,,,,,,,
nato_tps-27_radar,TPS-27 radar,radar,USA,6,guess,,,,,,20,guess,,,,,,,,,
usa_radar_tps-63,TPS-63 radar,radar,USA,18,order,,,,,,20,guess,,,,,,,,,
```

Notes on the rows:

- **Count.** `count` gives the game units one item stands for. The Nike, SA-5, SA-10 and SA-11 sites are each one game unit, so `count` is empty. An SA-4 battery is 3 game launchers and a Type 81 fire unit is 2.
- **Radar units.** An SA-4 battery also needs one `wp_sa-4_pathand` radar, and a Type 81 fire unit needs a radar the game lacks. The SA-10 site needs `wp_sa-10_flaplid` to engage. The mod should place these with the launchers.
- **Not proposed.** `wp_sa-5_launcher`, `wp_sa-10_tel` and `wp_sa-11_launcher` are parts of sites. The three early-warning stations are national sites, not radars for sale.
- **Suppliers.** Sweden, Italy and Switzerland are not catalogue suppliers. The rows use Norway for ERSTA and Spain for the Model 56 and Skyguard, both of which bought them.
- **Crews left empty** have no source and no guess yet.

## Sources

Government and intelligence documents:

1. CIA, *Exports of Communist Military Equipment to Less Developed Countries: A Catalog of Prices*, ER H 70-3, February 1970, CIA-RDP79S01091A000200030011-5. Text: https://archive.org/download/cia-readingroom-document-cia-rdp79s01091a000200030011-5/cia-rdp79s01091a000200030011-5_djvu.txt. Page images: https://archive.org/details/CIA-RDP85T00875R001500200003-7
2. CIA, *Implications of Higher Arms Export Prices to LDCs*, 8 February 1980. https://www.cia.gov/readingroom/print/1144603
3. CIA, *Iran's Silkworm Antiship Missile Capability*, 1987. https://archive.org/details/cia-readingroom-document-cia-rdp90t00114r000700410001-6
4. CIA, *China's Stake in the Iran–Iraq War*, July 1987, C00332022. https://archive.org/details/cia-readingroom-document-00332022
5. NPIC, Sepal coastal defence sites, 1977. https://archive.org/details/cia-readingroom-document-cia-rdp78t05698a000100010013-2
6. NPIC, Chinese cruise missile coastal defence sites, December 1973. https://archive.org/details/cia-readingroom-document-cia-rdp78t05162a000300010069-3
7. NPIC, Albanian coastal defence positions, 1976. https://archive.org/details/cia-readingroom-document-cia-rdp78t05698a000100010001-5
8. NPIC, Al Faw missile sites, August 1982. https://archive.org/details/cia-readingroom-document-cia-rdp83t00574r000102030001-0
9. CIA, Sopka coastal missiles in Cuba, 1963. https://archive.org/details/cia-readingroom-document-cia-rdp79t00429a001100010034-7
10. CIA, SSC-3 near Korsakov. https://archive.org/details/cia-readingroom-document-cia-rdp84t00171r000202570001-6
11. CIA, *The Military Balance Between Greece and Turkey*, NI IIM 88-10006, June 1988. https://archive.org/details/cia-readingroom-document-cia-rdp93t00837r000400040002-4
12. CIA, *World Factbook 1985*, Japan. https://geographic.org/wfb1985/japan/japan_defense.html
13. NIE 11-3-61, FRUS 1961–63 vol VII–IX supplement, doc 237. https://history.state.gov/historicaldocuments/frus1961-63v07-09mSupp/d237
14. FRUS 1969–76 vol E-9 part 2, doc 181 (Soviet air defence offer to Jordan, 1976). https://history.state.gov/historicaldocuments/frus1969-76ve09p2/d181
15. US Army, FM 100-2-3, *The Soviet Army: Troops, Organization and Equipment*, 1991. https://archive.org/details/FM_100_2_3_T_S_A_T_O_E_1991
16. GAO, report B-133251 on AN/FPS-6 pricing, December 1959. https://www.gao.gov/assets/b-133251.pdf
17. GAO, report on FAA ARSR-3 radars, 28 November 1977. https://www.gao.gov/products/104530
18. Hansard, "Ballistic Missile Early Warning Station", 25 March 1960. https://api.parliament.uk/historic-hansard/commons/1960/mar/25/ballistic-missile-early-warning-station
19. Alaska Office of History and Archaeology, *History of the Aircraft Control and Warning System in Alaska*. https://dnr.alaska.gov/parks/oha/publications/histaircontrol.pdf
20. *Searching the Skies: The Legacy of the United States Cold War Defense Radar Program*. https://nuke.fas.org/guide/usa/airdef/searching_the_skies.htm
21. Riksdag, 1983 submarine-defence commission report. https://data.riksdagen.se/dokument/GPB385d2

Databases and reference works:

22. SIPRI Arms Transfers Database, trade register. https://armstrade.sipri.org
23. OECD, US dollar exchange rate for Norway, annual average, via FRED. https://fred.stlouisfed.org/data/CCUSMA02NOA618N
24. Forecast International, AN/TPS-63 report, September 1996. https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=899
25. Radartutorial, Cobra Dane. https://www.radartutorial.eu/19.kartei/01.oth/karte003.en.html
26. Marconi radar history, NADGE. https://marconiradarhistory.pbworks.com/w/page/97173402/NADGE
27. Store norske leksikon, "Kystfestningenes historie i Norge". https://snl.no/Kystfestningenes_historie_i_Norge
28. Swedish Naval Historical Society, appendix 4, the navy, 2023. https://sfhm.se/wp-content/uploads/2023/04/Bilaga-4-Marinen.pdf

Secondary web sources:

29. Wikipedia: 100 56 TK; 12 cm tornautomatpjäs m/70; 130 mm/50 B13 Pattern 1936; OTO Melara Mod 56; MIM-14 Nike Hercules; Project Nike; List of Nike missile sites; S-300; Buk; P-14; Fire Can; Type 81 (missile); Sound Surveillance System; Naval Facility Cape Hatteras; Submarine mines in United States harbor defense; Distant Early Warning Line.
30. ru.wikipedia: С-200; П-35; П-18; П-15. de.wikipedia: MIM-23 HAWK; MIM-14 Nike Hercules; Küstenraketenregiment 18. sv.wikipedia: 7,5 cm tornpjäs m/57; Kustartilleriet. fi.wikipedia: 130 53 TK. ja.wikipedia: ナイキJ; 81式短距離地対空誘導弾.
31. missilery.info, Redut and Rubezh. https://en.missilery.info/node/968 and https://en.missilery.info/node/12997
32. ausairpower.net, PLA cruise missiles. https://ausairpower.net/APA-PLA-Cruise-Missiles.html
33. TracesOfWar, coastal battery No. 317. https://www.tracesofwar.com/sights/106247/Kustbatterij-nr-317.htm
34. hhogman.se, Swedish coast artillery history. https://www.hhogman.se/coast-artillery-history-sweden.htm
35. navalgazing.net, Danish Cold War coastal fortifications. https://navalgazing.net/Museum-Review-Danish-Cold-War-Coastal-Fortifications
36. O. R. Cote, *The Third Battle*, Newport Paper 16. https://man.fas.org/dod-101/sys/ship/docs/cold-war-asw.htm
37. Merrill, "Remembering the Sound Surveillance System", *Submarine Review*, 2007, parts I and II. https://archive.navalsubleague.org/2007/remembering-the-sound-surveillance-system-sos-us-part-i-of-ii-parts and https://archive.navalsubleague.org/?p=4721
38. Howard, "Fixed sonar systems", *Submarine Review*, 2011. https://archive.navalsubleague.org/2011/fixed-sonar-systems-the-history-and-future-of-the-underwater-silent-sentinel
39. NAVFAC Barbados history. https://bajanthings.com/navfac-barbados-top-secret-us-cold-war-submarine-listening-post/
40. Flicker, SOSUS history lecture slides. https://olli.gmu.edu/docstore/800docs/1003-802-SOSUS%20History.pdf
41. Ball and others, ANU Press, chapters on Japanese undersea surveillance. https://press-files.anu.edu.au/downloads/press/p309261/pdf/ch032.pdf
42. korabel.ru, Soviet hydroacoustic systems. https://www.korabel.ru/news/comments/k_55-letiyu_tsnii_morfizpribor.html
43. Gotland coastal artillery history (archived). http://web.archive.org/web/20190425130331/http://www.tjelvar.se/ka3/ka3-26.htm
44. DigitaltMuseum, "Minnen från rörlig spärrbataljon". https://digitaltmuseum.se/0211810484181/minnen-fran-rorlig-sparrbataljon
45. Kustartilleriet 1985 overview. https://se.hemsofastning.se/kustartilleriet-1985/
46. milforum.no, Rauøy controlled minefield. https://milforum.no/node/1083729
47. USNI *Proceedings*, "Maritime Denmark", January 1968. https://www.usni.org/magazines/proceedings/1968/january/maritime-denmark
48. Breyer, West German study of Soviet coastal defence, DTIC ADA135554. https://archive.org/details/DTIC_ADA135554

## Air-defence crews

Crews below count the people on the vehicles and cabins of one game item. They leave out drivers of supply trucks, cooks and guards unless the source counts them.

| Key | What the game models | Crew | Confidence | Source |
|---|---|---|---|---|
| wp_sam_site_sa-11 | 9 launchers with radars, a command vehicle, Tube Arm and Flat Face B search radars, 3 ZU-23 guns | 42 for the real battalion; 45 if all 9 game launchers are radar launchers | medium | Real battalion: 6 launchers with radars × 4, 3 loader-launchers × 3, command post 9S470 6, search radar 9S18 3. Missilery.info: "the 4-person self-propelled gun", "the combat calculation of 3 people" (9A39), "combat calculation of 6 persons" (9S470), "the calculation of 3 people" (9S18). The Flat Face B and gun crews are extra; see notes |
| wp_sam_site_sa-11_small | 3 launchers with radars, a command vehicle, Tube Arm search radar | 21 as the game models it; 11 for a real battery | medium | Game: 3 × 4 + 9S18 3 + 9S470 6. Real battery: 2 launchers with radars × 4 and 1 loader-launcher × 3 (missilery.info). A real battery has no command post or search radar of its own; these belong to the battalion |
| wp_sam_site_sa-10 | 12 launchers of 4 tubes each, 2 Tin Shield radars, 1 Big Bird radar, a command trailer | 60 | weak | Student notes from a Russian military course list an S-300 battalion: headquarters 8, radar battery 18, one launch battery 20, power section 4, support 7–13 plus drivers, so 57–63; middle 60. The notes list only one launch battery. Crews of single vehicles: not found |
| wp_sa-4_launcher | 3 launchers; the battery also needs 1 `wp_sa-4_pathand` radar | 13 | good | 3 launchers 2P24 × 3, "Экипаж, чел.: 3" (ru.wikipedia, 2П24). Pat Hand radar 1S32 4, "Экипаж, чел.: 4" (ru.wikipedia, 1С32). The real battery also has 1 loader vehicle (FM 100-2-3); its crew: not found |
| wp_sam_site_sa-5 | 12 launchers, 2 Square Pair guidance radars, Bar Lock and Tall King search radars | 347 | medium | The Czechoslovak S-200 site at Dobříš "was operated by a complement of 160 officers and NCOs, and 360 enlisted personnel" (ausairpower.net). That site had 3 Square Pair radars and 18 launchers: 520 ÷ 3 = 173 for each radar and 6 launchers. The game site has 2: 173 × 2 = 347. The figure is a whole site's staff, guards and support included |
| nato_sam_skyguard | 1 launcher with Aspide missiles and its own radar. A separate `nato_sam_skyguard_radar` unit also exists | 4 plus the launcher crew | weak | Skyguard radar: "Skyguard is operated by four people"; the trailer "houses a two-person crew" (en.wikipedia, Oerlikon GDF). Aspide launcher crew: not found. A full real fire unit adds 2 twin 35 mm guns, crew 3 each (en.wikipedia, Oerlikon GDF), so 10 plus the launcher crew |

Notes:

- **SA-11 site extras.** The game site also holds a Flat Face B (P-19) radar and 3 ZU-23 guns. P-19 crew: not found. ZU-23-2 crew: en.wikipedia gives 2 in the infobox and 6 in the text; the middle is 4, so 12 for 3 guns. With these, the game site holds 54–57 plus the P-19 crew.
- **SA-10 site size.** The game gives each of the 12 launchers 4 tubes: 48 missiles. This matches a real S-300P battalion: "12 пусковых установок на автоприцепах по 4 ракеты на каждой" (ru.wikipedia, С-300П). The per-unit table above calls it "12 tubes" and "3 launchers of 4"; both should read 12 launchers of 4 tubes.
- **SA-10 crew.** The only figure found comes from student notes of 2018 on a later S-300 battalion. To do: find an S-300PT or PS battalion establishment in a Russian air-defence reference.
- **SA-5 crew.** To do: find a Soviet S-200 firing-battalion establishment to check the Dobříš share.
- **Skyguard launcher.** To do: read the Italian Spada or Aspide documents for the launcher crew.
- **FM 100-2-3.** The manual gives personnel only for the SA-6 and SA-8 regiments. For the SA-4 brigade it gives equipment only: 27 launchers, 9 Pat Hand radars, 5 Long Track and 1 Thin Skin radars, "three twin launchers, one PAT HAND radar, and one loader vehicle" a battery.

Sources for this section:

1. Missilery.info, 9K37 Buk. https://en.missilery.info/node/807
2. ru.wikipedia, 2П24. https://ru.wikipedia.org/wiki/2П24
3. ru.wikipedia, 1С32. https://ru.wikipedia.org/wiki/1С32
4. ru.wikipedia, Круг (зенитный ракетный комплекс). https://ru.wikipedia.org/wiki/Круг_(зенитный_ракетный_комплекс)
5. ru.wikipedia, С-300П. https://ru.wikipedia.org/wiki/С-300П
6. Student notes, "Военная кафедра. Структура дивизиона С-300", 2018. https://cvnextjob.com/index.php/2018/03/06/300/
7. Kopp, "S-200VE Vega / SA-5 Gammon missile site design", ausairpower.net. https://www.ausairpower.net/APA-S-200VE-Vega-Sites.html
8. en.wikipedia, Oerlikon GDF. https://en.wikipedia.org/wiki/Oerlikon_GDF
9. en.wikipedia, ZU-23-2. https://en.wikipedia.org/wiki/ZU-23-2
10. US Army FM 100-2-3, *The Soviet Army: Troops, Organization and Equipment*, 1991, SA-4 brigade chart and SA-4 page. https://irp.fas.org/doddir/army/fm100-2-3.pdf
11. Game files: `land_units/wp_sam_site_sa-11.ini`, `wp_sam_site_sa-11_small.ini`, `wp_sam_site_sa-10.ini`, `wp_sam_site_sa-5.ini`, `nato_sam_skyguard.ini`, `formations/SA-4 SAM Battery.unitgroup`.
