# What submarine navies held in 1960–85, and what limited their numbers

The fleet planner gives the "Submarine navy" doctrine 47 to 52 Kobbens and a few Sturgeons. A Danish Straits submarine navy now buys about 70 submarines, mostly Kobbens.

No real navy of 1960–85 held more than 24 small coastal boats. West Germany had 24 and Norway 15. Navies with more submarines had either Soviet or Chinese mass-produced ocean boats, or nuclear boats.

The main cause in the planner is that nothing limits how many boats are worth having. The doctrine gives 65% of the money to submarines, and the Submarines arm has no need tied to the sea it must cover. The Kobben then wins every purchase on value for money. It scores 140 per $53m, against 69 per $67m for a Type 206 on the same kind of hull, and 107 per $207m for a Kilo.

Real navies sized their submarine forces by the patrol stations their waters held and by the share of boats on station at once. A station need built from the theatre's geometry fixes the count by its real cause. Patrol exposure (`patrol-exposure.md`) helps less: it moves money from diesel boats to nuclear ones, but does not cut the number of small boats in coastal waters.

## The yardstick

### Navies with small coastal boats

These navies fought in narrow, shallow water close to home.

| Navy | About 1970 | About 1985 | Size | Mission |
|---|---|---|---|---|
| West Germany | Type 205 (13 built, 2 for Denmark) | 18 Type 206, 6 Type 205 | 450–500 t, crew 21–23 | Baltic and Danish straits: mines, anti-ship and anti-submarine work. A planned larger successor might be "too big for the shallow Baltic" (CIA) |
| Norway | 15 Kobben | 14 Kobben (Kinn lost 1980) | 435–485 t, crew 18–24 | Coastal defence, mainly in northern Norway |
| Denmark | 4 Delfinen, 2 Narhvalen (Type 205) | same | 450–600 t | Danish straits |
| Sweden | 6 Draken and older | 5 Sjöormen, 3 Näcken and others | 770–1,400 t, crew 19–23 | Baltic coastal defence |
| Israel | older British S- and T-class boats | 3 Gal | 420–600 t, crew 32 | Eastern Mediterranean |

### Navies with mid-size and ocean boats

These navies patrolled further from home or across open sea.

| Navy | About 1970 | About 1985 | Size | Mission |
|---|---|---|---|---|
| Netherlands | 4 Dolfijn/Potvis, ex-US boats | 4 Dolfijn/Potvis, 2 Zwaardvis | 1,500–2,640 t, crew 67, 10,000 nautical miles | NATO Atlantic anti-submarine work |
| United Kingdom | Oberon, Porpoise, first nuclear attack boats | 13 Oberon, 2 Porpoise (1981), beside nuclear boats | 2,030–2,410 t, crew 69 | Atlantic, Norwegian Sea, GIUK gap |
| Turkey | 10 ex-US Balao | 16: 12 ex-US boats, 4 Type 209 | 1,200–2,400 t | Turkish Straits, Black Sea exits |
| Greece | 2–4 | about 10: 8 Type 209, 2 ex-US | 1,200–1,300 t | Aegean |
| Pakistan | 4: Ghazi and 3 Daphné | 6: 4 Daphné, 2 Agosta | 870–1,760 t | Arabian Sea |
| India | about 4 Foxtrot | 8 Foxtrot | about 2,475 t, crew about 75 | Bay of Bengal and Arabian Sea |
| Egypt, North Korea, China | Romeos and Whiskeys | China: 84 Type 033 Romeos built 1962–84. North Korea: 20 Romeos | 1,830 t, crew 54 | Coastal and regional seas, with cheap mass-built boats |
| Soviet Union | about 350, about 80 of them nuclear (1970) | about 380, about half nuclear (1984) | all sizes | Ocean and regional seas |

What the table shows:

- **Small boats mean nearby, shallow water.** Navies chose small boats when the patrol area was within a few hundred kilometres: the Baltic, the Danish straits, Norway's coast, the eastern Mediterranean.
- **Distant areas need ocean boats.** Navies with distant or open-ocean areas bought boats of 1,200 to 2,600 tonnes with 10,000 nautical miles of range: Britain, the Netherlands, India and Pakistan.
- **Small-boat fleets stayed small.** The largest held 15 to 24 boats. West Germany and Denmark together held about 30 boats for the Danish straits and the western Baltic. That is less than half of what the planner buys for one Danish Straits navy.
- **Big fleets used cheap ocean boats.** China and the Soviet Union built Romeos and Foxtrots in long series. No navy built small boats in large numbers.
- **Budget share.** No source gave the share of any navy's budget spent on submarines.

## What limited numbers in practice

| Limit | Figures | Does the planner count it? |
|---|---|---|
| Patrol stations the waters hold | Submarine barriers were spaced at twice the average range of the boats' bow sonar (Cote) | **No.** The only submarine need is 2 per carrier. The Submarines arm is a money share with no tie to the sea it must cover |
| Patrol cycle: time on station | US: 4 boats keep 1 on station at a distance (CBO). Soviet boats spent 56 to 73 days a year at sea, 15% to 20% (Sutton, from CIA data) | **Partly.** `Planning.OnStation` counts days at sea less the trip there and back, and a half-day wait to refill. It leaves out refits and work-up |
| Refit | Royal Navy: 5 of 13 Oberons in refit at once in 1986 (38%), and Osiris's refit took about 90 weeks. Australian navy: Oxley's refit was planned at 64 weeks and took nearly 104. Gaps between refits were stretched from 3 years to 5 | **No** |
| Crews | Crew of 18 to 24 for small boats, 54 to 75 for ocean boats. The Royal Navy's command course takes about 24 weeks and 25% to 50% fail. The Dutch navy was short of crews for 4 boats in 2007 | **Yes**, as a budget of people (`CrewBudget`). Officers are not counted on their own |
| Running cost | Royal Navy 1981–82: an Oberon cost £3.7m a year to run, a nuclear attack boat £7.5m, a Type 22 frigate £11.0m. A Canadian Oberon mid-life update cost about the original price | **Yes.** The Kobben's $6.4m a year is 12% of its price, close to the 10% to 15% the British and Canadian figures suggest |
| Tenders and bases | Soviet Union: 7 Don-class and 7 Ugra-class tenders | **No.** No figure was found for berths |
| Weapon stocks | Kobben and Type 206: 8 torpedoes, no reloads. Kilo: 18 | **Only through the game's scores.** Those do not seem to weigh how many rounds a boat carries (see below) |
| Range for distant areas | Type 206: 4,500 nautical miles at 6 knots. Kobben: 4,200 at 8. Type 209: 8,000 at 10. Oberon: 10,350 | **Yes**, through `OnStation`, from endurance days and the distance to the area |

## Is the Kobben's price or score wrong?

### Price: plausible

- The catalogue's $53m comes from a 1960 estimate of 12m DM for the Type 201 (`tools/costs.csv`, low confidence).
- No Norwegian price was found. The United States paid half the cost under military aid (SNL; FRUS 1958–60).
- **Check against the Oberon.** Australia paid £4.48m per Oberon in 1963, about 50m DM. Price per tonne then comes out close:
  - Kobben: 25,000 DM a tonne
  - Oberon: 21,000 DM a tonne
- In the catalogue an Oberon costs 3.0 times a Kobben. The 1963 prices give 4.2 times. If anything, the Kobben is a little dear.

### Score: probably wrong

| Boat | Anti-ship score | Hull | Torpedoes carried |
|---|---|---|---|
| Kobben | 104 | 435–485 t | 8 |
| Type 205 | 36 | same hull family | 8 |
| Type 206 | 36 | 450–500 t | 8 |
| Kilo | 59 | 3,040 t | 16 (sources give 18) |

- **The difference comes from torpedo data.** In the game files the Kobben's torpedo reaches 37 km with a 69-point warhead and 0.79 resistance to countermeasures. The Type 205/206's reaches 25.9 km with a 47-point warhead and 0.1 resistance.
- **Published torpedo data does not support a large gap with the Type 206** (navweaps):
  - Kobben's Tp 61: 250 kg warhead, 20 km at 45 knots, wire-guided.
  - Type 206's DM2 Seal: 250 kg warhead, 20 km at 33 knots, wire-guided.
  - The game's Type 205/206 torpedo looks like the DM1 Seeschlange, an anti-submarine torpedo with a 100 kg warhead.
- **Kobben against Kilo.** The Kilo carries twice the torpedoes, each with a 300 kg warhead. A real Kobben had about the same anti-ship punch as a Type 206, and about half a Kilo's. The game gives it 3 times the Type 206 and 1.8 times the Kilo.
- **Fix:**
  1. Check which torpedoes the game's Kobben and Type 205/206 carry, and in which years.
  2. Check whether the game's scorer counts rounds carried.
  3. If it does not, weight the anti-ship score by rounds for a short war. A boat in a war of days fires its load once.

## How far each mechanism would move the planner

| Mechanism | Moves towards the yardstick? | Works through the real cause? | Work |
|---|---|---|---|
| **Station need from the theatre's geometry** | **Yes, strongly.** Count falls to what the waters hold | Yes: navies sized forces by stations and spacing | Medium |
| **Refit and work-up in time on station** | Partly. All submarines lose value alike, so the arm buys fewer. The mix does not change | Yes | Small |
| **Score weighted by rounds carried** | Yes. Removes the Kobben's lead over other diesel boats | Yes, if the game's scorer ignores rounds | Small to check, small to fix |
| **Patrol exposure** (`patrol-exposure.md`) | Partly. Against an enemy with patrol aircraft, money moves from all diesel boats towards nuclear boats. A Kobben's lead over other diesel boats stays | Yes: real cost of snorkelling under patrol aircraft | Medium |
| **Distance to the patrol area** (already in `OnStation`) | Yes for distant areas: at 3,000 km a Kobben is on station 34% of the time and a Foxtrot 81%. No effect in coastal theatres | Yes | Done |
| **Officers as a separate budget** | Slightly towards fewer, larger boats, because every hull needs a commander | Yes, but figures are thin | Medium |
| **Tenders, berths, weapon stocks ashore** | Unknown | Yes | No figures found |

### Patrol exposure in more detail

The figures below compare value per $m. That is the game's anti-ship plus anti-submarine score, times time on station, times survival over one patrol, divided by price. The exposure term:

- counts every hour of the patrol, not only the hours in war
- runs the transit at cruising speed and the patrol at 2 knots
- uses one P-3C per 50,000 km², a **design choice**

| Boat | Value per $m, 300 km out, no patrol aircraft | Value per $m, 300 km out, with patrol aircraft |
|---|---|---|
| Kobben | 2.42 | 0.28 |
| Type 206 | 0.95 | 0.19 |
| Type 209 | 0.61 | 0.08 |
| Kilo | 0.49 | 0.06 |
| Foxtrot | 0.72 | 0.00 |
| Sturgeon | 0.27 | 0.27 |

- Exposure shrinks the Kobben's lead over the Sturgeon from 9 times to about 1.
- It leaves the Kobben ahead of every other diesel boat.
- Against an enemy with few patrol aircraft it changes nothing.

So exposure is right to add, but it cannot fix the count alone.

### A station need

Real navies worked out boat numbers in two steps:

- **Stations** = width of the enemy's routes ÷ spacing between boats.
- **Boats** = stations ÷ share of boats on station.

Cote gives the spacing for barriers: twice the average sonar range.

Worked example. Every figure is a **design choice** unless a source is named:

- The routes through the Danish straits and western Baltic are 300 km wide in total.
- A Kobben hears a surface ship at about 18.5 km in shallow water, from the planner's own `PathKm`.
- Spacing is then 37 km, so the routes hold 8 stations.
- The share on station is 0.92 from `OnStation`, times 0.62 not in refit (Royal Navy 1986), which is 0.57.
- That gives about 14 boats.

West Germany and Denmark held about 30 boats for these waters. Mines and anti-submarine work also used them.

To keep the planner's rules, the station need must be a need on the existing curve (`Curve`), not a cap. Boats beyond the need still add worth, but less and less. The doctrine's 65% share then flows on to the other arms or stays unspent (`SavingBeats`).

## Recommendation

1. **Add a submarine station need, built from the theatre.**
   - Stations = the width of the enemy's routes across the planned area ÷ (2 × each boat's hearing range against a surface ship).
   - Boats needed = stations ÷ the boat's share on station.
   - Value it on the same curve as other needs, so extra boats keep a falling worth.
   - This is the change that brings a straits navy from about 70 boats towards the 15 to 30 that real navies held.
   - Design choice: how the route width is measured from the theatre's sea areas.
2. **Count refits in time on station.** Multiply `OnStation` by the share of boats not in refit.
   - Royal Navy, 1986: 0.62, with 5 of 13 Oberons in refit.
   - CBO: 4 boats keep 1 on station at a distance, which includes transit.
   - Use one sourced share for all classes until class figures are found.
3. **Check the Kobben's score against the Type 205/206.** If the game's scorer leaves out rounds carried, weight the anti-ship score by them. This is a check on data, not a new rule.
4. **Add patrol exposure**, as `patrol-exposure.md` recommends. It is the real reason navies facing strong patrol aircraft bought nuclear boats or kept diesel boats close to home.
5. **Leave tenders, berths and weapon stocks** until figures are found. Treat officers as a later refinement of the crew budget.

Ranked by realism gained for the work: station need, then the score check, then refits, then exposure, then officers.

## Gaps

- No navy's share of budget spent on submarines.
- No Kobben, Type 205/206, or 1970s Type 209 or Agosta unit price.
- No source for the "one third on station" rule of thumb. The figures found are CBO's 4 to 1 and the Royal Navy's 38% in refit in 1986.
- No base-berth or torpedo-stock figures.
- Which torpedo versions Norway's Kobbens carried, and when, is uncertain.

## Sources

| Source | Used for | Confidence |
|---|---|---|
| Cote, O. R., *The Third Battle*, Newport Paper 16, 2003: https://man.fas.org/dod-101/sys/ship/docs/cold-war-asw.htm | Barrier spacing at twice sonar range | High |
| CBO, *Increasing the Mission Capability of the Attack Submarine Force*, 2002: https://webarchive.library.unt.edu/eot2008/20090506191150/http://cbo.gov/ftpdocs/33xx/doc3312/AttackSubmarine.pdf | 672-day cycle, 4 boats per station | High |
| Sutton, H. I., Russian submarine activity: https://www.hisutton.com/Russian_Submarine_Activity.html | Soviet days at sea a year | Medium |
| Hansard, 27 January 1986: https://api.parliament.uk/historic-hansard/written-answers/1986/jan/27/submarines | 5 of 13 Oberons in refit | High |
| Hansard, 18 November 1981: https://api.parliament.uk/historic-hansard/written-answers/1981/nov/18/diesel-electric-submarines | 13 Oberon and 2 Porpoise in service | High |
| Hansard, 16 July 1982: https://api.parliament.uk/historic-hansard/written-answers/1982/jul/16/naval-vessels-operating-costs | Running costs of Oberon, nuclear attack boat, Type 22 | High |
| Royal Australian Navy, HMAS Oxley (II): https://seapower.navy.gov.au/history/units/hmas-oxley-ii | Refit length and interval | High |
| Papers Past, *The Press*, 29 January 1963: https://paperspast.natlib.govt.nz/newspapers/CHP19630129.2.79 | Oberon price £4.48m | High |
| Oberon-class submarine, Wikipedia: https://en.wikipedia.org/wiki/Oberon-class_submarine | Canadian purchase and refit cost, size | Medium |
| GlobalSecurity, German Navy 1988: https://www.globalsecurity.org/military/world/europe/de-navy-1988.htm | West German boats | Medium |
| U-Boot-Klasse 205 and 206, German Wikipedia: https://de.wikipedia.org/wiki/U-Boot-Klasse_205, https://de.wikipedia.org/wiki/U-Boot-Klasse_206 | Sizes, crews, endurance, Danish Type 205s | Medium to high |
| CIA reading room, document 2062015: https://www.cia.gov/readingroom/node/2062015 | German boats' Baltic missions | Medium |
| Kobben-class submarine, Wikipedia and Store norske leksikon: https://en.wikipedia.org/wiki/Kobben-class_submarine, https://snl.no/Kobben_-_ub%C3%A5tklasse | Norway's 15 boats, size, US half share | High |
| FRUS 1958–60, vol. VII part 2, doc. 300: https://history.state.gov/historicaldocuments/frus1958-60v07p2/d300 | US 50% share of two submarines | High |
| Zwaardvis, Sjöormen, Näcken, Gal, Type 209, Romeo, Kalvari (1967) and Agosta classes, Wikipedia | Sizes and numbers for the Netherlands, Sweden, Israel, Greece, Turkey, China, North Korea, Egypt, India, Pakistan | Medium |
| List of submarines of the Turkish Navy, Wikipedia: https://en.wikipedia.org/wiki/List_of_submarines_of_the_Turkish_Navy | Turkish counts | Medium |
| CIA reading room, document 766929: https://www.cia.gov/readingroom/print/766929 | Soviet submarines in 1970 | Medium |
| "The Soviet Navy, 1984", Proceedings, May 1985: https://www.usni.org/magazines/proceedings/1985/may/soviet-navy-1984 | Soviet submarines in 1984 | Medium |
| Submarine Command Course, Wikipedia: https://en.wikipedia.org/wiki/Submarine_Command_Course | Command course length and failure rate | Medium |
| navweaps.com, post-war torpedoes of the US, Germany and Russia: https://navweaps.com/Weapons/WTGER_PostWWII.php and related pages | Tp 61, DM1, DM2, 53-65K data | High |
| Torped 613, Wikipedia: https://en.wikipedia.org/wiki/Torped_613 | Tp 61 family dates | High |
| Model catalogue (`model/catalogue.json`) and `tools/costs.csv` | Scores, prices, crews, running costs, endurance | High for game data |
