using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// The shipyard in the Tactical View: a window laid out as the game's Task Force Builder, opened from a button on the
/// Tactical View's bar of window buttons, beside the Formation Manager's. Only in the campaign mission.
/// <list type="bullet">
/// <item>The button is added to the game's own bar, in a column of its own, with the bar's own button style. Its icon is
/// drawn in the style of the bar's icons.</item>
/// <item>The window is the game's own Window control with the game's window template, opened and closed through the
/// game's window host, as the bar's other buttons do.</item>
/// </list>
/// </summary>
static class Shipyard
{
    static ToggleButton button;
    static SeapowerUI.Window window;
    static Image icon;
    static ImageSource normal, lit;
    static MainGameView attachedTo;
    internal static readonly ShipyardModel Model = new ShipyardModel();

    /// <summary>Called once a second while the campaign mission runs: adds the button to each new Tactical View.</summary>
    internal static void Tick()
    {
        var view = MainGameView.Instance;
        if (view == null || view == attachedTo) return;
        if (!(view.FindName("UnitStatusWindow") is ToggleButton anchor) || !(anchor.Parent is Grid bar)) return;
        attachedTo = view;
        try { Attach(view, anchor, bar); }
        catch (Exception e) { Entry.Log.LogError($"Shipyard button: {e}"); }
    }

    static void Attach(MainGameView view, ToggleButton anchor, Grid bar)
    {
        // A column of its own at the right end of the bar. Elements that spanned every column span the new one too.
        int columns = bar.ColumnDefinitions.Count;
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foreach (var child in bar.Children.OfType<UIElement>().ToList())
        {
            int span = Grid.GetColumnSpan(child);
            if (span > 1 && Grid.GetColumn(child) + span == columns) Grid.SetColumnSpan(child, span + 1);
        }

        normal ??= Texture("button_shipyard.png");
        lit ??= Texture("button_shipyard_lit.png");
        icon = new Image { Width = 30, Height = 31, Stretch = Stretch.None, Source = normal };
        button = new ToggleButton
        {
            Focusable = false, Width = 32, Height = 32, Style = anchor.Style, Content = icon,
            ToolTip = "Toggle Shipyard",
        };
        Grid.SetRow(button, Grid.GetRow(anchor));
        Grid.SetColumn(button, columns);
        button.Checked += (s, e) => Open();
        button.Unchecked += (s, e) => Close();
        bar.Children.Add(button);
        WindowHostCommands.CloseWindowCommand.CanExecuteChanged += Sync;
        window = null;
    }

    /// <summary>The button follows the window: closed from its own close button, it unlights.</summary>
    static void Sync(object sender, System.EventArgs e)
    {
        if (button == null || window == null) return;
        bool open = WindowHostCommands.CloseWindowCommand.CanExecute(window, button);
        if (button.IsChecked != open) button.IsChecked = open;
        icon.Source = open ? lit : normal;
    }

    static void Open()
    {
        try
        {
            window ??= Build();
            Model.Refresh();
            icon.Source = lit;
            WindowHostCommands.OpenWindowCommand.Execute(window, button);
        }
        catch (Exception e) { Entry.Log.LogError($"Shipyard window: {e}"); }
    }

    static void Close()
    {
        icon.Source = normal;
        if (window != null && WindowHostCommands.CloseWindowCommand.CanExecute(window, button))
            WindowHostCommands.CloseWindowCommand.Execute(window, button);
    }

    /// <summary>The game's Window with the template the Formation Manager's window uses.</summary>
    static SeapowerUI.Window Build()
    {
        var w = new SeapowerUI.Window
        {
            Header = "SHIPYARD", CanResize = true, Width = 760, Height = 560, MinWidth = 600, MinHeight = 360, X = 200, Y = 120,
            Content = Views.Load("Shipyard.xaml"), DataContext = Model,
        };
        if (MainGameView.Instance.TryFindResource(typeof(SeapowerUI.ViewModels.FormationManagerViewModel)) is DataTemplate t
            && t.Resources != null)
        {
            w.Resources.MergedDictionaries.Add(t.Resources);
            if (t.Resources["WindowLayout"] is ControlTemplate layout) w.Template = layout;
        }
        if (w.Template == null) Entry.Log.LogWarning("Shipyard: the game's window template was not found; the window has the default look.");
        return w;
    }

    static ImageSource Texture(string file)
    {
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, "SacredDefence", file);
        var texture = new Texture2D(2, 2, UnityEngine.TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        return ImageConversion.LoadImage(texture, System.IO.File.ReadAllBytes(path), markNonReadable: true) ? new TextureSource(texture) : null;
    }

    /// <summary>Forgets the button and window when the mission closes.</summary>
    internal static void Drop()
    {
        if (button != null) WindowHostCommands.CloseWindowCommand.CanExecuteChanged -= Sync;
        button = null;
        window = null;
        icon = null;
        attachedTo = null;
    }
}

/// <summary>What the shipyard window shows: the money, what can be bought by kind, the chosen unit, and what is on order.</summary>
public sealed class ShipyardModel : Observable
{
    public sealed class Fact
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public string Tip { get; set; }
    }

    public sealed class Row
    {
        public string Flag { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public string Tip { get; set; }
        public double Opacity { get; set; }
        public Brush Border { get; set; }
        public ICommand Select { get; set; }
    }

    static readonly Brush Clear = new SolidColorBrush(Noesis.Color.FromArgb(0, 0, 0, 0));
    static readonly Brush Chosen = new SolidColorBrush(Noesis.Color.FromArgb(255, 255, 203, 140));

    Item selected;
    int quantity = 1;

    public List<Fact> Money { get; private set; } = new List<Fact>();
    public List<Row> Ships { get; private set; } = new List<Row>();
    public List<Row> Submarines { get; private set; } = new List<Row>();
    public List<Row> Aircraft { get; private set; } = new List<Row>();
    public List<Row> Ground { get; private set; } = new List<Row>();
    public List<Fact> Details { get; private set; } = new List<Fact>();
    public List<Fact> Orders { get; private set; } = new List<Fact>();
    public int Tab { get; set; }
    public string DetailName => selected?.Name ?? "";
    public string Quantity => quantity.ToString();
    public Visibility QuantityVisibility => selected != null && selected.IsAircraft ? Visibility.Visible : Visibility.Collapsed;
    public string AddText => selected == null ? "ADD" : $"ADD   {Campaign.Money(selected.Price * quantity)}";
    public bool CanAdd => selected != null && selected.CanOrder && Session.Commands.Campaign.Player.WillSell(selected);
    public string Answer { get; private set; } = "";

    public ICommand More { get; }
    public ICommand Fewer { get; }
    public ICommand Add { get; }

    public ShipyardModel()
    {
        More = new DelegateCommand(_ => { quantity = Math.Min(24, quantity + 1); Refresh(); });
        Fewer = new DelegateCommand(_ => { quantity = Math.Max(1, quantity - 1); Refresh(); });
        Add = new DelegateCommand(_ => Buy());
    }

    void Buy()
    {
        if (selected == null) return;
        int number = Session.Commands.ShopList().IndexOf(selected) + 1;
        if (number <= 0) return;
        var said = Session.Answer($"buy {number} {quantity}");
        Answer = said.Count == 0 ? "" : said[said.Count - 1];
        Refresh();
    }

    /// <summary>Reads the campaign again.</summary>
    internal void Refresh()
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        double running = c.Player.Afloat.Sum(u => u.RunningCostPerYear);
        Money = new List<Fact>
        {
            new Fact { Label = "FUNDS", Value = Campaign.Money(c.Player.Treasury), Tip = "Prices are in today's US dollars and include the first load of missiles." },
            new Fact { Label = "BUDGET", Value = $"{Campaign.Money(c.PlayerBudget)}/yr" },
            new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(running)}/yr" },
            new Fact { Label = "PEOPLE", Value = $"{Math.Max(0, Campaign.Spare(c.Player)):N0}", Tip = $"Trained people not yet in a crew. {c.Player.Intake:N0} are trained a year." },
        };
        var shop = Session.Commands.ShopList().Where(i => !i.IsMinefield).ToList();
        Ships = Rows(c, shop.Where(i => i.IsSurface));
        Submarines = Rows(c, shop.Where(i => i.IsSubmarine));
        Aircraft = Rows(c, shop.Where(i => i.IsAircraft));
        Ground = Rows(c, shop.Where(i => i.IsShore));
        Details = selected == null ? new List<Fact>() : new List<Fact>
        {
            new Fact { Label = "PRICE", Value = Campaign.Money(selected.Price) },
            new Fact { Label = "BUILD", Value = selected.CanOrder ? $"{selected.BuildMonths} months" : "-" },
            new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(selected.RunningCost)}/yr" },
            new Fact { Label = "CREW", Value = selected.Crew > 0 ? $"{selected.Crew:N0}" : "-" },
            new Fact { Label = "SPEED", Value = selected.CruiseKnots > 0 ? $"{selected.CruiseKnots:0} kn" : "-" },
            new Fact { Label = "SUPPLIER", Value = selected.Supplier },
        };
        Orders = c.Player.Orders.Select(o => new Fact { Label = MapPanel.ShortClass(o.Item), Value = $"{o.MonthsLeft} mo" }).ToList();
        foreach (var name in new[] { nameof(Money), nameof(Ships), nameof(Submarines), nameof(Aircraft), nameof(Ground), nameof(Details),
                     nameof(Orders), nameof(DetailName), nameof(Quantity), nameof(QuantityVisibility), nameof(AddText), nameof(CanAdd), nameof(Answer) })
            Changed(name);
    }

    List<Row> Rows(Campaign c, IEnumerable<Item> items) => items.OrderBy(i => i.Price).Select(item =>
    {
        bool sells = c.Player.WillSell(item) && item.CanOrder;
        var it = item;
        return new Row
        {
            Flag = MapPanel.Flag(item.Supplier),
            Name = MapPanel.ShortClass(item),
            Price = Campaign.Money(item.Price),
            Tip = item.Name + (sells ? "" : item.CanOrder ? $"\n{item.Supplier} will not sell it to you now." : "\nNo longer built."),
            Opacity = sells ? 1 : 0.45,
            Border = item == selected ? Chosen : Clear,
            Select = new DelegateCommand(_ => { selected = it; quantity = 1; Answer = ""; Refresh(); }),
        };
    }).ToList();
}
