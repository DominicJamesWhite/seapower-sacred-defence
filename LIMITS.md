# Known limits

This file lists what Sacred Defence does not do yet, and what has not been tested. Remove an item once it is fixed or tested.

## Campaign mission

Nothing in this section has been run in the game.

- **The campaign mission replaces the campaign map.** The main menu's SACRED DEFENCE button and NEW CAMPAIGN load the campaign as one tactical mission.
- **Peace is long.** Across 40 seeds, peace lasts 37 to 96 months before the war, with a median of 68. At x5000 a month takes about 9 real minutes, so the median peace takes about 10 hours.
- **Time runs up to x5000 in peace and x3000 in war.** The limit applies to the campaign mission and to game saves made from it.
- **Each game save of the campaign mission has a copy of the campaign beside it.** The copy has the save's name with ".sacred" added. Loading the save puts the campaign back as it was then. A save copied without its ".sacred" file loads as a plain mission.
- **Leaving the mission and coming back resets details.** The mission is built again from the campaign: ships return to where they last were, but waypoints given in the game are cut to their last point.
- **The game's damage and rounds replace the campaign's for units in the mission.** They are reported at each 10-minute step in which they change. Ports in the campaign do not mend or rearm a ship in the mission: what the game shows is what the campaign keeps.
- **Aircraft losses are counted by type.** When a side has fewer aircraft of a type than the mission began with, at two 10-minute steps running, the difference is reported lost. Which aircraft of the type is marked lost is a guess: those that started in the air go first.
- **Ships in refit leave the mission.** A ship going into refit, or one left without a crew, is removed from the sea. It comes back at its home port when it serves again.
- **Delivered aircraft wait for the next load.** No safe way has been found to add aircraft to an airfield in a running mission.
- **The shipyard window has five pages.** BUILDER sells new units and cancels new orders. SECOND-HAND buys offered hulls. STORES orders one full reload of the fleet's weapons of a kind at a time. FLEET sets each ship's crew level and puts off or allows its refit. GOVERNMENT sets the budget and intelligence, and in war the war measures.
- **Mines are not sold in the Tactical View.** The campaign map's mine orders are gone, and no game order for laying them is linked yet.
- **The shipyard window updates only while open,** once for each batch of campaign steps.
- **The shipyard window takes the game's window template from the Formation Manager's.** If the game does not give it, the window has Noesis's default look, and the log says so.
- **The shipyard icon is drawn for the mod.** It uses the frame, fill and ship silhouette of the game's Formation Manager icon, with a gantry crane added.
- **No merchant traffic yet.** The game loads civilian routes for aircraft and helicopters only, so merchant ships must be added as units of a side, as the game's own Hormuz mission does. The number of sailings and the cost of a loss need sources.
- **The neighbour's aircraft fly by the game's flight deck AI,** not by the campaign's air staff. The neighbour's ships take the campaign's orders every hour of war.
- **The map is the largest the game allows,** 5,000 nm along its edge. A theatre needs only a few hundred km.

## Tactical view

- **New aircraft wait for the next session.** No safe way was found to add aircraft to an airfield while a mission runs. A flight bought or delivered during a session appears in the next one.
- **Your ships keep their tactical orders.** The campaign may give one of your ships a new order during a session, such as going home for fuel at midnight. The alert log shows it, but the ship is not steered. The order applies when you return to the campaign view, unless you have sent the ship somewhere yourself. Only enemy ships get new routes while you play.
- **Aircraft fuel is matched by type.** A flight in the air when the session opens gives its aircraft the fuel it had left in the campaign. Aircraft are matched to the campaign's by type and side, so two flights of one type may swap fuel. A flight's fuel is counted as km flown at cruising speed, including time on station. Its shortest-legged aircraft sets it.
- **Untested: setting an aircraft's fuel.** The tactical view writes each aircraft's fuel once it has spawned. It is not known whether the game accepts that.
- **Fuel in the tactical view is worked out from positions.** Sea Power gives fuel only to aircraft. The campaign reads each ship's position every 10 minutes and burns fuel for the average speed. A sprint and a stop inside those 10 minutes burn less than they should.

## Campaign view

- **The globe on the campaign map is untested in the game.** Zone outlines, routes and rings may not draw correctly on it. If the globe fails to start, the map stays flat and the log says so.
- **The campaign map is moving off hexagons.** docs/continuous-map.md has the stages. Done: the campaign map is the game's 3D globe, as in the Tactical View; one position conversion for both views, home ports at their real places, and shore sites at the same spot on the map and in the tactical view. Ships sail round the land, on a 2 km map of sea and land made from Sea Power's own terrain heights; a ship's area is the one whose middle is nearest. Ports other than the home ports still stand at a hexagon's middle. Fuel to the nearest port is measured by sea round the land, along the 2 km squares, which can run up to about 8% longer than the route a ship sails. The objective, landings and air patrols' search areas still use areas. Enemy waters for an air patrol's or strike's target area are judged at the area's middle. Fighters, anti-air sites and ships that defend against a strike are still those in its target area. Since strikes aim at a point, the air strategy's median war in the sweep fell from 30 to 17 days with its win rate unchanged; the cause is not yet known. The two islands maps have no real map and keep area-to-area moves.
- **The calendar year is a placeholder.** The game's time panel shows a full date, and the campaign has no calendar of its own. The year starts at 1980, a placeholder until a start year is chosen.
- **Contacts show where they were last seen.** An enemy marker stays where it was seen until it is seen again or 6 hours pass. Its label gives its age. The map cannot fade a marker.
- **The preview line runs from the lead ship.** With a force selected, the pointer shows the lead ship's route to the zone under it. The arrival time is the slowest ship's.
- **Air orders are for whole sectors.** A strike aims at a sector with a contact in it, and a patrol zone is made of sectors, not of a drawn shape.
- **A right-click is matched to the force under the pointer by what the game reports first.** If the game reports the map before the marker, a right-click on another of your forces moves to its zone instead of joining it.
- **Zones out of fuel range are not dimmed.** The fuel ring round the selected force shows its range. The zones beyond it look the same as the rest.
- **Fuel on arrival assumes a steady speed.** It takes the share of fuel above the reserve that the trip uses at cruising speed.
- **The map highlights one marker.** The game's map selects one group at a time. Other markers in a selection get a white ring instead.
- **A patrol zone's name moves only when the map is drawn again.** A CAP zone following a task force shows its fill with the task force, but its name stays until the next order or change of markers.
- **Ships stay 12 hours in each sector of a patrol zone.** The figure is a design choice, not taken from any source.
- **CAP fighters stay on their old sector until relieved.** When a CAP zone changes, fighters already on station finish their time there.
- **Intelligence reveals the enemy's aim and doctrine at level 1.** Any spending on intelligence shows both. Better intelligence only narrows the estimate of forces.
- **Air Staff flights have no icon on the map.** Their map label ends in ", Air Staff". The fleet list marks them with a star.
- **INFO opens the game's own reference.** It shows the class as the game models it. A double-click on a shipyard row opens the campaign's details: price, build time and running cost.
- **Old saves play back differently.** The save is a list of orders. Saves from before patrol zones used orders that no longer exist, such as mines and fly with a mission, and aircraft then flew without being handed to the Air Staff.

## Not yet tested in the game

Nothing in the tactical view has run in the game yet. These are the most likely to fail:

- **Holding fire.** During a ceasefire, every unit's weapons are set to hold. The enemy AI may set its own units' weapons free again.
- **Deliveries during a session.** A ship delivered while the tactical view is open should appear at its port. None of the command-line test campaigns had a ship due during a session.
- **Enemy aircraft.** It is not known whether the enemy AI launches aircraft from its airfields.
- **Aircraft losses.** Losses are worked out by counting each type at the end of a session, in the air and on the ground. The count has never been checked against a real mission.
- **Shore sites and bought airbases.** Each stands in the middle of its sea cell, so some may end up on water.
- **Fuel range ring.** Selecting one of your forces on the map should ring it with its fuel range at cruising speed. The ring is drawn round the force's place on the map, which is its zone's station, not its exact position.
- **The war on the game's clock.** In war, the game's time panel should show and run the campaign: each 10 minutes of game time is one campaign step, and a battle pauses it. Forces should move on the map as it runs. Untested: whether the time panel's own date stays on the campaign's time, and how smooth the markers move at 3000 times.
- **Selecting and ordering on the map.** Untested in the game:
  - Ctrl+click and the Ctrl+drag box, which may also pan the map;
  - the selection surviving the map being drawn again after an order;
  - menus opening at the pointer;
  - clicking sectors while a patrol zone is drawn;
  - the patrol zone fills, the selection rings, the routes with stops and the dashed preview;
  - double-clicking the home port or a zone's name;
  - Escape, Enter and Ctrl+A, which the game may also act on;
  - a single click on a port or airbase, which works only if the game reports the place itself under the pointer;
  - INFO opening the game's reference window over the campaign view.
- **The campaign view's panel.** The fleet list with its drags, the card's buttons, the drawers, the purchase window, the month's report, the details window and the legend have never been drawn by the game. Most likely to fail: the drags and double-clicks in the fleet list, the sortable column heads and the windows' layout. If the panel fails to load, the campaign view shows no bar at all, and BepInEx/LogOutput.log names the line.
- **The fleet list on the game's Formation Manager.** The game's drag behaviour is attached in code, and the tree's styles are based on the game's own. Untested: whether a drop on nothing reaches the game as no target, which is what detaches a ship; the squadron order lists; rows staying open after a refresh.
- **NEW CAMPAIGN on the main menu.** It asks in the game's own message box, then starts a new campaign and opens it. If the box will not open, the button asks to be pressed again within 5 seconds.
- **The game's message log, document window and airbase window.** The log is copied into the game's message log, which keeps the last 300 entries and has no filters or links to the map. Reports open in the game's document window, whose layout is loaded into the campaign screen by its asset path; if it does not load, the mod's own windows open instead. The airbase window shows aircraft only: the campaign keeps no fuel or ammunition stock at bases. All three are untested in the game.
- **The game's message box and menu style.** The message box is made by name, because its type is internal to the game. Menus take the game's menu item style. Both are untested in the campaign view.
- **Cell names on the map.** Each cell's name is a faint label in its top-left corner. Labels may crowd at low zoom.
- **Load time.** The map is 4,900 nautical miles across, close to the game's 5,000 limit. The game estimates 0.9 GB of memory for its terrain. A slow load would make dipping in and out painful. A smaller map is the fallback.

## Fuel model

- **Ranges are missing for many classes.** 13 classes have a published range at one speed only. They use a guessed V₀ of 14 knots. V₀ is the speed at which the engines burn as much fuel as everything else on board. Aggressive, Jianghu I, Luda and Newport have no usable range, so theirs is guessed from their endurance. tools/research/fuel-and-speed.md has the figures.
- **Combined plants fit only between their figures.** Ships with separate cruise and boost engines, such as the Type 21 and Petya II, burn far more above the changeover speed than one curve allows. Between their published speeds the interpolation follows the figures. Outside them it does not.
- **Ships in the campaign view sail only at cruising speed.** No order sets a speed yet, so a sprint or a slow patrol is possible only in the tactical view.
- **Supply ships' own fuel is not counted.** They are taken to draw on the fuel they carry for others.
- **Stores limit only Soviet ships.** No source gave food and stores endurance for Western, Chinese or Argentine surface ships, so only fuel limits them.
- **Submarines and nuclear carriers count days at sea, not fuel.** Leaf has no cruising speed in the catalogue, so it counts days too.

## Campaign

- **Island theatres are not on the map.** Both keep their hand-made zones.
