"""Writes src/SacredDefence.Rules/LifeData.cs: each place's fishing boats, civil airports and whales, from tools/life.csv,
with their hours, trips and seasons from tools/timing.csv, and the lanes' busy seasons. A place or kind with no row has
none of it.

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


def rows(name="life.csv"):
    with open(HERE / name, encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def num(s):
    return "double.NaN" if (s or "").strip() == "" else repr(float(s))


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
    timing = {(t["place"], t["kind"], t["name"]): t for t in rows("timing.csv") if t["kind"] != "lane"}
    used = set()
    for r in rows():
        t = timing.get((r["place"], r["kind"], r["name"]), {})
        if t:
            used.add((r["place"], r["kind"], r["name"]))
        if r["place"] not in names:
            sys.exit(f"No place {r['place']}")
        if r["kind"] not in KINDS:
            sys.exit(f"No kind {r['kind']}")
        out.append(f"        new Life {{ Place = {cs_string(r['place'])}, Kind = {KINDS[r['kind']]}, Name = {cs_string(r['name'])}, "
                   f"Lat = {num(r['lat'])}, Lon = {num(r['lon'])}, Count = {float(r['count'])}, Basis = {cs_string(r['basis'])}, "
                   f"Year = {int(r['year'])}, Source = {cs_string(r['source'])},")
        out.append(f"                   Open = {cs_string(t.get('open', ''))}, TripHours = {num(t.get('trip_hours', ''))}, "
                   f"Depart = {cs_string(t.get('depart', ''))}, Weekdays = {cs_string(t.get('weekdays', ''))}, "
                   f"DaysOut = {num(t.get('days_out', ''))}, Active = {cs_string(t.get('active', ''))}, "
                   f"SeasonIndex = {num(t.get('season_index', ''))}, TimingSource = {cs_string(t.get('source', ''))} }},")
    missing = set(timing) - used
    if missing:
        sys.exit(f"timing.csv rows with no life.csv row: {sorted(missing)}")
    out += ["    };", "",
            "    /// <summary>Lanes busier in part of the year: place, lane, active dates and the busy weeks' traffic against the rest.</summary>",
            "    public static readonly (string Place, int Lane, string Active, double Ratio, string Source)[] LaneSeasons =",
            "    {"]
    for t in rows("timing.csv"):
        if t["kind"] == "lane":
            out.append(f"        ({cs_string(t['place'])}, {int(t['name'])}, {cs_string(t['active'])}, {float(t['ratio'])}, {cs_string(t['source'])}),")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
