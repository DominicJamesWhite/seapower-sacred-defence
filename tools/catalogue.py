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
# A minefield in the model is this many of the game's one contact mine, priced as sea_mine in costs.csv.
MINES_PER_FIELD = 50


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
    for folder in ("vessels", "land_units"):
        path = DATA / folder / f"{key}.ini"
        if path.exists():
            return folder, read_ini(path)
    raise FileNotFoundError(key)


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
                counts[m[f"Ammunition{i}"]] += int(re.sub(r"\D", "", m.get(f"Ammunition{i}_Count", "0")) or 0)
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


def weapon_class(ammo, submarine):
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return None, 0.0
    sections = read_ini(path)
    general = sections.get("General", {})
    kind, target = general.get("Type", ""), general.get("TargetType", "")
    power = float(sections.get("WarheadData", {}).get("Power", "0") or 0)
    if kind == "Torpedo" and submarine:
        return "antiship", power
    if kind in ("Missile", "Torpedo", "ASROC"):
        return {"ASuW": "antiship", "AAW": "antiair", "ASW": "antisub"}.get(target), power
    return None, power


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
                "surface_radar_km": 0.0,
                "guessed": sorted(({"price"} if "sea_mine" in guessed else set()) | ({"build_months"} if item["measure"] in ("guess", "assumed") else set())),
            })
            continue
        folder, sections = unit_ini(key)
        submarine = "_ss" in key
        load = {c: 0 for c in CLASSES}
        power = {c: 0.0 for c in CLASSES}
        armament = 0.0
        for ammo, count in rounds(sections).items():
            cls, warhead = weapon_class(ammo, submarine)
            dollars = weapon_price(ammo, weapons)
            if cls:
                load[cls] += count
                power[cls] += count * warhead
                if dollars is None:
                    problems.append(f"{key}: no price for {ammo}")
            armament += count * (dollars or 0.0)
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
            "supplier": item["supplier"],
            "build_months": build_months(item),
            "hull": None if hull is None else round(hull, 2),
            "armament": round(armament, 2),
            "price": None if hull is None else round(hull + armament, 2),
            "displacement": displacement,
            "load": load,
            "warhead": {c: round(power[c] / load[c], 1) if load[c] else 0 for c in CLASSES},
            "reload": {c: round(_reload_cost(key, c, sections, weapons, submarine), 3) for c in CLASSES},
            "guessed": sorted(_guesses(key, item, sections, guessed)),
            "surface_radar_km": surface_radar_km(sections),
        })
    OUT.write_text(json.dumps(catalogue, indent=1), encoding="utf-8", newline="\n")
    print(f"{'':28}{'price':>9}{'months':>7}{'ship':>6}{'air':>5}{'sub':>5}  supplier")
    for c in catalogue:
        print(f"{c['name'][:27]:28}{('$%.1fm' % c['price']) if c['price'] is not None else 'none':>9}{c['build_months'] if c['build_months'] is not None else 'none':>7}{c['load']['antiship']:>6}{c['load']['antiair']:>5}{c['load']['antisub']:>5}  {c['supplier']}{'  guess: ' + ', '.join(c['guessed']) if c['guessed'] else ''}")
    problems += [f"{c['key']}: no build time" for c in catalogue if c["build_months"] is None]
    for p in sorted(set(problems)):
        print("CHECK:", p)
    print(f"\nWrote {OUT}")


def _reload_cost(key, cls, sections, weapons, submarine):
    """Average price of one round of a weapon class: what firing one costs."""
    total = count = 0
    for ammo, n in rounds(sections).items():
        c, _ = weapon_class(ammo, submarine)
        if c == cls:
            total += n * (weapon_price(ammo, weapons) or 0.0)
            count += n
    return total / count if count else 0.0


if __name__ == "__main__":
    main()
