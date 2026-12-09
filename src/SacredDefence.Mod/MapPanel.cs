using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// The bar across the top of our campaign map, and the drawer below it on the right: the fleet, the shipyard, stores,
/// government, battles and the log. Every action runs one of the campaign's orders through the session, so it is saved
/// and played again on load as a typed order would be.
/// </summary>
static class MapPanel
{
    static readonly Dictionary<string, string> KindNames = new Dictionary<string, string>
    {
        ["boat"] = "Missile and patrol boats", ["submarine"] = "Submarines", ["sweeper"] = "Minesweepers", ["frigate"] = "Frigates",
        ["destroyer"] = "Destroyers", ["cruiser"] = "Cruisers", ["carrier"] = "Aircraft carriers", ["landing"] = "Landing ships",
        ["supply"] = "Supply ships", ["battery"] = "Coastal missile batteries", ["minefield"] = "Mines", ["strike"] = "Strike aircraft",
        ["fighter"] = "Fighters", ["patrol"] = "Maritime patrol aircraft", ["aew"] = "Airborne early warning", ["helicopter"] = "Helicopters",
        ["samsite"] = "Surface-to-air missile sites", ["radar"] = "Radar sites", ["airbase"] = "Airbases",
    };

    static readonly Dictionary<WeaponClass, (string name, string word)> Classes = new Dictionary<WeaponClass, (string, string)>
    {
        [WeaponClass.AntiShip] = ("Anti-ship missiles and torpedoes", "ship"),
        [WeaponClass.AntiAir] = ("Anti-air missiles", "air"),
        [WeaponClass.AntiSub] = ("Anti-submarine weapons", "sub"),
    };

    /// <summary>A line of text and a button that runs an order.</summary>
    public sealed class Choice
    {
        public string Text { get; set; }
        public string Detail { get; set; }
        public string ButtonText { get; set; }
        public bool Enabled { get; set; } = true;
        public bool HasButton => ButtonText != null;
        public bool HasDetail => !string.IsNullOrEmpty(Detail);
        public ICommand Command { get; set; }
    }

    /// <summary>A heading, or an item for sale.</summary>
    public sealed class ShopRow
    {
        public bool IsHeading { get; set; }
        public bool IsItem => !IsHeading;
        public string Heading { get; set; }
        public string Name { get; set; }
        public string Detail { get; set; }
        public string Price { get; set; }
        public string ButtonText { get; set; }
        public bool Enabled { get; set; }
        public ICommand BuyCommand { get; set; }
    }

    /// <summary>One of the player's units, with its crew and refit orders, and a box to pick it for orders on the map.</summary>
    public sealed class UnitRow : Observable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Where { get; set; }
        public string State { get; set; }
        /// <summary>Fuel left as a percentage, or null when it is not shown; what it lasts, for the tooltip; and whether the
        /// ship is heading home for fuel.</summary>
        public string FuelText { get; set; }
        public string FuelTip { get; set; }
        public bool FuelLow { get; set; }
        public bool HasFuel => FuelText != null;
        public string CrewText { get; set; }
        public string RefitText { get; set; }
        public bool HasRefit => RefitText != null;
        public bool CanMove { get; set; }
        public ICommand CrewCommand { get; set; }
        public ICommand RefitCommand { get; set; }

        public bool Picked
        {
            get => Model.Picked.Contains(Id);
            set
            {
                if (value) Model.Picked.Add(Id);
                else Model.Picked.Remove(Id);
                Changed();
                MapSession.PickedChanged();
            }
        }
    }

    /// <summary>One of the player's named groups, in the fleet panel.</summary>
    public sealed class GroupRow
    {
        public string Name { get; set; }
        public string Detail { get; set; }
        public ICommand ShowCommand { get; set; }
        public ICommand AddCommand { get; set; }
    }

    public sealed class Model : Observable
    {
        /// <summary>Units picked in the fleet list. While any are, a right-click on the map sends them, not the selected force.</summary>
        internal static readonly HashSet<int> Picked = new HashSet<int>();

        string tab = "";

        public string Status { get; private set; } = "";
        public string Message { get; private set; } = "Select one of your forces, then right-click the zone it should go to.";
        public string NextText { get; private set; } = "NEXT MONTH";
        public bool HasNext => NextText != null;

        public bool ShowDrawer => tab != "";
        public bool ShowFleet => tab == "fleet";
        public bool ShowShipyard => tab == "shipyard";
        public bool ShowStores => tab == "stores";
        public bool ShowGovernment => tab == "government";
        public bool ShowBattles => tab == "battles";
        /// <summary>The tactical view opens in war and in a ceasefire.</summary>
        public bool ShowTactical => Session.Commands?.Campaign?.AtWar == true;
        public ICommand TacticalCommand { get; }
        public bool ShowLog => tab == "log";
        public string DrawerTitle => tab switch
        {
            "fleet" => "FLEET", "shipyard" => "SHIPYARD", "stores" => "STORES", "government" => "GOVERNMENT",
            "battles" => "BATTLES", "log" => "LOG", _ => "",
        };

        public string FleetHint { get; private set; }
        public bool HasSelected { get; private set; }
        public bool SelectedIsGroup { get; private set; }
        public string SelectedTitle { get; private set; }
        public string SelectedDetail { get; private set; }
        public List<UnitRow> SelectedUnits { get; private set; } = new List<UnitRow>();
        public string RenameText { get; set; } = "";
        public List<GroupRow> Groups { get; private set; } = new List<GroupRow>();
        public bool HasGroups => Groups.Count > 0;
        public List<UnitRow> Reserve { get; private set; } = new List<UnitRow>();
        public bool HasPicked { get; private set; }
        public string PickedText { get; private set; }
        public string NewGroupName { get; set; } = "";
        public ICommand RenameCommand { get; }
        public ICommand FormCommand { get; }
        public ICommand LeaveCommand { get; }
        public List<string> OnOrder { get; private set; } = new List<string>();
        public bool HasOnOrder => OnOrder.Count > 0;

        public List<ShopRow> Shop { get; private set; } = new List<ShopRow>();
        public string ShopMoney { get; private set; }
        public List<Choice> Used { get; private set; } = new List<Choice>();
        public string UsedHint { get; private set; }

        public List<Choice> Stock { get; private set; } = new List<Choice>();
        public string MinesText { get; private set; }
        public List<Choice> MineZones { get; private set; } = new List<Choice>();

        public List<string> Politics { get; private set; } = new List<string>();
        public List<Choice> Budget { get; private set; } = new List<Choice>();
        public List<Choice> Intel { get; private set; } = new List<Choice>();
        public List<string> EnemyEstimate { get; private set; } = new List<string>();
        public List<string> SupplierMoods { get; private set; } = new List<string>();
        public bool ShowWarMeasures { get; private set; }
        public List<Choice> WarMeasures { get; private set; } = new List<Choice>();

        public List<Choice> BattleList { get; private set; } = new List<Choice>();
        public string BattleHint { get; private set; }

        public List<string> LogLines { get; private set; } = new List<string>();

        public ICommand BackCommand { get; } = new DelegateCommand(_ => MapSession.Close());
        public ICommand NextCommand { get; }
        public ICommand FleetTab { get; }
        public ICommand ShipyardTab { get; }
        public ICommand StoresTab { get; }
        public ICommand GovernmentTab { get; }
        public ICommand LogTab { get; }
        public ICommand CloseDrawer { get; }
        public ICommand AutoAll { get; }
        public ICommand ClearPicked { get; }
        public ICommand NewCampaign { get; }
        public string NewCampaignText => confirmNew ? "PRESS AGAIN TO START OVER" : "NEW CAMPAIGN";
        bool confirmNew;

        public Model()
        {
            NextCommand = new DelegateCommand(_ => Next());
            TacticalCommand = new DelegateCommand(_ => Session.Answer("tactical open"));
            FleetTab = new DelegateCommand(_ => Open("fleet"));
            ShipyardTab = new DelegateCommand(_ => Open("shipyard"));
            StoresTab = new DelegateCommand(_ => Open("stores"));
            GovernmentTab = new DelegateCommand(_ => Open("government"));
            LogTab = new DelegateCommand(_ => Open("log"));
            CloseDrawer = new DelegateCommand(_ => { tab = ""; Refresh(); });
            AutoAll = new DelegateCommand(_ => Do("auto"));
            ClearPicked = new DelegateCommand(_ => { Picked.Clear(); Refresh(); });
            RenameCommand = new DelegateCommand(_ =>
            {
                var name = Clean(RenameText);
                if (selectedGroup > 0 && name.Length > 0) Do($"rename {selectedGroup} {name}");
            });
            FormCommand = new DelegateCommand(_ =>
            {
                var name = Clean(NewGroupName);
                if (Picked.Count == 0) return;
                if (name.Length == 0) name = $"Task Group {Session.Commands.Campaign.Player.NextGroup}";
                var ids = string.Join(",", Picked);
                Picked.Clear();
                NewGroupName = "";
                Do($"form {ids} {name}");
            });
            LeaveCommand = new DelegateCommand(_ =>
            {
                if (Picked.Count == 0) return;
                var ids = string.Join(",", Picked);
                Picked.Clear();
                Do($"leave {ids}");
            });
            NewCampaign = new DelegateCommand(_ =>
            {
                if (!confirmNew)
                {
                    confirmNew = true;
                    Changed(nameof(NewCampaignText));
                    return;
                }
                confirmNew = false;
                Picked.Clear();
                Session.New(System.Environment.TickCount & 0x7fffffff);
                tab = "";
                Show("A new campaign has started. Your old one is gone.");
                MapSession.Sync();
                Changed(nameof(NewCampaignText));
            });
            var c = Session.Commands?.Campaign;
            if (c != null && c.PendingBattles.Count > 0) tab = "battles";
            Refresh();
        }

        /// <summary>A name as one line of plain words, so it reads back from the save as it was typed.</summary>
        static string Clean(string name) => string.Join(" ", (name ?? "").Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));

        /// <summary>Opens the battles drawer, when a battle has stopped the clock.</summary>
        internal void OpenBattles()
        {
            tab = "battles";
            Refresh();
        }

        void Open(string name)
        {
            tab = tab == name ? "" : name;
            Refresh();
        }

        /// <summary>Ends the month in peace, or runs the war to midnight. Battles stop the clock, and the battles open.</summary>
        void Next()
        {
            var c = Session.Commands.Campaign;
            if (c.PendingBattles.Count > 0)
            {
                tab = "battles";
                Show("Fight or settle the waiting battles first.");
                return;
            }
            int logBefore = c.Log.Count;
            Session.Answer("next");
            var news = c.Log.Skip(logBefore).Select(Plain).ToList();
            if (c.PendingBattles.Count > 0) tab = "battles";
            Show(news.Count == 0 ? $"{c.When}. Nothing to report." : string.Join("\n", news.Skip(Math.Max(0, news.Count - 4))));
            MapSession.Sync();
        }

        /// <summary>Runs an order, shows its answer and brings the map up to date.</summary>
        internal void Do(string order)
        {
            var c = Session.Commands.Campaign;
            int logBefore = c.Log.Count;
            var answer = Session.Answer(order).Where(a => !a.StartsWith(c.When + ". Money", StringComparison.Ordinal)).ToList();
            var news = c.Log.Skip(logBefore).Select(Plain).ToList();
            var lines = answer.Count > 0 && news.Count == 0 ? answer : news;
            if (c.PendingBattles.Count == 0 && tab == "battles") tab = "";
            Show(lines.Count == 0 ? "Done." : string.Join("\n", lines.Skip(Math.Max(0, lines.Count - 4))));
            MapSession.Sync();
        }

        /// <summary>A log entry without its date, which the status line already shows.</summary>
        static string Plain(string entry)
        {
            int colon = entry.IndexOf(": ", StringComparison.Ordinal);
            return colon > 0 && colon < 30 ? entry.Substring(colon + 2) : entry;
        }

        internal void Show(string text)
        {
            Message = text;
            Changed(nameof(Message));
            Refresh();
        }

        internal void Refresh()
        {
            var c = Session.Commands?.Campaign;
            if (c == null) return;
            Status = $"{c.When}   Money {Campaign.Money(c.Player.Treasury)}   Budget {Campaign.Money(c.PlayerBudget)} a year   Support for the navy {c.Support:P0}"
                     + (c.Phase == Phase.War || c.Phase == Phase.Ceasefire ? $"   Enemy lost {Campaign.Money(c.Neighbour.ValueLost)}, you lost {Campaign.Money(c.Player.ValueLost)}" : "")
                     + (c.Phase == Phase.Ceasefire ? $"   Ceasefire, {c.CeasefireDaysLeft} days left" : "");
            // In war the game's time panel runs the clock, so the button shows only when battles wait.
            NextText = c.PendingBattles.Count > 0 ? "BATTLES" : c.Phase == Phase.Peace ? "NEXT MONTH" : c.Phase == Phase.Over ? "CAMPAIGN OVER" : null;
            Picked.RemoveWhere(id => !c.Player.Afloat.Any(u => u.Id == id));
            switch (tab)
            {
                case "fleet": FillFleet(c); break;
                case "shipyard": FillShipyard(c); break;
                case "stores": FillStores(c); break;
                case "government": FillGovernment(c); break;
                case "battles": FillBattles(c); break;
                case "log": LogLines = c.Log.Skip(Math.Max(0, c.Log.Count - 60)).Reverse().ToList(); break;
            }
            foreach (var name in new[]
                     {
                         nameof(Status), nameof(NextText), nameof(HasNext), nameof(ShowTactical), nameof(ShowDrawer), nameof(ShowFleet), nameof(ShowShipyard), nameof(ShowStores),
                         nameof(ShowGovernment), nameof(ShowBattles), nameof(ShowLog), nameof(DrawerTitle), nameof(FleetHint), nameof(HasSelected),
                         nameof(SelectedTitle), nameof(SelectedUnits), nameof(SelectedIsGroup), nameof(SelectedDetail), nameof(RenameText),
                         nameof(Groups), nameof(HasGroups), nameof(Reserve), nameof(OnOrder), nameof(HasOnOrder), nameof(Shop),
                         nameof(ShopMoney), nameof(Used), nameof(UsedHint), nameof(Stock), nameof(MinesText), nameof(MineZones), nameof(Politics), nameof(Budget), nameof(Intel),
                         nameof(EnemyEstimate), nameof(SupplierMoods), nameof(ShowWarMeasures), nameof(WarMeasures), nameof(BattleList),
                         nameof(BattleHint), nameof(LogLines),
                     })
                Changed(name);
        }

        void FillFleet(Campaign c)
        {
            var force = MapSession.Selected();
            var mine = force != null && !force.Enemy;
            HasSelected = mine;
            if (mine)
            {
                var units = c.Player.Afloat.Where(u => force.Group > 0 ? u.Group == force.Group : force.Units.Contains(u.Id)).OrderBy(u => u.Zone).ThenBy(u => u.Id).ToList();
                SelectedIsGroup = force.Group > 0;
                SelectedTitle = (force.Group > 0 ? c.Player.GroupNames[force.Group] : $"Reserve in {c.Theatre.Zones[force.Zone]}").ToUpperInvariant();
                SelectedDetail = Commands.Count(units) + ".";
                SelectedUnits = units.Select(u => Row(c, u)).ToList();
                if (selectedGroup != force.Group) RenameText = force.Group > 0 ? c.Player.GroupNames[force.Group] : "";
                selectedGroup = force.Group;
            }
            else
            {
                SelectedUnits = new List<UnitRow>();
                selectedGroup = 0;
            }
            Groups = c.Player.Groups.Select(g =>
            {
                int id = g.id;
                var zonesIn = g.units.Select(u => c.Theatre.Zones[u.Zone]).Distinct();
                var orders = g.units.Where(u => u.Destination != u.Zone).Select(u => c.Theatre.Zones[u.Destination]).Distinct().ToList();
                return new GroupRow
                {
                    Name = g.name,
                    Detail = $"{Commands.Count(g.units)}. In {string.Join(" and ", zonesIn)}" + (orders.Count > 0 ? $", ordered to {string.Join(" and ", orders)}." : "."),
                    ShowCommand = new DelegateCommand(_ => MapSession.Show(MapSession.ForcesOf(id).FirstOrDefault())),
                    AddCommand = new DelegateCommand(_ =>
                    {
                        if (Picked.Count == 0) { Show("Tick units first, in the reserve or in a selected group."); return; }
                        var ids = string.Join(",", Picked);
                        Picked.Clear();
                        Do($"join {id} {ids}");
                    }),
                };
            }).ToList();
            Reserve = c.Player.Afloat.Where(u => u.Group == 0 || !c.Player.GroupNames.ContainsKey(u.Group))
                .OrderBy(u => u.Zone).ThenBy(u => u.Item.IsShore).ThenBy(u => u.Item.Kind).ThenBy(u => u.Id).Select(u => Row(c, u)).ToList();
            if (string.IsNullOrWhiteSpace(NewGroupName)) NewGroupName = $"Task Group {c.Player.NextGroup}";
            PickedChanged();
            OnOrder = c.Player.Orders.Select(o => o.UsedAgeYears >= 0 ? $"{o.Item.Name}, used: arrives in {Commands.Months(o.MonthsLeft)}" : $"{o.Item.Name}: {Commands.Months(o.MonthsLeft)} of building left").ToList();
            if (c.Player.MinesInStock > 0) OnOrder.Add($"{c.Player.MinesInStock} mines in store, to be laid in {c.Theatre.Zones[c.Player.MineZone]} once war starts");
        }

        int selectedGroup;

        /// <summary>After a box is ticked: only the actions for ticked units change, so the list being clicked is left alone.</summary>
        internal void PickedChanged()
        {
            HasPicked = Picked.Count > 0;
            PickedText = Picked.Count == 1 ? "1 unit ticked." : $"{Picked.Count} units ticked.";
            FleetHint = HasPicked
                ? "Right-click a zone to send the ticked units there, form them into a new group, or add them to a group below."
                : "Select a force on the map to see it here. Right-click a zone to send it there. Tick units to split them off.";
            foreach (var name in new[] { nameof(HasPicked), nameof(PickedText), nameof(FleetHint), nameof(NewGroupName) }) Changed(name);
        }

        /// <summary>A force was selected on the map: the fleet panel shows it.</summary>
        internal void SelectionChanged()
        {
            var force = MapSession.Selected();
            if (force != null && !force.Enemy && (tab == "" || tab == "fleet")) tab = "fleet";
            Refresh();
        }

        UnitRow Row(Campaign c, Unit u)
        {
            var state = new List<string>
            {
                $"readiness {u.Readiness:P0}",
                u.Crew == Crew.None ? "no crew, laid up" : u.Crew.ToString().ToLowerInvariant() + " crew",
                $"age {u.AgeYears:0}",
            };
            if (u.InRefit) state.Add($"in refit for {(u.RefitUntilDay - c.Today) / 30 + 1} more months");
            else if (u.OverdueYears > 0) state.Add($"refit overdue {u.OverdueYears * 12:0} months");
            if (u.Damage > 0) state.Add($"damaged {u.Damage / u.HitPoints:P0}");
            foreach (var (cls, (name, _)) in Classes)
                if (u.Item.LoadOf(cls) > 0) state.Add($"{name.Split(' ')[0].ToLowerInvariant()} {u.RoundsOf(cls)} of {u.Item.LoadOf(cls)}");
            var next = u.Crew switch { Crew.Full => "reduced", Crew.Reduced => "reserve", _ => "full" };
            int id = u.Id;
            return new UnitRow
            {
                Id = id,
                Name = u.Name,
                Where = c.Theatre.Zones[u.Zone] + (u.Destination != u.Zone ? $", ordered to {c.Theatre.Zones[u.Destination]}" : ""),
                State = string.Join(", ", state),
                FuelText = c.Phase != Phase.Peace && !double.IsNaN(Campaign.FuelShare(u)) ? $"{Campaign.FuelShare(u):P0}" : null,
                FuelTip = string.Join("\n", Campaign.FuelLasts(u)),
                FuelLow = u.Refuelling || u.Flight?.Homeward == true,
                CrewText = (u.Crew == Crew.Full ? "REDUCE CREW" : u.Crew == Crew.Reduced ? "RESERVE CREW" : "FULL CREW"),
                CrewCommand = new DelegateCommand(_ => Do($"crew {id} {next}")),
                RefitText = c.Phase == Phase.Peace && !u.InRefit && !u.Item.IsAircraft ? (u.RefitDeferred ? "ALLOW REFIT" : "PUT OFF REFIT") : null,
                RefitCommand = new DelegateCommand(_ => Do(u.RefitDeferred ? $"defer {id} off" : $"defer {id}")),
                CanMove = !u.Item.IsAircraft,
            };
        }

        void FillShipyard(Campaign c)
        {
            ShopMoney = $"You have {Campaign.Money(c.Player.Treasury)}. Prices are in today's US dollars and include the first load of missiles.";
            Used = c.Offers.OrderBy(o => o.Item.Supplier).ThenBy(o => o.Item.Kind).Select(o =>
            {
                var t = c.TermsFor(c.Player, o);
                bool sells = c.Player.WillSell(o.Item);
                double now = t.Credit ? t.MonthlyPayment : t.Price;
                int id = o.Id;
                return new Choice
                {
                    Text = $"{o.Item.Name}, {o.AgeYears:0} years old, from {o.Item.Supplier}",
                    Detail = (t.Credit ? $"{Campaign.Money(t.MonthlyPayment)} a month for {t.Payments / 12} years, {Campaign.Money(t.Price)} in all, {t.Discount:P0} off the new price."
                                       : $"{Campaign.Money(t.Price)}, {t.Price / o.Item.Price:P0} of the new price.")
                             + $" Arrives in {Commands.Months(t.DeliveryMonths)}" + (t.DeliveryMonths > Tuning.UsedHandoverMonths ? ", after your crew trains with the seller" : "")
                             + $", due for a refit. Offer open {Commands.Months(t.MonthsLeft)} more.",
                    ButtonText = sells ? "BUY" : "REFUSED",
                    Enabled = sells && c.Player.Treasury >= now && c.Phase != Phase.Over,
                    Command = new DelegateCommand(_ => Do($"buyused {id}")),
                };
            }).ToList();
            UsedHint = Used.Count == 0 ? "None offered at the moment. Suppliers make offers each January."
                : "Old hulls from suppliers' own navies. Western sellers price by age. The USSR and China charge their new price less a discount, on credit.";
            var list = Session.Commands.ShopList();
            Shop = new List<ShopRow>();
            string kind = null;
            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                if (item.Kind != kind)
                {
                    kind = item.Kind;
                    Shop.Add(new ShopRow { IsHeading = true, Heading = (KindNames.TryGetValue(kind, out var k) ? k : kind).ToUpperInvariant() });
                }
                var detail = new List<string> { item.Supplier };
                if (item.Crew > 0) detail.Add($"crew {item.Crew}");
                detail.Add(item.CanOrder ? $"{item.BuildMonths} months to build" : "no build time known");
                detail.Add($"{Campaign.Money(item.RunningCost)} a year to run");
                foreach (var (cls, (name, _)) in Classes)
                    if (item.LoadOf(cls) > 0) detail.Add($"{item.LoadOf(cls)} {name.Split(' ')[0].ToLowerInvariant()}");
                if (item.Guessed.Count > 0) detail.Add("guessed: " + string.Join(", ", item.Guessed));
                bool sells = c.Player.WillSell(item);
                int number = i + 1;
                Shop.Add(new ShopRow
                {
                    Name = item.Name,
                    Detail = string.Join(", ", detail),
                    Price = Campaign.Money(item.Price),
                    ButtonText = !sells ? "REFUSED" : !item.CanOrder ? "UNAVAILABLE" : "BUY",
                    Enabled = sells && item.CanOrder && c.Player.Treasury >= item.Price && c.Phase != Phase.Over,
                    BuyCommand = new DelegateCommand(_ => Do($"buy {number}")),
                });
            }
            OnOrder = c.Player.Orders.Select(o => o.UsedAgeYears >= 0 ? $"{o.Item.Name}, used: arrives in {Commands.Months(o.MonthsLeft)}" : $"{o.Item.Name}: {Commands.Months(o.MonthsLeft)} of building left").ToList();
            Changed(nameof(HasOnOrder));
        }

        void FillStores(Campaign c)
        {
            Stock = new List<Choice>();
            foreach (var (cls, (name, word)) in Classes)
            {
                double reload = c.Player.Afloat.Sum(u => u.Item.LoadOf(cls) * u.Item.RoundPriceOf(cls));
                double coming = c.Player.StockOrders.Where(o => o.Class == cls).Sum(o => o.Value);
                double amount = Math.Max(1, Math.Round(reload));
                Stock.Add(new Choice
                {
                    Text = name,
                    Detail = $"In store {Campaign.Money(c.Player.Stock.GetValueOrDefault(cls))}, on order {Campaign.Money(coming)}. "
                             + $"One full reload of your fleet costs {Campaign.Money(reload)}. Orders arrive in {Tuning.StockDeliveryMonths} months.",
                    ButtonText = "ORDER A RELOAD",
                    Enabled = reload > 0 && c.Player.Treasury >= amount,
                    Command = new DelegateCommand(_ => Do(string.Format(CultureInfo.InvariantCulture, "stock {0} {1:0}", word, amount))),
                });
            }
            MinesText = c.Player.MinesInStock > 0
                ? $"{c.Player.MinesInStock} mines in store. They are laid in {c.Theatre.Zones[c.Player.MineZone]} once war starts. Buy more in the shipyard."
                : $"No mines in store. Buy them in the shipyard. They will be laid in {c.Theatre.Zones[c.Player.MineZone]} once war starts.";
            MineZones = Enumerable.Range(0, c.Theatre.Zones.Length).Where(c.CanMine).Select(z => new Choice
            {
                Text = c.Theatre.Zones[z] + (z == c.Player.MineZone ? " (chosen)" : ""),
                ButtonText = "LAY HERE",
                Enabled = z != c.Player.MineZone,
                Command = new DelegateCommand(_ => Do($"mines {z + 1}")),
            }).ToList();
        }

        void FillGovernment(Campaign c)
        {
            Politics = new List<string>
            {
                $"Budget {Campaign.Money(c.PlayerBudget)} a year. Support for the navy {c.Support:P0}.",
                $"People free {Math.Max(0, Campaign.Spare(c.Player)):N0} of {c.Player.Trained:N0}. {c.Player.Intake:N0} are trained each year.",
            };
            Budget = new[] { 0, 0.1, 0.25, Tuning.MaxBudgetExtra }.Distinct().Select(extra => new Choice
            {
                Text = extra == 0 ? "The normal budget" : $"Ask for {extra:P0} more. Support for the navy falls each month you have it.",
                ButtonText = Math.Abs(c.BudgetExtra - extra) < 0.001 ? "CHOSEN" : "CHOOSE",
                Enabled = Math.Abs(c.BudgetExtra - extra) >= 0.001,
                Command = new DelegateCommand(_ => Do(string.Format(CultureInfo.InvariantCulture, "budget {0:0}", extra * 100))),
            }).ToList();
            Intel = Enumerable.Range(0, 4).Select(level => new Choice
            {
                Text = level == 0 ? "No intelligence spending" : $"Level {level}: {Campaign.Money(level * Tuning.IntelCostPerLevel)} a year",
                ButtonText = c.Player.IntelLevel == level ? "CHOSEN" : "CHOOSE",
                Enabled = c.Player.IntelLevel != level,
                Command = new DelegateCommand(_ => Do($"intel {level}")),
            }).ToList();
            EnemyEstimate = c.EnemyEstimate.OrderBy(e => e.Key)
                .Select(e => e.Value.low == e.Value.high ? $"{e.Value.low} {e.Key}s" : $"{e.Value.low} to {e.Value.high} {e.Key}s").ToList();
            if (EnemyEstimate.Count == 0) EnemyEstimate.Add("No estimate yet.");
            SupplierMoods = Suppliers.All.Select(s => $"{s}: {Commands.Mood(c.Player.RelationWith(s))}{(c.Player.SparesCut.Contains(s) ? ", spare parts stopped" : "")}").ToList();
            ShowWarMeasures = c.Phase == Phase.War || c.Phase == Phase.Ceasefire;
            WarMeasures = new List<Choice>
            {
                new Choice
                {
                    Text = "Weapons free", Detail = "Let your forces attack the enemy's coast and ports. Outside powers will press harder for peace.",
                    ButtonText = c.WeaponsFree ? "DONE" : "ORDER", Enabled = !c.WeaponsFree, Command = new DelegateCommand(_ => Do("weaponsfree")),
                },
                new Choice
                {
                    Text = "Recall reservists", Detail = $"Once a war. They report in {Tuning.ReservistDays} days.",
                    ButtonText = c.Player.ReservistsRecalled ? "DONE" : "ORDER", Enabled = !c.Player.ReservistsRecalled, Command = new DelegateCommand(_ => Do("reservists")),
                },
                new Choice
                {
                    Text = "Call up conscripts", Detail = $"For the rest of the war. The first finish basic training in {Tuning.ConscriptTrainingDays} days.",
                    ButtonText = c.Player.ConscriptionFromDay > 0 ? "DONE" : "ORDER", Enabled = c.Player.ConscriptionFromDay <= 0, Command = new DelegateCommand(_ => Do("conscripts")),
                },
            };
        }

        void FillBattles(Campaign c)
        {
            BattleList = c.PendingBattles.Select(e =>
            {
                var ours = e.Units.Where(u => c.Player.Units.Contains(u)).ToList();
                var theirs = e.Units.Where(u => c.Neighbour.Units.Contains(u)).ToList();
                return new Choice
                {
                    Text = $"Near {c.Theatre.Zones[e.Zone]}: your {Commands.Count(ours)} against {Commands.Count(theirs)}.",
                    Detail = e.PlayerFound && e.EnemyFound ? "Each side has found the other." : e.PlayerFound ? "You have found them; they have not found you."
                        : e.EnemyFound ? "They have found you; you have not found them." : "Neither side has found the other.",
                    ButtonText = "FIGHT IN SEA POWER",
                    Command = new DelegateCommand(_ => Session.Answer($"fight {e.Id}")),
                };
            }).ToList();
            BattleHint = BattleList.Count == 0
                ? "No battles are waiting."
                : "Fight a battle in the tactical view, with your whole force in the theatre, or settle them all here. Fighting one settles every waiting battle. The clock waits until every battle is settled.";
        }
    }
}
