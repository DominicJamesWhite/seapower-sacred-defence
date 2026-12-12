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
/// On the left, what the player's suppliers sell, by tab; on the right, the navy chosen, what it costs, and what it costs
/// to run each year against the budget. START commissions it and loads the campaign. BACK returns to the first page.
/// </summary>
public sealed class CommissionScreen : Observable, IMenuSystemPage
{
    public object PreviousWindow { get; set; }
    public LanguageResourceHandler LanguageResourceHandler => Singleton<LanguageResourceHandler>.Instance;

    public List<CommissionTab> Tabs { get; private set; }
    public List<CommissionGroup> Groups { get; private set; }
    public List<CommissionRow> Chosen { get; private set; }
    public string Spent { get; private set; }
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
    public string Left { get; private set; }
    public string Running { get; private set; }
    public string Crew { get; private set; }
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
    readonly object setup;
    int tab;
    bool starting;

    CommissionScreen(Campaign c, object setup)
    {
        campaign = c;
        this.setup = setup;
        BackCommand = new DelegateCommand(_ => { CloseReferences(); Singleton<MenuSystemViewModel>.Instance.CurrentWindow = setup; });
        StartCommand = new DelegateCommand(_ => !starting && Cost <= c.CommissionMoney + 1e-6, _ => Start());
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

    double Cost => counts.Sum(kv => kv.Key.StartPrice * kv.Value);

    /// <summary>Adds Step of an item, or as many as the money left and the number built allow if that is fewer.</summary>
    void AddMore(Item i)
    {
        double left = campaign.CommissionMoney - Cost;
        int room = i.MostAtStart - counts.GetValueOrDefault(i);
        int afford = i.StartPrice > 0 ? (int)Math.Floor((left + 1e-6) / i.StartPrice) : Step;
        Add(i, Math.Max(1, Math.Min(Step, Math.Min(room, afford))));
    }

    void Add(Item i, int n)
    {
        counts[i] = Math.Max(0, counts.GetValueOrDefault(i) + n);
        if (counts[i] == 0) counts.Remove(i);
        Refresh();
    }

    /// <summary>Items are added or removed one at a time, or 5 at a time while Shift is held.</summary>
    static int Step => UnityEngine.Input.GetKey(UnityEngine.KeyCode.LeftShift) || UnityEngine.Input.GetKey(UnityEngine.KeyCode.RightShift) ? 5 : 1;

    void Refresh()
    {
        var c = campaign;
        var sale = c.Catalogue.Where(i => HideRefused ? c.Commissionable(i) : c.CommissionListed(i)).ToList();
        Tabs = TabKinds.Select((t, n) => new CommissionTab(t.name, n == tab, sale.Any(t.fits), () => { tab = n; Refresh(); })).ToList();
        double left = c.CommissionMoney - Cost;
        Groups = sale.Where(TabKinds[tab].fits).GroupBy(i => i.Kind).OrderBy(g => Names.KindOrder(g.Key))
            .Select(g => new CommissionGroup(Names.KindHeading(g.Key), g.OrderByDescending(i => i.StartPrice)
                .Select(i => Row(i, i.StartPrice <= left + 1e-6)).ToList()))
            .ToList();
        // In the order of the list of items for sale, so a row stays in its place as the number chosen changes.
        Chosen = counts.OrderBy(kv => Names.KindOrder(kv.Key.Kind)).ThenByDescending(kv => kv.Key.StartPrice).ThenBy(kv => kv.Key.Name, StringComparer.Ordinal).Select(kv => Row(kv.Key, kv.Key.StartPrice <= left + 1e-6)).ToList();
        Spent = $"{Campaign.Money(Cost)} of {Campaign.Money(c.CommissionMoney)}";
        SpentShare = c.CommissionMoney > 0 ? Math.Min(1, Cost / c.CommissionMoney) : 0;
        Left = left >= 0 ? $"{Campaign.Money(left)} left for your treasury." : $"{Campaign.Money(-left)} over";
        double running = counts.Sum(kv => kv.Key.RunningCostAt(c.Human.PayLevel) * kv.Value);
        Running = $"{Campaign.Money(running)} a year, of a budget of {Campaign.Money(c.Human.BudgetPerYear)}";
        Crew = counts.Sum(kv => kv.Key.Crew * kv.Value).ToString("N0", CultureInfo.InvariantCulture);
        Opponent = $"{c.Foe(true)} starts with a navy worth about {Campaign.Money(c.PlayAttacker ? c.Scenario.PlayerStartFleet : c.Scenario.NeighbourStartFleet)}.";
        foreach (var name in new[] { nameof(Tabs), nameof(Groups), nameof(Chosen), nameof(Spent), nameof(SpentShare), nameof(Left), nameof(Running), nameof(Crew), nameof(Opponent) })
            Changed(name);
        ((DelegateCommand)StartCommand).RaiseCanExecuteChanged();
    }

    CommissionRow Row(Item i, bool affordable)
    {
        int n = counts.GetValueOrDefault(i);
        bool sells = campaign.Commissionable(i);
        string load = string.Join(", ", new[] { (WeaponClass.AntiShip, "anti-ship"), (WeaponClass.AntiAir, "anti-air"), (WeaponClass.AntiSub, "anti-submarine") }
            .Where(w => i.LoadOf(w.Item1) > 0).Select(w => $"{i.LoadOf(w.Item1)} {w.Item2}"));
        string detail = string.Join(" · ", new[] { i.Type, sells ? i.Supplier : null, sells ? null : $"{i.Supplier} refuses to sell to you", i.StartAge >= 1 ? $"{i.StartAge:0} years old" : null, i.Crew > 0 ? $"crew {i.Crew}" : null, i.MostAtStart < int.MaxValue ? $"{i.MostAtStart} built" : null, load.Length > 0 ? load : null }.Where(s => !string.IsNullOrEmpty(s)));
        return new CommissionRow(i.Name, detail, Campaign.Money(i.StartPrice), n > 0 ? n.ToString(CultureInfo.InvariantCulture) : "",
            affordable && sells && n < i.MostAtStart, n > 0, sells ? 1 : 0.5, () => AddMore(i), () => Add(i, -Step), () => OpenReference(i));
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

/// <summary>An item to commission: its name, type, supplier and weapons, its price, and how many are chosen.</summary>
public sealed class CommissionRow
{
    public string Name { get; }
    public string Detail { get; }
    public string Price { get; }
    public string Count { get; }
    public bool Selected { get; }
    /// <summary>Half for an item its supplier refuses to sell, as the shipyard shows one.</summary>
    public double Opacity { get; }
    public ICommand AddCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand ReferenceCommand { get; }

    internal CommissionRow(string name, string detail, string price, string count, bool affordable, bool chosen, double opacity, Action add, Action remove, Action reference)
    {
        ReferenceCommand = new DelegateCommand(_ => reference());
        (Name, Detail, Price, Count, Selected, Opacity) = (name, detail, price, count, chosen, opacity);
        AddCommand = new DelegateCommand(_ => affordable, _ => add());
        RemoveCommand = new DelegateCommand(_ => chosen, _ => remove());
    }
}
