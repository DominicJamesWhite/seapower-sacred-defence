# New kinds in the fleet planner

Seven of the 11 new kinds can be bought by role. The other four stay out of the computer's buying. Ballistic-missile submarines, intelligence ships and jammer aircraft fit the planner's existing roles and machinery. Tankers, fast sealift, transport aircraft and rescue aircraft fit only once a war rule gives them something to do. Decoy ships, armed merchants, target boats and the trainer have no planned-war use.

The units come from `tools/research/new-units.md`, "Units that need a new kind or rules support". The planner is described in `docs/role-planner.md`.

## Summary

| Kind | Units | Planner use | Role | Doctrines |
|---|---|---|---|---|
| deterrent | Lafayette, James Madison, Franklin, Yankee I, Delta III | Yes, starting navies only | New role 1, strategic deterrent; gives role 2 its size | Bastion defence |
| intelligence | Okean, Okean M, Narwal, spy sampan | Yes | Role 4, long-range targeting | Bastion defence; others by the general order |
| ew | EA-6B, EKA-3B, Tu-16P, Ko-45E | Yes, once strikes use jamming | A need of the fleet's strikers | Forward Maritime Strategy; Bastion defence |
| tanker | Victor K2, KC-10, KA-3B; C-130 tanker loadout | Yes, once the air rules model refuelling | A need of the fleet's aircraft | Forward Maritime Strategy; Eastern Atlantic anti-submarine |
| sealift | Algol | Yes | Role 22, amphibious lift, as follow-on vehicle lift | Forward Maritime Strategy; any attacker that lands |
| transport | C-130, C-141B, Skyvan, AS 350, CH-46; Nomad and C-95 as strike | Later, with a supply rule. VC-137C never | A new supply need for troops ashore | Forward Maritime Strategy; any attacker that lands |
| rescue | US-1A, HH-3E | Later, with an aircrew-loss rule | A need of the fleet's aircraft | None listed; general order |
| decoy | Mercur decoy | No | None | None |
| auxiliary | Andizhan (armed) | No: merchant traffic only | None | None |
| target | QST-35 and its small variant | No | None | None |
| trainer | MiG-25PU | No | None | None |

## What every new kind touches

A kind in `tools/items.csv` decides both what a unit is (ship, submarine or aircraft) and what job it does. Each new kind must be added to the lists that decide what a unit is. If it is not, these things break:

- **The catalogue build fails for new aircraft kinds.** `tools/catalogue.py` reads an item's game file from the aircraft folder only when its kind is in `AIR_KINDS`. A tanker row would be looked up as a vessel and raise `FileNotFoundError`.
- **New ship kinds never reach battle.** `BattleMission.cs` places only units where `IsSurface` or `IsSubmarine` is true. Both are fixed lists of kinds in `Item.cs`.
- **New surface kinds count as warships by default.** `Item.IsWarship` is every surface kind except sweepers, landing ships and supply ships. An Okean or an Algol added to `IsSurface` would join escort groups, raid defences (`GroupOf`, `EnemyDefence`) and air-cover needs. Fix: define `IsWarship` by the kinds it includes (boat, frigate, destroyer, cruiser, carrier), as `CampaignPeaceTasks.IsWarship` already does.
- **Fuel.** `add_fuel` in `tools/catalogue.py` has its own list of surface kinds. Intelligence ships, sealift and decoys must be added, or they get no fuel curve.
- **Running cost.** `tools/catalogue.py` prices a submarine's running cost by the median cost per person of sourced submarines. A deterrent needs the same, or a sourced figure of its own.
- **Names.** `src/SacredDefence.Mod/Names.cs` gives each kind its heading in the shop.

`IsSubmarine`, `IsSurface` and `IsAircraft` are used at about 250 places in the code and tools. Each new kind needs a check at each place, to decide whether it should count there.

## Deterrent: ballistic-missile submarines

**Recommendation: add to the planner as a new role 1, in Bastion defence only.** The deterrent is why the bastion exists. The CIA's 1983 estimate names the two "primary initial tasks" of the Soviet Navy: deploy and protect the missile submarines, and defend against Western missile submarines and carriers [1]. The boats never fight on the map. What they change is what the rest of the navy must do: hold back attack submarines, ships and aircraft to guard them.

### Role and doctrines

- **Role 1, strategic deterrent (new).** Put it first in Bastion defence, before role 2.
- **Leave it out of the general order of unlisted roles.** A deterrent serves a nuclear war outside the map. Only a navy whose doctrine planned for one should buy it.
- **Forward Maritime Strategy should not hold role 1.** The US deterrent was outside the maritime strategy. The research lists the strategy's role there as "offensive anti-submarine": hunting the Soviet deterrent (`tools/research/navy-roles.md`, doctrine 5). See "Weak spots".

### Size and fill

- **Role 1 size: the boats the basis navy kept on patrol, times the budget scale.** The Soviet Navy kept about 14 boats at sea day to day, 25% of its modern boats [1]. The budget scale is the navy's yearly budget over the basis navy's, as the planner already uses for convoys and troops. A navy with a tenth of the Soviet budget plans 1.4 boats on patrol.
- **Role 1 fill: each boat counts for its share of time on patrol.** That is its patrol days over its patrol days and its days in port between patrols. Britain and France needed 4 boats to keep 1 on patrol [2][3]. US boats had two crews, so a boat sailed again after a short refit, with no wait for its crew to rest [4]. The planner's existing time-on-station measure (`Planning.OnStation`) does this sum. It needs each class's days in port in place of the general refill wait.
- **Role 2 size: enough anti-submarine search to find an intruder before it finds a deterrent.** This uses Koopman's random search, which the maritime patrol role already uses. Koopman's search theory gives the chance of finding a target in an area as 1 − e^(−search effort ÷ area). Here:
  - the area is the planned bastion, 1.4 million km² for the Barents Sea;
  - each searcher's effort is twice the range at which it hears the planned enemy's attack submarine, times its search speed, times the hours the intruder needs;
  - the hours the intruder needs are the area over its own search rate against a deterrent, divided by the boats on patrol. More boats on patrol are found sooner, so they need more protection.
- **Role 2 counts only as far as role 1 is filled.** Its worth is its weight times the curve of its fill, times the curve of role 1's fill. A navy with no deterrent gains nothing from guarding one. This is smooth: half a deterrent on patrol makes protection worth about half as much.

All five boats are nuclear, so the catalogue marks them not for sale. They enter starting navies only.

### Code and data

- `NavyDoctrines.cs`: add `StrategicDeterrent = 1` to `Role`; put it first in Bastion defence's roles.
- `FleetNeeds.cs`:
  - add roles 1 and 2 to `SizedRoles` and their sizes;
  - make role 2 a whole-fleet role (`WholeFleet`, `WholeFill`, `WholeWeight`), filled from a new tally of search effort;
  - add `CanFill` and `RoleValue` cases;
  - keep deterrents out of submarine barrier, coastal submarines, anti-carrier strike and the "2 submarines per carrier" need.
- `Item.cs`: add `IsDeterrent`; include it in `IsSubmarine` so it is placed and heard as a submarine.
- War behaviour (`CampaignFleets.cs` and the subordinate commander): sail deterrents only to their patrol area, and avoid contact.
- `tools/items.csv`, `tools/costs.csv`: the five rows, a days-in-port column, and Soviet prices.
- `docs/role-planner.md`: roles table rows 1 and 2.

### Weak spots

- **Yankee I and Delta III have no price.** The planner leaves out any class with no price (`Planning.Allowed` needs a price above 0). Bastion defence would then get no deterrent at all. Fix: read the CIA's SR 77-10069 tables on submarine costs, as `new-units.md` proposes.
- **Soviet days in port are known only as a fleet-wide 25% at sea.** Fix: read the 1983 estimate [1] for Soviet patrol length, and set days in port per class so that the classes together give 25%.
- **Forward Maritime Strategy lists deterrent protection, but planned to hunt deterrents.** Fix: replace it with a new role, deterrent hunting. Size it from the planned enemy's boats on patrol. The planner builds that enemy to Bastion defence, which would now buy Delta IIIs. Fill it with attack submarines' search effort in the enemy's bastion, by the same Koopman sum.
- **The planned bastion is not on the map.** Fix: on the map, a deterrent patrols the home-waters zone nearest its port, and the navy's role-2 units guard that zone.
- **Adding role 1 first lowers the weight of every other Bastion role.** The barrier falls from 1/2 to 1/3. Fix: none in the rule. Check the starting navy against the 1982 order of battle in the planned probe runs.

## Intelligence: Okean, Okean M, Narwal and the spy sampan

**Recommendation: add to the planner as scouts for long-range targeting (role 4).** Soviet intelligence trawlers shadowed US carrier groups and sat off submarine bases. One could hold a single station for up to six months [5]. Argentina's trawler Narwal shadowed the British fleet in 1982 until Sea Harriers attacked it [6].

### Role and doctrines

- **Role 4, long-range targeting.** This is a whole-fleet role: it is filled by the fleet's scouting as a whole, against the scouting its strikers need.
- **Bastion defence** lists targeting fourth. Other doctrines reach it through the general order, where it is twelfth.

### Size and fill

- **Size: unchanged.** Targeting is sized by the fleet's strikers and its widest targeting gap.
- **Fill: its scouting that lives.** Each ship adds its scout score, times its readiness, times its share of time on station at the planned distance (`Planning.OnStation`), times the chance it lives while shadowing. That chance is e^(−hazard), where the hazard comes from the enemy group's guns and aircraft at the range the trawler shadows from. The planner already sums this hazard for surface strikers.
- **In peace it holds its track at no risk.** The computer could also use it for the peacetime shadowing that `CampaignPeaceTasks.cs` gives the human.

### Code and data

- `FleetNeeds.cs`, `ShareOf`: give scouting to intelligence ships, not only aircraft. `CanFill`: include them in targeting.
- `FleetReach.cs`: a scout-reach sum for a ship, from the surface hazard at its own sight range.
- `Item.cs`: include the kind in `IsSurface`, not in `IsWarship`.
- A peace rule: the enemy does not attack a disguised ship in peace, and may in war.
- `tools/items.csv` rows; `tools/catalogue.py` surface-kind lists.

### Weak spots

- **The game's scout score may be near 0 for a trawler.** It finds ships by listening for their radars, not by its own radar. Fix: measure it by its radar-listening (ESM) range against the planned enemy's radars, as early-warning aircraft are measured by their air radar range.
- **The spy sampan has a guessed build time and no price.** Fix: use the Vietnamese trawler price `new-units.md` cites as a check, and mark the row as a guess until a source is found.

## Electronic warfare: EA-6B, EKA-3B, Tu-16P and Ko-45E

**Recommendation: add to the planner as a need of the fleet's strikers.** A jammer raises the chance that strike aircraft reach their firing point. The planner already measures that chance (`StrikeReach`). Scouting works the same way: scouts raise the share of a missile's range that can be used, so their worth comes through the strike roles.

### Role and doctrines

- **No role of its own.** Jamming serves the strike roles (3, 14 and 17), at their weight.
- **Forward Maritime Strategy:** a mid-1980s US air wing carried 4 EA-6B [7]. Add a wing place for jammers.
- **Bastion defence:** Soviet naval aviation sent jamming Badgers with its missile raids [8].

### Size and fill

- **Mechanism, from the game.** The game jams a radar-guided missile with the jammer's jam chance less the missile's anti-jam bonus, when the jammer covers the missile's radar band. `Item.Jam` and `Item.AntiJammer` already hold these.
- **Fill.** In `AirHazard`, multiply each defending missile's kill rate by 1 − (covered share × the jam chance less the missile's anti-jam bonus, if above 0).
- **Covered share.** The curve of the jammers over the jammers the strikers need. The yardstick is the US wing: 4 EA-6B for 34 attack aircraft, so 1 for each 8.5 strikers [7]. This follows `Scouting`, which uses 1 Bear D for each 9 strikers.

### Code and data

- `FleetReach.cs`: `StrikeReach` and `AirHazard` take a jamming share, as they take a scouting share.
- `FleetNeeds.cs`: a jamming tally, a `Jamming(p, t)` sum beside `Scouting`, and a "wing jammers" place in `WingSlots`.
- `Item.cs` and `tools/catalogue.py`: add the kind to `IsAircraft` and `AIR_KINDS`.
- War rules (`CampaignAir.cs`): strikes with a jammer must apply the same reduction. If they do not, the planner buys aircraft that do nothing in battle.

### Weak spots

- **No Soviet ratio of jammers to missile carriers was found.** Fix: read the Soviet Navy's combat regulations for the air division and regiment, in the CIA reading room [9].
- **The wing's place for jammers changes the US wing's shares.** The air wing in `WingSlots` (78 aircraft, CBO 1982) leaves out jammers and tankers. Fix: rebuild the wing from one source that lists all of it, such as the mid-1980s table in [7].
- **The Ko-45E was never built.** Fix: offer it only behind the proposed what-if switch.
- **The EA-6B's HARM loadout attacks radars.** The planner does not count that. Fix: later, count anti-radar missiles as a cut in the defenders' guidance channels.

## Tanker: Victor K2, KC-10, KA-3B and the C-130 tanker loadout

**Recommendation: add to the planner as a need of the fleet's aircraft, once the air rules model refuelling.** A tanker lets an aircraft fly beyond its own radius. The planner already counts what radius costs. The station rule (`AircraftPerStation`) gives the aircraft needed to keep one on station, and it grows without limit as the station nears the edge of the radius.

### Role and doctrines

- **No role of its own.** Tankers serve the roles of the aircraft they refuel, at the weight of those roles.
- **Forward Maritime Strategy:** a mid-1980s US air wing carried 4 KA-6D tankers [7]. The KA-3B did the same job earlier.
- **Eastern Atlantic anti-submarine:** the RAF's Victor K2s could refuel its patrol aircraft, which this plan sends 1,200 km from their bases.

### Size and fill

- **Size: the fuel the fleet's aircraft lack to do their jobs at the planned distance.** For each aircraft in a role, the fuel that would take its radius to the planned distance plus a useful time on station.
- **Fill: fuel a tanker can pass at that distance.** Its fuel load less what it burns getting there and back, times its sorties a day by the station rule.
- **Worth: the rise in the served roles' worth when the aircraft's radius grows by the fuel passed.** This is smooth. A little fuel shortens a long trip a little; there is no cut-off at the radius.
- **Checks:**
  - Black Buck 1 in 1982: 11 Victors flew 15 sorties and made 18 refuellings to put one Vulcan over Port Stanley, a round trip of about 12,200 km [10].
  - El Dorado Canyon in 1986: 28 KC-10 and KC-135 tankers supported 24 F-111s, 6 of them spares, from Britain to Libya [11].

### Code and data

- `tools/catalogue.py`: read each aircraft's fuel from its game file, and a tanker's fuel to pass.
- `FleetNeeds.cs`: a fuel need in `Needs`, a tanker tally, a "wing tankers" place in `WingSlots`, and a radius that grows with the fuel share in `AircraftPerStation` and `StrikeReach`.
- `Item.cs` and `tools/catalogue.py`: add the kind to `IsAircraft` and `AIR_KINDS`.
- War rules (`CampaignAir.cs`): flights met by a tanker must get the longer radius. Today a flight's fuel comes only from its own radius (`Flight.FuelLeft`).
- The C-130 carries a tanker loadout but is a transport. Fix: let an item fill the tanker need by its loadout, not only by its kind.

### Weak spots

- **No Soviet tanker is in the list except the never-built Ko-45.** Bastion defence's land-based strikers get no tanker. Fix: look for a Tu-16 tanker (Tu-16Z or Tu-16N) in the game's files.
- **The Victor K2, KC-10 and KA-3B have no build times.** Fix: take order and delivery years from SIPRI, as `new-units.md` proposes.

## Sealift: Algol

**Recommendation: add to the planner as follow-on lift inside amphibious lift (role 22).** Landing ships carry the assault: about two-thirds of the troops, half the vehicles and a quarter of the cargo [12]. The rest follows in cargo ships. The 8 US fast sealift ships, of which Algol is one, could carry 93% of the equipment of an Army mechanised division [13].

### Role and doctrines

- **Role 22, amphibious lift.** Forward Maritime Strategy lists it sixth.
- **The landing need on this map.** Any attacker that plans to land needs the same follow-on lift.

### Size and fill

- **Size: the vehicles the assault leaves behind.** Half the planned landing's vehicles, counted in troops whose vehicles they are.
- **Fill: each Algol carries an eighth of 93% of a mechanised division's equipment.** In troops, that is 0.93 ÷ 8 of the division's strength.
- **Worth: the curve of the follow-on fill, at the weight of role 22,** as a need beside the assault lift. Lift past the planned landing counts for nothing, as for landing ships.
- **Do not count Algol as a landing ship carrying 100 troops.** It cannot put troops on a beach.

### Code and data

- `FleetNeeds.cs`: a follow-on lift need in `Needs` and its tally; a `CanFill` case.
- `Item.cs`: include the kind in `IsSurface`, not in `IsWarship`.
- `tools/items.csv`: a vehicle-lift column in troops; `tools/catalogue.py` surface-kind lists.

### Weak spots

- **The strength of a US mechanised division is not in the research.** Fix: take it from the Army's organisation tables for the 1980s (FM 101-10-1).
- **Troops ashore are "supplied" while the attacker controls the sea, whatever it carries.** Sealift then adds nothing in the war itself. Fix: give the landing a daily supply need, as in "Transport".

## Transport: C-130, C-141B, VC-137C, Skyvan, Nomad, C-95, AS 350 and CH-46

**Recommendation: leave out of the planner until a supply rule exists. Sell the Nomad and C-95 now as kind strike.** Today nothing in the war needs cargo moved. A landing counts as supplied while the attacker controls the sea there (`CampaignAims.cs`).

### Role and doctrines

- **A supply need for troops ashore, once it exists.** It would serve the landing at the weight of role 22, in Forward Maritime Strategy and for any attacker that lands.
- **The Nomad and C-95 carry bombs or rockets.** As kind strike they fill land-based strike (role 17) by their weapons now, with no new kind.
- **The VC-137C is a VIP jet. Keep it out of the shop for good.**

### Size and fill

- **Size: troops ashore times their supply a day.** The Army's planning manual gives supply in pounds per soldier per day (FM 101-10-1) [14].
- **Fill: payload times sorties a day at the distance to the landing,** by the station rule's sortie sum.
- **Shared with sealift.** Ships and aircraft both fill the same tonnes a day.

### Code and data

- `CampaignAims.cs`: a daily supply need for troops ashore, met by ships and aircraft.
- `FleetNeeds.cs`: a supply need in `Needs` and its tally.
- `Item.cs` and `tools/catalogue.py`: add the kind to `IsAircraft` and `AIR_KINDS`; a payload column.
- `tools/items.csv`: change the Nomad and C-95 to kind strike.

### Weak spots

- **The supply rate per soldier is not yet read.** Fix: read the consumption table in FM 101-10-1 [14].
- **The CH-46 and AS 350 are helicopters.** As kind helicopter they would take a carrier's helicopter places with no anti-submarine use. Fix: keep them as kind transport, which takes no wing place.

## Rescue: US-1A and HH-3E

**Recommendation: leave out until the rules count aircrew lost.** Today every sunk or shot-down unit loses 10% of its crew (`Tuning.CrewLostWhenSunk`), a figure taken from ships sunk in the Falklands. Rescue has nothing to save.

### Role and doctrines

- **A need of the fleet's aircraft,** at the weight of the roles those aircraft fill. No doctrine lists it.

### Size and fill

- **Size: the aircrew the fleet expects to lose,** from its strike sorties and their chance of not coming back (`StrikeReach`).
- **Fill: the share of downed aircrew it brings back** within its radius. US rescue crews saved 4,120 people in South-East Asia, 2,780 of them in combat [15].
- **Worth: crews are already a planning resource.** Each crew saved is worth what a crew costs the planner.

### Code and data

- `Tuning.cs` and `CampaignCrews.cs`: a share of aircrew lost per aircraft downed, separate from ships, and a rescue rule that lowers it.
- `FleetNeeds.cs`: a rescue need in `Needs`.
- `Item.cs` and `tools/catalogue.py`: add the kind to `IsAircraft` and `AIR_KINDS`.

### Weak spots

- **No share of downed aircrew recovered was found.** Fix: divide the rescues by US aircrew downed in South-East Asia, from Air Force loss records.

## Decoy: Mercur decoy

**Recommendation: keep out of the computer's buying.** No source shows the Soviet Navy used merchants as radar decoys. No doctrine planned for one. It can be offered to a human player behind the what-if switch.

If it is added later:
- **Fill:** the share of an incoming salvo its radars draw, measured from the game's own missile targeting.
- **Need:** the "escort cover" need, which measures a group's protection from missiles.
- **Code:** include the kind in `IsSurface`, not in `IsWarship`.

## Auxiliary: armed Andizhan

**Recommendation: keep out of the shop and the planner.** It is a merchant with guns. Add it to merchant traffic (`tools/traffic.py`) for a navy that armed its merchants. No source was found for armed Andizhan ships, so mark it as a what-if.

## Target: QST-35 and its small variant

**Recommendation: keep out of the shop and the planner.** They are radio-controlled boats with no weapons and no war role. A training rule, if one is ever added, could use them.

## Trainer: MiG-25PU

**Recommendation: keep out of the shop and the planner.** It has no radar and cannot guide its two missiles. The crew model trains one pool of people a year, with no separate pilot training a trainer could speed up. The T-2, which carries AIM-9P missiles and rockets, fits the existing fighter kind.

## Recommended order

1. **Deterrent.** It gives the first role of Bastion defence a size. That role counts for nothing today. Find the Soviet prices first.
2. **Intelligence.** A small change to an existing whole-fleet role.
3. **Electronic warfare.** It fits the strike-reach sums. Build the war rule for jamming at the same time.
4. **Tanker.** It fits the station rule and strike reach. It needs aircraft fuel data and a refuelling rule in the air war.
5. **Sealift.** It needs a follow-on lift need, and a division's strength from a source.
6. **Transport.** It needs a supply rule for troops ashore. Change the Nomad and C-95 to kind strike now.
7. **Rescue.** It needs a separate aircrew-loss rule.

Leave out the decoy (what-if, human only), the armed merchant (traffic only), the target boats, the trainer and the VC-137C.

## Sources

1. Central Intelligence Agency, *Soviet Naval Strategy and Programs Through the 1990s*, NIE 11-15-82/D, March 1983, in J. B. Hattendorf, Newport Paper 19, appendix I. https://archive.org/details/DTIC_ADA422147
2. Assemblée nationale, Commission de la défense, compte rendu no. 43, 2013–14. https://www.assemblee-nationale.fr/14/pdf/cr-cdef/13-14/c1314043.pdf
3. UK Defence Journal, on the four-boat deterrent cycle (secondary). https://ukdefencejournal.org.uk/?p=50983
4. Time, "Defense: Polaris Goes to Work", on US patrol length. https://time.com/archive/6809453/defense-polaris-goes-to-work
5. "Spy ship", Wikipedia (secondary), on Soviet intelligence trawlers ("tattletales") with US carrier forces and on single stations held for up to six months. https://en.wikipedia.org/wiki/Spy_ship
6. "FV Narwal", Wikipedia (secondary). https://en.wikipedia.org/wiki/FV_Narwal
7. Aerospaceweb, "Aircraft Carrier Complement", mid-1980s US air wing with 4 EA-6B and 4 KA-6D. https://www.aerospaceweb.org/question/planes/q0016.shtml
8. Air Force Magazine, Soviet aerospace almanac gallery, March 1986, on Tu-16 jamming escorts for missile strikes. https://airandspaceforces.com/PDF/MagazineArchive/Magazine%20Documents/1986/March%201986/0386gallery.pdf
9. Central Intelligence Agency, *Combat Regulations of the Soviet Navy: The Combat Activity of the Division, Brigade, and Regiment* (not yet read). https://www.cia.gov/readingroom/node/2062242
10. "Operation Black Buck", Wikipedia (secondary). https://en.wikipedia.org/wiki/Operation_Black_Buck
11. GlobalSecurity, "Operation El Dorado Canyon" (secondary). https://www.globalsecurity.org/military/ops/el_dorado_canyon.htm
12. Congressional Budget Office, *Moving the Marine Corps by Sea in the 1990s*, October 1989, table 4. https://archive.org/details/DTIC_ADA456729
13. US Navy fact file, "Fast Sealift Ships – T-AKR". https://webharvest.gov/peth04/20041016160604/http:/www.chinfo.navy.mil/navpalib/factfile/ships/ship-takr.html
14. US Army, FM 101-10-1, *Staff Officers' Field Manual: Organizational, Technical, and Logistical Data* (consumption table not yet read). https://asktop.net/wp/download/31/FM101-10-1-2.PDF
15. "Air Rescue Service" (United States Air Force Combat Rescue School), Wikipedia (secondary). https://en.wikipedia.org/wiki/Air_Rescue_Service. Also National Museum of the US Air Force, "Combat Search and Rescue in Southeast Asia". https://www.nationalmuseum.af.mil/Visit/Museum-Exhibits/Fact-Sheets/Display/Article/195919/combat-search-and-rescue-in-southeast-asia
