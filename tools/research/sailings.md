# Merchant ship sailings through 25 sea areas

Each place has two figures: one from 1975 to 1990 and one from 2015 to 2026. Each figure says what it counts and where it comes from. "Not found" means a proper search found no sourced count.

## Lanes left without a figure

The Gulf of Tonkin, Shatt al-Arab, Northern Limit Line and Beagle Channel lanes have no row in tools/sailings.csv. Their only counts were calls at Hai Phong, Umm Qasr, Khorramshahr and Abadan, Incheon and Ushuaia. All but Abadan are in tools/ports.csv, so their ships already sail to them there. A lane row as well would count each ship twice. Abadan's 16 calls a year are left out.

## How to read the recent figures

Most recent figures come from IMF PortWatch. PortWatch counts ships by their AIS signals (the radio position reports ships send). It counts only five types of trading ship: container ships, dry bulk carriers, general cargo ships, ro-ro ships and tankers. It leaves out ferries, cruise ships, fishing boats and warships. Its chokepoint figures are transits per day in both directions. Its port figures are port calls by those same five ship types.

The 2023 averages below come from the PortWatch daily data for 1 January to 31 December 2023. The averages were worked out from that data, not copied from a PortWatch page. 2023 is used because the Red Sea attacks cut Suez and Bab el-Mandeb traffic by about half from 2024.

## Strait of Hormuz

- **1980s:** 168 to 196 tankers a month in 1986. Tankers only. Source: Cordesman and Wagner, *The Lessons of Modern War*, vol. II, ch. 9, CSIS, 1990.
- **Recent:** 92.3 trading ships a day in 2023, of which 55.5 were tankers. Both directions. Source: IMF PortWatch. The Congressional Research Service gives about 130 a day when all commercial traffic is counted.

## Strait of Gibraltar

- **1980s:** 5.8 ships an hour on average, from a sample of 472 ships seen from a Spanish research ship over several days. All ships seen, both directions. Survey reported in 1980. Source: James W. Mavor Jr., "Ship traffic through Gibraltar Strait", *Journal of Navigation* 33(3), Royal Institute of Navigation, 1980.
- **Recent:** 146.4 trading ships a day in 2023, of which 50.2 were tankers. Both directions. Source: IMF PortWatch.

## Strait of Sicily

- **1980s:** Not found. Searched Journal of Navigation surveys, Italian sources ("Canale di Sicilia" with "navi all'anno" and "ogni giorno"), REMPEC and IMO material.
- **Recent:** 257.6 ships a day in 2015. This is the number of ships seen moving each day in a box from 35N to 37N and 13.3E to 15.5E, which covers Malta and the south coast of Sicily. The authors report about 85,000 daily counts from 5 February to 31 December 2015 (330 days). Each ship with a unique MMSI (its radio identity number) moving faster than 4.9 knots counts once a day. The figure covers all AIS ship types, so it includes Malta–Sicily ferries, fishing boats, yachts and ships calling at Malta. Treat it as an upper bound for merchant through traffic. Source: Saliba et al., Journal of Marine Science and Engineering 9(7) 762, 2021. The same research group says about 90% of east–west Mediterranean traffic uses the channel north of Gozo. A 2014 REMPEC (MEDESS-4MS) AIS route model covers the area but gives maps only, no counts. IMF PortWatch does not cover this strait.

URLs:
- https://www.mdpi.com/2077-1312/9/7/762/htm
- https://www.um.edu.mt/newspoint/news/2021/07/covid-shipping-volumes-malta
- https://www.rempec.org/en/knowledge-centre/online-catalogue/ais-technical-report-april-2014-medess-4ms

## Strait of Otranto

- **1980s:** Not found. Searched Italian, Croatian and English sources, ADRIREP (the Adriatic ship reporting system) and EUSAIR material.
- **Recent:** 55 ships a day, the midpoint of an estimate of 50 to 60 a day in 2013. The figure covers ships on the main route along the Adriatic, which runs from the Otranto strait to the north Adriatic ports. The authors start from about 22,000 arrivals a year at the main north Adriatic ports in international trade (Rijeka, Koper, Trieste, Venice, Monfalcone, Ravenna and Ancona). They assume 30–40% of these are voyages between Adriatic ports. They count the rest both ways. They say the result matches visual counts and a 2009 survey. The Croatian Ministry's VTS (vessel traffic service) counts about half as many ships crossing 42N, the northern end of the lane. The figure leaves out ferries to Albania and Greece and traffic to south Adriatic ports such as Bari, Brindisi, Durrës and Bar. Source: Pomorski fakultet u Rijeci (Rijeka maritime faculty) for the Croatian Ministry of Maritime Affairs, "South Adriatic" study v3.1, 2014, section 5.2.2.

URLs:
- https://mmpi.gov.hr/UserDocsImages/arhiva/MMPI%20-%20South%20Adriatic%20v.3.1%2022-12_14.pdf

## Aegean Sea

No count exists for the Aegean as a whole. The Turkish Straits carry the through-traffic between the Aegean and the Black Sea.

- **1980s:** About 24,000 ships and tankers a year through the Istanbul Strait (Bosporus) in 1985. Source: "Boğazlardaki büyük tehlike", *Türkiye Gazetesi*, 8 August 2020. This is a newspaper figure with no method given.
- **Recent:**
  - 44,892 ships through the Çanakkale Strait (Dardanelles) in 2023. All ships that passed, both directions. Source: Turkish Ministry of Transport and Infrastructure, via Statista, 2024.
  - 96.7 trading ships a day through the Bosporus in 2023, of which 24.3 were tankers. Source: IMF PortWatch.

## Strait of Dover

- **1980s:** About 300 through ships a day, plus nearly 200 crossing ships a day, in a three-day survey in June 1977. Source: written answer on marine traffic in the English Channel, *Hansard*, UK Parliament, 2 August 1978.
- **Recent:**
  - 174.7 trading ships a day in 2023, of which 64.2 were tankers. Both directions. Source: IMF PortWatch.
  - About 1,300 trading ships a week in 2023, half of them cargo ships. Includes ships carrying passengers. Source: Office for National Statistics, *Ship crossings through global maritime passages: January 2022 to April 2024*, 2024.

## Danish Straits (Great Belt and Øresund)

- **1980s:** Not found.
- **Recent:**
  - Great Belt (East Bridge line): 19,302 ship crossings in 2020 (20,320 in 2019). All ships with AIS, both directions. Of the 2020 total, 7,444 were cargo ships and 5,570 were "other" ships such as tugs and fishing boats. Source: HELCOM, "AIS passage line crossings by ship type" dataset, 2006 to 2020.
  - Øresund (Drogden line): 28,377 ship crossings in 2020. Same count and source.
  - Øresund: 45.3 trading ships a day in 2023, of which 11.6 were tankers. Source: IMF PortWatch.
  - Skagen (Skaw line, the entrance to the Kattegat): 41,403 ship crossings in 2020. Same count and source as the Great Belt.

## Bab el-Mandeb

- **1980s:** 1,800 to 2,000 ships a month in the Red Sea in 1984. This is the US estimate of Red Sea traffic at the time of the 1984 mining, not a count at the strait. Source: Richard A. Mobley, "Revisiting the 1984 naval mining of the Red Sea", *Studies in Intelligence* 66(2), CIA, 2022.
- **Recent:** 74.0 trading ships a day in 2023, of which 26.1 were tankers. Both directions. In 2025 the figure was 33.5 a day. Source: IMF PortWatch.

## Gulf of Suez and Strait of Tiran

- **1980s (Suez Canal):** 19,791 ships in 1985, an average of 54.2 a day. All transits. Source: Suez Canal Authority, *Yearly Report 2015*, historical table. The figure is as quoted from that report; the PDF blocks automated download and was not read directly.
- **1980s (Tiran and Aqaba):** Not found. Aqaba cargo peaked at 20 million tons in 1988, but no ship count was found.
- **Recent (Suez Canal):**
  - 23,851 ships in 2022. All transits. Source: Suez Canal Authority, reported by Xinhua in *The Star*, 26 January 2023.
  - 73.7 trading ships a day in 2023, of which 25.5 were tankers. In 2025 the figure was 38.5 a day. Source: IMF PortWatch.
- **Recent (Tiran):** All traffic through Tiran goes to Aqaba or Eilat. In 2023 Aqaba had 1,102 port calls and Eilat had 106. Trading ships only. Each call means one passage in and one passage out of Tiran. Source: IMF PortWatch port data.

## Shatt al-Arab

- **1980s:** No count of normal sailings was found. In October 1980, 63 ships were trapped in the Shatt al-Arab by the fighting. Source: "Iraqi frogmen rescue stranded Peruvian sailors", UPI, 22 October 1980.
- **Recent:** Port calls in 2023 by trading ships: Khorramshahr 113, Abadan 16. Umm Qasr, on the Khor Abdullah west of the Shatt, had 2,500. Source: IMF PortWatch port data. Basra city port (Al Basrah) shows no calls.

## Palk Strait

- **1980s:** Not found. Searched Indian port statistics and Tuticorin port history for vessel calls in 1980–1990.
- **Recent:** 7.9 ship movements a day in 2019-20. Tuticorin (V.O. Chidambaranar) port had 1,447 ship calls in financial year 2019-20, up from 1,370 in 2018-19. Every call means one arrival and one departure through the Gulf of Mannar. That gives 2,894 movements in 366 days. Ships to the west of India leave round Cape Comorin and do not use the lane to Colombo. How much of the 7.9 to put on the lane is a design choice. No count of ships passing through the Gulf of Mannar was found. Through traffic round Sri Lanka passes south of Dondra Head, outside the lane. Source: V.O. Chidambaranar Port annual results 2019-20, reported by Maritime Gateway and ETV Bharat, April 2020.

URLs:
- https://www.maritimegateway.com/v-o-chidambaranar-port-handled-36-08-million-tonnes-cargo-8-04-lakh-teus-financial-year-2019-2020/
- https://etvbharat.com/english/state/tamil-nadu/major-port-in-south-tn-posts-best-operating-ratio-among-ports-for-the-fiscal/na20200406173231638

The Tuticorin figure has no row in tools/sailings.csv: Thoothukudi is in tools/ports.csv, so its ships already sail there.

## Gulf of Tonkin

- **1980s:** Not found. CIA counts of ship arrivals in North Vietnam exist only for the 1960s.
- **Recent:** 8,182 port calls at Hai Phong in 2023. Trading ships only. Source: IMF PortWatch port data.

## Strait of Malacca

- **1980s:** About 140 ships a day, given in a 1978 law review article. Source: *Malaya Law Review* 20, 1978, p. 287 (National University of Singapore). The article was seen only as quoted in search results.
- **Recent:**
  - 220.1 trading ships a day in 2023, of which 83.8 were tankers. Both directions. Source: IMF PortWatch.
  - About 440 commercial ships a day in the first week of February 2026. Includes ships that PortWatch leaves out, such as "other liquids" carriers. Source: Michelle Brouhard, "From Hormuz to Malacca: the next chokepoint risk", Kpler, 2026.

## Sulu and Celebes Seas

- **1980s:** Not found.
- **Recent:**
  - About 14,000 ships a year through the Sibutu Passage, between the Sulu and Celebes Seas. Source: ReCAAP ISC, guidance on abduction of crew in the Sulu-Celebes Seas, 26 July 2019, reported by MarineLink.
  - 10.9 trading ships a day through the Balabac Strait, between the Sulu Sea and the South China Sea, in 2023. Source: IMF PortWatch.

## Florida Straits

- **1980s:** Not found. Searched Cold War sea lane sources (CIA reading room, US Naval Institute Proceedings, DTIC) and USCG material. None gave a count.
- **Recent:** 26.2 ships a day in 2019, both directions. NOAA publishes a yearly grid of AIS transit counts, where each 100 m cell records every vessel track that crosses it. Summing the cells along a north–south line at 80.9W, between Marathon in the Keys and Cuba, gives totals for the year:
  - 10,951 for the whole line.
  - 9,573 between 23.3N and 24.6N. This band leaves out the inshore Hawk Channel band, which carries local boats. 9,573 over 365 days is the 26.2 in the CSV.
  - The two lanes appear as peaks at 23.9–24.0N (eastbound in the Gulf Stream) and 24.4–24.5N (westbound near the reef).
  - The grid has no split by ship type, so the figure includes cruise ships, tugs and some fishing and pleasure craft.
  - The same line in 2023 gives 13,290.
  
  The method is a derivation from the raster file, not a published figure. Source: NOAA Office for Coastal Management, AIS Vessel Transit Counts 2019. For comparison, IMF PortWatch counts 42.7 trading ships a day through the Yucatan Channel in 2019. Many of those ships sail to Panama and the Caribbean, not through the Florida Straits.

URLs:
- https://www.fisheries.noaa.gov/inport/item/60419
- https://ocmgeodatastor1.blob.core.windows.net/marinecadastre/ais/aistransit/ais-transit-count-2019.tif
- https://portwatch.imf.org/

## Panama Canal

- **1980s:** 11,654 ocean-going transits in fiscal year 1985 (October 1984 to September 1985), an average of 31.9 a day. 11,515 of them were commercial. Source: Panama Canal Commission, *Annual Report, Fiscal Year 1985*, 1985.
- **Recent:** 30.2 trading ships a day in 2023, of which 12.4 were tankers. 2023 had drought limits on the canal; 2022 had 33.4 a day. Source: IMF PortWatch.

## San Andrés

- **1980s:** Not found.
- **Recent:** 220 port calls at San Andrés in 2023. Trading ships only. Source: IMF PortWatch port data.

## Beagle Channel

- **1980s:** Not found.
- **Recent:**
  - 504 cruise ship calls at Ushuaia in the 2022–23 season. Source: Dirección Provincial de Puertos de Tierra del Fuego, reported in *Forbes Argentina*, 2023.
  - 36 port calls at Ushuaia by trading ships in 2023. Source: IMF PortWatch port data.

## Falkland Islands

Lane 0 (Strait of Magellan eastern approach):
- **1980s:** 3.0 ships a day in 1983. The source gives 1,088 ships through the Strait of Magellan in 1983, against 321 in 1972. Source: Michael A. Morris, The Strait of Magellan (Martinus Nijhoff, 1989), as quoted in a review in Revista de Marina 1990, no. 6. The review does not say which ship types are counted.
- **Recent:** 3.6 ships a day in 2019. This counts trading ships (container, dry bulk, general cargo, ro-ro and tanker) crossing IMF PortWatch's Magellan Strait gate at the First Narrows, both directions. The figure for 2022 is 4.0. A wider count from Chilean pilotage records gives 1,867 transits in 2022 (5.1 a day). That count includes fishing boats, cruise ships and navy ships (Inchcape Shipping Services, Magellan Strait webinar, December 2023). Most strait traffic runs between the east and west coasts of South America (59% of transits), so it follows the Argentine coast north. Some ships head east to the Atlantic or south to Antarctica instead.

Lane 1 (Stanley to the Strait of Magellan):
- **1980s:** Not found.
- **Recent:** Not found. Searched Falkland Islands Maritime Authority harbour booklets, UNCTAD port call data (the Falklands are not listed) and Punta Arenas sources. Stanley sees about 108 cruise calls a season (2018/19), but no merchant count or split by route was found.

URLs:
- https://web.archive.org/web/20240527140413/https://revistamarina.cl/revistas/1990/6/ccn.pdf
- https://portwatch.imf.org/
- https://iss-shipping.com/wp-content/uploads/2023/12/Magellan-Strait-Overview-Webinar-14-Dec-2023.pdf

## Gulf of Finland

- **1980s:** Not found.
- **Recent:** 34,182 ship crossings of the line at the mouth of the gulf in 2020 (37,917 in 2019). All ships with AIS, both directions. Of the 2020 total, 12,238 were cargo ships and 9,860 were "other" ships such as tugs and fishing boats. Source: HELCOM, "AIS passage line crossings by ship type" dataset, 2006 to 2020.

## Korea Strait

- **1980s:** Not found for 1975 to 1990. The nearest is 1996: 75,293 voyages by 7,387 ships of all types, including 9,597 tanker voyages. Source: Japanese government compilation of Lloyd's data, presented to NOWPAP in 1997, cited by Linda Paul, "A vessel traffic system analysis for the Korea/Tsushima Strait", Nautilus Institute, 1997.
- **Recent:** 234.1 trading ships a day in 2023, of which 60.8 were tankers. Both directions. Source: IMF PortWatch.

## Northern Limit Line

- **1980s:** Not found.
- **Recent:** 8,501 port calls at Incheon in 2023, of which 2,080 were by tankers. Trading ships only. Source: IMF PortWatch port data.

## Taiwan Strait

- **1980s:** Not found.
- **Recent:**
  - 239.9 trading ships a day in 2023, of which 53.4 were tankers. Both directions. Source: IMF PortWatch.
  - About 1,200 trading ships a week in 2023. Source: Office for National Statistics, 2024.

## La Pérouse Strait

- **1980s:** Not found. Searched English, Japanese and Russian sources for Soviet merchant transits. A 1986 report cites Western military sources giving about 300 Soviet Pacific Fleet passages a year, but those are warships, not merchant ships.
- **Recent:** 12.1 ships a day in 2009, both directions. An AIS station on the strait counted 277 ships crossing in June 2009 and 462 in July 2009, which gives 739 over 61 days. The count covers AIS-equipped ships of all types. Ocean-going ships over 300 GT and Japanese domestic ships over 500 GT must carry AIS. No newer count was found. IMF PortWatch does not cover this strait. Source: Sawano, Hamada and Arola, "Analysis of vessel traffic and safety assessment of the Soya Strait", WIT Transactions on the Built Environment 117, 2011.

URLs:
- https://www.witpress.com/elibrary/wit-transactions-on-the-built-environment/117/22440
- http://www.witpress.com/Secure/elibrary/papers/SAFE11/SAFE11032FU1.pdf

## Spratly Islands

Lane 0 (main route west of the Spratlys):
- **1980s:** Nearest is 98.7 ships a day in 1993. The study counts 36,027 transits in 1993 (17,444 one way and 18,583 the other), or "99 interregional transits daily by the Spratlys". It builds voyages from 2.2 million port calls. It counts merchant ships over 1,000 DWT on voyages between regions. It excludes ferries, passenger liners, fishing boats, warships and empty delivery voyages. It does not split the west route from the smaller route near Palawan, but says most ships pass to the west. Source: John H. Noer with David Gregory, Chokepoints: Maritime Economic Concerns in Southeast Asia, NDU Press / CNA, 1996, appendix A, table 18.
- **Recent:** Not found. Searched AIS studies of the South China Sea, Shanghai Maritime University reports (links now dead), CSIS and Kpler. A rough cross-check, not a sourced count: PortWatch counts 170 trading ships a day through Malacca in 2019. In 1993 Noer found 87% as many interregional ships passing the Spratlys as through Malacca. Applying that ratio gives about 148 a day. PortWatch counts all transits, not just voyages between regions, so this overstates.

Lane 1 (Palawan Passage / Balabac route):
- **1980s:** Not found separately. The 1993 total above includes this route.
- **Recent:** 12.3 ships a day in 2019. This counts trading ships crossing IMF PortWatch's Balabac Strait gate, both directions. The figure is 11.8 for 2022 and 9.3 for 2025. The Balabac Strait is the south-west entry to the Palawan Passage, so its count stands in for the lane. Ships entering the Palawan Passage from the open South China Sea are not counted. Using Balabac as the stand-in is a design choice.

URLs:
- https://web.archive.org/web/20240705182003/https://apps.dtic.mil/sti/pdfs/ADA319445.pdf
- https://portwatch.imf.org/
- https://services9.arcgis.com/weJ1QsnbMYJlCHdG/arcgis/rest/services/Daily_Chokepoints_Data/FeatureServer/0

Lane 0 takes the 1993 total less the Palawan route's 12.3 a day, which has its own lane.

## Sources

- IMF PortWatch: https://portwatch.imf.org
- PortWatch daily chokepoint data: https://services9.arcgis.com/weJ1QsnbMYJlCHdG/arcgis/rest/services/Daily_Chokepoints_Data/FeatureServer/0
- PortWatch daily port data: https://services9.arcgis.com/weJ1QsnbMYJlCHdG/arcgis/rest/services/Daily_Ports_Data/FeatureServer/0
- Mavor, "Ship traffic through Gibraltar Strait", 1980: https://www.cambridge.org/core/journals/journal-of-navigation/article/abs/ship-traffic-through-gibraltar-strait/6394B298DB4777AADC4BC5A2BBF73A9E
- Hansard, marine traffic in the English Channel, 1978: https://api.parliament.uk/historic-hansard/written-answers/1978/aug/02/marine-traffic-english-channel
- ONS, ship crossings through global maritime passages, 2024: https://www.ons.gov.uk/businessindustryandtrade/internationaltrade/bulletins/shipcrossingsthroughglobalmaritimepassages/january2022toapril2024
- HELCOM AIS passage line crossings: https://metadata.helcom.fi/geonetwork/srv/api/records/4987669b-262e-46ef-8800-3ccfb3b93313
- Mobley, 1984 mining of the Red Sea, 2022: https://www.cia.gov/resources/csi/static/RedSeaMiningMystery1984.pdf
- Suez Canal Authority, Yearly Report 2015: https://www.suezcanal.gov.eg/English/Downloads/Documents/2015.pdf
- Suez Canal 2022 total: https://www.thestar.com.my/news/world/2023/01/26/egypt039s-suez-canal-hits-record-high-revenue-of-8-bln-usd-in-2022
- Aqaba cargo in the 1980s: https://www.encyclopedia.com/places/asia/jordanian-political-geography/aqaba
- UPI, ships stranded in the Shatt al-Arab, 1980: https://www.upi.com/Archives/1980/10/22/Iraqi-Frogmen-rescue-stranded-Peruvian-sailors/3352341035200/
- Panama Canal Commission, Annual Report FY1985: https://www.govinfo.gov/content/pkg/GOVPUB-Y3_P19_2-4522a3e84bd14355ed890ecf412b5278/pdf/GOVPUB-Y3_P19_2-4522a3e84bd14355ed890ecf412b5278.pdf
- Malaya Law Review, 1978: https://law.nus.edu.sg/sjls/wp-content/uploads/sites/14/2024/07/829-1978-20-mal-dec-287.pdf
- Kpler, from Hormuz to Malacca: https://www.kpler.com/blog/from-hormuz-to-malacca-the-next-chokepoint-risk
- MarineLink, ReCAAP guidance on the Sulu-Celebes Seas, 2019: https://marinelink.com/news/new-guidance-abduction-sulucelebes-seas-468898
- Türkiye Gazetesi, "Boğazlardaki büyük tehlike", 2020: https://www.turkiyegazetesi.com.tr/ekonomi/723525.aspx
- Statista, ships through the Çanakkale Strait: https://statista.com/statistics/1489049/monthly-number-of-vessels-passed-canakkale-straits
- Forbes Argentina, cruise season 2022–23: https://www.forbesargentina.com/lifestyle/casi-580-mil-turistas-viajaron-argentina-durante-temporada-cruceros-n31897
- MercoPress, Falklands cruise season 2022–23: https://en.mercopress.com/2023/06/23/falklands-cruise-season-2022-23-almost-60-000-visitors-but-still-16-below-2019-20
- Nautilus Institute, Korea/Tsushima Strait, 1997: https://nautilus.org/esena/a-vessel-traffic-system-analysis-for-the-koreatsushima-strait/
- Soya Strait AIS study, 2011: https://witpress.com/elibrary/wit-transactions-on-the-built-environment/117/22440
- Cordesman and Wagner, *The Lessons of Modern War*, vol. II, CSIS, 1990 (no URL)
