using System;
using System.Collections.Generic;

namespace SacredDefence;

/// <summary>Whose land or territorial sea a map square is, from the player's side.</summary>
public enum Waters : byte { None, OwnLand, EnemyLand, OwnSea, EnemySea }

/// <summary>
/// Each side's land and 12 nm territorial sea on a real place, as shapes to tint on the map. The squares come from the
/// place's mask (tools/places.py). Sea within 12 nm of both sides goes to the side with the nearer coast, which is the
/// median line of the UN Convention on the Law of the Sea, Article 15.
/// <para>
/// The game's map fills a polygon with no holes, so each side's squares are cut into strips. A strip is a run of squares
/// in one row, joined to the run in the row above while each run meets only the other. Strips that touch share their
/// corners exactly, so no gap or overlap shows between them.
/// </para>
/// <para>
/// The mask ends at the place's box, which cuts through land and sea in straight lines, and a side's land ends where other
/// land begins, often along a straight outline. The tint fades out over the last FadeKm before either, in FadeSteps
/// steps, so it does not end in a hard line. Coasts and the 12 nm line stay sharp.
/// </para>
/// </summary>
public static class Territory
{
    /// <summary>One shape: whose it is, and its corners in km on the place's map.</summary>
    public sealed class Shape
    {
        public Waters Waters;
        /// <summary>How strongly to tint it, from above 0 to 1: less near the edge of the place's box.</summary>
        public double Strength = 1;
        public List<(double x, double y)> Corners = new List<(double x, double y)>();
    }

    /// <summary>The squares of a place, row by row from the south, with the player's coast as chosen; null if the place
    /// has no mask with both sides on it.</summary>
    public static Waters[,] Squares(PlaceCells place)
    {
        var mask = place?.SidesMask;
        if (mask == null || mask.Length == 0) return null;
        int rows = mask.Length, cols = mask[0].Length;
        char ownLand = place.PlayerIsA ? 'A' : 'B', enemyLand = place.PlayerIsA ? 'B' : 'A';
        char ownSea = char.ToLowerInvariant(ownLand), enemySea = char.ToLowerInvariant(enemyLand);
        var squares = new Waters[rows, cols];
        var shared = new List<(int r, int c)>();
        var ownCoast = new List<(int r, int c)>();
        var enemyCoast = new List<(int r, int c)>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                char k = mask[r][c];
                squares[r, c] = k == ownLand ? Waters.OwnLand : k == enemyLand ? Waters.EnemyLand
                    : k == ownSea ? Waters.OwnSea : k == enemySea ? Waters.EnemySea : Waters.None;
                if (k == 'x') shared.Add((r, c));
                if ((k == ownLand || k == enemyLand) && Coast(mask, r, c))
                    (k == ownLand ? ownCoast : enemyCoast).Add((r, c));
            }
        foreach (var (r, c) in shared)
            squares[r, c] = Nearest(ownCoast, r, c) <= Nearest(enemyCoast, r, c) ? Waters.OwnSea : Waters.EnemySea;
        return squares;
    }

    /// <summary>A land square with sea, or other land, beside it on one of its four sides.</summary>
    static bool Coast(string[] mask, int r, int c)
    {
        char k = mask[r][c];
        foreach (var (dr, dc) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            int rr = r + dr, cc = c + dc;
            if (rr >= 0 && rr < mask.Length && cc >= 0 && cc < mask[rr].Length && mask[rr][cc] != k) return true;
        }
        return false;
    }

    static double Nearest(List<(int r, int c)> coast, int r, int c)
    {
        double best = double.MaxValue;
        foreach (var (cr, cc) in coast) best = Math.Min(best, (cr - r) * (cr - r) + (cc - c) * (cc - c));
        return best;
    }

    /// <summary>How far in from the edge of the place's box the tint fades, and in how many steps. Design choices: far
    /// enough to soften the edge, near enough to leave the place's middle at full strength.</summary>
    public const double FadeKm = 20;
    public const int FadeSteps = 5;

    /// <summary>Each square's distance, in squares, from the box's edge or the nearest square of other land ('#'),
    /// counting a diagonal step as one: a two-pass distance transform.</summary>
    static int[,] FromCut(string[] mask, int rows, int cols)
    {
        var d = new int[rows, cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                d[r, c] = c < mask[r].Length && mask[r][c] == '#' ? 0 : Math.Min(Math.Min(r, rows - 1 - r), Math.Min(c, cols - 1 - c));
        void Pass(int r, int c, int dr, int dc)
        {
            foreach (var (rr, cc) in new[] { (r + dr, c), (r, c + dc), (r + dr, c + dc), (r + dr, c - dc) })
                if (rr >= 0 && rr < rows && cc >= 0 && cc < cols) d[r, c] = Math.Min(d[r, c], d[rr, cc] + 1);
        }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) Pass(r, c, -1, -1);
        for (int r = rows - 1; r >= 0; r--)
            for (int c = cols - 1; c >= 0; c--) Pass(r, c, 1, 1);
        return d;
    }

    /// <summary>The fade step of a square from its distance to a cut: 0 next to it, up to FadeSteps, full strength, from
    /// FadeKm in.</summary>
    static int Step(int fromCut, double squareKm) => Math.Min(FadeSteps, (int)((fromCut + 0.5) * squareKm / (FadeKm / FadeSteps)));

    /// <summary>The shapes to tint on a place, in km on its map; empty if the place has no mask with both sides on it.</summary>
    public static List<Shape> Shapes(PlaceCells place)
    {
        var shapes = new List<Shape>();
        var squares = Squares(place);
        if (squares == null) return shapes;
        double step = place.MaskKm;
        int rows = squares.GetLength(0), cols = squares.GetLength(1);

        // Runs of one kind and fade step in each row, as first column and the column after the last. The kind carries the
        // step, so strips join only runs that match in both.
        var fromCut = FromCut(place.SidesMask, rows, cols);
        int Kind(int r, int c) => squares[r, c] == Waters.None ? 0 : (int)squares[r, c] * (FadeSteps + 1) + Step(fromCut[r, c], step);
        var runs = new List<(int c0, int c1, int w)>[rows];
        for (int r = 0; r < rows; r++)
        {
            runs[r] = new List<(int c0, int c1, int w)>();
            for (int c = 0; c < cols;)
            {
                int w = Kind(r, c);
                int end = c + 1;
                while (end < cols && Kind(r, end) == w) end++;
                if (w != 0) runs[r].Add((c, end, w));
                c = end;
            }
        }

        // Each strip is a list of runs in rows one above another. A run joins the strip of the run below it when each
        // of the two meets no other run of its kind across the row between them.
        var strips = new List<(int row, List<(int c0, int c1)> runs, int w)>();
        int[] below = Array.Empty<int>();
        for (int r = 0; r < rows; r++)
        {
            var here = new int[runs[r].Count];
            for (int i = 0; i < runs[r].Count; i++)
            {
                var run = runs[r][i];
                int join = -1, met = 0;
                if (r > 0)
                    for (int j = 0; j < runs[r - 1].Count; j++)
                        if (Meet(run, runs[r - 1][j])) { join = j; met++; }
                if (met == 1 && runs[r].FindAll(o => Meet(o, runs[r - 1][join])).Count == 1)
                {
                    here[i] = below[join];
                    strips[here[i]].runs.Add((run.c0, run.c1));
                }
                else
                {
                    here[i] = strips.Count;
                    strips.Add((r, new List<(int c0, int c1)> { (run.c0, run.c1) }, run.w));
                }
            }
            below = here;
        }

        foreach (var (row, list, w) in strips)
        {
            var shape = new Shape { Waters = (Waters)(w / (FadeSteps + 1)), Strength = (w % (FadeSteps + 1) + 1.0) / (FadeSteps + 1) };
            var k = shape.Corners;
            // Up the east side, then back down the west side. Edges along a row carry a corner at every column, so a
            // strip above or below that starts part way along meets a corner of this one, not the middle of an edge.
            for (int i = 0; i < list.Count; i++)
            {
                int y0 = row + i, y1 = row + i + 1, east = list[i].c1;
                if (i > 0) Along(k, list[i - 1].c1, east, y0, step);
                Add(k, east, y0, step);
                Add(k, east, y1, step);
            }
            Along(k, list[list.Count - 1].c1, list[list.Count - 1].c0, row + list.Count, step);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                int y0 = row + i, y1 = row + i + 1, west = list[i].c0;
                if (i < list.Count - 1) Along(k, list[i + 1].c0, west, y1, step);
                Add(k, west, y1, step);
                Add(k, west, y0, step);
            }
            Along(k, list[0].c0, list[0].c1, row, step);
            if (k.Count > 1 && k[k.Count - 1] == k[0]) k.RemoveAt(k.Count - 1);
            shapes.Add(shape);
        }
        return shapes;
    }

    /// <summary>Two runs of one kind in rows next to each other that share at least one column.</summary>
    static bool Meet((int c0, int c1, int w) a, (int c0, int c1, int w) b) => a.w == b.w && a.c0 < b.c1 && b.c0 < a.c1;

    /// <summary>The corners along a row edge from one column to another, both ends left out.</summary>
    static void Along(List<(double x, double y)> k, int from, int to, int y, double step)
    {
        int dir = Math.Sign(to - from);
        for (int c = from + dir; c != to; c += dir) Add(k, c, y, step);
    }

    static void Add(List<(double x, double y)> k, int c, int r, double step)
    {
        var p = (c * step, r * step);
        if (k.Count == 0 || k[k.Count - 1] != p) k.Add(p);
    }
}
