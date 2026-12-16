# New ships, aircraft and weapons for the shop

This file proposes shop entries for the 20 ships and 50 aircraft in the game that are not yet in tools/items.csv. It also proposes prices for 52 of the 55 weapons that have none.

Prices are in millions, in the currency and year of the source. Confidence follows tools/costs.csv: high is a cited official figure, medium is commonly quoted or worked out from a cited total, low is an estimate by analogy or an uncited figure, and guess means no source was found. Other research files already hold some of these figures. Where a row repeats one, the file is named.

## Summary

Prices by confidence, for units and weapons not yet priced in tools/costs.csv. A unit with two price rows counts under its first.

| | High | Medium | Low | Guess |
|---|---|---|---|---|
| Ships (20) | 2 | 6 | 0 | 12 |
| Aircraft (45; 5 more already priced) | 6 | 12 | 15 | 12 |
| Weapons (52; 3 more left out) | 6 | 9 | 7 | 30 |

- **Ships.** The three US ballistic-missile submarines now have contract-year prices. No Soviet ship price was found. The intelligence trawlers, merchants and the ro-ro carrier are guesses.
- **Aircraft.** Most fighters and attack aircraft are variants of shop items and take their prices. The transports and tankers have weak or partial prices. The six never-built or fictional aircraft have guesses only.
- **Weapons.** The US "Weapons File 1984" prices six bombs and missiles at high confidence. Of the Soviet weapons, only the 53-39 torpedo has an official price, so most Soviet rows are guesses.
- **New kinds.** 33 units fit no existing kind. They need 11 new kinds: deterrent, intelligence, sealift, auxiliary, decoy, target, transport, tanker, ew, rescue and trainer. Rescue and trainer could merge into transport. Each is described under "Units that need a new kind or rules support".
- **Two existing rows look wrong.** The SA-2 missile price may be half the CIA figure. The 53-65K torpedo price may be its range in metres. See "Gaps and fixes".

## Ships

Game facts come from each unit's ini and its English name file. "Carries" lists the rounds in its magazines.

| Key | What it is | Operator | In service | Built | Carries (game file) | Price | Conf. | Build months | Crew | Endurance, range, cruise | Kind |
|---|---|---|---|---|---|---|---|---|---|---|---|
| usn_ssbn_lafayette | Lafayette-class ballistic-missile submarine, 8,250 t, 21 kn | US Navy | 1963–1991 (game) | 9, commissioned 1963–64 | 10 Mk 48, 2 MOSS decoys. No ballistic missiles. | 112 USD 1961 | medium | 35 order | 140 (one of two crews) | 60-day patrol; nuclear | new: deterrent |
| usn_ssbn_james_madison | James Madison class; near-identical to Lafayette | US Navy | 1964–1992 | 10, all 1964 | 10 Mk 48, 2 MOSS | 116 USD 1962 | medium | 37 order | 140 | 60-day patrol | new: deterrent |
| usn_ssbn_franklin | Benjamin Franklin class; quieter Madison | US Navy | 1965–1993 | 12, 1965–67 | 11 Mk 48, 2 MOSS | 120 USD 1963 | medium | 37 order | 140 | 60-day patrol | new: deterrent |
| wp_ssbn_yankee | Project 667A Navaga (Yankee I) | Soviet Navy | 1967–1991 | 34, 1967–74 | 8 SET-65, 8 53-65K | 51.2 SUR 1968 | guess | 23 keel | 114 | 70 days | new: deterrent |
| wp_ssbn_delta3 | Project 667BDR Kalmar (Delta III) | Soviet Navy | 1976–2000 | 14, 1976–82 | 8 SET-65, 8 53-65K | 131.7 SUR 1978 | guess | 31 keel | 130 | 80 days | new: deterrent |
| wp_cv_orel | Project 1160 Orel nuclear carrier, 80,000 t. A design cancelled in 1973; never built. The game calls it a what-if. | none | game default 1983 | 0 | 16 SS-N-19, 40 SA-N-7, 40 SA-N-4 | 502 SUR 1975 | guess | 84 keel (guess) | not found | 23 days (guess) | carrier (what-if) |
| rocn_ss_hai_shih | GUPPY II fleet submarines Hai Shih and Hai Pao, ex-USS Cutlass and Tusk. The game file is an alias of ara_ss_santa_fe. | Taiwan | bought 1973 | 2 (US service 1945, 1946) | as Santa Fe | 0.18 USD 1971 | guess | none (built before 1946) | 81 | 41.7 days; 10,000 nm at 10 kn | submarine |
| wp_agi_okean | Okean-type side trawler (East German, built 1960–63) converted to an intelligence ship; disguised as civ_fv_okean; has an ESM sensor | Soviet Navy | converted late 1960s to 1990 | 15 converted | none | 1.3 USD 1967 | guess | none (conversion) | 60–70 | 7,900 nm at 9 kn | new: intelligence |
| wp_agi_okean_mod | Second game file for the Okean; same hull, different fit. No "Okean M" variant was found in any source. | Soviet Navy | as Okean | as Okean | none | 1.3 USD 1967 | guess | none | 60–70 | as Okean | new: intelligence |
| ara_agi_narwal | Narwal, a 1,398 GRT stern trawler built in Ostend in 1962, used to shadow the British fleet. Sunk 10 May 1982. | Argentina | 1982 only | 1 | none | 1.6 USD 1967 | guess | none | 25 (24 survivors and 1 killed) | not found | new: intelligence |
| nv_agi_sampan | Wooden sampan fitted as a disguised spy boat, 140 t in the game file | China, Vietnam | not found | not found | none | 0.033 USD 1998 | guess | 12 (guess) | not found | not found | new: intelligence |
| ir_aor_delvar | Delvar-class coastal lighter (ammunition, cargo or water), built in Karachi. The game gives it the roles RAS and Landing. | Iran | 1980–82 | 7 | 2,400 rounds of 20 mm | 2.3 USD 1967 | guess | 18 order | 20 | 30 days (guess); 11 kn top | supply |
| usn_ao_t2 | T2 wartime tanker modernised for the Navy | US Navy, Argentina | 1955–1996 (game) | about 533 T2s of all types, 1940–45 | none | 3 USD 1944 | medium | none (built before 1946) | 48 | up to 12,600 miles at about 15 kn | supply |
| usn_takr_algol | Algol-class fast sealift ship: SL-7 container ships bought and converted to carry army vehicles; 55,000 t, 33 kn | US Navy (Military Sealift Command) | built 1972–73; bought 1981–82 | 8 | none | 34.6 USD 1981 plus 50 USD 1983 | medium; low | none | 42 | Atlantic in 6 days; no range found | new: sealift |
| wp_ms_andizhan_armed | Andizhan-class cargo ship (East German, 4,388 dwt) with guns added | USSR, Vietnam | built 1958–60 | 46 (low) | 600 rounds of 57 mm, 1,200 of 14.5 mm | 10.7 SUR 1970 | guess | none | not found | 12.5 kn; no range found | new: auxiliary |
| wp_ms_mercur_decoy | Mercur container ship (East German, 14,720 dwt) with radar emitters that copy Soviet warship radars | USSR | built 1975–79 | 10 | none | 72 SUR 1970 | guess | none | 43 | 16,000 nm; 20 kn | new: decoy |
| wp_ms_roro_b | Ro-ro ship fitted as a light carrier for Yak-38s, after the 1983 trials on Agostinho Neto (Gdańsk, 1980) | USSR | trial 1983 | 1 trial ship | 18 SA-8, 48 SA-N-10, 23 mm guns | 14.4 SUR 1970 | guess | none | not found | 20 kn top (game) | carrier |
| ir_fab_boghammar | Boghammar fast speedboat with rockets and a heavy machine gun | Iran (Revolutionary Guard navy) | 1984 on | 50, plus about 13 | 22 107 mm rockets | 0.2 USD 1983 | medium | 12 (guess) | 6 | 500 nm at 46 kn | boat |
| usn_septar_qst-35 | SEPTAR Mk 35 radio-controlled target boat, 56 ft, over 30 kn | US Navy | 1970s on | 48 ordered 1970, 23 in 1978 | none | 0.132 USD 1978 | high | not found | 0 (optionally crewed) | not found | new: target |
| usn_septar_qst-35_small | The same boat without radar reflector panels | US Navy | as above | as above | none | 0.132 USD 1978 | high | not found | 0 | not found | new: target |

Notes:

- **US submarine prices.** All three come from one AP story of 14 January 1963, by fiscal year of funding. They leave out the 16 missiles.
- **Soviet submarine prices.** Both are guesses from tools/research/other-ships-ussr.md: roubles per tonne between the November and the Victor III.
- **Orel.** Its price is the guess in tools/research/other-ships-ussr.md. Its planned air group of about 60 aircraft is in tools/research/carriers.md.
- **Hai Shih.** Its figures come from tools/research/other-ships-asia.md. Taiwan bought Cutlass on 12 April 1973 and Tusk on 18 October 1973. Tusk was limited to anti-submarine training.
- **Okean and Narwal prices.** They use the basis of the Delvar guess in tools/research/other-ships-asia.md: a Newport landing ship's $1,750 a tonne in 1967. Okean is 726 t and Narwal 900 t, the game file's stern trawler.
- **Sampan price.** A Vietnamese fishing trawler cost over 1 billion dong (about $47,000) in 2013. That is $33,000 in 1998 dollars at US consumer prices; 1998 is the last year tools/catalogue.py holds.
- **Andizhan, Mercur and ro-ro prices.** All three scale the Kazbek tanker guess in tools/costs.csv (10.7m roubles for 4,450 t) by the game file's displacement: 4,375 t, 30,000 t and 6,000 t. The game's Mercur, at 30,000 t, is about twice the real ship's deadweight.
- **Algol.** Two rows add up: the purchase of six ships for $207.5m with containers and spares, and a 1983 conversion contract of $200m for four ships. Both are from tools/research/other-ships-us-uk.md.
- **SEPTAR.** In 1978 Uniflite won $3,033,884 for 23 boats. In 1970 Atlantic Research won $2.4m to design and build 48, about $0.05m each with design work.

## Aircraft

"Matches" names the shop item the unit is a variant of. Loadouts are the game's own; every one named exists in the file.

| Key | What it is | Operator | Years (version) | Built | Matches | Price | Conf. | Build months | Crew | Kind |
|---|---|---|---|---|---|---|---|---|---|---|
| ara_a-4p | A-4B rebuilt for the Argentine Air Force; flew from land | Argentina | 1966–70 | 50 ex-US | ara_a-4q, minus carrier use; bombs only | 0.142 USD 1965 | medium (in costs.csv) | none: used aircraft | 1 | strike |
| ara_b-707 | Boeing 707 transport used for sea search in 1982; radar, no weapons | Argentina | 1975 | 1 new, 1 more in 1982 | none | 15.75 USD 1975 (in costs.csv) | medium | 18 guess | 3 | patrol |
| ara_p-95 | Embraer EMB-111 patrol aircraft; two leased from Brazil in 1982 | Brazil, Argentina | 1977 on | 10 for Brazil, 6 for Chile | none | 2 USD 1977 | guess | 12 order | 2 | patrol |
| ara_pucara | IA-58 twin-turboprop attack aircraft; game adds a Mk 13 torpedo loadout | Argentina | 1975–1993 | about 110 | none | 0.583 USD 1980 | low | 12 order | 2 | strike |
| ara_s-61d | Sea King with dipping sonar for 25 de Mayo | Argentina | 1972–78 | 5 | usn_sh-3h; A244 and Mk 44 torpedoes | 2.5 GBP 1982 (in costs.csv) | medium | 12 order | 4 | helicopter |
| fab_c-95 | EMB-110 Bandeirante light transport | Brazil | 1973–1990 | 60 | none | 1.3 USD 1976 | medium | 12 order | 2 | new: transport |
| fr_as-350 | AS 350 Ecureuil light helicopter; no weapons | France, Australia, US | 1978 on | not found | none | 0.335 USD 1979 | medium | not found | not found | new: transport |
| fr_f1a | Mirage F1A ground-attack fighter, simple ranging radar | South Africa, Libya | 1976–79 | 48 F1AZ and F1AD | fr_f1e; no search radar | 5.73 USD 1973 | low | 36 order | 1 | strike |
| fr_h700 | HS.125-700 business jet armed with two AM39 Exocets. No such conversion was sold. | none (game what-if) | jet built 1976–84 | 243 jets | none | 4.12 USD 1980 | low | not found | 2 | strike |
| iaf_f-4e_kurnass | Israeli F-4E | Israel | 1969–76 | 210 (96 new) | usaf_f-4e; adds Gabriel III AS, Shrike, Standard ARM, Walleye | 3.71 USD 1970 | high | 12 order | 2 | fighter |
| iaf_md500 | Hughes 500MD with TOW | Israel | 1980–81 | 32 | none | 0.719 USD 1978 | medium | 24 order | 2 | helicopter |
| iqaf_md500 | Hughes 500 sold for civil use, then armed | Iraq | 1983–86 | 30, plus 26 MD 530 | iaf_md500; rockets, no TOW | 0.333 USD 1983 | medium | 12 order | 2 | helicopter |
| iriaf_f-14a | Iranian F-14A with AIM-54A, AIM-7E-4 and AIM-9J; flew from land | Iran | 1976–78 | 79 | usn_f-14a; no carrier | 33 USD 1988 | medium | 24 order | 2 | fighter |
| iriaf_f-4d | Iranian F-4D | Iran | 1968–69 | 32 | usaf_f-4d; adds BL755, GBU-2, Standard ARM | 1.6 USD 1966 | high | 12 order | 2 | strike |
| iriaf_f-4e | Iranian F-4E | Iran | 1971–79 | 177 | usaf_f-4e; adds BL755, Maverick, Standard ARM | 3.71 USD 1970 | high | 20 order | 2 | fighter |
| irina_sh-3d | Agusta-built ASH-3D Sea King | Iran | 1976–81 | 20 | usn_sh-3h, jmsdf_hss-2; Mk 44 only | 1.65 USD 1969 | low | 24 order | 4 | helicopter |
| jasdf_t-2 | Supersonic trainer that can carry AIM-9P and rockets | Japan | 1975–88 | 96 | none (jasdf_f-1 was developed from it) | 1,900 JPY 1981 | low | 27 guess | 2 | fighter |
| jmsdf_us-1 | US-1A rescue amphibian; no weapons, no loadouts | Japan | 1975–2005 | 20 | jmsdf_ps-1 airframe | 4,000 JPY 1975 | guess | not found | 4 | new: rescue |
| pla_f-5 | Export name of the J-5 (MiG-17 copy) | China, North Korea, Pakistan | 1956–69 | 767 J-5 | pla_j-5; same aircraft | 0.447 CNY 1958 | low | none: out of production | 1 | fighter |
| pla_q-5a | Q-5A: Q-5 with the bomb bay turned into a fuel tank | China | not found | 600 Q-5A of all kinds | pla_q-5 | 2 USD 1983 (in costs.csv) | low | 32 order | 1 | strike |
| raaf_n22 | GAF Nomad light transport with bombs and rockets | Australia and others | 1975–85 | 14 for the RAAF | none | 1.57 USD 1981 | medium | 12 order | 1 | new: transport |
| raaf_searchmaster_b | Nomad with a small search radar | Indonesia; few in Australia | 1978–79 | 7 | none | 2.35 USD 1980 | medium | 18 order | not found | patrol |
| raaf_searchmaster_l | Nomad with a larger radar | Indonesia | 1981–82 | 11 | raaf_searchmaster_b | 2.35 USD 1980 | low | 18 order | not found | patrol |
| raf_sc-7 | Short Skyvan utility transport; no loadouts | UK, Argentina, Oman and others | 1963–86 | 149 | none | 0.65 USD 1972 | low | not found | 2 | new: transport |
| raf_victor_k2 | Victor B2 converted to a tanker | RAF | 1974–78 | 24 converted | raf_victor | 1.0 GBP 1960 plus 1.04 GBP 1970 | high; guess | none: conversion | 5 | new: tanker |
| rn_wessex_has1 | Wessex anti-submarine helicopter; the game gives it transport loadouts only | Royal Navy | 1961 on | 140 | rn_wessex_has3 | 0.259 AUP 1962 | medium | 12 order | not found | helicopter |
| usaf_c-130 | C-130E/H transport; game gives a bomb loadout and a tanker loadout | US and many others | C-130E 1962–74; H to 1996 | 389 C-130E | none | 6.2 USD 1978 | low | not found | 5 | new: transport |
| usaf_c-141b | C-141 jet transport, stretched | USAF | 1979–82 (B conversions) | 284 built, 270 stretched | none | 8.1 USD 1992 plus 1.70 USD 1977 | low; medium | not found | 4 | new: transport |
| usaf_f-15a | F-15A Eagle | USAF | 1974–79 | 384 | usaf_f-15c; less fuel, no chaff | 11.33 USD 1976 | high | 12 order | 1 | fighter |
| usaf_hh-3 | HH-3E combat rescue helicopter | USAF | 1966 on | 50 CH-3E converted | none | 0.796 USD 1966 | low | not found | 3 | new: rescue |
| usaf_kc-10 | KC-10A tanker and cargo aircraft | USAF | 1981–88 | 60 | none | 88.4 USD 1998 | medium | 39 order | 4 | new: tanker |
| usaf_vc-137c | Presidential Boeing 707 | USAF | 1962, 1972 | 2 | none | 8 USD 1962 | medium | not found | not found | new: transport |
| usmc_ah-1t | Twin-engine SeaCobra with TOW, Sidewinder and Sidearm | US Marine Corps | 1977–86 | 57 | iriaf_ah-1j | 2.19 USD 1977 | high | 24 guess | 2 | helicopter |
| usn_ch-46 | CH-46 Sea Knight assault helicopter | US Marine Corps, Navy | CH-46D from 1966 | 266 CH-46D | none | 6 USD 1987 | low | not found | 4 | new: transport |
| usn_ea-6b | EA-6B Prowler jammer; HARM loadout | US Navy | 1971–91 | 170 | none | 38.25 USD 1982 (in costs.csv) | medium | 36 guess | 4 | new: ew |
| usn_eka-3b | A-3 tanker with jamming and signals kit | US Navy | 1967–76 | 34 converted | usn_a-3b | 2.41 USD 1956 | low | none: conversion | 3 (guess) | new: ew |
| usn_ka-3b | A-3 tanker | US Navy | 1967 on | 85 converted | usn_a-3b | 2.41 USD 1956 | low | none: conversion | 3 (guess) | new: tanker |
| usn_qh-50c | DASH remote-controlled anti-submarine helicopter; carries one Mk 46 or two Mk 44 | US Navy | 1962–65 | 373 | none | 0.154 USD 1965 | guess | none: out of production | 0 | helicopter (drone) |
| usn_qh-50d | Improved DASH | US Navy, Japan | 1966–69 | 377 for the US Navy | usn_qh-50c | 0.154 USD 1965 | medium | none | 0 | helicopter (drone) |
| usn_ra-3b | A-3 photo-reconnaissance version | US Navy | 1959 on | 30 | usn_a-3b | 2.41 USD 1956 | low | none | 3 | patrol |
| usn_ra-5c | RA-5C Vigilante carrier reconnaissance aircraft | US Navy | 1962–79 | 36 new 1968–70 plus conversions | none | 6.5 USD 1965 | guess | 24 guess | 2 | patrol |
| usn_v-19a | Grumman Design 698, a tilt-nacelle V/STOL design for the Navy "Type A" requirement. Wind-tunnel model only; "V-19A" is the game's name. | none | never built | 0 | usn_s-3a (role) | 10.31 USD 1974 | guess | none | not found | patrol (what-if) |
| wp_mig-23a | Proposed naval MiG-23 for the Orel carrier, about 1972 | none | never built | 0 | wp_mig-23mld | 1.9 SUR 1984 | guess | none | 1 | fighter (what-if) |
| wp_mig-25p | MiG-25P interceptor | USSR, Iraq, Libya | 1971–82 | 460 | wp_mig-25pd | 3 SUR 1970 | medium | 12 order | 1 | fighter |
| wp_mig-25pu | Two-seat MiG-25 trainer; no radar | USSR | 1970–85 | about 180 | wp_mig-25p | 3 SUR 1970 | guess | none | 2 | new: trainer |
| wp_mig-28 | Fictional fighter from the 1986 film Top Gun, played by F-5s | none | fiction | 0 | usaf_f-5e | 1.64 USD 1972 | guess | none | 1 | fighter (fiction) |
| wp_p-42 | Beriev P-42 carrier anti-submarine aircraft for Orel; design ordered 1971, stopped 1973 | none | never built | 0 | usn_s-3a (role) | 10.31 USD 1974 | guess | none | not found | patrol (what-if) |
| wp_taifun | "Ko-45": one of the mid-1970s Taifun carrier attack designs (Korchagin bureau). No source uses "Ko-45". | none | never built | 0 | usn_a-6e (role) | 4 SUR 1978 | guess | none | not found | strike (what-if) |
| wp_taifun_ew | Jammer version of the Ko-45 | none | never built | 0 | usn_ea-6b (role) | 4 SUR 1978 | guess | none | not found | ew (what-if) |
| wp_tu-16p | Tu-16P Buket: Tu-16 with a jammer in the bomb bay | USSR | 1959 on (game) | not found | wp_tu-16 | 2.0 USD 1957 | guess | none: out of production | 6 (guess) | new: ew |

Price notes:

- Prices marked "(in costs.csv)" need no new row.
- The Pucará, P-95, C-95, F1A, Kurnass, MD 500s, Iranian aircraft, SH-3D, F-5, Nomads, Wessex, F-15A, AH-1T, RA-3B, RA-5C and MiG-25P prices come from tools/research/other-aircraft.md, with its sources.
- **Iran's F-14A.** Iran paid about $1.8bn for 80 aircraft, support included: $22.5m each in 1974. The US Navy price is used so the same aircraft costs the same.
- **T-2.** ja.wikipedia gives ¥1.9bn as the average. It gives no year, so 1981, the middle of production, is assumed.
- **US-1A.** The PS-1 price is itself an estimate, so the US-1A row is a guess.
- **Victor K2.** Two rows add up. The first is the B2 bomber at £1m (Hansard 5 Dec 1960). The second is the middle of an MP's estimate of £20–30m for the conversion order, over 24 aircraft. Hansard does not say how many aircraft the order covered.
- **C-141B.** Two rows add up. FAS gives $8.1m in 1992 dollars for the C-141A. A $458m contract stretched 270 aircraft, $1.70m each.
- **HS.125-700.** The $4.12m is an uncited dealer figure with no year. 1980 is assumed, the middle of production. The Exocet fit is not priced.
- **KA-3B, EKA-3B and RA-3B.** These take the A-3B bomber's FY1956 flyaway price. Conversion and electronics are not priced.
- **QH-50.** Gyrodyne gives $154,000 flyaway for the QH-50D in 1965. The QH-50C takes the same price.
- **Tu-16P and MiG-25PU.** Each takes its parent's price. The Tu-16P's jammer is not priced.
- **What-if aircraft.** Each takes the price of the shop item named under "Matches".

Running costs found (tools/research/running-costs.md, IDA 1984, dollars a flying hour in 1980): Kurnass and Iranian F-4E 2,710 as the F-4E; Iranian F-4D 2,660; Iranian F-14A 2,885; F-15A 3,518; S-61D and SH-3D 1,039. The KC-10 cost $21,170 an hour in 2013 (Defense Media Network, via en.wikipedia).

## Weapons

"Shop carriers" are items in tools/items.csv. "New carriers" are units in this file. Weapons carried only by shore sites are priced too, since the shore installations research covers the sites but not their missiles. Two weapons are left out because only army units carry them: wp_at-10 (T-55M tank) and wp_ss-1c (Scud).

| Key | Weapon | Shop carriers | New carriers | Price of one round | Conf. | Basis |
|---|---|---|---|---|---|---|
| usn_agm-45 | AGM-45 Shrike anti-radar missile | usaf_f-4e, usn_a-6e, usn_a-7e, raf_vulcan | Kurnass, Iranian F-4D and F-4E | 0.020 USD 1984 | high | Weapons File 1984 |
| usn_agm-78 | AGM-78 Standard ARM | usaf_f-4d, usn_a-6e | Kurnass, Iranian F-4E | 0.200 USD 1970 | low | uncited "about $200,000" (en.wikipedia) |
| usn_agm-12b | AGM-12B Bullpup | usaf_f-5a, usn_p-3c | | 0.0029 USD 1962 | medium | flyaway (Encyclopedia Astronautica) |
| usn_agm-122a | AGM-122 Sidearm | usmc_av-8a | usmc_ah-1t | 0.09169 USD 1988 | medium | FY1988–89 budget (Forecast International) |
| usn_agm-123 | AGM-123 Skipper II | usn_a-6e | | 0.022 USD 1985 | low | estimate in USNI Proceedings May 1986, seen only in a search summary |
| usaf_agm-86c | AGM-86C conventional cruise missile | usaf_b-52g | | 1.5 USD 1990 | medium | FAS, from a GAO estimate |
| usa_bgm-71c | Improved TOW | | usmc_ah-1t (from 1981) | 0.0085 GBP 1984 | medium | MoD cost of a TOW with VAT (Hansard 10 Jul 1984) |
| usa_bgm-71d | TOW 2 | | usmc_ah-1t (from 1985) | 0.00995 USD 1989 | medium | $28.4m for 2,854 TOW-2A (GAO NSIAD-89-17) |
| usa_mim-14 | Nike Hercules | shore site only | | 0.055 USD 1958 | medium | museum exhibit figure |
| it_aspide_1 | Aspide SAM | shore site only (Skyguard) | | 0.0525 USD 1984 | guess | as the AIM-7F it derives from |
| jsdf_sam1 | Type 81 Tan-SAM | shore site only | | 45.9 JPY 1980 | medium | ASDF price table quoted in the Diet, 11 Oct 1980 |
| usn_walleye2 | AGM-62 Walleye II TV bomb | usn_a-7e, usn_fa-18a | Kurnass | 0.035 USD 1968 | low | Vietnam-era Walleye I price (Air Force Magazine, Mar 2010) |
| usn_gbu-10 | GBU-10 Paveway II, 2,000 lb | usaf_f-4e, raaf_f-111c | | 0.010 USD 1984 | high | Weapons File 1984 |
| usn_gbu-12 | GBU-12 Paveway II, 500 lb | usn_a-6e, raaf_f-111c | | 0.0081 USD 1984 | high | Weapons File 1984 |
| usn_gbu-16 | GBU-16 Paveway II, 1,000 lb | none | | 0.009 USD 1984 | guess | between GBU-12 and GBU-10 |
| usn_gbu-24 | GBU-24 Paveway III | none in a stock loadout | | 0.014935 USD 1983 | high | Weapons File 1984 |
| usaf_gbu-2 | Early 2,000 lb laser bomb | usaf_f-4d, usn_a-6e | Iranian F-4D and F-4E | 0.003 USD 1972 | low | Paveway kit price in Vietnam (Air Force Magazine) |
| usaf_gbu-15 | GBU-15 TV glide bomb | raaf_f-111c | | 0.131 USD 1984 | high | Weapons File 1984 |
| usaf_cbu-24 | CBU-24 cluster bomb | usaf_f-4d, jasdf_f-1 | jasdf_t-2 | 0.003124 USD 1984 | guess | as the CBU-58, the same dispenser |
| usaf_m118 | M118 3,000 lb bomb | usaf_f-4e | Iranian F-4D | 0.0024 USD 1984 | guess | as the Mk 84 |
| usn_mk-82_snakeye | Mk 82 with retarding fins | usaf_f-4e, usn_fa-18a, ran_a-4g, ara_a-4q, ara_dagger, raf_gr1, raf_gr3, rn_frs1 | A-4P, Pucará | 0.002105 USD 1984 | guess | as a Mk 82 with BSU-49 tail |
| raf_bl755 | BL755 cluster bomb | raf_gr1, raf_gr3, rn_frs1 | Iranian F-4D and F-4E | 0.0217 USD 1996 | medium | Forecast International |
| wp_aa-10a, wp_aa-10b | R-27R and R-27T | none | wp_mig-23a (from 1985) | 0.485 USD 1998 | low | India 360 for $246m in 2012 (SIPRI), at 1998 prices |
| wp_aa-10c, wp_aa-10d | R-27ER and R-27ET | none | wp_mig-23a (from 1987) | 0.485 USD 1998 | guess | as the R-27R |
| wp_aa-11 | R-73 | wp_mig-23mld (from 1984) | MiG-23A, Ko-45 | 0.457 USD 1998 | low | India about 300 for $215m in 2019, at 1998 prices; the missile type is disputed |
| wp_as-2, wp_as-2b | K-10S (AS-2 Kipper) | wp_tu-16k | | 0.144 USD 1966 | guess | Styx export price scaled by weight |
| wp_as-4b | Kh-22M (AS-4) | wp_tu-22m2 | | 0.6 USD 1975 | guess | as the AS-4 row in costs.csv |
| wp_as-7 | Kh-23 | wp_mig-23mld, wp_mig-27, wp_yak-38 | MiG-23A, MiG-28 | 0.025 USD 1966 | guess | SIPRI trend value against the SA-2 |
| wp_as-10 | Kh-25ML | wp_su-24m | | 0.045 USD 1966 | guess | as above |
| wp_as-12 | Kh-25MP anti-radar | wp_mig-27, wp_su-24m | MiG-28, Ko-45 | 0.045 USD 1966 | guess | as above |
| wp_as-13 | Kh-59 | wp_su-24m | Ko-45 | 0.2 USD 1966 | guess | as above |
| wp_at-6 | 9M114 Shturm | wp_ka-29 | | 0.0225 USD 1998 | medium | Czech Republic 80 used for $1.8m (SIPRI) |
| wp_sa-4 | 3M8 (Krug) | shore site only | | 0.05 USD 1966 | guess | SIPRI trend value against the SA-2 |
| wp_sa-5 | S-200 | shore site only | | 0.125 USD 1966 | guess | as above |
| wp_sa-8 | 9M33 (Osa) | shore site | wp_ms_roro_b | 0.025 USD 1966 | guess | as above |
| wp_sa-11 | 9M38 (Buk) | shore site only | | 0.0375 USD 1966 | guess | as above |
| wp_sa-13 | 9M37 (Strela-10) | shore site only | | 0.015 USD 1966 | guess | as above |
| wp_sa-n-3b | V-611 (Shtorm) | none | | 0.03 USD 1966 | guess | as the SA-2 |
| wp_sa-n-4c | 9M33M (Osa-M) | none | | 0.025 USD 1966 | guess | as the SA-8 |
| wp_sa-n-9 | 9M330 (Kinzhal) | wp_bpk_udaloy (later fit) | | 0.025 USD 1966 | guess | as the SA-8 |
| wp_rbk-250 | RBK-250 cluster bomb | wp_ka-25, wp_ka-27, wp_ka-29, wp_mi-14, wp_mig-27, wp_su-24a, wp_su-24m | MiG-28, Ko-45, Ko-45E | 0.0031 USD 1984 | guess | as the CBU-58 |
| wp_rbk-500 | RBK-500 cluster bomb | wp_su-24m | | 0.0062 USD 1984 | guess | two CBU-58s, for twice the weight |
| wp_53-39 | 53-39 torpedo | none | | 0.013062 USD 1960 | high | CIA export price |
| wp_53-61 | 53-61 peroxide torpedo | none | | 0.01463 USD 1966 | guess | as the 53-56 |
| wp_saet-50 | SAET-50 homing torpedo | none | | 0.029285 USD 1961 | guess | as the SET-50 |
| wp_apr-2 | APR-2 air-dropped rocket torpedo | none | | 0.022365 USD 1960 | guess | as the RAT-52 |
| pla_hy-3 | HY-3 (C-301) | shore site only | | 0.6 USD 1975 | guess | as the AS-4 row |
| plan_hy-4 | HY-4 | shore site only | | 0.4 USD 1985 | guess | as the HY-2 row |
| usn_mk37 | Mk 37 base model | none | | no row needed | | the Mk 37 mods are priced; no unit carries the base model |

Notes:

- **SIPRI trend value.** SIPRI gives each weapon a "trend-indicator value", a measure of size, not a price. The guesses take each missile's value against the SA-2's (0.12) and apply it to the SA-2 price in costs.csv ($30,000 in 1966).
- **Weapons File 1984.** This is a US list at https://www.bulletpicker.com/pdf/Weapons-File-1984.pdf. Its scan is poor, so figures were read from the page images. It leaves blank the costs of Standard ARM, Walleye II, Bullpup and M118.
- **Later prices.** Prices from after 1998 are moved to 1998 dollars by US consumer prices, as the Otomat row in costs.csv does: R-27 $0.683m in 2012 and R-73 $0.717m in 2019.
- **No carrier.** Eight weapons have no carrier in any stock loadout or magazine: wp_sa-n-3b, wp_sa-n-4c, wp_53-39, wp_53-61, wp_saet-50, wp_apr-2, usn_gbu-16 and usn_gbu-24. Their rows cost nothing to add and cover later game updates.

## Units that need a new kind or rules support

Each kind below is proposed. tools/catalogue.py and the rules must accept it before any row using it is added.

### Ballistic-missile submarines: kind deterrent

- **Units.** Lafayette, James Madison, Franklin, Yankee I, Delta III.
- **In the game.** The game gives them torpedoes and decoys only, no ballistic missiles. In battle they fight as slow, large attack submarines.
- **What the mod needs.**
  - Add a kind "deterrent". The role planner's strategic deterrent role (role 1 in tools/research/navy-roles.md) counts boats on patrol in the bastion or patrol area.
  - Let deterrent protection (role 2) size its escort from the number of deterrent boats at sea.
  - Keep them out of attack missions: the planner sends them only to patrol areas, and the subordinate commander avoids contact.
  - All five are nuclear, so tools/catalogue.py already marks them not for sale. They enter only in starting navies.

### Intelligence ships: kind intelligence

- **Units.** Okean, Okean M, Narwal, spy sampan.
- **In the game.** Their role is "Spy". Each is disguised as a fishing vessel, and the Okeans carry an ESM sensor. They shadow enemy groups and report them.
- **What the mod needs.**
  - Add a kind "intelligence" that counts for long-range targeting (role 4). One ship holds one track on one enemy group, all day, at no risk in peacetime.
  - Add a rule that the enemy does not attack a disguised ship in peacetime and may in war.

### Fast sealift: kind sealift

- **Unit.** Algol.
- **In the game.** Its role is "Transport", with 31 cargo slots for army vehicles.
- **What the mod needs.** Add a kind "sealift" for amphibious lift (role 22), counted as heavy equipment moved per trip, not troops. Until then, it could count as a landing ship with the game file's 100 troops.

### Armed merchants: kind auxiliary

- **Unit.** Andizhan (armed).
- **In the game.** A merchant ship with 57 mm and 14.5 mm guns.
- **What the mod needs.** Keep it out of the shop. Add it to merchant traffic (tools/traffic.py) for navies that armed their merchants, such as North Vietnam.

### Radar decoy ship: kind decoy

- **Unit.** Mercur decoy.
- **In the game.** A merchant with radar emitters that copy Soviet warship radars, so passive sensors see a false group.
- **What the mod needs.** Add a kind "decoy" that sails with a group and draws part of an enemy salvo. The share should come from the game's own missile targeting, not a set figure. No source shows the Soviet Navy used merchants this way, so mark it as a what-if.

### Target boats: kind target

- **Units.** QST-35 and its small variant.
- **In the game.** Radio-controlled boats with no weapons.
- **What the mod needs.** Keep them out of the shop. They have no war role. A later training rule could use them.

### Transport aircraft and helicopters: kind transport

- **Units.** C-130, C-141B, VC-137C, Skyvan, Nomad, C-95, AS 350, CH-46.
- **In the game.** Most have empty or "Transport" loadouts. The C-130, Nomad and C-95 also carry bombs or rockets. The C-130 has a tanker loadout.
- **What the mod needs.**
  - Add a kind "transport" with an air-lift rule: tonnes moved a day between own bases, used to resupply islands and forward bases, and to move troops to a landing.
  - Until that rule exists, keep them out of the shop, except the Nomad and C-95 as light strike aircraft.

### Tankers: kind tanker

- **Units.** Victor K2, KC-10, KA-3B; also the C-130 and Ko-45 tanker loadouts.
- **In the game.** These carry fuel to pass to other aircraft (probe and drogue, and a boom on the KC-10).
- **What the mod needs.** Add a kind "tanker" and a refuelling rule: each tanker sortie adds the fuel it passes to the strike aircraft's radius. The planner then sizes tankers by the strikes the plan sends beyond normal radius, as the RAF did for the Black Buck raids.

### Electronic warfare aircraft: kind ew

- **Units.** EA-6B, EKA-3B, Tu-16P; Ko-45E as a what-if.
- **In the game.** Jammers with no bombs; the EA-6B also has a HARM loadout.
- **What the mod needs.**
  - Add a kind "ew". tools/catalogue.py already scores jamming as scores.ew and soft_kill.jam.
  - Add a rule that a jammer with a strike raises the chance the strike's missiles arrive. Its size should come from the game's jammer strength against the target's radars.

### Rescue aircraft: kind rescue

- **Units.** US-1A, HH-3E.
- **In the game.** No weapons. Both recover downed crews.
- **What the mod needs.** Add a kind "rescue" once the mod counts aircrew lost. Each rescue aircraft then returns a share of downed aircrew from its area. Until then, keep them out.

### Trainer: kind trainer

- **Unit.** MiG-25PU.
- **In the game.** No radar; two AA-6 missiles it cannot guide.
- **What the mod needs.** Keep it out of the shop, or add it with a pilot-training rule later. The T-2 is armed with AIM-9P and rockets, so it can be a light fighter.

### Units that fit an existing kind but need rules

- **DASH drone helicopters (QH-50C and D).** They give small ships with a flight deck but no hangar a stand-off torpedo. Each needs a deck rule that lets a FRAM destroyer carry two drones. The US Navy withdrew them by 1970 and Japan by 1977.
- **Ro-ro carrier.** This is a merchant hull with a landing pad, Yak-38s and SA-8 missiles. It needs a conversion rule: a navy turns one of its own ro-ro ships into a carrier in a set number of months, at the conversion cost, instead of building one.
- **T2 tanker.** The game gives it the role RAS, so it refuels ships at sea in battle. Remove the items.csv note that leaves it out, but leave passes_munitions empty.
- **Delvar.** The game gives it the roles RAS and Landing. It fits supply, but sources call it a lighter with 777 t deadweight. Its share of underway replenishment should scale with its cargo, not count as one full supply ship.
- **Orel and its air group.** Orel, MiG-23A, P-42, Ko-45 and Ko-45E were never built, and the MiG-28 and V-19A are fiction or a model only. Add a "what-if" switch in setup. Leave them out by default, and let a player turn them on for a 1983 Soviet carrier navy.

## Gaps and fixes

| Gap | Proposed fix |
|---|---|
| No Soviet ship price: Yankee, Delta III, Okean, Andizhan, Mercur, ro-ro | Read the CIA's 1959–65 fishing-fleet cost study (https://cia.gov/readingroom/node/2010289) for trawlers and merchants. Search the CIA reading room for SR 77-10069 tables on submarines. |
| SA-2 missile in costs.csv is $30,000 (1966). The CIA 1970 export catalogue gives $57,977 (1961). | Check page 26 of CIA ER H 70-3. If confirmed, replace the row, then rerun the SIPRI trend-value guesses, which all scale from the SA-2. |
| The 53-65K row's "19,000 roubles" may be the torpedo's range of 19,000 m | Read Bozin in VPK, 1 Oct 2014, and Klimov in VPK 2010, which costs.csv cites. Fix the row if the figure is a range. |
| Most Soviet missiles are trend-value guesses | Read the CIA's 1976 arms-aid report appendix of export prices. Search Indian and Finnish parliamentary records for SA-8 and AS-7 prices. |
| Standard ARM, Walleye II and M118 have no official price | Search the FY1968–75 Navy and Air Force procurement budget lines (P-1), which list quantity and total. |
| Skipper II price seen only in a search summary | Read USNI Proceedings, May 1986 and May 1987, the yearly naval aircraft reviews. |
| No price for the US-1A, RA-5C, MiG-25PU, Tu-16P or EMB-111; guesses used | Search kokkai.ndl.go.jp for the US-1A and T-2 yen prices. Search SIPRI for Brazil's and Chile's EMB-111 deals. Search FY1962–68 Navy procurement hearings for the RA-5C. |
| No 1960s price for the C-130E or C-141A | Read Knaack's Encyclopedia of US Air Force Aircraft (archive.org), which lists transports. Read GAO NSIAD-86-86 for a C-130 price. |
| No range for Narwal, Delvar, Algol, Andizhan or the SEPTAR boats | Use Jane's Fighting Ships 1983–84 (archive.org) for Delvar and Algol; Lloyd's Register for Narwal and Andizhan. Until then fuel comes from endurance_days. |
| Crew not found: Wessex HAS1, Searchmaster, KA-3B, EKA-3B, VC-137C, Tu-16P, ro-ro carrier, sampan | Use each type's flight manual or Jane's All the World's Aircraft. Until then, items.csv rows use a marked guess from the parent type, or stay empty. |
| No source for armed Andizhan ships or Soviet decoy merchants | Treat both as game what-ifs, as proposed above. |
| No build time for any transport, tanker or rescue aircraft | Take order and delivery years from SIPRI for each export sale, as tools/research/other-aircraft.md does for combat aircraft. |
| Hai Shih and Hai Pao transfer price not found | Search the 1973 House Armed Services hearings on ship transfers, as tools/research/second-hand-west.md did for 1971. |

## Proposed rows

These are proposals. Rows with a new kind (deterrent, intelligence, sealift, auxiliary, decoy, target, transport, tanker, ew, rescue, trainer) need that kind supported first. Rows for what-if units carry second_hand "no" so they are never offered used.

### tools/items.csv

```
usn_ssbn_lafayette,Lafayette ballistic-missile submarine,deterrent,USA,35,order,,,,,,140,source,60,source,,,,,,,,
usn_ssbn_james_madison,James Madison ballistic-missile submarine,deterrent,USA,37,order,,,,,,140,source,60,source,,,,,,,,
usn_ssbn_franklin,Benjamin Franklin ballistic-missile submarine,deterrent,USA,37,order,,,,,,140,source,60,source,,,,,,,,
wp_ssbn_yankee,Yankee I ballistic-missile submarine,deterrent,USSR,23,keel,,,,,,114,source,70,source,,,,,,,,
wp_ssbn_delta3,Delta III ballistic-missile submarine,deterrent,USSR,31,keel,,,,,,130,source,80,source,,,,,,,,
rocn_ss_hai_shih,GUPPY II submarine (Taiwanese),submarine,USA,,,,,,,40,81,source,41.7,source,,,,,10,source,,only
wp_agi_okean,Okean intelligence trawler,intelligence,USSR,,,,,,,,65,source,36.6,source,,,,,9,source,,
wp_agi_okean_mod,Okean M intelligence trawler,intelligence,USSR,,,,,,,,65,source,36.6,source,,,,,9,source,,
ara_agi_narwal,Narwal intelligence trawler,intelligence,Argentina,,,,,,,,25,source,36.6,guess,,,,,,,,no
nv_agi_sampan,Spy sampan,intelligence,China,12,guess,,,,,,,,,,,,,,,,,
ir_aor_delvar,Delvar coastal lighter,supply,Pakistan,18,order,,,,,,20,source,30,guess,,,,,9,guess,,
usn_ao_t2,T2 tanker,supply,USA,,,,,,,,48,source,30,guess,,,,,15,source,,
usn_takr_algol,Algol fast sealift ship,sealift,USA,,,,,,100,,42,source,30,guess,,,,,,,,only
wp_ms_mercur_decoy,Mercur radar decoy ship,decoy,USSR,,,,,,,,43,source,33.3,source,,,,,20,guess,,
wp_ms_roro_b,Ro-ro aircraft carrier,carrier,USSR,,,,,,,,,,,,,,,,20,guess,,no
ir_fab_boghammar,Boghammar speedboat,boat,Sweden,12,guess,,,,,,6,source,0.5,source,,,,,46,source,,
wp_cv_orel,Orel nuclear carrier (never built),carrier,USSR,,,,,,,,,,23,guess,,,,60,14,guess,,no
ara_a-4p,A-4P Skyhawk (second-hand),strike,USA,,,,Strike+StrikeHeavy,,,,1,source,,,,,,,,,,only
ara_b-707,Boeing 707 maritime reconnaissance,patrol,USA,,,,Recon,,,,3,source,,,,,,,,,,
ara_p-95,EMB-111 patrol aircraft,patrol,Brazil,12,order,,Strike+ASWBomb,,,,2,source,,,,,,,,,,
ara_pucara,IA-58 Pucara,strike,Argentina,12,order,,AntiShip+Strike,,,,2,source,,,,,,,,,,
ara_s-61d,S-61D Sea King,helicopter,USA,12,order,,ASW+ASWKiller,,,,4,source,,,,,yes,,,,,
fab_c-95,C-95 Bandeirante,transport,Brazil,12,order,,Transport+Strike,,,,2,source,,,,,,,,,,
fr_f1a,Mirage F1A,strike,France,36,order,,AntiShip+Strike,,,,1,source,,,,,,,,,,
fr_h700,Armed HS.125-700 business jet,strike,UK,,,,AntiShip,,,,2,source,,,,,,,,,,no
iaf_f-4e_kurnass,F-4E Kurnass,fighter,USA,12,order,,AntiShip+Strike+AirToAir,,,,2,source,,,,,,,,,,
iaf_md500,MD 500 Lahatut,helicopter,USA,24,order,,AntiArmor,,,,2,source,,,,,,,,,,
iqaf_md500,MD 500 (Iraqi),helicopter,USA,12,order,,CAS+Recon,,,,2,source,,,,,,,,,,
iriaf_f-14a,F-14A Tomcat (Iranian),fighter,USA,24,order,,AirToAir+AirToAirLongRange,,,,2,source,,,,,,,,,,
iriaf_f-4d,F-4D Phantom II (Iranian),strike,USA,12,order,,Strike+AirToAir,,,,2,source,,,,,,,,,,
iriaf_f-4e,F-4E Phantom II (Iranian),fighter,USA,20,order,,Strike+AntiArmor+AirToAir,,,,2,source,,,,,,,,,,
irina_sh-3d,ASH-3D Sea King,helicopter,Italy,24,order,,ASW+ASWKiller,,,,4,source,,,,,yes,,,,,
jasdf_t-2,Mitsubishi T-2,fighter,Japan,27,guess,,AirToAir,,,,2,source,,,,,,,,,,
pla_f-5,F-5 fighter (export J-5),fighter,China,,,,AirToAir,,,,1,source,,,,,,,,,,
pla_q-5a,Q-5A attack aircraft,strike,China,32,order,,Strike,,,,1,source,,,,,,,,,,
raaf_n22,N22 Nomad,transport,Australia,12,order,,Strike,,,,1,source,,,,,,,,,,
raaf_searchmaster_b,Searchmaster B,patrol,Australia,18,order,,Strike+ASWBomb,,,,,,,,,,,,,,,
raaf_searchmaster_l,Searchmaster L,patrol,Australia,18,order,,Strike+ASWBomb,,,,,,,,,,,,,,,
raf_victor_k2,Victor K2 tanker,tanker,UK,,,,Tanker,,,,5,source,,,,,,,,,,
rn_wessex_has1,Wessex HAS1,helicopter,UK,12,order,,Transport,,,,,,,,,,yes,,,,,
usaf_c-130,C-130 Hercules,transport,USA,,,,Strike+Tanker,,,,5,source,,,,,,,,,,
usaf_c-141b,C-141B Starlifter,transport,USA,,,,Transport,,,,4,source,,,,,,,,,,
usaf_f-15a,F-15A Eagle,fighter,USA,12,order,,AirToAir,,,,1,source,,,,,,,,,,
usaf_hh-3,HH-3E rescue helicopter,rescue,USA,,,,Transport,,,,3,source,,,,,,,,,,
usaf_kc-10,KC-10A Extender,tanker,USA,39,order,,,,,,4,source,,,,,,,,,,
usmc_ah-1t,AH-1T SeaCobra,helicopter,USA,24,guess,,AntiArmor,,,,2,source,,,,,yes,,,,,
usn_ch-46,CH-46 Sea Knight,transport,USA,,,,Transport,,,,4,source,,,,,yes,,,,,
usn_ea-6b,EA-6B Prowler,ew,USA,36,guess,,EW+SEADAdvanced,4,,,4,source,,,,,yes,,,,,
usn_eka-3b,EKA-3B Skywarrior,ew,USA,,,,,,,,3,guess,,,,,yes,,,,,
usn_ka-3b,KA-3B Skywarrior tanker,tanker,USA,,,,Tanker,,,,3,guess,,,,,yes,,,,,
usn_qh-50c,QH-50C DASH drone,helicopter,USA,,,,ASW+ASWKiller,,,,0,source,,,,,yes,,,,,
usn_qh-50d,QH-50D DASH drone,helicopter,USA,,,,ASW+ASWKiller,,,,0,source,,,,,yes,,,,,
usn_ra-3b,RA-3B Skywarrior,patrol,USA,,,,Recon,,,,3,source,,,,,yes,,,,,
usn_ra-5c,RA-5C Vigilante,patrol,USA,24,guess,,Recon,,,,2,source,,,,,yes,,,,,
wp_mig-25p,MiG-25P interceptor,fighter,USSR,12,order,,AirToAirIntercept,,,,1,source,,,,,,,,,,
wp_tu-16p,Tu-16P jammer,ew,USSR,,,,EW,,,,6,guess,,,,,,,,,,
usn_v-19a,V-19A V/STOL patrol aircraft (never built),patrol,USA,,,,ASW+ASWKiller,,,,,,,,,,yes,,,,,no
wp_mig-23a,MiG-23A carrier fighter (never built),fighter,USSR,,,,AirToAir+StrikePrecision,,,,1,source,,,,,yes,,,,,no
wp_mig-28,MiG-28 (fictional),fighter,USSR,,,,AirToAir+Strike,,,,1,source,,,,,,,,,,no
wp_p-42,P-42 carrier patrol aircraft (never built),patrol,USSR,,,,ASW,,,,,,,,,,yes,,,,,no
wp_taifun,Ko-45 carrier attack aircraft (never built),strike,USSR,,,,AntiShipPrecision+Strike,,,,,,,,,,yes,,,,,no
wp_taifun_ew,Ko-45E jammer (never built),ew,USSR,,,,EW+SEAD,,,,,,,,,,yes,,,,,no
```

Notes on these rows:

- **Left out of the shop.** These units have no rows: Andizhan (merchant traffic instead), the two SEPTAR boats, AS 350, Skyvan, VC-137C, US-1A and MiG-25PU. They have no war role in the mod yet.
- **Endurance.** Okean's 36.6 days is 7,900 nm at 9 kn. Mercur's 33.3 days is 16,000 nm at 20 kn. Narwal's figure is a guess taken from the Okean.
- **Suppliers.** Brazil, Argentina, Australia, Italy and Pakistan are not suppliers in the mod. Their rows can only enter starting navies until the mod adds them as suppliers.
- **Crews.** US ballistic-missile submarines had two crews of 140. One crew is counted, as for other ships.
- **Unit size.** The EA-6B unit size of 4 comes from tools/research/other-aircraft.md.

### tools/costs.csv

```
# New units. Sources and checks: tools/research/new-units.md.
usn_ssbn_lafayette,112,USD,1961,medium,"FY1961 boats, without missiles (AP, Washington Evening Star 14 Jan 1963, quoted by theleansubmariner.com 7 Apr 2023)"
usn_ssbn_james_madison,116,USD,1962,medium,"FY1962 boats, without missiles (AP, Washington Evening Star 14 Jan 1963, quoted by theleansubmariner.com 7 Apr 2023)"
usn_ssbn_franklin,120,USD,1963,medium,"FY1963 boats SSBN-640 to 645, without missiles (AP, Washington Evening Star 14 Jan 1963, quoted by theleansubmariner.com 7 Apr 2023)"
wp_ssbn_yankee,51.2,SUR,1968,guess,"roubles per surfaced tonne between the November (3977 in 1960) and Victor III (19350 in 1985), 7766 t; no source found"
wp_ssbn_delta3,131.7,SUR,1978,guess,"roubles per surfaced tonne between the November (3977 in 1960) and Victor III (19350 in 1985), 10600 t; no source found"
wp_cv_orel,502,SUR,1975,guess,"never built; the Kiev estimate of 260m roubles scaled by full displacement, 41400 t to 80000 t; no source found"
rocn_ss_hai_shih,0.18,USD,1971,guess,"second-hand, as ara_ss_santa_fe: 15 major warships the USA sold in 1971 for $2.68m in all (second-hand-west.md)"
wp_agi_okean,1.3,USD,1967,guess,"a Newport landing ship's $1750 a tonne, as the Delvar guess, for 726 t; no source found"
wp_agi_okean_mod,1.3,USD,1967,guess,"as wp_agi_okean"
ara_agi_narwal,1.6,USD,1967,guess,"a Newport landing ship's $1750 a tonne, as the Delvar guess, for the game file's 900 t; no source found"
nv_agi_sampan,0.033,USD,1998,guess,"a Vietnamese fishing trawler at over 1bn dong (about $47000) in 2013 (RFA 10 Jul 2013), moved to 1998 dollars by consumer prices"
ir_aor_delvar,2.3,USD,1967,guess,"a Newport landing ship's $1750 a tonne (costs.csv), for 1300 t; no source found"
usn_ao_t2,3,USD,1944,medium,"""just over $3 million"" each (McNamara, FreightWaves 27 Oct 2020); year is the middle of building"
usn_takr_algol,34.6,USD,1981,medium,"second-hand; six ships for $207.5m with containers, chassis and spares (Maritime Reporter 15 Sep 1981)"
usn_takr_algol,50,USD,1983,low,"conversion; contracts of $200m for four ships (Maritime Reporter 15 Dec 1983, headline)"
wp_ms_mercur_decoy,72,SUR,1970,guess,"the Kazbek tanker guess (10.7m roubles for 4450 t) scaled to the game file's 30000 t; emitters not priced; no source found"
wp_ms_roro_b,14.4,SUR,1970,guess,"the Kazbek tanker guess (10.7m roubles for 4450 t) scaled to the game file's 6000 t; deck and missiles not priced; no source found"
ir_fab_boghammar,0.2,USD,1983,medium,"50 boats reportedly for $10m (Journal of Commerce 14 Mar 1988 via en.wikipedia Taregh-class speedboat)"
wp_ms_andizhan_armed,10.7,SUR,1970,guess,"the Kazbek tanker guess (10.7m roubles for 4450 t), a Soviet merchant hull of the game file's 4375 t; guns not priced; no source found"
usn_septar_qst-35,0.132,USD,1978,high,"Uniflite contract of $3033884 for 23 SEPTAR Mk 35 boats (Maritime Reporter Sep 1978)"
usn_septar_qst-35_small,0.132,USD,1978,high,"as usn_septar_qst-35, the same boat (Maritime Reporter Sep 1978)"
ara_p-95,2,USD,1977,guess,"one and a half times the plain EMB-110 at $1.3m in 1976, for the search radar and patrol fit"
ara_pucara,0.583,USD,1980,low,"Uruguay bought 6 for $3.5m; may be a subsidised price (SIPRI)"
fab_c-95,1.3,USD,1976,medium,"Chile bought 3 EMB-110C(N) for $3.9m (SIPRI)"
fr_f1a,5.73,USD,1973,low,"as the F1C: Spain bought 15 F1CE for $86m (SIPRI)"
fr_h700,4.12,USD,1980,low,"Hawker 700 business jet, uncited dealer figure with no year (quantumjets.com); year is the middle of production; Exocet fit not priced"
iaf_f-4e_kurnass,3.71,USD,1970,high,"as usaf_f-4e: FMS flyaway unit price for aircraft ordered before 31 Dec 1970 (FRUS 1969-76 vol E-4 doc 103)"
iaf_md500,0.719,USD,1978,medium,"Israel bought 32 Hughes 500MD-TOW for $23m (SIPRI)"
iqaf_md500,0.333,USD,1983,medium,"South Korea bought 36 for $12m (SIPRI)"
iriaf_f-14a,33,USD,1988,medium,"as usn_f-14a: average flyaway in 1988 dollars (CBO 1987); Iran paid about $1.8bn for 80 with support (FRUS 1969-76 vol XXVII)"
iriaf_f-4d,1.6,USD,1966,high,"as usaf_f-4d: FY1966 flyaway, 519 for $831.7m (TASC/MCR, US Military Aircraft Cost Handbook, 1983)"
iriaf_f-4e,3.71,USD,1970,high,"as usaf_f-4e: FMS flyaway unit price for aircraft ordered before 31 Dec 1970 (FRUS 1969-76 vol E-4 doc 103)"
irina_sh-3d,1.65,USD,1969,low,"as the Sea King: West Germany bought 23 Mk 41 for $38m (SIPRI)"
jasdf_t-2,1900,JPY,1981,low,"average unit price about 1.9bn yen (ja.wikipedia T-2); no year given, so the middle of production"
pla_f-5,0.447,CNY,1958,low,"as pla_j-5, the same aircraft: factory unit cost in 1958 (Zhongguo Feiji Quanshu via bilibili cv7580307)"
raaf_n22,1.57,USD,1981,medium,"Thailand bought 21 for $33m, perhaps 4 of them used (SIPRI)"
raaf_searchmaster_b,2.35,USD,1980,medium,"Papua New Guinea bought 2 for $4.7m (SIPRI)"
raaf_searchmaster_l,2.35,USD,1980,low,"as the Searchmaster B; its larger radar should cost more (SIPRI)"
raf_victor_k2,1.0,GBP,1960,high,"""About L1 million"" for the B2 bomber (Hansard 5 Dec 1960)"
raf_victor_k2,1.04,GBP,1970,guess,"tanker conversion: middle of an MP's L20-30m for the order (Hansard 12 Mar 1970), over the 24 aircraft converted"
rn_wessex_has1,0.259,AUP,1962,medium,"Australia bought 27 HAS31, the export HAS1, for L7m (SIPRI)"
usaf_c-130,6.2,USD,1978,low,"$49.4m contract for 8 C-130s with technical data (GAO PSAD-80-69, seen only in a search summary)"
usaf_c-141b,8.1,USD,1992,low,"C-141A unit cost (FAS); a 1960s aircraft priced in 1992 dollars"
usaf_c-141b,1.70,USD,1977,medium,"stretch to C-141B: $458m contract for 270 conversions (Air Force Materiel Command history article)"
usaf_f-15a,11.33,USD,1976,high,"FY1976 flyaway, 108 for $1223.4m (TASC/MCR, US Military Aircraft Cost Handbook, 1983)"
usaf_hh-3,0.796,USD,1966,low,"FAS unit cost with no year; Aerospace Utah gives the same for a CH-3E built in 1966"
usaf_kc-10,88.4,USD,1998,medium,"KC-10A unit cost in FY1998 dollars (USAF fact sheet, seen only in a search summary)"
usmc_ah-1t,2.19,USD,1977,high,"FY1977 flyaway, 23 for $50.42m (TASC/MCR, US Military Aircraft Cost Handbook, 1983)"
usn_ch-46,6,USD,1987,low,"uncited figure, version not stated (warriorlodge.com)"
usn_eka-3b,2.41,USD,1956,low,"as usn_a-3b, FY1956 flyaway (TASC/MCR handbook); conversion and electronics not priced"
usn_ka-3b,2.41,USD,1956,low,"as usn_a-3b, FY1956 flyaway (TASC/MCR handbook); conversion not priced"
usn_qh-50c,0.154,USD,1965,guess,"as the QH-50D; no QH-50C price found"
usn_qh-50d,0.154,USD,1965,medium,"flyaway cost (gyrodynehelicopters.com QH-50D page)"
usn_ra-3b,2.41,USD,1956,low,"as usn_a-3b, FY1956 flyaway (TASC/MCR handbook); camera fit not priced"
usn_ra-5c,6.5,USD,1965,guess,"between the F-4D at $1.6m in 1966 and the larger F-111A at $8.2m; one undated aggregator gives $10m"
wp_mig-25p,3,SUR,1970,medium,"factory price of the early MiG-25 (ru.wikipedia), as wp_mig-25pd"
wp_mig-25pu,3,SUR,1970,guess,"as wp_mig-25p, the interceptor it trains for"
fr_as-350,0.335,USD,1979,medium,"AS350D price in May 1979 (heli-archive.ch)"
raf_sc-7,0.65,USD,1972,low,"Skyvan unit price in 1972 (Sultan of Oman's Air Force aircraft notes, 55fstramc.com)"
usaf_vc-137c,8,USD,1962,medium,"SAM 26000 (en.wikipedia, citing terHorst and Albertazzie 1979 p. 200)"
jmsdf_us-1,4000,JPY,1975,guess,"as jmsdf_ps-1, the same airframe, itself an estimate"
wp_tu-16p,2.0,USD,1957,guess,"as wp_tu-16 in costs.csv; jammer not priced"
usn_v-19a,10.31,USD,1974,guess,"never built; as usn_s-3a, the aircraft whose role it takes"
wp_mig-23a,1.9,SUR,1984,guess,"never built; as wp_mig-23mld"
wp_mig-28,1.64,USD,1972,guess,"fictional; as usaf_f-5e, the aircraft that played it"
wp_p-42,10.31,USD,1974,guess,"never built; as usn_s-3a, the aircraft it resembles"
wp_taifun,4,SUR,1978,guess,"never built; as wp_su-24a, the nearest Soviet attack aircraft"
wp_taifun_ew,4,SUR,1978,guess,"never built; as wp_taifun"
w:usn_agm-45,0.020,USD,1984,high,"AGM-45 Shrike unit cost (US Weapons File 1984 p. 13, https://www.bulletpicker.com/pdf/Weapons-File-1984.pdf)"
w:usn_agm-78,0.200,USD,1970,low,"Standard ARM ""about $200,000"", uncited and undated (en.wikipedia AGM-45 Shrike)"
w:usn_agm-12b,0.0029,USD,1962,medium,"AGM-12B flyaway unit cost (Encyclopedia Astronautica)"
w:usn_agm-122a,0.09169,USD,1988,medium,"US Navy unit price in FY1988-89 budget documents (Forecast International archive ARC_ID=1060)"
w:usn_agm-123,0.022,USD,1985,low,"estimated unit cost when 2000 were ordered in 1985 (USNI Proceedings May 1986, seen only in a search summary)"
w:usaf_agm-86c,1.5,USD,1990,medium,"CALCM unit cost in FY1990 from a GAO estimate (FAS agm-86c)"
w:usa_bgm-71c,0.0085,GBP,1984,medium,"UK cost of a TOW missile with VAT, version not stated (Hansard written answer 10 Jul 1984)"
w:usa_bgm-71d,0.00995,USD,1989,medium,"USMC FY1989 $28.4m for 2854 TOW-2A with ground equipment (GAO NSIAD-89-17 p. 8)"
w:usa_mim-14,0.055,USD,1958,medium,"Nike Hercules unit cost in 1958; warhead may be excluded (Buffalo Naval Park exhibit)"
w:it_aspide_1,0.0525,USD,1984,guess,"as the AIM-7F it derives from (US Weapons File 1984 p. 4); no Aspide price found"
w:jsdf_sam1,45.9,JPY,1980,medium,"Tan-SAM missile from the ASDF unit price table, quoted in the Diet 11 Oct 1980 (kokkai.ndl.go.jp/txt/109305261X00219801011/35)"
w:usn_walleye2,0.035,USD,1968,low,"Walleye ""$35,000 a copy"" in Vietnam, likely Walleye I (Air Force Magazine Mar 2010)"
w:usn_gbu-10,0.010,USD,1984,high,"GBU-10C/D unit cost (US Weapons File 1984 p. 35)"
w:usn_gbu-12,0.0081,USD,1984,high,"GBU-12B/B unit cost (US Weapons File 1984 p. 36)"
w:usn_gbu-16,0.009,USD,1984,guess,"between the GBU-12 and GBU-10 (US Weapons File 1984); no GBU-16 price found"
w:usn_gbu-24,0.014935,USD,1983,high,"GBU-24 unit cost in FY1983 (US Weapons File 1984 p. 42)"
w:usaf_gbu-2,0.003,USD,1972,low,"Paveway kits ""at $3,000 each"" in Vietnam, not this kit (Air Force Magazine Mar 2010)"
w:usaf_gbu-15,0.131,USD,1984,high,"GBU-15(V)1/B unit cost; scan partly smudged (US Weapons File 1984 p. 37)"
w:usaf_cbu-24,0.003124,USD,1984,guess,"as the CBU-58, the same SUU-30 dispenser (US Weapons File 1984 p. 54)"
w:usaf_m118,0.0024,USD,1984,guess,"as the Mk 84 bomb (US Weapons File 1984); the M118 page leaves cost blank"
w:usn_mk-82_snakeye,0.002105,USD,1984,guess,"as a Mk 82 with BSU-49 high-drag tail (US Weapons File 1984 pp. 47-48)"
w:raf_bl755,0.0217,USD,1996,medium,"all-up BL755 unit price (Forecast International archive ARC_ID=1448)"
w:wp_aa-10[ab],0.485,USD,1998,low,"India bought 360 R-27R/T for $246m in 2012 (SIPRI), moved to 1998 dollars by consumer prices; a post-period export price"
w:wp_aa-10[cd],0.485,USD,1998,guess,"as the R-27R/T; no R-27ER/ET price found"
w:wp_aa-11,0.457,USD,1998,low,"India about 300 for $215m in 2019 (ANI via Business Standard 29 Jul 2019; missile type disputed), moved to 1998 dollars by consumer prices"
w:wp_as-2*,0.144,USD,1966,guess,"P-15 Styx export price $73413 (CIA ER H 70-3) scaled by launch weight, 4.5 t to 2.3 t"
w:wp_as-4b,0.6,USD,1975,guess,"as the w:wp_as-4 row, Hound Dog"
w:wp_as-7,0.025,USD,1966,guess,"SIPRI trend value 0.1 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_as-10,0.045,USD,1966,guess,"SIPRI trend value 0.18 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_as-12,0.045,USD,1966,guess,"SIPRI trend value 0.18 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_as-13,0.2,USD,1966,guess,"SIPRI trend value 0.8 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_at-6,0.0225,USD,1998,medium,"Czech Republic bought 80 used 9M114 for $1.8m (SIPRI)"
w:wp_sa-4,0.05,USD,1966,guess,"SIPRI trend value 0.2 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_sa-5,0.125,USD,1966,guess,"SIPRI trend value 0.5 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_sa-8,0.025,USD,1966,guess,"SIPRI trend value 0.1 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_sa-11,0.0375,USD,1966,guess,"SIPRI trend value 0.15 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_sa-13,0.015,USD,1966,guess,"SIPRI trend value 0.06 against the SA-2's 0.12, times the SA-2 price in costs.csv"
w:wp_sa-n-3b,0.03,USD,1966,guess,"as the SA-2 missile in costs.csv, a missile of similar weight"
w:wp_sa-n-4c,0.025,USD,1966,guess,"as the SA-8, the same 9M33 family"
w:wp_sa-n-9,0.025,USD,1966,guess,"as the SA-8, a missile of similar size and role"
w:wp_rbk-250,0.0031,USD,1984,guess,"as the CBU-58 (US Weapons File 1984 p. 54)"
w:wp_rbk-500,0.0062,USD,1984,guess,"two CBU-58s, for twice the weight (US Weapons File 1984 p. 54)"
w:wp_53-39,0.013062,USD,1960,high,"export list price, Iraq and Indonesia 1958-61 (CIA export price catalogue ER H 70-3 (Feb 1970) p. 26, CIA-RDP79S01091A000200030011-5)"
w:wp_53-61,0.01463,USD,1966,guess,"as the 53-56 (CIA ER H 70-3 p. 26); a peroxide torpedo likely cost more"
w:wp_saet-50,0.029285,USD,1961,guess,"as the SET-50, its sister homing torpedo (CIA ER H 70-3 p. 26)"
w:wp_apr-2,0.022365,USD,1960,guess,"as the RAT-52 air-dropped rocket torpedo (CIA ER H 70-3 p. 27)"
w:pla_hy-3,0.6,USD,1975,guess,"as the AS-4 row, a large supersonic anti-ship missile; no source found"
w:plan_hy-4,0.4,USD,1985,guess,"as the HY-2 row, the same airframe with a turbojet; no source found"
```

Check before pasting:

- **Patterns.** costs.csv takes the first pattern that matches. The rows w:wp_as-2* and w:wp_aa-10[ab] must not catch other keys. No other key in the game starts wp_as-2 except wp_as-2 and wp_as-2b.
- **Existing rows.** The rows for ara_a-4p, ara_b-707, ara_s-61d, pla_q-5a and usn_ea-6b already exist and are not repeated.

### tools/ages.csv

```
usn_ssbn_lafayette,1963,1964,9,no,sourced,en.wikipedia.org/wiki/Lafayette-class_submarine
usn_ssbn_james_madison,1964,1964,10,no,sourced,en.wikipedia.org/wiki/James_Madison-class_submarine
usn_ssbn_franklin,1965,1967,12,no,sourced,en.wikipedia.org/wiki/Benjamin_Franklin-class_submarine
wp_ssbn_yankee,1967,1974,34,no,sourced,nuke.fas.org/guide/russia/slbm/667A.htm (667A and 667AU)
wp_ssbn_delta3,1976,1982,14,no,sourced,nuke.fas.org/guide/russia/slbm/667BDR.htm
rocn_ss_hai_shih,1945,1946,2,no,sourced,en.wikipedia.org/wiki/USS_Cutlass and USS_Tusk (US commissioning)
wp_agi_okean,1960,1963,15,no,sourced,"modelshipgallery.com Linza page (trawler deliveries 1960-63, 15 converted); a hobby source"
wp_agi_okean_mod,1960,1963,15,no,guess,as wp_agi_okean; no Okean M variant found
ara_agi_narwal,1962,1962,1,no,sourced,en.wikipedia.org/wiki/FV_Narwal
ir_aor_delvar,1980,1982,7,no,sourced,"en.wikipedia.org/wiki/Delvar-class_vessel (Jane's 2015-16); globalsecurity.org gives first completion 1978"
usn_ao_t2,1940,1945,533,no,sourced,en.wikipedia.org/wiki/T2_tanker (all T2 types)
usn_takr_algol,1972,1973,8,no,sourced,en.wikipedia.org/wiki/Algol-class_vehicle_cargo_ship (built as SL-7 container ships)
wp_ms_andizhan_armed,1958,1960,46,no,sourced,"warshipsresearch.blogspot.com and a shipspotting caption; the count is weak"
wp_ms_mercur_decoy,1975,1979,10,no,sourced,de.wikipedia.org/wiki/Mercur_(Schiffstyp)
wp_ms_roro_b,1980,1980,1,no,sourced,"commons.wikimedia.org Agostinho_Neto_(ship,_1980); class size not found"
ir_fab_boghammar,1984,1985,50,yes,sourced,en.wikipedia.org/wiki/Boghammar (about 13 more came later through Czechoslovakia)
usn_septar_qst-35,1970,1978,71,no,guess,"contract years of the 48 (1970) and 23 (1978) Mk 35 boats (Maritime Reporter Oct 1970, Sep 1978); delivery years not found"
usn_septar_qst-35_small,1970,1978,71,no,guess,as usn_septar_qst-35
ara_a-4p,1966,1970,50,no,sourced,SIPRI arms transfers register (ex-US A-4B)
ara_b-707,1975,1975,1,no,sourced,SIPRI arms transfers register
ara_p-95,1977,1977,10,no,guess,"en.wikipedia.org/wiki/Embraer_EMB_110_Bandeirante (10 P-95B); first year seen only in a search result, last year not found"
ara_pucara,1975,1993,110,yes,sourced,en.wikipedia.org/wiki/FMA_IA_58_Pucará (built 1974-93)
ara_s-61d,1972,1978,5,no,sourced,SIPRI arms transfers register
fab_c-95,1973,1990,60,yes,sourced,en.wikipedia.org/wiki/Embraer_EMB_110_Bandeirante
fr_f1a,1976,1979,48,no,sourced,SIPRI; en.wikipedia.org/wiki/Dassault_Mirage_F1 (F1AZ and F1AD)
iaf_f-4e_kurnass,1969,1976,210,no,sourced,SIPRI; 96 new and 114 second-hand
iaf_md500,1980,1981,32,no,sourced,SIPRI arms transfers register
iqaf_md500,1983,1986,30,yes,sourced,SIPRI arms transfers register
iriaf_f-14a,1976,1978,79,no,sourced,SIPRI; en.wikipedia.org/wiki/Grumman_F-14_Tomcat
iriaf_f-4d,1968,1969,32,no,sourced,SIPRI arms transfers register
iriaf_f-4e,1971,1979,177,no,sourced,SIPRI arms transfers register
irina_sh-3d,1976,1981,20,no,sourced,SIPRI arms transfers register
jasdf_t-2,1975,1988,96,yes,sourced,ja.wikipedia.org/wiki/T-2_(航空機・日本)
pla_f-5,1956,1969,767,no,sourced,en.wikipedia.org/wiki/Shenyang_J-5 (all J-5 and J-5A)
raaf_n22,1975,1985,14,yes,sourced,adf-serials.com.au/raaf3/3a18 (RAAF aircraft; Nomad built to 1985)
raaf_searchmaster_b,1978,1979,7,no,sourced,SIPRI; en.wikipedia.org/wiki/GAF_Nomad
raaf_searchmaster_l,1981,1982,11,no,sourced,SIPRI; en.wikipedia.org/wiki/GAF_Nomad
raf_victor_k2,1974,1978,24,no,sourced,en.wikipedia.org/wiki/Handley_Page_Victor (conversions)
rn_wessex_has1,1960,1960,140,no,guess,en.wikipedia.org/wiki/Westland_Wessex gives first year and 140; last year not found
usaf_c-130,1962,1974,389,no,sourced,man.fas.org/dod-101/sys/ac/c-130.htm (C-130E)
usaf_c-141b,1979,1982,270,no,sourced,man.fas.org/dod-101/sys/ac/c-141.htm (conversions of 284 C-141A built 1965-68)
usaf_f-15a,1974,1979,384,no,sourced,en.wikipedia.org/wiki/McDonnell_Douglas_F-15_Eagle
usaf_kc-10,1981,1988,60,yes,sourced,en.wikipedia.org/wiki/McDonnell_Douglas_KC-10_Extender
usmc_ah-1t,1977,1986,57,yes,guess,helis.com/database/model/710 gives 57; last year unconfirmed
usn_ch-46,1966,1971,266,no,sourced,en.wikipedia.org/wiki/Boeing_Vertol_CH-46_Sea_Knight (CH-46D)
usn_ea-6b,1971,1991,170,yes,sourced,en.wikipedia.org/wiki/Northrop_Grumman_EA-6B_Prowler
usn_ka-3b,1967,1967,85,no,guess,en.wikipedia.org/wiki/Douglas_A-3_Skywarrior gives first year and 85 converted; last year not found
usn_eka-3b,1967,1967,34,no,guess,en.wikipedia.org/wiki/Douglas_A-3_Skywarrior gives 34 converted; years not found
usn_qh-50c,1962,1965,373,no,sourced,designation-systems.net/dusrm/app4/qh-50.html
usn_qh-50d,1966,1969,377,no,sourced,gyrodynehelicopters.com/qh-50d1.htm (US Navy aircraft; 395 in all)
usn_ra-5c,1968,1970,36,no,sourced,en.wikipedia.org/wiki/North_American_A-5_Vigilante (new-built RA-5C; conversions not counted)
wp_mig-25p,1971,1982,460,no,sourced,en.wikipedia.org/wiki/Mikoyan-Gurevich_MiG-25
```

Ages notes:

- **Left out.** These have no row: the never-built and fictional units, because they have no build dates. Also left out: Tu-16P, RA-3B, HH-3E and Q-5A (no dates found), and units that stay out of the shop.
- **Two dates are partly guessed.** The ro-ro row stands for the trial ship only. The Wessex and KA-3B last years are unknown, so first_year is repeated.

### tools/fuel.csv

```
# New units: tools/research/new-units.md.
wp_agi_okean,9,7900,low,modelshipgallery.com Linza page (a hobby source)
wp_agi_okean_mod,9,7900,low,as wp_agi_okean
usn_ao_t2,15,12600,low,en.wikipedia.org/wiki/T2_tanker (T2-SE-A1; may be statute miles)
wp_ms_mercur_decoy,20,16000,low,"de.wikipedia.org/wiki/Mercur_(Schiffstyp); speed of the range not stated, taken as the service speed"
ir_fab_boghammar,46,500,low,en.wikipedia; at top speed
```

### tools/running.csv

```
iaf_f-4e_kurnass,2710,USD,1980,hour,high,IDA 1984 cost per flying hour of the F-4E
iriaf_f-4e,2710,USD,1980,hour,high,IDA 1984 cost per flying hour of the F-4E
iriaf_f-4d,2660,USD,1980,hour,high,IDA 1984 cost per flying hour of the F-4D (running-costs.md)
iriaf_f-14a,2885,USD,1980,hour,high,IDA 1984 cost per flying hour of the F-14A
usaf_f-15a,3518,USD,1980,hour,high,IDA 1984 cost per flying hour of the F-15 (running-costs.md)
ara_s-61d,1039,USD,1980,hour,medium,IDA 1984 cost per flying hour of the SH-3 (running-costs.md)
irina_sh-3d,1039,USD,1980,hour,medium,IDA 1984 cost per flying hour of the SH-3 (running-costs.md)
usaf_kc-10,14812,USD,1998,hour,low,"$21170 an hour in 2013 (Defense Media Network via en.wikipedia), moved to 1998 dollars by consumer prices"
```

## Sources

Earlier research files used here:

- tools/research/other-aircraft.md
- tools/research/other-ships-us-uk.md
- tools/research/other-ships-ussr.md
- tools/research/other-ships-asia.md
- tools/research/carriers.md
- tools/research/logistics.md
- tools/research/running-costs.md

Game files: `D:\SteamLibrary\steamapps\common\Sea Power\Sea Power_Data\StreamingAssets\original`. These folders were used: vessels, aircraft, ammunition, and language_en (vessel_names.ini, aircraft_names.ini).

Ships:

- US ballistic-missile submarine prices: AP, "Navy Seeking $650 Million for A-Subs", Washington Evening Star, 14 Jan 1963, quoted at https://theleansubmariner.com/2023/04/07/how-mad-were-we/
- US class pages:
  - https://en.wikipedia.org/wiki/Lafayette-class_submarine
  - https://en.wikipedia.org/wiki/James_Madison-class_submarine
  - https://en.wikipedia.org/wiki/Benjamin_Franklin-class_submarine
  - https://nuke.fas.org/guide/usa/slbm/ssbn-640.htm
- US patrol length: https://time.com/archive/6809453/defense-polaris-goes-to-work
- Soviet submarines:
  - https://nuke.fas.org/guide/russia/slbm/667A.htm
  - https://nuke.fas.org/guide/russia/slbm/667BDR.htm
- Okean trawlers:
  - http://www.modelshipgallery.com/gallery/misc/ru/Linza-142-jt/pages/AGI-1.htm
  - https://spo.nmfs.noaa.gov/sites/default/files/pdf-content/mfr2611a1.pdf
  - Project 502, a different class: https://russianships.info/eng/intelligence/project_502.htm
- Narwal:
  - https://en.wikipedia.org/wiki/FV_Narwal
  - https://paperspast.natlib.govt.nz/newspapers/CHP19820605.2.59.9
- Vietnamese trawler price: https://www.rfa.org/english/news/vietnam/trawlers-07102013174233.html
- Andizhan: https://www.cia.gov/readingroom/node/1613377 and http://warshipsresearch.blogspot.com/2026/11/russian-dry-cargo-carrier-saisan-1959.html
- Mercur: https://de.wikipedia.org/wiki/Mercur_(Schiffstyp) and https://de.wikipedia.org/wiki/Mercur_II
- Agostinho Neto: https://commons.wikimedia.org/wiki/Category:Agostinho_Neto_(ship,_1980)
- SEPTAR:
  - https://magazines.marinelink.com/Magazines/MaritimeReporter/197010/page/4
  - https://magazines.marinelink.com/Magazines/MaritimeReporter/197809/content/uniflite-32million-contracts-209902
- Other ships:
  - https://en.wikipedia.org/wiki/Delvar-class_vessel
  - https://en.wikipedia.org/wiki/T2_tanker
  - https://en.wikipedia.org/wiki/Algol-class_vehicle_cargo_ship
  - https://man.fas.org/dod-101/sys/ship/takr-287.htm
  - https://en.wikipedia.org/wiki/Boghammar
- Hai Shih and Hai Pao:
  - https://en.wikipedia.org/wiki/USS_Cutlass
  - https://en.wikipedia.org/wiki/USS_Tusk
  - https://navsource.org/archives/08/08478.htm
- Orel: https://en.wikipedia.org/wiki/Project_1153_Orel

Aircraft:

- TASC/MCR, US Military Aircraft Cost Handbook, 1983: https://archive.org/details/DTIC_ADA136035
- SIPRI arms transfers register: https://www.sipri.org/databases/armstransfers
- Transports and tankers:
  - https://www.gao.gov/products/psad-80-69
  - https://man.fas.org/dod-101/sys/ac/c-130.htm
  - https://man.fas.org/dod-101/sys/ac/c-141.htm
  - https://www.afmc.af.mil/News/Article-Display/Article/2811895/a-look-backlockheed-c-141-starlifter/
  - https://www.af.mil/About-Us/Fact-Sheets/Display/Article/104520/kc-10-extender/
  - https://en.wikipedia.org/wiki/VC-137C_SAM_26000
  - https://man.fas.org/dod-101/sys/ac/hh-3.htm
- Helicopters and light aircraft:
  - https://www.gyrodynehelicopters.com/qh-50d1.htm
  - https://designation-systems.net/dusrm/app4/qh-50.html
  - https://www.heli-archive.ch/en/helicopters/in-depth-articles/aerospatiale-as-350b-ecureuil
  - https://www.55fstramc.com/wp-content/uploads/Data/Documents/SOAF_Aircraft/Short_SC.7_Skyvan.pdf
  - https://adf-serials.com.au/raaf3/3a18
- Japanese aircraft:
  - https://ja.wikipedia.org/wiki/T-2_(航空機・日本)
  - https://ja.wikipedia.org/wiki/US-1
- Victor K2: https://api.parliament.uk/historic-hansard/commons/1970/mar/12/handley-page-aircraft-ltd
- Never-built and fictional aircraft:
  - P-42: https://ru.wikipedia.org/wiki/П-42_«Гарпун»
  - Taifun: https://www.secretprojects.co.uk/threads/okb-korchagin-typhoon-multirole-carrier-based-aircraft.353/
  - Grumman Design 698: https://ntrs.nasa.gov/api/citations/19870003125/downloads/19870003125.pdf
  - MiG-28: https://www.slashgear.com/1694897/top-gun-fictional-mig-28-jet-story/

Weapons:

- US Weapons File 1984: https://www.bulletpicker.com/pdf/Weapons-File-1984.pdf
- CIA export price catalogue ER H 70-3 (Feb 1970), CIA-RDP79S01091A000200030011-5: https://www.cia.gov/readingroom/node/376315
- Forecast International archive:
  - Sidearm: https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=1060
  - BL755: https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=1448
- US missiles:
  - https://man.fas.org/dod-101/sys/smart/agm-86c.htm
  - https://www.gao.gov/assets/nsiad-89-17.pdf
  - https://astronautix.com/b/bullpupagm-12b.html
  - https://www.usni.org/magazines/proceedings/1986/may/u-s-naval-aircraft-and-missile-development-1985
- Guided bombs: https://www.airandspaceforces.com/article/0310bombs/
- TOW: https://api.parliament.uk/historic-hansard/written-answers/1984/jul/10/weapons-and-equipment-costs
- Tan-SAM: https://kokkai.ndl.go.jp/txt/109305261X00219801011/35
- Nike Hercules: https://www.williammaloney.com/Aviation/BuffaloNavalPark/NikeMissile/index.htm
- R-73: https://business-standard.com/article/news-ani/india-russia-sign-rs-1-500-crore-deal-for-air-to-air-missiles-to-be-used-by-su-30-119072901464_1.html
