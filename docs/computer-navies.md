# How the computer builds its navy

A proposal to replace the computer's fleet building, for its starting navy and its monthly buying.

## Problem

The computer's navies come out lopsided. In 60 campaigns started from the setup screen:

- every submarine navy and blue-water missile navy had 15 to 48 maritime patrol aircraft and no fighters
- 6 of 9 carrier navies had no fighters; one carrier's air wing was 36 F/A-18s and nothing else
- one carrier navy's only carrier was a Moskva helicopter cruiser, bought beside a Kirov
- shore batteries in submarine navies grew from about 28 to about 50 in peacetime

At defcon 1 and 2 the war starts within hours or days, so the starting navy is the whole enemy. The problem is already in the starting navy: in one campaign it had 36 patrol aircraft, 28 shore batteries and 24 minesweepers before a single month passed.

## Causes

1. **Doctrines are money shares for each role.** A role buys whatever its share affords. A Tu-95RT costs $8.6m in a starting navy, so a 13% share buys 24 to 48 of them.
2. **Two doctrines have no air cover at all.** The submarine and blue-water missile doctrines have no fighter, air-defence or early-warning role.
3. **Money leaks to roles that can still buy.** When the role furthest below its share has nothing it can buy, the next role buys instead. Shipyard limits apply only to hulls, and aircraft need few crew, so blocked ship roles pour money into aircraft and shore sites. Money left at the start tops up the classes already bought.
4. **Roles do not depend on each other.** Nothing ties fighters to the fleet they cover, escorts to the carrier they guard, or scouts to the weapons they find targets for.
5. **The carrier air wing takes any carrier aircraft.** It takes the three dearest, so the wing has no mix. A helicopter cruiser counts as a carrier.
6. **The war rules count units by kind.** Fighters are counted only when their kind is "fighter". The F/A-18A carries 8 air-to-air missiles but is filed as a strike aircraft, so it never guards ships and never counts as a fighter. Only 4 of 51 submarines count as anti-submarine.

## Aims

- Every navy has the support its own forces need: air cover for its ships, escorts for its carriers, scouts for its long-range weapons, supply for its distant groups.
- The doctrine gives the navy its character by setting what it prioritises.
- The enemy is not built as a counter to the human's navy. Its starting navy depends on its doctrine, the theatre and its war plan. It reacts to what the human buys only in monthly buying, over a year or two, as DESIGN.md already says.
- Every figure comes from the game's data, a cited source or a derivation. No limit exists only to stop an absurd result.

## What stays

These model real limits and are kept:

- running costs as a share of income
- shipyard capacity for each supplier, and build times
- crews and the yearly intake
- saving for a planned order, and replacing units past their life
- aircraft ordered in their air arm's real unit size
- war plan, aim, theatre and objective, all chosen before the starting navy is built

## How it works

### 1. Scores for each class

Each class needs to be measured for what it does, not by its kind.

- **The game's own scores.** Sea Power scores every unit for air defence, anti-surface, anti-submarine, scouting, electronic warfare, land attack, aircraft hosting, survivability and stealth. It also gives one overall value, which it uses as the unit's points cost in its task-force campaigns. The game writes these to its cache, in `taskforce_pointvalues.json` and `pointvalues.csv`. All 319 buyable catalogue items have an entry. `tools/catalogue.py` would read them into the catalogue.
- **Protection given to another ship.** The game's air-defence score mostly measures a ship defending itself. Its credit for missile range is small: each weapon's value is multiplied by 0.7 + 0.3 × min(1.2, 0.5 × log₂(1 + range ÷ 20 nautical miles)). That ranges from 0.7 to about 1.06. So a Udaloy, with short-range missiles, scores 189 and a County, with longer-range Seaslug, scores 28. An escort's worth to the ship it guards is measured separately:
  - The escort keeps station 2 nautical miles from the ship it guards. That is where the game's own battle groups put their air-defence escorts.
  - For an attack coming from any bearing, find the length of its path to the guarded ship that lies inside the escort's missile range. Average that length over all bearings.
  - That length, divided by the attacker's speed, is the escort's time to engage. The game's own figures for fire rate, guidance channels and kill chance turn that time into kills, as its score does for a ship's own defence.

  The measure rises smoothly with range. A 12 km missile protects a neighbour 2 nautical miles away on some bearings and not others. A 30 km missile covers every bearing with time to spare. Nothing passes or fails a threshold.
- **No thresholds anywhere.** Every measure the planner uses rises smoothly. A ship never becomes worth everything or nothing because a figure crosses a line.
- **Fighters, by what they carry.** An aircraft's worth for air cover is the game's air-defence score for it, whatever its kind. The F-14A scores 111, the F/A-18A 28 and the MiG-23MLD 15. An F/A-18A also scores 39 for anti-surface work, and counts for both.
- **Deck type.** Each carrier gets a deck type: catapult, short take-off, or helicopter. Each carrier aircraft gets the deck it needs. Both come from the game's unit files. A helicopter cruiser can carry only helicopters, and counts only for anti-submarine work and scouting.

### 2. The baseline

Before and alongside its doctrine, every navy buys what its own forces need. Each need follows from what the navy holds and from the theatre. When a purchase creates a need, the need is costed with it. A carrier is bought only if its air wing and escorts also fit.

| Need | Rule | Source |
|---|---|---|
| Escorts for a carrier | 6 surface escorts per carrier | 5.7 to 6 per carrier in US planning, 1977 and 1982 (tools/research/navy-doctrines.md) |
| Air cover for a carrier | Protection for the carrier, measured as above, as great as that of the documented groups when scored the same way: 1 Leahy, 1 Belknap and 3 Spruance (CBO, 1977), or 3 Kara, 1 Kresta and 2 Krivak (a Kiev group, 1985). Less protection is worth less, not nothing | group-air-defence.md |
| Air cover for other surface groups | Protection for each group of up to 6 surface warships or missile boats from its own ships, against the documented groups scored the same way: a US battleship group, or the Frunze with 2 destroyers. Separately, one fighter station over each group | group-air-defence.md |
| Fighters kept over a group | Fighters for continuous stations over the war plan's area, from the station rule below | Soviet planning, 1968: 90 to 100 sorties a day for 4 fighters 850 km out (group-air-defence.md) |
| Submarines with a carrier | 2 per carrier group | US carrier group, early 1990s (navy-doctrines.md) |
| Carrier air wing | A sourced mix for the deck type: catapult 24 fighters, 34 attack, 4 early warning, 10 anti-submarine aircraft and 6 helicopters in 89; Kiev 13 Yak-38 and 5 helicopters in 1975; Invincible 5 Sea Harriers and 9 Sea Kings | CBO 1982 and tools/research/carriers.md |
| Scouts for strike aircraft | 1 long-range scout per 9 strike aircraft, and at least 2 ready for each strike | Soviet naval aviation, 1985: 45 Bear D against about 395 strike aircraft; 2 Tu-16R ahead of each division strike (tools/research/scouting.md) |
| Scouts for missile ships and submarines | Grows with each unit's targeting gap: how far its anti-ship missiles reach beyond its own radar horizon. A Styx boat, with a 40 km missile and a 27 km radar, has a small gap. A Kresta I with SS-N-3 has a large one. The rules already make a side find a target before it fires | 1 Hormone B per Kresta I cruiser; Egyptian boats in 1967 and an Iraqi jet in 1987 fired on their own radar (scouting.md) |
| Supply | Fuel and munitions the navy's groups would use over the campaign beyond what they carry, from the fuel model and the war plan's distances. Supply ships cover that shortfall in proportion | 1 replenishment group per US carrier group (navy-doctrines.md) as a check |
| Anti-air sites at national sites | As the computer already places them, sized by the sites it must defend, not by a 5% share | Kharg Island 1984: 1 Hawk battery for an oil terminal (tools/research/coastal-defence.md) |
| Minesweepers | Enough to clear, in 15 days once the sea is held, the lane through the mines the enemy has laid or could lay on the navy's route. 2 in peace, a design choice, for a doctrine with the mine countermeasures role | Wonsan 1950 for the time and rate (mines.md). The only per-port figure found, 3 to 4 to keep a port open, assumes a mine threat (coastal-defence.md) |
| Landing ships | Troops needed × the existing lift margin, when the plan is a landing | already in the rules |

**The station rule.** Fighters, scouts and early-warning aircraft are counted in stations. A station is an area kept covered all day. Aircraft per station = (time in the air + turnaround) ÷ time on station ÷ availability, using the war rules' own figures. Beyond that number, another aircraft adds nothing. The patrol figures must be fixed first (see below), because today the game holds a P-3C on station for 1.8 hours at 1,346 nautical miles, against a sourced 3 hours.

**Where a need cannot be met.** Only the USA, USSR, UK, Japan and Spain sell ships with anti-air missiles reaching 20 km or more. Only the USA sells early-warning aircraft. Each need counts every way of covering it, so a navy that cannot buy one way buys another:

- **Air cover from short-range escorts:** short-range escorts protect less, so more of them make up the rest. Fighters do not stand in for escorts: they fill their own station over the group.
- **Air cover far from land:** fighter stations cost more aircraft the further out they are, by the station rule, until no number keeps one there. What remains uncovered shows in the war report. Missile boats with no air cover lost every fight against an enemy with aircraft in 1980, 1986 and 1988 (group-air-defence.md). That is the real cost of the gap.
- **Early warning:** part of the carrier air wing for catapult decks. Elsewhere it adds to scouting and to fighter stations' warning.

Money for a need that cannot be met never flows to an unrelated role.

### 3. Doctrine roles

The doctrine is the war the navy planned for. It lists roles in order of priority, a planned opponent and a planned geography. Each role is sized from that war, and each unit fills the one role where it adds most. `docs/role-planner.md` describes the roles, their sizes and measures, and the 5 doctrines.

### 4. The buying loop

One planner serves both the starting navy and monthly buying. Each step:

1. Work out how far each baseline need is covered, as a share of its reference level.
2. Value each need's coverage on a curve that rises steeply while it is low and flattens as it nears the reference. Beyond the reference, more adds little.
3. Value each of the doctrine's roles the same way, by how far it is filled, times its weight: 1 ÷ k for the role at priority k. Roles the doctrine does not list follow its last role in a general order, so they count for a little.
4. Buy the purchase that adds the most value for what it takes, across needs and roles together. A purchase must fit the money, running costs and crews.
5. Stop when nothing fits, or when saving for a dearer purchase adds more. A starting navy spends at least 80% of its money before it may save.

A need counts only if the fleet had it before the purchase, so a purchase gains nothing from meeting a need it creates itself. The weights are design choices. No need is either met or unmet: a navy at half its air cover is worse off than one at nine tenths, and the planner sees the difference.

**Money left over** goes to war stock up to its target, then to the treasury.

**Starting navy and monthly buying differ only in their limits:**

| | Starting navy | Monthly buying |
|---|---|---|
| Money | the lump sum | income, with saving for a planned order |
| Price | the start price, for the class's age | the new price |
| Build time and shipyard | not limited: a starting navy stands for decades of buying | shipyard capacity and build time |
| Classes | any, in or out of production | only classes still in production |
| Crews | set by the navy that results | must be free when the unit arrives |
| Refits | none in refit at the start | a fifth of submarines and boats in refit |
| A blocked order | the role stays empty | the plan waits and saves, as now |

The class limits of 12 ships and 4 air units, and the leftover top-up, are deleted. The baseline rules and the roles replace them.

### 5. The computer defender

When the human attacks, the computer defends. It uses the same planner. Its baseline comes from what it defends:

- **The objective.** Shore batteries and boats sized by the strait or coast. Coastal navies held one shore battery every 60 to 85 km of coast. Iran ordered 12 batteries for the 50 km Strait of Hormuz, about one per 4 km. Small coasts held 8 to 21 boats per 100 km (coastal-defence.md).
- **Its national sites.** Anti-air sites at each, as above.
- **Its air bases.** Fighters for air bases: about 22 per base, from North Vietnam in 1972. That is the only case found, so it is a check rather than a rule.
- **Its route.** Minesweepers for the mines in its way, as above.

It draws its doctrine from the same list as an attacker.

### 6. Reacting to the human

Only monthly buying reacts. The computer judges the human's navy with the error it already uses for war planning. The human's units raise the computer's baseline needs, using the game's own scores:

- **Strike aircraft and anti-ship missiles:** raise air cover.
- **Submarines:** raise escorts and anti-submarine aircraft.
- **Mines:** raise minesweepers.

A raised need decays slowly, so orders do not flip from year to year. This replaces the fixed triggers in `NeighbourBuys`, such as 2 submarines adding frigates.

## Fixes needed first

These are wrong today, whatever the buying does.

1. **Count aircraft by what they carry in the war rules.** Six checks use `Kind == "fighter"`: the air staff's guard and escort, control of the sea, the sites view and patrol zones. Control of the sea should count each aircraft's air-to-air rounds, as it already does for fighters. The air staff should send each aircraft on the mission its scores suit best at that moment. The F/A-18A, F-4D, Mirage F1E and Sea Harrier then guard and escort when no strike needs them.
2. **Count submarines and anti-submarine aircraft as hunters** in control of the sea. Today only surface ships do.
3. **Add deck types,** and make carrier assignment check them.
4. **Fix patrol endurance.** Count time on station at patrol speed, or use sourced endurance for patrol, scout and early-warning types. The P-3C cruises at 328 knots and patrols at 206. scouting.md lists each mismatch.
5. **Read each ship's 1980 fit.** Ships with several fits, such as the Udaloy, take the latest fit dated 1980 or earlier, for weapons, sensors and game scores alike. Kiev's and Hermes's air wings stay at the wings they sailed with (18 in 1975, 30 in 1982), not the game's deck capacity of 36 and 37. The P-2H keeps the game's own speed and range, as the battles use them.
6. **Read the game's scores into the catalogue.**
7. **Charge the starting war stock to the starting money.** Today it is free, so buying from many suppliers costs nothing at the start.

## Code changes

**Added**
- `FleetPlanner.cs`: the planner, as one function of the navy, money, limits and context.
- `FleetNeeds.cs`: the baseline rules and the station rule.

**Rewritten**
- `NavyDoctrines.cs`: doctrines as planned wars, with roles by priority; `NavyRole` and `KindWeights` go.
- `CampaignStartingNavy.cs`: calls the planner; `BuildToDoctrine`, the top-up and the class limits go.

**Changed**
- `Campaign.cs`: `NeighbourBuys`, `BuyingRoles` and `ChoosePlan` call the planner. The kind-weight doctrines, `StartingFleet`, `Choose` and `PlayerDefaultKinds` go, with `Scenario.OwnFleet`. The console app's own navy is built by the planner.
- `DefenderAI.cs`: keeps its name and stationing, loses its weight table.
- `CampaignControl.cs`, `CampaignAir.cs`, `PatrolZones.cs`, `CampaignSitesView.cs`: fighters by load; submarines and aircraft as hunters.
- `CampaignBases.cs`: deck checks.
- `CampaignMarket.cs`: second-hand offers ranked by the planner.
- `Item.cs`, `tools/catalogue.py`, `tools/items.csv`: game scores, deck type, the corrected entries.

## Research gaps

- A primary source for the Soviet scout counts. Two sources give 85 and 35 Badger scouts.
- Wartime flying hours for patrol aircraft. Cost studies imply 106 to 185 a month; the game's rules give about 300.
- The make-up of Soviet anti-submarine and Kresta or Kara groups.
- Group make-ups for India, China and Japan.
- Fighters per air base beyond the North Vietnam case.
- Missing unit sizes for 14 of 17 fighter types and 9 of 11 patrol types.

## Decisions

1. **Delete the random-fleet path** (`Scenario.OwnFleet = false`). Recommended: the planner builds every navy.
2. **Replace the rule that caps one order at a year's income** (`MostBudgetForOneOrder`). It has no source and stops monthly carrier orders at most ranks. Recommended: costing a carrier with its group, plus the existing check that payments fit income.
3. **Order of work.** Recommended: the fixes first, as they stand alone, then the planner and starting navy, then monthly buying and the reaction to the human.
