# New campaign setup

NEW CAMPAIGN opens a setup screen before the campaign mission loads. It follows the layout of the Survivors mod's setup screen: choices down the left, the chosen region's map and details on the right, START at the bottom.

## Choices

1. **Region.** A real stretch of sea, picked from a list grouped by kind: chokepoints, trade routes, archipelagos and historic flashpoints. The map shows its coasts, ports, airfields, lanes and disputed land.
2. **Role.** Defend or attack:
   - **Defend**: you are the smaller nation. The opponent attacks when it judges the war worth the cost.
   - **Attack**: you are the larger side, the neighbour or the distant power. You declare the war, with DECLARE WAR on the shipyard's GOVERNMENT page or the console's declare command. The computer buys and fights for the smaller nation.
3. **Your nation.** One of the nations the region holds. An attacker picks the facing coast: their own nation, or their host's. Every nation has an invented name and flag, from tools/nations.py. A real country has the same invented name in every region. Its coast, ports and airfields are real.
4. **Opponent**, or **You play** for an attacker. One of two kinds, whose tooltip gives a distant power's home and passage:
   - **a neighbour**: the nation on the facing coast;
   - **a distant power**: a great power with no territory in the region. It fights from bases that allied host nations lend it, and from carriers and ships that sail in from outside the map.
5. **Difficulty.** Ranks like Survivors' insignia. The five ranks give the larger side 2, 3, 4, 6 or 8 times the smaller side's budget and starting fleet. A higher rank is harder: a defender faces the larger multiple, and an attacker gets the smaller one, so a Lieutenant attacks with 8 times the defender's budget. The middle rank, 4 times, is the default. These multiples are a design choice.
6. **Starting tension.** For a defender only, from DEFCON 6 to DEFCON 1. An attacker starts the war when they choose, so they do not see this choice. DEFCON 6 is the default. All the figures are design choices:

   | DEFCON | When war starts |
   |---|---|
   | 1: war is hours away | 2 to 12 hours in |
   | 2: war is days away | 2 to 7 days in |
   | 3: war is weeks away | 1 to 4 weeks in |
   | 4: war is months away | navy ready 2 to 6 months in; attacks within 6 months of that |
   | 5: war is a year away | navy ready 9 to 15 months in; attacks within 1 year of that |
   | 6: war is a couple of years away | navy ready 18 to 30 months in; attacks within 2 years of that |

   - At DEFCON 1 to 3 the war starts at a time drawn at random in the window, whatever the odds. A time jump stops there.
   - At DEFCON 4 to 6 the opponent's navy is ready at a month drawn at random in the window. From then on, the opponent decides at the end of each month whether the war is worth the cost. It attacks at the latest time whatever the odds.
7. **Alignment.** West, East or non-aligned. An attacker's alignment picks which distant power it plays: Atlantica for the West, Varangia for the East, Cathay for non-aligned, where it can come. An attacking neighbour starts with its bloc's suppliers. It sets how suppliers view you on the first day, which also decides what your starting fleet is made of. It will also decide whom a distant power's hosts favour. The starting views are a design choice:

   | Alignment | Western suppliers | USSR | China |
   |---|---|---|---|
   | West | 0.8 | −0.2, refuses to sell | 0.3 |
   | East | −0.2, refuses to sell | 0.8 | 0.1 |
   | Non-aligned | 0.5 | 0.5 | 0.5 |

   Your starting fleet comes only from suppliers at 0.3 or more.

## Region data

Each region in tools/places.py gives:

- the box it covers;
- the two facing coasts, told apart by a line between them;
- each coast's real ports and airfields, with a source for every position;
- shipping lanes and disputed land;
- host bases: ports and airfields in third nations that a distant power may use. Any large port or airfield of a third nation in or near the region will do, at its real position. Each belongs to a host nation, with an invented name, which grants or withdraws access as its relations with that power change.

## A distant power

- It stands for a bloc's great power: Atlantica for the West, Varangia for the East, Cathay for China. A bloc whose own country holds one of the region's coasts sends none there.
- A Western player meets Varangia and an Eastern one Atlantica, where they can come. A non-aligned player meets any that can, drawn at random.
- Its home is its bloc's fleet base nearest the region by sea: Norfolk or San Diego; Severomorsk, Baltiysk, Sevastopol or Vladivostok; Qingdao, Zhoushan or Zhanjiang. tools/passages.py finds the shortest sea path over the game's own terrain, with the Suez and Panama canals and the Turkish Straits open. Its ships sail it at 15 knots.
- Its hosts are the facing coast. Its starting fleet is already at their ports and airfields. Host ports refuel, rearm and mend light damage.
- New ships, refits and dock repairs are at home, so each costs the passage there, back, or both.

## Playing either side

The player can take any role: the smaller nation, the larger neighbour, or the distant power.

- The rules keep two sides by role: the defender and the attacker. The human commands one and the computer the other.
- A computer attacker plans the war and decides when to start it, as before.
- A computer defender draws one doctrine per campaign: denial, balanced or air. It asks for money and buys up to 3 orders a month by that doctrine. Each month it puts shore sites and submarines at the objective, surface ships in home waters and minelayers on a minefield. Its aircraft go to the Air Staff.
- An attacking player has a fixed budget and no shore sites or mines. In place of support for the navy, the GOVERNMENT page shows the will to fight. At 0% the attacker's government gives up the war.
- In the tactical view the human's side is always task force 1.

## Stages

1. Region data: about 24 regions, researched with sources.
2. Fictional nations: names, flags and the scenario's choices in the rules.
3. The setup screen.
4. Host bases and the distant power.
5. Playing the larger side or the distant power.
