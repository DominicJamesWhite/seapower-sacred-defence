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
- **Merchant traffic:** a mission can hold civilian routes. Each route has waypoints, the classes and nations allowed, the most units out at once, the time between spawns, and the side the ships belong to. The game has 31 merchant classes, including a Super Tanker, a bulk carrier and a container ship.
- **Time:** the game's speed steps go up to ×5000. config.ini caps tactical missions at ×100. The game's own dynamic campaign raises its cap to ×3000.

## What the game does not do

- **No side has a commander.** Groups follow their waypoints, patrol zones, flight deck orders and rules of engagement, and nothing more. No code in the game gives a side strategic orders.
- **No economy, deliveries, refits or politics.**
- **No place for a mod's data in a save.** No hook exists for it.

## What the mod adds

1. **The campaign mission.** One mission for the place, with both sides' forces at their ports and airfields, built from the rules' starting forces. The mod raises the time cap for this mission only, in code, without changing config.ini. Built, untested in the game: the main menu's buttons load it, and the two sides are neutral in peace.
2. **The mod's state in each save.** Money, orders on the slipway, politics and the neighbour's plans go into a section of the save file. A Harmony patch on the step that writes the save's last parts adds it, and the mod reads it back from the mission file on load.
3. **Peace on the clock.** Each game month the rules keep the accounts. New ships appear at the home port when delivered. A ship going into a long refit leaves the mission and comes back when the refit ends. Crew levels apply.
4. **Screens for buying and upkeep.** A shop, the budget, deliveries and refits, as panels over the Tactical View. They follow the game's own styles and layouts.
5. **War starting and ending.** The rules decide when. At war, the two sides become hostile and weapons are freed. At a ceasefire, they hold fire.
6. **The neighbour's commander.** The rules' plans for the attacker become game orders for its groups: waypoints, patrol zones, attacks and returns to port.
7. **Merchant traffic.** Civilian routes along each place's sea lanes, with each side's trade sailing them. Losses feed the economy and politics. Figures for trade need sources.
8. **Results.** Each unit lost is reported to the rules, for the accounts, support and the end of the war.

## What goes

- The campaign map, its panels and its hand-built controls.
- The rules' own war model: movement, search, battles, air missions and auto-resolve. The game does these.
- The rest of docs/continuous-map.md, which was a plan for the campaign map.

## Not yet known

- How a whole theatre's forces run at ×3000.
- How to add aircraft to an airfield in a running mission. No safe way has been found yet, so delivered aircraft would wait for the next load.
- How often the game itself drops the speed. Some attack runs cut it to ×20.
- How a year of peace feels at ×3000: about 3 real hours.
- At high speed the game simplifies some behaviour on purpose: above ×50, aircraft fly a simpler flight model, and some attack runs release from further out.
