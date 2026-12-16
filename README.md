# Sacred Defence

**A Cold War naval strategy campaign mod for *Sea Power: Naval Combat in the Missile Age*.**

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 8](https://img.shields.io/badge/.NET-8.0%20%7C%20netstandard2.1-512BD4.svg)](https://dotnet.microsoft.com/)

You run a nation's navy for years before a war you cannot avoid. You decide what to buy, how to crew it, what munitions to stockpile, and where to station it. Then the war plays out in *Sea Power* with what you built—testing whether you spent well, not only whether you fight well.

> *In 1982, an Exocet missile costing about $200,000 sank HMS Sheffield, a destroyer that cost £23m in 1975. That is the kind of trade Sacred Defence is about.*

---

## Highlights

- **25 real-world theatres** — Chokepoints, trade routes, archipelagos, and flashpoints built with game-drawn depths, shipping lanes, civilian traffic, and airways.
- **Play either side** — Defend as a smaller coastal nation against a hostile neighbour, attack as a larger neighbour or distant power, or let the computer play both sides in spectator mode.
- **Researched 1960–1985 equipment** — Ships, submarines, aircraft, shore sites, and weapons use researched real-world prices and build times across West, East, and non-aligned suppliers, including depreciating second-hand hulls.
- **One continuous Sea Power mission** — The entire campaign runs directly in Sea Power's Tactical View. Native waypoints, formations, patrols, weapons, time compression, and saves all work as usual, alongside custom time-jump buttons (24h, week, month) and four campaign management windows.
- **Doctrine-driven AI & War Staff** — Computer navies build whole formations to fit their doctrine and planned war, then fight using a phased war plan, XO ship orders, Air Staff, and tactical controls for aircraft, helicopters, submarines, emissions, and magazines.

---

## Playing in Sea Power

### Requirements

- *Sea Power: Naval Combat in the Missile Age*
- [Anchor Chain](https://github.com/SeaPower-Modding) or Keel (required for code mods)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (to build from source)

### Build & Install

1. Build and deploy the mod into your Sea Power installation:

   ```bash
   dotnet build src/SacredDefence.Mod -c Release
   ```

   This copies `SacredDefence.dll`, `catalogue.json`, and `_info.ini` to `Sea Power_Data\StreamingAssets\SacredDefence`.

   If your game is not installed in `D:\SteamLibrary\steamapps\common\Sea Power`, pass its path:

   ```bash
   dotnet build src/SacredDefence.Mod -c Release -p:SeaPowerDir="C:\Path\To\Sea Power"
   ```

2. Enable **Sacred Defence** in Sea Power's **Mods** menu, then restart the game.

### Starting a Campaign

1. On the main menu, press **NEW CAMPAIGN** under **SACRED DEFENCE** (or **CONTINUE** to resume the last saved campaign).
2. On the **Setup** screen, configure:
   - **Region:** one of 25 real-world seas grouped into chokepoints, trade routes, archipelagos, and flashpoints.
   - **Role:** defend as the smaller nation, or attack as the larger neighbour or a distant power.
   - **Nation:** one of the two invented nations on the region's coasts, or the host nation for a distant power.
   - **Starting fleets:** choose both your starting fleet and your opponent's (`$1.5bn`, `$3bn`, `$4.5bn`, `$6bn`, `$9bn`, or `$12bn` in any pair), with an annual budget of `$400m` per `$1.5bn`.
   - **Alignment:** West, East, or non-aligned—determining which foreign suppliers will sell to you.
   - **Computer plays both sides (optional):** watch the AI defender (running only on XO orders and Air Staff) fight the AI attacker. In peace it jumps a month at a time; in war it runs live during contact and jumps a day once contact is broken for 30 minutes. Pause to stop.
3. On the **Commission** screen, build your starting navy from scratch or start from a doctrine preset and customize it, then press **START**.

### In-Game Controls & Windows

The campaign runs in the Tactical View with all standard Sea Power controls, plus time-jump buttons (24 hours, 1 week, 1 month) under the speed controls and four campaign windows under the compass:

| Window | Purpose |
| :--- | :--- |
| **SHIPYARD** | **BUILDER** orders new ships, submarines, aircraft, and shore sites (and tracks orders in progress). **SECOND-HAND** offers used hulls each January—hulls depreciate 8.4% per year and arrive due for refit; Soviet and Chinese offers include a discount paid monthly over 10 years. |
| **STORES** | Order war stocks of missiles, torpedoes, and naval mines. |
| **FLEET** | Rename ships, assign crews, defer or allow refits, and assign minefields to minelayers. |
| **GOVERNMENT** | Set budgets and intelligence spending, enact war measures, and (as an attacker) declare war. |

Accounts settle and completed ships arrive at your home port every 30 days. Defenders enter war when the opponent decides to strike; attackers start the war via **DECLARE WAR** on the **GOVERNMENT** page.

Use Sea Power's normal save system—each save stores a matching copy of the campaign state alongside it. The active campaign is also saved after every order to `campaign.txt` under the game's `SacredDefence` data folder.

---

## Console App (CLI)

The campaign rules have no Unity or Sea Power dependencies and can be run directly in a terminal with the .NET 8 SDK:

```bash
# Compare scripted strategies across 500 campaigns each
dotnet run --project src/SacredDefence.Cli -c Release -- sweep 500

# Play a campaign interactively (pass a seed number to replay the same campaign)
dotnet run --project src/SacredDefence.Cli -c Release -- play 42

# Check starting fleet costs and crew requirements after editing tools/fleets.csv
python tools/fleets.py
dotnet run --project src/SacredDefence.Cli -c Release -- fleets
```

---

## Repository Structure

| Path | Description |
| :--- | :--- |
| `src/SacredDefence.Rules` | Core campaign rules, fleet planner, war staff, navigation, and generated world/theatre data (`netstandard2.1`, zero game dependencies). |
| `src/SacredDefence.Mod` | The Sea Power mod (Harmony patches, NoesisGUI XAML views, tactical controls, map overlays, and spectator mode). Compiles `SacredDefence.Rules` into a single DLL. |
| `src/SacredDefence.Cli` | Console runner for strategy sweeps, fleet checks, and text-mode play. |
| `model/catalogue.json` | Generated catalogue of purchasable ships, submarines, aircraft, weapons, and shore sites. |
| `tools/` | CSV data tables and Python generators for the catalogue, starting fleets, ports, passages, airways, traffic, and terrain depths. |
| `tools/research/` | Sourced historical research behind equipment prices, build times, budgets, force mixes, and doctrine assumptions. |
| `docs/` | Architecture and design notes for the tactical campaign, fleet planners, war staff, setup screen, and peacetime tasks. |

---

## Rebuilding Data & Catalogue

After editing `tools/costs.csv` or `tools/items.csv`, regenerate `model/catalogue.json` (requires Python 3 and a local Sea Power installation):

```bash
python tools/catalogue.py
```

Set `SEAPOWER_DIR` if Sea Power is not installed in `D:\SteamLibrary\steamapps\common\Sea Power`.

### Note on Figures

- **Researched data:** Prices and build times in `tools/` are researched from historical sources documented in `tools/research/`. Entries marked `guess` lack a source and are intended to be replaced as sources are found.
- **Game balance:** Everything in [`src/SacredDefence.Rules/Tuning.cs`](src/SacredDefence.Rules/Tuning.cs) is a modelling assumption tuned for gameplay, not a researched historical fact.

---

## Documentation

- [DESIGN.md](DESIGN.md) — Core game design, aims, theatres, and rules
- [LIMITS.md](LIMITS.md) — Known engine and mod limits
- [docs/tactical-war.md](docs/tactical-war.md) — Running the campaign in the Tactical View
- [docs/war-staff.md](docs/war-staff.md) — How the computer plans and fights a war
- [docs/formation-planner.md](docs/formation-planner.md) — Formation-based fleet building
- [docs/computer-navies.md](docs/computer-navies.md) — Computer navy construction design
- [docs/setup-screen.md](docs/setup-screen.md) — New campaign setup flow
- [docs/peacetime-tasks.md](docs/peacetime-tasks.md) — Peacetime navy tasks

---

## License

MIT — see [LICENSE](LICENSE).
