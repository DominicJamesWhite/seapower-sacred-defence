# Role-based fleet planner

The computer's navy should be bought for the roles its planned war needs. Each role is sized by what it must do in that war. Price decides only between classes that can do the same job.

The planned war is the one the nation prepared for, not the war on this map. A navy built for anti-submarine war in the North Atlantic can find itself fighting a land-based air force, as Britain did in 1982. The map tests the navy against a war it may not have planned for.

The code is in `NavyDoctrines.cs`, `FleetNeeds.cs` and `FleetPlanner.cs`. The research behind it is in `tools/research/navy-roles.md`. The baseline needs are in `docs/computer-navies.md`.

## How the planner works

1. **The doctrine names a planned war.** It gives the roles in order of priority, the opponent the navy planned against, and the geography it planned for (see "The planned war").
2. **Each role has a size.** The size comes from the role's own rule, applied to the planned opponent and the planned geography (see "Roles").
3. **Each class counts towards a role by how well it does that job.** The measure comes from the class's own data: sonar range, missile range and rounds, endurance and so on. A class that cannot do the job counts for nothing in that role.
4. **Each unit fills one role at a time.** When the planner weighs a purchase, it puts each unit in the role where that unit adds most. A frigate cannot escort a convoy and hold a barrier at once.
5. **Worth is the sum over roles of the role's weight × the curve of how far the role is filled.** The curve is the one the planner uses now: 1 − e^(−2 × share filled). It rises steeply while a role is nearly empty and flattens near its size.
6. **The planner buys the purchase that adds most worth for what it takes:** money, running costs and crews, each as a share of what is left.
7. **It stops when nothing it can afford adds worth,** or when saving for a dearer purchase adds more (see "Weak spots"). A starting navy spends at least 80% of its money before it may save.

Money sets how far down the list of roles a navy gets, not the shape of its fleet. A small navy with a bastion doctrine fills its barrier first and may never reach anti-carrier strike. A rich one fills both.

## The planned war

Each doctrine holds a record of the war it planned for. None of it comes from the map.

| Part | What it holds | Example: Baltic approaches (West Germany and Denmark, 1982) |
|---|---|---|
| Roles by priority | Role numbers from the table in "Roles", first is most important | Missile boats; coastal submarines; defensive mining; land-based strike; mine countermeasures |
| Planned opponent | A reference force built from catalogue classes, with the counts the sources give | A Warsaw Pact landing force: landing ships, their escorts and missile boats |
| Planned geography | The widths, distances and areas the roles are sized on, from real places | The Fehmarn Belt and the Sound for barriers; the Danish and German Baltic coast for coastal roles |
| Suppliers | Who could equip it in reality | West Germany, Norway, USA, France |
| Source strength | Whether the doctrine rests on primary or secondary sources | Primary |

**Planned opponents.** Each is a short list of catalogue classes with counts. A starting navy judges its strikers' chance to reach their firing point against it, met as one group, and its submarines listen for its loudest ship, or its loudest submarine creeping. Examples:
- a US carrier group, as now (CBO 1977);
- a Kiev group, as now (1985);
- a Soviet submarine force on the sea lanes (the CIA's 1978 model: 21 torpedo submarines, a third at sea);
- a Warsaw Pact landing force;
- a neighbour's missile-boat flotilla.

Several doctrines share one opponent.

**The planned opponent's navy is built by the planner.** Each planned opponent names its own doctrine and suppliers. A US carrier group plans the Forward Maritime Strategy with US classes. An Arab missile-boat flotilla plans the electronic missile-boat war with Soviet classes. The planner builds that enemy as a starting navy with the same money, running money and crews as the navy that plans against it. A richer navy faces a richer enemy, and a richer enemy is a broader one.
- The enemy plans against its own opponent's fixed list of classes, multiplied by its money over that list's price, so the chain stops after one step.
- Budgets are rounded to steps 1.25 times apart, so monthly buying reuses an enemy already built.
- The enemy's mines are left out.
- If the enemy's suppliers can buy nothing, the fixed list is used.

**Scaling.** The planned war grows with the enemy, not with the map.
- The war's scale is the number of groups of 6 surface ships the built enemy fields, over the number in the fixed list. A navy with no built enemy uses its money over the fixed list's price.
- Carrier stations, convoys, troops and groups at home are each multiplied by that scale. Each group meets the enemy's missiles over the scale, so air defence follows the enemy's whole missile load.
- The strike roles follow the enemy's ships.
- Coastal roles do not grow: missile boats, coastal submarines, mines, shore batteries and the submarine barrier are sized by this map's crossings and coast. A strait is as wide for a small navy as for a large one. A rich navy covers its coast early and spends the rest on the open-sea roles.

**What the planned enemy brings.** Three figures come from the built enemy:
- **its share of submarines,** by number: barriers, escorts and maritime patrol hunt by it;
- **its anti-ship missile load,** as expected hits: each round's game kill chance times its warhead power. Air cover is sized by this load over the raid the documented groups were built to meet, 100 Tu-16K missile bombers;
- **the hours it takes to cross the patrolled sea** at its cruising speed: the time a patrol has to find it.

**Planned geography.** Real widths and distances, sourced once each. Examples are the Greenland–Iceland–UK gap, the Bear Island–North Cape line, Japan's three straits, the Danish straits, and the Gulf of Finland.

## Roles

The 24 roles come from the research. Ballistic-missile submarines are not in the catalogue, so the deterrent role itself is left out. Self-defence against missiles is not a role: it is part of every ship's chance to survive, and counts in each role that ship fills.

Each role's size and measure reuses the planner's existing machinery where it can. Roles 2, 6, 13 and 19 have no size yet. A doctrine that lists them gets nothing from them until their rules are derived.

| # | Role | Size of the role | A class counts by | Source |
|---|---|---|---|---|
| 2 | Deterrent protection | The planned opponent's attack submarines that could enter the bastion | Its anti-submarine search rate over the bastion area, from the existing submarine-search sums | CIA 1983: three-quarters of Soviet attack submarines held back; to derive |
| 3 | Anti-carrier strike | Hits that must land: 1.8 per warship in the planned opponent, in P-15 hits. Shared with role 17 | Expected hits: each round's game kill chance × warhead power over a P-15's, torpedoes at the torpedo hit chance, × its chance to reach the firing point. A submarine also counts for the share of targets it can close: its speed over theirs, by the limiting lines of approach | 1.8 hits per ship, Schulte 1994; 100 aircraft and 2 missile submarines per carrier as a check |
| 4 | Long-range targeting | Scouts per strike aircraft and per targeting gap of units in a strike role | Scout score × chance to survive. Weighs as much as the strike roles it serves | scouting.md |
| 5 | Submarine barrier | The planned barrier's width | Twice its hearing range × time on station × share of a patrol it survives × quality. Quality scores anti-ship and anti-submarine work by the planned enemy's mix of ships and submarines | Spacing at twice sonar range; Japan's 2 boats per strait as a check |
| 6 | Sea-lane attack | Ships the plan aims to sink on the planned lanes in 120 days | Expected sinkings per boat: share on station, hit chance and losses per patrol | CIA 1978 model: 21 boats, about 100 ships in 120 days |
| 7 | Convoy and sea-lane escort | Planned shipping ÷ 50 ships per convoy × 14 escorts | Anti-submarine score for the planned enemy's share of submarines, escort cover for the rest | CBO 1977 |
| 8 | Carrier air | Carrier stations × the planned air wing, in aircraft | The air wing it carries | 4 carriers against a defended base [S2]; other station counts assumed |
| 9 | Area air defence | A documented group's protection for each planned carrier group and convoy, and one group at home, times the enemy's missile load over the documented raid | Escort cover | group-air-defence.md |
| 10 | Airborne early warning | A station over each planned group, and one at home | Air radar range against an E-2C's, on the station rule | Falklands lessons report |
| 11 | Fighter cover | A station over each planned group, and one at home, times the enemy's missile load over the documented raid | Anti-air score against an F-4E's, on the station rule | group-air-defence.md |
| 13 | Surface action and gunfire support | Troops to support ashore, or the planned opponent's surface groups | Gun and land-attack figures | Weak; to derive |
| 14 | Coastal missile-boat strike | The narrowest crossing around the navy's own port, in km | Twice its anti-ship missiles' range × chance to reach the firing point × time on station in home waters | 1973 record for self-defence |
| 15 | Shore-based anti-ship missiles | 1.45 batteries per 100 km of the planned coast, shared with coastal guns when a doctrine holds both | Anti-surface score against a Rubezh battery's | coastal-defence.md |
| 16 | Coastal submarine denial | The width of the planned home approaches | The barrier measure, with a 100 km trip from a home port | submarine-navies.md |
| 17 | Land-based maritime strike | Shared with role 3 | As role 3 | navy-doctrines.md |
| 18 | Maritime patrol | Twice the planned sea area, so the curve of the fill is Koopman's chance of finding the enemy: 1 − e^(−search effort ÷ area) | The area it searches while the enemy crosses: a lane twice its radar's reach wide at its search speed, on the station rule. Its surface radar's reach against ships; against submarines, its reach against a mast, for the share of time they raise one | Koopman, Search and Screening, 1946 |
| 19 | Offensive mining | Mines to close the planned opponent's port approaches | Mine load × trips | mines.md; to derive |
| 20 | Defensive mining | Mines to close the planned home approaches, as now | Mine load × trips, as now | coastal-defence.md |
| 21 | Mine countermeasures | 2 in peace, and enough to clear the planned opponent's mines in 15 days | One per sweeper, as now | Wonsan 1950 |
| 22 | Amphibious lift | The planned landing's troops | Troops carried | about 55 ships per 50,000 troops |
| 23 | Underway replenishment | Supply for the groups the plan sends beyond their own endurance | One per supply ship, valued by the share of time the groups would spend going home to refill. Weighs as much as the roles its ships fill | navy-doctrines.md |
| 24 | Air defence of bases and sites | National sites, as now | An SA-6 battery's defence per site: the game's air-defence score for each launcher, times the launchers | coastal-defence.md |
| 25 | Coastal guns | As shore missiles, in batteries of 4 guns | A quarter of a battery for each gun | coastal-defence.md, shore-installations.md |

**Weights.** The role at priority k gets weight 1 ÷ k. This is a plain starting value, to be tuned later. With it, the first role is worth twice the second when both are equally empty.

**The strike roles share one requirement.** Anti-carrier strike and land-based strike both aim to sink the same planned enemy. Their hits fill one requirement, the roles in order of weight. Each role is worth its weight times the rise in the curve its hits make, after the hits of the roles before it. The enemy is sunk once, not once per role.

Every role with a size has some weight, not only the roles the doctrine lists. A navy with money left after its own roles broadens its fleet. Roles the doctrine does not list follow on after its last role, in this general order:
1. area air defence
2. fighter cover
3. maritime patrol
4. convoy escort
5. mine countermeasures
6. coastal submarines
7. missile boats
8. shore missiles
9. land-based strike
10. early warning
11. base air defence
12. targeting
13. replenishment
14. defensive mining
15. submarine barrier
16. coastal guns
17. anti-carrier strike
18. carrier air
19. amphibious lift

The first unlisted role gets half the weight of the doctrine's last role, and each after it half the one before. Together they weigh less than the doctrine's last role. A doctrine with 5 roles gives its first unlisted role 1 ÷ 10, its second 1 ÷ 20.

**Amphibious lift past the planned landing counts for nothing.** Lift fills its role up to the role's size and no further.

**Needs a navy's own units create** weigh as much as the most important role those units fill. A unit bought for a lesser role raises the need without lowering what meeting it is worth. A carrier bought for carrier air brings needs at carrier air's weight. Missile boats bought for the first role bring their air cover at the first role's weight. The wing places of a carrier share the carriers' weight, by their shares of the wing. A need counts only if the fleet had it before the purchase being weighed, so a purchase gains nothing from meeting a need it creates itself. The needs are:
- 6 escorts per carrier, and 2 submarines;
- the air wing for each deck;
- for each surface group of about 6 warships or missile boats beyond the carriers' escorts, a documented group's protection from its own ships and one fighter station overhead, times the planned enemy's missile load over the documented raid. Only aircraft with air-to-air missiles count as fighters. A carrier group's fighters come from its wing;
- for an attacker that plans to land on this map, the ships to lift its troops, at weight 1. Lift past that need counts for nothing.

Scouting and supply are roles, not needs, so they are not counted twice. Targeting weighs as much as the strike roles its scouts serve, and replenishment as much as the roles of the ships it supplies, where those weigh more than the doctrine gives them. An aircraft that fills the maritime patrol role does not also scout for strikers: it does whichever adds more.

Scouting for long-range missiles is sized by the fleet's widest targeting gap, not by each launcher: one scout that finds a target serves every launcher aimed at it.

**Readiness.** A role is filled only by units ready to do it:
- **Refits:** a fifth of the navy is in refit in steady peace. A starting navy has none in refit.
- **Patrols:** submarines and boats count for their share of time on station, as now.
- **Rotation:** where a source gives a ready share, it applies. Japan kept 1 escort flotilla in 4 ready. Britain and France needed 4 ballistic-missile submarines to keep 1 on patrol.

## Doctrines

One list serves both sides. A doctrine is the war a nation planned for, whichever side of this map's war it ends up on. The game has 5 doctrines, one for each size and kind of navy. All 5 rest on strong sources.

| Doctrine | Based on | Kind of navy | Planned opponent |
|---|---|---|---|
| Bastion defence | USSR, 1982 | Superpower submarines and anti-carrier strike | A US carrier group |
| Forward Maritime Strategy | USA, 1981–86 | Superpower carriers and landings | A Kiev group |
| Eastern Atlantic anti-submarine | UK, 1981 | Mid-sized escorts and patrol aircraft | A Soviet submarine force |
| Baltic approaches | West Germany and Denmark, 1982 | Coastal boats, submarines and mines | A Warsaw Pact landing force |
| Electronic missile-boat war | Israel, 1973 | Small missile-boat navy | Arab missile boats |

The research lists 28 doctrines (`tools/research/navy-roles.md`, "Proposed doctrine list"). The other 23 are not in the game.

**Choosing.** The setup screen's dropdown offers Random and the 5 doctrines, with the navy each is based on.
- **A chosen doctrine always holds.** Roles the navy's suppliers cannot fill stay empty. That gap is part of the war.
- **Random draws each doctrine by how well the navy's suppliers can fill its roles.** A doctrine's chance is the weighted share of its sized roles that some class can fill. A doctrine whose first sized role no supplier can fill is never drawn.

**The computer attacker's war plan.** Where the map allows a landing, its chance is set by the doctrine's concept of operations, against 1 for a blockade or a strike. It is 1 for Forward Maritime Strategy and Eastern Atlantic anti-submarine, 0.5 for Bastion defence, and 0.25 for the two coastal doctrines. An attacker that plans to land gets a landing group if its own fleet lacks one.

**The computer's defender in war.** It draws its doctrine from the same list. Its stations and the odds it sails at follow the doctrine's concept (docs/war-staff.md).

## Monthly buying

Monthly buying uses the same doctrine, roles and sizes.
- It sees the human's real navy with the computer's usual intelligence error.
- It raises role sizes as the reactions do now. The human's anti-ship weapons raise area air defence and fighter cover. The human's submarines raise anti-submarine roles. Mines on its route raise mine countermeasures.
- It moves only part of the way towards those raised sizes each month.

A starting navy never sees the human's navy, because it is built before the human commissions.

## What stays from the earlier planner

- The battery, snorkel and mast-radar model, and the patrol survival measure.
- Refits in time on station, and diesel boats creeping at 2 knots.
- The strike-reach, scout-reach and station-rule machinery.
- The curve, the rate per share of what is left, saving for a dearer purchase, and the class taste.

## Decisions

1. **The planned opponent is scaled to the navy's budget** (see "Scaling").
2. **The game has 5 doctrines**, one for each size and kind of navy, all with strong sources.
3. **The IISS Military Balance is not used.**

## Weak spots and fixes

- **A torpedo boat's reach ignores the enemy's guns.** Against a weakly defended enemy, each cheap torpedo boat gives the most expected hits for its cost, so a navy can buy hundreds. Fix: measure a torpedo boat's reach by the run it must make inside the enemy's gun range, from the game's torpedo speeds, as the reach model does for bombers that fly over their target.
- **Two air-defence crews rest on weak sources.** The SA-10 site's 60 comes from course notes on a battalion's staff. Skyguard's 4 is the radar's crew only. Fix: find an S-300PT battalion manning table and the Aspide launcher's crew.
- **Saving for a carrier group can still stop monthly buying early.** The 80% rule covers only the starting navy. Fix: let a navy buy the carrier first and its group over later steps, with the group's needs counted from the carrier.

- **Several sizes are still to derive:** deterrent protection, sea-lane attack, surface action and offensive mining. Fix: derive each from the sources listed before coding it.
- **Planned geography has no barrier count.** The Greenland–Iceland–UK gap, Bear Island–North Cape and the Danish straits have none. Fix: use the sourced spacing rule on each real width.
- **Missile-boat numbers have no direct source.** A boat covers twice its missiles' range of the approaches, so 6 boats close an 80 km crossing. Real coastal navies kept more. Fix: compare the line rule with the orders of battle in `coastal-defence.md`, and add depth to the line if real navies kept several boats for each stretch.
- **One unit fills one role at a time, but real ships switch roles between patrols.** Fix: later, let a unit's role change month to month in monthly buying, so that a unit is never counted in two roles in the same month.

## Still to build

1. Derive and add roles 2, 6, 13 and 19.
2. Probe starting navies for each doctrine against the orders of battle in the research.
