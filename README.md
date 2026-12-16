# Sacred Defence

Sacred Defence is a naval strategy campaign for *Sea Power*. You run a nation's navy for years before a war you cannot avoid. You decide what to buy, how to crew it, what munitions to stock and where to station it. Then the war plays out in *Sea Power* with what you bought.

See [DESIGN.md](DESIGN.md) for the game design and [LIMITS.md](LIMITS.md) for known limits.

## Playing in Sea Power

The mod needs *Sea Power* with Anchor Chain or Keel, as other code mods do, and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) to build from source.

1. Build and copy the mod into the game:

   ```bash
   dotnet build src/SacredDefence.Mod -c Release
   ```

   This copies `SacredDefence.dll`, `catalogue.json` and `_info.ini` to `Sea Power_Data\StreamingAssets\SacredDefence`. Pass `-p:SeaPowerDir=...` if the game is not in `D:\SteamLibrary\steamapps\common\Sea Power`.
2. Turn on **Sacred Defence** in the game's Mods menu, then restart the game.
3. Press **NEW CAMPAIGN** under **SACRED DEFENCE** on the right of the main menu (**CONTINUE** loads the last saved campaign).
4. On the setup screen, choose:
   - **Region:** one of 25 real seas, grouped as chokepoints, trade routes, archipelagos and flashpoints.
   - **Role:** defend as the smaller nation, or attack as the larger neighbour or a distant power.
   - **Nation:** one of the two invented nations on its coasts, or the host nation for a distant power.
   - **Starting fleets:** your starting fleet and the opponent's, each $1.5bn, $3bn, $4.5bn, $6bn, $9bn or $12bn in any pair, with a yearly budget of $400m per $1.5bn.
   - **Alignment:** West, East or non-aligned, which sets which suppliers sell to you.
   - **Computer plays both sides:** watch the computer play the defender against the attacker. The defender's ships sail only on XO orders and its aircraft fly only for the Air Staff. In peace the campaign jumps a month at a time; in war it runs while the sides are in contact and jumps a day once contact has been broken for 30 minutes. Pause to stop.
5. On the commission screen, build your starting navy from scratch or start from a doctrine preset and adjust it, then press **START**. The campaign opens as one Sea Power mission with both navies at their ports and airfields.
6. Play with the game's own controls. Waypoints, formations, patrols, weapons and the time panel work as in any mission, with extra buttons under the speed controls to jump 24 hours, a week or a month.
7. Four buttons under the compass open the campaign windows:
   - **SHIPYARD:** **BUILDER** orders ships, submarines, aircraft and shore sites, and lists what is on order. **SECOND-HAND** offers used hulls each January; a ship loses 8.4% of its value each year and arrives due for a refit, and Soviet and Chinese offers include a discount paid monthly over 10 years.
   - **STORES:** orders war stock of missiles, torpedoes and mines.
   - **FLEET:** renames ships, sets crews, defers or allows refits, and assigns minefields to minelayers.
   - **GOVERNMENT:** sets the budget and intelligence spending, holds war measures, and lets an attacker declare war.
8. Every 30 days accounts are settled and finished ships arrive at the home port. A defender's war starts when the opponent decides; an attacker starts it with **DECLARE WAR** on the **GOVERNMENT** page.
9. Save with the game's own save menu. Each save keeps a copy of the campaign beside it, and loading it restores the campaign state. The active campaign is also written after every order to `campaign.txt` under the game's `SacredDefence` data folder.

## Running the console app

Requires the .NET 8 SDK:

```bash
# Compare scripted strategies over 500 campaigns each
dotnet run --project src/SacredDefence.Cli -c Release -- sweep 500

# Play a campaign by hand (give a seed number to replay the same campaign)
dotnet run --project src/SacredDefence.Cli -c Release -- play 42

# After editing tools/fleets.csv, regenerate FleetData.cs and check costs and crews
python tools/fleets.py
dotnet run --project src/SacredDefence.Cli -c Release -- fleets
```

## Layout

- `src/SacredDefence.Rules`: the campaign rules, fleet planner, war staff and world data. No Unity or game references, so both the console app and the mod use it.
- `src/SacredDefence.Mod`: the Sea Power mod. Compiles the rules into its own DLL.
- `src/SacredDefence.Cli`: console runner for scripted sweeps and text play.
- `tools/`: CSV tables and Python scripts that build `model/catalogue.json` and the generated data files in `SacredDefence.Rules`.
- `tools/research/`: sources behind prices, build times, budgets and force mixes.
- `docs/`: design notes on the [tactical campaign](docs/tactical-war.md), [war staff](docs/war-staff.md), [formation planner](docs/formation-planner.md), [computer navies](docs/computer-navies.md), [setup screen](docs/setup-screen.md) and [peacetime tasks](docs/peacetime-tasks.md).

## Rebuilding the catalogue

After editing `tools/costs.csv` or `tools/items.csv`, rebuild `model/catalogue.json` (needs Python 3 and Sea Power installed):

```bash
python tools/catalogue.py
```

If Sea Power is not in `D:\SteamLibrary\steamapps\common\Sea Power`, set `SEAPOWER_DIR` to its folder.

## Figures

- Prices and build times are researched, with sources in `tools/research/`. Anything marked `guess` has no source yet and should be replaced when one is found.
- Everything in [`src/SacredDefence.Rules/Tuning.cs`](src/SacredDefence.Rules/Tuning.cs) is a modelling assumption set so the campaign plays well, not a researched fact.

## License

[MIT](LICENSE)
