"""Writes src/SacredDefence.Rules/FleetData.cs: the hand-made starting navies, from tools/fleets.csv.

Each row is one fleet: a doctrine, a bloc, the starting value it is made for, its units and a note. Units are written as
"count key", separated by semicolons, such as "4 wp_ss_foxtrot; 12 wp_mig-23mld". Lines starting with # are comments.

The script stops with an error if a key is not in model/catalogue.json, or if a class is not sold by the fleet's bloc.
Run "sacred fleets" afterwards to check each fleet's cost, crew and running cost against its starting value.

Run: python tools/fleets.py
"""
import csv
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
OUT = ROOT / "src" / "SacredDefence.Rules" / "FleetData.cs"

BLOCS = {
    "West": {"USA", "UK", "France", "West Germany", "Israel", "Japan", "Norway", "Spain"},
    "East": {"USSR", "China"},
}


def cs_string(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def rows():
    with open(HERE / "fleets.csv", encoding="utf-8", newline="") as f:
        lines = [line for line in f if line.strip() and not line.startswith("#")]
    return list(csv.DictReader(lines))


def units(text):
    out = []
    for part in text.split(";"):
        part = part.strip()
        if not part:
            continue
        count, key = part.split(None, 1)
        out.append((key.strip(), int(count)))
    return out


def main():
    catalogue = {i["key"]: i for i in json.load(open(ROOT / "model" / "catalogue.json", encoding="utf-8"))}
    errors = []
    out = [
        "// Written by tools/fleets.py from tools/fleets.csv. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static class FleetData",
        "{",
        "    public static readonly StartingFleet[] All =",
        "    {",
    ]
    seen = set()
    for r in rows():
        doctrine, bloc, value = r["doctrine"].strip(), r["bloc"].strip(), float(r["value"])
        where = f"{doctrine}, {bloc}, {value:.0f}"
        if bloc not in BLOCS:
            errors.append(f"{where}: no bloc called {bloc}")
        if (doctrine, bloc, value) in seen:
            errors.append(f"{where}: listed twice")
        seen.add((doctrine, bloc, value))
        parts = units(r["units"])
        for key, _ in parts:
            item = catalogue.get(key)
            if item is None:
                errors.append(f"{where}: no class {key}")
            elif item["supplier"] not in BLOCS.get(bloc, set()):
                errors.append(f"{where}: {key} is sold by {item['supplier']}, not the {bloc}")
        out.append(f"        new() {{ Doctrine = {cs_string(doctrine)}, Bloc = {cs_string(bloc)}, Value = {value:.0f}, Note = {cs_string(r['note'].strip())},")
        out.append("            Units = new[]")
        out.append("            {")
        for key, count in parts:
            name = catalogue.get(key, {}).get("name", "?")
            out.append(f"                ({cs_string(key)}, {count}), // {name}")
        out.append("            } },")
    out += ["    };", "}", ""]
    if errors:
        print("\n".join(errors), file=sys.stderr)
        sys.exit(1)
    OUT.write_text("\n".join(out), encoding="utf-8")
    print(f"Wrote {len(seen)} fleets to {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
