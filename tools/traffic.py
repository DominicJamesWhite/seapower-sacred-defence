"""Writes src/SacredDefence.Rules/TrafficData.cs: each place's shipping lanes as points, with the merchant sailings a day
along each, from tools/sailings.csv. The lanes come from places.py and regions.py. A lane with no sourced figure is left
out, so it has no traffic.

Run: python tools/traffic.py
"""
import csv
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from places import PLACES, cs_string  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "TrafficData.cs"


def rows():
    with open(HERE / "sailings.csv", encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def main():
    lanes = {p["name"]: p["lanes"] for p in PLACES}
    out = [
        "// Written by tools/traffic.py from tools/sailings.csv and the lanes in tools/places.py. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static partial class TrafficData",
        "{",
        "    public static readonly Lane[] All =",
        "    {",
    ]
    for r in rows():
        place, i = r["place"], int(r["lane"])
        if place not in lanes or i >= len(lanes[place]):
            sys.exit(f"No lane {i} for {place}")
        pts = ", ".join(f"({lat:.4f}, {lon:.4f})" for lat, lon in lanes[place][i])
        out.append(f"        new Lane {{ Place = {cs_string(place)}, Index = {i}, PerDay = {float(r['per_day'])}, "
                   f"OneWay = {'true' if r['one_way'] == 'yes' else 'false'}, Year = {int(r['year'])}, "
                   f"Counts = {cs_string(r['counts'])}, Source = {cs_string(r['source'])},")
        out.append(f"                   Points = new[] {{ {pts} }} }},")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
