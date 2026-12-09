# Sacred Defence: proposed flows

This document gives a new flow for every task in [task-flows.md](task-flows.md), and names where players have met each flow before. Terms follow [ux-model.md](ux-model.md).

Prior art comes first from Sea Power itself, then from other naval and strategy games:

- **Sea Power** campaign views: the port view (CampaignCityView), the Task Force Manager and deployment map, Task Force Air Ops, the airbase status view, and the tactical view's patrol zones.
- **CMO**: Command: Modern Operations.
- **HOI4**: Hearts of Iron IV.
- **RTW**: Rule the Waves.
- **RTS**: real-time strategy games in general, such as Company of Heroes or StarCraft.

A **Rules** mark means the flow needs a change to the campaign rules, not only to the interface.

## Names for groupings

Each name is Sea Power's own.

| Name | Holds | Made by | Sea Power source |
|---|---|---|---|
| **Task Force** | Surface ships that move as one | The player | Task Force Manager, deployment map |
| **Submarine Group** | Submarines that move as one | The player | Mission editor "Add Submarine Group" |
| **Squadron** | Aircraft of one type at one base or ship | The campaign. The player cannot make or split one. | Air Ops "Squadron" |
| **Air Group** | Every squadron at one base or ship | The campaign | "Air Group", "Edit the aircraft types and squadron strengths carried by this platform" |
| **Flight** | Aircraft in the air on one mission | Launched by a patrol zone, a strike order or the Air Staff | "${leaderName} Flight" |

| **Air Staff** | Squadrons the player has handed over. The Air Staff chooses their missions every 30 minutes of war: strikes on the best target seen, escorts, fighter cover and searches. | The player, squadron by squadron | Sea Power port view "To Patrol Pool" |

Surface ships and submarines never share a grouping. Aircraft are grouped by where they are based. A patrol zone does the work of grouping aircraft for a task.

In the flows below, everything said of a task force applies to a submarine group too. The card's button reads NEW TASK FORCE or NEW SUBMARINE GROUP to match the selection. If the selection mixes surface ships and submarines, the button is off, and its tooltip says why.

## Layout

| Place | Holds | Prior art |
|---|---|---|
| **Map** | Task forces, single ships, flights, ports, airfields, contacts, patrol zones, minefields, routes | Sea Power campaign map, CMO, HOI4 |
| **Fleet list**, down the left side, always open, can be collapsed | Every task force, ship not in a task force, base and its aircraft, shore site and delivery, as a tree. Selecting in the list selects on the map. | Sea Power fleet roster in the Task Force Manager, CMO order of battle, HOI4 navy outliner |
| **Card**, bottom left | The selection: its orders, chips and units, with a row of buttons for every verb that applies | Sea Power selected group panel, CMO unit panel, RTS command card |
| **Port panel**, opens on clicking a port or airfield | Ships in port, aircraft by squadron, repairs and rearming | Sea Power port view (Leave Base, Transfer Unit) and airbase status view |
| **Top bar** | Date, funds, support, the enemy's war aim, alerts, NEXT MONTH, drawers | Sea Power top bar, HOI4 top bar |
| **Drawers** | SHIPYARD, GOVERNMENT, ENEMY, LOG | RTW and HOI4 side screens |

Every verb has a button in the card. Right-click on the map and drag-and-drop within the fleet list are faster ways to the same verbs, never the only way. No verb is reachable only from a hidden menu.

## Organising forces

| Task | Proposed flow | Prior art |
|---|---|---|
| **Create a task force** | 1. Select ships: drag a box on the map, Ctrl-click markers, or Ctrl-click rows in the fleet list or port panel. Ships may be in different sectors. 2. Press NEW TASK FORCE in the card. 3. Type a name in the box that opens, or keep "Task Force 4". | Sea Power Detach creates a task force; RTS box select and grouping; HOI4 "new task force" from selected ships |
| **Gather ships from different sectors** | As above. The task force forms on the first ship selected. The others show **joining**, with an ETA and a dashed route to it. Rules. | HOI4 ships sailing to join a fleet; Sea Power deployment map |
| **Name a task force** | Press the name in the card, or RENAME. Type. Press Enter. | Sea Power patrol zone rename and Group Name field; HOI4 click-to-rename |
| **Add a ship** | Drag the ship's row onto the task force, or onto a ship in it, in the fleet list. Dragging a ship onto a ship in no group forms a new task force that the target leads. Dragging a ship out of its group onto nothing detaches it. Or select the ship and press JOIN, then choose the task force from its list. A right-click on the ship's row shows the same list as a submenu. The ship shows joining, with an ETA. | Sea Power Formation Manager: its own drag rules, word for word; Sea Power's "Join Formation" submenu |
| **Add a ship in port to a task force at sea** | As adding a ship. While dragging, a hint names the drop's order and the ETA. | Sea Power Leave Base; the Windows Explorer drag label, "Move to X" |
| **Remove a ship** | Select its row in the card. Press DETACH. The ship becomes its own task force, named after it, and stops where it is. In port, it stays in port. | Sea Power Detach, word for word: "Create a single-ship task force named after this ship" |
| **Move a ship to another task force** | Drag its row onto the other task force. | Sea Power Task Force Manager; HOI4 |
| **Disband a task force** | Press DISBAND in the card. Each ship stops where it is as a single ship. | Sea Power Disband Group |
| **Merge two task forces** | Drag one task force's row onto the other in the fleet list. A prompt asks "Merge Task Force 2 into Task Force 1?". The second keeps its name. Ships at sea show joining. | Sea Power, word for word: "Drag its header onto another task force to merge it", and "Merge X into Y?" |
| **See every task force** | Read the fleet list. It is the game's Formation Manager: tabs for All, Surface, Subs, Air, Helos and Ground, plus Zones. Each task force is one row with "2 x DD, 1 x FFG" under its name, and a crown on its leader. Its orders show in a tooltip and in the card. | Sea Power Formation Manager |
| **Find one ship** | Open its tab in the fleet list. Double-click its row to centre the map on it. | Sea Power Formation Manager |
| **See a ship's full details** | Double-click its row, or press INFO. Opens the game's unit reference, if the mod can call it; otherwise a details window. | Sea Power Info button (OpenInformationCommand) |

## Moving and positioning

| Task | Proposed flow | Prior art |
|---|---|---|
| **Send a force somewhere** | Select it. Move the pointer: a dashed route shows, with arrival time and fuel on arrival. Right-click to go to that point. | RTS; CMO; Sea Power tactical view |
| **Send part of a force** | Select rows in the card. Press DETACH. Right-click the map. | Sea Power Detach |
| **Go to a point inside a sector** | Right-click the point. The order is the point, not the sector's middle. | RTS; CMO. The rules accept a point already. |
| **Make a route with several stops** | Shift+right-click adds each stop. The full route and its time show before each click. | RTS waypoints; CMO; Sea Power "Add/Remove waypoints". Rules. |
| **Patrol one or more sectors with ships** | Attach the task force to a patrol zone (see Patrol zones). The ships sail between its sectors and go home for fuel in turn. | Sea Power patrol zone "Attached Units"; HOI4 naval missions over sea regions. Rules. |
| **Hold** | Press HOLD. The force stops where it is. HOLD also cancels a move. | Sea Power "Hold"; RTS stop |
| **Stay in port** | Ships in port stay until ordered out. The port panel lists them. | Sea Power port view and Leave Base |
| **Bring a force home** | Press RETURN TO BASE. Or right-click a port, which highlights as a target under the pointer. | Sea Power "Return to Base" |
| **Go home for fuel** | Automatic, as now. The card shows a fuel chip with hours until the force must turn. An alert comes 12 hours before, not after. | CMO bingo fuel; HOI4 repair threshold |
| **Rearm at sea** | Automatic, as now. Supply ships show a rearm icon in the card. Each rearm writes a log entry. | CMO underway replenishment |
| **Make a long passage** | As sending. The preview runs through the passage and shows the total hours. | CMO route preview |
| **Lay mines** | Draw a minefield zone (see Patrol zones). Minelayers attached to it lay the mines when war starts. | HOI4 naval minelaying mission over sea regions |

## Patrol zones

One noun covers patrols, strikes, fighter cover and minefields: the **patrol zone**. Sea Power uses the same noun and the same parts in its tactical view.

| Task | Proposed flow | Prior art |
|---|---|---|
| **Create a patrol zone** | 1. Press PATROL ZONE on the map. 2. Choose a type: Combat Air Patrol, Maritime Patrol, Anti-Surface Warfare or Minefield. 3. Click sectors to add or remove them. 4. Press Enter. The zone is named "CAP Zone 1" and so on. | Sea Power Patrol Zone tool: the same types, "Add/Remove Points", "CAP Zone ${Number}"; HOI4 mission regions |
| **Assign ships or aircraft** | Drag a task force, a squadron or a whole base onto the zone in the fleet list. Or select them and press ASSIGN, then choose the zone from its list. A squadron's row also has the list at its right. Types are checked: fighters cannot join an Anti-Surface Warfare zone without strike weapons. | Sea Power "Attached Units", "Attach Airbase", "Type mismatch" |
| **See a zone's state** | Click the zone. Its card shows aircraft on station, aircraft in reserve, ships attached and the last contact. | Sea Power "Aircraft on station", "Reserve aircraft" |
| **Guard a task force with fighters** | Create a Combat Air Patrol zone with the task force as its parent. The zone moves with the force. Rules. | Sea Power patrol zone "Parent" and "Rotates with parent" |
| **Strike a sector** | An Anti-Surface Warfare zone. Aircraft attack what is found there. The zone card says "waiting for a target" until something is seen. | Sea Power ASuW zone; HOI4 naval strike mission |
| **Change or remove a zone** | Select it. Press EDIT to add or remove sectors, RENAME, or DELETE. Its units return to **Idle**. | Sea Power "Delete zone", rename |

## Aircraft

| Task | Proposed flow | Prior art |
|---|---|---|
| **Find your aircraft** | Each airfield and carrier shows a count of aircraft on its icon. Click it to open the port panel, which lists squadrons. The fleet list shows them under each base. | Sea Power airbase status view and Task Force Air Ops |
| **Patrol or strike over sectors** | Assign the squadron to a patrol zone. | Sea Power patrol zones |
| **Strike one contact now** | Select a squadron or base. Right-click the contact. Choose STRIKE. Range and the flight's time out show before the click. Rules. | CMO attack order; HOI4 port strike |
| **Escort a strike** | Assign fighters to the same Anti-Surface Warfare zone as the strike aircraft. They fly as escorts. Under the Air Staff, it chooses escorts itself. | CMO strike escorts |
| **Know which aircraft have orders** | Every squadron is in one of three states, shown by an icon on its row and on its base: **Idle**, a patrol zone, or **Air Staff**. Idle aircraft stay on the ground. A campaign starts with every squadron Idle. | Sea Power airbase status; RTS idle units |
| **Hand squadrons to the Air Staff** | Select one or more squadrons, or a whole Air Group. Press AIR STAFF in the card. Or choose Air Staff in the squadron's list at the right of its row in the fleet list, where the game puts an air formation's control mode. | Sea Power port view "To Patrol Pool" |
| **Take squadrons back** | Select them. Press IDLE, or assign them to a patrol zone. | Sea Power port view, removing from a pool |
| **See what the Air Staff is doing** | Flights it launches carry the Air Staff icon on the map. Each launch writes a log entry: "Air Staff: strike on G6, 4 Q-5". | CMO message log |
| **Notice idle aircraft in war** | An IDLE AIRCRAFT alert in the top bar counts the squadrons with no orders. Pressing it selects them. | RTS idle worker button |
| **See what a flight is doing** | Click the flight marker. Its card shows mission, base and time left. | Sea Power tactical view; CMO |
| **Recall a flight** | Select it. Press RETURN TO BASE. Rules. | Sea Power "Return to Base" |

## Looking after ships

| Task | Proposed flow | Prior art |
|---|---|---|
| **Change crew level** | Select one or more ships: card rows, fleet list rows, or a whole task force. Press 100%, 50% or 15% in the card. The button's tooltip shows the change in running cost and readiness for the whole selection. | RTW crew and reserve status; RTS buttons acting on the whole selection |
| **Change crew level across the navy** | Press Ctrl+A in the fleet list, or select a branch of it. Then as above. | Windows and RTS select all |
| **Put off a refit** | Select ships. Press DELAY REFIT. The tooltip shows the readiness cost. | RTW refit and overhaul choices |
| **Repair a damaged ship** | Press RETURN TO BASE. The ship goes to the nearest port that can mend its damage. Hovering a port shows what it can mend. | Sea Power port status (Repairs, Rearming) |

## Buying

| Task | Proposed flow | Prior art |
|---|---|---|
| **Buy a new ship** | 1. SHIPYARD. 2. Set the number. 3. Press BUY. 4. A confirmation shows total price, running cost after, crew needed, delivery date and port. 5. Press CONFIRM PURCHASE. | Sea Power "Confirm Purchase"; RTW and HOI4 production |
| **Compare classes** | Sort by any column: price, speed, range, weapons, crew. Press INFO for the game's unit reference. | RTW design lists; Sea Power Task Force Builder |
| **Buy a second-hand ship** | SHIPYARD, SECOND-HAND tab. Credit terms are columns: payment a month and months to pay. Then as buying new. | RTW foreign purchases |
| **Cancel a purchase** | SHIPYARD, DELIVERIES tab. Press CANCEL on the row. The refund shows first. Rules. | RTW cancel construction; HOI4 remove from queue |
| **See what is on order** | SHIPYARD, DELIVERIES tab.  | RTW fleet list shows ships under construction |
| **Buy war stock** | SHIPYARD, WAR STOCK tab. Set the number of reloads. Press BUY. | RTW and HOI4 production |
| **Buy mines** | SHIPYARD, WAR STOCK tab. Placing them is a minefield zone on the map. | HOI4 |

## Government and the enemy

| Task | Proposed flow | Prior art |
|---|---|---|
| **Ask for more budget** | GOVERNMENT. No change. | RTW budget requests |
| **Set intelligence spending** | GOVERNMENT. Each level shows its cost and how much it narrows the estimate. | HOI4 intelligence agency; RTW |
| **See the enemy's forces** | ENEMY drawer: the estimate, the war aim, suppliers to the enemy and the enemy's doctrine as known. | HOI4 intelligence ledger; RTW intelligence reports |
| **See suppliers' moods** | GOVERNMENT. No change. | |
| **War measures** | GOVERNMENT. Rules of engagement are reworked later. | |
| **See debts** | GOVERNMENT, FINANCE section: each loan, its payment a month and months left. | RTW finance screen |
| **Start a new campaign** | The pause menu, with a confirmation. Not a drawer. | Every game: new game sits in the menu |

## Time, battles and the record

| Task | Proposed flow | Prior art |
|---|---|---|
| **End a month in peace** | Press NEXT MONTH. A month report window lists what happened, each line linked to the map. Close it to go on. The same lines go to the LOG. | Civilization end turn; RTW turn report |
| **Run the war** | The game's time panel. No change. | Sea Power; HOI4 |
| **Settle a battle** | The BATTLE alert opens the battle's card: forces on each side, then AUTO RESOLVE or FIGHT. The clock waits until it is settled. | Total War auto resolve or fight |
| **Read a report** | The REPORTS alert opens the newest report. All reports are in the LOG. | Sea Power After Action Report |
| **See what happened** | LOG, filtered. Each row centres the map. | HOI4 and CMO message logs |
| **See who controls each sector** | A legend in the map's corner explains the fill colours. | HOI4 map modes and legends |
| **See the enemy's aim** | Top bar, in peace and war. In peace it is the intelligence estimate. | HOI4 shows an enemy's war goal |
| **Visit the tactical view** | TACTICAL VIEW in the top bar. No change. | |
| **Leave the campaign view** | BACK. Saving is automatic. | |

## What is still new

Every flow above has a source. These parts have no close one and need a second look:

1. **Peace in months, war in real time, on one map.** RTW and Total War both switch between turns and real-time battles, but neither runs the campaign itself in real time during war. Needed because the war is fought on the campaign clock.
2. **Patrol zones built from sectors.** Sea Power's zones are drawn freely. Sectors are needed because the rules move forces and fight battles by sector. HOI4 sea regions are the nearest match.
3. **Minefield as a patrol zone type.** Sea Power's zones have no minefield type. It keeps one tool for "these units work in these sectors". It could be its own MINEFIELD tool instead.

4. **The Air Staff.** A real military term, but no game shows it as a place to hand aircraft to. Sea Power's Patrol Pool is the nearest match. Kept because the player must choose to let the campaign fly their aircraft, and needs a name for what they hand them to.

These parts of the current build have no prior art and this proposal removes them:

- One "Unassigned" marker per sector holding every ship not in a group.
- Making a group as a side effect of moving or joining.
- A ship that leaves its group and keeps sailing to the group's old destination.
- Rename hidden in a right-click on a title.
- Air orders given one aircraft and one sector at a time, as standing orders with no sign of it.
- Aircraft with no orders flown by the Air Staff without the player choosing it.
- STORES and BATTLES drawers.

## Rules changes needed

1. Task force membership while joining, with an ETA.
2. Routes with several stops.
3. Patrol zones over several sectors, for ships and aircraft, with fuel rotation for ships.
4. Patrol zones with a parent task force.
5. One-off strikes on a contact.
6. Recalling a flight.
7. Cancelling a delivery, with a refund.
8. Minefields over several sectors.
9. Aircraft with no orders stay on the ground. The Air Staff flies only squadrons handed to it. Older saves replay differently.

## Decisions made

1. Groupings are named **Task Force**, **Submarine Group**, **Squadron**, **Air Group** and **Flight**.
2. The fleet list stays open down the left side.
3. No undo. An order stands once given.
4. The **Air Staff** flies only squadrons the player hands to it. Aircraft with no orders are **Idle**.
