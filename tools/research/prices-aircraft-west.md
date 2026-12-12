# Prices for Western aircraft, air defence and airbases

23 of the 24 items have a proposed row. The Mirage F1C has none. Five rows are high confidence, 13 are medium and five are low. The rows use the format of `tools/costs.csv`. Amounts are in millions, in the currency and year the source gives.

Five rows use a currency that `costs.py` does not yet read:

- FRF (French francs)
- CHF (Swiss francs)
- AUD (Australian dollars)
- A£ (Australian pounds, before 1966)

Each row keeps the currency the source uses. The script needs these currencies added, or the rows need converting at a cited exchange rate.

## Proposed rows

```
usn_s-3a,10.31,USD,1974,medium,FY1974 Navy programme 45 aircraft for $463.8m; total programme cost / 45 (Senate DoD Appropriations FY1975 hearings pt 3 p. 810)
usn_sh-2f,11.81,USD,1982,medium,FY1982 amended request 18 new SH-2F for $212.6m net; flyaway and support / 18 (Senate DoD Appropriations FY1982 hearings pt 4 p. 444)
usn_sh-3h,6.4,USD,1997,low,Navy Fact File unit cost; dollar year not stated and 1997 is the earliest archived copy; SH-3Hs were mostly rebuilt older Sea Kings
usn_ea-6b,38.25,USD,1982,medium,FY1982 amended request 6 for $229.5m net; flyaway and support / 6 (Senate DoD Appropriations FY1982 hearings pt 4 p. 444)
usaf_e-3a,82,USD,1977,high,unit procurement cost from the SAR of 31 Mar 1977 for a 28-aircraft programme; programme unit cost $125.6m (CRS fact sheet in Senate hearing Sale of AWACS to Iran 1977)
usaf_f-4e,3.71,USD,1970,high,FMS flyaway unit price for aircraft ordered before 31 Dec 1970 (FRUS 1969-76 vol E-4 doc 103)
usaf_f-5e,1.64,USD,1972,medium,flyaway cost of 28 F-5E from US production $45.9m / 28 (FRUS 1969-76 vol XVII doc 268)
usmc_av-8a,3.72,USD,1973,medium,FY1973 programme 30 aircraft for $111.6m; total programme cost / 30 (Senate DoD Appropriations FY1975 hearings pt 3 p. 809)
usaf_b-52g,7.69,USD,1959,high,flyaway cost per production aircraft (Knaack Post-World War II Bombers 1988 p. 281)
rn_lynx_has2,20.7,FRF,1979,medium,French Navy 14 Lynx for 290 MFRF programme authorisation; spares separate (French Senate report no. 77 1978-79 annex 8)
rn_wasp_has1,0.25,USD,1968,low,analogy with the Alouette III; both are light turbine naval helicopters (CIA ER IM 72-151 Oct 1972)
rn_wessex_has3,0.259,A£,1962,low,RAN 27 Wessex 31 for A£7m including spares; a HAS.1-type export, not the HAS.3 (Australian Aviation ADF series no. 7)
rn_nimrod_mr1,12,GBP,1985,low,stands in with the Nimrod MR2 unit production cost; the MR2 is a converted MR1 (Hansard 22 Apr 1985)
raf_gr1,2.8,USD,1968,medium,"Harrier GR.1: ""Price is $2.8 million each"" after the RAF order for 60 is filled (Aviation Week & Space Technology 29 Jan 1968); a maker's export price"
rn_canberra,0.294,GBP,1957,medium,Indian contract £20m for 68 Canberras / 68 (Flight Feb 1957 via FlightGlobal 20 Feb 2007)
fr_alouette_III,0.25,USD,1968,medium,South Africa 32 Alouettes for $8.0m / 32 (CIA ER IM 72-151 Oct 1972)
fr_sa-321,1.0,USD,1967,medium,South Africa 16 Super Frelons for $16.0m / 16 (CIA ER IM 72-151 Oct 1972)
raaf_f-111c,10.87,AUD,1973,medium,final programme cost A$260.963m / 24; programme unit cost with spares and training (Australian Hansard HoR 15 Apr 1980)
ran_a-4g,0.92,A£,1965,medium,10 Skyhawks including 2 trainers for £9.2m / 10 (Navy Minister Chaney 26 Oct 1965 via Australian Aviation)
usa_mim-23_launcher,30,USD,1979,high,"One Hawk battery of six launchers costs about dols 30 million"; missiles priced separately (FRUS 1977-80 vol XVIII doc 32)
raf_rapier_launcher,19.9,CHF,1980,medium,Swiss credit 1192m CHF for 60 fire units / 60; includes missiles and support (Nationalrat 20 Sep 1984)
fr_sam_roland_launcher,6.6,USD,1982,low,US Roland FY1982 plan $500.3m for 1230 missiles and 51 fire units less missiles costed at the FY1983 rate (HASC 96-57 1980)
nato_small_airbase,475,USD,1980,medium,two new Negev airbases Ovda and Ramon: $1.04bn budget less $90m saving / 2 (JTA 11 Jun 1980)
```

## Not found

- **fr_f1c**: no clean figure. Keep the existing `fr_mirage_f1` row.
- **usaf_b-52g Harpoon conversion**: no cost found. Only the aircraft row is given.
- **rn_wasp_has1**: no figure for the Wasp itself. The row above is an analogy.

## United States aircraft

### usn_s-3a: S-3A Viking

Row: `usn_s-3a,10.31,USD,1974,medium,...`

- Source: Senate Appropriations Committee, *Department of Defense appropriations for fiscal year 1975, Part 3, Department of the Navy* (1974), p. 810. The table "FY 1973-75 Aircraft Procurement Program ($ in Millions)" reads: "S-3A (Anti-Submarine) VIKING 35 (496.9) 45 (463.8) 45 (483.4)". The three pairs are quantity and amount for FY1973, FY1974 and FY1975.
  - URL: https://www.govinfo.gov/content/pkg/CHRG-93shrg32383Op3/pdf/CHRG-93shrg32383Op3.pdf
- What it includes: the "total program" amount for the year's buy, divided by quantity. It covers flyaway and support. It does not include advance procurement bought in the next year's line. It is a then-year figure.
- Other figures:
  - FY1973 gives $14.2m (35 for $496.9m). FY1975 gives $10.7m (45 for $483.4m).
  - The Navy Fact File says "Unit Cost: $27 million" with no dollar year (archived 1997 to 2005, http://www.chinfo.navy.mil/navpalib/factfile/aircraft/air-s3.html). Wikipedia repeats it as "US$27 million (1974)", but the fact file does not give 1974. Not used.

### usn_sh-2f: SH-2F Seasprite

Row: `usn_sh-2f,11.81,USD,1982,medium,...`

- Source: Senate Appropriations Committee, *Department of Defense appropriations for fiscal year 1982, Part 4, Procurement/R.D.T.&E.* (1981), p. 444. The table "NAVY AIRCRAFT PROCUREMENT FY 1982 AMENDMENT ($ in millions)" reads: "SH-2F 18 212.6 20.0 5.4". The columns are quantity, net cost, advance procurement and initial spares.
  - Footnote 1 to "Net cost": "Includes Flyaway and support, minus prior year advance procurement."
  - The text says: "The fiscal year 1982 request as amended includes $212.6 million for the production of 18 aircraft".
  - The text also says: "In addition to the new SH-2F/LAMPS MK I aircraft included in the amended request". So these are new-build aircraft.
  - URL: https://www.govinfo.gov/content/pkg/CHRG-97shrg78119Op4/pdf/CHRG-97shrg78119Op4.pdf
- What it includes: flyaway and support. Initial spares are not included. It is a then-year budget request, not a contract price.
- Other figure: wikis give "US$16 million" with no source. Not used.

### usn_sh-3h: SH-3H Sea King

Row: `usn_sh-3h,6.4,USD,1997,low,...`

- Source: Navy Fact File, H-3 Sea King: "Unit Cost: $6.4 million". The page lists the SH-3H for anti-submarine warfare.
  - URL (archived 12 Jun 1997 and later): http://www.chinfo.navy.mil/navpalib/factfile/aircraft/air-sh3.html
- What it includes: not stated. The dollar year is not stated either. 1997 is the date of the earliest archived copy, so the figure could be in older dollars. Most SH-3Hs were rebuilt from older Sea Kings, so no new-build price exists.
- Searched without result: FY1975 and FY1982 Senate appropriations hearings (SH-3H appears only in operational text), and Hansard.
- Alternative: the existing `rn_sea_king_has5` row (£2.5m, 1982) could stand in by analogy. The HAS.5 carries more equipment.

### usn_ea-6b: EA-6B Prowler

Row: `usn_ea-6b,38.25,USD,1982,medium,...`

- Source: the same FY1982 table as the SH-2F, p. 444: "EA-6B 6 229.5 16.8 25.4".
  - The text reads: "The fiscal year 1982 request as amended includes $229.5 million for the production of six aircraft".
- What it includes: flyaway and support, without initial spares. Then-year dollars. This is the ICAP-era aircraft of the 1980s.
- Other figures from the FY1975 hearing table, p. 809: "EA-6B (Electronic Warfare) PROWLER 7 (129.3) 6 (103.0) 6 121.7". That gives $18.5m (FY1973), $17.2m (FY1974) and $20.3m (FY1975). Use `usn_ea-6b,17.17,USD,1974,medium` if the game's Prowler is a 1970s aircraft.
- Wikis give "$52 million" with no year. Not used.

### usaf_e-3a: E-3A Sentry

Row: `usaf_e-3a,82,USD,1977,high,...`

- Source: Senate Foreign Relations Committee, *Sale of AWACS to Iran* (1977). The hearing prints an "E3A/E2C Comparison Fact Sheet" by Robert G. Bell of the Library of Congress, dated 12 July 1977. It reads: "Unit cost: Program $125,600,000 ... Procurement $82,000,000".
  - Footnote: "Mar. 31, 1977, Selected Acquisition Report. (Assumes 28 AWACS program ...)"
  - URL: https://www.govinfo.gov/content/pkg/CHRG-95shrg96672/pdf/CHRG-95shrg96672.pdf
- What it includes: unit procurement cost from the Selected Acquisition Report (the DoD's cost report to Congress). Research and development are excluded. The programme unit cost, with development, is $125.6m. The same sheet gives the E-2C at $27.4m procurement.
- Other figures:
  - Iran's seven aircraft were priced at $1.229bn, which "includes fees attributable to spare parts, support equipment, site surveys, training, and R. & D. recoupment". Senator Culver: "this AWACS proposal would cost Iran $173 million per plane."
  - Culver also said: "We offered it to NATO, as I recall, for $60-70 million per unit".
  - The USAF fact sheet gives $270m in FY1998 dollars.

### usaf_f-4e: F-4E Phantom II

Row: `usaf_f-4e,3.71,USD,1970,high,...`

- Source: FRUS 1969-1976 vol E-4, doc 103, Nutter to Laird, 7 Dec 1970: "Under FMS, aircraft ordered before that date will bear an estimated flyaway unit price of $3.71 million". It adds: "Iran has been given an FMS unit cost estimate of $3.77 million, the average of these two prices for 73 aircraft."
  - URL: https://history.state.gov/historicaldocuments/frus1969-76ve04/d103
- What it includes: the flyaway price under Foreign Military Sales, the US government's arms export scheme. It is the price Iran was quoted. The price for orders after 31 Dec 1970 was $3.84m.
- Other figures:
  - FRUS on Greece (1970) gives "approximately $90 million per squadron", which includes more than aircraft.
  - Wikipedia gives "US$2.4 million" for FY1965 with no source checked. Not used.

### usaf_f-5e: F-5E Tiger II

Row: `usaf_f-5e,1.64,USD,1972,medium,...`

- Source: FRUS 1969-1976 vol XVII, doc 268, Tarr to Kissinger and Weinberger, 24 Nov 1972: "Finance the F-5E coproduction/coassembly project with $45.9 million in US grant funds (the flyaway cost of 28 F-5E's from US production)".
  - URL: https://history.state.gov/historicaldocuments/frus1969-76v17/d268
- What it includes: flyaway cost from US production, for Taiwan's programme. $45.9m divided by 28 is $1.64m.
- Other figures:
  - FRUS 1977-80 vol XIX doc 291 (Vance to Carter, 1977) puts 110 F-5Es for Pakistan at "$700-800 million for aircraft only". That is $6.4m to $7.3m each, which probably includes support.
  - The FY1975 Navy table, p. 810, has "F-5E (Trainer) FREEDOM FIGHTER ... 5 10.3", which is $2.06m each in FY1974.

### usmc_av-8a: AV-8A Harrier

Row: `usmc_av-8a,3.72,USD,1973,medium,...`

- Source: FY1975 Senate hearing table, p. 809: "AV-8A (V/STOL) HARRIER 30 (111.6) 12 (47.9)". These are FY1973 and FY1974.
- What it includes: the total programme amount for the year's buy, divided by quantity. It covers flyaway and support, in then-year dollars.
- Other figures:
  - FY1974 gives $3.99m (12 for $47.9m).
  - The two-seat TAV-8A gives $5.78m (8 for $46.2m in FY1974).
  - Hansard (21 Feb 1972) says values of the US order "are not normally disclosed".

### usaf_b-52g: B-52G Stratofortress

Row: `usaf_b-52g,7.69,USD,1959,high,...`

- Source: Marcelle Size Knaack, *Post-World War II Bombers 1945-1973* (Office of Air Force History, 1988), p. 281: "Flyaway Cost Per Production Aircraft $7.69 million. Airframe, $5,351,819; engines (installed), $1,427,611; electronics, $66,374; ordnance, $6,809; armament (and others), $840,000."
  - URL: https://media.defense.gov/2010/May/26/2001330264/-1/-1/0/AFD-100526-026.pdf (read from the Wayback Machine copy of 11 May 2017)
- What it includes: flyaway cost. The aircraft were accepted in FY1959 to FY1961, so 1959 is the first year of deliveries.
- Harpoon conversion: not found. Sources say 30 B-52Gs were modified to carry Harpoon by mid-1985, at Loring and Andersen. Nothing found gives a cost.
  - Searched: GAO MASAD-82-30 (B-52 modifications), Air Force Magazine's "Modernization Through Modification" (Oct 1987, gives only $8.6bn for all B-52 modifications), govinfo hearings 1981-86, and the FY1982 Senate appropriations hearing.

## British, French and Australian aircraft

### rn_lynx_has2: Westland Lynx HAS.2

Row: `rn_lynx_has2,20.7,FRF,1979,medium,...`

- Source: French Senate, report no. 77 (1978-79), annex 8, French Navy aircraft budget: "Quatorze hélicoptères de lutte anti-sous-marine « Lynx » . . 290" (millions of francs). In English: fourteen anti-submarine Lynx helicopters, 290 million francs. Spares are a separate line: "Rechanges 425".
  - URL: https://www.senat.fr/rap/1978-1979/i1978_1979_0077_08.pdf
- What it includes: the programme authorisation for 14 French Navy Lynx, which are the same naval Lynx as the HAS.2. Spares are excluded. It is not a flyaway price.
- Other figures:
  - Report no. 68 (1976-77) gives "120 millions de francs au programme WG 13 Lynx" for a second order of 8. That is about 15 MFRF each in 1977. URL: https://www.senat.fr/rap/1976-1977/i1976_1977_0068_07.pdf
  - Hansard, 5 Mar 1982: "The estimated unit cost of a Lynx helicopter for the Army was £2.1 million at September 1980 prices." URL: https://api.parliament.uk/historic-hansard/written-answers/1982/mar/05/lynx-helicopters
  - Hansard, 22 Apr 1985, gives "army Lynx £3 million" as a unit production cost at 1984-85 prices.
  - If FRF cannot be used, a GBP row by analogy is possible: `rn_lynx_has2,2.1,GBP,1980,low,Army Lynx unit cost (Hansard 5 Mar 1982); the naval Lynx carries more equipment`.

### rn_wasp_has1: Westland Wasp HAS.1

Row: `rn_wasp_has1,0.25,USD,1968,low,...`

- No figure for the Wasp was found. The row uses the Alouette III figure below. Both are light turbine helicopters of the same size and era.
- Hansard, 2 Mar 1964: "It is not the policy of Her Majesty's Government to disclose the purchase price of arms orders."
- Two New Zealand newspaper reports turned up in searches but could not be opened, because Papers Past blocks automated reading:
  - Christchurch Press, 29 Jan 1966: about £250,000 for two Wasps, spares included.
  - Christchurch Press, 3 Jul 1969: about NZ$550,000 for one Wasp with spares.
  - Opening them in a browser could give a Wasp row.

### rn_wessex_has3: Westland Wessex HAS.3

Row: `rn_wessex_has3,0.259,A£,1962,low,...`

- Source: Australian Aviation, "Aircraft of the ADF no. 7: Westland Wessex": "The order for 27 helicopters was placed on April 4 1962, and the project cost, including spares, was $14m (then £7m)."
  - URL: https://australianaviation.com.au/1996/01/aircraft-of-the-adf-n7-westland-wessex/
- What it includes: the whole project, spares included. The Wessex 31 is an export version of the HAS.1, not the HAS.3. Hence low confidence.
- No new-build or conversion cost for the HAS.3 was found in Hansard.

### rn_nimrod_mr1: Nimrod MR1

Row: `rn_nimrod_mr1,12,GBP,1985,low,...`

- Source: Hansard, 22 Apr 1985, unit production costs at 1984-85 outturn prices: "Nimrod MR Mk 2 £12 million". The existing `rn_nimrod_mr2` row uses this figure.
  - URL: https://api.parliament.uk/historic-hansard/written_answers/1985/apr/22/equipment-costs
- What it includes: a unit production cost for the MR2. The MR2 is a converted MR1, so this stands in for the MR1.
- Other figures:
  - Hansard, 1 Jul 1981: "the unit cost for conversion of Nimrod MR 1 aircraft to MR 2 standard is £6.5 million at September 1980 prices."
  - Hansard, 18 Nov 1968: "Capital Cost per Squadron £ million ... Nimrod 26.5". The number of aircraft in a squadron is not given.
  - Hansard, 9 Dec 1974, gives £442m at Sep 1973 prices for eight extra Nimrods. That is £55m each, which is out of line with every other figure and may be a misprint. Not used.

### raf_gr1: Harrier GR.1

The game's raf_gr1 is the Hawker Siddeley Harrier GR.1, not the Tornado GR1.

Row: `raf_gr1,2.8,USD,1968,medium,...`

- Source: Aviation Week & Space Technology, 29 January 1968, reprinted online: "Price is $2.8 million each." The maker gave it for export sales "after a British Royal Air Force order for 60 is filled."
  - URL: https://aviationweek.com/defense-space/first-production-hawker-siddeley-harrier-1968
- What it includes: a maker's quoted export price. It does not say what support is in it.
- Other figures:
  - Hansard, 1 May 1968: the unit cost was not given; "Negotiations with the contractors are still in progress." https://api.parliament.uk/historic-hansard/written-answers/1968/may/01/harrier-aircraft-cost
  - Hansard, 24 June 1968: no price agreed yet; 120 Harriers would cost about one-eighth less each than 60.
  - The AV-8A, its US export version, cost $3.72m in FY1973 (usmc_av-8a in costs.csv).

### rn_canberra: English Electric Canberra

Row: `rn_canberra,0.294,GBP,1957,medium,...`

- Source: FlightGlobal, "50 years ago", 20 Feb 2007, reprinting Flight of February 1957: "Close on the heels of the £20m Indian Government contract for 68 English Electric Canberras came an announcement on February 13 that Venezuela had ordered Canberra Mk 8 bombers and Mk 4 dual-control trainers to the value, including spares, of $10m (over £3.5m)."
  - URL: https://www.flightglobal.com/50-years-ago-20-february-2007/72105.article
- What it includes: an export contract total divided by 68. The order mixes bomber, reconnaissance and trainer versions. The source does not say whether spares are included.
- The Venezuelan order gives no aircraft count, so it is not used.

### fr_f1c: Mirage F1C

Not found. Keep the existing `fr_mirage_f1` row.

- Washington Post, 31 Jan 1978: "Spain had decided to buy 48 French F1 Mirage warplanes in an $800 million deal". The deal includes co-production in Spain and helicopters, so it gives no clean unit price.
- The French Senate's 1974-75 figure of 847.7 MFRF mixes new orders with deliveries.
- A search summary says the Washington Post of 13 Jan 1977 gave Egypt's F1s at "more than $8 million" each. The page could not be opened, so this is unconfirmed.

### fr_alouette_III: Alouette III

Row: `fr_alouette_III,0.25,USD,1968,medium,...`

- Source: CIA memo ER IM 72-151, "Recent Trends in South African Arms Procurement", Oct 1972. The table reads "1968 8.0 32 Alouette helicopters" and "1970 2.0 ... 8 Alouette helicopters". The text reads: "About $8 million worth of Alouette helicopters were obtained in 1968".
  - URL: https://www.cia.gov/readingroom/document/cia-rdp85t00875r001700040034-9
- What it includes: contract value divided by quantity. It may include spares.
- Other figure: Dáil Éireann, 11 Jun 1963, three Irish Alouette IIIs: "the total cost of the helicopters, spare parts and basic training courses is estimated not to exceed £230,000."

### fr_sa-321: SA 321 Super Frelon

Row: `fr_sa-321,1.0,USD,1967,medium,...`

- Source: the same CIA memo. The table row reads "1967 16.0 16 Super Frelon helicopters".
- What it includes: contract value divided by 16. It may include spares.
- Other figure: Heli Archive, a secondary source without citations, gives "about 1.25 million USD".

### raaf_f-111c: F-111C

Row: `raaf_f-111c,10.87,AUD,1973,medium,...`

- Source: Australian House of Representatives Hansard, 15 Apr 1980, answer by Defence Minister Killen to question 5070: "The final cost of the F111C aircraft acquisition program is estimated at $260.963 million."
  - URL: https://historichansard.net/hofreps/1980/19800415_reps_31_hor118/
- What it includes: the whole programme for 24 aircraft. The same answer says the 1963 estimate covered "the average unit cost of development and production ... one year's initial spares, spare engines, associated handling equipment, training aids and the initial and operational training of crews". It is a programme unit cost, not flyaway. Spending ran over many years, so 1973 is the delivery year.
- Other figures:
  - Senate Hansard, 23 Aug 1972, gives an estimate of "$A302m, that is, $US344m".
  - Wikipedia gives "US$5.21 million per aircraft", citing Lax (2010). That book was not read.

### ran_a-4g: A-4G Skyhawk

Row: `ran_a-4g,0.92,A£,1965,medium,...`

- Source: Australian Aviation, "Heinemann's Hotrod" (2018): "Minister for the Navy, Fred Chaney, announcing on October 26 1965 that 10 Douglas A-4E Skyhawks would be acquired for the RAN at a cost of £9.2 million."
- What it includes: not stated. The 10 aircraft include 2 TA-4G trainers. Another Australian Aviation item gives "$18.4m", which is the same sum in decimal dollars.
- The 1970 order of 10 more is combined with the Trackers (A$69.157m, Senate Hansard 30 Oct 1970), so it cannot be split.

## Air defence and bases

### usa_mim-23_launcher: HAWK battery

Row: `usa_mim-23_launcher,30,USD,1979,high,...`

- Source: FRUS 1977-80 vol XVIII, doc 32, State Department telegram to the US embassy in Bahrain, 30 Oct 1979:
  - "One Hawk battery of six launchers costs about dols 30 million."
  - "Each missile costs dols 135,000."
  - "We believe that the total package cost could reach dols 70-100 million".
  - URL: https://history.state.gov/historicaldocuments/frus1977-80v18/d32
- What it includes: one battery of six launchers with its radars. Missiles are priced separately, so they are probably not in the $30m. Training and support are extra.
- Other figures:
  - FRUS 1969-76 vol E-9 pt 2 doc 176 (Jordan, 30 Mar 1976): "Fourteen Hawk batteries and 36 Vulcans would cost $456.5 million" and "Nine Hawk batteries with 36 Vulcans would cost $348.5 million". The difference gives about $21.6m a battery in 1976, probably with missiles.
  - JTA, 14 Jul 1975: "14 batteries of 'Hawk' ground-to-air missiles costing $260 million".
  - JTA, 1 Jul 1963: Israel's battalion of four batteries for "$25,000,000", with missiles.

### raf_rapier_launcher: Rapier fire unit

Row: `raf_rapier_launcher,19.9,CHF,1980,medium,...`

- Source: Swiss Nationalrat debate on the 1984 arms programme, 20 Sep 1984, Amtliches Bulletin pp. 1140-41:
  - "Im Jahre 1980 bewilligten die eidgenössischen Räte einen Kredit von 1,19 Milliarden Franken für ein neues Lenkwaffensystem". In English: in 1980 parliament approved a credit of 1.19 billion francs for a new missile system.
  - "diese 60 Rapier kosten ohne Teuerung immerhin 1,2 Milliarden Franken". In English: these 60 Rapier cost 1.2 billion francs before inflation.
  - The credit was priced "aufgrund des Preisstandes vom Dezember 1980 und des Pfundkurses von Fr. 3.80". In English: at December 1980 prices and 3.80 francs to the pound.
  - URL: https://entscheidsuche.ch/docs/CH_VB/CH_VB_001_84-012_1984-09-20.pdf
- What it includes: the whole Swiss purchase divided by 60 fire units. It almost certainly includes missiles, training, spares and Swiss work. At 3.80 francs to the pound it is about £5.2m a fire unit. Treat it as an upper bound for the launcher alone.
- Other figures:
  - Hansard refuses unit costs (8 Mar 1982 c328W).
  - The USAF buy for UK bases was worth "£140 million" to British industry (Hansard 25 Feb 1981). No source read gives the number of fire units, so no unit price comes from it.

### fr_sam_roland_launcher: Roland launcher vehicle

Row: `fr_sam_roland_launcher,6.6,USD,1982,low,...`

- Source: House Armed Services Committee, *Status of Army Air Defense Planning*, H.A.S.C. No. 96-57 (1980), Roland table, p. 7. FY1981 budget plan: FY1982 "$M 500.3, Missiles 1230, Fire Units 51"; FY1983 "108.9, 824, 0".
  - URL: https://www.govinfo.gov/content/pkg/CHRG-96hhrg69032O/pdf/CHRG-96hhrg69032O.pdf
- How it is worked out: FY1983 buys missiles only, at about $132,000 each. Taking 1,230 missiles at that rate out of FY1982 leaves $337.9m for 51 fire units, or $6.6m each in then-year dollars.
- Why low: the same method gives $5.5m to $12.5m in other years. This is the US Roland, built under licence, not a French or German vehicle.
- No stated price for one fire unit was found, and no German, French or export price.

### nato_small_airbase: new military airbase

Row: `nato_small_airbase,475,USD,1980,medium,...`

- Source: JTA, 11 Jun 1980, on Ovda and Ramon, two airbases US firms built in the Negev after Camp David: "the project will cost $90 million less than the estimated $1.04 billion budget approved by the U.S. Congress."
  - URL: https://www.jta.org/1980/06/11/archive/u-s-firms-will-earn-profit-from-negev-air-base-project
- Supporting source: Defense Secretary Brown to President Carter, 16 Dec 1978, FRUS 1977-80 vol IX doc 159: "$988 million for operational facilities" plus "$57 million for necessary ... but non-mission essential facilities ... for a total of $1.045 billion".
  - URL: https://history.state.gov/historicaldocuments/frus1977-80v09Ed2/d159
- What it includes: two complete new main bases with runways, hardened shelters, fuel and housing. They are not small bases, so the figure is high for a small field.
- Other figure: RAF Mount Pleasant in the Falklands. Hansard, 25 Jun 1986: "The latest estimated cost of Mount Pleasant airport is £307 million plus £10 million for navigational aids supplied by the MOD." URL: https://api.parliament.uk/historic-hansard/written_answers/1986/jun/25/mount-pleasant-airport. Possible row: `nato_small_airbase,307,GBP,1986,high,(Hansard 25 Jun 1986 c239W)`.
- Not found: a figure for one NATO collocated operating base, an allied airfield prepared to take US aircraft in war. GAO C-ID-83-1 gives only a $240m programme total.
