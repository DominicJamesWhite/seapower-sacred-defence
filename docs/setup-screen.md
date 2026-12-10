# New campaign setup

NEW CAMPAIGN opens a setup screen before the campaign mission loads. It follows the layout of the Survivors mod's setup screen: choices down the left, the chosen region's map and details on the right, START at the bottom.

## Choices

1. **Region.** A real stretch of sea, picked from a list grouped by kind: chokepoints, trade routes, archipelagos and historic flashpoints. The map shows its coasts, ports, airfields, lanes and disputed land.
2. **Your nation.** One of the nations the region holds. Every nation has an invented name and flag, from tools/nations.py. A real country has the same invented name in every region. Its coast, ports and airfields are real.
3. **Opponent.** One of two kinds, whose tooltip gives a distant power's home and passage:
   - **a neighbour**: the nation on the facing coast;
   - **a distant power**: a great power with no territory in the region. It fights from bases that allied host nations lend it, and from carriers and ships that sail in from outside the map.
4. **Difficulty.** Ranks like Survivors' insignia. The five ranks give the opponent 2, 3, 4, 6 or 8 times your budget and starting fleet. The middle rank is the default. These multiples are a design choice.
5. **Alignment.** West, East or non-aligned. It sets how suppliers view you on the first day, which also decides what your starting fleet is made of. It will also decide whom a distant power's hosts favour. The starting views are a design choice:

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

The player can take any role: the smaller nation, the larger neighbour, or the distant power. The rules now make the player the smaller defender, and the computer runs the larger side. Any other role needs the computer to run the defender. The console app's scripted strategies already play the defender. One of them would move into the rules for that.

## Stages

1. Region data: about 24 regions, researched with sources.
2. Fictional nations: names, flags and the scenario's choices in the rules.
3. The setup screen.
4. Host bases and the distant power.
5. Playing the larger side or the distant power.
