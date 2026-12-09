using System;
using System.Collections.Generic;

namespace SacredDefence;

/// <summary>
/// Routes at sea on a real place, round its land. The land is Sea Power's own, from the place's mask: squares a couple of
/// km across marked sea or land. A route is the shortest path over the sea squares, moving to any of the eight around,
/// then straightened wherever a straight line stays at sea. A start or end on land, such as a port, is joined to the
/// nearest sea square by a straight line.
/// </summary>
public sealed class Navigation
{
    readonly double step;
    readonly int cols, rows;
    readonly bool[] sea;
    readonly bool[] enemy;
    readonly bool[] defender;

    public Navigation(PlaceCells place)
    {
        step = place.MaskKm;
        rows = place.Mask.Length;
        cols = place.Mask[0].Length;
        sea = new bool[rows * cols];
        enemy = new bool[rows * cols];
        defender = new bool[rows * cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                sea[r * cols + c] = place.Mask[r][c] == '.' || place.Mask[r][c] == 'e';
                enemy[r * cols + c] = place.Mask[r][c] == 'e';
                defender[r * cols + c] = place.Mask[r][c] == 'd';
            }
    }

    bool Land(int c, int r) => Inside(c, r) && !sea[r * cols + c];

    int Col(double x) => (int)Math.Floor(x / step);
    int Row(double y) => (int)Math.Floor(y / step);
    bool Inside(int c, int r) => c >= 0 && r >= 0 && c < cols && r < rows;

    /// <summary>True if the point, in km on the place's map, is at sea. Points off the mask count as sea.</summary>
    public bool IsSea(double x, double y)
    {
        int c = Col(x), r = Row(y);
        return !Inside(c, r) || sea[r * cols + c];
    }

    double[] fromDefender;

    /// <summary>
    /// The km from a point to the defender's nearest land, its islands included: for coast watchers. Measured eight ways
    /// across the squares, which can run up to about 8% over the straight line. Infinity if the map has no land of the
    /// defender's.
    /// </summary>
    public double KmFromDefenderLand(double x, double y)
    {
        if (fromDefender == null)
        {
            var starts = new List<int>();
            for (int i = 0; i < defender.Length; i++) if (defender[i]) starts.Add(i);
            fromDefender = Field(starts, everywhere: true);
        }
        int c = Math.Clamp(Col(x), 0, cols - 1), r = Math.Clamp(Row(y), 0, rows - 1);
        return fromDefender[r * cols + c] * step;
    }

    /// <summary>True if the point is in the attacker's territorial sea: within 12 nm of its coast or islands.</summary>
    public bool EnemyWaters(double x, double y)
    {
        int c = Col(x), r = Row(y);
        return Inside(c, r) && enemy[r * cols + c];
    }

    /// <summary>True if a straight line between two points crosses only sea squares, apart from the squares at its two
    /// ends, where a port may stand on land. Every square the line passes through is checked.</summary>
    public bool Clear(double ax, double ay, double bx, double by)
    {
        int c = Col(ax), r = Row(ay), endC = Col(bx), endR = Row(by);
        double dx = bx - ax, dy = by - ay;
        int stepC = Math.Sign(dx), stepR = Math.Sign(dy);
        // How far along the line, from 0 to 1, the next column and row edges are, and the distance between edges.
        double nextC = dx == 0 ? double.MaxValue : ((stepC > 0 ? c + 1 : c) * step - ax) / dx;
        double nextR = dy == 0 ? double.MaxValue : ((stepR > 0 ? r + 1 : r) * step - ay) / dy;
        double eachC = dx == 0 ? double.MaxValue : step / Math.Abs(dx);
        double eachR = dy == 0 ? double.MaxValue : step / Math.Abs(dy);
        // The line crosses one square for each column and row edge, so this many steps always reach the end.
        for (int squares = Math.Abs(endC - c) + Math.Abs(endR - r); squares > 0; squares--)
        {
            if (Math.Abs(nextC - nextR) < 1e-12 && stepC != 0 && stepR != 0)
            {
                // Through a corner: the two squares that meet there count as crossed.
                if (Land(c + stepC, r) || Land(c, r + stepR)) return false;
                c += stepC; r += stepR; nextC += eachC; nextR += eachR;
                squares--;
            }
            else if (nextC < nextR) { c += stepC; nextC += eachC; }
            else { r += stepR; nextR += eachR; }
            if (c == endC && r == endR) return true;
            if (Inside(c, r) && !sea[r * cols + c]) return false;
        }
        return true;
    }

    /// <summary>The sea square nearest a point, by a widening search; the point's own square if it is at sea.</summary>
    int NearestSea(double x, double y)
    {
        int c0 = Math.Clamp(Col(x), 0, cols - 1), r0 = Math.Clamp(Row(y), 0, rows - 1);
        if (sea[r0 * cols + c0]) return r0 * cols + c0;
        for (int ring = 1; ring < Math.Max(cols, rows); ring++)
        {
            int best = -1;
            double bestD = double.MaxValue;
            for (int r = r0 - ring; r <= r0 + ring; r++)
                for (int c = c0 - ring; c <= c0 + ring; c++)
                {
                    if (Math.Max(Math.Abs(r - r0), Math.Abs(c - c0)) != ring || !Inside(c, r) || !sea[r * cols + c]) continue;
                    double d = (c - c0) * (c - c0) + (r - r0) * (r - r0);
                    if (d < bestD) { bestD = d; best = r * cols + c; }
                }
            if (best >= 0) return best;
        }
        return r0 * cols + c0;
    }

    (double x, double y) Middle(int i) => ((i % cols + 0.5) * step, (i / cols + 0.5) * step);

    /// <summary>The points a ship sails through from one point to another, not counting the start. A straight line if it
    /// stays at sea; otherwise round the land. If no sea route exists, the straight line.</summary>
    public List<(double x, double y)> Path(double fx, double fy, double tx, double ty)
    {
        // A route preview asks again on every move of the pointer, so recent answers are kept, to the nearest 10 m.
        var key = (Math.Round(fx, 2), Math.Round(fy, 2), Math.Round(tx, 2), Math.Round(ty, 2));
        if (!known.TryGetValue(key, out var found))
        {
            if (known.Count >= 512) known.Clear();
            found = known[key] = Find(fx, fy, tx, ty);
        }
        return new List<(double x, double y)>(found);
    }

    readonly Dictionary<(double, double, double, double), List<(double x, double y)>> known = new();

    List<(double x, double y)> Find(double fx, double fy, double tx, double ty)
    {
        var path = new List<(double x, double y)>();
        if (Clear(fx, fy, tx, ty)) { path.Add((tx, ty)); return path; }
        int start = NearestSea(fx, fy), goal = NearestSea(tx, ty);
        var cells = Search(start, goal);
        if (cells == null) { path.Add((tx, ty)); return path; }

        // The whole line: start, the squares' middles, end. Then keep only the turns a straight line cannot skip.
        var points = new List<(double x, double y)> { (fx, fy) };
        foreach (int i in cells) points.Add(Middle(i));
        points.Add((tx, ty));
        int at = 0;
        while (at < points.Count - 1)
        {
            int next = at + 1;
            for (int j = points.Count - 1; j > at + 1; j--)
                if (Clear(points[at].x, points[at].y, points[j].x, points[j].y)) { next = j; break; }
            path.Add(points[next]);
            at = next;
        }
        return path;
    }

    /// <summary>The length of a route in km, start included.</summary>
    public static double Length(double fx, double fy, List<(double x, double y)> path)
    {
        double km = 0, x = fx, y = fy;
        foreach (var p in path)
        {
            km += Math.Sqrt((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y));
            (x, y) = p;
        }
        return km;
    }

    /// <summary>
    /// The km by sea from a point to a goal, such as a port: the straight line if it stays at sea, otherwise along the sea
    /// squares, eight ways, which can run up to about 8% longer than a straightened route. Each goal's distances to every
    /// square are worked out once and kept. Infinity if no sea route exists.
    /// </summary>
    public double KmBySea(double fx, double fy, double tx, double ty)
    {
        double straight = Math.Sqrt((tx - fx) * (tx - fx) + (ty - fy) * (ty - fy));
        if (Clear(fx, fy, tx, ty)) return straight;
        var key = (Math.Round(tx, 2), Math.Round(ty, 2));
        if (!fields.TryGetValue(key, out var field)) fields[key] = field = Field(new List<int> { NearestSea(tx, ty) }, everywhere: false);
        int at = NearestSea(fx, fy);
        if (double.IsInfinity(field[at])) return double.PositiveInfinity;
        var (mx, my) = Middle(at);
        var (gx, gy) = Middle(NearestSea(tx, ty));
        return Math.Sqrt((mx - fx) * (mx - fx) + (my - fy) * (my - fy)) + field[at] * step + Math.Sqrt((tx - gx) * (tx - gx) + (ty - gy) * (ty - gy));
    }

    readonly Dictionary<(double, double), double[]> fields = new();

    /// <summary>Every square's distance from the nearest of some squares, in squares, eight ways: Dijkstra's method. Over
    /// the sea only, or across land and sea alike.</summary>
    double[] Field(List<int> starts, bool everywhere)
    {
        var cost = new double[rows * cols];
        Array.Fill(cost, double.PositiveInfinity);
        var open = new Heap();
        foreach (int s in starts)
        {
            cost[s] = 0;
            open.Enqueue(s, 0);
        }
        while (open.Count > 0)
        {
            var (at, d) = open.DequeueWithCost();
            if (d > cost[at]) continue;
            int c = at % cols, r = at / cols;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nc = c + dc, nr = r + dr;
                    if (!Inside(nc, nr)) continue;
                    int n = nr * cols + nc;
                    if (!everywhere && !sea[n]) continue;
                    if (!everywhere && dr != 0 && dc != 0 && (!sea[r * cols + nc] || !sea[nr * cols + c])) continue;
                    double g = d + (dr != 0 && dc != 0 ? 1.41421356 : 1);
                    if (g >= cost[n]) continue;
                    cost[n] = g;
                    open.Enqueue(n, g);
                }
        }
        return cost;
    }

    /// <summary>A* over the sea squares, eight ways, with straight-line distance as the estimate. Null if no route.</summary>
    List<int> Search(int start, int goal)
    {
        var cost = new Dictionary<int, double> { [start] = 0 };
        var from = new Dictionary<int, int>();
        var open = new Heap();
        open.Enqueue(start, 0);
        int gc = goal % cols, gr = goal / cols;
        double Estimate(int i) => Math.Sqrt(Math.Pow(i % cols - gc, 2) + Math.Pow(i / cols - gr, 2));
        while (open.Count > 0)
        {
            int at = open.Dequeue();
            if (at == goal)
            {
                var cells = new List<int>();
                for (int i = goal; i != start; i = from[i]) cells.Insert(0, i);
                return cells;
            }
            int c = at % cols, r = at / cols;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nc = c + dc, nr = r + dr;
                    if (!Inside(nc, nr)) continue;
                    int n = nr * cols + nc;
                    if (!sea[n]) continue;
                    // A diagonal move passes the corner of the two squares beside it, so both must be sea.
                    if (dr != 0 && dc != 0 && (!sea[r * cols + nc] || !sea[nr * cols + c])) continue;
                    double g = cost[at] + (dr != 0 && dc != 0 ? 1.41421356 : 1);
                    if (cost.TryGetValue(n, out var old) && old <= g) continue;
                    cost[n] = g;
                    from[n] = at;
                    open.Enqueue(n, g + Estimate(n));
                }
        }
        return null;
    }

    /// <summary>A binary min-heap of cells by cost. The game's .NET runtime has no PriorityQueue.</summary>
    sealed class Heap
    {
        readonly List<(int cell, double cost)> items = new();
        public int Count => items.Count;

        public void Enqueue(int cell, double cost)
        {
            items.Add((cell, cost));
            int i = items.Count - 1;
            while (i > 0)
            {
                int up = (i - 1) / 2;
                if (items[up].cost <= items[i].cost) break;
                (items[up], items[i]) = (items[i], items[up]);
                i = up;
            }
        }

        public int Dequeue() => DequeueWithCost().cell;

        public (int cell, double cost) DequeueWithCost()
        {
            var top = items[0];
            int last = items.Count - 1;
            items[0] = items[last];
            items.RemoveAt(last);
            int i = 0;
            while (true)
            {
                int l = 2 * i + 1, r = l + 1, least = i;
                if (l < items.Count && items[l].cost < items[least].cost) least = l;
                if (r < items.Count && items[r].cost < items[least].cost) least = r;
                if (least == i) break;
                (items[least], items[i]) = (items[i], items[least]);
                i = least;
            }
            return top;
        }
    }
}
