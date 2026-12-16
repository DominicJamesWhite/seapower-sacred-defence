"""Writes src/SacredDefence.Rules/TrafficData.cs: each place's shipping lanes as points, with the merchant sailings a day
along each, from tools/sailings.csv. The lanes come from places.py and regions.py. A lane with no sourced figure is left
out of All, so it has no traffic. Entries lists the lane ends that open onto sea beyond the map, counted or not: ships
bound for a port come in from there.

Run: python tools/traffic.py
"""
import csv
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from places import PLACES, cs_string  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "TrafficData.cs"


# Lane ends that are ports or meet another lane inside the map, not open sea beyond it: ships bound for a port never come
# in from one. Each is (place, lane, 0 for the first point or -1 for the last). Every other lane end is an entry.
NOT_ENTRIES = {
    ("Aegean Sea", 1, 0), ("Aegean Sea", 1, -1),                      # Piraeus and Izmir
    ("Gulf of Suez and Strait of Tiran", 1, 0),                       # Aqaba and Eilat
    ("Gulf of Suez and Strait of Tiran", 1, -1),                      # joins the Red Sea lane at Tiran
    ("Shatt al-Arab", 0, 0), ("Shatt al-Arab", 1, 0), ("Shatt al-Arab", 2, 0),  # up the Shatt and the Khor Abdullah
    ("Palk Strait", 0, 0), ("Palk Strait", 0, -1),                    # Thoothukudi and Colombo
    ("Gulf of Tonkin", 0, 0), ("Gulf of Tonkin", 1, 0),               # Hai Phong
    ("Sulu and Celebes Seas", 1, 0), ("Sulu and Celebes Seas", 1, -1),  # Zamboanga and Sandakan
    ("Panama Canal", 1, 0),                                           # Cartagena
    ("Falkland Islands", 1, 0),                                       # Stanley
    ("Gulf of Finland", 0, -1),                                       # Saint Petersburg
    ("Black Sea", 0, -1), ("Black Sea", 1, -1),                       # Odesa and Novorossiysk
    ("Yellow Sea", 0, -1), ("Yellow Sea", 1, -1),                     # Dalian and Incheon
}


def rows():
    with open(HERE / "sailings.csv", encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def share(r):
    s = (r.get("tanker_share") or "").strip()
    return f"{float(s)}" if s else "double.NaN"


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
                   f"OneWay = {'true' if r['one_way'] == 'yes' else 'false'}, Year = {int(r['year'])}, TankerShare = {share(r)}, "
                   f"Counts = {cs_string(r['counts'])}, Source = {cs_string(r['source'])},")
        out.append(f"                   Points = new[] {{ {pts} }} }},")
    out += ["    };", "", "    public static readonly (string place, double lat, double lon)[] Entries =", "    {"]
    for p in PLACES:
        seen = set()
        for i, lane in enumerate(p["lanes"]):
            for end in (0, -1):
                pt = lane[end]
                if (p["name"], i, end) in NOT_ENTRIES or pt in seen:
                    continue
                seen.add(pt)
                out.append(f"        ({cs_string(p['name'])}, {pt[0]:.4f}, {pt[1]:.4f}),")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
