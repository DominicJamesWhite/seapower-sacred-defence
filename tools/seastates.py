"""Write each real place's chances of rough and severe seas, by month, for the rules.

    python tools/seastates.py

Reads the monthly tables in tools/research/sea-states.md, worked out there from the ERA5 wave reanalysis, and writes
src/SacredDefence.Rules/SeaStateData.cs. Rough is significant wave height of 4 m or more, severe 6 m or more, each as
the share of hours in the month. "Under 0.01" is written as 0.005%.
"""
import re
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
SOURCE = REPO / "tools" / "research" / "sea-states.md"
OUT = REPO / "src" / "SacredDefence.Rules" / "SeaStateData.cs"
MONTHS = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October",
          "November", "December"]


def percent(text):
    text = text.strip()
    return 0.005 if text.lower().startswith("under") else float(text)


def read():
    places = {}
    for part in re.split(r"^## ", SOURCE.read_text(encoding="utf-8"), flags=re.M)[1:]:
        name = part.split("\n", 1)[0].strip()
        rows = {m: (percent(r), percent(s)) for m, r, s in
                re.findall(r"^\| (" + "|".join(MONTHS) + r") \| ([^|]+)\| ([^|]+)\|", part, flags=re.M)}
        if len(rows) == 12:
            places[name] = [rows[m] for m in MONTHS]
    return places


def write(places):
    f = lambda v: (f"{v / 100:.5f}".rstrip("0") + "0") if v else "0.0"
    lines = [
        "// Written by tools/seastates.py from tools/research/sea-states.md. Do not edit by hand.",
        "using System.Collections.Generic;",
        "",
        "namespace SacredDefence;",
        "",
        "/// <summary>For each real place, by month from January: the share of time seas are rough (waves of 4 m or more) and",
        "/// severe (6 m or more), worked out from the ERA5 wave reanalysis, 1991 to 2020.</summary>",
        "public static class SeaStateData",
        "{",
        "    public static readonly Dictionary<string, (double rough, double severe)[]> ByPlace = new Dictionary<string, (double, double)[]>",
        "    {",
    ]
    for name, months in places.items():
        lines.append(f'        ["{name}"] = new[] {{ ' + ", ".join(f"({f(r)}, {f(s)})" for r, s in months) + " },")
    lines += ["    };", "}", ""]
    OUT.write_text("\n".join(lines), encoding="utf-8")


if __name__ == "__main__":
    found = read()
    write(found)
    print(f"Wrote {len(found)} places to {OUT}")
