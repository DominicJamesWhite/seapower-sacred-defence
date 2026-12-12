using System;
using System.Collections.Generic;
using System.Linq;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// Standing orders in the game's Formation Manager:
/// <list type="bullet">
/// <item>Each of the player's forces has its task at the right of its row, a button that opens its menu, with the place or
/// ship and the patrol's radius and days on station. Hold is grey. An order that cannot be carried out is red.</item>
/// <item>A bar along the bottom sets the limits at which every force goes home.</item>
/// </list>
/// The rows are the game's own, found in its window each second and added to. If a game update changes them, the column may
/// be missing. The menu and the map still work.
/// </summary>
static class StandingColumn
{
    const float CellWidth = 170, TaskWidth = 58, WidestWindow = 480;

    static readonly Color Dark = Color.FromRgb(0x24, 0x26, 0x29), Face = Color.FromRgb(0x3f, 0x41, 0x47), Grey = Color.FromRgb(0x94, 0x9a, 0xa1),
        Light = Color.FromRgb(0xd7, 0xd7, 0xd7), White = Color.FromRgb(0xff, 0xff, 0xff), Red = Color.FromRgb(0xe0, 0x6a, 0x5c);

    sealed class Cell
    {
        public Grid Box;
        public string Shown;
    }

    static readonly Dictionary<Grid, Cell> cells = new();
    static FormationManagerView view;
    static TextBlock[] figures;
    static bool failed;

    static Campaign C => Session.Commands?.Campaign;

    /// <summary>Every second of a campaign's mission, and after each order.</summary>
    internal static void Refresh()
    {
        if (failed || C == null || MainGameView.Instance == null) return;
        try
        {
            if (view == null || !view.IsLoaded || Parent<SeapowerUI.Window>(view) == null)
            {
                var now = Find<FormationManagerView>(MainGameView.Instance);
                // The same one opened again keeps its bar.
                if (now != null && now != view) (view, figures) = (now, null);
            }
            if (view == null || !view.IsLoaded) return;
            if (figures == null) AddBar();
            if (figures != null)
            {
                var limits = StandingMenu.Limits(C, null);
                for (int i = 0; i < figures.Length; i++) figures[i].Text = limits[i].fleet <= 0 ? "Off" : $"{limits[i].fleet * 100:0}";
            }
            var rows = new List<Grid>();
            Rows(view, rows);
            // A row on a tab not in view keeps its cell.
            foreach (var gone in cells.Keys.Where(g => !g.IsLoaded).ToList()) cells.Remove(gone);
            var forces = StandingMenu.Forces();
            foreach (var row in rows) Show(row, forces);
        }
        catch (Exception e)
        {
            failed = true;
            Entry.Log.LogError($"Standing orders in the Formation Manager: {e}");
        }
    }

    internal static void Drop()
    {
        cells.Clear();
        (view, figures, failed) = (null, null, false);
    }

    // ---------- Finding the game's parts ----------

    static T Find<T>(Visual root) where T : Visual
    {
        if (root is T t) return t;
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
            if (VisualTreeHelper.GetChild(root, i) is Visual child && Find<T>(child) is T found) return found;
        return null;
    }

    static T Parent<T>(Visual of) where T : class
    {
        for (object at = VisualTreeHelper.GetParent(of); at is Visual v; at = VisualTreeHelper.GetParent(v))
            if (at is T t) return t;
        return null;
    }

    static ObjectBase UnitOf(object row) => row is UnitFormation f ? f.LeaderStation?.UnitObject : row as ObjectBase;

    /// <summary>The rows of formations and of units in none.</summary>
    static void Rows(Visual root, List<Grid> found)
    {
        if (root is FrameworkElement { DataContext: Station }) return;
        if (root is Grid g && (cells.ContainsKey(g) || IsRow(g))) { found.Add(g); return; }
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
            if (VisualTreeHelper.GetChild(root, i) is Visual child) Rows(child, found);
    }

    /// <summary>Whether a grid is a row: one with a unit's name in its second column.</summary>
    static bool IsRow(Grid g)
    {
        int columns = g.DataContext is UnitFormation ? 4 : g.DataContext is ObjectBase ? 3 : 0;
        if (columns == 0 || g.ColumnDefinitions.Count != columns) return false;
        for (int i = 0; i < g.Children.Count; i++)
            if (g.Children[i] is TextBlock t && Grid.GetColumn(t) == 1) return true;
        return false;
    }

    // ---------- The column ----------

    static void Show(Grid row, List<StandingMenu.Force> forces)
    {
        int? id = BattleWatcher.IdOf(UnitOf(row.DataContext));
        var f = id == null ? null : forces.FirstOrDefault(x => x.Ids.Contains(id.Value));
        cells.TryGetValue(row, out var cell);
        if (f == null)
        {
            if (cell != null) (cell.Box.Visibility, cell.Shown) = (Visibility.Collapsed, null);
            return;
        }
        if (cell == null)
        {
            var box = new Grid { Width = CellWidth, VerticalAlignment = VerticalAlignment.Center };
            box.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(TaskWidth) });
            box.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(box, row.ColumnDefinitions.Count - 1);
            Grid.SetRowSpan(box, 2);
            row.Children.Add(box);
            cells[row] = cell = new Cell { Box = box };
        }
        var (place, figure, bad) = Describe(f);
        string shown = $"{f.Lead}|{f.Task}|{place}|{figure}|{bad}";
        if (shown == cell.Shown) return;
        cell.Shown = shown;
        cell.Box.Visibility = Visibility.Visible;
        cell.Box.Children.Clear();
        int lead = f.Lead;
        var task = JumpDisplay.Plain(JumpDisplay.Text(f.Task.ToString(), bad ? Red : f.Task == StandingTask.Hold ? Grey : White), Face, () => StandingMenu.Open(lead));
        task.Margin = new Thickness(0);
        task.VerticalAlignment = VerticalAlignment.Center;
        cell.Box.Children.Add(task);
        var text = new StackPanel { Margin = new Thickness(6, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center };
        if (place.Length > 0) text.Children.Add(JumpDisplay.Text(place, bad ? Red : Light, 11));
        if (figure.Length > 0) text.Children.Add(JumpDisplay.Text(figure, bad ? Red : Grey, 11));
        Grid.SetColumn(text, 1);
        cell.Box.Children.Add(text);
    }

    /// <summary>The place or ship of a force's order, its figures, and whether it cannot be carried out.</summary>
    static (string place, string figure, bool bad) Describe(StandingMenu.Force f)
    {
        var o = f.Orders;
        var s = C.StateOf(f.Ships);
        return f.Task switch
        {
            StandingTask.Patrol => (C.Theatre.Zones[C.Theatre.AreaAt(o.X, o.Y)],
                $"{o.RadiusKm / Tuning.KmPerNauticalMile:0} nm" + (double.IsNaN(s.Days) ? "" : $"  {s.Days:0.#} d"), s.Failed),
            StandingTask.Escort => ((s.Failed ? "✕ " : "") + (s.Charge == null ? "" : StandingMenu.NameOf(s.Charge)), "", s.Failed),
            StandingTask.Cover => (C.SiteById(o.SiteId)?.Name ?? "",
                $"{o.CoverKm / Tuning.KmPerNauticalMile:0} nm" + (double.IsNaN(s.Days) ? "" : $"  {s.Days:0.#} d"), s.Failed),
            _ => ("", "", false),
        };
    }

    // ---------- The fleet's limits ----------

    /// <summary>Adds the bar below the part of the window that scrolls, as a row of its own.</summary>
    static void AddBar()
    {
        var window = Parent<SeapowerUI.Window>(view);
        var scroller = Parent<ScrollViewer>(view);
        if (window == null || scroller == null || Parent<Grid>(scroller) is not Grid grid || grid.RowDefinitions.Count != 2) return;
        // The window is as wide as what is in it, up to its widest.
        if (window.MaxWidth < WidestWindow) window.MaxWidth = WidestWindow;
        var bar = new StackPanel { Orientation = Orientation.Horizontal };
        var title = JumpDisplay.Text("Home %", Light, 11);
        title.Margin = new Thickness(0, 0, 8, 0);
        bar.Children.Add(title);
        var made = new TextBlock[3];
        var names = StandingMenu.Limits(C, null);
        for (int i = 0; i < made.Length; i++)
        {
            var one = new StackPanel { Margin = new Thickness(0, 0, 10, 0) };
            var name = JumpDisplay.Text(names[i].name, Grey, 10);
            name.HorizontalAlignment = HorizontalAlignment.Center;
            one.Children.Add(name);
            made[i] = JumpDisplay.Text("", White, 13, true);
            made[i].Width = 32;
            made[i].TextAlignment = TextAlignment.Center;
            var line = new StackPanel { Orientation = Orientation.Horizontal };
            line.Children.Add(Step("−", i, -0.05));
            line.Children.Add(made[i]);
            line.Children.Add(Step("+", i, 0.05));
            one.Children.Add(line);
            bar.Children.Add(one);
        }
        var box = new Border { Background = new SolidColorBrush(Dark), Padding = new Thickness(6, 3, 6, 3), Child = bar };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(box, grid.RowDefinitions.Count - 1);
        Grid.SetColumnSpan(box, Math.Max(1, grid.ColumnDefinitions.Count));
        grid.Children.Add(box);
        figures = made;
    }

    static Button Step(string text, int which, double by)
    {
        var b = JumpDisplay.Plain(JumpDisplay.Text(text, Light, 13, true), Face, () => StandingMenu.StepFleet(which, by));
        b.Margin = new Thickness(0);
        return b;
    }
}
