"""Writes src/SacredDefence.Rules/SiteData.cs: each side's national sites at each place, from tools/sites.csv.

It fails on a place not in tools/places.py, a side other than A or B, an unknown kind, or a site outside the place's box.
It reads each site's model from the game's land units, so the game folder must be there. SEAPOWER_DIR names the game
folder if it is not the default. From each model it writes, as the game loads it (LandUnitLoader):
- its damage points: the damage its destroyed parts must pass, beyond 99%, before the game destroys it;
- its parts: each system with an integrity, such as a hit zone or its control centre, with that integrity times its
  resilience;
- the part each of its target points aims at, where enemies aim their weapons;
- whether it has a radar, which anti-radiation missiles need;
- its footprint: how far the model reaches from its middle (catalogue.footprint_m).
It prints each side's income and will, and flags any outside the bands in sites.csv.

Run: python tools/sites.py
"""
import csv
import os
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from catalogue import footprint_m, read_ini  # noqa: E402
from places import PLACES, cs_string  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "SiteData.cs"
GAME = Path(os.environ.get("SEAPOWER_DIR", r"D:\SteamLibrary\steamapps\common\Sea Power"))
ORIGINAL = GAME / "Sea Power_Data" / "StreamingAssets" / "original"
LAND_UNITS = ORIGINAL / "land_units"
MODULES = ORIGINAL / "systems" / "modules.ini"
KINDS = {"terminal": "Terminal", "port": "Port", "refinery": "Refinery", "fuel": "Fuel", "field": "Field",
         "industry": "Industry", "power": "Power", "water": "Water", "city": "City", "link": "Link"}
# The bands each side's sums should fall in. A design choice, from docs/infrastructure-build-plan.md.
INCOME_BAND = (0.3, 0.7)
WILL_BAND = (0.2, 0.6)


def rows(name="sites.csv"):
    with open(HERE / name, encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def num(s):
    return repr(float(s))


def ini(path):
    """The sections of a game ini file, each a dict of its keys, with comments cut off. Repeated keys keep the first."""
    sections, cur = {}, None
    for line in path.read_text(encoding="utf-8", errors="replace").splitlines():
        line = line.split("//")[0].strip()
        if not line or line.startswith("#"):
            continue
        if line.startswith("[") and "]" in line:
            cur = sections.setdefault(line[1:line.index("]")].strip(), {})
            continue
        if cur is not None and "=" in line:
            k, v = line.split("=", 1)
            cur.setdefault(k.strip(), v.split("#")[0].strip())
    return sections


def model(name, modules):
    """A land unit's damage points, parts, target points and radar, as the game loads them."""
    m = ini(LAND_UNITS / f"{name}.ini")
    parts = []

    def part(section, default_module):
        keys = m.get(section)
        if keys is None:
            return
        module = keys.get("ModuleType", default_module)
        integrity = float(modules.get(module, {}).get("Integrity", 10)) if module else 1.0
        if "Integrity" in keys:
            integrity = float(keys["Integrity"])
        integrity *= float(keys.get("ResilenceModifier", 1))
        # The game never counts a system under 1 as damaged (BaseSystem.SetCurrentDamageType).
        if integrity >= 1:
            parts.append((section, integrity))

    part("ControlSystem", "ControlSystem")
    part("MainPowerSystem", None)
    part("AuxPowerSystem", None)
    for i in range(1, int(m.get("SensorSystems", {}).get("NumberOfSensorSystems", 0)) + 1):
        part(f"SensorSystem{i}", "Default")
    for i in range(1, int(m.get("WeaponSystems", {}).get("NumberOfWeaponSystems", 0) or 0) + 1):
        part(f"WeaponSystem{i}", "Default")
    for i in range(1, int(m.get("HitZones", {}).get("NumberOfHitZones", 0)) + 1):
        part(f"HitZone{i}", "HitZone")
    damage_points = float(m.get("General", {}).get("DamagePoints", -1))
    if damage_points < 0:
        damage_points = sum(x for _, x in parts)
    names = [n for n, _ in parts]
    aims = []
    targeting = m.get("TargetingData", {})
    for i in range(1, int(targeting.get("NumberOfTargetPoints", 0)) + 1):
        systems = targeting.get(f"TargetPointAssociatedSystems{i}") or targeting.get(f"TargetPoint_{i}_AssociatedSystems") or ""
        first = systems.split(",")[0].strip()
        if first in names:
            aims.append(names.index(first))
    radar = any(m.get(f"SensorSystem{i}", {}).get("Type", "").lower() == "radar"
                for i in range(1, int(m.get("SensorSystems", {}).get("NumberOfSensorSystems", 0)) + 1))
    return damage_points, parts, aims, radar


def main():
    boxes = {p["name"]: p["box"] for p in PLACES}
    if not LAND_UNITS.is_dir():
        sys.exit(f"No game folder at {LAND_UNITS}: set SEAPOWER_DIR")
    modules = ini(MODULES)
    models = {}
    out = [
        "// Written by tools/sites.py from tools/sites.csv. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static partial class SiteData",
        "{",
        "    public static readonly SiteRow[] All =",
        "    {",
    ]
    sums = {}
    for r in rows():
        where = f"{r['place']}, {r['name']}"
        if r["place"] not in boxes:
            sys.exit(f"No place {r['place']}")
        if r["side"] not in ("A", "B"):
            sys.exit(f"{where}: side must be A or B, not {r['side']}")
        if r["kind"] not in KINDS:
            sys.exit(f"{where}: no kind {r['kind']}")
        lat, lon = float(r["lat"]), float(r["lon"])
        south, west, north, east = boxes[r["place"]]
        if not (south <= lat <= north and west <= lon <= east):
            sys.exit(f"{where}: outside the place's box")
        if not (LAND_UNITS / f"{r['model']}.ini").exists():
            sys.exit(f"{where}: no land unit {r['model']}")
        if r["model"] not in models:
            models[r["model"]] = model(r["model"], modules)
            if not models[r["model"]][1]:
                sys.exit(f"{where}: land unit {r['model']} has no part that can be destroyed")
        s = sums.setdefault((r["place"], r["side"]), [0, 0.0, 0.0])
        s[0] += 1
        s[1] += float(r["income"])
        s[2] += float(r["will"])
        out.append(f"        new SiteRow {{ Place = {cs_string(r['place'])}, SideA = {'true' if r['side'] == 'A' else 'false'}, "
                   f"Kind = SiteKind.{KINDS[r['kind']]}, Name = {cs_string(r['name'])}, Lat = {num(r['lat'])}, Lon = {num(r['lon'])},")
        out.append(f"                       Income = {num(r['income'])}, Will = {num(r['will'])}, Model = {cs_string(r['model'])}, "
                   f"RepairDays = {num(r['repair_days'])}, RebuildDays = {num(r['rebuild_days'])}, "
                   f"Offshore = {'true' if r['offshore'] == 'yes' else 'false'}, Waterline = {'true' if r['waterline'] == 'yes' else 'false'}, "
                   f"Year = {int(r['year'] or 0)},")
        out.append(f"                       Figure = {cs_string(r['figure'])}, Source = {cs_string(r['source'])} }},")
    out += ["    };", "",
            "    /// <summary>Each site model's damage points, parts, target points, radar and footprint, from the game's land units.</summary>",
            "    public static readonly System.Collections.Generic.Dictionary<string, SiteModel> Models = new()",
            "    {"]
    for name in sorted(models):
        damage_points, parts, aims, radar = models[name]
        part_list = ", ".join(f"new SitePart({cs_string(n)}, {num(x)})" for n, x in parts)
        out.append(f"        [{cs_string(name)}] = new SiteModel {{ DamagePoints = {num(damage_points)}, Radar = {'true' if radar else 'false'}, "
                   f"FootprintM = {num(footprint_m(read_ini(LAND_UNITS / f'{name}.ini')))},")
        out.append(f"            Parts = new[] {{ {part_list} }},")
        out.append(f"            Aims = new int[] {{ {', '.join(str(a) for a in aims)} }} }},")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    for p in PLACES:
        for side in ("A", "B"):
            n, income, will = sums.get((p["name"], side), (0, 0.0, 0.0))
            inside = lambda x, band: band[0] - 1e-9 <= x <= band[1] + 1e-9
            flag = "" if inside(income, INCOME_BAND) and inside(will, WILL_BAND) else "  outside the bands"
            print(f"{p['name']:34} {side}  {n} sites  income {income:.2f}  will {will:.2f}{flag}")
    for name in sorted(models):
        damage_points, parts, aims, radar = models[name]
        print(f"{name:30} {damage_points:6.0f} damage points, {len(parts)} parts of {sum(x for _, x in parts):5.0f}, "
              f"{len(aims)} target points{', radar' if radar else ''}")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
