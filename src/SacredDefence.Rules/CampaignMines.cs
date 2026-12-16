using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Mines. What limits them is what limited them in real wars:
/// <list type="bullet">
/// <item>Fields: either side marks a minefield as a shape on the map, in km, and gives minelayers to it. A field made
/// from areas, as the computer and the console make them, is a square across the area.</item>
/// <item>Laying: ships carry their real mine loads from their home port to the field, one trip at a time, once the war
/// starts.</item>
/// <item>Depth: moored mines need their cable to reach the bottom, so deep areas cannot be mined.</item>
/// <item>Lanes: the enemy sweeps a lane through a field and keeps to it. The lane holds the same share of the field's
/// mines as its share of the field's width, so a bigger field costs more sweeping time rather than making every passage
/// certain death.</item>
/// <item>Mines do not choose: merchant ships on a lane that crosses a field hit its mines. Once a field is known, from a
/// hit, from sweeping or because its side declared it, most owners keep their ships away, as all 27 merchant ships at
/// Haiphong stayed in port after 36 mines were laid in 1972. Suppliers blame the side for each merchant ship its mines
/// hit, and every day for the trade its declared fields keep away.</item>
/// </list>
/// The chance a ship hits a mine comes from geometry. A ship crossing a lane of width w meets each mine in it, and hits it if
/// the mine lies within the ship's beam d. With n mines in the lane, the chance of crossing safely is exp(-n d / w).
/// Merchant ships do not keep to the lane, so they meet the field's mines across its whole extent across their track. A
/// field 25 km long and 1 km wide is 25 times as deadly to a ship that sails along it as to one that sails across it.
/// </summary>
public partial class Campaign
{
    /// <summary>Each side's surface ships inside each enemy minefield at the last check, so a hit is rolled once on entry,
    /// and where each ship was then. Not saved: a save replays the campaign, which rebuilds it.</summary>
    readonly Dictionary<Unit, (double x, double y, HashSet<PatrolZone> inside)> mineWatch = new();

    /// <summary>Mine hits in the tactical view this step: the game's own mine is set off at each ship, so the game does
    /// the damage, which comes back with the ship's state.</summary>
    public List<(Unit ship, PatrolZone field)> TacticalMineHits = new List<(Unit, PatrolZone)>();

    /// <summary>An area the attacker's staff imagines the player could mine before the war ends, with the lane mines it
    /// imagines there.</summary>
    int imaginedArea = -1;
    double imaginedLaneMines;

    public bool CanMine(int area) => Theatre.Areas[area].DepthM <= Tuning.MooredMineMaxDepthM && !Theatre.IsPort(area);

    /// <summary>A side's minefields.</summary>
    public static IEnumerable<PatrolZone> FieldsOf(Side side) => side.PatrolZones.Where(z => z.Type == ZoneType.Minefield);

    /// <summary>Every minefield, with the side that laid it.</summary>
    public IEnumerable<(Side side, PatrolZone field)> Minefields =>
        new[] { Player, Neighbour }.SelectMany(s => FieldsOf(s).Select(f => (s, f)));

    /// <summary>The middle of a field.</summary>
    public static (double x, double y) Centre(PatrolZone f) =>
        f.Corners.Count == 0 ? (0, 0) : (f.Corners.Average(p => p.x), f.Corners.Average(p => p.y));

    /// <summary>A field's width across, in km: the side of a square of the same area.</summary>
    public static double WidthKm(PatrolZone f)
    {
        double a = 0;
        for (int i = 0, j = f.Corners.Count - 1; i < f.Corners.Count; j = i++)
            a += f.Corners[j].x * f.Corners[i].y - f.Corners[i].x * f.Corners[j].y;
        return Math.Sqrt(Math.Max(0.01, Math.Abs(a) / 2));
    }

    /// <summary>Whether a point is inside a field.</summary>
    public static bool Inside(PatrolZone f, double x, double y)
    {
        bool inside = false;
        var c = f.Corners;
        for (int i = 0, j = c.Count - 1; i < c.Count; j = i++)
            if ((c[i].y > y) != (c[j].y > y) && x < (c[j].x - c[i].x) * (y - c[i].y) / (c[j].y - c[i].y) + c[i].x)
                inside = !inside;
        return inside;
    }

    /// <summary>
    /// A field's extent, in km, across a track in a direction. A ship on a random line in that direction meets, on average,
    /// the field's mines times its beam over this extent: the mines are spread over the area, and the average length of
    /// track inside is the area over this extent. With no direction, the side of a square of the same area.
    /// </summary>
    public static double AcrossKm(PatrolZone f, double dx, double dy)
    {
        double len = Math.Sqrt(dx * dx + dy * dy);
        if (len <= 0 || f.Corners.Count < 3) return WidthKm(f);
        double nx = -dy / len, ny = dx / len;
        var across = f.Corners.Select(p => p.x * nx + p.y * ny).ToList();
        return Math.Max(0.1, across.Max() - across.Min());
    }

    /// <summary>The share of a field's width that a swept lane takes, so the share of its mines that lie in the lane. The
    /// enemy's lane runs from its home port towards the field's middle.</summary>
    double LaneShare(Side owner, PatrolZone f)
    {
        var (px, py) = Theatre.Middle(HomePort(Enemy(owner)));
        var (cx, cy) = Centre(f);
        return Math.Min(1, Tuning.SweptLaneWidthKm / AcrossKm(f, cx - px, cy - py));
    }

    /// <summary>The chance a ship of this beam, crossing a field by the lane, hits a mine.</summary>
    public static double FieldHitChance(PatrolZone f, double beamM) =>
        1 - Math.Exp(-f.LaneMines * beamM / 1000 / Tuning.SweptLaneWidthKm);

    /// <summary>The chance a ship of this beam entering an area hits one of a side's mines there.</summary>
    public double MineHitChance(Side owner, int area, double beamM, bool knownOnly = false)
    {
        double lane = FieldsOf(owner).Where(f => f.Sectors.Contains(area) && (f.Known || !knownOnly)).Sum(f => f.LaneMines)
                      + (owner == Player && area == imaginedArea ? imaginedLaneMines : 0);
        return 1 - Math.Exp(-lane * beamM / 1000 / Tuning.SweptLaneWidthKm);
    }

    /// <summary>The average beam of a side's ships, for judging mines against its fleet as a whole.</summary>
    static double FleetBeamM(Side side)
    {
        var beams = side.Afloat.Where(u => u.Item.IsSurface && u.Item.BeamM > 0).Select(u => u.Item.BeamM).ToList();
        return beams.Count == 0 ? 10 : beams.Average();
    }

    /// <summary>A side's minefields' areas.</summary>
    public List<int> MineSectors(Side side) => FieldsOf(side).SelectMany(z => z.Sectors).Where(CanMine).Distinct().ToList();

    /// <summary>
    /// Marks a minefield for a side, as a shape of corners in km. Every area it touches must be shallow enough for moored
    /// mines. A field made from areas, as the computer and the console make them, keeps those areas, which have been
    /// checked already. Returns why not, or null, with its number.
    /// </summary>
    public string NewMinefield(Side side, List<(double x, double y)> corners, string name, out int id, List<int> areas = null)
    {
        id = 0;
        if (corners.Count < 3) return "A minefield needs at least three corners.";
        var f = new PatrolZone { Type = ZoneType.Minefield, Corners = corners.ToList() };
        var (cx, cy) = Centre(f);
        var touched = areas ?? corners.Append((x: cx, y: cy)).Select(p => Theatre.AreaAt(p.x, p.y))
            .Concat(Enumerable.Range(0, Theatre.Areas.Count).Where(a => Inside(f, Theatre.Areas[a].X, Theatre.Areas[a].Y)))
            .Distinct().ToList();
        if (touched.Any(a => a < 0 || !Theatre.IsSea(a))) return "A minefield must lie at sea.";
        if (touched.Any(a => !CanMine(a))) return "Part of that field is too deep for moored mines, or in a port.";
        f.Id = side.NextPatrolZone++;
        f.Sectors = touched;
        f.Name = string.IsNullOrWhiteSpace(name) ? $"Minefield {f.Id}" : name;
        side.PatrolZones.Add(f);
        id = f.Id;
        return null;
    }

    /// <summary>The corners of a square field across an area: as wide as the area, or a cell, whichever is less.</summary>
    List<(double x, double y)> SquareIn(int area)
    {
        var a = Theatre.Areas[area];
        double half = Math.Min(a.WidthKm > 0 ? a.WidthKm : 10, Theatre.Place?.CellKm ?? 20) / 2;
        return new List<(double, double)> { (a.X - half, a.Y - half), (a.X + half, a.Y - half), (a.X + half, a.Y + half), (a.X - half, a.Y + half) };
    }

    /// <summary>A minelayer's field, if it is assigned to one.</summary>
    PatrolZone FieldOf(Unit u)
    {
        var z = ZoneById(u.PatrolZone, SideOf(u));
        return z == null || z.Type != ZoneType.Minefield ? null : z;
    }

    /// <summary>
    /// The ships a computer's side sends to lay its mines: only as many as lay all it has in Tuning.MineLayingTrips trips,
    /// and none without mines. Those with mines aboard come first, then minesweepers, then boats, then larger warships,
    /// and submarines last, so the ships worth most on patrol stay there.
    /// </summary>
    internal List<Unit> MinelayersFor(Side side)
    {
        var able = side.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft);
        if (!Scenario.SpareMinelayers) return able.ToList();
        static int Rank(Unit u) => u.MinesAboard > 0 ? 0 : u.Item.Kind switch { "sweeper" => 1, "boat" => 2, "frigate" => 3, "destroyer" => 4, "cruiser" => 5, _ => 6 };
        double left = side.MinesInStock + side.Afloat.Sum(u => u.MinesAboard);
        var chosen = new List<Unit>();
        foreach (var u in able.Where(u => CanSail(u) && u.Crew != Crew.Reserve).OrderBy(Rank).ThenByDescending(u => u.Item.MineLoad).ThenBy(u => u.Id))
        {
            if (left <= 0) break;
            chosen.Add(u);
            left -= u.Item.MineLoad * Tuning.MineLayingTrips;
        }
        return chosen;
    }

    /// <summary>
    /// Minelayers assigned to a minefield shuttle while mines are in store: they embark mines at their home port, sail to
    /// the field's middle, lay them, and come back for more. When the store is empty they return to their stations, and a
    /// computer defender's go back to its other forces.
    /// </summary>
    void MinelayingOrders()
    {
        var done = new List<Unit>();
        foreach (var side in new[] { Player, Neighbour })
            foreach (var u in side.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft && !u.Refuelling))
            {
                var field = FieldOf(u);
                if (field == null)
                {
                    u.MineTarget = -1;
                    continue;
                }
                int port = HomePort(side);
                if (u.MinesAboard == 0 && side.MinesInStock == 0)
                {
                    if (u.MineTarget >= 0) { u.Destination = u.Station; (u.GoX, u.GoY) = (double.NaN, double.NaN); }
                    u.MineTarget = -1;
                    if (side == Player && ComputerDefends && Scenario.SpareMinelayers) done.Add(u);
                    continue;
                }
                if (u.MinesAboard == 0)
                {
                    if (u.Zone == port)
                    {
                        u.MinesAboard = Math.Min(side.MinesInStock, u.Item.MineLoad);
                        side.MinesInStock -= u.MinesAboard;
                    }
                    else
                    {
                        u.MineTarget = field.Id;
                        u.Destination = port;
                        (u.GoX, u.GoY) = (double.NaN, double.NaN);
                        continue;
                    }
                }
                u.MineTarget = field.Id;
                var (cx, cy) = Centre(field);
                u.Destination = Theatre.AreaAt(cx, cy);
                (u.GoX, u.GoY) = (cx, cy);
            }
        if (done.Count > 0) defender.DoneLaying(this, done);
    }

    /// <summary>Ships inside their field, or at its middle, with mines aboard lay them.</summary>
    void LayMines()
    {
        foreach (var side in new[] { Player, Neighbour })
            foreach (var g in side.Afloat.Where(u => u.MinesAboard > 0 && FieldOf(u) is PatrolZone f && f.Id == u.MineTarget
                                                     && (Inside(f, u.X, u.Y) || Near(u, Centre(f))))
                         .GroupBy(FieldOf).ToList())
            {
                var f = g.Key;
                int laid = g.Sum(u => u.MinesAboard);
                foreach (var u in g) u.MinesAboard = 0;
                f.Mines += laid;
                f.LaneMines += laid * LaneShare(side, f);
                if (side == Human)
                    Say($"{g.Count()} of your ships lay {laid} mines in {f.Name}. {f.Mines:0} are there now.", LogKind.War, g.First().Zone);
            }
    }

    static bool Near(Unit u, (double x, double y) p) => Math.Abs(u.X - p.x) + Math.Abs(u.Y - p.y) < 1;

    /// <summary>
    /// Each surface ship that has entered an enemy minefield since the last check may hit a mine in its lane. Sweepers do
    /// not: they cut mines loose ahead of them. The path from where it was is checked every half km, so a ship that
    /// crosses a field between checks meets it too.
    /// </summary>
    void MineChecks(Side side)
    {
        var fields = FieldsOf(Enemy(side)).Where(f => f.Corners.Count >= 3 && f.Mines > 0).ToList();
        foreach (var u in side.Afloat.Where(u => u.Item.IsSurface && !u.Sunk))
        {
            if (!mineWatch.TryGetValue(u, out var was)) was = (u.X, u.Y, new HashSet<PatrolZone>());
            var now = new HashSet<PatrolZone>();
            foreach (var f in fields)
            {
                double km = Math.Sqrt((u.X - was.x) * (u.X - was.x) + (u.Y - was.y) * (u.Y - was.y));
                int samples = Math.Max(1, (int)Math.Ceiling(km / 0.5));
                bool met = false;
                for (int i = 1; i <= samples && !met; i++)
                    met = Inside(f, was.x + (u.X - was.x) * i / samples, was.y + (u.Y - was.y) * i / samples);
                if (Inside(f, u.X, u.Y)) now.Add(f);
                if (met && !was.inside.Contains(f) && !u.Item.IsSweeper) MineCheck(side, u, f);
            }
            mineWatch[u] = (u.X, u.Y, now);
        }
    }

    void MineCheck(Side side, Unit u, PatrolZone f)
    {
        if (rng.NextDouble() >= FieldHitChance(f, u.Item.BeamM)) return;
        HitMine(side, u, f);
    }

    void HitMine(Side side, Unit u, PatrolZone f)
    {
        f.Mines = Math.Max(0, f.Mines - 1);
        f.LaneMines = Math.Max(0, f.LaneMines - 1);
        f.Known = true;
        // In the tactical view, the game's own mine goes off at the ship, and the game does the damage.
        if (played != null && played.Contains(u) && !jumping)
        {
            TacticalMineHits.Add((u, f));
            Say(side == Human ? $"{u.Name} hits a mine in {Theatre.InText(u.Zone)}." : $"An enemy ship hits a mine in {f.Name}.", LogKind.War, u.Zone);
            return;
        }
        MineDamage(side, u);
        Say(u.Sunk ? $"{u.Name} hits a mine in {Theatre.InText(u.Zone)} and sinks." : $"{u.Name} hits a mine in {Theatre.InText(u.Zone)}.", LogKind.War, u.Zone);
    }

    /// <summary>A mine's damage to a ship: Tuning.MineWarhead. The rules decide mine hits, as the game's mines are only
    /// half built. Damage that reaches the ship's hit points sinks it.</summary>
    static void MineDamage(Side side, Unit u)
    {
        if (u.Sunk) return;
        u.Damage += Tuning.MineWarhead / Tuning.WarheadPerHitPoint;
        if (u.Damage < u.HitPoints) return;
        u.Sunk = true;
        side.ValueLost += u.BookValue;
    }

    /// <summary>Whether a sweeper is a modern sonar minehunter (higher daily sweep rate, lower magnetic/influence risk).</summary>
    static bool IsMinehunter(Item i)
    {
        string k = (i.Key + " " + i.Name).ToLowerInvariant();
        return k.Contains("hunt") || k.Contains("tripartite") || k.Contains("sonya")
            || k.Contains("avenger") || k.Contains("lerici") || k.Contains("alkmaar") || i.SonarActiveKm >= 2;
    }

    /// <summary>Sweepers clear the lane through the enemy fields they are in, a share of a day's work each step.
    /// Minehunters clear ~7 mines/day vs ~4.5/day for older mechanical/influence sweepers, and face a low daily
    /// operational attrition rate (3% of FieldHitChance/day for GRP/wooden hunters, 8% for steel sweepers).</summary>
    void Sweep(double share)
    {
        if (Rough) return;
        foreach (var (owner, f) in Minefields.ToList())
        {
            var sweeperSide = Enemy(owner);
            var active = sweeperSide.Afloat.Where(s => s.Item.IsSweeper && !s.Sunk && (Inside(f, s.X, s.Y) || f.Sectors.Contains(s.Zone))).ToList();
            if (active.Count == 0 || f.LaneMines <= 0) continue;
            f.Known = true;
            double danger = f.Sectors.Count == 0 ? 0 : f.Sectors.Max(a => Threat(owner, sweeperSide, a));
            double suppress = Math.Exp(-danger / Tuning.ControlThreat);
            double dailyCapacity = 0;
            foreach (var s in active)
            {
                bool hunter = IsMinehunter(s.Item);
                dailyCapacity += (hunter ? 7.0 : Tuning.SweptPerDay) * s.Readiness;
                // Daily operational attrition (direct HitMine call — no double-roll!).
                double risk = FieldHitChance(f, s.Item.BeamM) * (hunter ? 0.03 : 0.08) * share;
                if (risk > 0 && rng.NextDouble() < risk) HitMine(sweeperSide, s, f);
            }
            double cleared = Math.Min(f.LaneMines, dailyCapacity * share * suppress);
            f.LaneMines -= cleared;
            f.Mines = Math.Max(0, f.Mines - cleared);
        }
    }

    /// <summary>Whether a side knows of an enemy field in an area so thick that a ship of its fleet is more likely to hit a
    /// mine there than it will accept.</summary>
    bool TooThick(Side side, int area) =>
        FieldsOf(Enemy(side)).Any(f => f.Known && f.Mines > 0 && f.Sectors.Contains(area))
        && MineHitChance(Enemy(side), area, FleetBeamM(side)) > Tuning.AcceptableMineRisk;

    /// <summary>
    /// Where the player's known mines lie ahead of the attacker's fleet, the fleet stops an area short. Its sweepers, if it
    /// has any, clear the lane until the chance of a hit is one it will accept. With none, it waits.
    /// </summary>
    int SweepFirst(int target) => TooThick(Neighbour, target) ? Theatre.Towards(target, Theatre.AttackerPort) : target;

    /// <summary>Where a side's ship bound from one area to another stops: the area before the first known enemy field on
    /// the way that is too thick, or its goal if there is none.</summary>
    int ShortOfMines(Side side, int from, int to)
    {
        var route = Theatre.Route(from, to);
        int i = route.FindIndex(a => TooThick(side, a));
        return i < 0 ? to : i == 0 ? from : route[i - 1];
    }

    /// <summary>Each lane's points in km, worked out once.</summary>
    readonly Dictionary<Lane, (double x, double y)[]> laneKm = new();

    /// <summary>
    /// The merchant traffic that crosses a field: sailings a day on the lanes that pass through it, and the direction of the
    /// busiest one where it enters. A place with no sourced lanes sends Tuning.MerchantSailingsPerDay through any field in
    /// an area its trade uses, from no known direction.
    /// </summary>
    (double perDay, double dx, double dy) MerchantTraffic(PatrolZone f)
    {
        if (f.Corners.Count < 3) return (0, 0, 0);
        if (Lanes.Length == 0)
            return f.Sectors.Any(a => Theatre.Areas[a].Trade) ? (Tuning.MerchantSailingsPerDay, 0, 0) : (0, 0, 0);
        double perDay = 0, busiest = 0, dx = 0, dy = 0;
        foreach (var lane in Lanes)
        {
            if (!laneKm.TryGetValue(lane, out var pts))
                laneKm[lane] = pts = lane.Points.Select(p => Theatre.KmOf(p.lat, p.lon)).ToArray();
            for (int i = 1; i < pts.Length; i++)
            {
                double ex = pts[i].x - pts[i - 1].x, ey = pts[i].y - pts[i - 1].y;
                double len = Math.Sqrt(ex * ex + ey * ey);
                // 5 nm shipping corridor (+/- 2.5 nm = 4.63 km perpendicular to lane centerline).
                double nx = len > 1e-6 ? -ey / len * 4.63 : 0, ny = len > 1e-6 ? ex / len * 4.63 : 0;
                int samples = Math.Max(1, (int)Math.Ceiling(len / 0.5));
                bool hit = false;
                for (int k = 0; k <= samples && !hit; k++)
                {
                    double px = pts[i - 1].x + ex * k / samples, py = pts[i - 1].y + ey * k / samples;
                    hit = Inside(f, px, py) || Inside(f, px + nx, py + ny) || Inside(f, px - nx, py - ny);
                }
                if (!hit) continue;
                perDay += lane.PerDay;
                if (lane.PerDay > busiest) (busiest, dx, dy) = (lane.PerDay, ex, ey);
                break;
            }
        }
        return (perDay, dx, dy);
    }

    /// <summary>The chance a merchant ship crossing a field on its lane hits a mine. Merchant ships cross the whole field,
    /// not a swept lane.</summary>
    double MerchantHitChance(PatrolZone f, double dx, double dy) =>
        1 - Math.Exp(-f.Mines * Tuning.MerchantBeamM / 1000 / AcrossKm(f, dx, dy));

    /// <summary>The share of owners who keep their ships away from a known risk of a hit on each crossing. It rises
    /// steeply: a 2% risk keeps away about two thirds, and a 5% risk more than nine in ten.</summary>
    static double Shunned(double risk) => 1 - Math.Exp(-risk / Tuning.MineRiskShunned);

    /// <summary>The share of merchant sailings a side's known fields keep away, or its declared fields only. A secret field
    /// keeps none away: owners do not know of it until a ship is hit.</summary>
    double TradeLostTo(Side owner, bool declaredOnly = false)
    {
        double sail = 1;
        foreach (var f in FieldsOf(owner).Where(f => f.Mines > 0 && (declaredOnly ? f.Declared : f.Known)))
        {
            var (perDay, dx, dy) = MerchantTraffic(f);
            if (perDay > 0) sail *= 1 - Shunned(MerchantHitChance(f, dx, dy));
        }
        return 1 - sail;
    }

    /// <summary>The share of merchant sailings both sides' known fields keep away.</summary>
    double OwnTradeLost => 1 - (1 - TradeLostTo(Player)) * (1 - TradeLostTo(Neighbour));

    /// <summary>
    /// A day of merchant ships on mined lanes. Those that still sail cross each field on their lane, and some hit mines.
    /// A hit makes the field known, so most owners then stay away, and suppliers blame the side that laid it. A side is also
    /// blamed each day for the trade its declared fields keep away, as for closing the lanes.
    /// </summary>
    void NeutralShipping()
    {
        double sailing = SailingShare;
        foreach (var side in new[] { Player, Neighbour })
        {
            int hits = 0;
            foreach (var f in FieldsOf(side).Where(f => f.Mines >= 1).ToList())
            {
                var (perDay, dx, dy) = MerchantTraffic(f);
                double crossings = perDay * sailing;
                int n = (int)crossings + (rng.NextDouble() < crossings % 1 ? 1 : 0);
                double p = MerchantHitChance(f, dx, dy);
                int here = 0;
                for (int i = 0; i < n; i++)
                    if (rng.NextDouble() < p) here++;
                here = Math.Min(here, (int)f.Mines);
                if (here == 0) continue;
                f.LaneMines *= (f.Mines - here) / f.Mines;
                f.Mines -= here;
                f.Known = true;
                hits += here;
                var area = f.Sectors.FirstOrDefault();
                Say(side == Human ? $"{Plural(here, "merchant ship")} hit mines in {f.Name}." : $"{Plural(here, "merchant ship")} hit mines in {Theatre.InText(area)}.",
                    LogKind.War, area);
            }
            MerchantHit(side, Trade.Through, hits);
            double declared = TradeLostTo(side, declaredOnly: true);
            if (declared > 0) Blame(side, declared * Tuning.MiningIllwillPerDay);
        }
    }

    /// <summary>
    /// Declares a side's minefield to the world, as the United States announced its mining of Haiphong in 1972. The field is
    /// known at once: most merchant ships stay away, and the enemy's fleet knows where it lies. Suppliers blame the side each
    /// day for the trade it keeps away. Returns why not, or null.
    /// </summary>
    public string DeclareMinefield(Side side, int id)
    {
        var f = FieldsOf(side).FirstOrDefault(f => f.Id == id);
        if (f == null) return "No such minefield.";
        if (f.Declared) return $"{f.Name} is already declared.";
        f.Declared = f.Known = true;
        Say(side == Human ? $"You declare {f.Name}. Merchant ships are warned away." : $"The enemy declares a minefield in {Theatre.InText(f.Sectors.FirstOrDefault())}.",
            LogKind.War, f.Sectors.FirstOrDefault());
        return null;
    }

    /// <summary>The mines the player could lay in an area within a number of days, from its store and its minelayers' trips.</summary>
    double MinesLayable(int area, double days)
    {
        var fields = FieldsOf(Player).Where(f => f.Sectors.Contains(area)).Select(f => f.Id).ToList();
        if (fields.Count == 0) return 0;
        int trip = Math.Max(1, 2 * SailDays(Theatre.DefenderPort, area));
        double capacity = Player.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft && FieldOf(u) is PatrolZone f && fields.Contains(f.Id))
            .Sum(u => u.Item.MineLoad) * Math.Ceiling(days / trip);
        return Math.Min(Player.MinesInStock, capacity);
    }

    /// <summary>
    /// A computer attacker with minelayers and mines in store marks a field across the area its plan needs, and sends its
    /// minelayers there once the war starts, as Iran mined the Gulf's tanker routes in 1987.
    /// </summary>
    void ComputerLaysMines()
    {
        if (PlayAttacker || Neighbour.MinesInStock <= 0 || FieldsOf(Neighbour).Any()) return;
        var layers = MinelayersFor(Neighbour);
        if (layers.Count == 0) return;
        int area = Theatre.Route(PlanArea, Theatre.DefenderPort).Where(CanMine).DefaultIfEmpty(-1).First();
        if (area < 0 || NewMinefield(Neighbour, SquareIn(area), null, out int id, new List<int> { area }) != null) return;
        foreach (var u in layers) Assign(u, id);
        // A blockade wants merchant ships to stay away, so the field is declared.
        if (WarPlan == Plan.Blockade) DeclareMinefield(Neighbour, id);
    }
}
