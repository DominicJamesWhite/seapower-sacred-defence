using System;
using System.Collections.Generic;
using System.Linq;
using Noesis;

namespace SacredDefence.Mod;

/// <summary>
/// The one style the mod's areas and sites share on the map, kept clear of the game's own unit symbols (NTDS):
/// <list type="bullet">
/// <item>No circle, diamond or square round anything, and no letter inside a mark: those are the game's unit shapes and
/// weapon letters. An area is a thin irregular outline: solid for a real place, dashed for an estimate or a rule.</item>
/// <item>The type is a small line picture with no frame: an anchor, a crane, a refinery and so on.</item>
/// <item>Colour is the game's: blue for the player's, red for the enemy's, green for civilian and neutral. No yellow,
/// which the game keeps for unknown contacts.</item>
/// <item>State is marks in the feature's own colour: up to three short damage bars, a double edge for a warning, a long
/// slash when out of action.</item>
/// <item>Text sits beside the mark: the name, and under it a value. Numbers only, never sentences.</item>
/// </list>
/// </summary>
static class MapMarks
{
    internal static readonly Color Own = ShipyardModel.OwnColour, Enemy = ShipyardModel.EnemyColour,
        Neutral = Color.FromRgb(0x5c, 0xc8, 0x6e), Name = Color.FromRgb(0xe6, 0xea, 0xee), Value = Color.FromRgb(0xa8, 0xb2, 0xbc),
        Back = Color.FromArgb(0xb0, 0x10, 0x16, 0x1c), Chosen = Color.FromRgb(0xff, 0xff, 0xff);

    /// <summary>The radii of an outline's ten corners, against its size: uneven, so it reads as a drawn area, never as a
    /// circle. A design choice.</summary>
    static readonly double[] Corners = { 1, 0.86, 0.97, 0.8, 1, 0.9, 0.83, 1, 0.88, 0.95 };

    /// <summary>An irregular ten-sided outline about 2 × radius across, its middle at (radius, radius).</summary>
    internal static Path Outline(double radius, Color colour, bool dashed, double thickness = 1.4)
    {
        var pts = Corners.Select((k, i) =>
        {
            double a = 2 * Math.PI * i / Corners.Length - Math.PI / 2;
            return (radius + radius * k * Math.Cos(a), radius + radius * k * Math.Sin(a));
        }).ToList();
        string data = "M" + string.Join(" L", pts.Select(p => FormattableString.Invariant($"{p.Item1:0.#},{p.Item2:0.#}"))) + " Z";
        var path = new Path
        {
            Data = Geometry.Parse(data), Stroke = new SolidColorBrush(colour), StrokeThickness = (float)thickness,
            Width = (float)(2 * radius), Height = (float)(2 * radius), IsHitTestVisible = false,
        };
        if (dashed) path.StrokeDashArray = "3 2";
        return path;
    }

    /// <summary>The line pictures, each drawn in a 14 by 14 box.</summary>
    static readonly Dictionary<string, string> Pictures = new()
    {
        ["anchor"] = "M7,1.5 A1.5,1.5 0 1 1 7,4.5 A1.5,1.5 0 1 1 7,1.5 M7,4.5 L7,13 M2,9 C3,13 11,13 12,9 M4,6.5 L10,6.5",
        ["crane"] = "M3,13 L3,2 L13,2 M11,2 L11,7 M1,13 L6,13",
        ["berths"] = "M1,12 L13,12 M3,12 L3,7 M7,12 L7,7 M11,12 L11,7",
        ["refinery"] = "M2,13 L2,5 L5,5 L5,13 M7,13 L7,8 L12,8 L12,13 M1,13 L13,13 M3.5,5 L3.5,2",
        ["terminal"] = "M1,10 L13,10 M4,10 L4,13 M10,10 L10,13 M3,7 L11,7 L10,4 L4,4 Z",
        ["fuel"] = "M1,5 C1,3 6,3 6,5 L6,12 C6,14 1,14 1,12 Z M8,5 C8,3 13,3 13,5 L13,12 C13,14 8,14 8,12 Z",
        ["field"] = "M7,1 L3,13 M7,1 L11,13 M4.5,9 L9.5,9 M5.5,5 L8.5,5",
        ["industry"] = "M1,13 L1,7 L5,4 L5,7 L9,4 L9,7 L13,4 L13,13 Z",
        ["power"] = "M8,1 L3,8 L7,8 L5,13 L11,5 L7,5 Z",
        ["water"] = "M7,1 C10,6 11,8 11,10 A4,4 0 0 1 3,10 C3,8 4,6 7,1 Z",
        ["city"] = "M1,13 L1,6 L4,6 L4,13 M5,13 L5,2 L9,2 L9,13 M10,13 L10,8 L13,8 L13,13",
        ["link"] = "M1,10 L13,10 M1,10 C4,4 10,4 13,10 M4,10 L4,7 M10,10 L10,7",
        ["entry"] = "M1,5 L12,5 M9,2 L12,5 L9,8 M13,10 L2,10 M5,7 L2,10 L5,13",
    };

    internal static string PictureOf(SiteKind kind) => kind switch
    {
        SiteKind.Terminal => "terminal", SiteKind.Port => "crane", SiteKind.Refinery => "refinery", SiteKind.Fuel => "fuel",
        SiteKind.Field => "field", SiteKind.Industry => "industry", SiteKind.Power => "power", SiteKind.Water => "water",
        SiteKind.City => "city", SiteKind.Link => "link", _ => "industry",
    };

    /// <summary>A line picture, 14 by 14 at size 14.</summary>
    internal static Path Picture(string name, Color colour, float size = 14) => new Path
    {
        Data = Geometry.Parse(Pictures[name]), Stroke = new SolidColorBrush(colour), StrokeThickness = 1.4f,
        Width = size, Height = size, Stretch = Stretch.Uniform, IsHitTestVisible = false,
        StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
    };

    /// <summary>A name, and under it a value if there is one, on a faint dark ground so it reads over land and sea.</summary>
    internal static FrameworkElement Label(string name, string value)
    {
        var stack = new StackPanel();
        stack.Children.Add(JumpDisplay.Text(name, Name, 11, true));
        if (!string.IsNullOrEmpty(value)) stack.Children.Add(JumpDisplay.Text(value, Value, 10));
        return new Border { Background = new SolidColorBrush(Back), Padding = new Thickness(3, 0, 3, 1), Child = stack, IsHitTestVisible = false };
    }

    /// <summary>Damage in steps: no mark when unharmed, then one, two or three short bars filled for each third lost.</summary>
    internal static FrameworkElement Damage(double health, Color colour)
    {
        double lost = 1 - Math.Clamp(health, 0, 1);
        int filled = lost <= 0.005 ? 0 : (int)Math.Ceiling(lost * 3 - 1e-9);
        if (filled == 0) return null;
        var row = new StackPanel { Orientation = Orientation.Horizontal, IsHitTestVisible = false };
        for (int i = 0; i < 3; i++)
            row.Children.Add(new Rectangle
            {
                Width = 6, Height = 3, Margin = new Thickness(0, 0, 2, 0), Stroke = new SolidColorBrush(colour), StrokeThickness = 1,
                Fill = i < filled ? new SolidColorBrush(colour) : null,
            });
        return row;
    }

    /// <summary>A long slash across a mark of some size: out of action.</summary>
    internal static Line Slash(double size, Color colour) => new Line
    {
        X1 = 0, Y1 = (float)size, X2 = (float)size, Y2 = 0, Stroke = new SolidColorBrush(colour), StrokeThickness = 2,
        IsHitTestVisible = false,
    };

    /// <summary>Calls or ships a day, as text: whole numbers from 10, one place below.</summary>
    internal static string PerDay(double perDay) =>
        perDay >= 10 ? $"{perDay:0} a day" : perDay >= 0.05 ? $"{perDay:0.0} a day" : "none";
}
