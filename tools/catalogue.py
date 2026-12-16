"""Build the model's catalogue of things a navy can buy.

    python tools/catalogue.py

Reads three sources and writes model/catalogue.json:

- tools/items.csv: what can be bought, from which supplier, and how long it takes to build.
  A unit with no price in tools/costs.csv gets null and is listed for research.
- tools/costs.csv: what each unit and weapon cost, in the currency and year of the figure.
- The game's own files: what each unit carries, and how big it is.

Prices become today's US dollars at purchasing power parity, as in Seapower Survivors.
A unit's price is its hull plus the missiles and torpedoes in its magazines. Bomb racks count as the bombs they hold.

Beyond the weapon classes it gives, from the game's files: torpedoes and anti-ship missiles apart, close-in anti-submarine
weapons, sonar ranges and kinds, a vessel's noise, chaff, decoys, jammers and close-in weapons, the best anti-ship gun,
a separate load for hitting land, an aircraft's bombs per pass, and nuclear power. Nuclear-powered vessels are marked
not for sale: they cannot be ordered during the campaign, but a starting navy may have them.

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
AIR_KINDS = ("strike", "fighter", "patrol", "aew", "helicopter", "ew", "tanker", "transport", "rescue", "trainer")
# Surface ships that are not warships: they sail and burn fuel as ships, but do not fight in groups.
SUPPORT_SHIP_KINDS = ("intelligence", "sealift", "auxiliary", "decoy", "target")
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


# Metres to one unit of length in the game's scene, from its own distance call (Utils, 67.200066).
METRES_PER_UNIT = 67.2


def footprint_m(sections):
    """How far a land unit's model reaches from its middle, in metres: the larger of
    - the corner of a square of its BottomArea;
    - its farthest part, such as a launcher or the end of a runway, from the positions in its file."""
    reach = math.sqrt(_num(sections.get("General", {}).get("BottomArea", "0")) / 2)
    for s in sections.values():
        for key, value in s.items():
            if re.search(r"Position\d*$", key) and value.count(",") == 2:
                x, _, z = (_num(v) for v in value.split(","))
                reach = max(reach, math.hypot(x, z) * METRES_PER_UNIT)
    return round(reach)


def squadrons(key):
    """The game's squadrons of an aircraft type, as [key, name]: those of the type's own nation, or of any other where it
    has none. The name is the one the game shows, less the type's, such as VF-14 'Top Hatters'. An entry with no name of its own is
    left out, as the game uses it for plain markings."""
    path = DATA / "aircraft" / f"{key}_squadrons.ini"
    if not path.exists():
        return []
    entries = read_ini(path)
    if "aircraft_names" not in _NAMES:
        _NAMES["aircraft_names"] = read_ini(DATA / "language_en" / "aircraft_names.ini")
    names = _NAMES["aircraft_names"].get(key, {})
    plain = {names.get(k, "").split(",")[0].strip() for k in ("Default", "NatoDefault")} - {""}
    nation = entries.get("Default", {}).get("Nation", "").strip()
    own, others = [], []
    for n in range(1, int(_num(entries.get("General", {}).get("NumberOfSquadrons", "0"))) + 1):
        section = f"Squadron{n}"
        shown = names.get(section, "").split(",")[0].strip()
        if section not in entries or not shown or shown in plain:
            continue
        (own if entries[section].get("Nation", nation).strip() == nation else others).append([section, shown])
    own, others = own or others, []
    # The words every name of the type starts with are the type's own name, such as MiG-23MLD.
    words = [shown.split() for _, shown in own + others] + [p.split() for p in plain if len(own + others) < 2]
    same = 0
    while words and all(len(w) > same and w[same] == words[0][same] for w in words):
        same += 1
    # Some types have names for several marks, such as P-3B and P-3C: a first word with a figure that several share.
    firsts = collections.Counter(w[same] for w in words if len(w) > same)
    out = []
    for section, shown in own + others:
        rest = shown.split()[same:]
        if len(rest) > 1 and firsts[rest[0]] > 1 and re.match(r"[A-Za-z]+[-.]?\d", rest[0]):
            rest = rest[1:]
        name = " ".join(rest)
        if name and name not in [n for _, n in out]:
            out.append([section, name])
    return out


def plain_squadron(key):
    """The game's key for a type's aircraft with no squadron named: its first, or Default where it has none."""
    path = DATA / "aircraft" / f"{key}_squadrons.ini"
    count = int(_num(read_ini(path).get("General", {}).get("NumberOfSquadrons", "0"))) if path.exists() else 0
    return "Squadron1" if count > 0 else "Default"


def guidance_units(sections, problems):
    """The game's radar units a land launcher needs beside it to guide its missiles: for each radar its weapons name in
    ExternalGuidingSystems, the first land unit of subtype Radar that carries it. The game links a launcher only to such
    a radar in its own task force within ExternalGuidingSystemSearchRadius. Empty for a unit that guides its own."""
    wanted = {n for s in sections.values() for n in s.get("ExternalGuidingSystems", "").split(",") if n}
    found = []
    for name in sorted(wanted):
        for path in sorted((DATA / "land_units").glob("*.ini")):
            other = read_ini(path)
            if other.get("General", {}).get("LandUnitSubType") != "Radar":
                continue
            if any(s.get("Type") == "Radar" and s.get("SystemName") == name for s in other.values()):
                if path.stem not in found:
                    found.append(path.stem)
                break
        else:
            problems.append(f"no radar unit carries {name}, which a launcher needs")
    return found


def unit_ini(key):
    for folder in ("vessels", "land_units", "aircraft"):
        path = DATA / folder / f"{key}.ini"
        if path.exists():
            return folder, read_ini(path) if folder == "aircraft" else with_loadout(read_ini(path))
    raise FileNotFoundError(key)


def chosen_loadout(sections):
    """The fit a unit with several has in the model: the latest of its AvailableLoadouts dated no later than
    LOADOUT_YEAR, or its earliest if all are later. A fit with no date, such as Default beside a dated Late, is the
    base fit, in service before every dated one. A unit with no dates keeps its FallbackLoadout, or Default."""
    systems = sections.get("WeaponSystems", {})
    names = [n.strip() for n in systems.get("AvailableLoadouts", "").split(",") if n.strip()]
    if not names:
        return None
    dated = [(int(re.sub(r"\D", "", systems[f"LoadoutDate_{n}"]) or 0) if f"LoadoutDate_{n}" in systems else 0, n) for n in names]
    if any(f"LoadoutDate_{n}" in systems for n in names):
        before = [d for d in dated if d[0] <= LOADOUT_YEAR]
        return max(before)[1] if before else min(dated)[1]
    fallback = systems.get("FallbackLoadout", "").strip()
    return fallback if fallback in names else "Default" if "Default" in names else names[0]


def with_loadout(sections):
    """A unit's sections as the game fits it for its chosen loadout. Weapon systems written for one loadout, such as
    [WeaponSystem1Default], take the place of [WeaponSystem1]; those of other loadouts go. Sensors the loadout removes
    go too."""
    loadout = chosen_loadout(sections)
    if loadout is None:
        return sections
    names = [n.strip() for n in sections["WeaponSystems"]["AvailableLoadouts"].split(",") if n.strip()]
    out = collections.OrderedDict()
    for name, system in sections.items():
        m = re.fullmatch(r"WeaponSystem(\d+)([A-Za-z_]+)", name)
        if m and m.group(2) in names:
            if m.group(2) == loadout:
                out[f"WeaponSystem{m.group(1)}"] = system
            continue
        if name not in out:
            out[name] = system
    removed = sections["WeaponSystems"].get(f"{loadout}_SensorsToRemove", "")
    for n in (x.strip() for x in removed.split(",")):
        if n.isdigit():
            out.pop(f"SensorSystem{n}", None)
    return out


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
    return unpack(counts)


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


# Sea Power's radar equation (RadarCalculator.BaseMaxDetectionRangeMeter), its wavelengths for each band (Globals) and
# the echo of a raised submarine mast (SensorUtils.calculateTargetReflectionValue): 0.01 m² for each mast in a calm sea.
_WAVELENGTH_M = {"VHF-Band": 1.4989623, "UHF-Band": 0.46121916, "L-Band": 0.19986163, "S-Band": 0.099930815,
                 "C-Band": 0.049965408, "X-Band": 0.033310276, "Ku-Band": 0.019986162, "K-Band": 0.011991698,
                 "Ka-Band": 0.0085654985}
MAST_RCS_M2 = 0.01


def mast_radar_km(sections):
    """How far the unit's radars see a submarine's raised mast in a calm sea, in km: the game's radar equation,
    (peak power × gain² × wavelength² × echo ÷ (least power it detects × (4π)³))^¼, for each radar the game lets see
    periscopes (CanDetectPeriscope), up to its MaxRange. 0 for a unit with none."""
    global _SENSORS
    if _SENSORS is None:
        _SENSORS = read_ini(DATA / "systems" / "sensors.ini")
    floor = _num(_SENSORS.get("RCS", {}).get("MinDetectableReturnPowerRadar", "2E-14"), 2e-14) or 2e-14
    best = 0.0
    for name, system in sections.items():
        if not re.fullmatch(r"SensorSystem\d+", name) or system.get("Type") != "Radar":
            continue
        sensor = _SENSORS.get(system.get("SystemName", ""), {})
        if sensor.get("CanDetectPeriscope", "").lower() != "true":
            continue
        power, gain = _num(sensor.get("PeakPower", "0")), 10 ** (_num(sensor.get("Gain", "0")) / 10)
        wave = _WAVELENGTH_M.get(sensor.get("Frequency", ""), 0.029979244)
        metres = (power * 1000 * gain * gain * wave * wave * MAST_RCS_M2 / (floor * 1000 * (4 * math.pi) ** 3)) ** 0.25
        best = max(best, min(metres / 1000, _num(sensor.get("MaxRange", "0"))))
    return round(best, 1)


def battery(sections):
    """A diesel-electric submarine's battery, from its file, as Sea Power runs it (Submarine.updateCurrentPowerSystemInUse):
    - capacity, discharge_rate and recharge_rate: the BatterySystem's figures;
    - submerged_knots: its top speed submerged, the last of its TelegraphVelocities, or Physics MaxForwardVelocity;
    - snorkel_knots: the fastest it may snorkel (SnorkelMastSystem MaxForwardVelocity);
    - snorkel_db: its noise while its diesels run, the MainPowerSystem's BaseNoise if it gives one, else its own
      BaseNoise plus the plant's AdditionalNoise.
    None for a vessel with no battery."""
    main, aux = sections.get("MainPowerSystem", {}), sections.get("AuxPowerSystem", {})
    name = aux.get("UseBattery") or main.get("UseBattery")
    if not name or name not in sections:
        return None
    b, physics = sections[name], sections.get("Physics", {})
    telegraph = [_num(v) for v in physics.get("TelegraphVelocities", "").split(",") if v.strip()]
    base = _num(sections.get("SensorData", {}).get("BaseNoise", "0"))
    return {"capacity": _num(b.get("Capacity", "10000"), 10000), "discharge_rate": _num(b.get("DischargeRate", "1.75"), 1.75),
            "recharge_rate": _num(b.get("RechargeRate", "1"), 1),
            "submerged_knots": telegraph[-1] if telegraph else max(1.0, _num(physics.get("MaxForwardVelocity", "32"), 32)),
            "snorkel_knots": _num(sections.get("SnorkelMastSystem", {}).get("MaxForwardVelocity", "0")),
            "snorkel_db": _num(main["BaseNoise"]) if "BaseNoise" in main else base + _num(main.get("AdditionalNoise", "0"))}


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


# The game's guidance types that let a round hit any land unit without a LandAttackCapability: anti-radiation (4),
# laser (5) and TV (6). From the comment block in the game's weapon files.
LAND_GUIDANCE = {"4", "5", "6"}
LAND_REACH = ("none", "shore", "any")


def rack_contents(ammo):
    """The round a bomb rack holds, such as usn_mk-82 for the TER usn_ter_mk82_3, or the round itself if it is no rack."""
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return ammo
    sections = read_ini(path)
    if sections.get("General", {}).get("Type", "") != "Container":
        return ammo
    return sections.get("Ammunition", {}).get("Ammunition", "").split("//")[0].strip() or ammo


# The last year of the era. A stock loadout dated after it does not count towards what an aircraft can hit.
ERA_END = 1985


def stock_land_reach(sections, submarine):
    """The best land reach over every stock loadout the game gives an aircraft in the era, whether or not the model flies
    it. The game lets an aircraft fly any of its stock loadouts, so this is what it can hit in the tactical view. The
    loadouts the model lists set only its price and fighting figures."""
    systems = sections.get("WeaponSystems", {})
    best = 0
    for loadout in [l.strip() for l in systems.get("AvailableLoadouts", "").split(",") if l.strip()]:
        if int(systems.get(f"LoadoutDate_{loadout}", 0) or 0) > ERA_END:
            continue
        try:
            counts = loadout_rounds(sections, loadout)
        except KeyError:
            continue
        for a in counts:
            a = rack_contents(a)
            if weapon_class(a, submarine, True)[0] == "antiship" or is_land_attack(a):
                best = max(best, LAND_REACH.index(land_reach(a)))
    return best


def land_reach(ammo):
    """What fixed sites on land a round can hit: "none", "shore" or "any". The game's rule, from the decompiled
    AmmunitionParameters and ObjectBase.MatchesTargetCategory:
    - LandAttackCapability=All, or Installation without ShoreTargetsOnly: any;
    - ShoreTargetsOnly, alone or with Installation: shore, a unit at most 2.27 m above the sea;
    - no LandAttackCapability, but anti-radiation, laser or TV guidance: any;
    - a bomb: any;
    - anything else, guns included: none."""
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return "none"
    sections = read_ini(path)
    general = sections.get("General", {})
    capability = ""
    for section in sections.values():
        if "LandAttackCapability" in section:
            capability = section["LandAttackCapability"]
    flags = {f.strip() for f in capability.split(",") if f.strip()}
    if "All" in flags or ("Installation" in flags and "ShoreTargetsOnly" not in flags):
        return "any"
    if "ShoreTargetsOnly" in flags:
        return "shore"
    if sections.get("Guidance", {}).get("GuidanceType", "") in LAND_GUIDANCE:
        return "any"
    if general.get("Type", "") == "Bomb":
        return "any"
    return "none"


def is_land_attack(ammo):
    """A missile made only for land targets, such as the Tomahawk TLAM-C. weapon_class gives it no class."""
    path = DATA / "ammunition" / f"{ammo}.ini"
    if not path.exists():
        return False
    sections = read_ini(path)
    return (sections.get("General", {}).get("TargetType", "") == "ASuW"
            and any("Vessel" in s.get("CanNotAttackTypes", "") for s in sections.values()))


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


def loadout_systems(sections, loadout):
    """What an aircraft carries in one of its stock loadouts, hardpoint group by hardpoint group, with dated weapons
    resolved and bomb racks unpacked as the game does. Gives for each group (rounds, salvo), where salvo is how many of
    each round the group drops in one pass: the loadout's SalvoFireAmount, or a rack's own (a TER or MER gives 1000,
    so the whole rack falls at once), or 1."""
    systems = sections.get("WeaponSystems", {})
    year = int(systems.get(f"LoadoutDate_{loadout}", LOADOUT_YEAR))
    groups, found = [], False
    for name, section in sections.items():
        m = re.fullmatch(r"WeaponSystem(\d+)" + re.escape(loadout), name)
        if not m:
            continue
        found = True
        base = sections.get("WeaponSystem" + m.group(1), {})
        counts, salvo = collections.Counter(), {}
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
            n = max(1, len(positions) // 3)
            inner, each, rack_salvo = rack(ammo)
            counts[inner] += n * each
            if rack_salvo:
                salvo[inner] = max(salvo.get(inner, 1), rack_salvo)
        for entry in section.get("SalvoFireAmount", "").split("|"):
            if "," in entry:
                ammo, n = entry.split(",", 1)
                if re.sub(r"\D", "", n):
                    salvo[ammo.strip()] = int(re.sub(r"\D", "", n))
        groups.append((counts, salvo))
    if not found:
        raise KeyError(f"no loadout {loadout}")
    return groups


def loadout_rounds(sections, loadout):
    """What an aircraft carries in one of its stock loadouts, with dated weapons resolved and bomb racks unpacked."""
    counts = collections.Counter()
    for c, _ in loadout_systems(sections, loadout):
        counts.update(c)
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


def aircraft_loiter_knots(sections):
    """An aircraft's loiter speed in knots, from the game's SpeedAndRange_Loiter (in Mach below 5, otherwise in knots).
    The game gives loiter the same range as cruise (AircraftLoader), so an aircraft that slows to loiter stays up
    longer on the same fuel. 0 if the game gives none, as for helicopters."""
    loiter = sections.get("Performance", {}).get("SpeedAndRange_Loiter", "")
    if "," not in loiter:
        return 0.0
    v = float(re.sub(r"[^\d.]", "", loiter.split(",")[0]) or 0)
    return round(v * KNOTS_PER_MACH if v < 5 else v, 1)


def carrier_operates(key):
    """The aircraft a carrier's game file says it operates: those in its air group, its supported list and its
    liveries, counting lines the file has commented out, which name types the deck can take but does not carry by
    default."""
    text = (DATA / "vessels" / f"{key}.ini").read_text(encoding="utf-8", errors="replace")
    found = set()
    for m in re.finditer(r"^[#;/\s]*AircraftSupported\s*=\s*([^\r\n]+)", text, re.M):
        found.update(a.strip() for a in re.split(r"[,\s]+", m.group(1).split("//")[0]) if a.strip())
    for m in re.finditer(r"^[#;/\s]*AircraftLivery\s*=\s*([\w.-]+)", text, re.M):
        found.add(m.group(1))
    for m in re.finditer(r"^[#;/\s]*([a-z]+_[\w.-]+)\s*=\s*(?:Squadron|Default)", text, re.M):
        found.add(m.group(1))
    return sorted(a for a in found if (DATA / "aircraft" / f"{a}.ini").exists())


# Kinds of carrier deck, from least to most demanding: a deck takes any aircraft that needs no more than it has.
DECKS = ("helicopter", "short", "catapult")


def aircraft_deck(key):
    """The deck an aircraft needs, from the UnitType in its game file: helicopter, short (VTOL, such as the Sea Harrier
    and Yak-38) or catapult (every other aircraft)."""
    kind = read_ini(DATA / "aircraft" / f"{key}.ini").get("General", {}).get("UnitType", "Aircraft").split("//")[0].strip()
    return {"Helicopter": "helicopter", "VTOL": "short"}.get(kind, "catapult")


def carrier_deck(key):
    """A carrier's deck: the most demanding of those the aircraft it operates need."""
    return max((aircraft_deck(a) for a in carrier_operates(key)), key=DECKS.index, default="helicopter")


# The game's own scores for each unit, which it writes to its cache when it runs (PointValueCalculator, PointValueDump).
CACHE = Path(os.environ.get("SEAPOWER_CACHE", Path(os.environ.get("USERPROFILE", "")) / "AppData" / "LocalLow" / "Triassic Games" / "Sea Power" / "cache"))
SCORE_ROLES = ("aa", "asuw", "asw", "scout", "ew", "land", "hosting")
_SCORES = None
_AA_WEAPONS = None


def escort_station_nm():
    """How far the game's own battle groups place an air-defence escort from the ship it guards, in nautical miles:
    the nearest of the AAWSlots in InstantActionConfig.ini."""
    systems = read_ini(DATA / "InstantActionConfig.ini").get("FormationRules", {})
    slots = [s.split(",") for s in systems.get("AAWSlots", "").split("|") if s]
    return min(float(s[0]) for s in slots) if slots else 0.0


def game_scores(key, aircraft, loadout=None):
    """The game's points value and role scores for a unit, from pointvalues.csv. A ship's row is the fit the model
    gives it, or its only row; an aircraft's is its loadouts combined at its service start. None if the game has not
    scored it."""
    global _SCORES
    if _SCORES is None:
        _SCORES = collections.defaultdict(dict)
        path = CACHE / "pointvalues.csv"
        if path.exists():
            with path.open(encoding="utf-8") as f:
                for row in csv.DictReader(f):
                    _SCORES[row["unit"]][row["loadout"]] = row
    rows = _SCORES.get(key, {})
    order = ("Combined@start", "Combined", "") if aircraft else (loadout or "", "", "Default")
    row = next((rows[k] for k in order if k in rows), next(iter(rows.values()), None))
    if row is None:
        return None
    return {"points": int(float(row["computedCost"])), **{r: round(float(row[r]), 2) for r in SCORE_ROLES}}


def chord_share(range_nm, station_nm, steps=360):
    """The share of an attack's path to a guarded ship that lies within an escort's weapon range, averaged over every
    bearing the attack could come from, as a share of what the guarded ship's own weapon of that range would cover.
    The escort keeps station_nm away. 1 for the guarded ship's own weapons; rises smoothly with range for an escort."""
    if range_nm <= 0:
        return 0.0
    total = 0.0
    for i in range(steps):
        theta = math.pi * (i + 0.5) / steps
        c, s = math.cos(theta), math.sin(theta)
        disc = range_nm ** 2 - (station_nm * s) ** 2
        if disc <= 0:
            continue
        far = station_nm * c + math.sqrt(disc)
        near = max(0.0, station_nm * c - math.sqrt(disc))
        total += max(0.0, far - near)
    return total / steps / range_nm


def escort_cover(key, carried):
    """How much of a unit's air defence also protects a ship it escorts at the game's escort station: each anti-air
    weapon's chord share, weighted by the kills the game gives it against missiles and aircraft (aa_weapons.csv).
    The game lists the weapons of every fit together, so only rounds the unit's chosen fit carries count."""
    global _AA_WEAPONS
    if _AA_WEAPONS is None:
        _AA_WEAPONS = collections.defaultdict(set)
        path = CACHE / "aa_weapons.csv"
        if path.exists():
            with path.open(encoding="utf-8") as f:
                for row in csv.DictReader(f):
                    _AA_WEAPONS[row["unit"]].add((row["ammo"], float(row["salvo"]) + float(row["aircraft"]), float(row["employNmi"])))
    station = escort_station_nm()
    weapons = {w for w in _AA_WEAPONS.get(key, set()) if w[0] in carried}
    weight = sum(k for _, k, _ in weapons)
    if weight <= 0:
        return 0.0
    return round(sum(k * chord_share(r, station) for _, k, r in weapons) / weight, 3)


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


_AMMO = {}


def ammo_ini(ammo):
    """The game's file for a round, read once, or an empty one if there is no such round."""
    if ammo not in _AMMO:
        path = DATA / "ammunition" / f"{ammo}.ini"
        _AMMO[ammo] = read_ini(path) if path.exists() else {}
    return _AMMO[ammo]


def _num(value, default=0.0):
    """A number from a value in the game's files, with any comment and unit cut off."""
    value = re.sub(r"[^\d.\-]", "", str(value).split("//")[0])
    try:
        return float(value)
    except ValueError:
        return default


def rack(ammo):
    """What one station loaded with a round holds: (round, how many, salvo). A bomb rack (Type=Container), such as the
    TER usn_ter_mk82_3, holds NumberOfAttachments of its round, and salvo is its SalvoFireAmount: how many the game drops
    in one pass. Anything else holds one of itself, and salvo is 0 for none given. A pod with no round, such as a jammer,
    stays as it is."""
    sections = ammo_ini(ammo)
    if sections.get("General", {}).get("Type", "") != "Container":
        return ammo, 1, 0
    held = sections.get("Ammunition", {})
    inner = held.get("Ammunition", "").split("//")[0].strip()
    if not inner:
        return ammo, 1, 0
    return inner, int(_num(held.get("NumberOfAttachments", "1"), 1)) or 1, int(_num(held.get("SalvoFireAmount", "1"), 1))


def unpack(counts):
    """Rounds with every bomb rack replaced by the bombs it holds."""
    out = collections.Counter()
    for ammo, n in counts.items():
        inner, each, _ = rack(ammo)
        out[inner] += n * each
    return out


def _systems(sections, kind):
    """The unit's own weapon systems of one game Type, such as Gun or CIWS: (section, its entry in weapons.ini)."""
    global _WEAPONS
    if _WEAPONS is None:
        _WEAPONS = read_ini(DATA / "systems" / "weapons.ini")
    return [(s, _WEAPONS.get(s.get("SystemName", ""), {})) for name, s in sections.items()
            if re.fullmatch(r"WeaponSystem\d+", name) and s.get("Type") == kind]


_WEAPONS = None


def _sensors(sections, kind):
    """The unit's own sensors of one game Type, such as Sonar or ECM: their entries in sensors.ini."""
    surface_radar_km(sections)
    return [_SENSORS.get(s.get("SystemName", ""), {}) for name, s in sections.items()
            if re.fullmatch(r"SensorSystem\d+", name) and s.get("Type") == kind]


def _magazine_rounds(sections, system):
    """The rounds one weapon system fires and how many its magazine holds, with dated weapons resolved."""
    out = collections.Counter()
    magazine = sections.get(system.get("AssociatedMagazine", ""), {})
    weapons = sections.get("WeaponSystems", {})
    for i in range(1, int(_num(magazine.get("NumberOfAmmunitionTypes", "1"), 1)) + 1):
        ammo = magazine.get(f"Ammunition{i}", "")
        if ammo.startswith("DateBased_"):
            ammo = _dated(weapons.get(ammo, ""), int(weapons.get("LoadoutDate_Default", LOADOUT_YEAR)))
        if ammo:
            out[ammo] += int(_num(magazine.get(f"Ammunition{i}_Count", "0")))
    if not magazine and system.get("Ammunition"):
        out[system["Ammunition"]] += 0
    return out


def torpedo_fast_km(ammo):
    """How far a torpedo runs at its fastest speed setting, in km: the shortest of its SpeedSettingRanges, or its
    MaxLaunchRange where it has one speed."""
    best = 0.0
    for section in ammo_ini(ammo).values():
        if "SpeedSettingRanges" in section:
            return round(min(_num(x) for x in section["SpeedSettingRanges"].split(",") if x.strip()) * 1.852, 1)
        if "MaxLaunchRange" in section:
            best = max(best, _num(section["MaxLaunchRange"]))
    return round(best * 1.852, 1)


def kill_chance(ammo):
    """The game's chance that one round hits and kills what it reaches: KillProbability times its launch, seeker and
    warhead reliability, with the game's defaults of 0.5 and 1 (AmmunitionParameters)."""
    s = ammo_ini(ammo)
    guidance = s.get("Guidance", {})
    p = _num(s.get("WarheadData", {}).get("KillProbability", "0.5"), 0.5)
    for k in ("LaunchReliability", "SeekerReliability", "WarheadReliability"):
        p *= _num(guidance.get(k, "1"), 1)
    return p


def anti_countermeasures(ammo):
    """A round's AntiCountermeasuresBonus and AntiJammerBonus. The game takes each from the chance that chaff or a
    decoy spoofs it, or that a jammer jams it. Both default to 1, immune, when the file gives none."""
    guidance = ammo_ini(ammo).get("Guidance", {})
    return _num(guidance.get("AntiCountermeasuresBonus", "1"), 1), _num(guidance.get("AntiJammerBonus", "1"), 1)


def power(ammo):
    return _num(ammo_ini(ammo).get("WarheadData", {}).get("Power", "0"))


def is_radar_homing(ammo):
    """An anti-radiation missile: GuidanceType 4. It homes on a radar, so it hits only sites that have one."""
    return ammo_ini(ammo).get("Guidance", {}).get("GuidanceType", "").strip() == "4"


def group(carried, keep, count):
    """The rounds of one kind across an item's loads. carried is its loads; keep picks the rounds of the kind. The load
    with the most of them counts, as for the weapon classes. Gives its rounds (times count) and those rounds by name."""
    best = collections.Counter()
    for counts in carried:
        these = collections.Counter({a: n for a, n in counts.items() if n and keep(a)})
        if sum(these.values()) > sum(best.values()):
            best = these
    return sum(best.values()) * count, best


def mean(chosen, f):
    """The average of f over the chosen rounds, weighted by how many of each there are. 0 for none."""
    n = sum(chosen.values())
    return round(sum(f(a) * k for a, k in chosen.items()) / n, 3) if n else 0.0


def stick(groups, bombs):
    """Bombs an aircraft drops in one pass: for each hardpoint group, the most of one kind of bomb it releases at
    once, added up over the groups."""
    total = 0
    for counts, salvo in groups:
        total += max((min(n, salvo.get(a, 1)) for a, n in counts.items() if a in bombs), default=0)
    return total


def gun(sections):
    """The unit's best gun for shooting at ships: the one with the most powerful shell that can hit a ship. Gives its
    range in km (the shell's MaxRange), the shell's Power, the shells a minute from every mount firing that shell
    (FireRate times barrels, as WeaponSystemGun does), how many mounts, and how many shells they hold."""
    mounts = []
    for system, record in _systems(sections, "Gun"):
        rate = _num(system.get("FireRate") or record.get("FireRate") or "60", 60) or 60
        sequential = (system.get("FireSequential") or record.get("FireSequential") or "").lower() == "true"
        barrels = 1 if sequential else max(1, int(_num(system.get("NumberOfGuns", "1"), 1)))
        for ammo, shells in _magazine_rounds(sections, system).items():
            general = ammo_ini(ammo).get("General", {})
            if general.get("Type") != "Projectile" or "ASuW" not in (general.get("TargetType"), general.get("SecondaryTargetType")):
                continue
            mounts.append((ammo, rate * barrels, shells))
    if not mounts:
        return {"range_km": 0.0, "power": 0.0, "rounds_per_min": 0, "mounts": 0, "shells": 0}
    best = max({a for a, _, _ in mounts}, key=lambda a: (power(a), _num(ammo_ini(a).get("Physics", {}).get("MaxRange", "0"))))
    mine = [m for m in mounts if m[0] == best]
    return {"range_km": round(_num(ammo_ini(best).get("Physics", {}).get("MaxRange", "0")) / 1000, 1), "power": power(best),
            "rounds_per_min": round(sum(r for _, r, _ in mine)), "mounts": len(mine), "shells": sum(s for _, _, s in mine)}


SONAR_KINDS = {"Hull": "hull", "Towed": "towed", "VDS": "vds", "Dipping": "dipping", "ActiveIntercept": "intercept"}


def sonar_kit(sections):
    """The unit's sonars from the game's sensors.ini: the longest active and passive ranges in km, and their kinds."""
    active = passive = 0.0
    kinds = set()
    for sensor in _sensors(sections, "Sonar"):
        active = max(active, _num(sensor.get("ActiveRange", "0")))
        passive = max(passive, _num(sensor.get("PassiveRange", "0")))
        if sensor.get("Type") in SONAR_KINDS:
            kinds.add(SONAR_KINDS[sensor["Type"]])
    return active, passive, sorted(kinds)


def sonobuoy_km(loads):
    """The longest range of the sonar in any sonobuoy the unit carries in its loads, in km, from sensors.ini."""
    surface_radar_km({})
    best = 0.0
    for counts in loads:
        for ammo in counts:
            s = ammo_ini(ammo)
            if s.get("General", {}).get("Type") != "Sonobuoy":
                continue
            name = next((sec["Sonar"] for sec in s.values() if "Sonar" in sec), "")
            sensor = _SENSORS.get(name, {})
            best = max(best, _num(sensor.get("ActiveRange", "0")), _num(sensor.get("PassiveRange", "0")))
    return best


def noise(sections):
    """What a vessel sounds like to a sonar, from its file: BaseNoise in dB at 1 m, FlowNoise in dB added for each knot,
    and CavitationNoise in dB added once its screws cavitate. SonarContactMath sets the target's noise from these.
    Zeros for a unit with none."""
    data = sections.get("SensorData", {})
    return {k: _num(data.get(f, "0")) for k, f in (("base_db", "BaseNoise"), ("flow_db_per_knot", "FlowNoise"), ("cavitation_db", "CavitationNoise"))}


def soft_kill(sections, aircraft):
    """The unit's defences that turn a missile or torpedo aside, from the game's files.
    - chaff: the best SpoofChance of the chaff it carries. Missile.CalculateHitChance takes the missile's
      AntiCountermeasuresBonus from it.
    - decoy: the best SpoofChance of its noisemakers and towed decoys, against torpedoes.
    - jam: the best JamChance of its defensive jammers (ECM of Type Defensive or Universal; the game's default is 0.15).
      The game takes the missile's AntiJammerBonus from it, when the jammer covers the missile's radar band.
    - ciws: close-in weapon mounts, and the best MissileInterceptChance weapons.ini gives one, as a share. 0 where it
      gives none; weapons.ini calls it the chance to stop a missile with no defence rating."""
    chaff = decoy = 0.0
    towed = {s["Countermeasure"].split("//")[0].strip() for name, s in sections.items()
             if re.fullmatch(r"DecoySystem\d+", name) and s.get("Countermeasure")}
    for ammo in list(rounds(sections)) + sorted(towed):
        s = ammo_ini(ammo)
        kind = s.get("General", {}).get("Type", "")
        spoof = _num(s.get("ECM", {}).get("SpoofChance", "0.3"), 0.3)
        if kind == "Chaff":
            chaff = max(chaff, spoof)
        elif kind in ("Noisemaker", "MOSS") or ammo in towed:
            decoy = max(decoy, spoof)
    jam = max((_num(e.get("JamChance", "0.15"), 0.15) for e in _sensors(sections, "ECM") if e.get("Type") in ("Defensive", "Universal")), default=0.0)
    ciws = [] if aircraft else _systems(sections, "CIWS")  # an aircraft's CIWS is its cannon
    best = max((_num(r.get("MissileInterceptChance", "0")) for _, r in ciws), default=0.0)
    return {"chaff": chaff, "decoy": decoy, "jam": round(jam, 3), "ciws_mounts": len(ciws), "ciws_intercept": round(max(0.0, best) / 100, 3)}


def nuclear(sections):
    """A vessel driven by a reactor: its MainPowerSystem is of Type Nuclear in the game's file."""
    return sections.get("MainPowerSystem", {}).get("Type", "") == "Nuclear"


def land_load(candidates, count, submarine, aircraft, sections):
    """The rounds an item fires at fixed sites on land, apart from its anti-ship load. Only rounds that can hit land
    count: anti-ship and land-attack rounds whose land reach is not none, never torpedoes. Of its loads, the one with
    the best land reach counts, then the one not only of anti-radiation missiles, then the one with the most warhead
    power. In it, anti-radiation missiles drop out when other land rounds are there: they hit only a site with a radar.
    For an aircraft the candidates are every stock loadout of the era, as for land_attack."""
    best, best_key = None, None
    for name, counts, groups in candidates:
        land = {a: n for a, n in counts.items() if n and ammo_type(a) != "Torpedo" and land_reach(a) != "none"
                and (weapon_class(a, submarine, aircraft)[0] == "antiship" or is_land_attack(a))}
        if not land:
            continue
        plain = {a: n for a, n in land.items() if not is_radar_homing(a)}
        radar_only = not plain
        use = land if radar_only else plain
        reach = max(LAND_REACH.index(land_reach(a)) for a in land)
        key = (reach, not radar_only, sum(n * power(a) for a, n in use.items()))
        if best_key is None or key > best_key:
            best, best_key = (name, use, groups, radar_only, reach), key
    if best is None:
        return {"rounds": 0, "inland_rounds": 0, "warhead": 0.0, "range_km": 0.0, "bombs": False, "radar_only": False, "reach": "none", "stick": 0, "loadout": ""}
    name, use, groups, radar_only, reach = best
    bombs = {a for a in use if ammo_type(a) == "Bomb"}
    return {"rounds": sum(use.values()) * count,
            "inland_rounds": sum(n for a, n in use.items() if land_reach(a) == "any") * count, "warhead": round(mean(use, power), 1),
            "range_km": max(weapon_range_km(a) for a in use), "bombs": bool(bombs) and len(bombs) == len(use),
            "radar_only": radar_only, "reach": LAND_REACH[reach], "stick": stick(groups, bombs) * count if groups else 0,
            "loadout": name}


def extras(key, item, sections, carried, listed, count, submarine, aircraft):
    """The figures beyond the weapon classes: torpedoes and anti-ship missiles apart, close-in anti-submarine weapons,
    sonar, noise, soft kill, guns, land attack and nuclear power. carried is the loads the weapon classes use; listed is
    every load the item flies, before anti-ship missiles push out the bombs."""
    torpedo_n, torpedoes = group(carried, lambda a: weapon_class(a, submarine, aircraft)[0] == "antiship" and ammo_type(a) == "Torpedo", count)
    missile_n, missiles = group(carried, lambda a: weapon_class(a, submarine, aircraft)[0] == "antiship" and ammo_type(a) != "Torpedo", count)
    air_n, air = group(carried, lambda a: weapon_class(a, submarine, aircraft)[0] == "antiair", count)
    close_n, close = group(listed, lambda a: ammo_type(a) in ("RBU", "AirDepthCharge"), count)
    active, passive, kinds = sonar_kit(sections)
    out = {
        "torpedo": {"rounds": torpedo_n, "range_km": max((weapon_range_km(a) for a in torpedoes), default=0.0),
                    "range_fast_km": max((torpedo_fast_km(a) for a in torpedoes), default=0.0),
                    "warhead": max((power(a) for a in torpedoes), default=0.0),
                    "anti_cm": mean(torpedoes, lambda a: anti_countermeasures(a)[0])},
        "antiship_missile": {"rounds": missile_n, "range_km": max((weapon_range_km(a) for a in missiles), default=0.0),
                             "warhead": round(mean(missiles, power), 1), "kill": mean(missiles, kill_chance),
                             "anti_cm": mean(missiles, lambda a: anti_countermeasures(a)[0]),
                             "anti_jam": mean(missiles, lambda a: anti_countermeasures(a)[1])},
        "antiair_kill": mean(air, kill_chance),
        "close_antisub": {"rounds": close_n, "range_km": max((weapon_range_km(a) for a in close), default=0.0),
                          "warhead": round(mean(close, power), 1)},
        "sonar_active_km": active, "sonar_passive_km": passive, "sonar_kinds": kinds,
        "noise": noise(sections),
        "soft_kill": soft_kill(sections, aircraft),
        "gun": gun(sections),
        "nuclear": nuclear(sections),
    }
    if aircraft:
        systems = sections.get("WeaponSystems", {})
        stock, groups_of = [], {}
        for loadout in [l.strip() for l in systems.get("AvailableLoadouts", "").split(",") if l.strip()]:
            if int(systems.get(f"LoadoutDate_{loadout}", 0) or 0) > ERA_END:
                continue
            try:
                g = loadout_systems(sections, loadout)
            except KeyError:
                continue
            counts = collections.Counter()
            for c, _ in g:
                counts.update(c)
            stock.append((loadout, counts, g))
            groups_of[loadout] = g
        out["sonobuoy_km"] = sonobuoy_km([c for _, c, _ in stock])
        out["land"] = land_load(stock, count, submarine, aircraft, sections)
        # Bombs in one pass for the anti-ship load, when it is bombs.
        bombs = {a for a in missiles if ammo_type(a) == "Bomb"}
        chosen = [l for l in item["loadouts"].split("+") if l and collections.Counter({a: n for a, n in loadout_rounds(sections, l).items() if a in missiles}) == missiles]
        out["stick"] = stick(groups_of.get(chosen[0], []) if chosen else [], bombs) * count if bombs else 0
    else:
        out["sonobuoy_km"] = sonobuoy_km(carried)
        out["land"] = land_load([("", c, []) for c in carried], count, submarine, aircraft, sections)
        out["stick"] = 0
    return out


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
            # A ballistic-missile submarine costs as an attack submarine of its crew: none has a sourced running cost.
            kind = "submarine" if r["kind"] == "deterrent" else r["kind"]
            each = per_kind.get(kind)
            if kind == "submarine" and by_key[k]["displacement"] > 3000:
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
    surface = {"boat", "sweeper", "frigate", "destroyer", "cruiser", "carrier", "landing", "supply", *SUPPORT_SHIP_KINDS}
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
                "surface_radar_km": 0.0, "sonar_km": 0.0, "seeker_km": 0.0, "visual_id_km": 0.0, "air_radar_km": 0.0, "cruise_range_km": 0, "overfly": False, "land_attack": "none", "unit_size": None,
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
        listed = list(carried)
        # What fixed sites it can hit: the best of the anti-ship and land-attack rounds in any of its loads, bombs included.
        # For an aircraft, every stock loadout of the era counts, not only those listed.
        land = max((LAND_REACH.index(land_reach(a)) for counts in carried for a in counts
                    if weapon_class(a, submarine, aircraft)[0] == "antiship" or is_land_attack(a)), default=0)
        if aircraft:
            land = max(land, stock_land_reach(sections, submarine))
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
            "mast_radar_km": mast_radar_km(sections),
            "battery": battery(sections) if folder == "vessels" else None,
            "sonar_km": sonar_km(sections),
            "seeker_km": seeker,
            "visual_id_km": visual_id_km(sections),
            "air_radar_km": air_radar_km(sections),
            "cruise_range_km": round(cruise_range_km(sections)) if aircraft else 0,
            "overfly": overfly,
            "land_attack": LAND_REACH[land],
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
        catalogue[-1].update(extras(key, item, sections, carried, listed, count, submarine, aircraft))
        catalogue[-1]["count"] = count
        catalogue[-1]["guidance"] = guidance_units(sections, problems) if folder == "land_units" else []
        catalogue[-1]["footprint_m"] = footprint_m(sections) if folder == "land_units" else 0
        catalogue[-1]["air_capacity"] = int(_num(next((s["AircraftCapacity"] for s in sections.values() if "AircraftCapacity" in s), "0"))) if folder == "land_units" else 0
        catalogue[-1]["squadrons"] = squadrons(key) if aircraft else []
        catalogue[-1]["plain_squadron"] = plain_squadron(key) if aircraft else ""
        catalogue[-1]["loiter_knots"] = aircraft_loiter_knots(sections) if aircraft else 0.0
        catalogue[-1]["operates"] = carrier_operates(key) if item["kind"] == "carrier" else []
        catalogue[-1]["deck"] = carrier_deck(key) if item["kind"] == "carrier" else aircraft_deck(key) if aircraft else ""
        scores = game_scores(key, aircraft, None if aircraft else chosen_loadout(read_ini(DATA / folder / f"{key}.ini")))
        if scores is None:
            problems.append(f"{key}: no game scores (run the game once so it writes its cache)")
        catalogue[-1]["scores"] = scores or {"points": 0, **{r: 0.0 for r in SCORE_ROLES}}
        catalogue[-1]["escort_cover"] = escort_cover(key, set(carried[0])) if not aircraft else 0.0
        # No nuclear-powered warship was exported between 1960 and 1985, so none can be ordered during the campaign.
        # A starting navy may still have one.
        catalogue[-1]["for_sale"] = not catalogue[-1]["nuclear"]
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
