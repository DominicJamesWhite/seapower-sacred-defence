using System;
using System.Linq;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// A button on the game's time panel, after its fast-forward button, that skips the rest of a month of peace: see
/// BattleWatcher.SkipMonth. Only in the campaign mission, and shown only in peace.
/// <list type="bullet">
/// <item>It takes a column of its own in the panel's grid, with the panel's 5-pixel gaps, and the panel's own button
/// style, as the speed buttons do.</item>
/// <item>Its icon is the speed buttons' drawn arrows ending at a bar, as a media player's skip-to-end button.</item>
/// </list>
/// </summary>
static class SkipButton
{
    /// <summary>The name of the grid of the game's time panel, from its TimeCompressionView.xaml.</summary>
    const string PanelName = "TimeCompressionControls";
    const string Icon = "M 0 0 L 6 6 L 0 12 L 0 0 M 6 0 L 12 6 L 6 12 L 6 0 M 13 0 L 15 0 L 15 12 L 13 12 L 13 0";

    static Grid attachedTo;
    static Button button;

    /// <summary>Called once a second while the campaign mission runs: adds the button to the time panel, which the game may
    /// build again, and shows it only while a skip is possible.</summary>
    internal static void Tick()
    {
        var view = MainGameView.Instance;
        if (view == null) return;
        if (attachedTo == null || !IsIn(attachedTo, view))
        {
            if (!(Find(view, PanelName) is Grid panel)) return;
            try { Attach(panel); }
            catch (Exception e) { Entry.Log.LogError($"Skip button: {e}"); return; }
        }
        var shown = BattleWatcher.CanSkip ? Visibility.Visible : Visibility.Collapsed;
        if (button.Visibility != shown) button.Visibility = shown;
    }

    static void Attach(Grid panel)
    {
        // The speed buttons sit on row 3 with a 5-pixel column after each; the clock on row 1 spans them all.
        int columns = panel.ColumnDefinitions.Count;
        var row = panel.Children.OfType<Button>().FirstOrDefault(b => Grid.GetRow(b) == 3);
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
        foreach (var child in panel.Children.OfType<UIElement>().ToList())
        {
            int span = Grid.GetColumnSpan(child);
            if (span > 1 && Grid.GetColumn(child) + span >= columns - 1) Grid.SetColumnSpan(child, span + 2);
        }
        button = new Button { Focusable = false, ToolTip = "Skip to next month" };
        var path = new Path
        {
            Data = Geometry.Parse(Icon), Margin = new Thickness(6, 0, 6, 0),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
        };
        path.SetBinding(Shape.FillProperty, new Binding("Foreground") { Source = button });
        path.SetBinding(Shape.StrokeProperty, new Binding("Foreground") { Source = button });
        button.Content = path;
        if (row != null) button.Style = row.Style;
        Grid.SetRow(button, 3);
        Grid.SetColumn(button, columns);
        button.Click += (s, e) =>
        {
            try { BattleWatcher.Instance?.SkipMonth(); }
            catch (Exception ex) { Entry.Log.LogError($"Skip month: {ex}"); }
        };
        panel.Children.Add(button);
        attachedTo = panel;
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

    /// <summary>Forgets the button when the mission closes.</summary>
    internal static void Drop()
    {
        attachedTo = null;
        button = null;
    }
}
