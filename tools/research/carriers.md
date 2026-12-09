# Prices, build times, crews and air wings for aircraft carriers

Five of the 11 carriers get a new price: the four US conventional and nuclear classes with a sourced construction cost, and Nimitz. No price was found for Moskva. Orel was never built, so it has none. Kiev, Hermes, Invincible and 25 de Mayo already have prices in tools/costs.csv.

Amounts are in millions, in the currency and year the source gives. No carrier price here includes the aircraft.

Confidence means:

- **High.** An official figure, or a standard reference work that matches official figures elsewhere.
- **Medium.** One good reference work, an estimate rather than a final cost, or sources that differ a little.
- **Low.** One secondary source, a hobby site, a search-result summary, or a figure worked out from loose inputs.

"nm" means nautical miles. "kt" means knots.

Navypedia (navypedia.org) returned HTTP 500 on every page. Its pages were read on a mirror, myownonpmirror.com, which carries the same text under the heading "fighting ships of the world" and the credit "Ivan Gogin". Mirror addresses are given below.

## Summary

| Key | Ship | Price | Currency | Year | Build months, order to service | Build months, keel to service | Ship's company | Air wing people | Normal air wing, 1975–1985 | Confidence |
|---|---|---|---|---|---|---|---|---|---|---|
| usn_cv_forrestal_75 | Forrestal class | 188.9m | USD | 1954 | 51 (Forrestal, contract) | 39 | about 2,865 | about 2,400 | about 85–90; standard US wing | high |
| usn_cv_kitty_hawk | Kitty Hawk class | 265.2m | USD | 1959 | 67 (contract) | 52 | about 2,900 | about 2,500 | about 85–90; standard US wing | high |
| usn_cv_america_79 | America | 248.8m | USD | 1963 | 50 (contract) | 48 | about 2,900 | about 2,500 | about 85–90; standard US wing | high |
| usn_cvn_enterprise | Enterprise | 451.3m | USD | 1960 | 48 (order) | 46 | 3,061 | 2,627 | about 90; standard US wing | high |
| usn_cvn_nimitz | Nimitz class | 1,881m | USD | 1976 | 97 (contract) | 82 | 3,131 | 2,627 | about 95; standard US wing | medium |
| rn_cv_centaur | Hermes | already in costs.csv | | | not found | 185 (wartime gap) | 2,100 | not found | 1982: 12 Sea Harrier, 18 Sea King at sailing | medium |
| rn_cvs_invincible | Invincible class | already in costs.csv | | | 87 (order) | 84 | 650 | 350 | 1980: 5 Sea Harrier, 9 Sea King | medium |
| ara_cv_veinticinco_de_mayo | Veinticinco de Mayo | already in costs.csv | | | 28 (order, as HMS Venerable) | 24 | about 1,000 | not found | 1980s: up to 14 A-4Q, Trackers, Sea Kings | medium |
| wp_takr_kiev | Kiev (Project 1143) | already in costs.csv | | | 86 (requirement approved) | 65 | 1,300 to 1,863 | not found | 1975: 13 Yak-38, 5 Ka-25 | medium |
| wp_pkr_moskva | Moskva (Project 1123) | not found | | | 108 (programme decision) | 60 | 650 to 850 | 24 aircrew within 650 | 14 Ka-25 | medium |
| wp_cv_orel | Orel (Project 1160) | none: never built | | | none | none | not found | not found | planned: about 60 aircraft | medium |

The US prices are construction costs in then-year dollars, the dollars actually spent while the ship was built. The year given is the middle of building, from keel-laying to commissioning. This is a choice: the source gives no year. Nimitz is different: the source states FY1976 dollars.

"Standard US wing" is the wing in the next section.

## Proposed rows

```
usn_cv_forrestal_75,188.9,USD,1954,high,construction cost of Forrestal in then-year dollars; year is the middle of building (Jul 1952 to Oct 1955); Saratoga $213.9m and Ranger $173.3m and Independence $225.3m; aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 53)
usn_cv_kitty_hawk,265.2,USD,1959,high,construction cost of Kitty Hawk in then-year dollars; year is the middle of building (Dec 1956 to Apr 1961); Constellation $264.5m; aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 52)
usn_cv_america_79,248.8,USD,1963,high,construction cost of America in then-year dollars; year is the middle of building (Jan 1961 to Jan 1965); John F. Kennedy $277m; aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 52)
usn_cvn_enterprise,451.3,USD,1960,high,construction cost in then-year dollars; year is the middle of building (Feb 1958 to Nov 1961); aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 50)
usn_cvn_nimitz,1881,USD,1976,medium,estimated cost of Nimitz in FY1976 dollars; later ships "in excess of $2 billion each" (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 48); GAO estimate of Feb 1973 was $646.9m in then-year dollars; CBO 1982 gives $3.5bn in FY1983 dollars for a new CVN
```

Not found: wp_pkr_moskva. No price: wp_cv_orel, which was never built.

## What the game's ship files hold

Files are in `Sea Power_Data/StreamingAssets/original/vessels/`. Names come from `language_en/vessel_names.ini`. `ServiceDate` is in each `_variants.ini` file, as first year and last year.

The files have no keys for crew, fuel, range, aviation fuel or ordnance stowage. The aircraft keys are:

- `AircraftCapacity`: how many aircraft the ship holds.
- `AircraftSupported`: the aircraft types allowed. Most US and Soviet files have this line commented out with `#`.
- `AircraftLivery`: the aircraft the ship carries in stock missions.
- `GroundCrewCount`: deck crew figures shown on deck.

| Key | Displayed name | Variants and ServiceDate | Displacement (t) | Power | AircraftCapacity | AircraftSupported | AircraftLivery | GroundCrewCount |
|---|---|---|---|---|---|---|---|---|
| usn_cv_forrestal_75 | Forrestal-class | Forrestal CV-59 1968–1993; Saratoga CV-60 1973–1994; Ranger CV-61 1971–1993; Independence CV-62 1972–1998 | 81,000 | Steam | 85 | commented out: F-14A, F-4J, A-7E, A-6E, E-2C, RA-5C, EA-6B, S-3A, SH-3H, SH-2F | F-4J, A-7E, A-6E, E-2C, RA-5C, S-3A | 12 |
| usn_cv_kitty_hawk | Kitty Hawk-class | Kitty Hawk CV-63 1983–2009; Constellation CV-64 1983–2003 | 83,000 | Steam | 85 | commented out: F-14A, A-7E, A-6E, E-2C, RA-5C, EA-6B, S-3A, F-4J, SH-3H, SH-2F, AV-8A | F-14A, A-7E, A-6E, E-2C, RA-5C, S-3A | 12 |
| usn_cv_america_79 | America-class | America CV-66 1977–1996 | 85,000 | Steam | 85 | commented out: F-4J, F-14A, A-7E, A-6E, E-2C, RA-5C, EA-6B, S-3A, SH-3H, SH-2F | F-14A, A-7E, A-6E, E-2C, S-3A, RA-5C | 12 |
| usn_cvn_enterprise | Enterprise-class | Enterprise CVN-65 1967–1978 | 94,000 | Nuclear | 85 | commented out: F-14A, A-7E, A-6E, E-2C, RA-5C, EA-6B, S-3A, F-4J, SH-3H, SH-2F, AV-8A | F-14A, A-7E, A-6E, E-2C, RA-5C, S-3A | 12 |
| usn_cvn_nimitz | Nimitz-class | Nimitz CVN-68 1983; Dwight D. Eisenhower CVN-69 1987; Carl Vinson commented out | 100,000 | Nuclear | 85 | commented out: F-14A, A-7E, A-6E, E-2C, EA-6B, S-3A, F-4J, RA-5C, SH-2F, SH-3H | F-14A, A-6E, A-7E, S-3A, E-2C | 12 |
| rn_cv_centaur | Centaur-class (variant Hermes R12) | Hermes R12 1973–1984 | 28,700 | Steam | 37 | commented out: AV-8A, SA-321, AH-1T, SH-3H, SH-2F, HH-3, CH-46 | Sea Harrier FRS1, Sea King | 6 |
| rn_cvs_invincible | Invincible-class | Invincible R05 1976–2009; Illustrious R06 1977–2007; Ark Royal R07 1978–2005 | 22,000 | GasTurbine | 22 | commented out: as Centaur | Sea Harrier FRS1, Sea King | 6 |
| ara_cv_veinticinco_de_mayo | Colossus-class (variant Veinticinco De Mayo V-2) | 1969–1997 | 19,900 | Steam | 24 | A-4P, A-4Q, A-4G, A-4B, A-4C, Super Étendard, Harrier GR1 and GR3, Sea Harrier FRS1, AV-8A, S-2E, V-19A, helicopters | A-4Q, S-2E | 4 |
| wp_takr_kiev | Prj.1143 «Krechet» (NATO: Kiev-class) | Kiev 1975–1993; Minsk 1978–1993; Novorossiysk 1982–1993 | 41,370 | Steam | 36 | commented out: Yak-38, Ka-25, Ka-27, Ka-29 | Yak-38, Ka-27 | 6 |
| wp_pkr_moskva | Prj.1123 «Kondor» (NATO: Moskva-class) | Moskva 1967–1997; Leningrad 1969–1995 | 15,280 | Steam | 14 | Ka-27, Ka-25, Ka-25Ts, Ka-29 | none listed | 4 |
| wp_cv_orel | Prj.1160 «Orel» (NATO: Orel-class) | Vilnius 1982; Riga 1985; Tbilisi 1988; default 1983 | 80,000 | Nuclear | 60 | commented out: MiG-23A, Taifun, P-42, P-42 RLDN, Taifun EW, Ka-25, Ka-27, Yak-38, Ka-29 | MiG-23A, P-42, Taifun, Ka-27, P-42 RLDN | 12 |

Notes on the files:

- The game's own text for Orel says: "This class is included in Sea Power as an interesting what-if."
- The Nimitz and Kitty Hawk ServiceDate values start in 1983, years after the ships entered service. The game seems to date the fit it models, not the ship.
- The Forrestal file lists the F-14A in comments, with `//usn_f-14a` beside `usn_f-4j` in its liveries.

## The standard US carrier air wing, 1975–1985

tools/research/unit-sizes.md already covers this in detail. In short:

- **Composition.** CBO 1982, table 1: 24 F-14 or F-4, 24 A-7E, 10 A-6E, 4 KA-6D, 4 EA-6B, 4 E-2B or E-2C, 3 RF-8, 10 S-3A and 6 SH-3. Total 89.
- **Polmar 1978**, p. 250: a "nominal" wing of 24 F-4 or F-14, 24 A-7, 10–12 A-6 and 4 KA-6, 4 EA-6B, 4 E-2, 10 S-3, 6 SH-3, and 3 RA-5C or 3 RF-8G or 3 RF-4B. That is 89 to 91 aircraft (worked out: 24 + 24 + 10 to 12 + 4 + 4 + 4 + 10 + 6 + 3).
- **Navypedia.** Enterprise, 1975: 24 F-14A, 24 A-7E, 12 A-6A, 3 RA-5C, 4 EA-6B, 4 E-2A, 4 KA-6D, 10 S-3A, 8 SH-3H. Nimitz, 1975: 24 F-14A, 24 A-7E, 10 A-6E, 4 EA-6B, 4 E-2C, 10 S-3A, 4 KA-6D, 6 SH-3H. Note that Nimitz actually deployed first with F-4s (Polmar 1978, p. 49).
- **Smaller decks.** GAO 1977: 90 aircraft on the 8 large carriers and 87 on the 4 smaller ones.

**Air wing people.**

- CBO 1982, "Costs of Expanding and Modernizing the Navy's Carrier-Based Air Forces", table B-5, "Personnel needed for one carrier air wing": 283 officers and 1,923 enlisted, a total of 2,206. It adds: "Typical total manning of a Nimitz-class carrier is about 6,300." http://web.archive.org/web/2008/http://www.cbo.gov/ftpdocs/51xx/doc5140/doc15b-Entire.pdf. Confidence: high.
- Polmar 1978 gives each class's air wing complement. See the ships below.
- GAO NSIAD-98-1 (1998), table 1.1: air wing 2,480 for both Kennedy and Nimitz. This is a 1990s figure. Confidence: high.

**Air wing running cost.** CBO 1982, table B-6: one air wing costs $213m a year to run, in 1983 dollars ($39m personnel, $174m operation and maintenance). Table 3 gives $202m. The text says "about $200 million per year in operating costs". Confidence: high.

## US Navy carriers

Main sources:

- **Polmar 1978.** Norman Polmar, *The Ships and Aircraft of the U.S. Fleet*, 11th edition, Naval Institute Press, 1978, pp. 47–53. https://archive.org/details/the-ships-and-aircraft-of-the-u.-s.-fleet
- **shipbuildinghistory.** Contract award dates. https://navalmarinearchive.com/sbh/navalships/carriers.html
- **GAO 1998.** GAO/NSIAD-98-1, *Navy Aircraft Carriers: Cost-Effectiveness of Conventionally and Nuclear-Powered Carriers*, August 1998. https://www.govinfo.gov/content/pkg/GAOREPORTS-NSIAD-98-1/html/GAOREPORTS-NSIAD-98-1.htm

Polmar's cost figures match official ones where they can be checked. In his 1968 posture statement, the Secretary of Defense told Congress of "the $277 million cost of the KENNEDY" (quoted in Kizer, below). Polmar gives the same $277m. Polmar does not say whether his figures include government-furnished equipment (weapons and electronics the Navy buys itself). DoD end costs normally do. None of them include aircraft.

### usn_cv_forrestal_75: Forrestal class

**Price.** Polmar 1978, p. 53: "Construction costs were: the FORRESTAL $188.9 million, the SARATOGA $213.9 million, the RANGER $173.3 million, and the INDEPENDENCE $225.3 million." The proposed row uses Forrestal. The average of the four is $200.4m (worked out: 801.4 ÷ 4). Confidence: high.

**Build time.**

| Ship | Contract | Keel | Commissioned | Contract to service | Keel to service |
|---|---|---|---|---|---|
| Forrestal | 12 Jul 1951 | 14 Jul 1952 | 1 Oct 1955 | 51 months | 39 months |
| Saratoga | 23 Jul 1952 | 16 Dec 1952 | 14 Apr 1956 | 45 months | 40 months |
| Ranger | 1 Feb 1954 | 2 Aug 1954 | 10 Aug 1957 | 42 months | 36 months |
| Independence | 2 Jul 1954 | 1 Jul 1955 | 10 Jan 1959 | 54 months | 42 months |

Contract dates from shipbuildinghistory, other dates from Polmar 1978. Months are worked out. Confidence: high.

**Crew.** Polmar 1978: ship "~2,865 (135 O + 2,730 EM)"; air wing "~2,400 (290 O + 2,100 EM)". Navypedia gives a complement of 4,676 for ship and air wing together. Confidence: high.

**Air wing.** Polmar 1978 gives 85 aircraft. Wikipedia's Forrestal class page gives "Total: 86-92 aircraft" for 1981, with Phantoms or Tomcats. Confidence: high.

**Range and stowage.** Navypedia, https://myownonpmirror.com/ships/usa/us_cv_forrestal.html:

- "Endurance, nm(kts) 12000(20)" and "oil 8570" tonnes.
- "Aircraft fuel stowage: 2 840 000 l of petrol and 2 970 000 l of JP-5 jet fuel." The JP-5 is 785,000 US gallons (worked out: 2,970,000 ÷ 3.785).
- "Aviation ordnance stowage was 1650t."

seaforces.org gives a lower range: "8,000 NMI at 20 knots / 4,000 NMI at 30 knots". https://www.seaforces.org/usnships/cv/Forrestal-class.htm. 12,000 nm at 20 kt is 25 days of steaming (worked out: 12,000 ÷ 20 = 600 hours). 8,000 nm is 16.7 days. Confidence: low, because the two sources differ.

### usn_cv_kitty_hawk and usn_cv_america_79: Kitty Hawk class and America

**Price.** Polmar 1978, p. 52: "Construction costs were: the KITTY HAWK $265.2 million, the CONSTELLATION $264.5 million, the AMERICA $248.8 million, and the KENNEDY $277 million." Confidence: high.

**Build time.**

| Ship | Contract | Keel | Commissioned | Contract to service | Keel to service |
|---|---|---|---|---|---|
| Kitty Hawk | 1 Oct 1955 | 27 Dec 1956 | 29 Apr 1961 | 67 months | 52 months |
| Constellation | 1 Jul 1956 | 14 Sep 1957 | 27 Oct 1961 | 64 months | 49 months |
| America | 25 Nov 1960 | 9 Jan 1961 | 23 Jan 1965 | 50 months | 48 months |
| John F. Kennedy (not in the game) | 30 Apr 1964 | 22 Oct 1964 | 7 Sep 1968 | 52 months | 47 months |

Contract dates from shipbuildinghistory, other dates from Polmar 1978. Months are worked out. Confidence: high.

**Crew.**

- Polmar 1978: ship "~2,900 (137 O + 2,765 EM)"; air wing "~2,500 (290 O + 2,200 EM)". Confidence: high.
- GAO 1998, table 1.1: Kennedy ship's company 3,213 and air wing 2,480. This is a 1990s figure.
- Navy fact file (archived 2004): Kitty Hawk class "Ship's Company: 3,150 - Air Wing: 2,480". https://webharvest.gov/peth04/20041016160604/http:/www.chinfo.navy.mil/navpalib/factfile/ships/ship-cv.html

**Air wing.** Polmar 1978 gives about 85 aircraft. Navy fact file: "Aircraft: 85". Confidence: high.

**Range and stowage.**

- Navypedia, https://myownonpmirror.com/ships/usa/us_cv_kitty_hawk.html: "Endurance, nm(kts) 12000(20)", oil 7,800 t, "353 500 l of petrol and 6 955 000 l of JP-5 jet fuel", "Aviation ordnance stowage was 1800t". The JP-5 is 1.84 million US gallons (worked out: 6,955,000 ÷ 3.785). Confidence: medium.
- GAO 1998, table 1.1, for Kennedy: JP-5 1.8 million gallons and ship fuel 2.4 million gallons. This agrees with Navypedia. Confidence: high.
- GAO 1998, table III.3, conventional carrier range: 8,600 nm at 18 kt, 7,800 nm at 22 kt, 6,300 nm at 26 kt and 5,100 nm at 30 kt. 8,600 nm at 18 kt is 19.9 days of steaming (worked out: 8,600 ÷ 18 = 478 hours). Confidence: high.
- GAO 1998, footnote to table 1.1: with a 30% fuel reserve, a conventional carrier can sail from San Francisco to Hong Kong at 14 kt, or from Singapore to Bahrain at 28 kt.
- GAO 1998: conventional carriers refuel when ship fuel falls to 30% of capacity.

### usn_cvn_enterprise: Enterprise

**Price.** Polmar 1978, p. 50: "Cost: The ENTERPRISE cost $451.3 million." Wikipedia and several later articles give the same $451.3m. globalsecurity.org says "the original estimate for the Enterprise was $314 million; the latest projected cost was $472 million". Confidence: high.

**Build time.** Ordered 15 November 1957, laid down 4 February 1958, commissioned 25 November 1961 (Wikipedia; Polmar 1978). That is 48 months from order and 46 from keel (worked out). Polmar notes she took "less than four years" from keel to commissioning. Confidence: high.

**Crew.** Polmar 1978: ship "3,061 (147 O + 2,914 EM)"; air wing "2,627 (304 O + 2,323 EM)". The archived Navy fact file gives "Ship's Company: 3,350 - Air Wing 2,480". Confidence: high.

**Air wing.** Polmar 1978: about 90 aircraft. Navypedia gives the 1975 wing listed in the air wing section above, 93 aircraft (worked out: 24 + 24 + 12 + 3 + 4 + 4 + 4 + 10 + 8). Confidence: high for about 90.

**Endurance and stowage.**

- Fuel for the ship: unlimited in practice. Polmar 1978: the first cores lasted three years and "more than 207,000 miles". The third set, fitted in 1969–1971, was "expected to fuel the ship for an estimated 10 to 13 years". Confidence: high.
- Navypedia, https://myownonpmirror.com/ships/usa/us_cv_enterprise.html: "Aircraft fuel stowage: 363 300 l of petrol and 9 380 000 l of JP-5 jet fuel. Aviation ordnance stowage was 1800t (since early 1970s 2524t)." The JP-5 is 2.48 million US gallons (worked out: 9,380,000 ÷ 3.785). Confidence: medium.
- Navypedia: "Reportedly she can sustain twelve days of intense air operations without replenishment." Confidence: low.
- Polmar 1978, photo caption, p. 51: "Nuclear-propelled ships require periodic replenishment of provisions, munitions, spare parts, and, in the case of carriers, aviation fuels."

### usn_cvn_nimitz: Nimitz class

**Price.** Sources differ by a factor of three. The proposed row uses Polmar.

- Polmar 1978, p. 48: "Cost: The NIMITZ cost an estimated $1.881 billion in FY-1976 dollars; the later ships will cost in excess of $2 billion each." Confidence: medium. It is an estimate, and it is restated in FY1976 dollars, not the dollars spent.
- GAO staff study, *CVAN-68/69 Nuclear Aircraft Carriers*, February 1973: "the estimated cost of the CVAN-68 and 69 increased to $646.9 million and $691.6 million respectively". https://www.gao.gov/assets/093814.pdf. The PDF is a scan with no readable text. The quote comes from a search engine's text of the file, not from reading the page. Confidence: low.
- A second GAO document, status at 30 June 1973, gives CVN-68 $646.7m, CVN-69 $691.1m and CVN-70 $972.0m, a total of $2,309.8m. https://gao.gov/assets/093066.pdf. Also read through a search summary only. Confidence: low.
- Kizer, below, quoting the Secretary of Defense in 1968: "The estimated cost of the NIMITZ has risen 28 percent over [...] to 96 percent more than the $277 million cost of the KENNEDY." A line of the scan is missing. 96% more than $277m is $543m (worked out: 277 × 1.96).
- CBO, *Building a 600-Ship Navy: Costs, Timing, and Alternative Approaches*, March 1982, p. 23: "three aircraft carriers at $3.5 billion each", in FY1983 dollars. Page 46 gives "a new $3.6 billion aircraft carrier". https://archive.org/details/DTIC_ADA474788. Confidence: high. These are later Nimitz-class ships, not Nimitz herself.
- GAO 1998: Nimitz-class "acquisition costs averaged about $3.9 billion" in FY1997 dollars, against $2.1 billion for Kennedy.

The GAO estimates of 1973 are in then-year dollars and were made before the large cost growth of the 1970s. Polmar's figure is later. That is why the row uses Polmar.

**Build time.**

| Ship | Contract | Keel | Commissioned | Contract to service | Keel to service |
|---|---|---|---|---|---|
| Nimitz | 31 Mar 1967 | 22 Jun 1968 | 3 May 1975 | 97 months | 82 months |
| Dwight D. Eisenhower | 29 Jun 1970 | 15 Aug 1970 | 18 Oct 1977 | 88 months | 86 months |
| Carl Vinson (commented out in the game) | 5 Apr 1974 | 11 Oct 1975 | 13 Mar 1982 | 95 months | 77 months |

Contract dates from shipbuildinghistory, other dates from Navypedia and Polmar 1978. Months are worked out. Polmar: "The NIMITZ was seven years from keel-laying to commissioning", due to "labor shortages at the shipyard and delays in the supply of certain nuclear components". CBO 1982 plans on 8 years from authorisation to delivery for a CVN. Confidence: high.

**Crew.**

- Polmar 1978: ship "3,131 (142 O + 2,989 EM)"; air wing "2,627 (304 O + 2,323 EM)". Confidence: high.
- CBO 1982 (air forces study): "Typical total manning of a Nimitz-class carrier is about 6,300."
- GAO 1998, table 1.1: ship's company 3,389, air wing 2,480.

**Air wing.** Polmar 1978: about 95 aircraft. Navypedia gives the 1975 Nimitz wing as 86 (worked out: 24 + 24 + 10 + 4 + 4 + 10 + 4 + 6). Confidence: high for 86 to 95.

**Endurance and stowage.**

- Fuel for the ship: Polmar 1978: "The initial nuclear cores in these ships have an estimated life of at least 13 years of normal operation (estimated 800,000 to one million miles)." Confidence: high.
- Navypedia, https://myownonpmirror.com/ships/usa/us_cv_nimitz.html: "Aircraft fuel stowage: 10 220 000 l of JP-5 jet fuel. Aviation ordnance stowage is 2970t." The JP-5 is 2.70 million US gallons (worked out). Navypedia adds that the class carries "90% more aviation fuel and 50% more aviation ordnance than a Forrestal". Confidence: medium.
- GAO 1998, table 1.1: JP-5 3.5 million gallons for Nimitz. This is higher than Navypedia, and may reflect later changes. Confidence: high for the 1990s.
- Polmar 1978: "combat load" of 93,400 tons is "with maximum amount of aviation fuel and ordnance that can be loaded at sea".

### Days of flight operations, US carriers

- GAO 1998, table III.2: a carrier burns 6,500 barrels of JP-5 a day at the modelled tempo.
  - Kennedy's 1.8 million gallons is 42,900 barrels, so about 6.6 days (worked out: 1,800,000 ÷ 42 ÷ 6,500).
  - Nimitz's 3.5 million gallons is 83,300 barrels, so about 12.8 days (worked out the same way).
  - Confidence: medium. The tempo is Desert Storm's, which was high.
- GAO 1998, section 2.4.6.2, at the tempo of the last days of Desert Storm, for the battle groups as modelled:
  - Conventional group: "fuel to steam for 29 days, aviation fuel for 17 days, aircraft ordnance for 30 days".
  - Nuclear carrier: "aviation fuel for 23 days and ordnance for 41 days".
  - These count the battle group's own stocks, so they are longer than the carrier's alone. Confidence: medium.
- GAO 1998: in Desert Storm, conventional carriers took on aviation fuel "about every 2.7 to 3.1 days", and the nuclear carrier every 3.3 days.
- Navypedia: Enterprise "can sustain twelve days of intense air operations without replenishment". Confidence: low.

The two worked-out figures, 6.6 days for Kennedy and 12.8 for Nimitz, agree with Enterprise's reported 12 days.

### Running cost, US carriers

- GAO 1998, table 3.1: average annual operating and support cost $222m for a conventional carrier and $298m for a nuclear one, in FY1997 dollars. https://www.govinfo.gov/content/pkg/GAOREPORTS-NSIAD-98-1/html/GAOREPORTS-NSIAD-98-1.htm. Confidence: high.
  - Parts over a 50-year life, table 3.4: personnel $4,636m (CV) and $5,206m (CVN); fossil fuel $738m (CV only); depot maintenance $4,130m and $5,746m.
  - Fuel for a conventional carrier: about 500,000 barrels a year, about $14.8m a year.
  - The report does not say whether the air wing is included. Its personnel count, "nearly 3,400" for a nuclear carrier, matches the ship's company alone, so the air wing appears to be left out. This is an inference.
- FAS, https://man.fas.org/dod-101/sys/ship/cvn-65.htm: Enterprise "~$220,000,000" a year, citing FY1996 VAMOSC (the Navy's cost database). Confidence: medium.
- No 1960s or 1970s running cost for a US carrier was found.
- Add about $200m a year in FY1983 dollars for the air wing (CBO 1982, above).

## Royal Navy carriers

Prices for both are already in tools/costs.csv. Running costs are in tools/research/running-costs.md: Hermes £39.8m a year at September 1980 prices and £48.3m at 1981–82 prices; Invincible £34.6m at 1981–82 prices. Both include the aircraft (Hansard 9 June 1981 and 16 July 1982).

### rn_cv_centaur: Hermes

The game's Centaur file models Hermes only, after her refits, from 1973 to 1984.

**Build time.** Laid down 21 June 1944 at Vickers-Armstrongs, Barrow, as HMS Elephant; launched 16 February 1953; commissioned 18 November 1959 (Wikipedia, https://en.wikipedia.org/wiki/HMS_Hermes_(R12); the infobox says 25 November). That is 185 months from keel (worked out), with a long pause after the war. Launch to commissioning was 81 months. Order date not found. Confidence: medium.

**Crew.** Wikipedia infobox: 2,100. It is not clear whether this includes the air group. Air group people: not found. Confidence: low.

**Air wing.**

- As a commando carrier after 1973: "approximately 20 Westland Sea King helicopters" (Wikipedia).
- Falklands, 1982: she sailed with 12 Sea Harrier FRS1 and 18 Sea Kings. At the peak: 15 Sea Harrier FRS.1, 10 RAF Harrier GR.3, 5 Sea King HAS.5 and 5 Sea King HC.4 (Wikipedia). tools/research/unit-sizes.md gives 9 Sea King HAS.5 with 826 NAS on Hermes.
- Maximum: "the capacity for up to a total of 37 aircraft" (Wikipedia). This matches the game's AircraftCapacity of 37.
- Confidence: medium.

**Range.** Wikipedia infobox: 7,000 nm at 18 kt, which is 16.2 days of steaming (worked out: 7,000 ÷ 18 = 389 hours). Aviation fuel and ordnance stowage: not found. Navypedia's Hermes page could not be found on the mirror. Confidence: medium.

### rn_cvs_invincible: Invincible class

**Build time.** Wikipedia class page, citing Conway's *All the World's Fighting Ships 1947–1995*, p. 501:

| Ship | Ordered | Keel | Commissioned | Order to service | Keel to service |
|---|---|---|---|---|---|
| Invincible | 17 Apr 1973 | 20 Jul 1973 | 11 Jul 1980 | 87 months | 84 months |
| Illustrious | 14 May 1976 | 7 Oct 1976 | 20 Jun 1982 | 73 months | 68 months |
| Ark Royal | Dec 1978 | 14 Dec 1978 | 1 Nov 1985 | 83 months | 83 months |

Months are worked out. Confidence: high.

**Crew.** Wikipedia infobox: "650 ships company, 350 air crew", plus up to 500 Royal Marines. Navypedia gives a complement of 875. Confidence: medium.

**Air wing.**

- Navypedia, https://myownonpmirror.com/ships/uk/brit_cv_invincible.html:
  - 1980, Invincible: 5 Sea Harrier FRS.1 and 9 Sea King HAS.3.
  - 1982, Illustrious: 10 Sea Harrier FRS.1, 9 Sea King HAS.3 and 2 Sea King AEW.2.
- Falklands, 1982: Invincible sailed with 8 Sea Harriers of 801 NAS, later 12, and 11 Sea King HAS.5 of 820 NAS (tools/research/unit-sizes.md).
- Maximum: the game uses 22. Wikipedia's later figure is 22 aircraft.
- Confidence: medium.

**Range and stowage.** 7,000 nm at 18 kt (Wikipedia infobox; Navypedia "7000(18)"). That is 16.2 days of steaming (worked out). Navypedia: "Aircraft fuel stowage was 1000t." Ordnance stowage: not found. Confidence: medium.

## Argentine carrier

### ara_cv_veinticinco_de_mayo: Veinticinco de Mayo

The price is already in tools/costs.csv: the Netherlands sold her for NLG 9.5m in 1968.

**Build time.** As HMS Venerable: ordered 7 August 1942, laid down 3 December 1942, commissioned 27 November 1944 (Wikipedia). That is 28 months from order and 24 from keel (worked out). Bought by Argentina 15 October 1968 and commissioned into the Argentine Navy in 1969. Confidence: high.

**Crew.** Martín E. Secondi, *Portaaviones ARA "25 de Mayo"*, Malvinas series, https://laperlaaustral.com.ar/libros/Malvinas_-_ARA_25_de_Mayo.pdf: "la dotación normal alcanza los 1000 hombres" (the normal crew is 1,000 men). Wikipedia gives 1,300. Air group people: not found. Confidence: medium.

**Air wing.**

- Secondi: "hacia los 80 embarcó 10 Super Etendard o 14 A4-Q Skyhawk, 10 S-2 Tracker antisubmarinos y/o 10 helicópteros S-61 Sea King antisubmarinos así como helicópteros Alouette III" (in the 1980s she carried 10 Super Étendard or 14 A-4Q Skyhawks, 10 S-2 Tracker anti-submarine aircraft and/or 10 S-61 Sea King anti-submarine helicopters, plus Alouette III helicopters). The "and/or" means these were not all carried at once.
- Wikipedia: "could carry up to 24 aircraft". This matches the game's AircraftCapacity of 24.
- 1982: 8 A-4Q embarked on 18 April (tools/research/unit-sizes.md). Argentina had 6 S-2E Trackers from 1978 (the game's own aircraft text).
- Confidence: medium.

**Range.** Secondi: "Su máximo radio de acción de unas 12.000 millas (unos 22.240 km.) a 14 nudos de velocidad le eran posibles gracias a su capacidad en las cisternas de 3.200 toneladas de combustible" (her greatest range, about 12,000 miles (22,240 km) at 14 knots, came from her 3,200 tonnes of fuel). 22,240 km is 12,000 nautical miles. The Colossus class page on Wikipedia gives the same 12,000 nm at 14 kt. That is 35.7 days of steaming (worked out: 12,000 ÷ 14 = 857 hours). Aviation fuel and ordnance stowage: not found. Confidence: medium.

## Soviet ships

No build cost in roubles was found for Moskva. No CIA estimate for either class could be read. A 1977 CIA paper, "Estimating the Cost of Shipbuilding in the USSR", describes the method but names no class in the part shown.

### wp_takr_kiev: Kiev (Project 1143)

The price is already in tools/costs.csv, as a low-confidence estimate.

**Build time.** Navypedia, https://myownonpmirror.com/ships/russia/ru_cv_kiev.html:

| Ship | Keel | In service | Keel to service |
|---|---|---|---|
| Kiev | 21 Jul 1970 | 28 Dec 1975 | 65 months |
| Minsk | 28 Dec 1972 | 27 Sep 1978 | 69 months |
| Novorossiysk | 30 Sep 1975 | 14 Aug 1982 | 83 months |

Navypedia: "The TTZ for this class was approved on 16 October 1968." TTZ is the tactical and technical requirement. That is 86 months to Kiev's service (worked out). No order date was found. Confidence: medium.

**Crew.**

- Navypedia complement: Kiev 1,863, Minsk 1,865, Novorossiysk 2,037. It does not say whether this includes the air group.
- ru.wikipedia, Kiev article: "1300 чел." (1,300 people). https://ru.wikipedia.org/wiki/Киев_(авианесущий_крейсер)
- Air group people: not found. tools/research/unit-sizes.md gives 26 pilots for 16 Yak-38 in 1980.
- Confidence: low, because the figures differ by about 560.

**Air wing.** Navypedia:

- 1975, Kiev: 13 Yak-38M, 2 Ka-25PS and 3 Ka-25Ts.
- 1978, Minsk: 14 Yak-38M, 16 Ka-25, 2 Ka-25Ts and 2 Ka-25PS.
- 1982, Novorossiysk: 16 Yak-38M, 18 Ka-27 and 2 Ka-27PS.
- Capacity: "22 aircraft" for Kiev as built and "36 aircraft" for the later ships. The game uses 36.
- ru.wikipedia, Kiev article: 12 aircraft and 12 helicopters.
- Confidence: medium.

**Endurance and stowage.**

- Navypedia: "Endurance, nm(kts) 8000(18)" for Project 1143 and 7,160 nm at 18 kt for Novorossiysk. 8,000 nm at 18 kt is 18.5 days of steaming (worked out).
- ru.wikipedia: "30 суток" (30 days) endurance.
- Navypedia: "Aircraft fuel stowage: 1200 t of jet fuel"; Novorossiysk 1,800 t.
- Ordnance stowage: not found.
- Confidence: medium.

### wp_pkr_moskva: Moskva (Project 1123)

**Price.** Not found. Searches in English and Russian, and ru.wikipedia, gave no cost.

**Build time.** ru.wikipedia, https://ru.wikipedia.org/wiki/Противолодочные_крейсера_проекта_1123:

- Programme: "31 декабря 1958 года постановлением ЦК КПСС и Совета Министров СССР утверждён план разработки проекта 1123" (on 31 December 1958 a decree of the Party Central Committee and Council of Ministers approved the plan to develop Project 1123). The technical design was approved on 25 January 1962.
- Moskva: laid down 15 December 1962, acceptance signed 25 December 1967. That is 60 months from keel and 108 from the 1958 decree (worked out).
- Leningrad: laid down 15 January 1965, acceptance signed 22 April 1969. That is 51 months (worked out).
- Navypedia gives the same keel dates and 25 December 1967 and 2 June 1969 for service.
- Confidence: medium.

**Crew.** Sources differ:

- ru.wikipedia: "650 человек, в том числе: 96 офицеров, 94 мичмана, 24 лётного состава" (650 people, including 96 officers, 94 warrant officers and 24 aircrew).
- Navypedia: 700. https://myownonpmirror.com/ships/russia/ru_cr_moskva.html
- en.wikipedia: 850.
- Confidence: medium for 650 to 850.

**Air wing.**

- ru.wikipedia: "14 вертолётов: 12 × Ка-25ПЛ, 2 × Ка-25ПС" (14 helicopters: 12 Ka-25PL anti-submarine and 2 Ka-25PS search and rescue).
- Navypedia: "14 helicopters (12 Ka-25, 1 Ka-25PS, 1 Ka-25Ts)".
- en.wikipedia infobox: 18 Ka-25 or Mi-8. Its text says "up to 14 helicopters".
- The game uses 14.
- Confidence: high for 14.

**Endurance.**

- ru.wikipedia: "4900 миль при скорости 19,5 узла" (4,900 nm at 19.5 kt), 3,750 nm at 24 kt and 2,710 nm at 29 kt; "10 суток" (10 days) endurance at 19.5 kt.
- Navypedia: "6000(18)".
- en.wikipedia: 9,000 nm at 15 kt and 15 days.
- 4,900 nm at 19.5 kt is 10.5 days of steaming (worked out). This matches the 10-day endurance.
- Aviation fuel and ordnance stowage: not found.
- Confidence: medium.

### wp_cv_orel: Orel (Project 1160)

**What it is.** A Soviet nuclear carrier designed in the early 1970s and never built. The game includes it "as an interesting what-if", with three invented ships: Vilnius, Riga and Tbilisi.

- en.wikipedia, https://en.wikipedia.org/wiki/Project_1153_Orel, citing Balakin and Zablotskiy, *Sovetskiye avianostsy* (Moscow, 2007), pp. 153–154: three ships of about 80,000 tons, "about 60 aircraft" and 16 P-700 Granit missile tubes. Cancelled in 1973 as "too expensive".
- The smaller follow-on, Project 1153, was cancelled in 1978 "while still on the draft design". It was to carry 50 aircraft: 34 MiG-23K, 6 P-42, 4 P-42 RLDN and 6 Ka-27.
- globalsecurity.org: in July 1973 the Nevsky design bureau recommended the 80,000-ton catapult carrier for further design. In place of Project 1160, the Kiev-class Novorossiysk was laid down.
- The game's figures match: 80,000 tons, nuclear, AircraftCapacity 60, with MiG-23A, P-42 and Ka-27 among its aircraft.
- Confidence: medium.

**Price, build time, crew, endurance.** None. No ship was laid down. No cost estimate was found. Any figure for the game would be a guess.

## Gaps

- Moskva: no price.
- Hermes: no order date, no aviation fuel or ordnance figures, no air group personnel.
- Kiev and Moskva: no aviation ordnance stowage. Kiev's crew figures disagree by about 560.
- 25 de Mayo: no aviation fuel or ordnance figures.
- US carriers: no running cost before the 1990s.
- Nimitz: the price sources differ by a factor of three. The GAO 1973 scans could not be read directly.

## Sources not read

- navypedia.org: HTTP 500 on every page. Its text was read on the mirror myownonpmirror.com.
- cbo.gov, *Inflation in the Costs of Building Aircraft Carriers* (2016): HTTP 403.
- DTIC ADA356158: HTTP 403.
- Naval War College Review, "Aircraft Carriers—Missions, Survivability, Size, Cost, Numbers": HTTP 403. A search summary says it lists Kitty Hawk at $400m in 1961, against $451m for Enterprise. That figure is not used.
- John Lee Kizer, *Nuclear-Powered Vessels in the United States Navy: An Analysis of Authorizations, Policies and Problems*, MBA thesis, George Washington University, May 1972, https://archive.org/details/nuclearpoweredve00kize. It was read. It is cited above for the Kennedy and Nimitz estimates. It also says the CVAN-70 estimate rose "from $640 million to a present figure slightly less than $1 billion" (1971).

## Rows for tools/costs.csv

These five keys have no row in tools/costs.csv yet. Paste them as they are:

```
# ---- United States: aircraft carriers ----
usn_cv_forrestal_75,188.9,USD,1954,high,construction cost of Forrestal in then-year dollars; year is the middle of building (Jul 1952 to Oct 1955); Saratoga $213.9m and Ranger $173.3m and Independence $225.3m; aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 53)
usn_cv_kitty_hawk,265.2,USD,1959,high,construction cost of Kitty Hawk in then-year dollars; year is the middle of building (Dec 1956 to Apr 1961); Constellation $264.5m; aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 52)
usn_cv_america_79,248.8,USD,1963,high,construction cost of America in then-year dollars; year is the middle of building (Jan 1961 to Jan 1965); John F. Kennedy $277m; aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 52)
usn_cvn_enterprise,451.3,USD,1960,high,construction cost in then-year dollars; year is the middle of building (Feb 1958 to Nov 1961); aircraft not included (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 50)
usn_cvn_nimitz,1881,USD,1976,medium,estimated cost of Nimitz in FY1976 dollars; later ships "in excess of $2 billion each" (Polmar Ships and Aircraft of the U.S. Fleet 11th ed. 1978 p. 48); GAO estimate of Feb 1973 was $646.9m in then-year dollars; CBO 1982 gives $3.5bn in FY1983 dollars for a new CVN
```
