# Sacred Defence

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 8](https://img.shields.io/badge/.NET-8.0%20%7C%20netstandard2.1-512BD4.svg)](https://dotnet.microsoft.com/)

A strategic campaign mod for *Sea Power: Naval Combat in the Missile Age*.

Instead of dropping you into a pre-built scenario, Sacred Defence puts you in charge of a Cold War navy years before war breaks out. Budgets are tight, ships take years to build, and munitions are expensive. Whether you're defending a narrow strait with missile boats and mines or trying to force a chokepoint open as a major power, the war is decided as much by how you spent your money in peacetime as by how you fight once shooting starts.

## What's in the campaign

- **25 real theatres** across chokepoints, trade routes, archipelagos, and flashpoints, with terrain depths, shipping traffic, and civilian airways.
- **Play either side:** defend as a smaller coastal state, attack as a larger neighbour or distant power, or toggle **Computer plays both sides** to watch the AI fight itself.
- **1960–1985 equipment** from Western, Eastern, and non-aligned suppliers, with historical build times, new orders, and a yearly second-hand market for older hulls.
- **One continuous mission:** everything runs inside Sea Power's Tactical View using the game's normal orders, time controls, and save system, plus time-jump buttons (24h, week, month) for peacetime.
- **Four campaign windows** under the compass:
  - **Shipyard:** order new ships, submarines, aircraft, and shore sites, or pick up depreciated used hulls each January.
  - **Stores:** stockpile missiles, torpedoes, and naval mines.
  - **Fleet:** rename ships, manage crews and refits, and assign minefields.
  - **Government:** set budgets and intelligence spending, enact war measures, or declare war.

Accounts settle and completed hulls arrive at your home port every 30 days. Defenders wait for the opponent to strike; attackers choose when to declare war.

## Installing

Requires *Sea Power* with Anchor Chain or Keel, and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) to build from source.

1. Build and copy the mod into your game folder:

   ```bash
   dotnet build src/SacredDefence.Mod -c Release
   ```

   Pass `-p:SeaPowerDir="C:\Path\To\Sea Power"` if your install isn't at `D:\SteamLibrary\steamapps\common\Sea Power`.

2. Enable **Sacred Defence** in Sea Power's **Mods** menu and restart the game.
3. Click **NEW CAMPAIGN** under **SACRED DEFENCE** on the main menu (or **CONTINUE** to load your last save).

## Console runner

The rules library has no Unity or Sea Power dependencies and can be run from the terminal for balance sweeps or text-mode play:

```bash
# Run 500 campaigns per scripted strategy
dotnet run --project src/SacredDefence.Cli -c Release -- sweep 500

# Play a campaign in the terminal (pass a seed to replay the same one)
dotnet run --project src/SacredDefence.Cli -c Release -- play 42

# Regenerate starting fleets after editing tools/fleets.csv
python tools/fleets.py
dotnet run --project src/SacredDefence.Cli -c Release -- fleets
```

## Repo layout

- `src/SacredDefence.Rules`: campaign rules, fleet planner, war staff, and world data (`netstandard2.1`).
- `src/SacredDefence.Mod`: Sea Power mod (Harmony patches, UI, tactical controls, map overlays, spectator mode).
- `src/SacredDefence.Cli`: CLI runner for sweeps and text play.
- `model/catalogue.json` & `tools/`: CSV tables and Python scripts that generate the unit catalogue, starting fleets, ports, airways, and depth charts. Run `python tools/catalogue.py` after editing `tools/costs.csv` or `tools/items.csv` (set `SEAPOWER_DIR` if needed).
- `tools/research/`: historical sources behind prices, build times, and force mixes. Values marked `guess` are placeholders; gameplay tuning lives in [`Tuning.cs`](src/SacredDefence.Rules/Tuning.cs).
- `docs/`: design and architecture notes, including [DESIGN.md](DESIGN.md), [LIMITS.md](LIMITS.md), [tactical-war.md](docs/tactical-war.md), [war-staff.md](docs/war-staff.md), and [formation-planner.md](docs/formation-planner.md).

## License

[MIT](LICENSE)
