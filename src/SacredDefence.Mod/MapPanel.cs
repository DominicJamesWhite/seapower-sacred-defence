using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using SeaPower;
using SeapowerUI;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// The bar across the top of our campaign map, and the drawer below it on the right: fleet, shipyard, stores, government,
/// battles and the log. Status is shown as a label and a figure, with the detail in a tooltip. Every action runs one of the
/// campaign's orders through the session, so it is saved and played again on load as a typed order would be.
/// </summary>
static class MapPanel
{
    static readonly Dictionary<string, string> KindNames = new Dictionary<string, string>
    {
        ["boat"] = "Boats", ["submarine"] = "Submarines", ["sweeper"] = "Minesweepers", ["frigate"] = "Frigates",
        ["destroyer"] = "Destroyers", ["cruiser"] = "Cruisers", ["carrier"] = "Carriers", ["landing"] = "Landing ships",
        ["supply"] = "Supply ships", ["battery"] = "Shore missiles", ["minefield"] = "Mines", ["strike"] = "Strike aircraft",
        ["fighter"] = "Fighters", ["patrol"] = "Patrol aircraft", ["aew"] = "Early warning", ["helicopter"] = "Helicopters",
        ["samsite"] = "SAM sites", ["radar"] = "Radars", ["airbase"] = "Airbases",
    };

    /// <summary>The game's three warfare areas, as the Task Force builder names them, and the word the stock order takes.</summary>
    static readonly (WeaponClass cls, string name, string word, string full)[] Areas =
    {
        (WeaponClass.AntiShip, "ASuW", "ship", "Anti-ship missiles and torpedoes"),
        (WeaponClass.AntiAir, "AAW", "air", "Anti-air missiles"),
        (WeaponClass.AntiSub, "ASW", "sub", "Anti-submarine weapons"),
    };

    static readonly Dictionary<string, string> Flags = new Dictionary<string, string>
    {
        ["USA"] = "US", ["UK"] = "GB", ["France"] = "FR", ["West Germany"] = "DE", ["Israel"] = "IL", ["USSR"] = "SU",
        ["China"] = "CN", ["Japan"] = "JP", ["Local"] = "--",
    };

    internal static string Flag(string supplier) => Flags.TryGetValue(supplier ?? "", out var f) ? f : "--";

    /// <summary>A class name without the kind word: "Oliver Hazard Perry frigate" becomes "Oliver Hazard Perry".</summary>
    internal static string ShortClass(Item item)
    {
        string name = item.Name;
        foreach (var tail in new[] { " missile boat", " nuclear carrier", " helicopter cruiser", " carrier", " frigate", " destroyer", " cruiser",
                     " submarine", " minesweeper", " dock landing ship", " tank landing ship", " landing ship", " assault ship",
                     " cargo ship", " fast combat support ship", " support tanker" })
            if (name.EndsWith(tail, StringComparison.Ordinal)) return name.Substring(0, name.Length - tail.Length);
        return name;
    }

    internal static string ShortName(Unit u) => $"{ShortClass(u.Item)} {u.Id}";

    static string Hours(double hours) => hours < 1 ? $"{hours * 60:0} min" : hours < 48 ? $"{(int)hours} h {(int)(hours * 60) % 60:00}" : $"{hours / 24:0.0} d";

    /// <summary>A figure in a table or the top bar: its text, its tooltip, and 0 normal, 1 low, 2 short.</summary>
    public sealed class Cell
    {
        public string Text { get; set; } = "-";
        public string Tip { get; set; }
        public int Level { get; set; }
        public bool Warn => Level == 1;
        public bool Alert => Level == 2;
        public bool Dim => Text == "-";
    }

    /// <summary>A labelled figure in the top bar, which may open something when clicked.</summary>
    public sealed class Chip
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public string Tip { get; set; }
        public int Level { get; set; }
        public bool Warn => Level == 1;
        public bool Alert => Level == 2;
        public ICommand Command { get; set; }
    }

    /// <summary>A button among a few choices, such as a budget level, with the chosen one marked.</summary>
    public sealed class Option
    {
        public string Text { get; set; }
        public string Tip { get; set; }
        public bool Chosen { get; set; }
        public bool Enabled { get; set; } = true;
        public ICommand Command { get; set; }
    }

    /// <summary>One of the player's units as a row of figures, with its crew and refit orders in a menu.</summary>
    public sealed class UnitRow : Observable
    {
        public int Id { get; set; }
        public bool IsHeading { get; set; }
        public bool IsUnit => !IsHeading;
        public string Heading { get; set; }
        public string Flag { get; set; }
        public string Name { get; set; }
        public string NameTip { get; set; }
        public Cell Fuel { get; set; }
        public Cell Damage { get; set; }
        public Cell AntiShip { get; set; }
        public Cell AntiAir { get; set; }
        public Cell AntiSub { get; set; }
        public int Rank { get; set; }
        public bool Rank1 => Rank >= 1;
        public bool Rank2 => Rank >= 2;
        public bool Rank3 => Rank >= 3;
        public string CrewTip { get; set; }
        public Cell Status { get; set; }
        public bool CanMove { get; set; }
        public bool IsAircraft { get; set; }
        public bool IsShip => !IsAircraft;
        public bool CrewFull { get; set; }
        public bool CrewReduced { get; set; }
        public bool CrewReserve { get; set; }
        public ICommand SetFull { get; set; }
        public ICommand SetReduced { get; set; }
        public ICommand SetReserve { get; set; }
        public string RefitText { get; set; }
        public bool HasRefit => RefitText != null;
        public ICommand RefitCommand { get; set; }
        public ICommand AutoCommand { get; set; }
        public bool InGroup { get; set; }
        public ICommand NewGroupCommand { get; set; }
        public ICommand LeaveGroupCommand { get; set; }
    }

    /// <summary>A force in the fleet overview: one group, a zone's reserve, a flight, or a shore site. A click selects it on the map.</summary>
    public sealed class ForceRow
    {
        public bool IsHeading { get; set; }
        public bool IsForce => !IsHeading;
        public string Heading { get; set; }
        public string Name { get; set; }
        public string Where { get; set; }
        public string Count { get; set; }
        public string CountTip { get; set; }
        public Cell Fuel { get; set; }
        public Cell Status { get; set; }
        public ICommand ShowCommand { get; set; }
    }

    /// <summary>An item for sale, new or second-hand, as a row of figures.</summary>
    public sealed class ShopRow
    {
        public bool IsHeading { get; set; }
        public bool IsItem => !IsHeading;
        public string Heading { get; set; }
        public string Flag { get; set; }
        public string Name { get; set; }
        public string NameTip { get; set; }
        public string Crew { get; set; }
        public string Build { get; set; }
        public string Running { get; set; }
        public string RunningTip { get; set; }
        public string AntiShip { get; set; }
        public string AntiAir { get; set; }
        public string AntiSub { get; set; }
        public string Price { get; set; }
        public string PriceTip { get; set; }
        public string ButtonText { get; set; }
        public string ButtonTip { get; set; }
        public bool Enabled { get; set; }
        public double Opacity => Enabled ? 1 : 0.5;
        public ICommand BuyCommand { get; set; }
    }

    /// <summary>A line in a simple table: a label, figures and an optional button.</summary>
    public sealed class TableRow
    {
        public string Label { get; set; }
        public string LabelTip { get; set; }
        public string A { get; set; }
        public string B { get; set; }
        public string C { get; set; }
        public string Tip { get; set; }
        public string ButtonText { get; set; }
        public bool HasButton => ButtonText != null;
        public bool Enabled { get; set; } = true;
        public ICommand Command { get; set; }
    }

    /// <summary>A waiting battle: both sides, their strength and who has found whom.</summary>
    public sealed class BattleCard
    {
        public string Title { get; set; }
        public string Ours { get; set; }
        public string Theirs { get; set; }
        public string OursStrength { get; set; }
        public string TheirsStrength { get; set; }
        public string OursStrengthTip { get; set; }
        public string TheirsStrengthTip { get; set; }
        public bool OursFound { get; set; }
        public bool TheirsFound { get; set; }
        public bool OursNotFound => !OursFound;
        public bool TheirsNotFound => !TheirsFound;
        public string OursFoundTip => OursFound ? "You have found them." : "You have not found them.";
        public string TheirsFoundTip => TheirsFound ? "They have found you." : "They have not found you.";
        public ICommand ShowCommand { get; set; }
        public ICommand AutoCommand { get; set; }
        public ICommand TacticalCommand { get; set; }
        public string TacticalTip { get; set; }
    }

    /// <summary>A finished battle: what each side fired, hit and lost.</summary>
    public sealed class ReportCard
    {
        public string Title { get; set; }
        public string OursFired { get; set; }
        public string OursHit { get; set; }
        public string OursLost { get; set; }
        public string TheirsFired { get; set; }
        public string TheirsHit { get; set; }
        public string TheirsLost { get; set; }
        public ICommand ShowCommand { get; set; }
    }

    /// <summary>A log entry: when, a mark for its kind, the text, and a click to show its place.</summary>
    public sealed class LogRow
    {
        public string When { get; set; }
        public string Mark { get; set; }
        public string Text { get; set; }
        public int Level { get; set; }
        public bool Warn => Level == 1;
        public bool Alert => Level == 2;
        public bool HasPlace { get; set; }
        public ICommand ShowCommand { get; set; }
    }

    public sealed class Model : Observable
    {
        /// <summary>Units picked in the fleet list. While any are, a right-click on the map sends them, not the selected force.</summary>
        internal static readonly HashSet<int> Picked = new HashSet<int>();


        string tab = "";
        string shopTab = "new";
        string logFilter = "all";
        /// <summary>Reports and log entries already seen. They last while the game runs, so a report from the tactical view shows on return.</summary>
        static int reportsSeen = -1, logSeen = -1;
        float messageAt;

        public List<Chip> StatusChips { get; private set; } = new List<Chip>();
        public List<Chip> AlertChips { get; private set; } = new List<Chip>();
        public string Message { get; private set; } = "";
        public bool HasMessage => Message.Length > 0;
        public string NextText { get; private set; } = "NEXT MONTH";
        public bool HasNext => NextText != null;
        public string LogText { get; private set; } = "LOG";

        public bool ShowDrawer => tab != "";
        public bool ShowFleet => tab == "fleet";
        public bool ShowShipyard => tab == "shipyard";
        public bool ShowStores => tab == "stores";
        public bool ShowGovernment => tab == "government";
        public bool ShowBattles => tab == "battles";
        public bool ShowLog => tab == "log";
        public string DrawerTitle => tab switch
        {
            "fleet" => "FLEET", "shipyard" => "SHIPYARD", "stores" => "STORES", "government" => "GOVERNMENT",
            "battles" => "BATTLES", "log" => "LOG", _ => "",
        };
        /// <summary>The tactical view opens in war and in a ceasefire.</summary>
        public bool ShowTactical => Session.Commands?.Campaign?.AtWar == true;
        public ICommand TacticalCommand { get; }

        // The selected force's card, above the game's bottom bar.
        public bool HasCard { get; private set; }
        public bool CardIsGroup { get; private set; }
        public string CardTitle { get; private set; }
        public List<Chip> CardChips { get; private set; } = new List<Chip>();
        public List<UnitRow> CardUnits { get; private set; } = new List<UnitRow>();
        public string CardPreview { get; private set; } = "";
        public bool HasPreview => CardPreview.Length > 0;
        public bool Renaming { get; private set; }
        public bool NotRenaming => !Renaming;
        public string RenameText { get; set; } = "";
        public ICommand RenameCommand { get; }
        public ICommand StartRename { get; }
        public ICommand CancelRename { get; }

        // Fleet overview
        public List<ForceRow> Overview { get; private set; } = new List<ForceRow>();

        // Shipyard
        public List<Chip> ShopChips { get; private set; } = new List<Chip>();
        public List<Option> ShopTabs { get; private set; } = new List<Option>();
        public bool ShowNew => shopTab == "new";
        public bool ShowUsed => shopTab == "used";
        public bool ShowOrders => shopTab == "orders";
        public bool ShowItemHeads => shopTab != "orders";
        public List<ShopRow> Shop { get; private set; } = new List<ShopRow>();
        public List<ShopRow> Used { get; private set; } = new List<ShopRow>();
        public bool NoUsed => Used.Count == 0;
        public List<TableRow> OnOrder { get; private set; } = new List<TableRow>();
        public bool NoOrders => OnOrder.Count == 0;

        // Stores
        public List<TableRow> Stock { get; private set; } = new List<TableRow>();
        public string MinesInStore { get; private set; }
        public string MinesZone { get; private set; }
        public List<Option> MineZones { get; private set; } = new List<Option>();

        // Government
        public List<Option> BudgetOptions { get; private set; } = new List<Option>();
        public string BudgetText { get; private set; }
        public double SupportValue { get; private set; }
        public string SupportText { get; private set; }
        public string SupportTip { get; private set; }
        public string PeopleText { get; private set; }
        public string PeopleTip { get; private set; }
        public List<Option> IntelOptions { get; private set; } = new List<Option>();
        public List<Chip> SupplierChips { get; private set; } = new List<Chip>();
        public List<TableRow> EnemyEstimate { get; private set; } = new List<TableRow>();
        public bool ShowWarMeasures { get; private set; }
        public List<Option> WarMeasures { get; private set; } = new List<Option>();
        public ICommand NewCampaign { get; }
        public string NewCampaignText => confirmNew ? "PRESS AGAIN TO START OVER" : "NEW CAMPAIGN";
        bool confirmNew;

        // Battles
        public List<BattleCard> BattleCards { get; private set; } = new List<BattleCard>();
        public bool HasBattles => BattleCards.Count > 0;
        public List<ReportCard> Reports { get; private set; } = new List<ReportCard>();
        public bool HasReports => Reports.Count > 0;
        public bool NothingInBattles => !HasBattles && !HasReports;
        public ICommand AutoAll { get; }
        public ICommand ClearReports { get; }

        // Log
        public List<Option> LogFilters { get; private set; } = new List<Option>();
        public List<LogRow> LogRows { get; private set; } = new List<LogRow>();

        public ICommand BackCommand { get; } = new DelegateCommand(_ => MapSession.Close());
        public ICommand NextCommand { get; }
        public ICommand FleetTab { get; }
        public ICommand ShipyardTab { get; }
        public ICommand StoresTab { get; }
        public ICommand GovernmentTab { get; }
        public ICommand LogTab { get; }
        public ICommand CloseDrawer { get; }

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
            ClearReports = new DelegateCommand(_ => { reportsSeen = Session.Commands.Campaign.Battles.Count; Refresh(); });
            RenameCommand = new DelegateCommand(_ =>
            {
                var name = Clean(RenameText);
                Renaming = false;
                if (cardGroup > 0 && name.Length > 0) Do($"rename {cardGroup} {name}");
                else Refresh();
            });
            StartRename = new DelegateCommand(_ =>
            {
                if (cardGroup <= 0) return;
                RenameText = Session.Commands.Campaign.Player.GroupNames[cardGroup];
                Renaming = true;
                Refresh();
            });
            CancelRename = new DelegateCommand(_ => { Renaming = false; Refresh(); });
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
                reportsSeen = logSeen = 0;
                Show("New campaign started.");
                MapSession.Sync();
                Changed(nameof(NewCampaignText));
            });
            var c = Session.Commands?.Campaign;
            if (c != null)
            {
                if (reportsSeen < 0 || reportsSeen > c.Battles.Count) reportsSeen = c.Battles.Count;
                if (logSeen < 0 || logSeen > c.Entries.Count) logSeen = c.Entries.Count;
                if (c.PendingBattles.Count > 0 || c.Battles.Count > reportsSeen) tab = "battles";
            }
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
            if (tab == "log") logSeen = Session.Commands.Campaign.Entries.Count;
            Refresh();
        }

        /// <summary>Ends the month in peace. In war the game's time panel runs the clock instead.</summary>
        void Next()
        {
            var c = Session.Commands.Campaign;
            if (c.PendingBattles.Count > 0)
            {
                tab = "battles";
                Refresh();
                return;
            }
            int before = c.Entries.Count;
            Session.Answer("next");
            var news = c.Entries.Skip(before).Where(e => e.Kind != LogKind.Delivery || !e.Text.Contains("mines")).Select(e => e.Text).ToList();
            if (c.PendingBattles.Count > 0) tab = "battles";
            Show(news.Count == 0 ? "" : string.Join("   ", news.Skip(Math.Max(0, news.Count - 2))));
            MapSession.Sync();
        }

        /// <summary>Runs an order, shows its answer briefly and brings the map up to date.</summary>
        internal void Do(string order)
        {
            var c = Session.Commands.Campaign;
            int before = c.Entries.Count;
            var answer = Session.Answer(order).Where(a => !a.StartsWith(c.When + ". Money", StringComparison.Ordinal)).ToList();
            var news = c.Entries.Skip(before).Select(e => e.Text).ToList();
            var lines = answer.Count > 0 && news.Count == 0 ? answer : news;
            if (c.PendingBattles.Count == 0 && c.Battles.Count > reportsSeen) tab = "battles";
            else if (c.PendingBattles.Count == 0 && tab == "battles" && c.Battles.Count == reportsSeen) tab = "";
            Show(lines.Count == 0 ? "" : lines.Last());
            MapSession.Sync();
        }

        internal void Show(string text)
        {
            Message = text ?? "";
            messageAt = Time.realtimeSinceStartup;
            Refresh();
        }

        internal void Refresh()
        {
            var c = Session.Commands?.Campaign;
            if (c == null) return;
            ExpireMessage();
            var before = ListProperties.ToDictionary(p => p, p => p.GetValue(this));
            FillBar(c);
            NextText = c.PendingBattles.Count > 0 ? "BATTLES" : c.Phase == Phase.Peace ? "NEXT MONTH" : c.Phase == Phase.Over ? "CAMPAIGN OVER" : null;
            int unread = c.Entries.Count - logSeen;
            LogText = unread > 0 && tab != "log" ? $"LOG {Math.Min(unread, 99)}" : "LOG";
            Picked.RemoveWhere(id => !c.Player.Afloat.Any(u => u.Id == id));
            FillCard(c);
            switch (tab)
            {
                case "fleet": FillOverview(c); break;
                case "shipyard": FillShipyard(c); break;
                case "stores": FillStores(c); break;
                case "government": FillGovernment(c); break;
                case "battles": FillBattles(c); break;
                case "log": logSeen = c.Entries.Count; FillLog(c); break;
            }
            foreach (var name in new[]
                     {
                         nameof(StatusChips), nameof(AlertChips), nameof(Message), nameof(HasMessage), nameof(NextText), nameof(HasNext), nameof(LogText),
                         nameof(ShowTactical), nameof(ShowDrawer), nameof(ShowFleet), nameof(ShowShipyard), nameof(ShowStores), nameof(ShowGovernment),
                         nameof(ShowBattles), nameof(ShowLog), nameof(DrawerTitle),
                         nameof(HasCard), nameof(CardIsGroup), nameof(CardTitle), nameof(CardChips), nameof(CardUnits), nameof(CardPreview), nameof(HasPreview),
                         nameof(Renaming), nameof(NotRenaming), nameof(RenameText), nameof(Overview),
                         nameof(ShopChips), nameof(ShopTabs), nameof(ShowNew), nameof(ShowUsed), nameof(ShowOrders), nameof(ShowItemHeads), nameof(Shop), nameof(Used), nameof(NoUsed),
                         nameof(OnOrder), nameof(NoOrders),
                         nameof(Stock), nameof(MinesInStore), nameof(MinesZone), nameof(MineZones),
                         nameof(BudgetOptions), nameof(BudgetText), nameof(SupportValue), nameof(SupportText), nameof(SupportTip), nameof(PeopleText), nameof(PeopleTip),
                         nameof(IntelOptions), nameof(SupplierChips), nameof(EnemyEstimate), nameof(ShowWarMeasures), nameof(WarMeasures),
                         nameof(BattleCards), nameof(HasBattles), nameof(Reports), nameof(HasReports), nameof(NothingInBattles),
                         nameof(LogFilters), nameof(LogRows),
                     })
            {
                // A list whose figures are the same is kept, so an open tooltip, menu or scroll position stays as it was.
                var list = ListProperties.FirstOrDefault(p => p.Name == name);
                if (list != null)
                {
                    string sig = Sig(list.GetValue(this));
                    if (shown.TryGetValue(name, out var was) && was == sig && before[list] != null)
                    {
                        list.SetValue(this, before[list]);
                        continue;
                    }
                    shown[name] = sig;
                }
                Changed(name);
            }
            AfterRefresh?.Invoke();
        }

        /// <summary>Run after each refresh: the map puts back the units selected in the card.</summary>
        internal static Action AfterRefresh;

        /// <summary>A message stays 8 seconds.</summary>
        internal void ExpireMessage()
        {
            if (Message.Length == 0 || Time.realtimeSinceStartup - messageAt <= 8f) return;
            Message = "";
            Changed(nameof(Message));
            Changed(nameof(HasMessage));
        }

        static readonly System.Reflection.PropertyInfo[] ListProperties = typeof(Model).GetProperties()
            .Where(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType) && p.SetMethod != null).ToArray();

        /// <summary>What each list showed when it was last sent to the screen.</summary>
        readonly Dictionary<string, string> shown = new Dictionary<string, string>();

        /// <summary>Everything a list shows, as one string: its rows' texts, figures and tooltips.</summary>
        static string Sig(object o)
        {
            var text = new System.Text.StringBuilder();
            void Add(object v)
            {
                switch (v)
                {
                    case null: text.Append('~'); break;
                    case string str: text.Append(str).Append('|'); break;
                    case ICommand _: break;
                    case System.Collections.IEnumerable list:
                        text.Append('[');
                        foreach (var item in list) Add(item);
                        text.Append(']');
                        break;
                    case Cell cell: text.Append(cell.Text).Append('|').Append(cell.Tip).Append('|').Append(cell.Level).Append('|'); break;
                    default:
                        var type = v.GetType();
                        if (type.IsPrimitive || type.IsEnum) { text.Append(v).Append('|'); break; }
                        foreach (var p in type.GetProperties())
                            if (p.GetIndexParameters().Length == 0) Add(p.GetValue(v));
                        break;
                }
            }
            Add(o);
            return text.ToString();
        }

        // ---------- The top bar ----------

        void FillBar(Campaign c)
        {
            bool war = c.Phase == Phase.War || c.Phase == Phase.Ceasefire;
            double running = c.Player.Afloat.Sum(u => u.RunningCostPerYear);
            var chips = new List<Chip>
            {
                war
                    ? new Chip { Label = "DAY", Value = $"{c.WarMinute / Tuning.MinutesPerDay + 1}", Tip = "Day of the war. The game's time panel runs the clock: pause, or speed it up to 3000 times." }
                    : new Chip { Label = $"YEAR {c.Month / 12 + 1}", Value = $"MONTH {c.Month % 12 + 1}", Tip = "In peace the campaign moves a month at a time. Press NEXT MONTH." },
                new Chip
                {
                    Label = "FUNDS", Value = Campaign.Money(c.Player.Treasury), Level = c.Player.Treasury < 0 ? 2 : 0,
                    Tip = $"Budget {Campaign.Money(c.PlayerBudget)} a year\nRunning costs {Campaign.Money(running)} a year",
                },
                new Chip
                {
                    Label = "SUPPORT", Value = $"{c.Support:P0}", Level = c.Support < Tuning.SupportFloor + 0.1 ? 1 : 0,
                    Tip = $"The government's support for the navy.\nBelow {Tuning.SupportFloor:P0}, extra money is withdrawn and the budget is cut.",
                },
            };
            if (war)
            {
                chips.Add(new Chip
                {
                    Label = "ENEMY WILL", Value = $"{c.Will:P0}", Level = c.Will < 0.3 ? 1 : 0,
                    Tip = "The enemy's will to fight. It falls with its losses. At 0% the enemy gives up and you win.",
                });
                chips.Add(c.Phase == Phase.Ceasefire
                    ? new Chip { Label = "CEASEFIRE", Value = $"{c.CeasefireDaysLeft} d", Level = 1, Tip = "Days of ceasefire left. Both sides repair and rearm." }
                    : new Chip
                    {
                        Label = "PEACE PRESSURE", Value = $"{Math.Min(1, c.Pressure):P0}", Level = c.Pressure > 0.75 ? 1 : 0,
                        Tip = "Outside pressure for a ceasefire. It grows each day of war, and faster with weapons free. At 100% both sides must stop.",
                    });
                var (label, value, detail) = c.AimProgress;
                chips.Add(new Chip { Label = label, Value = value, Tip = $"The enemy wants {c.AimDescription}.\n{detail}" });
            }
            StatusChips = chips;

            var alerts = new List<Chip>();
            if (c.PendingBattles.Count > 0)
                alerts.Add(new Chip
                {
                    Label = "BATTLE", Value = $"{c.PendingBattles.Count}", Level = 2, Tip = "Battles waiting. The clock is stopped until they are settled.",
                    Command = new DelegateCommand(_ => OpenBattles()),
                });
            int reports = c.Battles.Count - reportsSeen;
            if (reports > 0)
                alerts.Add(new Chip
                {
                    Label = "REPORTS", Value = $"{reports}", Level = 1, Tip = "After action reports not yet read.",
                    Command = new DelegateCommand(_ => OpenBattles()),
                });
            var low = c.Player.Afloat.Where(u => u.Refuelling).ToList();
            if (war && low.Count > 0)
                alerts.Add(new Chip
                {
                    Label = "FUEL", Value = $"{low.Count}", Level = 1,
                    Tip = "Heading home for fuel or stores:\n" + string.Join("\n", low.Take(8).Select(ShortName)),
                    Command = new DelegateCommand(_ => { tab = "fleet"; Refresh(); }),
                });
            var damaged = c.Player.Afloat.Where(u => !u.Item.IsAircraft && u.Damage > 0).ToList();
            if (damaged.Count > 0)
                alerts.Add(new Chip
                {
                    Label = "DAMAGED", Value = $"{damaged.Count}", Level = 1,
                    Tip = string.Join("\n", damaged.Take(8).Select(u => $"{ShortName(u)}  {u.Damage / u.HitPoints:P0}")),
                    Command = new DelegateCommand(_ => { tab = "fleet"; Refresh(); }),
                });
            AlertChips = alerts;
        }

        // ---------- The selected force ----------

        int cardGroup;
        string cardKey;

        /// <summary>The card for the force selected on the map: where it is and is going, and its units.</summary>
        void FillCard(Campaign c)
        {
            var force = MapSession.Selected();
            HasCard = force != null && !force.Enemy;
            if (!HasCard)
            {
                CardUnits = new List<UnitRow>();
                CardChips = new List<Chip>();
                cardGroup = 0;
                cardKey = null;
                Renaming = false;
                return;
            }
            var units = MapSession.UnitsOf(c, force).OrderBy(u => u.Item.IsAircraft).ThenByDescending(u => u.Item.Price).ThenBy(u => u.Id).ToList();
            CardIsGroup = force.Group > 0;
            CardTitle = (force.Flight != null ? $"Flight {force.Flight.Id}" : force.Group > 0 ? c.Player.GroupNames[force.Group] : $"Reserve {c.Theatre.Zones[force.Zone]}").ToUpperInvariant();
            CardChips = ForceChips(c, units);
            CardUnits = units.Select(u => Row(c, u)).ToList();
            if (cardKey != force.Key) Renaming = false;
            cardGroup = force.Group;
            cardKey = force.Key;
        }

        /// <summary>The route preview under the pointer, shown in the card.</summary>
        internal void SetPreview(string text)
        {
            if ((text ?? "") == CardPreview) return;
            CardPreview = text ?? "";
            Changed(nameof(CardPreview));
            Changed(nameof(HasPreview));
        }

        /// <summary>A force was selected on the map: the card shows it, with none of its units selected.</summary>
        internal void SelectionChanged()
        {
            Picked.Clear();
            SetPreview("");
            Refresh();
        }

        // ---------- Fleet overview ----------

        /// <summary>Every force of the navy, one row each. A click selects it on the map.</summary>
        void FillOverview(Campaign c)
        {
            var rows = new List<ForceRow>();
            var mine = MapSession.MyForces().ToList();
            void Section(string heading, IEnumerable<MapSession.Force> list)
            {
                var l = list.ToList();
                if (l.Count == 0) return;
                rows.Add(new ForceRow { IsHeading = true, Heading = heading });
                foreach (var f in l)
                {
                    var units = MapSession.UnitsOf(c, f);
                    if (units.Count == 0) continue;
                    var force = f;
                    var fuel = units.Select(u => (u, share: Campaign.FuelShare(u))).Where(t => !double.IsNaN(t.share)).OrderBy(t => t.share).FirstOrDefault();
                    var worst = units.Select(u => StatusOf(c, u)).OrderByDescending(x => x.Level).FirstOrDefault(x => !x.Dim) ?? new Cell();
                    var orders = units.Where(u => u.Destination != u.Zone && !u.Item.IsAircraft).Select(u => c.Theatre.Zones[u.Destination]).Distinct().ToList();
                    rows.Add(new ForceRow
                    {
                        Name = f.Flight != null ? $"Flight {f.Flight.Id}" : f.Group > 0 ? c.Player.GroupNames[f.Group] : units.All(u => u.Item.IsAircraft) ? "Aircraft" : units.All(u => u.Item.IsSubmarine) ? "Submarines" : "Ships",
                        Where = c.Theatre.Zones[f.Zone] + (orders.Count > 0 ? " > " + string.Join(", ", orders) : f.Flight != null ? " > " + c.Theatre.Zones[f.Flight.Target] : ""),
                        Count = $"{units.Count}",
                        CountTip = Commands.Count(units),
                        Fuel = fuel.u != null && c.Phase != Phase.Peace
                            ? new Cell { Text = $"{fuel.share:P0}", Tip = $"Lowest: {ShortName(fuel.u)}", Level = fuel.share < 0.3 ? 1 : 0 }
                            : new Cell(),
                        Status = worst,
                        ShowCommand = new DelegateCommand(_ => MapSession.Show(force)),
                    });
                }
            }
            Section("GROUPS", mine.Where(f => f.Group > 0 && f.Flight == null).OrderBy(f => f.Group).ThenBy(f => f.Zone));
            Section("FLIGHTS", mine.Where(f => f.Flight != null));
            Section("RESERVE", mine.Where(f => f.Group == 0 && f.Flight == null).OrderBy(f => f.Zone));
            var shore = c.Player.Afloat.Where(u => u.Item.IsShore).OrderBy(u => u.Zone).ThenBy(u => u.Id).ToList();
            if (shore.Count > 0)
            {
                rows.Add(new ForceRow { IsHeading = true, Heading = "SHORE" });
                foreach (var u in shore)
                {
                    int zone = u.Zone;
                    rows.Add(new ForceRow
                    {
                        Name = ShortName(u), Where = c.Theatre.Zones[u.Zone], Count = "1", CountTip = u.Name,
                        Fuel = new Cell(), Status = StatusOf(c, u),
                        ShowCommand = new DelegateCommand(_ => MapSession.Centre(zone)),
                    });
                }
            }
            Overview = rows;
        }

        /// <summary>The selected force's place, orders, arrival and fuel range, as chips.</summary>
        static List<Chip> ForceChips(Campaign c, List<Unit> units)
        {
            var chips = new List<Chip>();
            if (units.Count == 0) return chips;
            var lead = units.OrderByDescending(u => u.Item.Price).First();
            chips.Add(new Chip { Label = "AT", Value = c.Theatre.Zones[lead.Zone], Tip = c.Theatre.InText(lead.Zone) });
            var moving = units.Where(u => u.Destination != u.Zone && !u.Item.IsAircraft).ToList();
            if (moving.Count > 0)
            {
                var slowest = moving.OrderByDescending(u => MapSession.HoursTo(c, u)).First();
                double hours = MapSession.HoursTo(c, slowest);
                chips.Add(new Chip { Label = "TO", Value = string.Join(", ", moving.Select(u => c.Theatre.Zones[u.Destination]).Distinct()) });
                chips.Add(new Chip { Label = "ETA", Value = Hours(hours), Tip = $"{ShortName(slowest)} arrives last, at {Campaign.CruiseKnots(slowest):0} kn." });
            }
            var ranges = units.Select(Campaign.RangeNm).Where(r => !double.IsNaN(r)).ToList();
            if (ranges.Count > 0)
            {
                var shortest = units.Where(u => !double.IsNaN(Campaign.RangeNm(u))).OrderBy(Campaign.RangeNm).First();
                chips.Add(new Chip
                {
                    Label = "RANGE", Value = $"{Math.Max(0, ranges.Min()):N0} nm", Level = shortest.Refuelling ? 1 : 0,
                    Tip = $"{ShortName(shortest)} has the least range at cruising speed before its reserve. The ring on the map shows it.",
                });
            }
            chips.Add(new Chip { Label = "UNITS", Value = $"{units.Count}", Tip = Commands.Count(units) });
            return chips;
        }

        /// <summary>Readiness as the game's three ranks: Green below 40%, Trained below 80%, Seasoned above.</summary>
        static int RankOf(double readiness) => readiness < 0.4 ? 1 : readiness < 0.8 ? 2 : 3;

        UnitRow Row(Campaign c, Unit u)
        {
            int id = u.Id;
            bool war = c.Phase != Phase.Peace;
            double fuel = Campaign.FuelShare(u);
            var row = new UnitRow
            {
                Id = id,
                Flag = Flag(u.Item.Supplier),
                Name = ShortName(u),
                NameTip = $"{u.Name}\nAge {u.AgeYears:0} years\nRunning cost {Campaign.Money(u.RunningCostPerYear)} a year",
                Fuel = war && !double.IsNaN(fuel)
                    ? new Cell { Text = $"{fuel:P0}", Tip = string.Join("\n", Campaign.FuelLasts(u)), Level = u.Refuelling || u.Flight?.Homeward == true ? 2 : fuel < 0.3 ? 1 : 0 }
                    : new Cell(),
                Damage = u.Damage > 0
                    ? new Cell { Text = $"{u.Damage / u.HitPoints:P0}", Level = u.Damage > u.HitPoints * Tuning.LightDamageShare ? 2 : 1,
                        Tip = u.Damage > u.HitPoints * Tuning.LightDamageShare ? "Heavy damage. Only a home dock can mend it." : "Light damage. Mended in any friendly port." }
                    : new Cell(),
                Rank = u.Crew == Crew.None ? 0 : RankOf(u.Readiness),
                CrewTip = $"{(u.Readiness < 0.4 ? "Green" : u.Readiness < 0.8 ? "Trained" : "Seasoned")}, readiness {u.Readiness:P0}\n{(u.Crew == Crew.None ? "No crew" : u.Crew + " crew")}",
                Status = StatusOf(c, u),
                CanMove = !u.Item.IsShore,
                IsAircraft = u.Item.IsAircraft,
                CrewFull = u.Crew == Crew.Full,
                CrewReduced = u.Crew == Crew.Reduced,
                CrewReserve = u.Crew == Crew.Reserve,
                SetFull = new DelegateCommand(_ => Do($"crew {id} full")),
                SetReduced = new DelegateCommand(_ => Do($"crew {id} reduced")),
                SetReserve = new DelegateCommand(_ => Do($"crew {id} reserve")),
                RefitText = c.Phase == Phase.Peace && !u.InRefit && !u.Item.IsAircraft && !u.Item.IsShore ? (u.RefitDeferred ? "Allow refit" : "Put off refit") : null,
                RefitCommand = new DelegateCommand(_ => Do(u.RefitDeferred ? $"defer {id} off" : $"defer {id}")),
                AutoCommand = new DelegateCommand(_ => Do($"fly {Chosen(id)} auto")),
                InGroup = u.Group > 0 && c.Player.GroupNames.ContainsKey(u.Group),
                NewGroupCommand = new DelegateCommand(_ => Do($"form {Chosen(id)} Task Group {Session.Commands.Campaign.Player.NextGroup}")),
                LeaveGroupCommand = new DelegateCommand(_ => Do($"leave {Chosen(id)}")),
            };
            var cells = Areas.Select(a =>
            {
                int load = u.Item.LoadOf(a.cls);
                if (load == 0) return new Cell();
                int left = u.RoundsOf(a.cls);
                return new Cell
                {
                    Text = $"{left}/{load}",
                    Level = left == 0 ? 2 : left * 2 < load ? 1 : 0,
                    Tip = $"{a.full}: {left} of {load}\n" + (u.Item.IsAircraft ? "Rearmed at its base." : u.Item.ReloadAtSea ? "Rearmed in port, or at sea from a supply ship that carries munitions." : "Rearmed only in port."),
                };
            }).ToList();
            (row.AntiShip, row.AntiAir, row.AntiSub) = (cells[0], cells[1], cells[2]);
            return row;
        }

        /// <summary>The one thing about a unit that most needs attention, as a short chip.</summary>
        static Cell StatusOf(Campaign c, Unit u)
        {
            if (u.Crew == Crew.None) return new Cell { Text = "No crew", Level = 2, Tip = "Laid up in port until people are free to crew it." };
            if (u.InRefit) return new Cell { Text = $"Refit {(u.RefitUntilDay - c.Today) / 30 + 1} mo", Tip = "In refit. It cannot sail until the refit ends." };
            if (u.Flight != null)
            {
                var f = u.Flight;
                string doing = f.Homeward ? "Home" : f.OnStation ? f.Mission.ToString() : "Out";
                return new Cell { Text = $"{doing} {c.Theatre.Zones[f.Target]}", Level = f.Homeward ? 1 : 0, Tip = $"{f.Mission} {(f.Mission == Mission.Strike ? "on" : "over")} {c.Theatre.InText(f.Target)}, {(f.Homeward ? "flying home" : f.OnStation ? "on station" : "on the way out")}." };
            }
            if (u.Item.IsAircraft)
            {
                if (c.WarMinute < u.ReadyMinute) return new Cell { Text = $"Rearm {Hours((u.ReadyMinute - c.WarMinute) / 60.0)}", Tip = "Rearming and being made ready." };
                if (u.Task != null) return new Cell { Text = $"{u.Task} {c.Theatre.Zones[u.TaskArea]}", Tip = "Your orders. It flies them when ready." };
                return new Cell { Text = c.Phase == Phase.Peace ? "-" : "Ready", Tip = "The air staff chooses its missions. Use the menu to give your own." };
            }
            if (u.Refuelling) return new Cell { Text = "To port", Level = 2, Tip = "Heading home for fuel or stores." };
            if (u.Item.StoresDays > 0 && c.Phase != Phase.Peace && u.Item.StoresDays - u.DaysAtSea <= 2)
                return new Cell { Text = $"Stores {Math.Max(0, u.Item.StoresDays - u.DaysAtSea):0} d", Level = 1, Tip = "Days of food and stores left. It heads home with a day left." };
            if (u.OverdueYears > 0) return new Cell { Text = $"Refit due {u.OverdueYears * 12:0} mo", Level = 1, Tip = "The refit is overdue. Readiness falls until it is done." };
            if (u.Crew == Crew.Reduced) return new Cell { Text = "Half crew", Level = 1, Tip = "Reduced crew: cheaper to run, less ready." };
            if (u.Crew == Crew.Reserve) return new Cell { Text = "Reserve", Level = 1, Tip = "Reserve crew: laid up, cheap to run, slow to make ready." };
            if (u.Destination != u.Zone && !u.Item.IsShore) return new Cell { Text = $"To {c.Theatre.Zones[u.Destination]}", Tip = $"Ordered to {c.Theatre.InText(u.Destination)}." };
            if (c.FriendlyPort(c.Player, u.Zone) && !u.Item.IsShore) return new Cell { Text = "In port" };
            return new Cell();
        }

        /// <summary>The units a row's menu applies to: the selected rows if this one is among them, else this one alone.</summary>
        static string Chosen(int id) => Picked.Contains(id) ? string.Join(",", Picked) : id.ToString();

        // ---------- Shipyard ----------

        void FillShipyard(Campaign c)
        {
            double running = c.Player.Afloat.Sum(u => u.RunningCostPerYear);
            ShopChips = new List<Chip>
            {
                new Chip { Label = "FUNDS", Value = Campaign.Money(c.Player.Treasury), Tip = "Prices are in today's US dollars and include the first load of missiles." },
                new Chip { Label = "BUDGET", Value = $"{Campaign.Money(c.PlayerBudget)}/yr" },
                new Chip { Label = "RUNNING", Value = $"{Campaign.Money(running)}/yr", Level = running > c.PlayerBudget * 0.6 ? 1 : 0, Tip = $"{running / Math.Max(1, c.PlayerBudget):P0} of the budget goes on running the fleet." },
                new Chip { Label = "PEOPLE FREE", Value = $"{Math.Max(0, Campaign.Spare(c.Player)):N0}", Tip = $"Trained people not yet in a crew. {c.Player.Intake:N0} are trained a year." },
            };
            ShopTabs = new List<Option>
            {
                new Option { Text = "NEW", Chosen = shopTab == "new", Command = new DelegateCommand(_ => { shopTab = "new"; Refresh(); }) },
                new Option { Text = $"SECOND-HAND {c.Offers.Count}", Chosen = shopTab == "used", Command = new DelegateCommand(_ => { shopTab = "used"; Refresh(); }) },
                new Option { Text = $"ON ORDER {c.Player.Orders.Count}", Chosen = shopTab == "orders", Command = new DelegateCommand(_ => { shopTab = "orders"; Refresh(); }) },
            };
            double spare = Campaign.Spare(c.Player);
            string AfterTip(Item item) =>
                $"Running cost {Campaign.Money(running)} a year, then {Campaign.Money(running + item.RunningCost)}: {(running + item.RunningCost) / Math.Max(1, c.PlayerBudget):P0} of the budget."
                + (item.Crew > 0 ? $"\nCrew {item.Crew:N0}, with {Math.Max(0, spare):N0} people free." + (item.Crew > spare ? " It would wait in port for a crew." : "") : "")
                + (item.Price >= Tuning.ShowpiecePrice ? $"\nA showpiece order: support for the navy rises {Tuning.ShowpieceSupport:P0}." : "");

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
                bool sells = c.Player.WillSell(item);
                int number = i + 1;
                bool guessedRunning = item.Guessed.Contains("running cost");
                Shop.Add(new ShopRow
                {
                    Flag = Flag(item.Supplier),
                    Name = ShortClass(item),
                    NameTip = item.Name + $"\nFrom {item.Supplier}" + (item.Guessed.Count > 0 ? "\nGuessed: " + string.Join(", ", item.Guessed) : ""),
                    Crew = item.Crew > 0 ? $"{item.Crew:N0}" : "-",
                    Build = item.CanOrder ? $"{item.BuildMonths} mo" : "-",
                    Running = Campaign.Money(item.RunningCost) + (guessedRunning ? "*" : ""),
                    RunningTip = guessedRunning ? "A year to run. Guessed from crew size." : "A year to run, with a full crew.",
                    AntiShip = Load(item, WeaponClass.AntiShip), AntiAir = Load(item, WeaponClass.AntiAir), AntiSub = Load(item, WeaponClass.AntiSub),
                    Price = Campaign.Money(item.Price),
                    ButtonText = !sells ? "REFUSED" : !item.CanOrder ? "N/A" : "ORDER",
                    ButtonTip = !sells ? $"{item.Supplier} will not sell to you." : !item.CanOrder ? "No build time is known, so it cannot be ordered." : AfterTip(item),
                    Enabled = sells && item.CanOrder && c.Player.Treasury >= item.Price && c.Phase != Phase.Over,
                    BuyCommand = new DelegateCommand(_ => Do($"buy {number}")),
                });
            }

            Used = c.Offers.OrderBy(o => o.Item.Kind).ThenBy(o => o.Item.Price).Select(o =>
            {
                var t = c.TermsFor(c.Player, o);
                bool sells = c.Player.WillSell(o.Item);
                double now = t.Credit ? t.MonthlyPayment : t.Price;
                int id = o.Id;
                return new ShopRow
                {
                    Flag = Flag(o.Item.Supplier),
                    Name = ShortClass(o.Item),
                    NameTip = $"{o.Item.Name}, {o.AgeYears:0} years old, from {o.Item.Supplier}. It arrives due for a refit.",
                    Crew = $"{o.AgeYears:0} yr",
                    Build = $"{t.DeliveryMonths} mo",
                    Running = $"{t.MonthsLeft} mo",
                    RunningTip = "How much longer the offer is open.",
                    AntiShip = Load(o.Item, WeaponClass.AntiShip), AntiAir = Load(o.Item, WeaponClass.AntiAir), AntiSub = Load(o.Item, WeaponClass.AntiSub),
                    Price = t.Credit ? $"{Campaign.Money(t.MonthlyPayment)}/mo" : Campaign.Money(t.Price),
                    PriceTip = t.Credit
                        ? $"{Campaign.Money(t.MonthlyPayment)} a month for {t.Payments / 12} years: {Campaign.Money(t.Price)} in all, {t.Discount:P0} off the new price."
                        : $"{t.Price / o.Item.Price:P0} of the new price of {Campaign.Money(o.Item.Price)}.",
                    ButtonText = sells ? "BUY" : "REFUSED",
                    ButtonTip = sells ? (t.DeliveryMonths > Tuning.UsedHandoverMonths ? "Arrives after your crew trains with the seller.\n" : "") + AfterTip(o.Item) : $"{o.Item.Supplier} will not sell to you.",
                    Enabled = sells && c.Player.Treasury >= now && c.Phase != Phase.Over,
                    BuyCommand = new DelegateCommand(_ => Do($"buyused {id}")),
                };
            }).ToList();

            OnOrder = c.Player.Orders.Select(o => new TableRow
            {
                Label = $"[{Flag(o.Item.Supplier)}]  {ShortClass(o.Item)}",
                LabelTip = o.Item.Name,
                A = o.UsedAgeYears >= 0 ? "Second-hand" : "New",
                B = $"{o.MonthsLeft} mo",
                Tip = o.UsedAgeYears >= 0 ? "Months until it arrives." : "Months of building left.",
            }).ToList();
            if (c.Player.MinesInStock > 0)
                OnOrder.Add(new TableRow { Label = "Mines", A = $"{c.Player.MinesInStock} in store", B = c.Theatre.Zones[c.Player.MineZone], Tip = "Laid once war starts." });
        }

        static string Load(Item item, WeaponClass cls) => item.LoadOf(cls) > 0 ? $"{item.LoadOf(cls)}" : "-";

        // ---------- Stores ----------

        void FillStores(Campaign c)
        {
            Stock = Areas.Select(a =>
            {
                double reload = c.Player.Afloat.Sum(u => u.Item.LoadOf(a.cls) * u.Item.RoundPriceOf(a.cls));
                double coming = c.Player.StockOrders.Where(o => o.Class == a.cls).Sum(o => o.Value);
                double amount = Math.Max(1, Math.Round(reload));
                return new TableRow
                {
                    Label = a.name,
                    LabelTip = a.full,
                    A = Campaign.Money(c.Player.Stock.GetValueOrDefault(a.cls)),
                    B = Campaign.Money(coming),
                    C = Campaign.Money(reload),
                    Tip = $"In store, on order, and the cost of one full reload of your fleet. Orders arrive in {Tuning.StockDeliveryMonths} months.",
                    ButtonText = "ORDER RELOAD",
                    Enabled = reload > 0 && c.Player.Treasury >= amount,
                    Command = new DelegateCommand(_ => Do(string.Format(CultureInfo.InvariantCulture, "stock {0} {1:0}", a.word, amount))),
                };
            }).ToList();
            MinesInStore = $"{c.Player.MinesInStock}";
            MinesZone = c.Theatre.Zones[c.Player.MineZone];
            MineZones = Enumerable.Range(0, c.Theatre.Zones.Length).Where(c.CanMine).Select(z => new Option
            {
                Text = c.Theatre.Zones[z],
                Tip = c.Theatre.InText(z),
                Chosen = z == c.Player.MineZone,
                Command = new DelegateCommand(_ => Do($"mines {z + 1}")),
            }).ToList();
        }

        // ---------- Government ----------

        void FillGovernment(Campaign c)
        {
            BudgetText = $"{Campaign.Money(c.PlayerBudget)}/yr";
            BudgetOptions = new[] { 0, 0.1, 0.25, Tuning.MaxBudgetExtra }.Distinct().Select(extra => new Option
            {
                Text = extra == 0 ? "NORMAL" : $"+{extra:P0}",
                Tip = extra == 0 ? "The normal budget." : $"Ask for {extra:P0} more. Support for the navy falls {Tuning.SupportCostPerExtraPerMonth * extra:P0} each month you have it.",
                Chosen = Math.Abs(c.BudgetExtra - extra) < 0.001,
                Command = new DelegateCommand(_ => Do(string.Format(CultureInfo.InvariantCulture, "budget {0:0}", extra * 100))),
            }).ToList();
            SupportValue = c.Support * 100;
            SupportText = $"{c.Support:P0}";
            SupportTip = $"Below {Tuning.SupportFloor:P0}, extra money is withdrawn and the budget is cut by {Tuning.BudgetCutWhenSupportFails:P0}.\nShowpiece orders over {Campaign.Money(Tuning.ShowpiecePrice)} raise it.";
            PeopleText = $"{Math.Max(0, Campaign.Spare(c.Player)):N0} free of {c.Player.Trained:N0}";
            PeopleTip = $"{c.Player.Intake:N0} trained a year.";
            IntelOptions = Enumerable.Range(0, 4).Select(level => new Option
            {
                Text = level == 0 ? "NONE" : $"{level}",
                Tip = level == 0 ? "No spending on intelligence." : $"{Campaign.Money(level * Tuning.IntelCostPerLevel)} a year. Better estimates of the neighbour's forces.",
                Chosen = c.Player.IntelLevel == level,
                Command = new DelegateCommand(_ => Do($"intel {level}")),
            }).ToList();
            SupplierChips = Suppliers.All.Select(s =>
            {
                double r = c.Player.RelationWith(s);
                bool cut = c.Player.SparesCut.Contains(s);
                return new Chip
                {
                    Label = Flag(s),
                    Value = r >= 0.7 ? "FRIENDLY" : r >= 0.3 ? "NEUTRAL" : r >= 0 ? "COOL" : "HOSTILE",
                    Level = cut || r < 0 ? 2 : r < 0.3 ? 1 : 0,
                    Tip = $"{s}: {Commands.Mood(r)}" + (cut ? "\nSpare parts and missiles stopped." : ""),
                };
            }).ToList();
            EnemyEstimate = c.EnemyEstimate.OrderBy(e => e.Key).Select(e => new TableRow
            {
                Label = (KindNames.TryGetValue(e.Key, out var k) ? k : e.Key).ToUpperInvariant(),
                A = e.Value.low == e.Value.high ? $"{e.Value.low}" : $"{e.Value.low}-{e.Value.high}",
                Tip = "What your intelligence says the neighbour has. More spending narrows the range.",
            }).ToList();
            if (EnemyEstimate.Count == 0) EnemyEstimate.Add(new TableRow { Label = "NO ESTIMATE YET", A = "" });
            ShowWarMeasures = c.Phase == Phase.War || c.Phase == Phase.Ceasefire;
            WarMeasures = new List<Option>
            {
                new Option
                {
                    Text = "WEAPONS FREE", Chosen = c.WeaponsFree, Enabled = !c.WeaponsFree,
                    Tip = "Let your forces attack the enemy's coast and ports.\nOutside pressure for a ceasefire grows faster, and suppliers cool.",
                    Command = new DelegateCommand(_ => Do("weaponsfree")),
                },
                new Option
                {
                    Text = $"RESERVISTS {Tuning.ReservistDays} d", Chosen = c.Player.ReservistsRecalled, Enabled = !c.Player.ReservistsRecalled,
                    Tip = $"Recall reservists, once a war. They report in {Tuning.ReservistDays} days.",
                    Command = new DelegateCommand(_ => Do("reservists")),
                },
                new Option
                {
                    Text = $"CONSCRIPTS {Tuning.ConscriptTrainingDays} d", Chosen = c.Player.ConscriptionFromDay > 0, Enabled = c.Player.ConscriptionFromDay <= 0,
                    Tip = $"Call up conscripts for the rest of the war. The first finish training in {Tuning.ConscriptTrainingDays} days.",
                    Command = new DelegateCommand(_ => Do("conscripts")),
                },
            };
        }

        // ---------- Battles ----------

        void FillBattles(Campaign c)
        {
            int waiting = c.PendingBattles.Count;
            BattleCards = c.PendingBattles.Select(e =>
            {
                var ours = e.Units.Where(u => c.Player.Units.Contains(u) && !u.Sunk).ToList();
                var theirs = e.Units.Where(u => c.Neighbour.Units.Contains(u) && !u.Sunk).ToList();
                int id = e.Id, zone = e.Zone;
                return new BattleCard
                {
                    Title = $"CONTACT  {c.Theatre.Zones[e.Zone]}  {e.Minute % Tuning.MinutesPerDay / 60:00}:{e.Minute % 60:00}",
                    Ours = Classes(ours),
                    Theirs = Classes(theirs),
                    OursStrength = Strength(ours),
                    TheirsStrength = Strength(theirs),
                    OursStrengthTip = StrengthTip(ours),
                    TheirsStrengthTip = StrengthTip(theirs),
                    OursFound = e.PlayerFound,
                    TheirsFound = e.EnemyFound,
                    ShowCommand = new DelegateCommand(_ => MapSession.Centre(zone)),
                    AutoCommand = new DelegateCommand(_ => Do($"auto {id}")),
                    TacticalCommand = new DelegateCommand(_ => Session.Answer($"fight {id}")),
                    TacticalTip = "Fight it in the tactical view, with both sides' whole forces in the theatre." + (waiting > 1 ? $"\nIt settles all {waiting} waiting battles." : ""),
                };
            }).ToList();
            Reports = c.Battles.Skip(reportsSeen).Reverse().Take(6).Select(r =>
            {
                string Lost(Side side) => Classes(r.Sunk.Where(u => side.Units.Contains(u)).ToList());
                int zone = r.Zone;
                return new ReportCard
                {
                    Title = (r.Air ? r.Sorties > 0 ? $"{(r.By == c.Player ? "YOUR" : "ENEMY")} AIR STRIKE" : "AIR FIGHT" : "BATTLE") + $"  {c.Theatre.Zones[r.Zone]}",
                    OursFired = $"{r.FiredBy(c.Player)}", OursHit = $"{r.HitBy(c.Player)}", OursLost = Lost(c.Player),
                    TheirsFired = $"{r.FiredBy(c.Neighbour)}", TheirsHit = $"{r.HitBy(c.Neighbour)}", TheirsLost = Lost(c.Neighbour),
                    ShowCommand = new DelegateCommand(_ => MapSession.Centre(zone)),
                };
            }).ToList();
        }

        /// <summary>Units counted by class: "4 Komar, Osa II, Krivak I".</summary>
        static string Classes(List<Unit> units) => units.Count == 0 ? "-" :
            string.Join(", ", units.GroupBy(u => ShortClass(u.Item)).Select(g => g.Count() == 1 ? g.Key : $"{g.Count()} {g.Key}"));

        static string Strength(List<Unit> units) =>
            string.Join("   ", Areas.Select(a => $"{a.name} {units.Sum(u => u.RoundsOf(a.cls))}")) + $"   REACH {Reach(units):0} km";

        static double Reach(List<Unit> units) =>
            units.Where(u => u.RoundsOf(WeaponClass.AntiShip) > 0).Select(u => u.Item.RangeKm.TryGetValue(WeaponClass.AntiShip, out var r) ? r : 0).DefaultIfEmpty(0).Max();

        static string StrengthTip(List<Unit> units) =>
            "Rounds each side has in the battle, by the game's warfare areas, and its longest anti-ship reach.\n" + string.Join("\n", Areas.Select(a => $"{a.name}: {a.full}"));

        // ---------- Log ----------

        void FillLog(Campaign c)
        {
            LogFilters = new[] { ("all", "ALL"), ("war", "WAR"), ("warnings", "WARNINGS"), ("fleet", "FLEET") }.Select(f => new Option
            {
                Text = f.Item2,
                Chosen = logFilter == f.Item1,
                Command = new DelegateCommand(_ => { logFilter = f.Item1; Refresh(); }),
            }).ToList();
            bool Wanted(LogEntry e) => logFilter switch
            {
                "war" => e.Kind is LogKind.War or LogKind.Battle,
                "warnings" => e.Kind is LogKind.Warning or LogKind.Politics,
                "fleet" => e.Kind is LogKind.Fleet or LogKind.Delivery or LogKind.Fuel,
                _ => true,
            };
            var rows = new List<LogRow>();
            // Newest first; the same text in a row is one line with a count.
            var entries = c.Entries.Where(Wanted).Reverse().Take(400).ToList();
            for (int i = 0; i < entries.Count && rows.Count < 120;)
            {
                var e = entries[i];
                int j = i + 1;
                while (j < entries.Count && entries[j].Kind == e.Kind && Same(entries[j].Text, e.Text)) j++;
                int n = j - i;
                int zone = e.Zone;
                rows.Add(new LogRow
                {
                    When = n > 1 ? $"{Campaign.Short(entries[j - 1])}-" : Campaign.Short(e),
                    Mark = Mark(e.Kind),
                    Text = n > 1 ? $"{e.Text}  x{n}" : e.Text,
                    Level = e.Kind is LogKind.Battle or LogKind.War ? 2 : e.Kind is LogKind.Warning or LogKind.Fuel ? 1 : 0,
                    HasPlace = zone >= 0,
                    ShowCommand = new DelegateCommand(_ => { if (zone >= 0) MapSession.Centre(zone); }),
                });
                i = j;
            }
            LogRows = rows;
        }

        /// <summary>Two entries say the same thing if they differ only in their figures, as "50 mines delivered. 300 in store." does.</summary>
        static bool Same(string a, string b) => Strip(a) == Strip(b);

        static string Strip(string s) => new string(s.Where(ch => !char.IsDigit(ch)).ToArray());

        static string Mark(LogKind kind) => kind switch
        {
            LogKind.Battle => "BATTLE", LogKind.War => "WAR", LogKind.Warning => "WARNING", LogKind.Fuel => "FUEL", LogKind.Delivery => "DELIVERY",
            LogKind.Fleet => "FLEET", LogKind.Weather => "WEATHER", LogKind.Politics => "POLITICS", _ => "NEWS",
        };
    }
}
