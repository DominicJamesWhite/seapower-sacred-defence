"""Writes src/SacredDefence.Rules/AirwayData.cs: the airways airliners fly across each place without landing there, with
the flights a day along each, from tools/airways.csv. Each airway is the straight line between its two points, cut to
the place's box from tools/places.py. A line that misses the box is an error.

Run: python tools/airways.py
"""
import csv
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from places import PLACES, cs_string  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "AirwayData.cs"
# How far inside the box the cut ends lie, as a share of the line, so airliners appear just inside the map's edge.
INSET = 0.01


def rows():
    with open(HERE / "airways.csv", encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def clip(a, b, box):
    """The part of the line from a to b inside the box, by Liang-Barsky on latitude and longitude, or None."""
    south, west, north, east = box
    (y0, x0), (y1, x1) = a, b
    dx, dy = x1 - x0, y1 - y0
    t0, t1 = 0.0, 1.0
    for p, q in ((-dx, x0 - west), (dx, east - x0), (-dy, y0 - south), (dy, north - y0)):
        if p == 0:
            if q < 0:
                return None
            continue
        t = q / p
        if p < 0:
            t0 = max(t0, t)
        else:
            t1 = min(t1, t)
    if t0 >= t1:
        return None
    t0, t1 = t0 + (t1 - t0) * INSET, t1 - (t1 - t0) * INSET
    return (y0 + dy * t0, x0 + dx * t0), (y0 + dy * t1, x0 + dx * t1)


def main():
    boxes = {p["name"]: p["box"] for p in PLACES}
    out = [
        "// Written by tools/airways.py from tools/airways.csv and the boxes in tools/places.py. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static partial class AirwayData",
        "{",
        "    public static readonly Airway[] All =",
        "    {",
    ]
    for r in rows():
        place = r["place"]
        if place not in boxes:
            sys.exit(f"No place {place}")
        cut = clip((float(r["from_lat"]), float(r["from_lon"])), (float(r["to_lat"]), float(r["to_lon"])), boxes[place])
        if cut is None:
            sys.exit(f"Airway {r['airway']} misses the box of {place}")
        (a, b) = cut
        out.append(f"        new Airway {{ Place = {cs_string(place)}, Name = {cs_string(r['airway'])}, PerDay = {float(r['flights_day'])}, "
                   f"Year = {int(r['year'])}, Active = {cs_string(r.get('active') or '')}, Counts = {cs_string(r['counts'])}, Source = {cs_string(r['source'])},")
        out.append(f"                     From = ({a[0]:.4f}, {a[1]:.4f}), To = ({b[0]:.4f}, {b[1]:.4f}) }},")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
