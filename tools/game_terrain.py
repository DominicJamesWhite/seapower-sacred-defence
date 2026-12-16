"""The ground as a campaign mission draws it, worked out as the game's code does, to find which points are dry.

The game does not draw its height files as they are. It projects them onto the mission's own map, a Lambert conformal
conic on a turned globe (LCC, LCCTextureBuilder), in steps of about 927 m. It makes the sea 2 to 4 times deeper
(TerrainUtils.ScaleDEMHeight), and smooths ground near sea level (TerrainUtils.LCCVertexSampler). So the shore moves a
little, and low land by the sea is often under water. This gives -125 m for a point the game logged at -126 m.
"""
import math

import places as P

# The game's units of height to a metre.
UNITS_PER_METRE = 0.0148809375
# The mission's map reaches this far past the farthest sea area: BattleMission.MarginNm, and MaxHalfEdgeNm at most.
MARGIN_NM, MAX_HALF_EDGE_NM = 200, 2450


def turn(v, axis, angle):
    """A vector turned about an axis (Rodrigues' formula)."""
    c, s = math.cos(angle), math.sin(angle)
    along = sum(p * q for p, q in zip(v, axis))
    cross = (axis[1] * v[2] - axis[2] * v[1], axis[2] * v[0] - axis[0] * v[2], axis[0] * v[1] - axis[1] * v[0])
    return tuple(v[i] * c + cross[i] * s + axis[i] * along * (1 - c) for i in range(3))


def on_globe(lat, lon):
    """A point in degrees as a vector from the globe's middle."""
    lat, lon = math.radians(lat), math.radians(lon)
    return math.cos(lat) * math.cos(lon), math.cos(lat) * math.sin(lon), math.sin(lat)


class Projection:
    """The game's LCC: a Lambert conformal conic on a globe turned so that its axis runs through a given point."""

    def __init__(self, lat, lon, parallel_1, parallel_2, axis_lat, axis_lon):
        axis = on_globe(axis_lat, axis_lon)
        flat = math.hypot(axis[0], axis[1])
        self.turn_axis = (axis[1] / flat, -axis[0] / flat, 0.0)
        self.turn_angle = math.acos(max(-1.0, min(1.0, axis[2])))
        middle = self.turned(lat, lon)
        self.ref_lon = math.atan2(middle[1], middle[0])
        p1, p2 = math.radians(parallel_1), math.radians(parallel_2)
        tan = lambda p: math.tan(math.pi / 4 + p / 2)
        self.n = math.log(math.cos(p1) / math.cos(p2)) / math.log(tan(p2) / tan(p1))
        self.f = math.cos(p1) * tan(p1) ** self.n / self.n
        self.rho_0 = self.f / tan(math.asin(middle[2])) ** self.n

    def turned(self, lat, lon):
        return turn(on_globe(lat, lon), self.turn_axis, self.turn_angle)

    def to_map(self, lat, lon):
        v = self.turned(lat, lon)
        rho = self.f / math.tan(math.pi / 4 + math.asin(max(-1.0, min(1.0, v[2]))) / 2) ** self.n
        east = math.atan2(v[1], v[0]) - self.ref_lon
        east -= 2 * math.pi * round(east / (2 * math.pi))
        return rho * math.sin(self.n * east), self.rho_0 - rho * math.cos(self.n * east)

    def to_globe(self, x, y):
        down = self.rho_0 - y
        rho = math.copysign(math.hypot(x, down), self.n)
        lon = math.atan2(x, down) / self.n + self.ref_lon
        lat = 2 * math.atan((self.f / rho) ** (1 / self.n)) - math.pi / 2
        v = turn(on_globe(math.degrees(lat), math.degrees(lon)), self.turn_axis, -self.turn_angle)
        return math.degrees(math.asin(v[2])), math.degrees(math.atan2(v[1], v[0]))

    def scale(self, lat, lon):
        """Map units to a metre at a point."""
        step = 1e-4
        (x1, y1), (x2, y2) = self.to_map(lat - step, lon), self.to_map(lat + step, lon)
        return math.hypot(x1 - x2, y1 - y2) / (math.radians(2 * step) * 6378000)


def projection_for(lat, lon, half_edge_nm):
    """The projection BattleMission.WritePlayArea gets from LCC.FromControlPoint, with its map's half width in map units."""
    half = half_edge_nm / 60
    axis_away = min(85, max(45, half * math.sqrt(2) + 15))
    axis_lat, axis_lon = lat + axis_away, lon
    if axis_lat > 90:
        axis_lat, axis_lon = 180 - axis_lat, lon + 180
    middle = 90 - axis_away
    projection = Projection(lat, lon, middle - 2 * half / 3, middle + 2 * half / 3, axis_lat, axis_lon)
    return projection, math.hypot(*projection.to_map(lat + half, lon)) * (half_edge_nm + 1) / half_edge_nm


class Ground:
    """The drawn ground: nodes about 927 m apart on the mission's map, with a point between each two."""
    BLUR = [[math.exp(-(i * i + j * j) / 2) for i in range(-2, 3)] for j in range(-2, 3)]
    BLUR_SUM = sum(map(sum, BLUR))
    # Points per chunk, whose edge points the game does not smooth.
    CHUNK = 48

    def __init__(self, projection, extent, lat, lon):
        self.projection, self.extent = projection, extent
        # LCCTextureBuilder.ComputeHiResTextureSize.
        self.size = math.ceil(2 * extent / projection.scale(lat, lon) / (111317.09969219833 * 20 / 2400))
        self.nodes, self.points = {}, {}

    def node(self, col, row):
        """The height of a node, in the game's units: between the four height samples round it, the sea deepened."""
        if (col, row) not in self.nodes:
            step = 2 * self.extent / self.size
            lat, lon = self.projection.to_globe(col * step - self.extent, self.extent - row * step)
            x, y = (lon + 180) * 120, (90 - lat) * 120
            i, j = math.floor(x), math.floor(y)
            u, v = x - i, y - j
            sample = lambda a, b: P.game_height(90 - b / 120, a / 120 - 180)
            h = UNITS_PER_METRE * (sample(i, j) * (1 - u) * (1 - v) + sample(i + 1, j) * u * (1 - v)
                                   + sample(i, j + 1) * (1 - u) * v + sample(i + 1, j + 1) * u * v)
            self.nodes[(col, row)] = h if h >= 0 else h * (4 if h > -50 * UNITS_PER_METRE else 2)
        return self.nodes[(col, row)]

    def rough(self, a, b):
        """A point before smoothing: a node, or between nodes, weighted by distance."""
        col, row, u, v = a // 2, b // 2, (a % 2) / 2, (b % 2) / 2
        if u == 0 and v == 0:
            return self.node(col, row)
        near = [(self.node(col, row), u * u + v * v), (self.node(col + 1, row), (1 - u) ** 2 + v * v),
                (self.node(col + 1, row + 1), (1 - u) ** 2 + (1 - v) ** 2), (self.node(col, row + 1), u * u + (1 - v) ** 2)]
        return sum(h / d for h, d in near) / sum(1 / d for _, d in near)

    def point(self, a, b):
        """A point smoothed as the game does: only from 200 m deep to 100 m high, and not at a chunk's edge."""
        if (a, b) not in self.points:
            h = self.rough(a, b)
            inside = 1 <= a % self.CHUNK <= self.CHUNK - 1 and 1 <= b % self.CHUNK <= self.CHUNK - 1
            if inside and -200 * UNITS_PER_METRE < h < 100 * UNITS_PER_METRE:
                h = sum(self.BLUR[j + 2][i + 2] * self.rough(a + i, b + j) for i in range(-2, 3) for j in range(-2, 3)) / self.BLUR_SUM
            self.points[(a, b)] = h
        return self.points[(a, b)]

    def at(self, lat, lon):
        """The height the game gives at a point, in metres, the sea deepened as it is drawn."""
        x, y = self.projection.to_map(lat, lon)
        per = self.size / self.extent
        a, b = (self.extent + x) * per, (self.extent - y) * per
        i, j = math.floor(a), math.floor(b)
        u, v = a - i, b - j
        nw, ne, se, sw = self.point(i, j), self.point(i + 1, j), self.point(i + 1, j + 1), self.point(i, j + 1)
        # Each square of ground is two triangles.
        h = ne + (1 - u) * (nw - ne) + v * (se - ne) if v < u else sw + u * (se - sw) + (1 - v) * (nw - sw)
        return h / UNITS_PER_METRE


def mission_ground(cells, lat0):
    """The ground of the campaign mission at a place: cells as (lat, lon, x, y), as BattleMission.Campaign centres it."""
    n = len(cells)
    x, y = sum(c[2] for c in cells) / n, sum(c[3] for c in cells) / n
    far = max(max(abs(c[2] - x), abs(c[3] - y)) for c in cells)
    kx, ky = P.km_per_degree(lat0)
    lat, lon = round(cells[0][0] + (y - cells[0][3]) / ky, 4), round(cells[0][1] + (x - cells[0][2]) / kx, 4)
    projection, extent = projection_for(lat, lon, min(MAX_HALF_EDGE_NM, far / 1.852 + MARGIN_NM))
    return Ground(projection, extent, lat, lon)


# A shore site's ground is dry if it stands DRY_M above the sea at its middle and DRY_KM away on four sides: design choices.
DRY_M, DRY_KM = 2, 0.3


def wet_squares(mask, cells, lat0, south, west):
    """The squares of the sides' land with sea beside them whose middles are not dry, as row * columns + column."""
    ground = mission_ground(cells, lat0)
    kx, ky = P.km_per_degree(lat0)
    rows, cols = len(mask), len(mask[0])
    sea = lambda r, c: 0 <= r < rows and 0 <= c < cols and mask[r][c] in ".abx"
    out = []
    for r in range(rows):
        for c in range(cols):
            if mask[r][c] not in "AB" or not any(sea(r + a, c + b) for a in (-1, 0, 1) for b in (-1, 0, 1)):
                continue
            lat, lon = south + (r + 0.5) * P.MASK_KM / ky, west + (c + 0.5) * P.MASK_KM / kx
            if any(ground.at(lat + a * DRY_KM / ky, lon + b * DRY_KM / kx) < DRY_M for a, b in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))):
                out.append(r * cols + c)
    return out
