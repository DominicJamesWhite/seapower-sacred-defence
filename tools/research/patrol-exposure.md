# How exposed a diesel boat is while it snorkels on transit and on patrol

The fleet planner gives a diesel boat no cost for snorkelling outside the final approach to a carrier group. Diesel boats are cheap: a Kobben costs $53m and a Foxtrot $104m, against $500m or more for a nuclear boat. As a result, some seeds buy 47 to 52 Kobbens. The war rules do punish snorkelling (`CampaignClock.SearchMasts`), so the planner buys boats that then die in ways it did not foresee.

The game already decides most of how a snorkelling boat is found:

- how far each radar sees a raised mast
- how sea clutter shortens that range
- when a boat may start to snorkel

The rules should copy the game for these, not borrow a 1944 efficiency figure. Two numbers remain for the planner to supply:

- **Search density**: airborne patrol aircraft per km² over the boat's sea. It can be derived from what the enemy navy holds and from the theatre's sea area.
- **The boat's speed on patrol**: a Kobben snorkels 0.6% of the time at 2 knots and 6.9% at 5 knots. 5 knots is the speed the war rules use on station (`Tuning.SubQuietKnots`), so the choice changes snorkelling hours by a factor of 11.

The submarine-heavy navies of 1960–85, and what limited their numbers, are covered in `tools/research/submarine-navies.md`. That file also judges how far exposure would move the planner towards them.

## Terms

| Symbol | Meaning | Where it comes from |
|---|---|---|
| f(u) | Share of time snorkelling at u knots | `Item.SnorkelShare(u)`: charge hours ÷ (battery hours + charge hours) |
| R_k | Range at which aircraft type k's radar sees a raised mast in a calm sea, km | `mast_radar_km` in the catalogue |
| c(s) | Range left in sea state s, as a share of R_k | Game: 10^(−s ÷ 40) |
| v_k | Search speed of type k, km/h | `StationKnots` × 1.852 |
| ρ_k | Airborne aircraft of type k on station per km² | See "Search density from what the enemy holds" |
| κ | Kill rate for one find | −ln(1 − `Tuning.TorpedoHitChance`) = 0.51 |

Finds over a stretch of time:

`Λ = f(u) × Σ_k 2 R_k c(s) v_k ρ_k × hours`

The boat survives with chance e^(−κΛ). This is Koopman's random-search law: finds equal the area swept over the area searched.

## What the game already decides

The decompiled game code settles these points. They need no historical efficiency factor.

### How far a radar sees a mast

- `RadarCalculator.BaseMaxDetectionRangeMeter` uses each set's peak power, gain and wavelength. Range grows with the fourth root of the target's echo, as in the radar equation.
- A raised mast echoes 0.01 m², times the number of masts up (`SensorUtils.calculateTargetReflectionValue`).
- Only radars with `CanDetectPeriscope=true` see masts at all.
- The catalogue's `mast_radar_km` holds the results:

| Aircraft | Mast radar (km) | Search speed (km/h) | Sweep 2Rv, calm sea (km² per hour) |
|---|---|---|---|
| S-3A | 17.2 | 429 | 14,700 |
| P-3C | 20.0 | 441 | 17,600 |
| Nimrod MR2 | 24.3 | 490 | 23,800 |
| Il-38 | 12.9 | 392 | 10,100 |
| Tu-142M | 12.9 | 514 | 13,300 |
| S-2E, Nimrod MR1 | 5.3 | 191, 490 | 2,000, 5,200 |

- **Detection is certain inside the range.** Each radar scan finds any mast inside its range (`RadarCalculator`, the check at line 137). There is no chance per scan and no operator.

### Sea clutter

- The game divides a mast's echo by 10^(s ÷ 10) in sea state s. The radar's range therefore falls by 10^(−s ÷ 40).
- That leaves 84% of the calm-sea range at sea state 3, 79% at sea state 4 and 71% at sea state 6.
- `SeaStateData` gives the share of rough and severe seas by place and month, from the ERA5 wave reanalysis. The rules can average c(s) over a theatre and month.

### When the game's submarines snorkel

These rules are in `Submarine.cs`, `SubmarineStates/Snorkelling.cs` and `AI.NearestThreatDistanceNM`.

- **Starting.** A computer-run boat starts to snorkel when its battery falls below 25% and `SafeToGoShallow` holds. It must also be submerged and not busy with a higher-priority task. Below 10% it snorkels whatever the danger.
- **The safety check.** `SafeToGoShallow` needs three things:
  - the boat is not attacking, classifying or identifying a target
  - no enemy is investigating it
  - every enemy unit it knows of is more than 20 nautical miles (37 km) away
- **What the boat knows.** That knowledge comes from its own sensors and from its task force's plot. A contact counts for 300 seconds after it is lost.
- **How it learns of aircraft.** A submarine's radar intercept receiver (ESM) hears a radar when the radar's frequency is in its list. It is limited by the radar horizon (`SensorSystemESM.GetRange`, `ESM.createListOfPotentialContacts`). For an aircraft at 450 m, the radar horizon is roughly 90 km.
- **When it listens.** The AI raises the ESM mast only during a periscope-depth look: 30 seconds of periscope, then 60 seconds of ESM (`GoingToPeriscopeDepth`).
- **Stopping.** Once snorkelling, the boat stays up until the battery is full. The snorkel state does not raise the ESM mast and does not watch for threats. Only higher-priority states end it, such as evading a torpedo or avoiding a collision.

So in the game, counter-detection works only at the moment the boat decides to start. An aircraft that arrives during a 1.7- to 2.3-hour charge is not heard. If the boat's mast comes inside the aircraft's radar range, it is found.

### What this means for the rules

- The rules should take the mast as found whenever a mast-seeing radar comes within R_k × c(s).
- The start check gives only a little protection:
  - It removes the aircraft already within 37 km at the start.
  - It cannot stop a charge, because the boat snorkels anyway at 10%.
  - It does not shorten total snorkelling.
  - Under random search, an aircraft that arrives later finds the boat as often as before.
  - At one aircraft per 50,000 km², about 8% of starts find an aircraft within 37 km (1 − e^(−ρ π 37²)). Those starts are only delayed, so the boat's snorkelling hours stay the same. The rules can leave the start check out of the find count.

## Detection of snorkelling boats, 1960–85

### Radar

- **APS-20** (P-2, early carrier aircraft). By 1950 it had recovered much of the snorkel detection range lost when snorkels first appeared (Cote).
- **APS-116** (S-3A, early 1970s). This was the first tactical radar built to find periscopes. It is an X-band set with 1-ft range resolution, a 2.4° beam and 2,000 pulses a second. In periscope mode it scans at 300 rpm and adds up many scans to reject wave clutter. The APS-137 that followed changed the periscope mode only slightly (Ousborne, Griffith and Yuan, 1997).
  - One reference gives detection of a periscope at 15.5 nautical miles (29 km). A 1978 specification asked for at least 20 nautical miles in severe seas. Neither says what was achieved in service.
- **Open ocean against inshore waters.** These radars "successfully detect submarine mast exposures in the open-ocean environments for which they were designed". Inshore, "an alert operator" must pick the mast out on the display among small boats and debris, and the display saturates (same source).
- **Snorkel against periscope.** A snorkel stays up for hours, not seconds, so it is easier to find than a periscope. No published figure gives a chance of detection per pass against a snorkel for any 1960–85 set: APS-115, APS-116, APS-137, Searchwater or the Il-38's Berkut.
- **Compared with the game.** The game's 17 km for the S-3A and 20 km for the P-3C are below the published periscope figures. Certain detection inside range is therefore not generous in the open ocean. It is generous inshore, where the game has no operator overload.

### Radar discipline

- **Radar flooding.** Carrier anti-submarine groups kept dense radar coverage over an area. This "radar flooding" was used against diesel boats, because their warning receivers would make them dive and so hold them down (Cote).
  - The point was to stop boats charging, not to see masts.
  - Land-based P-3s did the sonobuoy work against nuclear boats as well as carriers did, so the carrier groups lost their role once diesel boats mattered less.
- **Intermittent radar use.** No published figure was found for how often a P-3, Nimrod or Il-38 kept its radar on. The mod starts ships with radars off and shore sites with radars on (`BattleMission.cs`). How it sets aircraft radars needs checking.

### Diesel boats' warning receivers

- A submarine's receiver heard the APS-20 at least 1.5 times as far as the radar could see the snorkel. That gave the boat time to lower the mast (Cote).
- Radar contacts were "often" made on snorkels, but the boat dived onto its battery and was lost unless a ship arrived to hold it with active sonar. Dipping-sonar helicopters were valued because they could keep contact until ships came (Cote).
- No 1960–85 figure was found for intercept range or the time to dive. Real boats kept a receiver watch while snorkelling. The game's boats do not.

### Sound

- **Snorkelling noise was the main giveaway.** Diesel boats "became vulnerable to LOFAR only when they snorkeled" (Cote). LOFAR is low-frequency analysis of a target's engine tones.
- **Jezebel buoys.** These were the first LOFAR sonobuoys, in service from 1956. They "consistently" made detections at "tens or even occasionally hundreds of miles". The 1950s CODAR method of fixing position lacked that range, so an aircraft often could not fix a snorkeller before it went back on battery. DIFAR buoys, which give a bearing, solved the fix later (Cote).
- **Submarines listening.** In late-1940s exercises, submarines heard snorkellers at 10–15 miles by direct path. In 1952 the barrier submarine K-1 heard one at 30 miles. Convergence zones repeat every 25–30 miles (Cote).
- **SOSUS.** These seabed listening lines cued patrol aircraft. Crews trained against diesel trawlers, whose sound is like a snorkelling boat's (Cote).
- **The game.** It has no SOSUS. Its aircraft hear by sonobuoy at `sonobuoy_km`, scaled by the target's noise: a snorkelling Kobben is 151 dB, against 128 dB on battery. The planner's `SubHazard` already counts this for the approach.

### Cuba, October 1962: four Foxtrots

- **Transit.** The boats left Kola on 1 October. They crossed the Norwegian, Faroes–Iceland and Newfoundland–Azores barriers undetected and reached the Sargasso Sea in the week of 20 October (Soviet Northern Fleet report). The US barrier of 10 submarines off Argentia "missed them" (Cote).
- **US forces.** The US used more than 200 surface ships, up to 200 shore-based patrol aircraft, four carrier groups of 50 to 60 aircraft each, and SOSUS (Soviet report).
- **B-130.** A P5M flying boat saw its snorkel south of Bermuda on 24 October. All three of its diesels had failed. It was held from 27 October and surfaced on 30 October, low on oxygen and battery.
- **B-36.** The SOSUS station on Turks Island heard it on 26 October. A patrol aircraft tracked it for 11 hours. After about 35 hours of tracking, USS Cecil brought it up on 31 October with a flat battery.
- **B-59.** First found on 25 October. Held by the Randolph group and destroyers, it surfaced on 27 October with its battery low.
- **B-4.** Aircraft found it, but its battery was full, so it got away and never surfaced.
- **Lessons.** All four crossed three barriers unseen. In a small area with a vast force, all four were found within 4 to 7 days of arriving. The three with low batteries were held until they came up. No weapons were used.
- Sources: National Security Archive chronology and Soviet report.

### Other records, 1965–82

- **Indian Ocean, 1971.** Hangor survived a week of air and surface search after sinking Khukri. Ghazi was lost off Visakhapatnam, of a disputed cause (`submarine-attack.md`).
- **Falklands, 1982.** British forces never found San Luis, which attacked on 1 and 10 May and was back in port on 17 May. Santa Fe was caught on the surface off South Georgia after storms stopped it snorkelling.
- **Per-day loss rates.** No 1960–85 record gives diesel boats found or lost per day at sea. The only rates come from 1944–45. That year the average U-boat at sea survived about 3 months, about 1.1% lost a day, and aircraft took part in about 0.4% a day (OEG Report 51). Those boats faced weaker radars but had weaker batteries. Use the figure as a loose check only.

### Why 1944 efficiency figures are not used

Wartime records put radar search against snorkels at 0.5% to 6% of its nominal sweep (OEG Report 51, chapter 14). That figure mixes three things:

- weak 1944 radars
- crews' warning receivers and dive drill
- operator fatigue

The first is now set by each set's own figures in the game. The game does not model the second while a boat snorkels, nor the third. Using the 1944 factor would make the planner expect losses the game does not produce.

## Candidate 1: radar search, as the game does it

### Model

`Λ_radar = f(u) × Σ_k 2 R_k c̄ v_k ρ_k × hours`

- c̄ is c(s) averaged over the theatre's sea states for the month, from `SeaStateData`.
- f(u), R_k, c(s) and v_k all come from the game. ρ_k comes from candidate 4.

### Results

This section shows a calm sea. At sea state 3 to 4 every sweep shrinks by 16% to 21%. The densities are illustrations and a **design choice**:

- a barrier of 1,000 km held by 4 aircraft at once
- an area holding one aircraft on station per 50,000 km²

| Case | Kobben 2 kn | Kobben 4 kn | Kobben 8 kn | Foxtrot 2 kn | Foxtrot 4 kn | Foxtrot 8 kn |
|---|---|---|---|---|---|---|
| Crossing a P-3C barrier | 0.94 | 0.83 | 0.61 | 0.90 | 0.75 | 0.52 |
| Crossing an Il-38 barrier | 0.97 | 0.90 | 0.75 | 0.94 | 0.85 | 0.69 |
| 1,000 km transit under P-3Cs | 0.74 | 0.39 | 0.08 | 0.60 | 0.24 | 0.04 |
| 20-day patrol under P-3Cs | 0.58 | 0.04 | 0.00 | 0.41 | 0.01 | 0.00 |
| 20-day patrol under Il-38s | 0.73 | 0.15 | 0.00 | 0.60 | 0.05 | 0.00 |

At 5 knots, the war rules' speed on station, a 20-day P-3C patrol leaves 0.003 for a Kobben and 0.0002 for a Foxtrot.

How these compare with the records:

- **Sparse coverage.** The Foxtrots in 1962 crossed three barriers unseen. A barrier gives 0.5 to 0.9 here, which is consistent.
- **Dense coverage.** The 1962 boats were all found within days of entering a small, crowded area. That fits the steep fall in the 20-day rows.
- No 1960–85 record checks the middle densities.

### Weak spots and fixes

- **Inshore, an operator would miss masts the game finds.** Small boats and debris saturate the display (Ousborne, 1997). Fix: none for the planner, because it must foresee the game. If the war rules should be more realistic inshore, scale R_k by the theatre's shipping density from `TrafficData`. That would need an unsourced slope, a **design choice**.
- **Real boats dived when they heard a radar. The game's boats do not while snorkelling.** Fix: keep the planner matched to the game. If the mod later makes boats keep a receiver watch while snorkelling, multiply Λ by the chance the boat hears the radar first and dives. Work that chance from ESM range against R_k, with the 1.5 ratio from Cote. Most of the radar term would then turn into hold-down (candidate 3).
- **A narrow strait is shorter than the boat's battery.** A boat charges first and crosses on battery. Fix: count snorkelling over a short dense stretch with `FleetReach.SnorkelHours` from a full battery, not f(u) × hours.

## Candidate 2: hearing a boat while it snorkels

### Model

`Λ_sound = f(u) × Σ_k 2 H_k v_k ρ_k × hours`

- H_k = `PathKm(SpreadKm(SonobuoyKm, SnorkelDb + FlowDbPerKnot × u), deep)` is the planner's existing hearing function, fed the game's snorkel noise.
- A snorkelling Kobben at 4 knots makes 157 dB. With an S-3A's 10 km buoy, H is about 44 km in deep water and 18 km in shallow water. Both are larger than the S-3A's 17 km mast radar range.

### Figures

- The sound side is the game's: `sonobuoy_km`, `snorkel_db`, `flow_db_per_knot`, and the planner's direct-path and convergence-zone reach.
- Jezebel-era buoys heard at tens of miles (Cote). The planner's levelling-off at the convergence zone, about 55 km, is cautious against that.

### Weak spots and fixes

- **Buoys run out before fuel does.** Searching at aircraft speed, 2 × H × v overstates how fast buoys cover sea. Fix: limit the buoy term by buoys carried per sortie × each buoy's area ÷ buoy life. That is geometry, not a cap. The buoy load per aircraft is not in the catalogue, so it would need adding from the game files.
- **SOSUS cueing is missing.** In real practice, listening lines sent aircraft to the right sea. Fix: treat a listening line as a fixed site. Inside its coverage, multiply ρ by the ratio of the sea area the line covers to the area an aircraft must search after a cue. Leave it out until fixed sites model SOSUS.
- **Radar and sound may find the same boat.** Fix: add the two Λ. For random, independent searches this is exact.

## Candidate 3: hold-down by dense radar cover

### Model

A boat that knows of an aircraft within 37 km does not start to snorkel (`SafeToGoShallow`). Under dense cover, it waits until its battery is at 10%, then snorkels anyway. The share of time some radar aircraft lies within 37 km is:

`h = 1 − e^(−Σ_k ρ_k π 37²)`

- Hold-down does not add finds. It lowers the battery state the boat meets a target with.
- For the approach model (`FleetReach.SnorkelHours`), lower the starting charge range from 25%–100% towards 10%–25%, weighted by h.

### What it gives

- At one aircraft per 50,000 km², h is about 8%, so the effect is small.
- Inside a carrier group's 140 km zone with 2.5 S-3As airborne, h is about 16%.
- Radar flooding by a 1960s anti-submarine carrier group, with many more aircraft, would push h near 1. This matches the role Cote describes.

### Weak spots and fixes

- **A boat only knows an aircraft is there when it listens.** Fix: none needed. A boat looks before it starts, so the start check sees what is within the radio horizon at that moment.

## Candidate 4: search density from what the enemy holds

### Model

`ρ_k = N_k × s_k ÷ A_k`

- **N_k**: aircraft of type k that the enemy holds and that can see a mast and carry an anti-submarine weapon.
- **s_k**: the share of each aircraft's time spent on station. The planner already counts this as the inverse of `AircraftPerStation(i, km)`, which uses the game's radius, cruise and loiter speeds, `Tuning.TurnaroundMinutes` and `Tuning.AircraftAvailability`.
- **A_k**: the sea area of the theatre within type k's radius of the enemy's air bases. The war rules' patrols search the areas nearest the objective first (`Campaign.SearchArea`). The planner can weight areas the same way.

### Figures

- P-3C: 9 aircraft per squadron, 845 nautical miles radius with 3 hours on station, and 12–17 hours endurance (FAS).
- Force against submarines: about 400 aircraft against 4 Foxtrots in a small area in 1962 (Soviet report). 300 Coastal Command aircraft against 240 U-boats in March 1943 (Cote).
- No 1960–85 order of battle for patrol aircraft was confirmed.

### Weak spots and fixes

- **A starting navy does not know the enemy's later fleet.** Fix: plan against the documented reference groups plus a reference land-based force of the enemy nation. Monthly buying uses `Enemy(side).Afloat`, as `EnemyDefence` already does.
- **Pre-war snorkelling is not deadly.** Most wars start within hours or days. Finds before the war only let the enemy follow the boat, as in 1962. Fix: count kills only for snorkel hours after the war starts. Count pre-war finds as the share of boats being followed when the war starts, with a higher kill rate in the first hours.

## Candidate 5: the carrier group's own aircraft

A group's aircraft search only round the group, so they threaten a waiting boat only while the group is near.

- **One pass.** The boat spends `T_pass = 2 × (Z − r) ÷ closing speed` hours in the group's zone before its approach starts. Here Z is 140 km and r is the boat's firing range. This adds to the approach model.
- **Group holding an area.** If the group stays in a box for D days with the boat inside it, T = 24 D.

US group: 10 S-3As, a quarter airborne, at 18 knots. The boat fires from 37 km. Calm sea.

| Case | Kobben 2 kn | Kobben 4 kn | Kobben 8 kn | Foxtrot 2 kn | Foxtrot 4 kn | Foxtrot 8 kn |
|---|---|---|---|---|---|---|
| One pass, about 5 hours | 0.99 | 0.94 | 0.76 | 0.98 | 0.91 | 0.70 |
| Group holds 5 days | 0.80 | 0.24 | 0.00 | 0.68 | 0.11 | 0.00 |

The naive attempt was the "group holds" case stretched to 20 days. A group does not stay over one boat for 20 days.

Weak spot: how long a group holds an area is not known. Fix: use one pass for a starting navy, and the observed dwell of enemy groups in monthly buying.

## Recommendation

### From the game, with no design choice

- **Snorkel share**: f(u) from `Item.SnorkelShare`.
- **Mast radar range**: R_k from `mast_radar_km`, cut by sea state as 10^(−s ÷ 40), with sea states from `SeaStateData`.
- **Search speeds and time on station**: from `StationKnots` and `AircraftPerStation`.
- **Hearing a snorkeller**: from `SnorkelDb`, `sonobuoy_km` and the planner's existing hearing function.
- **Certain detection**: a mast inside radar range is found. The boat's ESM gives no protection once it is snorkelling.
- **Hold-down**: from the 37 km start check.

### Design choices

1. **Speed on station.** Hold diesel boats on station at the speed with the least snorkelling, 2 knots, in both the planner and the war rules. The war rules' 5 knots makes a Kobben snorkel 11 times as long. Snorkel boats of 1944 crept at 2 to 3 knots on battery (OEG Report 51), and Soviet diesels snorkelled at 8 knots only for long transits (Cote).
2. **Share of aircraft airborne**: `Tuning.AswAirborneShare` = 0.25, as now.
3. **Patrolled area**: the theatre's sea areas within each type's radius of the enemy's bases, weighted towards the objective as the war rules search them.
4. **Kill chance per find**: `Tuning.TorpedoHitChance`, as now.
5. **Transit speed**: the boat picks the speed with the best `survival × share of the war left when it arrives`. This is a choice by the boat, not a threshold.

### The rule

`survival = exp(−κ × [f(u) × Σ_k (2 R_k c̄ + 2 H_k) v_k ρ_k × wartime hours + group pass term])`

For a short dense stretch, replace f(u) × hours with `SnorkelHours` from a full battery.

### Changes to the war rules

`SearchMasts` gives a fixed chance to any boat inside a circle round a patrol's point. Change it to the same rate form. Each step, each patrol finds a snorkelling boat in its area with chance:

`1 − e^(−f × 2 R c(s) v × step hours ÷ area searched)`

The planner then foresees the war exactly.

### Checks

- A nuclear boat loses nothing from this rule.
- A navy whose enemy has no aircraft that can see a mast sees no change. Examples are the Kiev group, with Ka-25s at 8.8 km, and a navy of S-2Es at 5.3 km.
- A Foxtrot crossing a single patrol-aircraft barrier on battery mostly survives, as all four did in 1962.

## Gaps

- No published chance of detection against a snorkel for any 1960–85 radar. The only figures found are a 15.5 nautical mile periscope range for the APS-116, and a 1978 specification of 20 nautical miles in severe seas.
- No figures on how often patrol aircraft kept their radars on.
- No 1960–85 intercept ranges for diesel boats' receivers.
- No 1960–85 count of diesel boats found or lost per day at sea.
- How the mod sets aircraft radars at the start of a battle was not checked.

## Sources

| Source | Used for | Confidence |
|---|---|---|
| Decompiled game: `RadarCalculator.cs`, `SensorUtils.cs`, `SensorSystemESM.cs`, `ESM.cs`, `Submarine.cs`, `SubmarineStates/Snorkelling.cs`, `SubmarineStates/GoingToPeriscopeDepth.cs`, `AI.cs` | Mast echo, clutter, radar range, ESM range and horizon, snorkel start and stop rules | High |
| Cote, O. R., *The Third Battle: Innovation in the U.S. Navy's Silent Cold War Struggle with Soviet Submarines*, Newport Paper 16, 2003: https://man.fas.org/dod-101/sys/ship/docs/cold-war-asw.htm | APS-20 snorkel range, ESM at 1.5 times radar range, radar flooding, LOFAR only when snorkelling, Jezebel ranges, exercise ranges, SOSUS training, Argentia barrier | High |
| Ousborne, J. J., Griffith, D. and Yuan, R. W., "A Periscope Detection Radar", *Johns Hopkins APL Technical Digest* 18(1), 1997: https://secwww.jhuapl.edu/techdigest/Content/techdigest/pdf/V18-N01/18-01-Ousbourn.pdf | APS-116 and APS-137 design, scan integration, open-ocean success, inshore saturation | High |
| Smith, J. M. and Logan, R. H., "AN/APS-116 Periscope Detecting Radar", *IEEE Transactions on Aerospace and Electronic Systems* AES-16(1), 66–73, 1980 | Primary APS-116 paper, not read | Not read |
| APS-116 entries: https://www.radartutorial.eu/19.kartei/11.ancient3/karte050.en.html and MIL-R-81648: https://standards.globalspec.com/std/470997/mil-r-81648 | 15.5 nautical mile periscope range; 20 nautical mile specification | Low to medium |
| USSR Northern Fleet, report on submarines B-4, B-36, B-59 and B-130, about December 1962, translated by S. Savranskaya, National Security Archive: https://nsarchive2.gwu.edu/NSAEBB/NSAEBB399/docs/Report%20of%20the%20submarine%20mission.pdf | Barriers crossed, US forces, how each boat was found | High |
| National Security Archive, chronology of submarine contacts, 1962: https://nsarchive2.gwu.edu/NSAEBB/NSAEBB75/subchron.htm | Dates, sensors and hours of contact for each boat | High |
| Sternhell, C. M. and Thorndike, A. M., *Antisubmarine Warfare in World War II*, OEG Report 51, 1946, chapters 7 and 14: https://ibiblio.org/hyperwar/USN/rep/ASW-51/ASW-7.html, https://ibiblio.org/hyperwar/USN/rep/ASW-51/ASW-14.html | 1944–45 losses per day, crawl speeds, wartime radar efficiency (background only) | High |
| FAS, P-3 Orion: https://man.fas.org/dod-101/sys/ac/p-3.htm | Squadron size, radius and endurance | Medium |
| ARA San Luis and ARA Santa Fe, Wikipedia: https://en.wikipedia.org/wiki/ARA_San_Luis_(S-32), https://en.wikipedia.org/wiki/ARA_Santa_Fe_(S-21) | Falklands cases | Medium |
| Foxtrot-class submarine, Wikipedia: https://en.wikipedia.org/wiki/Foxtrot-class_submarine | 380 nautical miles at 2 knots, a check on the game's battery formula | Medium |
| Koopman, B. O., *Search and Screening*, OEG Report 56, 1946 | Random-search law | High for the formula |
| Washburn, A., "On patrolling a channel", *Naval Research Logistics Quarterly* 29(4), 1982: https://ideas.repec.org/a/wly/navlog/v29y1982i4p609-615.html | A simple barrier formula is as good as a detailed one | Medium |
