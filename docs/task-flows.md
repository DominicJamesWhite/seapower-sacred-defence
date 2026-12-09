# Sacred Defence: how each task is done today

This document lists every task a player can do in the campaign view, the steps each takes today, and what goes wrong. It describes the build at commit 1037430.

Terms follow [ux-model.md](ux-model.md). A **marker** is one force drawn on the map. The **card** is the panel at the bottom left that shows the selected marker.

## Organising forces

| Task | Steps today | Problems |
|---|---|---|
| **Create a group** | 1. Left-click an Unassigned marker. 2. Ctrl-click rows in the card. 3. Right-click one of the rows. 4. Choose "New group". | The menu that creates a group is hidden on a ship row. The group is named "Task Group 4" with no chance to name it. Ships can only come from one marker, so one sector and one kind: ships and submarines are separate markers. |
| **Create a group, second way** | 1. Select a marker. 2. Select rows. 3. Right-click a sector on the map. | A new group is made without being asked for, as a side effect of moving. |
| **Create a group, third way** | 1. Select a marker. 2. Right-click an Unassigned marker. | Joining onto an Unassigned marker quietly makes a new group of both. |
| **Create a group from ships in different sectors** | No way to do it, except by moving them all into one sector first and grouping them there. | Common need, such as gathering escorts from two ports, has no path. |
| **Name a group** | 1. Select the group. 2. Right-click its title in the card. 3. Choose Rename. 4. Type. 5. Press OK. | Renaming is hidden in a right-click on a title. Nothing hints that the title has a menu. |
| **Add a ship to a group** | 1. Left-click the marker the ship is in. 2. Click its row. 3. Right-click the group's marker on the map. | The ship sails to the group. That is a move as well as a join, and the move is not shown before the click. The group's own card cannot add ships. |
| **Add a ship in port to a group at sea** | As above. | The ship leaves port to chase the group. There is no "join when it arrives" or "join where it is". |
| **Remove a ship from a group** | 1. Select the group. 2. Right-click the ship's row. 3. Choose "Remove from group". | The ship keeps sailing to the group's old destination, now as Unassigned. Nothing says so. |
| **Move a ship from one group to another** | 1. Select the first group. 2. Click the ship's row. 3. Right-click the second group's marker. | Works, but nothing on the screen says it can be done. |
| **Disband a group** | 1. Select the group. 2. Select every row. 3. Right-click a row. 4. Choose "Remove from group". | No disband verb. |
| **Merge two groups** | 1. Select one group. 2. Right-click the other group's marker. | The first group's name is lost, and its ships sail to the second without a preview. |
| **See every group at once** | Open FLEET. | FLEET lists a group once for each sector it has ships in. |

## Moving and positioning

| Task | Steps today | Problems |
|---|---|---|
| **Send a force to a sector** | 1. Left-click its marker. 2. Move the pointer over the sector to see the route, arrival and fuel. 3. Right-click the sector. | The ships aim for the sector's middle. Nothing shows which sectors the force can reach and come back from. |
| **Send part of a force** | 1. Select the marker. 2. Select rows. 3. Right-click a sector. | If the force is a group, the ships quietly become a new group. If they are Unassigned, they stay in the same marker until they leave the sector. |
| **Send a force to a point inside a sector** | No way to do it. The rules accept a point (goto), but the map does not. | A ship cannot be placed at a headland or a chokepoint within a sector. |
| **Patrol one sector with ships** | 1. Send the force to the sector. It stays there. | Staying is the only behaviour. There is no patrol, search or screen. Nothing on screen says the ships will stay. |
| **Patrol several sectors with ships** | No way to do it. A force has one destination. | No route with more than one stop, no patrol line, no area made of several sectors. |
| **Hold a force in port** | Do nothing, or send it to the home port's sector. | There is no "stay in port" order. |
| **Bring a force home** | Right-click the home port's sector. | The port is not marked as a target. |
| **Send ships home for fuel** | Automatic, when fuel falls to the trip home plus a margin. | The player is not asked, and the alert comes after the ship has turned. |
| **Rearm at sea** | Automatic, if a supply ship that carries munitions is in the same sector. | Nothing shows which ships can rearm others, or that it happened. |
| **Cancel a move** | Right-click the sector the force is in now. | No cancel verb. |
| **Make a long passage** | Send a ship to a sector beyond the passage. | The preview stops at the passage. Nothing shows how long it takes. |
| **Lay mines** | Automatic once war starts, in the sector chosen in STORES. | Nothing shows which ships lay them or how fast. |

## Aircraft

| Task | Steps today | Problems |
|---|---|---|
| **Find your aircraft** | Find the Unassigned aircraft marker by the airfield or carrier. Or open FLEET. | Aircraft on a carrier and at an airfield in the same sector share one marker. |
| **Patrol a sector** | 1. Left-click the aircraft marker. 2. Right-click a sector. 3. Choose "Patrol". | The order is standing: the aircraft fly it every time they are ready, for the rest of the war. Nothing says so. One sector per aircraft. |
| **Patrol several sectors** | Repeat for each aircraft: select its row, right-click a sector, choose Patrol. | No patrol area made of several sectors. Each aircraft is ordered alone. |
| **Strike a sector** | As patrolling, choosing "Strike". | Strikes only fly if something of value was seen there lately. Nothing says the strike is waiting for a target. |
| **Strike a contact** | Right-click the contact's sector, not the contact. | Right-clicking the contact itself does the same as its sector, which is not obvious. |
| **Guard a force with fighters** | As patrolling, choosing "Guard" over the force's sector. | Guard is tied to a sector, not to the force. If the force moves, the fighters guard empty sea. |
| **Escort a strike** | Automatic: the air staff keeps a share of fighters for escorts. | The player cannot choose escorts. |
| **Hand aircraft back to the air staff** | 1. Select the marker. 2. Right-click an aircraft's row. 3. Choose "Air staff decides". | Hidden in a row menu. Applies to that one aircraft unless several rows are selected. |
| **See what aircraft are doing** | Flights show on the map with a heading line. The STATUS column shows each aircraft's mission. | A flight marker cannot be selected for orders. |
| **Recall a flight** | No way to do it. | |

## Looking after ships

| Task | Steps today | Problems |
|---|---|---|
| **Change crew level** | 1. Select the ship's marker. 2. Right-click its row. 3. Choose 100%, 50% or 15%. | One ship at a time, even with several rows selected. The cost and readiness change is not shown before choosing. |
| **Change crew level across the navy** | Repeat for every ship. | No way to act on many ships at once. |
| **Put off a refit** | Right-click the ship's row, "Put off refit". Peace only. | Readiness cost not shown before choosing. |
| **Repair a damaged ship** | Send it to a friendly port, or to the home port for heavy damage. | Which ports mend which damage is only in a tooltip. |
| **Find one ship** | Open FLEET, guess which force it is in, click it, look in the card. | FLEET lists forces, not ships. No search. |
| **See a ship's full details** | Point at its name in the card for a tooltip. | No details view: weapons by type, sensors, speed, age, refit date, history. |

## Buying

| Task | Steps today | Problems |
|---|---|---|
| **Buy a new ship** | 1. Open SHIPYARD. 2. Scroll to the class. 3. Press ORDER. | One press spends the money. No confirmation and no quantity. Where and when it arrives is in a tooltip on the button. |
| **Compare classes** | Read across the rows. | Only weapon counts and costs. No speed, range, sensors or size. |
| **Buy a second-hand ship** | 1. Open SHIPYARD. 2. SECOND-HAND tab. 3. Press BUY. | Credit terms and the refit due on arrival are in tooltips. |
| **Cancel a purchase** | No way to do it. | |
| **See what is on order** | SHIPYARD, ON ORDER tab. | Separate from FLEET, where the ships will appear. |
| **Buy missiles in reserve** | 1. Open STORES. 2. Press ORDER RELOAD for a warfare area. | The amount is fixed at one full reload. |
| **Buy mines** | 1. Open SHIPYARD. 2. Find "Mines" in the list. 3. Press ORDER. | Mines are bought in one drawer and placed in another. |
| **Choose where mines go** | 1. Open STORES. 2. Press a sector name. | Sectors are picked from a list of names, not on the map. |

## Government

| Task | Steps today | Problems |
|---|---|---|
| **Ask for more budget** | GOVERNMENT, press +10%, +25% or +50%. | Clear. |
| **Set intelligence spending** | GOVERNMENT, press a level. | What each level buys is in a tooltip. |
| **See the enemy's forces** | GOVERNMENT, under "NEIGHBOUR'S FORCES". | Kept in the government drawer, far from the map and the shipyard where the player uses it. |
| **See suppliers' moods** | GOVERNMENT, supplier flags. | Clear. |
| **Weapons free, reservists, conscripts** | GOVERNMENT, war measures. | Rules of engagement to be reworked. |
| **See debts** | No way to do it. | Payments for second-hand ships are taken without being shown. |

## Time, battles and the record

| Task | Steps today | Problems |
|---|---|---|
| **End a month in peace** | Press NEXT MONTH. | What happened shows for 8 seconds, then only in the LOG. |
| **Run the war** | Use the game's time panel. | Clear. |
| **Settle a battle** | 1. Press the BATTLE alert. 2. Press AUTO RESOLVE or TACTICAL VIEW on its card. | The battles drawer has no tab: it opens only from the alert. |
| **Read a report** | Press the REPORTS alert. | Reports sit in the battles drawer, apart from the log. |
| **See what happened** | Open LOG and filter. | Clear. |
| **See who controls each sector** | Look at the sector colours. | No legend. |
| **See the enemy's aim and progress** | Top bar, in war. | Hidden in peace. |
| **Visit the tactical view** | Press TACTICAL VIEW. | Clear. |
| **Start a new campaign** | GOVERNMENT, press NEW CAMPAIGN twice. | Starting over lives in the government drawer. |
| **Leave the campaign view** | Press BACK. | Clear. Saving is automatic. |

## What the problems have in common

1. **Orders are hidden.** Creating, renaming and disbanding groups, crew, refits and air staff all sit in right-click menus with no sign that they exist.
2. **Verbs happen as side effects.** Moving makes groups. Joining moves ships. Removing a ship leaves it sailing on.
3. **Forces are tied to sectors.** A marker is a group or kind in one sector, so a group spread over sectors is several markers, and ships in different sectors cannot be gathered.
4. **Missions are too narrow.** Ships can only go and stay. Aircraft can only be tasked one sector at a time, with standing orders the player is not told about.
5. **Only one ship at a time.** Crew, refit and air staff orders do not apply to a selection.
6. **No previews for most verbs.** Only moving shows its result before the click.
7. **Things the player owns are split up.** Mines, missiles in reserve, deliveries and the enemy estimate are each in a different drawer from where they are used.
