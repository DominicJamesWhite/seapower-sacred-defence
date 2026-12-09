# Sacred Defence

Sacred Defence is a naval strategy campaign for Sea Power. You run a small nation's navy for years before a war you cannot avoid. You decide what to buy, how to crew it and where to station it. Then the war tests whether you spent well. [DESIGN.md](DESIGN.md) describes the game.

This repository holds the campaign rules, a console app for testing them, and the Sea Power mod.

## Parts

- `src/SacredDefence.Rules`: the campaign rules. It has no game code, so the console app and the mod can both use it.
- `src/SacredDefence.Mod`: the Sea Power mod. It builds the rules into its own DLL.
- `src/SacredDefence.Cli`: the console app. It runs scripted strategies, or lets you play by hand.
- `tools/catalogue.py`: builds `model/catalogue.json`, the list of what a navy can buy. It reads prices from `tools/costs.csv`, build times from `tools/items.csv`, and weapons and sizes from the game's files.
- `tools/research`: the sources behind prices and build times.

## Run it

You need the .NET 8 SDK.

1. Compare the scripted strategies over 500 campaigns each:

   ```
   dotnet run --project src/SacredDefence.Cli -c Release -- sweep 500
   ```

2. Play a campaign by hand. Give a number to replay the same campaign:

   ```
   dotnet run --project src/SacredDefence.Cli -c Release -- play 42
   ```

## Play it in Sea Power

The mod needs Sea Power with Anchor Chain or Keel, as other code mods do.

1. Build and copy the mod into the game:

   ```
   dotnet build src/SacredDefence.Mod -c Release
   ```

   This copies `SacredDefence.dll`, `catalogue.json` and `_info.ini` to `Sea Power_Data\StreamingAssets\SacredDefence`. Pass `-p:SeaPowerDir=...` if the game is not in `D:\SteamLibrary\steamapps\common\Sea Power`.
2. Turn on Sacred Defence in the game's Mods menu, then restart the game.
3. Press SACRED DEFENCE on the right of the main menu. The game's campaign map opens with the theatre's zones drawn on it.
4. Give orders on the map:
   - Select a force, then right-click a zone to send it there. Selecting one of yours opens FLEET with its units.
   - Units start in the reserve of their zone. Tick units in FLEET and press FORM GROUP to make a named group. ADD TICKED puts them in an existing group, and TO RESERVE takes them out.
   - Ticked units can also be sent on their own: tick them, then right-click a zone.
   - FLEET also sets each unit's crew and puts off or allows its refit.
   - SHIPYARD buys ships, aircraft, shore sites and mines, new or second-hand. Suppliers offer used hulls each January. Western sellers price them by age, from 50% of the new price at 10 years old to 5% at 25. The USSR and China charge their new price less a discount, paid monthly over 10 years. A used hull arrives due for a refit.
   - STORES orders war stock of missiles and chooses where mines are laid.
   - GOVERNMENT sets the budget and intelligence spending, shows what intelligence says the neighbour has, and holds the war measures. NEW CAMPAIGN is at the bottom.
5. Press NEXT MONTH, or NEXT DAY in war. The map shows:
   - each side's naval base and airfield;
   - shore sites as dots on the coast, and laid mines. Double-click one to see what it is;
   - your forces in blue, each on its own station, and in war the enemy's ships in red;
   - in war, each zone's outline in the colour of the side that holds it: blue for you, red for the enemy, amber when contested.
6. When fleets meet in war, the clock stops and BATTLES opens. Press FIGHT IN SEA POWER to fight one as a mission, or SETTLE ALL WITHOUT FIGHTING.
7. In the mission, end it from the pause menu when you are done. Back at the main menu, the campaign map opens again with the result.

Only the strait has a map so far. A saved campaign in another theatre is put aside and a new one starts.

What goes into a battle mission:

- Each side's ships and submarines in that zone, 50 nautical miles apart. Units in refit or laid up stay out.
- Crews are Green, Trained or Seasoned by the unit's readiness. The sea state is the campaign's on that day.
- The strait is fought in the Gulf of Oman. The two island maps are fought north-east of the Falklands.

What comes back: which units sank, how damaged each is, and the share of its missiles and torpedoes it has left. Shore sites and aircraft are not in the mission; the campaign's own rules handle them.

The campaign is saved after every order in `campaign.txt`, in the game's data folder under `SacredDefence`.

## Rebuild the catalogue

Run this after changing `tools/costs.csv` or `tools/items.csv`. It needs Python 3 and Sea Power installed:

```
python tools/catalogue.py
```

If the game is not in `D:\SteamLibrary\steamapps\common\Sea Power`, set `SEAPOWER_DIR` to its folder.

## Figures

- Prices and build times are researched, with sources. A figure marked `guess` has no source and should be replaced when one is found.
- Everything in `src/SacredDefence.Rules/Tuning.cs` is a modelling assumption, set so the campaign plays well. None of it is a researched fact.
