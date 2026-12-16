"""Charts of where ships can sail, for every place, from the ground as a campaign mission draws it (game_terrain.py).

The rules' mask has squares 2 km across, sea where most of the square is sea. That closes channels such as the Beagle,
and lets routes hug a shore that the game draws elsewhere. These charts have squares FINE_KM across, each:
- deep: at least SAFE_M of water everywhere in it, by the game's own heights;
- tight: at least TIGHT_M of water at its middle, for a harbour or a narrow channel with no better way;
- closed: land, or too shallow.
The game deepens the sea 2 to 4 times as it draws it, so these depths are the game's, not a chart's.

Writes src/SacredDefence.Rules/DepthData.cs, each chart as the lengths of its runs of one sort, row by row from the south.

Run: python tools/game_depths.py (about a minute)
"""
import math
import re
import sys
from pathlib import Path

import numpy as np

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import game_terrain as G  # noqa: E402
import places as P  # noqa: E402

OUT = HERE.parent / "src" / "SacredDefence.Rules" / "DepthData.cs"
FINE_KM = 1.0
# A frigate draws 5 to 8 m and a carrier 11 m. Design choices with a margin over them, matching BattleWatcher.ShipDepthM.
SAFE_M, TIGHT_M = 15, 10


def tile_heights(x, y):
    """The game's height samples at whole steps of 1/120 degree from 180 W and 90 N, as places.game_height reads them."""
    out = np.zeros(x.shape)
    x, y = x % 43200, np.clip(y, 0, 21599)
    col, row = x // 2400, y // 2400
    for key in {(int(a), int(b)) for a, b in zip(*(v.ravel() for v in (col, row)))}:
        P.game_height(90 - (key[1] * 2400 + 1) / 120, (key[0] * 2400 + 1) / 120 - 180)
        tile = np.frombuffer(P._TILES[f"y{key[1] + 1}x{key[0] + 1:02d}"], dtype="<i2").reshape(2400, 2400)
        here = (col == key[0]) & (row == key[1])
        out[here] = tile[y[here] - key[1] * 2400, x[here] - key[0] * 2400]
    return out


def turned(x, y, z, axis, angle):
    c, s = math.cos(angle), math.sin(angle)
    along = x * axis[0] + y * axis[1] + z * axis[2]
    return (x * c + (axis[1] * z - axis[2] * y) * s + axis[0] * along * (1 - c),
            y * c + (axis[2] * x - axis[0] * z) * s + axis[1] * along * (1 - c),
            z * c + (axis[0] * y - axis[1] * x) * s + axis[2] * along * (1 - c))


def to_map(pr, lat, lon):
    """Projection.to_map for arrays."""
    la, lo = np.radians(lat), np.radians(lon)
    x, y, z = turned(np.cos(la) * np.cos(lo), np.cos(la) * np.sin(lo), np.sin(la), pr.turn_axis, pr.turn_angle)
    rho = pr.f / np.tan(np.pi / 4 + np.arcsin(np.clip(z, -1, 1)) / 2) ** pr.n
    east = np.arctan2(y, x) - pr.ref_lon
    east -= 2 * np.pi * np.round(east / (2 * np.pi))
    return rho * np.sin(pr.n * east), pr.rho_0 - rho * np.cos(pr.n * east)


def to_globe(pr, x, y):
    """Projection.to_globe for arrays."""
    down = pr.rho_0 - y
    rho = np.copysign(np.hypot(x, down), pr.n)
    lon = np.arctan2(x, down) / pr.n + pr.ref_lon
    lat = 2 * np.arctan((pr.f / rho) ** (1 / pr.n)) - np.pi / 2
    x, y, z = turned(np.cos(lat) * np.cos(lon), np.cos(lat) * np.sin(lon), np.sin(lat), pr.turn_axis, -pr.turn_angle)
    return np.degrees(np.arcsin(np.clip(z, -1, 1))), np.degrees(np.arctan2(y, x))


class Heights:
    """Ground.at for arrays, over the part of the mission's map that covers some points."""

    def __init__(self, ground, lat, lon):
        self.g, pr = ground, ground.projection
        x, y = to_map(pr, lat, lon)
        per = ground.size / (2 * ground.extent)
        col, row = (ground.extent + x) * per, (ground.extent - y) * per
        self.c0, self.r0 = int(np.floor(col.min())) - 4, int(np.floor(row.min())) - 4
        cols, rows = int(np.ceil(col.max())) + 5 - self.c0, int(np.ceil(row.max())) + 5 - self.r0
        c, r = np.meshgrid(np.arange(cols) + self.c0, np.arange(rows) + self.r0)
        la, lo = to_globe(pr, c / per - ground.extent, ground.extent - r / per)
        sx, sy = (lo + 180) * 120, (90 - la) * 120
        i, j = np.floor(sx).astype(int), np.floor(sy).astype(int)
        u, v = sx - i, sy - j
        h = G.UNITS_PER_METRE * (tile_heights(i, j) * (1 - u) * (1 - v) + tile_heights(i + 1, j) * u * (1 - v)
                                 + tile_heights(i, j + 1) * (1 - u) * v + tile_heights(i + 1, j + 1) * u * v)
        n = np.where(h >= 0, h, h * np.where(h > -50 * G.UNITS_PER_METRE, 4, 2))
        rough = np.zeros((2 * rows - 1, 2 * cols - 1))
        rough[::2, ::2] = n
        # Between two nodes the two far ones count a fifth as much; between four, all count alike.
        def pair(a, b, c_, d):
            w = 1 / 0.25, 1 / 0.25, 1 / 1.25, 1 / 1.25
            return (a * w[0] + b * w[1] + c_ * w[2] + d * w[3]) / sum(w)
        below, right = np.vstack([n[1:], n[-1:]]), np.hstack([n[:, 1:], n[:, -1:]])
        corner = np.vstack([right[1:], right[-1:]])
        rough[::2, 1::2] = pair(n, right, corner, below)[:, :-1]
        rough[1::2, ::2] = pair(n, below, right, corner)[:-1]
        rough[1::2, 1::2] = ((n + right + below + corner) / 4)[:-1, :-1]
        blur = np.array(G.Ground.BLUR) / G.Ground.BLUR_SUM
        pad = np.pad(rough, 2, mode="edge")
        smooth = sum(blur[a][b] * pad[a:a + rough.shape[0], b:b + rough.shape[1]] for a in range(5) for b in range(5))
        pa, pb = (np.arange(rough.shape[1]) + 2 * self.c0) % 48, (np.arange(rough.shape[0]) + 2 * self.r0) % 48
        inside = (pa >= 1)[None, :] & (pa <= 47)[None, :] & ((pb >= 1) & (pb <= 47))[:, None]
        near = (rough > -200 * G.UNITS_PER_METRE) & (rough < 100 * G.UNITS_PER_METRE)
        self.p = np.where(inside & near, smooth, rough)
        self.per = per

    def at(self, lat, lon):
        x, y = to_map(self.g.projection, lat, lon)
        a, b = (self.g.extent + x) * self.per * 2 - 2 * self.c0, (self.g.extent - y) * self.per * 2 - 2 * self.r0
        i, j = np.floor(a).astype(int), np.floor(b).astype(int)
        u, v = a - i, b - j
        nw, ne, se, sw = self.p[j, i], self.p[j, i + 1], self.p[j + 1, i + 1], self.p[j + 1, i]
        return np.where(v < u, ne + (1 - u) * (nw - ne) + v * (se - ne), sw + u * (se - sw) + (1 - v) * (nw - sw)) / G.UNITS_PER_METRE


def chart(place, block):
    """A place's chart, as rows of 0 closed, 1 tight and 2 deep, from the southmost, and its ground."""
    cells = [tuple(map(float, m)) for m in re.findall(r"new PlaceCell \{.*?Lat = (-?[\d.]+), Lon = (-?[\d.]+), X = (-?[\d.]+), Y = (-?[\d.]+)", block)]
    south, west, north, east = place["box"]
    lat0 = (south + north) / 2
    kx, ky = P.km_per_degree(lat0)
    mask = re.findall(r'"([^"]*)"', re.search(r" Mask = new\[\]\s*\{(.*?)\n            \}", block, re.S)[1])
    per = round(P.MASK_KM / FINE_KM)
    rows, cols = len(mask) * per, len(mask[0]) * per
    # Nine points in each square.
    n = 3
    x, y = np.meshgrid((np.arange(cols * n) + 0.5) / n * FINE_KM, (np.arange(rows * n) + 0.5) / n * FINE_KM)
    lat, lon = south + y / ky, west + x / kx
    heights = Heights(G.mission_ground(cells, lat0), lat, lon)
    h = heights.at(lat, lon).reshape(rows, n, cols, n)
    deep, middle = h.max(axis=(1, 3)) <= -SAFE_M, h[:, n // 2, :, n // 2] <= -TIGHT_M
    return np.where(deep, 2, np.where(middle, 1, 0)), heights


def blocks():
    text = P.OUT.read_text(encoding="utf-8")
    return list(zip(P.PLACES, re.split(r"(?m)^        new PlaceCells\b", text)[1:]))


CHARS = "#:."


def encode(grid):
    """Run-length encodes a flat grid of 0 closed (#), 1 tight (:), 2 deep (.) as '<char><count>' (count omitted when 1)."""
    flat = grid.ravel()
    if flat.size == 0:
        return ""
    changes = np.flatnonzero(flat[1:] != flat[:-1]) + 1
    starts = np.concatenate(([0], changes))
    ends = np.concatenate((changes, [flat.size]))
    out = []
    for s, e in zip(starts, ends):
        c = CHARS[int(flat[s])]
        n = int(e - s)
        out.append(c if n == 1 else f"{c}{n}")
    return "".join(out)


def main():
    lines = [
        "// Written by tools/game_depths.py from Sea Power's own drawn terrain. Do not edit by hand.",
        "using System.Collections.Generic;",
        "",
        "namespace SacredDefence;",
        "",
        "/// <summary>For each real place: a fine depth chart from the ground as a campaign mission draws it (tools/game_depths.py).",
        "/// Run-length encoded row by row from the south: '#' closed (land or too shallow), ':' tight (navigable at its middle),",
        "/// '.' deep (safe everywhere in the square).</summary>",
        "public static class DepthData",
        "{",
        "    public static readonly Dictionary<string, (double stepKm, int cols, int rows, string runs)> ByPlace = new()",
        "    {",
    ]
    for place, block in blocks():
        grid, _ = chart(place, block)
        rows, cols = grid.shape
        runs = encode(grid)
        name = place["name"].replace("\\", "\\\\").replace('"', '\\"')
        lines.append(f'        ["{name}"] = ({FINE_KM}, {cols}, {rows}, "{runs}"),')
        print(f"{place['name']}: {cols}x{rows}, deep={(grid == 2).sum()}, tight={(grid == 1).sum()}, {len(runs)} chars")
    lines.append("    };")
    lines.append("}")
    OUT.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"Wrote {OUT} ({OUT.stat().st_size:,} bytes)")


if __name__ == "__main__":
    main()
