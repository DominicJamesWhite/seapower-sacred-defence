"""Build the sea cells of each place a war can be fought in.

    python tools/places.py

A place is a piece of the real map. This tool lays a grid of hexagons over it, asks GEBCO for the depth at 19 points in
each hexagon, keeps the hexagons that are mostly sea, and works out whose coast each one touches. It writes
src/SacredDefence.Rules/PlaceData.cs, which the rules and the mod both read.

Depths come from the GEBCO 2020 grid (General Bathymetric Chart of the Oceans), through the free OpenTopoData service
(api.opentopodata.org). Answers are kept in tools/places-cache.json, so each point is asked for once.

Each place says:
- name, and the box it covers: south, west, north, east, in degrees;
- cell_km: the distance between the middles of neighbouring hexagons;
- sides: for each side, its land as rough outlines, its ports and its airfields. The outlines only need to tell one
  side's coast from the other's: the sea is cut out by the depths;
- lanes: shipping lanes, each a list of points. The cells they pass through carry trade;
- disputed: land either side may claim, as named points. The cells next to it are where a landing would go.
"""
import json
import math
import os
import struct
import time
import urllib.request
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
CACHE = REPO / "tools" / "places-cache.json"
GAME = Path(os.environ.get("SEAPOWER_DIR", r"D:\SteamLibrary\steamapps\common\Sea Power"))
TERRAIN = GAME / "Sea Power_Data" / "StreamingAssets" / "original" / "terrain" / "data"
MASK_KM = 2.0
# The territorial sea reaches 12 nautical miles from the coast: UN Convention on the Law of the Sea, article 3.
TERRITORIAL_NM = 12
OUT = REPO / "src" / "SacredDefence.Rules" / "PlaceData.cs"

PLACES = [
    {
        "name": "Strait of Hormuz",
        "box": (24.2, 54.4, 27.4, 58.6),
        "cell_km": 35,
        "sides": {
            # The northern coast: the Iranian mainland and the islands off it, the Tunbs included.
            "attacker": {
                "land": [[(26.05, 54.3), (26.45, 55.9), (26.47, 56.48), (24.85, 58.7), (27.6, 58.7), (27.6, 54.3)]],
                "ports": {"Bandar Lengeh": (26.5633, 54.8913)},
                "airfields": {"Bandar Lengeh airfield": (26.532, 54.825)},
            },
            # The southern coast: the Musandam peninsula and the coast either side of it, Abu Musa included.
            "defender": {
                "land": [[(26.05, 54.3), (26.45, 55.9), (26.47, 56.48), (24.85, 58.7), (24.0, 58.7), (24.0, 54.3)]],
                "ports": {"Khor Fakkan": (25.345, 56.36)},
                "airfields": {"Fujairah airfield": (25.11, 56.32)},
            },
        },
        # The shipping lane from the Gulf, through the strait, out to the Gulf of Oman.
        "lanes": [[(26.1, 54.5), (26.3, 55.6), (26.55, 56.25), (26.45, 56.6), (25.9, 57.0), (25.2, 57.7), (24.6, 58.5)]],
        "disputed": {},
    },
]

R_EARTH_KM = 6371.0


def km_per_degree(lat):
    return 111.32 * math.cos(math.radians(lat)), 110.57


def depths(points):
    """Elevation in metres at each (lat, lon), negative below sea level, from the cache or GEBCO."""
    cache = json.loads(CACHE.read_text()) if CACHE.exists() else {}
    key = lambda p: f"{p[0]:.4f},{p[1]:.4f}"
    missing = [p for p in points if key(p) not in cache]
    for i in range(0, len(missing), 100):
        batch = missing[i:i + 100]
        url = "https://api.opentopodata.org/v1/gebco2020?locations=" + "|".join(key(p) for p in batch)
        for attempt in range(5):
            try:
                with urllib.request.urlopen(url, timeout=60) as r:
                    answer = json.load(r)
                break
            except Exception as e:  # The free service allows one request a second; wait and try again.
                print("retrying:", e)
                time.sleep(3 * (attempt + 1))
        else:
            raise SystemExit("GEBCO did not answer.")
        for p, result in zip(batch, answer["results"]):
            cache[key(p)] = result["elevation"]
        CACHE.write_text(json.dumps(cache, sort_keys=True))
        print(f"depths: {min(i + 100, len(missing))} of {len(missing)} new points")
        time.sleep(1.1)
    return [cache[key(p)] for p in points]


def inside(point, outline):
    lat, lon = point
    hit = False
    for i in range(len(outline)):
        (y1, x1), (y2, x2) = outline[i], outline[i - 1]
        if (y1 > lat) != (y2 > lat) and lon < (x2 - x1) * (lat - y1) / (y2 - y1) + x1:
            hit = not hit
    return hit


def owner(point, sides):
    for side, data in sides.items():
        if any(inside(point, outline) for outline in data["land"]):
            return side
    return None


_TILES = {}


def game_height(lat, lon):
    """The height the game itself uses at a point, from its elevation tiles: above 0 is land, below 0 is sea. The tiles
    cover 20 degrees each, 2,400 by 2,400 points of 30 arc-seconds, as 16-bit numbers compressed with LZ4. The scale
    does not matter here, only the sign."""
    import lz4.block
    gx = (lon + 180 - 1 / 120) * 120
    gy = (90 - lat - 1 / 120) * 120
    col, row = int(gx // 2400) + 1, int(gy // 2400) + 1
    key = f"y{row}x{col:02d}"
    if key not in _TILES:
        raw = (TERRAIN / f"{key}.lz4").read_bytes()
        _TILES[key] = lz4.block.decompress(raw[:-4], uncompressed_size=2400 * 2400 * 2)
    lx, ly = int(gx) - (col - 1) * 2400, int(gy) - (row - 1) * 2400
    return struct.unpack_from("<h", _TILES[key], (ly * 2400 + lx) * 2)[0]


def game_mask(south, west, kx, ky, width_km, height_km):
    """Sea and land on a grid of MASK_KM squares, from the game's own heights: '.' where most of the square is sea,
    '#' where most is land. The first row is the southmost. mark_enemy_waters then marks the attacker's sea 'e'."""
    rows = []
    for r in range(math.ceil(height_km / MASK_KM)):
        line = ""
        for c in range(math.ceil(width_km / MASK_KM)):
            sea = 0
            for i in range(3):
                for j in range(3):
                    x, y = (c + (j + 0.5) / 3) * MASK_KM, (r + (i + 0.5) / 3) * MASK_KM
                    sea += game_height(south + y / ky, west + x / kx) < 0
            line += "." if sea >= 5 else "#"
        rows.append(line)
    return rows


def mark_enemy_waters(mask, sides, south, west, kx, ky):
    """The attacker's territorial sea on the mask: each sea square within TERRITORIAL_NM of a land square of the
    attacker's, measured between the squares' middles, becomes 'e'. The attacker's islands count as its coast."""
    rows = [list(r) for r in mask]
    height, width = len(rows), len(rows[0])
    reach = TERRITORIAL_NM * 1.852 / MASK_KM
    n = math.ceil(reach)
    around = [(dr, dc) for dr in range(-n, n + 1) for dc in range(-n, n + 1) if math.hypot(dr, dc) <= reach]
    for r in range(height):
        for c in range(width):
            if rows[r][c] != "#":
                continue
            if not any(0 <= r + dr < height and 0 <= c + dc < width and rows[r + dr][c + dc] != "#"
                       for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                continue
            point = (south + (r + 0.5) * MASK_KM / ky, west + (c + 0.5) * MASK_KM / kx)
            if owner(point, sides) != "attacker":
                continue
            for dr, dc in around:
                rr, cc = r + dr, c + dc
                if 0 <= rr < height and 0 <= cc < width and rows[rr][cc] == ".":
                    rows[rr][cc] = "e"
    return ["".join(r) for r in rows]


def build(place):
    south, west, north, east = place["box"]
    lat0 = (south + north) / 2
    kx, ky = km_per_degree(lat0)
    size = place["cell_km"] / math.sqrt(3)  # centre to corner, for hexagons with flat sides left and right
    to_geo = lambda x, y: (south + y / ky, west + x / kx)
    width_km, height_km = (east - west) * kx, (north - south) * ky

    # Pointy-topped hexagons in rows: each row is offset half a cell from the one below.
    cells = {}
    row = 0
    while row * 1.5 * size <= height_km + size:
        col = 0
        while col * math.sqrt(3) * size <= width_km + size:
            x = math.sqrt(3) * size * (col + 0.5 * (row % 2))
            y = 1.5 * size * row
            cells[(col, row)] = (x, y)
            col += 1
        row += 1

    # 19 sample points in each hexagon: the middle, a ring at half size, a ring near the edge.
    offsets = [(0, 0)]
    for ring, n in ((0.5, 6), (0.9, 12)):
        for k in range(n):
            a = 2 * math.pi * k / n + (math.pi / 6 if n == 6 else 0)
            offsets.append((ring * size * math.cos(a), ring * size * math.sin(a)))
    samples = {c: [to_geo(x + dx, y + dy) for dx, dy in offsets] for c, (x, y) in cells.items()}
    every = [p for ps in samples.values() for p in ps]
    heights = dict(zip(every, depths(every)))

    def neighbours(c):
        col, row = c
        odd = row % 2
        steps = [(1, 0), (-1, 0), (odd, 1), (odd - 1, 1), (odd, -1), (odd - 1, -1)]
        return [(col + dc, row + dr) for dc, dr in steps if (col + dc, row + dr) in cells]

    sea = {}
    for c, ps in samples.items():
        wet = [-heights[p] for p in ps if heights[p] < 0]
        if len(wet) / len(ps) >= 0.4:
            wet.sort()
            sea[c] = {"depth": wet[len(wet) // 2], "share": len(wet) / len(ps)}

    # Keep the largest body of sea joined edge to edge.
    seen, best = set(), []
    for start in sea:
        if start in seen:
            continue
        group, queue = [], [start]
        seen.add(start)
        while queue:
            c = queue.pop()
            group.append(c)
            for n in neighbours(c):
                if n in sea and n not in seen:
                    seen.add(n)
                    queue.append(n)
        if len(group) > len(best):
            best = group
    keep = sorted(best, key=lambda c: (c[1], c[0]))

    # A cell is a side's coast if that side's land lies in it or in a land cell next to it.
    def land_owners(c):
        return {owner(p, place["sides"]) for p in samples[c] if heights[p] >= 0} - {None}

    out = []
    index = {c: i for i, c in enumerate(keep)}
    for c in keep:
        coast = set(land_owners(c))
        for n in neighbours(c):
            if n not in sea:
                coast |= land_owners(n)
        x, y = cells[c]
        lat, lon = to_geo(x, y)
        out.append({
            "name": f"{chr(ord('A') + c[0]) if c[0] < 26 else 'Z' + str(c[0])}{c[1] + 1}",
            "lat": lat, "lon": lon, "x": x, "y": y,
            "depth": sea[c]["depth"],
            "links": [index[n] for n in neighbours(c) if n in index],
            "attacker_coast": "attacker" in coast,
            "defender_coast": "defender" in coast,
        })

    def nearest(point):
        return min(range(len(out)), key=lambda i: (out[i]["lat"] - point[0]) ** 2 + ((out[i]["lon"] - point[1]) * math.cos(math.radians(lat0))) ** 2)

    def along(points):
        """The cells a lane passes through: points every 5 km along it, each in its nearest cell."""
        hit = []
        for (a_lat, a_lon), (b_lat, b_lon) in zip(points, points[1:]):
            km = math.hypot((b_lat - a_lat) * ky, (b_lon - a_lon) * kx)
            for k in range(int(km / 5) + 1):
                t = k / max(1, int(km / 5))
                i = nearest((a_lat + t * (b_lat - a_lat), a_lon + t * (b_lon - a_lon)))
                if i not in hit:
                    hit.append(i)
        return hit

    sides = {}
    for side, data in place["sides"].items():
        sides[side] = {
            "ports": [(name, p, nearest(p)) for name, p in data["ports"].items()],
            "airfields": [(name, p, nearest(p)) for name, p in data["airfields"].items()],
        }
    lanes = sorted({i for lane in place["lanes"] for i in along(lane)})
    disputed = [(name, p, nearest(p)) for name, p in place["disputed"].items()]
    return {"name": place["name"], "cell_km": place["cell_km"], "size_km": size, "lat0": lat0, "south": south, "west": west,
            "cells": out, "sides": sides, "lanes": lanes, "disputed": disputed,
            "mask": mark_enemy_waters(game_mask(south, west, kx, ky, width_km, height_km), place["sides"], south, west, kx, ky)}


def cs_string(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def write(built):
    f = lambda v: f"{v:.5f}"
    lines = [
        "// Written by tools/places.py from GEBCO 2020 depths and Sea Power's own heights. Do not edit by hand.",
        "namespace SacredDefence;",
        "",
        "public static partial class PlaceData",
        "{",
        "    public static readonly PlaceCells[] All =",
        "    {",
    ]
    for b in built:
        lines.append("        new PlaceCells")
        lines.append("        {")
        lines.append(f"            Name = {cs_string(b['name'])}, CellKm = {b['cell_km']}, SizeKm = {f(b['size_km'])}, Lat0 = {f(b['lat0'])},")
        lines.append("            Cells = new[]")
        lines.append("            {")
        for c in b["cells"]:
            lines.append(
                f"                new PlaceCell {{ Name = {cs_string(c['name'])}, Lat = {f(c['lat'])}, Lon = {f(c['lon'])}, X = {c['x']:.1f}, Y = {c['y']:.1f}, "
                f"DepthM = {c['depth']:.0f}, Links = new[] {{ {', '.join(map(str, c['links']))} }}, "
                f"AttackerCoast = {str(c['attacker_coast']).lower()}, DefenderCoast = {str(c['defender_coast']).lower()} }},")
        lines.append("            },")
        for side in ("attacker", "defender"):
            for kind in ("ports", "airfields"):
                prop = ("Attacker" if side == "attacker" else "Defender") + ("Ports" if kind == "ports" else "Airfields")
                items = ", ".join(f"new PlaceSite({cs_string(n)}, {f(p[0])}, {f(p[1])}, {i})" for n, p, i in b["sides"][side][kind])
                lines.append(f"            {prop} = new[] {{ {items} }},")
        lines.append(f"            Lanes = new[] {{ {', '.join(map(str, b['lanes']))} }},")
        items = ", ".join(f"new PlaceSite({cs_string(n)}, {f(p[0])}, {f(p[1])}, {i})" for n, p, i in b["disputed"])
        lines.append(f"            Disputed = new PlaceSite[] {{ {items} }},")
        lines.append(f"            MaskKm = {MASK_KM},")
        lines.append("            Mask = new[]")
        lines.append("            {")
        for row in b["mask"]:
            lines.append(f'                "{row}",')
        lines.append("            },")
        lines.append("        },")
    lines += ["    };", "}", ""]
    OUT.write_text("\n".join(lines), encoding="utf-8")


if __name__ == "__main__":
    built = [build(p) for p in PLACES]
    for b in built:
        print(f"{b['name']}: {len(b['cells'])} sea cells, {len(b['lanes'])} on lanes, "
              f"{sum(c['attacker_coast'] for c in b['cells'])} on the attacker's coast, {sum(c['defender_coast'] for c in b['cells'])} on the defender's.")
    write(built)
    print("Wrote", OUT)
