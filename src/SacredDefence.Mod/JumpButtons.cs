using System;
using System.Linq;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// Three buttons on the game's time panel, in a row under its speed buttons, that jump time ahead by 24 hours, a week or
/// a campaign month of 30 days: see BattleWatcher.Jump. Only in the campaign mission.
/// <list type="bullet">
/// <item>The row spans the speed buttons' columns, with the panel's 5-pixel gap under it, and the buttons take the
/// panel's own button style.</item>
/// <item>In war the buttons are disabled while the two sides are in contact, when a jump would stop at once.</item>
/// </list>
/// </summary>
static class JumpButtons
{
    /// <summary>The name of the grid of the game's time panel, from its TimeCompressionView.xaml.</summary>
    const string PanelName = "TimeCompressionControls";
    static readonly int[] Hours = { 24, 168, 720 };

    static Grid attachedTo;
    static UniformGrid row;
    static Button[] buttons;
    /// <summary>The bar under each button.</summary>
    static Rectangle[] bars;
    /// <summary>Whether the lamps have been held to the buttons' width.</summary>
    static bool fitted;

    /// <summary>Called once a second while the campaign mission runs: adds the buttons to the time panel, which the game
    /// may build again, and shows them only while a jump is possible.</summary>
    internal static void Tick()
    {
        var view = MainGameView.Instance;
        if (view == null) return;
        if (attachedTo == null || !IsIn(attachedTo, view))
        {
            if (!(Find(view, PanelName) is Grid panel)) return;
            try { Attach(panel); }
            catch (Exception e) { Entry.Log.LogError($"Jump buttons: {e}"); return; }
        }
        var shown = BattleWatcher.CanJump ? Visibility.Visible : Visibility.Collapsed;
        if (row.Visibility != shown) row.Visibility = shown;
        if (!fitted && row.ActualWidth > 0)
        {
            // Taken once, before any lamp is lit.
            JumpDisplay.Fit(row.ActualWidth);
            fitted = true;
        }
        bool contact = BattleWatcher.InContactNow;
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].IsEnabled == !contact) continue;
            buttons[i].IsEnabled = !contact;
            buttons[i].ToolTip = contact ? "In contact" : $"Jump {Hours[i]} hours";
        }
    }

    static void Attach(Grid panel)
    {
        // The speed buttons sit on row 3, between the panel's 5-pixel margins in columns 0 and the last.
        var style = panel.Children.OfType<Button>().FirstOrDefault(b => Grid.GetRow(b) == 3)?.Style;
        int rows = panel.RowDefinitions.Count;
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(5) });
        row = new UniformGrid { Rows = 1, Columns = Hours.Length };
        buttons = new Button[Hours.Length];
        bars = new Rectangle[Hours.Length];
        for (int i = 0; i < Hours.Length; i++)
        {
            int hours = Hours[i];
            var b = new Button
            {
                Focusable = false, Content = $"+{hours}h", ToolTip = $"Jump {hours} hours",
                Padding = new Thickness(4, 2.5f, 4, 2.5f),
            };
            ToolTipService.SetShowOnDisabled(b, true);
            if (style != null) b.Style = style;
            b.Click += (s, e) =>
            {
                try { BattleWatcher.Instance?.Jump(hours); }
                catch (Exception ex) { Entry.Log.LogError($"Time jump: {ex}"); }
            };
            buttons[i] = b;
            bars[i] = new Rectangle { Height = 3, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, IsHitTestVisible = false, Visibility = Visibility.Collapsed };
            var cell = new Grid { Margin = new Thickness(i == 0 ? 0 : 2.5f, 0, i == Hours.Length - 1 ? 0 : 2.5f, 0) };
            cell.Children.Add(b);
            cell.Children.Add(bars[i]);
            row.Children.Add(cell);
        }
        Grid.SetRow(row, rows);
        Grid.SetColumn(row, 1);
        Grid.SetColumnSpan(row, Math.Max(1, panel.ColumnDefinitions.Count - 2));
        panel.Children.Add(row);
        // The jump's lamps, under the buttons.
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var lamps = JumpDisplay.Lamps();
        Grid.SetRow(lamps, rows + 2);
        Grid.SetColumn(lamps, 1);
        Grid.SetColumnSpan(lamps, Math.Max(1, panel.ColumnDefinitions.Count - 2));
        panel.Children.Add(lamps);
        attachedTo = panel;
        fitted = false;
    }

    /// <summary>Shows how much of the last jump was run, under its button.</summary>
    internal static void ShowRun(int hours, double share, bool whole)
    {
        if (bars == null) return;
        for (int i = 0; i < Hours.Length; i++)
        {
            bars[i].Visibility = Hours[i] == hours ? Visibility.Visible : Visibility.Collapsed;
            bars[i].Width = (float)Math.Max(3, buttons[i].ActualWidth * Math.Clamp(share, 0, 1));
            bars[i].Fill = new SolidColorBrush(whole ? Color.FromRgb(0x63, 0xb9, 0x70) : Color.FromRgb(0xc0, 0x4a, 0x3c));
        }
    }

    /// <summary>The element of a name anywhere in a visual tree, templates included.</summary>
    static FrameworkElement Find(Visual root, string name)
    {
        if (root is FrameworkElement f && f.Name == name) return f;
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
            if (VisualTreeHelper.GetChild(root, i) is Visual child && Find(child, name) is FrameworkElement found)
                return found;
        return null;
    }

    /// <summary>Whether an element is still in a view's visual tree.</summary>
    static bool IsIn(Visual element, Visual root)
    {
        for (DependencyObject at = element; at != null; at = VisualTreeHelper.GetParent(at as Visual))
            if (at == root) return true;
        return false;
    }

    /// <summary>Forgets the buttons when the mission closes.</summary>
    internal static void Drop()
    {
        attachedTo = null;
        row = null;
        buttons = null;
        bars = null;
    }
}
