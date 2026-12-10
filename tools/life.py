"""Writes src/SacredDefence.Rules/LifeData.cs: each place's fishing boats, civil airports and whales, from tools/life.csv.
A place or kind with no row has none of it.

Run: python tools/life.py
"""
import csv
import math
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from places import PLACES, cs_string  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "LifeData.cs"
KINDS = {"fishing": "LifeKind.Fishing", "airport": "LifeKind.Airport", "whale": "LifeKind.Whale"}


def rows():
    with open(HERE / "life.csv", encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def num(s):
    return "double.NaN" if s.strip() == "" else repr(float(s))


def main():
    names = {p["name"] for p in PLACES}
    out = [
        "// Written by tools/life.py from tools/life.csv. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static partial class LifeData",
        "{",
        "    public static readonly Life[] All =",
        "    {",
    ]
    for r in rows():
        if r["place"] not in names:
            sys.exit(f"No place {r['place']}")
        if r["kind"] not in KINDS:
            sys.exit(f"No kind {r['kind']}")
        out.append(f"        new Life {{ Place = {cs_string(r['place'])}, Kind = {KINDS[r['kind']]}, Name = {cs_string(r['name'])}, "
                   f"Lat = {num(r['lat'])}, Lon = {num(r['lon'])}, Count = {float(r['count'])}, Basis = {cs_string(r['basis'])}, "
                   f"Year = {int(r['year'])}, Source = {cs_string(r['source'])} }},")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
