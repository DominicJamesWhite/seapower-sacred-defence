"""Build the sea cells of each place a war can be fought in.

    python tools/places.py

A place is a piece of the real map. This tool lays a grid of hexagons over it, reads the height at 19 points in each
hexagon, keeps the hexagons that are mostly sea, and works out whose coast each one touches. It also makes a map of sea
and land in 2 km squares, for routes round the land. It writes src/SacredDefence.Rules/PlaceData.cs, which the rules and
the mod both read.

Heights and depths are Sea Power's own, from its elevation tiles in the game folder, in metres. SEAPOWER_DIR names the
game folder if it is not the default. Reading the tiles needs the lz4 package.

Each place says:
- name, and the box it covers: south, west, north, east, in degrees;
- cell_km: the distance between the middles of neighbouring hexagons;
- a and b: the two facing coasts, each with its ports. Its air bases and naval base come from tools/bases.py. The campaign
  decides which is the player's;
- divide: a line between the two coasts that tells them apart. A place may give each side rough land outlines
  instead. Either only needs to tell one side's coast from the other's: the sea is cut out by the depths;
- lanes: shipping lanes, each a list of points. The cells they pass through carry trade;
- disputed: land either side may claim, as named points. The cells next to it are where a landing would go.
"""
import math
import re
import os
import struct
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
GAME = Path(os.environ.get("SEAPOWER_DIR", r"D:\SteamLibrary\steamapps\common\Sea Power"))
TERRAIN = GAME / "Sea Power_Data" / "StreamingAssets" / "original" / "terrain" / "data"
MASK_KM = 2.0
# The territorial sea reaches 12 nautical miles from the coast: UN Convention on the Law of the Sea, article 3.
TERRITORIAL_NM = 12
OUT = REPO / "src" / "SacredDefence.Rules" / "PlaceData.cs"

PLACES = [
    {
        "name": "Strait of Hormuz",
        "kind": "chokepoint",
        "box": (24.2, 54.4, 27.4, 58.6),
        "cell_km": 35,
        # The northern coast: the Iranian mainland and the islands off it, the Tunbs included.
        "a": {
            "real": "Iran",
            "land": [[(26.05, 54.3), (26.45, 55.9), (26.47, 56.48), (24.85, 58.7), (27.6, 58.7), (27.6, 54.3)]],
            "ports": {"Bandar Lengeh": (26.5633, 54.8913)},
        },
        # The southern coast: the Musandam peninsula and the coast either side of it, Abu Musa included.
        "b": {
            "real": "Oman and the UAE",
            "land": [[(26.05, 54.3), (26.45, 55.9), (26.47, 56.48), (24.85, 58.7), (24.0, 58.7), (24.0, 54.3)]],
            "ports": {"Khor Fakkan": (25.345, 56.36)},
        },
        # The shipping lane from the Gulf, through the strait, out to the Gulf of Oman.
        "lanes": [[(26.1, 54.5), (26.3, 55.6), (26.55, 56.25), (26.45, 56.6), (25.9, 57.0), (25.2, 57.7), (24.6, 58.5)]],
        "disputed": {},
    },
]

from regions import REGIONS  # noqa: E402
from nations import NATIONS  # noqa: E402
from bases import MIN_AIR_BASES  # noqa: E402

# The great power each bloc's distant power stands for, by its real country in nations.py.
POWERS = {"West": "United States", "East": "Soviet Union", "China": "China"}

PLACES += REGIONS

R_EARTH_KM = 6371.0


def km_per_degree(lat):
    return 111.32 * math.cos(math.radians(lat)), 110.57


def inside(point, outline):
    lat, lon = point
    hit = False
    for i in range(len(outline)):
        (y1, x1), (y2, x2) = outline[i], outline[i - 1]
        if (y1 > lat) != (y2 > lat) and lon < (x2 - x1) * (lat - y1) / (y2 - y1) + x1:
            hit = not hit
    return hit


def owner(point, sides, divide=None):
    """The side whose land a point is on: inside one of its outlines, or, for a place with a dividing line between the
    coasts, on that side of the line."""
    if divide:
        return divide_side(point, divide)
    for side, data in sides.items():
        if any(inside(point, outline) for outline in data.get("land", [])):
            return side
    return None


def divide_side(point, divide):
    """'a' or 'b': the side of the dividing line a point is on, by the nearest of the line's segments. divide carries
    the sign that side a's first port gives, so the line may be drawn in either direction."""
    line, a_sign = divide
    lat, lon = point
    best, sign = None, 0
    for (y1, x1), (y2, x2) in zip(line, line[1:]):
        dx, dy = x2 - x1, y2 - y1
        t = max(0, min(1, ((lon - x1) * dx + (lat - y1) * dy) / (dx * dx + dy * dy or 1)))
        d = (lon - x1 - t * dx) ** 2 + (lat - y1 - t * dy) ** 2
        if best is None or d < best:
            best, sign = d, 1 if dx * (lat - y1) - dy * (lon - x1) > 0 else -1
    return "a" if sign == a_sign else "b"


_TILES = {}


def game_height(lat, lon):
    """The height the game itself uses at a point, from its elevation tiles: above 0 is land, below 0 is sea. The tiles
    cover 20 degrees each, 2,400 by 2,400 points of 30 arc-seconds, as 16-bit numbers compressed with LZ4. The scale
    numbers are metres.

    This is the nearest sample as a campaign mission draws it, on its own map projection: sample i of a tile stands
    i / 120 degrees from the tile's west or north edge (GeoBounds.BoundsForFile in the game's code). The projection adds
    no shift, as the game projects terrain and units alike. Checked against depths and heights the game logged on the
    Falkland Islands, Taiwan Strait and Gulf of Finland maps. The game's older lookup, longLatToInDEMChunkPosition,
    reads a different sample, and mission terrain does not use it."""
    import lz4.block
    gx = math.floor((lon + 180) * 120 + 0.5)
    gy = math.floor((90 - lat) * 120 + 0.5)
    col, row = int(gx // 2400) + 1, int(gy // 2400) + 1
    key = f"y{row}x{col:02d}"
    if key not in _TILES:
        raw = (TERRAIN / f"{key}.lz4").read_bytes()
        _TILES[key] = lz4.block.decompress(raw[:-4], uncompressed_size=2400 * 2400 * 2)
    lx, ly = int(gx) - (col - 1) * 2400, int(gy) - (row - 1) * 2400
    return struct.unpack_from("<h", _TILES[key], (ly * 2400 + lx) * 2)[0]


def game_mask(south, west, kx, ky, width_km, height_km):
    """Sea and land on a grid of MASK_KM squares, from the game's own heights: '.' where most of the square is sea,
    '#' where most is land. The first row is the southmost. mark_waters then marks each side's land and sea. Also gives
    the squares marked sea that hold some land, as (row, column), and each square's mean height in metres."""
    rows = []
    partly_land = set()
    heights = {}
    for r in range(math.ceil(height_km / MASK_KM)):
        line = ""
        for c in range(math.ceil(width_km / MASK_KM)):
            sea, total = 0, 0
            for i in range(3):
                for j in range(3):
                    x, y = (c + (j + 0.5) / 3) * MASK_KM, (r + (i + 0.5) / 3) * MASK_KM
                    h = game_height(south + y / ky, west + x / kx)
                    sea += h < 0
                    total += h
            line += "." if sea >= 5 else "#"
            heights[(r, c)] = total / 9
            if 5 <= sea < 9:
                partly_land.add((r, c))
        rows.append(line)
    return rows, partly_land, heights


# How far either side of a place's drawn line between the coasts its land border may wander: the user's choice.
BORDER_BAND_KM = 50
# The cost of a step downhill, from Martin O'Leary's map generator (https://github.com/mewo2/terrain, MIT licence):
# 1 + K * slope squared, with a slope uphill counted at a tenth. His heights run 0 to 1 across a map 1 wide; these are
# metres over metres, so K is set so that a 1 in 10 slope downhill doubles the cost. A design choice.
SLOPE_COST = 2000
# The cost of leaving a square that water runs through, as O'Leary's: RIVER_COST times the square root of the share
# of the place's land that drains through it.
RIVER_COST = 100
# Smooth random roughness in the cost of each step, so that on flat land, where neither ridges nor rivers lead, the
# border wanders as old borders do, instead of running straight. As the displacement by smooth noise in
# https://pvigier.github.io/2019/05/19/vagabond-borders-rivers-cities-roads.html. The cost is multiplied by e to the
# power ROUGHNESS times the noise, which runs from -1 to 1, in waves of each ROUGHNESS_KM. Design choices.
ROUGHNESS = 1.0
ROUGHNESS_KM = (60, 20, 8)
# Broad swings in the land borders, where the land gives no lead: up to BEND_KM either way, in waves of each
# BEND_WAVES_KM. See grow_borders. Design choices.
BEND_KM = 30
BEND_WAVES_KM = (60, 25, 10)
# Unnamed neighbour countries, which take no part in a campaign, grow from all the land within 4 km of the map's edge
# but ports and airfields, a side's coast there included. Their middles are at least NEIGHBOUR_SPACING_KM apart,
# farthest from the two sides' coasts, ports and airfields first, and each holds the stretch of the edge nearest its
# middle. Their land is no side's, so each side's land ends at a border, never at the edge of the map. Design choices.
NEIGHBOUR_SPACING_KM = 200
# The countries are grown and their waters marked over the place's box widened by TINT_PAD_KM on every side, so they
# run on past the box as real countries would, and end at a border or the open sea well outside it. The rules' mask is
# the box cut out of the wider one; the map's tint shows all of it. A design choice: wide enough to take in a country
# whose coast runs along the box, such as Cuba's.
TINT_PAD_KM = 150
# A side's coast within EDGE_COAST_KM of where a coastline leaves the map is not held for it, so a neighbour's border
# can reach the coast there, and the side's land ends at a border well before the edge. A coast that runs along the
# edge stays its side's. Neighbours may also take land in the band between the two sides within EDGE_COAST_KM of the
# edge. A design choice.
EDGE_COAST_KM = 60
# The smallest piece of a country kept on a land mass it shares with other countries, when the piece holds no port or
# airfield: see no_pieces. A design choice.
MIN_PIECE_KM2 = 500


def smooth_noise(seed, height, width, waves=ROUGHNESS_KM):
    """Smooth noise from -1 to 1 on the mask's squares: random values on a coarse grid for each wave length in km,
    eased between, with each shorter wave at 0.7 of the strength of the one before, stretched to fill -1 to 1."""
    import random
    rng = random.Random(seed)
    out = [[0.0] * width for _ in range(height)]
    for i, km in enumerate(waves):
        weight = 0.7 ** i
        n = km / MASK_KM
        grid = [[rng.uniform(-1, 1) for _ in range(int(width / n) + 2)] for _ in range(int(height / n) + 2)]
        ease = lambda t: t * t * (3 - 2 * t)
        for r in range(height):
            gy, ty = int(r / n), ease(r / n - int(r / n))
            for c in range(width):
                gx, tx = int(c / n), ease(c / n - int(c / n))
                top = grid[gy + 1][gx] * (1 - tx) + grid[gy + 1][gx + 1] * tx
                bottom = grid[gy][gx] * (1 - tx) + grid[gy][gx + 1] * tx
                out[r][c] += weight * (bottom * (1 - ty) + top * ty)
    # Blending pulls the values towards 0, so they are stretched back out to fill -1 to 1.
    top = max(abs(v) for row in out for v in row) or 1
    return [[v / top for v in row] for row in out]


ISLAND_KM2 = 1000  # the largest island give_islands gives whole to one side: a design choice


def give_islands(drawn, land, around, held_points, square_of):
    """A small island with one side's ports, air bases or national sites on it, and none of the other's, is that side's
    whole, whichever side of the drawn line it lies: Sirri, off the Arab coast, is Iran's. held_points are those places,
    each with its side."""
    for side, p in held_points:
        r0, c0 = square_of(p)
        k = min(land, key=lambda k: (k[0] - r0) ** 2 + (k[1] - c0) ** 2, default=None)
        if k is None or math.hypot(k[0] - r0, k[1] - c0) > 1.5:
            continue
        island, todo = {k}, [k]
        while todo and len(island) * MASK_KM ** 2 <= ISLAND_KM2:
            u = todo.pop()
            for dr, dc in around:
                v = (u[0] + dr, u[1] + dc)
                if v in land and v not in island:
                    island.add(v)
                    todo.append(v)
        if len(island) * MASK_KM ** 2 > ISLAND_KM2:
            continue
        on_it = {s for s, q in held_points if any(math.hypot(u[0] - square_of(q)[0], u[1] - square_of(q)[1]) <= 1.5 for u in island)}
        if on_it == {side}:
            for u in island:
                drawn[u] = side


def grow_borders(raw, heights, sides, divide, south, west, kx, ky, seed, held_points=()):
    """Each side's land squares, with borders that follow ridges and rivers, as if made by history rather than drawn.

    Every country grows over the land from where it starts, as the territories in Martin O'Leary's map generator do:
    - The two sides start from their coasts, ports and airfields, which always stay their own, so borders move only
      inland.
    - Unnamed neighbours, which take no part in a campaign, start from all the land along the map's edge, a side's
      coast there included. Their land is no side's, so each side's land ends at a border, never at the edge of the
      map.
    A step costs its length times 1 + SLOPE_COST * slope squared, with a slope uphill counted at a tenth, so a country
    climbs a range easily but finds the far side, where the land falls away, costly: a border settles on the ridge.
    Leaving a square that drains much of the land costs more, so a border settles on a river. Smooth random roughness in
    each step's cost adds small turns.

    Each country's cost to reach each square is worked out separately, and each square goes to the country with the
    lowest cost after a smooth random swing of up to the cost of BEND_KM on level land, different for each country. On
    flat land, where costs change slowly, the swing bends a border by tens of km, as an old border bends. On a ridge or
    river the costs jump, so the border keeps to it. The randomness is the same on every run for a place.

    Neither side may take the other's land, by the drawn line or outlines, more than BORDER_BAND_KM from the line, and
    no neighbour may take land within that band, so the two sides still meet where the line was drawn. Land no country
    reaches, such as an island with no port, keeps the drawn side. Returns 'a', 'b' or None for each land square, as
    (row, column)."""
    import heapq
    height, width = len(raw), len(raw[0])
    land = {(r, c) for r in range(height) for c in range(width) if raw[r][c] == "#"}
    at = lambda r, c: (south + (r + 0.5) * MASK_KM / ky, west + (c + 0.5) * MASK_KM / kx)
    drawn = {k: owner(at(*k), sides, divide) for k in land}
    around = [(dr, dc) for dr in (-1, 0, 1) for dc in (-1, 0, 1) if dr or dc]
    give_islands(drawn, land, around, held_points, lambda p: ((p[0] - south) * ky / MASK_KM - 0.5, (p[1] - west) * kx / MASK_KM - 0.5))

    # How far each square is from each side's land, by steps across the squares, up to the band.
    def distance_from(side):
        dist = {k: 0.0 for k, s in drawn.items() if s == side}
        q = [(0.0, k) for k in dist]
        heapq.heapify(q)
        while q:
            d, (r, c) = heapq.heappop(q)
            if d > dist.get((r, c), math.inf) or d > BORDER_BAND_KM:
                continue
            for dr, dc in around:
                n = (r + dr, c + dc)
                if 0 <= n[0] < height and 0 <= n[1] < width:
                    nd = d + MASK_KM * math.hypot(dr, dc)
                    if nd < dist.get(n, math.inf):
                        dist[n] = nd
                        heapq.heappush(q, (nd, n))
        return dist
    near = {"a": distance_from("b"), "b": distance_from("a")}

    # Where water runs: each land square drains to its lowest neighbour, once hollows are filled so that every square
    # drains to the sea or the edge of the map (priority flood, Barnes and others 2014).
    filled, q, seen = {}, [], set()
    for r in range(height):
        for c in range(width):
            k = (r, c)
            if k not in land or any((r + dr, c + dc) not in land for dr, dc in around):
                filled[k] = max(heights[k], 0) if k in land else 0
                if k in land:
                    heapq.heappush(q, (filled[k], k))
                seen.add(k)
    order = []
    while q:
        h, (r, c) = heapq.heappop(q)
        order.append((r, c))
        for dr, dc in around:
            n = (r + dr, c + dc)
            if n in land and n not in seen:
                seen.add(n)
                filled[n] = max(heights[n], h + 1e-3)
                heapq.heappush(q, (filled[n], n))
    flux = {k: 1.0 for k in land}
    for r, c in reversed(order):
        low = min(((r + dr, c + dc) for dr, dc in around), key=lambda n: filled.get(n, -math.inf))
        if low in flux and filled[low] < filled[(r, c)]:
            flux[low] += flux[(r, c)]
    share = {k: f / max(1, len(land)) for k, f in flux.items()}

    rough = smooth_noise(seed, height, width)
    per_km = sorted((1 + RIVER_COST * math.sqrt(share[k])) * math.exp(ROUGHNESS * rough[k[0]][k[1]]) for k in land)
    per_km = per_km[len(per_km) // 2] if per_km else 1

    # Where each country starts: each side from its ports and airfields, each neighbour from its point near the edge.
    starts = {"a": set(), "b": set()}
    sites = []
    for side, data in sides.items():
        for lat, lon in list(data["ports"].values()) + list(data["airfields"].values()):
            r0, c0 = (lat - south) * ky / MASK_KM, (lon - west) * kx / MASK_KM
            sites.append((r0, c0))
            k = min(land, key=lambda k: (k[0] - r0) ** 2 + (k[1] - c0) ** 2, default=None)
            if k is not None and (k[0] - r0) ** 2 + (k[1] - c0) ** 2 <= 9:
                starts[side].add(k)
    anchors = {k: s for s in ("a", "b") for k in starts[s]}
    fixed = dict(anchors)
    # Land along the map's edge, which the neighbours hold, ports and airfields aside.
    at_edge = {k for k in land if min(k[0], k[1], height - 1 - k[0], width - 1 - k[1]) <= 1 and k not in anchors}
    # A side holds its own coast: each of its land squares beside the sea, away from where a coastline leaves the map.
    beside_sea = lambda k: any((k[0] + dr, k[1] + dc) not in land and 0 <= k[0] + dr < height and 0 <= k[1] + dc < width
                               for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)))
    exits = [k for k in at_edge if beside_sea(k)]
    reach = EDGE_COAST_KM / MASK_KM
    def near_exit(k, side):
        """Within reach of where a coastline leaves the map, and nearer that than any port or airfield of the side, so
        a port near the edge keeps the coast that joins it to the rest of its country."""
        exit_d = min((math.hypot(k[0] - e[0], k[1] - e[1]) for e in exits), default=math.inf)
        own_d = min((math.hypot(k[0] - a[0], k[1] - a[1]) for a, s in anchors.items() if s == side), default=math.inf)
        return exit_d < reach and exit_d <= own_d
    for k, side in drawn.items():
        if side is not None and k not in at_edge and beside_sea(k) and not near_exit(k, side):
            starts[side].add(k)
            fixed[k] = side
            sites.append(k)
    from_sites = lambda k: min((math.hypot(k[0] - r0, k[1] - c0) * MASK_KM for r0, c0 in sites), default=math.inf)
    edge = sorted(at_edge, key=from_sites, reverse=True)
    middles = []
    for k in edge:
        if all(math.hypot(k[0] - o[0], k[1] - o[1]) * MASK_KM >= NEIGHBOUR_SPACING_KM for o in middles):
            middles.append(k)
    # Each neighbour holds the stretch of the edge nearest its middle, so it meets each side along a front.
    for k in edge:
        i = min(range(len(middles)), key=lambda i: (k[0] - middles[i][0]) ** 2 + (k[1] - middles[i][1]) ** 2)
        starts.setdefault(f"n{i}", set()).add(k)
        fixed[k] = f"n{i}"

    def allowed(k, who):
        """Whether a country may hold a square: neither side may take the other's land beyond the band, and no neighbour
        may take land in the band, but within EDGE_COAST_KM of the map's edge, where the band would run the two sides
        off the map."""
        mine = drawn[k]
        if mine not in ("a", "b"):
            return True
        band = near[mine].get(k, math.inf) <= BORDER_BAND_KM
        if who in ("a", "b"):
            return who == mine or band
        return not band or min(k[0], k[1], height - 1 - k[0], width - 1 - k[1]) * MASK_KM <= EDGE_COAST_KM

    def grow(who):
        cost = {k: 0.0 for k in starts[who]}
        q = [(0.0, k) for k in cost]
        heapq.heapify(q)
        while q:
            d, u = heapq.heappop(q)
            if d > cost[u]:
                continue
            for dr, dc in around:
                v = (u[0] + dr, u[1] + dc)
                if v not in land or not allowed(v, who):
                    continue
                horiz = MASK_KM * math.hypot(dr, dc)
                vert = (filled[v] - filled[u]) / 1000
                if vert > 0:
                    vert /= 10
                step = horiz * (1 + SLOPE_COST * (vert / horiz) ** 2 + RIVER_COST * math.sqrt(share[u])) \
                    * math.exp(ROUGHNESS * rough[v[0]][v[1]])
                if d + step < cost.get(v, math.inf):
                    cost[v] = d + step
                    heapq.heappush(q, (d + step, v))
        return cost
    costs = {who: grow(who) for who in starts}
    swing = {who: smooth_noise(f"{seed} bend {who}", height, width, BEND_WAVES_KM) for who in starts}

    held = {}
    for k in land:
        # The swing fades out towards the map's edge, so it cannot carry a side along the edge.
        fade = min(1, min(k[0], k[1], height - 1 - k[0], width - 1 - k[1]) * MASK_KM / EDGE_COAST_KM)
        score = {who: c[k] + fade * BEND_KM * per_km * swing[who][k[0]][k[1]] for who, c in costs.items() if k in c}
        held[k] = fixed.get(k) or (min(score, key=score.get) if score else drawn[k] or "none")
    # The map's edge stays the neighbours': no piece there is given away.
    no_pieces(held, land, around, set(anchors), keep=at_edge)
    lost = [k for k, s in anchors.items() if held[k] != s]
    if lost:
        print(f"  {seed}: {len(lost)} port or airfield squares fell in another country's land; kept as their own")
        for k in lost:
            held[k] = fixed[k]
    return {k: s if s in ("a", "b") else None for k, s in held.items()}


def no_pieces(held, land, around, anchors, keep=frozenset()):
    """No exclaves or enclaves, which confuse the eye. On each land mass a country keeps only its largest piece. On a
    land mass it shares, even that piece goes unless it holds a port or airfield (anchors), is the country's largest
    anywhere, or is at least MIN_PIECE_KM2. A piece that goes is given to the country it borders most, until none is
    left. An island of one country is a land mass of its own, so it keeps its side. A piece with a square in keep, the
    neighbours' land along the map's edge, always stays."""
    four = ((1, 0), (-1, 0), (0, 1), (0, -1))
    for _ in range(20):
        changed = False
        seen, pieces = set(), {}
        for k in land:
            if k in seen:
                continue
            piece, todo = [], [k]
            seen.add(k)
            while todo:
                u = todo.pop()
                piece.append(u)
                for dr, dc in four:
                    v = (u[0] + dr, u[1] + dc)
                    if v in land and v not in seen and held[v] == held[k]:
                        seen.add(v)
                        todo.append(v)
            pieces.setdefault(held[k], []).append(piece)
        # The land mass of each square, joined across corners as the land is.
        mass, label = {}, 0
        for k in land:
            if k in mass:
                continue
            mass[k], todo = label, [k]
            while todo:
                u = todo.pop()
                for dr, dc in around:
                    v = (u[0] + dr, u[1] + dc)
                    if v in land and v not in mass:
                        mass[v] = label
                        todo.append(v)
            label += 1
        shared = {}
        for k in land:
            shared.setdefault(mass[k], set()).add(held[k])
        for who, list_ in pieces.items():
            largest = {}
            for piece in list_:
                m = mass[piece[0]]
                if len(piece) > len(largest.get(m, [])):
                    largest[m] = piece
            biggest = max(list_, key=len)
            for piece in list_:
                if any(u in keep for u in piece):
                    continue
                if piece is largest[mass[piece[0]]] and (
                        len(shared[mass[piece[0]]]) == 1 or piece is biggest
                        or len(piece) * MASK_KM ** 2 >= MIN_PIECE_KM2 or any(u in anchors for u in piece)):
                    continue
                around_it = {}
                for u in piece:
                    for dr, dc in four:
                        v = (u[0] + dr, u[1] + dc)
                        if v in land and held[v] != who:
                            around_it[held[v]] = around_it.get(held[v], 0) + 1
                if around_it:
                    to = max(around_it, key=around_it.get)
                    for u in piece:
                        held[u] = to
                    changed = True
        if not changed:
            return


HARBOUR_BOX_NM = 20  # how far round a port to look for its berths and anchorage
BERTHS = 200  # berth slots kept for each port, nearest first
ANCHORAGE_FROM_NM = 3  # the anchorage's middle is at least this far from the port: a design choice
ANCHORAGE_RADIUS_NM = 1  # a design choice
SLOT_NM = 0.5  # the spacing of the game's own height points, 30 arc-seconds of latitude


def harbour(lat0, lon0):
    """harbour_within, searching 20 nm round the port, then 40 and 60 nm while too few berths are found: a port far up a
    river has its berths and anchorage where the river meets open water."""
    for box in (HARBOUR_BOX_NM, 40, 60):
        found = harbour_within(lat0, lon0, box)
        if len(found[0]) >= 150:
            break
    return found


def harbour_within(lat0, lon0, box_nm):
    """A port's berths and its anchorage, from the game's own heights on a grid of SLOT_NM squares round the port.
    A slot is a point at sea with sea at all eight points round it. The search runs through the sea from the sea point
    nearest the port, in a body of water with room for at least 60 slots, so a basin cut off from open water is passed
    over for the open water beyond.
    - Berths: the BERTHS slots nearest the port, outside the anchorage.
    - Anchorage, where ships rearm away from the berths, as navies load ammunition at explosive anchorages: the slot
      nearest the port, at least ANCHORAGE_FROM_NM away, with sea everywhere within ANCHORAGE_RADIUS_NM; its slots are
      those within that radius.
    Returns (berths, anchorage middle, anchorage slots), each point as (lat, lon)."""
    from collections import deque
    coslat = math.cos(math.radians(lat0))
    n = int(box_nm / SLOT_NM)
    to_ll = lambda i, j: (lat0 + i * SLOT_NM / 60, lon0 + j * SLOT_NM / 60 / coslat)
    sea = {(i, j): game_height(*to_ll(i, j)) < 0 for i in range(-n, n + 1) for j in range(-n, n + 1)}
    clear = lambda k: sea[k] and all(sea.get((k[0] + a, k[1] + b), True) for a in (-1, 0, 1) for b in (-1, 0, 1))
    nm = lambda k: math.hypot(k[0], k[1]) * SLOT_NM
    # Bodies of water, with their slots.
    body, slots_in = {}, []
    for k, s in sea.items():
        if not s or k in body:
            continue
        label, found, q = len(slots_in), 0, deque([k])
        body[k] = label
        while q:
            p = q.popleft()
            found += clear(p)
            for a in (-1, 0, 1):
                for b in (-1, 0, 1):
                    m = (p[0] + a, p[1] + b)
                    if sea.get(m) and m not in body:
                        body[m] = label
                        q.append(m)
        slots_in.append(found)
    if not slots_in:
        return [], None, []
    roomy = [k for k in body if slots_in[body[k]] >= 60] or list(body)
    start = min(roomy, key=nm)
    slots = sorted((k for k in body if body[k] == body[start] and clear(k)), key=nm)
    open_water = lambda k: all(sea.get((k[0] + a, k[1] + b), True) for a in range(-2, 3) for b in range(-2, 3)
                               if math.hypot(a, b) * SLOT_NM <= ANCHORAGE_RADIUS_NM)
    middle = next((k for k in slots if nm(k) >= ANCHORAGE_FROM_NM and open_water(k)), None) \
        or next((k for k in slots if nm(k) >= ANCHORAGE_FROM_NM), None) or (slots[-1] if slots else None)
    if middle is None:
        return [], None, []
    near = lambda k, r: math.hypot(k[0] - middle[0], k[1] - middle[1]) * SLOT_NM <= r
    anchorage = [k for k in slots if near(k, ANCHORAGE_RADIUS_NM)]
    berths = [k for k in slots if not near(k, ANCHORAGE_RADIUS_NM + SLOT_NM)][:BERTHS]
    return [to_ll(*k) for k in berths], to_ll(*middle), [to_ll(*k) for k in anchorage]


def yards_of(b, place):
    """Each supplier's export yard's passage to the region, from tools/passages.json: the yard, the distance in nautical
    miles and the cell the passage ends in."""
    import json
    path = REPO / "tools" / "passages.json"
    if not path.exists():
        return []
    rows = json.loads(path.read_text(encoding="utf-8")).get(place["name"], {})
    out = []
    for name, v in rows.items():
        if not v["bloc"].startswith("yard:"):
            continue
        lat, lon = v["entry"]
        cell = min(range(len(b["cells"])), key=lambda i: (b["cells"][i]["lat"] - lat) ** 2 + (b["cells"][i]["lon"] - lon) ** 2)
        out.append((v["bloc"][5:], name, v["nm"], cell))
    return out


def islets(mask, partly_land):
    """Squares marked sea that hold some land, with sea in all eight squares round them: small islands the mask cannot
    show. Ships are not placed on them. As row * columns + column."""
    rows, cols = len(mask), len(mask[0])
    sea = lambda r, c: not (0 <= r < rows and 0 <= c < cols) or mask[r][c] in ".abx"
    return sorted(r * cols + c for r, c in partly_land
                  if sea(r, c) and all(sea(r + dr, c + dc) for dr in (-1, 0, 1) for dc in (-1, 0, 1)))


def mark_waters(mask, land_side):
    """Each side's land and territorial sea on the mask, from grow_borders. Side a's land becomes 'A' and side b's 'B'.
    Each sea square within TERRITORIAL_NM of a coast square of one side, measured between the squares' middles, becomes
    'a' or 'b', or 'x' within reach of both. Islands count as their side's coast. Land of neither side stays '#'. Sea
    nearer a neighbour's coast than either side's stays '.', so a side's waters end off the coast at the median line
    with a neighbour, as between the two sides (UN Convention on the Law of the Sea, Article 15). The mask's edge counts
    as a neighbour's coast."""
    rows = [list(r) for r in mask]
    height, width = len(rows), len(rows[0])
    reach = TERRITORIAL_NM * 1.852 / MASK_KM
    n = math.ceil(reach)
    around = [(dr, dc, math.hypot(dr, dc)) for dr in range(-n, n + 1) for dc in range(-n, n + 1) if math.hypot(dr, dc) <= reach]
    coasts = {"a": [], "b": [], "n": []}
    for r in range(height):
        for c in range(width):
            if rows[r][c] != "#":
                continue
            side = land_side.get((r, c)) or "n"
            if any(0 <= r + dr < height and 0 <= c + dc < width and mask[r + dr][c + dc] != "#"
                   for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                coasts[side].append((r, c))
            if side != "n":
                rows[r][c] = side.upper()
    # The nearest coast of each kind to each sea square in reach.
    nearest = {}
    for side, squares in coasts.items():
        for r, c in squares:
            for dr, dc, d in around:
                rr, cc = r + dr, c + dc
                if 0 <= rr < height and 0 <= cc < width and rows[rr][cc] == ".":
                    best = nearest.setdefault((rr, cc), {})
                    if d < best.get(side, math.inf):
                        best[side] = d
    for (r, c), best in nearest.items():
        sides = [k for k in ("a", "b") if k in best]
        # The mask's edge counts as a neighbour's coast, so a side's waters never run off the mask in a straight line.
        edge = min(r, c, height - 1 - r, width - 1 - c) + 0.5
        if not sides or min(best.get("n", math.inf), edge) < min(best[k] for k in sides):
            continue
        rows[r][c] = "x" if len(sides) == 2 else sides[0]
    return ["".join(r) for r in rows]


# Where places.py places a military site that sources do not give. Design choices.
PLACED_NAVAL_FROM_KM = 8  # a placed naval base from the side's first port
PLACED_INLAND_KM = 5  # a placed air base from the coast
PLACED_SPACING_KM = 30  # a placed air base from any other air base
CIVIL_SPACING_KM = 10  # a placed air base from any civil airport
SHARED_FIELD_KM = 5  # nearer than this, an air base and a civil airport count as one field (Tuning.SharedFieldKm)
PLACED_HEIGHT_M = 300  # the highest ground a placed air base stands on
# The depot and dry docks stand on the side's own land within SPOT_REACH_KM of its naval base: the docks on the shore,
# the depot back from it. Their models keep SPOT_GAP_KM of clear ground between each other, and from airfields, civil
# airports and national sites (tools/sites.csv). They are looked for on a grid SPOT_STEP_KM across. SPOTS is the depot
# and the most docks a side can have (Scenario.NeighbourDocks). Design choices.
SPOT_REACH_KM = 10
SPOT_STEP_KM = 0.3
SPOT_GAP_KM = 0.1
SPOTS = 7
DEPOT_MODEL, DOCK_MODEL, AIRFIELD_MODEL = "tgt_ammo_depot_small", "nv_pt_boats_docks", "airfield_small_1"


def model_km(name):
    """How far a land unit's model reaches from its middle, in km."""
    from catalogue import DATA, footprint_m, read_ini
    return footprint_m(read_ini(DATA / "land_units" / f"{name}.ini")) / 1000


def built_ground(place, airfields):
    """What already stands on a place's land, as (point, reach in km): the air bases given, the civil airports and the
    national sites."""
    import csv
    airfield = model_km(AIRFIELD_MODEL)
    out = [(p, airfield) for p in airfields]
    out += [(p, airfield) for p in civil_airports(place["name"])]
    lines = [l for l in (REPO / "tools" / "sites.csv").read_text(encoding="utf-8").splitlines() if l and not l.startswith("#")]
    out += [((float(r["lat"]), float(r["lon"])), model_km(r["model"])) for r in csv.DictReader(lines) if r["place"] == place["name"]]
    return out


def military(place, side):
    """A side's data with its military sites from tools/bases.py: its air bases as its airfields, and its
    naval base as its first port. A port within 3 km of the naval base is the same harbour and gives way to it."""
    from bases import BASES
    data = dict(place[side])
    own = BASES[place["name"]][side]
    data["airfields"] = dict(own["air"])
    data["naval"] = own["naval"]
    data["placed"] = []
    if own["naval"]:
        name, p = own["naval"]
        kx, ky = km_per_degree(p[0])
        rest = {n: q for n, q in data["ports"].items() if math.hypot((q[0] - p[0]) * ky, (q[1] - p[1]) * kx) >= 3}
        data["ports"] = {name: p, **rest}
    return data


def civil_airports(place_name):
    """The civil airports of a place, from tools/life.csv."""
    import csv
    path = REPO / "tools" / "life.csv"
    lines = [l for l in path.read_text(encoding="utf-8").splitlines() if l and not l.startswith("#")]
    return [(float(r["lat"]), float(r["lon"])) for r in csv.DictReader(lines)
            if r["place"] == place_name and r["kind"] == "airport"]


def held_points(place, sides):
    """Each side's ports, air bases and national sites ashore, as (side, point)."""
    import csv
    out = [(side, p) for side, data in sides.items() for p in list(data["ports"].values()) + list(data["airfields"].values())]
    lines = [l for l in (REPO / "tools" / "sites.csv").read_text(encoding="utf-8").splitlines() if l and not l.startswith("#")]
    out += [(r["side"].lower(), (float(r["lat"]), float(r["lon"]))) for r in csv.DictReader(lines) if r["place"] == place["name"] and r["offshore"] != "yes"]
    return out


def base_spots(naval, own, built):
    """Points for the depot and the dry docks at a naval base, from the game's own heights: the depot first, on land
    with no sea within about 1 km, then the docks, on land at the shore. Each is the nearest such point to the naval
    base, with its model clear of the others' and of what is built there already. own tells whether a point is the side's
    land."""
    lat0, lon0 = naval
    kx, ky = km_per_degree(lat0)
    n = round(SPOT_REACH_KM / SPOT_STEP_KM)
    depot, dock = model_km(DEPOT_MODEL), model_km(DOCK_MODEL)
    step = 0.9  # about the game's height spacing, in km
    land = lambda p: game_height(*p) > 0 and own(p)
    shore = lambda p: any(game_height(p[0] + a * step / ky, p[1] + b * step / kx) < 0
                          for a in (-1, 0, 1) for b in (-1, 0, 1) if a or b)
    points = [(lat0 + i * SPOT_STEP_KM / ky, lon0 + j * SPOT_STEP_KM / kx) for i in range(-n, n + 1) for j in range(-n, n + 1)
              if math.hypot(i, j) * SPOT_STEP_KM <= SPOT_REACH_KM]
    points.sort(key=lambda p: math.hypot((p[0] - lat0) * ky, (p[1] - lon0) * kx))
    on_land = [p for p in points if land(p)]
    at_shore = {p for p in on_land if shore(p)}
    inland = [p for p in on_land if p not in at_shore]
    chosen, taken = [], list(built)
    def take(pool, count, reach):
        for p in pool:
            if len(chosen) >= count:
                return
            if all(math.hypot((p[0] - q[0]) * ky, (p[1] - q[1]) * kx) >= reach + r + SPOT_GAP_KM for q, r in taken):
                chosen.append(p)
                taken.append((p, reach))
    take(inland, 1, depot)
    take(on_land, 1, depot)
    take([p for p in on_land if p in at_shore], SPOTS, dock)
    take(on_land, SPOTS, dock)
    return chosen


def build(place):
    south, west, north, east = place["box"]
    if "cell_km" not in place:
        # About 18 cells across the box's longest side, from 20 to 50 km apart. A modelling choice.
        kx0, ky0 = km_per_degree((south + north) / 2)
        place["cell_km"] = max(20, min(50, round(max((east - west) * kx0, (north - south) * ky0) / 18)))
    sides = {k: military(place, k) for k in ("a", "b")}
    divide = None
    if place.get("divide"):
        port = next(iter(place["a"]["ports"].values()))
        divide = (place["divide"], 0)
        divide = (place["divide"], 1 if divide_side(port, (place["divide"], 1)) == "a" else -1)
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
    heights = {p: game_height(*p) for p in every}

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

    # The countries over the wider box, then the place's own box cut out of it.
    pad = round(TINT_PAD_KM / MASK_KM)
    rows, cols = math.ceil(height_km / MASK_KM), math.ceil(width_km / MASK_KM)
    wide_south, wide_west = south - pad * MASK_KM / ky, west - pad * MASK_KM / kx
    raw, wide_partly, wide_heights = game_mask(wide_south, wide_west, kx, ky, width_km + 2 * pad * MASK_KM, height_km + 2 * pad * MASK_KM)
    wide_side = grow_borders(raw, wide_heights, sides, divide, wide_south, wide_west, kx, ky, place["name"],
                             held_points=held_points(place, sides))
    tint = mark_waters(raw, wide_side)
    inside = lambda k: pad <= k[0] < pad + rows and pad <= k[1] < pad + cols
    mask = [row[pad:pad + cols] for row in tint[pad:pad + rows]]
    land_side = {(r - pad, c - pad): s for (r, c), s in wide_side.items() if inside((r, c))}
    partly_land = {(r - pad, c - pad) for r, c in wide_partly if inside((r, c))}

    # A cell is a side's coast if that side's land lies in it or in a land cell next to it. A point on land takes the
    # side of its mask square, or by the drawn line where that square is mostly sea.
    def side_at(p):
        k = (int((p[0] - south) * ky / MASK_KM), int((p[1] - west) * kx / MASK_KM))
        return land_side[k] if k in land_side else owner(p, sides, divide)

    def land_owners(c):
        return {side_at(p) for p in samples[c] if heights[p] >= 0} - {None}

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
            "a_coast": "a" in coast,
            "b_coast": "b" in coast,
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

    sea_mask = lambda k: not (0 <= k[0] < rows and 0 <= k[1] < cols) or mask[k[0]][k[1]] in ".abx"
    middle_of = lambda k: (south + (k[0] + 0.5) * MASK_KM / ky, west + (k[1] + 0.5) * MASK_KM / kx)
    km_apart = lambda p, q: math.hypot((p[0] - q[0]) * ky, (p[1] - q[1]) * kx)
    own_land = lambda s: [k for k, v in land_side.items() if v == s and not sea_mask(k)]
    # A naval base where the side has none in the box: the coast square nearest its first port, at least
    # PLACED_NAVAL_FROM_KM away, so it stands apart from the commercial berths.
    for side, data in sides.items():
        if data["naval"]:
            continue
        port = next(iter(data["ports"].values()))
        coast = [k for k in own_land(side)
                 if any(sea_mask((k[0] + a, k[1] + b)) for a in (-1, 0, 1) for b in (-1, 0, 1))
                 and km_apart(middle_of(k), port) >= PLACED_NAVAL_FROM_KM]
        if coast:
            p = middle_of(min(coast, key=lambda k: km_apart(middle_of(k), port)))
            data["ports"] = {"Naval base": p, **data["ports"]}
            data["placed"].append(("naval base", "Naval base", p))
    # More air bases where the side has fewer than MIN_AIR_BASES: on its own land, PLACED_INLAND_KM inland, from 0 to
    # PLACED_HEIGHT_M high, PLACED_SPACING_KM from any other air base and CIVIL_SPACING_KM from any civil airport,
    # nearest its naval base. Where no square meets that, as on a small island, the rules ease: first inland and spacing,
    # then the distance from civil airports, down to SHARED_FIELD_KM and then to none. The game moves a civil airfield
    # that close to an air base out of its way (Campaign.CivilFieldAt).
    civil = civil_airports(place["name"])
    for side, data in sides.items():
        naval = next(iter(data["ports"].values()))
        for inland_km, spacing_km, civil_km in ((PLACED_INLAND_KM, PLACED_SPACING_KM, CIVIL_SPACING_KM), (2, PLACED_SPACING_KM, CIVIL_SPACING_KM),
                                                (2, 15, CIVIL_SPACING_KM), (0, 10, CIVIL_SPACING_KM), (0, 10, SHARED_FIELD_KM), (0, 10, 0)):
            reach = math.ceil(inland_km / MASK_KM)
            while len(data["airfields"]) < MIN_AIR_BASES:
                taken = [p for s in sides.values() for p in s["airfields"].values()]
                fits = [k for k in own_land(side)
                        if 0 <= wide_heights[(k[0] + pad, k[1] + pad)] <= PLACED_HEIGHT_M
                        and not any(sea_mask((k[0] + a, k[1] + b)) for a in range(-reach, reach + 1) for b in range(-reach, reach + 1)
                                    if math.hypot(a, b) * MASK_KM <= inland_km)
                        and all(km_apart(middle_of(k), p) >= spacing_km for p in taken)
                        and all(km_apart(middle_of(k), p) >= civil_km for p in civil)]
                if not fits:
                    break
                p = middle_of(min(fits, key=lambda k: km_apart(middle_of(k), naval)))
                # Named after the nearest town: a port, or the naval base without its kind.
                towns = {re.sub(r" (naval base|naval station|dockyard)$", "", n): q for n, q in data["ports"].items() if n != "Naval base"}
                town = min(towns, key=lambda n: km_apart(towns[n], p))
                name = town + " air base"
                if name in data["airfields"]:
                    name += f" {sum(n.startswith(name) for n in data['airfields']) + 1}"
                data["airfields"][name] = p
                data["placed"].append(("air base", name, p))

    sites = {}
    built = built_ground(place, [p for data in sides.values() for p in data["airfields"].values()])
    for side, data in sides.items():
        sites[side] = {
            "ports": [(name, p, nearest(p)) for name, p in data["ports"].items()],
            "airfields": [(name, p, nearest(p)) for name, p in data["airfields"].items()],
            "spots": [(f"Spot {k + 1}", p, nearest(p)) for k, p in enumerate(base_spots(next(iter(data["ports"].values())), lambda p, s=side: side_at(p) == s, built))],
            "placed": data["placed"],
        }
    from game_terrain import wet_squares
    lanes = sorted({i for lane in place["lanes"] for i in along(lane)})
    disputed = [(name, p, nearest(p)) for name, p in place["disputed"].items()]
    return {"name": place["name"], "kind": place["kind"],
            "nations": {side: NATIONS[place[side]["real"]] for side in ("a", "b")}, "cell_km": place["cell_km"], "size_km": size, "lat0": lat0, "south": south, "west": west,
            "cells": out, "sides": sites, "lanes": lanes, "disputed": disputed,
            "mask": mask, "islets": islets(mask, partly_land), "wet": wet_squares(mask, [(c["lat"], c["lon"], c["x"], c["y"]) for c in out], lat0, south, west), "tint": tint, "tint_pad": pad,
            "harbours": {side: harbour(*sites[side]["ports"][0][1]) for side in ("a", "b")}}


def cs_string(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def homes_of(b, place):
    """The home base of each bloc's distant power nearest the region by sea, from tools/passages.json, with the cell its
    passage ends in. A bloc whose own country holds one of the region's coasts sends no distant power there."""
    import json
    path = REPO / "tools" / "passages.json"
    if not path.exists():
        return []
    rows = json.loads(path.read_text(encoding="utf-8")).get(place["name"], {})
    coasts = {place["a"]["real"], place["b"]["real"]}
    out = []
    for bloc, country in POWERS.items():
        if country in coasts:
            continue
        mine = [(v["nm"], name, v["entry"]) for name, v in rows.items() if v["bloc"] == bloc]
        if not mine:
            continue
        nm, name, (lat, lon) = min(mine)
        cell = min(range(len(b["cells"])), key=lambda i: (b["cells"][i]["lat"] - lat) ** 2 + (b["cells"][i]["lon"] - lon) ** 2)
        out.append((bloc, name, nm, cell))
    return out


def write(built):
    f = lambda v: f"{v:.5f}"
    lines = [
        "// Written by tools/places.py from Sea Power's own heights and depths. Do not edit by hand.",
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
        (an, af), (bn, bf) = b["nations"]["a"], b["nations"]["b"]
        lines.append(f"            Kind = {cs_string(b['kind'])}, ANation = {cs_string(an)}, AFlag = {cs_string(af)}, "
                     f"BNation = {cs_string(bn)}, BFlag = {cs_string(bf)},")
        lines.append("            Cells = new[]")
        lines.append("            {")
        for c in b["cells"]:
            lines.append(
                f"                new PlaceCell {{ Name = {cs_string(c['name'])}, Lat = {f(c['lat'])}, Lon = {f(c['lon'])}, X = {c['x']:.1f}, Y = {c['y']:.1f}, "
                f"DepthM = {c['depth']:.0f}, Links = new[] {{ {', '.join(map(str, c['links']))} }}, "
                f"ACoast = {str(c['a_coast']).lower()}, BCoast = {str(c['b_coast']).lower()} }},")
        lines.append("            },")
        for side in ("a", "b"):
            for kind in ("ports", "airfields"):
                prop = side.upper() + ("Ports" if kind == "ports" else "Airfields")
                items = ", ".join(f"new PlaceSite({cs_string(n)}, {f(p[0])}, {f(p[1])}, {i})" for n, p, i in b["sides"][side][kind])
                lines.append(f"            {prop} = new PlaceSite[] {{ {items} }},")
            items = ", ".join(f"new PlaceSite({cs_string(n)}, {f(p[0])}, {f(p[1])}, {i})" for n, p, i in b["sides"][side]["spots"])
            lines.append(f"            {side.upper()}BaseSpots = new PlaceSite[] {{ {items} }},")
        lines.append(f"            Lanes = new[] {{ {', '.join(map(str, b['lanes']))} }},")
        items = ", ".join(f"new PlaceSite({cs_string(n)}, {f(p[0])}, {f(p[1])}, {i})" for n, p, i in b["disputed"])
        lines.append(f"            Disputed = new PlaceSite[] {{ {items} }},")
        homes = ", ".join(f"new PlaceHome({cs_string(bloc)}, {cs_string(name)}, {nm}, {cell})" for bloc, name, nm, cell in b["homes"])
        lines.append(f"            Homes = new PlaceHome[] {{ {homes} }},")
        yards = ", ".join(f"new PlaceYard({cs_string(s)}, {cs_string(name)}, {nm}, {cell})" for s, name, nm, cell in b["yards"])
        lines.append(f"            Yards = new PlaceYard[] {{ {yards} }},")
        for side in ("a", "b"):
            berths, middle, anchorage = b["harbours"][side]
            flat = lambda pts: ", ".join(f"{f(la)}, {f(lo)}" for la, lo in pts)
            mid = f"{f(middle[0])}, {f(middle[1])}" if middle else "double.NaN, double.NaN"
            lines.append(f"            {side.upper()}Harbour = new PlaceHarbour(new double[] {{ {flat(berths)} }}, {mid}, new double[] {{ {flat(anchorage)} }}),")
        lines.append(f"            MaskKm = {MASK_KM},")
        lines.append(f"            Islets = new int[] {{ {', '.join(map(str, b['islets']))} }},")
        lines.append(f"            Wet = new int[] {{ {', '.join(map(str, b['wet']))} }},")
        def rle_mask(rows):
            out_rows = []
            for row in rows:
                parts = []
                i, n = 0, len(row)
                while i < n:
                    j = i + 1
                    while j < n and row[j] == row[i]:
                        j += 1
                    cnt = j - i
                    parts.append(f"{cnt}{row[i]}" if cnt > 1 else row[i])
                    i = j
                out_rows.append("".join(parts))
            return "|".join(out_rows)
        lines.append(f'            Mask = PlaceCells.DecodeMask("{rle_mask(b["mask"])}"),')
        lines.append(f"            TintPad = {b['tint_pad']},")
        lines.append(f'            TintMask = PlaceCells.DecodeMask("{rle_mask(b["tint"])}"),')
        lines.append("        },")
    lines += ["    };", ""]
    lines.append("    /// <summary>Each bloc's distant power: its invented name and flag, from tools/nations.py.</summary>")
    lines.append("    public static readonly (string Bloc, string Name, string Flag)[] Powers =")
    lines.append("    {")
    for bloc, country in POWERS.items():
        name, flag = NATIONS[country]
        lines.append(f"        ({cs_string(bloc)}, {cs_string(name)}, {cs_string(flag)}),")
    lines += ["    };", "}", ""]
    OUT.write_text("\n".join(lines), encoding="utf-8")


if __name__ == "__main__":
    import sys
    # Names such as İzmir do not fit the Windows console's own encoding.
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")
    built = []
    for p in PLACES:
        b = build(p)
        b["homes"] = homes_of(b, p)
        b["yards"] = yards_of(b, p)
        built.append(b)
        print("built", p["name"], file=sys.stderr, flush=True)
    for b in built:
        print(f"{b['name']}: {len(b['cells'])} sea cells, {len(b['lanes'])} on lanes, "
              f"{sum(c['a_coast'] for c in b['cells'])} on side a's coast, {sum(c['b_coast'] for c in b['cells'])} on side b's.")
        for side in ("a", "b"):
            s = b["sides"][side]
            print(f"  {side}: {len(s['airfields'])} air bases, {len(s['spots'])} depot and dock spots, naval base {s['ports'][0][0]}")
            for kind, name, (lat, lon) in s["placed"]:
                print(f"    placed {kind} {name} at {lat:.4f}, {lon:.4f}")
    write(built)
    print("Wrote", OUT)
