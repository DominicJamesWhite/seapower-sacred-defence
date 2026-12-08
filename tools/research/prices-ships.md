# Ship prices: research notes

This file has sourced prices for 13 vessels. Each has a proposed row for `tools/costs.csv`, or "not found" if no source was good enough. Amounts are in millions, in the currency and year of the source.

Prices were found for 8 vessels. No price was found for 5.

## Proposed rows

```
fgs_ptg_tiger,35,DEM,1970,medium,fixed price per boat without missiles; order about 850m DM for 20 (s46-fuchs.net crew chronicle via de.wikipedia)
ins_ptg_saar_4,10,USD,1973,medium,lead ship Reshef; shipyard director general (JTA 5 Feb 1973)
fr_ss_daphne,8,ZAR,1967,medium,R24m for three South African boats; contract of 10 Apr 1967 (Wessels via Die Volksblad 11 Apr 1967)
rn_ss_oberon,2,GBP,1960,medium,"something like £2 million apiece" for conventional submarines then building (Hansard 30 Nov 1960)
fgs_ss_type_209-1200,41.2,DEM,1969,medium,DM 82.43m for two (Salta and San Luis) including interest (Argentine Decreto S 3379/1969)
wp_ss_kilo,61.5,USD,1984,medium,export price of Romania's Delfinul (Project 877E) (Jurnalul National 2007)
usn_msc_adjutant,2.99,USD,1952,medium,FY1953 programme $59.8m for 20 auxiliary motor minesweepers (H. Rept. 82-1681 2 Apr 1952)
usn_mso_aggressive,4.97,USD,1952,medium,FY1953 programme $49.7m for 10 minesweepers (H. Rept. 82-1681 2 Apr 1952)
```

The conversion table needs two new currencies:

- DEM, for the Tiger and the Type 209.
- ZAR, for the Daphné.

## Not found

- wp_ptg_komar (Project 183R Komar)
- ir_ptg_combattante_II (Kaman class)
- wp_ss_foxtrot (Project 641)
- plan_ss_romeo (Type 033)
- wp_msc_T43 (Project 254)

---

## 1. wp_ptg_komar: Project 183R Komar

**Not found.**

Searches made:

- ru.wikipedia, ru.ruwiki (blocked), rusarmy.com and cmboat.ru pages on Project 183R. None gives a cost.
- Russian searches for the cost of a 183R boat in roubles ("стоимость", "тыс. рублей").
- en.wikipedia Komar page. It has no cost.
- CIA reading room searches for Komar export values to Egypt, Indonesia and Cuba. None found.

A US archive fragment gives "about $4 million" a ship. It concerns boats for South Korea to counter North Korean Osa and Komar boats, not the Komar itself, so it is not used. Source: https://www.archives.gov/files/declassification/iscap/pdf/2011-102-doc-1-part-14.pdf

## 2. ir_ptg_combattante_II: La Combattante II for Iran (Kaman class)

**Not found.**

Searches made:

- English, French and German searches of the NYT, Washington Post, UPI and Le Monde for the 1974 CMN contract value.
- en.wikipedia pages for the class and each ship.
- Forecast International.
- CIA Weekly Summary Special Report of 7 Jun 1974. It names the six boats ordered but gives no price.
- USNI Proceedings chronology for 1974 (blocked).

The boats were ordered in two groups of six, on 19 Feb 1974 and 14 Oct 1974. The missiles were bought under a separate contract.

The Tiger (vessel 3) is a near-identical CMN hull from the same yard, ordered three years earlier. It could serve as the starting point for a low-confidence estimate. No row is proposed here.

## 3. fgs_ptg_tiger: Type 148 Tiger

```
fgs_ptg_tiger,35,DEM,1970,medium,fixed price per boat without missiles; order about 850m DM for 20 (s46-fuchs.net crew chronicle via de.wikipedia)
```

Currency: DEM, as the source gives it.

Source: the chronicle of the S46 Fuchs crew association. de.wikipedia's Tiger-Klasse article cites it as footnote 3. https://web.archive.org/web/20070929041429/http://www.s46-fuchs.net/z_chronik_4.htm

Quote: "Das Gesamtauftragsvolumen betrug rund 850 Millionen DM, d.h. je Boot 35 Millionen DM Festpreis zuzüglich 8 Millionen DM für die Flugkörper (43 Millionen DM pro Boot)."

This means the whole order was about 850m DM. Each boat had a fixed price of 35m DM, plus 8m DM for its missiles, making 43m DM a boat. The chronicle dates the final contract to 18 Dec 1970. It was signed between the German procurement office (BWB) and the French naval construction directorate (DTCN). The French state was prime contractor.

What it includes:

- The 35m DM is the fitted boat. It leaves out the Exocet rounds, as the price list requires.
- The figure matches the order total: 20 boats at 43m DM is 860m DM.

Why medium: the source is a veterans' site, not an official record.

Other figure: schnellboot.net says CMN's tender quoted "einen Stückpreis von DM 20.000.000,00" (20m DM a boat). That was the bid, not the signed contract, so it is not used. https://schnellboot.net/de/bundesmarine-deutsche-marine/schnellboote/typ-148-tiger-klasse/vorlage/index.php

## 4. ins_ptg_saar_4: Sa'ar 4 (Reshef)

```
ins_ptg_saar_4,10,USD,1973,medium,lead ship Reshef; shipyard director general (JTA 5 Feb 1973)
```

Sources:

- JTA, 5 Feb 1973: "The 415-ton boat took three years to plan and build and cost $10 million." Israel Livertovsky, director general of Israel Shipyards, gave the figure. https://www.jta.org/archive/new-missile-boat-to-be-launched
- JTA, 20 Feb 1973: "The $10 million missile boat Reshef". https://www.jta.org/archive/first-israel-built-warship-launched
- Detroit Jewish News, 9 Feb 1973, gives "$10,000,000". https://digital.bentley.umich.edu/djnews/djn.1973.02.09.001/16

What it includes: this is the builder's cost for the lead ship. No source says whether Gabriel missiles are included. Flag it.

Why medium: it is a press figure for a lead ship, and its contents are unclear. It could be rated high, since it is a cited figure for this exact class.

No prices were found for South Africa's Israeli-built boats or for Chile's purchases. Potgieter (2004, Scientia Militaria 32(1)) covers the South African build but gives no money figures.

## 5. wp_ss_foxtrot: Project 641 Foxtrot

**Not found.**

Searches made:

- ru.wikipedia "Подводные лодки проекта 641". It has no cost.
- en.wikipedia Foxtrot page. It has no cost, and no price for the exports to India, Libya or Cuba.
- Russian searches for the build cost in roubles. They found only modern museum and scrapping prices.
- Indian sources on the 1965 deal. Payment was in rupees, but no price is given.
- CIA reading room searches.

The CIA estimated about 41 million old roubles (4.1m new roubles) for the smaller W-class (Whiskey) submarine (CIA/RR RA 59-19, December 1959). That is a different class, so no row is proposed. It could be the starting point for a low-confidence estimate by analogy if one is wanted. Source: https://www.cia.gov/readingroom/print/628467

## 6. plan_ss_romeo: Type 033 Romeo

**Not found.** No published build cost exists, as expected.

Searches made:

- Egypt's purchase of four Chinese boats in 1982–84, in press reports, CIA documents and Proceedings for March 1983. GlobalSecurity and USNI blocked access.
- Chinese searches for "033型潜艇 造价" (Type 033 submarine cost).

The Tacoma Boat refit of Egypt's Romeos cost USD 116m in 1988. That is a refit, not a purchase price, so it is not used.

## 7. fr_ss_daphne: Daphné class

```
fr_ss_daphne,8,ZAR,1967,medium,R24m for three South African boats; contract of 10 Apr 1967 (Wessels via Die Volksblad 11 Apr 1967)
```

Currency: ZAR (South African rand), as the source gives it. The boats were built in France at Dubigeon-Normandie, Nantes.

Source: André Wessels, "Duikbote in die Suid-Afrikaanse Vloot: die eerste fase, 1970-2003 (1)", Journal for Contemporary History, University of the Free State, p. 189. https://journals.ufs.ac.za/index.php/jch/article/download/470/450/893

Quote: "drie van hierdie tipe duikbote vir die SAV sou bou. Die totale koste het R24 miljoen beloop." This means three boats would be built for the SA Navy, at a total cost of R24 million. Footnote 29 cites Du Toit pp. 267–8, the SA Navy Museum file, and Die Volksblad and The Friend of 11 April 1967.

What it includes:

- Training was a separate agreement, signed on 23 June 1967.
- The article covers the Simon's Town submarine base separately.
- So R24m is probably the boats alone. The source does not say whether spares or torpedoes are included.

Conflict: en.wikipedia dates the order to 10 February 1967 and says it included "training and infrastructure". It gives no price.

Searches without a usable result:

- French Senate budget reports for 1959–60, 1963–64 and 1964–65. They give programme totals but no price per boat.
- Pakistan's Hangor class and Portugal's Albacora class.

## 8. rn_ss_oberon: Oberon class

```
rn_ss_oberon,2,GBP,1960,medium,"something like £2 million apiece" for conventional submarines then building (Hansard 30 Nov 1960)
```

Sources:

- Hansard, HC Deb 30 Nov 1960. Mr Paget said of "these old-type submarines now being built" that "they cost something like £2 million apiece". Porpoise and Oberon boats were then building. https://api.parliament.uk/historic-hansard/commons/1960/nov/30/submarines
- Hansard, HC Deb 18 May 1965 vol 712 c191W. Four Oberons for Australia and three for Canada: "The approximate value of these orders is £28 million." That is £4.0m a boat. https://api.parliament.uk/historic-hansard/written-answers/1965/may/18/oberon-class-submarines
- The Christchurch Press of 29 Jan 1963 (Papers Past) gives £4,480,000 each for Australia's first four boats. navyhistory.au gives "$9 million per submarine", which matches 4.48m Australian pounds (about £3.6m sterling). The Papers Past page was blocked, so the article itself was not read; the figure comes from a search snippet. https://navyhistory.au/development-of-the-australian-submarine-force/3/
- Wikipedia, HMS Oberon (S09): "Oberon cost £2.43 million." It is marked "citation needed".
- en.wikipedia Oberon class: Canada's three boats cost C$40 million in 1963 (Ferguson p. 260).

Why this figure: the 1960 remark is about Royal Navy boats as built, which is what the game unit is. It is an MP's round figure, not an official answer. That is why it is medium, not high.

The export prices of about £3.6m–£4.0m are higher. They come from later years and probably include spares, support and the builder's margin. If a firmer figure is preferred, use `rn_ss_oberon,4.0,GBP,1965,medium,£28m for seven export boats for Australia and Canada (Hansard 18 May 1965)` and flag that it is an export order value.

Not found: the Navy Estimates line for Oberon. Hansard of 2 May 1962 says the cost appears in the Estimates for the year after completion, so the 1962–63 Navy Estimates would settle it.

## 9. fgs_ss_type_209-1200: Type 209/1200

```
fgs_ss_type_209-1200,41.2,DEM,1969,medium,DM 82.43m for two (Salta and San Luis) including interest (Argentine Decreto S 3379/1969)
```

Currency: DEM, as the source gives it.

Source: Argentine secret decree S 3379/1969 of 16 Jun 1969. It was published in the Boletín Oficial no. 32606 on 22 Mar 2013, p. 11. https://www.argentina.gob.ar/normativa/nacional/decreto-3379-1969-209784

Quote: "POR UN IMPORTE TOTAL DE OCHENTA Y DOS MILLONES CUATROCIENTOS VEINTINUEVE MIL CINCUENTA MARCOS ALEMANES (D.M. 82.429.050) INCLUIDOS INTERESES". This means a total of DM 82,429,050, interest included. The contract was with Ferrostaal and HDW for "DOS (2) SUBMARINOS DE MEDIA VELOCIDAD" (two medium-speed submarines). Salta and San Luis are Type 209/1200 boats.

What it includes:

- The figure includes interest on the financing, which makes it too high.
- It leaves out the cost of putting the boats together in Argentina. They were built in sections in Germany and assembled in Argentina.
- The published summary does not say whether spares, training or torpedoes are included. The annexes are not published.
- The first two effects pull in opposite directions, so the figure is used as it stands. Flag it.

Other figure, not used: South Korea paid USD 600m in 1987 for three 209/1200 boats, two of them licence-built in Korea. The source is the Corruption Tracker, a secondary site. https://corruption-tracker.org/case/south-koreas-mr-german-u-boat

## 10. wp_ss_kilo: Project 877 Kilo

```
wp_ss_kilo,61.5,USD,1984,medium,export price of Romania's Delfinul (Project 877E) (Jurnalul National 2007)
```

Sources:

- Jurnalul Național, 2007, "Delfinul, cu submarinul la reparat". https://jurnalul.ro/special-jurnalul/delfinul-cu-submarinul-la-reparat-105005.html
  - "Ruşii au cerut pe submarin 66 de milioane de dolari": the Soviets asked $66 million.
  - "s-a semnat contractul pe suma de 61,5 milioane de dolari": the contract was signed for $61.5 million.
  - "Submarinul a fost contractat in 1984 cu şantierul Gorki": contracted in 1984 with the Gorky yard. It was delivered in 1985–86.
- Newsweek România and en.wikipedia (Romanian submarine Delfinul, citing Adevărul of 20 Mar 2011) give the same $61.5m. https://newsweek.ro/actualitate/video-cum-a-ajuns-submarinul-delfinul-de-61500000-sa-fie-parcat-la-tarm-de-zeci-de-ani

What it includes: this is the export price of one new 877E. The article does not say whether torpedoes, spares or crew training were included. The first crew was trained in the USSR.

Why medium: it is a cited figure for this exact class. But it is an export price with unclear contents, and Soviet export prices did not follow home costs.

Conflicts:

- Profit.ro says $80m, paid entirely in food. No other source supports it. https://profit.ro/stiri/politic/galerie-foto-o-noua-promisiune-delfinul-singurul-submarin-al-romaniei-cumparat-de-la-urss-in-1985-ar-putea-fi-reparat-si-repus-in-functiune-apararea-vrea-si-sa-cumpere-alte-cateva-submersibile-18196812
- en.wikipedia's Kilo article gives "US$200–250 million" a unit. That is the 1990s and 2000s export price of Project 636, not 877 in the 1980s, so it is not used.

Not found: a rouble price for Soviet Navy boats. ru.wikipedia and Russian searches give none.

## 11. usn_msc_adjutant: Adjutant class (MSC)

```
usn_msc_adjutant,2.99,USD,1952,medium,FY1953 programme $59.8m for 20 auxiliary motor minesweepers (H. Rept. 82-1681 2 Apr 1952)
```

Source: House Armed Services Committee, H. Rept. 82-1681, 2 April 1952, p. 3. It is the report on H.R. 6140, the FY1953 shipbuilding programme. https://www.govinfo.gov/content/pkg/SERIALSET-11576_00_00-147-1681-0000/pdf/SERIALSET-11576_00_00-147-1681-0000.pdf

The table "Description of vessels in the program" lists "20 auxiliary motor minesweepers" at 6,640 tons and $59.8m. The text extraction scrambles the columns. The alignment was checked by confirming that each group adds up to its printed total:

- Mine warfare: 49.7 + 59.8 = 109.5.
- Warships: the six lines add up to 476.8.
- Amphibious: the three lines add up to 264.6.

332 tons a boat matches the 144-foot AMS, which was renamed MSC (Adjutant class) in 1955.

What it includes: a Navy budget estimate of the whole ship cost, not a contract price. No ammunition is included.

Cross-check: Foreign Relations of the United States 1952–54 vol. XIV pt 2, doc. 663 (14 Jul 1953) gives "$10.7 million for four coastal minesweepers" for Japan. That is about $2.7m each. https://history.state.gov/historicaldocuments/frus1952-54v14p2/d663

## 12. usn_mso_aggressive: Aggressive class (MSO)

```
usn_mso_aggressive,4.97,USD,1952,medium,FY1953 programme $49.7m for 10 minesweepers (H. Rept. 82-1681 2 Apr 1952)
```

Source: H. Rept. 82-1681, p. 3, as for vessel 11. The table lists "10 minesweepers" at 6,850 tons and $49.7m. 685 tons a ship matches the Aggressive class, which was still classed AM in 1952.

What it includes: a Navy budget estimate of the whole ship cost for the FY1953 programme. No ammunition is included.

Cross-check: Martinac of Tacoma won "contracts for four, 172-foot minesweepers, worth nearly $9 million" in August 1951. Early in 1953 it won "an additional five minesweepers for $8 million". That is $1.6m–$2.25m a ship for the builder's contract alone, which leaves out the engines, sweep gear and electronics the government supplied. It fits under the whole-ship estimate of $4.97m. Source: HistoryLink, citing the Tacoma News Tribune of 15 Aug 1951. https://www.historylink.org/File/22440

Not used:

- "$9 million (1955)" in the en.wikipedia Agile-class infobox. Its only source is a page called "Stats", and it is nearly twice the congressional estimate.
- "$3.5 million in 1951 [$1.6–$6.3 million 1951–1960]" from Dick Lewis's 102 Minesweepers site, via https://jwilliamcupp.name/Story/CombFlt.htm. It is secondary, and it is unclear whether it means the hull contract or the whole ship.

## 13. wp_msc_T43: Project 254 T-43

**Not found.**

Searches made:

- ru.wikipedia "Тральщики проекта 254". It has no cost.
- Badyakin's history of the Kerch Kamysh-Burun yard, the main T-43 builder. It mentions falling unit costs but gives no figure. https://mil.sevhome.ru/voenistor/crimcouldwar/a-badjakin-kerch-tralshhiki-kamysh-burunskogo-zavoda/
- Russian searches for the cost in roubles.
- CIA reading room searches for T-43 construction cost. The CIA documents found mention the class only in shipyard sightings.
