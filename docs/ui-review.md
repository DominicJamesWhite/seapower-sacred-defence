# Sacred Defence: UI review

The campaign view makes the player read when it should let them look. The figures that decide the war are hidden, status is written as long sentences, and the clock jumps a whole day at a time. This review ranks the problems, sets out what comparable games do, and proposes a layout for each key screen.

Quoted strings come from the code as it is and from two scripted campaigns run with the command-line tool (`sacred watch balanced 3`, `sacred watch air 5`).

## 1. The main problems

### 1.1 The war has no clock you can watch

In war the main button reads `NEXT DAY` and runs the war to the next midnight in one click. `MapSession.HideClock` hides the game's own time controls. The war runs in 10-minute steps, but the player never sees them. In one test war, day 1 brought three reports at once:

> `War day 1, 03:30: Battle in G8 ...` `War day 1, 04:10: Air strike on H7 ...` `War day 1, 08:40: Air strike on G6 ...`

**Why it hurts:** forces, flights and contacts never move on screen. The player cannot react to a raid while it is under way, so the map is a picture, not a war.

### 1.2 The figures that decide the war are not shown anywhere

The war ends when the enemy's will to fight runs out (`Will`) or outside pressure forces a ceasefire (`Pressure`). The enemy wins by meeting its aim, for example by landing 1,800 troops. None of these figures appears in any panel. The top bar shows money lost instead (figures for example):

> `War day 3, 14:20   Money $334m   Budget $400m a year   Support for the navy 54%   Enemy lost $1.2bn, you lost $383m`

The player learns how close they were only when the war ends: `2 enemy landing ships put 591 troops ashore on the islands. 1868 of the 1800 it needs are ashore.` In that test campaign, the neighbour gave up in the same minute.

**Why it hurts:** the player cannot tell whether they are winning, or what to do next.

### 1.3 The map shows too little, and some of it is wrong

- **Places the player cannot find.** On the Strait of Hormuz map, reports name hex cells such as `G8` and `H7`, but cells are not labelled (`MapLabels`: "Cells are too many to name on the map").
- **Flights in the air are missing.** Aircraft are drawn only at their airfield, as `Reserve aircraft`.
- **Contacts are perfect.** The map draws every enemy surface ship (`c.Neighbour.Afloat.Where(u => u.Item.IsSurface)`), seen or not. This breaks the design's scouting rule. Enemy submarines and aircraft never appear.
- **No reach is drawn.** Weapon and sensor ranges are not drawn. Zone control has colour but no explanation. The only ring is the fuel range of the selected force.

**Why it hurts:** the design's own rule is "everything that can be shown on the map should be". At the moment, most of the war is resolved out of sight.

### 1.4 Status is written as sentences

One fleet row has up to 12 facts. The name sits on one line. The place and order sit on a second (`G8, ordered to K3`). Up to 8 comma-separated facts sit on a third:

> `readiness 82%, full crew, age 7, refit overdue 3 months, damaged 20%, anti-ship 4 of 6, anti-air 30 of 34, anti-submarine 16 of 16`

A shipyard row has a 7-fact sentence under the name: `USA, crew 217, 55 months to build, $30m a year to run, 6 anti-ship, 34 anti-air, 16 anti-submarine`. A second-hand offer has 3 sentences: `$111m, 29% of the new price. Arrives in 13 months, after your crew trains with the seller, due for a refit. Offer open 12 months more.`

**Why it hurts:** the player cannot scan a column to find the ship with low fuel or no missiles. Every row must be read in full.

### 1.5 Reports do not say who did what

> `Air strike on H7: 28 aircraft attacked. 132 missiles fired, 2 hit. You lost: T-43 minesweeper 8.`
> `Battle in G8: 52 missiles fired, 30 hit.`

These reports do not say whose aircraft attacked or whose missiles hit. Other text is broken or unclear:

- **Place names inside sentences:** `Battle in Off your coast`, `Air patrol over Off the enemy's coast: Your aircraft shot down: Nimrod MR2 5.`
- **Grammar and rounding:** `within 1 years`, `$0m a month for 10 years`, `Money $0m`.
- **Raw kind names:** the enemy estimate reads `40 to 110 strikes`, `2 to 8 patrols`.

**Why it hurts:** the player must work out the result from who lost what, and trust erodes with each broken sentence.

### 1.6 The log buries what matters

In the 6-year balanced campaign, 39 of 90 peacetime entries were `50 mines have arrived.` and 31 were refits starting or ending. In the air campaign, 43 of 73 were `... has entered service.` A war warning, such as `The neighbour's foreign minister tells a newspaper the navy will be "ready to defend our rights" within 1 years.`, gets lost among them. In the tactical view, `BattleWatcher.News` raises every new log line as a game alert.

**Why it hurts:** warning signs are the main thing peace is about, and they are hard to spot.

### 1.7 Instructions stand in for controls

- **Permanent instructions:** the fleet drawer always shows three sentences: `Select a force on the map to see it here. Right-click a zone to send it there. Tick units to split them off.`
- **Buttons named after the next state:** `REDUCE CREW` shows on a ship with a full crew. The crew button cycles from full to reduced to reserve, then straight back to full.
- **No preview before an order:** a right-click sends the force at once, with no route, arrival time or fuel shown first.
- **Commands with no button:** flight orders (`fly`), sending to a point (`goto`) and running for a set time (`wait`) are typed commands only. There is no BATTLES tab button. The drawer opens itself.

**Why it hurts:** the player has to learn the controls from text, and some orders cannot be given at all.

### 1.8 The words are not the game's

- **Battle buttons:** `FIGHT IN SEA POWER` should be TACTICAL VIEW, and `SETTLE ALL WITHOUT FIGHTING` should be the game's `Auto Resolve`.
- **Crew and damage:** `readiness 82%` stands in for the game's crew Proficiency ranks, and `damaged 20%` for its Light, Moderate and Heavy badges.
- **Unit names:** `Oliver Hazard Perry frigate 12` reads like a database row.
- **Map labels:** `Reserve ships` and `Enemy ships` label map groups.

**Why it hurts:** a Sea Power player already knows the game's icons and words. The mod throws that knowledge away.

## 2. What other games do

| Game and screen | What it does | Lesson for Sacred Defence |
|---|---|---|
| **Command: Modern Operations**, unit status panel | Fuel is a green bar with one figure for time left. The full breakdown is in an expanding section. Counts read "available/total", such as aircraft 8/12. | Use a fuel gauge with a share. Put days and range in the tooltip. Show weapons as "4/6". |
| **Command: Modern Operations**, message log options | Each message type has four boxes: show in log, pop-up that pauses, map balloon, drop to 1x speed. Clicking a message centres the map on it. | Decide for each event type whether it stops the clock, shows an alert or only goes to the log. Make every entry a link to its place. |
| **Command: Modern Operations**, time controls | 1x to 15x and "flame". While paused, step buttons run 15 seconds to 15 minutes, then pause again. | Show the game's own time controls in war. Add steps of 1 hour and 6 hours. |
| **Command: Modern Operations**, range rings | Each ring type has a fixed colour. Enemy rings are dashed. Aircraft get a separate remaining-range ring. An uncertain contact is drawn as an area. | Give fuel, sensor and weapon rings one colour each. Draw an old contact as a fading area. |
| **Rule the Waves 3**, ship list | Each row has a short status code, such as AF, RF or WU. A number in place of the code means months left in repair. | Put a status chip in each row, such as "Refit 4 mo". |
| **Rule the Waves 3**, budget and building | Building is paid monthly. The main screen predicts the cost of the whole fleet on a war footing. | Show the running cost after an order beside the budget, before the player buys. |
| **Rule the Waves 3**, battle offer | Before a battle, the game shows an estimate of the enemy force and the choice to accept or decline. | Show both sides' forces and firepower on the battle alert. |
| **Hearts of Iron IV**, top alert row | One row of icons, each with a count. Clicking one opens the screen that fixes it. | Put alert icons with counts in the top bar: battle waiting, low fuel, idle ship. |
| **Hearts of Iron IV**, naval supremacy | Each sea region shows a supremacy share. An invasion needs more than 50%. Hovering a red arrow says what is missing. | Explain zone control in a tooltip with each side's threat figure. |
| **Unity of Command II**, unit counters | Strength is a row of pips. A red "!" means out of supply. Selecting a unit outlines where it can reach. | Put a damage pip and a warning mark on map markers. Outline reachable cells before an order. |
| **Highfleet**, map view | Two rings around the fleet: blue for fuel reach, yellow for enemy tracking range. The manual tells players to move only inside the blue ring. | Draw the fuel ring and the detection ring together. Grey out cells beyond reach. |
| **Sea Power**, Task Force builder | "Points: {0}/{1}" in large white type at the top right. Each row has a flag, a class with its service year, capability icons and "{n} pts" in a fixed right-hand column. Units the player cannot afford drop to half opacity. | Lay out the shipyard the same way, with dollars in place of points. |
| **Sea Power**, Task Force Manager | Each unit card has a name with its flag, then upper-case column captions: LOADOUT, ORDNANCE, DAMAGE, ASSIGNED, PROFICIENCY. DAMAGE is a coloured badge. PROFICIENCY is a rank mark. Actions sit in a right-click menu. | Use this layout for the fleet panel, with the same colours, ranks and menu. |
| **Sea Power**, airbase status | Each stock line has a thin bar that turns from grey to orange to red. The words "Low stock" or "Insufficient stock" go with it. | Use the same bars for war stock, fuel and stores. |
| **Sea Power**, auto-resolve and time controls | Auto-resolve shows "AAW Power", "ASuW Power" and "ASW Power" for each side. The time panel has a clock, an "x1" read-out and rewind, play and fast-forward buttons. | Use AAW, ASuW and ASW as the column names. Use the game's time panel in war. |

Sea Power's own icon set has ship, submarine, aircraft, helicopter, port and airbase icons, and NTDS map symbols, the standard naval map symbols. It has no fuel, ammunition, crew or clock icons. The mod must draw its own, as it already does for the fuel gauge, in the game's icon grey (#949aa1). Its status colours are green #63b970, orange #d5a876 and red #c04a3c. Damage uses #63B970 for undamaged, #D8A03A for light and moderate, and #D35B55 for heavy.

## 3. Proposals

### Icon key

In the mockups, short codes in brackets stand for icons. Each icon shows a figure next to it. Its tooltip gives the detail.

| Code | Icon | Tooltip gives |
|---|---|---|
| `[F]62%` | fuel gauge, as the fleet list has now | days at cruising speed, days stopped, nm to reserve |
| `Light` | the game's damage badge: green, amber or red | share of strength lost, repair time and place |
| `^` `^^` `^^^` `*` | the game's Proficiency chevrons and star | rank name, readiness %, crew level |
| `4/6` under ASuW, AAW, ASW | rounds left of full load, by the game's three warfare areas | rearm rule: in port, or at sea from a supply ship |
| `[!]2` | alert, with a count | the list; a click goes to the first |
| `[S]54%` | support for the navy | trend, and where extra budget is withdrawn |
| `<2>` | NTDS hostile surface symbol, with a count | classes, age of the contact, who found it |
| `[US]` | the game's flag | supplier |

Every figure uses the game's colours: orange for low, red for short, green for ready.

### 3.1 The map at war at a glance

```
+------------------------------------------------------------------------------+
| DAY 3  14:20   << || >>  x300  | $334m  [S]54%  WILL 62%  CEASEFIRE 40%      |
| [!]2 battle  [F]1 low fuel  [+]1 delivered   | FLEET SHIPYARD STORES GOV LOG |
+------------------------------------------------------------------------------+
|  (P) Bandar Lengeh                                                           |
|      xx xx xx xx xx                     <2> 40m      xx  enemy holds         |
|    xx xx xx <5> xx ?? ??                             ??  contested           |
|      xx xx ?? ?? ??  .  .                            .   you hold            |
|    ?? ?? ?? G8 ?? ?? .  .  .            - - -  enemy ASuW reach              |
|      ?? ?? . [1]. .  .  .  .            ~~~>   flight and its route          |
|    .  .  .  .  .  .  .  . ~~~>[4] F-5E                                       |
|      .  .  .  .  (P) Khor Fakkan [A]                                         |
+------------------------------------------------------------------------------+
```

**What changed and why**

- **The clock** is the game's own time panel: the clock, the speed read-out "x300", and rewind, play and fast-forward. Each campaign step of 10 minutes follows game time. Add 1-hour and 6-hour step buttons that run, then pause, as Command does. Battles and other stopping events pause the clock.
- **The war's progress** is two figures in the top bar. WILL is the enemy's will to fight. CEASEFIRE is outside pressure. Each has a tooltip with its trend for the day. When the enemy's aim is a landing, add `TROOPS 1,277/1,800`. When it is a blockade, add `BLOCKADE 6 d`.
- **Alerts** are icons with counts, as in Hearts of Iron IV. A click selects the first one on the map.
- **Cells** carry a faint grid label when zoomed in, so `G8` can be found. Every report names a place by that label.
- **Zone control** is the fill colour. Its tooltip shows each side's threat, the damage the model says each could do to a ship entering, which is how control is worked out: `Contested · You ASuW 24 · Enemy ASuW 38 · Depth 60 m · Mines 0`.
- **Contacts** are NTDS hostile markers, drawn only where the player's side has seen them. Each fades as it ages towards the 6-hour limit. Its tooltip gives the class, the time since it was seen, and who found it.
- **Flights** in the air are map groups that move with the clock, with a dotted route to their target.
- **Ships under orders** show their whole route, not only a line to the destination.

**Framework check**

- The mod hides the game's time panel because the campaign moved on its own button. Using the panel means stepping the campaign from game time while the map is open. This has not been built.
- Cell labels can be game map labels or the mod's own layer. 84 labels may clutter the map at low zoom. Show them only when zoomed in, if the map's zoom can be read.
- Dashed rings need `StrokeDashArray` on `MapPolygon`. Noesis supports it on shapes, but it is untested here.

### 3.2 Selecting a force

```
+- TASK GROUP 1 ------------------------------------------ [Rename] [x] -+
| G8 > K3  ETA 20:40   [F] 540 nm   3 ships                              |
+------------------------------------------------------------------------+
|                    FUEL     DAMAGE  ASuW  AAW    ASW    CREW  STATUS   |
| [US] Perry 12      [F]62%   Light   4/6   30/34  16/16  ^^             |
| [GB] Sheffield 14  [F]71%   -       -     22/22  10/10  ^^^            |
| [SU] Osa II 7      [F]40%   -       4/4   -      -      ^     [!]2d    |
+------------------------------------------------------------------------+
  Tooltip on Perry's [F]62%     Tooltip on Osa II's [!]2d
  +----------------------+      +------------------------+
  | 5.8 days at 20 kn    |      | Stores for 2 days.     |
  | 19 days stopped      |      | Heads home with 1 day  |
  | 2,340 nm to reserve  |      | left.                  |
  +----------------------+      +------------------------+
```

The fuel figures are worked out from each class's published range: 4,500 nm at 20 kn for the Perry, 4,200 nm at 13.8 kn for the Sheffield and 1,800 nm at 14 kn for the Osa II. The group's range, 540 nm, is the Osa II's, because it has the shortest legs.

**What changed and why**

- **Columns, not sentences.** Each fact the current row puts in its comma list now has its own column. The player can scan down FUEL or ASuW.
- **The game's own marks.** DAMAGE is the game's coloured badge. CREW is its rank mark, mapped from readiness as the tactical view already does (`Green` below 40%, `Trained` below 80%, otherwise `Seasoned`). The crew level goes in the CREW tooltip.
- **One STATUS chip** shows the one thing that needs attention, such as `[!]2d` for low stores, `Refit 4 mo`, `In port`, `Rearming` or `No crew`.
- **Actions in a right-click menu,** as in the Task Force Manager: Full crew, Reduced crew, Reserve; Put off refit; Split off; Unit Reference. The current buttons are named after the next state. Each menu item names the state it sets, and the current state is ticked.
- **Short names.** Use the class's short name and its number, `Perry 12`, with the full class name in the tooltip. Give ships real names later, from a list per supplier.
- **Peace and war** share one panel. In peace FUEL is hidden and STATUS shows refits.

**Framework check:** Noesis tooltips already work on the fuel gauge. A right-click menu needs a `ContextMenu` in the mod's own XAML. The game's Task Force screens use them, but the mod has not tried one.

### 3.3 Giving an order

```
  Task Group 1 selected. The pointer rests over K3:

          .   .   .   .   .   .   .          ring: [F] 540 nm (Osa II 7)
      .                           .
    .      G8 [1] - - - - - - > K3  .     +---------------------------+
    .                         +---+ .     | K3   6h20   [F]31%   [!]1 |
      .                       |K3 |       +---------------------------+
          .   .   .   .   .   +---+
         cells beyond the ring are greyed out

  Right-click: go to K3.   Shift + right-click: go to this point at sea.

+- KHOR FAKKAN AIRFIELD ------------------------------------------- [x] -+
|              READY  AIR  REARM   MISSION                               |
| [US] F-5E     2/6    4    -       Guard G7       [Strike][Patrol][Guard]|
| [CN] Q-5      5/8    -    3 2h10  Air staff      [Auto]                |
| [GB] Nimrod   1/2    1    -       Patrol K4                            |
+------------------------------------------------------------------------+
```

**What changed and why**

- **A preview before the click.** While a force is selected, the cell under the pointer shows the route, the arrival time, the fuel left on arrival and a warning count. The warning tooltip names the danger, for example `In reach of 1 enemy contact (Luda, 80 km)`. The fuel ring is already built and stays.
- **Cells out of reach are greyed out.** A cell that would leave a ship below its reserve is amber, as in Unity of Command and Highfleet.
- **A point at sea** uses Shift and right-click. The rules already support it (`goto`).
- **Aircraft get orders.** Selecting an airfield or carrier opens its air panel, laid out like Command's Air Ops table. Pick a type, press Strike, Patrol or Guard, and the map outlines the cells in reach: a third of the type's cruise range, 540 km for the Q-5. Click a cell to give the mission. Auto hands the type back to the air staff.

**Framework check:**

- The mod's right-click patch hooks `CampaignDefaultInteractionState.MouseAction`. A hover preview also needs mouse-move events. It is not known whether the same handler receives them.
- Shading a cell means changing its `MapPolygon` fill, as zone colours do now.

### 3.4 The battle alert

```
+- CONTACT  G8  03:30 ---------------------------------------------------+
|                                                                        |
|  YOURS                    [eye]       ENEMY                [no eye]    |
|  4 Komar, Osa II, Krivak I, Amazon    Luda, 3 Jianghu I, 5 Type 021    |
|  Silkworm, HY-2 (shore)                                                |
|                                                                        |
|  ASuW 24   AAW 48   ASW 18            ASuW 38   AAW 0   ASW 0          |
|  Reach 93 km                          Reach 80 km                      |
|                                                                        |
|  [ SHOW ON MAP ]          [ AUTO RESOLVE ]        [ TACTICAL VIEW ]    |
+------------------------------------------------------------------------+
  [eye] = you have found them.   [no eye] = they have not found you.

+- AFTER ACTION REPORT  G8  03:30 ---------------------------------------+
|           FIRED   HIT   LOST                                           |
|  Yours     24     17    4 Komar, Osa II, Krivak I, Amazon, 2 shore     |
|  Enemy     28     13    Luda, 3 Jianghu I, 5 Type 021                  |
|                                                [ SHOW ON MAP ] [ OK ]  |
+------------------------------------------------------------------------+
```

The alert's figures are the rounds each side has in the battle: Your ASuW 24 is 8 on the four Komars and 4 each on the Osa II, Amazon, Silkworm and HY-2. The enemy's 38 is 20 on the five Type 021s, 12 on the Jianghu Is and 6 on the Luda. Reach is the longest anti-ship range: 92.6 km for the HY-2 and 80 km for the Luda. The report's fired and hit figures show the layout only.

**What changed and why**

- **One card for each contact,** with two columns, one per side, and the game's AAW, ASuW and ASW words.
- **Who has found whom** is one eye icon per side. It replaces `You have found them; they have not found you.`
- **The buttons** use the game's words: TACTICAL VIEW and AUTO RESOLVE. TACTICAL VIEW's tooltip says that the tactical view holds the whole theatre and settles every waiting battle: `Settles all 2 waiting battles`.
- **The report** says whose rounds hit and who lost what, in a table, like the game's own After Action Report. It replaces `Battle in G8: 52 missiles fired, 30 hit.`, which does not say whose missiles they were.
- **The clock** stays stopped while the card is open. The top bar's `[!]` count shows other waiting battles.

**Framework check:** the game's `MessageBoxView` is a modal with a glyph and up to three buttons. Reusing it saves work, but it holds only a message string. A card with columns needs the mod's own XAML, shown over the map.

### 3.5 Buying a ship

```
+- SHIPYARD -------------------------------------------------- [x] -+
|  $334m        Budget $400m/yr     Running $67m/yr                 |
|  [ NEW ]  [ SECOND-HAND 7 ]  [ ON ORDER 2 ]                       |
|  Ships | Submarines | Aircraft | Shore | Mines                    |
+-------------------------------------------------------------------+
|       CLASS                 CREW  BUILD  RUN/YR ASuW AAW ASW  PRICE|
| [SU]  Osa II missile boat     29  12 mo   $5m*   4    -   -    $19m|
| [FR]  La Combattante II       31  47 mo   $5m*   2    -   -   $102m|
| [SU]  Krivak I frigate       192  39 mo  $31m*   -   40   6   $275m|
| [GB]  Sheffield destroyer    253  83 mo  $74m    -   22  10   $383m|
| [US]  Oliver Hazard Perry    217  55 mo  $30m    6   34  16   $858m|
+-------------------------------------------------------------------+
| Sheffield destroyer [GB]                              [ ORDER ]   |
|  Ready year 8    Crew 253 of 87 free [!]    UK berths 1/3         |
|  Running $67m/yr > $141m/yr  (35% of budget)                      |
+-------------------------------------------------------------------+
  * guessed from crew size (tooltip).  Perry: half opacity, too dear.

+- SECOND-HAND -----------------------------------------------------+
|       CLASS        AGE  FROM    ARRIVES  PRICE           NEW  OPEN|
| [GB]  Sheffield     17  UK      13 mo    $111m           29% 12 mo|
| [US]  Kidd          21  USA      1 mo    $292m           17% 12 mo|
| [CN]  Luda          15  China    1 mo    $3m/mo x 10 yr  70% 12 mo|
| [DE]  Type 209      13  W Ger   13 mo    $50m            41% 12 mo|
+-------------------------------------------------------------------+
```

The prices, build times, crews, running costs and loads come from `model/catalogue.json`. The second-hand offers come from campaign 7 (`sacred play 7`).

**What changed and why**

- **The Task Force builder's layout,** with dollars in place of points: money in large type at the top right, tabs by type, and one row per class with a flag, fixed columns and the price at the right edge. Rows the player cannot afford drop to half opacity, as in the game.
- **The cost of keeping it.** The selected item shows the running cost before and after the order, against the budget. This is the trade the game is about, and the current shop hides it in a comma list.
- **Limits before the click.** The detail row shows the crew shortfall, `253 of 87 free`, and the supplier's building berths, `1/3`. Today the player finds these out only when the order fails or the ship waits laid up.
- **Guessed figures** keep an asterisk, with the source in a tooltip. The current text is `guessed: running cost`.
- **A showpiece mark.** Orders of $500m or more raise support by 10 points. Mark them with `[S]+10` in the price tooltip.
- **Second-hand offers** use the same columns. Credit terms show as `$3m/mo x 10 yr`, with the total of $392m in the tooltip. The 13-month delivery's tooltip says it includes crew training with the seller.

### 3.6 Government and budget

```
+- GOVERNMENT -----------------------------------------------------------+
| BUDGET    $400m/yr     Extra  [ 0 ] [10%] [25%] [50%]                  |
| SUPPORT   [==========|-------------]  54%  falling                     |
|                      ^ 20%: extra withdrawn, budget cut by a tenth     |
| PEOPLE    87 free of 520     +43 a year                                |
| INTEL     [ 0 ] [ 1 ] [ 2 ] [ 3 ]     $15m/yr a level                  |
| SUPPLIERS [US] o  [GB] o  [FR] o  [DE] o  [IL] o  [SU] o  [CN] (o)     |
|           o friendly   o neutral   (o) cool: spares at risk           |
+------------------------------------------------------------------------+
| NEIGHBOUR (intel 0)          FIGHTERS  [====------]  13-38             |
|                              STRIKE    [=======---]  40-110            |
|                              FRIGATES  [==--------]  1-4               |
+------------------------------------------------------------------------+
| WAR MEASURES   [Weapons free]  [Recall reservists 14d]  [Conscripts 63d]|
+------------------------------------------------------------------------+
```

**What changed and why**

- **One row for each measure,** each with a meter or a segmented choice. Each `Ask for 50% more. Support for the navy falls each month you have it.` sentence becomes one segment. The tooltip gives the effect, `lasts about 9 months at 50%`.
- **The support meter** marks the 20% floor, where the extra money is withdrawn and the budget is cut. The player sees the cliff before reaching it.
- **Suppliers** are flags with a coloured dot in place of words. The tooltip gives the mood and any spare-parts cut.
- **The enemy estimate** is a range bar per type, with the kind names spelled out: `STRIKE`, not `strikes`.
- **War measures** are buttons that show their delay. Each tooltip gives the cost, such as `Ceasefire pressure grows half as fast again. Suppliers cool.`

### 3.7 The log and news

Each event type has one place to go:

| Event | Where it goes |
|---|---|
| Contact in weapon range (battle) | stops the clock; battle card |
| War starts, ceasefire starts or ends, war ends | stops the clock; card |
| Own ship sunk, or air strike on own forces | alert icon and map marker; log |
| Warning sign (call-ups, speeches, leaks) | alert icon in peace; log, marked |
| Ship heads home for fuel or stores | `[F]` count in the top bar; log |
| Delivery, refit start or end, mines arrived | log only, grouped by month |
| Supplier stops spare parts | alert icon; log |

How entries read:

```
+- LOG --------------------------- [All] [War] [Warnings] [Fleet] [x] -+
| D3 14:20  [strike]  Enemy air strike on G6. 28 aircraft.              |
|                     Lost: Jianghu I 5, 3 Komar, 2 Sa'ar 4, +2         |
| D3 08:40  [F]       Osa II 7 heads for Khor Fakkan for fuel.          |
| Y3 M2     [!]       Foreign minister: navy "ready" within a year.     |
| Y3 M1-12  [+]       24 deliveries of 50 mines.                        |
| Y2 M2     [R]       Oberon 24 leaves refit. Crew works up again.      |
+-----------------------------------------------------------------------+
```

**What changed and why**

- **Short sentences that name the side.** Each entry starts with the side: `Enemy air strike`, `Your strike`. Place names inside sentences use the label, so `Battle in Off your coast` becomes `Battle off your coast`.
- **Repeats grouped.** 39 `50 mines have arrived.` lines become one line for the year. Click it to expand.
- **Filters** by type, as Command's log has.
- **Every entry is a link.** A click centres the map on its place.
- **Text fixes** for `within 1 years`, `$0m a month` (show `$0.4m`), `Money $0m` and `40 to 110 strikes`.

### 3.8 What the player sees in the tactical view

```
                    +----------------------------------+
                    | CAMPAIGN  D3 14:20   [o/] 34 min |
                    +----------------------------------+
                      tooltip on [o/]: Contact broken
                      34 minutes ago. End the mission
                      from the pause menu to return.

  Game alerts (bottom right), campaign entries only:
    Campaign: ceasefire for 60 days. Both sides hold fire.
    Campaign: Kilo 64 enters service at Khor Fakkan.
```

**What changed and why**

- **One small strip** at the top centre shows the campaign clock and, once contact is lost, the contact-broken icon and minutes. Today the icon shows alone and only after 30 minutes. A campaign clock shows the player that the campaign time passes while they play.
- **Only campaign-level news reaches the game's alerts:** ceasefires, deliveries, the war's end and rough seas. Battle reports are not sent, because the player watched the battle. `Low on fuel, heading for port` is not sent either. In the tactical view the ship is not steered (see LIMITS.md), so the alert would be false.
- **A "Campaign:" prefix** marks the mod's alerts apart from the game's own.
- **The start message** drops to two lines: the place and time, and how to return. The fact that the whole theatre is present can go in the mission description.
- **On return,** the campaign view opens on the After Action Report card from section 3.4, with SHOW ON MAP. Today it opens with a sentence in the top bar: `Battle near G8 over: 3 enemy sunk, 2 of your ships and sites and 1 of your aircraft lost.`

**Framework check:**

- The contact-broken icon is drawn with Unity's IMGUI (`OnGUI`). It uses Unity's default font, not Roboto, so it looks foreign. Adding a Noesis element to `MainGameView` would match the game, but nothing has tried it.
- `RaiseAlert` shows text only: no icon, and no click action.

## 4. The order to build it in

1. **Fix the words.**
   - Rename `FIGHT IN SEA POWER` to TACTICAL VIEW and `SETTLE ALL WITHOUT FIGHTING` to AUTO RESOLVE.
   - Name the side in every battle and air report.
   - Fix `within 1 years`, `$0m`, place names inside sentences and plural kind names.

   This is text only.
2. **Trim the log.** Group repeated entries, add filters, and send only campaign-level news to the tactical view's alerts.
3. **Label the cells.** Make each log entry centre the map on its place.
4. **Show the war's progress.** Put will, ceasefire pressure and the enemy's aim figure in the top bar, with tooltips.
5. **Rebuild the fleet panel** as columns, using the game's damage badges and Proficiency ranks. Move the crew and refit actions into a right-click menu.
6. **Add the battle card and After Action Report.**
7. **Make the map honest.** Show only seen contacts, fading with age. Draw flights in the air. Show the zone control tooltip.
8. **Run the war on the game's clock** with its time panel, step buttons and stopping events. This is the largest change. It depends on stepping the campaign from game time.
9. **Add the order preview and the air panel,** so that aircraft can be given missions from the map.
10. **Rebuild the shipyard and government** in the Task Force builder's layout.

## Sources

- Command: Modern Operations manual: https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1076160/manuals/CMO_manual_EBOOK.pdf
- Command interface developer posts: https://command.matrixgames.com/?m=201909 and https://command.matrixgames.com/?&p=4975
- Rule the Waves 3 manual: https://cdn.cloudflare.steamstatic.com/steam/apps/2008100/manuals/Rule_the_Waves_3_Manual_EBOOK.pdf
- Hearts of Iron IV naval supremacy and invasions: https://after-strategy.com/en/hoi4-how-to-naval-invasion-guide-2026/
- Hearts of Iron IV naval missions: https://hoi4.paradoxwikis.com/Naval_missions
- Unity of Command II manual, revision 8: https://cdn.steamstatic.com/steam/apps/809230/manuals/Manual_-_Unity_of_Command_II_-_Revision_8.pdf
- Highfleet manual: https://cdn.akamai.steamstatic.com/steam/apps/1434950/manuals/HighFleetManual.pdf
- Sea Power 0.8.0, Task Force mode: https://store.steampowered.com/news/app/1286220/view/714531147199024637
- Sea Power 0.8.2, campaign map: https://www.microprose.com/news/sea-power/sea-power-update-0-8-2-deployment-zones-unrestricted-task-force-mode-and-more
- Sea Power's own screens: the game's XAML views (`LinearCampaignTaskForceBuilderView`, `LinearCampaignTaskForceStatusView`, `CampaignAirbaseStatusView`, `AutoResolveViewTemplates`, `TimeCompressionView`, `EventLogView`) and `SeaPower.Resources.xaml`, read from `Sea Power_Data` for version 0.9.3.
