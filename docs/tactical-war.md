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
- **Merchant ships:** the game has 31 merchant classes, including a Super Tanker, a bulk carrier and a container ship. A mission's civilian routes spawn aircraft and helicopters only. Missions can also place ships on a neutral side, as `[NeutralVessel]` entries with `AutomateRoute=True`. The game's missions hold 536 of them, mostly fishing boats.
- **Time:** the game's speed steps go up to ×5000. config.ini caps tactical missions at ×100. The game's own dynamic campaign raises its cap to ×3000.

## What the game does not do

- **No side has a commander.** Groups follow their waypoints, patrol zones, flight deck orders and rules of engagement, and nothing more. No code in the game gives a side strategic orders.
- **No economy, deliveries, refits or politics.**
- **No place for a mod's data in a save.** No hook exists for it.

## What the mod adds

1. **The campaign mission.** One mission for the place, with both sides' forces at their ports and airfields, built from the rules' starting forces. Time runs at the game's own speeds; jumps of 24, 168 and 720 hours are run by the rules. Built and seen in the game: the main menu's buttons load it, and the two sides are neutral in peace.
2. **The mod's state with each save.** Built, untested: each game save of the campaign mission gets a copy of the campaign's file beside it, named after the save with ".sacred" added. Loading the save puts that copy back, so money, orders, politics and the neighbour's plans match the save.
3. **Peace on the clock.** Built, untested: the rules keep a month's accounts every 30 game days, which may start the war. New ships appear at their home port when delivered. A ship going into refit, or left without a crew, leaves the mission and comes back at its home port when it serves again. Crew levels apply.
4. **Screens for buying and upkeep.** Built and seen in the game: a shipyard window, opened from a button on the Tactical View's bar of window buttons, with the game's window template. Its pages, as tabs like the Task Force Builder's: new units, second-hand hulls, war stores, the fleet's crews and refits, and the government's budget, intelligence and war measures.
5. **War starting and ending.** Built, untested: the sides turn hostile when the war starts, and hold fire in a ceasefire. The rules decide when. At war, the two sides become hostile and weapons are freed. At a ceasefire, they hold fire.
6. **The neighbour's commander.** Built for ships, untested: every hour of war, the neighbour's ships that the rules give new orders are sent on their new routes. The rules' plans for the attacker become game orders for its groups: waypoints, patrol zones, attacks and returns to port.
7. **Merchant traffic.** Not built. The design:
   - **Ships:** merchant ships sail the place's shipping lanes as neutral units, in peace and war. The mod adds each one at one end of a lane and removes it at the other.
   - **Numbers:** the rules count every sailing, at the place's real daily count. Each place uses a sourced 1980s count where one exists, and a sourced count from today where not, from tools/research/sailings.md. A place with no sourced count has no traffic.
   - **On the map:** one ship stands for 5 real sailings at every place, a design choice. Hormuz, at 92 a day, shows about 18 at sea at once. Malacca, at 220, shows about 44. The busiest places hold the most ships, and the game slows less than with every sailing shown.
   - **Who attacks them:** the player may. The computer side may attack any merchant ship bound for the player's ports, as Iraq did to ships trading with Iran in 1984–88.
   - **What keeps them away:** each merchant ship hit near a lane keeps a share of sailings away for a while, as insurers raise their rates. Either side may also declare a lane closed. This war measure stops most traffic at once, as in 2026, but builds outside pressure fast and angers suppliers.
   - **Outside pressure:** pressure for a ceasefire grows each day with the share of normal sailings that do not sail. It replaces the fixed daily rise. A war that leaves trade alone builds little pressure.
   - **Blame:** ships sunk, and sailings kept away by attacks or a closure, count against the side that caused them, in suppliers' views of it.
   - **Income:** the player's income from trade falls with the share of its own trade that does not sail.
8. **Results.** Built, untested: ships, shore sites and aircraft lost are reported as they go, and so are damage and rounds left. Each loss counts in the accounts, support and the end of the war.
9. **Mines.** Not built. The design:
   - **Where mines live:** the rules keep every mine, as now. The game's `sea_mine` unit is not used, because a field holds hundreds of mines.
   - **On the map:** each known field is drawn as a map symbol, as the harbour berths are.
   - **Hits:** the rules roll a hit for each ship crossing a field, in real time and in jumps. The mod then damages the ship in the game.
   - **Laying:** the player marks a field on the map and gives minelayers to it. They load mines at port, sail there and lay, as in Command: Modern Operations' mining missions. Mines are bought on the shipyard window's STORES page.
   - **Both sides:** the attacker lays mines too, anywhere at sea, including off the defender's ports and lanes, as Iran did in 1987–88. Neutral ships lost in a field count against the side that laid it.

## What goes

- The campaign map, its panels and its hand-built controls. Removed.
- The rules' own war model: movement, search, battles, air missions and auto-resolve. The game does these in the mission. The rules keep them for the console app, and the neighbour's commander still plans with them.

## Not yet known

- How a whole theatre's forces run at ×3000.
- Whether the game's AddVehicle works on a running airfield. Delivered aircraft use it where the airfield already holds their type.
- How often the game itself drops the speed. Some attack runs cut it to ×20.
- How a year of peace feels at ×5000: about 1.8 real hours.
- At high speed the game simplifies some behaviour on purpose: above ×50, aircraft fly a simpler flight model, and some attack runs release from further out.
