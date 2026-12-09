# Sacred Defence: nouns and verbs

This document lists every thing the player deals with (nouns) and everything they can do (verbs). It gives each one name, one meaning and one place in the interface. The interface is built from it.

The inventory comes from the code: the 37 orders the campaign accepts, the data it keeps, and every label the campaign view shows today.

## How to read the tables

- **Name** is the one word the player sees, in the bar, the drawers, the map, tooltips and the log.
- **Shown as** is how the player sees it without asking: an icon, a figure, a colour or a mark on the map.
- **Today** is what the interface does now, where that is a problem.

## 1. The decisions the player makes

The player makes decisions whose results show months or years later, without knowing the enemy's real strength or plans. The interface has three jobs for each decision:

- give the player what they need to make it well;
- show what they cannot know as uncertainty, not hide it or fake it;
- tie the result back to the decision when it shows.

The decisions fall into four timescales. Each table gives the trade-off, what the player needs, what they cannot know, and when the result shows.

### Years: shaping the navy

These decisions are made in peace. Most of their results show only in the war.

| Decision | Trades off | Needs to know | Cannot know | Result shows |
|---|---|---|---|---|
| **What to buy** | What a class adds, against its price, running cost, crew and build time | What it adds against each plan the enemy might follow. Running cost after, against the budget. Crew needed, against people free. Delivery date, against when war might come. | The enemy's real fleet, its plan and the war date | In the war. Earlier, if it pushes the war back. |
| **New or second-hand** | A cheap hull now, against age, a refit on arrival and years of payments | Age, years of life left, the refit, the payments and the seller | — | At delivery, in running costs, and in each month's payments |
| **Hulls or staying power** | More ships, against war stock to rearm them and mines to lay | How long the fleet's weapons last in a war, and what a reload costs | How long the war will last | In the war, when ships run out of missiles |
| **Who to buy from** | The best class for the price, against depending on a supplier that may stop spare parts in a war | Each supplier's mood, and what makes it cool | Which suppliers will stop parts once war starts | When war starts |
| **How hard to deter** | Spending on strength now, against money for other things | That strength pushes the war back, and roughly how far. The signs the enemy is getting ready. | The war date. Some leaks are lies. | Each month the war does not start. At the end, the years of delay won. |
| **Budget and intelligence** | More money or a clearer picture, against support for the navy and money | Support lost each month, and how much the estimate narrows | — | Each month, in support and in the estimate's range |

### Months: keeping the navy ready

| Decision | Trades off | Needs to know | Result shows |
|---|---|---|---|
| **Crew level** | Running cost against readiness | Running cost and readiness at each level, and how long readiness takes to rebuild | Each month in costs. In the war, in how ready the unit is. |
| **Putting off a refit** | Ships at sea now, against readiness falling while the refit is overdue | How much readiness falls each month | Each month, in readiness |
| **Where to lay mines** | Closing a sector to the enemy, against harm to your own and neutral shipping | Which sectors the enemy's plans need. Which sectors your own shipping uses. | When war starts |

### Days: the war

| Decision | Trades off | Needs to know | Cannot know | Result shows |
|---|---|---|---|---|
| **Where to put each force** | Control of a sector, against the risk to the ships there | Who controls each sector, and why: whose ships, aircraft, missiles, submarines and mines can strike it | Where unseen enemies are | Hours to days, in control and in losses |
| **How long to stay out** | Presence, against fuel, provisions and weapons running down | Each ship's fuel, provisions and weapons, the trip home, and what is left on arrival | — | When ships must go home |
| **What aircraft do** | Striking, patrolling or guarding, against losses and time to rearm | Range, the threat in the sector, and what is there | Unseen enemies | Hours, in reports |
| **Calling up people** | Crews later in the war, against cost and support | When they arrive | How long the war will last | Weeks |
| **Using a ceasefire** | Repairing and rearming, against moving forces into place | Days left, and what each ship needs | When the war resumes | When the war resumes |
| **Rules of engagement** | To be reworked | — | — | — |

### Minutes: battles

| Decision | Trades off | Needs to know | Result shows |
|---|---|---|---|
| **Fight or auto resolve** | Control of the battle, against the time it takes | Both sides' strength, reach, and who has found whom | At once, in a report |

### What follows for the interface

1. **Show uncertainty as a range, and say how sure it is.** "3 to 5 frigates" with the intelligence level, not "4 frigates".
2. **Show the time a decision plays out over.** A purchase shows its delivery date beside the range of dates war might come.
3. **Show the effect on what matters, not only the price.** Buying a class shows the running cost after, the crew it takes, and the sectors whose control it would change.
4. **Tie results back to causes.**
   - A report says why a battle went as it did, such as "no air cover" or "out of missiles".
   - The end of the campaign shows which purchases and decisions mattered, and how many years of delay deterrence won.
5. **Do not ask for a decision the player has nothing to base it on.** If the information is not in the game yet, the decision waits.

### Not built yet

These are in the design but not in the game. The interface should not show them until they are:

- standing orders for battles, such as spread out or mass together;
- the enemy changing what it buys in answer to the player's purchases;
- planting your own leaks to push the war back.

## 2. Nouns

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
| **Group** | Units you have put together to move as one. It has a name. | A marker on the map | Also called "force" and "Task Group" |
| **Unassigned** | Units in no group. Each sector's unassigned ships show as one marker. | A marker on the map named "Unassigned" | Called "Reserve", which also means a crew level and a fuel margin |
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

## 3. Verbs

Each verb has one name and one place. **Map** means done on the map. **Card** means the selected force's card. A drawer is named in capitals.

### Forces

| Verb | Object | When | Where | What the player sees before and after |
|---|---|---|---|---|
| **Select** | A group, unassigned ships, a flight | Any | Map: left-click. FLEET: click a row. | The card opens. The map shows the force's route and rings its destination. |
| **Move** | The selected force, or the units selected in its card | Any | Map: right-click a sector | Before: a dashed route, arrival time and fuel on arrival. After: the route turns solid. |
| **Detach** | Units selected in the card | Any | Card: DETACH button | The units become a new group, selected on the map, ready to move |
| **Join** | The selected force, onto another of yours | Any | Map: right-click the other force | The two markers become one |
| **Disband** | A group | Any | Card menu | Its units become unassigned |
| **Rename** | A group | Any | Card: right-click the name | The new name on the marker |
| **Set crew** | A unit, to 100%, 50% or 15% | Any | Card: right-click a row | Running cost and readiness before and after, in the menu |
| **Put off refit** | A unit | Peace | Card: right-click a row | Readiness cost, in the menu |

### Aircraft

| Verb | Object | When | Where | What the player sees |
|---|---|---|---|---|
| **Strike** | Aircraft, against a sector | War | Map: right-click a sector with aircraft selected, then choose | Distance and "in range" before. A flight marker after. |
| **Patrol** | Aircraft, over a sector | War | As above | As above |
| **Guard** | Aircraft, over your own forces in a sector | War | As above | As above |
| **Release** | Aircraft, back to the air staff, who choose their missions | War | Card: right-click a row | Status shows "Air staff" |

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

## 4. Collisions to fix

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
   - The player sees **Group** for named groups and **Unassigned** for the rest.
   - "Force" stays only as a column heading for both.
6. **Neighbour and enemy** both mean the other side. It becomes **Enemy**.
7. **Contact and battle**: a contact is an enemy you have seen, and a battle is a fight waiting to be settled. Battle cards stop saying CONTACT.
8. **Splitting off happens without being asked.** Today a right-click with some units selected quietly makes a new group. It becomes an explicit **Detach**.

## 5. Where things live

Each drawer answers one question.

| Place | Question | Holds |
|---|---|---|
| Map | Where is everything, and where should it go? | Forces, contacts, places, control, routes, all movement and air orders |
| Card | What is this force, and can it keep going? | The selected force: place, orders, arrival, range, its units' fuel, weapons, damage and crew |
| Top bar | How am I doing? | Date, funds, support, and in war the enemy's aim, its will, peace pressure and weapons free. Alerts. |
| FLEET | What do I have? | Every force and shore site. A click selects on the map. |
| SHIPYARD | What can I buy? | New, second-hand, war stock, mines, deliveries |
| GOVERNMENT | Where do money, people and backing come from? | Budget, support, people, debt, intelligence, the enemy estimate, suppliers, call-ups |
| LOG | What happened? | Reports and every log entry, filtered, each tied to a place |

STORES and BATTLES stop being drawers:

- War stock and mines move to SHIPYARD.
- Battles are alerts that open their cards.
- Reports join the LOG.

## 6. Rules every screen follows

1. Every noun the player sees has its one name from this document, and a tooltip saying what it is in one line.
2. Every figure says what full or good looks like: 4/8, not 4.
3. Every colour has a meaning given in a legend or a tooltip.
4. Every verb shows its cost or result before the player commits, where it has one.
5. Every verb is done in one place. A second way in, such as a FLEET row selecting on the map, leads to that place rather than doing the verb itself.
6. Nothing happens to the player's forces that they did not ask for, without an alert.

## 7. Decisions made

1. Units in no group are **Unassigned**.
2. Crew levels are shown as the share of a full crew: **100%**, **50%** and **15%**.
3. One hexagon is a **Sector**.
4. The enemy's war aim shows in **peace** too, as the intelligence estimate sees it.
5. **Weapons free** will be reworked as rules of engagement, later.
