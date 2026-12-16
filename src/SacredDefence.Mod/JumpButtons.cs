using System;
using System.Linq;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// Five buttons on the game's time panel, in a row under its speed buttons, that jump time ahead by 2 hours, 6 hours,
/// 1 day, 7 days or 30 days: see BattleWatcher.Jump. Only in the campaign mission.
/// <list type="bullet">
/// <item>The row spans the speed buttons' columns, with the panel's 5-pixel gap under it, and the buttons take the
/// panel's own button style.</item>
/// <item>Tier 1 hard blockers (player-visible weapons in flight or active wartime engagements) disable the buttons and
/// show red clickable badges. Tier 2 advisories (distant shadowing contacts, active DC, low fuel, open SAR) show amber
/// clickable badges while keeping the buttons enabled.</item>
/// </list>
/// </summary>
static class JumpButtons
{
    /// <summary>The name of the grid of the game's time panel, from its TimeCompressionView.xaml.</summary>
    const string PanelName = "TimeCompressionControls";
    static readonly int[] Hours = { 2, 6, 24, 168, 720 };
    static readonly string[] Labels = { "+2h", "+6h", "+1d", "+7d", "+30d" };
    static readonly string[] Tips = { "Jump 2 hours", "Jump 6 hours", "Jump 1 day", "Jump 7 days", "Jump 30 days" };

    static Grid attachedTo;
    static UniformGrid row;
    static Button[] buttons;
    /// <summary>The bar under each button.</summary>
    static Rectangle[] bars;
    /// <summary>Compact METOC / daylight strip and multi-badge pre-jump hazard strip on the time panel.</summary>
    static TextBlock metocText;
    static WrapPanel hazardStrip;
    static Button weaponsBadge, contactBadge, shadowBadge, dcBadge, fuelBadge, sarBadge;
    static ObjectBase dcFocusTarget;
    static int weaponCycle, contactCycle, shadowCycle;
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
        var weapons = BattleWatcher.BlockingWeapons();
        var engagements = BattleWatcher.PlayerEngagements();
        var shadows = BattleWatcher.PlayerShadows();
        bool blocked = weapons.Count > 0 || engagements.Count > 0;
        for (int i = 0; i < buttons.Length; i++)
        {
            string tip = weapons.Count > 0
                ? "Weapons in flight — let salvos resolve"
                : engagements.Count > 0
                    ? "Active engagement — break contact or resolve fight"
                    : Tips[i];
            if (buttons[i].IsEnabled != !blocked) buttons[i].IsEnabled = !blocked;
            if (!Equals(buttons[i].ToolTip, tip)) buttons[i].ToolTip = tip;
        }
        UpdateMetocAndLamps(weapons, engagements, shadows);
    }

    static void UpdateMetocAndLamps(
        System.Collections.Generic.List<WeaponBase> weapons,
        System.Collections.Generic.List<(ObjectBase target, string label)> engagements,
        System.Collections.Generic.List<(ObjectBase target, string label)> shadows)
    {
        var c = Session.Commands?.Campaign;
        if (c == null || metocText == null || hazardStrip == null) return;
        string light = c.IsDark ? "NIGHT" : "DAY";
        metocText.Text = $"{light} · {c.WeatherSummary()}";
        var (rise, set) = c.DaylightAt(c.Now);
        static string Hm(int m) => $"{m / 60:00}:{m % 60:00}";
        metocText.ToolTip = $"Daylight (twilight): {Hm(rise)}–{Hm(set)}\nOutlook: {c.WeatherOutlook()}";

        // Multi-badge hazard strip so simultaneous crises never mask each other.
        bool any = false;

        if (weapons.Count > 0)
        {
            weaponsBadge.Visibility = Visibility.Visible;
            weaponsBadge.Content = weapons.Count > 1 ? $"WEAPONS:{weapons.Count}" : "WEAPONS";
            string wname = weapons[0]._ap?._type.ToString() ?? "Ordnance";
            weaponsBadge.ToolTip = weapons.Count > 1
                ? $"{weapons.Count} weapons in flight ({wname} and others) — let salvos resolve before jumping. Click to cycle."
                : $"{wname} in flight — let salvos resolve before jumping. Click to pan.";
            any = true;
        }
        else weaponsBadge.Visibility = Visibility.Collapsed;

        if (engagements.Count > 0)
        {
            contactBadge.Visibility = Visibility.Visible;
            contactBadge.Content = engagements.Count > 1 ? $"ENGAGED:{engagements.Count}" : "ENGAGED";
            string names = string.Join(", ", engagements.Select(e => e.label).Distinct().Take(4));
            contactBadge.ToolTip = $"Active engagement: {names}.\nBreak contact or resolve fight before jumping. Click to pan.";
            any = true;
        }
        else contactBadge.Visibility = Visibility.Collapsed;

        if (shadows.Count > 0)
        {
            shadowBadge.Visibility = Visibility.Visible;
            shadowBadge.Content = shadows.Count > 1 ? $"SHADOW:{shadows.Count}" : "SHADOW";
            string names = string.Join(", ", shadows.Select(s => s.label).Distinct().Take(4));
            shadowBadge.ToolTip = $"Shadowing distant contact(s) outside weapon reach: {names}.\nTime jump allowed (standing tracks won't immediately re-stop jump). Click to pan.";
            any = true;
        }
        else shadowBadge.Visibility = Visibility.Collapsed;

        int burning = 0;
        double worstSeverity = 0;
        dcFocusTarget = null;
        var burningNames = new System.Collections.Generic.List<string>();
        foreach (var (_, side, o) in BattleWatcher.LiveUnits())
        {
            if (side != 1) continue;
            var (fires, floodRate) = BattleWatcher.ActiveFireAndFlood(o);
            if (fires > 0 || floodRate > 0.001)
            {
                burning++;
                double sev = fires * 0.14 + floodRate * 0.35;
                if (sev > worstSeverity) { worstSeverity = sev; dcFocusTarget = o; }
                burningNames.Add(o.Name?.Value ?? o.name);
            }
        }
        if (burning > 0)
        {
            dcBadge.Visibility = Visibility.Visible;
            dcBadge.Content = $"DC:{burning}";
            dcBadge.ToolTip = $"Active fire/flooding on {string.Join(", ", burningNames)}.\nResolves during time jumps (risking further damage or sinking). Click to pan.";
            any = true;
        }
        else dcBadge.Visibility = Visibility.Collapsed;

        if (c.AtWar && (c.Human.DfmReserve < 0.35 || c.Human.Jp5Reserve < 0.35))
        {
            fuelBadge.Visibility = Visibility.Visible;
            fuelBadge.Content = "FUEL";
            fuelBadge.ToolTip = $"Naval fuel reserves low: DFM {c.Human.DfmReserve:P0} · JP-5 {c.Human.Jp5Reserve:P0}.\nPort refuelling or air sorties are throttled. Open STORES for daily flow.";
            any = true;
        }
        else fuelBadge.Visibility = Visibility.Collapsed;

        if (c.OpenDistress is Distress od && od.Placed && !double.IsNaN(od.X))
        {
            sarBadge.Visibility = Visibility.Visible;
            double hrsLeft = Math.Max(0, (od.DueMinute - c.NowMinutes) / 60.0);
            sarBadge.Content = $"SAR:{hrsLeft:0.#}h";
            sarBadge.ToolTip = $"Active distress call ({od.Name}), ~{hrsLeft:0.#}h remaining. Click to pan.";
            any = true;
        }
        else sarBadge.Visibility = Visibility.Collapsed;

        hazardStrip.Visibility = any ? Visibility.Visible : Visibility.Collapsed;
    }

    static void PanTo(GeoPosition at)
    {
        var map = Globals._mainGameViewModel?.Map?.DisplayMap;
        if (map != null && at != null) map.Center = at;
    }

    static Button MakeBadge(Color bg, Action onClick = null, bool blocker = false)
    {
        var b = new Button
        {
            Focusable = false,
            FontSize = 10,
            FontWeight = FontWeights.Bold,
            Foreground = new SolidColorBrush(Color.FromRgb(0xff, 0xff, 0xff)),
            Background = new SolidColorBrush(bg),
            BorderBrush = new SolidColorBrush(blocker ? Color.FromRgb(0xf0, 0x80, 0x70) : Color.FromRgb(0xc8, 0x9b, 0x48)),
            BorderThickness = new Thickness(blocker ? 1.5f : 0.75f),
            Padding = new Thickness(5, 1.5f, 5, 1.5f),
            Margin = new Thickness(2, 0, 2, 2),
            Visibility = Visibility.Collapsed,
        };
        if (onClick != null) b.Click += (s, e) => { try { onClick(); } catch { } };
        return b;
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
                Focusable = false, Content = Labels[i], ToolTip = Tips[i],
                Padding = new Thickness(3, 2.5f, 3, 2.5f),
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
        // Compact METOC/daylight strip and pre-jump amber status lamp, matching Sea Power's time panel & JumpDisplay style.
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        metocText = new TextBlock
        {
            FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(0xd7, 0xd7, 0xd7)),
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 2),
        };
        Grid.SetRow(metocText, rows + 2);
        Grid.SetColumn(metocText, 1);
        Grid.SetColumnSpan(metocText, Math.Max(1, panel.ColumnDefinitions.Count - 2));
        panel.Children.Add(metocText);

        weaponsBadge = MakeBadge(Color.FromRgb(0xa8, 0x3b, 0x2d), () =>
        {
            var list = BattleWatcher.BlockingWeapons().Where(w => w?._geoPosition != null).ToList();
            if (list.Count > 0) PanTo(list[weaponCycle++ % list.Count]._geoPosition);
        }, blocker: true);
        contactBadge = MakeBadge(Color.FromRgb(0xa8, 0x3b, 0x2d), () =>
        {
            var list = BattleWatcher.PlayerEngagements().Where(x => x.target?._geoPosition != null).ToList();
            if (list.Count > 0) PanTo(list[contactCycle++ % list.Count].target._geoPosition);
        }, blocker: true);
        shadowBadge = MakeBadge(Color.FromRgb(0x6e, 0x5d, 0x24), () =>
        {
            var list = BattleWatcher.PlayerShadows().Where(x => x.target?._geoPosition != null).ToList();
            if (list.Count > 0) PanTo(list[shadowCycle++ % list.Count].target._geoPosition);
        });
        dcBadge = MakeBadge(Color.FromRgb(0x9a, 0x6c, 0x14), () => { if (dcFocusTarget?._geoPosition is GeoPosition p) PanTo(p); });
        fuelBadge = MakeBadge(Color.FromRgb(0x7c, 0x5a, 0x18), () => Shipyard.OpenPanel("STORES"));
        sarBadge = MakeBadge(Color.FromRgb(0x8a, 0x4b, 0x2a), () =>
        {
            var c = Session.Commands?.Campaign;
            if (c?.OpenDistress is Distress od && !double.IsNaN(od.X) && BattleWatcher.Plan != null)
            {
                var (lat, lon) = BattleWatcher.Plan.LatLonOf(od.X, od.Y);
                PanTo(new GeoPosition(lat, lon));
            }
        });
        hazardStrip = new WrapPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 2),
            Visibility = Visibility.Collapsed,
        };
        hazardStrip.Children.Add(weaponsBadge);
        hazardStrip.Children.Add(contactBadge);
        hazardStrip.Children.Add(shadowBadge);
        hazardStrip.Children.Add(dcBadge);
        hazardStrip.Children.Add(fuelBadge);
        hazardStrip.Children.Add(sarBadge);
        Grid.SetRow(hazardStrip, rows + 3);
        Grid.SetColumn(hazardStrip, 1);
        Grid.SetColumnSpan(hazardStrip, Math.Max(1, panel.ColumnDefinitions.Count - 2));
        panel.Children.Add(hazardStrip);

        // The jump's lamps, under the status strip.
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var lamps = JumpDisplay.Lamps();
        Grid.SetRow(lamps, rows + 4);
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
        metocText = null;
        hazardStrip = null;
        weaponsBadge = null;
        contactBadge = null;
        shadowBadge = null;
        dcBadge = null;
        fuelBadge = null;
        sarBadge = null;
        dcFocusTarget = null;
        weaponCycle = contactCycle = shadowCycle = 0;
    }
}
