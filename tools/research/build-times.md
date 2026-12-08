# Build times for items.csv

This file gives a sourced build time in months for each item in `tools/items.csv`. The placeholder values in that file were not used.

## How to read this file

Each item states what its figure measures. The measures are:

- **Order to commissioning.** From the contract or order date to the day the ship entered service. This is the figure the game wants.
- **Laid down to commissioning.** From keel-laying to service. Ordering usually adds months before the keel is laid, so this figure is shorter than the game needs. For US and UK ships in this file, order to keel-laying took 12–25 months.
- **Contract to delivery.** For export ships, from the buyer's contract to handover.

All month counts were worked out from dates on the pages listed under each item. Where the sources disagree, the item says so.

Source notes:

- navypedia.org failed to load, so its pages were read on the mirror at myownonpmirror.com.
- navsource.org failed to load, so its pages were read as Wayback Machine copies from 2023–24.
- SIPRI's website form failed to load, so the full SIPRI arms trade register was downloaded as a CSV from SIPRI's data service (atbackend.sipri.org). SIPRI gives years only, so any SIPRI lead time is accurate to about 12 months either way.

## Summary

| Key | Months | Measure | Confidence |
|---|---|---|---|
| wp_ptg_komar | 12 | order year to first delivery year, exports | low |
| wp_ptg_osa2 | 12 | order year to first delivery, exports | low |
| ir_ptg_combattante_II | 47 | order to commissioning | medium-high |
| fgs_ptg_tiger | 22 | order to first commissioning (14 per hull, laid down to commissioning) | high |
| ins_ptg_saar_4 | 39 | contract to final acceptance, South African boats | medium |
| plan_ptg_type_021 | not found | | |
| wp_ss_foxtrot | 11 | laid down to acceptance | high |
| plan_ss_romeo | 15 | laid down to commissioning, Soviet-built Project 633 | low for Chinese boats |
| fr_ss_daphne | 47 | order to commissioning, French-built exports | medium |
| rn_ss_oberon | 31 | laid down to commissioning | high |
| fgs_ss_type_209-1200 | 55 | contract to commissioning | medium |
| wp_ss_kilo | 20 | laid down to acceptance or handover | medium |
| usn_msc_adjutant | 19 | laid down to commissioning | medium |
| usn_mso_aggressive | 27 | laid down to commissioning | medium |
| wp_msc_T43 | 10 | laid down to commissioning | high |
| plan_ff_jianghu1 | 24 | laid down to commissioning, Egyptian hulls | medium |
| wp_skr_petya2 | 18 | laid down to commissioning | high |
| rn_ff_leander | 46 | order to commissioning | medium |
| rn_ff_amazon | 65 | order to commissioning | high |
| usn_ff_knox_84 | 57 | award to commissioning, first hull of a block | medium |
| wp_skr_krivak1 | 27 | laid down to commissioning | high |
| usn_ffg_oliver_hazard_perry | 55 | award to commissioning | high |
| wp_bpk_kashin | 34 | laid down to commissioning | high |
| plan_dd_luda1 | 40 | laid down to commissioning | medium-low |
| rn_ddg_sheffield | 83 | order to commissioning, Batch 1 | high |
| usn_dd_spruance | 63 | award to commissioning, lead hull | medium |
| usn_ddg_kidd | 42 | order to commissioning | medium |
| wp_rkr_kresta1 | 39 | laid down to commissioning | high |
| wp_bpk_kara | 42 | laid down to commissioning | high |
| usn_cg_ticonderoga | 54 | award to commissioning | medium-high |
| arg_itb_exocet | 1 | decision to launcher in place on the Falklands | medium |
| pla_hy-2_launcher | 12 | export order year to first delivery year | medium |
| wp_silkworm_launcher | 12 | order year to first combat use, Iran | medium-low |
| wp_asc_rubezh | 12 | export order year to first delivery year | medium |
| minefield | not found | | |

The Soviet and Chinese figures are mostly laid down to commissioning, because order dates for those ships are not published. The Western figures are mostly order to commissioning. If the game uses them side by side, Soviet ships will look faster than they were.

---

## Missile boats

### wp_ptg_komar — Project 183R Komar

- **Proposed:** 12 months, order year to first delivery year, exports.
- **Confidence:** low. Year-level data only.
- **Data:**
  - No keel or launch dates were found for any hull.
  - Plant No. 5 in Leningrad and Plant No. 602 in Vladivostok built 112 boats from 1959 to 1965, about 16 a year. Building began in late 1958 and the lead boat entered service in 1959.
  - SIPRI: Indonesia ordered 12 in 1960 (order year marked uncertain) and received them 1961–65. China ordered 4 in 1965 (uncertain) and received them in 1965 and 1967.
- **Notes:** The SIPRI figures are delivery spreads for whole batches, not one hull. kchf.ru gives R-14 and R-15 as commissioned in 1957, before the series start. These were probably trial conversions.
- **Sources:**
  - http://and-kin2008.narod.ru/pr183R.html
  - https://picturehistory.livejournal.com/446641.html
  - https://kchf.ru/eng/ship/warfarecorvettes/rk14.htm
  - https://www.kchf.ru/eng/ship/warfarecorvettes/rk15.htm
  - SIPRI register CSV

### wp_ptg_osa2 — Project 205U/205ER Osa II

- **Proposed:** 12 months, order year to first delivery, exports.
- **Confidence:** low.
- **Data:**
  - No keel or launch dates were found. navy.su gives commissioning years only: 205U at Primorsky, Leningrad, 1964–69; at Vladivostok, 1966–73. Rybinsk built 87 export boats of type 205ER from 1973 to 1984 on a moving line.
  - SIPRI orders and deliveries:

    | Buyer | Ordered | Boats | Delivered |
    |---|---|---|---|
    | Finland | 1973 | 4 | 1974–75 |
    | India | 1975 | 8 | 1976–77 |
    | Iraq | 1973 | 8 | 1974–77 |
    | Libya | 1975 | 12 | 1976–80 |
    | East Germany | 1975 | 3 | 1976 |

  - India's boats were commissioned: 4 on 17 Feb 1976, 2 on 4 Nov 1976, 1 on 9 Feb 1977, 1 on 17 Oct 1977. From a 1975 order that is about 12–30 months.
- **Notes:** SIPRI marks most Osa II transfers as second-hand, so some deliveries were not new builds.
- **Sources:**
  - http://www.navy.su/1917-/rocket-torpedo/205/index.htm
  - https://ru.wikipedia.org/wiki/Ракетные_катера_проекта_205
  - https://en.wikipedia.org/wiki/Chamak-class_missile_boat
  - https://en.wikipedia.org/wiki/Tuima-class_missile_boat
  - SIPRI register CSV

### ir_ptg_combattante_II — Kaman class, built by CMN Cherbourg

- **Proposed:** 47 months, order to commissioning.
- **Confidence:** medium-high.
- **Data:** Iran ordered 6 boats on 19 Feb 1974 and 6 more on 14 Oct 1974. For the 9 boats not held up by the 1979 revolution:
  - order to commissioning: 41.5–49.4 months, median 47
  - laid down to commissioning: 22.5–32.8 months, median 26.6

  | Boat | Ordered | Laid down | Commissioned |
  |---|---|---|---|
  | Kaman | 19 Feb 74 | 5 Feb 75 | 12 Aug 77 |
  | Xoubin | 19 Feb 74 | 4 Apr 75 | 12 Sep 77 |
  | Khadang | 19 Feb 74 | 20 Jun 75 | 15 Mar 78 |
  | Joshan | 19 Feb 74 | 5 Jan 76 | 23 Mar 78 |
  | Paykan | 19 Feb 74 | 15 Oct 75 | 31 Mar 78 |
  | Falakhon | 19 Feb 74 | 15 Mar 76 | 31 Mar 78 |
  | Shamshir | 14 Oct 74 | 15 May 76 | 31 Mar 78 |
  | Gorz | 14 Oct 74 | 5 Aug 76 | 22 Aug 78 |
  | Gardouneh | 14 Oct 74 | 18 Oct 76 | 11 Sep 78 |

- **Notes:**
  - Khanjar, Neyzeh and Tabarzin were held in France until 1 Aug 1981, about 82 months after order. They are left out.
  - Three boats share the date 31 Mar 1978, which may be rounded.
  - The Zoubin article's infobox gives a different laid-down date from the class table. The table cites Conway's 1996.
- **Sources:**
  - https://en.wikipedia.org/w/index.php?title=La_Combattante_II_type_fast_attack_craft&action=raw
  - https://en.wikipedia.org/wiki/IRIS_Zoubin_(P222)
  - https://fr.wikipedia.org/wiki/Classe_Kaman

### fgs_ptg_tiger — Type 148 Tiger class

- **Proposed:** 22 months, order to commissioning of the first boat. For one hull's build time, use 14 months, laid down to commissioning.
- **Confidence:** high for hull times; medium for the order date, which comes from one source.
- **Data:**
  - A German-French contract was signed on 23 Oct 1970, and orders were placed on 18 Dec 1970 (Navypedia).
  - Tiger was commissioned on 30 Oct 1972, 22 months after the order. Germany ordered all 20 boats at once, and they were commissioned 22–56 months after the order.
  - Laid down to commissioning, 20 hulls: median 13.5 months, range 7.5–19. CMN boats took 7.5–15, Lürssen boats 14–19.
  - Examples: Tiger (CMN) 11 Oct 71 to 30 Oct 72. Fuchs (Lürssen) 10 Mar 72 to 17 Oct 73. Panther (Lürssen) 30 Sep 72 to 27 Mar 74. Reiher (CMN) 8 Nov 74 to 24 Jun 75. Kranich (Lürssen) 9 May 74 to 6 Aug 75.
- **Notes:** Sources differ for Wolf's commissioning (26 Feb 1974 or 4 Mar 1975) and Tiger's (30 or 31 Oct 1972).
- **Sources:**
  - https://en.wikipedia.org/wiki/Tiger-class_fast_attack_craft (cites Combat Fleets 1986/87)
  - https://myownonpmirror.com/ships/germany/ger_cf_tiger.html
  - https://de.wikipedia.org/wiki/Tiger-Klasse
  - https://www.seaforces.org/marint/German-Navy/Patrol-Vessel/Type-148-Tiger-class.htm

### ins_ptg_saar_4 — Sa'ar 4 Reshef class

- **Proposed:** 39 months, contract to final acceptance, using the three boats built in Haifa for South Africa.
- **Confidence:** medium.
- **Data:** South Africa signed for three boats on 21 Aug 1974.

  | Hull | Launched | Planned acceptance | Final acceptance | Contract to final acceptance |
  |---|---|---|---|---|
  | P1561 Jan Smuts | 18 Feb 77 | 21 Oct 76 | 8 Jul 77 | 34.5 |
  | P1562 P.W. Botha | 9 Sep 77 | 21 Feb 77 | 30 Nov 77 | 39.3 |
  | P1563 F. Creswell | 15 Jan 78 | 21 Jun 77 | 6 Apr 78 | 43.5 |

- **Notes:**
  - The plan was 26, 30 and 34 months. The project ran about 9 months late.
  - No order or laid-down dates were found for the 10 Israeli boats. Navypedia's "laid down" column holds launch dates. Israeli boats went from launch to service in 2–3 months, for example Nitzachon, launched 10 Jul 1978 and commissioned Sep 1978.
  - Navypedia says six later Israeli boats were ordered in 1975 and commissioned 1978–79, about 3–4 years after the order.
- **Sources:**
  - Potgieter, Scientia Militaria vol. 32 no. 1 (2004), pp. 119–145: https://scientiamilitaria.journals.ac.za/pub/article/download/132/170
  - https://en.wikipedia.org/wiki/Warrior-class_strike_craft
  - https://myownonpmirror.com/ships/israel/isr_cf_reshef.html
  - https://en.wikipedia.org/wiki/Sa%27ar_4-class_missile_boat
  - https://he.wikipedia.org/wiki/סער_4

### plan_ptg_type_021 — Type 021 Huangfeng

- **Proposed:** not found.
- **Data:**
  - Only the lead boat has dates. Work began at Hudong on 21 Jul 1960. It was launched 25 Aug 1963 and handed over 31 Dec 1965, 65 months in all. It was a prototype built during the Sino-Soviet split, so it is not typical.
  - Batch building began in 1970. English Wikipedia says Hudong built 10 a year. zh.wikipedia credits Hudong with 85 boats and Xijiang with 36.
  - Exports: North Korea 4 (1980), Pakistan 4 (1984), Bangladesh 5 (1988–92), Yemen 3 (1995). No order dates were found.
- **Searched:** zh.wikipedia and en.wikipedia Type 021 articles, ru.wikipedia Project 205 article. russian-ships.info did not load.
- **Sources:**
  - https://zh.wikipedia.org/wiki/021型导弹艇
  - https://en.wikipedia.org/wiki/Type_021_missile_boat

## Submarines

### wp_ss_foxtrot — Project 641 Foxtrot

- **Proposed:** 11 months, laid down to Soviet acceptance.
- **Confidence:** high.
- **Data:** 75 hulls: median 11.4 months, range 5.9–19.9. Launch to acceptance had a median of about 8.

  | Hull | Laid down | Launched | Accepted | Months |
  |---|---|---|---|---|
  | B-94 | 03.10.1957 | 28.12.1957 | 25.12.1958 | 14.7 |
  | B-95 | 02.02.1958 | 25.04.1958 | 30.09.1959 | 19.9 |
  | B-36 | 29.04.1958 | 31.08.1958 | 30.09.1959 | 17.0 |
  | B-59 | 21.02.1960 | 06.06.1960 | 10.06.1961 | 15.6 |
  | B-4 | 14.06.1960 | 03.10.1960 | 31.08.1961 | 14.6 |
  | B-98 | 04.04.1963 | 15.06.1963 | 15.05.1964 | 13.4 |
  | B-39 | 09.02.1967 | 15.04.1967 | 28.12.1967 | 10.6 |
  | B-427 | 10.04.1971 | 22.06.1971 | 04.12.1971 | 7.8 |
  | Kalvari (India) | 27.12.1966 | 04.1967 | 26.10.1967 | 10.0 |
  | Vela (India) | 28.09.1971 | 28.01.1972 | 10.10.1972 | 12.4 |
  | Al Badr (Libya) | 23.12.1975 | 16.04.1976 | 08.10.1976 | 9.5 |

- **Notes:**
  - Early Sudomekh boats took 13–20 months. Boats from 1966–71 took 6–11.
  - Export boats were handed over 1–6 months after Soviet acceptance. Kalvari was accepted 26.10.1967 and handed to India 08.12.1967.
  - SIPRI dates India's first order of 4 boats to 1965, delivered 1967–69: 2–4 years from order.
  - B-427's dates match its Wikipedia article.
- **Sources:**
  - http://deepstorm.ru/DeepStorm.files/45-92/dts/641/list.htm
  - https://en.wikipedia.org/wiki/Soviet_submarine_B-427
  - SIPRI register CSV

### plan_ss_romeo — Type 033 Romeo

- **Proposed:** 15 months, laid down to commissioning, from the Soviet-built Project 633 boats.
- **Confidence:** good for the Soviet boats; low as a figure for Chinese boats.
- **Data:**
  - All 20 Soviet boats were built at Krasnoye Sormovo, Gorky: median 14.5 months, range 7–22.
  - Early boats took 19–22 months. S-350 was laid down 22.10.1957 and commissioned 31.08.1959.
  - The last boats, in 1960–61, took 7–12 months. S-57 was laid down 23.05.1961 and commissioned 27.12.1961.
- **Notes:**
  - No dates were found for any Chinese boat. Chinese production began in 1962–63 and the first Type 033 was finished in 1967, which suggests slow early Chinese builds.
  - Egypt received four boats in 1980 and four in 1982–84. North Korea received seven in 1973–75. No order dates were found.
- **Sources:**
  - http://deepstorm.ru/DeepStorm.files/45-92/dts/633/list.htm
  - https://zh.wikipedia.org/wiki/033型潜艇
  - https://naval-encyclopedia.com/cold-war/china/type-033-class-submarines-1963.php

### fr_ss_daphne — Daphné class

- **Proposed:** 47 months, order to commissioning, French-built export boats. Laid down to commissioning is 27.
- **Confidence:** medium.
- **Data:**
  - South Africa ordered three boats on 10 Feb 1967:

    | Boat | Laid down | Commissioned | Order to commissioning |
    |---|---|---|---|
    | Maria van Riebeeck | 14 Mar 68 | 22 Jun 70 | 40.4 |
    | Emily Hobhouse | 18 Nov 68 | 25 Jan 71 | 47.5 |
    | Johanna van der Merwe | 24 Apr 69 | 21 Jul 71 | 53.4 |

  - Portugal ordered four in 1964 (no exact date). Albacora 6 Sep 65 to 1 Oct 67. Barracuda 19 Oct 65 to 4 May 68. Cachalote 27 Oct 66 to 25 Jan 69. Delfim 14 May 67 to 1 Oct 69. That is 3–5 years from order.
  - Pakistan ordered three in 1966. Hangor and Shushuk 1 Dec 67 to 12 Jan 70. Mangro 8 Jul 68 to 8 Aug 70.
  - Laid down to commissioning, 10 French-built export hulls: median 26.6 months, range 24.8–30.5.
- **Notes:**
  - French Navy boats took 50–75 months from laid down to commissioning. The four Spanish boats, built under licence, took 40–57.
  - The English Wikipedia table has errors. Hangor's launch date is before its laid-down date, and Doris and Flore have identical rows.
  - Johanna van der Merwe's commissioning is 21 Jul or 21 Aug 1971, depending on the source.
- **Sources:**
  - https://en.wikipedia.org/wiki/Daphné-class_submarine
  - https://en.wikipedia.org/wiki/SAS_Assegaai
  - https://fr.wikipedia.org/wiki/Classe_Daphné

### rn_ss_oberon — Oberon class

- **Proposed:** 31 months, laid down to commissioning, Royal Navy boats. From order, the first export boats took about 48–50 months.
- **Confidence:** high for laid down to commissioning; low-medium from order.
- **Data:** 13 Royal Navy hulls: median 31 months, range 19–40.

  | Boat | Laid down | Commissioned |
  |---|---|---|
  | Oberon | 28 Nov 57 | 24 Feb 61 |
  | Orpheus | 16 Apr 59 | 25 Nov 60 |
  | Odin | 27 Apr 59 | 3 May 62 |
  | Onslaught | 8 Apr 59 | 14 Aug 62 |
  | Otter | 14 Jan 60 | 20 Aug 62 |
  | Olympus | 4 Mar 60 | 7 Jul 62 |
  | Oracle | 26 Apr 60 | 14 Feb 63 |
  | Otus | 31 May 61 | 5 Oct 63 |
  | Ocelot | 17 Nov 60 | 31 Jan 64 |
  | Osiris | 26 Jan 62 | 11 Jan 64 |
  | Opossum | 21 Dec 61 | 5 Jun 64 |
  | Opportune | 26 Oct 62 | 29 Dec 64 |
  | Onyx | 16 Nov 64 | 20 Nov 67 |

  Export boats, laid down to commissioning:
  - Australia: Oxley 33, Otway 34, Ovens 34, Onslow 25, Orion 56, Otama 59.
  - Canada: 36, 36, 39.
  - Brazil: Humaitá 31.5, Riachuelo 46. Tonelero took 73 after a fire.
  - Chile: O'Brien 67, Hyatt 56.5.

  Export boats, order to commissioning:
  - Australia: Cabinet approved the purchase on 22 Jan 1963. Oxley was commissioned 21 Mar 1967, about 50 months later. The rest followed at 63, 75 and 83 months from one yard.
  - Brazil: ordered 1969. Humaitá commissioned 18 Jun 1973, about 48 months later.
  - Chile: ordered 1969. Both boats commissioned 1976, about 80 months later. Hansard shows them still unfinished in Jan 1975.
- **Notes:** No Royal Navy order dates were found in Hansard. Tonelero's commissioning is 10 Dec 1977 or 8 Sep 1978, depending on the source.
- **Sources:**
  - https://en.wikipedia.org/w/index.php?title=List_of_Oberon-class_submarines&action=raw (cites Jane's 1977–78)
  - https://en.wikipedia.org/wiki/Oberon-class_submarine
  - https://myownonpmirror.com/ships/brazil/br_ss_humaita.html
  - https://api.parliament.uk/historic-hansard/written-answers/1975/jan/27/chilean-warships
  - https://api.parliament.uk/historic-hansard/commons/1963/may/08/polaris-submarines-contracts
  - https://navyhistory.au/ranships/hmas-oxley-ii/

### fgs_ss_type_209-1200 — Type 209/1200 exports

- **Proposed:** 55 months, contract to commissioning of the first boats. Laid down to commissioning is about 39.
- **Confidence:** medium. Exact contract dates were found for Peru only.
- **Data:**
  - Peru: Casma and Antofagasta were ordered 12 Aug 1976. Casma was commissioned 19 Dec 1980 (52 months), Antofagasta 22 May 1981 (57 months). Blume, later Chipana, was ordered 21 Mar 1977 and took 67–72 months, depending on the source.
  - Turkey: ordered 1971. Atılay was commissioned in 1975 or 1976, about 51–62 months later.
  - South Korea: ordered 1987 or 1988. Chang Bogo, built at HDW Kiel, was commissioned 2 Jun 1993, about 55–65 months later.
  - Laid down to commissioning, 11 hulls built at HDW Kiel: median about 39 months, range 34–43.5.
    - Greece: Poseidon 38, Amfitriti 40, Okeanos 37.5, Pontos 39.
    - Peru: Casma 41, Antofagasta 43.5.
    - Colombia: Pijao 37, Tayrona 38.5.
    - Turkey: Atılay 39–43, Saldıray 34–48.5, Batıray 37–41.
- **Notes:**
  - No contract dates were found for Greece or Colombia.
  - Sources differ by months on some dates. Poseidon was laid down 15 Jan or 15 Apr 1976. Pisagua was commissioned 12 Jul 1983 or 8 Apr 1982.
  - The later Korean boats, built under licence at Daewoo, came 15–17 months apart after the HDW boat.
- **Sources:**
  - https://de.wikipedia.org/w/index.php?title=Klasse_209&action=raw (cites Rohweder/Neumann and Knarr)
  - https://myownonpmirror.com/ships/greece/gr_ss_poseidon79.html
  - https://myownonpmirror.com/ships/peru/per_ss_casma.html
  - https://myownonpmirror.com/ships/colombia/col_ss_pijao.html
  - https://myownonpmirror.com/ships/turkey/tu_ss_atilay.html
  - https://myownonpmirror.com/ships/korea_south/kos_ss_chang_bogo.html
  - Peru order dates: Wikipedia articles BAP Antofagasta (SS-32) and BAP Chipana (SS-34), seen in search results only.

### wp_ss_kilo — Project 877 Kilo, early boats and first exports

- **Proposed:** 20 months. This lies between two medians: 14 months from keel to Soviet acceptance (first 15 hulls) and 25 months from keel to handover (first 8 export boats).
- **Confidence:** medium.
- **Data:**
  - First 15 hulls, keel to Soviet acceptance: 7.8, 7.8, 8.2, 8.3, 9.5, 10.1, 10.3, 14.0, 16.2, 17.8, 21.5, 23.3, 23.8, 26.4, 29.9 months.

  | Hull | Laid down | Launched | Soviet acceptance | Handed to buyer | Keel to acceptance | Keel to handover |
  |---|---|---|---|---|---|---|
  | B-248 | 16.03.1980 | 12.09.1980 | 31.12.1980 | – | 9.5 | – |
  | B-401 | 06.10.1982 | 15.03.1984 | 30.09.1984 | – | 23.8 | – |
  | B-402 | 24.08.1983 | 23.09.1984 | 30.12.1984 | – | 16.2 | – |
  | Sindhughosh | 29.05.1983 | 29.07.1985 | 25.11.1985 | India 30.04.1986 | 29.9 | 35.0 |
  | Orzeł | 29.09.1984 | 07.06.1985 | 29.11.1985 | Poland 29.04.1986 or 29.06.1986 | 14.0 | 19 |
  | Delfinul | 06.04.1984 | 20.09.1985 | 29.09.1985 | Romania 19.09.1986 | 17.8 | 29.4 |
  | Rais Hadi Mubarek | 14.02.1985 | 26.07.1986 | 29.11.1986 | Algeria 12.1986 | 21.5 | about 22 |
  | Sindhuraj | 19.06.1985 | 18.04.1987 | 02.09.1987 | India 20.10.1987 | 26.4 | 28.0 |
  | Sindhudhvaj | 01.04.1986 | 27.07.1986 | 25.11.1986 | India 12.06.1987 | 7.8 | 14.4 |

- **Notes:**
  - Each yard's first hull was slow: Sormovo 24 months, Leningrad 30. Later Leningrad export boats took 6–8 months to acceptance.
  - Komsomolsk boats show 8–10 months every time. This may reflect when the yard recorded the keel-laying.
  - SIPRI dates the India (8 boats) and Poland (1 boat) orders to 1984, both marked uncertain. Sindhughosh was laid down in May 1983, before that.
  - 1990s Chinese and Iranian hulls are left out. Funding stops stretched them to 55–68 months.
- **Sources:**
  - http://deepstorm.ru/DeepStorm.files/45-92/dts/877/list.htm
  - https://pl.wikipedia.org/wiki/ORP_Orzeł_(1985)
  - SIPRI register CSV

## Minesweepers

### usn_msc_adjutant — Adjutant / Bluebird class coastal minesweeper

- **Proposed:** 19 months, laid down to commissioning. No contract dates were found, so the order-to-commissioning time is unknown and will be longer.
- **Confidence:** medium.
- **Data:** 11 US hulls: median 18.5 months, range 15–26.5.

  | Ship | Laid down | Commissioned | Months |
  |---|---|---|---|
  | Bluebird MSC-121 | 5 Feb 1952 | 24 Jul 1953 | 17.5 |
  | Cormorant MSC-122 | 5 Feb 1952 | 14 Aug 1953 | 18.5 |
  | Falcon MSC-190 | 7 May 1953 | 24 Nov 1954 | 18.5 |
  | Redwing MSC-200 | 1 Jul 1953 | 7 Jan 1955 | 18 |
  | Woodpecker MSC-209 | 23 Jun 1954 | 3 Feb 1956 | 19.5 |
  | Peacock AMS-198 | 29 Jan 1953 | 16 Mar 1955 | 25.5 |
  | Phoebe AMS-199 | 26 Feb 1953 | 29 Apr 1955 | 26 |
  | Shrike AMS-201 | 1 Sep 1953 | 21 Mar 1955 | 18.5 |
  | Thrasher AMS-203 | 1 Apr 1954 | 14 Jun or 16 Aug 1955 | 14.5–16.5 |
  | Albatross MSC-289 | 26 Feb 1959 | 20 Apr 1961 | 26 |
  | Gannet MSC-290 | 1 May 1959 | 14 Jul 1961 | 26.5 |

- **Notes:** One hull built for an ally under the US Mutual Defense Assistance Program has dates: Lier (M912, built by Nevins), about 27 months from May 1951 to August 1953. Most aid hulls show "N/A" in the Wikipedia table.
- **Sources:**
  - https://en.wikipedia.org/wiki/Adjutant-class_minesweeper
  - https://en.wikipedia.org/wiki/USS_Thrasher_(AMS-203)
  - https://en.wikipedia.org/wiki/USS_Phoebe_(AMS-199)
  - https://en.wikipedia.org/wiki/USS_Shrike_(AMS-201)
  - https://en.wikipedia.org/wiki/USS_Peacock_(AMS-198)

### usn_mso_aggressive — Aggressive class ocean minesweeper

- **Proposed:** 27 months, laid down to commissioning. No contract dates were found.
- **Confidence:** medium.
- **Data:** 7 hulls: median 27 months, range 16.5–31.5.

  | Ship | Laid down | Commissioned | Months |
  |---|---|---|---|
  | Aggressive AM-422 | 25 May 1951 | 25 Nov 1953 | 30 |
  | Conflict AM-426 | 13 Aug 1951 | 23 Mar 1954 | 31 |
  | Engage AM-433 | 7 Nov 1951 | 29 Jun 1954 | 31.5 |
  | Exploit AM-440 | 28 Dec 1951 | 31 Mar 1954 | 27 |
  | Fearless AM-442 | 23 Jul 1952 | 22 Sep 1954 | 26 |
  | Implicit AM-455 | 29 Oct 1952 | 10 Mar 1954 | 16.5 |
  | Pledge MSO-492 | 24 Jun 1954 | 20 Apr 1956 | 22 |

- **Notes:** Hulls laid down in the 1951 Korean War rush took 30 months or more. Later hulls took 16–26. The Naval Marine Archive table gives delivery dates for hulls 422–496.
- **Sources:**
  - https://en.wikipedia.org/wiki/Aggressive-class_minesweeper
  - Wikipedia articles for USS Aggressive (AM-422), Conflict (AM-426), Engage (AM-433), Exploit (AM-440), Fearless (AM-442), Implicit (AM-455), Pledge (MSO-492)
  - https://navalmarinearchive.com/sbh/smallships/minesweepers3.html

### wp_msc_T43 — Project 254 T-43

- **Proposed:** 10 months, laid down to commissioning.
- **Confidence:** high.
- **Data:**
  - Project 254, 58 hulls: median 10.2 months, middle half 7.1–13.1, range 5.4–24.7. Launch to commissioning had a median of about 3.
  - Project 254K, 73 hulls: median 10.3 months, middle half 7.5–12.1, range 4.5–16.5.

  | Hull | Laid down | Launched | Commissioned | Months |
  |---|---|---|---|---|
  | T-43 (lead) | 7.12.1947 | 1.10.1948 | 29.12.1948 | 12.7 |
  | T-49 (Kerch) | 3.03.1948 | 30.09.1949 | 25.03.1950 | 24.7 |
  | T-96 | 27.02.1950 | 26.06.1950 | 19.08.1950 | 5.7 |
  | T-131 | 15.11.1950 | 28.04.1951 | 30.06.1951 | 7.5 |
  | T-64 | 21.06.1951 | 14.02.1952 | 24.08.1952 | 14.1 |
  | T-78 | 4.08.1952 | 1.03.1953 | 30.09.1953 | 13.9 |

- **Notes:**
  - The first Kerch hulls took 18–25 months. The Pontonny yard settled at 5–9.
  - The source table has typos. T-45 shows commissioning before its keel date and is left out. T-95 shows a launch year of 1959.
  - SIPRI: Poland ordered 12 in 1955 and received 5 in 1960–62, building the rest itself. China ordered 28 in 1954, mostly assembled locally.
- **Sources:**
  - http://russianships.info/boevye/254.htm
  - SIPRI register CSV

## Frigates

### plan_ff_jianghu1 — Type 053H Jianghu I

- **Proposed:** 24 months, laid down to commissioning, from the two hulls built for Egypt.
- **Confidence:** medium.
- **Data:**
  - Egypt, built at Hudong, Shanghai: Najim al Zafir (951) laid down 27.08.1982, commissioned 21.07.1984 (23 months). El Nasser (956) laid down 19.12.1982, commissioned 21.12.1984 (24 months).
  - PLAN lead ship 516 Jiujiang: started Feb 1975, launched 28.06.1975, handed over 31.12.1975 (10 months).
  - The 14 PLAN hulls of 1975–80 took a median of about 5.5 months from launch to commissioning, range 2–17.
- **Notes:**
  - The 10-month lead ship was a crash programme and may record acceptance on paper only.
  - Navypedia says Egypt ordered in 1982 and gives commissioning dates of 27.10.1984 and 16.04.1985. That is about 2.5–3 years from order. The two sources disagree on the Egyptian dates.
  - Bangladesh's Osman was a transfer of an existing PLAN hull in 1989, not a new build.
- **Sources:**
  - https://zh.wikipedia.org/wiki/053H型护卫舰
  - https://myownonpmirror.com/ships/egypt/eg_es_el_najim_al_zafir.html

### wp_skr_petya2 — Project 159A Petya II

- **Proposed:** 18 months, laid down to commissioning.
- **Confidence:** high.
- **Data:** 23 hulls, 13 from Yantar in Kaliningrad and 10 from Khabarovsk: median 18.1 months, range 11.0–31.7. Launch to commissioning had a median of 5.8.

  | Hull | Laid down | Launched | Commissioned | Months |
  |---|---|---|---|---|
  | PLK-29 | 10.12.1964 | 27.03.1966 | 30.12.1966 | 24.7 |
  | SKR-16 | 4.12.1964 | 21.07.1966 | 25.07.1967 | 31.7 |
  | SKR-103 | 27.03.1966 | 15.12.1966 | 29.09.1967 | 18.1 |
  | SKR-110 | 20.12.1966 | 7.05.1967 | 30.12.1967 | 12.3 |
  | SKR-87 | 6.06.1968 | 5.11.1968 | 14.08.1969 | 14.3 |
  | SKR-126 | 29.01.1970 | 22.09.1970 | 30.12.1970 | 11.0 |
  | SKR-36 (Khabarovsk) | 31.08.1965 | 27.04.1967 | 30.09.1967 | 25.0 |
  | SKR-133 | 22.12.1969 | 5.09.1970 | 31.12.1970 | 12.3 |
  | SKR-135 | 15.08.1971 | 12.08.1972 | 26.12.1972 | 16.4 |

- **Notes:**
  - Hulls laid down in 1964–65 took 24–32 months. From 1969 they took 11–20.
  - Export version 159AE, 6 hulls with full dates: median 16.9 months, range 13.4–36.1.
  - SIPRI: India ordered 5 in 1965, delivered 1968–69, and 5 more in 1971, delivered 1972–74. That is about 1–4 years from order.
- **Sources:**
  - http://russianships.info/boevye/159.htm
  - https://ru.wikipedia.org/wiki/Сторожевые_корабли_проекта_159
  - SIPRI register CSV

### rn_ff_leander — Leander class

- **Proposed:** 46 months, order to commissioning.
- **Confidence:** medium. Only 5 hulls have order dates, and 2 give only "early 1966" or "early 1967".
- **Data:** 5 hulls: median 46 months.

  | Ship | Ordered | Laid down | Commissioned | Order to commissioning |
  |---|---|---|---|---|
  | Andromeda F57 | 12 Jan 1965 | 25 May 1966 | 2 Dec 1968 | 46.7 |
  | Scylla F71 | early 1966 | 17 May 1967 | 12 Feb 1970 | about 48 |
  | Achilles F12 | early 1967 | 1 Dec 1967 | 9 Jul 1970 | about 41 |
  | Apollo F70 | 29 Jul 1968 | 1 May 1969 | 28 May 1972 | 46.0 |
  | Ariadne F72 | 29 Jul 1968 (order announced) | 1 Nov 1969 | 10 Feb 1973 | 54.4 |

- **Notes:**
  - All 26 Royal Navy hulls, laid down to commissioning: median about 34 months, range 28–50. The first hulls were slowest: Leander 47, Ajax 50, Dido 45.5.
  - Some articles disagree with themselves. Apollo gives 28 May or 10 Jun 1972. Ariadne gives 10 Feb or 2 Mar 1973.
  - Export hulls were not checked.
- **Sources:**
  - https://en.wikipedia.org/wiki/Leander-class_frigate
  - Wikipedia articles for HMS Andromeda (F57), Scylla (F71), Achilles (F12), Apollo (F70), Ariadne (F72), Leander (F109), Juno (F52), Diomede (F16), Charybdis (F75)

### rn_ff_amazon — Type 21 Amazon class

- **Proposed:** 65 months, order to commissioning.
- **Confidence:** high. All 8 hulls have order dates.
- **Data:** 8 hulls: 61.5, 62, 85, 46, 56.5, 67.7, 71, 77 months. Median 65, range 46–85.

  | Ship | Ordered | Laid down | Commissioned |
  |---|---|---|---|
  | Amazon | 26 Mar 1969 | 6 Nov 1969 | 11 May 1974 |
  | Antelope | 11 May 1970 | 23 Mar 1971 | 16 Jul 1975 |
  | Active | 11 May 1970 | 21 Jul 1971 | 17 Jun 1977 |
  | Ambuscade | 11 Nov 1971 | 1 Sep 1971 | 5 Sep 1975 |
  | Arrow | 11 Nov 1971 | 28 Sep 1972 | 29 Jul 1976 |
  | Alacrity | 11 Nov 1971 | 5 Mar 1973 | 2 Jul 1977 |
  | Ardent | 11 Nov 1971 | 26 Feb 1974 | 14 Oct 1977 |
  | Avenger | 11 Nov 1971 | 30 Oct 1974 | 15 Apr 1978 |

- **Notes:** Five hulls were ordered on one day, so the later ones waited for a slip. Ambuscade was laid down before its order date, probably because the yard started ahead of the formal contract.
- **Sources:**
  - https://en.wikipedia.org/wiki/Type_21_frigate (per-ship table not checked against its citations)

### usn_ff_knox_84 — Knox class

- **Proposed:** 57 months, award to commissioning, first hull of a contract block. Laid down to commissioning is typically 26.
- **Confidence:** medium. The dates are good, but block awards distort any per-hull award figure.
- **Data:** NavSource has dates for 38 hulls, 34 with award dates.
  - Award to commissioning: median 72, range 56–98 (31 hulls).
  - Laid down to commissioning: median 26, range 19–46 (38 hulls).

  | Hull | Award | Laid down | Commissioned | Award to commissioning | Keel to commissioning |
  |---|---|---|---|---|---|
  | FF-1052 Knox | 1964-07-22 | 1965-10-05 | 1969-04-12 | 57 | 42 |
  | FF-1053 Roark | 1964-07-22 | 1966-02-02 | 1969-11-22 | 64 | 46 |
  | FF-1059 W. S. Sims (Avondale) | 1964-07-22 | 1967-04-10 | 1970-01-03 | 65 | 33 |
  | FF-1069 Bagley (Lockheed) | 1964-07-22 | 1970-09-22 | 1972-05-06 | 93 | 19 |
  | FF-1078 Joseph Hewes | 1966-08-25 | 1969-05-15 | 1971-04-24 | 56 | 23 |
  | FF-1081 Aylwin | 1966-08-25 | 1969-11-13 | 1971-09-18 | 61 | 22 |
  | FF-1089 Jesse L. Brown | 1966-08-25 | 1971-04-08 | 1973-02-17 | 78 | 22 |
  | FF-1097 Moinester | 1966-08-25 | 1972-08-25 | 1974-11-02 | 98 | 26 |

- **Notes:**
  - NavSource gives the same 22 Jul 1964 award date for every hull up to FF-1077. This looks like one date copied across a multi-year block, so treat it with care.
  - Award to keel-laying: 14 months for Knox, 33 for Joseph Hewes.
  - Avondale's line ran about 21–23 months from keel to commissioning. Early Todd hulls took 37–46.
- **Sources:**
  - https://web.archive.org/web/2024id_/http://www.navsource.org/archives/06/06021052.htm (and the 0602NNNN pages for each hull)
  - https://en.wikipedia.org/wiki/Knox-class_frigate

### wp_skr_krivak1 — Project 1135 Burevestnik (Krivak I)

- **Proposed:** 27 months, laid down to commissioning.
- **Confidence:** high.
- **Data:** 21 hulls: median 27, range 17–42.
  - Yantar, Kaliningrad: 29, 35, 30, 27, 18, 27, 27, 23. Bditelny was laid down 21.07.1968 and commissioned 31.12.1970. Druzhny 12.10.1973 to 30.09.1975.
  - Zaliv, Kerch: 28, 37, 42 (Deyatelny 21.06.1972 to 25.12.1975), then 19, 17, 19, 19.
  - Zhdanov, Leningrad, 1974–79: 26, 30, 29, 17, 19, 21.
- **Notes:** Build time fell from about 29 months for the first hulls to about 19 for the late series. The 11 Project 1135M ships at Yantar took 24–30.
- **Sources:**
  - https://ru.wikipedia.org/wiki/Сторожевые_корабли_проекта_1135

### usn_ffg_oliver_hazard_perry — Oliver Hazard Perry class

- **Proposed:** 55 months, award to commissioning. Laid down to commissioning is 29.
- **Confidence:** high.
- **Data:** 16 hulls, award to commissioning: 50, 46, 48, 51, 50, 55, 55, 63, 58, 61, 57, 57, 45, 56, 42, 56.

  | Hull | Award | Laid down | Commissioned | Award to commissioning | Keel to commissioning |
  |---|---|---|---|---|---|
  | FFG-7 | 1973-10-30 | 1975-06-12 | 1977-12-17 | 50 | 30 |
  | FFG-8 | 1976-02-27 | 1978-01-16 | 1979-12-15 | 46 | 23 |
  | FFG-9 | 1976-02-27 | 1977-07-13 | 1980-02-28 | 48 | 32 |
  | FFG-10 | 1976-02-27 | 1977-04-29 | 1980-05-15 | 51 | 37 |
  | FFG-11 | 1976-02-27 | 1978-07-17 | 1980-05-09 | 50 | 22 |
  | FFG-12 | 1976-02-27 | 1977-12-14 | 1980-10-10 | 55 | 34 |
  | FFG-13 | 1976-02-27 | 1978-12-04 | 1980-10-11 | 55 | 22 |
  | FFG-14 | 1976-02-27 | 1978-08-07 | 1981-05-30 | 63 | 34 |
  | FFG-15 | 1976-02-27 | 1979-04-02 | 1981-01-10 | 58 | 21 |
  | FFG-16 | 1976-02-27 | 1979-07-30 | 1981-03-21 | 61 | 20 |
  | FFG-19 | 1977-02-28 | 1978-12-19 | 1981-11-14 | 57 | 35 |
  | FFG-26 | 1977-02-28 | 1979-05-17 | 1981-12-05 | 57 | 31 |
  | FFG-36 | 1979-04-27 | 1981-07-30 | 1983-01-29 | 45 | 18 |
  | FFG-40 | 1979-04-27 | 1980-09-26 | 1984-01-07 | 56 | 39 |
  | FFG-50 | 1981-05-22 | 1983-05-05 | 1984-12-01 | 42 | 19 |
  | FFG-61 | 1984-11-28 | 1987-03-30 | 1989-08-05 | 56 | 28 |

- **Notes:**
  - Laid down to commissioning: median 29, range 18–39. Award to keel-laying: median 25.
  - Awards came in yearly batches, so the award figure is less distorted than for Knox or Spruance.
  - Bath Iron Works hulls took 18–23 months from keel to commissioning. Todd hulls took 32–39.
- **Sources:**
  - https://web.archive.org/web/2023id_/http://www.navsource.org/archives/07/0707.htm (and 0708 to 0716, 0719, 0726, 0736, 0740, 0750, 0761)

## Destroyers

### wp_bpk_kashin — Project 61 Kashin

- **Proposed:** 34 months, laid down to entry into service.
- **Confidence:** high.
- **Data:** 20 hulls: median 33.5, range 28–46. In hull order: 39, 41, 46, 31, 38, 35, 28, 32, 33, 29, 34, 30, 37, 34, 38, 37, 32, 30, 29, 33.
  - Lead ship Komsomolets Ukrainy: laid down 15.09.1959, in service 31.12.1962 (39 months).
  - Last ship Sderzhanny: 10.03.1971 to 30.12.1973.
- **Notes:** The source table also has a column for the date each ship was entered in the fleet list. Some of those dates are before the keel-laying, so that column was not used. The yards were 61 Kommunara, Nikolaev, and Zhdanov, Leningrad.
- **Sources:**
  - https://ru.wikipedia.org/wiki/Большие_противолодочные_корабли_проекта_61

### plan_dd_luda1 — Type 051 Luda

- **Proposed:** 40 months, laid down to commissioning.
- **Confidence:** medium-low.
- **Data:** Only 4 hulls have laid-down dates: 36, 27, 40 and 49 months, median 38.
  - 105 Jinan: 24.12.1968 to 31.12.1971.
  - 132 Hefei: Dec 1977 to 18.03.1980.
  - 165 Zhanjiang: Aug 1986 to 30.12.1989.
  - 166 Zhuhai: Oct 1987 to 21.11.1991.
  - Launch to commissioning, all 17 hulls: median 35, range 13–50.
- **Notes:** Fitting-out time varied a lot, mostly because equipment arrived late. Hull 110 waited two years at the pier for its main engines. A typical hull spent 11–36 months on the slip before launch, so 40 may be low for the 1970s hulls.
- **Sources:**
  - https://zh.wikipedia.org/wiki/051型驱逐舰

### rn_ddg_sheffield — Type 42 Sheffield class

- **Proposed:** 83 months, order to commissioning, Batch 1. For Batches 1 and 2 together, use 74.
- **Confidence:** high. Every hull has an order date.
- **Data:**
  - Batch 1, 6 hulls: 75, 66.5, 76.4, 89.6, 90.4, 99.5 months. Median 83.
  - Batch 2, 4 hulls: Exeter 56, Southampton 67.5, Liverpool 61, Nottingham 73.5. Median 64.
  - Batches 1 and 2, 10 hulls: median 74, range 56–99.5.

  | Ship | Ordered | Laid down | Commissioned |
  |---|---|---|---|
  | Sheffield D80 | 14 Nov 1968 | 15 Jan 1970 | 16 Feb 1975 |
  | Birmingham D86 | 21 May 1971 | 28 Mar 1972 | 3 Dec 1976 |
  | Newcastle D87 | 11 Nov 1971 | 21 Feb 1973 | 23 Mar 1978 |
  | Coventry D118 | 21 May 1971 | 29 Jan 1973 | 10 Nov 1978 |
  | Glasgow D88 | 11 Nov 1971 | 16 Apr 1974 | 24 May 1979 |
  | Cardiff D108 | 10 Jun 1971 | 6 Nov 1972 | 24 Sep 1979 |
  | Hércules (Argentina, built by Vickers) | 18 May 1970 | 16 Jun 1971 | 12 Jul 1976 |
  | Santísima Trinidad (Argentina, built in Argentina) | 18 May 1970 | 11 Oct 1971 | 1 Jul 1981 |

- **Notes:** Hércules took 73.8 months from order. Santísima Trinidad took 133.5 and is an outlier.
- **Sources:**
  - https://en.wikipedia.org/wiki/Type_42_destroyer (Hansard not used)

### usn_dd_spruance — Spruance class

- **Proposed:** 63 months, award to commissioning of the lead hull. Laid down to commissioning is typically 36.
- **Confidence:** medium. The dates are good, but one award covered all 30 ships, so per-hull award times after the lead ship mean little.
- **Data:**
  - Litton-Ingalls received one contract for DD-963 to DD-992 on 23 Jun 1970. Award to commissioning runs from 63 months (DD-963) to 121 (DD-992).
  - DD-963 took 29 months from award to keel. That period includes design work, because the contract covered design and building together.
  - Laid down to commissioning, 31 hulls: median 36, range 27–40.
    - DD-963: 1972-11-27 to 1975-09-20 (34)
    - DD-964: 1973-02-06 to 1976-02-21 (36)
    - DD-965: 1973-04-19 to 1976-07-10 (39)
    - DD-970: 1974-07-01 to 1977-10-01 (39)
    - DD-975: 1975-05-09 to 1977-12-03 (31)
    - DD-985: 1977-02-02 to 1979-09-21 (32)
    - DD-992: 1978-04-24 to 1980-07-12 (27)
    - DD-997, ordered later: 1980-10-20 to 1983-03-05 (28)
- **Notes:**
  - A 1975 Associated Press report says DD-963 ran about a year late after a strike and a drydock accident.
  - No separate award date was found for DD-997.
  - NavSource dates for DD-963, 975 and 985 match Wikipedia.
- **Sources:**
  - https://en.wikipedia.org/wiki/Spruance-class_destroyer
  - https://web.archive.org/web/2024id_/http://www.navsource.org/archives/05/963.htm (and 975, 985)
  - https://magazines.marinelink.com/Magazines/MaritimeReporter/197102/page/16 (seen in search results)

### usn_ddg_kidd — Kidd class

- **Proposed:** 42 months, order to commissioning. Laid down to commissioning is 34.
- **Confidence:** medium. One source gives a different order date.
- **Data:** 4 hulls. Order to commissioning: 39, 41, 43, 48. Laid down to commissioning: 36, 34, 32, 34.

  | Hull | Ordered by Iran | Laid down | Commissioned |
  |---|---|---|---|
  | DDG-993 Kidd | 1978-03-23 | 1978-06-26 | 1981-06-27 |
  | DDG-994 Callaghan | 1978-03-23 | 1978-10-23 | 1981-08-29 |
  | DDG-995 Scott | 1978-03-23 | 1979-02-12 | 1981-10-24 |
  | DDG-996 Chandler | 1978-03-23 | 1979-05-07 | 1982-03-13 |

- **Notes:**
  - The 23 Mar 1978 order date is from Wikipedia. Navypedia gives 23 Apr 1978 (seen in search results only).
  - Iran first ordered six ships in 1973–74, before the firm contract. Iran cancelled all four in Feb–Mar 1979, and the US Navy bought them in July 1979.
  - Kidd's commissioning is 27 Mar 1981 on Wikipedia and 27 Jun 1981 on NavSource. The NavSource date is used.
  - The build was short because the hull was already in production as the Spruance class.
- **Sources:**
  - https://en.wikipedia.org/wiki/Kidd-class_destroyer and the four ship articles
  - https://web.archive.org/web/2024id_/http://www.navsource.org/archives/05/993.htm (and 994 to 996)

## Cruisers

### wp_rkr_kresta1 — Project 1134 Kresta I

- **Proposed:** 39 months, laid down to commissioning.
- **Confidence:** high, from 4 hulls.
- **Data:** median 39, range 38–44. All four were built at Zhdanov, Leningrad.

  | Ship | Laid down | Launched | Commissioned | Months |
  |---|---|---|---|---|
  | Admiral Zozulya | 26.07.1964 | 17.10.1965 | 05.10.1967 | 39 |
  | Vladivostok | 24.12.1964 | 01.08.1966 | 01.08.1968 | 44 |
  | Vitse-admiral Drozd | 26.10.1965 | 18.11.1966 | 27.12.1968 | 38 |
  | Sevastopol | 08.06.1966 | 28.04.1967 | 25.09.1969 | 39 |

- **Sources:**
  - https://ru.wikipedia.org/wiki/Большие_противолодочные_корабли_проекта_1134

### wp_bpk_kara — Project 1134B Kara

- **Proposed:** 42 months, laid down to signing of the acceptance act.
- **Confidence:** high.
- **Data:** 7 hulls: median 42, range 37–49. All were built at 61 Kommunara, Nikolaev.

  | Ship | Laid down | Commissioned | Months |
  |---|---|---|---|
  | Nikolaev | 25.06.1968 | 31.12.1971 | 42 |
  | Ochakov | 19.12.1969 | 04.11.1973 | 47 |
  | Kerch | 20.04.1971 | 25.12.1974 | 44 |
  | Azov | 21.07.1972 | 25.12.1975 | 41 |
  | Petropavlovsk | 14.09.1973 | 29.12.1976 | 39 |
  | Tashkent | 22.11.1974 | 31.12.1977 | 37 |
  | Tallinn | 05.11.1975 | 31.12.1979 | 49 |

- **Notes:** The page gives Azov's launch as 14.09.1972, two months after keel-laying. This is probably a typo and does not change the figure.
- **Sources:**
  - https://ru.wikipedia.org/wiki/Большие_противолодочные_корабли_проекта_1134Б

### usn_cg_ticonderoga — Ticonderoga class, CG-47 to CG-58

- **Proposed:** 54 months, award to commissioning. Laid down to commissioning is 33.
- **Confidence:** medium-high. CG-47's award date is from NavSource. Award dates for CG-48 to 58 are from Wikipedia only.
- **Data:** 12 hulls, award to commissioning: 52, 50, 46, 53, 63, 56, 61, 48, 51, 55, 56, 63. Range 46–63.

  | Hull | Award | Laid down | Commissioned | Award to commissioning | Keel to commissioning |
  |---|---|---|---|---|---|
  | CG-47 | 1978-09-22 | 1980-01-27 | 1983-01-22 | 52 | 36 |
  | CG-48 | 1980-04-28 | 1981-10-19 | 1984-07-04 | 50 | 32 |
  | CG-49 | 1981-08-28 | 1982-10-19 | 1985-07-06 | 46 | 33 |
  | CG-50 | 1981-08-28 | 1983-04-14 | 1986-01-18 | 53 | 33 |
  | CG-51 (Bath) | 1982-05-20 | 1984-08-31 | 1987-08-22 | 63 | 36 |
  | CG-52 | 1982-01-15 | 1984-01-11 | 1986-09-20 | 56 | 32 |
  | CG-53 | 1982-01-15 | 1984-06-06 | 1987-02-21 | 61 | 33 |
  | CG-54 | 1983-06-20 | 1984-11-15 | 1987-06-06 | 48 | 31 |
  | CG-55 | 1983-06-20 | 1985-03-18 | 1987-09-26 | 51 | 30 |
  | CG-56 | 1983-06-20 | 1985-07-24 | 1988-01-23 | 55 | 30 |
  | CG-57 | 1983-12-16 | 1986-03-03 | 1988-08-12 | 56 | 29 |
  | CG-58 (Bath) | 1983-12-27 | 1986-05-08 | 1989-03-18 | 63 | 34 |

- **Notes:**
  - Laid down to commissioning: median 32.5, range 29–36. Award to keel-laying: median 22, range 14–29.
  - Wikipedia differs slightly from NavSource in places: CG-47 laid down 21 Jan 1980, CG-58 laid down 8 Apr 1986. Neither changes a figure by more than a month.
  - NVR ship pages did not load, so award dates were not checked there.
- **Sources:**
  - https://web.archive.org/web/2023id_/http://www.navsource.org/archives/04/1147/040147.htm (and the pages for CG-48 to 58)
  - Wikipedia articles for USS Ticonderoga (CG-47) to USS Philippine Sea (CG-58)
  - https://magazines.marinelink.com/Magazines/MaritimeReporter/19781015/content/million-contract-destroyer-210187 (seen in search results)

## Shore batteries

### arg_itb_exocet — Argentine improvised land-launched Exocet, 1982

- **Proposed:** 1 month, from the Argentine Navy's decision to build it to the launcher being in place near Stanley.
- **Confidence:** medium. Sources agree on the order of events but not the exact dates.
- **Data:**
  - The Navy took up the idea soon after 1 May 1982. Pérez, who led the work, says the request reached him in mid-May.
  - Pérez first estimated 45 days for a proper installation. The admiral would not wait that long. The team finished in 10–15 days.
  - A flight to Stanley on 24 May turned back. Arrival is given as 31 May (blog) or early June (warhistory).
  - Firing attempts began about 6 June. It hit HMS Glamorgan on 12 June.
- **Notes:**
  - One account has the launcher firing at HMS Avenger on 27/28 May, before either arrival date. The dates conflict.
  - This launcher was a one-off. For factory-built French coastal Exocet batteries, SIPRI gives:
    - Qatar: ordered 1980, delivered 1983–84 (36–48 months).
    - Thailand: ordered 1983, delivered 1984–85 (12–24 months).
    - Greece: ordered 1991, delivered 1993–94 (24–36 months).
    - Cyprus: ordered 1989, delivered 1994 (about 60 months).
  - If the item should model a bought battery rather than the improvised one, 24–36 months fits the SIPRI data.
- **Sources:**
  - https://argentinaatwar.blogspot.com/2023/10/malvinas-shabby-fire-facility-hits-hms.html (English version of Pérez's account in Boletín del Centro Naval, 2008)
  - https://argentinaatwar.blogspot.com/search/label/ITB
  - https://warhistory.org/2017/02/22/exocet-in-stanley/
  - SIPRI register CSV

### pla_hy-2_launcher — Chinese HY-2 coastal battery

- **Proposed:** 12 months, export order year to first delivery year.
- **Confidence:** medium. Two export deals, both dated by year.
- **Data:**
  - Iran: ordered 1986 (marked uncertain), 7 batteries delivered 1986–87.
  - Albania: ordered 1994, 1 battery and 15 missiles delivered 1995.
  - Iraq ordered 200 HY-2 missiles in 1987, delivered 1987–88. SIPRI lists no Iraqi battery.
- **Notes:** SIPRI covers exports only, so no Chinese domestic order data exists there.
- **Sources:** SIPRI register CSV

### wp_silkworm_launcher — Silkworm batteries sold to Iran

- **Proposed:** 12 months, order year to first combat use.
- **Confidence:** medium-low. Both ends are known to the year only, apart from the October 1987 tanker hits.
- **Data:**
  - SIPRI: Iran ordered 7 HY-2 batteries and 75 missiles from China in 1986, delivered 1986–87. Iran also got 20 missiles from North Korea, delivered 1987–88.
  - Strauss Center: "In 1987, Iran deployed Chinese CSSC-2 'Silkworm' missiles."
  - Wikipedia: Silkworms hit Kuwait earlier in 1987 and hit the tankers Sea Isle City and Sungari in October 1987.
- **Notes:**
  - The 1987 press reports of Silkworm sites near Hormuz were not found. CIA reading-room pages returned no text.
  - One secondary source claims a February 1987 deployment. It was not confirmed.
  - The fastest reading is about 12 months (order early 1986, in use early 1987). The slowest is about 21 months (order 1986, firing at tankers in October 1987).
- **Sources:**
  - SIPRI register CSV
  - https://www.strausscenter.org/strait-of-hormuz-tanker-war/
  - https://en.wikipedia.org/wiki/Silkworm_(missile)

### wp_asc_rubezh — Soviet 4K51 Rubezh coastal missile system

- **Proposed:** 12 months, export order year to first delivery year. This is the middle value across 10 deals.
- **Confidence:** medium. The pattern is consistent, but dates are years only.
- **Data:**
  - The Raduga design bureau began work in 1970. Trials ran 1975–77 with 23 launches. The Soviet Navy adopted the system on 22 Oct 1978.
  - SIPRI export deals:

    | Buyer | Ordered | Delivered |
    |---|---|---|
    | Cuba | 1980 | 1981–82 |
    | Libya | 1982 | 1983–84 |
    | East Germany | 1983 | 1983–84 |
    | Yugoslavia | 1983 | 1984–88 |
    | Bulgaria | 1984 | 1985 |
    | Syria | 1984 | 1985–86 |
    | India | 1985 | 1986–87 |
    | Algeria | 1986 | 1986–87 |
    | South Yemen | 1986 | 1986–87 |
    | Romania | 1988 | 1988 |

- **Notes:** First delivery came 0–1 years after the order, and the last came 1–2 years after.
- **Sources:**
  - SIPRI register CSV
  - https://ru.wikipedia.org/wiki/Рубеж_(береговой_ракетный_комплекс)
  - https://en.missilery.info/node/12997

## Mines

### minefield — 50 contact mines

- **Proposed:** not found. No source gives an order-to-delivery time for a batch of mines in 1950–85.
- **What exists:** production rates from the First World War only.
  - In 1917 the Portsmouth Navy Yard made 140 Mark 3 mines a week. At that rate 50 mines take about 3 days.
  - The US Navy authorised 100,000 Mark 6 mines on 17 Oct 1917. By early summer 1918 it was making 1,000 a day. Laying began in June 1918, about 8 months after the order, for a new design built in huge numbers.
- **Searched:**
  - SIPRI register: one mine deal only (China ordered 100 Russian PMK-2 mines in 2002, delivered 2004–07). No Cold War mine deals.
  - Korea 1950: the US Navy history service says Soviet advisers supplied over 4,000 mines and supervised laying at Wonsan. No shipping dates found. history.navy.mil did not load.
  - Iran 1987: one defence database thinks Iran's M-08 mines came from North Korea, with no dates.
  - Libya 1984 Red Sea: not searched.
- **Notes:** Building 50 mines of an existing type takes days at wartime rates. Any real delay would come from shipping and laying, and no source measures that.
- **Sources:**
  - https://www.navweaps.com/Weapons/WAMUS_Mines.php
  - https://www.abmc.gov/news-events/news/allied-north-sea-mine-barrage-world-war-i
  - https://en.wikipedia.org/wiki/Blockade_of_Wonsan
  - SIPRI register CSV
