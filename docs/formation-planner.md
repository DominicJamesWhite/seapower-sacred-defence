# Buying by formation

The computer's starting navies buy whole formations from their doctrine, not single units. Monthly buying fills and replaces the places in those formations. The formations are in `NavyDoctrine.Formations` (`src/SacredDefence.Rules/NavyDoctrines.cs`); the buying is in `FleetPlanner.cs`.

## Why

A planner that buys single units scores each purchase on about 20 hand-made terms, then buys whatever adds most score per dollar. Any cheap class with a small score on any term looks like a bargain, so the planner buys dozens of it. Examples at $6bn:

- 42 QH-50C drone helicopters;
- 79 Delvar coastal lighters;
- 854 Libelle torpedo boats.

Every new class or term adds another such gap. A navy that buys whole formations cannot do this.

## How it works

1. **Each doctrine lists its formations,** from sources. A formation is a fixed set of places, each a job and a count, such as 2 area air-defence escorts or 1 fleet oiler.
2. **A formation is worth what its units add to the doctrine's roles,** by the role sizes and fill sums: barrier width, enemy warships, carrier stations, convoys, troops. As a role fills, another formation of the same kind adds less.
3. **Each place takes one class,** the one that does the place's job best for its cost among the classes the navy may buy (`JobScore`). A class that cannot do the job cannot fill it (`CanDo`). For example, an anti-submarine helicopter needs a sonar or sonobuoys: a QH-50 has neither. A carrier group is weighed once for each carrier class, since the carrier sets the group; it brings the air wing its deck carries.
4. **The planner adds whole formations,** each time the one that adds most role worth for what it takes of the money, running costs and crews. A formation the navy cannot afford is not bought in part.
5. **Monthly buying orders one place at a time,** each place's best class. A used unit is bought only if it can fill a place.
6. **A doctrine is drawn by how much of its first formation the navy can afford,** at the cheapest classes that fill it. A $6bn navy is rarely drawn as a carrier navy.
7. **Classes that were never built,** such as the Orel carrier and the MiG-23A, are left out unless the setup screen's "Include classes that were never built" is ticked. `tools/ages.csv` marks them with a year and none built.

## What it changes

- No class is bought outside a slot. A cheap class can only replace the class it competes with in that slot.
- A new class either fits a slot or is never bought.
- A navy makes 10 to 40 choices, not hundreds, and each can be read and checked.
- Buying stays by role in the planned war. Formation contents come from sources, so they are not invented caps.
- Escort, wing and supply needs still count, as before; most are now met inside a formation.

## Example: Forward Maritime Strategy (USA, 1981–86)

| Formation | Slots | Sized by | Cost with US classes |
|---|---|---|---|
| Carrier battle group | 1 carrier; 2 area air-defence cruisers; 4 anti-submarine escorts; 1 fast combat support ship; 1 attack submarine; air wing of 24 fighters, 24 light attack, 10 medium attack, 4 early warning, 10 anti-submarine aircraft, 6 helicopters | Carrier stations | about $15bn (Kitty Hawk $3.1bn, wing $5.6bn, escorts and submarine $5.6bn, Sacramento $0.8bn) |
| Amphibious ready group | 1 assault ship; 1 dock landing ship; 1 tank landing ship; 1 cargo ship | Troops to land | about $2.1bn |
| Attack submarine pair | 2 nuclear attack submarines | Barrier width | about $1.8bn (Sturgeon) |
| Patrol squadron | 9 patrol aircraft | Patrol area | about $1.1bn (P-3C) |
| Mine countermeasures group | 4 ocean minesweepers | Mined channel width | about $0.25bn |

Sources: the carrier group follows CBO 1977, as the planned US opponent already does. The air wing is the mid-1980s US carrier air wing, without its jammers and tankers. A patrol squadron had 9 aircraft.

**At $6bn this navy cannot buy a carrier group.** It would buy an amphibious ready group, two submarines, a patrol squadron and a minesweeper group, about $5.2bn. That is not a carrier navy. The fix: a doctrine is drawn only in proportion to how much of its first formation the navy can afford. A $6bn navy would then rarely be drawn as Forward Maritime Strategy.

## Example: Baltic approaches (West Germany and Denmark, 1982)

| Formation | Slots | Sized by | Cost with West German, US, Norwegian and French classes |
|---|---|---|---|
| Fast attack craft squadron | 10 missile boats; 1 tender | Enemy warships to hit | about $1.0bn (Tiger) |
| Submarine squadron | 6 coastal submarines | Approach width | about $0.4bn (Type 206) |
| Naval strike wing | 24 strike aircraft | Enemy warships to hit | about $0.65–0.9bn (A-7E or F-4E) |
| Mine countermeasures squadron | 8 minesweepers | Mined channel width | about $0.3–0.5bn |
| Patrol squadron | 6 patrol aircraft | Patrol area | about $0.7bn (P-3C) |
| Destroyer squadron | 3 area air-defence destroyers | Area air defence | about $1.6bn (Lütjens) |
| Coastal air defence | 2 surface-to-air batteries | Bases to defend | about $0.3bn (Hawk) |

One of each costs about $5.4bn, so at $6bn this navy buys roughly one of each, the most valuable first. The real 1982 navy was larger: 40 missile boats in 4 squadrons, 24 submarines and 2 naval air wings. Squadron sizes are to confirm against a Bundesmarine order of battle.

## How money changes a navy

- **Coastal roles stop growing early.** Missile boats, coastal submarines, mines and shore batteries are sized by this map's coast and crossings, so a rich navy covers them first and moves on.
- **Open-sea roles grow with the enemy.** The planned enemy is built with the same money. Its groups of surface ships set how many groups this navy plans, and its ships and missiles set the strike and air-defence needs.
- **Doctrines stay distinct at every budget.** For example, at $24bn with Soviet suppliers:

| Doctrine | Main buys |
|---|---|
| Bastion defence | 84 Victor submarines, 18 Sovremenny destroyers, 46 Grisha corvettes |
| Forward Maritime Strategy | 4 Moskva helicopter cruisers, 48 troop ships, 152 Ka-27 helicopters |
| Eastern Atlantic anti-submarine | 32 Sovremenny and 5 Udaloy destroyers, 110 Ka-27 helicopters |
| Baltic approaches | 324 H-6A bombers, 136 Kondor minesweepers, 24 Grisha corvettes |
| Electronic missile-boat war | 38 Sovremenny destroyers, 156 H-6A bombers, 18 Romeo submarines |

## Weak spots

- **Rich navies still pile up the cheapest striker.** At $96bn, Baltic approaches with Soviet suppliers buys 1,548 H-6A bombers, and Bastion defence with Western suppliers buys 965 Kobben submarines. The strike need grows with the enemy's ships, and the cheapest hit wins every time. Fix: count each striker's sorties over the war, so aircraft that strike again are not bought once for each hit, and let a diesel submarine attack only what passes its station.
- **A starting navy buys near-useless filler to reach 80% of its money.** Each purchase of coastal guns, air-defence vehicles or minesweepers past their need adds about a millionth of the worth. Fix: give money kept a worth of its own, from what monthly buying would get for it, and drop the 80% rule.
- **Shore launchers and air-defence vehicles appear in most navies.** They are cheap, and the shared formations offer them to every doctrine. Fix: weigh shared formations by the doctrine's general order only after its own roles are mostly filled.
- **Very poor navies spend little.** With $400m, several doctrines spend under $300m, because their first formations cost more even in part. Fix: let a poor navy buy a single unit of its lead class.
- **Forward Maritime Strategy rarely gets a carrier.** Below about $15bn its carrier group costs more than the navy has. Fix: none needed if this is right; it is drawn rarely below that.

