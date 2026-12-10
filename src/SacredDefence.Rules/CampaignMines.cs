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
/// <item>Mines do not choose: a field on a trade lane keeps merchant ships away, and the side that laid it is blamed.</item>
/// </list>
/// The chance a ship hits a mine comes from geometry. A ship crossing a lane of width w meets each mine in it, and hits it if
/// the mine lies within the ship's beam d. With n mines in the lane, the chance of crossing safely is exp(-n d / w).
/// Merchant ships do not keep to the lane, so they meet all the field's mines across its whole width.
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

    /// <summary>The share of a field's width that a swept lane takes, so the share of its mines that lie in the lane.</summary>
    static double LaneShare(PatrolZone f) => Math.Min(1, Tuning.SweptLaneWidthKm / WidthKm(f));

    /// <summary>The chance a ship of this beam, crossing a field by the lane, hits a mine.</summary>
    public static double FieldHitChance(PatrolZone f, double beamM) =>
        1 - Math.Exp(-f.LaneMines * beamM / 1000 / Tuning.SweptLaneWidthKm);

    /// <summary>The chance a ship of this beam entering an area hits one of a side's mines there.</summary>
    public double MineHitChance(Side owner, int area, double beamM)
    {
        double lane = FieldsOf(owner).Where(f => f.Sectors.Contains(area)).Sum(f => f.LaneMines)
                      + (owner == Player && area == imaginedArea ? imaginedLaneMines : 0);
        return 1 - Math.Exp(-lane * beamM / 1000 / Tuning.SweptLaneWidthKm);
    }

    /// <summary>The average beam of a side's ships, for judging mines against its fleet as a whole.</summary>
    static double FleetBeamM(Side side)
    {
        var beams = side.Afloat.Where(u => u.Item.IsSurface && u.Item.BeamM > 0).Select(u => u.Item.BeamM).ToList();
        return beams.Count == 0 ? 10 : beams.Average();
    }

    /// <summary>The player's minefields' areas.</summary>
    public List<int> MineSectors => FieldsOf(Player).SelectMany(z => z.Sectors).Where(CanMine).Distinct().ToList();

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
    /// Minelayers assigned to a minefield shuttle while mines are in store: they embark mines at their home port, sail to
    /// the field's middle, lay them, and come back for more. When the store is empty they return to their stations.
    /// </summary>
    void MinelayingOrders()
    {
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
                f.LaneMines += laid * LaneShare(f);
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
        f.Mines = Math.Max(0, f.Mines - 1);
        f.LaneMines = Math.Max(0, f.LaneMines - 1);
        f.Known = true;
        // In the tactical view, the game's own mine goes off at the ship, and the game does the damage.
        if (played != null && played.Contains(u) && !jumping)
        {
            TacticalMineHits.Add((u, f));
            Say(side == Human ? $"{u.Name} hits a mine in {Theatre.InText(u.Zone)}." : $"An enemy ship hits a mine in {f.Name}.", LogKind.Battle, u.Zone);
            return;
        }
        var report = new BattleReport { Zone = u.Zone, A = Player, B = Neighbour };
        Battle.Hit(u, Tuning.MineWarhead, report);
        Say(u.Sunk ? $"{u.Name} hits a mine in {Theatre.InText(u.Zone)} and sinks." : $"{u.Name} hits a mine in {Theatre.InText(u.Zone)}.", LogKind.Battle, u.Zone);
    }

    /// <summary>Sweepers clear the lane through the enemy fields they are in, a share of a day's work each step. A field
    /// being swept is known to the sweeping side.</summary>
    void Sweep(double share)
    {
        foreach (var (owner, f) in Minefields.ToList())
        {
            int sweepers = Enemy(owner).Afloat.Count(s => s.Item.IsSweeper && (Inside(f, s.X, s.Y) || f.Sectors.Contains(s.Zone)));
            if (sweepers == 0 || f.LaneMines <= 0) continue;
            f.Known = true;
            double cleared = Math.Min(f.LaneMines, sweepers * Tuning.SweptPerDay * share);
            f.LaneMines -= cleared;
            f.Mines = Math.Max(0, f.Mines - cleared);
        }
    }

    /// <summary>
    /// Where the player's known mines lie ahead of the attacker's fleet, the fleet waits while its sweepers clear the lane,
    /// until the chance of a hit is one it will accept.
    /// </summary>
    int SweepFirst(int target)
    {
        bool known = FieldsOf(Player).Any(f => f.Known && f.Sectors.Contains(target));
        if (!known || MineHitChance(Player, target, FleetBeamM(Neighbour)) <= Tuning.AcceptableMineRisk) return target;
        if (!Neighbour.Afloat.Any(u => u.Item.IsSweeper)) return target;
        return Theatre.Towards(target, Theatre.AttackerPort);
    }

    /// <summary>The share of merchant ships a side's fields on the trade lanes would sink. Merchant ships cross a whole
    /// field, not a swept lane.</summary>
    double TradeLostTo(Side owner) => FieldsOf(owner).Where(f => f.Sectors.Any(a => Theatre.Areas[a].Trade))
        .Select(f => 1 - Math.Exp(-f.Mines * Tuning.MerchantBeamM / 1000 / WidthKm(f))).DefaultIfEmpty(0).Max();

    /// <summary>
    /// Mines on the trade lanes: the share of merchant ships that would be lost there. Insurers and owners keep that share
    /// of the trade away.
    /// </summary>
    double OwnTradeLost => Math.Max(TradeLostTo(Player), TradeLostTo(Neighbour));

    /// <summary>Mined trade lanes sink neutral ships too, and keep others away (SailingShare), so suppliers turn against the
    /// side that laid them.</summary>
    void NeutralShipping()
    {
        foreach (var side in new[] { Player, Neighbour })
        {
            double lost = TradeLostTo(side);
            if (lost > 0) Blame(side, lost * Tuning.MiningIllwillPerDay);
        }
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
        var layers = Neighbour.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft).ToList();
        if (layers.Count == 0) return;
        int area = Theatre.Route(PlanArea, Theatre.DefenderPort).Where(CanMine).DefaultIfEmpty(-1).First();
        if (area < 0 || NewMinefield(Neighbour, SquareIn(area), null, out int id, new List<int> { area }) != null) return;
        foreach (var u in layers) Assign(u, id);
    }
}
