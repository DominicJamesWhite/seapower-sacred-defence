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

3. After editing the starting fleets in `tools/fleets.csv`, write them into the rules and check each one's cost and crew:

   ```
   python tools/fleets.py
   dotnet run --project src/SacredDefence.Cli -c Release -- fleets
   ```

## Play it in Sea Power

The mod needs Sea Power with Anchor Chain or Keel, as other code mods do.

1. Build and copy the mod into the game:

   ```
   dotnet build src/SacredDefence.Mod -c Release
   ```

   This copies `SacredDefence.dll`, `catalogue.json` and `_info.ini` to `Sea Power_Data\StreamingAssets\SacredDefence`. Pass `-p:SeaPowerDir=...` if the game is not in `D:\SteamLibrary\steamapps\common\Sea Power`.
2. Turn on Sacred Defence in the game's Mods menu, then restart the game.
3. Press NEW CAMPAIGN under SACRED DEFENCE, on the right of the main menu. CONTINUE loads the campaign saved last.
4. On the setup screen, choose:
   - a region: one of 25 real seas, grouped as chokepoints, trade routes, archipelagos and flashpoints;
   - a role: defend as the smaller nation, or attack as the larger neighbour or a distant power;
   - your nation: one of the two invented nations on its coasts, or for a distant power its host;
   - your starting fleet and the opponent's, each $1.5bn, $3bn, $4.5bn, $6bn, $9bn or $12bn, in any pair, with a yearly budget of $400m for each $1.5bn;
   - an alignment: West, East or non-aligned, which sets which suppliers sell to you;
   - "Computer plays both sides", to watch the computer play the defender against the attacker. The defender's ships sail only on XO orders and its aircraft fly only for the Air Staff, so the campaign shows how well those work. Choose the defender's starting navy as usual, then press START and unpause. The campaign jumps a month at a time in peace. In war it lets the game fight while the sides are in contact and jumps a day once contact has been broken for 30 minutes. Pause the game to stop it.

   Press NEXT.
5. Commission your starting navy. Start from a doctrine's fleet in the "Your navy" list and change it, or start from scratch. Press START. The campaign opens as one Sea Power mission, with both navies at their ports and airfields.
6. Play it with the game's own controls. Waypoints, formations, patrols, weapons and the time panel all work as in any mission. Time runs at the game's own speeds. The buttons under the speed buttons jump 24 hours, a week or a month.
7. Use the four buttons at the top of the screen, under the compass. Each opens a window:
   - SHIPYARD has two tabs. BUILDER buys ships, submarines, aircraft and shore sites, and lists what is on order. SECOND-HAND buys hulls that suppliers offer each January. A ship loses 8.4% of its value each year, so an older hull is cheaper. The USSR and China also give a discount, and are paid monthly over 10 years. A used hull arrives due for a refit.
   - STORES orders war stock of missiles and torpedoes, and mines.
   - FLEET renames your ships, sets each unit's crew, puts off or allows its refit, and gives a minelayer its field.
   - GOVERNMENT sets the budget and intelligence spending, and holds the war measures.
8. Let time run. Each 30 days the campaign keeps its accounts, and new ships appear at the home port. A defender's war starts when the opponent decides. An attacker starts it with DECLARE WAR on the GOVERNMENT page. The two sides then turn hostile.
9. Save with the game's own save. Each save keeps a copy of the campaign beside it, and loading the save puts the campaign back as it was.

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
