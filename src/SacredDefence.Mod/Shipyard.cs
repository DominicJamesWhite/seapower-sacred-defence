using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using HarmonyLib;
using Noesis;
using SeaPower;
using SeapowerUI;
using UnityEngine;
using Panel_ = Noesis.Panel;

namespace SacredDefence.Mod;

/// <summary>
/// The campaign's windows in the Tactical View: SHIPYARD, STORES, FLEET, GOVERNMENT and NATION, each opened from its own
/// button.
/// Only in the campaign mission.
/// <list type="bullet">
/// <item>The buttons sit in a row at the top of the screen, centred under the game's compass, where Survivors shows its
/// readout. They take the style of the game's window buttons, each with its icon and its name.</item>
/// <item>Each window is the game's own Window control with the game's window template, opened and closed through the
/// game's window host, as the bar's buttons do. All of them show the one ShipyardModel.</item>
/// </list>
/// </summary>
static class Shipyard
{
    sealed class Panel
    {
        public string Header, View, Icon, Tip;
        public float Width, Height;
        public ToggleButton Button;
        public SeapowerUI.Window Window;
        public Image Image;
        public ImageSource Normal, Lit;
    }

    static readonly Panel[] panels =
    {
        new Panel { Header = "SHIPYARD", View = "Shipyard.xaml", Icon = "shipyard", Tip = "Shipyard", Width = 1280, Height = 760 },
        new Panel { Header = "STORES", View = "Stores.xaml", Icon = "stores", Tip = "Stores", Width = 820, Height = 560 },
        new Panel { Header = "FLEET", View = "Fleet.xaml", Icon = "fleet", Tip = "Fleet", Width = 1080, Height = 720 },
        new Panel { Header = "GOVERNMENT", View = "Government.xaml", Icon = "government", Tip = "Government", Width = 1220, Height = 720 },
        new Panel { Header = "NATION", View = "Nation.xaml", Icon = "nation", Tip = "Nation", Width = 1240, Height = 740 },
    };

    static MainGameView attachedTo;
    static bool listening;
    internal static readonly ShipyardModel Model = new ShipyardModel();

    /// <summary>How far below the top of the screen the row sits, in the game's 1080p units: Survivors' readout height.</summary>
    const float RowTop = 40;

    /// <summary>Called once a second while the campaign mission runs: adds the buttons to each new Tactical View, and keeps
    /// the sites on the map.</summary>
    internal static void Tick()
    {
        NationMap.Tick();
        WatchEnd();
        var view = MainGameView.Instance;
        if (view == null || view == attachedTo) return;
        if (!(view.FindName("UnitStatusWindow") is ToggleButton anchor)) return;
        var compass = Compass(view);
        if (!(compass?.Parent is Panel_ host)) return;
        attachedTo = view;
        try { Attach(anchor, compass, host); }
        catch (Exception e) { Entry.Log.LogError($"Campaign buttons: {e}"); }
    }

    /// <summary>The game's compass tape: the 480 by 64 canvas at the top of the Tactical View.</summary>
    static Canvas Compass(Visual root)
    {
        if (root is Canvas c && Math.Abs(c.Width - 480) < 0.5 && Math.Abs(c.Height - 64) < 0.5 && c.VerticalAlignment == VerticalAlignment.Top) return c;
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
            if (VisualTreeHelper.GetChild(root, i) is Visual child && Compass(child) is Canvas found) return found;
        return null;
    }

    static void Attach(ToggleButton anchor, Canvas compass, Panel_ host)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, RowTop, 0, 0),
        };
        Grid.SetRow(row, Grid.GetRow(compass));
        Grid.SetColumn(row, Grid.GetColumn(compass));
        Grid.SetColumnSpan(row, Grid.GetColumnSpan(compass));
        Panel_.SetZIndex(row, Panel_.GetZIndex(compass));
        foreach (var p in panels)
        {
            p.Normal ??= Texture($"button_{p.Icon}.png");
            p.Lit ??= Texture($"button_{p.Icon}_lit.png");
            p.Image = new Image { Width = 30, Height = 31, Stretch = Stretch.None, Source = p.Normal, VerticalAlignment = VerticalAlignment.Center };
            // The icon and its name on one framed button, as the Task Force campaign's buttons that open its managers. The
            // game's toolbar style has no frame, which suits an icon alone but leaves a name floating on the map.
            var label = new TextBlock { Text = p.Header, FontSize = 12, FontWeight = FontWeight.Bold, Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(p.Image);
            content.Children.Add(label);
            p.Button = new ToggleButton { Focusable = false, Height = 35, Padding = new Thickness(1, 1, 10, 1), Margin = new Thickness(3, 0, 3, 0), Content = content, ToolTip = p.Tip };
            var panel = p;
            p.Button.Checked += (s, e) => Open(panel);
            p.Button.Unchecked += (s, e) => Close(panel);
            p.Window = null;
            row.Children.Add(p.Button);
        }
        host.Children.Add(row);
        if (!listening) WindowHostCommands.CloseWindowCommand.CanExecuteChanged += Sync;
        listening = true;
    }

    /// <summary>Each button follows its window: closed from its own close button, it unlights.</summary>
    static void Sync(object sender, System.EventArgs e)
    {
        foreach (var p in panels)
        {
            if (p.Button == null || p.Window == null) continue;
            bool open = WindowHostCommands.CloseWindowCommand.CanExecute(p.Window, p.Button);
            if (p.Button.IsChecked != open) p.Button.IsChecked = open;
            p.Image.Source = open ? p.Lit : p.Normal;
        }
    }

    static void Open(Panel p)
    {
        try
        {
            p.Window ??= Build(p);
            Model.Refresh();
            p.Image.Source = p.Lit;
            WindowHostCommands.OpenWindowCommand.Execute(p.Window, p.Button);
        }
        catch (Exception e) { Entry.Log.LogError($"{p.Header} window: {e}"); }
    }

    /// <summary>Whether a window is open, by its header.</summary>
    internal static bool IsOpen(string header) => panels.Any(p => p.Header == header && p.Button?.IsChecked == true);

    /// <summary>Opens a campaign panel by its header (e.g. "STORES").</summary>
    internal static void OpenPanel(string header)
    {
        var p = panels.FirstOrDefault(x => x.Header == header);
        if (p?.Button != null && p.Button.IsChecked != true) p.Button.IsChecked = true;
    }

    /// <summary>Opens NATION at a site's card.</summary>
    internal static void ShowSite(int id)
    {
        Model.SelectSite(id);
        var p = panels.First(x => x.Header == "NATION");
        if (p.Button != null && p.Button.IsChecked != true) p.Button.IsChecked = true;
    }

    static Phase? lastPhase;

    /// <summary>Opens NATION, with its ledger, as the war ends.</summary>
    static void WatchEnd()
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        if (lastPhase != null && lastPhase != Phase.Over && c.Phase == Phase.Over && c.Sites.Count > 0)
        {
            var p = panels.First(x => x.Header == "NATION");
            if (p.Button != null) p.Button.IsChecked = true;
        }
        lastPhase = c.Phase;
    }

    /// <summary>Closes every window, as when the player marks a minefield on the map.</summary>
    internal static void Hide()
    {
        foreach (var p in panels)
            if (p.Button != null) p.Button.IsChecked = false;
    }

    /// <summary>Shows a line under the windows' actions.</summary>
    internal static void Say(string line) => Model.Show(line);

    static void Close(Panel p)
    {
        p.Image.Source = p.Normal;
        if (p.Window != null && WindowHostCommands.CloseWindowCommand.CanExecute(p.Window, p.Button))
            WindowHostCommands.CloseWindowCommand.Execute(p.Window, p.Button);
    }

    /// <summary>The game's Window with the template the Formation Manager's windows use. Each opens a little below and to
    /// the right of the one before, so they do not hide each other.</summary>
    static SeapowerUI.Window Build(Panel p)
    {
        int i = Array.IndexOf(panels, p);
        var w = new SeapowerUI.Window
        {
            Header = p.Header, CanResize = true, Width = p.Width, Height = p.Height, MinWidth = Math.Min(p.Width, 840), MinHeight = 240,
            X = 200 + 30 * i, Y = 120 + 30 * i, Content = Views.Load(p.View), DataContext = Model,
        };
        if (p.Header == "SHIPYARD" && w.Content is FrameworkElement shop) WatchHover(shop);
        if (p.Header == "NATION" && w.Content is FrameworkElement nation) RepairDrag.Attach(nation, Model);
        // The window's close button asks the game's window host about the window's data, which here is the shared model,
        // so the host would refuse it. The window's own close action unticks its button instead, which closes it.
        w.CloseAction = new Act(() => { if (p.Button != null) p.Button.IsChecked = false; });
        if (MainGameView.Instance.TryFindResource(typeof(SeapowerUI.ViewModels.FormationManagerViewModel)) is DataTemplate t
            && t.Resources != null)
        {
            w.Resources.MergedDictionaries.Add(t.Resources);
            if (t.Resources["WindowLayout"] is ControlTemplate layout) w.Template = layout;
        }
        // The game's layout without its own scroller, as the Formation Manager's windows use: the scroller there also
        // scrolls sideways, which gives a view endless width, so rows of cards never wrap. Each view scrolls up and down
        // itself.
        if ((w.TryFindResource("WindowLayoutNoScroll") ?? MainGameView.Instance.TryFindResource("WindowLayoutNoScroll")) is ControlTemplate fixedLayout)
            w.Template = fixedLayout;
        else Entry.Log.LogWarning($"{p.Header}: the game's window layout without a scroller was not found; the window scrolls sideways.");
        if (w.Template == null) Entry.Log.LogWarning($"{p.Header}: the game's window template was not found; the window has the default look.");
        return w;
    }

    /// <summary>The unit under the pointer in SHIPYARD, for the purchase preview: the row it is over, if any.</summary>
    static void WatchHover(FrameworkElement content)
    {
        content.PreviewMouseMove += (s, e) =>
        {
            try
            {
                Item item = null;
                for (var at = e.Source as DependencyObject; at != null && at != content; at = VisualTreeHelper.GetParent(at as Visual))
                    if (at is FrameworkElement { DataContext: ShipyardModel.Row row }) { item = row.Item; break; }
                Model.Hover(item);
            }
            catch (Exception ex) { Entry.Log.LogWarning($"SHIPYARD preview: {ex.Message}"); }
        };
        content.MouseLeave += (s, e) => Model.Hover(null);
    }

    /// <summary>A command that runs an action.</summary>
    sealed class Act : ICommand
    {
        readonly Action run;
        public Act(Action run) => this.run = run;
        public event System.EventHandler CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => run();
    }

    static ImageSource Texture(string file)
    {
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, "SacredDefence", file);
        var texture = new Texture2D(2, 2, UnityEngine.TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        return ImageConversion.LoadImage(texture, System.IO.File.ReadAllBytes(path), markNonReadable: true) ? new TextureSource(texture) : null;
    }

    /// <summary>Reads the campaign again, while any window is open.</summary>
    internal static void Refresh()
    {
        if (panels.Any(p => p.Button?.IsChecked == true)) Model.Refresh();
    }

    /// <summary>Forgets the buttons and windows when the mission closes.</summary>
    internal static void Drop()
    {
        if (listening) WindowHostCommands.CloseWindowCommand.CanExecuteChanged -= Sync;
        listening = false;
        foreach (var p in panels) (p.Button, p.Window, p.Image) = (null, null, null);
        attachedTo = null;
        lastPhase = null;
        NationMap.Drop();
        Model.ClearReferences();
    }
}

/// <summary>
/// What the campaign's windows show. They follow the game's Task Force Builder: a list on the left, the chosen
/// entry's details and action on the right, and the money at the top.
/// <list type="bullet">
/// <item>SHIPYARD: new units by kind and what is on order (BUILDER), and the hulls suppliers offer from their own navies
/// (SECOND-HAND).</item>
/// <item>STORES: the war stock of missiles and torpedoes, by use, and mines.</item>
/// <item>FLEET: each ship, submarine and shore site, with its crew level, refit and minefield.</item>
/// <item>GOVERNMENT: budget, intelligence, suppliers, debts, the war measures, the deterrence bars in peace and the
/// escalation ladder in war: see Stakes.cs.</item>
/// <item>NATION: both sides' sites, the repair order and the ledger: see Nation.cs.</item>
/// </list>
/// </summary>
public sealed partial class ShipyardModel : Observable
{
    /// <summary>Nothing to let go of: the unit reference opens in the game's own window, which the game closes.</summary>
    internal void ClearReferences() { }

    public sealed class Fact
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public string Tip { get; set; }
        public ICommand Act { get; set; }
        public Visibility ActVisibility => Act == null ? Visibility.Collapsed : Visibility.Visible;
        /// <summary>A supplier's flag, for rows about a supplier.</summary>
        public TextureSource Flag { get; set; }
    }

    /// <summary>A unit in a list, as the Task Force builder's roster shows one: flag, class name, silhouette and price.</summary>
    public sealed class Row
    {
        public TextureSource Flag { get; set; }
        public TextureSource Profile { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public string Tip { get; set; }
        public double Opacity { get; set; } = 1;
        public bool Selected { get; set; }
        public ICommand Select { get; set; }
        /// <summary>The unit's type, for the purchase preview.</summary>
        internal Item Item;
    }

    /// <summary>The units of one kind, under a heading that folds, as the builder's type groups do.</summary>
    public sealed class UnitGroup
    {
        public string Heading { get; set; }
        public List<Row> Rows { get; set; }
        public bool Expanded { get; set; } = true;
    }

    /// <summary>
    /// One of the player's units on FLEET, as the game's task force status window shows one: its silhouette with its state
    /// on a strip, name, class and type, and small titled boxes for its crew, condition, refit, minefield and site.
    /// </summary>
    public sealed class UnitCard
    {
        public TextureSource Flag { get; set; }
        public TextureSource Profile { get; set; }
        public string Name { get; set; }
        public string ClassLine { get; set; }
        public ICommand Rename { get; set; }
        public Visibility RenameVisibility => Rename == null ? Visibility.Collapsed : Visibility.Visible;
        public string State { get; set; }
        public string StateTip { get; set; }
        public double Opacity { get; set; } = 1;
        public string Condition { get; set; }
        public string ConditionTip { get; set; }
        public List<Choice> CrewChoices { get; set; } = new List<Choice>();
        public Visibility CrewVisibility { get; set; } = Visibility.Collapsed;
        public string Refit { get; set; }
        public Choice RefitChoice { get; set; }
        public Visibility RefitVisibility { get; set; } = Visibility.Collapsed;
        public List<Choice> MineChoices { get; set; } = new List<Choice>();
        public Visibility MineVisibility { get; set; } = Visibility.Collapsed;
        public List<Choice> SiteChoices { get; set; } = new List<Choice>();
        public Visibility SiteVisibility { get; set; } = Visibility.Collapsed;
        public ICommand Reference { get; set; }
    }

    /// <summary>One use of weapons in the war stock.</summary>
    public sealed class Store
    {
        public string Name { get; set; }
        public string InStore { get; set; }
        public string OnOrder { get; set; }
        public string Reload { get; set; }
        public string Tip { get; set; }
        public string OrderText { get; set; } = "ORDER ONE RELOAD";
        public ICommand Order { get; set; }
        /// <summary>How much of one full reload is in store, 0 to 1, for the bar, and the words on the bar.</summary>
        public double Share { get; set; }
        public string BarText { get; set; }
    }

    /// <summary>One of a few choices, with the chosen one underlined, as on the game's option buttons.</summary>
    public sealed class Choice
    {
        public string Text { get; set; }
        public string Tip { get; set; }
        public bool Enabled { get; set; } = true;
        public Visibility Mark { get; set; } = Visibility.Collapsed;
        public ICommand Command { get; set; }
    }

    /// <summary>A step of the warning level: reached, and whether it is the level now.</summary>
    public sealed class Step
    {
        public string Text { get; set; }
        public string Tip { get; set; }
        public Visibility Reached { get; set; } = Visibility.Collapsed;
        public Visibility Now { get; set; } = Visibility.Collapsed;
    }

    /// <summary>A sign seen: its date, an arrow up towards war or down away from it, and what it was.</summary>
    public sealed class SignRow
    {
        public string Date { get; set; }
        public string Text { get; set; }
        public Visibility Up { get; set; } = Visibility.Collapsed;
        public Visibility Down { get; set; } = Visibility.Collapsed;
        public Visibility Level { get; set; } = Visibility.Collapsed;
    }

    Item selected;
    int selectedOffer = -1;
    /// <summary>Whether Unit Details shows the second-hand hull chosen, not the new type.</summary>
    bool showingOffer;
    int quantity = 1;

    public List<Fact> Money { get; private set; } = new List<Fact>();
    public string Answer { get; private set; } = "";

    // SHIPYARD: the funds at the top right, as the builder shows its points, and the fleet's costs beside them.
    public string Funds { get; private set; } = "";
    public string FundsTip { get; private set; } = "";
    public string BudgetLine { get; private set; } = "";
    public string Situation { get; private set; } = "";
    public string StoresSituation { get; private set; } = "";
    public string GovernmentSituation { get; private set; } = "";
    public string DebtsEmpty { get; private set; } = "";
    /// <summary>Whether to leave out what suppliers refuse to sell to the player, here and on the commissioning page. Kept
    /// while the game runs.</summary>
    internal static bool HidingRefused;
    public bool HideRefused
    {
        get => HidingRefused;
        set
        {
            if (HidingRefused == value) return;
            HidingRefused = value;
            Refresh();
        }
    }
    public List<UnitGroup> ShipGroups { get; private set; } = new List<UnitGroup>();
    public List<UnitGroup> SubmarineGroups { get; private set; } = new List<UnitGroup>();
    public List<UnitGroup> AircraftGroups { get; private set; } = new List<UnitGroup>();
    public List<UnitGroup> ShoreGroups { get; private set; } = new List<UnitGroup>();
    public List<Row> Offers { get; private set; } = new List<Row>();
    public string OfferEmpty { get; private set; } = "";
    public List<Fact> Orders { get; private set; } = new List<Fact>();
    public string OrdersEmpty { get; private set; } = "";

    // Unit Details
    public Visibility DetailVisibility { get; private set; } = Visibility.Collapsed;
    public Visibility NoDetailVisibility => DetailVisibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
    public TextureSource DetailProfile { get; private set; }
    public TextureSource DetailFlag { get; private set; }
    public string DetailCost { get; private set; } = "";
    public string DetailTitle { get; private set; } = "";
    public string DetailClass { get; private set; } = "";
    public List<Fact> DetailFacts { get; private set; } = new List<Fact>();
    public string Quantity => quantity.ToString();
    public Visibility QuantityVisibility { get; private set; } = Visibility.Collapsed;
    public string ActText { get; private set; } = "ORDER";
    /// <summary>Why the selection cannot be bought now, or null.</summary>
    string ActWhy;
    /// <summary>Under the action: why it cannot be done now, or else the answer to the last order.</summary>
    public string ActNote => ActWhy ?? Answer;
    public bool CanAct { get; private set; }

    // STORES
    public List<Store> Stores { get; private set; } = new List<Store>();

    // FLEET
    public List<UnitCard> FleetShips { get; private set; } = new List<UnitCard>();
    public List<UnitCard> FleetSubmarines { get; private set; } = new List<UnitCard>();
    public List<UnitCard> FleetShore { get; private set; } = new List<UnitCard>();
    public Visibility FleetShoreVisibility { get; private set; } = Visibility.Collapsed;
    public string FleetSummary { get; private set; } = "";


    // GOVERNMENT
    public List<Choice> BudgetChoices { get; private set; } = new List<Choice>();
    public List<Choice> IntelChoices { get; private set; } = new List<Choice>();
    public List<Choice> WarMeasures { get; private set; } = new List<Choice>();
    public List<Fact> Suppliers { get; private set; } = new List<Fact>();
    public List<Fact> Debts { get; private set; } = new List<Fact>();
    public string SupportText { get; private set; } = "";
    public string SupportTip { get; private set; } = "";
    public double SupportValue { get; private set; }
    public Visibility WarVisibility { get; private set; } = Visibility.Collapsed;
    /// <summary>Shown only to a defender: an attacker's budget is fixed.</summary>
    public Visibility DefenderVisibility { get; private set; } = Visibility.Visible;
    public string SupportLabel { get; private set; } = "SUPPORT";
    public string MeasuresHeading { get; private set; } = "WAR MEASURES";
    // GOVERNMENT: the build-up to war, as the human's intelligence sees it
    public Visibility OutlookVisibility { get; private set; } = Visibility.Collapsed;
    public Visibility CaseVisibility { get; private set; } = Visibility.Collapsed;
    public Visibility WarFactsVisibility { get; private set; } = Visibility.Collapsed;
    public string WarningText { get; private set; } = "";
    public string WarningTip { get; private set; } = "";
    public List<Step> WarningSteps { get; private set; } = new List<Step>();
    /// <summary>The case for war bar, 0 to 150%, as pixels of a bar CaseBarWidth wide: the range seen, the best guess,
    /// and the 100% line.</summary>
    public const double CaseBarWidth = 300, CaseBarTop = 1.5;
    public double CaseLeft { get; private set; }
    public double CaseWidth { get; private set; }
    public double CaseGuess { get; private set; }
    public double CaseLine => CaseBarWidth / CaseBarTop;
    public string CaseText { get; private set; } = "";
    public string CaseTip { get; private set; } = "";
    public List<Fact> Balance { get; private set; } = new List<Fact>();
    public List<Fact> WeatherFacts { get; private set; } = new List<Fact>();
    public List<Fact> WarFacts { get; private set; } = new List<Fact>();
    public List<SignRow> SignRows { get; private set; } = new List<SignRow>();
    public string SignsEmpty { get; private set; } = "";

    public ICommand More { get; }
    public ICommand Fewer { get; }
    public ICommand Act { get; }
    public ICommand OpenReference { get; }

    public ShipyardModel()
    {
        More = new DelegateCommand(_ => { quantity = Math.Min(24, quantity + 1); Refresh(); });
        Fewer = new DelegateCommand(_ => { quantity = Math.Max(1, quantity - 1); Refresh(); });
        Act = new DelegateCommand(_ =>
        {
            if (showingOffer) { if (selectedOffer >= 0) Say($"buyused {selectedOffer}"); }
            else Buy();
        });
        OpenReference = new DelegateCommand(_ =>
        {
            var c = Session.Commands?.Campaign;
            var key = showingOffer ? c?.Offers.FirstOrDefault(o => o.Id == selectedOffer)?.Item.Key : selected?.Key;
            Art.OpenReference(key);
        });
        MakeNationCommands();
    }



    /// <summary>Runs a command and shows its last line under the action.</summary>
    void Say(string line)
    {
        var said = Session.Answer(line);
        Answer = said.Count == 0 ? "" : said[said.Count - 1];
        Refresh();
    }

    void Buy()
    {
        if (selected == null) return;
        int number = Session.Commands.ShopList().IndexOf(selected) + 1;
        if (number > 0) Say($"buy {number} {quantity}");
    }


    internal void Show(string line)
    {
        Answer = line;
        Refresh();
    }

    /// <summary>Reads the campaign again.</summary>
    internal void Refresh()
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        double running = c.Human.Afloat.Sum(u => u.RunningCostPerYear);
        Funds = Campaign.Money(c.Human.Treasury);
        FundsTip = "Money to spend. Prices are in today's US dollars and include the first load of missiles.";
        BudgetLine = $"Budget {Campaign.Money(c.HumanBudget)} a year";
        Situation = $"Running cost {Campaign.Money(running)} a year. {Math.Max(0, Campaign.Spare(c.Human)):N0} trained people are not yet in a crew, and {c.Human.Intake:N0} are trained a year.";
        Money = new List<Fact>
        {
            new Fact { Label = "FUNDS", Value = Funds, Tip = FundsTip },
            new Fact { Label = "BUDGET", Value = $"{Campaign.Money(c.HumanBudget)}/yr" },
            new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(running)}/yr" },
            new Fact { Label = "PAYMENTS", Value = $"{Campaign.Money(Campaign.PaymentsPerYear(c.Human))}/yr", Tip = "Due over the next year on orders and credit." },
            new Fact { Label = "PEOPLE", Value = $"{Math.Max(0, Campaign.Spare(c.Human)):N0}", Tip = $"Trained people not yet in a crew. {c.Human.Intake:N0} are trained a year." },
        };
        RefreshBuilder(c);
        RefreshOffers(c);
        RefreshDetail(c);
        RefreshStores(c);
        RefreshFleet(c);
        RefreshGovernment(c);
        RefreshPreview(c);
        RefreshNation(c);
        StoresSituation = $"Missiles, torpedoes and mines in store, by use. An order of missiles or torpedoes arrives in {Tuning.StockDeliveryMonths} months.";
        GovernmentSituation = c.PlayAttacker
            ? $"Your budget is {Campaign.Money(c.HumanBudget)} a year. Your government's will to fight falls as the war goes on."
            : $"Your budget is {Campaign.Money(c.HumanBudget)} a year. Support for the navy decides whether extra money lasts.";
        DebtsEmpty = Debts.Count == 0 ? "No debts." : "";
        foreach (var name in new[] { nameof(Money), nameof(Answer), nameof(StoresSituation), nameof(GovernmentSituation), nameof(DebtsEmpty), nameof(Funds), nameof(FundsTip), nameof(BudgetLine), nameof(Situation),
                     nameof(HideRefused), nameof(ShipGroups), nameof(SubmarineGroups), nameof(AircraftGroups), nameof(ShoreGroups), nameof(Offers), nameof(OfferEmpty),
                     nameof(Orders), nameof(OrdersEmpty),
                     nameof(DetailVisibility), nameof(NoDetailVisibility), nameof(DetailProfile), nameof(DetailFlag), nameof(DetailCost),
                     nameof(DetailTitle), nameof(DetailClass), nameof(DetailFacts), nameof(Quantity), nameof(QuantityVisibility),
                     nameof(ActText), nameof(CanAct), nameof(ActNote),
                     nameof(Stores),
                     nameof(FleetShips), nameof(FleetSubmarines), nameof(FleetShore), nameof(FleetShoreVisibility), nameof(FleetSummary),
                     nameof(BudgetChoices), nameof(IntelChoices), nameof(WarMeasures), nameof(Suppliers), nameof(Debts),
                     nameof(SupportText), nameof(SupportTip), nameof(SupportValue), nameof(WarVisibility),
                     nameof(DefenderVisibility), nameof(SupportLabel), nameof(MeasuresHeading),
                     nameof(OutlookVisibility), nameof(CaseVisibility), nameof(WarFactsVisibility), nameof(WarningText), nameof(WarningTip),
                     nameof(WarningSteps), nameof(CaseLeft), nameof(CaseWidth), nameof(CaseGuess), nameof(CaseLine), nameof(CaseText),
                     nameof(CaseTip), nameof(Balance), nameof(WeatherFacts), nameof(WarFacts), nameof(SignRows), nameof(SignsEmpty),
                     nameof(DeterrenceGauges), nameof(DeterrenceVisibility), nameof(Rungs), nameof(LadderVisibility) })
            Changed(name);
    }


    void RefreshBuilder(Campaign c)
    {
        var shop = Session.Commands.ShopList().Where(i => !i.IsMinefield && (!HidingRefused || c.Human.WillSell(i))).ToList();
        ShipGroups = Groups(c, shop.Where(i => i.IsSurface));
        SubmarineGroups = Groups(c, shop.Where(i => i.IsSubmarine));
        AircraftGroups = Groups(c, shop.Where(i => i.IsAircraft));
        ShoreGroups = Groups(c, shop.Where(i => i.IsShore));
        Orders = c.Human.Orders.Select((o, n) => new Fact
        {
            Label = Names.ShortClass(o.Item) + (o.UsedAgeYears >= 0 ? " (second-hand)" : ""),
            Value = Months(o.MonthsLeft * Tuning.DaysPerMonth),
            Tip = o.UsedAgeYears >= 0 ? $"{o.Item.Name}. A second-hand ship cannot be cancelled."
                : $"{o.Item.Name}. Paid {Campaign.Money(o.Paid)} of {Campaign.Money(o.Price)}, {Campaign.Money(o.Instalment)} a month. Cancel to get back what was paid beyond the work done.",
            Act = o.UsedAgeYears >= 0 ? null : new DelegateCommand(_ => Say($"cancel {n + 1}")),
        }).ToList();
        OrdersEmpty = Orders.Count == 0 ? "Nothing on order." : "";
    }

    /// <summary>The shop's units of each kind, dearest first, under the kind's name.</summary>
    List<UnitGroup> Groups(Campaign c, IEnumerable<Item> items) => items.GroupBy(i => i.Kind)
        .OrderBy(g => Names.KindOrder(g.Key))
        .Select(g => new UnitGroup { Heading = Names.KindHeading(g.Key), Rows = g.OrderByDescending(i => i.Price).Select(item =>
        {
            bool sells = c.Human.WillSell(item) && item.CanOrder;
            var it = item;
            return new Row
            {
                Flag = Art.Flag(item.Supplier),
                Profile = Art.Profile(item.Key),
                Name = Names.ShortClass(item),
                Price = Campaign.Money(item.Price),
                Tip = item.Name + (sells ? "" : item.CanOrder ? $"\n{item.Supplier} will not sell it to you now." : "\nNo longer built."),
                Item = item,
                Opacity = sells ? 1 : 0.5,
                Selected = !showingOffer && item == selected,
                Select = new DelegateCommand(_ => { selected = it; showingOffer = false; quantity = 1; Answer = ""; Refresh(); }),
            };
        }).ToList() }).ToList();

    void RefreshOffers(Campaign c)
    {
        var terms = c.Offers.Where(o => !HidingRefused || c.Human.WillSell(o.Item)).OrderBy(o => o.Item.Supplier).ThenBy(o => o.Item.Kind).Select(o => c.TermsFor(c.Human, o)).ToList();
        if (terms.All(t => t.Id != selectedOffer)) selectedOffer = -1;
        Offers = terms.Select(t =>
        {
            bool sells = c.Human.WillSell(t.Item);
            int id = t.Id;
            return new Row
            {
                Flag = Art.Flag(t.Item.Supplier),
                Profile = Art.Profile(t.Item.Key),
                Name = $"{Names.ShortClass(t.Item)}, {t.AgeYears:0} years old",
                Price = Campaign.Money(t.Credit ? t.MonthlyPayment : t.Price) + (t.Credit ? "/mo" : ""),
                Tip = t.Item.Name + (sells ? "" : $"\n{t.Item.Supplier} will not sell it to you now."),
                Item = t.Item,
                Opacity = sells ? 1 : 0.5,
                Selected = showingOffer && id == selectedOffer,
                Select = new DelegateCommand(_ => { selectedOffer = id; showingOffer = true; Answer = ""; Refresh(); }),
            };
        }).ToList();
        OfferEmpty = terms.Count == 0 ? c.Offers.Count > 0 ? "No hulls are offered by suppliers that will sell to you." : "No hulls are offered now. Suppliers make offers each January." : "";
    }

    /// <summary>Unit Details: the new type or second-hand hull last chosen, as the builder shows its selection.</summary>
    void RefreshDetail(Campaign c)
    {
        Item item = null;
        if (showingOffer)
        {
            var t = c.Offers.Where(o => o.Id == selectedOffer).Select(o => c.TermsFor(c.Human, o)).FirstOrDefault();
            if (t != null)
            {
                item = t.Item;
                DetailCost = t.Credit ? $"{Campaign.Money(t.MonthlyPayment)} a month" : Campaign.Money(t.Price);
                DetailTitle = $"{t.Item.Name}, {t.AgeYears:0} years old";
                DetailFacts = new List<Fact>
                {
                    t.Credit
                        ? new Fact { Label = "PAYMENTS", Value = $"{t.Payments / 12} years", Tip = $"{Campaign.Money(t.Price)} in all, {t.Discount:P0} off what it is worth at its age." }
                        : new Fact { Label = "SHARE OF NEW PRICE", Value = $"{t.Price / t.Item.Price:P0}" },
                    new Fact { Label = "NEW PRICE", Value = Campaign.Money(t.Item.Price) },
                    new Fact { Label = "DELIVERY", Value = $"{t.DeliveryMonths} months", Tip = t.DeliveryMonths > Tuning.UsedHandoverMonths ? "Includes the crew's training with the seller." : null },
                    new Fact { Label = "OFFER OPEN", Value = $"{t.MonthsLeft} months" },
                    new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(t.Item.RunningCostAt(c.Human.PayLevel, t.AgeYears))} a year" },
                    new Fact { Label = "CREW", Value = t.Item.Crew > 0 ? $"{t.Item.Crew:N0}" : "-" },
                };
                ActText = "BUY";
                ActWhy = c.WhyNotBuyUsed(c.Human, t.Id);
                CanAct = ActWhy == null;
                QuantityVisibility = Visibility.Collapsed;
            }
        }
        else if (selected != null)
        {
            item = selected;
            DetailCost = selected.IsAircraft && quantity > 1 ? $"{Campaign.Money(selected.Price * quantity)} for {quantity}" : Campaign.Money(selected.Price);
            DetailTitle = selected.Name;
            DetailFacts = new List<Fact>
            {
                new Fact { Label = "BUILD TIME", Value = selected.CanOrder ? $"{selected.BuildMonths} months" : "No longer built" },
                new Fact { Label = "PAYMENTS", Value = $"{Campaign.Money(Campaign.FirstPayment(selected) * (selected.IsAircraft ? quantity : 1))} a month",
                           Tip = "Paid on ordering and then each month the yard works on it, until the price is paid." },
                new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(selected.RunningCostAt(c.Human.PayLevel, 0))} a year" },
                new Fact { Label = "CREW", Value = selected.Crew > 0 ? $"{selected.Crew:N0}" : "-" },
                new Fact { Label = "SUPPLIER", Value = selected.Supplier },
            };
            ActText = "ORDER";
            ActWhy = c.WhyNotBuy(c.Human, selected, selected.IsAircraft ? quantity : 1);
            CanAct = ActWhy == null;
            QuantityVisibility = selected.IsAircraft ? Visibility.Visible : Visibility.Collapsed;
        }
        DetailVisibility = item != null ? Visibility.Visible : Visibility.Collapsed;
        if (item == null) { DetailFacts = new List<Fact>(); CanAct = false; ActWhy = null; return; }
        DetailProfile = Art.Profile(item.Key);
        DetailFlag = Art.Flag(item.Supplier);
        DetailClass = $"{Names.ShortClass(item)} class - {Names.KindName(item.Kind)}";
    }


    void RefreshStores(Campaign c)
    {
        Stores = new[] { (WeaponClass.AntiShip, "ANTI-SHIP", "ship"), (WeaponClass.AntiAir, "ANTI-AIR", "air"), (WeaponClass.AntiSub, "ANTI-SUBMARINE", "sub") }
            .Select(k =>
            {
                var (cls, name, word) = k;
                double reload = c.Human.Afloat.Sum(u => u.Item.LoadOf(cls) * u.Item.RoundPriceOf(cls));
                double coming = c.Human.StockOrders.Where(o => o.Class == cls).Sum(o => o.Value);
                double held = c.Human.StockOf(cls);
                return new Store
                {
                    Share = reload > 0 ? Math.Min(1, held / reload) : 0,
                    BarText = reload > 0 ? $"{Campaign.Money(held)} in store: {held / reload:P0} of one reload" : $"{Campaign.Money(held)} in store",
                    Name = name,
                    InStore = Campaign.Money(held),
                    OnOrder = Campaign.Money(coming),
                    Reload = Campaign.Money(reload),
                    Tip = $"One full reload of the fleet's {name.ToLower()} weapons costs {Campaign.Money(reload)}. An order arrives in {Tuning.StockDeliveryMonths} months."
                          + "\nEach supplier's rounds fit only its own units. An order is split between them; one that will not send missiles gets none."
                          + string.Concat(c.Human.Afloat.Where(u => u.Item.LoadOf(cls) > 0).Select(u => u.Item.Supplier).Distinct().OrderBy(s => s)
                              .Select(s => $"\n{s}: {Campaign.Money(c.Human.StockOf(cls, s))}{(c.Human.WillSupply(s) ? "" : ", will not send more")}")),
                    Order = new DelegateCommand(_ => { if (reload > 0) Say($"stock {word} {reload.ToString(System.Globalization.CultureInfo.InvariantCulture)}"); }),
                };
            }).ToList();
        // Mines are bought by the load, like a ship, and laid by minelayers given a field on the FLEET page.
        var shop = Session.Commands.ShopList();
        var mines = shop.FirstOrDefault(i => i.IsMinefield);
        if (mines == null) return;
        int coming = c.Human.Orders.Count(o => o.Item.IsMinefield) * Tuning.MinesPerField;
        int number = shop.IndexOf(mines) + 1;
        Stores.Add(new Store
        {
            Name = "MINES",
            Share = Math.Min(1, c.Human.MinesInStock / (double)Tuning.MinesPerField),
            BarText = $"{c.Human.MinesInStock} mines in store",
            InStore = $"{c.Human.MinesInStock}",
            OnOrder = $"{coming}",
            Reload = Campaign.Money(mines.Price),
            OrderText = $"ORDER {Tuning.MinesPerField}",
            Tip = $"{Tuning.MinesPerField} moored mines cost {Campaign.Money(mines.Price)} and arrive in {mines.BuildMonths} months.\nMinelayers carry them from their home port to the field they are given.",
            Order = new DelegateCommand(_ => Say($"buy {number} 1")),
        });
        // DFM (ship fuel) and JP-5 (aviation fuel) reserves in the exact same Stores Editor bar format (HOI4 flow style).
        var (dfmNet, jp5Net, inflow) = c.FuelFlow(c.Human);
        static string Net(double d) => d >= 0 ? $"+{d * 100:0.#}%/d" : $"{d * 100:0.#}%/d";
        Stores.Add(new Store
        {
            Name = "DFM SHIP FUEL",
            Share = c.Human.DfmReserve,
            BarText = $"{c.Human.DfmReserve:P0} reserve ({Net(dfmNet)})",
            InStore = $"{c.Human.DfmReserve:P0}",
            OnOrder = $"+{inflow * 100:0.#}%/d inflow",
            Reload = "35% throttle",
            OrderText = "FROM SITES",
            Tip = "Pier-side marine diesel (DFM) reserve, fed daily by intact refineries, fuel depots and oil terminals.\nBelow 35%: port refuelling and oiler cargo loading slow down. Keep ships in port to conserve.",
            Order = new DelegateCommand(_ => Show("DFM ship fuel is replenished daily by your intact refineries, fuel depots and terminals.")),
        });
        Stores.Add(new Store
        {
            Name = "JP-5 AIR FUEL",
            Share = c.Human.Jp5Reserve,
            BarText = $"{c.Human.Jp5Reserve:P0} reserve ({Net(jp5Net)})",
            InStore = $"{c.Human.Jp5Reserve:P0}",
            OnOrder = $"+{inflow * 100:0.#}%/d inflow",
            Reload = "35% throttle",
            OrderText = "FROM SITES",
            Tip = "Pier-side aviation fuel (JP-5) reserve, fed daily by intact refineries, fuel depots and oil terminals.\nBelow 35%: daily air sortie availability is throttled. Ground squadrons to conserve.",
            Order = new DelegateCommand(_ => Show("JP-5 aviation fuel is replenished daily by your intact refineries, fuel depots and terminals.")),
        });
    }

    void RefreshFleet(Campaign c)
    {
        var units = c.Human.Afloat.Where(u => !u.Item.IsAircraft).OrderByDescending(u => u.Item.Price).ThenBy(u => u.Id).ToList();
        FleetShips = units.Where(u => u.Item.IsSurface).Select(u => Card(c, u)).ToList();
        FleetSubmarines = units.Where(u => u.Item.IsSubmarine).Select(u => Card(c, u)).ToList();
        FleetShore = units.Where(u => u.Item.IsShore).Select(u => Card(c, u)).ToList();
        FleetShoreVisibility = FleetShore.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        var (docks, docked, queued) = c.DryDockStatus(c.Human);
        string dockText = docks > 0 ? $" · Dry docks: {docked.Count}/{docks} in use" + (queued.Count > 0 ? $", {queued.Count} queued" : "") : "";
        FleetSummary = $"{FleetShips.Count} ships, {FleetSubmarines.Count} submarines" + (FleetShore.Count > 0 ? $", {FleetShore.Count} shore sites" : "") + dockText;
    }

    /// <summary>Asks for a ship's new name in the game's own box, the one its Rename formation command opens.</summary>
    void AskName(Unit u)
    {
        // The game keeps the box's model to itself, so it is made and filled in by name.
        var type = AccessTools.TypeByName("SeapowerUI.ViewModels.InputBoxViewModel");
        if (type == null || MainGameView.Instance == null) { Show("The game's naming box was not found."); return; }
        object box = Activator.CreateInstance(type);
        void Set(string property, object value) => AccessTools.Property(type, property).SetValue(box, value);
        Set("Message", $"New name for {u.ShipName}:");
        Set("Input", u.ShipName);
        void Close()
        {
            WindowHostCommands.CloseWindowCommand.Execute(box, MainGameView.Instance);
            Singleton<InputHandler>.Instance.typingActive = false;
        }
        Set("AcknowledgeCommand", new DelegateCommand(x =>
        {
            string name = (x as string ?? "").Trim();
            Close();
            if (name.Length == 0 || name == u.ShipName) return;
            Say($"name {u.Id} {name}");
            BattleWatcher.NameShips();
        }));
        Set("CancelCommand", new DelegateCommand(_ => Close()));
        WindowHostCommands.OpenWindowCommand.Execute(box, MainGameView.Instance);
    }

    /// <summary>The squadrons that live at an air base, one to a line, with how many aircraft each has.</summary>
    static string Based(Campaign c, Unit b)
    {
        var lines = c.Human.Squadrons.Where(s => s.HomeSite == b.Id).OrderBy(s => s.Item.Kind).ThenBy(s => s.Id)
            .Select(s => $"{s.Name}: {Campaign.PlanesOf(c.Human, s).Count()} {s.Item.Name}").ToList();
        return $"Damage {1 - b.Strength:P0}." + (lines.Count == 0 ? " No squadrons based here." : "\n" + string.Join("\n", lines));
    }

    UnitCard Card(Campaign c, Unit u)
    {
        int id = u.Id;
        bool away = c.SiteAway(u);
        double left = (u.SettingUpUntil - c.NowMinutes) / 60;
        var card = new UnitCard
        {
            Flag = Art.Flag(u.Item.Supplier),
            Profile = Art.Profile(u.Item.Key),
            Name = u.ShipName ?? u.Name,
            Rename = u.ShipName == null ? null : new DelegateCommand(_ => AskName(u)),
            ClassLine = $"{Names.ShortClass(u.Item)} class - {Names.KindName(u.Item.Kind)}",
            State = u.Item.IsFixedSite && !u.SiteWorks ? "OUT OF ACTION" : u.InRefit ? "IN REFIT" : u.Unplaced ? "UNPLACED" : away ? "SETTING UP" : u.Crew == Crew.None ? "NO CREW" : $"READY {u.Readiness:P0}",
            StateTip = u.Item.IsFixedSite && !u.SiteWorks ? $"Damage {1 - u.Strength:P0}. Works again below {Tuning.SiteWorksBelow:P0}."
                : u.InRefit ? $"In refit for {Months(u.RefitUntilDay - c.Today)}."
                : u.Unplaced ? "Out of action until it is placed on your land."
                : away ? $"Out of action for {left:0.#} more hours while it sets up."
                : $"Readiness {u.Readiness:P0}, moving towards {u.TargetReadiness:P0}.",
            Opacity = u.InRefit || u.Crew == Crew.None || away || u.Item.IsFixedSite && !u.SiteWorks ? 0.6 : 1,
            Condition = u.Item.IsAirbase && c.Scenario.Squadrons ? Based(c, u) : $"Damage {1 - u.Strength:P0}. {u.AgeYears:0} years old." + DockTag(c, u) + (u.LowChaff ? $" · LOW CHAFF ({u.ChaffLeft:P0})" : "") + SubsystemText(u),
            ConditionTip = $"Running cost {Campaign.Money(u.RunningCostPerYear)} a year." + SupplyTip(u) + (u.LowChaff ? $"\nChaff countermeasures low ({u.ChaffLeft:P0} left) — refills automatically in port or from a supply ship." : "") + SubsystemTip(u),
            Reference = new DelegateCommand(_ => Art.OpenReference(u.Item.Key)),
        };
        if (u.Item.Crew > 0)
        {
            card.CrewVisibility = Visibility.Visible;
            card.CrewChoices = new[] { (Crew.Full, "FULL", "full"), (Crew.Reduced, "REDUCED", "reduced"), (Crew.Reserve, "RESERVE", "reserve") }
                .Select(k => new Choice
                {
                    Text = k.Item2,
                    Tip = k.Item1 == Crew.Full ? $"A full crew of {u.Item.Crew:N0}." : k.Item1 == Crew.Reduced ? "Half a crew: cheaper, and readiness falls." : "Laid up in reserve with a skeleton crew.",
                    Mark = u.Crew == k.Item1 ? Visibility.Visible : Visibility.Collapsed,
                    Command = new DelegateCommand(_ => Say($"crew {id} {k.Item3}")),
                }).ToList();
        }
        if (u.Item.IsSurface || u.Item.IsSubmarine)
        {
            card.RefitVisibility = Visibility.Visible;
            card.Refit = u.InRefit ? $"{Months(u.RefitUntilDay - c.Today)} left"
                : u.RefitDueDay <= c.Today ? (u.RefitDeferred ? $"Overdue {u.OverdueYears:0.0} years" : "Due now")
                : $"Due in {Months(u.RefitDueDay - c.Today)}";
            card.RefitChoice = new Choice
            {
                Text = u.RefitDeferred ? "ALLOW" : "PUT OFF",
                Tip = u.RefitDeferred ? "Let the refit go ahead when it is due." : "Put the refit off. Readiness falls while it is overdue.",
                Enabled = !u.InRefit,
                Command = new DelegateCommand(_ => Say($"defer {id}" + (u.RefitDeferred ? " off" : ""))),
            };
        }
        if (u.Item.MineLoad > 0)
        {
            card.MineVisibility = Visibility.Visible;
            card.MineChoices = Campaign.FieldsOf(c.Human).Select(f => new Choice
            {
                Text = f.Name.ToUpper(),
                Tip = $"{f.Mines:0} mines laid ({f.LaneMines:0.#} in lane). {u.Item.MineLoad} go aboard each trip." + (f.Declared ? "\nDeclared." : ""),
                Mark = u.PatrolZone == f.Id ? Visibility.Visible : Visibility.Collapsed,
                Command = new DelegateCommand(_ => Say($"assign {id} {f.Id}")),
            }).Append(new Choice
            {
                Text = "MARK FIELD",
                Tip = "Draw the field on the map, as with the map's polygon tool. Close the shape on its first corner.\nThe field must lie in water shallow enough for moored mines.",
                Command = new DelegateCommand(_ => { Shipyard.Hide(); Minefields.Mark(id); }),
            }).ToList();
            var assigned = Campaign.FieldsOf(c.Human).FirstOrDefault(f => f.Id == u.PatrolZone);
            if (assigned != null && !assigned.Declared && assigned.Mines > 0)
            {
                card.MineChoices.Add(new Choice
                {
                    Text = "DECLARE",
                    Tip = $"Declare {assigned.Name} publicly so merchant shipping shuns it (raises outside pressure and supplier blame).",
                    Command = new DelegateCommand(_ => Say($"declarefield {assigned.Id}")),
                });
            }
        }
        if (u.Item.IsShore && !u.Item.IsFixedSite && c.PlacesSites && (u.Unplaced || !u.Item.IsAirbase && !u.Item.Emplaced))
        {
            double hours = Tuning.SiteSetUpHours(u.Item) + (u.Unplaced ? 0 : Tuning.SiteTakeDownHours(u.Item));
            card.SiteVisibility = Visibility.Visible;
            card.SiteChoices = new List<Choice>
            {
                new Choice
                {
                    Text = u.Unplaced ? "PLACE ON MAP" : "MOVE",
                    Tip = (u.Unplaced ? "Click a spot on your own land on the map." : "Click a new spot on your own land on the map.")
                          + $"\nThe site is out of action for {hours:0.#} hours while it {(u.Unplaced ? "sets up" : "packs up, moves and sets up")}."
                          + "\nRight-click or press Escape to stop.",
                    Command = new DelegateCommand(_ => { Shipyard.Hide(); SitePlacer.Start(id); }),
                },
            };
        }
        return card;
    }


    static string DockTag(Campaign c, Unit u)
    {
        if (u.Damage <= 0 && u.SubsystemMask == 0) return "";
        var (docks, docked, queued) = c.DryDockStatus(c.Human);
        if (docked.Contains(u.Id)) return " · DRY DOCKED";
        if (queued.Contains(u.Id)) return $" · DOCK QUEUE ({docks} working)";
        return "";
    }

    static string SupplyTip(Unit u)
    {
        if (!u.Item.IsSupply) return "";
        bool eastern = u.Item.Supplier is "USSR" or "China";
        return eastern
            ? "\nUNREP limit: SS 4 (astern refuelling; 55% rate in SS 4). Munitions transfer: SS 4."
            : "\nUNREP limit: SS 5 (alongside CONREP). Munitions transfer: SS 4.";
    }

    static string SubsystemTip(Unit u)
    {
        if (u.SubsystemMask == 0) return "";
        var lines = new List<string>();
        if (u.PropulsionDamaged) lines.Add("Propulsion damaged: -50% speed (requires dry dock).");
        if (u.SensorsDamaged) lines.Add("Sensors damaged: -50% radar reach (pier-side repair).");
        if (u.WeaponsDamaged) lines.Add("Weapons damaged: launchers degraded (pier-side repair).");
        if (u.FlightDeckDamaged) lines.Add("Flight deck inoperable: fixed-wing aircraft grounded (pier-side repair).");
        if (u.UnderwaterHullHit) lines.Add("Underwater hull breach: requires dry dock.");
        return "\n" + string.Join("\n", lines);
    }

    static string SubsystemText(Unit u)
    {
        if (u.SubsystemMask == 0) return "";
        var tags = new List<string>();
        if (u.PropulsionDamaged) tags.Add("PROPULSION");
        if (u.SensorsDamaged) tags.Add("SENSORS");
        if (u.WeaponsDamaged) tags.Add("WEAPONS");
        if (u.FlightDeckDamaged) tags.Add("DECK");
        if (u.UnderwaterHullHit) tags.Add("HULL BREACH");
        return " · " + string.Join(", ", tags);
    }

    /// <summary>The build-up to war in GOVERNMENT: the warning level, the case for war, the balance of forces, the war's
    /// course and the signs seen. All but your own fleet and the war's open facts are estimates, with your intelligence's
    /// error: see Campaign.DangerSeen.</summary>
    void RefreshOutlook(Campaign c)
    {
        static Visibility Shown(bool b) => b ? Visibility.Visible : Visibility.Collapsed;
        static string Pct(double x) => $"{x * 100:0}%";
        static string Range(double lo, double hi, Func<double, string> f) => f(lo) == f(hi) ? f(lo) : $"{f(lo)}–{f(hi)}";
        bool defender = !c.PlayAttacker;
        OutlookVisibility = Shown(defender);
        CaseVisibility = Shown(defender && c.Phase == Phase.Peace);
        WarFactsVisibility = Shown(c.AtWar);

        // The warning level, as a ladder of five steps.
        var level = c.Warning;
        string[] tips =
        {
            "An attack would cost them more than they will accept, or their navy is far from ready.",
            "An attack would cost them at most 1.5 times what they will accept, and their navy could be ready.",
            "An attack is close to worth it to them, and their navy is within 2 years of ready.",
            "An attack is worth it to them, and their navy is within 6 months of ready.",
            "At war, or in a ceasefire.",
        };
        WarningSteps = Enum.GetValues(typeof(WarningLevel)).Cast<WarningLevel>().Select(w => new Step
        {
            Text = w.ToString().ToUpperInvariant(), Tip = tips[(int)w],
            Reached = Shown(w <= level), Now = Shown(w == level),
        }).ToList();
        WarningText = level.ToString().ToUpperInvariant();
        WarningTip = $"How near war is, as your intelligence staff judge it.\n{tips[(int)level]}";

        // The case for war: losses they accept over what an attack would cost them, and their fleet over what they need.
        var (lo, guess, hi) = c.DangerSeen();
        double Px(double x) => Math.Clamp(x, 0, CaseBarTop) / CaseBarTop * CaseBarWidth;
        CaseLeft = Px(lo);
        CaseWidth = Math.Max(2, Px(hi) - Px(lo));
        CaseGuess = Px(guess);
        CaseText = Range(lo, hi, Pct);
        CaseTip = "How near an attack is to being worth it to them, as your intelligence estimates it.\n"
                  + "The lesser of: the losses they will accept over what an attack would cost them, and their fleet's worth over the worth they need.\n"
                  + "At 100%, an attack is worth it to them once their navy is ready. More ships and shore sites at the objective push it down.\n"
                  + $"The band is your estimate's range: spend on intelligence to narrow it.";

        var enemy = c.EnemyFleetSeen();
        var ready = c.ReadySeen();
        string Months(double m) => m < 1 ? "now" : m < 24 ? $"{m:0} mo" : $"{m / 12:0.#} yr";
        Balance = new List<Fact>
        {
            new Fact { Label = "Your fleet", Value = Campaign.Money(c.Human.FleetValue), Tip = "What your ships, submarines, aircraft and shore sites are worth." },
            new Fact { Label = "Their fleet (estimate)", Value = Range(enemy.low, enemy.high, Campaign.Money), Tip = "What their fleet is worth, as your intelligence estimates it." },
        };
        if (defender && c.Phase == Phase.Peace)
        {
            Balance.Add(new Fact { Label = "They need", Value = $"×{c.NeededFleetRatio:0.00} yours", Tip = "How many times your fleet's worth theirs must be before they attack. It falls the longer their navy has been ready." });
            Balance.Add(new Fact { Label = "Their navy ready (estimate)", Value = ready.high < 1 ? "READY" : Range(ready.low, ready.high, Months), Tip = "When their navy will be ready to attack, as your intelligence estimates it. They do not attack before." });
        }

        // METOC / weather and daylight.
        var (rise, set) = c.DaylightAt(c.Now);
        static string Hm(int m) => $"{m / 60:00}:{m % 60:00}";
        WeatherFacts = new List<Fact>
        {
            new Fact { Label = "Conditions", Value = c.WeatherSummary(), Tip = "Current sea state, wind and sky/visibility across the theatre." },
            new Fact { Label = "Daylight (twilight)", Value = rise == 0 && set == 1440 ? "24h light" : rise == set ? "24h dark" : $"{Hm(rise)} – {Hm(set)}", Tip = "Local civil twilight window for this theatre's latitude and season." },
            new Fact { Label = "METOC outlook", Value = c.WeatherOutlook(), Tip = "Deterministic 24–48h forecast (~80% accurate beyond 12h)." },
        };

        // The war's course.
        WarFacts = new List<Fact>();
        if (c.AtWar)
        {
            WarFacts.Add(new Fact
            {
                Label = "Naval fuel (DFM / JP-5)",
                Value = $"{c.Human.DfmReserve:P0} / {c.Human.Jp5Reserve:P0}",
                Tip = "Pier-side ship fuel (DFM) and aviation fuel (JP-5) reserves, replenished daily by intact refineries, fuel depots and terminals.\nBelow 35%: JP-5 throttles air sorties and DFM slows port refuelling. Keep ships in port or squadrons idle to conserve.",
            });
            if (c.Phase == Phase.Ceasefire)
                WarFacts.Add(new Fact { Label = "Ceasefire", Value = $"{c.CeasefireDaysLeft} d left", Tip = $"Both sides repair and rearm. The war resumes when it ends.\nCeasefire {Tuning.CeasefiresToEndWar} ends the war. The attacker loses unless it has met its aim." });
            else
            {
                double perDay = c.PressurePerDay;
                WarFacts.Add(new Fact
                {
                    Label = "Ceasefire pressure", Value = perDay > 0 ? $"{Pct(c.Pressure)}  +{perDay * 100:0.0}%/d" : Pct(c.Pressure),
                    Tip = $"Outside powers press for a ceasefire. At 100% one starts, for {Tuning.CeasefireDays} days.\n"
                          + $"Ceasefire {Tuning.CeasefiresToEndWar} ends the war. The attacker loses unless it has met its aim.\n"
                          + $"It grows with the share of merchant sailings that do not sail ({Pct(c.TradeNotSailing)} now, the two sides' own trade weighed at {Pct(Tuning.BelligerentTradePressure)})"
                          + (c.WeaponsFree ? ", and with weapons free." : ". Weapons free adds to it."),
                });
            }
            if (c.GoalDaysHeld > 0)
                WarFacts.Add(new Fact { Label = "Objective held", Value = $"{c.GoalDaysHeld} of {c.DaysToHold} d", Tip = $"Days the attacker has held the objective while it controls the waters there. At {c.DaysToHold} it has won." });
            if (defender)
            {
                var will = c.WillSeen();
                WarFacts.Add(new Fact { Label = "Their will to fight (estimate)", Value = Range(will.low, will.high, Pct), Tip = "At 0% they give up the war. It falls each day, and faster as their losses mount." });
            }
        }

        // The signs seen, newest first.
        SignRows = c.Signs.AsEnumerable().Reverse().Take(40).Select(x => new SignRow
        {
            Date = x.When.ToString("d MMM yyyy", System.Globalization.CultureInfo.InvariantCulture),
            Text = x.Text, Up = Shown(x.Trend > 0), Down = Shown(x.Trend < 0), Level = Shown(x.Trend == 0),
        }).ToList();
        SignsEmpty = SignRows.Count == 0 ? "No signs yet." : "";
    }

    void RefreshGovernment(Campaign c)
    {
        static Visibility Shown(bool b) => b ? Visibility.Visible : Visibility.Collapsed;
        BudgetChoices = new[] { 0, 0.1, 0.25, Tuning.MaxBudgetExtra }.Distinct().Select(extra => new Choice
        {
            Text = extra == 0 ? "NORMAL" : $"+{extra:P0}",
            Tip = extra == 0 ? "The normal budget." : $"Ask for {extra:P0} more. Support for the navy falls {Tuning.SupportCostPerExtraPerMonth * extra:P0} each month you have it.",
            Mark = Shown(Math.Abs(c.BudgetExtra - extra) < 0.001),
            Command = new DelegateCommand(_ => Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "budget {0:0}", extra * 100))),
        }).ToList();
        DefenderVisibility = Shown(!c.PlayAttacker);
        if (c.PlayAttacker)
        {
            SupportLabel = "WILL TO FIGHT";
            SupportValue = c.Will * 100;
            SupportText = $"{c.Will:P0}";
            SupportTip = $"Falls {Tuning.WillLossPerDay:P1} each day of war, and faster as your losses mount.\nAt 0% your government gives up the war.";
        }
        else
        {
            SupportLabel = "SUPPORT";
            SupportValue = c.Support * 100;
            SupportText = $"{c.Support:P0}";
            SupportTip = $"Below {Tuning.SupportFloor:P0}, extra money is withdrawn and the budget is cut by {Tuning.BudgetCutWhenSupportFails:P0}.\nShowpiece orders over {Campaign.Money(Tuning.ShowpiecePrice)} raise it.";
        }
        IntelChoices = Enumerable.Range(0, 4).Select(level => new Choice
        {
            Text = level == 0 ? "NONE" : $"{level}",
            Tip = (level == 0 ? "No spending. The enemy's aim and doctrine stay unknown." : $"{Campaign.Money(level * Tuning.IntelCostPerLevel)} a year. Reveals the enemy's aim and doctrine.")
                  + $"\nForce estimates within about ±{Math.Exp(Tuning.IntelError / Math.Pow(2, level)) - 1:P0} of the true count.",
            Mark = Shown(c.Human.IntelLevel == level),
            Command = new DelegateCommand(_ => Say($"intel {level}")),
        }).ToList();
        Suppliers = SacredDefence.Suppliers.All.Select(s =>
        {
            double r = c.Human.RelationWith(s);
            bool cut = c.Human.SparesCut.Contains(s);
            return new Fact
            {
                Label = s,
                Flag = Art.Flag(s),
                Value = cut ? "SPARES STOPPED" : r >= 0.7 ? "FRIENDLY" : r >= 0.3 ? "NEUTRAL" : r >= 0 ? "COOL" : "HOSTILE",
                Tip = $"{s}: {Commands.Mood(r)}",
            };
        }).ToList();
        WarVisibility = Shown(c.AtWar || c.PlayAttacker && c.Phase == Phase.Peace);
        MeasuresHeading = c.AtWar ? "WAR MEASURES" : "WAR";
        if (c.PlayAttacker && !c.AtWar)
            WarMeasures = new List<Choice>
            {
                new Choice
                {
                    Text = "DECLARE WAR", Enabled = true,
                    Tip = $"Start the war against {c.DefenderName}. Your reservists and conscripts are called up at once.",
                    Command = new DelegateCommand(_ => Say("declare")),
                },
            };
        else WarMeasures = new List<Choice>
        {
            new Choice
            {
                Text = $"RESERVISTS {Tuning.ReservistDays} d", Mark = Shown(c.Human.ReservistsRecalled), Enabled = !c.Human.ReservistsRecalled,
                Tip = $"Recall reservists, once a war. They report in {Tuning.ReservistDays} days.",
                Command = new DelegateCommand(_ => Say("reservists")),
            },
            new Choice
            {
                Text = $"CONSCRIPTS {Tuning.ConscriptTrainingDays} d", Mark = Shown(c.Human.ConscriptionFromDay > 0), Enabled = c.Human.ConscriptionFromDay <= 0,
                Tip = $"Call up conscripts for the rest of the war. The first finish training in {Tuning.ConscriptTrainingDays} days.",
                Command = new DelegateCommand(_ => Say("conscripts")),
            },
        };
        if (c.AtWar && c.HasLanes)
        {
            var own = c.ClosureBy(c.Human);
            string theirs = c.ClosureBy(c.Computer) switch
            {
                Closure.Blockade => "\n\nThe enemy has declared a blockade of your ports.",
                Closure.Exclusion => "\n\nThe enemy has declared an exclusion zone over the lanes.",
                _ => "",
            };
            WarMeasures.Add(new Choice
            {
                Text = "BLOCKADE", Mark = Shown(own >= Closure.Blockade), Enabled = own < Closure.Blockade,
                Tip = $"Blockade the enemy's ports. {Tuning.ClosureStops:P0} of ships bound for them stay away while your forces control a lane area alone."
                      + "\nShips still bound for them are hostile to your forces. Through traffic and your own trade sail on.\nSuppliers cool a little." + theirs,
                Command = new DelegateCommand(_ => Say("blockade")),
            });
            WarMeasures.Add(new Choice
            {
                Text = "EXCLUSION ZONE", Mark = Shown(own >= Closure.Exclusion), Enabled = own < Closure.Exclusion,
                Tip = $"Close the shipping lanes to all but your own trade. {Tuning.ClosureStops:P0} of the enemy's trade and of through traffic stay away while your forces control a lane area alone."
                      + "\nShips that sail in anyway are hostile to your forces.\nOutside pressure for a ceasefire grows fast, and suppliers cool." + theirs,
                Command = new DelegateCommand(_ => Say("exclusion")),
            });
        }
        if (c.AtWar)
            foreach (var f in Campaign.FieldsOf(c.Human).Where(f => !f.Declared && f.Mines > 0))
                WarMeasures.Add(new Choice
                {
                    Text = $"DECLARE {f.Name.ToUpper()}",
                    Tip = $"Declare {f.Name} ({f.Mines:0} mines, {f.LaneMines:0.#} in lane) publicly so merchant shipping shuns it.\nRaises outside pressure and supplier blame, available even if its minelayer is lost or reassigned.",
                    Command = new DelegateCommand(_ => Say($"declarefield {f.Id}")),
                });
        RefreshOutlook(c);
        RefreshLadder(c);
        Debts = c.Human.Debts.Where(d => d.PaymentsLeft > 0).Select(d => new Fact
        {
            Label = d.Supplier,
            Flag = Art.Flag(d.Supplier),
            Value = $"{Campaign.Money(d.MonthlyPayment)}/mo, {d.PaymentsLeft} mo",
            Tip = $"{Campaign.Money(d.MonthlyPayment * d.PaymentsLeft)} still owed.",
        }).ToList();
    }

    static string Months(int days) => $"{Math.Max(1, (days + Tuning.DaysPerMonth - 1) / Tuning.DaysPerMonth)} mo";
}
