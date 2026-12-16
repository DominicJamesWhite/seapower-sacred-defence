"""Writes src/SacredDefence.Rules/PortData.cs: each side's main commercial ports at each place, with their trading-ship
port calls a year, from tools/ports.csv. A port with no sourced count is left out, so no ships sail to it.

Run: python tools/ports.py
"""
import csv
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from places import PLACES, cs_string  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "PortData.cs"


def rows():
    with open(HERE / "ports.csv", encoding="utf-8", newline="") as f:
        lines = [line for line in f if not line.startswith("#")]
    return list(csv.DictReader(lines))


def share(r):
    s = (r.get("tanker_share") or "").strip()
    return f"{float(s)}" if s else "double.NaN"


def main():
    names = {p["name"] for p in PLACES}
    out = [
        "// Written by tools/ports.py from tools/ports.csv. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static partial class PortData",
        "{",
        "    public static readonly TradePort[] All =",
        "    {",
    ]
    for r in rows():
        if r["place"] not in names:
            sys.exit(f"No place {r['place']}")
        if r["side"] not in ("a", "b"):
            sys.exit(f"Side must be a or b: {r}")
        if not r["calls_year"].strip() or float(r["calls_year"]) <= 0:
            continue
        out.append(f"        new TradePort {{ Place = {cs_string(r['place'])}, SideA = {'true' if r['side'] == 'a' else 'false'}, "
                   f"Name = {cs_string(r['port'])}, Lat = {float(r['lat']):.4f}, Lon = {float(r['lon']):.4f}, "
                   f"CallsYear = {float(r['calls_year'])}, Year = {int(r['year'])}, "
                   f"TankerShare = {share(r)}, Counts = {cs_string(r['counts'])}, Source = {cs_string(r['source'])} }},")
    out += ["    };", "}", ""]
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("Wrote", OUT)


if __name__ == "__main__":
    main()
