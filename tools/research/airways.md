# Airways over each place

Airliners a day that cross each place without landing there. The figures feed tools/airways.csv. Flights to or from airports on the map are in tools/life.csv.

No 1980s count was found for any place, so every figure is recent.

La Pérouse Strait has no airway by decision. In the 1980s the Soviet Union closed the airspace over Sakhalin and the Kurils to foreign airliners, so none crossed the map.


```csv

## How the figures were made: Hormuz to the Aegean

- No 1980s figure was found for any map. Every row uses a recent year.
- Airports inside the boxes include Dubai, Sharjah, Abu Dhabi, Al Ain and Bandar Abbas (Hormuz), Malaga, Jerez, Gibraltar and Tangier (Gibraltar), Tunis, Monastir, Enfidha, Malta, Palermo and Catania (Sicily), Bari, Brindisi and Tirana (Otranto), and Athens, Izmir, Heraklion, Rhodes and Dalaman (Aegean). The national overflight counts used here already leave out flights to or from that country's airports.
- A national count is not a box count. Each row says whether the figure is likely too high or too low for the box.
- One check supports the Eurocontrol method. For Albania in 2024, Eurocontrol FIR flights (1,013 a day) minus Tirana movements (187 a day) gives 826 a day. Albcontrol publishes 829 a day.
- The 2026 Gulf conflict distorts traffic. The 2026 figures were not used.

## Strait of Hormuz

- Found: UAE overflight shares for 2023. A slide lists overflights 33%, arrivals 32%, departures 32%, domestic and other 3%. The text extraction did not tie each share to its label for certain. Only 33% for overflights fits, because arrivals and departures must be equal. The slide was seen only as a search-engine extract, because its server did not resolve. Check it before relying on it.
- Older direct count: 12,903 UAE overflights in August 2012, about 416 a day (The National, https://www.thenationalnews.com/business/the-skies-over-the-emirates-get-busier-1.352937).
- Muscat FIR context: 82% of 643,000 movements in 2024 were overflights. Muscat FIR carried about 2,050 flights a day before the 2026 crisis. Many of these flights never reach the box (for example Gulf to Africa via south Oman). The Muscat figures were not used for the row.
- Not found: any split by exit point (for example India versus Pakistan) in normal times. Not found: overflights of the Tehran FIR along the Iranian coast. The ICAO Muscat FIR briefing gives exit points (MENSA, PASOV, RASKI, SODEX) for October 2026 only: https://www.icao.int/sites/default/files/APAC/Meetings/2026/2026%20SAMI-1/03-Presentations/SP05%20Rev.1%20Abnormal%20Air%20Traffic%20Flows%20in%20Muscat%20FIR%20.pdf
- UAE normal daily traffic was 3,078 flights on 27 Feb 2026 (ICAO MIDANPIRG/23 PPT-76): https://www.icao.int/sites/default/files/MID/MeetingDocs/2026/MIDANPIRG-23%20%26%20RASG-MID-13/Meeting%20Documentation/PPT-76.pdf

## Strait of Gibraltar

- Found: Seville ACC overflights (flights with no Spanish origin or destination). July 2019 had 10,269. Q1 2017 had 19,302, about 214 a day. Seville ACC also covers the western Mediterranean, so part of this count misses the box.
- Morocco total: 236,454 overflights of Moroccan airspace in 2019, about 648 a day (ONDA figures via FNH, https://fnh.ma/article/actualite-economique/onda-hausse-de-11-18-du-trafic-aerien-en-2019). Most of these use the Atlantic routes to the Canaries, West Africa and South America, west of the box. This figure was not used for the row.
- Not found: a count for Spain to Morocco and Africa flights. These cross the box but Seville does not count them as overflights. Not found: a count for an east-west Atlantic to Mediterranean flow (for example Canaries or Lisbon to Algeria, Tunisia or Italy). That flow exists but has no row.

## Strait of Sicily

- Found: Tunisian overflights of 53,718 in 2023 and 61,617 in 2024. A June 2024 news report gives 24,902 for January to May 2024. That fits the yearly total. The report's wording ("24,902 more movements") seems to be a misprint.
- Found: Malta FIR traffic, about 255 overflights a day in 2025 and 220 in 2024 (Eurocontrol data). MATS reports 129,900 movements in 2019 in total. The MATS annual reports could not be opened.
- Possible double count: some east-west Tunisian overflights may also pass through Malta FIR.
- Not found: overflights of Sicily and the Rome FIR south of 38.6 N. Not found: any split of Malta FIR overflights by longitude.

## Strait of Otranto

- Found: Albcontrol publishes overflight counts. There were 253,521 in 2023 and 303,567 in 2024. The busiest day of 2024 was 3 August, with 1,684 flights in total. The top en-route users are Emirates, British Airways, Turkish Airlines, Aegean, Ryanair, easyJet, Jet2, TUI, Saudia and Egyptair. That fits a flow from the UK and Western Europe to Greece, Turkey, Egypt and the Gulf.
- 2025 estimate from Eurocontrol data: 1,099 FIR flights a day minus 192 Tirana movements gives about 907 overflights a day.
- Not found: a count for flows over Puglia and the Otranto Channel on the Italian side (Brindisi ACC). These are real, for example France or Spain to Greece. They have no row. ENAV publishes only growth rates for overflights.

## Aegean Sea

- **Changed:** the two Egypt rows now share 423 flights a day, down from 1,062. Eurocontrol publishes 423 flights a day between Egypt and Europe in 2025, a record. The old rows gave Egypt 1,062 a day, which is 2.5 times all Egypt–Europe traffic.
- **Changed:** the Rhodes row now holds the rest of the Greek overflights: 1,592 − 423 = 1,169 a day. It now covers Cyprus, Israel, southern Türkiye (such as Antalya) and the Middle East. These flows all cross the Aegean or pass Rhodes. The total for the map stays at 1,592.
- **Design choice:** the 423 is split equally between the two Egypt rows. No split by European country was found.
- **Upper bounds:** the 423 include Egypt–Greece and Egypt–Türkiye flights, which do not overfly the box.
- **Season:** Egypt–Europe traffic ranged from 361 flights a day in January to 474 in October 2025.
- **Not found:** an HCAA count of overflights, or any count per airway. Eurocontrol's 1,508 flights a day between Europe and the Middle East cannot be used. Most Europe–Gulf flights cross Türkiye, not the Aegean.
- URLs:
  - https://www.eurocontrol.int/archive_download/all/node/16276
  - https://www.eurocontrol.int/publication/how-north-africa-has-become-europes-largest-regional-aviation-flow-2026
  - https://www.eurocontrol.int/sites/default/files/2026-01/eurocontrol-european-aviation-overview-20260123-2025-review.pdf



## Strait of Dover

- **Changed:** all three rows now use DSNA's 2025 counts. The counts are UK–Spain 870, Benelux–Spain 352 and UK–Italy 328 overflights of France a day. In 2024 they were 823, 317 and 293.
- **Changed:** the share of UK flights that cross the box now comes from UK CAA passenger data for 2025, by UK airport. The old shares were guesses.
  - UK–Spain: 31.8% of passengers use airports inside the box and 22.5% use airports west of 2.5 W. 45.7% remain, which gives 398 flights a day (was 450).
  - UK–Italy: 45.7% use airports inside the box. 54.3% remain, which gives 178 flights a day (was 175).
- **Limits:** passenger shares stand in for flight shares. Heathrow uses larger aircraft, so its share of flights is likely smaller than its share of passengers. The 2.5 W rule is a design choice.
- **Benelux–Spain:** still half of the DSNA count (176). No split by destination was found.
- **Transatlantic:** still no row. Eurocontrol gives country pairs for 2025, such as Germany–US 155 and Netherlands–US 75 flights a day. No source says how many of these cross the box. NATS reports transatlantic overflights only as monthly growth rates.
- **1980s:** no figure found for any of the four maps.
- URLs:
  - https://www.ecologie.gouv.fr/sites/default/files/documents/RA%20DSNA%202025%20BAT%20web%20VFF.pdf
  - https://www.caa.co.uk/data-and-analysis/uk-aviation-market/airports/uk-airport-data/uk-airport-data-2025/annual-2025/
  - https://www.nats.aero/news/uk-air-traffic-rises-in-september-amid-strong-transatlantic-growth/


## Danish Straits

- **No change.** No count per flow, sector or airway was found.
- **Check:** Eurocontrol counts 1,835 flights a day in Danish airspace in 2018 and 1,834 in 2019. This matches Naviair's 669,725 IFR flights in 2018, so the base total holds. The 50% overflight share is still from a Statista chart.
- **Not used:** Eurocontrol's 2025 figure of 1,644 flights a day. Eurocontrol gives no Danish departure and arrival total for 2025, so no overflight count can be derived. Overflights also changed after 2022: Russian airspace closed, and transatlantic routes shifted south.
- **Design choice:** the equal split between the two flows remains.
- URLs:
  - https://www.eurocontrol.int/performance/prb-monitoring/rp4/test/rp3/2024/denmark/capacity.html
  - https://www.statista.com/statistics/802481/distribution-of-air-traffic-in-danish-airspace/


## Bab el-Mandeb

- **Found:** the World Bank's 2010 Yemen air transport study quotes Yemeni controllers: the system "allows to handle well the 100 to 120 daily overflights". The study uses 120 a day (43,800 a year) to estimate overflight fees. The missions took place in 2008 and 2009, before the war.
- **Not found:** how many of those flights cross the map. The Sanaa FIR also covers eastern Yemen and a large part of the Indian Ocean. Some overflights there never come near the map. The 50% share and the equal split between two rows are design choices.
- **Flows that cross the map (great circle):** Addis Ababa to Dubai, Doha, Abu Dhabi, Sharjah, Riyadh, Dammam, Kuwait, Bahrain and Muscat. Also Addis Ababa to Beijing, Shanghai, Seoul, Tokyo and Delhi. Also Entebbe and Kigali to the Gulf, Nairobi to Doha, Riyadh and Kuwait, and Mogadishu to Istanbul.
- **Not counted:** no current schedule count was made. Flightconnections pages for Addis Ababa and the Gulf returned no data. Current routings also avoid much of Yemen because of the war.
- **Also not found:** Djibouti, Eritrean or MIDRMA overflight counts by airway for any year before 2015. MIDRMA's 2017 report gives 9,573 flights in one month at IMKAD, a Sanaa–Muscat boundary point far east of the map, during the war.
- URLs:
  - https://documents1.worldbank.org/curated/en/129741468340297352/pdf/491770ESW0WHIT1ansport0Sector0Yemen.pdf (paragraph 51, and the "Air Traffic Control Income" table on page 46)

## Gulf of Suez and Strait of Tiran
- **Found:** NANSC (the Egyptian air navigation service) published flights a day at each crossing point between the Cairo and Jeddah FIRs. The normal day was 2 November 2024:

  | Point | Flights a day |
  |---|---|
  | KITOT | 212 |
  | PASAM | 229 |
  | SILKA | 210 |
  | IMRAD | 30 |
  | GIBAL | 59 |
  | DEDLI | 126 |

  GIBAL and DEDLI lie south of the box and are left out. The four points inside the box carry 681 flights a day.
- **Crisis day:** on 13 June 2025, KITOT rose to 576 and SILKA to 585.
- **Direction:** five points are one-way and one is two-way. The slide does not say which is which, except that IMRAD appears as the two-way point.
- **Caveat:** these counts are a single normal day. They include a few flights to or from Sharm el-Sheikh, Hurghada and Tabuk, which are inside the box.
- **Not found:** a count for the Cairo–Amman point ULINA, near Taba, which also lies in the box. Flights from Israel to Asia over Eilat and Aqaba were not counted either.
- **Context:** NANSC puts the whole Cairo FIR at over 2,500 flights a day in 2025, including landings.
- URL: https://www.icao.int/sites/default/files/MID/MeetingDocs/2025/GASep-CZ%20Seminar/8.1-MID-Region-Tension-Cairo-FIR.pdf

## Shatt al-Arab
- **Found:** a derived count of Kuwait FIR overflights, about 550 a day in 2025. The derivation is in the CSV row.
- **Iraq:** ICAO puts Baghdad FIR overflights at about 385 a day before August 2014, falling to 53 a day after it. Iraq's GCANS says overflights exceeded 700 a day in mid-2025.
- **Route overlap:** most Gulf–Europe flights over Iraq enter or leave through the Basra and Kuwait corridor, so the Iraqi and Kuwaiti figures overlap. Some enter Iraq from Saudi Arabia, west of the box.
- **Not found:** a figure for traffic over Iranian Khuzestan or along the Iranian side of the Gulf.
- **1980s:** no figure found. The Iran–Iraq war (1980 to 1988) made the area a war zone, and Gulf–Europe traffic then flew over Saudi Arabia, Jordan and Syria. Overflights of the box were probably close to zero, but no source confirms this.
- URLs:
  - https://www.alraimedia.com/article/1731580
  - https://www.rudaw.net/english/middleeast/iraq/10072025
  - https://www.icao.int/MID/Documents/2014/SCM-ATM%20Contingency%20Arrangements/WP%207.pdf
  - https://www.icao.int/sites/default/files/MID/MeetingDocs/2026/ICAO%20SCM%20and%20RACF%20Workshop/3-%20SCM%20Documentation/1.3C-Challenges-faced-by-Baghdad-FIR.pdf (names routes M860, M688 and L718)


```csv

## How the figures were made: Spratlys to Sulu

- Every South China Sea figure comes from the ICAO traffic sample. This sample counts every flight on a route section during December. Flights a day = December count / 31.
- A check backs this method up. China reports that 21 flights a day were 7% of all flights on L642 and M771 from January to June 2025. That puts the total at about 300 a day. The December 2024 sample gives 4819 + 3504 = 8323, which is 268 a day.
- Each line runs between two real airway waypoints outside the map. The line follows the airway across the map to within about 0.5 degrees.
- Waypoint positions come from the X-Plane / FlightGear navigation data, cycle 2013.10. Waypoints on current routes have barely moved since then.
- Two lines use a stand-in endpoint:
  - The M300 western end (10.53, 76.0) is the Madurai to ESPAP leg extended west.
  - The N884 and M767 endpoints were picked so each straight line passes within 0.1 degrees of the waypoints inside the map: LAXOR and LULBU for N884, TEGID and TOSOV for M767.
- No 1980s figure was found for any map. All figures are recent.


## Spratly Islands

- **Found:** three pairs of one-way routes cross the map, all to and from Singapore:
  - L642 and M771 link Singapore and Hong Kong.
  - L625 and N892 link Singapore with Taipei and Seoul.
  - N884 and M767 link Singapore with Manila and Tokyo.
- **Cross-check:** Singapore's monitoring agency counted 6924 flights on N892, L625, N884 and M767 at its monitored fixes in December 2024. That is about 223 a day. The four rows above add up to 158 a day. The higher count covers more of each route.
- **Landings inside the map:** two airports are inside the map: Cam Ranh (12.0 N, 109.2 E) and Puerto Princesa (9.7 N, 118.8 E). Flights to them barely use these routes, so no deduction was made.
- **Not counted:** several smaller crossing routes have no published count:
  - M765 and N500 link Ho Chi Minh City and Manila.
  - M772 and M754 run north from Brunei and Kota Kinabalu.
  - W17 and B348 serve Puerto Princesa.
- URLs:
  - https://www.icao.int/sites/default/files/APAC/Meetings/2025/2025%20SCSTFRG13/3-Working%20Papers/A3WP07-Traffic-Sample-Data-Visualization-over-the-South-China-Sea-Airspace-Secretariat-1.pdf
  - https://www.icao.int/sites/default/files/APAC/Meetings/2025/2025%20SCSTFRG13/3-Working%20Papers/A2WP05-China-Post-Trial-Assessment-of-20NM-Separation-on-Routes-L642-and-M771.pdf
  - https://www.icao.int/sites/default/files/APAC/Meetings/2023/2023%20SCSTFRG11/3-Working%20Papers/AI4-WP11-Concept-Review-of-South-China-Sea-Airspace-Structure.pdf (which city pairs each route pair serves)
  - https://www.icao.int/sites/default/files/APAC/Meetings/2025/2025%20RASMAG30/3-Working%20Papers/WP17-SEASMA-Horizontal-Safety-Report.pdf

## Gulf of Tonkin

- **Found:** two Bangkok to Hong Kong routes cross the map.
  - A202 runs from Savannakhet across Vietnam near Vinh, then over the Gulf, north of Hainan. Its VILAO to ASSAD section lies inside the map.
  - A1 passes south of Hainan and only clips the south-east corner.
- **Excluded:** flights to Hanoi, Haiphong, Vinh, Dong Hoi, Haikou, Sanya and Beihai, since those airports are inside the map.
- **Not counted:** several flows have no published count:
  - Guangzhou to Vientiane overflights on R474 and W1 near Hanoi.
  - Ho Chi Minh City and Da Nang flights to southern China.
- URLs:
  - https://www.icao.int/sites/default/files/APAC/Meetings/2025/2025%20SCSTFRG13/3-Working%20Papers/A3WP07-Traffic-Sample-Data-Visualization-over-the-South-China-Sea-Airspace-Secretariat-1.pdf
  - https://www.icao.int/sites/default/files/APAC/Meetings/2023/2023%20SCSTFRG11/3-Working%20Papers/AI4-WP10-Feasibility-Study-on-Re-designation-of-ATS-Route-A1-to-Unidirectional-Route.pdf (A1 in the Sanya FIR runs IKELA, LENKO, BUNTA; Sanya traffic joins at LENKO)

## Palk Strait

- **Found:** two through routes from the Gulf to Southeast Asia cross the map. Sri Lanka's air navigation plan names M300 and P570 as carrying the heavy flow between Europe and the Middle East and Southeast Asia.
  - M300 crosses southern India at Madurai, then the Palk Strait.
  - P570 crosses from Trivandrum over Colombo.
- **Why the figures are low confidence:** the only route-level count is a bar chart of December 2025 traffic sample records. Its records are summed over eight FIRs, so one flight can appear more than once. The division by 3 FIRs is an estimate.
- **Excluded:** two routes start at Colombo, which is inside the map, so they carry Colombo traffic:
  - P762 runs from Colombo to Bangkok.
  - L645 runs from Colombo to Phuket.
- **Wider total:** in 2016 Sri Lanka's Director General of Civil Aviation said about 200 aircraft a day overfly Sri Lanka without landing. That figure covers the whole Colombo FIR. Most of that FIR is ocean south of the map, so the figure was not used for a row.
- **Not counted:** Indian domestic flights between Chennai and Trivandrum over Madurai. They clip the north-west corner, and no count was found.
- URLs:
  - https://www.icao.int/sites/default/files/APAC/Meetings/2026/2026%20RASMAG-31/03-Working%20Papers/WP13%20BOBASMA%20Horizontal%20Safety%20Monitoring%20Report.pdf
  - https://caa.lk/images/stories/pdf/guidance_materials/subject_specific/air_traffic_services/Sri_Lanka_Air_Navigation_Plan_2022-2036_Initial.pdf
  - https://adaderana.lk/news/36357 (4 August 2016)

## Strait of Malacca

- **Found:** schedule counts for four flows, 121 flights a day in total. Medan to Jakarta is by far the largest: about 64 a day both ways.
- **Excluded:** flights to Kuala Lumpur (KUL and Subang), Singapore, Johor Bahru, Batam, Pekanbaru and Tanjung Pinang. All these airports are inside the map.
- **Great circles that miss the map:** Jakarta to the Gulf, Jeddah, Medina, Istanbul, Mumbai and Colombo. These all pass west of 100° E. Jakarta to Hong Kong, China, Ho Chi Minh City and Hanoi passes east of 104.7° E.
- **Not counted:** Don Mueang to Perth, and Halim to Medan beyond the 31 a month on Medan's list. Also not counted: Penang to Kuching and Kota Kinabalu, whose great circles pass just north of the map.
- **Not found:** an ICAO traffic sample by airway for the Jakarta FIR. AirNav Indonesia's safety reports to ICAO give risk figures only, not route counts.
- URLs:
  - https://www.flightconnections.com/flights-from-jakarta-cgk-to-medan-kno (Medan list)
  - https://www.flightconnections.com/flights-from-banda-aceh-btj-to-jakarta-cgk (Jakarta CGK list)
  - https://www.flightconnections.com/flights-from-jakarta-cgk-to-penang-pen (Penang list)
  - https://www.flightconnections.com/flights-from-jakarta-cgk-to-bangkok-bkk (Bangkok list)
  - https://www.flightconnections.com/flights-from-perth-per-to-phuket-hkt (Phuket list)
  - https://www.oag.com/hubfs/Free_Reports/Busiest%20Routes/2019/busiest-routes-2019.pdf (Jakarta–Medan is not in the 2019 top 20 domestic routes, so it had fewer than 26,286 flights that year, or 72 a day)

## Sulu and Celebes Seas

- **Found:** schedule counts for three flows, 55 flights a day in total.
- **Excluded:** Zamboanga, Sandakan, Tawau, Cotabato, Jolo and Tawi-Tawi, which are inside the map. Kota Kinabalu flights were not counted, because their great circles pass outside the map.
- **Corner clips left out:** Singapore to Cebu (85 a month) and Sydney to Chongqing (9 a month).
- **Not counted:** Manado's international flights to China. Flightconnections returned no data for Manado. Jakarta has no non-stop flights to Cebu or Davao.
- **Not found:** an ICAO traffic sample for routes A461, A583 or G578 south of the Visayas. No CAAP overflight figure was found.
- URLs:
  - https://www.flightconnections.com/flights-from-jakarta-cgk-to-denpasar-dps (Denpasar list)
  - https://www.flightconnections.com/flights-from-denpasar-dps-to-manila-mnl (Manila list)
  - https://www.flightconnections.com/flights-from-hong-kong-hkg-to-melbourne-mel (Melbourne list)
  - https://www.flightconnections.com/flights-from-hong-kong-hkg-to-sydney-syd (Sydney list)
  - https://www.flightconnections.com/flights-from-guangzhou-can-to-adelaide-adl (Adelaide list)
  - https://www.flightconnections.com/flights-from-hong-kong-hkg-to-darwin-drw (Darwin list)
  - https://www.flightconnections.com/flights-from-singapore-sin-to-davao-city-dvo (Davao list)
  - https://www.flightconnections.com/flights-from-singapore-sin-to-cebu-ceb (Cebu list)

## How the figures were made: the Americas

- Two ICAO studies give route-level counts. Neither is recent; no newer route-level counts were found.
  - **ICAO SAM ATSRO/3-WP/05 (2011).** South American states recorded every flight in their upper airspace from 1 to 31 July 2009. The appendices list flights by airway and by origin and destination. The Bogota/Barranquilla FIR list has almost no flights to Colombian airports (Bogota appears 9 times in 5257 flights), so it covers overflights. The Panama FIR list breaks down only its two busiest airways, UA317 and UL780. These cover 25% of its traffic, so the Bogota/Barranquilla list was used instead.
  - **ICAO Caribbean/South American Regional Traffic Forecasts 2011-2031.** This gives yearly aircraft movements for the top 25 city pairs, from OAG schedules. Its appendix A also has full-year 2011 flight data for the Central American FIR (COCESNA).
- A city pair was counted for a map when its great-circle path passes through the box and neither airport is inside it. Real airways bend away from great circles, so pairs near a box edge are uncertain.
- Each row is a lower bound, because only the busiest routes and city pairs are listed in the sources.
- No 1980s figure was found for any map.
- Panama Canal rows 1 and 2 overlap a little. Both count Central America and North America flights near the box's south-west corner, but over different city pairs.

## Florida Straits

- **Found.** Cuba's air navigation company (ECNA) reported more than 260,000 overflights of the Havana FIR in 2023. It reported a daily average above 800 since December 2023. That figure counts overflights only, but it covers the whole FIR, from about 85°W to 73°W. No split by route or sector was published. The box covers only the western third of Cuba.
  - https://www.directoriocubano.info/panorama/cuba-bate-record-de-operaciones-en-su-espacio-aereo-estas-son-las-tarifas-de-sobrevuelo/ (1 April 2024)
  - https://oncubanews.com/cuba/cuba-registra-cifras-ineditas-diarias-en-operaciones-de-sobrevuelos-en-su-espacio-aereo
- **Found.** The row from Atlanta and other US cities to South America comes from the 2009 ICAO sample.
- **Not found.** No counts were found for three flows that cross western Cuba:
  - US east coast and Canada to Cancún. ICAO NACC papers name airway UM463 for this flow.
  - US east coast to Central America, for example New York or Orlando to San Jose.
  - Europe to Mexico.
- **Why the gap is not filled.** ECNA's 800 a day would be an upper bound. Splitting it by area would be a guess, so no share was estimated. A 2019 paper counts overflights by Havana FIR sector, but its chart could not be read and it does not say where the sectors are: https://www.redalyc.org/journal/7019/701977488003/html/
- **Excluded.** Miami, Fort Lauderdale, Key West, Havana and Varadero are inside the box. Their flights are excluded, including all Miami to Central and South America traffic.
- **Airways.** Civil flights cross Cuba through three corridors:
  - Giron, in the west. It runs through the box and is used by flights to Grand Cayman and Jamaica (G448/UG448).
  - Maya, in the centre.
  - Nuevas, in the east (B505/UB503).
  - Source: https://www.pprune.org/caribbean-latin-america/129359-flying-over-cuban-airspace.html

## Panama Canal

- **Found.** The trunk from North America to the Pacific coast of South America is the largest overflight flow: 55 a day in July 2009. Its airways are UL780 and UG437, plus parallel routes UG426, UA319 and UA553.
- **Found.** The Mexico City and San Jose to Bogota flow uses 2011 schedule counts. In the 2009 Panama data, only 28 Mexico City-Bogota flights in July used UA317. The rest took other airways, so this row has low confidence.
- **Not found.** No count was found for US to Bogota, Medellin and Cali, for example Miami-Bogota and Atlanta-Bogota. These flights cross the box. The 2009 sample leaves them out because they land in Colombia. Airline press releases give only single routes, for example Medellin-Miami at 7 flights a week (LATAM, 2023).
- **Excluded.** Panama City (Tocumen and Albrook) and Cartagena are inside the box. All Copa hub traffic is excluded.
- **Context.** A May 2026 article puts traffic in Panama airspace at about 400 flights a day, landings included: https://nexo.la/rediseno-espacio-aereo-panama-tocumen/
- Sources:
  - https://www.icao.int/sites/default/files/sp-files/SAM/Documents/2011/ATSRO3/SAMATSRO3_Item2_WP05.pdf
  - https://www.icao.int/sites/default/files/sp-files/sustainability/Documents/Caribbean-SouthAmerican-RTF_en.pdf

## San Andrés

- **Found.** The box lies on the western Caribbean flows between North America and Panama or South America. It also lies on flows between Costa Rica and Miami or the Caribbean islands. San Andrés airport itself is excluded.
- **Not found.** Many Copa flights to Panama City cross the box, from Orlando, Atlanta, Houston, Dallas, Mexico City and Cancún. Their counts were not found in the sources, so the rows undercount this flow.
- **Left out.** Guatemala City-Panama City (2939 a year in 2011) was left out because its great circle only touches the box's south edge.
- **Context.** The Central American FIR handled 404 flights a day on average in 2011, landings included. That covers all of Central America, not this box.
- Sources:
  - https://www.icao.int/sites/default/files/sp-files/SAM/Documents/2011/ATSRO3/SAMATSRO3_Item2_WP05.pdf
  - https://www.icao.int/sites/default/files/sp-files/sustainability/Documents/Caribbean-SouthAmerican-RTF_en.pdf

## Beagle Channel

- **Found.** The only regular airliner flow crossing without landing is Punta Arenas to King George Island. DAP flies these charters, mostly with Avro RJ100s, from November to March. Flightradar24 says DAP runs up to four flights a day at peak.
  - https://www.flightradar24.com/blog/aviation-explainer-series/flying-to-antarctica/
- **Uncertain.** Sources do not say whether "150 flights" means round trips or one-way legs. Counted as one-way legs, the figure halves to 0.4 a day.
- **Excluded.** Ushuaia and Puerto Williams are inside the box, so flights to them are excluded.
- Air-force supply flights from Chile, Uruguay and Brazil to King George Island use the same path. They run a few times a season and are not counted.

## Falkland Islands

- **Found.** The same Punta Arenas to King George Island flights cross the box's south-west corner.
- **Excluded.** Mount Pleasant, Río Gallegos, Río Grande and Ushuaia are inside the box. That covers the weekly LATAM flight from Punta Arenas to Mount Pleasant and all southern Argentine domestic flights.
- **No current transpacific flights.** In July 2009, Aerolíneas Argentinas flights from Buenos Aires to Sydney and Auckland crossed the Punta Arenas and Comodoro Rivadavia FIRs, about 25 that month. Their great circles miss this box, and the routes have since ended. In the 1980s the same service stopped at Río Gallegos, which is inside the box.
  - Source: ICAO SAM ATSRO/3-WP/05, Punta Arenas FIR appendix.


Each row is one traffic flow that crosses a map without landing at an airport inside it. The two points lie outside the map, one on each side. A straight line between them follows the real flow across the map. `flights_day` counts both directions together.

```csv

La Pérouse Strait has no rows, by decision: see the top of this file.

## Gulf of Finland

**Found**
- In 2019, Estonian Air Navigation Services (EANS) handled 236,087 flights in the Tallinn flight information region (FIR, the airspace one control centre is responsible for). The 2018 total was 237,891.
- EANS gives no 2019 overflight count, but one can be worked out. In 2020, 73.8% of 103,488 flights were overflights, and overflights fell 58.1% from 2019. That gives about 182,000 overflights in 2019, or about 500 a day. For comparison, EANS published 170,955 overflights for 2017.
- Most of these overflights land inside the map, so they do not count here:
  - Finnair, landing at Helsinki, flew 22.3% of 2019 overflights.
  - Rossiya Airlines, landing at St Petersburg, flew 7.9%.
  - In 2022, 46% of overflights were heading to Finland.
- The 2019 report says Asia traffic is about one third of all traffic through Estonian airspace. That is the only count used here.
- The line follows great-circle routes (the shortest path over the globe) from Amsterdam, Paris, London and Copenhagen to Beijing, Shanghai and Seoul. Between 22.3 and 30.4 E these routes pass over 58.5 to 61 N, which is across the map.
- This flow suits 1990s to 2021 settings. Since 2022, flights between the EU and Asia avoid Russia, so this traffic has gone.

**Not found**
- Which Russian entry points these flows used, and how many of the Asia flights cross southern Estonia instead of the map.
- The 2019 split of overflights by destination.
- Any 1980s figure. Estonia was then Soviet airspace, and Western airlines had few routes across the USSR, so overflights would have been far fewer.
- Fintraffic counted 62,472 overflights of the Finnish FIR in 2019. These are mostly flights between Scandinavia and Russia or Asia. It is not known how many cross the south coast inside the map, or how many are also in the Estonian count, so no row was added.

**Sources**
- https://www.eans.ee/sites/default/files/inline-files/Lennuliiklusteeninduse_AS_aastaaruanne_2019.pdf
- https://www.eans.ee/sites/default/files/inline-files/Lennuliiklusteeninduse%20eng%20final_2020.pdf
- https://www.eans.ee/sites/default/files/inline-files/Lennuliiklusteeninduse_AS_aastaaruanne_2017.pdf
- https://www.eans.ee/sites/default/files/inline-files/EANS%20Annual%20report%202022%20ENG_signed.pdf
- https://www.fintraffic.fi/sites/default/files/2024-04/ANS_Annual_report_2020.pdf

## Korea Strait

**Found**
- The main flows between China, Korea and Japan mostly miss this map:
  - Flights between northern China and Japan, and between Seoul and Tokyo or Osaka, leave Korean airspace at LANAT (36.37 N, 131.43 E, airway G597) and SAPRA (35.82 N, 130.72 E, airway G585). Both points are north-east of the map.
  - Flights between Shanghai and Japan use the AKARA corridor (airway A593) to FUKUE (32.67 N, 128.83 E), just south of the map. The line then crosses northern Kyushu and clips the south-east corner of the map.
- AKARA corridor traffic was 121,000 flights in 2017. 10% of these did not land in China or Japan.
- On airway A593 as a whole, Korean data give 358,052 flights in 2019, or 981 a day. This figure covers more than the corridor, and most of it is south-west of the map.
- These airways cross the Korea–Japan boundary inside the map: Z84 at KALEK, G339 and Z91 at INVOK, A582 and Y782 at APELA, Y781 at BESNA, and A595 and Y677 at SAMDO. Most of their traffic flies to or from Busan or Fukuoka, which are already modelled. No count was found for the part that flies on to other places, such as Seoul to southern Kyushu, Okinawa or Guam.

**Not found**
- Counts per crossing point.
- Any 1980s figure. The corridor was set up in 1983.

**Sources**
- https://www.icao.int/sites/default/files/Meetings/2018/ATM-SG6/WP33%20AKARA%20Corridor.pdf
- https://www.icao.int/sites/default/files/APAC/Meetings/2025/2025%20ATMSG13/03-Working%20Papers/WP43%20Measures%20to%20enhance%20safety%20and%20efficiency%20on%20A593%20within%20Incheon%20FIR.pdf
- Crossing points: https://aim.koca.go.kr/eaipPub/Package/2025-05-01/html/eAIP/KR-ENR-4.4-en-GB.html
- Crossing points: https://www.icao.int/sites/default/files/APAC/Meetings/2026/2026%20AP30-10_TF1/03-Working%20Papers/WP02%20APAC%20Project%2030-10%20Status%20of%20Separation%20Minima%20between%20Incheon%20FIR%20and%20Adjacent%20FIRs%20and%20Directions%20for%20Improvement.pdf

## Northern Limit Line

**Found**
- Flights between northern China and Japan or North America enter Korean airspace at AGAVO (37.17 N, 124.0 E), just west of the map, on airway G597 or Y697. They cross the map and leave Korea at LANAT, or at KANSU (38.63 N, 132.48 E) for routes to North America.
- MOLIT, Korea's transport ministry, counts flights that cross Korean airspace without landing:
  - First half of 2017: 24,000, or 130 a day (published).
  - 2019: about 58,600, worked out from the 2020 figure.
- This count leaves out the AKARA corridor. That traffic is larger, so it cannot be in the total.
- Total international traffic in the Korean FIR, including flights that land in Korea, was 595,548 in 2019, or 1,632 a day.

**Not found**
- The share of overflights that enter at AGAVO.
- Any 1980s figure. China and South Korea set up air links only in the 1990s. In a 1980s setting the likely answer is zero overflights. Flights to Seoul landed inside the map.

**Sources**
- https://view.asiae.co.kr/en/article/2021012410392148621
- https://www.sidae.com/article/2017072608448098525
- AGAVO, LANAT and KANSU: https://aim.koca.go.kr/eaipPub/Package/2025-05-01/html/eAIP/KR-ENR-4.4-en-GB.html
- Total international traffic: the ICAO AP30-10/TF/1 WP02 paper listed under Korea Strait.

## Taiwan Strait

- **No change.** No count for A1, M750, Q11, A470 or M503 newer than the current rows was found.
- Taiwan's aviation authority still gives only a ranking of overflight routes: M750 first, Q11 second, A1 third. It gives no count per route.
- Overflight fees give rough totals but no route split. Fees were NT$2.8 billion in 2025. The fee rose from NT$10,000 to NT$13,500 a flight in March 2025, which gives roughly 210,000 to 280,000 flights. The 2017 count of 205,000 is published, so it remains the base.
- ICAO Asia-Pacific safety monitoring reports use one-month traffic samples. None of the public papers lists flights by airway for the Taipei FIR.
- W121, W122 and W123 link M503 to Fuzhou and Xiamen. W121 carried about 15 flights a day in July 2025. These flights land inside the box and are not overflights.
- URLs:
  - https://udn.com/news/story/7266/9371137
  - https://technews.tw/?p=335818
  - https://www.globalsecurity.org/wmd/library/news/taiwan/2025/taiwan-250706-globaltimes01.htm


## La Pérouse Strait

**Found**
- No count was found. These flows probably cross the map:
  - Flights between North America and Korea or China on Pacific routes, crossing Hokkaido into the Sea of Japan. A great-circle line from about 46 N 160 E to Seoul passes 43 N at 148.3 E.
  - Russian Far East routes from Kamchatka across the Sea of Okhotsk and southern Sakhalin.
- Pacific routes to Tokyo pass south-east of the map.
- Sapporo New Chitose airport (42.77 N) is inside the map, so its traffic is already modelled.
- For a 1980s setting the likely answer is zero. Soviet airspace over Sakhalin was closed to foreign transit, and the 1983 shoot-down of Korean Air Lines Flight 007 happened there.

**Not found**
- Counts from the Sapporo control centre or Japan's aviation bureau (JCAB), Russian transit counts for the Sakhalin centre, and counts for the North Pacific routes. The only Russian figure found is national: 306,600 overflights in 2019 (gkovd.ru).

**Sources**
- https://gkovd.ru/en/news/domestic-traffic-in-russian-airspace-up-by-15-6-in-2019/ (national total only)

