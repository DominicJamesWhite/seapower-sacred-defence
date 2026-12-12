# National infrastructure and what a war puts at stake

Wars in the mod are fought navy against navy. A nation's ports, oil, power, water and cities cannot be hit, and they decide nothing. This note covers four things:

- what the rules count as a stake now
- what real naval wars of the era put at stake
- what Sea Power can do with land targets
- a design that would make infrastructure count

Nothing in the code was changed. The sites for each coast are in infrastructure-sites.md. infrastructure-discovery.md holds an earlier inventory of models, workshop packs and other games; this note does not repeat it.

## What the rules count now

Every way to win or lose is measured in warships, except two that use trade:

| Stake | Where in the rules | What moves it |
|---|---|---|
| Attacker's will to fight | `EndOfDay`, CampaignClock.cs | 0.4% a day, plus the book value of the attacker's ships lost |
| Attacker's decision to go to war | `EstimatedAttackCost`, Campaign.cs | Damage the defender could do to the attacker's fleet at the objective |
| Strike plan won | `AimMet`, CampaignAims.cs | Value of the defender's fleet destroyed, 25% of it |
| Landing plan won | `AimMet` | Troops ashore on the objective, held for a set number of days |
| Blockade plan won | `AimMet` | Days the attacker controls the objective area |
| Defender's income | `StartOfDay`, CampaignClock.cs | Budget times the share of merchant sailings that still sail |
| Outside pressure for a ceasefire | `TradeDay`, CampaignTrade.cs | Sailings that do not sail, and lifted limits on firing |
| Government support | CampaignPolitics.cs | Crew lost, extra budget asked for, showpiece orders |

What follows from this:

- **The defender can win only by sinking ships.** Nothing else lowers the attacker's will. Striking the attacker's oil terminal or airfield does nothing.
- **Deterrence is only a fleet.** The attacker weighs only the damage to its own fleet at the objective. A battery that could burn its refinery deters nothing.
- **"Ruin the economy" and "Punish" have no economy to ruin.** A blockade wins by holding one sea area. A punishing strike wins by sinking 25% of the defender's fleet.
- **Lifting the limits on firing has only costs.** It brings outside pressure and angry suppliers, but the enemy's coast holds nothing worth hitting.
- **The home port and airfield cannot be struck.** They are not campaign units.
- **A distant power's hosts never withdraw.** Nothing the defender does to the hosts changes that.

## What real wars of the era put at stake

Naval wars from 1956 to 1991 turned on infrastructure as often as on fleets. The cases below give figures the rules could use.

### Export points were the target that mattered most
- **Iraq, 1980.** Iranian marines destroyed Mina al-Bakr and Khor al-Amaya in one night. Iraq exported 3.2 million barrels a day before the war and nothing by sea for the next 8 years. The last berth at Mina al-Bakr was repaired in 1990.
- **Iraq kept fighting.** It built pipelines through Turkey (1 million barrels a day by 1984) and Saudi Arabia (500,000 from 1985). By 1987 it exported 1.8 million barrels a day, over half the pre-war figure.
- **Iran, 1985 to 1986.** Kharg carried up to 90% of Iran's oil exports. Years of Iraqi raids cut exports from 1.6 to 1.1 million barrels a day, and for a time by about a third. Iran shuttled oil by tanker to Sirri, then to Larak, and Iraq followed. Sirri was back to normal 3 weeks after a raid.
- **Kuwait, 1987.** One Silkworm hit the Sea Island terminal, Kuwait's main oil terminal. It was shut for over a month.
- **Iran, 1988.** US forces put the Sassan and Sirri platforms out of action, about 50,000 barrels a day. Historians count the strike as one reason Iran accepted a ceasefire that summer.

### Fuel was a target for small navies
- **Karachi, 1971.** Indian missile boats fired Styx missiles at the Keamari oil tanks in two raids. Indian accounts say over half of the Karachi area's fuel burned. Sources give 3 to 17 days of fire. Neutral ships stopped calling at Karachi, which became a blockade without a single mine.
- **Syria, 1973.** Israeli missile boats set the tanks at Banias on fire. Air strikes on the Homs refinery and power stations made Syria pull air defences back from the front. The Homs refinery was not fully repaired until 1976.

### Ports and canals carried a whole economy
- **Haiphong, 1972.** About 85% of North Vietnam's imports and all its fuel came by sea. After the mining, imports in June and July fell under half the 1971 rate. Rail from China carried only about one-seventh as much as the sea route in 1971.
- **Suez, 1956.** Egypt sank 21 ships in the canal at Port Said, and the canal stayed shut for about 5 months. Britain's reserves fell $279 million in November, below its $2 billion floor. The US offered support only if Britain withdrew, and Britain announced its withdrawal on the day a $1.3 billion IMF package was agreed.
- **Suez, 1967 to 1975.** The canal was shut for 8 years. 15 ships were trapped. Egypt lost about $250 million a year in tolls, an unconfirmed figure.

### Airfields came back within a day or two
- **NATO's standard** in the 1970s and 1980s was to repair 3 bomb craters in 4 hours.
- **Stanley, 1982.** The first Vulcan raid needed 11 tankers for 1 bomber and made one crater in the runway. Argentine crews had Hercules flights back within 24 to 48 hours.
- **Rephidim, 1973.** The main runway was out for 4 hours, and aircraft used a taxiway within 30 minutes.

### Political limits kept some sites safe
- **Britain, 1982.** Britain ruled out strikes on mainland Argentine bases as "politically provocative and unlikely to produce worthwhile results".
- **Iceland's leverage in the Cod Wars** was not a ship. It was the threat to close the NATO base at Keflavík. Fish made up 75% to 84% of Iceland's exports, so each war was about its economy.

### Water, power and cities
- **Kuwait, 1991.** Iraq destroyed 4 combined power and water plants: 1,634 MW and 138 million gallons of water a day. Desalination gave Kuwait 90% of its drinking water. Crews capped about 750 burning wells in about 7 months.
- **Beirut, 1982.** Israel cut West Beirut's water and power for about 3 days. Criticism from abroad forced Israel to restore them.

### What these cases show for the design
1. **Each nation has one or two points its economy cannot do without.** Losing them hurts far more than losing a frigate.
2. **A loss is rarely total for long.** Nations find another route at part of the old capacity, such as pipelines, a shuttle or rail.
3. **Repair time depends on the kind of site.** A runway takes hours, a terminal weeks, a refinery or canal months, and a destroyed terminal years.
4. **Strikes on civil sites bring outside pressure,** as they did on Israel at Beirut and on Britain at Suez.
5. **Small navies can hit infrastructure.** The Karachi raid used the same Styx boats the mod already sells.

Sources for every figure are listed at the end.

## What Sea Power can do with land targets

These findings come from the game's files and its decompiled scripts (Seapower-Scripts.dll, version 0.9.3).

### Which weapons can hit a fixed site
Each weapon file may carry a `LandAttackCapability`. Without one, a missile cannot be aimed at a land unit, except anti-radiation, laser and TV-guided weapons, which can hit any land unit.

| Weapon | Can hit |
|---|---|
| Exocet MM38, Harpoon, Gabriel, Otomat, Penguin, SS-N-22 | No land targets |
| Styx (SS-N-2, SS-N-2C), HY-2 | Installations near the shore |
| Tomahawk land attack (RGM-109C, UGM-109C), AS-4B Kitchen, AGM-86C | Any installation |
| Maverick, Bullpup, Skipper, AS-7 and other air-to-ground missiles | Any land unit |
| Bombs, such as FAB-500 and Mk 82 | Any land unit |
| Naval guns | No land units, except oil rigs |
| Any anti-ship weapon, including guns | Oil rigs |

- "Near the shore" means the unit stands at most 2.27 m above sea level (`LandUnit.isNearShore`). An oil terminal at the waterline qualifies. A refinery inland does not.
- Ship-launched surface-to-air missiles such as Standard and SA-N-4 are also marked for shore targets, so they can hit sites at the waterline.
- **This links buying to the stakes.** A defender with Styx boats can raid the attacker's terminals. A defender who bought Exocet or Harpoon ships cannot. A hegemon needs Tomahawk-C or aircraft to punish anything on land.

### Infrastructure models in the game
| Kind | Models | Damage points |
|---|---|---|
| Oil terminals | oil_terminal_1 to oil_terminal_3 | 150 to 250 |
| Fuel tanks | tgt_fueltanks_* (6 sizes and colours) | 50 to 110 |
| Refineries | tgt_refinery_small, _2, _3 | 50 |
| Industry | tgt_industry_buildings_1 to _4 | 50 |
| Ammunition depot | tgt_ammo_depot_small | 50 |
| Warehouses | warehouses_1 to _3 | 350 |
| Bridges | civ_tgt_bridge_3_part, _6_part, _arches_6_part | 100 to 200 |
| Offshore rig | civ_spar_rig | 200 |
| Headquarters | nv_headquarters | 350 |
| Communications | civ_comm_buildings | 100 |
| Airbases | airfield_small_1 to wp_airbase_5 | 300 to 800 |
| Real ports | 42 named models, such as port_pg_bandar_abbas | 140 to 420 |

- Fuel tanks, refineries and industry are the weakest at 50 points. A naval base headquarters takes 7 times as much.
- No model stands for a power station, a desalination plant, a city or a canal lock. A city or power station would have to be shown by industry buildings, or exist only in the rules.

### How a site takes damage, and how the mod could read it
- A land unit's damage is the share of its damage points lost (`_landUnitOverallDamage` over `_totalDamagePoints`). Above 99% it is destroyed. The mod can read this share at the end of a visit, as it reads ship damage now.
- Its systems burn and stay burning for a time, which shows the damage in the scene.
- The mod already creates land units during a mission (`createLandUnit` in BattleWatcher.cs). A site the rules know as damaged could be placed with its systems already broken.

### What the game's own AI does with land units
- The task force AI air-strikes any hostile land unit it has a track on (`TaskForceAI.IsValidAirstrikeTarget`).
- It ranks land units last: a radar is 6, any other land unit 7, below every ship (1 to 5). An enemy fleet in sight is struck first.
- The mod's own enemy air staff (EnemyAirStaff.cs) chooses strikes itself, so the rules could send raids at sites without the game's ranking.

### Contact and time jumps
- A time jump ends whenever either side holds a live track on an enemy unit (`BattleWatcher.InContact`). A fixed site both sides know from the start would end every jump.
- The contact test would need to ignore a known fixed site unless a weapon or strike is in flight against it. The check for weapons and strikes in flight is already the test's first line.

## A design that makes infrastructure count

### What a site is
Each side gets a short list of real sites from infrastructure-sites.md: 2 to 4 on its coast. Each site is a campaign unit with:

- a kind: export terminal, port, refinery or fuel store, power or water, city, link (bridge, causeway, ferry, canal)
- a position and a game model
- **one value**: its share of the nation's income, or its weight in the nation's will
- a repair time for its kind
- health from 0 to 1

The value carries the stakes. A small Gulf state's export terminal might carry 60% of its income. A large country's refinery might carry 5%.

### How a site changes each stake
Each change uses a mechanism the rules already have.

1. **Income.** The defender's daily income is now the budget times the trade share. It would become the budget times the sum of its sites' values times their health, then times the trade share. A wrecked terminal cuts income at once.
2. **The attacker's will.** It now falls with ships lost. It would also fall with the value of the attacker's sites lost. A defender could then win as India did at Karachi: by burning fuel and stopping trade, not only by sinking ships.
3. **The attacker's sum before war.** `EstimatedAttackCost` would add what the defender could do to the attacker's sites in the war. A Styx flotilla or a strike squadron in reach of the attacker's terminal would push the war date back. That gives the small nation a cheaper deterrent than matching the fleet.
4. **The attacker's aims.** The plans would measure what their names say:
   - Blockade: the defender's income lost, not days of control of one area.
   - Strike, to punish: the value of sites and ships destroyed together, as at Praying Mantis.
5. **Limits on firing.** Sites inside the enemy's land are behind the existing limit. Lifting it opens them to attack. The cost already exists: outside pressure and angry suppliers. The gain would now be real.
6. **Outside pressure.** A hit on a city, power or water site would add pressure and blame the side that hit it, as a hit on a merchant ship does now (`MerchantHit`, `Blame`).
7. **Support.** The defender's support would rally when its civil sites are hit, as it rallies now for crew lost. Income lost over weeks would wear support down.
8. **A distant power's hosts.** A host whose own sites are hit could withdraw its ports and airfields, as a supplier withdraws basing rights now. Iran's raids on Kuwait aimed at this.

### Repair and other routes
- **Repair times** by kind, from the cases above:

  | Kind | Light damage | Destroyed |
  |---|---|---|
  | Runway | 4 to 48 hours | days |
  | Fuel tanks | weeks | months |
  | Export terminal | 3 to 5 weeks | years |
  | Refinery | months | years |
  | Power or water plant | months | years |
  | Canal blocked by wrecks | 5 months | – |

- **Another route.** A nation that loses its main export point recovers part of the income over time: Iraq reached over half its pre-war exports by pipeline within 7 years. The rules could restore up to a set share of a lost site's value over months. The player could pay to speed it, as a choice in war.

### Peace: protecting sites
The years of peace would gain choices that are not ships:

- place surface-to-air sites and shore batteries to cover a terminal, as shore sites are placed now
- harden a site, raising its damage points
- build a second export route, such as a pipeline, at a price and build time
- store fuel, which keeps ships at sea when the refinery burns

Each costs money that would otherwise buy hulls, which is the game's main trade-off.

### What each side knows
- Both sides know where every fixed site is from the start, as in nearly every naval war and game. Rules contacts now expire after 6 hours, so sites need a separate flag that never expires.
- Neither side knows a site's current damage without a scout over it. A strike on an already wrecked site wastes weapons, as the Argentine dummy craters at Stanley were meant to cause.
- Mobile units, such as missile launchers, stay hidden as now.

### How it would show in the game
The display would be structure only, with no narrative sentences:
- each site as a map symbol in its side's colour, ringed by a health gauge
- the income bar split by site, so a lost terminal shows as a missing piece
- the will gauge with a mark for each site lost
- repair as a time to full health in the site's tooltip

### Places where it matters most
- **Richest:** Shatt al-Arab, Hormuz, Malacca, Panama and the Taiwan Strait. Each has one or two sites that carry a large share of a nation's trade, oil or power.
- **Thinnest:** the Beagle Channel, San Andrés, the Sulu and Celebes Seas, the Spratlys and La Pérouse. Their coasts hold small towns, fishing and little else. These places could keep the current fleet-only war, or put the stake in fishing grounds and island garrisons instead.

## Suggested first step

The smallest change that alters what the player fights for:

1. Add 2 or 3 economic sites to each side in tools/places.py, from infrastructure-sites.md, each with an income share.
2. Make them campaign units with health, behind the existing limits on firing.
3. Count their value in income, in the attacker's will and in `EstimatedAttackCost`.
4. In the tactical view, place each as a stock model known to both sides, carry its damage share back, and leave it out of the contact test.

Water, power, cities, hosts withdrawing and peacetime hardening can follow once the first step plays well.

## Questions to settle

- Should income from sites replace the flat budget, or adjust it? Replacing it makes every map's budget depend on its sites.
- Should the attacker's own sites always be in range? On a distant-power map they are its hosts', not its own.
- How much should civil sites rally the defender against wearing support down? No source puts a number on either.
- Should the computer defender strike the human attacker's sites, and how often?
- Should sites outside the map's box count, such as Kharg, which lies outside the Hormuz box?

## Corrections to infrastructure-discovery.md

- It never asks what the sites are for. It lists airbases and ports, but not how a site would change who wins.
- It does not check which weapons can hit land targets. Most anti-ship missiles in the game cannot, which decides who can strike a site at all.
- It treats sites both sides know as blocking time jumps for the whole war. A contact test that ignores a fixed site until it is attacked avoids this.
- Its 1985 site list covers airfields and ports only. It has no economic, power or water sites.

## Sources

### Sea Power files
- StreamingAssets/original/ammunition: `LandAttackCapability` and `GuidanceType` in each weapon file
- StreamingAssets/original/land_units: `LandUnitSubType` and `DamagePoints` in each model file
- Seapower-Scripts.dll, decompiled: `ObjectBase.MatchesTargetCategory`, `AirStrike`, `LandUnit`, `TaskForceAI.IsValidAirstrikeTarget` and `GetTaskforceBomberEngagePriority`, `AmmunitionParameters`

### Real wars
- Karachi 1971: https://en.wikipedia.org/wiki/Operation_Trident_(1971), https://en.wikipedia.org/wiki/Operation_Python, https://www.dawn.com/news/708855, https://www.dawn.com/news/146250
- Syria 1973: https://en.wikipedia.org/wiki/Second_Battle_of_Latakia, https://www.thecairoreview.com/essays/the-1973-war-and-its-aftermath-the-view-from-damascus/, http://reference.allrefer.com/country-guide-study/syria/syria70.html
- Iraq's terminals and exports: https://en.wikipedia.org/wiki/Operation_Morvarid, https://countrystudies.us/iraq/55.htm, https://archives.mees.com/issues/1116/articles/39998
- Kharg, Sirri and Larak: https://csmonitor.com/1985/1105/okharg.html, https://paperspast.natlib.govt.nz/newspapers/CHP19860902.2.117, https://www.upi.com/Archives/1986/08/12/Iraqi-jets-extend-reach-into-Iran-bomb-tankers/2054322055230/, https://csmonitor.com/1986/1126/ofill26.html
- Tanker War: https://www.usni.org/magazines/proceedings/1988/may/tanker-war, https://digitallibrary.un.org/record/154103/files/S_16877_Add.5-EN.pdf
- Sea Island 1987: https://www.csmonitor.com/1987/1130/omis.html, https://en.wikipedia.org/wiki/Operation_Nimble_Archer
- Praying Mantis: https://archives.mees.com/issues/1232/articles/43251, https://en.wikipedia.org/wiki/Operation_Praying_Mantis
- Falklands: https://en.wikipedia.org/wiki/Operation_Black_Buck, https://www.raf.mod.uk/what-we-do/centre-for-air-and-space-power-studies/aspr/apr-vol21-iss2-4-pdf/
- Haiphong: https://en.wikipedia.org/wiki/Operation_Pocket_Money, https://www.cia.gov/readingroom/node/2055940, https://www.cia.gov/readingroom/node/1599739
- Suez 1956: https://api.parliament.uk/historic-hansard/written-answers/1956/dec/05/suez-canal-1, https://api.parliament.uk/historic-hansard/commons/1956/dec/04/gold-and-dollar-reserves-and-economic, https://www.imf.org/external/pubs/ft/fandd/2001/09/boughton.htm
- Suez 1967 to 1975: https://en.wikipedia.org/wiki/Yellow_Fleet, https://www.atlanticcouncil.org/in-depth-research-reports/issue-brief/a-lifeline-under-threat-why-the-suez-canals-security-matters-for-the-world/
- Cod Wars: https://en.wikipedia.org/wiki/Cod_Wars, https://repository.library.noaa.gov/view/noaa/55648
- Beirut 1982: https://en.wikipedia.org/wiki/Siege_of_Beirut
- Kuwait 1991: https://en.wikipedia.org/wiki/Kuwaiti_oil_fires, https://www.desalination.com/articles/138-mgd-desalted-water-in-kuwait-damage-because-of-iraqi-war, https://www.csis.org/analysis/could-iran-disrupt-gulf-countries-desalinated-water-supplies
- Runway repair: https://apps.dtic.mil/sti/pdfs/ADA128565.pdf, https://apps.dtic.mil/sti/tr/pdf/ADA467547.pdf, https://en.wikipedia.org/wiki/Bardawil_International_Airport
