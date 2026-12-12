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
- **Civilian traffic:** the game has 31 merchant classes, 13 fishing craft, 9 civil aircraft and whales. A mission's `[CivilianRouteN]` sections run traffic without help: the game spawns ships, submarines, aircraft or helicopters of the allowed types on the neutral side, every `SpawnInterval` seconds (a random value between two bounds), up to `MaxUnits` at once. Each one follows the route's waypoints and is removed at the last. A route can be switched off and on while the mission runs. The game's mission Breakthrough uses this for merchant ships through a strait.
- **Time:** the game's speed steps go up to ×5000. config.ini caps tactical missions at ×100. The game's own dynamic campaign raises its cap to ×3000.

## What the game does not do

- **No side has a commander.** Groups follow their waypoints, patrol zones, flight deck orders and rules of engagement, and nothing more. No code in the game gives a side strategic orders.
- **No economy, deliveries, refits or politics.**
- **No place for a mod's data in a save.** No hook exists for it.

## What the mod adds

1. **The campaign mission.** One mission for the place, with both sides' forces at their ports and airfields, built from the rules' starting forces. Time runs at the game's own speeds; jumps of 24, 168 and 720 hours are run by the rules. Built and seen in the game: the main menu's buttons load it, and the two sides are neutral in peace.
2. **The mod's state with each save.** Built, untested: each game save of the campaign mission gets a copy of the campaign's file beside it, named after the save with ".sacred" added. Loading the save puts that copy back, so money, orders, politics and the neighbour's plans match the save.
3. **Peace on the clock.** Built, untested: the rules keep a month's accounts every 30 game days, which may start the war. New ships appear at their home port when delivered. A ship going into refit, or left without a crew, leaves the mission and comes back at its home port when it serves again. Crew levels apply.
4. **Screens for buying and upkeep.** Built and seen in the game: four windows with the game's window template, each opened from its own button in a row under the compass: SHIPYARD (new units and second-hand hulls, as tabs like the Task Force Builder's), STORES (war stock and mines), FLEET (crews, refits and minefields) and GOVERNMENT (budget, intelligence and war measures). The shipyard window was seen in the game with all five pages as tabs, opened from the bar of window buttons; the split into four is untested.
5. **War starting and ending.** Built, untested: the sides turn hostile when the war starts, and hold fire in a ceasefire. The rules decide when. At war, the two sides become hostile and weapons are freed. At a ceasefire, they hold fire.
6. **The neighbour's commander.** Built for ships, untested: every hour of war, the neighbour's ships that the rules give new orders are sent on their new routes. The design:
   - **Ships:** the attacker's main force gathers outside its port, then sails in groups, each a formation in the game. Carriers and supply ships stay one area behind, with escorts. Submarines spread out, one to an area. The fleet goes home when it has lost half its strength. It sails again without its crippled ships, once the rest are armed and mended of light damage.
   - **The defender:** sails against landings, against warships near its coast or the objective, and against a blockade.
   - **Aircraft:** the mod picks the most valuable group of targets the enemy tracks, and strikes it from several bases at once. Patrol aircraft search one area each. The game's own AI flies the rest.
7. **Merchant traffic.** Built, not yet seen in the game, except that the computer does not attack merchant ships yet. The design:
   - **Ships:** merchant ships sail the place's shipping lanes as neutral units, in peace and war, on the game's own civilian routes, one route each way along each lane. The mod sets each route's spawn interval from the sailings, and switches a route off when its lane is closed.
   - **Numbers:** the rules count every sailing, at the place's real daily count. Each place uses a sourced 1980s count where one exists, and a sourced count from today where not, from tools/research/sailings.md. A place with no sourced count has no traffic.
   - **On the map:** one ship stands for 20 real sailings at every place, a design choice. Hormuz, at 92 a day, shows about 5 at sea at once. Malacca, at 220, shows about 11. The busiest places hold the most ships, and the game slows less than with every sailing shown.
   - **Who attacks them:** the player may. The computer side may attack any merchant ship bound for the player's ports, as Iraq did to ships trading with Iran in 1984–88.
   - **What keeps them away:** each merchant ship hit near a lane keeps a share of sailings away for a while, as insurers raise their rates. Either side may also declare a lane closed. This war measure stops most traffic at once, as in 2026, but builds outside pressure fast and angers suppliers.
   - **Outside pressure:** pressure for a ceasefire grows each day with the share of normal sailings that do not sail. It replaces the fixed daily rise. A war that leaves trade alone builds little pressure.
   - **Blame:** ships sunk, and sailings kept away by attacks or a closure, count against the side that caused them, in suppliers' views of it.
   - **Income:** the player's income from trade falls with the share of its own trade that does not sail.
8. **Results.** Built, untested: ships, shore sites and aircraft lost are reported as they go, and so are damage and rounds left. Each loss counts in the accounts, support and the end of the war.
9. **Mines.** Built, untested in the game:
   - **Where mines live:** the rules keep every mine. A field holds hundreds, too many for the game's own `sea_mine` units.
   - **On the map:** the player's fields are drawn in blue with the game's polygon drawing. An enemy field is drawn in red once known, after one of its mines is hit or the field is swept.
   - **Hits:** the rules roll a hit for each ship as its path enters a field, in real time and in jumps. In real time the mod sets off one game `sea_mine` at the ship, so the game does the damage. In a jump the rules do the damage.
   - **Laying:** in the FLEET window, a minelayer is given one of the player's fields, or MARK FIELD hands over the map's polygon tool to draw a new one. Minelayers load mines at their home port, sail into the field and lay, as in Command: Modern Operations' mining missions. Mines are bought 50 at a time in the STORES window.
   - **Both sides:** the attacker lays mines too, anywhere at sea, including off the defender's ports and lanes, as Iran did in 1987–88. Neutral ships lost in a field count against the side that laid it.
10. **Signs of life.** Built, untested in the game. Fishing boats, airliners and whales, from tools/life.csv, which takes its figures from tools/research/signs-of-life.md. The game's civilian routes run the boats and airliners, as they run the merchant ships:
   - **Numbers:** a place or kind with no sourced row has none. Every scale is a design choice: one boat on the map for 80 at sea, at most 3 from one port, one airliner for 20 movements, 2 whales. Where a source counts a whole fleet rather than boats out, half are taken to be at sea.
   - **Fishing boats:** the region's own kinds, such as dhows in the Arabian seas, sampans in East Asia and stern trawlers off the Falklands. They sail from a named fishing port to a ground within 40 km, stop there to fish for the rest of their trip, and sail home. Boats with no named port, such as the Chinese boats at the Northern Limit Line, come and go at the outer sea areas.
   - **Airliners:** fly to and from each civil airport on the map with a sourced count of movements, on three fixed bearings from 250 km out.
   - **Whales:** humpback and fin whales, the kinds the game has, where a source records them, in the months a source gives. The game moves them itself.
   - **Time of day and season:** from tools/timing.csv and tools/research/civil-timing.md. Airliners follow a sourced day and each airport's hours; European airports swing with the season. Fishing boats keep their sourced trip lengths, departure hours, rest days and closed seasons. The Hormuz lane is busier from March to November.
   - **In war:** airliners fall to 1.8% of normal, as at Dubai on 2 March 2026. Fishing falls with the share of merchant sailings, a design choice, as no source gives the fall in fishing. A boat or airliner hit counts against the side that fired, as a merchant ship does. In 1988 USS Vincennes shot down Iran Air 655 over the Gulf, killing 290 people.

## What goes

- The campaign map, its panels and its hand-built controls. Removed.
- The rules' own battles and auto-resolve. Removed: the game fights every battle. The rules keep movement, search and air missions for time jumps and the console app, and the neighbour's commander still plans with estimates of what each side could do.

## Not yet known

- How a whole theatre's forces run at ×3000.
- Whether the game's AddVehicle works on a running airfield. Delivered aircraft use it where the airfield already holds their type.
- How often the game itself drops the speed. Some attack runs cut it to ×20.
- How a year of peace feels at ×5000: about 1.8 real hours.
- At high speed the game simplifies some behaviour on purpose: above ×50, aircraft fly a simpler flight model, and some attack runs release from further out.
