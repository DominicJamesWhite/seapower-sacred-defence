# Military air bases and naval bases, 1985

These are each side's military air bases and main naval base in 1985, for all 25 places. tools/bases.py holds the sites used, and tools/places.py places the rest.

## Which sites are used

- **Air bases** count when a source dates military use to 1985 ("yes"), or shows use both before and after 1985 ("likely" or "probable").
- **Shared runways** count as air bases when a named military unit flew from them, such as Río Gallegos, Río Grande and Bandar Abbas. A civil airport with only a small military presence does not count.
- **Unconfirmed air bases** are left out. These have no source dating their military use to 1985.
- **Naval bases** count when sources name them as a base, even where their 1985 date is unconfirmed, such as Tangier, Augusta and Mariel.
- **Sites outside the map's box** are left out.
- **Creil** is left out. It closed on 1 July 1985.

## How to read the tables

- "In box" says whether the site lies inside the place's map box.
- "Town point" means the position is the town centre, not the base itself.
- "Minute precision" means the source gives the position to the nearest minute only.
- Coordinates come from OurAirports (https://ourairports.com/airports/<ICAO>/) or the page in the Source column.

## Placed sites

tools/places.py places these, because 1985 sources found fewer than 2 air bases on the map for the side, or no naval base inside the box. They are not real sites.

- A placed air base stands on the side's own land, about 5 km or more from the sea, on ground up to 300 m high. It is at least 30 km from any other air base and 10 km from any civil airport, and as near the naval base as those rules allow. Where no land meets them, as on a small island, the distances are cut.
- A placed naval base stands on the side's own coast, at least 8 km from its first commercial port.
- San Andrés side B has only 1 air base. Its islands have no room for a second.

| Place | Side | Site | Kind | Lat | Lon |
|---|---|---|---|---|---|
| Strait of Hormuz | B Oman and the UAE | Naval base | naval base | 25.4209 | 56.3656 |
| Strait of Gibraltar | A Spain | Rota air base | air base | 36.4380 | -6.1227 |
| Strait of Gibraltar | B Morocco | Tangier air base | air base | 35.7507 | -5.8340 |
| Strait of Gibraltar | B Morocco | Tangier air base 2 | air base | 35.7687 | -5.5009 |
| Strait of Sicily | B Tunisia | Bizerte air base | air base | 37.1073 | 10.0843 |
| Bab el-Mandeb | B Eritrea and Djibouti | Assab air base | air base | 12.9998 | 42.6996 |
| Gulf of Suez and Strait of Tiran | A Egypt | Safaga air base | air base | 26.7496 | 33.8998 |
| Gulf of Suez and Strait of Tiran | B Saudi Arabia | Naval base | naval base | 27.4008 | 35.6302 |
| Gulf of Suez and Strait of Tiran | B Saudi Arabia | Duba air base | air base | 27.4370 | 35.6506 |
| Shatt al-Arab | A Iran | Naval base | naval base | 29.9837 | 48.3213 |
| Shatt al-Arab | A Iran | Khorramshahr air base | air base | 30.0018 | 48.3420 |
| Palk Strait | A India | Naval base | naval base | 8.7349 | 78.1635 |
| Palk Strait | A India | Thoothukudi air base | air base | 8.7349 | 78.1272 |
| Strait of Malacca | B Indonesia | Tanjungpinang air base | air base | 0.9602 | 104.5031 |
| Strait of Malacca | B Indonesia | Tanjungpinang air base 2 | air base | 0.8336 | 104.1975 |
| Sulu and Celebes Seas | A Philippines | Zamboanga air base | air base | 6.6478 | 122.0402 |
| Sulu and Celebes Seas | B Malaysia | Sri Tawau air base | air base | 4.2783 | 117.9242 |
| Sulu and Celebes Seas | B Malaysia | Sri Tawau air base 2 | air base | 4.4411 | 117.7076 |
| Panama Canal | B Colombia | Cartagena air base | air base | 10.3595 | -75.4629 |
| Panama Canal | B Colombia | Cartagena air base 2 | air base | 10.6127 | -75.3536 |
| San Andrés | A Nicaragua | Puerto Cabezas air base 2 | air base | 13.8871 | -83.6112 |
| San Andrés | B Colombia | San Andrés air base | air base | 13.3445 | -81.3607 |
| Beagle Channel | A Argentina | Ushuaia air base | air base | -54.5504 | -68.2892 |
| Beagle Channel | B Chile | Puerto Williams air base | air base | -54.8398 | -67.4435 |
| Beagle Channel | B Chile | Puerto Williams air base 2 | air base | -55.0930 | -67.6314 |
| Gulf of Finland | A Finland | Upinniemi air base | air base | 60.0667 | 24.4690 |
| Northern Limit Line | A North Korea | Haeju air base | air base | 38.0486 | 125.7230 |
| La Pérouse Strait | A Japan | Naval base | naval base | 45.3403 | 141.6766 |

## Strait of Hormuz

Box: 24.2 N, 54.4 E to 27.4 N, 58.6 E. Side A is Iran. Side B is Oman (Musandam) and the UAE.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Iran | Bandar Abbas, 9th Tactical Air Base (OIKB) | air base (shared field) | 27.2181 | 56.3778 | yes | Late-1970s order of battle lists an F-4E squadron at the 9th Tactical Air Base. F-4 overhaul centre for the Southern Area Command. | https://en.wikipedia.org/wiki/List_of_Iranian_Air_Force_bases ; https://www.globalsecurity.org/military/world/iran/bandar-abbas.htm |
| A Iran | Havadarya naval air station, Bandar Abbas (OIKP) | air base (naval) | 27.1583 | 56.1725 | yes | In 1977 the navy moved its headquarters, naval base and naval air base from Khorramshahr to Bandar Abbas. | https://ourairports.com/airports/OIKP/ ; https://www.globalsecurity.org/military/world/iran/bandar-abbas.htm |
| A Iran | Jask air field (OIZJ) | air base | 25.6548 | 57.8017 | yes | Unconfirmed. Listed as a military air field, with no date. | https://ourairports.com/airports/OIZJ/ ; https://en.wikipedia.org/wiki/List_of_Iranian_Air_Force_bases |
| A Iran | Qeshm Air Base (IR-0123) | air base | 26.7031 | 55.9516 | yes | Unconfirmed. No date found. | https://ourairports.com/airports/IR-0123/ |
| A Iran | Bandar Abbas naval base | naval base | 27.1417 | 56.2053 | yes | Main Iranian navy base and headquarters since the 1977 move from Khorramshahr. | https://www.globalmilitary.net/naval_bases/bandar-abbas-naval-base/ ; https://www.aljazeera.com/amp/news/2026/5/28/us-attacks-bandar-abbas-again-why-is-the-port-so-important-for-iran |
| B UAE | Al Dhafra Air Base (OMAM) | air base | 24.2482 | 54.5477 | yes | Built 1983 and in use from 1983. | https://ourairports.com/airports/OMAM/ ; https://en.wikipedia.org/wiki/Al_Dhafra_Air_Base |
| B UAE | Bateen Air Base, Abu Dhabi (OMAD) | air base | 24.4271 | 54.4599 | yes | Became a military air base in 1983 and stayed under military control until 2008. | https://ourairports.com/airports/OMAD/ ; https://en.wikipedia.org/wiki/Al_Bateen_Executive_Airport |
| B Oman | Khasab (OOKB) | air base | 26.1710 | 56.2406 | yes | Oman's Ministry of Defence names Khasab as one of the air force's two oldest military bases. No founding date given. | https://ourairports.com/airports/OOKB/ ; https://mod.gov.om/Home/RAFO |
| B UAE | Al Minhad Air Base (OMDM) | air base | 25.0268 | 55.3662 | yes | Unconfirmed. Opening year not found. Earliest dated use is 2001. | https://ourairports.com/airports/OMDM/ ; https://en.wikipedia.org/wiki/Al_Minhad_Air_Base |
| B UAE | Sas Al Nakheel Air Base (AE-0221) | air base | 24.4413 | 54.5170 | yes | Unconfirmed. No date found. | https://ourairports.com/airports/AE-0221/ |
| B UAE | Suweihan Air Base (OM11) | air base | 24.5268 | 54.9748 | yes | Unconfirmed. No date found. | https://ourairports.com/airports/OM11/ |
| B UAE | Abu Dhabi port naval facilities (Zayed Port) | naval base | 24.5253 | 54.3769 | outside, about 2 km | UAE navy built naval facilities at Abu Dhabi port in 1975. Position is the port, not the naval quay. | https://en.wikipedia.org/wiki/United_Arab_Emirates_Navy ; https://en.wikipedia.org/wiki/Zayed_Port |
| B Oman | Sultan bin Ahmed Naval Base, Muscat | naval base | 23.5889 | 58.4083 | outside, about 68 km | Main Omani naval base until the move to Wudam in 1987 or 1988. Town point for Muscat. | https://en.wikipedia.org/wiki/Royal_Navy_of_Oman ; https://mod.gov.om/Home/RNO |

Civil airports with military use, excluded: Bandar Lengeh (OIBL), Abu Musa (OIBA), Sirri (OIBS), Qeshm International (OIKQ), Dubai International (OMDB, home of the Dubai air wing), Sharjah (OMSJ), Ras Al Khaimah (OMRK), Fujairah (OMFJ), Abu Dhabi International (OMAA), Al Ain (OMAL).

Notes:
- Bandar Abbas air base shares its runway with the civil airport. Iran Air 655 took off from there in 1988.
- The Iranian navy naval base position comes from GlobalMilitary.net. The position is from a search summary of that page.
- Kish (OIBK) is just west of the box and civil.
- Seeb (OOMS), Oman's main air force base in 1985, was shared with Muscat's civil airport and lies about 70 km south of the box. It is not needed, as side B has 3 air bases inside.
- An Omani naval base at Goat Island (Musandam) is mentioned in a Washington Institute piece, with no date. Unconfirmed for 1985.

## Bab el-Mandeb

Box: 11.2 N, 40.9 E to 15.3 N, 44.3 E. Side A is North Yemen and South Yemen. Side B is Ethiopia (Eritrea coast) and Djibouti with French forces.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A North Yemen | Hodeidah air base (OYHD) | air base (shared field) | 14.7530 | 42.9763 | yes | Probable. Egyptian engineers built air bases at Taiz and Hodeidah in the 1960s. A South Yemen raid hit "an airbase near Hodeidah" in 1979. Southern jets struck air bases at Hodeidah and Taiz in 1994. | https://en.wikipedia.org/wiki/Hodeidah_International_Airport ; https://en.wikipedia.org/wiki/Yemeni_Air_Force |
| A North Yemen | Taiz air base (OYTZ) | air base (shared field) | 13.6858 | 44.1392 | yes | Probable. Built as an air base by Egyptian engineers in the 1960s. Struck as an air base in 1994. | https://en.wikipedia.org/wiki/Taiz_International_Airport ; https://en.wikipedia.org/wiki/Yemeni_Air_Force |
| A South Yemen | Perim Island strip (YE-0018) | air base | 12.6665 | 43.4079 | yes | Unconfirmed. South Yemen held Perim and Soviet forces had access. Wikipedia mentions runways only from 2016. | https://ourairports.com/airports/YE-0018/ ; https://en.wikipedia.org/wiki/Perim |
| A South Yemen | Al Anad Air Base (OY74) | air base | 13.1761 | 44.7622 | outside, about 50 km | Built 1976 by the Soviet Union for South Yemen. | https://ourairports.com/airports/OY74/ ; https://en.wikipedia.org/wiki/Al_Anad_Air_Base |
| A North Yemen | Hodeidah naval base | naval base | 14.8022 | 42.9511 | yes | Unconfirmed for 1985. Wikipedia names Hodeidah as a major base of the post-1990 navy. Town point. | https://en.wikipedia.org/wiki/Yemeni_Navy ; https://en.wikipedia.org/wiki/Hodeidah |
| A South Yemen | Aden naval base | naval base | 12.8000 | 45.0333 | outside, about 80 km | South Yemen gave the Soviet navy access to Aden. Town point. | https://en.wikipedia.org/wiki/Yemeni_Navy ; https://en.wikipedia.org/wiki/Aden |
| B Djibouti (France) | Air Base 188 Djibouti (HDAM) | air base (shared field) | 11.5469 | 43.1514 | yes | Fighter squadron 3/10 Vexin flew Mirage IIIC here from 1978 to 1988. ETOM 88 flew Transall from 1983. | https://fr.wikipedia.org/wiki/Base_a%C3%A9rienne_188_Djibouti |
| B Djibouti (France) | Chabelley airfield (HDCH) | air base | 11.5168 | 43.0614 | yes | Unconfirmed. A strip kept for French military use before 2013. No 1980s record found. | https://ourairports.com/airports/HDCH/ ; https://en.wikipedia.org/wiki/Chabelley_Airport |
| B Ethiopia | Assab airfield (HHSB) | air base | 13.0718 | 42.6450 | yes | Unconfirmed. Built in the 1930s for military support. No Ethiopian Air Force use found for the 1980s. | https://ourairports.com/airports/HHSB/ ; https://en.wikipedia.org/wiki/Assab_International_Airport |
| B Ethiopia | Assab naval base | naval base | 13.0167 | 42.7333 | yes | Ethiopian naval station and repair dock. The Soviet Union set up a naval base there after 1978. The navy left in May 1991. Town point. | https://en.wikipedia.org/wiki/Ethiopian_Navy ; https://en.wikipedia.org/wiki/Assab |
| B Djibouti (France) | French naval base (Héron) | naval base | 11.6214 | 43.1495 | yes | GlobalMilitary.net gives 1977 as the founding year. Wikipedia's own coordinates (11.37 N) fall inland and look wrong. | https://www.globalmilitary.net/naval_bases/djibouti-french-naval-base/ ; https://en.wikipedia.org/wiki/French_naval_base_of_Djibouti |

Civil airports with military use, excluded: none inside the box beyond the shared fields above. Sanaa (OYSN) and Aden (OYAA, the former RAF Khormaksar) lie outside the box.

Notes:
- Hodeidah and Taiz are counted as air bases because they were built as air bases. Both also served as civil airports. No source gives the units based there in 1985.
- Kamaran Island strip (OYKM, 15.3688 N) is about 8 km north of the box. No military record found.
- The Ethiopian navy's headquarters and the Soviet Dahlak base were at Massawa and the Dahlak Islands, north of the box.

## Gulf of Suez and Strait of Tiran

Box: 25.8 N, 32.2 E to 30.3 N, 37.0 E. Side A is Egypt. Side B is Saudi Arabia.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Egypt | Kibrit Air Base (HE34) | air base | 30.2458 | 32.4900 | yes | Egyptian Air Force base since the British left in 1956. Still an air force helicopter base. No 1980s detail found. | https://en.wikipedia.org/wiki/RAF_Kabrit |
| A Egypt | Wadi Abu Shihat Air Base (HE26) | air base | 26.5524 | 33.1285 | yes | Unconfirmed. Listed today as a reserve air base. No date found. | https://ourairports.com/airports/HE26/ ; https://en.wikipedia.org/wiki/Structure_of_the_Egyptian_Air_Force |
| A Egypt | Fayid Air Base (EG-0006) | air base | 30.3303 | 32.2697 | outside, about 3 km | Egyptian Air Force base. Wikipedia gives build dates of 1942 and 1980. | https://en.wikipedia.org/wiki/Fayid_Air_Base |
| A Egypt | Bir Gifgafa airfield (HE36) | air base | 30.4107 | 33.1553 | outside, about 12 km | Unconfirmed for 1985. Listed as an Egyptian Air Force airfield. Now Bardawil International Airport. | https://ourairports.com/airports/HE36/ ; https://en.wikipedia.org/wiki/Structure_of_the_Egyptian_Air_Force |
| A Egypt | Safaga naval base | naval base | 26.7575 | 33.9367 | yes | A declassified CIA report names Safaga as the Red Sea naval headquarters, where most Red Sea warships were based. Report date not confirmed. Town point. | https://www.cia.gov/readingroom/document/cia-rdp80t00913a000300270001-7 ; https://en.wikipedia.org/wiki/Safaga |
| B Saudi Arabia | King Faisal Air Base, Tabuk (OETB) | air base (own runway) | 28.3731 | 36.6214 | yes | In 1978 the US Defense Secretary told Congress that Saudi F-15s would not be based at Tabuk. The base was in use for other aircraft. It uses its own runway beside the airport. | https://en.wikipedia.org/wiki/Prince_Sultan_bin_Abdulaziz_International_Airport ; https://www.globalsecurity.org/military/world/gulf/tabuk.htm |
| B Saudi Arabia | King Faisal Naval Base, Jeddah (OEJF) | naval base | 21.3425 | 39.1767 | outside, about 500 km | Western Fleet headquarters. Opened on 21 August 1984. Nearest naval base serving this coast. | https://en.wikipedia.org/wiki/King_Faisal_Naval_Base |

Civil airports with military use, excluded: Hurghada (HEGN, civil since November 1977, with a small air force presence), Sharm El Sheikh (HESH, the former Israeli Ophir base, civil after the Israeli withdrawal), Taba (HETB, the former Israeli Etzion base), Saint Catherine (HESC), At Tur (HETR), Abu Rudeis (EG-AUE), Al Wajh (OEWJ).

Notes:
- Southern Sinai had no Egyptian air bases in 1985. Israel's Ophir and Etzion bases became civil airports after 1982.
- Shallufa airfield (30.0528 N, 32.5417 E) is inside the box. The RAF left in 1954. No later Egyptian use found.
- An Egyptian naval base at Suez also existed later. Its 1985 status and position were not found.
- Third countries inside the box: Israel (Ovda air base, LLOV, 29.9403 N, 34.9358 E, and Eilat) and Jordan (Aqaba). They are not part of either side.
- Saudi Arabia has only one air base inside the box. No other Saudi base lies within 100 km.

## Shatt al-Arab

Box: 28.6 N, 47.4 E to 31.0 N, 50.6 E. Side A is Iran. Side B is Iraq and Kuwait.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Iran | Omidiyeh, 5th Tactical Air Base (OIAJ) | air base | 30.8352 | 49.5349 | yes | Listed as Tactical Air Base 5. No date given. Military use in 1985 is likely but not confirmed by the sources read. | https://ourairports.com/airports/OIAJ/ ; https://en.wikipedia.org/wiki/Omidiyeh_Air_Base |
| A Iran | Bushehr, 6th Tactical Air Base (OIBB) | air base (shared field) | 28.9448 | 50.8346 | outside, about 23 km | Listed as Tactical Air Base 6, with F-4s. Joint civil and military field. | https://ourairports.com/airports/OIBB/ ; https://en.wikipedia.org/wiki/List_of_Iranian_Air_Force_bases |
| A Iran | Khorramshahr naval base | naval base | 30.4394 | 48.1817 | yes | Navy headquarters until 1977. Damaged and closed in 1980. Iraq held the city from 1980 to 1982. Town point. | https://www.globalsecurity.org/military/world/iran/Khorramshahr.htm ; https://en.wikipedia.org/wiki/Khorramshahr |
| A Iran | Bushehr naval base | naval base | 28.9264 | 50.8514 | outside, about 24 km | Founded 1971. Supported the army during the war. Town point. | https://en.wikipedia.org/wiki/Bushehr_Naval_Base ; https://en.wikipedia.org/wiki/Bushehr |
| B Iraq | Shaibah (Wahda) Air Base | air base | 30.4261 | 47.6428 | yes | Iraqi Air Force base since 1956. Hit by Iran in 1980. An Iraqi Falcon 50 flew a Tanker War sortie from there in May 1987. | https://en.wikipedia.org/wiki/RAF_Shaibah |
| B Kuwait | Ali Al Salem Air Base (OKAS) | air base | 29.3469 | 47.5201 | yes | Wikipedia files it under air bases established in 1980. No 1985 detail. | https://ourairports.com/airports/OKAS/ ; https://en.wikipedia.org/wiki/Ali_Al_Salem_Air_Base |
| B Kuwait | Ahmad al-Jaber Air Base (OKAJ) | air base | 28.9348 | 47.7919 | yes | Wikipedia files it under air bases established in 1979. No 1985 detail. | https://ourairports.com/airports/OKAJ/ ; https://en.wikipedia.org/wiki/Ahmad_al-Jaber_Air_Base |
| B Iraq | Umm Qasr naval base | naval base | 30.0168 | 47.9493 | yes | Naval base since after 1958. Most active Iraqi warships were based there in early 1988. Position is the naval base heliport. | https://ourairports.com/airports/IQ-0062/ ; https://en.wikipedia.org/wiki/Umm_Qasr_Port |
| B Kuwait | Ras al-Qulayah naval base | naval base | 28.8645 | 48.2728 | yes | Described as Kuwait's headquarters and sole naval base. Iraq destroyed it in 1990. Missile boats were commissioned in 1983 and 1984. Founding year not confirmed. Position is the base heliport. | https://ourairports.com/airports/OKNB/ ; https://en.wikipedia.org/wiki/Kuwait_Naval_Force |

Civil airports with military use, excluded: Abadan (OIAA), Mahshahr (OIAM), Aghajari (OIAG), Kharg (OIBQ), Ahvaz (OIAW, outside the box), Kuwait International (OKKK, also called Al Mubarak Air Base).

Notes:
- War damage: Khorramshahr naval base was closed from 1980. Basra port was blocked by sunken ships from 1980, and Iraqi warships were stranded there. Abadan airport lost its only international route, to Kuwait, in 1980. Its 1985 state was not found.
- Iran held the al-Faw peninsula from 1986. In 1985 al-Faw was still Iraqi.
- Basra International (ORMM) is excluded. It was a civil airport, and no 1985 military use was found.
- Iraqi bases west of the box, such as Jalibah (30.5465 N, 46.6028 E, about 77 km out), were not checked, because side B already has 3 air bases inside.

## Palk Strait

Box: 6.7 N, 77.9 E to 10.7 N, 81.4 E. Side A is India. Side B is Sri Lanka.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A India | Ramnad naval air station, INS Rajali II, now INS Parundu (VORM) | air base (naval) | 9.3251 | 78.9715 | yes | Navy aircraft used it from 1982 to watch the Palk Strait. It passed fully to the navy on 9 June 1985. | https://ourairports.com/airports/VORM/ ; https://en.wikipedia.org/wiki/INS_Parundu |
| A India | Sulur Air Force Station (VOSX) | air base | 11.0136 | 77.1597 | outside, about 88 km | No. 18 Squadron moved there in January 1985 with Gnats. No. 43 Wing formed there on 14 October 1985. | https://ourairports.com/airports/VOSX/ ; https://en.wikipedia.org/wiki/Sulur_Air_Force_Station |
| A India | Thanjavur airfield (VOTJ) | air base | 10.7238 | 79.1095 | outside, about 3 km | Not military in 1985. It was a civil airfield. The air force took over in 1990 and opened the base in 2013. | https://ourairports.com/airports/VOTJ/ ; https://en.wikipedia.org/wiki/Thanjavur_Air_Force_Station |
| A India | INS Venduruthy, Kochi | naval base | 9.9532 | 76.2785 | outside, about 180 km | Headquarters of the Southern Naval Command. Commissioned 1943. Nearest Indian naval base serving this coast. | https://en.wikipedia.org/wiki/INS_Venduruthy |
| B Sri Lanka | China Bay (VCCT) | air base | 8.5392 | 81.1813 | yes | Taken over from the RAF in 1957. Named SLAF Base China Bay in 1972. Air force academy from 1976. Some civil flights. | https://ourairports.com/airports/VCCT/ ; https://en.wikipedia.org/wiki/SLAF_China_Bay |
| B Sri Lanka | Palaly (VCCJ) | air base | 9.7923 | 80.0701 | yes | Air Field Unit from January 1982. A major military site in the civil war. The army took over nearby land in 1985. Civil flights had stopped. | https://ourairports.com/airports/VCCJ/ ; https://en.wikipedia.org/wiki/Jaffna_International_Airport |
| B Sri Lanka | Vavuniya (VCCV) | air base | 8.7410 | 80.4978 | yes | Taken over by the Sri Lanka Air Force on 1 August 1978. | https://ourairports.com/airports/VCCV/ ; https://en.wikipedia.org/wiki/Vavuniya_Airport |
| B Sri Lanka | Anuradhapura (VCCA) | air base | 8.3015 | 80.4285 | yes | Airfield reactivated by the air force in 1982. | https://ourairports.com/airports/VCCA/ ; https://en.wikipedia.org/wiki/Sri_Lanka_Air_Force |
| B Sri Lanka | Hingurakgoda, former RAF Minneriya (VCCH) | air base | 8.0498 | 80.9814 | yes | Re-established by the air force in 1978. | https://ourairports.com/airports/VCCH/ ; https://en.wikipedia.org/wiki/Hingurakgoda_Airport |
| B Sri Lanka | Sigiriya (VCCS) | air base | 7.9567 | 80.7285 | yes | Reopened for the air force on 19 April 1985. | https://ourairports.com/airports/VCCS/ ; https://en.wikipedia.org/wiki/Sigiriya_Airport |
| B Sri Lanka | Mullaitivu (LK-0004) | air base | 9.2687 | 80.7274 | yes | Unconfirmed. No date found. The area was later held by the Tamil Tigers, so a 1985 air base is doubtful. | https://ourairports.com/airports/LK-0004/ |
| B Sri Lanka | SLN Dockyard, Trincomalee | naval base | 8.5524 | 81.2379 | yes | Largest Sri Lankan naval base. Taken over from the Royal Navy in 1956. | https://en.wikipedia.org/wiki/SLN_Dockyard |

Civil airports with military use, excluded: Madurai (VOMD, the air force station sits beside the civil airport), Tuticorin (VOTK), Tiruchirappalli (VOTR, outside), Bandaranaike International at Katunayake (VCBI, with SLAF Katunayake), Colombo Ratmalana (VCCC).

Notes:
- Thanjavur is listed for completeness. It does not count as a 1985 air base.
- The Kochi naval air station, INS Garuda (VOCC), is about 180 km outside the box and is not listed.
- The Indian navy had no main base on the Tamil Nadu coast in 1985.

## Strait of Gibraltar

Box: 35.0 to 37.0 N, 6.8 W to 3.5 W. Side A is Spain. Side B is Morocco.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | Naval Station Rota (airfield) | air base | 36.6452 | -6.3495 | yes | US Navy VQ-2 based at Rota 1959 to 2005. Station at its peak size in the early 1980s. | https://en.wikipedia.org/wiki/Naval_Station_Rota_Spain ; https://ourairports.com/airports/LERT/ |
| A | Morón Air Base | air base | 37.1747 | -5.6158 | outside (about 19 km north) | Spanish Air Force F-5s used the base during the 1980s. USAF used it in caretaker status. B-52s used it in exercise CRISEX 83. | https://en.wikipedia.org/wiki/Mor%C3%B3n_Air_Base |
| A | Armilla Air Base (Granada) | air base | 37.1332 | -3.6357 | outside (about 15 km north) | Ala 78 helicopter pilot school formed there in 1980 and still there today. | https://es.wikipedia.org/wiki/Base_A%C3%A9rea_de_Armilla |
| A | Rota naval base | naval base | 36.6208 | -6.3316 | yes | Spanish Navy Fleet Headquarters is at Rota. Spanish carrier Dédalo shown at the pier in 1976. | https://en.wikipedia.org/wiki/Naval_Station_Rota_Spain |
| B | Tétouan Sania Ramel | air base | 35.5943 | -5.3200 | yes | Unconfirmed. Built as a Spanish military airfield. No source shows Moroccan military use in 1985. Now a civil airport. | https://en.wikipedia.org/wiki/Sania_Ramel_Airport |
| B | Kenitra Air Base | air base | 34.2989 | -6.5958 | outside (about 78 km south) | Handed to the Royal Moroccan Air Force in 1977. Transport base (3rd air base, C-130). Transport pilot school added in 1982. | https://en.wikipedia.org/wiki/Kenitra_Air_Base |
| B | Sidi Slimane Air Base | air base | 34.2306 | -6.0503 | outside (about 85 km south) | Unconfirmed for 1985. Handed to Morocco in 1963. Royal Moroccan Air Force Mirage F1 squadrons there now, no dates given. | https://en.wikipedia.org/wiki/Sidi_Slimane_Air_Base |
| B | Tangier naval base | naval base | 35.7767 | -5.8039 | yes | Unconfirmed. GlobalSecurity lists Tangier among Cold War bases of the Royal Moroccan Navy, with no date. Town point. | https://www.globalsecurity.org/military/world/morocco/navy.htm (search result) ; https://en.wikipedia.org/wiki/Tangier |

Civil airports with military use, excluded:
- Jerez (36.7446, -6.0601). No source shows Spanish Air Force units there in 1985.
- Málaga (36.6782, -4.5002). Civil.
- Tangier Ibn Battuta (35.7317, -5.9215) and Al Hoceima (35.1771, -3.8395). Civil.

Notes:
- Spain has 1 air base inside the box (Rota). Morón and Armilla are just north of it.
- Morocco has no confirmed air base inside the box. Kenitra and Sidi Slimane are the nearest.
- Gibraltar airport (RAF Gibraltar) is in the box but belongs to a third country. It is left out.
- No source gives a dated 1985 Moroccan naval base on this coast. Casablanca is the main base but is far outside the box.

## Strait of Sicily

Box: 35.0 to 38.6 N, 9.4 to 15.6 E. Side A is Italy. Side B is Tunisia.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | Sigonella | air base | 37.4017 | 14.9222 | yes | US Navy F-14s forced the Achille Lauro hijackers' airliner to land here on 10 October 1985. | https://en.wikipedia.org/wiki/Naval_Air_Station_Sigonella |
| A | Comiso | air base | 36.9917 | 14.6069 | yes | USAF 487th Tactical Missile Wing with cruise missiles, 1983 to 1991. | https://en.wikipedia.org/wiki/Comiso_Airport |
| A | Trapani-Birgi | air base | 37.9119 | 12.4933 | yes | 37° Stormo re-formed here on 1 October 1984 with F-104s. Civil flights also used the field. | https://en.wikipedia.org/wiki/Vincenzo_Florio_Airport_Trapani%E2%80%93Birgi ; https://aviationpress.co.uk/37-stormo-trapani/ |
| A | Pantelleria | air base | 36.8164 | 11.9686 | yes | A military airport until 2016, open to civil flights. | https://en.wikipedia.org/wiki/Pantelleria_Airport |
| A | Augusta naval base | naval base | 37.2500 | 15.2170 | yes | Unconfirmed for 1985. Seat of Comando Marittimo Sicilia and a navy arsenal today. No dated history found. Town point. | https://en.wikipedia.org/wiki/Augusta,_Sicily ; https://www.globalmilitary.net/naval_bases/augusta-naval-base/ |
| B | Bizerte Sidi Ahmed | air base | 37.2434 | 9.7864 | yes | Main Tunisian Air Force base since France left Bizerte in 1963. F-5s delivered 1984 to 1985. | https://en.wikipedia.org/wiki/Bizerte-Sidi_Ahmed_Air_Base ; https://www.globalsecurity.org/military/world/tunisia/air-force.htm (search result) |
| B | Sfax | air base | 34.7180 | 10.6910 | outside (about 31 km south) | Unconfirmed. Air force training squadron and an air academy said to be founded in 1984. Civil airport shares the field. | https://ourairports.com/airports/DTTX/ ; https://scramble.nl/planning/orbats/tunisia |
| B | Bizerte naval base | naval base | 37.2778 | 9.8639 | yes | Tunisian Navy headquarters and main base. Navy had 2,600 men in 1985. Town point. | https://en.wikipedia.org/wiki/Bizerte ; https://en.wikipedia.org/wiki/Tunisian_Navy |

Civil airports with military use, excluded:
- Catania-Fontanarossa (37.4668, 15.0664). Civil. Navy helicopters also use it.
- Palermo-Boccadifalco (38.1183, 13.3131). Joint military and civil until 2009. Mostly general aviation.
- Palermo Punta Raisi (38.1760, 13.0910) and Lampedusa (35.4979, 12.6181). Civil.
- Tunis-Carthage (36.8510, 10.2272). Civil. The El Aouina air base shares the field.
- Monastir (35.7581, 10.7547). Civil.

Notes:
- Tunisia has 1 air base inside the box. Sfax is the nearest outside it.
- Malta's airfields are in the box but Malta is a third country. They are left out.

## Strait of Otranto

Box: 39.6 to 42.0 N, 16.6 to 20.4 E. Side A is Italy. Side B is Albania.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | Gioia del Colle | air base | 40.7642 | 16.9333 | yes | 36° Stormo re-formed here as a fighter wing in 1966. No later move. F-104s, no dates. | https://en.wikipedia.org/wiki/Gioia_del_Colle_Air_Base ; https://it.wikipedia.org/wiki/36%C2%B0_Stormo |
| A | Lecce-Galatina | air base | 40.2392 | 18.1331 | yes | Air force jet pilot school. Converted to the MB-339A in 1982. Renamed 61ª Brigata Aerea in 1986. | https://en.wikipedia.org/wiki/Lecce_Galatina_Air_Base ; https://it.wikipedia.org/wiki/Aeroporto_di_Lecce-Galatina |
| A | Brindisi Casale | air base | 40.6575 | 17.9469 | yes | 13° Gruppo caccia based here 1965 to 1993. 84° Centro SAR from 1978. Civil flights also used it. | https://it.wikipedia.org/wiki/Aeroporto_di_Brindisi-Casale ; https://en.wikipedia.org/wiki/Brindisi_Airport |
| A | Taranto-Grottaglie | air base | 40.5175 | 17.4031 | yes | Navy held it under concession from 1982. Reopened in 1985. | https://it.wikipedia.org/wiki/Aeroporto_di_Taranto-Grottaglie ; https://en.wikipedia.org/wiki/Taranto-Grottaglie_Airport |
| A | Taranto naval arsenal | naval base | 40.4751 | 17.2471 | yes | Largest Italian naval arsenal. Navy directors listed without a break from 1979 to 1989. | https://it.wikipedia.org/wiki/Arsenale_militare_marittimo_di_Taranto |
| B | Kuçovë | air base | 40.7719 | 19.9019 | yes | Built 1952. In use since 1955. First MiG-15 squadron based here. Status in 1985 not stated. | https://en.wikipedia.org/wiki/Ku%C3%A7ov%C3%AB_Aerodrome |
| B | Rinas (Tirana) | air base | 41.4147 | 19.7206 | yes | Fighter Regiment 7594 based here until it was renamed in the early 1990s. Also Albania's only civil airport. | https://en.wikipedia.org/wiki/Albanian_Air_Force ; https://ourairports.com/airports/LATI/ |
| B | Gjadër | air base | 41.8952 | 19.5987 | yes | Cave-sheltered jet base. Regiment 5646 flew F-6 and F-7 from 1974 to 2000. Hobbyist source. | https://ourairports.com/airports/AL-0013/ ; https://migflug.com/air-forces/albanian-air-force/ |
| B | Farkë | air base | 41.3150 | 19.8833 | yes | Helicopter base. 18 Z-5 helicopters based there in the 1970s to early 1980s. | https://en.wikipedia.org/wiki/Albanian_Air_Force ; https://www.scramble.nl/planning/airfield-guide/albania/tirana-heliport |
| B | Vlorë | air base | 40.4761 | 19.4742 | yes | Air Force Academy with two Yak-18 training squadrons in the 1970s to early 1980s. Exact airfield link unconfirmed. | https://en.wikipedia.org/wiki/Albanian_Air_Force ; https://ourairports.com/airports/AL-0015/ |
| B | Pasha Liman | naval base | 40.3239 | 19.4192 | yes | Unconfirmed for 1985. Soviet base until 1961, then Albanian. Albanian Navy uses it today. | https://en.wikipedia.org/wiki/Pashaliman_Naval_Base |

Civil airports with military use, excluded:
- Bari Palese (41.1389, 16.7606). Civil.
- Corfu (39.6014, 19.9122). Greek, a third country.

Notes:
- Rinas was both the regiment's base and the only civil airport. It is listed as an air base because the regiment flew from it.
- Amendola Air Base is just west of the box. It is not needed because Italy has 4 bases inside.

## Aegean Sea

Box: 35.1 to 40.4 N, 22.9 to 29.9 E. Side A is Greece. Side B is Turkey.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | Elefsis | air base | 38.0681 | 23.5539 | yes | Transport and rescue squadrons of today's 112th Combat Wing date from 1947 to 1970. Their 1985 base is not stated. | https://en.wikipedia.org/wiki/Elefsina_Air_Base |
| A | Tanagra | air base | 38.3398 | 23.5650 | yes | Mirage F1CG flew from Tanagra 1975 to 2003. | https://en.wikipedia.org/wiki/Tanagra_Air_Base |
| A | Dekelia (Tatoi) | air base | 38.1094 | 23.7842 | yes | Probable. Used by the Hellenic Air Force. Called "Tatoi Air Base" in a 1991 accident. | https://en.wikipedia.org/wiki/Tatoi_Airport |
| A | Megara | air base | 37.9811 | 23.3654 | yes | Army aviation base since 1950. Still home to army helicopter squadrons. | https://ourairports.com/airports/LGMG/ ; https://www.globalmilitary.net/airbases/megara-pachi-army-aviation/ (search result) |
| A | Souda | air base | 35.5317 | 24.1497 | yes | Military airfield, with civil flights moved in from 1959. Hellenic Air Force uses it heavily. | https://en.wikipedia.org/wiki/Souda_Air_Base |
| A | Kasteli | air base | 35.1934 | 25.3281 | yes | 133 Combat Group, independent from 1978, with F-84, A-7 and F-4 until 1986. | https://en.wikipedia.org/wiki/Kasteli_Airport |
| A | Maritsa (Rhodes) | air base | 36.3844 | 28.1178 | yes | Hellenic Air Force base since the new Rhodes airport opened in 1977. | https://en.wikipedia.org/wiki/Rhodes_Air_Base |
| A | Maleme | air base | 35.5296 | 23.8331 | yes | Unconfirmed. Old WWII airfield. Only a firing range use in 1961 found. | https://ourairports.com/airports/GR-0011/ |
| A | Skyros | air base | 38.9675 | 24.4872 | yes | Unconfirmed. Opened as a civil airport in 1984. Military unit there now, no date. | https://en.wikipedia.org/wiki/Skyros_Island_National_Airport |
| A | Lemnos | air base | 39.9171 | 25.2363 | yes | Unconfirmed. Air force base on the airport grounds, no date. Civil since 1959. | https://en.wikipedia.org/wiki/Lemnos_International_Airport |
| A | Salamis | naval base | 37.9736 | 23.5333 | yes | Hellenic Navy in continuous use since 1944. Most Hellenic Navy ships are based here. | https://en.wikipedia.org/wiki/Salamis_Naval_Base |
| B | Çiğli | air base | 38.5128 | 27.0100 | yes | Unconfirmed date. Turkish Air Force 2nd Main Jet Base, advanced flying training. | https://en.wikipedia.org/wiki/%C3%87i%C4%9Fli_Air_Base ; https://en.wikipedia.org/wiki/List_of_Turkish_Air_Force_bases_and_airfields |
| B | Gaziemir | air base | 38.3191 | 27.1594 | yes | Unconfirmed date. Owned by the Turkish Air Force. HQ of Air Training Command. | https://en.wikipedia.org/wiki/Gaziemir_Air_Base |
| B | Balıkesir | air base | 39.6194 | 27.9261 | yes | 9th Main Jet Base, founded 1951. F-104G crashed near Balıkesir AB on 1 August 1985. | https://tr.wikipedia.org/wiki/9._Ana_Jet_%C3%9Cs_Komutanl%C4%B1%C4%9F%C4%B1 ; https://cdn.aviation-safety.net/wikibase/171418 |
| B | Bandırma | air base | 40.3178 | 27.9772 | yes | 6th Main Jet Base. TF-104G lost at Bandırma AB on 10 January 1985. | https://en.wikipedia.org/wiki/Band%C4%B1rma_Airport ; https://aviation-safety.net/wikibase/60684 |
| B | Akhisar | air base | 38.8089 | 27.8339 | yes | USAF F-16A of the 421st TFS, on temporary duty, destroyed on the ground at Akhisar Air Base on 21 October 1985. | https://ourairports.com/airports/LTBT/ ; https://asn.flightsafety.org/wikibase/161775 |
| B | Denizli Çardak | air base | 37.7856 | 29.7011 | yes | Unconfirmed. Public and military airport. Opened to the public in 1991. | https://en.wikipedia.org/wiki/%C3%87ardak_Airport |
| B | Bursa Yenişehir | air base | 40.2550 | 29.5625 | yes | Unconfirmed. Public and military airport. Opened to the public in 2000. | https://en.wikipedia.org/wiki/Yeni%C5%9Fehir_Airport |
| B | İzmir (Southern Sea Area Command) | naval base | 38.4244 | 27.1322 | yes | Unconfirmed date. GlobalSecurity names İzmir as seat of the navy's Southern Sea Area Command. Town point. | https://en.wikipedia.org/wiki/%C4%B0zmir ; https://www.globalsecurity.org/military/world/europe/tu-navy.htm (search result) |
| B | Foça | naval base | 38.6339 | 26.7668 | yes | Unconfirmed date. Marines base of the Southern Sea Area Command. | https://en.wikipedia.org/wiki/Fo%C3%A7a_Naval_Base |

Civil airports with military use, excluded:
- Athens Hellinikon (37.8983, 23.7294). Athens civil airport. USAF Hellenikon Air Base shared it until 1993.
- Heraklion (35.3397, 25.1803), Chios, Mytilene, Samos, Kos, Rhodes Diagoras, Karpathos, Santorini, Mykonos, Milos, Sitia, Skiathos. Civil.
- Dalaman (36.7131, 28.7925), Çanakkale, Uşak, Edremit and İzmir Adnan Menderes. Civil.

Notes:
- Aksaz naval base (Turkey) is left out. Building started in 1983 and ships only moved in from 1992.
- Turkish air bases have weak dated evidence. Balıkesir, Bandırma and Akhisar are confirmed by 1985 accident records.

## Strait of Dover

Box: 48.6 to 51.6 N, 2.5 W to 2.6 E. Side A is the United Kingdom. Side B is France.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | RAF Manston | air base | 51.3480 | 1.3500 | yes | RAF station 1958 to 1999. Joint RAF and civil from 1960. 22 Squadron rescue flight there from 1976. | https://en.wikipedia.org/wiki/RAF_Manston |
| A | RAF Odiham | air base | 51.2342 | -0.9428 | yes | Chinooks from 1981. 7 Squadron re-formed 1982. Station commander listed 1985 to 1987. | https://en.wikipedia.org/wiki/RAF_Odiham |
| A | RAF Northolt | air base | 51.5531 | -0.4183 | yes | Military only since 1954. 32 Squadron from 1969. Its servicing passed to a contractor in April 1985. | https://en.wikipedia.org/wiki/RAF_Northolt |
| A | RAF Lyneham | air base | 51.5053 | -1.9933 | yes | Hercules squadrons from 1967. Flying ended in 2011. | https://en.wikipedia.org/wiki/RAF_Lyneham |
| A | RAF Greenham Common | air base | 51.3786 | -1.2822 | yes | USAF 501st Tactical Missile Wing, 1982 to 1991. | https://en.wikipedia.org/wiki/RAF_Greenham_Common |
| A | Boscombe Down | air base | 51.1575 | -1.7469 | yes | A&AEE military test airfield from 1939. Role passed to a new agency in 1993. | https://en.wikipedia.org/wiki/MoD_Boscombe_Down |
| A | Farnborough | air base | 51.2753 | -0.7775 | yes | Royal Aircraft Establishment. MoD ran it until 2003. Joint Helicopter Support Unit from 1983. | https://en.wikipedia.org/wiki/Farnborough_Airfield |
| A | RNAS Lee-on-Solent | air base | 50.8150 | -1.2044 | yes | HMS Daedalus 1965 to 1996. 772 Squadron SAR flight independent from August 1985. | https://en.wikipedia.org/wiki/HMS_Daedalus_(shore_establishment) |
| A | RNAS Portland | air base | 50.5689 | -2.4506 | yes | Helicopter station until 1999. 829, 772, 702 and 815 squadrons there in 1985. | https://en.wikipedia.org/wiki/RNAS_Portland |
| A | AAC Middle Wallop | air base | 51.1489 | -1.5700 | yes | Army Air Corps Centre from 1957. Renamed in 2009. | https://www.wikiwand.com/en/Army_Air_Corps_Middle_Wallop |
| A | AAC Netheravon | air base | 51.2453 | -1.7589 | yes | Army Air Corps airfield 1963 to 2012. | https://en.wikipedia.org/wiki/Netheravon_Airfield |
| A | RAF Hullavington | air base | 51.5250 | -2.1333 | yes | Unconfirmed flying. RAF station until 1992 or 1993. Units listed for 1985 are RAF Regiment ground units. | https://en.wikipedia.org/wiki/RAF_Hullavington |
| A | HMNB Portsmouth | naval base | 50.8042 | -1.1025 | yes | Main Royal Navy base. Its dockyard was cut back in 1984. | https://en.wikipedia.org/wiki/HMNB_Portsmouth |
| B | Évreux-Fauville (BA 105) | air base | 49.0286 | 1.2197 | yes | French Air Force from 1967. Electronic squadron EE 51 Aubrac there 1977 to 2005. | https://en.wikipedia.org/wiki/%C3%89vreux-Fauville_Air_Base ; https://fr.wikipedia.org/wiki/Base_a%C3%A9rienne_105_%C3%89vreux-Fauville |
| B | Creil (BA 110) | air base | 49.2533 | 2.5192 | yes | 10e Escadre de chasse there until dissolved on 27 June 1985. Base closed on 1 July 1985. | https://fr.wikipedia.org/wiki/Base_a%C3%A9rienne_110_Creil |
| B | Vélizy-Villacoublay (BA 107) | air base | 48.7731 | 2.1997 | yes | Helicopter squadron 3/67 Parisis formed here in 1964, still there. | https://en.wikipedia.org/wiki/V%C3%A9lizy_%E2%80%93_Villacoublay_Air_Base ; https://fr.wikipedia.org/wiki/Base_a%C3%A9rienne_107_V%C3%A9lizy-Villacoublay |
| B | Cherbourg naval base | naval base | 49.6525 | -1.6342 | yes | French Navy base since 1813. Arsenal builds submarines. | https://en.wikipedia.org/wiki/Cherbourg_Naval_Base |

Civil airports with military use, excluded:
- Biggin Hill, Gatwick, Heathrow, Southampton, Bournemouth, Southend, Lydd. Civil.
- Cherbourg-Maupertus (49.6501, -1.4703), Le Touquet, Calais-Marck, Caen-Carpiquet, Deauville, Le Havre, Beauvais, Le Bourget, Orly, Charles de Gaulle. Civil.

Notes:
- Creil closed in the middle of 1985. Keep it only if the game date is before July 1985.
- RAF Benson (51.6144, -1.0960) is about 1.5 km north of the box. RAF Brize Norton and RNAS Yeovilton are also just outside.
- Brétigny-sur-Orge test base (48.5961, 2.3322) is about 0.4 km south of the box.

## Danish Straits

Box: 55.0 to 58.0 N, 9.5 to 13.4 E. Side A is Denmark. Side B is Sweden.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | Værløse | air base | 55.7672 | 12.3433 | yes | 722 Squadron (rescue helicopters) from 1951. 721 Squadron (transport) from 1956. Both left in 2004. | https://en.wikipedia.org/wiki/V%C3%A6rl%C3%B8se_Air_Base |
| A | Aalborg | air base | 57.0928 | 9.8492 | yes | Probable. Royal Danish Air Force station founded 1951. 723 and 726 Squadrons there until 2006. Shares the field with the civil airport. | https://en.wikipedia.org/wiki/Aalborg_Air_Base ; https://da.wikipedia.org/wiki/Flyvestation_Aalborg |
| A | Tirstrup (Aarhus) | air base | 56.3042 | 10.6192 | yes | Probable. Cold War base for Danish and allied air forces until the 1990s. Civil flights also used it. | https://en.wikipedia.org/wiki/Aarhus_Airport |
| A | Holmen (Copenhagen) | naval base | 55.6800 | 12.6035 | yes | Main base of the Royal Danish Navy from 1690 to 1993. | https://en.wikipedia.org/wiki/Holmen_Naval_Base ; https://en.wikipedia.org/wiki/Holmen,_Copenhagen (search result) |
| B | Ängelholm (F 10) | air base | 56.2961 | 12.8472 | yes | Air force base from 1945 until the air force left in 2002. Civil flights from 1960. | https://en.wikipedia.org/wiki/%C3%84ngelholm-Helsingborg_Airport |
| B | Ljungbyhed (F 5) | air base | 56.0828 | 13.2125 | yes | Air Force flying school (F 5) until 1998. | https://sv.wikipedia.org/wiki/Ljungbyheds_flygplats |
| B | Säve | air base | 57.7756 | 11.8706 | yes | Unconfirmed. Air base closed in 1969. A navy helicopter squadron stayed until 2004, arrival date not found. | https://en.wikipedia.org/wiki/S%C3%A4ve_Airport |
| B | Nya Varvet (Gothenburg) | naval base | 57.6850 | 11.8911 | yes | West coast naval base. Riksdag decided in 1984 to leave it. Naval ensign lowered for the last time on 28 January 1986. | https://sv.wikipedia.org/wiki/Nya_Varvet ; https://en.wikipedia.org/wiki/West_Coast_Naval_Command |

Civil airports with military use, excluded:
- Copenhagen Kastrup (55.6179, 12.6560), Roskilde, Odense, Sindal. Civil.
- Halmstad (56.6908, 12.8200). F 14 wing left in 1961. Civil, with some military movements.
- Malmö Sturup, Göteborg Landvetter. Civil.

Notes:
- Karup, Skrydstrup and Vandel air bases are just west of the box. They are not needed because Denmark has 3 inside.
- Gothenburg's navy was moving from Nya Varvet to Käringberget and Tångudden during 1985.

## Gulf of Finland

Box: 58.9 to 60.95 N, 22.3 to 30.4 E. Side A is Finland. Side B is the Soviet Union, including Estonia.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A | Utti | air base | 60.8964 | 26.9381 | yes | Air Force helicopters and Transport Squadron shared the base, 1961 to 1996. | https://en.wikipedia.org/wiki/Utti_Air_Base |
| A | Tampere-Pirkkala | air base | 61.4153 | 23.5878 | outside (about 52 km north) | Satakunta Air Command moved here from Pori in 1985 with Drakens. | https://en.wikipedia.org/wiki/Tampere%E2%80%93Pirkkala_Airport ; https://en.wikipedia.org/wiki/Satakunta_Air_Command |
| A | Upinniemi | naval base | 60.0292 | 24.3583 | yes | Probable. Gulf of Finland Naval Command HQ. A 1999 book marks the base's 40 years, which dates it to about 1959. | https://en.wikipedia.org/wiki/Upinniemi |
| B | Ämari | air base | 59.2622 | 24.2186 | yes | 321st Fighter-Bomber Aviation Regiment formed here in 1977 with Su-7B. Moved to Su-24 in 1987. | https://en.wikipedia.org/wiki/%C3%84mari_Air_Base |
| B | Tapa | air base | 59.2350 | 25.9517 | yes | 656th Fighter Aviation Regiment (air defence). MiG-23M from 1978. Its jets chased Mathias Rust in 1987. | https://en.wikipedia.org/wiki/Tapa_Airfield |
| B | Haapsalu | air base | 58.9117 | 23.4883 | yes | 425th Fighter Aviation Regiment (air defence), 1970 to 1992. | https://en.wikipedia.org/wiki/Tokhaapsalu |
| B | Levashovo | air base | 60.0867 | 30.1933 | yes | 138th Independent Mixed Aviation Regiment from 1981, under the Leningrad Military District 1980 to 1988. | https://en.wikipedia.org/wiki/Levashovo_(air_base) |
| B | Gorelovo | air base | 59.7682 | 30.0629 | yes | 419th Aircraft Repair Plant from 1969. Used mainly by military transport aircraft until 1991. | https://en.wikipedia.org/wiki/Gorelovo_(air_base) |
| B | Siversky | air base | 59.3567 | 30.0367 | yes | Probable. MiG-27M regiment there by 1980 (CIA source). | https://en.wikipedia.org/wiki/Siversky_(air_base) |
| B | Pribylovo | air base | 60.4592 | 28.7450 | yes | Unconfirmed. Helicopter regiment there now, no dates. | https://en.wikipedia.org/wiki/Pribylovo_(air_base) |
| B | Veshchevo | air base | 60.6733 | 29.1667 | yes | Unconfirmed. Naval Su-17 regiment there in the early 1990s. | https://en.wikipedia.org/wiki/Veshchevo |
| B | Gromovo | air base | 60.7133 | 30.1117 | yes | Unconfirmed. Interceptor base, no dates. | https://ourairports.com/airports/RU-2249/ ; https://en.wikipedia.org/wiki/Gromovo |
| B | Pushkin | air base | 59.6850 | 30.3383 | yes | Unconfirmed. Mi-8 regiment, no date. Listed among Soviet air defence installations. | https://en.wikipedia.org/wiki/Pushkin_Airport |
| B | Kunda (Rutja) | air base | 59.5367 | 26.3117 | yes | Unconfirmed. Reserve airfield of the 656th Regiment. | https://en.wikipedia.org/wiki/Kunda_(air_base) |
| B | Sumsk | air base | 59.3050 | 29.0967 | yes | Unconfirmed. Jet airfield on a 1974 chart. Now abandoned. | https://en.wikipedia.org/wiki/Sumsk_(air_base) |
| B | Kronstadt | naval base | 59.9908 | 29.7747 | yes | Probable. Baltic Fleet base from the late 1930s. No 1980s statement found. | https://en.wikipedia.org/wiki/Kronstadt_Naval_Base |
| B | Tallinn | naval base | 59.4372 | 24.7453 | yes | Probable. CIA reports list a Tallinn naval base, shipyard and small-craft base. Town point. | https://en.wikipedia.org/wiki/Tallinn ; https://cia.gov/readingroom/node/861835 (search result) |
| B | Paldiski | naval base | 59.3500 | 24.0500 | yes | Soviet nuclear submarine training centre from 1962. Reactors shut down in 1989. Town point. | https://en.wikipedia.org/wiki/Paldiski |

Civil airports with military use, excluded:
- Helsinki-Vantaa (60.3172, 24.9633) and Helsinki-Malmi. Civil.
- Tallinn Ülemiste (59.4133, 24.8325) and Leningrad Pulkovo (59.8003, 30.2625). Civil.

Notes:
- Finland has 1 air base inside the box. Tampere-Pirkkala is the nearest fighter base outside it.
- Lasnamäe, Kotly, Kasimovo and Jägala are in the box but no evidence of 1985 use was found. They are left out.

## Florida Straits

Box: 22.6 to 26.3 N, 83.4 to 79.5 W. Side A is the United States. Side B is Cuba.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A, United States | NAS Key West (Boca Chica Field, KNQX) | air base | 24.5758 | -81.6889 | yes | Fighter Squadron 45 based there in the 1980s. Air Force radar watch ran until 1988. | https://en.wikipedia.org/wiki/Naval_Air_Station_Key_West |
| A, United States | Homestead AFB (KHST) | air base | 25.4883 | -80.3836 | yes | 31st Tactical Fighter Wing (F-4D to F-16) and Air Force Reserve 482nd TFW in 1985. Florida Air Guard F-106 alert detachment. | https://en.wikipedia.org/wiki/Homestead_Air_Reserve_Base |
| A, United States | NAS Key West, Truman Annex and Trumbo Point waterfront | naval base | 24.5560 | -81.8070 | yes | Home port of Patrol Hydrofoil Missile Squadron Two (Pegasus class) through the 1980s. | https://en.wikipedia.org/wiki/Truman_Annex ; https://en.wikipedia.org/wiki/Naval_Air_Station_Key_West |
| B, Cuba | San Antonio de los Baños (MUSA) | air base | 22.8717 | -82.5094 | yes | A defecting Cuban general said in 1987 that two MiG-23 squadrons were based there. | https://en.wikipedia.org/wiki/San_Antonio_de_los_Baños_Airfield ; https://www.latinamericanstudies.org/cuba/delpino-defector.pdf |
| B, Cuba | Playa Baracoa (MUPB) | air base | 23.0328 | -82.5794 | yes | Probable. A 1990 order of battle puts the 22nd Fighter Regiment there (MiG-21bis, MiG-23MF). No dated 1985 source found. | https://ourairports.com/airports/MUPB/ ; https://www.oocities.org/urrib2000/Mil-Hoy1-e.html |
| B, Cuba | Ciudad Libertad (old Campo Columbia, MULB) | air base | 23.0939 | -82.4381 | yes | Unconfirmed. A 1990 order of battle puts the 26th Helicopter Regiment (Mi-8, Mi-2) there. | https://ourairports.com/airports/MULB/ ; https://www.oocities.org/urrib2000/Mil-Hoy1-e.html |
| B, Cuba | Mariel | naval base | 22.9936 | -82.7539 | yes | Unconfirmed for 1985. Wikipedia names a former submarine base on the west side of the bay. A CIA paper places the Cuban naval academy at Mariel. Town point. | https://en.wikipedia.org/wiki/Mariel,_Cuba |
| B, Cuba | Cabañas | naval base | 22.9777 | -82.9224 | yes | Unconfirmed for 1985. Wikipedia calls it "an important base of the Cuban Navy". Town point. | https://en.wikipedia.org/wiki/Cabañas,_Cuba |

Notes:
- Civil airports with military use, excluded: Key West International, Miami International, Opa-locka (Coast Guard Air Station Miami), José Martí Havana (Cuban 25th Transport Regiment).
- A 1990 order of battle also lists a 24th Tactical Support Regiment (MiG-23BN) at Güines, Cuba. No position for that airfield was found, so it is left out.
- Cuba's main naval base in 1985 is not settled. Mariel and Cabañas are both inside the box. Havana harbour also had a naval presence.

## Panama Canal

Box: 7.8 to 11.3 N, 80.3 to 75.2 W. Side A is Panama, with US bases in the former Canal Zone. Side B is Colombia.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A, held by the US | Howard AFB (MPHO) | air base | 8.9150 | -79.5994 | yes | US Air Force base 1942 to 1999. 24th Composite Wing and 61st Military Airlift Group (from December 1984). | https://en.wikipedia.org/wiki/Howard_Air_Force_Base |
| A, held by Panama | Río Hato (MPSM) | air base | 8.3758 | -80.1278 | yes | Auxiliary military landing field under Howard AFB until 1990. Panama Defense Forces garrison there when US Rangers seized it in 1989. | https://en.wikipedia.org/wiki/Scarlett_Martínez_International_Airport |
| A, held by Panama | Albrook airfield | air base | 8.9759 | -79.5555 | yes | Unconfirmed. Airstrip passed to Panama on 1 October 1979. The US kept Albrook Air Force Station, a headquarters with no flying. No source shows who flew from the strip in 1985. | https://en.wikipedia.org/wiki/Albrook_Air_Force_Station |
| A, held by the US | Rodman Naval Station | naval base | 8.9522 | -79.5731 | yes | US Navy harbour until 1999. | https://en.wikipedia.org/wiki/List_of_former_United_States_military_installations_in_Panama |
| A, held by Panama | Coco Solo | naval base | 9.3725 | -79.8811 | yes | Unconfirmed for 1985. A CIA paper says Panama's naval arm moved its Atlantic headquarters to Coco Solo. The paper is undated. | https://en.wikipedia.org/wiki/List_of_former_United_States_military_installations_in_Panama ; https://en.wikipedia.org/wiki/Coco_Solo |
| B, Colombia | Barranquilla, Comando Aéreo de Combate No. 3 (Malambo, SKBQ) | air base | 10.8896 | -74.7808 | outside, about 45 km east | Air force unit created in Malambo in 1977. Shares the runway of Ernesto Cortissoz civil airport. | https://ourairports.com/airports/SKBQ/ ; https://www.fac.mil.co/es/noticias/air-combat-command-no3-held-its-thirtyseventh-anniversary-colombian-caribbean |
| B, Colombia | ARC Bolívar naval base, Cartagena (BN-1) | naval base | 10.4117 | -75.5486 | yes | Probable. Colombian Navy's main Caribbean base. No dated 1985 source found. Position from GlobalSecurity, longitude sign corrected to west. | https://en.wikipedia.org/wiki/Colombian_Navy ; https://www.globalsecurity.org/military/world/colombia/navy-bases.htm |

Notes:
- Civil airports with military use, excluded: Tocumen International (Panamanian air arm), Paitilla, Enrique Adolfo Jiménez (old France Field, US use ended 1949), Rafael Núñez Cartagena.
- Colombia has no military air base inside the box. Barranquilla is the only one found nearby, and it shares a civil airport.
- Fort Kobbe (US Army) and Fort Sherman had no separate air base. Galeta Island was a US Navy radio station, not a naval base.
- Colombia also had naval stations at Turbo and Coveñas. No sourced positions or 1985 evidence were found.

## San Andrés

Box: 11.4 to 14.8 N, 84.1 to 79.9 W. Side A is Nicaragua. Side B is Colombia.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A, Nicaragua | Puerto Cabezas (MNPC) | air base | 14.0472 | -83.3867 | yes | Probable. US imagery titled "Airfield Expansion, Puerto Cabezas" (January 1982). CIA lists a military airfield there. Wikipedia lists it as military and public. It also had civil flights. | https://ourairports.com/airports/MNPC/ ; https://irp.fas.org/imint/centam.htm ; https://en.wikipedia.org/wiki/Puerto_Cabezas_Airport |
| A, Nicaragua | Puerto Cabezas | naval base | 14.0281 | -83.3808 | yes | Sandinista Navy founded 1980. Puerto Cabezas was its principal Caribbean base. Town point. | https://en.wikipedia.org/wiki/Nicaraguan_Navy ; https://en.wikipedia.org/wiki/Puerto_Cabezas |
| A, Nicaragua | El Bluff, near Bluefields | naval base | 11.9933 | -83.6847 | yes | Secondary naval site. US imagery titled "Arms Transfer Activity, El Bluff" (early 1980s, undated). Position is the lighthouse. | https://en.wikipedia.org/wiki/Nicaraguan_Navy ; https://en.wikipedia.org/wiki/El_Bluff |
| B, Colombia | ARC San Andrés naval base (BN-4) | naval base | 12.5478 | -81.7189 | yes | Unconfirmed for 1985. Listed as a principal Colombian naval base. A Marine Infantry detachment has been on the island since before 1933. Position is the island centre, not the base. | https://en.wikipedia.org/wiki/Colombian_Navy ; https://en.wikipedia.org/wiki/San_Andrés_(island) |

Notes:
- Civil airports with military use, excluded: Bluefields (US imagery "Airfield Construction, Bluefields", January 1982), Gustavo Rojas Pinilla San Andrés (Colombian Air Force Grupo Aéreo del Caribe, about 43 years old in 2024, so formed about 1981), El Embrujo Providencia.
- Colombia has no military air base in or near the box. Mainland Colombian bases are over 400 km away.
- No Nicaraguan air base was found within 100 km outside the box.

## Beagle Channel

Box: 55.5 to 54.5 S, 68.9 to 66.2 W. Side A is Argentina. Side B is Chile.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A, Argentina | Base Aeronaval Ushuaia (old Ushuaia airport, now Aeroclub, SAWO) | air base | -54.8228 | -68.3042 | yes | Navy-run naval air base, organised 1970. Used in the 1982 war. Also Ushuaia's main airport until 1995. | https://es.wikipedia.org/wiki/Base_Aeronaval_Ushuaia ; https://en.wikipedia.org/wiki/Ushuaia_Aeroclub |
| A, Argentina | Base Aeronaval Río Grande (SAWE) | air base | -53.7777 | -67.7494 | outside, about 80 km north | Navy base since 1949. Super Étendard, A-4 and Dagger base in 1982. Shares the runway with Río Grande civil airport. | https://es.wikipedia.org/wiki/Base_Aeronaval_Río_Grande ; https://ourairports.com/airports/SAWE/ |
| A, Argentina | Base Naval Ushuaia (Almirante Berisso) | naval base | -54.8028 | -68.2972 | yes | Founded 13 December 1950, in use since. | https://en.wikipedia.org/wiki/Ushuaia_Naval_Base |
| B, Chile | Guardiamarina Zañartu airfield, Puerto Williams (SCGZ) | air base | -54.9311 | -67.6264 | yes | Unconfirmed. Opened 1957. Sources disagree on who runs it: Chilean Navy, Chilean Air Force or the civil aviation authority. | https://ourairports.com/airports/SCGZ/ ; https://en.wikipedia.org/wiki/Puerto_Williams ; https://es.wikipedia.org/wiki/Aeródromo_Guardiamarina_Zañartu |
| B, Chile | Puerto Williams naval base (Distrito Naval Beagle) | naval base | -54.9330 | -67.6170 | yes | Chilean Navy settlement founded 1953. One of the Navy's principal bases. Town point. | https://en.wikipedia.org/wiki/Puerto_Williams ; https://revistamarina.cl/revistas/1978/6/editorial.pdf |

Notes:
- Civil airports with military use, excluded: none besides the two shared airfields above.
- Ushuaia – Malvinas Argentinas airport opened in 1995, so it is not a 1985 site.
- Chile has no other air base within 100 km. Punta Arenas is about 210 km away.

## Falkland Islands

Box: 55.1 to 50.7 S, 69.7 to 57.3 W. Side A is Argentina. Side B is the United Kingdom.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A, Argentina | Río Gallegos, X Brigada Aérea (SAWG) | air base | -51.6088 | -69.3089 | yes | X Brigada Aérea formed March 1984 with Grupo 10 de Caza (Mirage IIICJ). Disbanded November 1986. Shares the runway with Río Gallegos civil airport. | https://es.wikipedia.org/wiki/Base_Aérea_Militar_Río_Gallegos ; https://ourairports.com/airports/SAWG/ |
| A, Argentina | Base Aeronaval Río Grande (SAWE) | air base | -53.7777 | -67.7494 | yes | Navy base since 1949. Super Étendard base in 1982. Shares the runway with Río Grande civil airport. | https://es.wikipedia.org/wiki/Base_Aeronaval_Río_Grande ; https://ourairports.com/airports/SAWE/ |
| A, Argentina | Base Aeronaval Ushuaia (SAWO) | air base | -54.8228 | -68.3042 | yes | Navy-run naval air base, organised 1970. Also Ushuaia's main airport until 1995. | https://es.wikipedia.org/wiki/Base_Aeronaval_Ushuaia ; https://en.wikipedia.org/wiki/Ushuaia_Aeroclub |
| A, Argentina | Base Naval Ushuaia | naval base | -54.8028 | -68.2972 | yes | Founded 1950, in use since. Argentina's only naval base inside the box. | https://en.wikipedia.org/wiki/Ushuaia_Naval_Base |
| B, United Kingdom | RAF Mount Pleasant (EGYP) | air base | -51.8228 | -58.4472 | yes | Opened 12 May 1985. Fully working 1 May 1986. | https://en.wikipedia.org/wiki/RAF_Mount_Pleasant |
| B, United Kingdom | RAF Stanley (Port Stanley airport, SFAL) | air base | -51.6856 | -57.7775 | yes | RAF base from 1982 to April 1986. Phantoms of No. 23 Squadron, No. 1453 Flight Harriers, No. 1312 Flight Hercules. | https://en.wikipedia.org/wiki/Port_Stanley_Airport |
| B, United Kingdom | Mare Harbour (East Cove) | naval base | -51.8992 | -58.4559 | yes | Built in 1985 to support building Mount Pleasant. Royal Navy port since. | https://en.wikipedia.org/wiki/Mare_Harbour ; https://www.gov.uk/government/groups/qhm-east-cove-port |

Notes:
- Civil airports with military use, excluded: none. RAF Stanley was a military airfield in 1985. It went back to civil use in April 1986.
- Before Mare Harbour opened, Royal Navy ships used Stanley Harbour. Mare Harbour may not have been finished for all of 1985.
- Río Gallegos and Río Grande are military bases that share a runway with a civil airport. Drop them if shared airfields should count as civil.
- Puerto San Julián and other Patagonian bases are more than 100 km outside the box.

## Gulf of Tonkin

Box: 17.0 to 22.0 N, 105.5 to 110.7 E. Side A is Vietnam. Side B is China.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Vietnam | Kép Air Base | air base | 21.3897 | 106.2525 | yes | Yes. Infobox: in use 1965 to present. Fighter regiments 927 and 940 based there now. | https://en.wikipedia.org/wiki/Kep_Air_Base |
| A Vietnam | Gia Lâm Air Base | air base | 21.0410 | 105.8860 | yes | Yes. VPAF main base in the Hanoi area after 1954. Civil routes ended in 1978. Under sole air force authority now (918th Air Transport). | https://en.wikipedia.org/wiki/Gia_Lam_Airport |
| A Vietnam | Phúc Yên Air Base (north side of Noi Bai) | air base | 21.2211 | 105.8072 | yes | Yes. In use 1964 to 2018. 921st Fighter Regiment (MiG-21) was based there. | https://en.wikipedia.org/wiki/Phúc_Yên_Air_Base |
| A Vietnam | Kiến An airfield, Haiphong | air base | 20.8033 | 106.6047 | yes | Unconfirmed. Article stops at 1972. | https://en.wikipedia.org/wiki/Kien_An_Airport |
| A Vietnam | Cát Bi airfield, Haiphong | air base | 20.8192 | 106.7247 | yes | Unconfirmed. VPAF used it in the war. No later military date. | https://en.wikipedia.org/wiki/Cat_Bi_International_Airport |
| A Vietnam | Vinh airfield | air base | 18.7376 | 105.6710 | yes | Unconfirmed. No source on its 1985 role. | https://ourairports.com/airports/VVVH/ |
| A Vietnam | Vietnam People's Navy Region 1 HQ, Haiphong | naval base | 20.8651 | 106.6838 | yes | Likely. Navy command HQ and Region 1 HQ are in Haiphong. Regions named in 1978. Town point. | https://en.wikipedia.org/wiki/Vietnam_People%27s_Navy (position: https://en.wikipedia.org/wiki/Haiphong) |
| B China | Suixi Air Base | air base | 21.3958 | 110.2000 | yes | Likely. Seen on 1971 CORONA imagery. Got Su-27s in 1996. | https://www.globalsecurity.org/military/world/china/suixi.htm (position: https://ourairports.com/airports/CN-0080/) |
| B China | Lingshui naval air base, Hainan | air base | 18.4963 | 109.9881 | yes | Likely. PLA Navy air station. CIA report "Ling-Shui Airfield, Hai-Nan Tao" exists. 2001 EP-3 landing. | https://en.wikipedia.org/wiki/Lingshui_Air_Base |
| B China | Sanya Air Base, Hainan | air base | 18.2877 | 109.4637 | yes | Unconfirmed. Military air base today. GlobalSecurity lists a PLA Navy air base at Sanya, undated. | https://en.wikipedia.org/wiki/Sanya_Air_Base |
| B China | Foluo Northeast Air Base, Hainan | air base | 18.6922 | 109.1610 | yes | Unconfirmed. GlobalSecurity lists a PLA Navy air base at Foluo, undated. | https://ourairports.com/airports/CN-0057/ |
| B China | Jialaishi Air Base, Hainan | air base | 19.6972 | 109.7260 | yes | Unconfirmed. GlobalSecurity lists a PLA Navy air base at Jialaishi, undated (imagery 2001). | https://www.globalsecurity.org/military/world/china/jialaishi.htm (position: https://ourairports.com/airports/CN-0069/) |
| B China | Ledong naval air base, Hainan | air base | 18.4939 | 108.8320 | yes | Unconfirmed. OurAirports lists it as closed. | https://ourairports.com/airports/CN-0376/ |
| B China | Zhanjiang Naval Base (South Sea Fleet HQ) | naval base | 21.1667 | 110.4000 | yes | Yes. Built from 1960. Fleet HQ and home port of major surface ships. Minute precision. | https://www.globalsecurity.org/military/world/china/zhanjiang.htm |
| B China | Yulin Naval Base, Sanya | naval base | 18.2167 | 109.5167 | yes | Likely. Original base for conventional submarines. CIA report "Yu-Lin Naval Base, Hainan Island" exists. Minute precision. | https://www.globalsecurity.org/military/world/china/yulin.htm |

Civil airports with military use, excluded:
- Haikou Dayingshan (20.0189, 110.3470). City airport in 1985. GlobalSecurity also lists a PLA Navy air base at Haikou. https://ourairports.com/airports/CN-0064/
- Zhanjiang Xintang airport (21.2175, 110.3578). Civil airport from 1952. https://en.wikipedia.org/wiki/Zhanjiang_Airport
- Noi Bai International Airport. Civil airport opened in 1978 next to Phúc Yên Air Base, which is listed above.

Notes:
- Beihai Fucheng did not exist in 1985. Building started in April 1985 and it opened in 1987. https://en.wikipedia.org/wiki/Beihai_Fucheng_Airport
- Thọ Xuân air base (19.9017, 105.4678) is about 3 km west of the box. VPAF base built in 1968. https://en.wikipedia.org/wiki/Tho_Xuan_Airport
- No Chinese source found that dates any Hainan or Leizhou air base to 1985. The Chinese side's air bases all need a better source.

## Strait of Malacca

Box: 0.3 to 3.6 N, 100.0 to 104.7 E. Side A is Malaysia and Singapore. Side B is Indonesia.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Singapore | Tengah Air Base | air base | 1.3875 | 103.7083 | yes | Yes. RSAF from 1973. RAAF left in 1983. | https://en.wikipedia.org/wiki/Tengah_Air_Base |
| A Singapore | Paya Lebar Air Base | air base | 1.3603 | 103.9094 | yes | Yes. RSAF took it in 1980 when civil flights moved to Changi. | https://en.wikipedia.org/wiki/Paya_Lebar_Air_Base |
| A Singapore | Sembawang Air Base | air base | 1.4253 | 103.8128 | yes | Yes. RSAF from 1971. Helicopter base from 1983. | https://en.wikipedia.org/wiki/Sembawang_Air_Base |
| A Singapore | Changi Air Base (West) | air base | 1.3763 | 103.9832 | yes | Yes. RSAF from 1971. Western part kept for the RSAF in 1975. 121 Squadron from 1973. | https://en.wikipedia.org/wiki/Changi_Air_Base_(West) |
| A Malaysia | RMAF Kuala Lumpur (Sungai Besi) | air base | 3.1114 | 101.7028 | yes | Yes. Military only from 1965 to 2018. RMAF Museum opened there in 1982. Article flagged as poorly sourced. | https://en.wikipedia.org/wiki/RMAF_Kuala_Lumpur_Air_Base |
| A Singapore | Pulau Sudong military airstrip | air base | 1.2053 | 103.7190 | yes | Unconfirmed. | https://ourairports.com/airports/SG-0002/ |
| A Singapore | Murai airfield | air base | 1.3920 | 103.6995 | yes | Unconfirmed. | https://ourairports.com/airports/SG-0005/ |
| A Singapore | Brani Naval Base | naval base | 1.2567 | 103.8330 | yes | Yes. Opened January 1974. Closed in 2000. | https://en.wikipedia.org/wiki/Brani_Naval_Base |
| A Malaysia | Woodlands Naval Base (KD Malaya), Singapore | naval base | 1.4363 | 103.7867 | yes | Yes. Malaysian navy base until 1997. Navy HQ left for Lumut in September 1984. Town point (Woodlands). | https://en.wikipedia.org/wiki/Woodlands_Naval_Base (position: https://en.wikipedia.org/wiki/Woodlands,_Singapore) |
| A Malaysia | Lumut Naval Base | naval base | 4.2283 | 100.6117 | outside | Yes. Malaysian navy HQ from September 1984. About 70 km north of the box. | https://en.wikipedia.org/wiki/Woodlands_Naval_Base (position: https://en.wikipedia.org/wiki/Lumut_Naval_Base) |
| B Indonesia | Pekanbaru air base (now Roesmin Nurjadin), shared with Pekanbaru airport | air base | 0.4594 | 101.4444 | yes | Unconfirmed. Air force used it in 1958. Type A air force base now. No 1980s date. | https://en.wikipedia.org/wiki/Roesmin_Nurjadin_Air_Force_Base |
| B Indonesia | Tanjungpinang navy base (now Lantamal IV) | naval base | 0.9188 | 104.4554 | yes | Likely. Navy base since the Riau maritime command era, before Lantamal IV. Town point. | https://jurnal-archipelago.barenlitbang.kepriprov.go.id/index.php/JA/article/download/23/22 (position: https://en.wikipedia.org/wiki/Tanjungpinang) |

Civil airports with military use, excluded:
- Subang airport (3.1306, 101.5490). RMAF Subang was set up there in 1985 for airlift and maritime patrol. The airport's main role was civil. https://en.wikipedia.org/wiki/RMAF_Subang_Air_Base
- Seletar (1.4190, 103.8658). Civil airport from 1971. RSAF training began there in 1968. https://en.wikipedia.org/wiki/Seletar_Airport
- Tanjungpinang Kijang airport (0.9225, 104.5322). Air force base in 1958 and today. No 1985 source. https://en.wikipedia.org/wiki/Raja_Haji_Fisabilillah_International_Airport

Notes:
- Indonesia has only 1 air base in the box, and it is unconfirmed. No Indonesian air base was found within 100 km outside the box. Medan Polonia is about 150 km west.
- RMAF Kuantan (3.7697, 103.2094) is about 20 km north of the box. RMAF base from 1968. https://en.wikipedia.org/wiki/RMAF_Kuantan_Air_Base
- The Pekanbaru base was called Simpang Tiga before its present name.

## Sulu and Celebes Seas

Box: 3.6 to 7.6 N, 117.5 to 122.6 E. Side A is the Philippines. Side B is Malaysia (Sabah).

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Philippines | Edwin Andrews Air Base, Zamboanga | air base | 6.9225 | 122.0597 | yes | Yes. Air base set up in the airport in 1956. Philippine Air Force base, shares the runway with Zamboanga airport. | https://en.wikipedia.org/wiki/Edwin_Andrews_Air_Base |
| A Philippines | Naval Station Romulo Espaldon, Calarian, Zamboanga | naval base | 6.9179 | 122.0412 | yes | Unconfirmed. Navy HQ for western Mindanao today. Position is the next-door army camp (Camp Navarro). | https://en.wikipedia.org/wiki/Camp_General_Basilio_Navarro |
| B Malaysia | KD Sri Tawau | naval base | 4.2583 | 117.8944 | yes | Yes. Navy base set up in 1963. Town point. | https://www.theborneopost.com/2013/09/26/rmn-retiree-recalls-establishment-of-kd-sri-tawau-50-years-ago/ (position: https://en.wikipedia.org/wiki/Tawau) |

Civil airports with military use, excluded:
- Zamboanga airport (6.9224, 122.0600). Civil airport; the air force part is listed above as Edwin Andrews. https://ourairports.com/airports/RPMZ/
- Jolo (6.0537, 121.0110) and Sanga-Sanga, Tawi-Tawi (5.0482, 119.7433). Civil. Military use not found. https://ourairports.com/airports/RPMJ/ and https://ourairports.com/airports/RPMN/
- Sandakan (5.9009, 118.0590), Tawau (4.3134, 118.1215) and Lahad Datu (5.0324, 118.3238). Civil. No RMAF base found.

Notes:
- The Philippines has only 1 air base in the box. No other military air base was found within 100 km.
- Malaysia has no air base in the box. The nearest RMAF base is Labuan, opened in 1968, about 250 km west of the box. That is too far to list. https://en.wikipedia.org/wiki/RMAF_Labuan_Air_Base
- Sandakan is the Malaysian navy's Region 2 HQ today. No 1985 source was found for a base there.

## Korea Strait

Box: 32.9 to 35.75 N, 127.85 to 131.2 E. Side A is South Korea. Side B is Japan.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A South Korea | Gimhae Air Base (shares Gimhae airport) | air base | 35.1794 | 128.9383 | yes | Likely. Air force runway 18L/36R is military only. Civil airport opened 1976 on a shared site. No date for the air force unit. | https://en.wikipedia.org/wiki/Gimhae_International_Airport |
| A South Korea | Sacheon Air Base | air base | 35.0885 | 128.0704 | yes | Yes. Air force base from the Korean War. 3rd Flying Training Wing. Small civil terminal from 1977. | https://en.wikipedia.org/wiki/Sacheon_Airport |
| A South Korea | Jinhae Air Base | air base | 35.1402 | 128.6962 | yes | Unconfirmed. | https://ourairports.com/airports/RKPE/ |
| A South Korea | Jinhae Naval Base | naval base | 35.1333 | 128.6333 | yes | Yes. Principal ROK Navy base. Navy Operations Command left for Busan only in 2007. Minute precision. | https://www.globalsecurity.org/military/world/rok/jinhae.htm |
| B Japan | Tsuiki Air Base | air base | 33.6850 | 131.0403 | yes | Yes. JASDF 8th Air Wing. F-4EJ from 1977; F-1 from 1981. | https://en.wikipedia.org/wiki/Tsuiki_Air_Field |
| B Japan | Ashiya Air Base | air base | 33.8814 | 130.6517 | yes | Yes. JASDF base from 1961. 13th Flying Training Wing from 1962. | https://ja.wikipedia.org/wiki/芦屋基地 |
| B Japan | Ōmura Air Base | air base | 32.9299 | 129.9325 | yes | Yes. JMSDF 122nd Air Squadron formed there in 1981. | https://ja.wikipedia.org/wiki/大村航空基地 |
| B Japan | Ozuki Air Base | air base | 34.0469 | 131.0522 | yes | Yes. JMSDF from 1964. Training Air Group from 1965. Rescue flight from 1980. | https://ja.wikipedia.org/wiki/小月航空基地 |
| B Japan | Metabaru airfield (JGSDF) | air base | 33.3253 | 130.4136 | yes | Likely. Army camp opened in 1954 on a former army flying school. No date for flying units. | https://ja.wikipedia.org/wiki/目達原駐屯地 |
| B Japan | Sasebo naval base (JMSDF Sasebo District) | naval base | 33.1621 | 129.7124 | yes | Yes. District force set up in 1953. Hospital opened 1980; destroyer pier finished 1986. | https://en.wikipedia.org/wiki/JMSDF_Sasebo_Naval_Base |

Civil airports with military use, excluded:
- Fukuoka (33.5859, 130.4510), Kitakyushu (33.8459, 131.0350), Nagasaki (32.9169, 129.9140), Tsushima (34.2849, 129.3310), Iki (33.7490, 129.7850) and Ulsan (35.5935, 129.3520). Civil. https://ourairports.com/airports/RJFF/

Notes:
- Pohang naval air base (35.9878, 129.4203) is about 26 km north of the box. It had no civil flights until 1986. It is not listed in the table because South Korea has 2 air bases inside. https://en.wikipedia.org/wiki/Pohang_Gyeongju_Airport
- Saga airport did not exist in 1985.

## Northern Limit Line

Box: 36.9 to 38.9 N, 124.3 to 127.2 E. Side A is North Korea. Side B is South Korea.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A North Korea | Taetan air base | air base | 38.1311 | 125.2332 | yes | Likely. A 1972 CIA report (search snippet only) names Taetan as a jet field under construction near the DMZ. Wikipedia lists the 4th Air Regiment there, undated. | https://en.wikipedia.org/wiki/Korean_People%27s_Army_Air_Force (position: https://ourairports.com/airports/KP-0005/) |
| A North Korea | Hwangju air base | air base | 38.6535 | 125.7889 | yes | Unconfirmed. Wikipedia lists the 50th Air Regiment (MiG-21) and 3rd Air Division HQ, undated. | https://en.wikipedia.org/wiki/Korean_People%27s_Army_Air_Force (position: https://ourairports.com/airports/KP-0020/) |
| A North Korea | Kwail air base | air base | 38.4255 | 125.0191 | yes | Unconfirmed. Wikipedia lists the 11th and 33rd Air Regiments, undated. | https://en.wikipedia.org/wiki/Korean_People%27s_Army_Air_Force (position: https://ourairports.com/airports/KP-0039/) |
| A North Korea | Nuchon-ni air base | air base | 38.2379 | 126.1203 | yes | Unconfirmed. Wikipedia lists the 32nd Air Regiment, undated. | https://en.wikipedia.org/wiki/Korean_People%27s_Army_Air_Force (position: https://ourairports.com/airports/KP-0075/) |
| A North Korea | Koksan air base | air base | 38.6902 | 126.6060 | yes | Unconfirmed. Wikipedia airport list: military, 24 MiG-21, undated. | https://en.wikipedia.org/wiki/List_of_airports_in_North_Korea (position: https://ourairports.com/airports/KP-0015/) |
| A North Korea | Onchon underground fighter base | air base | 38.8860 | 125.2804 | yes | Unconfirmed. Wikipedia places a MiG-29 regiment at Onchon in 1993. | https://ourairports.com/airports/KP-0076/ |
| A North Korea | Ongjin airfield | air base | 37.9323 | 125.4197 | yes | Unconfirmed. Grass airfield. Korean War field K-17. | https://en.wikipedia.org/wiki/List_of_airports_in_North_Korea (position: https://ourairports.com/airports/KP-0050/) |
| A North Korea | Haeju airfield | air base | 38.0074 | 125.7773 | yes | Unconfirmed. Grass airfield. | https://ourairports.com/airports/KP-0002/ |
| A North Korea | Haeju Naval Base | naval base | 38.0333 | 125.7167 | yes | Likely. Naval base and repair yard described from 1970 data. Nearest port to the line. Town point. | https://www.globalsecurity.org/military/world/dprk/haeju.htm (position: https://en.wikipedia.org/wiki/Haeju) |
| A North Korea | Nampo (West Sea Fleet HQ) | naval base | 38.7356 | 125.4089 | yes | Likely. West Sea Fleet HQ at Nampo (DIA source, undated). Town point. | https://en.wikipedia.org/wiki/Korean_People%27s_Navy (position: https://en.wikipedia.org/wiki/Nampo) |
| B South Korea | Osan Air Base | air base | 37.0906 | 127.0297 | yes | Yes. USAF 51st Wing from 1971. Building work through the 1980s. | https://en.wikipedia.org/wiki/Osan_Air_Base |
| B South Korea | Suwon Air Base | air base | 37.2386 | 127.0069 | yes | Yes. ROKAF 10th Fighter Wing. USAF A-10s there 1981 to 1989. | https://en.wikipedia.org/wiki/Suwon_Air_Base |
| B South Korea | Seoul Air Base (Seongnam) | air base | 37.4458 | 127.1139 | yes | Yes. Military airfield opened 1971. ROKAF 15th Special Missions Wing. | https://en.wikipedia.org/wiki/Seoul_Air_Base |
| B South Korea | Desiderio Army Airfield, Camp Humphreys | air base | 36.9607 | 127.0336 | yes | Likely. US Army airfield (former K-6). No 1980s date in the article. | https://en.wikipedia.org/wiki/Camp_Humphreys |
| B South Korea | Incheon naval station | naval base | 37.4833 | 126.6333 | yes | Likely. One of seven small ROK naval stations. Second Fleet covers the west sea from 1986. Town point. | https://www.globalsecurity.org/military/world/rok/navy-fac.htm (position: https://en.wikipedia.org/wiki/Incheon) |

Civil airports with military use, excluded:
- Gimpo (37.5581, 126.7906). Seoul's international airport from 1958. https://en.wikipedia.org/wiki/Gimpo_International_Airport
- Incheon International Airport did not exist in 1985. It opened in 2001.

Notes:
- All North Korean air base sources are undated or from the 1990s and later. The DMZ bases may have been reinforced only in 1990 and 1991. Wikipedia says North Korea activated four forward air bases near the DMZ then, without naming them.
- OurAirports also lists highway strips in the box: Koksan 2, Ihyon-ni, Sangwon 2 and Sohung. They are left out.
- Onchon Air Base proper (38.9094, 125.2326) is just north of the box.

## Taiwan Strait

Box: 22.3 to 26.4 N, 117.6 to 122.0 E. Side A is China. Side B is Taiwan.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A China | Fuzhou Yixu air base | air base | 26.0039 | 119.3128 | yes | Yes. PLA field from 1949. Military and civil from 1974 to 1997, military only after. 49th Division (J-6) was based there. | https://en.wikipedia.org/wiki/Fuzhou_Yixu_Airport (position: https://ourairports.com/airports/CN-0149/) |
| A China | Longtian Air Base | air base | 25.5728 | 119.4600 | yes | Likely. Fighter base on 1969 imagery. Air defence missiles there in 2000. | https://www.globalsecurity.org/military/world/china/longtian.htm (position: https://ourairports.com/airports/CN-0158/) |
| A China | Huian Air Base | air base | 25.0261 | 118.8070 | yes | Likely. Formerly based J-6 fighters (zh Wikipedia list). Imagery 2001. | https://www.globalsecurity.org/military/world/china/huian.htm (position: https://ourairports.com/airports/CN-0152/) |
| A China | Zhangzhou air base | air base | 24.5615 | 117.6564 | yes | Likely. Named as a military airfield with air defence missiles in 2000. | https://www.globalsecurity.org/military/world/china/longtian.htm (position: https://ourairports.com/airports/CN-0183/) |
| A China | Jinjiang air base, Quanzhou | air base | 24.7989 | 118.5894 | yes | Unconfirmed. Dual use now. Civil flights began only in 1996. | https://en.wikipedia.org/wiki/Quanzhou_Jinjiang_International_Airport |
| A China | Zhangpu Air Base | air base | 24.0452 | 117.8497 | yes | Unconfirmed. | https://ourairports.com/airports/CN-0374/ |
| A China | Xiamen Naval Base | naval base | 24.4500 | 118.0667 | yes | Likely. Listed in a 1996 port assessment. Minute precision. | https://www.globalsecurity.org/military/world/china/xiamen.htm |
| B Taiwan | Ching Chuan Kang Air Base | air base | 24.2600 | 120.6200 | yes | Yes. ROCAF 3rd Wing flew F-104s there until the early 1990s. US left in 1979. | https://en.wikipedia.org/wiki/Ching_Chuan_Kang_Air_Base |
| B Taiwan | Tainan Air Base | air base | 22.9503 | 120.2056 | yes | Likely. ROCAF 1st Wing. Shares the site with Tainan airport. No date for the wing. | https://en.wikipedia.org/wiki/Tainan_Airport |
| B Taiwan | Pingtung Air Base (south) | air base | 22.6722 | 120.4617 | yes | Yes. ROCAF from 1946 to now. 6th Wing. | https://en.wikipedia.org/wiki/Pingtung_Airport |
| B Taiwan | Gangshan Air Base (Air Force Academy) | air base | 22.7825 | 120.2630 | yes | Likely. ROCAF flight training base. No date in the source. | https://en.wikipedia.org/wiki/Republic_of_China_Air_Force (position: https://ourairports.com/airports/RCAY/) |
| B Taiwan | Chiayi Air Base | air base | 23.4631 | 120.3906 | yes | Likely. ROCAF base. Civil flights share it from 1976. | https://en.wikipedia.org/wiki/Chiayi_Airport |
| B Taiwan | Hsinchu Air Base | air base | 24.8181 | 120.9392 | yes | Yes. ROCAF from 1946 to now. | https://en.wikipedia.org/wiki/Hsinchu_Air_Base |
| B Taiwan | Taoyuan Air Base | air base | 25.0500 | 121.2330 | yes | Yes. ROCAF until 2007, closed in 2013. Wing flew F-104s, later F-5s. | https://en.wikipedia.org/wiki/Taoyuan_Air_Base |
| B Taiwan | Chiashan Air Base, Hualien | air base | 24.0231 | 121.6178 | yes | Yes. Opened 1962 for military and civil use. The civil airport is a small area of the air base. | https://en.wikipedia.org/wiki/Hualien_Airport |
| B Taiwan | Chihhang Air Base, Taitung | air base | 22.7928 | 121.1819 | yes | Unconfirmed. ROCAF base with underground hangars. No date. | https://en.wikipedia.org/wiki/Chihhang_Air_Base |
| B Taiwan | Magong Air Base, Penghu | air base | 23.5667 | 119.6300 | yes | Yes. Opened 1957 for jets and military transport. ROCAF owns the site. | https://en.wikipedia.org/wiki/Penghu_Airport |
| B Taiwan | Shang-yi airfield, Kinmen | air base | 24.4278 | 118.3592 | yes | Yes. ROCAF after 1958. Civil flights began only in 1987. | https://en.wikipedia.org/wiki/Kinmen_Airport |
| B Taiwan | Zuoying naval airfield | air base | 22.7044 | 120.2800 | yes | Likely. Navy airfield inside Zuoying naval base. Runway reported in the late 1990s. | https://www.globalsecurity.org/military/world/taiwan/tsoying.htm |
| B Taiwan | Guiren Army Airfield | air base | 22.9814 | 120.2844 | yes | Unconfirmed. | https://ourairports.com/airports/RCXY/ |
| B Taiwan | Zuoying Naval Base | naval base | 22.7044 | 120.2800 | yes | Yes. Taiwan's largest naval base. Military harbour since 1943. | https://en.wikipedia.org/wiki/Zuoying_Naval_Base |

Civil airports with military use, excluded:
- Xiamen Gaoqi (24.5442, 118.1278). Reopened as a civil airport in 1983. https://en.wikipedia.org/wiki/Xiamen_Gaoqi_International_Airport
- Taipei Songshan (25.0672, 121.5528). Civil, with an ROCAF command. https://ourairports.com/airports/RCSS/
- Taoyuan (Chiang Kai-shek) International (25.0777, 121.2330). Civil. https://ourairports.com/airports/RCTP/
- Taitung Fengnian (22.7549, 121.1018) and Kaohsiung (22.5771, 120.3500). Civil. https://ourairports.com/airports/RCFN/

Notes:
- The two Matsu airports did not exist in 1985. Beigan opened in 1994.
- Shuimen air base (26.9416, 120.0774) is about 60 km north of the box. Not needed, as China has more than 2 inside.
- Fuzhou Changle airport opened in 1997.

## La Pérouse Strait

Box: 42.6 to 47.4 N, 140.8 to 148.3 E. Side A is Japan. Side B is the Soviet Union.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Japan | Chitose Air Base | air base | 42.7944 | 141.6664 | yes | Likely. JASDF's main northern base. US left in 1975. No 1980s date in the article. | https://en.wikipedia.org/wiki/Chitose_Air_Base |
| A Japan | Okadama airfield (JGSDF Camp Okadama) | air base | 43.1175 | 141.3814 | yes | Yes. Owned by Defence, run by the army. Northern Army Aviation Group HQ. Its flying unit existed until 1994. | https://ja.wikipedia.org/wiki/丘珠駐屯地 |
| A Japan | Tokachi airfield (JGSDF Camp Obihiro) | air base | 42.8903 | 143.1583 | yes | Yes. Army flying squadron from 1962. Civil flights left in 1981. | https://ja.wikipedia.org/wiki/帯広駐屯地 |
| A Japan | Asahikawa airfield (JGSDF Camp Asahikawa) | air base | 43.7947 | 142.3658 | yes | Yes. 2nd Squadron from 1962. Placed under the 2nd Division in 1994. | https://ja.wikipedia.org/wiki/旭川駐屯地 |
| A Japan | Camp Bihoro airfield (JGSDF) | air base | 43.8262 | 144.1671 | yes | Unconfirmed. | https://ourairports.com/airports/JP-1045/ |
| A Japan | Camp Nayoro airfield (JGSDF) | air base | 44.3846 | 142.4425 | yes | Unconfirmed. | https://ourairports.com/airports/JP-0039/ |
| A Japan | Kenebetsu airfield | air base | 43.4248 | 144.7415 | yes | Unconfirmed as a flying base. Air force owned, army run spare runway from 1965. No aircraft based there. | https://ja.wikipedia.org/wiki/計根別飛行場 |
| A Japan | Yoichi Defence Unit (JMSDF) | naval base | 43.2000 | 140.7830 | outside | Yes. Set up in July 1971 around a torpedo boat unit. Commanders listed through the 1980s. About 1 km west of the box. Town point. | https://ja.wikipedia.org/wiki/余市防備隊 (position: https://en.wikipedia.org/wiki/Yoichi,_Hokkaido) |
| B Soviet Union | Sokol Air Base (Dolinsk-Sokol) | air base | 47.2617 | 142.7683 | yes | Yes. Its Su-15 shot down KAL 007 in 1983. 777th Fighter Regiment. MiG-31s arrived in the 1980s. | https://en.wikipedia.org/wiki/Dolinsk-Sokol |
| B Soviet Union | Burevestnik Air Base, Iturup | air base | 44.9200 | 147.6217 | yes | Yes. 41st Fighter Regiment flew MiG-23MLs there 1983 to 1990. | https://en.wikipedia.org/wiki/Burevestnik_(air_base) |
| B Soviet Union | Korsakov (Novaya) air base | air base | 46.7092 | 142.8694 | yes | Likely. Naval aviation reserve field, first listed by US intelligence in 1964. Abandoned after the Cold War. | https://en.wikipedia.org/wiki/Korsakov_(air_base) |
| B Soviet Union | Korsakov naval facility | naval base | 46.6330 | 142.7670 | yes | Unconfirmed. A CIA study "Soviet naval bases and shipyards, Pacific Ocean Fleet" covers Korsakov (title only). Town point. | https://en.wikipedia.org/wiki/Korsakov_(town) |

Civil airports with military use, excluded:
- Yuzhno-Sakhalinsk Khomutovo (46.8869, 142.7219). Built as a military field in 1945. Main role in 1985 was civil. https://en.wikipedia.org/wiki/Yuzhno-Sakhalinsk_Airport
- Wakkanai (45.4042, 141.8010), Memanbetsu, Kushiro, Asahikawa civil, Monbetsu, Rishiri, Nakashibetsu and Obihiro civil. Civil. https://ourairports.com/airports/RJCW/
- Mendeleyevo, Kunashir (43.9611, 145.6850). Civil. https://ourairports.com/airports/UHSM/

Notes:
- New Chitose opened in 1988, so it is not a 1985 site.
- The nearest major JMSDF base is Ōminato (41.2328, 141.1322), about 150 km south of the box. Yoichi is used instead.
- No source found that names a 1985 Soviet warship base inside the box. The Sakhalin ships may have been based at Korsakov, but this is not confirmed.

## Spratly Islands

Box: 8.3 to 12.5 N, 108.7 to 119.0 E. Side A is Vietnam. Side B is the Philippines.

| Side | Site | Kind | Lat | Lon | In box | 1985 evidence | Source |
|---|---|---|---|---|---|---|---|
| A Vietnam | Cam Ranh Air Base | air base | 11.9981 | 109.2194 | yes | Yes. Soviet naval aviation from 1979. Tu-95 and Tu-142 from 1982; MiG-23s from late 1984. | https://en.wikipedia.org/wiki/Cam_Ranh_Base |
| A Vietnam | Phan Rang (Thành Sơn) Air Base | air base | 11.6336 | 108.9519 | yes | Yes. VPAF base since April 1975. | https://en.wikipedia.org/wiki/Phan_Rang_Air_Base |
| A Vietnam | Nha Trang Air Base | air base | 12.2275 | 109.1928 | yes | Yes. VPAF used it from 1975 until 2009. | https://en.wikipedia.org/wiki/Nha_Trang_Air_Base |
| A Vietnam | Spratly Island (Trường Sa) airstrip | air base | 8.6447 | 111.9200 | yes | Yes. Held by Vietnam from April 1975. Runway built 1976 to 1977. | https://en.wikipedia.org/wiki/Spratly_Island |
| A Vietnam | Cam Ranh naval base | naval base | 11.9981 | 109.2194 | yes | Yes. Soviet lease from 1979. About 20 ships and 6 submarines a day. Position is the air base point from the same article. | https://en.wikipedia.org/wiki/Cam_Ranh_Base |
| B Philippines | Antonio Bautista Air Base, Puerto Princesa | air base | 9.7442 | 118.7589 | yes | Yes. Built 1975. Philippine Air Force, in use 1975 to now. | https://en.wikipedia.org/wiki/Antonio_Bautista_Air_Base |
| B Philippines | Rancudo airfield, Pag-asa (Thitu) Island | air base | 11.0522 | 114.2833 | yes | Likely. Unpaved strip built in 1978. Run by the Philippine Air Force. | https://en.wikipedia.org/wiki/Thitu_Island |
| B Philippines | Naval Station Apolinario Jalandoon, Puerto Princesa | naval base | 9.7400 | 118.7440 | yes | Yes. Western navy support command activated in August 1977. Town point. | https://palawandailynews.com/press-release/navforwest-celebrates-43rd-founding-anniversary/ (position: https://en.wikipedia.org/wiki/Puerto_Princesa) |

Civil airports with military use, excluded:
- Puerto Princesa airport (9.7420, 118.7591). Civil airport on the same runway as Antonio Bautista Air Base. https://ourairports.com/airports/RPVP/

Notes:
- China held no Spratly feature in 1985. Fiery Cross, Subi and Mischief Reef strips came later.
- Taiwan's Itu Aba strip and Malaysia's Swallow Reef strip are not on either side and did not exist in 1985.
- Vietnam also used Cam Ranh as its navy's Region 4 base. Its HQ is at Cam Ranh Bay military port.
