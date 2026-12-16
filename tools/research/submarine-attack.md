# How a submarine finds, reaches and attacks a defended group

A submarine can fire only at a target it has found and located. Its own sensors find a carrier group at about 20 to 55 km, so a 120 km missile helps only when scouts supply the target. Today the planner sets a submarine's firing range to its longest weapon range (`FleetReach.SubHazard`). An Israeli Gal with sub-launched Harpoon therefore "fires" from 120 km. No escort hears it there, so it survives with a chance of 1.00 and the planner buys 64 to 68 of them.

Three changes fix this:

- Limit the firing range to what the submarine can locate, unless scouts do the locating.
- Count the share of submarines that can get ahead of a group moving faster than they can.
- Count the group's aircraft and helicopters, and model detection as a search rate rather than certain detection inside sonar range.

With these changes, a 1980-era diesel submarine reaches its firing point against the 1980 US carrier group in 6% to 47% of encounters. The median is about 20%. The Gal falls from 1.00 to 0.73 in deep water and 0.32 in shallow water.

## What the evidence says

### 1. How far a submarine finds a group

**Passive sonar.** A passive sonar listens for the noise a target makes. A carrier group is loud. A carrier at 18 knots radiates about 188 dB in the catalogue (`Noise.BaseDb` 170 + 1 dB per knot). That is 48 dB above the 140 dB that `Tuning.SonarReferenceDb` uses.

Sound in the deep ocean reaches a listener by three main paths:

- **Direct path.** Sound travels straight through the water. Near the surface, sound bends downward and leaves a "shadow zone" where nothing is heard. Surface sonars that used only the direct path heard to 5 nautical miles (9 km) or less. A deep submarine hears further, to about 10 to 20 km.
- **Convergence zone.** Sound dives deep, bends back up and reaches the surface again in a ring. The first ring lies about 50 to 55 km (about 30 nautical miles) out, with more rings at the same spacing. A convergence zone needs deep water: about 1,200 feet (370 m) of depth below the depth where sound is fastest. Shallow seas, such as the North Sea or most of the Mediterranean shelf, have none.
- **Bottom bounce.** Sound reflects off the sea floor. Each bounce loses 2 dB to more than 30 dB.

Passive sonar gives a bearing but not a range. A submarine estimates range by target motion analysis: it changes course and watches how the bearing changes. A convergence-zone contact gives only a rough range.

**Radar intercept.** Most submarines in the catalogue carry an intercept receiver (`SonarKinds` contains `"intercept"`). It picks up radar signals and gives a bearing and the type of radar. It reaches a ship's radar out to the horizon between the mast and the ship's antenna, about 30 to 40 km (`Tuning.ShipHorizonKm` = 35). It can hear an airborne early-warning radar much further away. That only says a carrier is somewhere within a few hundred kilometres. A group that keeps its radars off gives the receiver nothing.

**Periscope.** A periscope sees a carrier out to about 15 km (`Tuning.SubmarineHorizonKm`). It gives an exact bearing and a good range. Conqueror sighted Belgrano through its periscope before firing.

**Speed and battery.** A diesel submarine moves underwater on its battery. Published ranges are 400 nautical miles at 4 knots for the Type 209 and 400 nautical miles at 3 knots for the Kilo. Battery drain rises with about the cube of speed. On that basis, both boats run for about 0.6 to 0.7 hours at top speed (21.5 knots for the Type 209, 17 knots for the Kilo). A carrier group cruises at 18 knots and can run at 30. A diesel boat that hears the group at 37 km has about 1.1 hours before the group reaches it. It can sprint for only part of that time. It must already be roughly ahead of the group's track. Nuclear boats have no battery limit, but a Charlie at 24 knots still could not "keep pace with a 30-knot carrier battle group" (FAS).

**Getting ahead of a faster target.** This is the "limiting lines of approach" geometry, known since the First World War. A submarine of speed u can close on a target of speed V > u only from inside a wedge ahead of the target. The edges of the wedge are set at an angle θ to the target's course, where sin θ = u ÷ V. The edges touch the circle of the submarine's firing range around the target. A submarine outside the wedge cannot reach firing range while the target keeps its course and speed.

### 2. How submarine missiles got their targets

- **Own sensors only.** Sub-Harpoon (UGM-84, about 120 km) took its target from the boat's sonar, periscope or intercept receiver, or from outside data. No published figure was found for its range in practice. US writers judged that firing at a single "point" target far away was a mistake. The target moves while the missile flies, so the missile needs a search pattern at the end of its flight. Gathering surface targets also forced a US attack submarine into modes that cost it stealth.
- **Missile range set close to the boat's own reach.** The Charlie I's SS-N-7 Ametist reached only about 50 to 65 km (about 30 nautical miles). It needed no guidance radar, so the boat could fire it submerged. It replaced the longer-range SS-N-9, which was late. Even so, "the Charlie remained dependent on surveillance for target acquisition support", and early Soviet ocean-surveillance satellites fell short.
- **External data.** The Echo II's P-6 missiles (about 450 to 550 km) took targets from Tu-95RTs aircraft and, by the 1980s, satellites, through the Uspekh (Success) system. The Echo II had to surface to fire. It could fire all eight missiles in 30 minutes. It had to stay on the surface until mid-course correction and final target choice were sent, unless a third party took over guidance. The Tu-95RTs flew until the early 1990s, when satellites replaced it.

So, in practice:

- a boat firing on its own data reached about as far as it could hear the group, roughly 20 to 55 km
- a boat firing at full missile range needed a scout, and that scout had to survive near the group

### 3. Layers of a carrier group's anti-submarine defence

A US Navy article of 1990 describes Soviet views of the US carrier group's layers:

| Zone | Distance from the carrier | Forces |
|---|---|---|
| Self-defence | 3 to 6 km | Ships' own weapons |
| Near | Out to 37 km | Escorts in a ring at 7 to 9 km; helicopters ahead on the carrier's course at 18 to 28 km |
| Middle | Out to 140 km | Fighters, anti-submarine aircraft, anti-submarine ships |
| Far | Out to 330 km (1975), beyond 460 km (1985) | Long-range aircraft patrols, radar pickets, submarines |

US sources of 1987 name the S-3A Viking as the group's main defence against submarines in the middle and outer zones. The SH-3 Sea King and the escorts' LAMPS helicopters (SH-2F, later SH-60B) cover the inner zone. Escorts used hull sonars (SQS-26, SQS-53) and, from the mid-1980s, towed arrays (SQR-19). Groups also had direct-support attack submarines and land-based P-3 patrol aircraft.

The catalogue gives these sensor figures:

| Defender | Passive sonar or sonobuoy | Active sonar | Anti-submarine rounds |
|---|---|---|---|
| S-3A | 10 km sonobuoy | — | 4 |
| SH-3H | 20 km dipping | 20 km | 2 torpedoes + 2 close |
| SH-2F | 10 km sonobuoy | — | 2 |
| Spruance | 70 km | 18 km | 40 |
| Ka-25 | 4 km dipping, 6 km sonobuoy | 6 km | 2 |
| Kara | 8 km | 10 km | 2 + 204 close |

No published chance of detecting or killing a submarine per layer was found.

### 4. War and exercise evidence

- **Falklands, 1982.** San Luis, a Type 209, reached firing positions against British frigates twice, on 1 and 10 May. Every torpedo failed. A technician had wired the power cables backwards, so the gyros ran the wrong way. On 10 May, one torpedo did not leave its tube and the other may have hit Arrow's towed decoy. British frigates and Sea King helicopters hunted San Luis for 20 hours and then 25 hours without finding it. The Royal Navy used 50 Mk 46 torpedoes in the war, mostly on false contacts.
- **Falklands, 1982.** Conqueror, a nuclear boat, trailed Belgrano for about 30 hours. It fired three Mk 8 torpedoes from 1,400 yards (1.3 km) after sighting the cruiser through its periscope. Two hit. Belgrano's two destroyers did not find Conqueror.
- **Indian Ocean, 1971.** Hangor, a Daphné, heard two Indian frigates sent to hunt it. It made a deep approach by sonar alone and fired three torpedoes. Khukri sank in about two minutes. Kirpan was damaged. Hangor survived a week of air and surface searching and returned with a nearly flat battery.
- **Bay of Bengal, 1971.** Ghazi was lost off Visakhapatnam while hunting the carrier Vikrant. The cause is disputed: Indian depth charges, its own mines, or an internal explosion.
- **Exercises.** A Canadian Oberon is reported to have "sunk" USS Eisenhower in Ocean Venture 1981. It approached on battery power without being detected. Popular sources say diesel boats "sank" US carriers about eight times between 1972 and 2005. Dutch boats "sank" USS America in 1989, and Gotland "sank" Ronald Reagan in 2005. These rulings are umpires' judgements, and the published record is thin.
- **Operations research.** A 1995 Naval Postgraduate School thesis by Bakos simulated diesel approaches using bearings-only motion analysis. It found point-lead-point the best approach tactic, but gave no chance against a carrier group. A 1992 thesis by Martin questioned carrier screens against 1990s submarines. Neither gave a usable success rate.

Taken together, a quiet diesel boat sometimes reached firing position against a defended group. A noisy or slow one rarely did. No source gives a share per encounter. Exercise "sinkings" are rare against the number of exercises held. That suggests a share of about 10% to 30% for a quiet 1980 diesel against a full US carrier group. This figure is a judgement from thin evidence.

### 5. Noise and speed

A submarine gets louder as it speeds up. In the catalogue, `Noise.FlowDbPerKnot` is 1.4 dB per knot for most diesel boats and 1.0 for most nuclear boats. Going from 5 to 15 knots adds 14 dB to a diesel. That multiplies the distance at which a sonar hears it by 10^(14/20) = 5. The submarine also hears less while moving fast. So a diesel boat waits quietly ahead of the expected track and sprints only for a short final run, accepting a narrow wedge of approach. A nuclear boat can afford to move faster, but still pays in noise.

## Proposed model

### Terms

| Symbol | Meaning | Source in the rules |
|---|---|---|
| V | Group speed, km/h | Carrier's `CruiseKnots` × `Tuning.KmPerNauticalMile` |
| u | Submarine's approach speed, knots, chosen by the submarine | from `Tuning.SubQuietKnots` up to `TopKnots` |
| dB_s(u) | Submarine's noise at u | `Noise.BaseDb` + `Noise.FlowDbPerKnot` × u |
| dB_c | Carrier's noise at V | `Noise.BaseDb` + `Noise.FlowDbPerKnot` × `CruiseKnots` |
| g(x) | Hearing scale for a noise x | 10^((x − `Tuning.SonarReferenceDb`) ÷ 20), as in `WeaponReach.HearsKm` |
| κ | Kill rate for one attack | −ln(1 − `Tuning.TorpedoHitChance`) = 0.51 |

### Step 1: how far the submarine hears the group

The existing hearing range uses spherical spreading only: h = `SonarPassiveKm` × g(dB_c). Against a carrier it gives absurd ranges. A Gal would hear a carrier at 5,800 km. The real limit is the propagation path. Sound reaches the submarine by the direct path out to about R_dp, and by the convergence zone at R_cz in deep water:

`H = R_dp × (1 − e^(−h ÷ R_dp)) + D_cz × (R_cz − R_dp) × (1 − e^(−h ÷ R_cz))`

- `R_dp` = 18.5 km (10 nautical miles), the direct-path reach of a deep submarine. **Design choice**, guided by the 9 km limit for surface sonars and the shadow-zone physics.
- `R_cz` = 55 km, the first convergence zone (FAS: about 50 km; other sources: about 30 nautical miles).
- `D_cz` = 0.5, the share of the planner's reference sea that is deep enough for a convergence zone. **Design choice.** It is better set per theatre from water depth.

Each term grows smoothly with h and levels off at the path's real reach. A weak sonar against a quiet target stays below either limit. Against a carrier, every submarine in the catalogue gets H ≈ 37 km in deep water and 18.5 km in shallow water.

### Step 2: firing range

The submarine finds the group at

`F = max(H, SubmarineHorizonKm, ShipHorizonKm if SonarKinds contains "intercept")`

Its own targeting reaches `H_own = max(H, Tuning.SubmarineHorizonKm)`. The intercept receiver gives a bearing only, so it helps finding but not targeting.

- Torpedo: `r_t = min(Torpedo.RangeFastKm, H_own)`. Use `Torpedo.RangeKm` where `RangeFastKm` is 0. Use the fast setting because a slow torpedo cannot catch a group at 18 to 30 knots. This field exists in `Item` but no rule uses it yet.
- Missile: `r_m = H_own' + s × (R_m − H_own')`, where `R_m` = `AntiShipMissile.RangeKm` and `H_own'` = min(R_m, H_own).
- `s` is the share of targeting that scouts supply, from 0 to 1 (see "Scouts and the `GapScout` need").
- Firing range `r = max(r_t, r_m)`.

`min` and `max` here are not caps. Each one says that both conditions must hold, or that the better of two weapons is used. Both are continuous.

### Step 3: share of submarines that can get ahead

For a submarine that finds the group at F and fires from r, the share of detections that lead to a firing position is the approach wedge's width over the detection circle's width:

`P_a(u) = sin(θ + asin(r ÷ F'))`, where `θ = asin(u_eff ÷ V)` for u_eff < V and π/2 otherwise, and `F' = max(F, r)`

- When θ + asin(r ÷ F') passes π/2, the wedge covers the whole circle and P_a = 1. This is geometry, not a cap.
- A submarine that cannot move gets r ÷ F: it must already lie within its firing range of the track.
- A submarine at least as fast as the group gets 1.
- Scouts that place the group beyond the submarine's own hearing make r ≥ F, so P_a = 1. The submarine is told where to go.

For a diesel boat, the battery limits the speed it can hold for the time the approach takes (t = F ÷ V hours):

`u_eff = u × min(1, T_top × (TopKnots ÷ u)³ ÷ t)`

- `T_top` = 0.7 hours at top speed, from 400 nautical miles at 3 to 4 knots and the cube law. Low confidence: the cube law ignores the hotel load (power for the boat's own systems).
- A boat with `Nuclear` set uses u_eff = u.

### Step 4: hazard from ships and submarines in the group

Replace "certain detection inside sonar range" with the war rules' own search rate (`WeaponReach.FindChance`). A ship hears the submarine to `h_d = HearsKm(d, sub, u)`. That uses its passive sonar scaled by g(dB_s(u)), or its active sonar, whichever is longer. The submarine spends `T_d = 2 × max(0, h_d − r) ÷ (V + u × 1.852)` hours inside that range, going in and coming out.

`hazard_d = Count × 6 × Tuning.SonarSearchChance × (1 − e^(−h_d ÷ (x̄ × Tuning.SonarMarginScale))) × T_d × κ`

- `x̄ = (h_d + r) ÷ 2` is the mean distance while inside.
- 6 is the number of 10-minute search steps in an hour.
- A defender counts only if it has anti-submarine rounds (`LoadOf(AntiSub)` + `CloseAntiSub.Rounds`), or torpedoes if it is a submarine, as `Campaign.Hunting` treats them.

### Step 5: hazard from aircraft and helicopters

An aircraft searches a zone around the group at random. Search theory (Koopman) gives the expected number of detections as the area swept over the zone's area:

`hazard_d = Count × A_air × 2 × w_d × v_d × T_d ÷ (π × Z_d²) × κ`

- `w_d = max(max(SonobuoyKm, SonarPassiveKm) × g(dB_s(u)), SonarActiveKm)` is the aircraft's detection range against this submarine.
- `v_d` is the search speed: `StationKnots` × 1.852 for an aircraft laying sonobuoys. For a dipping helicopter (`SonarKinds` contains `"dipping"`), use 15 km/h: about one dip every 20 minutes, 5 km apart. The 15 km/h figure is a **design choice**.
- `Z_d` is the zone radius: 37 km for helicopters and 140 km for fixed-wing anti-submarine aircraft, from the zone table above.
- `T_d = 2 × max(0, Z_d − r) ÷ (V + u × 1.852)`.
- `A_air` = 0.25 is the share of the group's anti-submarine aircraft airborne and searching at once. **Design choice.**

A shorter firing range keeps the submarine longer inside each zone. A louder submarine widens every sweep.

### Step 6: putting it together

`Reach_sub(i) = mean over reference groups of max over u of [ P_a(u) × exp(−Σ_d hazard_d(u)) ]`

The submarine picks the speed that gives it the best chance. Taking the best over speeds is the submarine's choice, not a threshold.

**Reference groups.** Add each group's anti-submarine aircraft. Use what `WingSlots` already assumes:

- US group: 10 S-3A, 6 SH-3H, and 4 SH-2F (one each on the Belknap and the 3 Spruances)
- Kiev group: 8 Ka-25 (5 on the Kiev and one on each Kara)
- Each group: one direct-support attack submarine, a Sturgeon (1972 fit) and a Victor I. This is a **design choice** backed by the 1990 article on the US submarine's role in carrier groups.

### Surfaced missile launch

The Echo II (and the Juliett) must surface to fire. They stay up for about 30 minutes while the missile flies. Add a hazard for that time from the group's radar aircraft. Use step 5's search form, with the aircraft's `SurfaceRadarKm` (limited by `Tuning.AircraftHorizonKm`) as w_d, and the time on the surface as T_d. The catalogue has no field to mark a missile that needs a surfaced launch. A boolean on `AntiShipMissile` would supply it.

## Calibration

The proposed model gives these results against the two reference groups. They use the catalogue values and the constants above, with deep water (D_cz = 0.5).

| Class | Price $m | Today | US group | Kiev group | Best speed v US (knots) |
|---|---|---|---|---|---|
| Foxtrot | 106 | 0.00 | 0.06 | 0.74 | 3 |
| Romeo (Soviet) | 65 | 0.00 | 0.03 | 0.70 | 3 |
| Oberon (RN) | 160 | 0.00 | 0.16 | 0.74 | 3 |
| Type 209-1200 | 136 | 0.51 | 0.20 | 0.79 | 4 |
| Type 206 | 67 | 0.00 | 0.31 | 0.90 | 3 |
| Tango | 185 | 0.00 | 0.31 | 0.87 | 3 |
| Kilo | 207 | 0.50 | 0.47 | 0.92 | 6 |
| Gal (Sub-Harpoon) | 69 | 1.00 | 0.73 | 0.99 | 3 |
| Hangor (Sub-Harpoon) | 137 | 1.00 | 0.17 | 0.99 | 3 |
| Charlie I | 343 | 0.50 | 0.24 | 0.99 | 3 |
| Echo II, no scouts | 367 | 1.00 | 0.01 | 0.99 | 3 |
| Victor III | 584 | 1.00 | 0.63 | 0.99 | 3 |
| Los Angeles (Tomahawk) | 1,637 | 1.00 | 0.81 | 0.99 | 3 |

"Today" is the average of the two groups under the current `SubHazard`.

In shallow water (D_cz = 0), firing ranges fall to 18.5 km. The Gal drops to 0.32 against the US group. The Los Angeles drops to 0.42 and the Charlie I to 0.05.

**Check 1: diesel boats against a 1980 US carrier group.** The 1980-era diesel boats land between 0.06 (Foxtrot) and 0.47 (Kilo), with a median of about 0.2. That matches the rough 10% to 30% suggested by the exercise record and the Falklands. The Kilo sits high because the catalogue gives it 120 dB at rest, the quietest diesel. Against the quieter boats (Gal, Kilo, Type 209), the S-3A gives the largest single share of the hazard: 0.25 to 0.34 out of a total of 0.3 to 0.9.

**Check 2: the Kiev group is weak against submarines.** Its Ka-25 helicopters and most of its ships hear a submarine at 10 km or less. Only the Kiev's own active sonar reaches 40 km. So most boats reach the group. This matches the Soviet surface fleet's known weakness against quiet Western submarines. No figure was found to test it.

**Check 3: the Gal.** The Gal stays strong in deep water. Its Harpoon fires from the 37 km it can hear, outside the helicopters' 37 km zone and beyond the escorts' hearing. This is the real reason navies fitted Sub-Harpoon. In shallow water its advantage over a Type 206 almost disappears (0.32 against 0.29). The planner's choice of D_cz therefore matters for missile boats.

## Scouts and the `GapScout` need

The same rule applies to surface ships and aircraft. A unit fires at the range at which it can locate the target, unless a scout locates it. The war rules already limit sight this way: `CampaignClock.Reach` cuts a ship's radar to `Tuning.ShipHorizonKm` (35 km). The planner does not.

Proposed:

- **Surface ships.** In `SurfaceHazard`, the firing range becomes `R_own + s × (R_m − R_own)` with `R_own = min(R_m, SurfaceRadarKm, ShipHorizonKm)`.
- **Aircraft.** In `AirHazard`, `R_own = min(R_m, SurfaceRadarKm, Tuning.AircraftHorizonKm)`, or `Tuning.AircraftEyeKm` with no radar. Most strike aircraft carry their own radar, so this rarely binds.
- **Submarines.** Step 2 above.
- **The scouting share `s`.** Use the share of the fleet's scout need that its scouts meet: the `scouts` line in `FleetNeeds` (have ÷ need, which is smooth). Multiply it by the scouts' own reach against the group. Take that reach from `AirHazard`, with the scout's firing range set to its radar range. A Tu-95RTs must come within its radar range of the group, and F-14s can reach it there.

**`GapScout` today switches itself off.** `p.GapRef` is the Kresta I's missile range minus its radar range, 459 − 500 km, which is less than 0. So `GapRef` is 0 and `GapScout` is 0 for every class. To fix this, use the same horizon-limited own range in both places:

- `GapRef = R_m(Kresta I) − min(SurfaceRadarKm, ShipHorizonKm)` = 459 − 35 = 424 km
- `GapScout(i) = max(0, R_m(i) − R_own(i)) ÷ GapRef × ScoutPerGapRef`

For a submarine, `R_own` is step 2's `H_own`, not `SurfaceRadarKm`. A submerged boat does not use its radar: the Gal's is listed at 80 km. With this fix, the Gal needs scouting for 120 − 37 = 83 km, about 0.2 of a Ka-25TS.

## Weak spots and fixes

- **The convergence-zone share is one number for every sea.** To fix this, set `D_cz` per theatre from water depth. The theatre data already separates sea areas.
- **Every submarine hears a carrier at the same 37 km.** The levelling-off is real, but quieter targets differ. To fix this, apply the same formula to the escorts and take the loudest ship, not only the carrier.
- **Ranging error is ignored.** A convergence-zone contact gives a rough range, so a missile may miss or hit an escort. To fix this, multiply missile effect by `1 − exp(−S² ÷ (2 (ε r)²))`. Here S is half the missile's `SeekerKm`, and ε ≈ 0.1 to 0.3 is the range error as a share of range. Both ε values are design choices.
- **The war rules still use `SubDetectScale` and anti-submarine scores, ignoring noise and firing range.** To fix this, scale each hunter's score in `Campaign.Hunting` by g(dB_s) of the submarine it hunts, so a quiet boat is found less often in the war as well as in the planner.
- **Land-based P-3 patrol aircraft are not counted.** To fix this, add them in monthly buying, where `React` already sees the human's real fleet.

## Gaps

- No published chance per encounter of a submarine reaching firing position against a carrier group. The 10% to 30% target is a judgement.
- No published detection range or kill chance for the S-3A, SH-3H or escort sonars against a diesel boat on battery.
- No practical firing range for Sub-Harpoon on the boat's own sonar.
- No battery figure at top speed for the Type 209, Kilo or Oberon. The 0.7 hours comes from the cube law.
- No sourced share of a carrier's anti-submarine aircraft airborne at once.
- No dated distances for the US anti-submarine zones from US sources. The zone table uses the 1990 article's account of Soviet views.
- The full text of the 1987 Proceedings articles on battle group anti-submarine warfare could not be read.

## Sources

| Source | Used for | Confidence |
|---|---|---|
| Siegrist, P., "Soviet Views of the U.S. Submarine Role in Carrier Groups", Submarine Review, July 1990: https://archive.navalsubleague.org/?p=1475 | Zone distances, direct-support submarines | Medium: a US officer reporting Soviet views |
| "Winning Battle Group ASW", Proceedings, October 1987: https://www.usni.org/magazines/proceedings/1987/october/winning-battle-group-asw | S-3A in the middle and outer zones, SH-3 and LAMPS inside | Medium: summary only |
| "Creating ASW Killing Zones", Proceedings, October 1987: https://www.usni.org/magazines/proceedings/1987/october/creating-asw-killing-zones | Background on layered anti-submarine defence | Low: not read in full |
| "U.S. Navy Sonars, Part 2", Proceedings, September 1981: https://www.usni.org/magazines/proceedings/1981/september/us-navy-sonars-part-2 | Direct path 5 nautical miles or less; convergence zone; ranging needs active sonar | Medium |
| FAS, Fundamentals of Naval Weapons Systems, chapter 8: https://man.fas.org/dod-101/navy/docs/fun/part08.htm | Convergence zone about 50 km, depth excess, spreading and bottom loss, sonar equations | High for physics |
| FAS, SS-N-7: https://nuke.fas.org/guide/russia/theater/ss-n-7.htm | Ametist range 50 to 65 km, submerged launch | Medium |
| FAS, Project 670 Charlie: https://nuke.fas.org/guide/russia/theater/670.htm | Charlie's dependence on surveillance; too slow for a 30-knot group | Medium |
| Echo-class submarine: https://en.wikipedia.org/wiki/Echo-class_submarine | Surfaced launch, 8 missiles in 30 minutes, stays up for guidance | Medium |
| Kopp, C., Soviet anti-ship systems, Air Power Australia: https://ausairpower.net/APA-Sov-ASuW.html | Tu-95RTs as the Uspekh targeting aircraft, replaced by satellites | Medium |
| "Tomahawk Tactics: The Midway Connection", Proceedings, June 1992: https://www.usni.org/magazines/proceedings/1992-06/tomahawk-tactics%E2%80%94-midway-connection | Long-range point targeting a mistake; terminal search; cost to submarine stealth | Medium: summary only |
| UGM-84 Sub Harpoon: https://weaponsystems.net/system/1609-UGM-84%20Sub%20Harpoon | Sub-Harpoon targeting from sonar, periscope or outside data | Low to medium |
| ARA San Luis: https://en.wikipedia.org/wiki/ARA_San_Luis_(S-32) | Falklands attacks, torpedo faults, 20- and 25-hour hunts, 50 Mk 46 used | Medium |
| H I Sutton, Sinking of Belgrano: https://hisutton.com/Belgrano_1982.html | 1,400-yard firing range, periscope sighting | Medium |
| HMS Conqueror: https://en.wikipedia.org/wiki/HMS_Conqueror_(S48) | 30 hours trailing, three Mk 8 torpedoes | Medium |
| PNS Hangor: https://en.wikipedia.org/wiki/PNS_Hangor_(S131) | 1971 attack by sonar alone, week-long escape | Medium |
| PNS Ghazi: https://en.wikipedia.org/wiki/PNS_Ghazi | Disputed loss | Low on cause |
| Diesel submarine "sinks" US carrier, Vienna Online: https://www.vol.at/diesel-submarine-sinks-us-aircraft-carrier/10045268 | Ocean Venture 1981, about 8 exercise "sinkings" 1972–2005 | Low: popular press |
| National Interest, diesel submarine threat: https://nationalinterest.org/blog/buzz/diesel-submarine-threat-when-us-aircraft-carriers-were-sunk-war-games-210892 | Dutch 1989 and Gotland 2005 cases | Low: popular press |
| Type 209 submarine: https://en.wikipedia.org/wiki/Type_209_submarine | 400 nautical miles at 4 knots, 21.5 knots top speed | Medium |
| Kilo-class submarine: https://en.wikipedia.org/wiki/Kilo-class_submarine | 400 nautical miles at 3 knots, 17 knots top speed | Medium |
| Limiting lines of approach, US Navy history: https://history.navy.mil/research/library/online-reading-room/title-list-alphabetically/a/analysis-advantage-speed-changes-course-avoiding-attack-submarine.html | sin θ = submarine speed ÷ target speed | Medium: seen in summary only |
| Bakos, Submarine Approach and Attack Tactics, NPS thesis, 1995: https://calhoun.nps.edu/handle/10945/31516 | Bearings-only approach simulation | Medium: abstract only |
| Martin, A Call for New ASW Screen Geometries, NPS thesis, 1992: https://apps.dtic.mil/sti/pdfs/ADA257699.pdf | Carrier screens against 1990s submarines | Low: not read |
| Koopman, B., Search and Screening, 1946 (1980 edition): random search formula, as used in https://apps.dtic.mil/sti/pdfs/ADA297450.pdf | Detections = area swept ÷ area searched | High for the formula |
