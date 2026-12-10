# Known limits

This file lists what Sacred Defence does not do yet, and what has not been tested. Remove an item once it is fixed or tested.

## Campaign mission

Nothing in this section has been run in the game.

- **The whole campaign is one tactical mission.** NEW CAMPAIGN opens the setup screen, whose START loads it. CONTINUE loads the saved campaign.
- **The setup screen has not been seen in the game.** Its view and map textures are built from code; only the maps were checked, by drawing them outside the game.
- **An attacking player has not been seen in the game.** The console plays it: ordered landings win, and a fleet left idle never lands. The shipyard's GOVERNMENT page and the setup screen's Role choice are built from code only.
- **The computer defender meets landings, and nothing else.** It buys by one of three doctrines, and each month puts shore sites and submarines at the objective, surface ships in home waters and minelayers on a minefield. Once its ships track one of your landing ships, by the game's sensors or in a jump by the rules' search, its warships make for it and its submarines for a point in its path. Six hours after it last tracked one, they go back to their stations; the six hours are a design choice. It does not raid your ports or shipping lanes. Not yet seen in the game or the console.
- **An attacker who never attacks cannot lose quickly.** Its will to fight falls 0.4% a day of war and recovers 10% in each ceasefire, so an idle attacker's war runs for years.
- **Both sides lay mines, anywhere shallow enough at sea.** The computer attacker marks one field on the route from its base to the defender's port when the war starts, and sends its minelayers. A minelayer sunk before it reaches the field lays nothing.
- **A field's mines are spread evenly.** The rules do not place single mines. A ship's chance of a hit depends on its beam and the mines in the swept lane, not on where in the field it sails.
- **The computer defender never sweeps.** It has no orders for sweepers, so the attacker's fields stay as laid.
- **Sweeping has no order and no progress shown.** A sweeper clears mines whenever it is in an enemy field or one of the field's areas. Nothing shows how many mines are left in the lane.
- **Sweeping is not seen in the game.** Fields hold no game mines, so a sweeper at work looks like any ship on patrol. The game's own sweeping, which disarms its mines for sweepers under 15 knots, never applies.
- **Every sweeper clears 4.5 mines a day.** Speed and kind of sweeper make no difference: a minehunter clears no faster than a 1950s sweeper.
- **Sweepers never hit mines.**
- **Sweeping clears only the lane.** The rest of a field stays mined for good, so merchant ships, which cross the whole field, come back only slowly.
- **A distant power's starting fleet is built like a neighbour's.** It comes from its bloc's suppliers by the same doctrines, so it can hold missile boats and old frigates that a great power would not send.
- **A computer neighbour buys from every supplier that will sell to its alignment.** It leans West, East or non-aligned, drawn at random, so one navy can mix Soviet aircraft with French boats. The draw is a design choice. A distant power still sends only its own bloc's units.
- **The computer's starting fleet follows one of 6 doctrines as the attacker, or 3 as the defender.** Examples are a blue-water carrier navy, a blue-water missile navy and long-range air power. The carrier navy's and long-range air power's shares follow cost studies in tools/research/navy-doctrines.md; the other doctrines' shares are design choices. Escorts and boats are chosen by kind, so a frigate with no weapon load in the catalogue can still be bought. A doctrine is open only if the navy's suppliers sell its core role and the navy can afford one of it from that role's share, so carrier navies appear only at higher ranks.
- **A role buys at most 12 ships or 4 air units of one class, then a second class.** Money left at the end tops up the classes bought. Both are design choices. Cheap aircraft come in large numbers: a Chinese long-range air arm at the middle rank has about 440 aircraft.
- **Your starting navy costs what you choose, at new prices, but its units start part-way through their lives,** as the random fleets did. Money you do not spend on it is not kept, a design choice.
- **Saves from before the commissioning page keep their random fleets.**
- **A distant power's hosts never withdraw.** The facing coast lends it every port and airfield for the whole campaign. The host has no forces of its own.
- **A distant power's new aircraft fly out from home.** They take the great-circle flight at cruising speed, in legs no longer than their range, with 12 hours on the ground between legs, a design choice. The time is rounded up to whole days. A Su-24 from Norfolk to Hormuz takes 3 days. Helicopters come by sea with the ships. Its ships sail from home: the passage is the shortest sea path over the game's own terrain on a 20 km grid, which runs up to 8% long, at 15 knots.
- **In peace, building and money run monthly.** Passages, arrivals and refits end on the day they are due, but orders advance, are delivered and are paid for at each month's accounts, every 30 days of peace.
- **Region lanes and dividing lines are drawn by hand.** Ports, airfields and disputed land have sourced positions in tools/regions.py; the lines between them only tell the coasts apart.
- **Peace is long.** Across 40 seeds, peace lasts 37 to 96 months before the war, with a median of 68: that many presses of +720h.
- **Time jumps are run by the campaign's rules.** Buttons under the time panel's speed buttons jump 24 hours, 168 hours or 720 hours, one campaign month. The game cannot run ahead, so the rules sail the ships, search, and keep each midnight's and month's accounts. Your ships sail for their last waypoint; a ship in a formation for its place beside its leader. Afterwards each ship is put where the rules have it, with the rest of its route. The game's clock and date move on by the time jumped. Seen working in the game. The stops at contact, and fuel burned in peace, are not yet seen there.
- **A jump stops early at new contact, a hit, or a change of phase.** In war it stops when one of your ships is hit or lost, as to a mine; when your side first tracks an enemy ship or submarine it was not tracking as the jump began; or at a battle with a unit not already in contact then, as when an unseen submarine fires. The log says which, and how far time got. Neutral ships and aircraft never stop it, and in peace nothing does but the start of the war. While the two sides are in contact in the game, the buttons are disabled.
- **In a jump, your ships find submarines by sonar range alone.** Each ship or submarine with a sonar finds an enemy submarine within its longest active or passive range from the game's data, with its crew's readiness as the chance every 10 minutes. Depth, speed, noise and the sea's layers are not modelled, and long ranges the game gives for some sonars, such as 110 km for the Oberon's, are taken as they are. Outside jumps the game's own sensors find submarines.
- **No aircraft fly during a jump.** In the mission the game flies them, so the rules' air staff does not run. Aircraft in the air are left where they are, with the fuel they had.
- **A jump's contacts come from the rules' own search,** not the game's sensors. A jump can stop for a contact the game's sensors would not have made, or run past one they would.
- **Time runs at the game's own speeds,** up to the limit in config.ini, as in any mission. Above x10 the game's clock falls behind the speed shown when frames are slow: at 28 frames a second, x2000 ran at x366.
- **Each game save of the campaign mission has a copy of the campaign beside it.** The copy has the save's name with ".sacred" added. Loading the save puts the campaign back as it was then. A save copied without its ".sacred" file loads as a plain mission.
- **A home port's harbour is a set of berth slots at sea.** Sea Power has no docks. tools/places.py lays out 200 slots for each home port, 0.5 nm apart on the game's own height points, each with sea at the eight points round it. A slot is drawn as a square 0.4 nm across. A side uses one slot for each ship and submarine it has or has on order, nearest the port first. A ship in a free slot is in port: it refuels, mends light damage, starts a refit and changes its crew there. Real navies nest ships alongside each other when pier space runs short, so no ship is shut out. Checked in the console for four regions and both coasts: every ship starts in its own slot. Seen working in the game.
- **Ships rearm only at their home port's anchorage.** Navies load ammunition at anchorages away from their piers. The anchorage is the nearest open water 3 nm or more from the port, and its slots lie within 1 nm of its middle. Both distances are design choices. Two anchorages are small: side B's in the Danish Straits has 3 slots and side B's in the Korea Strait has 4, so ships there rearm a few at a time. A foreign base has no slots in the data: a ship within 5 nm of it is in port and rearms there.
- **Ships away from their home port start on a 2 km square.** Each takes its own square of the land mask near where it is, with sea in all eight squares round it. Only ships in a harbour slot start at an exact point.
- **Ships bought abroad sail in from their supplier's export yard.** One yard stands for each supplier: tools/research/supplier-yards.md gives each with its sources. The USSR's is the Admiralty Shipyard, Leningrad, the yard the game's own data names; sources on which Soviet yard built for export are weak. Passages are the shortest sea path at 15 knots, and some run round northern Norway or through the Arctic where the 20 km grid finds no shorter way. The crew joins at the yard. Small craft make the whole passage under their own power, which real navies would avoid by carrying them as deck cargo. Ships built at home appear in a berth. Aircraft arrive at once.
- **A ship in refit stays in its yard.** It cannot be sent to sea until the refit ends.
- **Only campaign groups spawn as formations.** Ships that share a port or an area but not a task force spawn and wait as single ships.
- **The campaign starts at noon, paused.** The game's own pause is held until the scene has loaded. A war starts at the time of day it begins. Saves from before this change replay their war orders 12 hours out.
- **Leaving the mission and coming back resets details.** The mission is built again from the campaign: ships return to where they last were, but waypoints given in the game are cut to their last point.
- **The game's damage and rounds replace the campaign's for units in the mission.** They are reported at each 10-minute step in which they change. Ports in the campaign do not mend or rearm a ship in the mission: what the game shows is what the campaign keeps.
- **Aircraft losses are counted by type.** When a side has fewer aircraft of a type than the mission began with, at two 10-minute steps running, the difference is reported lost. Which aircraft of the type is marked lost is a guess: those that started in the air go first.
- **Ships in refit leave the mission.** A ship going into refit, or one left without a crew, is removed from the sea. It comes back at its home port when it serves again.
- **Delivered aircraft join an airfield only if it already holds their type.** The mod uses the game's own way of adding aircraft to a hangar, which needs a squadron of the type there. A new type waits until the mission is built again. Untested in the game.
- **The four campaign buttons are untested in the game.** SHIPYARD, STORES, FLEET and GOVERNMENT sit in a row under the compass, 40 px from the top at 1080p, as Survivors' readout does. The mod finds the compass by its size, 480 by 64; if the game changes it, the buttons do not appear. STORES orders one full reload of the fleet's weapons of a kind at a time, or 50 mines.
- **The game's unit reference on the commissioning page is untested in the game.** The i beside a unit's name opens the game's reference view, with its browsing tree, in the game's floating window, on a layer of the page's own. It shows the type's first variant and default loadout. Its links to weapons and sensors open the game's separate reference windows, which may not open in the main menu, where no game window host may be present.
- **The game's unit reference inside SHIPYARD and FLEET is untested in the game.** The chosen unit's type is shown with the game's own reference view, its browsing tree hidden, below a strip of campaign figures: price, build time, running cost and supplier, or crew level, readiness, damage, age and refit. It shows the type's first variant and default loadout, not the ship's own. Its links to weapons and sensors open the game's separate reference windows.
- **Mines in the Tactical View are untested in the game.** The FLEET window gives a minelayer a field or marks a new one with the map's polygon tool. The STORES window sells mines. Fields are drawn on the map, and a hit sets off the game's own mine at the ship. None of this has been seen in the game yet.
- **The campaign windows update only while one is open,** once for each batch of campaign steps.
- **The campaign windows take the game's window template from the Formation Manager's.** If the game does not give it, the windows have Noesis's default look, and the log says so.
- **The campaign icons are drawn for the mod.** The shipyard icon uses the frame, fill and ship silhouette of the game's Formation Manager icon, with a gantry crane added. The STORES, FLEET and GOVERNMENT icons use the same frame, drawn by tools/icons.py.
- **Fishing boats, airliners and whales are untested in the game.** They are built from tools/life.csv (docs/tactical-war.md, item 10). None has been seen in the game yet.
- **Most civil counts are from 2008–2025, not 1985.** Only the Falklands fishing count (1985–86) and Panama's shrimp fleet (1980s) are from the campaign's years. Airport traffic is today's.
- **No overflights.** Only one sourced daily count of flights across a place was found: about 65 a day southbound on route M503 in the Taiwan Strait. Its path is not in the data yet. Airliners fly only to and from airports on the map.
- **Whales are humpback or fin.** The game has no sei, Bryde's, sperm or minke whale, so places where only those are recorded, such as the Falklands, have none.
- **Busy fishing ports show 10 boats, the cap.** Palk Bay, with over 9,500 boats, shows the same 10 as Bandar Abbas.
- **Airliners follow one of two sourced days, both from Washington in 2017.** An airport open all night follows Dulles, a hub; the rest follow Reagan National, which has night noise rules. Which airport gets which is a design choice. Sourced hours apply at 36 of the 49 airports, some only from travel guides or airport databases; the other 13 have none found. No 1980s hourly figures were found.
- **Airliners have no weekday pattern,** as no source gives each day's share. European airports swing round the year by their country's 2025 Eurocontrol index, in a smooth curve shaped to fit Greece, a design choice. Airports outside Europe have no yearly swing.
- **Fishing boats stop dead on their ground.** Each sails out to one ground at 8 knots, stops for the rest of its trip, and sails home. Real trawlers tow slowly and the game's routes cannot circle, so stopping is a design choice. A trip lasts as long as a source says at 5 places, and 12 hours elsewhere, a design choice. Only the Gulf of Tonkin gives the hours boats leave. The time left on the ground is not saved: after a load, a boat still on its ground fishes for a random part of its time again.
- **Closed fishing seasons apply at 5 places:** Panama, the Falklands, the Northern Limit Line, the Gulf of Suez and Palk Bay. Seasons that cover only part of a fleet, such as Albania's sardine boats, are not used. Only Italian trawlers keep a weekly rest day; no source was found for Friday in the Gulf.
- **Whales come and go by month at 4 places.** Hormuz has them all year, from Oman's records. The Bab el-Mandeb has them all year too, as no months were found there.
- **Only the Hormuz lane changes with the season,** 35% busier from March to November than in the rest of the year (2023). Other lanes have no sourced pattern, and the Suez Canal's convoy hours are not used.
- **Merchant ships sail the lanes of 17 of the 25 places.** Sailings a day come from tools/sailings.csv. That is a 1980s count of all trading ships where one was found, and a recent one otherwise. Sicily, Otranto, Palk, the Florida Straits, San Andrés, the Falklands, La Pérouse and the Spratlys have no count, so no traffic. Each ship on the map stands for 5 real sailings, a design choice. The game's mission loader reads only aircraft routes, so the mod adds ship routes in code at each load. Not yet seen in the game.
- **Two lanes share one count at Haiphong and Panama.** Each gets half, a design choice.
- **Merchant ships do not move during a time jump.** They carry on from where they were.
- **The computer does not attack merchant ships yet.** The game's AI never fires at the neutral side, and no order makes it. Its blockade plan closes the lanes on the first day of war instead.
- **Each merchant ship hit keeps 1% of sailings away, halving every 30 days.** Both figures are design choices; no source gives a figure for one hit. A ship hit again counts once.
- **The computer's aircraft fly by the game's flight deck AI,** not by the campaign's air staff. The computer's ships take the campaign's orders every hour of war.

### Peacetime tasks

Sources for these figures are in tools/research/peacetime-tasks.md.

- **A distress call comes every 5 days on average.** This is a design choice: no source gives a rate for one sea area. One call is open at a time, and only in peace.
- **The vessel in distress is any fishing boat or merchant ship on the map, chosen at random.** With none on the map, the call is dropped. Each sinks with the game's own call, and the game decides how many life rafts it puts out: one for a fishing boat.
- **A call lasts until the coast guard arrives, 2 hours everywhere.** That is the top of Transport Canada's 90 minutes to 2 hours. The call ends sooner when people in water that cold would die, by the low end of the US Coast Guard's survival table: for example 1 hour at 4.4–15.6°C. Water above 26.7°C has no limit. Rafts still afloat when the call ends are taken away.
- **Sea temperatures are recent and from one website,** for February and August, about 2015–2025. A smooth curve between the two months is a design choice, so Aden's June peak is missed. The Spratly Islands have no figure, so calls there always last 2 hours. Panama uses its Caribbean side.
- **A rescue adds 3 points of support, and an unchallenged probe costs 5.** Both are design choices: no source puts a number on either.
- **The computer sends 3 probes a year,** the top of the 2 or 3 US warship visits a year to the Black Sea in the 1980s. A probe sails to the middle of a random area inside the 12 nm limit, then home. It gives up after 3 days if it has not arrived, a design choice.
- **The 12 nm limit is measured across the map's squares,** which can run up to 8% over the straight line.
- **A challenge is a defender's warship within 2 nm of the probe by day and 3 nm at night.** These are the distances at which the 1986 UK–Soviet agreement requires radio contact. Day is 06:00 to 18:00, a design choice.
- **An incident is a human's ship within 500 yards of a computer's warship,** once a day for each pair. 500 yards is the widest close approach a navy called unsafe in the cases found (USS Cowpens, 2013). An incident raises tension by a fifth, as a random tension event does, a design choice.
- **Shadowing counts a live track held by any of the human's forces,** checked every 10 minutes, so a shore radar or aircraft counts too. Six hours on one warship halves the spread of the estimate of that kind of ship for 12 months. All three figures are design choices.
- **As the attacker, probes change no figures.** The computer defender sends its nearest free warship to challenge, and the log reports what happened. Shadowing teaches the attacker nothing.
- **Not yet seen in the game:** the vessel sinking with its rafts, the red ring on the map, the count of people picked up, and the computer's probing ship following its route.

## Tactical view

- **Your ships keep their orders in the game, except when low on fuel.** A ship that runs low is sent to the nearest friendly port with new waypoints, and the message log says so. Once refuelled it waits there for orders. A ship in a formation is not steered: only the formation's leader takes new waypoints, so the message is the only sign. Other campaign orders to your ships are shown in the log but not steered.
- **Aircraft fuel is matched by type.** A flight in the air when the mission loads gives its aircraft the fuel it had left in the campaign. Aircraft are matched to the campaign's by type and side, so two flights of one type may swap fuel.
- **Ship fuel is worked out from positions.** Sea Power gives fuel only to aircraft. The campaign reads each ship's position every 10 minutes in war and burns fuel for the average speed. A sprint and a stop inside those 10 minutes burn less than they should. This holds in peace and war alike. Food and stores do not limit any ship: sources gave them for Soviet ships only, so all navies run on fuel alone.
- **Every campaign starts on 1 January 1985.** The date is a design choice. It sets the sun, moon and season, and runs on by the campaign's days. The campaign's months are 30 days each, so its month count drifts from the calendar's.
- **Saves from before the setup screen** load in their theatre on side B at the middle rank, non-aligned, as the defender. A save in a theatre with no map is put aside.

## Not yet tested in the game

Nothing in the campaign mission has run in the game yet. These are the most likely to fail:

- **Setting an aircraft's fuel.** The mod writes each aircraft's fuel once it has spawned. It is not known whether the game accepts that.
- **Holding fire.** During a ceasefire, every unit's weapons are set to hold. The enemy's units may set their weapons free again.
- **Deliveries and refits.** A ship built at home should appear in a berth. A ship bought abroad should appear where its passage ends, then sail to its home port. A ship going into refit should leave the sea.
- **Harbour symbols.** Each side's berths should show on the map as squares, and its anchorage as a circle, in blue for the human and red for the computer. They are written as the game's own map symbols, which stock missions use for the briefing map; whether they show during the mission is not known.
- **Enemy aircraft.** It is not known whether the game's flight deck AI launches aircraft from the enemy's airfields.
- **Aircraft losses.** Losses are worked out by counting each type in the air and aboard. The count has never been checked against a real mission.
- **Shore sites and bought airbases.** Each stands on its sea cell's coast, so some may end up on water.
- **NEW CAMPAIGN on the main menu.** It asks in the game's own message box, then starts a new campaign. If the box will not open, the button asks to be pressed again within 5 seconds. The message box is made by name, because its type is internal to the game.
- **The map's size.** The map reaches 200 nm past the theatre's farthest area: about 640 nm across for the strait. Units that sail or fly past its edge may be lost to the game. The 200 nm is a design choice.

## Fuel model

- **Ranges are missing for many classes.** 13 classes have a published range at one speed only. They use a guessed V₀ of 14 knots. V₀ is the speed at which the engines burn as much fuel as everything else on board. Aggressive, Jianghu I, Luda and Newport have no usable range, so theirs is guessed from their endurance. tools/research/fuel-and-speed.md has the figures.
- **Combined plants fit only between their figures.** Ships with separate cruise and boost engines, such as the Type 21 and Petya II, burn far more above the changeover speed than one curve allows. Between their published speeds the interpolation follows the figures. Outside them it does not.
- **Supply ships' own fuel is not counted.** They are taken to draw on the fuel they carry for others.
- **Submarines and nuclear carriers count days at sea, not fuel.** Leaf has no cruising speed in the catalogue, so it counts days too.

## Campaign

- **Island theatres have no real place.** Both keep their hand-made zones, which only the console app plays.
