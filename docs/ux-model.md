# Sacred Defence: nouns and verbs

This document lists every thing the player deals with (nouns) and everything they can do (verbs). It gives each one name, one meaning and one place in the interface, where a player would expect to find it.

The inventory comes from the code: the 37 orders the campaign accepts, the data it keeps, and every label the campaign view shows today.

## How to read the tables

- **Name** is the one word the player sees, in the bar, the drawers, the map, tooltips and the log.
- **Shown as** is how the player sees it without asking: an icon, a figure, a colour or a mark on the map.
- **Today** is what the interface does now, where that is a problem.

## 1. Nouns

### Places

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Sector** | One hexagon of the map, such as G6. Forces move between sectors. | Outline and faint name on the map | The code says zone, the design says area, and the log says "off your coast". The player sees a label with no word for what it is. |
| **Home port** | Your naval base. Ships refuel, rearm and are repaired there. | The game's port icon | "Your naval base" in one place, "port" in another |
| **Airfield** | Where your land-based aircraft fly from | The game's airfield icon | Clear |
| **Objective** | The place the enemy wants, such as the shipping lane or the islands | Amber outline and name on the map | Its outline colour is not explained anywhere |
| **Control** | Who holds a sector in war: you, the enemy, contested or nobody | Sector fill colour | No legend and no tooltip, so the colours mean nothing to a newcomer |

### Your forces

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Navy** | Everything you own | FLEET drawer | Clear |
| **Unit** | One ship, submarine, aircraft or shore site | A row in a list | Clear |
| **Class** | The type of a unit, such as Osa II | Name in the row, flag beside it | Clear |
| **Task Force** | Surface ships you have put together to move as one. It has a name. | A marker on the map | Called "group", "force" and "Task Group" |
| **Submarine Group** | Submarines you have put together to move as one. It has a name. | A marker on the map | Shares one marker per sector with other submarines |
| **Unassigned** | Ships and submarines in no task force or submarine group | Its own marker, named after the ship | Each sector's unassigned ships show as one marker called "Reserve", which also means a crew level and a fuel margin |
| **Squadron** | Aircraft of one type at one base or ship | A row in the port panel | Aircraft are listed one by one |
| **Air Group** | Every squadron at one base or ship | A count on the base's icon | Aircraft share an Unassigned marker by the base |
| **Air Staff** | The planners who fly the squadrons the player hands to them | An Air Staff icon on the squadron, its base and its flights | Flies every aircraft without orders, with no sign of it |
| **Idle** | A squadron with no orders. It stays on the ground. | An Idle icon, and an IDLE AIRCRAFT alert in war | Does not exist: aircraft with no orders go to the air staff |
| **Flight** | Aircraft in the air on a mission | A marker with a heading line | Clear, but a flight cannot be selected for orders |
| **Shore site** | A missile battery, radar, SAM site or airbase on land | A dot on the coast | Clear |
| **Minefield** | Mines laid in a sector | A dot in the sector | Clear |

### The state of a unit

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Fuel** | Share of a full load. A ship heads home when it is down to the fuel to get home, plus a margin. | Gauge icon and % | Its tooltip says "range to the reserve": a third meaning of reserve |
| **Provisions** | Days of food and stores at sea. Only some Soviet-built ships are limited by them. | Days, only when short | Called "Stores", which is also the name of a drawer about missiles |
| **Weapons** | Rounds left of a full load, in the game's three areas: ASuW, AAW, ASW | left/full | Clear once the abbreviations are learnt; the tooltip spells them out |
| **Damage** | Share of the unit destroyed. Light damage is mended in any friendly port, heavy only at home. | % in amber or red | Clear |
| **Crew level** | The share of a full crew aboard: 100%, 50% or 15%. Fewer people cost less but make the unit less ready. | % in the CREW column, beside the readiness chevrons | Shown as the words Full, Reduced and Reserve; "Reserve crew" is the third meaning of reserve |
| **Readiness** | How well the crew can fight: Green, Trained or Seasoned | One to three chevrons | Clear |
| **Refit** | Months in dock every few years. Readiness falls while it is overdue. | Status word | Clear |

### Money and people

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Funds** | Money in hand | Top bar | The code says treasury, the log says money |
| **Budget** | Money granted each year | Government drawer | Clear |
| **Running cost** | What the navy costs a year: crews, fuel and upkeep | Shipyard header | "RUNNING" and "RUN/YR" are shorthand |
| **People** | Trained sailors not yet in a crew, and how many are trained a year | Government drawer | "PEOPLE FREE" in one place, "free of" in another |
| **Debt** | Monthly payments for second-hand ships bought on credit | Nowhere | Not shown at all |

### Politics and intelligence

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Support** | The government's backing for the navy. Low support cuts the budget. | Top bar, % | Clear |
| **Suppliers** | The nations that sell to you, and how each sees you | Flags with a mood | Clear; spare parts being stopped is only in a tooltip |
| **Intelligence** | Spending that narrows the estimate of the enemy's forces | Government drawer | Clear |
| **Enemy estimate** | What intelligence says the enemy has, as a range | Government drawer | Headed "NEIGHBOUR'S FORCES": the enemy has two names |

### The war

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Enemy** | The other side, in peace and war | Red | Called "the neighbour" in peace and in the log, "enemy" in war |
| **War aim** | What the enemy wants and how close it is: troops landed, days of blockade or losses inflicted | Top bar chip. In peace, as the intelligence estimate sees it. | Hidden in peace, when it matters most for planning |
| **Enemy will** | The enemy's will to fight. At 0% it gives up and you win. | Top bar, % | Clear |
| **Peace pressure** | Outside pressure for a ceasefire. At 100% both sides must stop. | Top bar, % | Clear |
| **Ceasefire** | Days when both sides repair and rearm, then the war goes on | Top bar, days left | Clear |
| **Weapons free** | Permission to attack the enemy's own coast and ports | Government drawer | To be reworked as rules of engagement |
| **Contact** | An enemy force you have seen, where it was last seen | Red marker with its age | Battle cards are also titled "CONTACT" |
| **Battle** | A fight waiting to be settled. The clock stops until it is. | Alert, and a card | Clear once the card is open |
| **Report** | What a finished battle or air strike cost each side | Card | "After action report" in one place, "reports" in another |

### Buying

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Shipyard item** | A class you can order new | Row in the shipyard | Clear |
| **Second-hand offer** | An old hull for sale, for a limited time | Row in the shipyard | Clear |
| **Delivery** | Something bought and not yet arrived, with months left | Shipyard list | Called "ON ORDER", while "order" also means a movement order |
| **War stock** | Spare missiles and torpedoes held ashore, by warfare area, used to rearm | STORES drawer | Has three names: "war stock", "stores" and "reload" |
| **Mines** | Mines held ashore, and the sector they will be laid in when war starts | STORES drawer | Bought in the shipyard but placed in another drawer |

### Time

| Name | Meaning | Shown as | Today |
|---|---|---|---|
| **Month** | The step of peace | Top bar | Clear |
| **Campaign clock** | War time, run by the game's time panel | The game's time panel | Clear; the year is a placeholder |
| **Log** | Everything that has happened, newest first | LOG drawer | Clear |

## 2. Verbs

Each verb has one name and one place. **Map** means done on the map. **Card** means the selected force's card. A drawer is named in capitals.

### Forces

| Verb | Object | When | Where | What the player sees before and after |
|---|---|---|---|---|
| **Select** | A task force, submarine group, unassigned ship or flight | Any | Map: left-click. FLEET: click a row. | The card opens. The map shows the force's route and rings its destination. |
| **Move** | The selected force, or the units selected in its card | Any | Map: right-click a sector | Before: a dashed route, arrival time and fuel on arrival. After: the route turns solid. |
| **Detach** | Units selected in the card | Any | Card: DETACH button | The units become a new task force or submarine group, selected on the map, ready to move |
| **Join** | The selected force, onto another of yours | Any | Map: right-click the other force | The two markers become one |
| **Disband** | A task force or submarine group | Any | Card menu | Its units become unassigned |
| **Rename** | A task force or submarine group | Any | Card: right-click the name | The new name on the marker |
| **Set crew** | A unit, to 100%, 50% or 15% | Any | Card: right-click a row | Running cost and readiness before and after, in the menu |
| **Put off refit** | A unit | Peace | Card: right-click a row | Readiness cost, in the menu |

### Aircraft

| Verb | Object | When | Where | What the player sees |
|---|---|---|---|---|
| **Strike** | Aircraft, against a sector | War | Map: right-click a sector with aircraft selected, then choose | Distance and "in range" before. A flight marker after. |
| **Patrol** | Aircraft, over a sector | War | As above | As above |
| **Guard** | Aircraft, over your own forces in a sector | War | As above | As above |
| **Hand to Air Staff** | Squadrons or an Air Group. The Air Staff then chooses their missions. | Any | Card: AIR STAFF button. Fleet list: drag onto Air Staff. | An Air Staff icon on the squadron and on its flights |
| **Stand down** | Squadrons, back to Idle on the ground | Any | Card: IDLE button | An Idle icon on the squadron |

### Buying and stores

| Verb | Object | When | Where | What the player sees |
|---|---|---|---|---|
| **Buy** | A shipyard item, a second-hand offer, war stock or mines | Any | SHIPYARD, one tab each | Price, running cost after, crew needed and delivery time, before buying |
| **Lay mines in** | A sector | Peace | Map: right-click a sector while placing mines | The chosen sector outlined |

### Government

| Verb | Object | When | Where | What the player sees |
|---|---|---|---|---|
| **Ask for budget** | An extra 10%, 25% or 50% | Any | GOVERNMENT | Support lost each month, before choosing |
| **Set intelligence** | None, or levels 1 to 3 | Any | GOVERNMENT | Cost a year, and how much the estimate narrows |
| **Weapons free** | The war | War | To be reworked as rules of engagement | Extra pressure for peace, and suppliers cooling |
| **Recall reservists** | Once a war | War | GOVERNMENT | People arriving and when |
| **Call up conscripts** | Rest of the war | War | GOVERNMENT | People arriving and when |

### Time and battles

| Verb | Object | When | Where | What the player sees |
|---|---|---|---|---|
| **Next month** | Peace | Peace | Top bar | The month's events in the log, and an alert for anything urgent |
| **Play, pause, speed up** | The war | War | The game's time panel | The clock and forces moving |
| **Auto resolve** | A waiting battle | War | Battle card | A report card |
| **Fight** | A waiting battle, in the tactical view | War | Battle card | The tactical view opens |
| **Visit** | The tactical view, with no battle | War | Top bar: TACTICAL VIEW | The tactical view opens |
| **Show on map** | A report, a log entry, a battle | Any | Its card or row | The map centres on the place |

## 3. Collisions to fix

These are the words that mean more than one thing today. Each needs one meaning.

1. **Reserve** has three meanings: units in no group, a crew level, and the fuel kept to get home.
   - Units in no group become **Unassigned**.
   - The crew level is shown as the share of a full crew: **100%**, **50%** or **15%**.
   - The fuel margin is described in words, with no name: "fuel to get home".
2. **Order** has three meanings: buying, a ship's movement orders, and the ORDER button.
   - Buying is **Buy**.
   - Things bought and not yet arrived are **Deliveries**.
   - "Order" means only what a force has been told to do.
3. **Stores** has two meanings: the drawer about missiles and mines, and a ship's food.
   - The drawer goes; war stock and mines move into SHIPYARD as tabs.
   - A ship's food is **Provisions**.
4. **Zone, area, cell and place** all mean one hexagon. They become **Sector**.
5. **Group, force, Task Group and reserve** all mean a marker you can select.
   - Surface ships form a **Task Force** and submarines a **Submarine Group**. Ships in neither are **Unassigned**.
   - Aircraft are in a **Squadron**, part of a base's **Air Group**, and fly as a **Flight**.
   - "Force" stays only as a column heading.
6. **Neighbour and enemy** both mean the other side. It becomes **Enemy**.
7. **Contact and battle**: a contact is an enemy you have seen, and a battle is a fight waiting to be settled. Battle cards stop saying CONTACT.
8. **Splitting off happens without being asked.** Today a right-click with some units selected quietly makes a new group. It becomes an explicit **Detach**.

## 4. Where things live

| Place | Holds |
|---|---|
| Map | Forces, contacts, places, control, routes, all movement and air orders |
| Card | The selected force: place, orders, arrival, range, and its units' fuel, weapons, damage and crew |
| Top bar | Date, funds, support. In war, the enemy's aim, its will and peace pressure. Alerts. |
| FLEET | Every force and shore site. A click selects on the map. |
| SHIPYARD | New, second-hand, war stock, mines, deliveries |
| GOVERNMENT | Budget, support, people, debt, intelligence, the enemy estimate, suppliers, call-ups |
| LOG | Reports and every log entry, filtered, each tied to a place |

STORES and BATTLES stop being drawers:

- War stock and mines move to SHIPYARD.
- Battles are alerts that open their cards.
- Reports join the LOG.

## 5. Decisions made

1. Ships and submarines in no task force or submarine group are **Unassigned**.
2. Crew levels are shown as the share of a full crew: **100%**, **50%** and **15%**.
3. One hexagon is a **Sector**.
4. The enemy's war aim shows in **peace** too, as the intelligence estimate sees it.
5. **Weapons free** will be reworked as rules of engagement, later.
6. Groupings are **Task Force**, **Submarine Group**, **Squadron**, **Air Group** and **Flight**, as in Sea Power.
7. The fleet list stays open down the left side. No undo.
8. The **Air Staff** flies only squadrons the player hands to it. Aircraft with no orders are **Idle** and stay on the ground.
