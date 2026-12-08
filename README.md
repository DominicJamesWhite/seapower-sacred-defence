# Sacred Defence

Sacred Defence is a naval strategy campaign for Sea Power. You run a small nation's navy for years before a war you cannot avoid. You decide what to buy, how to crew it and where to station it. Then the war tests whether you spent well. [DESIGN.md](DESIGN.md) describes the game.

This repository holds the campaign rules and a console app for testing them. The Sea Power mod does not exist yet.

## Parts

- `src/SacredDefence.Rules`: the campaign rules. It has no game code, so the console app and a future mod can both use it.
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

## Rebuild the catalogue

Run this after changing `tools/costs.csv` or `tools/items.csv`. It needs Python 3 and Sea Power installed:

```
python tools/catalogue.py
```

If the game is not in `D:\SteamLibrary\steamapps\common\Sea Power`, set `SEAPOWER_DIR` to its folder.

## Figures

- Prices and build times are researched, with sources. A figure marked `guess` has no source and should be replaced when one is found.
- Everything in `src/SacredDefence.Rules/Tuning.cs` is a modelling assumption, set so the campaign plays well. None of it is a researched fact.
