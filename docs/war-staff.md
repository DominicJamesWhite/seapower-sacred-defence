# How the computer fights a war

The computer plans its war from its doctrine, an estimate of the situation, and a plan in phases. Both sides use the same estimate. The code is in `WarConcept.cs`, `CampaignStaff.cs` and `CampaignWarPlan.cs`.

Sea Power fights every battle. The rules decide only where forces go, when, and how many.

## The estimate

Before a force is sent anywhere, the staff ask what would happen to it there. They compare how fast each side would wear the other down. The **odds** are the enemy's rate of loss divided by the force's own. At odds above 1, the force wins a fight to the end. The comparison follows Wayne Hughes's salvo model in *Fleet Tactics* (1986).

- **Damage** comes from the sums that decide control of the sea, so a plan and its result are judged the same way. Missiles, guns, torpedoes, aircraft, mines and defences all count.
- **Defences wear an attack down by degrees.** Anti-air shots are spread over the missiles they meet. A few missiles may get through a strong defence, and a weak defence still thins a large attack.
- **The enemy's place** is where it was seen in the last 6 hours, as damaged as it was then. An enemy not seen may be anywhere its navy is likely to be. It counts for the share of those areas it could strike from.
- **The enemy's numbers** come from intelligence, with an error. Its air bases are known. Its carriers, submarines and minefields are known only once found. Its missiles are taken as full.
- **Its own forces** are known. A ship with no anti-ship missiles left adds none, whatever else it carries.
- **Staffs learn.** When a force comes back, they compare what it lost with what they expected. If it lost more, they rate the enemy higher from then on.

## The attacker's phases

| Phase | What the fleet does | What ends it |
|---|---|---|
| Find | Waits in port. Probes, submarines and aircraft look for the enemy | Half the enemy's surface fleet has been seen in a day, or the admiral's patience runs out |
| Weaken | Stands as far forward as it can while expecting to lose no more than 5% a day. Raids, strikes and submarines attack | The odds at the goal are good enough, and the likely loss is within its stake |
| Advance | Gathers, then sails for the goal | Most of it is in place. If the odds fall too low, it goes back to Weaken |
| Hold | Meets enemy ships that come near. Landing ships follow | The odds fall too low |
| Withdraw | Goes home to repair and rearm, once at half strength or once its stake is lost | Its ships are mended and armed |

- **Review.** The staff review the plan every 6 hours, and move on by one phase at most.
- **Goal.** The goal is the area the war plan needs, or nearby enemy ships the fleet can beat. A strike plan hunts ships up to 200 km away.
- **Stake.** The stake is the share of the attacker's remaining will to fight that it may lose before it goes home to refit.
- **Urgency.** The commander compares the days the plan still needs with the days left before its will or outside powers end the war. As those draw level, it accepts worse odds, down to half, and stakes more, up to all it has. Past the halfway point it also commits its reserve.

## Who does what

- **Carriers** stand where their strike aircraft reach the goal with fuel to spare and the enemy can hurt them least. At least half the escorts stay with them. Some are kept free to hunt submarines and raid. If fewer than 3 ships are free, they wait with the carriers, and the carrier group is the main force.
- **The reserve** guards home waters. It takes its share of the fleet's air defence, not all of it.
- **Raids** go only to ships the raiders can fight at fair odds. They never go to a port.
- **Hunting groups** go after submarines found within 150 km.
- **Submarines** keep out of the area where their own ships fight. One within 60 km of an enemy ship goes for it. A barrier lies about 80 km from port, or nearer on a small map.
- **Landing ships** sail once the main force is in place and the staff expect to control the landing area alone.
- **Damaged and empty ships** go home until they are mended and armed. Empty means under 40% of their main weapons left: anti-ship missiles, or anti-submarine weapons for a ship with none.
- **Air strikes** are sized by the target's missiles and fighters. Aircraft wait until enough are ready, and strike lesser targets meanwhile. If the target needs more than the side has, 70% of the aircraft fit that day are enough.

## The defender

The defender waits where its doctrine puts it. It sails against the first of these it has seen:

1. landing ships out of port and on their way to its shores;
2. warships within 120 km of its port, its waters or the objective, but no more than halfway to the enemy's port;
3. a blockade.

It asks for good odds before it sails. It asks for less against a landing, and for none once landing ships are off its shores. It sends half its ships if they are enough. If the odds turn bad, it calls them back.

Every 6 hours it works out its stations again. A fleet that would be beaten where it stands falls back: from the objective to home waters, and from there to port.

Two submarines go for a force of warships, and half of them for a landing. Each takes an area of its own, away from the surface ships. The rest keep their stations.

## Reacting to news

While the game runs, the commanders do not wait for their hourly orders. They act within about 2 minutes of game time when:

- they find an enemy ship or submarine, or find it again after 30 minutes;
- a ship they track has moved 8 km, or a submarine 3 km;
- one of their ships is hit.

News also brings the attacker's review forward, to as soon as 30 minutes after the last.

- **A ship in a fight stays in it.** Its new orders wait until no weapon is coming at it and its group has not fired for 3 minutes. An order to go home takes effect at once.
- **Ships hurry when it matters.** They sail at 90% of top speed to meet a threat, to reach a submarine's last known place, or to get away from enemy warships. A hunter slows down within 25 km of the submarine, so that it can hear.

## Radar and sonar

The mod decides when the computer's ships and coastal batteries use radar and active sonar. The game's own routine keeps ships dark, then switches on everything near a threat.

| State | When | What radiates |
|---|---|---|
| Silent | Usually | Nothing. The group relies on aircraft, shore radars and other ships |
| Picket | Enemy strike aircraft could reach the group and no radar aircraft is up, or an enemy radar has probably found it | One ship's air radar, never a carrier's |
| Sweep | The group knows of an enemy ship but cannot place it well enough to fire | One ship's surface radar, for 20 seconds |
| Close action | An enemy ship is placed within 40 km | Every ship's surface radar, except a carrier's |
| Defend | Hostile aircraft or missiles are within 100 km, and for 5 minutes after | Every radar |

- **A side acts only on what it knows.** It treats a group as found when it hears a hostile radar close enough to see it.
- **Active sonar** is used only near a submarine already on the plot. Ships sent to hunt stream their passive arrays.
- **Coastal batteries** stay dark and sweep their water now and then.
- **Radar stations, anti-air sites and radar aircraft** radiate all the time, in peace and war, on both sides. Looking is their work. Radar aircraft switch on once 15 km clear of their bases. Yours stay off if you switch them off.
- **Other aircraft and submarines** are left to the game.

## Air combat doctrine

The mod governs computer-commanded fighters, maritime patrol aircraft and airborne early warning in the tactical view (`AirControl.cs`), keeping them within their doctrine instead of letting Sea Power's Weapons-Free AI chase targets blindly into enemy SAM networks or charge with short-range heatseekers while BVR-armed fighters are airborne.

- **SAM engagement zones (fog-of-war honest):** Known hostile SAM sites and SAM-armed ships come strictly from the side's own plot (retaining recently dormant classified contacts for 15 minutes and observed hostile SAM launch origins as 25 nm pop-up bubbles for 10 minutes). Each SAM's effective radius is capped by radar horizon against the aircraft's altitude, so a long-range SA-5 cannot lock down low-altitude airspace. Fighters check their launch point (minus an 8 nm SARH illumination travel margin when firing semi-active missiles) and ingress path before committing, and egress away from overlapping SAM bubbles if caught inside one. Inside `InnerDefenseNm` of a friendly carrier or air base, fighters override SAM avoidance against inbound bombers, strikers and anti-ship missiles so a parked SAM ship cannot paralyze fleet defense.
- **BVR-first discipline:** Short-range-only fighters (IR heatseekers / guns) hold back from offensive fighter engagements outside `InnerDefenseNm` while BVR-armed friendlies are already airborne in sector (never counting aircraft sitting on deck), and never block fresh BVR fighters behind them from shooting. BVR-capable fighters that expend all medium/long-range missiles go Winchester and RTB when airborne BVR cover is present, rather than diving into WVR dogfights. Suicidal gun strafing runs after missiles are expended are suppressed.
- **Target priority & anti-bait:** Targets are ranked into five fog-of-war-honest tiers: (1) immediate self-defense & forward-quarter anti-ship missiles (never tail-chasing), (2) bombers & strikers, (3) AEW/MPA/EW eyes & ears (exempt from cold-aspect filters), (4) escort fighters (capped at 2 friendly fighters per escort under bomber-priority doctrines so fighter sweeps cannot bait the whole CAP), and (5) helicopters.
- **Leash & standoff shadowing:** Fighters are leashed from their defended base or carrier by doctrine, clamped by 80% of the aircraft's own combat radius, and refuse to chase cold/fleeing fighters beyond 60% of the leash. Patrol aircraft offset their search boxes outside known SAM WEZs to shadow at radar standoff range, and MPAs abort close-in visual identification inside SAM bubbles.

## The five concepts

The sources give the shape of each concept. The figures are design choices and have not been tuned in play.

| | Bastion defence | Forward Maritime Strategy | Eastern Atlantic anti-submarine | Baltic approaches | Electronic missile-boat war |
|---|---|---|---|---|---|
| **How it attacks** | Massed air strikes and submarines first. Ships follow late | Carriers strike from a distance while the fleet goes forward | Submarines and hunting groups clear the way | Night raids by boats. Commits little far from home | Night raids by whole flotillas |
| **Ships held back** | 50% | none | 20% | 30% | 20% |
| **Submarines held back** | 50% | none | 25% | 30% | none |
| **Odds to advance** | 1.5 | 1.2 | 1.3 | 1.5 | 1.2 |
| **Odds to pull back** | 0.8 | 0.7 | 0.8 | 0.9 | 0.9 |
| **Stake** | 25% | 35% | 25% | 20% | 30% |
| **Escorts for each carrier** | 5 | 6 | 4 | 4 | 4 |
| **Submarines for each carrier** | 1 | 2 | 1 | none | none |
| **Ships in a raid** | 3 | 4 | 3 | 6 | 6 |
| **Ships in a hunting group** | 3 | 2 | 4 | 2 | 2 |
| **Extra aircraft in a strike** | 50% | 20% | 20% | 20% | 20% |
| **Radar picket when aircraft threaten** | yes | no: relies on radar aircraft | yes | no | no |
| **Minutes between surface sweeps** | 20 | 30 | 30 | 15 | 10 |
| **Active sonar within** | 20 km | 10 km | 8 km | 10 km | 10 km |
| **Fighter leash (clamped by radius)** | 115 nm | 180 nm | 85 nm | 70 nm | 100 nm |
| **SAM WEZ buffer** | 10 nm | 12 nm | 15 nm | 8 nm | 8 nm |
| **Inner defense SAM override** | 30 nm | 35 nm | 30 nm | 25 nm | 30 nm |
| **Prioritize bombers over escorts** | yes | yes | yes | yes | no |
| **Chance of a landing, against 1 for other plans** | 0.5 | 1 | 1 | 0.25 | 0.25 |
| **As defender, ships** | In home waters under shore cover | At the objective, if the odds allow | In home waters, hunting submarines | In home waters | In home waters |
| **As defender, submarines** | A barrier on the enemy's way in, a quarter forward | Three-quarters off the enemy's port | A barrier on the enemy's way in, a quarter forward | At the objective | At the objective, 30% forward |

Sources for the shapes:

- **Bastion defence:** the Soviet navy planned to hold back "virtually all" its major ships and about three-quarters of its attack submarines (`tools/research/navy-roles.md`). An attacker with that concept holds back half, because it must commit more to win a local war.
- **Massed strikes:** about 100 aircraft against each carrier (`tools/research/navy-doctrines.md`).
- **Carrier groups:** about 6 escorts and 2 submarines for each US carrier (`tools/research/navy-doctrines.md`).
- **Missile boats:** Israeli boats fought in groups of 5 or 6 in 1973 (`NavyDoctrines.cs`).

## Not yet tested

No war has been played with this plan. Check these in the game:

- whether the odds and the stake let each doctrine advance at a believable time;
- whether ships rearm and mend in the game when they reach their anchorage;
- whether landing ships ever find the sea clear enough to sail;
- whether carriers keep flying aircraft from where they stand;
- whether large strikes form up and arrive together;
- whether hunting groups find and attack submarines;
- whether silent ships still defend themselves in time, and fire at ships they have placed;
- whether new orders arrive at believable moments, and fights are no longer broken off.
