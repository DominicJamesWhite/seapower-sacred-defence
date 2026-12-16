using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// The setup screen's second page: the player commissions their starting navy with the money a starting fleet is worth.
/// Laid out as the shipyard: on the left, what the player's suppliers sell, by tab, each row with its price and running
/// cost; in the middle, Unit Details for the unit chosen, with the buttons to add or take one away; on the right, the navy
/// chosen, what it costs, and what it costs to run each year against the budget. Above the navy, the player may start
/// from a doctrine's fleet (StartingFleet) and change it, or start from scratch. START commissions it and loads the
/// campaign. BACK returns to the first page.
/// </summary>
public sealed class CommissionScreen : Observable, IMenuSystemPage
{
    public object PreviousWindow { get; set; }
    public LanguageResourceHandler LanguageResourceHandler => Singleton<LanguageResourceHandler>.Instance;

    public List<CommissionTab> Tabs { get; private set; }
    public List<CommissionGroup> Groups { get; private set; }
    /// <summary>The navy chosen, by kind, as name and number.</summary>
    public List<ChosenGroup> Chosen { get; private set; }
    public string Spent { get; private set; }
    /// <summary>What the navy may start from: "Start from scratch", then each doctrine's fleet the player's suppliers sell,
    /// with its bloc and cost.</summary>
    public List<string> Fleets { get; }
    /// <summary>The dropdown's choice: 0 starts from scratch. Choosing one replaces the navy chosen with its fleet.</summary>
    public int FleetIndex
    {
        get => fleetIndex;
        set
        {
            if (value == fleetIndex || value < 0 || value > fleets.Count) return;
            fleetIndex = value;
            counts.Clear();
            if (value > 0)
                foreach (var (item, count) in campaign.StartingUnits(fleets[value - 1], campaign.PlayAttacker)) counts[item] = counts.GetValueOrDefault(item) + count;
            Changed(nameof(FleetIndex));
            Refresh();
        }
    }

    // Unit Details, as the shipyard's
    public Visibility DetailVisibility { get; private set; } = Visibility.Collapsed;
    public Visibility NoDetailVisibility => DetailVisibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
    public TextureSource DetailProfile { get; private set; }
    public TextureSource DetailFlag { get; private set; }
    public string DetailCost { get; private set; } = "";
    public string DetailTitle { get; private set; } = "";
    public string DetailClass { get; private set; } = "";
    public List<ShipyardModel.Fact> DetailFacts { get; private set; } = new List<ShipyardModel.Fact>();
    public string DetailCount { get; private set; } = "";
    public ICommand AddCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand ReferenceCommand { get; }
    /// <summary>Whether to leave out what suppliers refuse to sell to the player. The shipyard shares the choice.</summary>
    public bool HideRefused
    {
        get => ShipyardModel.HidingRefused;
        set
        {
            if (ShipyardModel.HidingRefused == value) return;
            ShipyardModel.HidingRefused = value;
            Changed(nameof(HideRefused));
            Refresh();
        }
    }
    public string Treasury { get; private set; }
    public string Running { get; private set; }
    public double RunningShare { get; private set; }
    public string Crews { get; private set; }
    public double CrewShare { get; private set; }
    public string Opponent { get; private set; }
    public double SpentShare { get; private set; }
    public string Message { get; private set; } = "";
    public string StartText => starting ? "LOADING..." : "START";

    public ICommand BackCommand { get; }
    public ICommand StartCommand { get; }

    /// <summary>Open unit references: the game's reference view in the game's floating window, as the Task Force builder
    /// opens one, on a layer over the page.</summary>
    readonly Dictionary<string, (SeapowerUI.Window window, ObjectInformationViewModel model)> references = new();
    UIElement page;
    Item waiting;
    float waitingSince;

    /// <summary>Run by the main menu's per-frame check, four times a second, while a reference waits for its data.</summary>
    internal static Action Poll;
    Panel layer;
    static ResourceDictionary windowStyles;

    static readonly (string name, Func<Item, bool> fits)[] TabKinds =
    {
        ("SHIPS", i => i.IsSurface),
        ("SUBMARINES", i => i.IsSubmarine),
        ("AIRCRAFT", i => i.IsAircraft),
        ("SHORE", i => i.IsShore),
    };

    readonly Campaign campaign;
    readonly Dictionary<Item, int> counts = new();
    readonly List<StartingFleet> fleets;
    int fleetIndex;
    readonly object setup;
    int tab;
    bool starting;
    /// <summary>The unit Unit Details shows, or null.</summary>
    Item selected;

    CommissionScreen(Campaign c, object setup)
    {
        campaign = c;
        this.setup = setup;
        fleets = c.CommissionFleets;
        Fleets = new[] { "Start from scratch" }.Concat(fleets.Select(f =>
            $"{f.Doctrine} ({f.Bloc}), {Campaign.Money(c.StartingUnits(f, c.PlayAttacker).Sum(u => u.item.StartCost * u.count))}")).ToList();
        BackCommand = new DelegateCommand(_ => { CloseReferences(); Singleton<MenuSystemViewModel>.Instance.CurrentWindow = setup; });
        StartCommand = new DelegateCommand(_ => !starting && Cost <= c.CommissionMoney + 1e-6 && CrewNeeded <= c.CommissionCrews + 1e-6, _ => Start());
        AddCommand = new DelegateCommand(_ => selected != null && c.Commissionable(selected) && Affordable(selected), _ => AddMore(selected));
        RemoveCommand = new DelegateCommand(_ => selected != null && counts.GetValueOrDefault(selected) > 0, _ => Add(selected, -Step));
        ReferenceCommand = new DelegateCommand(_ => selected != null, _ => OpenReference(selected));
        Refresh();
    }

    /// <summary>Shows the page for the campaign just made, over the setup screen given, which BACK returns to.</summary>
    internal static void Show(Campaign c, object setup)
    {
        var menu = Singleton<MenuSystemViewModel>.Instance;
        var screen = new CommissionScreen(c, setup);
        var control = new UserControl { Content = Views.Load("Commission.xaml"), DataContext = screen };
        screen.page = control;
        screen.layer = (control.Content as FrameworkElement)?.FindName("ReferenceLayer") as Panel;
        menu.CurrentWindow = control;
    }

    /// <summary>Opens the game's reference for a unit type in a floating window, with its browsing tree, as the Task Force
    /// builder's Unit Reference button does. A type already open comes to the front.</summary>
    void OpenReference(Item i)
    {
        if (layer == null) return;
        // The game builds its reference data in the background after the menu appears. A unit clicked before its entry
        // exists opens once it does, as the window would otherwise be empty. After 30 seconds it opens anyway.
        if (ObjectInformationViewModel.ResolveUnitEntry(i.Key, 0, null) == null)
        {
            if (waiting == null) waitingSince = UnityEngine.Time.realtimeSinceStartup;
            waiting = i;
            Message = "Loading the unit reference...";
            Changed(nameof(Message));
            var screen = this;
            Poll = () =>
            {
                var next = screen.waiting;
                if (next == null || screen.layer == null) { Poll = null; return; }
                bool late = UnityEngine.Time.realtimeSinceStartup - screen.waitingSince > 30;
                if (ObjectInformationViewModel.ResolveUnitEntry(next.Key, 0, null) == null && !late) return;
                if (late) Entry.Log.LogWarning($"The game's reference has no entry for {next.Key}.");
                Poll = null;
                screen.waiting = null;
                screen.Message = "";
                screen.Changed(nameof(Message));
                screen.Open(next);
            };
            return;
        }
        Open(i);
    }

    void Open(Item i)
    {
        if (references.TryGetValue(i.Key, out var open))
        {
            layer.Children.Remove(open.window);
            layer.Children.Add(open.window);
            return;
        }
        ObjectInformationViewModel model = null;
        try
        {
            model = new ObjectInformationViewModel(page, i.Key, 0, true, null);
            int n = references.Count % 8;
            var w = new SeapowerUI.Window
            {
                Header = i.Name.ToUpperInvariant(), CanResize = true, Width = 1000, Height = 500, MinWidth = 300, MinHeight = 200,
                MaxWidth = 1200, MaxHeight = 1000, X = 160 + 30 * n, Y = 120 + 30 * n,
                DataContext = model, Content = new ObjectInformationView { DataContext = model },
            };
            // The game's window style gives the X close button; its no-scroll template is the reference window's.
            if (WindowStyles() is ResourceDictionary d)
            {
                if (d.Contains(typeof(SeapowerUI.Window)) && d[typeof(SeapowerUI.Window)] is Style style) w.Style = style;
                else w.Resources.MergedDictionaries.Add(d);
                if (d["WindowLayoutNoScroll"] is ControlTemplate t) w.Template = t;
            }
            string key = i.Key;
            w.CloseAction = new DelegateCommand(_ => CloseReference(key));
            references[key] = (w, model);
            layer.Children.Add(w);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"The game's reference for {i.Key} did not open: {e.Message}");
            model?.Dispose();
            references.Remove(i.Key);
            Message = $"The reference for {i.Name} did not open.";
            Changed(nameof(Message));
        }
    }

    void CloseReference(string key)
    {
        if (!references.TryGetValue(key, out var open)) return;
        references.Remove(key);
        layer?.Children.Remove(open.window);
        open.model.Dispose();
    }

    void CloseReferences()
    {
        waiting = null;
        Poll = null;
        foreach (var key in references.Keys.ToList()) CloseReference(key);
    }

    /// <summary>The game's own window styles: the default style, with its close button, and the window templates.</summary>
    static ResourceDictionary WindowStyles()
    {
        if (windowStyles != null) return windowStyles;
        try
        {
            windowStyles = Noesis.GUI.LoadXaml("Assets/Scripts/Campaign/Window.xaml") as ResourceDictionary;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"The game's window styles did not load: {e.Message}");
        }
        if (windowStyles == null) Entry.Log.LogWarning("The game's window styles were not found; the reference window has the default look.");
        return windowStyles;
    }

    double Cost => counts.Sum(kv => kv.Key.StartCost * kv.Value);
    double CrewNeeded => counts.Sum(kv => kv.Key.Crew * kv.Value);

    /// <summary>Whether one more of an item fits in the money and the people left.</summary>
    bool Affordable(Item i) => i.StartCost <= campaign.CommissionMoney - Cost + 1e-6 && i.Crew <= campaign.CommissionCrews - CrewNeeded + 1e-6;

    /// <summary>Adds Step of an item, or as many as the money and people left allow if that is fewer.</summary>
    void AddMore(Item i)
    {
        double left = campaign.CommissionMoney - Cost, people = campaign.CommissionCrews - CrewNeeded;
        int afford = i.StartCost > 0 ? (int)Math.Floor((left + 1e-6) / i.StartCost) : Step;
        if (i.Crew > 0) afford = Math.Min(afford, (int)Math.Floor((people + 1e-6) / i.Crew));
        Add(i, Math.Max(1, Math.Min(Step, afford)));
    }

    void Add(Item i, int n)
    {
        counts[i] = Math.Max(0, counts.GetValueOrDefault(i) + n);
        if (counts[i] == 0) counts.Remove(i);
        Refresh();
    }

    /// <summary>Items are added or removed one at a time, or 5 at a time while Shift is held.</summary>
    static int Step => UnityEngine.Input.GetKey(UnityEngine.KeyCode.LeftShift) || UnityEngine.Input.GetKey(UnityEngine.KeyCode.RightShift) ? 5 : 1;

    /// <summary>Shows a unit in Unit Details, and its tab in the list.</summary>
    void Select(Item i)
    {
        selected = i;
        int t = Array.FindIndex(TabKinds, k => k.fits(i));
        if (t >= 0) tab = t;
        Refresh();
    }

    void Refresh()
    {
        var c = campaign;
        var sale = c.Catalogue.Where(i => HideRefused ? c.Commissionable(i) : c.CommissionListed(i)).ToList();
        Tabs = TabKinds.Select((t, n) => new CommissionTab(t.name, n == tab, sale.Any(t.fits), () => { tab = n; Refresh(); })).ToList();
        double left = c.CommissionMoney - Cost;
        Groups = sale.Where(TabKinds[tab].fits).GroupBy(i => i.Kind).OrderBy(g => Names.KindOrder(g.Key))
            .Select(g => new CommissionGroup(Names.KindHeading(g.Key), g.OrderByDescending(i => i.StartPrice).Select(Row).ToList()))
            .ToList();
        // In the order of the list of items for sale, so a row stays in its place as the number chosen changes.
        Chosen = counts.Keys.GroupBy(i => i.Kind).OrderBy(g => Names.KindOrder(g.Key))
            .Select(g => new ChosenGroup(Names.KindHeading(g.Key), g.OrderByDescending(i => i.StartPrice).ThenBy(i => i.Name, StringComparer.Ordinal)
                .Select(i => { var it = i; return new ChosenRow(Names.ShortClass(i), $"×{counts[i]}", i == selected, () => Select(it)); }).ToList()))
            .ToList();
        Spent = $"{Campaign.Money(Cost)} of {Campaign.Money(c.CommissionMoney)}";
        SpentShare = c.CommissionMoney > 0 ? Math.Min(1, Cost / c.CommissionMoney) : 0;
        Treasury = left >= 0 ? Campaign.Money(left) : $"{Campaign.Money(-left)} over";
        double running = counts.Sum(kv => kv.Key.RunningCostAt(c.Human.PayLevel, kv.Key.StartAge) * kv.Value);
        Running = $"{Campaign.Money(running)}/yr of {Campaign.Money(c.Human.BudgetPerYear)}/yr";
        RunningShare = c.Human.BudgetPerYear > 0 ? Math.Min(1, running / c.Human.BudgetPerYear) : 0;
        Crews = $"{CrewNeeded:N0} of {c.CommissionCrews:N0}";
        CrewShare = c.CommissionCrews > 0 ? Math.Min(1, CrewNeeded / c.CommissionCrews) : 0;
        Opponent = $"{c.Foe(true)} · about {Campaign.Money(c.PlayAttacker ? c.Scenario.PlayerStartFleet : c.Scenario.NeighbourStartFleet)}";
        RefreshDetail();
        foreach (var name in new[] { nameof(Tabs), nameof(Groups), nameof(Chosen), nameof(Spent), nameof(SpentShare), nameof(Treasury), nameof(Running),
                     nameof(RunningShare), nameof(Crews), nameof(CrewShare), nameof(Opponent), nameof(DetailVisibility), nameof(NoDetailVisibility), nameof(DetailProfile), nameof(DetailFlag),
                     nameof(DetailCost), nameof(DetailTitle), nameof(DetailClass), nameof(DetailFacts), nameof(DetailCount) })
            Changed(name);
        foreach (var command in new[] { StartCommand, AddCommand, RemoveCommand, ReferenceCommand })
            ((DelegateCommand)command).RaiseCanExecuteChanged();
    }

    /// <summary>A unit's age when the campaign starts, at the middle of its class, or empty for a shore site.</summary>
    static string Age(Item i) => i.FirstYear == 0 ? "" : i.StartAge < 0.5 ? "New" : i.StartAge < 1.5 ? "1 yr" : $"{i.StartAge:0} yrs";

    string RunningText(Item i) => $"{Campaign.Money(i.RunningCostAt(campaign.Human.PayLevel, i.StartAge))}/yr";

    CommissionRow Row(Item i)
    {
        int n = counts.GetValueOrDefault(i);
        bool sells = campaign.Commissionable(i);
        return new CommissionRow
        {
            Flag = Art.Flag(i.Supplier),
            Profile = Art.Profile(i.Key),
            Name = Names.ShortClass(i),
            Age = Age(i),
            Price = Campaign.Money(i.StartCost),
            Running = RunningText(i),
            Count = n > 0 ? n.ToString(CultureInfo.InvariantCulture) : "",
            Tip = i.Name + (sells ? "" : $"\n{i.Supplier} will not sell it to you."),
            Selected = i == selected,
            Opacity = sells ? 1 : 0.5,
            // A unit that costs more than the money left keeps its row, with its price dimmed.
            PriceOpacity = Affordable(i) ? 1 : 0.4,
            Select = new DelegateCommand(_ => Select(i)),
        };
    }

    /// <summary>Unit Details: the unit chosen, as the shipyard shows one.</summary>
    void RefreshDetail()
    {
        var i = selected;
        DetailVisibility = i != null ? Visibility.Visible : Visibility.Collapsed;
        if (i == null) { DetailFacts = new List<ShipyardModel.Fact>(); DetailCount = ""; return; }
        bool sells = campaign.Commissionable(i);
        DetailProfile = Art.Profile(i.Key);
        DetailFlag = Art.Flag(i.Supplier);
        DetailTitle = i.Name;
        DetailClass = $"{Names.ShortClass(i)} class - {Names.KindName(i.Kind)}";
        DetailCost = $"{Campaign.Money(i.StartCost)} each";
        DetailFacts = new List<ShipyardModel.Fact>
        {
            new ShipyardModel.Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(i.RunningCostAt(campaign.Human.PayLevel, i.StartAge))} a year" },
            new ShipyardModel.Fact { Label = "AGE", Value = Age(i) == "" ? "-" : Age(i), Tip = i.FirstYear == 0 ? null : "The middle age of the class. An older hull costs less to buy, but the same to run." },
            new ShipyardModel.Fact { Label = "SUPPLIER", Value = sells ? i.Supplier : $"{i.Supplier} · will not sell" },
            new ShipyardModel.Fact { Label = "CAN ORDER MORE", Value = i.CanOrder ? "Yes" : "No", Tip = "Whether more can be ordered from the shipyard during the campaign." },
        };
        int n = counts.GetValueOrDefault(i);
        DetailCount = n.ToString(CultureInfo.InvariantCulture);
    }

    void Start()
    {
        try
        {
            starting = true;
            Changed(nameof(StartText));
            ((DelegateCommand)StartCommand).RaiseCanExecuteChanged();
            string line = ("commission " + string.Join(" ", counts.Select(kv => $"{kv.Key.Key}:{kv.Value}"))).TrimEnd();
            CloseReferences();
            Session.RunQuietly(line);
            if (campaign.Commissioning) throw new InvalidOperationException("The navy was not commissioned.");
            BattleMission.LaunchCampaign(campaign);
        }
        catch (Exception e)
        {
            starting = false;
            Entry.Log.LogError($"Commissioning: {e}");
            Message = $"The campaign did not start: {e.Message}";
            Changed(nameof(Message));
            Changed(nameof(StartText));
            ((DelegateCommand)StartCommand).RaiseCanExecuteChanged();
        }
    }
}

public sealed class CommissionTab
{
    public string Name { get; }
    public bool Selected { get; }
    public bool Enabled { get; }
    public ICommand Command { get; }

    internal CommissionTab(string name, bool selected, bool enabled, Action choose)
    {
        (Name, Selected, Enabled) = (name, selected, enabled);
        Command = new DelegateCommand(_ => enabled, _ => choose());
    }
}

public sealed class CommissionGroup
{
    public string Heading { get; }
    public List<CommissionRow> Rows { get; }
    internal CommissionGroup(string heading, List<CommissionRow> rows) => (Heading, Rows) = (heading, rows);
}

/// <summary>A unit for sale, as the shipyard's roster shows one: flag, class name, silhouette, age, price and running cost,
/// and how many are chosen.</summary>
public sealed class CommissionRow
{
    public TextureSource Flag { get; set; }
    public TextureSource Profile { get; set; }
    public string Name { get; set; }
    public string Age { get; set; }
    public string Price { get; set; }
    public string Running { get; set; }
    public string Count { get; set; }
    public string Tip { get; set; }
    public bool Selected { get; set; }
    /// <summary>Half for a unit its supplier will not sell, as the shipyard shows one.</summary>
    public double Opacity { get; set; } = 1;
    /// <summary>Dimmed for a unit that costs more than the money left.</summary>
    public double PriceOpacity { get; set; } = 1;
    public ICommand Select { get; set; }
}

/// <summary>The navy chosen of one kind, under its heading.</summary>
public sealed class ChosenGroup
{
    public string Heading { get; }
    public List<ChosenRow> Rows { get; }
    internal ChosenGroup(string heading, List<ChosenRow> rows) => (Heading, Rows) = (heading, rows);
}

/// <summary>A class in the navy chosen: its name and how many.</summary>
public sealed class ChosenRow
{
    public string Name { get; }
    public string Count { get; }
    public bool Selected { get; }
    public ICommand Select { get; }
    internal ChosenRow(string name, string count, bool selected, Action select)
    {
        (Name, Count, Selected) = (name, count, selected);
        Select = new DelegateCommand(_ => select());
    }
}
