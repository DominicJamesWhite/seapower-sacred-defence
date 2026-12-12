using System;
using System.Collections.Generic;

namespace SacredDefence;

/// <summary>Whose land or territorial sea a map square is: the defender's or the attacker's.</summary>
public enum Waters : byte { None, DefenderLand, AttackerLand, DefenderSea, AttackerSea }

/// <summary>
/// Each side's land and 12 nm territorial sea on a real place, as shapes to tint on the map. The squares come from the
/// place's wider mask (tools/places.py), which runs on past the place's box so the countries end at their own borders.
/// Sea within 12 nm of both sides goes to the side with the nearer coast, which is the
/// median line of the UN Convention on the Law of the Sea, Article 15.
/// <para>
/// The game's map fills a polygon with no holes, so each side's squares are cut into strips. A strip is a run of squares
/// in one row, joined to the run in the row above while each run meets only the other. Strips that touch share their
/// corners exactly, so no gap or overlap shows between them.
/// </para>
/// </summary>
public static class Territory
{
    /// <summary>One shape: whose it is, and its corners in km on the place's map.</summary>
    public sealed class Shape
    {
        public Waters Waters;
        public List<(double x, double y)> Corners = new List<(double x, double y)>();
    }

    /// <summary>The squares of a place, row by row from the south, with the defender's coast as chosen; null if the place
    /// has no mask with both sides on it.</summary>
    public static Waters[,] Squares(PlaceCells place)
    {
        var mask = place?.TintMask ?? place?.SidesMask;
        if (mask == null || mask.Length == 0) return null;
        int rows = mask.Length, cols = mask[0].Length;
        char defenderLand = place.PlayerIsA ? 'A' : 'B', attackerLand = place.PlayerIsA ? 'B' : 'A';
        char defenderSea = char.ToLowerInvariant(defenderLand), attackerSea = char.ToLowerInvariant(attackerLand);
        var squares = new Waters[rows, cols];
        var shared = new List<(int r, int c)>();
        var defenderCoast = new List<(int r, int c)>();
        var attackerCoast = new List<(int r, int c)>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                char k = mask[r][c];
                squares[r, c] = k == defenderLand ? Waters.DefenderLand : k == attackerLand ? Waters.AttackerLand
                    : k == defenderSea ? Waters.DefenderSea : k == attackerSea ? Waters.AttackerSea : Waters.None;
                if (k == 'x') shared.Add((r, c));
                if ((k == defenderLand || k == attackerLand) && Coast(mask, r, c))
                    (k == defenderLand ? defenderCoast : attackerCoast).Add((r, c));
            }
        foreach (var (r, c) in shared)
            squares[r, c] = Nearest(defenderCoast, r, c) <= Nearest(attackerCoast, r, c) ? Waters.DefenderSea : Waters.AttackerSea;
        return squares;
    }

    /// <summary>True if a point, in km on the place's map, is on the defender's land, or the attacker's. It reads the same
    /// squares as the tint, so the land tinted as a side's is exactly the land where its shore sites may stand.</summary>
    public static bool IsLandOf(PlaceCells place, bool defender, double x, double y)
    {
        var mask = place?.TintMask ?? place?.SidesMask;
        if (mask == null) return false;
        int pad = place.TintMask != null ? place.TintPad : 0;
        int c = (int)Math.Floor(x / place.MaskKm) + pad, r = (int)Math.Floor(y / place.MaskKm) + pad;
        return r >= 0 && r < mask.Length && c >= 0 && c < mask[r].Length && mask[r][c] == (place.PlayerIsA == defender ? 'A' : 'B');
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

    /// <summary>The shapes to tint on a place, in km on its map; empty if the place has no mask with both sides on it.</summary>
    public static List<Shape> Shapes(PlaceCells place)
    {
        var shapes = new List<Shape>();
        var squares = Squares(place);
        if (squares == null) return shapes;
        double step = place.MaskKm;
        int rows = squares.GetLength(0), cols = squares.GetLength(1);
        // The wider mask starts TintPad squares south and west of the place's own.
        int pad = place.TintMask != null ? place.TintPad : 0;

        // Runs of one kind in each row, as first column and the column after the last.
        var runs = new List<(int c0, int c1, Waters w)>[rows];
        for (int r = 0; r < rows; r++)
        {
            runs[r] = new List<(int c0, int c1, Waters w)>();
            for (int c = 0; c < cols;)
            {
                var w = squares[r, c];
                int end = c + 1;
                while (end < cols && squares[r, end] == w) end++;
                if (w != Waters.None) runs[r].Add((c, end, w));
                c = end;
            }
        }

        // Each strip is a list of runs in rows one above another. A run joins the strip of the run below it when each
        // of the two meets no other run of its kind across the row between them.
        var strips = new List<(int row, List<(int c0, int c1)> runs, Waters w)>();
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
            var shape = new Shape { Waters = w };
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
            if (pad > 0)
                for (int i = 0; i < k.Count; i++) k[i] = (k[i].x - pad * step, k[i].y - pad * step);
            shapes.Add(shape);
        }
        return shapes;
    }

    /// <summary>Two runs of one kind in rows next to each other that share at least one column.</summary>
    static bool Meet((int c0, int c1, Waters w) a, (int c0, int c1, Waters w) b) => a.w == b.w && a.c0 < b.c1 && b.c0 < a.c1;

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
