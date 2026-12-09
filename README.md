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
3. Press SACRED DEFENCE on the right of the main menu.
4. Type orders in the box at the bottom, or use the buttons on the right. Type `help` for the full list.
5. When a day of war has battles, each gets a row. Press FIGHT IN SEA POWER to fight it as a mission, or SETTLE IT FOR ME.
6. In the mission, end it from the pause menu when you are done. Back at the main menu, the campaign screen opens with the result.

What goes into a battle mission:

- Each side's ships and submarines in that zone, 50 nautical miles apart. Units in refit or laid up stay out.
- Crews are Green, Trained or Seasoned by the unit's readiness. The sea state is the campaign's on that day.
- The strait is fought in the Gulf of Oman. The two island maps are fought north-east of the Falklands.

What comes back: which units sank, how damaged each is, and the share of its missiles and torpedoes it has left. Shore sites and aircraft are not in the mission; the campaign's own rules handle them that day.

The campaign is saved after every order in `campaign.txt`, in the game's data folder under `SacredDefence`. NEW CAMPAIGN starts again.

## Rebuild the catalogue

Run this after changing `tools/costs.csv` or `tools/items.csv`. It needs Python 3 and Sea Power installed:

```
python tools/catalogue.py
```

If the game is not in `D:\SteamLibrary\steamapps\common\Sea Power`, set `SEAPOWER_DIR` to its folder.

## Figures

- Prices and build times are researched, with sources. A figure marked `guess` has no source and should be replaced when one is found.
- Everything in `src/SacredDefence.Rules/Tuning.cs` is a modelling assumption, set so the campaign plays well. None of it is a researched fact.
