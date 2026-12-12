# Infrastructure: what exists and what it raises

Each invented nation has one working airfield, at its home port. This note covers four things:

- what the mod has now
- what Sea Power offers
- what other games and military training settings do
- what real infrastructure stood on each coast in 1985

It ends with the questions these findings raise. It is a discovery note: nothing here has been decided.

## What the mod has now

### Data
- tools/places.py and tools/regions.py list each nation's ports and airfields by hand, from real places. They write src/SacredDefence.Rules/PlaceData.cs.
- Most sides list 2 or 3 ports and 2 airfields. These sides list only one airfield:
  - Hormuz, both sides
  - the Beagle Channel, both sides
  - Gibraltar, side B
  - Bab el-Mandeb, side A
  - Suez and Tiran, side B
  - Panama, side B
  - the Falklands, side B
  - the Korea Strait, side A
  - the Spratlys, side B
- Civil airports come from tools/life.csv, with yearly aircraft movements.
- places.py grows each nation's borders from its ports and airfields as seeds. A new site changes that nation's borders.

### Rules
- The campaign uses only the first port in each nation's list: `Theatre.AttackerPort` and `Theatre.DefenderPort`, in Theatre.cs.
- That port is the home port. Ships refuel, rearm and repair there.
- Aircraft fly from bases listed in `AirBases`, in CampaignBases.cs:
  - the home port
  - bought airbases
  - carriers
  - for the player only, a friendly foreign base while basing rights hold
- No other listed port or airfield has any effect.
- The home port and its airfield are not campaign units. The rules cannot strike them.
- Air strikes in the rules hit only units, such as bought shore sites and airbases.
- A side must find a shore site by search before it can strike it.
- Rules contacts expire after 360 minutes (`Tuning.ContactMinutes`). Nothing stays known.

### The tactical view (BattleMission.cs)
- Each side gets one airfield, the first in its list, as `airfield_small_1`. Its land-based aircraft wait there. Bought airbases and a foreign base with rights also hold aircraft.
- Other listed airfields and ports are not placed.
- Each civil airport becomes a neutral airfield holding airliners. That includes civil airports inside either nation, such as Bandar Abbas and Qeshm.
- The mission sets `LoadBackgroundData=False`, so the game's own ports, cities and airports do not load.
- The mission is rebuilt on each visit. Damage to the home airfield in one visit is gone on the next.
- If the game knocks out an airfield's flight deck, every aircraft aboard is destroyed (`BaseSystem.MakeInoperable` calls `FlightDeck.KillAircraft`). The campaign sees only that aircraft are missing.
- BattleWatcher counts aircraft by side and type, not by base. An aircraft that lands at another friendly field is still counted.

### Other screens
- The setup screen lists every port and airfield of both nations (SetupScreen.cs, `NationCard`).
- Geography.cs files every airfield under the first port's zone, as `Zone.Airfield`. Nothing reads that value.

### What the computer does with sites
- EnemyAirStaff.cs gives a known enemy airfield a fixed worth (`AirfieldWorth`) as a strike target. It strikes what it holds a classified track on.
- BattleWatcher's `InContact` counts any live track on an enemy land unit as contact. While the two sides are in contact, time jumps are disabled.

## What Sea Power offers

### Revealing units
- Stock missions keep units revealed with a trigger:
  - `Action_UnitRevealToTaskforce=Taskforce1|Identify`
  - `Action_UnitRevealTime=-1`
  - `Action_Units=` followed by the unit names
- It appears 24 times in the stock missions, for example in "03 Mind the Gap".
- How the game runs it:
  - A `Generic` condition completes on the first check, so the trigger fires at mission start (`Condition.cs`).
  - The action calls `Utils.RevealContactToObject` and adds the unit to `_unitsToRevealOverride`.
  - `SensorSystemsLink.OnUpdate` reveals the unit again every 1 to 2 seconds while it stays in that list. A time of -1 keeps it there for the whole mission.
- A unit revealed this way always has a live track. Under the current `InContact` test, any revealed enemy site would block time jumps for the whole war.
- `Action_Units` names come from section keys (`ObjectsByPvKey`), so neutral units can be listed too.
- The mod already calls `Utils.RevealContactToObject` to identify airliners (CivilLife.cs, `Identify`).

### Land unit models
There are 197 land unit types in StreamingAssets/original/land_units. Infrastructure among them:

- **Airbases**, with aircraft capacity:
  - airfield_small_1: 48
  - nato_very_small_airbase: 48
  - nato_small_airbase: 60
  - wp_airbase_1 to wp_airbase_5: 48 to 96
  - wp_large_pvo_airbase: 96
  - is_airbase_keflavik, is_airbase_reykjavik, is_airbase_akureyri and is_airbase_isafjordur: up to 120
- **Oil and fuel:** oil_terminal_1 to oil_terminal_3, tgt_fueltanks_* (small, medium and large), tgt_refinery_small*, civ_spar_rig
- **Industry and storage:** tgt_industry_buildings_1 to tgt_industry_buildings_4, warehouses_1 to warehouses_3, tgt_ammo_depot_small (holds ammunition)
- **Transport and communications:** civ_tgt_bridge_* (3 and 6 parts), civ_comm_buildings, civ_radiostation
- **Military:** nv_headquarters, nv_pt_boats_docks, nv_watchtower, and many radar and missile sites
- **Real ports:** 42 named port models, such as port_pg_bandar_lengeh and port_dover

Only 3 of the 25 places have real port models in or near them:

| Place | Port models |
|---|---|
| Hormuz | Bandar Abbas, Bandar Lengeh, Fujairah, Kish |
| Dover | Dover, Felixstowe, Portsmouth, Weymouth |
| Shatt al-Arab | Bushehr, Umm Qasr, Kuwait, Mina al-Ahmadi, and 4 oil terminals |

### Game data files
- StreamingAssets/original/campaigns holds the game's background data:
  - airports.ini: 48 airports, each with a Role of Civil, MediumMilitary or LargeMilitary, plus Movements and Destinations. Almost all are in the UK, the US and the Pacific.
  - port lists: Persian Gulf, Middle East, Asia, British Isles, India, the Soviet Union and the US Atlantic coast
  - city, installation and scenery lists
  - campaign graphs: sea_points, land_points, air_points and their links
- The game's own dynamic campaign code (CampaignMain.cs, CampaignAirport.cs, CampaignPort.cs) is a prototype. It mostly runs civil traffic from Movements and Destinations.
- Background data uses real nations. It is switched off in the mod's missions.

### Airfield damage in the game
- An airfield's flight deck is a system with its own integrity.
- When the flight deck is made inoperable, the aircraft aboard are killed.
- Each airfield model has an ammunition capacity, for example 1,000,000 points for airfield_small_1.

## Workshop mods

Found on the Steam Workshop for app 1286220. A mission that names a mod's unit type works only for players who have that mod installed. Only one mod below states reuse terms.

- **JNS Strategic Installations** (id 3846319396)
  - 8 airbase sizes, from `jns_highway_strip` (5 aircraft) to `jns_mega_hub_airport` (200)
  - over 3,100 real installation markers
  - the only pack found that publishes its type names
  - built for game version 0.9.x
- **Buildings and Targets for Missions** (id 3600788156): oil derricks, a refinery, power plants, a government building, bunkers and a floating drydock
- **Cold War: Imperial Japan** (id 3378611818): 8 generic Asian city models
- **Moloti's Coastal Defense Pack** (id 3468051586): era coastal missile launchers and guns
- **plasm@n airbase series:** empty airfields, a helicopter landing zone and an armed oil rig. Some were last updated in December 2024.
- **Naval Combat in Strangereal** (id 3845525588): replaces the whole Earth terrain. Its city files for fictional nations may be reused, according to the author.
- **Not found:** any mod with generic ports or harbours, bridges, or road and rail traffic.

## Other games and military training settings

About 45 titles and settings were checked. Sources are listed in the last section.

### Patterns
- **Placement.** Sites are placed by hand at real places in almost all of them. The exceptions are Shadow Empire and Civilization, which generate maps, and HighFleet and Carrier Command, which use invented maps.
- **Real terrain, invented names.** Military training settings and Arma keep real terrain and coordinates under invented names:
  - the US Army's Decisive Action Training Environment (DATE)
  - NATO's SKOLKAN and OCCASUS
  - Altis, based on Lemnos
  - Chernarus, based on Czech terrain
- **Known sites.** Where fixed sites stand is known from the start in almost every game:
  - None of the naval games makes the player find bases.
  - DEFCON is the clear exception.
  - Pretense hides the contents of enemy zones until scouted.
  - Fog of war usually hides units, and sometimes a site's current state: its damage, stock or aircraft.
- **One number per site drives several rules.**
  - Pacific War: airfield size sets how many aircraft can operate, how fast they are repaired, and whether heavy bombers can use the field. Each turn a port gets repair points equal to port capacity plus shipyard capacity.
  - War on the Sea: base level sets defence, losses and income.
  - Strategic Command: a strength of 0 to 12 sets supply, income and repair.
  - Enemy Engaged: buildings add up to a base efficiency. Below 33% the base is out of action.
  - War in the East 2: each railyard level carries 10,000 tons a turn.
- **Damage and repair.** Damage lowers that number, and repair raises it slowly.
  - Carrier Strike repairs 1 point of airfield damage every 6 hours.
  - Atlantic Fleet port repairs take 2 to 16 turns of about 3.5 days, by ship size and damage.
  - Enemy Engaged rebuilds a tent in about 2 minutes and a badly damaged airbase in 1 to 2 hours.
  - Strategic Command restores 1 strength point per turn.
- **Ports** set repair and resupply. Ships repair only in port in most naval games. In Victoria 3, port capacity limits the whole shipping network.
- **Airfields** set sorties and aircraft capacity. In Carrier Strike, an airfield launches or recovers as many aircraft per turn as its capacity.
- **Economic sites** pay income:
  - Foothold oil fields and factories
  - Antistasi resources ($300 a tick) and factories (+25%)
  - DCS Liberation strike targets
- **Supply sometimes has to travel before it counts:**
  - KP Liberation crates count only in a forward base's storage.
  - Foxhole depots hold 1,000 crates of each item.
  - Pretense moves supply by convoys and cargo aircraft.
  - Carrier Command freezes production on islands cut off from the base.
- **Capture usually costs the loser:**
  - Pacific War destroys supply and factories, and 3/4 of each air group's aircraft.
  - Foxhole divides a captured depot's stock by 4.
  - Antistasi raises the enemy's aggression for 2 to 2.5 hours.
- **Visibility.** Players complain most when site effects are hidden. Examples: Strike Fighters 2, Carrier Command 2, Falcon's supply network.
- **Peacetime building** ties infrastructure to the economy:
  - Victoria 3 ports and naval bases
  - Europa Universalis IV's naval force limit, which grows with coastal development
  - Making History's factory caps

### DATE, the US Army's method for invented countries
- Each country gets the same fixed template, described by political, military, economic, social, information, infrastructure, physical environment and time variables.
- Real terrain and real coordinates are mixed with invented names.
- Its infrastructure chapter for Atropia lists:
  - 36 airports, 4 of them with paved runways over 10,000 ft
  - 1,319 miles of rail
  - the main port's capacity: 6 ships at once, 15,000 forty-foot containers a year and 4 tankers
  - ice that closes the port from November to April
  - 3 oil pipelines and 1 gas pipeline
- Each fact is tied to an operational effect.
- A copy of the manual's text was saved at C:\Users\Shadow\AppData\Local\Temp\claude\s\679590965918\scratchpad\out\date.txt. That folder may be cleared; the source PDF is listed below.

### Single-game details worth keeping
- **Falcon 4:** objectives have priorities, for example airbase 30 and bridge 20. Factory output falls in line with damage. Cutting every runway stops sortie planning.
- **Command: Modern Operations:** a base can be one unit, or parts that can each be hit (runway, access points, shelters, ammunition and fuel). Ground facilities can be set to stay detected.
- **Carrier Strike:** airfield damage scores 10 mission points a level, or 25 at key bases. Winning landings and bombardments shifts the Allied base-building timeline by a month at a time.
- **HighFleet:** cities sell fuel and repairs at different prices. Staying too long risks the city reporting the fleet.
- **Victory at Sea:** sinking a port's supply ships shrinks its defence fleet over time.
- **Harpoon:** the same base appears more than once, once for each owner or situation. Most critical hits on a base repair within 48 hours.

## Real infrastructure in 1985

Sourced lists exist for every side. The most useful additions for the thin sides:

| Side | Sites found |
|---|---|
| Hormuz, Iran | Bandar Abbas air base (27.2183, 56.3778), Bandar Abbas naval base (27.1417, 56.2053), Sirri Island terminal and strip (25.9089, 54.5394), Abu Musa strip (25.8757, 55.0330), Kish (26.5254, 53.9805) |
| Hormuz, Musandam and UAE | Khasab (26.1710, 56.2406), Ras Al Khaimah (25.6135, 55.9388), Sharjah (25.3286, 55.5172), Dubai (25.2498, 55.3710), Al Dhafra (24.2482, 54.5477), Fujairah port (25.1881, 56.3597), Jebel Ali port (25.0113, 55.0612) |
| Gibraltar, Morocco | Tétouan (35.5943, -5.3200), Kenitra air base (34.2989, -6.5958), Sidi Slimane (34.2306, -6.0503), Al Hoceima (35.1771, -3.8395), Larache and Kenitra ports |
| Bab el-Mandeb, Yemen | Taiz (13.6860, 44.1391), Kamaran Island strip (15.3688, 42.6125), Perim Island (12.6665, 43.4079), Al Anad (13.1747, 44.7651), Aden port and airport |
| Suez, Saudi Arabia | Al Wajh airport (26.1986, 36.4764). The coast had little else. |
| Panama, Colombia | Barranquilla (10.8894, -74.7806), Cartagena refinery (10.3150, -75.4972), Coveñas oil terminal (9.4167, -75.7000), ARC Bolívar naval base (about 10.4117, -75.5486) |
| Beagle Channel, Argentina | Río Grande naval air base (-53.7778, -67.7542), the Super Étendard base in 1982 |
| Beagle Channel, Chile | Only Puerto Williams is solid. Punta Arenas (-53.0025, -70.8544) is about 210 km away. |
| Falklands, Britain | RAF Mount Pleasant (-51.8228, -58.4472), opened 12 May 1985, fully working 1 May 1986. Radar heads at Mount Kent and Byron Heights. |
| Korea Strait, South Korea | Gimhae (35.1795, 128.9380), Sacheon (35.0886, 128.0717), Pohang (35.9880, 129.4204), Jinhae naval base (35.1450, 128.6483), Ulsan refinery, Busan port |
| Spratlys, Philippines | Puerto Princesa air base (9.7420, 118.7591), Pag-asa strip on Thitu (11.0515, 114.2839), several island garrisons |

### Current data that does not fit 1985
- **Fujairah airport,** Magan's only airfield, opened in October 1987.
- **Zhanjiang Wuchuan airport,** in life.csv, did not exist. The old Zhanjiang field, Xintang (21.2147, 110.3584), did.
- **Basra International** was probably finished about 1988.
- **New Chitose** opened in 1988. Chitose air base handled civil flights before that.
- **Iran–Iraq war damage:** Khorramshahr port, Basra port, Abadan refinery and Iraq's two offshore oil terminals were wrecked or closed.
- **Not yet open:** Ras Isa terminal (1987), Tanger Med (2007), Nador airport (1999) and Ushuaia's new airport (1995).
- **Recent airport traffic:** life.csv uses today's movements, so some 1985 traffic will differ.

### Gaps in the data
- Coastal radar sites rarely have published positions.
- Some sites have only a town position, or no coordinates at all:
  - Goat Island in Musandam
  - INS Parundu
  - the Aden and Assab refineries
  - Refinería Panamá
  - Korsakov
  - Tanjung Uban

## Questions raised

### What exists
- Which kinds of site would add the most: airbases and ports alone, or also oil terminals, refineries, radar, depots, power stations, headquarters and bridges?
- Should all 50 sides follow one template, as DATE does, or only the thin sides be filled?
- Real place names, or invented names over real places?
- Which year should the data show? Should sites that opened after 1985 go, and should sites wrecked in the Iran–Iraq war start damaged?
- Do civil airports inside a nation belong to that nation, or stay neutral?
- Do third countries' sites belong in the world? Examples: Ceuta and Melilla, Gibraltar, Kuwait, Itu Aba, Tarakan.
- How much would new sites move each nation's grown borders?

### How it appears in the game
- Stock models only, or workshop packs that every player must install?
- Should airbase models match real runway length or role?
- Should real port models be used where they exist (3 places of 25)?

### What the rules could do
- Could the home port and airfield become campaign units that can be struck, with damage carried back from the tactical view?
- When the game destroys every aircraft on a knocked-out airfield, how should the campaign record it?
- Could aircraft be spread across several airfields?
- Could a nation's other ports refuel, rearm or repair ships?
- Would one capacity number per site, lowered by damage and restored by repair, fit the existing rules?
- Could oil and industrial sites pay into the budget?
- Could the player buy or upgrade sites in peace, as with airbases now?
- Could sites change hands, for example on disputed land?

### What is known
- Who knows fixed sites: the player only, or both sides?
- What is known: location only, or also damage and aircraft held?
- Rules contacts expire after 360 minutes. How would the rules hold a contact that never expires?
- If the computer knows the player's airfields, its air staff strikes them as soon as war starts. Is that the intended war opening?
- How should the contact test treat a site both sides know about, so that time jumps still work?
- Is a bought airbase known to the enemy? Mobile sites, such as missile batteries, would stay hidden.

### Showing it to the player
- Where would the player see what each site does, given that hidden effects draw the most complaints in other games?

## Sources

### Sea Power files
- StreamingAssets/original/campaigns/linear-campaign-proto-1/missions/03 Mind the Gap.ini: the reveal triggers
- StreamingAssets/original/land_units: the models and their capacities
- StreamingAssets/original/campaigns: airports.ini and the port lists
- Seapower-Scripts.dll: SceneCreator.LoadTriggers, Trigger, Condition, SensorSystemsLink, BaseSystem.MakeInoperable and CampaignMain

### Other games
- Falcon 4 objectives: https://pmc.editing.wiki/doku.php?id=falcon4%3Acampaign
- DCS Liberation campaigns: https://github.com/dcs-liberation/dcs_liberation/wiki/Custom-Campaigns
- Command: Modern Operations FAQ: https://command.matrixgames.com/?page_id=2920
- War in the Pacific logistics: https://forums.matrixgames.com/viewtopic.php?p=2736468
- Pacific War manual: https://manywords.press/other-stuff/pacific-war/Manual.pdf
- Carrier Strike manual: https://classicreload.com/sites/default/files/Carrier-Strike-South-Pacific-1942-44_Manual_DOS_EN.pdf
- Carrier Command manual: https://gamesdatabase.org/Media/SYSTEM/Commodore_Amiga//Manual/formated/Carrier_Command_-_1988_-_Rainbird_Software.htm
- Atlantic Fleet manual: https://steamcdn-a.akamaihd.net/steam/apps/420440/manuals/AtlanticFleetManual_v102.pdf
- Harpoon Classic 97 manual: https://discmaster.textfiles.com/file/22568/GAMBLERCD29B.BIN/DATA.Z/opmanual.pdf
- HighFleet manual: https://cdn.akamai.steamstatic.com/steam/apps/1434950/manuals/HighFleetManual.pdf
- War on the Sea Pacific Campaign mod: https://steamcommunity.com/app/1280780/discussions/3/3449213285565569138
- Enemy Engaged strategy guide: https://discmaster.textfiles.com/file/23903/CD%20Expert%20n%C2%BA%2037.iso/ComHok/data1.cab/Program_Executable_Files/Strategy/CoHokum/chapter_2.html?html=true
- Foothold: https://www.skywardfm.com/post/dcs-world-understanding-foothold
- Pretense: https://github.com/Dzsek/pretense
- MiG Alley: http://www.combatsim.com/review.php?id=526
- Unity of Command II manual: https://cdn.steamstatic.com/steam/apps/809230/manuals/Manual_-_Unity_of_Command_II_-_Revision_8.pdf
- Strategic Command WWII manual: https://cdn.cloudflare.steamstatic.com/steam/apps/957720/manuals/Strategic_Command_WWII_World_at_War_EBOOK_update.pdf
- War in the East 2 rules: https://dornshuld.chemistry.msstate.edu/rules/wite2/25-0.html
- Supreme Ruler Ultimate manual: https://cdn.akamai.steamstatic.com/steam/apps/314980/manuals/Supreme_Ruler_Ultimate.pdf
- Victoria 3 shipping lanes: https://www.paradoxinteractive.com/games/victoria-3/news/dev-diary-39-shipping-lanes
- Antistasi map markers: https://official-antistasi-community.github.io/A3-Antistasi-Docs/reference_guide/concepts_info/concepts/map_markers.html
- KP Liberation sectors: https://github-wiki-see.page/m/KillahPotatoes/KP-Liberation/wiki/EN_Sectors
- Foxhole storage depots: https://foxhole.wiki.gg/wiki/Storage_Facility

### Military training settings
- DATE v2.2: https://paxsims.wordpress.com/wp-content/uploads/2016/05/312855400-decisive-action-training-enviornment-version-2-2.pdf
- NATO JWC scenario design: https://www.jwc.nato.int/wp-content/uploads/2024/08/20-360_degree_Scenario_Design_and_Development-reduced.pdf

### Workshop mods
- JNS Strategic Installations: https://steamcommunity.com/sharedfiles/filedetails/?id=3846319396
- Buildings and Targets for Missions: https://steamcommunity.com/sharedfiles/filedetails/?id=3600788156
- Cold War: Imperial Japan: https://steamcommunity.com/sharedfiles/filedetails/?id=3378611818
- Moloti's Coastal Defense Pack: https://steamcommunity.com/sharedfiles/filedetails/?id=3468051586

### Real 1985 sites
- Airfield positions and runways: OurAirports data, https://davidmegginson.github.io/ourairports-data/airports.csv
- Other positions: Wikipedia and Wikidata, from each site's own article
- Fujairah airport: https://en.wikipedia.org/wiki/Fujairah_International_Airport
- RAF Mount Pleasant: https://en.wikipedia.org/wiki/RAF_Mount_Pleasant
- Río Grande naval air base: https://es.wikipedia.org/wiki/Base_Aeronaval_Río_Grande
- Korean naval facilities: https://www.globalsecurity.org/military/world/rok/navy-fac.htm
