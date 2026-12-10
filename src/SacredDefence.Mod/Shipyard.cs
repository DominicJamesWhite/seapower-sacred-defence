using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;
using UnityEngine;
using Panel_ = Noesis.Panel;

namespace SacredDefence.Mod;

/// <summary>
/// The campaign's windows in the Tactical View: SHIPYARD, STORES, FLEET and GOVERNMENT, each opened from its own button.
/// Only in the campaign mission.
/// <list type="bullet">
/// <item>The buttons sit in a row at the top of the screen, centred under the game's compass, where Survivors shows its
/// readout. They take the style of the game's window buttons, each with its icon and its name.</item>
/// <item>Each window is the game's own Window control with the game's window template, opened and closed through the
/// game's window host, as the bar's buttons do. All four show the one ShipyardModel.</item>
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
        new Panel { Header = "SHIPYARD", View = "Shipyard.xaml", Icon = "shipyard", Tip = "Shipyard", Width = 1100, Height = 640 },
        new Panel { Header = "STORES", View = "Stores.xaml", Icon = "stores", Tip = "Stores", Width = 640, Height = 300 },
        new Panel { Header = "FLEET", View = "Fleet.xaml", Icon = "fleet", Tip = "Fleet", Width = 1100, Height = 640 },
        new Panel { Header = "GOVERNMENT", View = "Government.xaml", Icon = "government", Tip = "Government", Width = 700, Height = 520 },
    };

    static MainGameView attachedTo;
    static bool listening;
    internal static readonly ShipyardModel Model = new ShipyardModel();

    /// <summary>How far below the top of the screen the row sits, in the game's 1080p units: Survivors' readout height.</summary>
    const float RowTop = 40;

    /// <summary>Called once a second while the campaign mission runs: adds the buttons to each new Tactical View.</summary>
    internal static void Tick()
    {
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
            // The icon with its name beside it, in the game's own button style.
            var label = new TextBlock { Text = p.Header, FontSize = 12, Margin = new Thickness(2, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(p.Image);
            content.Children.Add(label);
            p.Button = new ToggleButton { Focusable = false, Height = 32, Margin = new Thickness(2, 0, 2, 0), Style = anchor.Style, Content = content, ToolTip = p.Tip };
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

    /// <summary>The game's Window with the template the Formation Manager's window uses. Each opens a little below and to
    /// the right of the one before, so they do not hide each other.</summary>
    static SeapowerUI.Window Build(Panel p)
    {
        int i = Array.IndexOf(panels, p);
        var w = new SeapowerUI.Window
        {
            Header = p.Header, CanResize = true, Width = p.Width, Height = p.Height, MinWidth = Math.Min(p.Width, 840), MinHeight = 240,
            X = 200 + 30 * i, Y = 120 + 30 * i, Content = Views.Load(p.View), DataContext = Model,
        };
        // The window's close button asks the game's window host about the window's data, which here is the shared model,
        // so the host would refuse it. The window's own close action unticks its button instead, which closes it.
        w.CloseAction = new Act(() => { if (p.Button != null) p.Button.IsChecked = false; });
        if (MainGameView.Instance.TryFindResource(typeof(SeapowerUI.ViewModels.FormationManagerViewModel)) is DataTemplate t
            && t.Resources != null)
        {
            w.Resources.MergedDictionaries.Add(t.Resources);
            if (t.Resources["WindowLayout"] is ControlTemplate layout) w.Template = layout;
        }
        if (w.Template == null) Entry.Log.LogWarning($"{p.Header}: the game's window template was not found; the window has the default look.");
        return w;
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
/// <item>GOVERNMENT: budget, intelligence, suppliers, debts and the war measures.</item>
/// </list>
/// </summary>
public sealed class ShipyardModel : Observable
{
    /// <summary>
    /// The game's own unit reference for one type, as its right-click Info shows it, drawn inside our window: the game's
    /// ObjectInformationView with the browsing tree hidden. Made again only when the type changes.
    /// </summary>
    sealed class Reference
    {
        string key;
        SeapowerUI.ViewModels.ObjectInformationViewModel model;
        public FrameworkElement View { get; private set; }

        /// <summary>Shows a type, or nothing. Returns whether the view changed.</summary>
        public bool Show(string type)
        {
            if (type == key) return false;
            model?.Dispose();
            (key, model, View) = (type, null, null);
            if (type == null) return true;
            try
            {
                model = new SeapowerUI.ViewModels.ObjectInformationViewModel(MainGameView.Instance, type, 0, false, null);
                View = new SeapowerUI.ObjectInformationView { DataContext = model };
            }
            catch (Exception e)
            {
                Entry.Log.LogWarning($"The game's reference for {type} did not open: {e.Message}");
                (model, View) = (null, null);
            }
            return true;
        }
    }

    readonly Reference builderRef = new Reference(), offerRef = new Reference(), unitRef = new Reference();
    public FrameworkElement BuilderReference => builderRef.View;
    public FrameworkElement OfferReference => offerRef.View;
    public FrameworkElement UnitReference => unitRef.View;

    /// <summary>Lets go of the game's reference views, as the mission closes.</summary>
    internal void ClearReferences()
    {
        builderRef.Show(null);
        offerRef.Show(null);
        unitRef.Show(null);
    }

    public sealed class Fact
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public string Tip { get; set; }
        public ICommand Act { get; set; }
        public Visibility ActVisibility => Act == null ? Visibility.Collapsed : Visibility.Visible;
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

    static readonly Brush Clear = new SolidColorBrush(Noesis.Color.FromArgb(0, 0, 0, 0));
    static readonly Brush Chosen = new SolidColorBrush(Noesis.Color.FromArgb(255, 255, 203, 140));

    Item selected;
    int selectedOffer = -1, selectedUnit = -1;
    int quantity = 1;

    public List<Fact> Money { get; private set; } = new List<Fact>();
    public string Answer { get; private set; } = "";

    // BUILDER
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
    public bool CanAdd => selected != null && selected.CanOrder && Session.Commands.Campaign.Human.WillSell(selected);

    // SECOND-HAND
    public List<Row> Offers { get; private set; } = new List<Row>();
    public List<Fact> OfferDetails { get; private set; } = new List<Fact>();
    public string OfferName { get; private set; } = "";
    public string OfferEmpty { get; private set; } = "";
    public string BuyUsedText { get; private set; } = "BUY";
    public bool CanBuyUsed { get; private set; }

    // STORES
    public List<Store> Stores { get; private set; } = new List<Store>();

    // FLEET
    public List<Row> Fleet { get; private set; } = new List<Row>();
    public List<Fact> UnitDetails { get; private set; } = new List<Fact>();
    public string UnitName { get; private set; } = "";
    public Visibility UnitVisibility { get; private set; } = Visibility.Collapsed;
    public Visibility RefitVisibility { get; private set; } = Visibility.Collapsed;
    public string DeferText { get; private set; } = "PUT OFF REFIT";
    public List<Choice> MineChoices { get; private set; } = new List<Choice>();
    public Visibility MineVisibility { get; private set; } = Visibility.Collapsed;
    public List<Choice> SiteChoices { get; private set; } = new List<Choice>();
    public Visibility SiteVisibility { get; private set; } = Visibility.Collapsed;
    public bool CanDefer { get; private set; }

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
    /// <summary>Shown only to a defender: an attacker's budget is fixed, and it has no coast of its own to fortify.</summary>
    public Visibility DefenderVisibility { get; private set; } = Visibility.Visible;
    public string SupportLabel { get; private set; } = "SUPPORT";
    public string MeasuresHeading { get; private set; } = "WAR MEASURES";

    public ICommand More { get; }
    public ICommand Fewer { get; }
    public ICommand Add { get; }
    public ICommand BuyUsed { get; }
    public ICommand FullCrew { get; }
    public ICommand ReducedCrew { get; }
    public ICommand ReserveCrew { get; }
    public ICommand Defer { get; }

    public ShipyardModel()
    {
        More = new DelegateCommand(_ => { quantity = Math.Min(24, quantity + 1); Refresh(); });
        Fewer = new DelegateCommand(_ => { quantity = Math.Max(1, quantity - 1); Refresh(); });
        Add = new DelegateCommand(_ => Buy());
        BuyUsed = new DelegateCommand(_ => { if (selectedOffer >= 0) Say($"buyused {selectedOffer}"); });
        FullCrew = new DelegateCommand(_ => SetCrew("full"));
        ReducedCrew = new DelegateCommand(_ => SetCrew("reduced"));
        ReserveCrew = new DelegateCommand(_ => SetCrew("reserve"));
        Defer = new DelegateCommand(_ =>
        {
            var u = ChosenUnit(Session.Commands?.Campaign);
            if (u != null) Say($"defer {u.Id}" + (u.RefitDeferred ? " off" : ""));
        });
    }

    void SetCrew(string level)
    {
        if (selectedUnit >= 0) Say($"crew {selectedUnit} {level}");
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

    Unit ChosenUnit(Campaign c) => c?.Human.Afloat.FirstOrDefault(u => u.Id == selectedUnit);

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
        Money = new List<Fact>
        {
            new Fact { Label = "FUNDS", Value = Campaign.Money(c.Human.Treasury), Tip = "Prices are in today's US dollars and include the first load of missiles." },
            new Fact { Label = "BUDGET", Value = $"{Campaign.Money(c.HumanBudget)}/yr" },
            new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(running)}/yr" },
            new Fact { Label = "PEOPLE", Value = $"{Math.Max(0, Campaign.Spare(c.Human)):N0}", Tip = $"Trained people not yet in a crew. {c.Human.Intake:N0} are trained a year." },
        };
        RefreshBuilder(c);
        RefreshOffers(c);
        RefreshStores(c);
        RefreshFleet(c);
        // The game's reference follows each list's choice, and is told to redraw only when the type changes.
        if (builderRef.Show(selected?.Key)) Changed(nameof(BuilderReference));
        if (offerRef.Show(c.Offers.FirstOrDefault(o => o.Id == selectedOffer)?.Item.Key)) Changed(nameof(OfferReference));
        if (unitRef.Show(ChosenUnit(c)?.Item.Key)) Changed(nameof(UnitReference));
        RefreshGovernment(c);
        foreach (var name in new[] { nameof(Money), nameof(Answer),
                     nameof(Ships), nameof(Submarines), nameof(Aircraft), nameof(Ground), nameof(Details), nameof(Orders),
                     nameof(DetailName), nameof(Quantity), nameof(QuantityVisibility), nameof(AddText), nameof(CanAdd),
                     nameof(Offers), nameof(OfferDetails), nameof(OfferName), nameof(OfferEmpty), nameof(BuyUsedText), nameof(CanBuyUsed),
                     nameof(Stores),
                     nameof(Fleet), nameof(UnitDetails), nameof(UnitName), nameof(UnitVisibility), nameof(RefitVisibility),
                     nameof(DeferText), nameof(CanDefer), nameof(MineChoices), nameof(MineVisibility), nameof(SiteChoices), nameof(SiteVisibility),
                     nameof(BudgetChoices), nameof(IntelChoices), nameof(WarMeasures), nameof(Suppliers), nameof(Debts),
                     nameof(SupportText), nameof(SupportTip), nameof(SupportValue), nameof(WarVisibility),
                     nameof(DefenderVisibility), nameof(SupportLabel), nameof(MeasuresHeading) })
            Changed(name);
    }

    void RefreshBuilder(Campaign c)
    {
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
            new Fact { Label = "SUPPLIER", Value = selected.Supplier },
        };
        Orders = c.Human.Orders.Select((o, n) => new Fact
        {
            Label = Names.ShortClass(o.Item) + (o.UsedAgeYears >= 0 ? " (second-hand)" : ""),
            Value = $"{o.MonthsLeft} mo",
            Tip = o.UsedAgeYears >= 0 ? "A second-hand ship cannot be cancelled." : $"Cancel {o.Item.Name}",
            Act = o.UsedAgeYears >= 0 ? null : new DelegateCommand(_ => Say($"cancel {n + 1}")),
        }).ToList();
    }

    List<Row> Rows(Campaign c, IEnumerable<Item> items) => items.OrderBy(i => i.Price).Select(item =>
    {
        bool sells = c.Human.WillSell(item) && item.CanOrder;
        var it = item;
        return new Row
        {
            Flag = Names.Flag(item.Supplier),
            Name = Names.ShortClass(item),
            Price = Campaign.Money(item.Price),
            Tip = item.Name + (sells ? "" : item.CanOrder ? $"\n{item.Supplier} will not sell it to you now." : "\nNo longer built."),
            Opacity = sells ? 1 : 0.45,
            Border = item == selected ? Chosen : Clear,
            Select = new DelegateCommand(_ => { selected = it; quantity = 1; Answer = ""; Refresh(); }),
        };
    }).ToList();

    void RefreshOffers(Campaign c)
    {
        var terms = c.Offers.OrderBy(o => o.Item.Supplier).ThenBy(o => o.Item.Kind).Select(o => c.TermsFor(c.Human, o)).ToList();
        if (terms.All(t => t.Id != selectedOffer)) selectedOffer = -1;
        Offers = terms.Select(t =>
        {
            bool sells = c.Human.WillSell(t.Item);
            int id = t.Id;
            return new Row
            {
                Flag = Names.Flag(t.Item.Supplier),
                Name = $"{Names.ShortClass(t.Item)}, {t.AgeYears:0} yr",
                Price = Campaign.Money(t.Price),
                Tip = t.Item.Name + (sells ? "" : $"\n{t.Item.Supplier} will not sell it to you now."),
                Opacity = sells ? 1 : 0.45,
                Border = id == selectedOffer ? Chosen : Clear,
                Select = new DelegateCommand(_ => { selectedOffer = id; Answer = ""; Refresh(); }),
            };
        }).ToList();
        OfferEmpty = terms.Count == 0 ? "No hulls are offered now. Suppliers make offers each January." : "";
        var chosen = terms.FirstOrDefault(t => t.Id == selectedOffer);
        OfferName = chosen?.Item.Name ?? "";
        OfferDetails = chosen == null ? new List<Fact>() : new List<Fact>
        {
            new Fact { Label = "AGE", Value = $"{chosen.AgeYears:0} years" },
            chosen.Credit
                ? new Fact { Label = "PRICE", Value = $"{Campaign.Money(chosen.MonthlyPayment)}/mo", Tip = $"{chosen.Payments / 12} years of payments, {Campaign.Money(chosen.Price)} in all, {chosen.Discount:P0} off the new price." }
                : new Fact { Label = "PRICE", Value = Campaign.Money(chosen.Price), Tip = $"{chosen.Price / chosen.Item.Price:P0} of the new price." },
            new Fact { Label = "NEW PRICE", Value = Campaign.Money(chosen.Item.Price) },
            new Fact { Label = "DELIVERY", Value = $"{chosen.DeliveryMonths} months", Tip = chosen.DeliveryMonths > Tuning.UsedHandoverMonths ? "Includes the crew's training with the seller." : null },
            new Fact { Label = "OFFER OPEN", Value = $"{chosen.MonthsLeft} months" },
            new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(chosen.Item.RunningCost)}/yr", Tip = "When new. Older hulls cost more to run." },
            new Fact { Label = "SUPPLIER", Value = chosen.Item.Supplier },
        };
        CanBuyUsed = chosen != null && c.Human.WillSell(chosen.Item);
        BuyUsedText = chosen == null ? "BUY" : $"BUY   {Campaign.Money(chosen.Credit ? chosen.MonthlyPayment : chosen.Price)}";
    }

    void RefreshStores(Campaign c)
    {
        Stores = new[] { (WeaponClass.AntiShip, "ANTI-SHIP", "ship"), (WeaponClass.AntiAir, "ANTI-AIR", "air"), (WeaponClass.AntiSub, "ANTI-SUBMARINE", "sub") }
            .Select(k =>
            {
                var (cls, name, word) = k;
                double reload = c.Human.Afloat.Sum(u => u.Item.LoadOf(cls) * u.Item.RoundPriceOf(cls));
                double coming = c.Human.StockOrders.Where(o => o.Class == cls).Sum(o => o.Value);
                return new Store
                {
                    Name = name,
                    InStore = Campaign.Money(c.Human.Stock.GetValueOrDefault(cls)),
                    OnOrder = Campaign.Money(coming),
                    Reload = Campaign.Money(reload),
                    Tip = $"One full reload of the fleet's {name.ToLower()} weapons costs {Campaign.Money(reload)}. An order arrives in {Tuning.StockDeliveryMonths} months.",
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
            InStore = $"{c.Human.MinesInStock}",
            OnOrder = $"{coming}",
            Reload = Campaign.Money(mines.Price),
            OrderText = $"ORDER {Tuning.MinesPerField}",
            Tip = $"{Tuning.MinesPerField} moored mines cost {Campaign.Money(mines.Price)} and arrive in {mines.BuildMonths} months.\nMinelayers carry them from their home port to the field they are given.",
            Order = new DelegateCommand(_ => Say($"buy {number} 1")),
        });
    }

    void RefreshFleet(Campaign c)
    {
        var units = c.Human.Afloat.Where(u => !u.Item.IsAircraft)
            .OrderBy(u => u.Item.IsShore).ThenBy(u => u.Item.IsSubmarine).ThenByDescending(u => u.Item.Price).ToList();
        if (units.All(u => u.Id != selectedUnit)) selectedUnit = -1;
        Fleet = units.Select(u =>
        {
            int id = u.Id;
            return new Row
            {
                Flag = Names.Flag(u.Item.Supplier),
                Name = $"{Names.ShortClass(u.Item)} {u.Id}",
                Price = u.InRefit ? "REFIT" : u.Unplaced ? "UNPLACED" : c.SiteAway(u) ? "SETTING UP" : $"{u.Readiness:P0}",
                Tip = $"{u.Name}\nCrew: {u.Crew.ToString().ToLower()}. Readiness {u.Readiness:P0}.",
                Opacity = u.InRefit || u.Crew == Crew.None || c.SiteAway(u) ? 0.45 : 1,
                Border = id == selectedUnit ? Chosen : Clear,
                Select = new DelegateCommand(_ => { selectedUnit = id; Answer = ""; Refresh(); }),
            };
        }).ToList();
        var chosen = ChosenUnit(c);
        UnitName = chosen?.Name ?? "";
        UnitVisibility = chosen != null && chosen.Item.Crew > 0 ? Visibility.Visible : Visibility.Collapsed;
        bool refits = chosen != null && (chosen.Item.IsSurface || chosen.Item.IsSubmarine);
        RefitVisibility = refits ? Visibility.Visible : Visibility.Collapsed;
        CanDefer = refits && !chosen.InRefit;
        DeferText = chosen != null && chosen.RefitDeferred ? "ALLOW REFIT" : "PUT OFF REFIT";
        RefreshMines(c, chosen);
        RefreshSite(c, chosen);
        if (chosen == null) { UnitDetails = new List<Fact>(); return; }
        string refit = !refits ? "-"
            : chosen.InRefit ? $"{Months(chosen.RefitUntilDay - c.Today)} left"
            : chosen.RefitDueDay <= c.Today ? (chosen.RefitDeferred ? $"overdue {chosen.OverdueYears:0.0} yr" : "due now")
            : $"in {Months(chosen.RefitDueDay - c.Today)}";
        UnitDetails = new List<Fact>
        {
            new Fact { Label = "CREW", Value = chosen.Crew.ToString().ToUpper(), Tip = chosen.Item.Crew > 0 ? $"A full crew is {chosen.Item.Crew:N0} people." : null },
            new Fact { Label = "READINESS", Value = $"{chosen.Readiness:P0}", Tip = $"Moving towards {chosen.TargetReadiness:P0}." },
            new Fact { Label = "DAMAGE", Value = $"{1 - chosen.Strength:P0}" },
            new Fact { Label = "AGE", Value = $"{chosen.AgeYears:0} years" },
            new Fact { Label = "RUNNING COST", Value = $"{Campaign.Money(chosen.RunningCostPerYear)}/yr" },
            new Fact { Label = "REFIT", Value = refit, Tip = chosen.RefitDeferred ? "Put off. Readiness falls while the refit is overdue." : null },
        };
    }

    /// <summary>A shore site's spot: PLACE ON MAP for a new site, MOVE for one already placed. An airbase does not move.</summary>
    void RefreshSite(Campaign c, Unit chosen)
    {
        bool site = chosen != null && chosen.Item.IsShore && c.PlacesSites && (chosen.Unplaced || !chosen.Item.IsAirbase);
        SiteVisibility = site ? Visibility.Visible : Visibility.Collapsed;
        if (!site) { SiteChoices = new List<Choice>(); return; }
        int id = chosen.Id;
        double hours = Tuning.SiteSetUpHours(chosen.Item) + (chosen.Unplaced ? 0 : Tuning.SiteTakeDownHours(chosen.Item));
        double left = (chosen.SettingUpUntil - c.NowMinutes) / 60;
        SiteChoices = new List<Choice>
        {
            new Choice
            {
                Text = chosen.Unplaced ? "PLACE ON MAP" : "MOVE",
                Tip = (chosen.Unplaced ? "Click a spot on your own land on the map." : "Click a new spot on your own land on the map.")
                      + $"\nThe site is out of action for {hours:0.#} hours while it {(chosen.Unplaced ? "sets up" : "packs up, moves and sets up")}."
                      + "\nRight-click or press Escape to stop."
                      + (left > 0 ? $"\nReady in {left:0.#} hours." : ""),
                Command = new DelegateCommand(_ => { Shipyard.Hide(); SitePlacer.Start(id); }),
            },
        };
    }

    /// <summary>A minelayer's choice of field: each of the player's fields, and a new one marked on the map.</summary>
    void RefreshMines(Campaign c, Unit chosen)
    {
        bool lays = chosen != null && chosen.Item.MineLoad > 0 && !chosen.Item.IsAircraft;
        MineVisibility = lays ? Visibility.Visible : Visibility.Collapsed;
        if (!lays) { MineChoices = new List<Choice>(); return; }
        int id = chosen.Id;
        MineChoices = Campaign.FieldsOf(c.Human).Select(f => new Choice
        {
            Text = f.Name.ToUpper(),
            Tip = $"{f.Mines:0} mines laid. {chosen.Item.MineLoad} go aboard each trip.",
            Mark = chosen.PatrolZone == f.Id ? Visibility.Visible : Visibility.Collapsed,
            Command = new DelegateCommand(_ => Say($"assign {id} {f.Id}")),
        }).Append(new Choice
        {
            Text = "MARK FIELD",
            Tip = "Draw the field on the map, as with the map's polygon tool. Close the shape on its first corner.\nThe field must lie in water shallow enough for moored mines.",
            Command = new DelegateCommand(_ => { Shipyard.Hide(); Minefields.Mark(id); }),
        }).ToList();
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
                Label = $"{Names.Flag(s)}  {s}",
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
                Text = "WEAPONS FREE", Mark = Shown(c.WeaponsFree), Enabled = !c.WeaponsFree,
                Tip = "Let your forces attack the enemy's coast and ports.\nOutside pressure for a ceasefire grows faster, and suppliers cool.",
                Command = new DelegateCommand(_ => Say("weaponsfree")),
            },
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
        // Only a defender waits for weapons free; an attacker's forces may strike anywhere from the start.
        if (c.PlayAttacker && c.AtWar) WarMeasures.RemoveAt(0);
        if (c.AtWar && c.Lanes.Length > 0)
            WarMeasures.Add(new Choice
            {
                Text = "CLOSE LANES", Mark = Shown(c.LanesClosedBy == c.Human), Enabled = c.LanesClosedBy == null,
                Tip = c.LanesClosedBy == c.Computer ? "The enemy has closed the shipping lanes."
                    : $"Declare the shipping lanes closed. {Tuning.ClosureStops:P0} of merchant ships stay away.\nOutside pressure for a ceasefire grows fast, and suppliers cool.",
                Command = new DelegateCommand(_ => Say("closelanes")),
            });
        Debts = c.Human.Debts.Where(d => d.PaymentsLeft > 0).Select(d => new Fact
        {
            Label = $"{Names.Flag(d.Supplier)}  {d.Supplier}",
            Value = $"{Campaign.Money(d.MonthlyPayment)}/mo, {d.PaymentsLeft} mo",
            Tip = $"{Campaign.Money(d.MonthlyPayment * d.PaymentsLeft)} still owed.",
        }).ToList();
    }

    static string Months(int days) => $"{Math.Max(1, (days + Tuning.DaysPerMonth - 1) / Tuning.DaysPerMonth)} mo";
}
