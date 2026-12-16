# Sacred Defence: design

Sacred Defence is a naval strategy campaign for Sea Power. You run the armed forces of a nation heading for a war it cannot avoid. You spend years buying and maintaining a navy. Then you fight the war in Sea Power with what you bought.

The game tests whether you spend money well, not only whether you fight well. In 1982 an Exocet missile costing about $200,000 sank HMS Sheffield, a destroyer that cost £23m in 1975. That is the kind of trade the game is about.

## Aims

- Make players weigh the real cost of ships and weapons against what they achieve.
- Put players in uneven match-ups, where the side with more money does not always win.
- Make doctrine and planning matter as much as tactics in a battle.

## The rules everything follows

- **War is certain.** Deterrence delays it but never prevents it.
- **The campaign ends when the war ends.** One side wins and the other loses. A forced ceasefire is a pause, but the second one ends the war as it stands.
- **Nations are made up. Equipment is real.** Ships, aircraft and weapons use real prices and real build times.
- **The era is 1960 to 1985.** The game uses only the units Sea Power already has.
- **Threats and events are randomly generated.** No two campaigns run the same way.

## The two sides you can play

### The small nation

You face a large, hostile neighbour with a bigger budget.

- A hidden war date starts 3 to 8 years ahead.
- Deterrence pushes the date back. Each month the neighbour estimates what an attack would cost it. If the price looks too high, the date slips.
- Events pull the date forward, for example a new leader, an election or a border shooting.
- You never see the date. You see warning signs, such as exercises near the border, reserve call-ups or embassy staff leaving.
- You win the war by holding out until outside pressure forces the attacker to stop.

### The hegemon

You are a global power. A small nation controls a sea area you need open, such as a strait, a canal or a shipping lane.

- Your political leaders set the war date and give you 6 to 18 months' notice.
- You can ask for more time. Each request costs political support and may be refused.
- Events can bring the date forward. For example, a seized tanker makes the leaders demand action now.
- Once the war starts, a political clock runs. Each day the sea area stays closed costs money and support. If the clock runs out, you lose.

The hegemon never lacks ships. It lacks:

- **Munitions.** A cruiser's anti-aircraft missiles cost $300,000 to $400,000 each in the early 1980s. A few cheap missile boats can force it to fire many of them. Stockpiles take years to refill.
- **Time.** The political clock allows no long campaign.
- **Tolerance for losses.** One lost destroyer costs far more support than money.
- **Free ships.** Every ship sent to the theatre leaves somewhere else uncovered, and that can trigger events elsewhere.

A hegemon player who plans well should win cleanly. A player who sends carriers and expects an easy war should struggle.

## Theatres

A theatre is the sea area a campaign is fought over. Nations are made up, but each theatre is a real place on Sea Power's world map. The game picks one at random, or the player chooses.

Theatres with a strait or canal:

- **Strait of Hormuz.** Narrow, shallow and lined with islands. Suits mines, fast boats and shore missiles.
- **Strait of Malacca and Singapore Strait.** Long, busy and crowded with traffic, which makes targets hard to sort out.
- **Bab-el-Mandeb and the Red Sea.** A narrow southern entrance, with long coasts on both sides for shore batteries.
- **Suez Canal.** A canal can be blocked by a single sunk ship.
- **Strait of Gibraltar.** Deep water that suits submarines, with airbases close on both sides.
- **Danish straits and the Baltic Sea.** Shallow, closed water. Suits mines and coastal forces.
- **Taiwan Strait and Korea Strait.** Wide enough for fleet battles, close enough to land for aircraft.
- **Lombok and Sunda straits.** Deep routes through islands, used by submarines and large tankers.

Theatres without a narrow feature:

- **The GIUK gap.** Open ocean between Greenland, Iceland and the UK. A war of submarines and patrol aircraft.
- **A disputed island chain,** such as the Paracels or the Falklands. The prize is the islands, not a passage.
- **Offshore oil and gas fields.** The game has oil rigs and terminals to defend or attack.
- **Rich fishing grounds or an exclusive economic zone.** A slow conflict that starts with patrols and seizures.
- **The Cape of Good Hope route.** The route ships take when a canal is closed. Wide ocean, long supply lines.

Each theatre changes what is worth buying. Mines pay off in the Baltic but not in the GIUK gap. Patrol aircraft pay off in the GIUK gap but are easy targets near a hostile coast in the Red Sea. The war aims change too. A hegemon may need to reopen a strait, escort tankers, or seize an island.

## Time

- In peacetime, each turn is one month.
- In wartime, a clock runs in steps of 10 minutes. Ships sail at their cruising speed, aircraft fly their missions, and both sides search, every step. The rules fight no battle: Sea Power fights every one.
- In the campaign view, the war runs on the game's own time panel: pause, and speeds up to 3000 times. Each 10 minutes of game time is one step. In peace the panel is hidden, and the campaign moves a month at a time.
- The campaign view's bar shows the state as labelled figures, with detail in tooltips: the day or month, funds and support. In war it also shows the enemy's will, the pressure for a ceasefire and progress towards the enemy's aim. Alerts for unread reports, ships heading home for fuel and damage open what they are about.
- The campaign view follows the game's own task force screens. docs/ux-flows.md lists each task and where players have met it before.
- **Groups.** Surface ships form a Task Force and submarines a Submarine Group. The two do not mix. The first ship chosen leads. A ship ordered to join a group far away sails to its leader. On a real map it joins within 5 nm of the leader, a figure that is a guess; elsewhere, in the leader's area. Groups can be merged, detached from, disbanded and renamed. Ships in no group are Unassigned.
- **The fleet list** down the left side is the game's Formation Manager: tabs for All, Surface, Subs, Air, Helos and Ground, plus Zones for patrol zones. A click selects, a double-click finds it on the map, and a right-click opens its orders in the layout of the game's unit menu: Info first, then Navigate (Hold, Return To Base), then a Task Force or Submarine Group submenu (Create, Join, Leave, Merge, Disband, Rename), then patrol zones, air orders and Crew. As in the game, Info is on a ship's row, not on a group's. The current crew level and air orders are ticked. Drags follow the game's rules: onto a group or one of its ships joins it, onto a ship in no group forms a group, onto nothing detaches, a group onto a group merges after a question. A squadron's orders are chosen from a list at the right of its row.
- **Orders on the map.** A click selects a marker, Ctrl+click or a Ctrl+drag box adds more. Moving the pointer previews a move to the point under it: a dashed route round the land, the arrival time and the least fuel on arrival. A selected force's route shows a small square at each stop, as the game draws waypoints, with the arrival time beside it in small red type. Arrival times are on the campaign clock, such as "D4 14:20": the day of the war and the time. A right-click sends ships to the point; Shift+right-click adds a stop after the others. A right-click on another of your groups joins it, or offers a merge. Aircraft get a menu: a strike now on a contact, or a patrol zone that covers the sector. The strike shows how many aircraft are ready and in reach, and the time out. JOIN, ASSIGN, MERGE and STRIKE open a list to choose from, as the game's "Join Formation" does. Questions, such as a merge, use the game's own message box and wording. Hovering over a port shows what it can mend. Carriers and airbases show how many aircraft they hold.
- **The card** at the bottom shows the selection: chips for place, orders, arrival and fuel, a button for every order that applies, and the units in columns: fuel, damage, the game's three warfare areas (ASuW, AAW, ASW) as rounds left of a full load, crew readiness as one to three chevrons, and one status. Picking rows in the card sends orders to those units only. Orders include HOLD, RETURN TO BASE, ASSIGN, crew levels and refit delays.
- **Patrol zones** are Sea Power's four mission areas: Combat Air Patrol, Maritime Patrol, Anti-Surface Warfare and Minefield. A zone is a set of sectors clicked on the map. Fighters assigned to a CAP zone guard its sectors in turn; a CAP zone can follow a task force. Patrol aircraft search a Maritime Patrol zone. Strike aircraft assigned to an ASuW zone attack ships seen in it, with fighters as escorts. Ships assigned to a patrol or ASuW zone sail its sectors in turn and stay 12 hours in each. Minelayers assigned to a minefield lay their mines there.
- **The Air Staff.** Aircraft fly only when told to. A squadron with no orders is Idle and stays on the ground; the IDLE AIRCRAFT alert counts them. Handing a squadron to the Air Staff is a deliberate order. The Air Staff then chooses its missions as the enemy's does, and the log says when it strikes.
- Every log entry has a kind (war, battle, warning, fuel, delivery, fleet, weather, politics) and, where it has one, a zone. The campaign view puts the log in the game's own message log, opened from the button at the right of its bottom bar. After action reports and the month's report open in the game's document window, and a base's aircraft in the game's airbase window. The tactical view's alert log gets only war, delivery, weather and politics entries.
- Battle reports say whose forces did what: each side's shots and losses, as the game reports them.
- The map shows forces where they are. Your ships stand at their mean position, or at the base in port, with their route. Your flights show in the air with their heading. Enemy ships and submarines show only once seen, where they were last seen, labelled with the time since.
- Each midnight of the war, the day's accounts are kept: money, upkeep, weather, politics, repairs, control of the sea, the enemy's aim and its will to fight.

## Battles

In wartime, each theatre is a map of sea zones linked together. Ports, airbases and shore batteries sit on the coast. Every fleet sails from zone to zone at its cruising speed, under the player's orders or the enemy's plans. The player can send a ship to a zone or to a point at sea.

Sea Power fights every battle and every strike, with its own weapons, sensors and physics. The whole campaign runs as one Sea Power mission. The rules move fleets, give orders, keep the clock and track contacts, but they never decide a fight.

Time jumps skip empty time. A deputy, who never fights, runs the player's forces during a jump. The jump stops at the first fight, so the game fights it. A fight starts when a ship, submarine or shore battery has a current track on an enemy ship within reach of a weapon that can hit it. A ship with anti-submarine weapons, or a submarine, also starts one against an enemy submarine it tracks. Others join it:

- friends within 10 km of a unit already in the fight, or whose anti-air missiles cover one;
- enemies that can fire on a unit in the fight, or that one can fire on, with a weapon in reach and a track on the target. A submarine reaches as far as its torpedoes run, or its missiles with a track.

Units that fought each other in the game do not stop a jump again for 6 hours, unless a new unit comes within reach. A jump also stops when:

- one of the player's ships hits a mine;
- the player first tracks an enemy ship or submarine;
- an enemy ship on a raid comes within reach of one of the player's sites;
- a strike nears its target, a patrol nears enemy fighters, or an enemy patrol finds one of the player's submarines;
- intelligence warns of a raid, or one of the player's forces first comes within reach of an open enemy site.

The console app runs peace, buying, the economy and the planning estimates. In war it runs the clock and moves fleets, but nothing fights there, so it cannot decide a war.

The tactical view is Sea Power's own 3D game. The player can open it at any time in war with TACTICAL VIEW. It holds both sides' whole forces in the theatre, on the largest map the game allows: 5,000 nm along its longest edge, centred on the battle.

- Ships, submarines and shore sites stand where the campaign has them. Ships in a group stand in a line 2 nm apart.
- Each ship, or each group's leader, sails its campaign route as waypoints at its cruising speed. A ship at its station waits.
- Flights in the air start where they are and fly on to where they were going.
- Aircraft ready to fly wait at their airfields and on their carriers. The player launches their own. The enemy's bases launch by themselves.
- The time of day is the campaign's.

The game warns that a map this size needs about 0.9 GB of memory for its terrain.

Nothing ends the mission but the player. When neither side has held a live track on an enemy ship, submarine or land unit for 30 minutes, and no weapon or air strike is under way, a small icon shows that contact is broken.

When the player returns to the campaign view:

- losses, damage, missiles spent and ships' positions carry back;
- where the player sent their own ships becomes their new station;
- aircraft that flew and have landed rearm for 4 hours;
- aircraft still in the air become flights again. Those of one type within 10 km of each other and bound for the same area fly together. Patrol aircraft patrol, strike aircraft strike and fighters guard, over the area they were heading for. Their fuel left decides how long they stay before flying home;
- the clock carries on from where the tactical view left it.

While the tactical view is open, the campaign's clock runs with it. Every 10 minutes of its time, the campaign learns where each ship is and takes one step:

- fuel burned by each ship, at the speed it made;
- midnight's accounts, if midnight comes, which count days at sea;
- the enemy's orders, every hour. An enemy ship given new orders sails its new route in the tactical view;
- ships on a long passage, which are not in the tactical view.

The tactical view follows what the campaign does in that time:

- the campaign's news appears in the game's alert log;
- during a ceasefire, or once the war is over, every unit on both sides holds its fire, and takes back its own setting when a ceasefire ends;
- the sea state follows the campaign's weather;
- ships and submarines that enter service appear in their port. Aircraft that enter service wait for the next visit.

The rules fight nothing while it is open. Each step is saved, so if the game closes during the tactical view, the campaign carries on from the last step.

Small fights count as well as big ones. A missile-boat raid on a convoy, a submarine ambush in a strait or an air strike on a battery can each become a battle the player fights.

## Scouting

A side must find a fleet before it can attack it from beyond its own ships' radar. Long-range weapons are useless without someone to find the target. A Silkworm battery can reach 50 nm, but its radar sees far less.

All the time, each side's scouts search from where they are, out to their reach: a radar's range, cut by the horizon. Ships see 35 km, shore radars 50 km and aircraft up to 300 km. Submarines hear ships by passive sonar, out to its rated range, or see them 15 km through the periscope. Ships and submarines also listen for enemy submarines by sonar: a quiet submarine on station is harder to hear than one on its way. Each step, an enemy ship within a searcher's reach is seen, with the searcher's readiness as the chance. What a side sees stays known for 6 hours, which is long enough for a strike to reach it. The scouts are:

- patrol aircraft, such as the P-3, Nimrod and Il-38, which search far and wide but are easy prey for fighters
- radar aircraft, such as the E-2 and E-3, which see far but do not hunt submarines
- helicopters from ships, which search near their own fleet
- submarines and ships, which report what they meet
- shore radars
- the player's coast watchers, who report enemy ships off the coast with a 20% chance a day. On a real map they see a ship within the range at which the game lets it be identified by eye, such as 15 nm for a large ship, from the player's land and islands.

A strike flies to where its target was last seen. Each aircraft takes one target within 10 nm of that point, bigger ships more often, as Sea Power's own strikes share out their targets. The game gives each aircraft an attack order on it.

A fleet that is not found cannot be struck by aircraft or batteries. It can still fight ships that meet it in the same zone.

## Air power

In this era, aircraft decided naval wars as much as ships did. The two great navies built their air power in opposite ways, and the game makes that a choice.

- **Land-based naval aviation**, as in the Soviet Union. Regiments of bombers fly from shore bases with large anti-ship missiles. They attack together, so that dozens of missiles arrive at once and swamp the target's defences. It costs far less than carriers, but it only reaches as far as its bases allow.
- **Carrier air wings**, as in the United States. A carrier brings fighters, attack aircraft and radar aircraft wherever it sails. It works anywhere in the world. But a carrier costs billions, and it needs escorts to protect it.
- **Small air forces**, as in most small nations. Land-based jets and helicopters fly from home, close to the fight. Argentina's Super Étendards carried the Exocet that sank HMS Sheffield.

How it works:

- **Airbases** stand on the coast. They can be bought and placed on the player's coast or islands, as attacker or defender, defended by anti-air missile sites, and attacked. Aircraft fly from the nearest base their side can use. A **carrier** is an airbase that moves with its fleet: it takes as many carrier aircraft as its air wing holds, and those aboard are lost if it sinks.
- **Aircraft are bought by the airframe**, in any number. Each type has a role: strike, fighter, patrol, radar or helicopter. It carries only the game's own stock loadouts for that type. The enemy orders in its air arm's real unit size, such as 10 Tu-22Ms or 12 F-14s.
- **Range** comes from the game's cruise range for the type. An aircraft reaches any zone within about a third of it.
- **Flights.** Aircraft fly as flights from their base, at their cruising speed from the game. A flight goes out, does its work and comes home. On the ground its aircraft rearm and are made ready again in 4 hours. Patrols and fighters on guard stay over their zone for as long as their fuel allows after the way out and back. A fighter on guard far from its base stays only minutes.
- **The air staff** sends the enemy's aircraft out every half hour, and those of the player's that the player has handed to it. The player's other aircraft fly only for their patrol zones or a strike ordered now.
- **Patrol aircraft** are sent to waters no other patrol covers, nearest the objective first. One with no weapons against submarines keeps station as far back towards home as its radar allows. Their radar finds ships easily. Shore batteries hide among the coast's clutter, so each patrol has only a small chance of finding one. Patrol aircraft and helicopters with anti-submarine weapons fly over the area and hunt submarines within 15 km of their track plus their sonobuoys' reach, about 25 km for a P-3C. They only look: an enemy patrol that finds one of the player's submarines in a time jump stops the jump, and the game fights it.
- **An air strike** goes to the most valuable zone where its side has lately seen enemy ships or shore sites. The computer sends the number of aircraft the target's defences call for, and waits until enough are ready. Half the fighters ready as it sets out go with it as escorts. Flights from several bases or carriers fly at speeds that bring them to the target together, and attack as one. A strike of missile carriers stops at its launch point, its shortest missile range from the target; one with bombs flies over the target. In a time jump the strike stops the jump before it arrives, and the game fights the attack. In the console app a strike that reaches its target turns for home.
- **Air staffs never strike national sites on their own.** The computer strikes sites only in its planned raids. The player's aircraft strike one only when ordered to with `raid`. In a watched campaign the computer plans raids for both sides.
- **Fighters** not sent as escorts guard their side's most valuable ships, or the objective, within 100 km of where they wait. A patrol that nears them in a time jump stops the jump, and the game fights it.
- **Every aircraft lost costs its price**, and every missile fired costs money to replace.

This gives the two sides different problems. The small nation's airbases sit next to the strait, so its aircraft are strong there. The hegemon fights far from home, so it needs carriers, or bases borrowed from allies.

## Military sites ashore

On a real map, each side starts with its own military sites. They cannot be bought, sold or moved. Each one holds part of something the rules already count, so a hit on it costs the side that thing.

| Site | Where | What it holds | When it is out of action |
|---|---|---|---|
| Air base | Each real 1985 air base on the map | The aircraft based there | No aircraft fly from it. Aircraft on the ground there when it goes out of action are lost. |
| Ammunition depot | At the naval base | The war stock of weapons | Nothing rearms from the stock. Each hit also destroys a share of the stock. |
| Dry dock | At the naval base, one for each dock the side has | Heavy repair for one ship | It repairs no ship. |

- **Where the sites come from.** Air bases and naval bases come from 1985 sources, listed in tools/research/military-bases.md. Civil airports and commercial ports are never used for the military. Where sources find fewer than 2 air bases, or no naval base on the map, tools/places.py places them on the side's own land.
- **Strength.** A site's strength comes from the damage points of its model in the game, on the same scale as warheads. An air base takes about 6 heavy hits, a depot 1 and a dry dock 8.
- **Out of action and repair.** A site is out of action while its damage is half its strength or more. It is never destroyed for good. Each day it is mended: an air base in 2 days, a depot or dry dock in 4 weeks.
- **Aircraft basing.** Each aircraft stands at one air base and flies from it. Aircraft whose base is out of action move to a working one.
- **Known to both sides.** Every site is a known target from the start, because fixed bases were mapped in peacetime.
- **Worth.** A site's worth as a target is its price. An air base's worth also counts the aircraft on the ground there.
- **No real place, no sites.** On a map with no real place, aircraft fly from the home port, and the home port has no depot or docks to hit.

## Money and building

Every item has:

- a purchase price
- a build or delivery time
- a yearly running cost for crews, fuel and repairs

Running costs make big ships a trap for a small budget. A nation that buys one destroyer may not afford the missiles to arm it.

Build times make long projects a gamble. A submarine due in 6 years may arrive after the war starts.

## What limits a navy

Money is only one limit. Real navies were held back as much by people, docks, fuel and weather. Each limit below is modelled thinly: one or two numbers per item and a simple rule. Figures come from the research files in tools/research.

### People

- **Crews.** Every ship, aircraft and shore site needs a crew of its real size, such as 17 for a Komar or 353 for a Spruance. Aircraft also need ground crew. The nation has a pool of trained people, set by its budget: about $197,000 a year for each person a rich navy keeps, scaled by pay, with 60% of them at sea. A starting navy, the player's included, must fit its crews in that pool. A new unit with no one to crew it waits in port, laid up. A reduced crew or reserve frees people for other ships.
- **Training.** The nation trains a fixed number of people each year. The player cannot change it in peace. A navy that buys hulls faster than that runs out of crews, so cheap hulls in large numbers are no longer free.
- **War call-ups.** In war the player can recall reservists once. They report within two weeks. The player can also call up conscripts for the rest of the war. Conscripts arrive after nine weeks of basic training, and lower the readiness of every crew while they make up part of it. The attacker does both when it starts the war.
- **Losses.** Most of a sunk ship's crew survive and return to the pool.
- **Specialists and pilots.** Not yet modelled apart from other people.

### Keeping ships at sea

- **Running costs.** Each type has its own yearly cost. Royal Navy and US Navy figures give it for 12 ships, and US cost per flying hour for 9 aircraft. Other items are guessed from their crew size, at the median cost per crew member of the sourced ships, because people drive running costs. A Komar costs about $2.7m a year to run against a $7m price.
- **Refits.** Every ship spends about a year in refit every four years, in its home port, as US ships did. After a refit its crew must work up again. In peace the player can put a refit off. The ship stays available, but its readiness falls the longer the refit is overdue. No refit starts in war.
- **Age.** Maintenance costs more each year a ship gets older, as US overhaul costs rose about 6% a year faster than inflation. Ships are planned to serve 30 years, small craft 23, fighters and helicopters 15, and bombers and patrol aircraft 30. A unit serves on until its owner retires it. Its running cost grows 2% a year from half its planned life, as US aircraft costs grew 1% to 4% a year with age. Each year past its planned life, the readiness its crew can reach falls by 5%. The computer retires an old unit when a new one of its kind arrives to replace it.
- **Deficit.** A side whose treasury falls below zero cuts crews until its income covers its running costs, its payments and the deficit spread over 2 years. Full crews are reduced first, then reduced crews go to reserve. Units past their life go first. The player is told which crews were cut.
- **Reserve.** A ship in reserve keeps 15% of its crew and costs 15% of its running cost. It takes about ten months to work back up to full readiness.
- **Docks and repair.** Light damage is mended in port in about six days, as HMS Plymouth's was in 1982. Heavy damage needs a dry dock and takes over a year, as USS Stark's did. The player has 3 docks able to take a frigate, as Argentina had. The most valuable ships go first, and the rest wait.
- **Fuel.** Each surface ship burns fuel every 10 minutes, at the rate for the speed it made. The rate comes from the class's published ranges at set speeds, such as 6,000 nm at 20 kn and 3,300 nm at 30 kn for a Spruance. A ship stopped still burns fuel for its electrical load: a Perry lasts 9.4 days at 20 kn and 31 days stopped. tools/research/fuel-and-speed.md gives the rule, and tools/fuel.csv the figures.
  - A ship heads for the nearest friendly port once its fuel falls to the trip there plus 10% of a full load.
  - A supply ship alongside fills it up at midnight: on a real map within 0.2 nm, Sea Power's own supply range for ships; elsewhere, in the same area. A ship counts as in port on a real map only at the port itself, within 2 km. Supply ships draw on the fuel they carry, so their own is not counted.
  - A supply ship carries only so much fuel and munitions for others, and loads again in port. A Sacramento carries about 24,000 t of fuel and 2,150 t of munitions; a Boris Chilikin 11,300 t of fuel. A ship's full load of fuel is taken as 15% of its displacement, and a missile or torpedo as 1 t of cargo.
  - In the tactical view, the speed comes from how far the ship moved in each 10 minutes.
  - The fleet list shows a gauge and the share left. Its tooltip gives the days left at cruising speed and stopped, and the range to the reserve.
  - Selecting a force on the map rings it with the range of its shortest-legged ship.
  - A flight's fuel is the km it has flown, against twice its radius. The fleet list shows it the same way. Aircraft in the air when the tactical view opens start with that fuel.
- **Stores.** Where a source gives a ship's endurance on food and stores, such as 5 days for a Komar, it heads home with a day of them left.
- **Days at sea.** Submarines, nuclear carriers and ships with no fuel figures count days at sea instead: 39 for a Kilo, 90 for a Foxtrot. With a day left they head home.
- **Reloading.** Most launchers of the era reload only in port. Ships with the Mk 13 or Mk 26 launcher, and the Type 42 with Sea Dart, can also reload at sea from a supply ship that carries munitions.
- **Aircraft.** About 60% of an air arm is fit to fly on any day.
- **War stocks.** Ships rearm from a stock of missiles and torpedoes bought in peace. Stock is kept by weapon class and by the supplier that makes it, so Styx in store cannot fill an Exocet launcher. Each side starts with one full reload of its fleet. An order is split between the suppliers whose units fire that class. A supplier that refuses to sell, or has stopped spare parts, sends none, but stock already delivered can still be used. New stock takes 6 months to arrive, a guess, so missiles ordered after the war starts usually come too late. Missiles are paid for when bought, not when fired.

### Finding and fighting

- **Scouting and targeting.** A side fires first only if it has found the enemy. Each ship searches only as far as the shorter of its radar's range and its horizon, so a missile's range is no use beyond what the side's radars, aircraft and submarines can see. A Styx boat's radar aimed at 27 km at most, against a 40 km missile.
- **Weather.** Each day, in peace and war, has a sea state, drawn from how often rough seas occur in that month. Around the Falklands, waves top 4 m 8% of the time in summer and 22% in winter. In the Gulf they almost never do. In rough seas small craft cannot sail, helicopters cannot fly and troops cannot land. Storms last a few days.

### Industry and money

- **Paying for orders.** A new unit is paid for in monthly instalments over its build time: the first when it is ordered, then one each month the yard works on it, and the rest on delivery. A hull waiting for a berth costs nothing meanwhile. Cancelling an order returns what was paid beyond the work done.
- **Shipyard capacity.** Each supplier builds at most 3 hulls at once for one customer, as Bath Iron Works had 3 Perry-class frigates on its building ways at its peak. Later hull orders wait for a free berth. Aircraft, shore sites and mines come off production lines and do not wait. A yard with no orders loses skilled workers, and its later builds take longer: not yet modelled, because the player has no yards of their own.
- **Competing services.** The player can ask for up to half as much budget again. The money comes from the army and air force, so the government's support for the navy falls each month the extra lasts. At 50% extra it lasts about nine months. If support falls too low, the extra is withdrawn and the base budget is cut by a tenth.

### Politics

- **Support for the navy.** One measure, from 0 to 1, of the government's backing. It drifts back to the middle in peace. A large, visible order of $500m or more raises it. This makes a showpiece ship useful even when it is no use in the war: it buys support for a bigger budget. When the player is the hegemon, support should also buy delay, when its leaders want more time: not yet modelled.
- **Losses and public will.** Being attacked hardens a defender's support, and its losses harden it further, as Britain's did in 1982 and Argentina's after the Belgrano. Losses count by the people lost, so one big ship sunk counts for more than several boats. The attacker's will falls with its losses instead, and it gives up when its will runs out.
- **Limits on firing.** At rung 0 a side's forces may attack only outside the enemy's own waters. Both sides keep this limit, each by its own rung. No side may start a fight in a third country's waters at any rung (Hague Convention XIII, Article 2). On a real map a side's own waters are its territorial sea, as the map's tint draws it: within 12 nm of its coast and islands, as in the UN Convention on the Law of the Sea, and up to the median line where two coasts are closer than 24 nm. This is judged at the position of the fight or the target. Forces still return fire there. Climbing to rung 1 lets them strike the enemy's coast and ports, but outside pressure for a ceasefire grows half as fast again, and suppliers cool towards that side.
- **Borders.** The computer's ships and aircraft respect borders by the law of the sea and the ladder. The human's go where the human sends them.

  | Who | Peace | War, below rung 1 | War, rung 1 and up |
  |---|---|---|---|
  | Ships in the enemy's 12 nm sea | May pass straight through, as warships may by innocent passage. May not keep station there, except a probe sent on purpose. | Keep out. Passage in war is not innocent. | Free |
  | Aircraft over the enemy's land or 12 nm sea | Keep out. Aircraft have no right of passage (Chicago Convention, Article 3(c)). | Keep out | Free |
  | Ships in a third country's 12 nm sea | May pass through, but not keep station. A neutral may hold a warship 24 hours at most (Hague XIII, Article 12). | The same | The same |
  | Aircraft over a third country | Keep out (San Remo Manual, paragraph 18) | Keep out | Keep out |

  A third country's sea is open sea within 12 nm of its land. A station in closed waters moves to the nearest square where the ship may stay, and a flight's to the nearest open airspace. Routes go round closed waters and airspace. A route that starts or ends inside crosses as little of them as it can. In the tactical view, the game's own AI does not know borders, so the mod watches the computer's units. An aircraft about to enter closed airspace within a minute is ordered home. A ship about to enter closed waters within 5 minutes is sent to the nearest sea outside them.
- **Basing rights.** On the distant islands map, the player's home port is about 20 days' sailing away, by way of a friendly foreign island base, as Ascension was in 1982. One supplier owns the base. While its view of the player stays good, the player's ships refuel, rearm and mend light damage there, and aircraft fly from it. If relations fall, for example after lifting limits on firing, the rights are withdrawn.

## Doctrine

Before a battle you set standing orders, for example:

- spread out or mass together
- fire first or wait to be fired on
- protect the sea lanes or protect the capital

You cannot fix a bad doctrine by controlling every ship during the battle.

## Enemies

An enemy is not a full copy of the player's economy. Each generated enemy has:

1. **A budget and a doctrine.** The doctrine is the war the navy planned for, such as bastion defence, sea control or a missile-boat war against a neighbour. It sets what the navy buys. You can choose it at setup, or leave it to chance.
2. **A purchase plan that reacts to yours.** If you buy submarines, it buys more anti-submarine forces; if you buy anti-ship missiles, more air cover; if you lay or can lay mines on its route, enough minesweepers to clear its lane in 15 days once it holds the sea, as at Wonsan in 1950. Each need moves a tenth of the way to what it sees each month. It plans one purchase at a time: what adds most to its fleet for the money, running cost and crews it takes, among classes it could have built within 3 years. It saves until the payments fit its income, then orders. Its fleet and orders may cost at most 70% of its income to run.
3. **A war plan from its doctrine.** The attacker looks for the enemy, wears it down, advances when the odds are good, and holds what it takes. Its doctrine sets how much it holds back, what it risks, and how it uses carriers, boats, submarines and aircraft. The defender's doctrine sets where it waits and at what odds it sails. The design is in docs/war-staff.md.
4. **An attack decision based on cost.** Each month it compares the cost of attacking with what it would gain.
5. **Tension events** that move the war date earlier or later.

Both starting navies come from hand-made fleets, in tools/fleets.csv. Each doctrine has a fleet at each starting value, from $1.5bn to $12bn, built from Western classes and from Eastern ones. A fleet applies its doctrine's theory, not the force a real navy could afford: a larger budget buys more of that theory, in the order the doctrine sets. A Bastion defence navy buys submarines and missile bombers first, and a surface strike group only at $9bn. A fleet costs no more than its starting value and fits the crews a navy of that size has. Money it leaves unspent goes into the treasury.

- The computer follows the doctrine chosen at setup, or one drawn at random. It takes that doctrine's fleet from the bloc whose suppliers it gets on with best.
- The player may start from any fleet their suppliers sell, change it, or start from scratch.

The computer's later orders come from one planner. Its doctrine lists roles in order of priority, such as a submarine barrier, convoy escort, missile boats or shore batteries. Each role is sized from the doctrine's planned war: its planned opponent and real geography, such as the width of a strait or the length of a coast. The planner builds the planned opponent's navy by that opponent's own doctrine and suppliers, with the planning navy's budget times the real ratio between the two navies, such as 7.7 for the Soviet Pacific Fleet against Japan's in 1980. Roles the doctrine does not list still count for a little, in a general order, so a rich navy broadens its fleet. The planned war is not the war on this map. A navy built for anti-submarine war may meet an air force, as Britain did in 1982. Beside its roles, every navy buys what its own forces need:

- escorts for its carriers, and for each group of about 6 warships or missile boats, protection from its own ships' missiles and one fighter station overhead;
- an air wing for each carrier, by the deck's sourced mix;
- scouts for missiles that reach past the ship's own radar, and supply ships for groups far from home.

No role or need is ever met or unmet: each is valued on a smooth curve. Each unit fills the one role where it adds most. A class counts by what it does in that role, at the readiness its age allows, and only as often as it lives to fire against a defended group. So torpedo boats and bombers that must fly over the target count for little against modern defences, and missile boats and stand-off bombers count in full. Each campaign also draws a small taste for each class. The computer does not build its starting navy as a counter to yours: it is fixed before you commission yours.

The computer places each new site when it arrives, on either side:

- **An anti-air site** goes beside the computer's national site with the most value per anti-air site already covering it. It goes only where land lies within its missile's reach of that site.
- **Shore launchers and coastal guns** stand in batteries of 4 at one firing position. Each new battery goes on the stretch of coast that covers the most valuable water not yet covered, with a clear line of fire over the sea. The approaches to the naval base count most, then other ports and the war's objective, then shipping lanes. Soviet coastal missiles defended "the approaches which led to major harbors and naval bases" (tools/research/coastal-defence.md).
- **An anti-air site with no site to guard** goes on the side's own land nearest the objective.
- **A radar** goes on the coast, 50 km from the side's other radars where there is room, starting nearest the objective.
- **An airbase** goes inland, nearest the objective.

The computer's surface ships serve in task groups, on either side it plays. Each group is one of the formations its doctrine buys by, such as a carrier battle group or a Soviet surface strike group, filled with the ships that do each job best. A ship stays with its group, and new ships replace losses. Orders go to whole groups. At sea each group sails as one formation, and groups sent to one area stand about 18 km apart. A group is one formation in port too, where each ship keeps its own berth. Its ships leave harbour one by one, and follow their leader once they are in open water. Submarines work alone.

Aircraft serve in squadrons, on both sides. Each squadron has the name and markings of one of the game's own, such as VF-14 'Top Hatters', and lives at one air base:

- **Fighters** go forward, towards the objective.
- **Strike aircraft** go further back, where they still reach it.
- **Bombers, and patrol, radar and jamming aircraft,** go to the rear.
- **Helicopters** go near the naval base.

Up to 3 squadrons of one type share a base. The fuller a base is, the less likely another squadron is to go there. Aircraft go home after each flight, and stand elsewhere only while their base is out of action. FLEET lists each air base's squadrons.

No two things ashore overlap. Each takes up the ground its game model covers. The player cannot place a site on top of another either.

## Intelligence

You see enemy forces as estimates, such as "3 to 5 frigates, probably Type X". Spending on intelligence narrows the range. The enemy also misjudges you.

Hints about enemy plans come as random events:

- A foreign minister says too much in a newspaper interview.
- A new ship design leaks in a defence magazine or a model-makers' journal.
- A military parade shows new missiles. Some are mock-ups.
- Satellite photos show a new dry dock being dug.
- A defector arrives with plans that may be partial or out of date.

Some leaks are deliberate lies. You can plant your own, such as parading fake missiles to push the war date back.

## Suppliers and allies

Each supplier has:

- **A catalogue** with its own prices and delivery times. No supplier sells nuclear-powered ships during the campaign: none was exported between 1960 and 1985. A starting navy may have them, as it stands for decades of buying.
- **Relationships with other suppliers.** Buying from one cools relations with its rivals, by degrees, not all or nothing.
- **Conditions,** such as limits on where you may use its weapons, or a request for a naval base.
- **Control of spare parts.** A supplier who disapproves of a side's war can stop sending parts and missiles, to either side. Its units then lose 0.4% of their readiness target each day, and their readiness falls with it.

Buying from several suppliers is safer but costs more. Each missile type needs its own stores, training and maintenance. A licence to build locally is slow and expensive, but no one can cut you off.

## National sites

Each side has 2 to 8 real places on the map that earn its money or hold its people's will: oil terminals, ports, refineries, fuel depots, oil fields, industry, power stations, water plants, cities and links such as bridges and canal locks. 148 sites stand at 25 places. tools/sites.csv lists them with their sources, and tools/research/infrastructure-sites.md gives the figures.

- **Value.** A site's value is its share of its side's income plus its weight in its side's will, times 2 years of its side's budget. Both sides see every site's value exactly.
- **What the player sees of enemy sites.** An enemy site's health, its days to mend, the enemy's income share and its value lost show as the player's intelligence judges them: a best guess and a range, with the error of the force estimates. Each site has its own error. The ledger at the end of the war shows the truth.
- **Income.** Each side's income is multiplied by the health of its sites, weighted by their shares. Each side's sites add up to 0.3 to 0.7 of its income. The rest is inland, out of reach.
- **Damage.** Each site is the game's model of it, with its parts and damage points. The game fights every attack on a site and reports the parts it destroys. A site loses health only from those reports. A site is destroyed once its lost parts pass 99% of its damage points, as the game destroys it. Kharg needs 7 lost parts or more.
- **Value lost.** A hit costs its owner the income the site loses until it is mended. The cost is booked at once and corrected as repairs go on.
- **Will and support.** An attacker loses will as its economic sites are damaged: each site's weight in its will times the health lost, which comes back as it is mended. Kharg whole is 0.1, so no one site ends a war. A hit on either side's civil sites hardens it: the defender's support, or the attacker's will. A defender's support falls slowly with income lost.
- **Repair.** Each side mends one site at a time at full rate, and the rest at a quarter. A site's crews mend its lost parts one at a time, the quickest first. A part takes its share of the site's rebuild time, but at least its repair time: a whole port takes a year to rebuild, a terminal 3 years. The computer mends first the site that comes back soonest. The player sets the order in NATION.

### The escalation ladder

Each side holds a rung from 0 to 3. A rung decides which of the enemy's sites that side may attack.

| Rung | Name | Opens | Outside pressure |
|---|---|---|---|
| 0 | Limited | Warships outside the enemy's own waters, but no national site | None |
| 1 | Weapons free | Warships, bases and airfields anywhere, but no national site | Half of all trade stopped |
| 2 | Economic sites | Terminals, ports, refineries, fuel, fields and industry | All trade stopped |
| 3 | Civil sites | Power, water, cities and links | Twice all trade stopped |

- The player climbs in GOVERNMENT. A side that fires on a site its rung keeps closed climbs to that site's rung.
- Every side starts at rung 0, except a computer attacker whose plan needs it to fire in the defender's waters. It starts at rung 1: always under the Strike plan, whose target is the defender's port, and under a blockade or landing when the area its fleet is sent to lies in the defender's waters.
- In the tactical view the game sets fire for each unit, not each target. A unit of a side below rung 1 is set weapons tight while it is in the enemy's waters, or while the nearest enemy unit it has identified is there. Any unit is set weapons tight in the same way in a third country's waters. Weapons tight still lets it fire at what attacks it. It is set weapons free again once neither holds. The computer's air staff strikes no target in the human's waters until the computer holds rung 1.
- The computer matches the player's rung within 1 to 3 days. A bold computer admiral climbs to rung 2 on its own once its will falls below a half.
- In a ceasefire, each side may step down one rung.
- Sites the enemy's rung keeps closed stand on the neutral side in the tactical view, so neither side's AI fires on them.

### Attacks on sites

- **Weapons.** Only weapons the game lets hit land can hit a site, and every attack fires a unit's land load: the rounds that can hit land, from its stock loadout with the best reach. Styx-family missiles hit only sites at the waterline. Bombs, the TLAM-C and air-to-ground missiles hit any site. Anti-radiation missiles hit only a site with a radar. Exocet, Harpoon, Gabriel, Otomat and guns hit none, except oil rigs.
- **Air strikes.** The player's aircraft strike an open enemy site only when the player orders it with `raid`. The Air Staff never does. The `raid` order also sends ships to a point at sea within range of a site; the game fires.
- **Defences.** The game fights a site's defences. The planning estimates count anti-air sites and ships whose range reaches the raid's path in.
- **The computer's raids.** Every 24 to 96 hours the computer plans a raid on the player's open site most worth it: value left, weighed by how many aircraft it expects past the site's defences. Its staff misjudge those defences by the computer's intelligence error, drawn once for each raid it plans, so an anti-air site moved in late can catch a raid that expected a bare target. A raid sets out 48 hours later with up to 4 aircraft and up to 4 ships. Its ships sail to a launch point within range of the site. Its ships wait at home meanwhile; its aircraft fly other missions, and ready ones take the place of any still away.
- **Warnings.** Intelligence may warn of a raid before it sets out. The chance is 0%, 30%, 55% or 80% by intelligence level, with 6 to 48 hours' notice. Some warnings are false. These figures are starting points, to be tuned in play.
- **Cover.** The Cover standing order keeps a force on station between a site and the enemy's nearest base, by default as a picket at 0.8 of its anti-air missile range, so its missiles still reach the site. Raids from that base pass it on the way in.

### Deterrence

Before the war, the attacker weighs two costs: the fleet it expects to lose, and the income its sites would lose, until mended, to one day of the defender's raids. The defender sees both, with the intelligence error, against the attacker's resolve. SHIPYARD shows what each unit would add.

### Time jumps

A time jump stops when a warning comes in, when one of the player's sites is hit, when an enemy raid comes within reach of one of the player's sites, and when one of the player's ships first comes within reach of an enemy site it can hit. The deputy never attacks a site and never climbs the ladder.

## Winning and losing

- **Control of the sea is the power to destroy.** A side controls an area of sea while it can destroy what enters it. Ships and shore missiles count wherever they can hit the area from: within their anti-ship missiles' range, or 6 hours' sailing for a ship or submarine. So do strike aircraft that can reach it, and mines. Sailing into an area does not take control of it. Removing the enemy's means to strike there does.
- The other side's defences cut each threat down. Its fighters stop strike aircraft, less those the striker's escorts keep busy. Its ships' and sites' anti-air missiles shoot at bombers that fly overhead, and at missiles.
- Each day, for each area, the model works out the damage each side could do to a ship that entered it, after the other side's defences. Defences wear an attack down by degrees, so some of a large attack gets through. An area is controlled by one side only when the other could do little harm there: less than half a hit point a day, or 5% of that side's ships in the area if that is more. Otherwise it is contested. So a strong fleet can hold water that a lone ship cannot.
- The attacker has a war aim, and a plan its navy follows to reach it. Every plan needs control of some area of sea for some time.
- **Every merchant ship trades with someone.** Its route decides: ships bound for or leaving a defender port are the defender's trade, those of an attacker port the attacker's, and ships on a lane through the place are through traffic. Each side's own trade is a civilian side of its own in the tactical view, friendly to its navy and never under its orders. The player's own trade shows in the game's colour for friendly units the player does not command, so it is not mistaken for the player's warships. Half the ships of each side's trade fly its flag, and the rest foreign flags.
- **Two declarations, on a map with shipping lanes.** A blockade stops ships bound for the enemy's ports, of every flag. An exclusion zone stops through traffic too, so only the declaring side's own trade sails. Either keeps 95% of what it covers away, but only while the declaring side controls at least one lane area alone. When it controls none, ships sail again. A declaration holds for the rest of the war.
- **Ships still sailing are fair targets.** Under a blockade the enemy's trade is hostile to the declaring navy, and under an exclusion zone so is through traffic that sails in anyway, as intruders. Once identified, they show as hostile, and the game's AI engages them on weapons free. Through ships already under way when an exclusion zone is declared finish their passage, as a declaration gives notice.
- **A hit costs by whose ship it was.** Each hit keeps more of that kind of trade away; a hit on through traffic keeps every kind away, as insurers rate the whole area. Suppliers blame the shooter, a quarter as much for enemy trade under its own declaration and half for an intruder in its exclusion zone. They also blame a side each day for the sailings its declaration keeps away.
- **Trade is income, and income is will.** Half of each side's income comes with its trade, and falls with the share of its trade that does not sail. The defender's support and the attacker's will wear with that income lost, as with damaged sites. A distant power's income comes from home.
- Outside pressure builds each day with the trade that does not sail, until a ceasefire is forced: through traffic in full, the two sides' own trade at half. A blockade so builds pressure slowly, and an exclusion zone fast.
- An attacker that controls any area the defender's trade passes through halves the defender's trade income, whatever its plan.
- In a ceasefire both sides repair and rearm, and the war resumes when it ends. The second forced ceasefire ends the war: the defender wins unless the attacker has met its aim by then.
- The attacker wins by meeting its aim. The defender wins by making the attacker give up first, or by holding out until the second forced ceasefire.
- A landing needs the attacker to control the waters off the landing area alone, both to put troops ashore and to count a day held. Each day it does not, its troops ashore lose 3% of their number, cut off from supply. It must hold for 14 days plus the days the defender's ships take to sail there from home: 35 days on the Distant islands.
- A strike cannot meet its aim before the 7th day of war.
- Losing the war ends the campaign as a loss.

### War aims

Most naval wars of the 20th century were limited. The attacker wanted a better deal, not total victory, and the war ended in talks once one side judged that more fighting would cost more than it could gain. The aims come from those wars:

| Aim | Examples | What the attacker's navy must do |
|---|---|---|
| Take territory: an island, an enclave or a coastal province | Goa 1961, the Paracels 1974, the Falklands 1982 | Control the waters around it, land troops and keep them supplied |
| Take back lost territory | Britain in 1982, Egypt in 1973 | The same, against a defender already dug in |
| Force a concession: a change of policy, talks or a border deal | Cuba 1962, Haiphong 1972, the Cod Wars | Do enough damage, or pose enough threat, to change the other side's sums |
| Change the government | Suez 1956, Grenada 1983 | Land in strength near the capital, quickly |
| Protect a people or an ally | Cyprus 1974, Bangladesh 1971 | Land, and cut the enemy's sea links to the area |
| Ruin the enemy's economy | The First World War blockade, the Tanker War | A long campaign against trade and oil exports |
| Punish, or assert a right | The Gulf of Sidra 1986, Praying Mantis 1988 | Strike hard and visibly, or sail where the enemy says no one may |

A hegemon's aims are mostly forcing a concession, punishing or asserting a right. Each needs a quick, visible win. A small nation's neighbour more often wants territory, or the economy of a rival.

The aim and the plan are separate. The aim is what the attacker wants. The plan is how its navy tries to get it: land, blockade, strike, or wear down. A neighbour that wants a border deal might blockade, or might seize an island to bargain with.

### Mines

Mines are limited by what limited them in real wars, not by a cap on numbers.

- **Laying takes ships and time.** Mines can only be laid once the war starts. Ships carry their real mine loads, such as 32 for a Foxtrot submarine or 18 for a Krivak frigate. Only minelayers assigned to a minefield zone lay mines. They load at the home port, sail to the zone's sector with the fewest mines and come back for more.
- **Depth.** A moored mine hangs on a cable from an anchor, so it cannot be laid in water deeper than its cable is long: about 110 m. Deep areas, such as open ocean, cannot be mined.
- **Lanes.** The attacker sweeps a lane about 1 km wide and keeps to it. Only the mines in the lane matter to its warships, so a bigger field costs it more sweeping time rather than making every crossing fatal. One sweeper clears about 4.5 mines a day.
- **Chance of a hit.** A ship hits a mine if one lies within its beam of its path. Wide ships are at more risk than narrow boats. What counts is the field's extent across the ship's track: a field 25 km long and 1 km wide is far deadlier to a ship sailing along it than across it.
- **Fear does more than mines.** Merchant ships on a lane that crosses a field hit its mines. While a field is secret, they keep sailing. Once it is known, from a hit, from sweeping, or because its side declared it, most owners keep their ships away: a 2% risk per crossing keeps away about two thirds, a 5% risk nine in ten. At Haiphong in 1972, 36 mines kept all 27 merchant ships in port.
- **Mines do not choose.** Trade kept away cuts each side's income and brings outside pressure for a ceasefire. Suppliers blame the side that laid a field for each merchant ship it hits, and every day for the trade its declared fields keep away.
- **Fleets avoid known fields.** A computer fleet stops short of a known enemy field where a ship's chance of a hit is above 5%. Its sweepers, if it has any, clear a lane before it goes on.

Sources are in tools/research/mines.md.

### Score

A won campaign is scored on:

- years of delay gained before the war
- cost exchange: the value of enemy forces destroyed against the value of your own losses
- money left in the treasury at the end
- the value of your national sites still standing

Each part is worth up to 100 points. Delay earns 100 at the latest war date the scenario allows, and the cost exchange 20 for each dollar of enemy forces destroyed per dollar lost, up to 5. A lost campaign has no score. The score never turns a win into a loss. The ledger in NATION shows each part, with each side's income, fleet and sites at the start and end of the war.

This gives a reason to replay a won campaign: win it more cheaply.

## What Sea Power supports

This section records what the game (version 0.9.3) already has, and what the mod must build.

### Shore missile batteries: ready to use

The game has 8 anti-ship missile batteries as land units:

- Exocet trailer (Argentina)
- HY-1, HY-2, HY-3 and HY-4 launchers (China)
- Silkworm launcher (Warsaw Pact)
- Rubezh and Redut (Soviet Union)

There are also 3 coastal gun batteries, many surface-to-air missile sites, radars and airbases. The Rubezh carries its own search radar, so it can find targets without help.

Still to test: whether batteries find and fire on ships by themselves in a mission, and which ones need a separate radar.

### Mines: half built

The game has one mine: a floating contact mine. It is hidden from the mission editor and used in no stock mission. Its rules:

- A ship that touches it takes a large underwater hit.
- Radar cannot see it.
- A ship with the minesweeper role clears mines nearby if it moves slower than 15 knots.

Only 9 ships have the minesweeper role, all Soviet or Chinese. No Western ship can sweep. No ship or aircraft can lay mines.

The mod can place mines itself as units, and give the minesweeper role to other ships while the game runs. There is only one kind of mine. Laying mines, and mine types such as bottom mines, would have to be faked by placing mines at the start of a battle.

### Theatre maps: ready to use

Sea Power has terrain for the whole world. Its campaign files also list ports that a theatre can use as bases, for example:

- 10 Persian Gulf ports, including Bandar Abbas, Kish and Fujairah
- Singapore, Kuala Lumpur, Jakarta and Denpasar for Malacca, Sunda and Lombok
- Alexandria and Haifa for Suez
- Rota, Algiers and Tunis for Gibraltar
- Gdansk, Rostock, Gothenburg and Klaipeda for the Baltic
- Reykjavik and Akureyri for the GIUK gap
- Cape Town for the Cape route

Some places have no port entry yet, such as Aden, Djibouti and the Bosphorus. The mod can add its own port entries in the same file format.

### The game's own dynamic campaign: unfinished

The game's code contains a dynamic campaign: a strategic map with ports, sea lanes, groups of ships, magazines and logistics points. When two groups meet, it writes a battle mission at that spot. Players cannot reach it from the menu. It runs on developer debug screens and reads files from paths that only exist in the developer's own copy.

Parts worth reusing:

- **Battle generation.** The game can turn two meeting groups into a Sea Power mission. The mod could call this, or copy its approach.
- **Map data.** Ports, sea lanes and air routes are defined in plain files.

Parts not worth reusing:

- **Auto-resolve.** It is a placeholder: side A always wins. The mod does not use it: the game fights every battle.

### Story campaigns: a model for news events

The game's story campaigns, such as the 1982 South Atlantic campaign, show newspaper pages between missions. Intelligence leaks could use the same style.

### The mod must build

- the strategic layer: budget, purchases, turns, enemy decisions, suppliers and events
- carrying damage, losses and spent missiles from one battle to the next
- mine laying and mine variety, as far as one mine type allows

## Open questions

- Can a small nation ever buy an aircraft carrier, or should carriers be for the hegemon only?

- How long do missiles take to arrive after an order? A shore launcher takes 1 to 12 months, but only if its missiles are already in stock. Missile delivery times are not yet researched.

- How many battles does a war hold, and how many will a player want to fight? A long war may hold 20 or more.
- How far apart do two fleets need to be before a battle starts?
- Do shore batteries fire on their own in a mission?
- How far ahead of a war should the turn switch from months to days?
- How much of the enemy's cost estimate should the player ever see?
