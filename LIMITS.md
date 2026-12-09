# Known limits

This file lists what Sacred Defence does not do yet, and what has not been tested. Remove an item once it is fixed or tested.

## Tactical view

- **New aircraft wait for the next session.** No safe way was found to add aircraft to an airfield while a mission runs. A flight bought or delivered during a session appears in the next one.
- **Your ships keep their tactical orders.** The campaign may give one of your ships a new order during a session, such as going home for fuel at midnight. The alert log shows it, but the ship is not steered. The order applies when you return to the campaign view, unless you have sent the ship somewhere yourself. Only enemy ships get new routes while you play.
- **Aircraft fuel is matched by type.** A flight in the air when the session opens gives its aircraft the fuel it had left in the campaign. Aircraft are matched to the campaign's by type and side, so two flights of one type may swap fuel. A flight's fuel is counted as km flown at cruising speed, including time on station. Its shortest-legged aircraft sets it.
- **Untested: setting an aircraft's fuel.** The tactical view writes each aircraft's fuel once it has spawned. It is not known whether the game accepts that.
- **Fuel in the tactical view is worked out from positions.** Sea Power gives fuel only to aircraft. The campaign reads each ship's position every 10 minutes and burns fuel for the average speed. A sprint and a stop inside those 10 minutes burn less than they should.

## Campaign view

- **The calendar year is a placeholder.** The game's time panel shows a full date, and the campaign has no calendar of its own. The year starts at 1980, a placeholder until a start year is chosen.
- **Contacts show where they were last seen.** An enemy marker stays where it was seen until it is seen again or 6 hours pass. Its label gives its age. The map cannot fade a marker.
- **The preview line runs from the lead ship.** With a force selected, the pointer shows the lead ship's route to the zone under it. The arrival time is the slowest ship's.
- **Air orders are for a whole zone.** Strike, patrol and guard aim at a zone, not at a contact or a point.
- **A right-click is matched to the force under the pointer by what the game reports first.** If the game reports the map before the marker, a right-click on another of your forces moves to its zone instead of joining it.
- **Zones out of fuel range are not dimmed.** The fuel ring round the selected force shows its range. The zones beyond it look the same as the rest.
- **Fuel on arrival assumes a steady speed.** It takes the share of fuel above the reserve that the trip uses at cruising speed.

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
  - the unit list in the card, with Ctrl and Shift;
  - the selection surviving the panel's refresh each second;
  - the air menu opening at the pointer;
  - the route lines, the destination rings and the dashed preview.
- **The campaign view's panel.** The top bar, fleet columns, right-click menus, battle and report cards, the filtered log and the shipyard tables have never been drawn by the game. Most likely to fail: the right-click menus on unit rows, the crew chevrons and the found/not found eyes. If the panel fails to load, the campaign view shows no bar at all, and BepInEx/LogOutput.log names the line.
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
- **Submarine wars run long.** In the 200-campaign test, a submarine navy's war lasts a median of 118 days, against 15–25 days for other navies.
