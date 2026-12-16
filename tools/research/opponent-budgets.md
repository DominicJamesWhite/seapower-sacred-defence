# Opponent navy budgets for doctrine force ratios

Each ratio is the opponent navy's yearly spending divided by the planning navy's, in the same year and in US dollars of that year. Where no spending was found, the ratio uses full-load tonnage and says so. Planner figures come from `basis-budgets.md` unless a row says otherwise.

Most opponent budgets here are weak. Only the US Navy figures are direct budget figures. Soviet figures are CIA dollar-cost estimates. Most other navies are a navy share times the country's SIPRI defence total. Where spending and tonnage disagree by a factor of 3 or more, the table gives both.

## Methods

- **US Navy**: Department of the Navy total obligational authority (TOA), current dollars. TOA is the money available for programmes in that year. It includes the Marine Corps, carrier aviation and ballistic-missile submarines. Source: DoD Comptroller, *National Defense Budget Estimates for FY 2017* (Green Book), table 6-3, pages 95–96. Strength: good.
- **Whole Soviet Navy**: 20% of the CIA's dollar cost of all Soviet defence.
  - The 20% is the Navy's share of the Soviet defence budget in roubles. Source: NIE 11-15-82/D, March 1983, paragraph 28, reprinted in Newport Paper 19, pages 132–133.
  - The dollar totals come from CIA, *A Comparison of Soviet and US Defense Activities, 1972–81* (February 1983) and *1976–85* (SOV 86-10028, May 1986), table A-2.
  - This is the method `basis-budgets.md` uses for the Soviet planner rows.
- **Soviet general-purpose naval forces**: the CIA's own naval mission line, from the same two reports. It covers surface ships, attack and cruise-missile submarines, anti-submarine aircraft, amphibious ships and auxiliaries. It leaves out ballistic-missile submarines, and the US line leaves out carriers.
- **Converting CIA constant dollars to dollars of the year**: the US GDP price index (FRED series GDPDEF, annual average of the quarters, 2017 = 100): 1977 31.14, 1980 39.37, 1981 43.10, 1982 45.76, 1984 49.26. Source: https://fred.stlouisfed.org/data/GDPDEF.txt
- **Other countries**: SIPRI military expenditure, current US dollars, which uses SIPRI's yearly average exchange rates. Source: https://www.sipri.org/sites/default/files/SIPRI-Milex-data-1949-2024_2.xlsx, sheet "Current US$". Navy shares are listed in each section.
- **Tonnage**: *Defense of Japan* white papers, appendix 3, "主要各国兵力一覧" (main forces by country), from Jane's. These totals include auxiliaries. The address pattern is https://www.clearing.mod.go.jp/hakusho_data/1983/w1983_9103001.gif (change the year).

## Soviet Navy spending by year

| Year | CIA Soviet defence total | Navy at 20%, in dollars of the year | General-purpose naval forces, dollars of the year |
|---|---|---|---|
| 1977 | $212bn (1984 $) | **$26,800M** (cross-check with the 1981 $ series: $25,600M) | $10,300M |
| 1980 | $182.6bn (1981 $) | **$33,400M** | $14,400M |
| 1981 | $184.7bn (1981 $) | **$36,900M** | $16,200M |
| 1982 | $229bn (1984 $) | **$42,500M** | about $14,900M |
| 1984 | $236bn (1984 $) | **$47,200M** | $16,000M |

- The CIA's own naval comparison, using the general-purpose lines, has the Soviet Union ahead in 1977 (16 against 14, in 1984 $) and behind by 1982 (16 against 19) and 1984 (16 against 21).
- Ballistic-missile submarines cost a further $5–6bn a year in 1984 $.
- About 45% of Soviet general-purpose naval investment went to submarines in 1972–81. US general-purpose submarines took 25% (CIA 1972–81 report, page 68).

## 1. US Navy, 1982, against the USSR (bastion defence and anti-carrier strike)

- **US Navy FY1982**: $68,034M. Strength: good.
- **Ratio**: 68,034 ÷ 45,000 (the Soviet planner figure in `basis-budgets.md`) = **1.51**. Against this file's own 1982 Soviet figure of $42,500M, it is 1.60.
- **Tonnage cross-check, *Defense of Japan* 1982** (Jane's 1981–82): US 5.69 Mt against USSR 5.85 Mt, a ratio of 0.97.
- **CIA general-purpose lines, 1982**: 19 ÷ 16 = 1.19. This understates the US Navy, because its carriers count under tactical air.
- **Atlantic share**: the share Soviet planners expected to face in the Atlantic and Norwegian Sea was **not found** as a number.
  - NIE 11-15-82/D says only that the Soviets expected carrier groups to attack through the Norwegian Sea, the North Sea and the eastern Mediterranean.
  - US commanders' war plans in the mid-1980s asked for 22 carrier groups, 10 of them for Europe (Newport Paper 19, page 71).
  - The US Second Fleet in January 1981 had 160 of 344 major ships, or 47% (Collins, CRS 81-233S, table 30).
  - 47% × $68,034M = $31,600M. That is **0.70** of the Soviet Navy budget. Strength: weak, because the share counts ships.
- **Fix**: look for the expected carrier count in NIE 11-15-84 or later, or in reports on the Soviet Okean exercises.

## 2. Sixth Fleet, about 1975, against the Fifth Eskadra (forward presence)

- **US Navy FY1975**: $27,962M. Strength: good.
- **Sixth Fleet share**:
  - About 48 ships at the start of October 1973 and about 60 at the peak, out of 641 active US ships in 1973. That is 7.5% to 9%.
  - Sources: PRI, 26 October 2012, https://theworld.org/stories/2012-10-26/little-known-us-soviet-confrontation-during-yom-kippur-war; FAS, https://nuke.fas.org/guide/russia/agency/mf-med.htm; GlobalSecurity ship force levels, 1970 page.
  - Strength: weak.
- **Sixth Fleet spending**: 7.5%–9% × $27,962M = $2,100M–2,500M.
- **Ratio against the whole Soviet Navy** ($25,000M in 1975, from `basis-budgets.md`): **0.08–0.10**.
- **Tonnage proxy**: the Seventh Fleet, a similar two-carrier fleet, was 600,000 t in the 1976 *Defense of Japan*, against a US total of 5.39 Mt in mid-1977. That is 11%, which gives 0.12.
- **Fifth Eskadra tonnage**: **not found**. It averaged about 50 ships from 1971, rising from 52 to about 95 in October 1973.
- **Note**: a ratio of the Sixth Fleet to the Fifth Eskadra alone would need the Fifth Eskadra's share of the Soviet budget. That share was not found.

## 3. Soviet Navy, 1977 and 1984, against the USA

- **1977**: whole navy $26,800M.
  - General-purpose naval forces: $10,300M.
  - Submarines: 45% × $10,300M = **$4,650M**. Strength: weak to fair, because it applies an investment share to all costs.
- **1984**: whole navy **$47,200M**. Strength: fair.
- **Row 4 (sea control, USA 1977)**: 4,650 ÷ 36,353 = **0.13**.
  - Tonnage cross-check: Soviet non-ballistic submarines were 788,000 t surfaced in January 1980 (Navypedia "World navies yesterday" 1980, https://myownonpmirror.com/retro_view/1980/soviet_union_1980.html). The US total was 5.39 Mt in mid-1977. That gives 0.15.
- **Row 5 (Forward Maritime Strategy, USA 1984)**: 47,200 ÷ 80,553 = **0.59**.
  - CIA general-purpose lines: 0.76.
  - Tonnage, 1983 *Defense of Japan*: USSR 6.02 Mt against US 6.00 Mt, a ratio of 1.0.

## 4. Soviet fleets as a share of the Soviet Navy

**Northern Fleet, 1981**

- Tonnage: **not found**.
- Major-ship share from NIE 1982: 256 of 647, or 39.6%.
- Spending: 39.6% × $36,900M = **$14,600M**. Strength: weak, because the share counts ships.
- Against the UK (row 7, $7,280M): **2.0**.
  - Tonnage cross-check: 39.6% × 5.77 Mt = 2.28 Mt, against the Royal Navy's 1.07 Mt (1981 *Defense of Japan*). That gives 2.1.
- Against Norway (row 10, $381M): **38**. The Norwegian figure is a manpower share, so this ratio is weak.

**Baltic Fleet, 1982–84**

- Share of tonnage or money: **not found**.
- A 1979 US Army student paper (DTIC ADA070802, McConnell, figure 13) has a 1978 table of ships by fleet. Its scanned text cannot be read.
- Fix: read that table from the PDF image, or take fleet tables from DoD *Soviet Military Power* 1983–85 in a clean scan.

**Pacific Fleet, 1980**

- 1.52 Mt of 5.01 Mt, or 30.3% (*Defense of Japan* 1980). Strength: good.
- Spending: 30.3% × $33,400M = **$10,100M**. Strength: fair.
- Against Japan (row 13, $2,090M): **4.8**. Against the Japanese floor of $1,559M it is 6.5. Tonnage gives 7.7.
- Against China (row 15, $2,590M): **3.9**. Tonnage gives 3.2.

## 5. Warsaw Pact Baltic, 1982

- **Not found.** No Baltic Fleet share was found, and SIPRI has no East German figures.
- Poland's navy was about $150M in 1982, from a manpower share (`basis-budgets.md`).
- Fix: get the Baltic Fleet share as in section 4, then add Poland and an East German total from ACDA's *World Military Expenditures and Arms Transfers*.

## 6. Danish and West German navies, 1983, against Poland

- **SIPRI 1983 totals**: West Germany $20,732M, Denmark $1,375M.
- **Navy shares**, as used in `basis-budgets.md` for 1982: West Germany 7.4% (manpower) to 10% (unchecked); Denmark 17.6%.
- **Navy spending**: West Germany $1,530M–2,070M, Denmark $242M. Total **$1,770M–2,315M**. Strength: weak.
- **Ratio against Poland**: against $150M (1982), **11.8–15.4**. Against the IISS 1979 figure of $247M, 7.2–9.4.
- **Tonnage**: West Germany 260,000 t (1983 *Defense of Japan*). Denmark and Poland are below the table's cut-off.

## 7. India and Pakistan

- **Pakistan Navy budget**: **not found** for any year. The only figure is a press claim that the navy gets about one tenth of defence, which is undated and weak.
  - 1971: 10% × $739M = **$74M**.
  - 1985: 10% × $2,144M = **$214M**.
- **Pakistan tonnage**: **not found**. Pakistan stays below the *Defense of Japan* cut-off, which means less than 144,000–160,000 t.
- **Row 16, 1971**: 74 ÷ (142 to 203) = **0.36–0.52**. Strength: weak.
- **Row 16, 1985**: 214 ÷ 946 = **0.23**. Strength: weak.
- **Indian Navy, 1983**:
  - Share 10.61% in 1982–83, from an NPS thesis, table 1, page 23, citing Roy-Chaudhury, *Sea Power and Indian Security*, pages 187–188. Text: https://archive.org/download/DTIC_ADA574434/DTIC_ADA574434_djvu.txt
  - Spending: 10.61% × SIPRI $6,831M = **$725M**. Strength: fair.
  - Tonnage: 190,000 t (1983 *Defense of Japan*).
- **Row 17, 1983**: 725 ÷ 199 = **3.6**. Strength: weak, because the Pakistani planner figure is weak.

## 8. Korea, 1987

- **Tonnage, *Defense of Japan* 1987, Korean peninsula map**:
  - South Korea: about 110,000 t (160 ships).
  - North Korea: about 72,000 t (520 ships).
  - US Seventh Fleet: about 700,000 t (70 ships).
  - Strength: good.
- **Row 18**: 1.53 by tonnage.
- **Row 18a**: (110,000 + 700,000) ÷ 72,000 = 11.3 by tonnage.
- **South Korean navy budget**: **not found**. SIPRI gives total defence of $6,041M.
- **Seventh Fleet spending**: 700,000 t of 6.12 Mt (US total, 1987 *Defense of Japan*), or 11.4%. 11.4% × $95,132M = **$10,850M**. Strength: fair.
- **Seventh Fleet against North Korea**: 10,850 ÷ 275 = about 40. Strength: weak, because the North Korean figure is a manpower proxy.

## 9. Israel against Egypt and Syria, 1973

- **Spending**: Israel $103M; Egypt $63M and Syria $4M, total $67M. All are manpower shares from `basis-budgets.md`. Strength: weak.
- **Tonnage**: Egypt about 42,100 t, Syria 2,621 t, total about 44,700 t. Israel about 7,100 t, or 11,800 t if an old destroyer and frigate still served.
  - Egypt sources: UK file DEFE 63/26, January 1973 order of battle, https://archive.org/download/the-egyptian-navy/DEFE%2063-26_djvu.txt; cross-checked against CIA NPIC PIR-029/75.
  - Syria: from the 1970 list, without its 1973 losses.
  - Strength: fair for Egypt, weak for Syria and Israel.
- **Row 19 (Israel plans against Egypt and Syria)**: spending 0.65, tonnage **3.8–6.3**.
- **Row 20 (Egypt and Syria plan against Israel)**: spending 1.54, tonnage **0.16–0.26**.
- The manpower shares fit badly here. Egypt had 12 submarines and 5 destroyers, which cost far more per sailor than missile boats. Tonnage is the better guide for these two rows.

## 10. Iraq and Iran

- **Iraqi navy, 1978**: 1.8% × $1,986M = **$36M**. The 1.8% is a manpower share. Strength: weak.
- **Iranian Navy, 1980**: 7.2% × $4,875M = **$351M**. The 7.2% is the 1979 manpower share, from before the purges. Strength: weak.
- **Tonnage, September 1980**: Iran about 23,100 t of warships, Iraq about 5,400 t.
  - Source: Razoux, *The Iran-Iraq War* (2015), pages 521–528, via Wikipedia, "Iran–Iraq War order of battle".
  - The Iraqi figure is a floor, because 209 t is the Osa I full load.
  - Strength: fair.
- **Row 21 (Iran 1978)**: spending 36 ÷ 587 = 0.06; tonnage (1980 lists) **0.23**.
- **Row 22 (Iraq 1980)**: spending 351 ÷ 54 = 6.5; tonnage **4.3**.

## 11. Chilean Navy, 1978 and 1980

- **Navy budget**: **not found**.
  - From 1973 the Copper Law gave the armed forces 10% of Codelco's copper export earnings. The services split it about equally. No yearly figures were found.
- **Defence totals (SIPRI)**: Chile $1,036M in 1978 and $1,787M in 1980.
- **Tonnage**: Chile is below the *Defense of Japan* cut-off. That puts it under 144,000 t in 1977 and under 164,000 t in 1979–80.
- **Row 23 (Argentina 1978)**:
  - Defence totals give 1,036 ÷ 3,104 = 0.33. This is not a navy ratio.
  - Tonnage gives less than 1.0.
- **Row 24 (Peru 1980)**:
  - Defence totals give 1,787 ÷ 949 = 1.9.
  - Tonnage gives less than 0.75.
  - The two measures disagree. SIPRI's Chilean total for 1980 probably includes arms imports paid from the Copper Law.
- **Fix**: read the Chilean navy's 1978–80 budget in the Ley de Presupuestos, or Chilean class tonnages in Jane's 1978–79.

## 12. Greek and Turkish navies, 1974

- **Spending**: Greece $97M and Turkey $90M. Both are manpower shares from `basis-budgets.md`. Strength: weak.
- **Tonnage of warships and submarines**: Greece about 59,800 t; Turkey 88,000–109,000 t.
  - Each is a 1970 Navypedia list plus ships transferred in 1970–74, from Malakasses, "The comparative strength of the Greek and Turkish navies", pages 192–195.
  - Strength: weak.
- **Turkey, mid-1977**: 180,000 t (1978 *Defense of Japan*, including auxiliaries). Greece is below the cut-off.
- **Row 27 (Turkey plans against Greece)**: spending 1.08, tonnage **0.55–0.68**.
- **Row 28 (Greece plans against Turkey)**: spending 0.93, tonnage **1.5–1.8**.

## 13. Soviet presence in the South Atlantic, 1970s

- **Ships**: a West Africa patrol, continuous from 1970. It is usually 1–2 surface combatants, 1 attack submarine, 1 amphibious ship, 1–2 minesweepers and 3–4 auxiliaries. Another CIA paper calls it "some five to seven warships".
  - Sources: CIA, *The Soviet Response to Instability in West Africa*, September 1985 (CIA-RDP86T00591R000300440002-2); CIA, *Soviet Strategic Interests in Angola* (CIA-RDP91B00874R000100030013-5).
  - Strength: good for ships, but the reports date from the 1980s.
- **Tonnage and spending**: **not found**.
- **Fix**: price the usual patrol with Navypedia class displacements once the ship classes are known, for example from Dismukes and McConnell, *Soviet Naval Diplomacy*.

## 14. Canada and Australia, about 1980, against Soviet general-purpose submarines

- **Soviet submarines, 1980**: 45% × $14,400M = **$6,500M**. Strength: weak to fair.
- **Ratio**: 6,500 ÷ 2,115 = **3.1**.
- **Tonnage**:
  - Soviet non-ballistic submarines: 788,000 t surfaced (1,012,000 t submerged), 366 boats, January 1980.
  - Canada: 175,000 t of all ships in mid-1977 (1978 *Defense of Japan*).
  - Australia: 64,700 t of warships and submarines, January 1980 (Navypedia 1980 mirror).
  - This gives 788,000 ÷ 239,700 = 3.3. Strength: weak, because the three totals cover different ships.

## Table

| # | Doctrine | Opponent figure | Planner figure | Measure | Ratio | Strength |
|---|---|---|---|---|---|---|
| 1 | Bastion defence (USSR 1982) | US Navy $68,034M | $45,000M | Spending | 1.51 | Fair |
| 1a | Bastion defence, Atlantic | US Second Fleet share 47% = $31,600M | $45,000M | Spending, share by ships | 0.70 | Weak |
| 2 | Anti-carrier strike (USSR 1982) | US Navy $68,034M | $45,000M | Spending | 1.51 | Fair |
| 3 | Forward presence (USSR 1975) | Sixth Fleet $2,100M–2,500M | $25,000M | Spending, share by ships | 0.08–0.10 | Weak |
| 4 | Sea control (USA 1977) | Soviet submarines $4,650M | $36,353M | Spending | 0.13 | Weak to fair |
| 5 | Forward Maritime Strategy (USA 1984) | Soviet Navy $47,200M | $80,553M | Spending | 0.59 | Fair |
| 7 | Eastern Atlantic anti-submarine (UK 1981) | Northern Fleet $14,600M | $7,280M | Spending, share by ships | 2.0 | Weak |
| 8 | Deterrent plus overseas (France 1980) | Soviet Navy $33,400M | $3,600M | Spending | 9.3 | Fair |
| 9 | Baltic approaches (West Germany + Denmark 1983) | Not found | $1,790M–2,340M | — | Not found | — |
| 10 | Northern flank coastal (Norway 1981) | Northern Fleet $14,600M | $381M | Spending | 38 | Weak |
| 11 | Neutral invasion defence (Sweden 1984) | Not found | $405M | — | Not found | — |
| 12 | Treaty-limited coastal (Finland 1981) | Not found | $50M | — | Not found | — |
| 13 | Sea-lane escort (Japan 1980) | Pacific Fleet $10,100M | $2,090M | Spending | 4.8 | Fair |
| 14 | Allied anti-submarine escort (Canada + Australia 1980) | Soviet submarines $6,500M | $2,115M | Spending | 3.1 | Weak |
| 15 | People's war at sea (China 1980) | Pacific Fleet $10,100M | $2,590M | Spending | 3.9 | Weak |
| 16 | Sea control and blockade (India 1971) | Pakistan Navy $74M | $142M–203M | Spending | 0.36–0.52 | Weak |
| 16a | Sea control and blockade (India 1985) | Pakistan Navy $214M | $946M | Spending | 0.23 | Weak |
| 17 | Submarine denial (Pakistan 1983) | Indian Navy $725M | $199M | Spending | 3.6 | Weak |
| 18 | Coastal guerrilla (North Korea 1987) | South Korean navy 110,000 t | 72,000 t | Tonnage | 1.53 | Good |
| 18a | Coastal guerrilla, with US | South Korea + Seventh Fleet 810,000 t | 72,000 t | Tonnage | 11.3 | Good |
| 19 | Electronic missile-boat war (Israel 1973) | Egypt + Syria about 44,700 t | 7,100 t–11,800 t | Tonnage | 3.8–6.3 | Fair to weak |
| 20 | Soviet-supplied missile-boat navy (Egypt + Syria 1973) | Israel 7,100 t–11,800 t | about 44,700 t | Tonnage | 0.16–0.26 | Fair to weak |
| 21 | Regional sea power (Iran 1978) | Iraq about 5,400 t (1980) | about 23,100 t (1980) | Tonnage | 0.23 | Fair |
| 22 | Gulf littoral (Iraq 1980) | Iran about 23,100 t | about 5,400 t | Tonnage | 4.3 | Fair |
| 23 | Regional carrier navy (Argentina 1978) | Chile under 144,000 t | 144,000 t | Tonnage, upper limit | Below 1.0 | Weak |
| 24 | Pacific coast submarine war (Peru 1980) | Chile under 164,000 t | 219,000 t | Tonnage, upper limit | Below 0.75 | Weak |
| 25 | Trade-protection anti-submarine (Brazil 1970s) | Soviet West Africa patrol, 5–7 warships | $593M–762M | Ship count only | Not found | — |
| 26 | Baltic landing force (Poland 1982–83) | West Germany + Denmark $1,770M–2,315M | $150M | Spending | 11.8–15.4 | Weak |
| 27 | Aegean island seizure (Turkey 1974) | Greece about 59,800 t | 88,000 t–109,000 t | Tonnage | 0.55–0.68 | Weak |
| 28 | Aegean island defence (Greece 1974) | Turkey 88,000 t–109,000 t | about 59,800 t | Tonnage | 1.5–1.8 | Weak |

Rows 19–22, 27 and 28 use tonnage, not the manpower-based spending figures. Those figures give ratios that differ by a factor of 3 to 10, and the manpower shares miss how costly submarines and destroyers are. Rows 1–17 and 26 use spending. Their tonnage cross-checks are in the sections above.

## Weak figures and how to fix them

| Gap | Fix |
|---|---|
| Soviet fleet shares count ships, not money | Read the CIA fleet tables in DTIC ADA070802, figure 13, from the PDF image. Or sum fleet tonnage from Tritten, RAND P-6859, using Navypedia class displacements. |
| Baltic Fleet, Polish and East German navies | Sum the Jane's 1983–84 class counts in Veitch, NPS 1984, using full-load figures from Navypedia. |
| Pakistan Navy budget | Read the IISS *Military Balance* 1971–72 and 1985–86, or sum Pakistani class tonnages from Jane's. |
| Chilean Navy | Read the Ley de Presupuestos for 1978 and 1980, or sum Chilean class tonnages from Jane's 1978–79. |
| Sixth Fleet and Fifth Eskadra | Sum the October 1973 orders of battle class by class in Navypedia tonnage. |
| Soviet submarine spending | Read the CIA submarine cost line, if the 1976–85 report's charts can be read. Until then, 45% of investment is applied to all costs. |

## Sources

1. DoD Comptroller, *National Defense Budget Estimates for FY 2017*, table 6-3. https://comptroller.defense.gov/Portals/45/Documents/defbudget/fy2017/FY17_Green_Book.pdf
2. CIA, *A Comparison of Soviet and US Defense Activities, 1972–81*, February 1983. https://archive.org/download/cia-readingroom-document-0000969811/0000969811_djvu.txt
3. CIA, *A Comparison of Soviet and US Defense Activities, 1976–85*, SOV 86-10028, May 1986, tables A-2 and A-3. https://archive.org/download/cia-readingroom-document-0000969689/0000969689_djvu.txt
4. CIA, *A Dollar Cost Comparison of Soviet and US Defense Activities, 1966–76*, SR 77-10001, table 7. https://archive.org/download/cia-readingroom-document-0000498557/0000498557_djvu.txt
5. CIA, *A Comparison of Soviet and US Defense Activities, 1973–87*. https://archive.org/download/cia-readingroom-document-0000969816/0000969816_djvu.txt
6. NIE 11-15-82/D, in Hattendorf, *The Evolution of the U.S. Navy's Maritime Strategy, 1977–1986*, Newport Paper 19. https://sites.lsa.umich.edu/zhukov/wp-content/uploads/sites/140/2014/08/nwc-np-19.pdf
7. Japan Defense Agency, *Defense of Japan* 1976–1987, appendix 3 tables and the 1987 map of forces near Japan. https://www.clearing.mod.go.jp/hakusho_data/1987/w1987_01.html
8. SIPRI Military Expenditure Database, 1949–2024, sheet "Current US$". https://www.sipri.org/databases/milex
9. FRED, GDP implicit price deflator (GDPDEF). https://fred.stlouisfed.org/data/GDPDEF.txt
10. Navypedia "World navies yesterday" mirror, 1970 and 1980 pages. https://myownonpmirror.com/retro_view/1980/soviet_union_1980.html
11. UK Ministry of Defence file DEFE 63/26, *The Egyptian Navy*, 1973. https://archive.org/download/the-egyptian-navy/DEFE%2063-26_djvu.txt
12. Razoux, *The Iran-Iraq War*, Harvard University Press, 2015, pages 521–528, via https://en.wikipedia.org/wiki/Iran%E2%80%93Iraq_War_order_of_battle
13. Malakasses, "The comparative strength of the Greek and Turkish navies and their relative importance in the Aegean", University of Ioannina. https://olympias.lib.uoi.gr/jspui/bitstream/123456789/30633/1/The%20comparative%20strength%20of%20the%20Greek%20and%20Turkish%20navies%20and%20their%20relative%20importance%20in%20the%20Aegean.pdf
14. NPS thesis ADA574434, table 1 (Indian Navy share). https://archive.org/download/DTIC_ADA574434/DTIC_ADA574434_djvu.txt
15. CIA, *The Soviet Response to Instability in West Africa*, 1985. https://www.cia.gov/readingroom/document/cia-rdp86t00591r000300440002-2
16. Collins, CRS Report 81-233S, *U.S./Soviet Military Balance 1970–1980*, table 30.
17. GlobalSecurity, US Navy active ship force levels. https://www.globalsecurity.org/military/systems/ship/ship-force-levels-1970.htm
