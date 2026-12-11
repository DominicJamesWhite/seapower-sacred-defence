# Other aircraft a navy could buy, 1960 to 1985

Prices, build times and loadouts for 74 aircraft that are in the game but not in tools/items.csv. Seven prices are guesses.

## How to read this file

- Prices are in millions, in the currency and year of the source.
- A price marked "already in tools/costs.csv" needs no new row.
- Build times marked order are mostly worked out from SIPRI's order and delivery years, so they can be a year out. Some come from build-times-aircraft.md instead.
- An empty build time means the type was out of production or only sold used.
- Aircrew figures marked source come from each type's English Wikipedia page, crews.md, or Japanese Wikipedia for the PS-1. The others are guesses.
- Unit sizes come from unit-sizes.md. Most are empty: no size was found there for these air arms.
- Carrier use follows the CarrierCapable line in the game file, or naval service for helicopters. The A-4P is left out because the air force flew it from land.
- Every loadout named exists in the game file. This was checked with loadout_rounds in tools/catalogue.py.

## Prices

| Key | Price (millions) | Confidence | Basis and source |
|---|---|---|---|
| ara_a-4p | 0.142 USD 1965 | medium | already in tools/costs.csv: $7.1m for 50 refurbished A-4Bs |
| ara_b-707 | 15.75 USD 1975 | medium | already in tools/costs.csv: TC-91 bought new |
| ara_dagger | 4.2 USD 1978 | medium | already in tools/costs.csv: $109.2m for 26 overhauled aircraft (contract DAG/I of 10 Aug 1978) |
| ara_p-95 | 2 USD 1977 | guess | one and a half times the plain EMB-110 at $1.3m in 1976, for the search radar and patrol fit |
| ara_pucara | 0.583 USD 1980 | low | Uruguay bought 6 for $3.5m; may be a subsidised price; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| ara_s-61d | 2.5 GBP 1982 | medium | already in tools/costs.csv: as a Sea King |
| fab_c-95 | 1.3 USD 1976 | medium | Chile bought 3 EMB-110C(N) for $3.9m; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| fr_alouette_II | 0.109 USD 1966 | medium | Greece bought 8 SA-318C for $0.87m; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| fr_alouette_III | 0.25 USD 1968 | medium | already in tools/costs.csv: South Africa 32 Alouettes for $8.0m / 32 (CIA ER IM 72-151 Oct 1972) |
| fr_f1a | 5.73 USD 1973 | low | as the F1C: Spain bought 15 F1CE for $86m; Morocco paid FFR1.25bn ($308m) for 25 in 1975, a fuller package; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| fr_f1c | 5.73 USD 1973 | medium | Spain bought 15 F1CE for $86m; Morocco paid FFR1.25bn ($308m) for 25 in 1975, a fuller package; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| fr_f1e | 5.73 USD 1973 | low | as the F1C: Spain bought 15 F1CE for $86m; Morocco paid FFR1.25bn ($308m) for 25 in 1975, a fuller package; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| iaf_f-4e_kurnass | 3.71 USD 1970 | high | same type as the F-4E already in tools/costs.csv; Israeli aircraft were US-built |
| iaf_md500 | 0.719 USD 1978 | medium | Israel bought 32 Hughes 500MD-TOW for $23m; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| iqaf_md500 | 0.333 USD 1983 | medium | South Korea bought 36 for $12m; Iraq paid $25m for 30 of these and 30 smaller Hughes 300s; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| iriaf_ah-1j | 1.47 USD 1973 | medium | US Marine Corps FY1973 flyaway, 20 for $29.474m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035) |
| iriaf_f-14a | 33 USD 1988 | medium | same type as usn_f-14a in tools/costs.csv; Iran paid about $1.8bn for 80 without missiles, support included (FRUS 1969-76 vol. XXVII) |
| iriaf_f-4d | 1.6 USD 1966 | high | FY1966 flyaway, 519 for $831.7m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035); Knaack gives $1.7m average |
| iriaf_f-4e | 3.71 USD 1970 | high | same type as the F-4E already in tools/costs.csv; Iran bought new US-built aircraft |
| irina_sh-3d | 1.65 USD 1969 | low | West Germany bought 23 Sea King Mk 41 for $38m; a rescue version; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| jasdf_f-4ej | 2000 JPY 1969 | medium | already in tools/costs.csv: ja.wikipedia |
| jasdf_t-2 | 2650 JPY 1977 | guess | as the F-1, which was developed from it |
| jmsdf_hss-2 | 1.65 USD 1969 | low | as the Sea King: West Germany bought 23 Mk 41 for $38m; licence-built aircraft probably cost more; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| jmsdf_ps-1 | 4000 JPY 1975 | low | already in tools/costs.csv: estimate |
| pla_f-5 | 0.447 CNY 1958 | low | as the J-5, the same aircraft; factory unit cost in 1958 when 429 were built; 1.07m in 1956 and 0.432m in 1959 (Zhongguo Feiji Quanshu via bilibili cv7580307) |
| pla_h-6a | 2 USD 1957 | low | already in tools/costs.csv: as a B-47E |
| pla_q-5a | 2 USD 1983 | low | already in tools/costs.csv: estimate between J-6 and J-7 export prices |
| pla_z-8 | 1.75 USD 1969 | low | the Super Frelon it copies: Iran bought 16 for $28m; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| plan_sh-5 | 5 CNY 1984 | low | already in tools/costs.csv: nearly 5 million yuan (Guancha) |
| raaf_n22 | 1.57 USD 1981 | medium | Thailand bought 21 for $33m, perhaps 4 of them used; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| raaf_searchmaster_b | 2.35 USD 1980 | medium | Papua New Guinea bought 2 for $4.7m; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| raaf_searchmaster_l | 2.35 USD 1980 | low | as the Searchmaster B; its better radar should cost more; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| raf_gr3 | 5 GBP 1982 | medium | already in tools/costs.csv: press replacement cost (Christian Science Monitor 18 Jun 1982) |
| raf_scout_ah1 | 0.35 USD 1965 | low | as the Wasp, its naval version; converted as for the Wasp |
| raf_victor | 1 GBP 1960 | high | "About £1 million" for the latest type (https://api.parliament.uk/historic-hansard/commons/1960/dec/05/victor-bomber) |
| raf_vulcan | 1 GBP 1963 | high | already in tools/costs.csv: Hansard 27 Feb 1963 |
| ran_a-4g | 0.92 AUP 1965 | medium | already in tools/costs.csv: 10 Skyhawks including 2 trainers for £9.2m / 10 (Navy Minister Chaney 26 Oct 1965 via Australian Aviation) |
| rn_canberra | 0.294 GBP 1957 | medium | already in tools/costs.csv: Indian contract £20m for 68 Canberras / 68 (Flight Feb 1957 via FlightGlobal 20 Feb 2007) |
| rn_nimrod_mr1 | 12 GBP 1985 | low | already in tools/costs.csv: stands in with the Nimrod MR2 unit production cost; the MR2 is a converted MR1 (Hansard 22 Apr 1985) |
| rn_wasp_has1 | 0.35 USD 1965 | medium | New Zealand bought 2 for NZ£0.25m, at US$2.78 to the pound; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers). Replaces the $0.25m analogy in costs.csv |
| rn_wessex_has1 | 0.259 AUP 1962 | medium | Australia bought 27 HAS31, the export HAS1, for £7m; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| rn_wessex_has3 | 0.259 AUP 1962 | low | already in tools/costs.csv: RAN 27 Wessex 31 for A£7m including spares; a HAS.1-type export, not the HAS.3 (Australian Aviation ADF series no. 7) |
| rn_wessex_hu5 | 0.259 AUP 1962 | low | as the HAS1 sold to Australia; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers) |
| usaf_b-52d | 6.58 USD 1956 | high | flyaway; Knaack, Encyclopedia of US Air Force Aircraft vol. 2 (https://archive.org/details/EncyclopediaOfUSAirForceAircraftAndMissileSystemsVolumeTwo) |
| usaf_b-52g | 7.69 USD 1959 | high | already in tools/costs.csv: flyaway cost per production aircraft (Knaack Post-World War II Bombers 1988 p. 281) |
| usaf_f-15a | 11.33 USD 1976 | high | FY1976 flyaway, 108 for $1223.4m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035) |
| usaf_f-15c | 14.5 USD 1979 | high | FY1979 flyaway, 78 for $1130.8m, the year the C began; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035). Replaces the undated fact-sheet $29.9m in costs.csv |
| usaf_f-4d | 1.6 USD 1966 | high | FY1966 flyaway, 519 for $831.7m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035); Knaack gives $1.7m average |
| usaf_f-5a | 0.756 USD 1965 | high | flyaway; year taken as the middle of its buys; Knaack, Encyclopedia of US Air Force Aircraft vol. 1 (https://archive.org/details/EncyclopediaOfUSAirForceAircraftAndMissileSystemsVolumeOne). The Philippines got 22 for $13.3m in 1964 (SIPRI) |
| usmc_ah-1t | 2.19 USD 1977 | high | FY1977 flyaway, 23 for $50.42m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035) |
| usmc_av-8a | 3.72 USD 1973 | medium | already in tools/costs.csv: FY1973 programme 30 aircraft for $111.6m; total programme cost / 30 (Senate DoD Appropriations FY1975 hearings pt 3 p. 809) |
| usn_a-3b | 2.41 USD 1956 | high | FY1956 flyaway, 40 for about $96.2m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035) |
| usn_ea-6b | 38.25 USD 1982 | medium | already in tools/costs.csv: FY1982 amended request 6 for $229.5m net; flyaway and support / 6 (Senate DoD Appropriations FY1982 hearings pt 4 p. 444) |
| usn_f-4j | 9.3 USD 1988 | medium | already in tools/costs.csv: average flyaway in 1988 dollars (CBO Naval Combat Aircraft 1987) |
| usn_fa-18a | 26.4 USD 1988 | high | already in tools/costs.csv: unit procurement (CBO 1987) |
| usn_p-2h | 1.61 USD 1960 | high | FY1960 flyaway, 26 for $41.953m; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035) |
| usn_ra-3b | 2.41 USD 1956 | low | as the A-3B bomber; camera fit not priced; TASC/MCR, US Military Aircraft Cost Handbook, 1983 (https://archive.org/details/DTIC_ADA136035) |
| usn_ra-5c | 6.5 USD 1965 | guess | between the F-4D at $1.6m in 1966 and the larger F-111A at $8.2m; one undated aggregator gives $10m |
| usn_s-2e | 1.97 AUD 1966 | medium | Australia: A$46m for 14 S-2E and 10 A-4G, less the A-4Gs at £9.2m (A$18.4m), over 14; may include spares; SIPRI arms transfers register (https://www.sipri.org/databases/armstransfers). The $0.2m in costs.csv is for second-hand aircraft |
| usn_sh-2f | 11.81 USD 1982 | medium | already in tools/costs.csv: FY1982 amended request 18 new SH-2F for $212.6m net; flyaway and support / 18 (Senate DoD Appropriations FY1982 hearings pt 4 p. 444) |
| wp_ka-25 | 0.3 SUR 1970 | guess | as the Ka-25TS estimate in tools/costs.csv |
| wp_ka-25ts | 0.3 SUR 1970 | low | already in tools/costs.csv: no published price; estimate |
| wp_ka-29 | 1 SUR 1982 | guess | as the Ka-27 estimate in tools/costs.csv, the same airframe |
| wp_lim-6 | 0.13 USD 1966 | low | as the MiG-17, which it copies: CIA value in tools/costs.csv |
| wp_mig-23mld | 1.9 SUR 1984 | low | already in tools/costs.csv: no published price; estimate |
| wp_mig-25bm | 3 SUR 1970 | guess | as the interceptor; factory price of the early MiG-25, in tools/costs.csv (ru.wikipedia) |
| wp_mig-25p | 3 SUR 1970 | medium | factory price of the early MiG-25, in tools/costs.csv (ru.wikipedia) |
| wp_mig-25pd | 3 SUR 1970 | medium | already in tools/costs.csv: factory price of the early MiG-25 (ru.wikipedia) |
| wp_mig-25rb | 3 SUR 1970 | low | as the interceptor; factory price of the early MiG-25, in tools/costs.csv (ru.wikipedia) |
| wp_mig-27 | 4 USD 1985 | low | middle of "$3-5 million per unit (1980s values)", the Indian MiG-27M (https://idrw.org/mig-23-and-mig-27-how-indias-flawed-procurement-choices-hastened-iaf-squadron-decline/) |
| wp_su-15 | 1.2 SUR 1970 | guess | above the MiG-21 at 0.5m roubles in 1971 and well below the MiG-25 at 3m |
| wp_su-24m | 5 SUR 1985 | low | already in tools/costs.csv: no published price; estimate |
| wp_tu-16 | 0.8005 SUR 1967 | medium | already in tools/costs.csv: unit cost 800500 roubles in 1967 (ru.wikipedia infobox; no footnote) |
| wp_yak-38 | 1.5 SUR 1978 | low | already in tools/costs.csv: no published price; estimate |

## Other figures

| Key | Seller | Months to build | Crew | Unit | Carrier | Loadouts | Cost per flying hour |
|---|---|---|---|---|---|---|---|
| ara_a-4p | USA | none | 1 (source) | 12 | no | Strike+StrikeHeavy | not found |
| ara_b-707 | USA | 18 (guess) | 4 (guess) | not found | no | Recon | not found |
| ara_dagger | Israel | none | 1 (source) | 6 | no | Strike+AirToAir | not found |
| ara_p-95 | Brazil (not a supplier in the mod) | 12 (order) | 5 (guess) | not found | no | Strike+ASWBomb | not found |
| ara_pucara | Argentina (not a supplier in the mod) | 12 (order) | 2 (source) | not found | no | AntiShip+Strike | not found |
| ara_s-61d | USA | 12 (order) | 4 (source) | not found | yes | ASW+ASWKiller | $1039 in 1980 |
| fab_c-95 | Brazil (not a supplier in the mod) | 12 (order) | 2 (source) | not found | no | Strike | not found |
| fr_alouette_II | France | 12 (order) | 1 (source) | not found | no | AntiShip | not found |
| fr_alouette_III | France | 12 (order) | 2 (source) | not found | yes | AntiShip+ASW | not found |
| fr_f1a | France | 36 (order) | 1 (source) | not found | no | AntiShip+Strike | not found |
| fr_f1c | France | 24 (order) | 1 (source) | not found | no | AirToAir+AntiShip | not found |
| fr_f1e | France | 36 (order) | 1 (source) | not found | no | AntiShip+Strike+AirToAir | not found |
| iaf_f-4e_kurnass | USA | 12 (order) | 2 (source) | not found | no | AntiShip+Strike+AirToAir | $2710 in 1980 |
| iaf_md500 | USA | 24 (order) | 2 (guess) | not found | no | AntiArmor | not found |
| iqaf_md500 | USA | 12 (order) | 2 (guess) | not found | no | CAS+Recon | not found |
| iriaf_ah-1j | USA | 24 (order) | 2 (source) | not found | yes | AntiShip+AntiArmor | not found |
| iriaf_f-14a | USA | 24 (order) | 2 (source) | not found | yes | AirToAir+AirToAirLongRange | $2885 in 1980 |
| iriaf_f-4d | USA | 12 (order) | 2 (source) | not found | no | Strike+AirToAir | $2660 in 1980 |
| iriaf_f-4e | USA | 20 (order) | 2 (source) | not found | no | Strike+AntiArmor+AirToAir | $2710 in 1980 |
| irina_sh-3d | Italy (not a supplier in the mod) | 24 (order) | 4 (source) | not found | yes | ASW+ASWKiller | $1039 in 1980 |
| jasdf_f-4ej | Japan | 24 (guess) | 2 (source) | not found | no | AirToAir | $2710 in 1980 |
| jasdf_t-2 | Japan | 27 (guess) | 2 (source) | not found | no | AirToAir | not found |
| jmsdf_hss-2 | Japan | 24 (guess) | 4 (source) | not found | yes | ASW+ASWKiller | $1039 in 1980 |
| jmsdf_ps-1 | Japan | 36 (guess) | 12 (source) | not found | no | ASW | not found |
| pla_f-5 | China | none | 1 (source) | not found | no | AirToAir | not found |
| pla_h-6a | China | 12 (guess) | 6 (source) | not found | no | StrikeHeavy | not found |
| pla_q-5a | China | 32 (order) | 1 (source) | not found | no | Strike | not found |
| pla_z-8 | China | none | 5 (guess) | not found | yes | ASWKiller | not found |
| plan_sh-5 | China | none | 8 (source) | not found | no | ASW+AntiShip | not found |
| raaf_n22 | Australia (not a supplier in the mod) | 12 (order) | 2 (guess) | not found | no | Strike | not found |
| raaf_searchmaster_b | Australia (not a supplier in the mod) | 18 (order) | 4 (guess) | not found | no | Strike+ASWBomb | not found |
| raaf_searchmaster_l | Australia (not a supplier in the mod) | 18 (order) | 4 (guess) | not found | no | Strike+ASWBomb | not found |
| raf_gr3 | UK | 36 (order) | 1 (source) | not found | yes | Strike+StrikeHeavy+AirToAir | not found |
| raf_scout_ah1 | UK | 12 (order) | 2 (source) | not found | no | AntiShip | not found |
| raf_victor | UK | none | 5 (source) | not found | no | StrikeHeavy | not found |
| raf_vulcan | UK | none | 5 (source) | not found | no | StrikeHeavy | not found |
| ran_a-4g | USA | 21 (order) | 1 (source) | not found | yes | Strike+AntiShip+AirToAir | not found |
| rn_canberra | UK | 35 (order) | 3 (source) | not found | no | Strike | not found |
| rn_nimrod_mr1 | UK | 44 (order) | 13 (source) | not found | no | ASW | not found |
| rn_wasp_has1 | UK | 7 (order) | 2 (source) | not found | yes | ASW+AntiShip | not found |
| rn_wessex_has1 | UK | 12 (order) | 4 (guess) | not found | yes | Transport | not found |
| rn_wessex_has3 | UK | 12 (guess) | 4 (guess) | not found | yes | ASW | not found |
| rn_wessex_hu5 | UK | 12 (guess) | 2 (source) | not found | yes | AntiShip | not found |
| usaf_b-52d | USA | none | 6 (guess) | not found | no | StrikeHeavy | $6420 in 1980 |
| usaf_b-52g | USA | none | 6 (guess) | not found | no | AntiShipHeavy+StrikeHeavy | not found |
| usaf_f-15a | USA | 12 (order) | 1 (source) | not found | no | AirToAir | $3518 in 1980 |
| usaf_f-15c | USA | 36 (order) | 1 (source) | not found | no | AirToAir | $3518 in 1980 |
| usaf_f-4d | USA | 12 (order) | 2 (source) | not found | no | Strike+AirToAir | $2660 in 1980 |
| usaf_f-5a | USA | 12 (order) | 1 (source) | not found | no | AirToAir+Strike | $326 in 1973 |
| usmc_ah-1t | USA | 24 (guess) | 2 (source) | not found | yes | AntiArmor | not found |
| usmc_av-8a | UK | 24 (order) | 1 (source) | not found | yes | Strike+AntiShip+AirToAir | not found |
| usn_a-3b | USA | none | 3 (source) | not found | yes | Strike | not found |
| usn_ea-6b | USA | 36 (guess) | 4 (guess) | 4 | yes | SEADAdvanced | not found |
| usn_f-4j | USA | 24 (guess) | 2 (source) | 12 | yes | AirToAir+Strike | $2250 in 1980 |
| usn_fa-18a | USA | 30 (order) | 1 (source) | 12 | yes | AntiShip+Strike+AirToAir | not found |
| usn_p-2h | USA | 12 (order) | 8 (source) | not found | no | ASW+StrikeHeavy | not found |
| usn_ra-3b | USA | none | 3 (guess) | not found | yes | Recon | not found |
| usn_ra-5c | USA | 24 (guess) | 2 (source) | not found | yes | Recon | not found |
| usn_s-2e | USA | 12 (order) | 4 (source) | not found | yes | ASW+ASWBomb | not found |
| usn_sh-2f | USA | 24 (order) | 3 (source) | not found | yes | ASW | $722 in 1980 |
| wp_ka-25 | USSR | 12 (order) | 4 (source) | not found | yes | ASWKiller+ASWBomb | not found |
| wp_ka-25ts | USSR | 12 (guess) | 4 (source) | not found | yes | AEW | not found |
| wp_ka-29 | USSR | 18 (guess) | 3 (guess) | not found | yes | Strike | not found |
| wp_lim-6 | Poland (not a supplier in the mod) | none | 1 (source) | not found | no | Strike+StrikeHeavy | not found |
| wp_mig-23mld | USSR | 12 (order) | 1 (source) | not found | no | AirToAir | not found |
| wp_mig-25bm | USSR | 12 (guess) | 1 (source) | not found | no | SEAD | not found |
| wp_mig-25p | USSR | 12 (order) | 1 (source) | not found | no | AirToAirIntercept | not found |
| wp_mig-25pd | USSR | 12 (order) | 1 (source) | not found | no | AirToAirIntercept | not found |
| wp_mig-25rb | USSR | 12 (order) | 1 (source) | not found | no | Strike+Recon | not found |
| wp_mig-27 | USSR | 12 (order) | 1 (source) | not found | no | AntiShip+Strike | not found |
| wp_su-15 | USSR | 18 (guess) | 1 (source) | not found | no | AirToAir | not found |
| wp_su-24m | USSR | 12 (order) | 2 (source) | not found | no | AntiShip+Strike | not found |
| wp_tu-16 | USSR | 12 (order) | 7 (source) | 11 | no | StrikeHeavy+Strike | not found |
| wp_yak-38 | USSR | 18 (guess) | 1 (source) | 12 | yes | Strike+AntiShip+AirToAir | not found |

Flying-hour costs come from an IDA study of 1984, quoted in running-costs.md. The F-5A's comes from Knaack.

## Weapons

| Pattern | Price (millions) | Confidence | Basis |
|---|---|---|---|
| w:fr_as11 | 0.0019 USD 1968 | low | SS.11, about $1,900 in the late 1960s (https://weaponsystems.net/system/1468-Nord+SS.11) |
| w:fr_as12 | 0.008 USD 1968 | guess | about four times the AS.11, a missile well under half its weight |
| w:fr_super-530f | 0.275 USD 1980 | low | the existing w:fr_super530* row does not match this name because of the hyphen |
| w:fr_samp_* | 0.001 USD 1975 | low | as the other iron bombs in costs.csv |
| w:usa_bgm-71a | 0.0039 USD 1972 | medium | Netherlands bought 5376 for $21m; SIPRI |
| w:usn_agm-65* | 0.0228 USD 1972 | medium | Iran bought 2500 for $57m; SIPRI. A 1984 US list gives $17,033 (https://www.bulletpicker.com/pdf/Weapons-File-1984.pdf) |
| w:usn_agm-88* | 0.288 USD 1984 | medium | US Weapons File 1984 (https://www.bulletpicker.com/pdf/Weapons-File-1984.pdf) |
| w:usaf_aim-9[ej] | 0.0267 USD 1977 | medium | Greece bought 300 AIM-9J for $8m; SIPRI. The AIM-9E should cost less |
| w:usn_mk13 | 0.05 USD 1965 | guess | as the Mk 44; the Mk 13 was a wartime torpedo out of production |
| w:is_gabriel_3as | 0.2 USD 1982 | guess | as the Exocet |
| w:wp_at-1 | 0.05 USD 1965 | guess | as the Mk 44 |
| w:wp_aa-3* | 0.06 USD 1970 | guess | two-thirds of the AA-7 estimate in costs.csv |
| w:wp_as-11 | 0.288 USD 1984 | guess | as the HARM |
| w:pla_yj-1 | 0.5 USD 1988 | guess | as the YJ-8 estimate in costs.csv |

None of these patterns overlaps a row already in costs.csv.

## Conflicts

- **S-2E.** costs.csv has $0.2m, for second-hand aircraft. New ones cost Australia about A$1.97m each in 1966.
- **F-15C.** costs.csv has an undated fact-sheet $29.9m, entered as 1998. The FY1979 flyaway cost was $14.5m.
- **Wasp.** costs.csv has $0.25m by analogy with the Alouette III. New Zealand paid about $0.35m each in 1965.
- **Dagger.** costs.csv has $109.2m for 26. SIPRI gives $185m.
- **A-4P.** costs.csv has $7.1m for 50. SIPRI gives $8.7m.
- **Iran's F-14A.** $1.8bn for 80 is $22.5m each in 1974, with support. The existing US price is used instead, so the same aircraft costs the same.
- **Pucará.** $0.58m each looks low for a new twin-turboprop. The Uruguay sale may have been subsidised.
- **B-707.** Only its price new is known, $15.75m in 1975. Its radar fit is not in the price.
- **Z-8.** It entered service after 1985.

## Not found

- Any Soviet price for the Su-15, Ka-25PL, Ka-29 or MiG-25BM.
- Any price for the RA-5C, T-2 or EMB-111.
- Prices for the AS.12, Gabriel III, Mk 13, AT-1, AA-3, AS-11 and YJ-1 weapons.

## Left out

| Files | Why |
|---|---|
| civ_707, civ_c340, civ_dc-10, civ_e100, civ_h700, civ_il-18, civ_il-62, civ_tu-154, civ_v35 | civil |
| usn_qh-50c, usn_qh-50d | drones |
| fr_as-350, raf_sc-7, usaf_c-130, usaf_c-141b, usaf_vc-137c, usn_ch-46 | transports |
| raf_victor_k2, usaf_kc-10, usn_ka-3b, usn_eka-3b | tankers; the EKA-3B also jams radar |
| jmsdf_us-1, usaf_hh-3 | rescue, no weapons |
| wp_mig-25pu | trainer |
| wp_tu-16p | jammer, no weapons |
| fr_h700 | an armed business jet nobody sold |
| usn_v-19a, wp_mig-23a, wp_p-42, wp_p-42_rldn, wp_taifun, wp_taifun_ew | planned or imagined, never in service |
| wp_mig-28 | fictional |
