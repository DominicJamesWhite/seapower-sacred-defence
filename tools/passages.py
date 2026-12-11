"""Sea distances from each great power's home fleet bases to every region, over Sea Power's own world terrain.

A distant power's ships sail from home to a region before they can fight there. This works out how far that is by sea:

1. A world grid of 0.2 degree squares, about 20 km, from the game's elevation tiles. A square is sea if any of the
   game's points in it is below sea level, so narrow straits stay open.
2. The Suez Canal, the Panama Canal and the Turkish Straits are opened by hand, as lines through sourced points, since
   they are narrower than a square.
3. The shortest path from each home base to each region's box, moving between neighbouring squares, eight ways.

The result is written to tools/passages.json: for each region and home base, the distance in nautical miles and the
point where the path enters the region's box. Paths on a grid run up to about 8% longer than the true shortest route.

Needs numpy, scipy and lz4, and the game installed (see places.py).
"""
import json
import math
import sys

import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import dijkstra

from places import TERRAIN, PLACES

STEP = 0.2
COLS, ROWS = int(360 / STEP), int(180 / STEP)
KM_PER_NM = 1.852

# Home fleet bases, from each article's coordinates.
HOMES = {
    "West": {
        "Norfolk": (36.945, -76.31306),  # https://en.wikipedia.org/wiki/Naval_Station_Norfolk
        "San Diego": (32.68476, -117.12996),  # https://en.wikipedia.org/wiki/Naval_Base_San_Diego
    },
    "East": {
        "Severomorsk": (69.067, 33.417),  # https://en.wikipedia.org/wiki/Severomorsk
        "Baltiysk": (54.65, 19.917),  # https://en.wikipedia.org/wiki/Baltiysk
        "Sevastopol": (44.60778, 33.53),  # https://en.wikipedia.org/wiki/Sevastopol_Naval_Base
        "Vladivostok": (43.115, 131.8853),  # https://en.wikipedia.org/wiki/Vladivostok
    },
    "China": {
        "Qingdao": (36.0669, 120.3827),  # https://en.wikipedia.org/wiki/Qingdao
        "Zhoushan": (29.9856, 122.2074),  # https://en.wikipedia.org/wiki/Zhoushan
        "Zhanjiang": (21.2701, 110.3575),  # https://en.wikipedia.org/wiki/Zhanjiang
    },
}

# Each supplier's export yard, where a ship bought from it is handed over and sails from, from
# tools/research/supplier-yards.md. The USSR's is the Admiralty yard in Leningrad, a sea port, in place of the inland
# Zelenodolsk yard, which the research favoured; its export sources are weaker.
YARDS = {
    "USA": ("Tacoma Boatbuilding", (47.265, -122.363)),
    "UK": ("Vosper Thornycroft, Woolston", (50.895, -1.383)),
    "France": ("CMN, Cherbourg", (49.644, -1.609)),
    "West Germany": ("HDW, Kiel", (54.319, 10.156)),
    "Israel": ("Israel Shipyards, Haifa", (32.815, 35.031)),
    "USSR": ("Admiralty Shipyard, Leningrad", (59.919, 30.273)),
    "China": ("Jiangnan Shipyard, Shanghai", (31.197, 121.490)),
    "Japan": ("Mitsubishi, Nagasaki", (32.738, 129.860)),
    "Norway": ("Navy Main Yard, Horten", (59.433, 10.490)),
    "Spain": ("Bazán, Ferrol", (43.480, -8.237)),
}

# Waterways narrower than a square, opened along lines through these points.
CHANNELS = [
    # Port Said, the canal's own point, Suez: https://en.wikipedia.org/wiki/Port_Said, /Suez_Canal, /Suez
    [(31.2625, 32.30611), (30.705, 32.34417), (29.967, 32.55)],
    # Colón, the canal's own point, Balboa: https://en.wikipedia.org/wiki/Col%C3%B3n,_Panama, /Panama_Canal, /Balboa,_Panama
    [(9.35722, -79.89861), (9.12, -79.75), (8.95, -79.567)],
    # The Bosporus and the Dardanelles: https://en.wikipedia.org/wiki/Bosporus, /Dardanelles
    [(41.11944, 29.07528), (40.2, 26.4)],
]


def sea_grid():
    """True where a square is sea. Row 0 is the northmost, column 0 starts at 180 W."""
    import lz4.block
    sea = np.zeros((ROWS, COLS), dtype=bool)
    per = int(2400 / (20 / STEP))  # game points along a square's side
    for row in range(1, 10):
        for col in range(1, 19):
            path = TERRAIN / f"y{row}x{col:02d}.lz4"
            if not path.exists():
                continue
            raw = path.read_bytes()
            tile = np.frombuffer(lz4.block.decompress(raw[:-4], uncompressed_size=2400 * 2400 * 2), dtype="<i2").reshape(2400, 2400)
            low = tile.reshape(2400 // per, per, 2400 // per, per).min(axis=(1, 3)) < 0
            n = 2400 // per
            sea[(row - 1) * n:row * n, (col - 1) * n:col * n] = low
    return sea


def cell(lat, lon):
    return min(ROWS - 1, max(0, int((90 - lat) / STEP))), int(((lon + 180) % 360) / STEP)


def centre(r, c):
    return 90 - (r + 0.5) * STEP, -180 + (c + 0.5) * STEP


def open_channels(sea):
    for line in CHANNELS:
        for (la1, lo1), (la2, lo2) in zip(line, line[1:]):
            n = int(max(abs(la2 - la1), abs(lo2 - lo1)) / (STEP / 4)) + 1
            for i in range(n + 1):
                t = i / n
                sea[cell(la1 + (la2 - la1) * t, lo1 + (lo2 - lo1) * t)] = True


def graph(sea):
    """Edges between neighbouring sea squares, weighted by km between their middles. Columns wrap round the world."""
    idx = -np.ones(sea.shape, dtype=np.int64)
    rs, cs = np.nonzero(sea)
    idx[rs, cs] = np.arange(len(rs))
    lat = 90 - (rs + 0.5) * STEP
    src, dst, w = [], [], []
    for dr, dc in ((0, 1), (1, -1), (1, 0), (1, 1)):
        r2, c2 = rs + dr, (cs + dc) % COLS
        ok = r2 < ROWS
        r2c, c2c = np.where(ok, r2, 0), c2
        j = idx[r2c, c2c]
        ok &= j >= 0
        lat2 = 90 - (r2c + 0.5) * STEP
        mid = np.radians((lat + lat2) / 2)
        km = np.hypot(dc * STEP * 111.32 * np.cos(mid), dr * STEP * 110.57)
        src.append(idx[rs, cs][ok]); dst.append(j[ok]); w.append(km[ok])
    src, dst, w = np.concatenate(src), np.concatenate(dst), np.concatenate(w)
    n = len(rs)
    m = coo_matrix((np.concatenate([w, w]), (np.concatenate([src, dst]), np.concatenate([dst, src]))), shape=(n, n)).tocsr()
    return m, idx


def nearest_sea(idx, lat, lon):
    r0, c0 = cell(lat, lon)
    for radius in range(0, 30):
        best = None
        for r in range(r0 - radius, r0 + radius + 1):
            for c in range(c0 - radius, c0 + radius + 1):
                if 0 <= r < ROWS and idx[r, c % COLS] >= 0:
                    d = (r - r0) ** 2 + (c - c0) ** 2
                    if best is None or d < best[0]:
                        best = (d, idx[r, c % COLS])
        if best:
            return best[1]
    raise ValueError(f"No sea near {lat}, {lon}")


def main():
    sea = sea_grid()
    open_channels(sea)
    m, idx = graph(sea)
    rs, cs = np.nonzero(idx >= 0)
    lats, lons = 90 - (rs + 0.5) * STEP, -180 + (cs + 0.5) * STEP
    homes = [(bloc, name, p) for bloc, bases in HOMES.items() for name, p in bases.items()]
    homes += [("yard:" + supplier, name, p) for supplier, (name, p) in YARDS.items()]
    starts = [nearest_sea(idx, *p) for _, _, p in homes]
    dist = dijkstra(m, directed=False, indices=starts)
    out = {}
    for place in PLACES:
        s, w, n, e = place["box"]
        inside = np.nonzero((lats >= s) & (lats <= n) & (lons >= w) & (lons <= e))[0]
        rows = {}
        for k, (bloc, name, _) in enumerate(homes):
            d = dist[k, inside]
            best = int(np.argmin(d))
            if not np.isfinite(d[best]):
                continue
            j = inside[best]
            rows[name] = {"bloc": bloc, "nm": round(float(d[best]) / KM_PER_NM),
                          "entry": [round(float(lats[j]), 2), round(float(lons[j]), 2)]}
        out[place["name"]] = rows
        print(place["name"], {k: v["nm"] for k, v in rows.items()}, file=sys.stderr)
    from places import REPO
    (REPO / "tools" / "passages.json").write_text(json.dumps(out, indent=1, ensure_ascii=False), encoding="utf-8")


if __name__ == "__main__":
    main()
