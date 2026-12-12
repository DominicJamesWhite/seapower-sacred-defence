"""Build the model's catalogue of things a navy can buy.

    python tools/catalogue.py

Reads three sources and writes model/catalogue.json:

- tools/items.csv: what can be bought, from which supplier, and how long it takes to build.
  A unit with no price in tools/costs.csv gets null and is listed for research.
- tools/costs.csv: what each unit and weapon cost, in the currency and year of the figure.
- The game's own files: what each unit carries, and how big it is.

Prices become today's US dollars at purchasing power parity, as in Seapower Survivors.
A unit's price is its hull plus the missiles and torpedoes in its magazines.

Set SEAPOWER_DIR if the game is not in D:\\SteamLibrary\\steamapps\\common\\Sea Power.
"""
import collections
import csv
import fnmatch
import json
import math
import statistics
import os
import re
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
GAME = Path(os.environ.get("SEAPOWER_DIR", r"D:\SteamLibrary\steamapps\common\Sea Power"))
DATA = GAME / "Sea Power_Data" / "StreamingAssets" / "original"
OUT = REPO / "model" / "catalogue.json"

# US CPI-U, annual average, 1982-84 = 100 (BLS). NOW is October 2026.
NOW = 337.511
CPI = dict(zip(range(1935, 1999), [
    13.7, 13.9, 14.4, 14.1, 13.9, 14.0, 14.7, 16.3, 17.3, 17.6, 18.0, 19.5, 22.3, 24.0, 23.8,
    24.1, 26.0, 26.6, 26.8, 26.9, 26.8, 27.2, 28.1, 28.9, 29.2, 29.6, 29.9, 30.3, 30.6, 31.0, 31.5, 32.5, 33.4, 34.8, 36.7,
    38.8, 40.5, 41.8, 44.4, 49.3, 53.8, 56.9, 60.6, 65.2, 72.6, 82.4, 90.9, 96.5, 99.6, 103.9, 107.6, 109.6, 113.6, 118.3, 124.0,
    130.7, 136.2, 140.3, 144.5, 148.2, 152.4, 156.9, 160.5, 163.0]))

# Local currency per US dollar of the same year at GDP purchasing power parity: Penn World Table 10.01,
# xr * pl_gdpo / pl_gdpo(USA).
PPP = {
    "USD": {y: 1.0 for y in CPI},
    "GBP": dict(zip(range(1950, 1991), [
        0.2279, 0.2309, 0.2439, 0.2458, 0.2480, 0.2552, 0.2617, 0.2628, 0.2655, 0.2674,
        0.2712, 0.2765, 0.2815, 0.2838, 0.2886, 0.2974, 0.2999, 0.2986, 0.2970, 0.2988,
        0.3031, 0.3166, 0.3288, 0.3380, 0.3604, 0.4158, 0.4451, 0.4684, 0.4753, 0.4910,
        0.5212, 0.5385, 0.5521, 0.5680, 0.5837, 0.6040, 0.6316, 0.6559, 0.6846, 0.7145, 0.7423])),
    "JPY": dict(zip(range(1960, 1992), [
        206.6, 222.3, 226.3, 236.5, 246.2, 252.4, 257.7, 264.8, 266.4, 265.2,
        267.8, 263.6, 264.9, 284.4, 314.5, 300.9, 301.6, 297.0, 284.9, 268.4,
        252.7, 248.2, 247.7, 254.1, 260.3, 260.9, 250.4, 241.2, 227.7, 219.5, 213.4, 213.4])),
    "CNY": dict(zip(range(1952, 1991), [
        0.922, 0.976, 1.093, 1.037, 1.061, 1.032, 1.203, 1.349, 1.412, 1.416, 1.245, 1.158, 1.190,
        1.234, 1.261, 1.152, 1.101, 1.069, 1.040, 0.972, 0.999, 0.941, 0.865,
        0.812, 0.789, 0.753, 0.692, 0.678, 0.681, 0.663, 0.632, 0.633, 0.653, 0.695, 0.752, 0.819, 0.927, 1.010, 1.094])),
    "NLG": {1966: 2.538, 1967: 2.549, 1968: 2.519},
    # Germany is in euros in the table; these are marks at the fixed 1.95583 to the euro.
    "DEM": dict(zip(range(1950, 1991), [
        2.7955, 2.8707, 2.9312, 2.8615, 2.8115, 2.7857, 2.7561, 2.7490, 2.7764, 2.7649,
        2.8418, 2.9820, 3.0748, 3.1442, 3.1674, 3.2317, 3.2412, 3.2045, 3.1255, 3.0938,
        3.1571, 3.2240, 3.2125, 3.2339, 3.1844, 3.0394, 2.9684, 2.8780, 2.7789, 2.6795,
        2.6147, 2.5616, 2.5511, 2.5605, 2.5760, 2.5897, 2.4995, 2.4146, 2.3310, 2.2877, 2.2458])),
    # France is in euros in the table; these are francs at the fixed 6.55957 to the euro.
    "FRF": dict(zip(range(1950, 1991), [
        2.6492, 2.9504, 3.2614, 3.2021, 3.1953, 3.2135, 3.2612, 3.3791, 3.6837, 3.8571,
        3.9432, 4.0350, 4.1617, 4.3409, 4.4507, 4.5047, 4.4932, 4.4842, 4.4840, 4.5821,
        4.5771, 4.5776, 4.6490, 4.7376, 4.8627, 5.0064, 5.2398, 5.3396, 5.4274, 5.5162,
        5.6517, 5.9543, 6.4075, 6.9352, 7.3710, 7.7316, 7.7548, 7.7553, 7.6954, 7.6720,
        7.6303])),
}

# Currencies that only ever appear as a buyer paying for a ship built abroad. The buyer's own price level
# says nothing about what the ship cost to build, so these convert at the year's market exchange rate
# instead: local currency per US dollar, Penn World Table 10.01, xr.
MARKET = {
    "ZAR": dict(zip(range(1950, 1991), [
        0.7142, 0.7143, 0.7142, 0.7142, 0.7141, 0.7142, 0.7142, 0.7142, 0.7142, 0.7142,
        0.7143, 0.7143, 0.7143, 0.7143, 0.7143, 0.7143, 0.7143, 0.7143, 0.7143, 0.7143,
        0.7143, 0.7152, 0.7687, 0.6940, 0.6795, 0.7395, 0.8696, 0.8696, 0.8696, 0.8420,
        0.7788, 0.8776, 1.0858, 1.1141, 1.4753, 2.2287, 2.2850, 2.0360, 2.2735, 2.6227, 2.5873])),
    "CHF": dict(zip(range(1950, 1991), [
        4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730,
        4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730, 4.3730,
        4.3730, 4.1339, 3.8192, 3.1648, 2.9792, 2.5813, 2.4996, 2.4035, 1.7880, 1.6627,
        1.6757, 1.9642, 2.0303, 2.0991, 2.3497, 2.4571, 1.7989, 1.4912, 1.4633, 1.6359,
        1.3892])),
    "AUD": dict(zip(range(1950, 1991), [
        0.8932, 0.8931, 0.8929, 0.8930, 0.8931, 0.8930, 0.8930, 0.8931, 0.8931, 0.8930,
        0.8929, 0.8929, 0.8929, 0.8929, 0.8929, 0.8929, 0.8929, 0.8929, 0.8929, 0.8929,
        0.8929, 0.8827, 0.8387, 0.7035, 0.6967, 0.7639, 0.8183, 0.9018, 0.8737, 0.8946,
        0.8782, 0.8702, 0.9859, 1.1100, 1.1395, 1.4319, 1.4960, 1.4282, 1.2799, 1.2646,
        1.2811])),
}
# The Australian pound, used until 1966, was worth two Australian dollars.
MARKET["AUP"] = {y: r / 2 for y, r in MARKET["AUD"].items()}
# Soviet roubles per dollar at GDP level, from the UN's 1990 comparison moved back by Maddison's real GDP per head.
ROUBLE = [(1950, 0.85), (1955, 0.85), (1960, 0.97), (1962, 0.99), (1965, 0.94), (1970, 0.91), (1973, 0.82), (1975, 0.72),
          (1980, 0.56), (1985, 0.50), (1987, 0.47), (1989, 0.48), (1990, 0.50)]
PPP["SUR"] = {}
for (y0, r0), (y1, r1) in zip(ROUBLE, ROUBLE[1:]):
    for y in range(y0, y1 + 1):
        PPP["SUR"][y] = r0 + (r1 - r0) * (y - y0) / (y1 - y0)

# Weapon classes the model counts. A torpedo counts as anti-ship when a submarine carries it.
CLASSES = ("antiship", "antiair", "antisub")
# Months from order to keel-laying, added to a build time measured from keel-laying. Soviet and Chinese order
# dates are not published, so this comes from Western ships: the median over the first hull of 13 orders
# (Kaman class, Leander, Amazon, Sheffield and Kidd) is 11.5 months, from 3 to 19. A modelling assumption.
ORDER_TO_KEEL_MONTHS = 12
# The year an aircraft's dated weapons resolve to, when its loadout gives no date of its own. A modelling choice
# in the middle of the 1960-1985 era, towards its end so that the era's main missiles are in service.
LOADOUT_YEAR = 1980
AIR_KINDS = ("strike", "fighter", "patrol", "aew", "helicopter")
# A minefield in the model is this many of the game's one contact mine, priced as sea_mine in costs.csv.
MINES_PER_FIELD = 50
# Ground crew for each aircraft, counted with its aircrew. A modern US carrier air wing has about 1,500 people for
# 74 to 78 aircraft: about 19 each (worked out, tools/research/crews.md). No figure for the era was found.
GROUND_CREW_PER_AIRCRAFT = 19
# Hours each aircraft flies a year, for its running cost. A guess: the NATO minimum for a combat pilot, about 180 hours,
# between Soviet pilots' 100 to 160 and US pilots' 150 to 230 (tools/research/crews.md). No figure per aircraft was found.
FLYING_HOURS_PER_YEAR = 180
# What a shore site, boat or minesweeper costs to run a year beside its people's pay, as a share of its price without
# missiles. A guess: it puts an Aggressive-class minesweeper within 5% of its sourced cost.
SMALL_UPKEEP_SHARE = 0.1
# What one person costs a year in pay, allowances, food and clothing: about 9,500 pounds in the Royal Navy in 1981-82
# (Hansard 9 June 1981, tools/research/running-costs.md).
PERSON_COST = (0.0095, "GBP", 1981)


def today(amount, currency, year):
    """Millions of a currency in a year, as millions of today's dollars."""
    rate = MARKET[currency][year] if currency in MARKET else PPP[currency][year]
    return amount / rate * NOW / CPI[year]


def read_rows(name):
    with open(REPO / "tools" / name, encoding="utf-8", newline="") as f:
        rows = csv.reader(line for line in f if line.strip() and not line.startswith("#"))
        header = next(rows)
        return [dict(zip(header, row)) for row in rows]


def read_costs():
    """Prices by unit and by weapon pattern, and the keys and patterns whose price is a guess."""
    units, weapons, guessed = collections.defaultdict(float), [], set()
    for row in read_rows("costs.csv"):
        dollars = today(float(row["amount"]), row["currency"], int(row["year"]))
        if row["confidence"] == "guess":
            guessed.add(row["key"])
        if row["key"].startswith("w:"):
            weapons.append((row["key"][2:], dollars))
        else:
            units[row["key"]] += dollars
    return units, weapons, guessed


def read_ini(path):
    sections, current = collections.OrderedDict(), None
    for line in path.read_text(encoding="utf-8", errors="replace").splitlines():
        line = re.split(r"\s(#|//)", line)[0].strip()
        if not line or line.startswith(("#", ";", "//")):
            continue
        header = re.match(r"\[(.+?)\]", line)
        if header:
            current = sections.setdefault(header.group(1).strip(), collections.OrderedDict())
        elif current is not None and "=" in line:
            key, value = line.split("=", 1)
            current[key.strip()] = value.strip()
    return sections


def unit_ini(key):
    for folder in ("vessels", "land_units", "aircraft"):
        path = DATA / folder / f"{key}.ini"
        if path.exists():
            return folder, read_ini(path)
    raise FileNotFoundError(key)


_NAMES = {}


def type_abbr(folder, key):
    """The game's type code for a unit, such as DD or FFG, from its English name file. The game shows it in the
    Formation Manager, as "2 x DD, 1 x FFG"."""
    name = {"vessels": "vessel_names", "aircraft": "aircraft_names", "land_units": "land_units_names"}[folder]
    if name not in _NAMES:
        _NAMES[name] = read_ini(DATA / "language_en" / f"{name}.ini")
    return _NAMES[name].get(key, {}).get("Type", "").split(",")[0].strip()


def rounds(sections):
    """What a unit's magazines hold, and what sits in launchers that have none."""
    counts, magazines = collections.Counter(), []
    for name, system in sections.items():
        if not re.fullmatch(r"WeaponSystem\d+", name):
            continue
        magazine = system.get("AssociatedMagazine")
        if magazine:
            if magazine not in magazines:
                magazines.append(magazine)
        elif "Ammunition" in system:
            counts[system["Ammunition"]] += int(re.sub(r"\D", "", system.get("NumberOfContainers", "1")) or 1)
    for magazine in magazines:
        m = sections.get(magazine, {})
        for i in range(1, int(m.get("NumberOfAmmunitionTypes", "1") or 1) + 1):
            if f"Ammunition{i}" in m:
                ammo = m[f"Ammunition{i}"]
                if ammo.startswith("DateBased_"):      # a weapon that depends on the year
                    systems = sections.get("WeaponSystems", {})
                    ammo = _dated(systems.get(ammo, ""), int(systems.get("LoadoutDate_Default", LOADOUT_YEAR)))
                counts[ammo] += int(re.sub(r"\D", "", m.get(f"Ammunition{i}_Count", "0")) or 0)
    return counts


_SENSORS = None


def surface_radar_km(sections):
    """The longest range of any radar the unit carries that can see ships, in km, as the game gives it."""
    global _SENSORS
    if _SENSORS is None:
        _SENSORS = read_ini(DATA / "systems" / "sensors.ini")
    best = 0.0
    for name, system in sections.items():
        if not re.fullmatch(r"SensorSystem\d+", name) or system.get("Type") != "Radar":
            continue
        sensor = _SENSORS.get(system.get("SystemName", ""), {})
        if sensor.get("Role") in ("Surface", "AirAndSurface"):
            best = max(best, float(re.sub(r"[^\d.]", "", sensor.get("MaxRange", "0")) or 0))
    return best


def ammo_type(ammo):
    """The game's Type of a round: Missile, Bomb, Torpedo and so on."""
    path = DATA / "ammunition" / f"{ammo}.ini"
    return read_ini(path).get("General", {}).get("Type", "") if path.exists() else ""


def weapon_class(ammo, submarine, aircraft=False):
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return None, 0.0
    sections = read_ini(path)
    general = sections.get("General", {})
    kind, target = general.get("Type", ""), general.get("TargetType", "")
    # A land-attack missile, such as the Tomahawk TLAM-C, cannot hit a ship.
    if target == "ASuW" and any("Vessel" in s.get("CanNotAttackTypes", "") for s in sections.values()):
        target = ""
    power = float(sections.get("WarheadData", {}).get("Power", "0") or 0)
    if kind == "Torpedo" and submarine:
        return "antiship", power
    if kind in ("Missile", "Torpedo", "ASROC") or (aircraft and kind == "Bomb" and target == "ASuW"):
        return {"ASuW": "antiship", "AAW": "antiair", "ASW": "antisub"}.get(target), power
    return None, power


def weapon_seeker_km(ammo):
    """How far a round's seeker sees, in km, as the game gives it: the longer of its active and passive seeker ranges.
    0 for a round with no seeker, such as an unguided bomb."""
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return 0.0
    num = lambda v: float(re.sub(r"[^\d.]", "", v.split("//")[0]) or 0)
    best = 0.0
    for section in read_ini(path).values():
        for k in ("SeekerActiveRange", "SeekerPassiveRange"):
            if k in section:
                best = max(best, num(section[k]))
    return round(best * 1.852, 1)


def visual_id_km(sections):
    """How far away the game lets a unit be identified by eye, in km: its VisualIdentificationRange, given in nm. A unit
    without one gets the game's own fallback of 15 nm (SimpleObjectParameters.cs)."""
    value = sections.get("SensorData", {}).get("VisualIdentificationRange", "")
    value = re.sub(r"[^\d.]", "", value)
    return round((float(value) if value else 15.0) * 1.852, 1)


def weapon_range_km(ammo):
    """How far a round reaches, in km, as the game gives it: a missile's longest launch range, or a torpedo's run at its
    slowest speed setting."""
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return 0.0
    num = lambda v: float(re.sub(r"[^\d.]", "", v.split("//")[0]) or 0)
    best = 0.0
    for section in read_ini(path).values():
        if "MaxLaunchRange" in section:
            best = max(best, num(section["MaxLaunchRange"]))
        if "SpeedSettingRanges" in section:
            best = max([best] + [num(x) for x in section["SpeedSettingRanges"].split("//")[0].split(",") if x.strip()])
    return round(best * 1.852, 1)


def loadout_rounds(sections, loadout):
    """What an aircraft carries in one of its stock loadouts, with dated weapons resolved as the game does."""
    systems = sections.get("WeaponSystems", {})
    year = int(systems.get(f"LoadoutDate_{loadout}", LOADOUT_YEAR))
    counts = collections.Counter()
    for name, section in sections.items():
        m = re.fullmatch(r"WeaponSystem(\d+)" + re.escape(loadout), name)
        if not m:
            continue
        base = sections.get("WeaponSystem" + m.group(1), {})
        for key, value in section.items():
            if not re.fullmatch(r"Station\d+", key):
                continue
            parts = [p.strip() for p in value.split("|")]
            ammo = parts[0]
            if ammo.startswith("DateBased_"):
                ammo = _dated(systems.get(ammo, ""), year)
            if not ammo:
                continue
            # A station on a multiple rack carries one round for each position the rack lists.
            positions = [x for x in re.split(r"[,|;]", base.get(parts[1] + "Positions", "")) if x.strip()] if len(parts) > 1 else []
            counts[ammo] += max(1, len(positions) // 3)
    if not counts and not any(re.fullmatch(r"WeaponSystem\d+" + re.escape(loadout), n) for n in sections):
        raise KeyError(f"no loadout {loadout}")
    return counts


def _dated(spec, year):
    """The weapon a dated list gives for a year: '0,usn_agm-84a|1983,usn_agm-84c' gives agm-84a before 1983."""
    chosen = ""
    for entry in spec.split("|"):
        if "," not in entry:
            continue
        since, ammo = entry.split(",", 1)
        if int(re.sub(r"\D", "", since) or 0) <= year:
            chosen = ammo.strip()
    return chosen


def cruise_range_km(sections):
    """The game's cruise range for an aircraft, in km. Helicopters give a plain range in nautical miles instead."""
    perf = sections.get("Performance", {})
    cruise = perf.get("SpeedAndRange_Cruise", "")
    if "," not in cruise:
        return float(re.sub(r"[^\d.]", "", sections.get("Physics", {}).get("MaxRange", "0")) or 0) * 1.852
    distance = float(cruise.split(",")[1])
    return distance if perf.get("RangeUnits", "").strip().lower() == "km" else distance * 1.852


# Knots in one Mach at sea level in the standard atmosphere. The game gives most aircraft speeds in Mach.
KNOTS_PER_MACH = 661.5


def aircraft_cruise_knots(sections):
    """An aircraft's cruising speed in knots, from the game's cruise speed (in Mach below 5, otherwise in knots).
    Helicopters give no cruise speed, only a top speed at sea level: that is used, and marked as a guess."""
    cruise = sections.get("Performance", {}).get("SpeedAndRange_Cruise", "")
    if "," in cruise:
        v = float(re.sub(r"[^\d.]", "", cruise.split(",")[0]) or 0)
        return round(v * KNOTS_PER_MACH if v < 5 else v, 1), False
    for system in sections.values():
        if "MaxSpeedAtSeaLevel" in system:
            return float(re.sub(r"[^\d.]", "", system["MaxSpeedAtSeaLevel"].split("//")[0]) or 0), True
    return 0.0, True


def air_radar_km(sections):
    """The longest range of any radar the unit carries that can see aircraft, in km, as the game gives it."""
    surface_radar_km(sections)
    best = 0.0
    for name, system in sections.items():
        if not re.fullmatch(r"SensorSystem\d+", name) or system.get("Type") != "Radar":
            continue
        sensor = _SENSORS.get(system.get("SystemName", ""), {})
        if sensor.get("Role") in ("Air", "AirAndSurface"):
            best = max(best, float(re.sub(r"[^\d.]", "", sensor.get("MaxRange", "0")) or 0))
    return best


def sonar_km(sections):
    """The longest active or passive range of any sonar the unit carries, in km, as the game gives it."""
    surface_radar_km(sections)
    best = 0.0
    for name, system in sections.items():
        if not re.fullmatch(r"SensorSystem\d+", name) or system.get("Type") != "Sonar":
            continue
        sensor = _SENSORS.get(system.get("SystemName", ""), {})
        for key in ("ActiveRange", "PassiveRange"):
            best = max(best, float(re.sub(r"[^\d.]", "", sensor.get(key, "0").split("//")[0]) or 0))
    return best


def _guesses(key, item, sections, guessed):
    """Which of an item's figures are guesses: its price, a weapon's price, or its build time."""
    found = set()
    if key in guessed:
        found.add("price")
    for ammo in rounds(sections):
        for pattern in (g[2:] for g in guessed if g.startswith("w:")):
            if fnmatch.fnmatchcase(ammo, pattern):
                found.add("weapon price")
    if item["measure"] in ("guess", "assumed"):
        found.add("build_months")
    return found


def read_running():
    """Sourced yearly running costs of ships and of aircraft, in millions of today's dollars, and aircraft costs per flying hour, in today's dollars."""
    yearly, hourly, flying = {}, {}, {}
    for row in read_rows("running.csv"):
        dollars = today(float(row["amount"]), row["currency"], int(row["year"]))
        {"year": yearly, "hour": hourly, "air": flying}[row["measure"]][row["key"]] = dollars
    return yearly, hourly, flying


def people(item):
    """People an item needs: its crew, plus ground crew for an aircraft."""
    crew = int(item["crew"]) if item.get("crew") else 0
    return crew + (GROUND_CREW_PER_AIRCRAFT if item["kind"] in AIR_KINDS else 0)


def running_costs(catalogue, rows):
    """
    Each item's yearly running cost, in millions of today's dollars, and whether it is a guess.
    - A ship with a sourced yearly cost uses it.
    - An aircraft with a sourced yearly cost uses it.
    - Any other aircraft: the pay of its people, plus a share of its price: the median of the aircraft with sourced yearly
      costs, or for early warning aircraft the one of those. That is a guess. It is never less than the fuel and parts of
      FLYING_HOURS_PER_YEAR hours, where a cost per hour is sourced: a cost per hour leaves out what does not depend on
      hours flown.
    - Shore missile sites and radars, boats and sweepers: the pay of their people, plus SMALL_UPKEEP_SHARE of their price
      without its missiles.
    - Any other submarine or carrier: its people times the median yearly cost per person of the sourced ones of its kind.
    - Any other ship, or an airbase: its people times the median of all the sourced ships, or the line of best fit
      through the sourced surface ships but carriers, on logarithmic scales, if that is lower. Big crews cost less a head:
      Iowa half what a frigate does. The line is not used for small crews: the smallest ships sourced but one have 184.
    Gives for each (cost, part of it that is pay, whether it is a guess). Pay is PERSON_COST a head, and no more than 70%.
    """
    yearly, hourly, flying = read_running()
    person = today(*PERSON_COST)
    by_key = {c["key"]: c for c in catalogue}
    crew_of = {r["key"]: people(r) for r in rows}
    kind_of = {r["key"]: r["kind"] for r in rows}
    middle = lambda xs: statistics.median(xs)
    ships = [k for k in yearly if crew_of.get(k)]
    per_crew = middle([yearly[k] / crew_of[k] for k in ships])
    per_kind = {kind: middle([yearly[k] / crew_of[k] for k in ships if kind_of[k] == kind]) for kind in ("submarine", "carrier")}
    # Sisters with the same crew and cost count once in the fit.
    fitted = sorted({(crew_of[k], round(yearly[k], 2)) for k in ships if kind_of[k] not in per_kind})
    fit_slope, fit_base = statistics.linear_regression([math.log(n) for n, _ in fitted], [math.log(c) for _, c in fitted])
    share_of = {k: (cost - crew_of[k] * person) / by_key[k]["price"] for k, cost in flying.items()}
    air_share = middle(list(share_of.values()))
    warning_share = middle([s for k, s in share_of.items() if by_key[k]["kind"] == "aew"])
    result = {}
    for r in rows:
        k, n = r["key"], crew_of[r["key"]]
        if r["kind"] == "minefield":
            result[k] = (0.0, False)
        elif k in yearly:
            result[k] = (yearly[k], False)
        elif r["kind"] in AIR_KINDS:
            if k in flying:
                result[k] = (flying[k], False)
                continue
            share = warning_share if r["kind"] == "aew" else air_share
            result[k] = (max((by_key[k]["price"] or 0) * share, hourly.get(k, 0) * FLYING_HOURS_PER_YEAR / 1e6) + n * person, True)
        elif r["kind"] in ("battery", "samsite", "radar", "boat", "sweeper"):
            result[k] = (n * person + SMALL_UPKEEP_SHARE * (by_key[k]["hull"] or 0), True)
        else:
            each = per_kind.get(r["kind"])
            if r["kind"] == "submarine" and by_key[k]["displacement"] > 3000:
                each = max(each, min(yearly[s] for s in ships if kind_of[s] == "submarine") / n)  # none under the cheapest sourced
            cost = n * each if each else min(n * per_crew, math.exp(fit_base) * n ** fit_slope) if n else 0.0
            result[k] = (cost, True)
    return {k: (cost, min(crew_of[k] * person, 0.7 * cost), guess) for k, (cost, guess) in result.items()}


def build_months(item):
    """Months from order to service, or None if no build time was found."""
    if not item["build_months"]:
        return None
    months = int(item["build_months"])
    return months + ORDER_TO_KEEL_MONTHS if item["measure"] == "keel" else months


def weapon_price(ammo, weapons):
    for pattern, dollars in weapons:
        if fnmatch.fnmatchcase(ammo, pattern):
            return dollars
    return None


# Nuclear ships burn no fuel. They keep counting days at sea against endurance_days.
NUCLEAR = {"usn_cvn_enterprise", "usn_cvn_nimitz", "usn_cgn_alaska", "usn_cgn_california", "usn_cgn_long_beach_83", "usn_cgn_virginia", "wp_rkr_kirov", "usn_cgn_long_beach_73"}


def add_fuel(catalogue):
    """
    Each surface ship's published ranges, as [knots, nautical miles] pairs, from tools/fuel.csv.
    A ship with no row takes one point: its endurance at its cruising speed, marked as a guess.
    One point means the shape of its fuel curve is a guess too. tools/research/fuel-and-speed.md gives the rule.
    """
    points = collections.defaultdict(list)
    for row in read_rows("fuel.csv"):
        points[row["key"]].append([float(row["knots"]), float(row["range_nm"])])
    surface = {"boat", "sweeper", "frigate", "destroyer", "cruiser", "carrier", "landing", "supply"}
    for c in catalogue:
        if c["kind"] not in surface or c["key"] in NUCLEAR:
            c["fuel_points"] = []
            continue
        own = sorted(points.get(c["key"], []))
        if not own and c["endurance_days"] and c["cruise_knots"]:
            own = [[c["cruise_knots"], round(c["endurance_days"] * 24 * c["cruise_knots"])]]
            c["guessed"] = sorted(set(c["guessed"]) | {"fuel range"})
        if len(own) == 1:
            c["guessed"] = sorted(set(c["guessed"]) | {"fuel use by speed"})
        c["fuel_points"] = own


def main():
    units, weapons, guessed = read_costs()
    catalogue, problems = [], []
    for item in read_rows("items.csv"):
        key = item["key"]
        if item["kind"] == "minefield":
            mine = units.get("sea_mine")
            price = None if mine is None else round(MINES_PER_FIELD * mine, 2)
            if price is None:
                problems.append("sea_mine: no price")
            catalogue.append({
                "key": key, "name": item["name"], "kind": "minefield", "supplier": item["supplier"],
                "build_months": build_months(item), "hull": price, "armament": 0.0,
                "price": price, "displacement": 0.0,
                "load": {c: 0 for c in CLASSES}, "warhead": {c: 0 for c in CLASSES}, "reload": {c: 0 for c in CLASSES},
                "surface_radar_km": 0.0, "sonar_km": 0.0, "seeker_km": 0.0, "visual_id_km": 0.0, "air_radar_km": 0.0, "cruise_range_km": 0, "overfly": False, "unit_size": None,
                "guessed": sorted(({"price"} if "sea_mine" in guessed else set()) | ({"build_months"} if item["measure"] in ("guess", "assumed") else set())),
            })
            continue
        folder, sections = unit_ini(key)
        submarine = "_ss" in key
        aircraft = item["kind"] in AIR_KINDS
        count = int(item.get("count") or 1)
        load = {c: 0 for c in CLASSES}
        power = {c: 0.0 for c in CLASSES}
        reload = {c: 0.0 for c in CLASSES}
        reach = {c: 0.0 for c in CLASSES}
        seeker = 0.0
        armament = 0.0
        overfly = False
        # A ship or site carries one set of rounds. An aircraft carries the largest load of each class across its
        # stock loadouts, since it flies whichever its mission needs; its price includes its costliest loadout.
        # Anti-ship missiles come first: if any loadout has them, the loadouts of bombs alone do not count.
        carried = [rounds(sections)] if not aircraft else [loadout_rounds(sections, l) for l in item["loadouts"].split("+") if l]
        if aircraft:
            def strikes(counts, bomb):
                return any(weapon_class(a, submarine, True)[0] == "antiship" and (ammo_type(a) == "Bomb") == bomb for a in counts)
            if any(strikes(c, False) for c in carried):
                carried = [c for c in carried if strikes(c, False) or not strikes(c, True)]
        for counts in carried:
            this = {c: [0, 0.0, 0.0] for c in CLASSES}
            cost, bombs, missiles = 0.0, 0, 0
            for ammo, n in counts.items():
                cls, warhead = weapon_class(ammo, submarine, aircraft)
                dollars = weapon_price(ammo, weapons)
                if cls:
                    reach[cls] = max(reach[cls], weapon_range_km(ammo))
                    if cls == "antiship":
                        seeker = max(seeker, weapon_seeker_km(ammo))
                    this[cls][0] += n * count
                    this[cls][1] += n * count * warhead
                    this[cls][2] += n * count * (dollars or 0.0)
                    if dollars is None:
                        problems.append(f"{key}: no price for {ammo}")
                    if cls == "antiship":
                        if ammo_type(ammo) == "Bomb":
                            bombs += n
                        else:
                            missiles += n
                cost += n * count * (dollars or 0.0)
            armament = max(armament, cost)
            for c in CLASSES:
                n, w, d = this[c]
                if n > load[c]:
                    load[c], power[c], reload[c] = n, w, d / n
            if bombs and not missiles:
                overfly = True
        hull = units.get(key)
        if hull is None:
            problems.append(f"{key}: no price")
        displacement = float(sections.get("Physics", {}).get("Displacement", "0") or 0)
        if folder == "land_units":
            displacement = float(sections.get("Physics", {}).get("Mass", "0") or 0)
        catalogue.append({
            "key": key,
            "name": item["name"],
            "kind": item["kind"],
            "type": type_abbr(folder, key),
            "supplier": item["supplier"],
            "build_months": build_months(item),
            "hull": None if hull is None else round(hull, 2),
            "armament": round(armament, 2),
            "price": None if hull is None else round(hull + armament, 2),
            "displacement": displacement,
            "load": load,
            "warhead": {c: round(power[c] / load[c], 1) if load[c] else 0 for c in CLASSES},
            "reload": {c: round(reload[c], 3) for c in CLASSES},
            "range_km": reach,
            "guessed": sorted(_guesses(key, item, sections, guessed)),
            "surface_radar_km": surface_radar_km(sections),
            "sonar_km": sonar_km(sections),
            "seeker_km": seeker,
            "visual_id_km": visual_id_km(sections),
            "air_radar_km": air_radar_km(sections),
            "cruise_range_km": round(cruise_range_km(sections)) if aircraft else 0,
            "overfly": overfly,
            "unit_size": int(item["unit_size"]) if item.get("unit_size") else None,
            "troops": int(item["troops"]) if item.get("troops") else 0,
            "mines": int(item["mines"]) if item.get("mines") else 0,
            "crew": people(item),
            "endurance_days": float(item["endurance_days"]) if item.get("endurance_days") else 0.0,
            "reload_at_sea": item.get("reload_at_sea") == "yes",
            "second_hand": item.get("second_hand") or "",
            "transfers_munitions": item.get("passes_munitions") == "yes",
            "carrier_capable": item.get("carrier_capable") == "yes",
            "air_wing": int(item["air_wing"]) if item.get("air_wing") else 0,
            "beam_m": float(sections.get("General", {}).get("Beam", "0").split("//")[0] or 0),
            "damage_points": float(sections.get("General", {}).get("DamagePoints", "0").split("//")[0] or 0) if folder == "land_units" else 0.0,
            "top_knots": 0.0 if aircraft or folder == "land_units" else float(sections.get("Physics", {}).get("MaxForwardVelocity", "0").split("//")[0] or 0),
            "cruise_knots": aircraft_cruise_knots(sections)[0] if aircraft else float(item["cruise_kn"]) if item.get("cruise_kn") else 0.0,
        })
        if aircraft and aircraft_cruise_knots(sections)[1]:
            catalogue[-1]["guessed"] = sorted(set(catalogue[-1]["guessed"]) | {"cruise speed"})
    rows = read_rows("items.csv")
    for c, (cost, pay, guess) in zip(catalogue, running_costs(catalogue, rows).values()):
        c["running"], c["pay"] = round(cost, 3), round(pay, 3)
        if guess:
            c["guessed"] = sorted(set(c["guessed"]) | {"running cost"})
    # A ship with no sourced cruising speed cruises at the median share of top speed of the sourced ships of its kind.
    shares = collections.defaultdict(list)
    for c, r in zip(catalogue, rows):
        if r.get("cruise_measure") == "source" and c.get("top_knots"):
            shares[c["kind"]].append(c["cruise_knots"] / c["top_knots"])
    every = sorted(x for v in shares.values() for x in v)
    median = lambda xs: sorted(xs)[len(xs) // 2]
    for c, r in zip(catalogue, rows):
        if r.get("cruise_measure") == "guess" and c.get("top_knots"):
            share = median(shares[c["kind"]]) if shares[c["kind"]] else median(every)
            c["cruise_knots"] = round(c["top_knots"] * share, 1)
            c["guessed"] = sorted(set(c["guessed"]) | {"cruise speed"})
    for c, r in zip(catalogue, rows):
        c.setdefault("crew", 0)
        if r.get("crew_measure") == "guess":
            c["guessed"] = sorted(set(c["guessed"]) | {"crew"})
        if r.get("endurance_measure") == "guess":
            c["guessed"] = sorted(set(c["guessed"]) | {"endurance"})
    ages = {r["key"]: r for r in read_rows("ages.csv")}
    for c in catalogue:
        r = ages.get(c["key"])
        c["first_year"], c["last_year"], c["built"] = (int(r[k] or 0) for k in ("first_year", "last_year", "built")) if r else (0, 0, 0)
        c["in_production"] = not r or r["open_1985"] == "yes"
        if r and r["confidence"] == "guess":
            c["guessed"] = sorted(set(c["guessed"]) | {"age"})
        if not r and c["kind"] not in ("battery", "samsite", "radar", "airbase", "airfield", "depot", "docks", "minefield"):
            problems.append(f"{c['key']}: no age")
    add_fuel(catalogue)
    OUT.write_text(json.dumps(catalogue, indent=1), encoding="utf-8", newline="\n")
    print(f"{'':28}{'price':>9}{'months':>7}{'ship':>6}{'air':>5}{'sub':>5}  supplier")
    for c in catalogue:
        print(f"{c['name'][:27]:28}{('$%.1fm' % c['price']) if c['price'] is not None else 'none':>9}{c['build_months'] if c['build_months'] is not None else 'none':>7}{c['load']['antiship']:>6}{c['load']['antiair']:>5}{c['load']['antisub']:>5}  {c['supplier']}{'  guess: ' + ', '.join(c['guessed']) if c['guessed'] else ''}")
    problems += [f"{c['key']}: no build time" for c in catalogue if c["build_months"] is None]
    for p in sorted(set(problems)):
        print("CHECK:", p)
    print(f"\nWrote {OUT}")



if __name__ == "__main__":
    main()
