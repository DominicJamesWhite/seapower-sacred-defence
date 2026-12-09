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
/// Everything the campaign view draws over the map:
/// <list type="bullet">
/// <item>the top bar: date, funds, support, the enemy's aim, alerts, the drawers and NEXT MONTH;</item>
/// <item>the fleet list down the left side: every task force, submarine group, ship, squadron, patrol zone, shore site and
/// delivery, as a tree;</item>
/// <item>the card at the bottom: whatever is selected, with a button for every order that applies to it;</item>
/// <item>the drawers on the right: shipyard, government, enemy and log, and the battles waiting;</item>
/// <item>windows for the month's report and a unit's details.</item>
/// </list>
/// Every order runs one of the campaign's typed orders through the session, so it is saved and played again on load.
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

    /// <summary>When something some hours from now happens, on the campaign clock: "D4 14:20", the day of the war and the
    /// time, as the game's waypoints show their arrival time. In peace, which moves a month at a time, the hours.</summary>
    internal static string Arrival(Campaign c, double hours)
    {
        if (!c.AtWar || double.IsNaN(hours) || double.IsInfinity(hours)) return Hours(hours);
        double minute = c.WarMinute + hours * 60;
        var at = new DateTime(MapClock.FirstYear + c.Month / 12, c.Month % 12 + 1, 1).AddMinutes(minute);
        return $"D{(int)(minute / Tuning.MinutesPerDay) + 1} {at:HH:mm}";
    }

    internal static string Hours(double hours) => hours < 1 ? $"{hours * 60:0} min" : hours < 48 ? $"{(int)hours} h {(int)(hours * 60) % 60:00}" : $"{hours / 24:0.0} d";

    static string Ids(IEnumerable<Unit> units) => string.Join(",", units.Select(u => u.Id));

    /// <summary>The Sea Power names for the patrol zone types.</summary>
    internal static string TypeName(ZoneType t) => t switch
    {
        ZoneType.CombatAirPatrol => "Combat Air Patrol",
        ZoneType.MaritimePatrol => "Maritime Patrol",
        ZoneType.AntiSurface => "Anti-Surface Warfare",
        _ => "Minefield",
    };

    static string TypeShort(ZoneType t) => t switch
    {
        ZoneType.CombatAirPatrol => "CAP",
        ZoneType.MaritimePatrol => "MPA",
        ZoneType.AntiSurface => "ASuW",
        _ => "MINES",
    };

    static string TypeWord(ZoneType t) => t switch
    {
        ZoneType.CombatAirPatrol => "cap",
        ZoneType.MaritimePatrol => "patrol",
        ZoneType.AntiSurface => "asuw",
        _ => "mines",
    };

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

    /// <summary>A button: an order, a tab or one of a few choices, with the chosen one marked.</summary>
    public sealed class Option
    {
        public string Text { get; set; }
        public string Tip { get; set; }
        public bool Chosen { get; set; }
        public bool Enabled { get; set; } = true;
        public ICommand Command { get; set; }
        /// <summary>A list to choose from: the button opens it as a menu, and a row's right-click menu shows it as a submenu.</summary>
        internal List<(string text, Action action)> Sub;
        /// <summary>The submenu it sits in on a row's right-click menu, as the game groups its unit menu. Null for the top.</summary>
        internal string MenuGroup;
        /// <summary>Its wording in that menu, where it differs from the button's.</summary>
        internal string MenuText;
    }

    /// <summary>A unit, or a squadron of aircraft, as a row of figures in the card.</summary>
    public sealed class UnitRow
    {
        public int Id { get; set; }
        /// <summary>The units the row stands for: one, or a squadron's aircraft.</summary>
        internal List<int> Ids = new List<int>();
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
    }

    /// <summary>A row of the fleet list: a heading, a group, a ship, a squadron, a base, a zone, a shore site or a delivery.</summary>
    /// <summary>A row of the fleet list, laid out as the game's Formation Manager lays out its tree: the name in bright text,
    /// a second line under it, its members below it, and for aircraft their orders where the game puts an air formation's
    /// control mode. It takes the game's own drags: the game calls OnDragDropCompleted when a dragged row is dropped.</summary>
    public sealed class FleetRow : SeapowerUI.IDragDropCompleted
    {
        internal string Key;
        public string Name { get; set; }
        /// <summary>The second line: "2 x DD, 1 x FFG" for a group or base, as the game writes it, or a unit's class.</summary>
        public string Summary { get; set; } = "";
        public string Tip { get; set; }
        /// <summary>The group's leader: the game marks it with a crown.</summary>
        public bool IsLeader { get; set; }
        public double Opacity { get; set; } = 1;
        public bool Selected { get; set; }
        public List<FleetRow> Children { get; set; } = new List<FleetRow>();
        bool expanded;
        public bool IsExpanded
        {
            get => expanded;
            set { if (expanded == value) return; expanded = value; Expand?.Invoke(value); }
        }
        /// <summary>A squadron's orders: Idle, Air Staff or a patrol zone, chosen from a list.</summary>
        public List<string> Modes { get; set; } = new List<string>();
        public bool HasModes => Modes.Count > 0;
        string mode;
        public string Mode
        {
            get => mode;
            set
            {
                if (value == null || value == mode) return;
                bool chosen = mode != null;
                mode = value;
                if (chosen) SetMode?.Invoke(value);
            }
        }
        public ICommand FindCommand { get; set; }
        public ICommand MenuCommand { get; set; }
        public Noesis.DragDropCompletedCallback OnDragDropCompleted { get; }

        internal Action<bool> Select;
        internal Action<bool> Expand;
        internal Action<string> SetMode;
        /// <summary>What can be dragged from this row, and what this row takes when something is dropped on it.</summary>
        internal List<int> Drag;
        internal int DragGroup, DropGroup, DropZone, LoneShip, MemberOf;

        public FleetRow()
        {
            OnDragDropCompleted = (source, data, target, point, effects) => MapSession.Dropped(this, target);
        }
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
        public string Speed { get; set; }
        public string Range { get; set; }
        public string RangeTip { get; set; }
        public ICommand InfoCommand { get; set; }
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
        /// <summary>Units picked in the card's list. While any are, orders go to them rather than the whole selection.</summary>
        internal static readonly HashSet<int> Picked = new HashSet<int>();

        string tab = "";
        string shopTab = "new";
        string sortBy = "";
        /// <summary>After action reports already seen. They last while the game runs, so a report from the tactical view shows on return.</summary>
        static int reportsSeen = -1;
        float messageAt;
        readonly HashSet<string> open = new HashSet<string>();

        public List<Chip> StatusChips { get; private set; } = new List<Chip>();
        public List<Chip> AlertChips { get; private set; } = new List<Chip>();
        public string Message { get; private set; } = "";
        public bool HasMessage => Message.Length > 0;
        public string NextText { get; private set; } = "NEXT MONTH";
        public bool HasNext => NextText != null;

        public bool ShowDrawer => tab != "";
        public bool ShowShipyard => tab == "shipyard";
        public bool ShowGovernment => tab == "government";
        public bool ShowEnemy => tab == "enemy";
        public bool ShowBattles => tab == "battles";
        public string DrawerTitle => tab switch
        {
            "shipyard" => "SHIPYARD", "government" => "GOVERNMENT", "enemy" => "ENEMY", "battles" => "BATTLES", _ => "",
        };
        /// <summary>The tactical view opens in war and in a ceasefire.</summary>
        public bool ShowTactical => Session.Commands?.Campaign?.AtWar == true;
        public ICommand TacticalCommand { get; }

        // The fleet list.
        bool fleetOpen = true;
        public bool ShowFleet => fleetOpen;
        public double CardLeft => fleetOpen ? 330 : 20;
        public List<FleetRow> FleetAll { get; private set; } = new List<FleetRow>();
        public List<FleetRow> FleetSurface { get; private set; } = new List<FleetRow>();
        public List<FleetRow> FleetSubs { get; private set; } = new List<FleetRow>();
        public List<FleetRow> FleetAir { get; private set; } = new List<FleetRow>();
        public List<FleetRow> FleetHelos { get; private set; } = new List<FleetRow>();
        public List<FleetRow> FleetGround { get; private set; } = new List<FleetRow>();
        public List<FleetRow> FleetZones { get; private set; } = new List<FleetRow>();
        public bool HasFleetAll => FleetAll.Count > 0;
        public bool HasFleetSurface => FleetSurface.Count > 0;
        public bool HasFleetSubs => FleetSubs.Count > 0;
        public bool HasFleetAir => FleetAir.Count > 0;
        public bool HasFleetHelos => FleetHelos.Count > 0;
        public bool HasFleetGround => FleetGround.Count > 0;
        public int FleetTab { get; set; }
        public ICommand NewZoneCommand { get; }
        public ICommand ToggleFleet { get; }

        // The card.
        public bool HasCard { get; private set; }
        public string CardTitle { get; private set; }
        public string CardTitleTip { get; private set; }
        public List<Chip> CardChips { get; private set; } = new List<Chip>();
        public List<Option> CardActions { get; private set; } = new List<Option>();
        public List<UnitRow> CardUnits { get; private set; } = new List<UnitRow>();
        public bool HasCardUnits => CardUnits.Count > 0;
        public string CardPreview { get; private set; } = "";
        public bool HasPreview => CardPreview.Length > 0;
        public bool Renaming { get; private set; }
        public bool NotRenaming => !Renaming;
        public string RenameText { get; set; } = "";
        public ICommand RenameCommand { get; }
        public ICommand StartRename { get; }
        public ICommand CancelRename { get; }
        /// <summary>What a rename changes: a group's number, or a patrol zone's as a negative number.</summary>
        int renaming;

        // Renaming by clicking the card's title.
        public bool CanRename { get; private set; }

        // An order waiting for its target.

        // A question before an order: "Merge Task Force 2 into Task Force 1?".
        Action askAction;
        public bool Asking => askAction != null;
        public string AskText { get; private set; } = "";
        public string AskYesText { get; private set; } = "";
        public ICommand AskYes { get; }
        public ICommand AskNo { get; }

        // After action reports not yet read, in a window.
        public bool ShowNewReports { get; private set; }
        public List<ReportCard> NewReports { get; private set; } = new List<ReportCard>();
        public ICommand CloseNewReports { get; }

        // The details window can open the game's own reference for the class.
        Item detailsItem;
        public ICommand ReferenceCommand { get; }

        // Drawing a patrol zone.
        public bool Editing => MapSession.Editing != null;
        public string EditText { get; private set; } = "";
        public ICommand EditDone { get; }
        public ICommand EditCancel { get; }

        // Windows.
        public bool ShowReport { get; private set; }
        public string ReportTitle { get; private set; } = "";
        public List<LogRow> ReportRows { get; private set; } = new List<LogRow>();
        public ICommand CloseReport { get; }
        public bool ShowDetails { get; private set; }
        public string DetailsTitle { get; private set; } = "";
        public List<TableRow> DetailsRows { get; private set; } = new List<TableRow>();
        public ICommand CloseDetails { get; }
        public bool ShowLegend => true;
        public bool ShowControlLegend => Session.Commands?.Campaign?.AtWar == true;

        // Shipyard.
        public List<Chip> ShopChips { get; private set; } = new List<Chip>();
        public List<Option> ShopTabs { get; private set; } = new List<Option>();
        public bool ShowNew => shopTab == "new";
        public bool ShowUsed => shopTab == "used";
        public bool ShowStock => shopTab == "stock";
        public bool ShowOrders => shopTab == "orders";
        public bool ShowItemHeads => shopTab == "new" || shopTab == "used";
        public List<Option> SortHeads { get; private set; } = new List<Option>();
        public List<ShopRow> Shop { get; private set; } = new List<ShopRow>();
        public List<ShopRow> Used { get; private set; } = new List<ShopRow>();
        public bool NoUsed => Used.Count == 0;
        public List<TableRow> OnOrder { get; private set; } = new List<TableRow>();
        public bool NoOrders => OnOrder.Count == 0;
        public List<TableRow> Stock { get; private set; } = new List<TableRow>();
        public string ReloadCount => $"{reloads}";
        public ICommand ReloadsLess { get; }
        public ICommand ReloadsMore { get; }
        int reloads = 1;
        public List<TableRow> MineRows { get; private set; } = new List<TableRow>();
        public List<Option> MineActions { get; private set; } = new List<Option>();
        // Buying: the item and how many, shown for confirmation before money is spent.
        Item pendingItem;
        int pendingOffer;
        int pendingCount = 1;
        public bool Confirming => pendingItem != null;
        public string ConfirmTitle { get; private set; } = "";
        public string ConfirmCount => $"{pendingCount}";
        public bool ConfirmHasCount => pendingOffer == 0;
        public List<TableRow> ConfirmRows { get; private set; } = new List<TableRow>();
        public ICommand ConfirmBuy { get; }
        public ICommand ConfirmCancel { get; }
        public ICommand ConfirmLess { get; }
        public ICommand ConfirmMore { get; }
        int cancelling = -1;

        // Government.
        public List<Option> BudgetOptions { get; private set; } = new List<Option>();
        public string BudgetText { get; private set; }
        public double SupportValue { get; private set; }
        public string SupportText { get; private set; }
        public string SupportTip { get; private set; }
        public string PeopleText { get; private set; }
        public string PeopleTip { get; private set; }
        public List<Option> IntelOptions { get; private set; } = new List<Option>();
        public List<Chip> SupplierChips { get; private set; } = new List<Chip>();
        public bool ShowWarMeasures { get; private set; }
        public List<Option> WarMeasures { get; private set; } = new List<Option>();
        public List<TableRow> Debts { get; private set; } = new List<TableRow>();
        public bool NoDebts => Debts.Count == 0;

        // Enemy.
        public List<Chip> EnemyChips { get; private set; } = new List<Chip>();
        public List<TableRow> EnemyEstimate { get; private set; } = new List<TableRow>();

        // Battles.
        public List<BattleCard> BattleCards { get; private set; } = new List<BattleCard>();
        public bool HasBattles => BattleCards.Count > 0;
        public bool NoBattles => !HasBattles;
        public ICommand AutoAll { get; }

        // Log.

        public ICommand BackCommand { get; } = new DelegateCommand(_ => MapSession.Close());
        public ICommand NextCommand { get; }
        public ICommand ShipyardTab { get; }
        public ICommand GovernmentTab { get; }
        public ICommand EnemyTab { get; }
        public ICommand CloseDrawer { get; }

        public Model()
        {
            NextCommand = new DelegateCommand(_ => Next());
            TacticalCommand = new DelegateCommand(_ => Session.Answer("tactical open"));
            ShipyardTab = new DelegateCommand(_ => Open("shipyard"));
            GovernmentTab = new DelegateCommand(_ => Open("government"));
            EnemyTab = new DelegateCommand(_ => Open("enemy"));
            CloseDrawer = new DelegateCommand(_ => { tab = ""; Refresh(); });
            ToggleFleet = new DelegateCommand(_ => { fleetOpen = !fleetOpen; Changed(nameof(ShowFleet)); Changed(nameof(CardLeft)); });
            NewZoneCommand = new DelegateCommand(_ => ZoneTypeMenu());
            AutoAll = new DelegateCommand(_ => Do("auto"));
            RenameCommand = new DelegateCommand(_ => FinishRename());
            StartRename = new DelegateCommand(_ => BeginRename());
            CancelRename = new DelegateCommand(_ => { Renaming = false; Refresh(); });
            EditDone = new DelegateCommand(_ => MapSession.FinishEdit());
            EditCancel = new DelegateCommand(_ => MapSession.CancelEdit());
            CloseReport = new DelegateCommand(_ => { ShowReport = false; Changed(nameof(ShowReport)); });
            CloseDetails = new DelegateCommand(_ => { ShowDetails = false; Changed(nameof(ShowDetails)); });
            ReloadsLess = new DelegateCommand(_ => { reloads = Math.Max(1, reloads - 1); Refresh(); });
            ReloadsMore = new DelegateCommand(_ => { reloads = Math.Min(9, reloads + 1); Refresh(); });
            ConfirmLess = new DelegateCommand(_ => { pendingCount = Math.Max(1, pendingCount - 1); Refresh(); });
            ConfirmMore = new DelegateCommand(_ => { pendingCount = Math.Min(20, pendingCount + 1); Refresh(); });
            ConfirmCancel = new DelegateCommand(_ => { pendingItem = null; Refresh(); });
            ConfirmBuy = new DelegateCommand(_ => Buy());
            AskYes = new DelegateCommand(_ => { var act = askAction; askAction = null; Changed(nameof(Asking)); act?.Invoke(); });
            AskNo = new DelegateCommand(_ => { askAction = null; Changed(nameof(Asking)); });
            CloseNewReports = new DelegateCommand(_ => { ShowNewReports = false; Changed(nameof(ShowNewReports)); });
            ReferenceCommand = new DelegateCommand(_ => { if (detailsItem != null && !MapSession.OpenReference(detailsItem)) Show("THE GAME'S REFERENCE WOULD NOT OPEN"); });
            var c = Session.Commands?.Campaign;
            if (c != null)
            {
                if (reportsSeen < 0 || reportsSeen > c.Battles.Count) reportsSeen = c.Battles.Count;
                if (c.PendingBattles.Count > 0) tab = "battles";
            }
            Refresh();
            if (c != null && c.PendingBattles.Count == 0 && c.Battles.Count > reportsSeen) OpenNewReports();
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
            pendingItem = null;
            cancelling = -1;
            Refresh();
        }

        /// <summary>Ends the month in peace, and shows what happened in the month's report. In war the game's time panel
        /// runs the clock instead.</summary>
        void Next()
        {
            var c = Session.Commands.Campaign;
            if (c.PendingBattles.Count > 0)
            {
                tab = "battles";
                Refresh();
                return;
            }
            if (c.Phase != Phase.Peace) return;
            string month = c.When;
            int before = c.Entries.Count;
            Session.Answer("next");
            var news = c.Entries.Skip(before).Reverse().ToList();
            if (c.PendingBattles.Count > 0) tab = "battles";
            if (news.Count > 0 && MapSession.GameWindow(month.ToUpperInvariant(), news.Select(e => Line(e, 1)).ToList(), "LogList")) { }
            else if (news.Count > 0)
            {
                ReportTitle = month.ToUpperInvariant();
                ReportRows = news.Select(e => Line(e, 1)).ToList();
                ShowReport = true;
                Changed(nameof(ReportTitle));
                Changed(nameof(ReportRows));
                Changed(nameof(ShowReport));
            }
            MapSession.Sync();
        }

        /// <summary>Runs an order, shows its answer briefly and brings the map up to date.</summary>
        internal List<string> Do(string order)
        {
            var c = Session.Commands.Campaign;
            int before = c.Entries.Count;
            var answer = Session.Answer(order).Where(a => !a.StartsWith(c.When + ". Money", StringComparison.Ordinal)).ToList();
            var news = c.Entries.Skip(before).Select(e => e.Text).ToList();
            var lines = answer.Count > 0 && news.Count == 0 ? answer : news;
            if (c.PendingBattles.Count == 0 && tab == "battles") tab = "";
            MapSession.Sync();
            Show(lines.Count == 0 ? "" : lines.Last());
            return answer;
        }

        /// <summary>Runs several orders, then shows the last answer and brings the map up to date once.</summary>
        void DoAll(IEnumerable<string> orders)
        {
            var c = Session.Commands.Campaign;
            var last = new List<string>();
            foreach (var order in orders)
            {
                var answer = Session.Answer(order).Where(a => !a.StartsWith(c.When + ". Money", StringComparison.Ordinal)).ToList();
                if (answer.Count > 0) last = answer;
            }
            MapSession.Sync();
            Show(last.LastOrDefault() ?? "");
        }

        internal void Show(string text)
        {
            Message = text ?? "";
            messageAt = Time.realtimeSinceStartup;
            Refresh();
        }

        static readonly string[] Bound =
        {
            nameof(StatusChips), nameof(AlertChips), nameof(Message), nameof(HasMessage), nameof(NextText), nameof(HasNext),
            nameof(ShowTactical), nameof(ShowDrawer), nameof(ShowShipyard), nameof(ShowGovernment), nameof(ShowEnemy), nameof(ShowBattles),
            nameof(DrawerTitle), nameof(ShowFleet), nameof(CardLeft),
            nameof(FleetAll), nameof(FleetSurface), nameof(FleetSubs), nameof(FleetAir), nameof(FleetHelos), nameof(FleetGround), nameof(FleetZones),
            nameof(HasFleetAll), nameof(HasFleetSurface), nameof(HasFleetSubs), nameof(HasFleetAir), nameof(HasFleetHelos), nameof(HasFleetGround),
            nameof(HasCard), nameof(CardTitle), nameof(CardTitleTip), nameof(CardChips), nameof(CardActions), nameof(CardUnits), nameof(HasCardUnits),
            nameof(CardPreview), nameof(HasPreview), nameof(Renaming), nameof(NotRenaming), nameof(RenameText),
            nameof(Editing), nameof(EditText), nameof(ShowControlLegend), nameof(CanRename),
            nameof(ShopChips), nameof(ShopTabs), nameof(ShowNew), nameof(ShowUsed), nameof(ShowStock), nameof(ShowOrders), nameof(ShowItemHeads),
            nameof(SortHeads), nameof(Shop), nameof(Used), nameof(NoUsed), nameof(OnOrder), nameof(NoOrders), nameof(Stock), nameof(ReloadCount),
            nameof(MineRows), nameof(MineActions), nameof(Confirming), nameof(ConfirmTitle), nameof(ConfirmCount), nameof(ConfirmHasCount), nameof(ConfirmRows),
            nameof(BudgetOptions), nameof(BudgetText), nameof(SupportValue), nameof(SupportText), nameof(SupportTip), nameof(PeopleText), nameof(PeopleTip),
            nameof(IntelOptions), nameof(SupplierChips), nameof(ShowWarMeasures), nameof(WarMeasures), nameof(Debts), nameof(NoDebts),
            nameof(EnemyChips), nameof(EnemyEstimate),
            nameof(BattleCards), nameof(HasBattles), nameof(NoBattles),
        };

        internal void Refresh()
        {
            var c = Session.Commands?.Campaign;
            if (c == null) return;
            ExpireMessage();
            var before = ListProperties.ToDictionary(p => p, p => p.GetValue(this));
            FillBar(c);
            NextText = c.PendingBattles.Count > 0 ? "BATTLES" : c.Phase == Phase.Peace ? "NEXT MONTH" : c.Phase == Phase.Over ? "CAMPAIGN OVER" : null;
            Picked.RemoveWhere(id => !c.Player.Afloat.Any(u => u.Id == id));
            FillFleet(c);
            FillCard(c);
            FillEdit(c);
            switch (tab)
            {
                case "shipyard": FillShipyard(c); break;
                case "government": FillGovernment(c); break;
                case "enemy": FillEnemy(c); break;
                case "battles": FillBattles(c); break;
            }
            foreach (var name in Bound)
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
                    case Delegate _: break;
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
            bool war = c.AtWar;
            double running = c.Player.Afloat.Sum(u => u.RunningCostPerYear);
            var chips = new List<Chip>
            {
                war
                    ? new Chip { Label = "DAY", Value = $"{c.WarMinute / Tuning.MinutesPerDay + 1}", Tip = "Day of the war. The game's time panel runs the clock." }
                    : new Chip { Label = $"YEAR {c.Month / 12 + 1}", Value = $"MONTH {c.Month % 12 + 1}", Tip = "Peace moves a month at a time." },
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
                        Tip = "Outside pressure for a ceasefire. At 100% both sides must stop.",
                    });
            }
            chips.Add(AimChip(c));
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
                    Command = new DelegateCommand(_ => OpenNewReports()),
                });
            var idle = c.Player.Afloat.Where(u => Campaign.Idle(u) && u.Crew != Crew.None).ToList();
            if (war && idle.Count > 0)
            {
                int squadrons = idle.GroupBy(u => (u.CarrierId, u.CarrierId > 0 ? 0 : u.Zone, u.Item.Key)).Count();
                alerts.Add(new Chip
                {
                    Label = "IDLE AIRCRAFT", Value = $"{squadrons}", Level = 1,
                    Tip = "Squadrons with no orders. They stay on the ground.\n" + string.Join("\n", idle.GroupBy(u => ShortClass(u.Item)).Select(g => $"{g.Key} x{g.Count()}")),
                    Command = new DelegateCommand(_ => MapSession.SelectUnits(idle.Select(u => u.Id), false)),
                });
            }
            var low = c.Player.Afloat.Where(u => u.Refuelling).ToList();
            if (war && low.Count > 0)
                alerts.Add(new Chip
                {
                    Label = "FUEL", Value = $"{low.Count}", Level = 1,
                    Tip = "Heading home for fuel or stores:\n" + string.Join("\n", low.Take(8).Select(ShortName)),
                    Command = new DelegateCommand(_ => MapSession.SelectUnits(low.Select(u => u.Id), false)),
                });
            var damaged = c.Player.Afloat.Where(u => !u.Item.IsAircraft && u.Damage > 0).ToList();
            if (damaged.Count > 0)
                alerts.Add(new Chip
                {
                    Label = "DAMAGED", Value = $"{damaged.Count}", Level = 1,
                    Tip = string.Join("\n", damaged.Take(8).Select(u => $"{ShortName(u)}  {u.Damage / u.HitPoints:P0}")),
                    Command = new DelegateCommand(_ => MapSession.SelectUnits(damaged.Select(u => u.Id), false)),
                });
            AlertChips = alerts;
        }

        /// <summary>The enemy's war aim. In war, its progress. In peace, as intelligence sees it: unknown without spending on it.</summary>
        static Chip AimChip(Campaign c)
        {
            string plan = c.WarPlan switch { Plan.Land => "LANDING", Plan.Blockade => "BLOCKADE", _ => "STRIKE" };
            if (c.AtWar || c.Phase == Phase.Over)
            {
                var (label, value, detail) = c.AimProgress;
                return new Chip { Label = label, Value = value, Tip = $"The enemy wants {c.AimDescription}.\n{detail}" };
            }
            if (c.Player.IntelLevel == 0)
                return new Chip { Label = "ENEMY AIM", Value = "UNKNOWN", Tip = "Spend on intelligence to learn what the enemy wants." };
            return new Chip { Label = "ENEMY AIM", Value = plan, Tip = $"Your intelligence says the enemy wants {c.AimDescription}." };
        }

        /// <summary>The after action reports not yet read, newest first, in a window.</summary>
        void OpenNewReports()
        {
            var c = Session.Commands.Campaign;
            NewReports = c.Battles.Skip(Math.Max(0, reportsSeen)).Reverse().Select(r => Report(c, r)).ToList();
            if (NewReports.Count == 0) NewReports = c.Battles.AsEnumerable().Reverse().Take(30).Select(r => Report(c, r)).ToList();
            reportsSeen = c.Battles.Count;
            ShowNewReports = NewReports.Count > 0 && !MapSession.GameWindow("AFTER ACTION REPORTS", NewReports, "ReportList");
            Changed(nameof(NewReports));
            Changed(nameof(ShowNewReports));
            Refresh();
        }

        static ReportCard Report(Campaign c, BattleReport r)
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
        }

        // ---------- The fleet list ----------

        /// <summary>The fleet list, in the game's Formation Manager tabs: groups with their ships, ships in no group, aircraft
        /// by base, shore sites, and patrol zones with what is assigned to them.</summary>
        void FillFleet(Campaign c)
        {
            var sel = MapSession.SelectedIds();
            var groups = c.Player.Groups.ToList();
            var loose = c.Player.Afloat.Where(Campaign.Groupable).Where(u => u.Group == 0 || !c.Player.GroupNames.ContainsKey(u.Group))
                .OrderBy(u => u.Zone).ThenByDescending(u => u.Item.Price).ToList();

            var surface = groups.Where(g => !g.units.All(u => u.Item.IsSubmarine)).Select(g => GroupRow(c, g.id, g.name, g.units, sel))
                .Concat(loose.Where(u => !u.Item.IsSubmarine).Select(u => UnitLine(c, u, sel))).ToList();
            var subs = groups.Where(g => g.units.All(u => u.Item.IsSubmarine)).Select(g => GroupRow(c, g.id, g.name, g.units, sel))
                .Concat(loose.Where(u => u.Item.IsSubmarine).Select(u => UnitLine(c, u, sel))).ToList();
            var planes = c.Player.Afloat.Where(u => u.Item.IsAircraft).ToList();
            var air = BaseRows(c, planes.Where(u => u.Item.Kind != "helicopter").ToList(), sel, "air");
            var helos = BaseRows(c, planes.Where(u => u.Item.Kind == "helicopter").ToList(), sel, "helo");
            var ground = c.Player.Afloat.Where(u => u.Item.IsShore).OrderBy(u => u.Zone).ThenBy(u => u.Id).Select(u => UnitLine(c, u, sel)).ToList();

            FleetSurface = surface;
            FleetSubs = subs;
            FleetAir = air;
            FleetHelos = helos;
            FleetGround = ground;
            FleetAll = surface.Concat(subs).Concat(air).Concat(helos).Concat(ground).ToList();
            FleetZones = c.Player.PatrolZones.Select(z => ZoneRow(c, z, sel)).ToList();
        }

        /// <summary>A row's open or closed state, kept across refreshes.</summary>
        void Keep(FleetRow row)
        {
            string key = row.Key;
            row.IsExpanded = open.Contains(key);
            row.Expand = on => { if (on) open.Add(key); else open.Remove(key); };
        }

        /// <summary>The game's summary of a formation: "2 x DD, 1 x FFG", by its type codes.</summary>
        static string TypeSummary(IEnumerable<Unit> units) =>
            string.Join(", ", units.GroupBy(u => string.IsNullOrEmpty(u.Item.Type) ? ShortClass(u.Item) : u.Item.Type).Select(g => $"{g.Count()} x {g.Key}"));

        /// <summary>The orders menu for a row, as the game opens a unit's menu on a right-click: the row is selected, then the
        /// card's orders for it are offered at the pointer.</summary>
        ICommand MenuFor(Action<bool> select, bool formation = false) => new DelegateCommand(_ =>
        {
            select?.Invoke(false);
            var top = new List<MapSession.MenuNode>();
            var groups = new Dictionary<string, MapSession.MenuNode>();
            // Info first, as in the game's unit menu; the rest in the card's order.
            foreach (var o in CardActions.Where(o => o.Enabled && o.Command != null && !(formation && o.Text == "INFO")).OrderBy(o => o.Text == "INFO" ? 0 : 1))
            {
                var option = o;
                var node = new MapSession.MenuNode
                {
                    Header = o.MenuText ?? MenuWords(o.Text),
                    Checked = o.Chosen,
                    Action = o.Sub == null ? () => option.Command.Execute(null) : null,
                    Sub = o.Sub?.Select(s => new MapSession.MenuNode { Header = s.text, Action = s.action }).ToList(),
                };
                if (o.MenuGroup == null) { top.Add(node); continue; }
                if (!groups.TryGetValue(o.MenuGroup, out var parent))
                {
                    parent = groups[o.MenuGroup] = new MapSession.MenuNode { Header = o.MenuGroup, Sub = new List<MapSession.MenuNode>() };
                    top.Add(parent);
                }
                parent.Sub.Add(node);
            }
            MapSession.MenuNodes(top);
        });

        /// <summary>A button's capitals in the game's menu case: "RETURN TO BASE" as "Return To Base".</summary>
        static string MenuWords(string text) =>
            System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLowerInvariant());

        FleetRow GroupRow(Campaign c, int id, string name, List<Unit> units, HashSet<int> sel)
        {
            var lead = c.Leader(id) ?? units[0];
            int joining = units.Count(u => u.Joining);
            Action<bool> select = add => MapSession.SelectUnits(units.Select(u => u.Id), add);
            var row = new FleetRow
            {
                Key = "g" + id, Name = name, Summary = TypeSummary(units),
                Tip = Orders(c, lead) + (joining > 0 ? $"\n{joining} joining" : ""),
                Selected = units.All(u => sel.Contains(u.Id)),
                Select = select,
                FindCommand = new DelegateCommand(_ => MapSession.CentreOn(units.Select(u => u.Id))),
                // The game's formation menu has no Info; a ship's row does.
                MenuCommand = MenuFor(select, formation: true),
                Drag = units.Select(u => u.Id).ToList(),
                DragGroup = id,
                DropGroup = id,
                Children = units.OrderByDescending(u => u == lead).ThenByDescending(u => u.Item.Price).Select(u =>
                {
                    var line = UnitLine(c, u, sel);
                    line.IsLeader = u == lead;
                    line.MemberOf = id;
                    line.DropGroup = id;
                    line.LoneShip = 0;
                    return line;
                }).ToList(),
            };
            Keep(row);
            return row;
        }

        /// <summary>Where a ship is and what it is doing, in a few words: "G6 > H7", "G6, Patrol Zone 1".</summary>
        static string Orders(Campaign c, Unit u)
        {
            string at = u.Zone == c.Theatre.Passage ? "Passage" : c.Theatre.Zones[u.Zone];
            var z = c.ZoneById(u.PatrolZone);
            if (z != null) return $"{at}, {z.Name}";
            if (u.Joining) return $"{at}, joining";
            if (u.Destination != u.Zone || u.Route.Count > 0)
                return $"{at} > {c.Theatre.Zones[u.Route.Count > 0 ? u.Route[^1].zone : u.Destination]}";
            return at;
        }

        /// <summary>A ship, submarine or shore site: its name, and its class under it, as the game shows a unit.</summary>
        FleetRow UnitLine(Campaign c, Unit u, HashSet<int> sel)
        {
            int id = u.Id;
            Action<bool> select = add => MapSession.SelectUnits(new[] { id }, add);
            bool ship = Campaign.Groupable(u);
            return new FleetRow
            {
                Key = "u" + id, Name = ShortName(u), Summary = ShortClass(u.Item), Tip = Orders(c, u),
                Selected = sel.Contains(id),
                Select = select,
                FindCommand = new DelegateCommand(_ => MapSession.CentreOn(new[] { id })),
                MenuCommand = MenuFor(select),
                Drag = ship ? new List<int> { id } : null,
                LoneShip = ship ? id : 0,
            };
        }

        /// <summary>Aircraft by base, carrier or airfield, each with its squadrons under it.</summary>
        List<FleetRow> BaseRows(Campaign c, List<Unit> planes, HashSet<int> sel, string tab)
        {
            var rows = new List<FleetRow>();
            foreach (var b in planes.GroupBy(BaseKey).OrderBy(g => g.Key))
            {
                var list = b.ToList();
                var carrier = list[0].CarrierId > 0 ? c.Player.Afloat.FirstOrDefault(u => u.Id == list[0].CarrierId) : null;
                int zone = carrier?.Zone ?? list[0].Zone;
                Action<bool> select = add => { if (carrier != null) MapSession.SelectUnits(list.Select(u => u.Id), add); else MapSession.SelectPort(zone); };
                var row = new FleetRow
                {
                    Key = tab + b.Key, Name = carrier != null ? ShortName(carrier) : BaseName(c, zone), Summary = TypeSummary(list),
                    Tip = c.Theatre.Zones[zone],
                    Selected = list.All(u => sel.Contains(u.Id)),
                    Select = select,
                    FindCommand = new DelegateCommand(_ => MapSession.Centre(zone)),
                    MenuCommand = MenuFor(select),
                    Drag = list.Select(u => u.Id).ToList(),
                    Children = list.GroupBy(u => u.Item.Key).Select(sq => SquadronLine(c, sq.ToList(), sel)).ToList(),
                };
                Keep(row);
                rows.Add(row);
            }
            return rows;
        }

        /// <summary>Where an aircraft is based: its carrier, or its airfield's area.</summary>
        static int BaseKey(Unit u) => u.CarrierId > 0 ? 100000 + u.CarrierId : u.Zone;

        static string BaseName(Campaign c, int zone) =>
            zone == c.Theatre.DefenderPort ? "Home airfield" : c.Player.Afloat.Any(s => s.Item.IsAirbase && s.Zone == zone) ? $"Airbase {c.Theatre.Zones[zone]}" : $"Airfield {c.Theatre.Zones[zone]}";

        /// <summary>A squadron: its class, how many and how many are ready, and its orders in a list at the right.</summary>
        FleetRow SquadronLine(Campaign c, List<Unit> planes, HashSet<int> sel)
        {
            var ids = planes.Select(u => u.Id).ToList();
            string idText = string.Join(",", ids);
            int ready = planes.Count(u => u.Flight == null && u.ReadyMinute <= c.WarMinute && u.AvailableToday);
            Action<bool> select = add => MapSession.SelectUnits(ids, add);
            var zones = MapSession.AssignableZones(c, planes);
            var modes = new List<string> { "Idle", "Air Staff" };
            modes.AddRange(zones.Select(z => z.Name));
            string now = SquadronMode(c, planes);
            if (!modes.Contains(now)) modes.Insert(0, now);
            string type = string.IsNullOrEmpty(planes[0].Item.Type) ? "aircraft" : planes[0].Item.Type;
            return new FleetRow
            {
                Key = "s" + idText, Name = ShortClass(planes[0].Item), Summary = $"{planes.Count} x {type}, {ready} ready",
                Tip = planes[0].Item.Name,
                Selected = ids.All(sel.Contains),
                Select = select,
                FindCommand = new DelegateCommand(_ => MapSession.CentreOn(ids)),
                MenuCommand = MenuFor(select),
                Drag = ids,
                Modes = modes,
                Mode = now,
                SetMode = m =>
                {
                    if (m == "Idle") Do($"idle {idText}");
                    else if (m == "Air Staff") Do($"airstaff {idText}");
                    else if (zones.FirstOrDefault(z => z.Name == m) is PatrolZone z) Do($"assign {idText} {z.Id}");
                },
            };
        }

        /// <summary>A squadron's orders for the card: Idle, a patrol zone, Air Staff, or Mixed.</summary>
        static Cell SquadronState(Campaign c, List<Unit> planes)
        {
            string s = SquadronMode(c, planes);
            if (s == "Mixed") return new Cell { Text = "Mixed", Tip = string.Join("\n", planes.GroupBy(u => u.PatrolZone > 0 ? c.ZoneById(u.PatrolZone)?.Name : u.AirStaff ? "Air Staff" : "Idle").Select(g => $"{g.Key}: {g.Count()}")) };
            return new Cell
            {
                Text = s, Level = s == "Idle" && c.AtWar ? 1 : 0,
                Tip = s == "Idle" ? "No orders. It stays on the ground." : s == "Air Staff" ? "The Air Staff chooses its missions." : $"Assigned to {s}.",
            };
        }

        /// <summary>A squadron's orders: Idle, Air Staff, a patrol zone's name, or Mixed.</summary>
        static string SquadronMode(Campaign c, List<Unit> planes)
        {
            var states = planes.Select(u => u.PatrolZone > 0 ? c.ZoneById(u.PatrolZone)?.Name ?? "Idle" : u.AirStaff ? "Air Staff" : "Idle").Distinct().ToList();
            return states.Count == 1 ? states[0] : "Mixed";
        }

        /// <summary>A patrol zone, with what is assigned to it under it, as the game lists a zone's attached units.</summary>
        FleetRow ZoneRow(Campaign c, PatrolZone z, HashSet<int> sel)
        {
            int id = z.Id;
            var units = c.Player.Afloat.Where(u => u.PatrolZone == id).ToList();
            var sectors = c.SectorsOf(z);
            Action<bool> select = _ => MapSession.SelectZone(id);
            var row = new FleetRow
            {
                Key = "z" + id, Name = z.Name, Summary = TypeName(z.Type),
                Tip = z.Parent > 0 && c.Player.GroupNames.ContainsKey(z.Parent) ? $"With {c.Player.GroupNames[z.Parent]}" : string.Join(" ", sectors.Select(s => c.Theatre.Zones[s])),
                Selected = MapSession.Sel.Kind == MapSession.SelKind.Zone && MapSession.Sel.ZoneId == id,
                Select = select,
                FindCommand = new DelegateCommand(_ => { if (sectors.Count > 0) MapSession.Centre(sectors[0]); }),
                MenuCommand = MenuFor(select),
                DropZone = id,
                Children = units.Where(u => !u.Item.IsAircraft).Select(u => UnitLine(c, u, sel))
                    .Concat(units.Where(u => u.Item.IsAircraft).GroupBy(u => u.Item.Key).Select(sq => SquadronLine(c, sq.ToList(), sel))).ToList(),
            };
            foreach (var child in row.Children) child.DropZone = id;
            Keep(row);
            return row;
        }

        /// <summary>A menu at the pointer: the type of patrol zone to make.</summary>
        void ZoneTypeMenu()
        {
            MapSession.Menu(new[] { ZoneType.CombatAirPatrol, ZoneType.MaritimePatrol, ZoneType.AntiSurface, ZoneType.Minefield }
                .Select(t => ((string)TypeName(t), (Action)(() => MapSession.BeginEdit(0, t, new List<int>())))));
        }

        /// <summary>A drop in the fleet list, by the game's Formation Manager rules: a ship onto a group, or onto a ship in
        /// one, joins that group; a ship onto a ship in no group forms a new group that the target leads; a group onto a
        /// group merges after a question, as the game asks. Ships or aircraft onto a patrol zone are assigned to it.</summary>
        internal void Drop(FleetRow from, FleetRow onto)
        {
            if (from?.Drag == null || onto == null || from == onto) return;
            var c = Session.Commands.Campaign;
            var units = c.Player.Afloat.Where(u => from.Drag.Contains(u.Id)).ToList();
            if (units.Count == 0) return;
            if (onto.DropZone > 0) { Do($"assign {Ids(units)} {onto.DropZone}"); return; }
            var ships = units.Where(Campaign.Groupable).ToList();
            if (ships.Count == 0) return;
            string sids = Ids(ships);
            if (onto.DropGroup > 0 && from.DragGroup > 0 && from.DragGroup != onto.DropGroup
                && c.Player.GroupNames.TryGetValue(from.DragGroup, out var a) && c.Player.GroupNames.TryGetValue(onto.DropGroup, out var b))
            {
                int fromGroup = from.DragGroup, intoGroup = onto.DropGroup;
                string question = MapSession.GameText("Formation", "MergeFormation", "Merge ${formationOneName} into ${formationTwoName}?")
                    .Replace("${formationOneName}", a).Replace("${formationTwoName}", b);
                Ask(question, "MERGE", () => Do($"merge {fromGroup} {intoGroup}"));
            }
            else if (onto.DropGroup > 0 && onto.DropGroup != from.MemberOf && from.DragGroup == 0) Do($"join {onto.DropGroup} {sids}");
            else if (onto.LoneShip > 0 && from.DragGroup > 0) Do($"join {from.DragGroup} {onto.LoneShip}");
            else if (onto.LoneShip > 0 && !ships.Any(u => u.Id == onto.LoneShip)) Do($"form {onto.LoneShip},{sids}");
        }

        /// <summary>A ship in a group dropped on nothing leaves the group, as in the game.</summary>
        internal void DropOut(FleetRow from)
        {
            if (from?.MemberOf > 0 && from.Drag != null) Do($"detach {string.Join(",", from.Drag)}");
        }

        /// <summary>Asks before an order, in a small window, as the game asks before a merge.</summary>
        internal void Ask(string text, string yes, Action action)
        {
            if (MapSession.GameAsk(CampaignView.Instance, text, action)) return;
            AskText = text;
            AskYesText = yes;
            askAction = action;
            Changed(nameof(AskText));
            Changed(nameof(AskYesText));
            Changed(nameof(Asking));
        }

        // ---------- The card ----------

        /// <summary>The units an order goes to: those picked in the card, or everything selected.</summary>
        static List<Unit> Targets(Campaign c)
        {
            var all = MapSession.SelectedUnits(c);
            var picked = all.Where(u => Picked.Contains(u.Id)).ToList();
            return picked.Count > 0 ? picked : all;
        }

        /// <summary>The card for whatever is selected: a group, ships, squadrons, a flight, a port or a patrol zone.</summary>
        void FillCard(Campaign c)
        {
            var sel = MapSession.Sel;
            HasCard = sel.Kind != MapSession.SelKind.None;
            CardChips = new List<Chip>();
            CardActions = new List<Option>();
            CardUnits = new List<UnitRow>();
            CardTitleTip = null;
            CanRename = false;
            if (!HasCard) { Renaming = false; return; }
            switch (sel.Kind)
            {
                case MapSession.SelKind.Zone: ZoneCard(c, c.ZoneById(sel.ZoneId)); return;
                case MapSession.SelKind.Flight: FlightCard(c, c.Flights.FirstOrDefault(f => f.Id == sel.Flight)); return;
            }
            var units = MapSession.SelectedUnits(c).OrderBy(u => u.Item.IsAircraft).ThenByDescending(u => u.Item.Price).ThenBy(u => u.Id).ToList();
            if (units.Count == 0 && sel.Kind != MapSession.SelKind.Port) { HasCard = false; return; }
            int group = MapSession.WholeGroup(c, units);
            if (sel.Kind == MapSession.SelKind.Port)
            {
                CardTitle = (sel.Port == c.Theatre.DefenderPort ? "HOME PORT  " : "") + c.Theatre.Zones[sel.Port];
                CardTitleTip = PortTip(c, sel.Port);
                CardChips = PortChips(c, sel.Port, units);
            }
            else
            {
                CardTitle = group > 0 ? c.Player.GroupNames[group]
                    : units.Count == 1 ? units[0].Name
                    : units.All(u => u.Item.IsAircraft) ? $"{units.Count} aircraft" : $"{units.Count} selected";
                CardTitleTip = group > 0 ? "Click to rename." : units.Count == 1 ? ShortName(units[0]) : null;
                CanRename = group > 0;
                CardChips = ForceChips(c, units);
            }
            CardUnits = Rows(c, units);
            CardActions = Actions(c, Targets(c), group);
            var based = sel.Kind == MapSession.SelKind.Port ? units.Where(u => u.Item.IsAircraft).ToList()
                : units.Count == 1 && units[0].Item.IsCarrier ? c.Player.Afloat.Where(u => u.CarrierId == units[0].Id).ToList() : new List<Unit>();
            if (based.Count > 0)
            {
                string baseName = sel.Kind == MapSession.SelKind.Port ? BaseName(c, sel.Port) : ShortName(units[0]);
                CardActions.Insert(0, new Option { Text = "AIRBASE", Tip = "The base's aircraft, in the game's airbase window.", Command = new DelegateCommand(_ => MapSession.OpenAirbase(c, baseName, based)) });
            }
        }

        /// <summary>The card's rows: each ship, then each squadron of aircraft.</summary>
        List<UnitRow> Rows(Campaign c, List<Unit> units)
        {
            var rows = new List<UnitRow>();
            foreach (var u in units.Where(u => !u.Item.IsAircraft)) rows.Add(Row(c, u));
            foreach (var sq in units.Where(u => u.Item.IsAircraft).GroupBy(u => (BaseKey(u), u.Item.Key)))
                rows.Add(SquadronRow(c, sq.ToList()));
            return rows;
        }

        void ZoneCard(Campaign c, PatrolZone z)
        {
            if (z == null) { HasCard = false; return; }
            CardTitle = z.Name;
            CardTitleTip = $"{TypeName(z.Type)}\nClick to rename.";
            CanRename = true;
            var units = c.Player.Afloat.Where(u => u.PatrolZone == z.Id).ToList();
            var planes = units.Where(u => u.Item.IsAircraft).ToList();
            var sectors = c.SectorsOf(z);
            CardChips.Add(new Chip { Label = "TYPE", Value = TypeShort(z.Type), Tip = TypeName(z.Type) });
            CardChips.Add(new Chip
            {
                Label = z.Parent > 0 ? "FOLLOWS" : "SECTORS",
                Value = z.Parent > 0 && c.Player.GroupNames.ContainsKey(z.Parent) ? c.Player.GroupNames[z.Parent] : $"{sectors.Count}",
                Tip = string.Join(", ", sectors.Select(s => c.Theatre.Zones[s])),
            });
            if (z.Type != ZoneType.Minefield)
            {
                CardChips.Add(new Chip { Label = "ON STATION", Value = $"{planes.Count(u => u.Flight != null && u.Flight.OnStation)}", Tip = "Aircraft on station" });
                CardChips.Add(new Chip { Label = "RESERVE", Value = $"{planes.Count(u => u.Flight == null)}", Tip = "Reserve aircraft, on the ground" });
                CardChips.Add(new Chip { Label = "SHIPS", Value = $"{units.Count(Campaign.Groupable)}" });
            }
            else
            {
                CardChips.Add(new Chip { Label = "MINES LAID", Value = $"{sectors.Sum(s => c.Mines.TryGetValue(s, out var m) ? m : 0)}" });
                CardChips.Add(new Chip { Label = "IN STORE", Value = $"{c.Player.MinesInStock}" });
                CardChips.Add(new Chip { Label = "MINELAYERS", Value = $"{units.Count}" });
            }
            var seen = c.ContactsOf(c.Player).Where(k => sectors.Contains(k.Zone)).ToList();
            if (c.AtWar && z.Type != ZoneType.Minefield)
                CardChips.Add(new Chip
                {
                    Label = "LAST CONTACT", Value = seen.Count == 0 ? "-" : $"{(c.WarMinute - seen.Max(k => k.Minute)) / 60} h",
                    Tip = z.Type == ZoneType.AntiSurface && seen.Count == 0 ? "Waiting for a target." : null,
                });
            CardUnits = Rows(c, units);
            int id = z.Id;
            CardActions = new List<Option>
            {
                new Option { Text = "EDIT", Tip = "Add or remove sectors on the map.", Enabled = z.Parent == 0, Command = new DelegateCommand(_ => MapSession.BeginEdit(id, z.Type, new List<int>(z.Sectors))) },
                new Option { Text = "RENAME", Command = new DelegateCommand(_ => BeginRename()) },
            };
            if (z.Type == ZoneType.CombatAirPatrol)
                CardActions.Add(new Option
                {
                    Text = "FOLLOW", Tip = "Make the zone move with a task force.",
                    Command = new DelegateCommand(_ => MapSession.Menu(
                        new[] { ("Fixed sectors", (Action)(() => Do($"zone parent {id} 0"))) }
                        .Concat(c.Player.Groups.Select(g => (g.name, (Action)(() => Do($"zone parent {id} {g.id}"))))))),
                });
            CardActions.Add(new Option { Text = "DELETE", Tip = "Its aircraft become idle and its ships hold where they are.", Command = new DelegateCommand(_ => { Do($"zone delete {id}"); MapSession.ClearSelection(); }) });
        }

        void FlightCard(Campaign c, Flight f)
        {
            if (f == null) { HasCard = false; return; }
            CardTitle = $"Flight {f.Id}" + (f.AirStaff ? "  AIR STAFF" : "");
            CardChips.Add(new Chip { Label = "MISSION", Value = f.Mission.ToString().ToUpperInvariant() });
            CardChips.Add(new Chip { Label = f.Mission == Mission.Strike ? "TARGET" : "OVER", Value = c.Theatre.Zones[f.Target] });
            CardChips.Add(new Chip { Label = "STATE", Value = f.Homeward ? "HOME" : f.OnStation ? "ON STATION" : "OUTBOUND" });
            CardChips.Add(new Chip { Label = "FUEL", Value = $"{f.FuelLeft:P0}", Level = f.FuelLeft < 0.3 ? 1 : 0 });
            if (f.OnStation) CardChips.Add(new Chip { Label = "LEAVES IN", Value = Hours(Math.Max(0, f.StationUntil - c.WarMinute) / 60.0) });
            CardUnits = Rows(c, f.Planes.Where(u => !u.Sunk).ToList());
            int id = f.Id;
            CardActions = new List<Option>
            {
                new Option { Text = "RETURN TO BASE", Enabled = !f.Homeward, Command = new DelegateCommand(_ => Do($"recall {id}")) },
            };
        }

        /// <summary>Every order that applies to these units, as buttons.</summary>
        /// <summary>An order that is chosen from a list, as the game's "Join Formation" is.</summary>
        static Option Choose(string text, string tip, IEnumerable<(string, Action)> items)
        {
            var sub = items.ToList();
            return new Option
            {
                Text = text, Tip = tip, Enabled = sub.Count > 0, Sub = sub,
                Command = new DelegateCommand(_ => MapSession.Menu(sub)),
            };
        }

        List<Option> Actions(Campaign c, List<Unit> units, int group)
        {
            var list = new List<Option>();
            if (units.Count == 0) return list;
            var ships = units.Where(Campaign.Groupable).ToList();
            var planes = units.Where(u => u.Item.IsAircraft).ToList();
            bool picked = units.Any(u => Picked.Contains(u.Id));
            string sids = Ids(ships), pids = Ids(planes);

            if (ships.Count > 0)
            {
                bool mixed = ships.Any(u => u.Item.IsSubmarine) && ships.Any(u => !u.Item.IsSubmarine);
                string word = Campaign.GroupWord(ships).ToUpperInvariant();
                string formation = MenuWords(word);
                if (group == 0 || picked)
                    list.Add(new Option
                    {
                        Text = $"NEW {word}", Enabled = !mixed, MenuGroup = formation, MenuText = $"Create {formation}",
                        Tip = mixed ? "Submarines and surface ships cannot share a group." : "The first ship leads. Ships elsewhere sail to join it.",
                        Command = new DelegateCommand(_ => NewGroup(ships)),
                    });
                var joinable = c.Player.Groups.Where(g => g.id != group && g.units.All(u => u.Item.IsSubmarine) == ships.All(u => u.Item.IsSubmarine) && !mixed).ToList();
                if (group > 0 && !picked)
                {
                    list.Add(new Option { Text = "RENAME", MenuGroup = formation, MenuText = $"Rename {formation}", Command = new DelegateCommand(_ => BeginRename()) });
                    var merge = Choose("MERGE", "Move every ship into another group, which keeps its name.",
                        joinable.Select(g => (g.name, (Action)(() => Do($"merge {group} {g.id}")))));
                    merge.MenuGroup = formation;
                    list.Add(merge);
                    list.Add(new Option { Text = "DISBAND", MenuGroup = formation, MenuText = $"Disband {formation}", Tip = "Its ships hold where they are, unassigned.", Command = new DelegateCommand(_ => Do($"disband {group}")) });
                }
                else
                {
                    var join = Choose("JOIN", "Ships elsewhere sail to join it.",
                        joinable.Select(g => (g.name, (Action)(() => Do($"join {g.id} {sids}")))));
                    join.MenuGroup = formation;
                    join.MenuText = $"Join {formation}";
                    list.Add(join);
                }
                if (ships.Any(u => u.Group > 0) && (group == 0 || picked))
                    list.Add(new Option { Text = "DETACH", MenuGroup = formation, MenuText = $"Leave {formation}", Tip = "Into a group of their own, holding where they are.", Command = new DelegateCommand(_ => Do($"detach {sids}")) });
                string navigate = MapSession.GameText("ContextMenu", "Navigate", "Navigate");
                list.Add(new Option { Text = "HOLD", MenuGroup = navigate, MenuText = "Hold", Tip = "Stop where they are. Also cancels a move or a patrol.", Command = new DelegateCommand(_ => Do($"hold {sids}")) });
                list.Add(new Option { Text = "RETURN TO BASE", MenuGroup = navigate, MenuText = MapSession.GameText("ContextMenu", "Orders_ReturnToBase", "Return To Base"), Tip = "To the nearest port that can mend them: home for heavy damage.", Command = new DelegateCommand(_ => Do($"home {sids}")) });
                var zones = MapSession.AssignableZones(c, ships);
                list.Add(Choose("ASSIGN", zones.Count == 0 ? "No patrol zone suits them. Make one in the fleet list." : "The ships patrol its sectors in turn.",
                    zones.Select(z => (z.Name, (Action)(() => Do($"assign {sids} {z.Id}"))))));
            }
            if (planes.Count > 0)
            {
                list.Add(new Option { Text = "AIR STAFF", Tip = "The Air Staff chooses their missions.", Chosen = planes.All(u => u.AirStaff && u.PatrolZone == 0), Command = new DelegateCommand(_ => Do($"airstaff {pids}")) });
                list.Add(new Option { Text = "IDLE", Tip = "No orders. They stay on the ground.", Chosen = planes.All(Campaign.Idle), Command = new DelegateCommand(_ => Do($"idle {pids}")) });
                var zones = MapSession.AssignableZones(c, planes);
                list.Add(Choose("ASSIGN", zones.Count == 0 ? "No patrol zones. Make one in the fleet list." : "The aircraft fly its missions.",
                    zones.Select(z => (z.Name, (Action)(() => Do($"assign {pids} {z.Id}"))))));
                var targets = c.ContactsOf(c.Player).GroupBy(k => k.Zone).ToList();
                list.Add(new Option
                {
                    Text = "STRIKE", Enabled = c.Phase == Phase.War && targets.Count > 0,
                    Tip = c.Phase != Phase.War ? "Strikes fly only in war." : targets.Count == 0 ? "No contacts. Or right-click a contact on the map." : "Strike a contact now, with the ready aircraft.",
                    Sub = targets.Select(g => ($"{MapSession.StrikeLabel(c, planes, g.Key)}   {g.Count()} seen", (Action)(() => Do($"strike {pids} {g.Key + 1}")))).ToList(),
                    Command = new DelegateCommand(_ => MapSession.Menu(targets.Select(g => ($"{MapSession.StrikeLabel(c, planes, g.Key)}   {g.Count()} seen", (Action)(() => Do($"strike {pids} {g.Key + 1}")))))),
                });
            }
            // Crew, for everything selected at once.
            var crewed = units.Where(u => u.Crew != Crew.None && !u.Item.IsShore).ToList();
            if (crewed.Count > 0)
                foreach (var (level, word, text) in new[] { (Crew.Full, "full", "100%"), (Crew.Reduced, "reduced", "50%"), (Crew.Reserve, "reserve", "15%") })
                    list.Add(new Option
                    {
                        Text = $"CREW {text}", MenuGroup = "Crew", MenuText = text, Chosen = crewed.All(u => u.Crew == level), Tip = CrewTip(crewed, level),
                        Command = new DelegateCommand(_ => DoAll(crewed.Where(u => u.Crew != level).Select(u => $"crew {u.Id} {word}"))),
                    });
            var refits = ships.Where(u => c.Phase == Phase.Peace && !u.InRefit).ToList();
            if (refits.Count > 0)
            {
                bool delayed = refits.All(u => u.RefitDeferred);
                list.Add(new Option
                {
                    Text = delayed ? "ALLOW REFIT" : "DELAY REFIT", Chosen = false,
                    Tip = delayed ? "Refit when due." : $"Keep them in service past their refit date. Readiness falls {Tuning.OverdueReadinessLossPerYear:P0} a year while overdue.",
                    Command = new DelegateCommand(_ => DoAll(refits.Select(u => delayed ? $"defer {u.Id} off" : $"defer {u.Id}"))),
                });
            }
            if (units.Select(u => u.Item.Key).Distinct().Count() == 1)
                list.Add(new Option
                {
                    Text = "INFO", MenuText = MapSession.GameText("ContextMenu", "Information", "Info"),
                    Tip = "The game's reference for the class. Double-click a row for its campaign details.",
                    Command = new DelegateCommand(_ => { if (!MapSession.OpenReference(units[0].Item)) Details(c, units[0]); }),
                });
            return list;
        }

        /// <summary>The change a crew level makes to running cost and readiness, for the whole selection.</summary>
        static string CrewTip(List<Unit> units, Crew level)
        {
            double share(Crew crew) => crew switch { Crew.Full => 1.0, Crew.Reduced => Tuning.ReducedCrewShare, _ => Tuning.ReserveCrewShare };
            double ready(Crew crew) => crew switch { Crew.Full => Tuning.FullReadiness, Crew.Reduced => Tuning.ReducedReadiness, _ => Tuning.ReserveReadiness };
            double now = units.Sum(u => u.RunningCostPerYear);
            double after = units.Sum(u => u.Item.RunningCost * u.AgeCostFactor * share(level));
            double readyNow = units.Average(u => u.TargetReadiness), readyAfter = units.Average(u => ready(level));
            return $"Running cost {Campaign.Money(now)} a year, then {Campaign.Money(after)}.\nReadiness {readyNow:P0}, then up to {readyAfter:P0}."
                   + (level == Crew.Full ? "\nNeeds free people for the extra crew." : "");
        }

        void NewGroup(List<Unit> ships)
        {
            var c = Session.Commands.Campaign;
            int id = c.Player.NextGroup;
            Do($"form {Ids(ships)}");
            if (!c.Player.GroupNames.ContainsKey(id)) return;
            Picked.Clear();
            MapSession.SelectUnits(c.Player.Afloat.Where(u => u.Group == id).Select(u => u.Id), false);
            renaming = id;
            RenameText = c.Player.GroupNames[id];
            Renaming = true;
            Refresh();
        }

        void BeginRename()
        {
            var c = Session.Commands.Campaign;
            var sel = MapSession.Sel;
            if (sel.Kind == MapSession.SelKind.Zone)
            {
                var z = c.ZoneById(sel.ZoneId);
                if (z == null) return;
                renaming = -z.Id;
                RenameText = z.Name;
            }
            else
            {
                int group = MapSession.WholeGroup(c, MapSession.SelectedUnits(c));
                if (group <= 0) return;
                renaming = group;
                RenameText = c.Player.GroupNames[group];
            }
            Renaming = true;
            Refresh();
        }

        internal void FinishRename()
        {
            if (!Renaming) return;
            var name = Clean(RenameText);
            Renaming = false;
            if (name.Length > 0 && renaming > 0) Do($"rename {renaming} {name}");
            else if (name.Length > 0 && renaming < 0) Do($"zone rename {-renaming} {name}");
            else Refresh();
        }

        internal void CancelRenaming()
        {
            if (!Renaming) return;
            Renaming = false;
            Refresh();
        }

        internal bool IsRenaming => Renaming;

        static string PortTip(Campaign c, int zone)
        {
            bool home = zone == c.Theatre.DefenderPort;
            return home ? "Ships refuel, rearm, and mend light and heavy damage here." : "Ships refuel, rearm and mend light damage here.";
        }

        static List<Chip> PortChips(Campaign c, int zone, List<Unit> units)
        {
            var ships = units.Where(Campaign.Groupable).ToList();
            var planes = units.Where(u => u.Item.IsAircraft).ToList();
            bool home = zone == c.Theatre.DefenderPort;
            return new List<Chip>
            {
                new Chip { Label = "SHIPS", Value = $"{ships.Count}" },
                new Chip { Label = "AIRCRAFT", Value = $"{planes.Count}" },
                new Chip { Label = "REPAIRING", Value = $"{ships.Count(u => u.Damage > 0)}", Tip = home ? $"Docks: {c.Scenario.PlayerDocks}. Heavy damage is mended only here." : "Light damage only." },
                new Chip { Label = "REFIT", Value = $"{ships.Count(u => u.InRefit)}" },
                new Chip { Label = "NO CREW", Value = $"{units.Count(u => u.Crew == Crew.None)}", Level = units.Any(u => u.Crew == Crew.None) ? 1 : 0 },
            };
        }

        /// <summary>The route preview under the pointer, shown in the card.</summary>
        internal void SetPreview(string text)
        {
            if ((text ?? "") == CardPreview) return;
            CardPreview = text ?? "";
            Changed(nameof(CardPreview));
            Changed(nameof(HasPreview));
        }

        /// <summary>Something new is selected: the card shows it, with none of its rows picked.</summary>
        internal void SelectionChanged()
        {
            Picked.Clear();
            Renaming = false;
            SetPreview("");
            Refresh();
        }

        /// <summary>The selected units' place, orders, arrival and fuel range, as chips.</summary>
        static List<Chip> ForceChips(Campaign c, List<Unit> units)
        {
            var chips = new List<Chip>();
            if (units.Count == 0) return chips;
            var ships = units.Where(u => !u.Item.IsAircraft).ToList();
            var lead = (ships.Count > 0 ? ships : units).OrderByDescending(u => u.Item.Price).First();
            var places = units.Select(u => u.Zone).Distinct().ToList();
            chips.Add(new Chip { Label = "AT", Value = places.Count == 1 ? (lead.Zone == c.Theatre.Passage ? "PASSAGE" : c.Theatre.Zones[lead.Zone]) : $"{places.Count} SECTORS" });
            var moving = ships.Where(u => u.Destination != u.Zone || u.Route.Count > 0).ToList();
            var patrol = ships.Select(u => c.ZoneById(u.PatrolZone)).Where(z => z != null).Distinct().ToList();
            if (patrol.Count > 0) chips.Add(new Chip { Label = "PATROL", Value = string.Join(", ", patrol.Select(z => z.Name)) });
            if (moving.Count > 0)
            {
                var slowest = moving.OrderByDescending(u => MapSession.HoursTo(c, u)).First();
                double hours = MapSession.HoursTo(c, slowest);
                chips.Add(new Chip { Label = "TO", Value = string.Join(", ", moving.Select(u => c.Theatre.Zones[u.Route.Count > 0 ? u.Route[^1].zone : u.Destination]).Distinct()) });
                chips.Add(new Chip { Label = "ETA", Value = Arrival(c, hours), Tip = $"{ShortName(slowest)} arrives last, at {Campaign.CruiseKnots(slowest):0} kn." });
            }
            int joining = ships.Count(u => u.Joining);
            if (joining > 0) chips.Add(new Chip { Label = "JOINING", Value = $"{joining}", Tip = string.Join("\n", ships.Where(u => u.Joining).Select(u => $"{ShortName(u)}  ETA {Arrival(c, MapSession.HoursTo(c, u))}")) });
            var ranges = ships.Select(Campaign.RangeNm).Where(r => !double.IsNaN(r)).ToList();
            if (ranges.Count > 0 && c.AtWar)
            {
                var shortest = ships.Where(u => !double.IsNaN(Campaign.RangeNm(u))).OrderBy(Campaign.RangeNm).First();
                double reserve = c.ReserveFuel(c.Player, shortest);
                double perHour = Fuel.ShareAnHour(shortest.Item, Campaign.CruiseKnots(shortest));
                double turn = perHour > 0 ? (shortest.Fuel - reserve) / perHour : double.NaN;
                chips.Add(new Chip
                {
                    Label = "TURNS HOME", Value = shortest.Refuelling ? "NOW" : double.IsNaN(turn) ? "-" : Hours(Math.Max(0, turn)),
                    Level = shortest.Refuelling ? 2 : turn < Tuning.FuelWarningHours ? 1 : 0,
                    Tip = $"{ShortName(shortest)} has the least fuel. At cruising speed it must turn for home in this time. The ring on the map shows its range.",
                });
            }
            if (ships.Any(u => u.Item.IsSupply && u.Item.TransfersMunitions))
                chips.Add(new Chip { Label = "REARMS", Value = "AT SEA", Tip = "A supply ship that carries munitions: ships in its sector refuel, and those with reloadable launchers rearm." });
            chips.Add(new Chip { Label = "UNITS", Value = $"{units.Count}", Tip = Commands.Count(units) });
            return chips;
        }

        /// <summary>Readiness as the game's three ranks: Green below 40%, Trained below 80%, Seasoned above.</summary>
        static int RankOf(double readiness) => readiness < 0.4 ? 1 : readiness < 0.8 ? 2 : 3;

        UnitRow Row(Campaign c, Unit u)
        {
            double fuel = Campaign.FuelShare(u);
            var row = new UnitRow
            {
                Id = u.Id,
                Ids = new List<int> { u.Id },
                Flag = Flag(u.Item.Supplier),
                Name = ShortName(u),
                NameTip = $"{u.Name}\nAge {u.AgeYears:0} years\nRunning cost {Campaign.Money(u.RunningCostPerYear)} a year\nDouble-click for details.",
                Fuel = c.AtWar && !double.IsNaN(fuel)
                    ? new Cell { Text = $"{fuel:P0}", Tip = string.Join("\n", Campaign.FuelLasts(u)), Level = u.Refuelling ? 2 : fuel < 0.3 ? 1 : 0 }
                    : new Cell(),
                Damage = DamageCell(u),
                Rank = u.Crew == Crew.None ? 0 : RankOf(u.Readiness),
                CrewTip = $"{(u.Readiness < 0.4 ? "Green" : u.Readiness < 0.8 ? "Trained" : "Seasoned")}, readiness {u.Readiness:P0}\nCrew {CrewShare(u.Crew)}",
                Status = StatusOf(c, u),
            };
            var cells = Areas.Select(a => Load(new List<Unit> { u }, a.cls, a.full, u.Item.ReloadAtSea)).ToList();
            (row.AntiShip, row.AntiAir, row.AntiSub) = (cells[0], cells[1], cells[2]);
            return row;
        }

        UnitRow SquadronRow(Campaign c, List<Unit> planes)
        {
            var first = planes[0];
            int ready = planes.Count(u => u.Flight == null && u.ReadyMinute <= c.WarMinute && u.AvailableToday);
            var row = new UnitRow
            {
                Id = first.Id,
                Ids = planes.Select(u => u.Id).ToList(),
                Flag = Flag(first.Item.Supplier),
                Name = $"{ShortClass(first.Item)} x{planes.Count}",
                NameTip = $"{first.Item.Name}: a squadron of {planes.Count}\n{ready} ready, {planes.Count(u => u.Flight != null)} in the air\nDouble-click for details.",
                Fuel = new Cell(),
                Damage = new Cell(),
                Rank = (int)Math.Round(planes.Average(u => u.Crew == Crew.None ? 0 : RankOf(u.Readiness))),
                CrewTip = $"Average readiness {planes.Average(u => u.Readiness):P0}",
                Status = SquadronState(c, planes),
            };
            var cells = Areas.Select(a => Load(planes, a.cls, a.full, false)).ToList();
            (row.AntiShip, row.AntiAir, row.AntiSub) = (cells[0], cells[1], cells[2]);
            return row;
        }

        static string CrewShare(Crew crew) => crew switch { Crew.Full => "100%", Crew.Reduced => "50%", Crew.Reserve => "15%", _ => "none" };

        static Cell DamageCell(Unit u) => u.Damage > 0
            ? new Cell
            {
                Text = $"{u.Damage / u.HitPoints:P0}", Level = u.Damage > u.HitPoints * Tuning.LightDamageShare ? 2 : 1,
                Tip = u.Damage > u.HitPoints * Tuning.LightDamageShare ? "Heavy damage. Only a home dock can mend it." : "Light damage. Mended in any friendly port.",
            }
            : new Cell();

        static Cell Load(List<Unit> units, WeaponClass cls, string full, bool atSea)
        {
            int load = units.Sum(u => u.Item.LoadOf(cls));
            if (load == 0) return new Cell();
            int left = units.Sum(u => u.RoundsOf(cls));
            return new Cell
            {
                Text = $"{left}/{load}",
                Level = left == 0 ? 2 : left * 2 < load ? 1 : 0,
                Tip = $"{full}: {left} of {load}\n" + (units[0].Item.IsAircraft ? "Rearmed at its base." : atSea ? "Rearmed in port, or at sea from a supply ship that carries munitions." : "Rearmed only in port."),
            };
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
                if (c.AtWar && c.WarMinute < u.ReadyMinute) return new Cell { Text = $"Rearm {Hours((u.ReadyMinute - c.WarMinute) / 60.0)}", Tip = "Rearming and being made ready." };
                var z = c.ZoneById(u.PatrolZone);
                if (z != null) return new Cell { Text = z.Name, Tip = $"Assigned to {z.Name}." };
                if (u.AirStaff) return new Cell { Text = "Air Staff", Tip = "The Air Staff chooses its missions." };
                return new Cell { Text = "Idle", Level = c.AtWar ? 1 : 0, Tip = "No orders. It stays on the ground." };
            }
            if (u.Refuelling) return new Cell { Text = "To port", Level = 2, Tip = "Heading home for fuel or stores." };
            if (u.Item.StoresDays > 0 && c.AtWar && u.Item.StoresDays - u.DaysAtSea <= 2)
                return new Cell { Text = $"Stores {Math.Max(0, u.Item.StoresDays - u.DaysAtSea):0} d", Level = 1, Tip = "Days of food and stores left. It heads home with a day left." };
            if (u.Joining) return new Cell { Text = "Joining", Tip = $"Sailing to join {(c.Player.GroupNames.TryGetValue(u.Group, out var gn) ? gn : "its group")}." };
            if (u.MinesAboard > 0) return new Cell { Text = $"Mines {u.MinesAboard}", Tip = "Carrying mines to its minefield." };
            if (u.OverdueYears > 0) return new Cell { Text = $"Refit due {u.OverdueYears * 12:0} mo", Level = 1, Tip = "The refit is overdue. Readiness falls until it is done." };
            if (u.Crew == Crew.Reduced) return new Cell { Text = "Crew 50%", Level = 1, Tip = "Cheaper to run, less ready." };
            if (u.Crew == Crew.Reserve) return new Cell { Text = "Crew 15%", Level = 1, Tip = "Laid up: cheap to run, slow to make ready." };
            var pz = c.ZoneById(u.PatrolZone);
            if (pz != null) return new Cell { Text = pz.Name, Tip = $"Patrolling {pz.Name}." };
            if ((u.Destination != u.Zone || u.Route.Count > 0) && !u.Item.IsShore)
                return new Cell { Text = $"To {c.Theatre.Zones[u.Route.Count > 0 ? u.Route[^1].zone : u.Destination]}", Tip = $"Ordered to {c.Theatre.InText(u.Destination)}" + (u.Route.Count > 0 ? $", then {u.Route.Count} more stops." : ".") };
            if (c.FriendlyPort(c.Player, u.Zone) && !u.Item.IsShore) return new Cell { Text = "In port" };
            return new Cell { Text = "Holding" };
        }

        // ---------- Details ----------

        /// <summary>A unit's details, in a window: its class, crew, weapons, sensors, speed, fuel and refits.</summary>
        internal void Details(Campaign c, Unit u)
        {
            var i = u.Item;
            DetailsTitle = $"{u.Name}  [{Flag(i.Supplier)}]";
            detailsItem = i;
            var rows = new List<TableRow>
            {
                new TableRow { Label = "CLASS", A = i.Name },
                new TableRow { Label = "FROM", A = i.Supplier },
                new TableRow { Label = "AGE", A = $"{u.AgeYears:0} years", B = $"life {u.LifeYears:0}" },
                new TableRow { Label = "CREW", A = CrewShare(u.Crew), B = $"{i.Crew:N0} people", C = $"readiness {u.Readiness:P0}" },
                new TableRow { Label = "RUNNING", A = $"{Campaign.Money(u.RunningCostPerYear)}/yr", B = $"worth {Campaign.Money(u.BookValue)}" },
            };
            if (i.CruiseKnots > 0 || i.TopKnots > 0) rows.Add(new TableRow { Label = "SPEED", A = $"{i.CruiseKnots:0} kn cruise", B = i.TopKnots > 0 ? $"{i.TopKnots:0} kn top" : "" });
            if (i.IsAircraft) rows.Add(new TableRow { Label = "RADIUS", A = $"{i.RadiusKm:N0} km" });
            foreach (var a in Areas)
                if (i.LoadOf(a.cls) > 0)
                    rows.Add(new TableRow { Label = a.name, LabelTip = a.full, A = $"{u.RoundsOf(a.cls)}/{i.LoadOf(a.cls)}", B = i.RangeOf(a.cls) > 0 ? $"{i.RangeOf(a.cls):N0} km" : "" });
            if (i.SurfaceRadarKm > 0) rows.Add(new TableRow { Label = "SURFACE RADAR", A = $"{i.SurfaceRadarKm:N0} km" });
            if (i.AirRadarKm > 0) rows.Add(new TableRow { Label = "AIR RADAR", A = $"{i.AirRadarKm:N0} km" });
            if (i.MineLoad > 0) rows.Add(new TableRow { Label = "MINES", A = $"{u.MinesAboard}/{i.MineLoad}" });
            foreach (var line in Campaign.FuelLasts(u)) rows.Add(new TableRow { Label = "FUEL", A = line });
            if (u.Damage > 0) rows.Add(new TableRow { Label = "DAMAGE", A = $"{u.Damage / u.HitPoints:P0}" });
            if (u.InRefit) rows.Add(new TableRow { Label = "REFIT", A = $"{(u.RefitUntilDay - c.Today) / 30 + 1} months left" });
            else if (u.RefitDueDay > 0) rows.Add(new TableRow { Label = "REFIT DUE", A = u.OverdueYears > 0 ? $"overdue {u.OverdueYears * 12:0} months" : $"in {Math.Max(0, u.RefitDueDay - c.Today) / 30} months", B = u.RefitDeferred ? "delayed" : "" });
            DetailsRows = rows;
            ShowDetails = true;
            Changed(nameof(DetailsTitle));
            Changed(nameof(DetailsRows));
            Changed(nameof(ShowDetails));
        }

        /// <summary>Double-click on a card row: the unit's details.</summary>
        internal void DetailsOf(int id)
        {
            var c = Session.Commands.Campaign;
            var u = c.Player.Afloat.FirstOrDefault(x => x.Id == id);
            if (u != null) Details(c, u);
        }

        // ---------- Drawing a patrol zone ----------

        void FillEdit(Campaign c)
        {
            var e = MapSession.Editing;
            EditText = e == null ? "" : $"{(e.Id == 0 ? "NEW " : "EDIT ")}{TypeName(e.Type).ToUpperInvariant()}   {e.Sectors.Count} SECTORS   "
                                        + (e.Sectors.Count == 0 ? "CLICK SECTORS ON THE MAP" : string.Join(" ", e.Sectors.Select(s => c.Theatre.Zones[s])));
        }

        /// <summary>Makes or changes a zone from the sectors clicked.</summary>
        internal void SaveZone(int id, ZoneType type, List<int> sectors)
        {
            var c = Session.Commands.Campaign;
            if (sectors.Count == 0) { Show("NO SECTORS CHOSEN"); return; }
            string list = string.Join(",", sectors.Select(s => s + 1));
            if (id > 0) { Do($"zone sectors {id} {list}"); MapSession.SelectZone(id); return; }
            int made = c.Player.NextPatrolZone;
            Do($"zone new {TypeWord(type)} {list}");
            if (c.ZoneById(made) != null) MapSession.SelectZone(made);
        }

        // ---------- Shipyard ----------

        void FillShipyard(Campaign c)
        {
            double running = c.Player.Afloat.Sum(u => u.RunningCostPerYear);
            ShopChips = new List<Chip>
            {
                new Chip { Label = "FUNDS", Value = Campaign.Money(c.Player.Treasury), Tip = "Prices are in today's US dollars and include the first load of missiles." },
                new Chip { Label = "BUDGET", Value = $"{Campaign.Money(c.PlayerBudget)}/yr" },
                new Chip { Label = "RUNNING COST", Value = $"{Campaign.Money(running)}/yr", Level = running > c.PlayerBudget * 0.6 ? 1 : 0, Tip = $"{running / Math.Max(1, c.PlayerBudget):P0} of the budget goes on running the fleet." },
                new Chip { Label = "PEOPLE", Value = $"{Math.Max(0, Campaign.Spare(c.Player)):N0}", Tip = $"Trained people not yet in a crew. {c.Player.Intake:N0} are trained a year." },
            };
            ShopTabs = new List<Option>
            {
                new Option { Text = "NEW", Chosen = shopTab == "new", Command = new DelegateCommand(_ => { shopTab = "new"; pendingItem = null; Refresh(); }) },
                new Option { Text = $"SECOND-HAND {c.Offers.Count}", Chosen = shopTab == "used", Command = new DelegateCommand(_ => { shopTab = "used"; pendingItem = null; Refresh(); }) },
                new Option { Text = "WAR STOCK", Chosen = shopTab == "stock", Command = new DelegateCommand(_ => { shopTab = "stock"; pendingItem = null; Refresh(); }) },
                new Option { Text = $"DELIVERIES {c.Player.Orders.Count}", Chosen = shopTab == "orders", Command = new DelegateCommand(_ => { shopTab = "orders"; pendingItem = null; Refresh(); }) },
            };
            SortHeads = new[] { ("name", "CLASS"), ("crew", shopTab == "used" ? "AGE" : "CREW"), ("speed", "KN"), ("range", "RANGE"), ("build", shopTab == "used" ? "ARRIVES" : "BUILD"),
                    ("running", shopTab == "used" ? "OPEN" : "RUN/YR"), ("asuw", "ASuW"), ("aaw", "AAW"), ("asw", "ASW"), ("price", "PRICE") }
                .Select(h => new Option
                {
                    Text = h.Item2 + (sortBy == h.Item1 ? " *" : ""), Chosen = sortBy == h.Item1, Tip = "Sort by this column",
                    Command = new DelegateCommand(_ => { sortBy = sortBy == h.Item1 ? "" : h.Item1; Refresh(); }),
                }).ToList();

            var list = Session.Commands.ShopList();
            IEnumerable<Item> Sorted(IEnumerable<Item> items) => sortBy switch
            {
                "name" => items.OrderBy(i => ShortClass(i)),
                "crew" => items.OrderBy(i => i.Crew),
                "speed" => items.OrderByDescending(i => i.CruiseKnots),
                "range" => items.OrderByDescending(i => RangeOf(i).sort),
                "build" => items.OrderBy(i => i.BuildMonths),
                "running" => items.OrderBy(i => i.RunningCost),
                "asuw" => items.OrderByDescending(i => i.LoadOf(WeaponClass.AntiShip)),
                "aaw" => items.OrderByDescending(i => i.LoadOf(WeaponClass.AntiAir)),
                "asw" => items.OrderByDescending(i => i.LoadOf(WeaponClass.AntiSub)),
                "price" => items.OrderBy(i => i.Price),
                _ => items,
            };
            Shop = new List<ShopRow>();
            foreach (var kind in list.Where(i => !i.IsMinefield).GroupBy(i => i.Kind))
            {
                Shop.Add(new ShopRow { IsHeading = true, Heading = (KindNames.TryGetValue(kind.Key, out var k) ? k : kind.Key).ToUpperInvariant() });
                foreach (var item in Sorted(kind))
                {
                    bool sells = c.Player.WillSell(item);
                    bool guessedRunning = item.Guessed.Contains("running cost");
                    var it = item;
                    Shop.Add(new ShopRow
                    {
                        Flag = Flag(item.Supplier),
                        Name = ShortClass(item),
                        NameTip = item.Name + $"\nFrom {item.Supplier}" + (item.Guessed.Count > 0 ? "\nGuessed: " + string.Join(", ", item.Guessed) : ""),
                        Crew = item.Crew > 0 ? $"{item.Crew:N0}" : "-",
                        Speed = item.CruiseKnots > 0 ? $"{item.CruiseKnots:0}" : "-",
                        Range = RangeOf(item).text, RangeTip = RangeOf(item).tip,
                        InfoCommand = new DelegateCommand(_ => { if (!MapSession.OpenReference(it)) Show("THE GAME'S REFERENCE WOULD NOT OPEN"); }),
                        Build = item.CanOrder ? $"{item.BuildMonths} mo" : "-",
                        Running = Campaign.Money(item.RunningCost) + (guessedRunning ? "*" : ""),
                        RunningTip = guessedRunning ? "A year to run. Guessed from crew size." : "A year to run, with a full crew.",
                        AntiShip = LoadText(item, WeaponClass.AntiShip), AntiAir = LoadText(item, WeaponClass.AntiAir), AntiSub = LoadText(item, WeaponClass.AntiSub),
                        Price = Campaign.Money(item.Price),
                        ButtonText = !sells ? "REFUSED" : !item.CanOrder ? "N/A" : "BUY",
                        ButtonTip = !sells ? $"{item.Supplier} will not sell to you." : !item.CanOrder ? "No build time is known, so it cannot be ordered." : "Choose how many, then confirm.",
                        Enabled = sells && item.CanOrder && c.Player.Treasury >= item.Price && c.Phase != Phase.Over,
                        BuyCommand = new DelegateCommand(_ => { pendingItem = it; pendingOffer = 0; pendingCount = 1; Refresh(); }),
                    });
                }
            }

            Used = c.Offers.OrderBy(o => o.Item.Kind).ThenBy(o => o.Item.Price).Select(o =>
            {
                var t = c.TermsFor(c.Player, o);
                bool sells = c.Player.WillSell(o.Item);
                double now = t.Credit ? t.MonthlyPayment : t.Price;
                int id = o.Id;
                var item = o.Item;
                return new ShopRow
                {
                    Flag = Flag(o.Item.Supplier),
                    Name = ShortClass(o.Item),
                    NameTip = $"{o.Item.Name}, {o.AgeYears:0} years old, from {o.Item.Supplier}. It arrives due for a refit.",
                    Crew = $"{o.AgeYears:0} yr",
                    Speed = o.Item.CruiseKnots > 0 ? $"{o.Item.CruiseKnots:0}" : "-",
                    Range = RangeOf(o.Item).text, RangeTip = RangeOf(o.Item).tip,
                    InfoCommand = new DelegateCommand(_ => { if (!MapSession.OpenReference(item)) Show("THE GAME'S REFERENCE WOULD NOT OPEN"); }),
                    Build = $"{t.DeliveryMonths} mo",
                    Running = $"{t.MonthsLeft} mo",
                    RunningTip = "How much longer the offer is open.",
                    AntiShip = LoadText(o.Item, WeaponClass.AntiShip), AntiAir = LoadText(o.Item, WeaponClass.AntiAir), AntiSub = LoadText(o.Item, WeaponClass.AntiSub),
                    Price = t.Credit ? $"{Campaign.Money(t.MonthlyPayment)} x{t.Payments}" : Campaign.Money(t.Price),
                    PriceTip = t.Credit
                        ? $"{Campaign.Money(t.MonthlyPayment)} a month for {t.Payments} months: {Campaign.Money(t.Price)} in all, {t.Discount:P0} off the new price."
                        : $"{t.Price / o.Item.Price:P0} of the new price of {Campaign.Money(o.Item.Price)}.",
                    ButtonText = sells ? "BUY" : "REFUSED",
                    ButtonTip = sells ? "Confirm before paying." : $"{o.Item.Supplier} will not sell to you.",
                    Enabled = sells && c.Player.Treasury >= now && c.Phase != Phase.Over,
                    BuyCommand = new DelegateCommand(_ => { pendingItem = item; pendingOffer = id; pendingCount = 1; Refresh(); }),
                };
            }).ToList();

            FillConfirm(c, running);
            FillStock(c);
            FillDeliveries(c);
        }

        /// <summary>The purchase waiting for confirmation: total price, running cost after, crew needed, and when and where it arrives.</summary>
        void FillConfirm(Campaign c, double running)
        {
            ConfirmRows = new List<TableRow>();
            if (pendingItem == null) return;
            var item = pendingItem;
            int n = pendingOffer > 0 ? 1 : pendingCount;
            var offer = pendingOffer > 0 ? c.Offers.FirstOrDefault(o => o.Id == pendingOffer) : null;
            if (pendingOffer > 0 && offer == null) { pendingItem = null; return; }
            var terms = offer == null ? null : c.TermsFor(c.Player, offer);
            double price = terms == null ? item.Price * n : terms.Credit ? terms.MonthlyPayment : terms.Price;
            double spare = Campaign.Spare(c.Player);
            int months = terms?.DeliveryMonths ?? item.BuildMonths;
            string port = c.Theatre.Zones[item.IsShore ? c.Theatre.ShoreSiteArea : c.Theatre.DefenderPort];
            ConfirmTitle = $"{(n > 1 ? $"{n} x " : "")}{item.Name}" + (terms != null ? $", {terms.AgeYears:0} years old" : "");
            ConfirmRows.Add(new TableRow { Label = terms?.Credit == true ? "FIRST PAYMENT" : "PRICE", A = Campaign.Money(price), B = $"funds after {Campaign.Money(c.Player.Treasury - price)}",
                Tip = terms?.Credit == true ? $"{Campaign.Money(terms.MonthlyPayment)} a month for {terms.Payments} months." : null });
            ConfirmRows.Add(new TableRow { Label = "RUNNING COST", A = $"{Campaign.Money(running)}/yr", B = $"then {Campaign.Money(running + item.RunningCost * n)}/yr", C = $"{(running + item.RunningCost * n) / Math.Max(1, c.PlayerBudget):P0} of budget" });
            if (item.Crew > 0)
                ConfirmRows.Add(new TableRow { Label = "CREW", A = $"{item.Crew * n:N0}", B = $"{Math.Max(0, spare):N0} free", C = item.Crew * n > spare ? "WAITS FOR CREW" : "" });
            ConfirmRows.Add(new TableRow { Label = "ARRIVES", A = $"{months} months", B = port,
                Tip = c.Player.Orders.Count(o => o.Item.Supplier == item.Supplier && (o.Item.IsSurface || o.Item.IsSubmarine) && o.UsedAgeYears < 0) >= Tuning.HullsBuildingPerSupplier && (item.IsSurface || item.IsSubmarine) && terms == null
                    ? "The supplier's yards are busy with your other hulls. Building starts when a berth is free." : null });
            if (item.Price >= Tuning.ShowpiecePrice && terms == null) ConfirmRows.Add(new TableRow { Label = "SUPPORT", A = $"+{Tuning.ShowpieceSupport:P0}", B = "showpiece order" });
        }

        void Buy()
        {
            var c = Session.Commands.Campaign;
            if (pendingItem == null) return;
            if (pendingOffer > 0) Do($"buyused {pendingOffer}");
            else
            {
                int number = Session.Commands.ShopList().IndexOf(pendingItem) + 1;
                if (number > 0) Do($"buy {number} {pendingCount}");
            }
            pendingItem = null;
            Refresh();
        }

        void FillStock(Campaign c)
        {
            Stock = Areas.Select(a =>
            {
                double reload = c.Player.Afloat.Sum(u => u.Item.LoadOf(a.cls) * u.Item.RoundPriceOf(a.cls));
                double coming = c.Player.StockOrders.Where(o => o.Class == a.cls).Sum(o => o.Value);
                double amount = Math.Max(1, Math.Round(reload)) * reloads;
                return new TableRow
                {
                    Label = a.name,
                    LabelTip = a.full,
                    A = Campaign.Money(c.Player.Stock.GetValueOrDefault(a.cls)),
                    B = Campaign.Money(coming),
                    C = Campaign.Money(reload),
                    Tip = $"In store, on order, and the cost of one full reload of your fleet. Orders arrive in {Tuning.StockDeliveryMonths} months.",
                    ButtonText = $"BUY {Campaign.Money(amount)}",
                    Enabled = reload > 0 && c.Player.Treasury >= amount,
                    Command = new DelegateCommand(_ => Do(string.Format(CultureInfo.InvariantCulture, "stock {0} {1:0}", a.word, amount))),
                };
            }).ToList();

            var list = Session.Commands.ShopList();
            var mine = list.FirstOrDefault(i => i.IsMinefield && c.Player.WillSell(i)) ?? list.FirstOrDefault(i => i.IsMinefield);
            var sectors = c.MineSectors;
            MineRows = new List<TableRow>
            {
                new TableRow
                {
                    Label = "MINES", A = $"{c.Player.MinesInStock}", B = $"{c.Player.Orders.Count(o => o.Item.IsMinefield) * Tuning.MinesPerField}",
                    C = mine != null ? Campaign.Money(mine.Price) : "-",
                    Tip = $"In store, on order, and the price of {Tuning.MinesPerField} more.",
                    ButtonText = mine == null ? null : $"BUY {Tuning.MinesPerField * reloads}",
                    Enabled = mine != null && mine.CanOrder && c.Player.WillSell(mine) && c.Player.Treasury >= mine.Price * reloads,
                    Command = new DelegateCommand(_ => { if (mine != null) Do($"buy {list.IndexOf(mine) + 1} {reloads}"); }),
                },
                new TableRow
                {
                    Label = "LAID IN", A = sectors.Count == 0 ? "NO MINEFIELD ZONE" : string.Join(" ", sectors.Select(s => c.Theatre.Zones[s])),
                    Tip = "Minelayers assigned to a minefield zone lay the mines once war starts.",
                },
            };
            MineActions = new List<Option>
            {
                new Option { Text = "NEW MINEFIELD ZONE", Tip = "Click sectors on the map, then assign minelayers to the zone.", Command = new DelegateCommand(_ => { tab = ""; MapSession.BeginEdit(0, ZoneType.Minefield, new List<int>()); }) },
            };
        }

        void FillDeliveries(Campaign c)
        {
            OnOrder = c.Player.Orders.Select((o, i) =>
            {
                int number = i + 1;
                bool used = o.UsedAgeYears >= 0;
                double refund = o.Item.Price * Math.Clamp((double)o.MonthsLeft / Math.Max(1, o.Item.BuildMonths), 0, 1);
                bool confirm = cancelling == number;
                return new TableRow
                {
                    Label = $"[{Flag(o.Item.Supplier)}]  {ShortClass(o.Item)}",
                    LabelTip = o.Item.Name,
                    A = used ? "Second-hand" : "New",
                    B = $"{o.MonthsLeft} mo",
                    C = used ? "-" : Campaign.Money(refund),
                    Tip = used ? "Months until it arrives. A second-hand ship cannot be cancelled." : "Months of building left, and the money back if cancelled now.",
                    ButtonText = used ? null : confirm ? $"REFUND {Campaign.Money(refund)}?" : "CANCEL",
                    Command = new DelegateCommand(_ =>
                    {
                        if (!confirm) { cancelling = number; Refresh(); return; }
                        cancelling = -1;
                        Do($"cancel {number}");
                    }),
                };
            }).ToList();
        }

        /// <summary>How far a class goes: a ship's range at cruising speed down to its fuel reserve, a submarine's or a
        /// nuclear ship's days at sea, or an aircraft's combat radius.</summary>
        static (string text, string tip, double sort) RangeOf(Item i)
        {
            if (i.IsAircraft && i.RadiusKm > 0) return ($"{i.RadiusKm:N0} km", "Combat radius", i.RadiusKm / Tuning.KmPerNauticalMile);
            if (Fuel.Burns(i) && i.CruiseKnots > 0)
            {
                double nm = Fuel.Hours(i, 1 - Tuning.FuelReserveShare, i.CruiseKnots) * i.CruiseKnots;
                return ($"{nm:N0} nm", $"Range at {i.CruiseKnots:0} kn, down to the fuel reserve", nm);
            }
            if (i.EnduranceDays > 0) return ($"{i.EnduranceDays:0} d", "Days at sea before it must return", i.EnduranceDays * 24 * Math.Max(1, i.CruiseKnots));
            return ("-", null, 0);
        }

        static string LoadText(Item item, WeaponClass cls) => item.LoadOf(cls) > 0 ? $"{item.LoadOf(cls)}" : "-";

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
                Tip = (level == 0 ? "No spending. The enemy's aim and doctrine stay unknown." : $"{Campaign.Money(level * Tuning.IntelCostPerLevel)} a year. Reveals the enemy's aim and doctrine.")
                      + $"\nForce estimates within about ±{Math.Exp(Tuning.IntelError / Math.Pow(2, level)) - 1:P0} of the true count.",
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
            ShowWarMeasures = c.AtWar;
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
            Debts = c.Player.Debts.Where(d => d.PaymentsLeft > 0).Select(d => new TableRow
            {
                Label = $"[{Flag(d.Supplier)}]  {d.Supplier}",
                A = $"{Campaign.Money(d.MonthlyPayment)}/mo",
                B = $"{d.PaymentsLeft} mo",
                C = Campaign.Money(d.MonthlyPayment * d.PaymentsLeft),
                Tip = "Payment a month, months left, and what is still owed.",
            }).ToList();
        }

        // ---------- Enemy ----------

        void FillEnemy(Campaign c)
        {
            EnemyChips = new List<Chip> { AimChip(c) };
            if (c.AtWar) EnemyChips.Add(new Chip { Label = "ENEMY WILL", Value = $"{c.Will:P0}", Tip = "At 0% the enemy gives up." });
            EnemyChips.Add(new Chip { Label = "INTELLIGENCE", Value = c.Player.IntelLevel == 0 ? "NONE" : $"LEVEL {c.Player.IntelLevel}", Tip = "Set in GOVERNMENT." });
            EnemyChips.Add(new Chip
            {
                Label = "DOCTRINE", Value = c.Player.IntelLevel == 0 ? "UNKNOWN" : c.Doctrine.ToUpperInvariant(),
                Tip = c.Player.IntelLevel == 0 ? "Spend on intelligence to learn how the enemy builds its navy." : "How the enemy builds its navy, as your intelligence sees it.",
            });
            EnemyChips.Add(new Chip { Label = "BUYS FROM", Value = string.Join(" ", c.NeighbourBloc.Select(Flag)), Tip = string.Join(", ", c.NeighbourBloc) });
            EnemyEstimate = c.EnemyEstimate.OrderBy(e => e.Key).Select(e => new TableRow
            {
                Label = (KindNames.TryGetValue(e.Key, out var k) ? k : e.Key).ToUpperInvariant(),
                A = e.Value.low == e.Value.high ? $"{e.Value.low}" : $"{e.Value.low}-{e.Value.high}",
                Tip = "What your intelligence says the enemy has. More spending narrows the range.",
            }).ToList();
            if (EnemyEstimate.Count == 0) EnemyEstimate.Add(new TableRow { Label = "NO ESTIMATE YET", A = "" });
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
                    Title = $"BATTLE  {c.Theatre.Zones[e.Zone]}  {e.Minute % Tuning.MinutesPerDay / 60:00}:{e.Minute % 60:00}",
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

        static LogRow Line(LogEntry e, int n)
        {
            int zone = e.Zone;
            return new LogRow
            {
                When = Campaign.Short(e),
                Mark = Mark(e.Kind),
                Text = n > 1 ? $"{e.Text}  x{n}" : e.Text,
                Level = e.Kind is LogKind.Battle or LogKind.War ? 2 : e.Kind is LogKind.Warning or LogKind.Fuel ? 1 : 0,
                HasPlace = zone >= 0,
                ShowCommand = new DelegateCommand(_ => { if (zone >= 0) MapSession.Centre(zone); }),
            };
        }

        /// <summary>Two entries say the same thing if they differ only in their figures, as "50 mines delivered. 300 in store." does.</summary>
        static bool Same(string a, string b) => Strip(a) == Strip(b);

        static string Strip(string s) => new string(s.Where(ch => !char.IsDigit(ch)).ToArray());

        static string Mark(LogKind kind) => kind switch
        {
            LogKind.Battle => "BATTLE", LogKind.War => "WAR", LogKind.Warning => "WARNING", LogKind.Fuel => "FUEL", LogKind.Delivery => "DELIVERY",
            LogKind.Fleet => "FLEET", LogKind.Weather => "WEATHER", LogKind.Politics => "POLITICS", _ => "NEWS",
        };

        // ---------- Keys ----------

        /// <summary>Escape: ends a rename or a zone drawing, closes a window or the drawer, then clears the selection.</summary>
        internal void Escape()
        {
            if (Renaming) { CancelRenaming(); return; }
            if (askAction != null) { askAction = null; Changed(nameof(Asking)); return; }
            if (ShowNewReports) { ShowNewReports = false; Changed(nameof(ShowNewReports)); return; }
            if (MapSession.Editing != null) { MapSession.CancelEdit(); return; }
            if (ShowDetails) { ShowDetails = false; Changed(nameof(ShowDetails)); return; }
            if (ShowReport) { ShowReport = false; Changed(nameof(ShowReport)); return; }
            if (pendingItem != null) { pendingItem = null; Refresh(); return; }
            if (tab != "") { tab = ""; Refresh(); return; }
            MapSession.ClearSelection();
        }
    }
}
