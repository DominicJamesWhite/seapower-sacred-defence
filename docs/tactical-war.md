# The campaign in the Tactical View

The whole campaign runs as one Sea Power tactical mission, from the first day of peace to the end of the war. The game moves, sees, fights and saves. The player gives orders with the game's own controls. The mod adds only the screens the game does not have: buying ships, the budget and fleet upkeep.

## What the game already does

- **Orders:** waypoints, formations, patrol zones, attacks, weapon status and emissions control, all with the game's own controls.
- **Movement, sensors and combat:** for every unit in the mission.
- **Saving:** a save is a mission file of the whole state. It can be made at any time after the mission has loaded, and loaded like any mission. It holds:
  - every unit's position, speed, heading, damage, magazines, fuel, contacts and morale;
  - waypoints, patrol zones, formations, flight decks and weapons in flight;
  - the clock and the weather.
- **Map size:** a mission covers a square set by its Lambert extent. The mod's battle mission already covers a whole theatre.
- **Adding and removing units in a running mission:** the game's own calls create and remove units. The Survivors mod already spawns ships and aircraft this way.
- **Merchant ships:** the game has 31 merchant classes, including a Super Tanker, a bulk carrier and a container ship. A mission's civilian routes spawn aircraft and helicopters only, so merchant ships go in as units of a side with waypoints, as the game's own Hormuz mission places its tankers.
- **Time:** the game's speed steps go up to ×5000. config.ini caps tactical missions at ×100. The game's own dynamic campaign raises its cap to ×3000.

## What the game does not do

- **No side has a commander.** Groups follow their waypoints, patrol zones, flight deck orders and rules of engagement, and nothing more. No code in the game gives a side strategic orders.
- **No economy, deliveries, refits or politics.**
- **No place for a mod's data in a save.** No hook exists for it.

## What the mod adds

1. **The campaign mission.** One mission for the place, with both sides' forces at their ports and airfields, built from the rules' starting forces. The mod raises the time cap for this mission only, in code, without changing config.ini. Built, untested in the game: the main menu's buttons load it, and the two sides are neutral in peace. Time runs up to x5000 in peace and x3000 in war.
2. **The mod's state with each save.** Built, untested: each game save of the campaign mission gets a copy of the campaign's file beside it, named after the save with ".sacred" added. Loading the save puts that copy back, so money, orders, politics and the neighbour's plans match the save.
3. **Peace on the clock.** Built, untested: the rules keep a month's accounts every 30 game days, which may start the war. New ships appear at their home port when delivered. A ship going into refit, or left without a crew, leaves the mission and comes back at its home port when it serves again. Crew levels apply.
4. **Screens for buying and upkeep.** Built, untested: a shipyard window, opened from a button on the Tactical View's bar of window buttons, with the game's window template. Its pages, as tabs like the Task Force Builder's: new units, second-hand hulls, war stores, the fleet's crews and refits, and the government's budget, intelligence and war measures.
5. **War starting and ending.** Built, untested: the sides turn hostile when the war starts, and hold fire in a ceasefire. The rules decide when. At war, the two sides become hostile and weapons are freed. At a ceasefire, they hold fire.
6. **The neighbour's commander.** Built for ships, untested: every hour of war, the neighbour's ships that the rules give new orders are sent on their new routes. The rules' plans for the attacker become game orders for its groups: waypoints, patrol zones, attacks and returns to port.
7. **Merchant traffic.** Each side's merchant ships, added by the mod at one end of a sea lane and removed at the other. Losses feed the economy and politics. Figures for trade need sources.
8. **Results.** Built, untested: ships, shore sites and aircraft lost are reported as they go, and so are damage and rounds left. Each loss counts in the accounts, support and the end of the war.

## What goes

- The campaign map, its panels and its hand-built controls. Removed.
- The rules' own war model: movement, search, battles, air missions and auto-resolve. The game does these in the mission. The rules keep them for the console app, and the neighbour's commander still plans with them.

## Not yet known

- How a whole theatre's forces run at ×3000.
- How to add aircraft to an airfield in a running mission. No safe way has been found yet, so delivered aircraft would wait for the next load.
- How often the game itself drops the speed. Some attack runs cut it to ×20.
- How a year of peace feels at ×5000: about 1.8 real hours.
- At high speed the game simplifies some behaviour on purpose: above ×50, aircraft fly a simpler flight model, and some attack runs release from further out.
