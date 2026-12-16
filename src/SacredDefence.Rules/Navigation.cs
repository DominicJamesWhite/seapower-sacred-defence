using System;
using System.Collections.Generic;

namespace SacredDefence;

/// <summary>Whose a square of land or sea is: the open sea, the defender's, the attacker's, or a third country's.</summary>
public enum Realm : byte { Open, Defender, Attacker, Neutral }

/// <summary>
/// Routes at sea on a real place, round its land. The land is Sea Power's own, from the place's mask: squares a couple of
/// km across marked sea or land. A route is the shortest path over the sea squares, moving to any of the eight around,
/// then straightened wherever a straight line stays at sea. A start or end on land, such as a port, is joined to the
/// nearest sea square by a straight line.
/// </summary>
public sealed class Navigation
{
    readonly PlaceCells place;
    readonly double step;
    readonly int cols, rows;
    readonly bool[] sea;
    readonly bool[] enemy;
    readonly bool[] defender;
    /// <summary>The attacker's land, from the mask with both sides on it.</summary>
    readonly bool[] attacker;
    readonly HashSet<int> islets;

    public Navigation(PlaceCells place)
    {
        this.place = place;
        step = place.MaskKm;
        rows = place.Mask.Length;
        cols = place.Mask[0].Length;
        sea = new bool[rows * cols];
        enemy = new bool[rows * cols];
        defender = new bool[rows * cols];
        attacker = new bool[rows * cols];
        char attackerLand = place.PlayerIsA ? 'B' : 'A';
        islets = new HashSet<int>(place.Islets ?? System.Array.Empty<int>());
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                sea[r * cols + c] = place.Mask[r][c] == '.' || place.Mask[r][c] == 'e';
                enemy[r * cols + c] = place.Mask[r][c] == 'e';
                defender[r * cols + c] = place.Mask[r][c] == 'd';
                attacker[r * cols + c] = place.SidesMask != null && r < place.SidesMask.Length && c < place.SidesMask[r].Length
                                         && place.SidesMask[r][c] == attackerLand;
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

    /// <summary>
    /// Where ships wait at a point, such as a port, one to a square: the clear squares nearest the point, reached by sea
    /// from the sea square nearest it. A clear square has sea in all eight squares round it, so a ship there is at least
    /// one square, 2 km, off land. Searching only by sea keeps ships out of the next bay over. If too few clear squares
    /// are reached, the rest share the last one. Squares in taken are skipped, and those given are added to it, so two
    /// fleets whose ports share a body of water do not share squares.
    /// </summary>
    public List<(double x, double y)> Berths(double x, double y, int count, HashSet<(double x, double y)> taken = null)
    {
        var berths = new List<(double x, double y)>();
        if (count <= 0) return berths;
        int start = NearestSea(Col(x), Row(y), count);
        if (start < 0) { for (int i = 0; i < count; i++) berths.Add((x, y)); return berths; }
        bool Clear(int c, int r)
        {
            if (islets.Contains(r * cols + c)) return false;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                    if (Land(c + dc, r + dr)) return false;
            return true;
        }
        (double, double) Centre(int cell) => ((cell % cols + 0.5) * step, (cell / cols + 0.5) * step);
        double Km2(int cell) { var (cx, cy) = Centre(cell); return (cx - x) * (cx - x) + (cy - y) * (cy - y); }
        // Breadth first through the sea, until there are enough clear squares and the ring that found the last is done.
        var seen = new HashSet<int> { start };
        var ring = new List<int> { start };
        var clear = new List<int>();
        while (ring.Count > 0 && clear.Count < count)
        {
            foreach (int cell in ring)
                if (Clear(cell % cols, cell / cols) && taken?.Contains(Centre(cell)) != true) clear.Add(cell);
            var next = new List<int>();
            foreach (int cell in ring)
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int c = cell % cols + dc, r = cell / cols + dr;
                        if (!Inside(c, r) || !sea[r * cols + c] || !seen.Add(r * cols + c)) continue;
                        next.Add(r * cols + c);
                    }
            ring = next;
        }
        clear.Sort((a, b) => Km2(a).CompareTo(Km2(b)));
        foreach (int cell in clear) { if (berths.Count == count) break; berths.Add(Centre(cell)); taken?.Add(Centre(cell)); }
        var last = berths.Count > 0 ? berths[berths.Count - 1] : Centre(start);
        while (berths.Count < count) berths.Add(last);
        return berths;
    }

    int[] water;
    int[] clearIn;

    /// <summary>Labels each sea square with its body of water, the squares joined to it by sea, and counts the clear
    /// squares in each.</summary>
    void LabelWaters()
    {
        water = new int[rows * cols];
        var counts = new List<int> { 0 };
        for (int i = 0; i < water.Length; i++)
        {
            if (!sea[i] || water[i] != 0) continue;
            int label = counts.Count, clear = 0;
            var stack = new Stack<int>();
            stack.Push(i);
            water[i] = label;
            while (stack.Count > 0)
            {
                int cell = stack.Pop(), c0 = cell % cols, r0 = cell / cols;
                bool isClear = true;
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int c = c0 + dc, r = r0 + dr;
                        if (Land(c, r)) isClear = false;
                        if (!Inside(c, r) || !sea[r * cols + c] || water[r * cols + c] != 0) continue;
                        water[r * cols + c] = label;
                        stack.Push(r * cols + c);
                    }
                if (isClear) clear++;
            }
            counts.Add(clear);
        }
        clearIn = counts.ToArray();
    }

    /// <summary>How many ships a circle round a point holds: the clear squares whose middles are inside it, reached by sea
    /// from the sea square nearest the point, as Berths finds them.</summary>
    public int BerthsWithin(double x, double y, double km)
    {
        int room = 0;
        foreach (var (bx, by) in Berths(x, y, (int)Math.Ceiling(Math.PI * km * km / (step * step)) + 1))
            if ((bx - x) * (bx - x) + (by - y) * (by - y) <= km * km) room++;
        return room;
    }

    /// <summary>The sea square nearest a square, by rings out to 50 squares, in a body of water with room for a number of
    /// ships: a harbour basin cut off in the mask has too few clear squares. Failing that, the nearest sea square, or -1.</summary>
    int NearestSea(int c0, int r0, int room)
    {
        if (water == null) LabelWaters();
        int found = NearestSea(c0, r0, cell => clearIn[water[cell]] >= room);
        return found >= 0 ? found : NearestSea(c0, r0, cell => true);
    }

    int NearestSea(int c0, int r0, Func<int, bool> fits)
    {
        for (int d = 0; d <= 50; d++)
        {
            int best = -1;
            double bestD = double.MaxValue;
            for (int r = r0 - d; r <= r0 + d; r++)
                for (int c = c0 - d; c <= c0 + d; c++)
                {
                    if (Math.Max(Math.Abs(r - r0), Math.Abs(c - c0)) != d || !Inside(c, r) || !sea[r * cols + c] || !fits(r * cols + c)) continue;
                    double dd = (c - c0) * (c - c0) + (r - r0) * (r - r0);
                    if (dd < bestD) { bestD = dd; best = r * cols + c; }
                }
            if (best >= 0) return best;
        }
        return -1;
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

    /// <summary>Km from a point to the middle of the nearest sea square, in a straight line: 0 at sea.</summary>
    public double KmToSea(double x, double y)
    {
        if (IsSea(x, y)) return 0;
        double best = double.MaxValue;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                if (!sea[r * cols + c]) continue;
                double cx = (c + 0.5) * step, cy = (r + 0.5) * step;
                best = Math.Min(best, (cx - x) * (cx - x) + (cy - y) * (cy - y));
            }
        return best == double.MaxValue ? 0 : Math.Sqrt(best);
    }

    /// <summary>True if the point, in km on the place's map, is on the defender's land, or the attacker's, its islands
    /// included, as far as the map's tint shows it.</summary>
    public bool IsLandOf(bool defenderSide, double x, double y) => Territory.IsLandOf(place, defenderSide, x, y);

    /// <summary>The middle of the defender's land square, or the attacker's, nearest a point, or null if the map has
    /// none.</summary>
    public (double x, double y)? NearestLandOf(bool defenderSide, double x, double y)
    {
        var land = defenderSide ? defender : attacker;
        (double x, double y)? best = null;
        double bestKm = double.MaxValue;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                if (!land[r * cols + c]) continue;
                double cx = (c + 0.5) * step, cy = (r + 0.5) * step;
                double d = (cx - x) * (cx - x) + (cy - y) * (cy - y);
                if (d < bestKm) (best, bestKm) = ((cx, cy), d);
            }
        return best;
    }

    int[] island;
    readonly List<int> islandSquares = new List<int> { 0 };

    /// <summary>The land mass a point is on, by number: the land squares joined to its own, corners included. 0 at sea; a
    /// point just off the shore, as a port can be, takes the land beside it.</summary>
    int IslandAt(double x, double y)
    {
        if (island == null)
        {
            island = new int[rows * cols];
            for (int i = 0; i < island.Length; i++)
            {
                if (sea[i] || island[i] != 0) continue;
                int label = islandSquares.Count, count = 0;
                var todo = new Stack<int>();
                todo.Push(i);
                island[i] = label;
                while (todo.Count > 0)
                {
                    int cell = todo.Pop(), c0 = cell % cols, r0 = cell / cols;
                    count++;
                    for (int dr = -1; dr <= 1; dr++)
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            int k = (r0 + dr) * cols + c0 + dc;
                            if (!Land(c0 + dc, r0 + dr) || island[k] != 0) continue;
                            island[k] = label;
                            todo.Push(k);
                        }
                }
                islandSquares.Add(count);
            }
        }
        int c = Col(x), r = Row(y);
        if (Inside(c, r) && island[r * cols + c] > 0) return island[r * cols + c];
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
                if (Land(c + dc, r + dr)) return island[(r + dr) * cols + c + dc];
        return 0;
    }

    /// <summary>The area of the land mass a point is on, in km², as far as it is on the map. 0 at sea.</summary>
    public double IslandKm2(double x, double y)
    {
        int on = IslandAt(x, y);
        return islandSquares[on] * step * step;
    }

    /// <summary>Whether two points are on the same land mass.</summary>
    public bool SameIsland(double x1, double y1, double x2, double y2) => IslandAt(x1, y1) is > 0 and int a && a == IslandAt(x2, y2);

    readonly (double x, double y, bool coast)[][] landOf = new (double, double, bool)[2][];

    /// <summary>The middles of all the defender's land squares, or the attacker's, but those under water in the game, each with whether it has sea beside it
    /// on any of its eight sides.</summary>
    public (double x, double y, bool coast)[] LandSquares(bool defenderSide)
    {
        int side = defenderSide ? 0 : 1;
        if (landOf[side] != null) return landOf[side];
        var land = defenderSide ? defender : attacker;
        var squares = new List<(double, double, bool)>();
        var wet = new HashSet<int>(place.Wet ?? Array.Empty<int>());
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                if (!land[r * cols + c] || wet.Contains(r * cols + c)) continue;
                bool coast = false;
                for (int dr = -1; dr <= 1 && !coast; dr++)
                    for (int dc = -1; dc <= 1 && !coast; dc++)
                        coast = Inside(c + dc, r + dr) && sea[(r + dr) * cols + c + dc];
                squares.Add(((c + 0.5) * step, (r + 0.5) * step, coast));
            }
        return landOf[side] = squares.ToArray();
    }

    /// <summary>True if the point is in the attacker's territorial sea: within 12 nm of its coast or islands.</summary>
    public bool AttackerWaters(double x, double y)
    {
        int c = Col(x), r = Row(y);
        if (!Inside(c, r)) return false;
        return Realms() is Realm[] k ? sea[r * cols + c] && k[r * cols + c] == Realm.Attacker : enemy[r * cols + c];
    }

    /// <summary>True if the point is in the defender's territorial sea, as the map's tint draws it; null if the place has
    /// no mask with both sides on it.</summary>
    public bool? DefenderWaters(double x, double y)
    {
        int c = Col(x), r = Row(y);
        if (Realms() is not Realm[] k) return null;
        return Inside(c, r) && sea[r * cols + c] && k[r * cols + c] == Realm.Defender;
    }

    Realm[] realms;
    bool realmsBuilt;

    /// <summary>
    /// Whose each square of the place is, as the map's tint draws it: each side's land and 12 nm territorial sea, with sea
    /// within 12 nm of both sides going to the nearer coast (Territory.Squares). Other countries' land is neutral, and so is
    /// open sea within 12 nm of it: a side's sea already stops at the median line with a third country's coast. Distances
    /// to other land are measured eight ways over the wider mask, so countries just past the place's box count. Null if the
    /// place has no mask with both sides on it.
    /// </summary>
    Realm[] Realms()
    {
        if (realmsBuilt) return realms;
        realmsBuilt = true;
        var squares = Territory.Squares(place);
        var mask = place.TintMask ?? place.SidesMask;
        if (squares == null || mask == null) return null;
        int pad = place.TintMask != null ? place.TintPad : 0;
        int tr = mask.Length, tc = mask[0].Length;
        var starts = new List<int>();
        for (int r = 0; r < tr; r++)
            for (int c = 0; c < tc && c < mask[r].Length; c++)
                if (mask[r][c] == '#') starts.Add(r * tc + c);
        var fromOther = Distances(tr, tc, starts);
        realms = new Realm[rows * cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                int R = r + pad, C = c + pad;
                if (R < 0 || C < 0 || R >= tr || C >= tc || C >= mask[R].Length) continue;
                var w = squares[R, C];
                realms[r * cols + c] = w is Waters.DefenderLand or Waters.DefenderSea ? Realm.Defender
                    : w is Waters.AttackerLand or Waters.AttackerSea ? Realm.Attacker
                    : mask[R][C] == '#' ? Realm.Neutral
                    : sea[r * cols + c] && fromOther[R * tc + C] * step <= Tuning.TerritorialSeaKm ? Realm.Neutral
                    : Realm.Open;
            }
        return realms;
    }

    /// <summary>Every square's distance in squares from the nearest of some squares, eight ways, over a grid of any size.</summary>
    static double[] Distances(int rows, int cols, List<int> starts)
    {
        var cost = new double[rows * cols];
        Array.Fill(cost, double.PositiveInfinity);
        var open = new Heap();
        foreach (int s in starts) { cost[s] = 0; open.Enqueue(s, 0); }
        while (open.Count > 0)
        {
            var (at, d) = open.DequeueWithCost();
            if (d > cost[at]) continue;
            int c = at % cols, r = at / cols;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nc = c + dc, nr = r + dr;
                    if ((dr == 0 && dc == 0) || nc < 0 || nr < 0 || nc >= cols || nr >= rows) continue;
                    double g = d + (dr != 0 && dc != 0 ? 1.41421356 : 1);
                    if (g >= cost[nr * cols + nc]) continue;
                    cost[nr * cols + nc] = g;
                    open.Enqueue(nr * cols + nc, g);
                }
        }
        return cost;
    }

    /// <summary>Whose the square at a point is; Open off the map or on a place with no mask with both sides on it.</summary>
    public Realm RealmAt(double x, double y)
    {
        int c = Col(x), r = Row(y);
        return Inside(c, r) && Realms() is Realm[] k ? k[r * cols + c] : Realm.Open;
    }

    /// <summary>The middle of the square nearest a point that passes a test, by widening rings; null if none does. At sea
    /// only, or over land and sea alike.</summary>
    public (double x, double y)? NearestWhere(double x, double y, bool atSea, Func<double, double, bool> fits)
    {
        int c0 = Math.Clamp(Col(x), 0, cols - 1), r0 = Math.Clamp(Row(y), 0, rows - 1);
        for (int d = 0; d < Math.Max(cols, rows); d++)
        {
            (double x, double y)? best = null;
            double bestD = double.MaxValue;
            for (int r = r0 - d; r <= r0 + d; r++)
                for (int c = c0 - d; c <= c0 + d; c++)
                {
                    if (Math.Max(Math.Abs(r - r0), Math.Abs(c - c0)) != d || !Inside(c, r) || atSea && !sea[r * cols + c]) continue;
                    var m = Middle(r * cols + c);
                    if (!fits(m.x, m.y)) continue;
                    double dd = (m.x - x) * (m.x - x) + (m.y - y) * (m.y - y);
                    if (dd < bestD) (best, bestD) = (m, dd);
                }
            if (best != null) return best;
        }
        return null;
    }

    /// <summary>True if a straight line between two points crosses only navigable water, apart from the squares at its two
    /// ends, where a port may stand on land. Uses the fine depth chart when available.</summary>
    public bool Clear(double ax, double ay, double bx, double by) => ClearNav(ax, ay, bx, by, minClearance: 1);

    // ---------- Fine depth chart for ship routing ----------

    /// <summary>Clearance grades on the fine routing grid: 0 closed (land or too shallow), 1 tight (navigable at its
    /// middle), 2..5 deep water at 1, 2, 3, or 4+ squares from closed squares.</summary>
    const byte OpenClearance = 5;
    /// <summary>Minimum clearance a straightened open-sea leg keeps: 3 means deep water at least 2 squares (2 km) off land.</summary>
    const byte SafeClearance = 3;

    double navStep;
    int navCols, navRows;
    /// <summary>Each fine square's clearance grade (0..OpenClearance), built lazily on first sea route.</summary>
    byte[] clearance;
    /// <summary>Connected component id of each navigable fine square, and how many squares each component holds.</summary>
    int[] navWater;
    int[] navWaterSize;
    /// <summary>Reusable A* buffers on the fine grid to avoid per-search allocations.</summary>
    double[] gScore;
    int[] cameFrom;
    int[] visited;
    int searchStamp;

    int NavCol(double x) => (int)Math.Floor(x / navStep);
    int NavRow(double y) => (int)Math.Floor(y / navStep);
    bool NavInside(int c, int r) => c >= 0 && r >= 0 && c < navCols && r < navRows;
    (double x, double y) NavMiddle(int i) => ((i % navCols + 0.5) * navStep, (i / navCols + 0.5) * navStep);

    void EnsureChart()
    {
        if (clearance != null) return;
        byte[] depth;
        if (place.Name != null && DepthData.ByPlace.TryGetValue(place.Name, out var chart))
        {
            navStep = chart.stepKm;
            navCols = chart.cols;
            navRows = chart.rows;
            depth = new byte[navRows * navCols];
            int idx = 0;
            string runs = chart.runs;
            for (int i = 0; i < runs.Length && idx < depth.Length;)
            {
                char ch = runs[i++];
                byte val = ch == '.' ? (byte)2 : ch == ':' ? (byte)1 : (byte)0;
                int count = 0;
                while (i < runs.Length && runs[i] >= '0' && runs[i] <= '9') count = count * 10 + (runs[i++] - '0');
                if (count == 0) count = 1;
                int end = Math.Min(depth.Length, idx + count);
                if (val != 0)
                    for (int k = idx; k < end; k++) depth[k] = val;
                idx = end;
            }
        }
        else
        {
            navStep = step;
            navCols = cols;
            navRows = rows;
            depth = new byte[navRows * navCols];
            for (int i = 0; i < depth.Length; i++)
                depth[i] = sea[i] ? (islets.Contains(i) ? (byte)1 : (byte)2) : (byte)0;
        }

        // Compute clearance from closed squares (8-way rings, capped at OpenClearance).
        // 0 = closed, 1 = tight, 2 = deep next to closed, 3 = 2 squares off closed, 4 = 3 off, 5 = 4+ off.
        int n = navRows * navCols;
        clearance = new byte[n];
        var ring = new List<int>();
        for (int i = 0; i < n; i++)
        {
            if (depth[i] == 0) continue;
            if (depth[i] == 1) { clearance[i] = 1; continue; }
            int c0 = i % navCols, r0 = i / navCols;
            bool touchesClosed = false;
            for (int dr = -1; dr <= 1 && !touchesClosed; dr++)
                for (int dc = -1; dc <= 1 && !touchesClosed; dc++)
                {
                    int nc = c0 + dc, nr = r0 + dr;
                    if (NavInside(nc, nr) && depth[nr * navCols + nc] == 0) touchesClosed = true;
                }
            if (touchesClosed) { clearance[i] = 2; ring.Add(i); }
            else clearance[i] = OpenClearance;
        }
        // Propagate grades 3 and 4 outwards from grade 2 (and also from tight squares treated as distance 1 from coast).
        for (int i = 0; i < n; i++)
            if (clearance[i] == 1) ring.Add(i);
        for (byte grade = 3; grade < OpenClearance && ring.Count > 0; grade++)
        {
            var next = new List<int>();
            foreach (int cell in ring)
            {
                int c0 = cell % navCols, r0 = cell / navCols;
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        int nc = c0 + dc, nr = r0 + dr;
                        if (!NavInside(nc, nr)) continue;
                        int k = nr * navCols + nc;
                        if (clearance[k] <= grade) continue;
                        clearance[k] = grade;
                        next.Add(k);
                    }
            }
            ring = next;
        }

        // Label connected navigable components so NearestNavigable avoids tiny disconnected coastal puddles.
        navWater = new int[n];
        var sizes = new List<int> { 0 };
        var stack = new Stack<int>();
        for (int i = 0; i < n; i++)
        {
            if (clearance[i] == 0 || navWater[i] != 0) continue;
            int label = sizes.Count, count = 0;
            navWater[i] = label;
            stack.Push(i);
            while (stack.Count > 0)
            {
                int cell = stack.Pop();
                count++;
                int c0 = cell % navCols, r0 = cell / navCols;
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        int nc = c0 + dc, nr = r0 + dr;
                        if (!NavInside(nc, nr)) continue;
                        int k = nr * navCols + nc;
                        if (clearance[k] == 0 || navWater[k] != 0) continue;
                        if (dr != 0 && dc != 0 && (clearance[r0 * navCols + nc] == 0 || clearance[nr * navCols + c0] == 0)) continue;
                        navWater[k] = label;
                        stack.Push(k);
                    }
            }
            sizes.Add(count);
        }
        navWaterSize = sizes.ToArray();
        gScore = new double[n];
        cameFrom = new int[n];
        visited = new int[n];
    }

    byte ClearanceAt(int c, int r) => NavInside(c, r) ? clearance[r * navCols + c] : OpenClearance;

    /// <summary>True if a straight line between two points stays in fine squares with at least minClearance, apart from
    /// the squares at its two ends. Checks both orthogonal neighbours when passing within 20% of a square of a corner.</summary>
    bool ClearNav(double ax, double ay, double bx, double by, byte minClearance)
    {
        EnsureChart();
        int c0 = NavCol(ax), r0 = NavRow(ay), endC = NavCol(bx), endR = NavRow(by);
        int c = c0, r = r0;
        double dx = bx - ax, dy = by - ay;
        double len = Math.Sqrt(dx * dx + dy * dy);
        if (len < 1e-9) return true;
        int stepC = Math.Sign(dx), stepR = Math.Sign(dy);
        double nextC = dx == 0 ? double.MaxValue : ((stepC > 0 ? c + 1 : c) * navStep - ax) / dx;
        double nextR = dy == 0 ? double.MaxValue : ((stepR > 0 ? r + 1 : r) * navStep - ay) / dy;
        double eachC = dx == 0 ? double.MaxValue : navStep / Math.Abs(dx);
        double eachR = dy == 0 ? double.MaxValue : navStep / Math.Abs(dy);
        double cornerTol = 0.2 * navStep / len;
        bool Bad(int qc, int qr) => (qc != c0 || qr != r0) && (qc != endC || qr != endR) && ClearanceAt(qc, qr) < minClearance;
        for (int squares = Math.Abs(endC - c) + Math.Abs(endR - r); squares > 0; squares--)
        {
            if (stepC != 0 && stepR != 0 && Math.Abs(nextC - nextR) <= cornerTol)
            {
                if (Bad(c + stepC, r) || Bad(c, r + stepR)) return false;
                c += stepC; r += stepR; nextC += eachC; nextR += eachR;
                squares--;
            }
            else if (nextC < nextR) { c += stepC; nextC += eachC; }
            else { r += stepR; nextR += eachR; }
            if (c == endC && r == endR) return true;
            if (ClearanceAt(c, r) < minClearance) return false;
        }
        return true;
    }

    /// <summary>The navigable fine square nearest a point, preferring squares in a required water body (or a body with at
    /// least 20 squares) so a port or shore point is not trapped in a tiny coastal pond.</summary>
    int NearestNavigable(double x, double y, int requiredWater = 0, int maxRing = -1)
    {
        EnsureChart();
        int c0 = Math.Clamp(NavCol(x), 0, navCols - 1), r0 = Math.Clamp(NavRow(y), 0, navRows - 1);
        int limit = maxRing > 0 ? maxRing : Math.Max(navCols, navRows);
        bool Fits(int cell, bool strict)
        {
            if (clearance[cell] == 0) return false;
            if (requiredWater > 0) return navWater[cell] == requiredWater;
            return !strict || navWaterSize[navWater[cell]] >= 20;
        }
        if (Fits(r0 * navCols + c0, strict: true)) return r0 * navCols + c0;
        int fallback = clearance[r0 * navCols + c0] > 0 && requiredWater == 0 ? r0 * navCols + c0 : -1;
        for (int ring = 1; ring <= limit; ring++)
        {
            int best = -1;
            double bestD = double.MaxValue;
            for (int r = r0 - ring; r <= r0 + ring; r++)
                for (int c = c0 - ring; c <= c0 + ring; c++)
                {
                    if (Math.Max(Math.Abs(r - r0), Math.Abs(c - c0)) != ring || !NavInside(c, r)) continue;
                    int cell = r * navCols + c;
                    if (clearance[cell] == 0) continue;
                    double d = (c - c0) * (c - c0) + (r - r0) * (r - r0);
                    if (Fits(cell, strict: true) && d < bestD) { bestD = d; best = cell; }
                    else if (fallback < 0 && requiredWater == 0) fallback = cell;
                }
            if (best >= 0) return best;
        }
        return fallback >= 0 ? fallback : r0 * navCols + c0;
    }

    /// <summary>The sea square nearest a point on the coarse mask, for KmBySea.</summary>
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

    /// <summary>The points a ship sails through from one point to another, not counting the start. Uses the fine depth
    /// chart to keep clear of shores and steer down the middle of narrow channels. If no sea route exists, the straight line.</summary>
    /// <param name="barred">Whose waters the ship keeps out of, or Open for none. A ship that starts or ends in them
    /// crosses as few of their squares as it can.</param>
    public List<(double x, double y)> Path(double fx, double fy, double tx, double ty, Realm barred = Realm.Open)
    {
        if (barred != Realm.Open && Realms() == null) barred = Realm.Open;
        // A route preview asks again on every move of the pointer, so recent answers are kept, to the nearest 10 m.
        var key = (Math.Round(fx, 2), Math.Round(fy, 2), Math.Round(tx, 2), Math.Round(ty, 2), barred, false);
        if (!known.TryGetValue(key, out var found))
        {
            if (known.Count >= 512) known.Clear();
            found = known[key] = FindSea(fx, fy, tx, ty, barred);
        }
        return new List<(double x, double y)>(found);
    }

    /// <summary>The points an aircraft flies through from one point to another, not counting the start: a straight line
    /// unless it crosses airspace it keeps out of, otherwise round it, over land and sea alike.</summary>
    /// <param name="barred">Whose airspace, land and territorial sea, it keeps out of. A flight that starts or ends in it
    /// crosses as few of its squares as it can.</param>
    public List<(double x, double y)> AirPath(double fx, double fy, double tx, double ty, params Realm[] barred)
    {
        var path = new List<(double x, double y)>();
        if (barred.Length == 0 || Realms() == null) { path.Add((tx, ty)); return path; }
        var key = (Math.Round(fx, 2), Math.Round(fy, 2), Math.Round(tx, 2), Math.Round(ty, 2), Mask(barred), true);
        if (!known.TryGetValue(key, out var found))
        {
            if (known.Count >= 512) known.Clear();
            found = known[key] = FindAir(fx, fy, tx, ty, Mask(barred));
        }
        return new List<(double x, double y)>(found);
    }

    /// <summary>Several realms as one key: Open stands for none, and other values for sets, by their bits.</summary>
    static Realm Mask(Realm[] realms)
    {
        int bits = 0;
        foreach (var r in realms) if (r != Realm.Open) bits |= 1 << (int)r;
        return (Realm)(bits << 4);
    }

    /// <summary>Whether a square is in barred waters or airspace: one realm, or a set of them as Mask makes.</summary>
    bool Barred(int cell, Realm barred)
    {
        if (barred == Realm.Open || realms == null) return false;
        var k = realms[cell];
        return (int)barred >= 16 ? k != Realm.Open && ((int)barred >> 4 & 1 << (int)k) != 0 : k == barred;
    }

    readonly Dictionary<(double, double, double, double, Realm, bool), List<(double x, double y)>> known = new();

    List<(double x, double y)> FindSea(double fx, double fy, double tx, double ty, Realm barred)
    {
        EnsureChart();
        var path = new List<(double x, double y)>();
        bool goalNavigable = ClearanceAt(NavCol(tx), NavRow(ty)) > 0;
        // Take the straight line only if the destination is in navigable water and the line stays in open deep water
        // (clearance >= SafeClearance) and out of barred waters.
        if (goalNavigable && CrossedSea(fx, fy, tx, ty, barred, SafeClearance) == 0) { path.Add((tx, ty)); return path; }
        int start = NearestNavigable(fx, fy), goal = NearestNavigable(tx, ty);
        if (navWater[start] != navWater[goal])
        {
            // If one end landed in a small coastal basin, try snapping it to the other end's water body within 15 km.
            int reach = Math.Max(1, (int)Math.Ceiling(15.0 / navStep));
            if (navWaterSize[navWater[start]] < navWaterSize[navWater[goal]])
                start = NearestNavigable(fx, fy, navWater[goal], reach);
            else
                goal = NearestNavigable(tx, ty, navWater[start], reach);
        }
        var cells = SearchSea(start, goal, barred);
        if (cells == null)
        {
            path.Add(goalNavigable ? (tx, ty) : NavMiddle(goal));
            return path;
        }

        // Build the polyline: start, navigable cells (including start if the origin was on land/closed), and the exact
        // destination only if it is in navigable water (otherwise stop at the nearest navigable cell so ships never beach
        // on an area centre that falls on an island).
        var points = new List<(double x, double y)> { (fx, fy) };
        var pointCl = new List<byte> { ClearanceAt(NavCol(fx), NavRow(fy)) };
        int startCell = NavInside(NavCol(fx), NavRow(fy)) ? NavRow(fy) * navCols + NavCol(fx) : -1;
        if (start != startCell || cells.Count == 0)
        {
            points.Add(NavMiddle(start));
            pointCl.Add(clearance[start]);
        }
        foreach (int i in cells)
        {
            points.Add(NavMiddle(i));
            pointCl.Add(clearance[i]);
        }
        if (goalNavigable)
        {
            points.Add((tx, ty));
            pointCl.Add(ClearanceAt(NavCol(tx), NavRow(ty)));
        }

        var barredUpTo = new int[points.Count];
        for (int i = 1; i < points.Count; i++)
            barredUpTo[i] = barredUpTo[i - 1] + (Barred(Cell(points[i].x, points[i].y), barred) ? 1 : 0);

        // Straighten without cutting corners into shallower or lower-clearance water.
        int at = 0;
        while (at < points.Count - 1)
        {
            int next = at + 1;
            for (int j = points.Count - 1; j > at + 1; j--)
            {
                byte minCl = OpenClearance, maxCl = 0;
                for (int k = at + 1; k < j; k++)
                {
                    if (pointCl[k] < minCl) minCl = pointCl[k];
                    if (pointCl[k] > maxCl) maxCl = pointCl[k];
                }
                // Tight squares (clearance == 1) are only guaranteed deep at their middle, so never cut across them
                // off-center: keep waypoints through tight channels unless the shortcut stays in deep water (>= 2) or
                // all intermediate points are strictly collinear.
                if (minCl < 2)
                {
                    bool collinear = true;
                    double dx = points[j].x - points[at].x, dy = points[j].y - points[at].y;
                    double len = Math.Sqrt(dx * dx + dy * dy);
                    if (len > 1e-9)
                    {
                        for (int k = at + 1; k < j && collinear; k++)
                        {
                            double perp = Math.Abs((points[k].x - points[at].x) * dy - (points[k].y - points[at].y) * dx) / len;
                            if (perp > 0.05 * navStep) collinear = false;
                        }
                    }
                    if (!collinear && CrossedSea(points[at].x, points[at].y, points[j].x, points[j].y, barred, 2) < 0)
                        continue;
                }
                // In open water (or mixing open water and narrow approaches), require SafeClearance so shortcuts never
                // scrape headlands. Inside a narrow deep channel, keep at least the subpath's minimum clearance.
                byte reqCl = maxCl >= SafeClearance && j - at > 2 ? SafeClearance : Math.Max((byte)1, Math.Min(minCl, SafeClearance));
                int crossed = CrossedSea(points[at].x, points[at].y, points[j].x, points[j].y, barred, reqCl);
                if (crossed == 0 || crossed > 0 && crossed <= 2 * (barredUpTo[j] - barredUpTo[at])) { next = j; break; }
            }
            path.Add(points[next]);
            at = next;
        }
        return path;
    }

    List<(double x, double y)> FindAir(double fx, double fy, double tx, double ty, Realm barred)
    {
        var path = new List<(double x, double y)>();
        if (CrossedBarred(fx, fy, tx, ty, barred) == 0) { path.Add((tx, ty)); return path; }
        int start = Cell(fx, fy), goal = Cell(tx, ty);
        var cells = SearchAir(start, goal, barred);
        if (cells == null) { path.Add((tx, ty)); return path; }

        var points = new List<(double x, double y)> { (fx, fy) };
        foreach (int i in cells) points.Add(Middle(i));
        points.Add((tx, ty));
        var barredUpTo = new int[points.Count];
        for (int i = 1; i < points.Count; i++)
            barredUpTo[i] = barredUpTo[i - 1] + (Barred(Cell(points[i].x, points[i].y), barred) ? 1 : 0);
        int at = 0;
        while (at < points.Count - 1)
        {
            int next = at + 1;
            for (int j = points.Count - 1; j > at + 1; j--)
            {
                int crossed = CrossedBarred(points[at].x, points[at].y, points[j].x, points[j].y, barred);
                if (crossed == 0 || crossed > 0 && crossed <= 2 * (barredUpTo[j] - barredUpTo[at])) { next = j; break; }
            }
            path.Add(points[next]);
            at = next;
        }
        return path;
    }

    int Cell(double x, double y) => Math.Clamp(Row(y), 0, rows - 1) * cols + Math.Clamp(Col(x), 0, cols - 1);

    /// <summary>How many barred squares a ship's straight line crosses, ends included; -1 if the line drops below
    /// minClearance on the fine depth chart.</summary>
    int CrossedSea(double ax, double ay, double bx, double by, Realm barred, byte minClearance)
    {
        if (!ClearNav(ax, ay, bx, by, minClearance)) return -1;
        return CrossedBarred(ax, ay, bx, by, barred);
    }

    /// <summary>How many barred squares a straight line crosses, ends included.</summary>
    int CrossedBarred(double ax, double ay, double bx, double by, Realm barred)
    {
        if (barred == Realm.Open || Realms() == null) return 0;
        int count = 0;
        double km = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
        int samples = Math.Max(1, (int)Math.Ceiling(km / (step / 4)));
        int last = -1;
        for (int i = 0; i <= samples; i++)
        {
            double t = (double)i / samples;
            int c = Col(ax + (bx - ax) * t), r = Row(ay + (by - ay) * t);
            if (!Inside(c, r) || r * cols + c == last) continue;
            last = r * cols + c;
            if (Barred(last, barred)) count++;
        }
        return count;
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

    /// <summary>Extra cost per step by clearance grade (0 closed, 1 tight, 2..5 deep by distance from land): keeps ships
    /// off headlands and down the middle of narrow channels, using tight squares only where no deep way fits.</summary>
    static readonly double[] ClearancePenalty = { 0, 4.0, 0.8, 0.25, 0.08, 0.0 };

    /// <summary>A* over navigable squares of the fine depth chart, eight ways, weighted by coastal clearance and barred
    /// waters. Uses reusable flat arrays to avoid allocations. Null if no route.</summary>
    List<int> SearchSea(int start, int goal, Realm barred)
    {
        if (start == goal) return new List<int>();
        if (navWater[start] != navWater[goal]) return null;
        int stamp = ++searchStamp;
        if (stamp == int.MaxValue) { Array.Clear(visited, 0, visited.Length); stamp = searchStamp = 1; }
        double penalty = 10.0 * navRows * navCols;
        bool checkBarred = barred != Realm.Open && realms != null;
        double ratio = navStep / step;
        visited[start] = stamp;
        gScore[start] = 0;
        var open = new Heap();
        int gc = goal % navCols, gr = goal / navCols;
        double Estimate(int c, int r) => Math.Sqrt((c - gc) * (c - gc) + (r - gr) * (r - gr));
        open.Enqueue(start, Estimate(start % navCols, start / navCols));
        while (open.Count > 0)
        {
            var (at, f) = open.DequeueWithCost();
            if (at == goal)
            {
                var cells = new List<int>();
                for (int i = goal; i != start; i = cameFrom[i]) cells.Add(i);
                cells.Reverse();
                return cells;
            }
            int c = at % navCols, r = at / navCols;
            double curG = gScore[at];
            if (f > curG + Estimate(c, r) + 1e-9) continue;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nc = c + dc, nr = r + dr;
                    if (!NavInside(nc, nr)) continue;
                    int n = nr * navCols + nc;
                    byte cl = clearance[n];
                    if (cl == 0) continue;
                    // A diagonal move passes the corner of the two squares beside it, so both must be navigable.
                    if (dr != 0 && dc != 0)
                    {
                        byte s1 = clearance[r * navCols + nc], s2 = clearance[nr * navCols + c];
                        if (s1 == 0 || s2 == 0) continue;
                        if (s1 < cl) cl = s1;
                        if (s2 < cl) cl = s2;
                    }
                    double move = dr != 0 && dc != 0 ? 1.41421356 : 1.0;
                    double g = curG + move * (1.0 + ClearancePenalty[cl]);
                    if (checkBarred)
                    {
                        int cc = Math.Clamp((int)((nc + 0.5) * ratio), 0, cols - 1);
                        int cr = Math.Clamp((int)((nr + 0.5) * ratio), 0, rows - 1);
                        if (Barred(cr * cols + cc, barred)) g += penalty;
                    }
                    if (visited[n] == stamp && gScore[n] <= g) continue;
                    visited[n] = stamp;
                    gScore[n] = g;
                    cameFrom[n] = at;
                    open.Enqueue(n, g + Estimate(nc, nr));
                }
        }
        return null;
    }

    /// <summary>A* over all squares of the coarse mask for an aircraft, eight ways, with straight-line distance as the
    /// estimate. Entering a barred square costs more than any route of open squares across the whole map. Null if no route.</summary>
    List<int> SearchAir(int start, int goal, Realm barred)
    {
        double penalty = 2.0 * rows * cols;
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
                for (int i = goal; i != start; i = from[i]) cells.Add(i);
                cells.Reverse();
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
                    double g = cost[at] + (dr != 0 && dc != 0 ? 1.41421356 : 1) + (Barred(n, barred) ? penalty : 0);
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
