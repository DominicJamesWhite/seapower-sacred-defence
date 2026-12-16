# Peacetime tasks

Things a navy does in peace that the player can take part in. Rescue and probes with shadowing are built; the rest are ideas. Each one should feed something the campaign already tracks: crew readiness, intelligence on the enemy, how suppliers see the player, money, public support, or tension before the war.

Ships burn fuel and use stores in peace, so keeping a ship at sea for a task has a cost. That cost is what makes each task a choice.

## The tasks

1. **Shadowing the other navy.** Navies trail each other's warships to learn their sensors and habits. In February 1988, Soviet ships deliberately bumped USS Yorktown and USS Caron in the Black Sea. The 1972 Incidents at Sea Agreement between the US and the USSR was written to make such meetings safer.
   - *In play:* a ship kept close to a rival's warship improves the player's intelligence on that fleet. Closing too near risks an incident that raises tension.
2. **Patrolling fishing grounds.** In the Cod Wars of 1958 to 1976, Iceland's coast guard cut the nets of British trawlers, and ships of both sides rammed each other.
   - *In play:* foreign trawlers fish in the player's waters. Chasing them off earns money or support. Leaving them costs both. A rough confrontation risks a diplomatic crisis.
3. **Hunting pirates and smugglers.** The EU's Operation Atalanta has hunted pirates off Somalia since 2008. Navies also patrol the Strait of Malacca.
   - *In play:* attacks on shipping appear near choke points, and a ship nearby can respond. Success improves relations with the suppliers whose trade it protects.
4. **Search and rescue.** International law at sea requires any ship nearby to help a vessel in distress.
   - *In play:* a distress call with a time limit. The nearest ship that arrives in time saves the crew and earns public support. This gives a reason to keep some ships at sea.
5. **Escorting merchant ships.** The UK's Armilla Patrol escorted British ships in the Gulf from 1980. The US escorted reflagged Kuwaiti tankers in Operation Earnest Will in 1987 and 1988.
   - *In play:* a supplier asks the player to escort a convoy through its waters, in return for better relations.
6. **Clearing old mines.** Navies cleared the Suez Canal in 1974 and swept the Red Sea after mines were laid there in 1984.
   - *In play:* mines are found in a shipping lane. Minesweepers that clear them earn money and support.
7. **Exercises.** Training at sea, alone or with friendly navies.
   - *In play:* crews gain readiness, and an exercise with a supplier's navy improves relations. It costs fuel and wear.
8. **Challenges to claimed waters.** The US sailed through the Gulf of Sidra, which Libya claimed, leading to clashes in 1981 and 1986.
   - *In play:* the computer's navy probes the player's claimed waters. The player chooses to confront it or let it pass, and the choice moves tension and support.
9. **Evacuating civilians and disaster relief.** The Royal Yacht Britannia took people off the beaches at Aden in 1986. Navies sent ships to help after the Indian Ocean tsunami of 2004.
   - *In play:* rare events that reward having a large ship ready.

## Built: rescue, probes and shadowing

The rules are in src/SacredDefence.Rules/CampaignPeaceTasks.cs, and the game's side in src/SacredDefence.Mod/SeaTasks.cs. The figures and their sources are in tools/research/peacetime-tasks.md. LIMITS.md lists every design choice.

### How a task reaches the player

- A line in the game's message log. A distress call is also marked on the map with a red ring, drawn with the game's own drawing.
- A time jump stops at a distress call, at a probe setting out, and at a probe entering the player's waters.
- No new window. The game shows the rest: the sinking vessel, its life rafts, and its own alert for each raft picked up.

### Rescue

- About 3 times a year, a fishing boat or merchant ship already on the map sinks, by the game's own call, and its crew take to the game's life rafts.
- A ship that reaches a raft slowly picks it up, by the game's own rule.
- The call lasts until the coast guard arrives, or until people in water that cold would die, whichever is sooner.
- Picking anyone up earns support. A missed call costs nothing.

### Probes and shadowing

- The computer attacker sends a warship into the defender's 12 nm waters and home again, about 3 times a year.
- A defender's warship that closes to radio-contact distance while the probe is inside challenges it. A probe that leaves unchallenged costs support.
- Two rival warships within 500 yards make an incident, which raises tension and so brings the war nearer.
- Holding a live track on one rival warship for 6 hours sharpens the estimate of that kind of ship for a year.
- When the human is the attacker, its own warships in the defender's waters are the probes, and the computer defender sends a ship to challenge them.

## Later

Fishing patrols and old mines also run on the game's own units: fishing boats that a nearby warship sends home, and a few game mines that a sweeper under 15 knots disarms. Smugglers would use dhows, as the game has no pirate skiff.
