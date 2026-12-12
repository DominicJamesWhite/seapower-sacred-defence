# Stakes, loops and journeys

This document proposes how to make a Sacred Defence campaign worth playing from the first month to the last day of war. It covers:

- what holds a player's interest now, and what does not
- the game loops at each scale of time
- an escalation ladder that turns infrastructure into choices
- three player journeys, from setup to the end of a war
- the flows for each new task, in the style of [ux-flows.md](ux-flows.md)

It builds on [tools/research/infrastructure-stakes.md](../tools/research/infrastructure-stakes.md), which covers the history, the game's limits and the rules hooks. Everything here is a proposal.

Two design rules hold throughout:

- **Structure, not sentences.** Events show as map symbols, gauges, timelines and labelled figures.
- **The deputy never fights.** A time jump stops at any contact and hands the player control.

## What is missing now

### 1. The player has nothing on the map to care about except ships
The map shows the player's coast, but nothing on it matters. Losing a frigate hurts. Losing the coast cannot happen. Players care about what they can lose and can see.

### 2. Peace is long and gives little feedback
- Peace lasts 3 to 8 years. At ×5000, one year takes about 1.8 real hours, so peace can take over 10 hours.
- The player buys ships but cannot see whether the purchases work until the war starts. The danger gauge is an estimate with error, and nothing says which purchase moved it.
- Peacetime events are rare: a rescue now and then, and about 3 probes a year.

### 3. Deterrence has only one lever
The neighbour weighs only the damage to its own fleet. The only way to deter is a bigger or deadlier fleet. A small nation cannot deter by threatening what the neighbour values most.

### 4. The war has one axis, and the defender only reacts
- The defender wins only by sinking ships until the attacker's will runs out.
- Every war plays the same way: wait for the enemy fleet, then fight it.
- Lifting limits on firing is a single switch with only costs.

### 5. Outcomes are win or lose
A war ends in a win or a loss, with a score for delay, cost exchange and money left. A narrow win and a clean win feel the same. Nothing remembers what the nation came through with.

### 6. War has dead time with no pull
Between contacts, the war is time jumps and waiting. The player has no reason to expect where the next fight will come, so there is nothing to prepare for.

## The idea in one paragraph

Put the nation on the map. Each side has a few real sites, such as a terminal, a refinery, a power and water plant, a causeway and a capital. Each shows its health and what it carries: a share of income or of the nation's will. Those sites become the stakes of peace and war. In peace the player spends to protect them and to threaten the enemy's. In war each side chooses how far up an escalation ladder to go, knowing the other can answer in kind. A war ends with a ledger of what each nation kept.

Prior art for this shape:

- **Into the Breach.** The map's buildings power the grid, and protecting them is the score. Enemies show their targets a turn ahead, so every turn is a puzzle about what to protect.
- **DEFCON.** The cities are the score. Every weapon choice is a trade between hitting the enemy's and saving your own.
- **XCOM: Enemy Unknown.** Countries on the map pay the player's funding. Panic in each one rises when it is left undefended, so the map itself shows the stakes.
- **Falcon 4.0.** Strikes on factories and bridges lower the enemy's output over days, which the front line then feels.
- **Rule the Waves.** Peacetime budgets, tension and political events shape the navy before the war it is built for.

## Game loops

### The tactical loop, minutes
1. **Find:** a contact appears near a site, or a scout reports the enemy's air defences around a target.
2. **Decide:** defend the site, strike the raiders, or strike back at a site of theirs.
3. **Act:** fight in Sea Power's own 3D view.
4. **See the result:** fire and smoke on the site, its health ring dropping, and the income or will gauge moving at once.

The fourth step is what is missing now. A sunk frigate changes a number in a list. A burning terminal changes the whole national picture.

### The operational loop, days of war
1. **Read the national picture:** each side's sites, health, income, will and outside pressure.
2. **Choose an operation:** escort, cover a site with fighters, raid a terminal, mine a port or hunt a raider.
3. **Jump time:** the jump runs until the first contact.
4. **Fight.**
5. **Recover:** set repair priorities for damaged sites and ships, and rearm.

Sites give the jumps a destination. The player knows the enemy wants the terminal, so the player can wait for it there. A contact at a site the player chose to defend is a fight they prepared for.

### The strategic loop, months of peace
1. **Read the threat:** the neighbour's sum before war, split into its parts (see below).
2. **Spend:** on ships, cover for sites, hardening, a second export route, or a strike force that can reach the enemy's sites.
3. **Watch the response:** the neighbour buys against what the player bought, and the warning level moves.
4. **Test:** peacetime tasks and exercises, including a rehearsal raid.
5. **The war date moves.**

### The campaign arc
| Stage | Length | What the player feels | What drives it |
|---|---|---|---|
| Setup | Minutes | "This is what I stand to lose" | The place's sites, shown on the setup screen |
| Build-up | Years | "Am I making them think twice?" | The neighbour's sum, split into its parts |
| Crisis | Months | "Which sites can I still cover?" | Warning levels, mobilisation, last purchases |
| Opening | Days | "What do they hit first?" | The first rung each side opens |
| Escalation | Weeks | "Do I hit back harder?" | The ladder, outside pressure, will |
| Ceasefire | 60 days | "Repair what, first?" | Repair race against the clock |
| End | – | "What did my nation come through with?" | The ledger |

## The escalation ladder

The ladder replaces the single "lift limits on firing" switch. Each rung opens a set of targets on both sides. Climbing is the player's choice, and the computer chooses for its own side.

| Rung | Open to attack | Real case |
|---|---|---|
| 0 | Warships at sea, outside the enemy's 12 nm waters | Falklands exclusion zone, 1982 |
| 1 | Anything at sea, and military sites on the coast: naval bases, airfields, batteries, radars | Black Buck on Stanley airfield, 1982 |
| 2 | Economic sites: terminals, refineries, ports, offshore fields | Karachi, 1971; Kharg, 1984 to 1988; Praying Mantis, 1988 |
| 3 | Civil sites: power and water plants, causeways, cities | Kuwait's power and water plants, 1991 |

### The civil rung
Rung 3 is part of the design. It is the rung that makes the ladder serious, as the cities make DEFCON serious. How it plays:

- **It is the costliest rung by far.** Outside pressure and supplier anger rise fastest there. Suppliers who disapprove may cut spare parts, as the rules already allow.
- **It hardens the victim.** Civil sites hit rally the victim's support and slow the fall of its will at first. Britain's support hardened in 1982, and bombing of cities rarely broke a nation quickly.
- **It wears the victim down over time.** Lost power and water lower readiness and support month by month, through the lost income and services.
- **The computer rarely climbs to it first.** Only a bold admiral losing the war climbs there unprovoked.
- **It shows without words.** A civil site hit shows as its ring dropping and the pressure gauge rising. No casualty counts or descriptions.

### How the ladder makes choices
- **Each rung costs.** Outside pressure for a ceasefire rises faster on each rung, and suppliers cool. This uses the existing `WeaponsFreePressure` and `Blame` hooks, scaled by rung.
- **Each rung invites a reply.** Opening a rung opens it for the enemy too. Hitting their terminal makes your own terminal a fair target. This is the central dilemma.
- **The small nation has a reason to climb.** Its fleet cannot win a fleet battle. Its Styx boats can burn a terminal, as India's did at Karachi. Climbing trades outside pressure, which helps the defender, for exposure of its own sites.
- **The large nation has a reason to wait.** It wins fleet battles. Climbing costs it most in outside pressure and gives the small nation a target set.
- **The computer's admiral climbs by nature.** A bold admiral climbs early, and a patient one holds. Both already exist as `Boldness` and `Patience`.
- **A ceasefire freezes the ladder.** After a ceasefire, each side may climb down a rung. This gives the ceasefire a choice, not only a repair.

### What the ladder shows
- A vertical gauge with 4 marks beside the will gauge.
- Each side's rung as a marker on it, in its colour.
- The added daily pressure for each rung, as a label at its mark.

## Deterrence the player can see

The neighbour attacks when the war's cost to it falls below the losses it will accept. Today the cost is fleet damage alone. With sites, the cost would add what the defender could do to the neighbour's sites.

Showing that sum's parts gives peace a goal the player can push:

| Part | What raises it | Shown as |
|---|---|---|
| Fleet risk | Ships, submarines, batteries and mines at the objective | A bar |
| Site risk | Strike aircraft, Styx boats or missiles that can reach the neighbour's sites | A bar, with a line from each threatening unit to the site it reaches |
| Resolve | The neighbour's acceptable losses, which grow each year | A line across both bars |

- The bars show through intelligence, with the same error the danger gauge has now. More intelligence spending narrows them.
- The player's own sites show their cover: a ring for each surface-to-air site and fighter base that reaches them.
- A purchase preview shows how far a new unit would move each bar before it is bought.

This turns the build-up into a puzzle with feedback: "these Styx boats put their terminal in reach, so the site risk bar crosses the line."

## Warning of the enemy's targets

Intelligence decides how much warning the player gets of an enemy operation against a site. It uses the intelligence level the player already pays for: level 0 to 3, at $15m a year each. The design treats warnings as one more product of intelligence, beside the force estimates it narrows now.

### What a warning is
- When the computer plans an operation against one of the player's sites, the player may get a warning before it sails.
- The warning names the site and a time window, not the force. "Something is coming for the terminal in the next 12 to 36 hours."
- The site's ring turns amber, and a bar under it shows the window on the campaign clock.
- A time jump stops when a warning arrives, as it stops at a contact.

### What the level buys
| Level | Chance an operation is warned | Warning before it sails | False warnings |
|---|---|---|---|
| 0 | 0% | – | – |
| 1 | 30% | 6 to 12 hours | 1 for every 2 true ones |
| 2 | 55% | 12 to 24 hours | 1 for every 4 true ones |
| 3 | 80% | 24 to 48 hours | 1 for every 8 true ones |

These figures are starting points, to be tuned in play. They follow the rule the force estimates already use: each level halves the error.

### False warnings
- A false warning looks the same as a true one. It sends the player's cover to the wrong site.
- The computer may plant a false warning on purpose before a real operation elsewhere. The design already lets each side plant false leaks in peace, so this extends it to war.
- A bold admiral plants more deceptions, a patient one fewer.
- A warning whose window passes with no attack turns grey. The player learns, over a war, how far to trust their sources.

### Why this fits
- **It keeps the Into the Breach puzzle, but makes it earned.** A player who paid for intelligence gets to plan defences. One who did not must react to tracks.
- **It gives intelligence a use the player can feel.** Today it only narrows estimates. Warnings turn it into saved sites.
- **It is a real trade.** Level 3 costs $45m a year, about the price of 6 missile boats. Peace then has a choice between seeing the blow coming and having more to meet it with.
- **It is true to the era.** Signals intelligence often gave hours or days of warning, and was often wrong.

### The other way round
The computer has its own intelligence error, `NeighbourIntelError`. Its staff may misjudge which of the player's sites are covered. A player who moves surface-to-air sites late, after the enemy's last look, can catch a raid in a trap.

## Things to do in peace

Each uses money, crews or fuel that would otherwise buy hulls.

- **Cover a site:** place surface-to-air sites and shore batteries next to it. This works as shore sites are placed now.
- **Harden a site:** pay to raise its damage points. It takes months.
- **Build a second route:** a pipeline or a shuttle terminal that keeps part of a site's income if it is lost. Iraq's pipelines through Turkey and Saudi Arabia are the model.
- **Store fuel:** a stock that keeps ships at sea when the refinery burns.
- **Rehearse a raid:** an exercise against a mock target off the player's own coast. It raises the readiness of the units that take part and shows the planned route and timings.
- **Watch the enemy's sites:** a patrol or intelligence spend reveals their air defences and cover.

New peacetime events, tied to sites:

- **An old mine near a terminal:** a sweeper must clear it before a tanker is lost.
- **A probe that heads for a site, not just the 12 nm line.**
- **A foreign trawler over the player's own fishing grounds,** where fishing is one of the player's sites.

## Things to do in war

- **Cover:** fighters over a site, surface-to-air units next to it, and ships as a picket line on the threat axis.
- **Raid:** plan a strike on an enemy site. Only units whose weapons can hit it are offered: Styx boats for a terminal at the waterline, bombers or Tomahawk-C for a refinery inland.
- **Repair:** each damaged site has a repair time. The player chooses which site the crews work on first. A runway takes hours, a terminal weeks.
- **Reroute:** pay in war to speed a second route into use, at a high price.
- **Climb or hold:** choose the rung.

## Time jumps and the deputy

Sites fit the time-jump system without changing its rule. The deputy, like a ship's executive officer holding the watch, keeps the forces on their standing orders and never fights. Everything sites add is either a new standing task, a new reason to stop a jump, or a new figure in the jump's display.

### What the system does now
- **Standing orders:** each force has a sheet with a task (Hold, Patrol, Escort or Port) and limits for fuel, strength and weapons. At a limit the force goes home, makes good and sails again (CampaignStanding.cs).
- **Stops:** a jump ends when one of the player's ships is hit, when a new enemy ship or submarine is tracked, when an air strike nears its target, when the war's phase changes, or at a peacetime task (`JumpStop` in CampaignStanding.cs).
- **Display:** a replay of each force's track on a darkened map, then lamps under the jump buttons. Red is what ended the jump, orange is a limit that sent a force home, and a grey row holds routine facts (JumpDisplay.cs, JumpReplay.cs).

### New standing task: Cover
A force given Cover stays between a site and the threat, and holds there.

- The player picks a site. The deputy puts the force's station on the line from the site to the enemy's nearest base, at a distance the player sets. The default is the force's air-search radar range, so raiders are seen before they reach the site.
- It works like Patrol round that station, with the same limits. A force that goes home to refuel leaves the site uncovered, and the site's cover ring shows the gap.
- Aircraft already have a way to do this: a Combat Air Patrol zone. The zone can be set over a site, as it can now follow a task force.
- The Air Staff guards the most valuable ships or the objective now. It would also weigh the player's sites by their value.

Cover is the one new task. Escort already covers a tanker shuttle on a second export route, and Patrol already covers a fishing ground.

### New reasons to stop a jump
| Stop | When | Lamp | Why it must stop |
|---|---|---|---|
| **Warning** | Intelligence warns of an operation against a site | Amber, on the site's symbol | Only the player decides whether to move cover. The deputy does not act on intelligence. |
| **Site hit** | One of the player's sites loses health | Red, as for a ship hit | A hit is a contact the player was not there for |
| **In reach** | A force of the player's on its own orders comes within weapons range of an enemy site | Red | Firing on a site is fighting. The deputy brings the raid to its launch point and hands over. |

The existing stops cover the rest:
- An enemy raid that meets a covering force stops the jump as a contact, before it reaches the site.
- An enemy air strike nearing a site stops it as an air contact, which the rules already do for strikes on any target.

### What the deputy never does
- **Climb or step down the ladder.** Each rung is a government decision.
- **Fire on a site.** It sails a raid to its launch point, then stops.
- **Change the repair order.** Repairs go on through a jump in the order the player set.
- **Answer a warning.** A false warning costs the player a stop, not a wasted move made in their name.

### How intelligence changes a jump
Intelligence decides how a raid on an uncovered site reaches the player:

| Intelligence | What stops the jump | What the player can still do |
|---|---|---|
| Level 0 | The site hit | Repair, and strike back |
| Level 1 to 3, warned | The warning, hours before | Move cover, then jump on to the contact |
| Level 1 to 3, not warned | The site hit | Repair, and strike back |

So a warning gives the player more time before the contact. It does not mean more interruptions. A false warning is the price: one stop that leads to nothing.

### What the jump shows
Each display gains sites, as figures only:

- **Replay:** sites stand as fixed symbols on the darkened map. A hit appears where and when it happened, and the site's ring drops at that moment. The raiders are not shown, as enemy ships are not shown now.
- **Lamps:** a red lamp for a site hit, and an amber lamp for a warning, each with a pin on the map. Clicking a site's lamp opens its card: health, repair time and cover.
- **Grey row:** repairs finished, and income for the jump against the same time in peace. It joins money and support, which the row holds now.
- **Report:** `JumpReport` gains each site's health before and after, beside the treasury and support it records now.

### Contact in the tactical view
The tactical view's contact test (`BattleWatcher.InContact`) ends a jump while either side holds a live track on an enemy unit. Both sides know every site from the start, so a site would count as a track all war.

- The test should skip a fixed site unless a weapon or strike is in flight against it. Its first check, for weapons and strikes in flight, already catches that case.
- The rules' own jump already skips sites: it stops only for ships and submarines tracked.

### A war day with the deputy
Magan, day 12, intelligence level 2:

1. A Cover force of 2 frigates holds north of Fateh. A Combat Air Patrol zone sits over Jebel Ali. The player jumps 24 hours.
2. At hour 9 the jump stops: an amber lamp on Jebel Ali, with a window of 14 to 30 hours away.
3. The player moves 2 missile boats to Cover Jebel Ali and jumps again.
4. At hour 21 the jump stops: a contact, 3 enemy ships heading for Jebel Ali, met by the boats. The player fights it in the 3D view.
5. Next, the player sends 4 boats to raid Sirri on their own orders, and jumps.
6. At hour 6 the jump stops: In reach, with the boats at their launch point. The player fires.
7. The jump report shows Sirri's ring dropping and Magan's income for the day.

## Player journeys

### Journey 1: Magan defends at Hormuz

Magan is the small nation on Hormuz's southern coast. Its neighbour, Parsa, has 4 times its budget.

1. **Setup.** The map shows Magan's sites: Jebel Ali port, the Jebel Ali power and water plant, the Fateh field and Dubai. Their values show as segments of the income bar. Fateh and the port together carry most of it. Parsa's sites show across the strait: Shahid Rajaee port and its oil shuttle terminals.
2. **Year 1.** The player can afford a frigate or 6 missile boats. The deterrence bars show the frigate barely moves the fleet risk bar. The boats' Styx missiles put Parsa's shuttle terminals in reach, and the site risk bar jumps. The player buys the boats.
3. **Year 2.** Parsa answers by buying fighters and surface-to-air sites around its terminals. The site risk bar shrinks. The player puts a surface-to-air site next to the Jebel Ali plant, because Parsa's new bombers can reach it.
4. **Year 3.** A probe heads for Fateh, not just the 12 nm line. The player meets it with 2 boats. Tension rises. The warning level reaches Crisis.
5. **War opens.** Parsa stays on rung 1 and strikes Magan's airfield. The runway is back in use in 6 hours. Parsa's main fleet sails for the strait.
6. **The dilemma.** Magan's boats cannot win against Parsa's fleet. The player climbs to rung 2 and sends the boats at night against the shuttle terminal at Sirri. In the 3D view, 2 boats are lost and 5 Styx hit the terminal. It burns. Parsa's will gauge drops by a mark.
7. **The reply.** Parsa climbs to rung 2. Its bombers strike Fateh. The platforms burn, and Magan's income falls by a third. Outside pressure now rises twice as fast.
8. **Ceasefire.** After 40 days, outside pressure forces a ceasefire. The player has 60 days to repair. Fateh needs 90 days, and the port needs 20. The player repairs the port first.
9. **The end.** Parsa's will runs out in the second round. The ledger shows Magan won with 2 of its 4 sites at full health, and an income 30% below peace.

What made it engaging:
- the purchase was a choice between two kinds of deterrence
- the war had a turning point the player chose
- the outcome was a mixed result the player can try to beat

### Journey 2: Atlantica opens the Panama Canal

Atlantica is a distant power. Darien holds the canal and has closed it.

1. **Setup.** The stake is the political clock: each day the canal is closed costs support. Darien's sites are the Gatún Locks, its refinery and Panama City. The canal locks are also Atlantica's prize, so hitting them defeats the purpose.
2. **Preparation, 6 to 18 months.** Atlantica has ships but few Tomahawk-C. The player buys more, because only they and bombers can reach the refinery inland.
3. **War.** The player stays on rung 1 to keep outside pressure low and sweeps Darien's navy from the approaches.
4. **The dilemma.** Darien's shore batteries survive in the jungle. Each week the canal stays shut costs support. Climbing to rung 2 and striking the refinery would end Darien's fuel in weeks, but it would double outside pressure. The player climbs, as the US did at Praying Mantis.
5. **The end.** Darien's will breaks in 3 weeks instead of 8. The ledger shows the canal reopened with its locks intact, at a cost in support from abroad.

What made it engaging:
- the prize was a site the player must not damage
- the clock forced a choice between a slow clean war and a fast harsh one

### Journey 3: Valdora on the Beagle Channel, where little is at stake

Valdora's coast has only Puerto Williams, a naval town of about 1,000 people. Platena's side has Ushuaia and a gas line.

1. The ledger has almost nothing in it for Valdora. The war is about the disputed islands and Valdora's fleet.
2. The ladder still matters for Platena's gas line and Ushuaia.
3. Places like this keep the fleet-centred war. That keeps them distinct: a pure naval duel among the islands, not a war on economies.

What made it engaging: variety between places. Players who want a fleet war pick a thin place, and players who want a war of stakes pick the Gulf.

## Ending a war: the ledger

The end screen shows what each nation came through with, as a table:

| Row | Shown as |
|---|---|
| Each site | Its health ring at the end, beside its value |
| Income | Peace income against the end income, as two bars |
| Fleet | Value at war start against the value at the end |
| Rung reached | Each side's marker on the ladder |
| Days of war, ceasefires | Figures |
| Score | Delay, cost exchange, money left, and a new term for the value of sites kept |

The score gains a reason to replay: a defender who wins with every site intact beats one who wins with a ruined economy.

Sites kept add to the score but never change the result. A war is won or lost by its aim, the attacker's will and the last warships, as now. The ledger grades a win; it does not overturn it.

## Flows for the new tasks

| Task | Proposed flow | Prior art |
|---|---|---|
| **See what is at stake** | Open NATION in the top bar. The map dims everything but both sides' sites. Each shows its health ring and its value as a share. The income bar splits into a segment for each site. | XCOM's world map of funding countries; DEFCON's city populations |
| **See a site's detail** | Click the site. The card shows its kind, value, health, repair time and cover rings. | Sea Power's port view; CMO's facility panel |
| **See why the neighbour has not attacked** | Open GOVERNMENT. The deterrence bars show fleet risk, site risk and resolve, each with its estimate range. | CMO's side posture; HOI4's war support breakdown |
| **Preview a purchase's effect** | Hover a unit in SHIPYARD. Ghost segments show on the deterrence bars, and on the map, lines to the enemy sites it would reach. | HOI4's production preview; Civilization's yield previews |
| **Cover a site** | Select a surface-to-air site or battery. Press PLACE. The map shows cover rings at the pointer. Click near the site. | The existing shore site placement; Into the Breach's tile previews |
| **Harden a site or build a second route** | Click the site. Press HARDEN or NEW ROUTE in the card. The card shows the price and the months to finish. | Rule the Waves dockyard upgrades |
| **Climb or hold on the ladder** | Open GOVERNMENT. Click the next rung on the ladder gauge. A message box in the game's own style shows the added daily pressure and the enemy sites opened. Confirm. | DEFCON's DEFCON levels; HOI4's war goals |
| **Plan a raid on a site** | Select the units. Right-click the enemy site. Only units whose weapons can hit it are offered. The route shows, with the arrival time and the enemy's known cover. | CMO's strike planner; Falcon 4.0's air tasking order |
| **Know a site is under threat** | A warning from intelligence turns the site's ring amber, with a bar for its time window. An enemy track heading for a site turns its ring red. A time jump stops at either. | Into the Breach's attack previews; CMO's threat axes |
| **Judge a warning** | Hover the amber ring. The tooltip shows the window, the intelligence level that gave it, and how many past warnings came true. | XCOM's hit chances; Sea Power's contact classification |
| **Set repair order** | Open NATION. Drag sites into order in the repair list. Each shows its time to full health. | Frostpunk's build queue; Rule the Waves' repair yards |

## What to build first

The order that gives the most play for the least work:

1. **Sites and the NATION view.** Players see the stakes before anything can hit them. This is the "what I stand to lose" moment.
2. **Sites in income and will.** Damage now changes who wins.
3. **The ladder with rungs 1 and 2.** This gives the main dilemma: hit their economy and expose yours.
4. **The deterrence bars.** Peace gains feedback.
5. **The Cover standing task, and jump stops for site hits and raids in reach.**
6. **Warnings from intelligence,** with false warnings, and their jump stop.
7. **Repair order and the ceasefire race.**
8. **The ledger at the end.**
9. **Rung 3, second routes, hardening and new peace events.**

## Decisions made

- Warnings of the enemy's targets come from intelligence, not from the computer showing its hand.
- The civil rung is part of the ladder.
- Sites kept add to the score but never turn a win into a loss.
- A site's value shows exactly to both sides. What a terminal or a power plant carries is common knowledge. Only its current damage and its cover need a scout.
- The warning figures by level are tuned in play, not researched.
