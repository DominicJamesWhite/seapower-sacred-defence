using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// NATION: what each side stands to lose. See docs/stakes-and-loops.md, "Flows for the new tasks".
/// <list type="bullet">
/// <item>Each side's income as a bar split into a piece for each site, filled to its health, and what lies inland.</item>
/// <item>Each side's sites, each with its health ring, rung, value as a share of its nation, and health. A warned site's
/// ring has an amber edge.</item>
/// <item>The chosen site's card: kind, rung, value, health, days to mend, its air cover and any warning on it.</item>
/// <item>The repair order: the player's sites, dragged into order. Each shows its days to whole.</item>
/// <item>Once the war is over, the ledger: each site's health, income and fleet at the end against the start, the rung
/// each side reached, the days of war and the score.</item>
/// </list>
/// Figures, rings and bars only.
/// </summary>
public sealed partial class ShipyardModel
{
    internal static readonly Color OwnColour = Color.FromRgb(0x4f, 0x9e, 0xe3), EnemyColour = Color.FromRgb(0xc0, 0x4a, 0x3c),
        Amber = Color.FromRgb(0xe0, 0xa0, 0x30);
    static readonly SolidColorBrush OwnBrush = new SolidColorBrush(OwnColour), EnemyBrush = new SolidColorBrush(EnemyColour);

    /// <summary>The widths of the income bar and the ledger's bars, and the warning bar's, in the view's pixels.</summary>
    const double IncomeBarWidth = 360, PairWidth = 220, WarningBarWidth = 280;
    /// <summary>The least span of time the warning bar shows, in hours. A design choice: the longest lead a warning has.</summary>
    const double WarningSpanHours = 48;
    /// <summary>The radius of a Combat Air Patrol zone made over a site, in km. A design choice.</summary>
    internal const double CapKm = 25;

    /// <summary>A site in a list.</summary>
    public sealed class SiteRow
    {
        public int Id;
        public string Name { get; set; }
        public string Kind { get; set; }
        public string RungText { get; set; }
        public string Share { get; set; }
        public string HealthText { get; set; }
        public string Dash { get; set; }
        public Brush Ring { get; set; }
        public Visibility Warned { get; set; } = Visibility.Collapsed;
        public bool Selected { get; set; }
        public string Tip { get; set; }
        public ICommand Select { get; set; }
    }

    /// <summary>A site's piece of its side's income bar.</summary>
    public sealed class Segment
    {
        public double Width { get; set; }
        public double FillWidth { get; set; }
        public Brush Brush { get; set; }
        public string Tip { get; set; }
    }

    public sealed class IncomeBar
    {
        public string Label { get; set; }
        public List<Segment> Segments { get; set; }
        public double InlandWidth { get; set; }
        public string InlandTip { get; set; }
        public string Text { get; set; }
        public string Tip { get; set; }
    }

    /// <summary>A site in the repair order.</summary>
    public sealed class RepairRow
    {
        public int Id;
        public string Rank { get; set; }
        public string Name { get; set; }
        public string Days { get; set; }
        public string Dash { get; set; }
        public Brush Ring { get; set; }
        public double Opacity { get; set; } = 1;
        public string Tip { get; set; }
        public ICommand Up { get; set; }
    }

    /// <summary>A pair of bars in the ledger: each side's figure at the end against the start.</summary>
    public sealed class Pair
    {
        public string Label { get; set; }
        public double Full { get; set; } = PairWidth;
        public double YouStart { get; set; }
        public double YouEnd { get; set; }
        public string YouText { get; set; }
        public string YouTip { get; set; }
        public double EnemyStart { get; set; }
        public double EnemyEnd { get; set; }
        public string EnemyText { get; set; }
        public string EnemyTip { get; set; }
    }

    /// <summary>A mark of the ladder: its rung, and whether each side's marker is there.</summary>
    public sealed class RungCell
    {
        public string Text { get; set; }
        public string Tip { get; set; }
        public Visibility You { get; set; } = Visibility.Collapsed;
        public Visibility Enemy { get; set; } = Visibility.Collapsed;
    }

    /// <summary>The site whose card is open, or 0.</summary>
    internal int SelectedSite;

    public List<Fact> NationSummary { get; private set; } = new List<Fact>();
    public string IncomeText { get; private set; } = "";
    public string IncomeTip { get; private set; } = "";
    public string RungText { get; private set; } = "";
    public string RungTip { get; private set; } = "";
    public List<IncomeBar> IncomeBars { get; private set; } = new List<IncomeBar>();
    public List<SiteRow> YourSites { get; private set; } = new List<SiteRow>();
    public List<SiteRow> EnemySites { get; private set; } = new List<SiteRow>();
    public string SitesEmpty { get; private set; } = "";

    // The card
    public Visibility CardVisibility { get; private set; } = Visibility.Collapsed;
    public string CardEmpty { get; private set; } = "";
    public string CardTitle { get; private set; } = "";
    public string CardKind { get; private set; } = "";
    public string CardHealth { get; private set; } = "";
    public string CardDash { get; private set; } = "";
    public Brush CardRing { get; private set; } = OwnBrush;
    public Visibility CardWarned { get; private set; } = Visibility.Collapsed;
    public List<Fact> CardFacts { get; private set; } = new List<Fact>();
    public List<Fact> CardCover { get; private set; } = new List<Fact>();
    public Visibility CardWarningVisibility { get; private set; } = Visibility.Collapsed;
    public string CardWarningText { get; private set; } = "";
    public string CardWarningTip { get; private set; } = "";
    public string CardWarningSpan { get; private set; } = "";
    public double CardWarningLeft { get; private set; }
    public double CardWarningWidth { get; private set; }
    public List<Fact> CardWarningFacts { get; private set; } = new List<Fact>();
    public Visibility CapVisibility { get; private set; } = Visibility.Collapsed;
    public string CapTip { get; private set; } = "";
    public ICommand ShowSite { get; private set; }
    public ICommand CapOverSite { get; private set; }

    // The repair order
    public List<RepairRow> RepairRows { get; private set; } = new List<RepairRow>();
    public string RepairEmpty { get; private set; } = "";

    // The ledger
    public Visibility LedgerVisibility { get; private set; } = Visibility.Collapsed;
    public List<Fact> LedgerFacts { get; private set; } = new List<Fact>();
    public List<Pair> LedgerPairs { get; private set; } = new List<Pair>();
    public List<RungCell> LedgerRungs { get; private set; } = new List<RungCell>();
    public List<SiteRow> LedgerYourSites { get; private set; } = new List<SiteRow>();
    public List<SiteRow> LedgerEnemySites { get; private set; } = new List<SiteRow>();
    public List<Fact> LedgerScore { get; private set; } = new List<Fact>();

    void MakeNationCommands()
    {
        ShowSite = new DelegateCommand(_ =>
        {
            var s = Session.Commands?.Campaign?.SiteById(SelectedSite);
            if (s != null) NationMap.LookAt(s.X, s.Y);
        });
        CapOverSite = new DelegateCommand(_ =>
        {
            var c = Session.Commands?.Campaign;
            var s = c?.SiteById(SelectedSite);
            if (s != null) Show(NationMap.MakeCap(c, s) ?? "");
        });
    }

    /// <summary>Opens a site's card.</summary>
    internal void SelectSite(int id)
    {
        SelectedSite = id;
        var c = Session.Commands?.Campaign;
        if (c != null) { RefreshNation(c); NationMap.Redraw(); }
    }

    // ---------- Drawing helpers ----------

    /// <summary>The dashes that draw a share of a ring: an ellipse's stroke, of a width and thickness, dashed so the first
    /// dash runs round that share of it. Dashes are measured in stroke thicknesses.</summary>
    internal static string Dash(double share, double width, double thickness)
    {
        double round = Math.PI * (width - thickness) / thickness;
        return string.Format(CultureInfo.InvariantCulture, "{0:0.###} {1:0.###}", Math.Clamp(share, 0, 1) * round, round + 1);
    }

    static string Pct(double x) => $"{x * 100:0}%";

    internal static string KindName(SiteKind k) => k switch
    {
        SiteKind.Terminal => "TERMINAL", SiteKind.Port => "PORT", SiteKind.Refinery => "REFINERY", SiteKind.Fuel => "FUEL STORE",
        SiteKind.Field => "OIL OR GAS FIELD", SiteKind.Industry => "INDUSTRY", SiteKind.Power => "POWER", SiteKind.Water => "WATER",
        SiteKind.City => "CITY", _ => "LINK",
    };

    /// <summary>A site's share of its nation: its income share and will weight, half each.</summary>
    internal static double ShareOf(Site s) => (s.Row.Income + s.Row.Will) / 2;

    static string Days(double d) => double.IsInfinity(d) || double.IsNaN(d) ? "—" : d < 1 ? "<1 d" : $"{Math.Ceiling(d):0} d";

    /// <summary>A health as a range, or one figure if the ends round the same.</summary>
    static string PctRange((double low, double guess, double high) h) => Pct(h.low) == Pct(h.high) ? Pct(h.guess) : $"{Pct(h.low)}–{Pct(h.high)}";

    /// <summary>A site's figures for a tooltip, one to a line. The computer's sites show the health the human's intelligence
    /// sees, unless exact is set, as for the ledger at the end of the war.</summary>
    internal static string SiteTip(Campaign c, Site s, double health, bool exact = false)
    {
        (double low, double guess, double high) seen = exact ? (health, health, health) : c.HealthSeen(s, health);
        var lines = new List<string>
        {
            s.Name.ToUpperInvariant(),
            $"VALUE  {Campaign.Money(s.Value)}",
            $"INCOME  {Pct(s.Row.Income)}",
            $"WILL  {Pct(s.Row.Will)}",
            $"HEALTH  {PctRange(seen)}",
            $"RUNG  {s.Rung}  {Campaign.RungNames[s.Rung].ToUpperInvariant()}",
        };
        if (exact ? health < 1 && s.Health < 1 : seen.guess < 1) lines.Add($"TO WHOLE  {Days(exact ? c.DaysToMend(s) : c.DaysToMendSeen(s))}");
        return string.Join("\n", lines);
    }

    SiteRow SiteRowOf(Campaign c, Site s, double health, bool selectable, bool exact = false)
    {
        int id = s.Id;
        bool own = s.Owner == c.Human;
        if (!exact) health = c.HealthSeen(s, health).guess;
        return new SiteRow
        {
            Id = id,
            Name = s.Name,
            Kind = KindName(s.Kind) + (s.Destroyed && health <= 0 ? "  ✕" : ""),
            RungText = $"{s.Rung}",
            Share = Pct(ShareOf(s)),
            HealthText = Pct(health),
            Dash = Dash(health, 20, 3),
            Ring = own ? OwnBrush : EnemyBrush,
            Warned = own && c.WarningOn(s) != null ? Visibility.Visible : Visibility.Collapsed,
            Selected = selectable && id == SelectedSite,
            Tip = SiteTip(c, s, exact ? health : s.Health, exact),
            Select = selectable ? new DelegateCommand(_ => SelectSite(id)) : null,
        };
    }

    // ---------- Reading the campaign ----------

    void RefreshNation(Campaign c)
    {
        var human = c.Human;
        var enemy = c.Computer;
        bool any = c.Sites.Count > 0;
        if (SelectedSite != 0 && c.SiteById(SelectedSite) == null) SelectedSite = 0;
        YourSites = c.SitesOf(human).OrderByDescending(s => s.Value).Select(s => SiteRowOf(c, s, s.Health, true)).ToList();
        EnemySites = c.SitesOf(enemy).OrderByDescending(s => s.Value).Select(s => SiteRowOf(c, s, s.Health, true)).ToList();
        SitesEmpty = any ? "" : "—";

        IncomeBar Bar(Side side, string label)
        {
            var sites = c.SitesOf(side).OrderByDescending(s => s.Row.Income).ToList();
            var brush = side == human ? OwnBrush : EnemyBrush;
            double share = c.SiteIncomeShareSeen(side);
            return new IncomeBar
            {
                Label = label,
                Segments = sites.Where(s => s.Row.Income > 0).Select(s => new Segment
                {
                    Width = Math.Max(2, s.Row.Income * IncomeBarWidth), FillWidth = Math.Max(0, s.Row.Income * c.HealthSeen(s).guess * IncomeBarWidth),
                    Brush = brush, Tip = $"{s.Name.ToUpperInvariant()}\nINCOME  {Pct(s.Row.Income)}\nHEALTH  {PctRange(c.HealthSeen(s))}",
                }).ToList(),
                InlandWidth = Math.Max(0, (1 - sites.Sum(s => s.Row.Income)) * IncomeBarWidth),
                InlandTip = $"INLAND  {Pct(Math.Max(0, 1 - sites.Sum(s => s.Row.Income)))}",
                Text = Pct(share),
                Tip = $"INCOME AGAINST PEACE  {Pct(share)}",
            };
        }
        IncomeBars = any ? new List<IncomeBar> { Bar(human, "YOU"), Bar(enemy, "ENEMY") } : new List<IncomeBar>();

        double mine = c.SiteIncomeShare(human), theirs = c.SiteIncomeShareSeen(enemy);
        IncomeText = Pct(mine);
        IncomeTip = $"INCOME AGAINST PEACE\nYOU  {Pct(mine)}\nENEMY  {Pct(theirs)}";
        RungText = c.AtWar ? $"{c.RungOf(human)} / {c.RungOf(enemy)}" : "—";
        RungTip = c.AtWar ? $"YOU  {c.RungOf(human)}  {Campaign.RungNames[c.RungOf(human)].ToUpperInvariant()}\nENEMY  {c.RungOf(enemy)}  {Campaign.RungNames[c.RungOf(enemy)].ToUpperInvariant()}" : "PEACE";
        var record = c.WarningRecord;
        NationSummary = !any ? new List<Fact>() : new List<Fact>
        {
            new Fact { Label = "YOUR SITES", Value = $"{c.SitesOf(human).Count(s => s.Health >= 1)} / {c.SitesOf(human).Count()}", Tip = "WHOLE / ALL" },
            new Fact { Label = "ENEMY SITES", Value = $"{c.SitesOf(enemy).Count(s => c.HealthSeen(s).guess >= 1)} / {c.SitesOf(enemy).Count()}", Tip = "WHOLE / ALL" },
            new Fact { Label = "VALUE LOST", Value = $"{Campaign.Money(human.SiteValueLost)} / {Campaign.Money(c.SiteValueLostSeen(enemy))}", Tip = "YOU / ENEMY" },
            new Fact { Label = "WARNINGS", Value = $"{c.Warnings.Count}", Tip = $"OPEN  {c.Warnings.Count}\nPAST  {record.past}\nCAME TRUE  {record.cameTrue}" },
        };

        RefreshCard(c);
        RefreshRepair(c);
        RefreshLedger(c);
        foreach (var name in new[] { nameof(NationSummary), nameof(IncomeText), nameof(IncomeTip), nameof(RungText), nameof(RungTip), nameof(IncomeBars),
                     nameof(YourSites), nameof(EnemySites), nameof(SitesEmpty),
                     nameof(CardVisibility), nameof(CardEmpty), nameof(CardTitle), nameof(CardKind), nameof(CardHealth), nameof(CardDash), nameof(CardRing),
                     nameof(CardWarned), nameof(CardFacts), nameof(CardCover), nameof(CardWarningVisibility), nameof(CardWarningText), nameof(CardWarningTip),
                     nameof(CardWarningSpan), nameof(CardWarningLeft), nameof(CardWarningWidth), nameof(CardWarningFacts), nameof(CapVisibility), nameof(CapTip),
                     nameof(ShowSite), nameof(CapOverSite),
                     nameof(RepairRows), nameof(RepairEmpty),
                     nameof(LedgerVisibility), nameof(LedgerFacts), nameof(LedgerPairs), nameof(LedgerRungs), nameof(LedgerYourSites), nameof(LedgerEnemySites), nameof(LedgerScore) })
            Changed(name);
    }

    void RefreshCard(Campaign c)
    {
        var s = c.SiteById(SelectedSite);
        CardVisibility = s == null ? Visibility.Collapsed : Visibility.Visible;
        CardEmpty = s == null ? c.Sites.Count == 0 ? "—" : "SELECT A SITE" : "";
        CardWarningVisibility = Visibility.Collapsed;
        CapVisibility = Visibility.Collapsed;
        if (s == null) return;
        bool own = s.Owner == c.Human;
        var other = own ? c.Computer : c.Human;
        CardTitle = s.Name;
        CardKind = $"{KindName(s.Kind)}  -  {(own ? "YOURS" : "ENEMY")}";
        var seen = c.HealthSeen(s);
        CardHealth = Pct(seen.guess);
        CardDash = Dash(seen.guess, 58, 6);
        CardRing = own ? OwnBrush : EnemyBrush;
        int place = c.RepairQueue(s.Owner).IndexOf(s);
        CardFacts = new List<Fact>
        {
            new Fact { Label = "RUNG", Value = $"{s.Rung}  {Campaign.RungNames[s.Rung].ToUpperInvariant()}" },
            new Fact { Label = own ? "OPEN TO ENEMY" : "OPEN TO YOU", Value = c.AtWar && c.MayAttackSite(other, s) ? "YES" : "NO", Tip = $"RUNG NEEDED  {s.Rung}\nRUNG HELD  {c.RungOf(other)}" },
            new Fact { Label = "VALUE", Value = Campaign.Money(s.Value), Tip = $"SHARE OF NATION  {Pct(ShareOf(s))}" },
            new Fact { Label = "INCOME", Value = Pct(s.Row.Income) },
            new Fact { Label = "WILL", Value = Pct(s.Row.Will) },
            new Fact { Label = "HEALTH", Value = s.Destroyed ? $"{PctRange(seen)}  DESTROYED" : PctRange(seen) },
            new Fact { Label = "TO WHOLE", Value = seen.guess >= 1 ? "—" : Days(c.DaysToMendSeen(s)) + (own && place >= 0 ? $"  #{place + 1}" : ""),
                Tip = $"REPAIR  {s.Row.RepairDays:0} d\nREBUILD  {s.Row.RebuildDays:0} d" },
            new Fact { Label = "AT THE SEA", Value = s.Row.Offshore ? "OFFSHORE" : s.Row.Waterline ? "WATERLINE" : $"{s.SeaKm:0} km INLAND" },
        };
        if (own)
        {
            var cover = c.CoverOf(s);
            CardCover = new List<Fact>
            {
                new Fact { Label = "ANTI-AIR SITES", Value = $"{cover.AirDefence.Count}", Tip = cover.AirDefence.Count == 0 ? null : string.Join("\n", cover.AirDefence.Select(u => u.Name)) },
                new Fact { Label = "SHIPS", Value = $"{cover.Ships.Count}", Tip = cover.Ships.Count == 0 ? null : string.Join("\n", cover.Ships.Select(u => u.ShipName ?? u.Name)) },
                new Fact { Label = "FIGHTER BASES", Value = cover.FighterBases.Count == 0 ? "0" : $"{cover.FighterBases.Count}  ({cover.FighterBases.Sum(b => b.fighters)})",
                    Tip = cover.FighterBases.Count == 0 ? null : string.Join("\n", cover.FighterBases.Select(b => $"{c.Theatre.Zones[b.area]}  {b.fighters}")) },
            };
            CapVisibility = Globals._playerTaskforce != null ? Visibility.Visible : Visibility.Collapsed;
            CapTip = $"COMBAT AIR PATROL\nRADIUS  {CapKm:0} km";
        }
        else
            CardCover = new[] { "ANTI-AIR SITES", "SHIPS", "FIGHTER BASES" }.Select(l => new Fact { Label = l, Value = "?", Tip = "UNKNOWN" }).ToList();

        var w = own ? c.WarningOn(s) : null;
        CardWarned = w != null ? Visibility.Visible : Visibility.Collapsed;
        if (w == null) return;
        CardWarningVisibility = Visibility.Visible;
        var record = c.WarningRecord;
        double from = (w.From - c.WarMinute) / 60.0, until = (w.Until - c.WarMinute) / 60.0;
        double span = Math.Max(WarningSpanHours, Math.Ceiling(until / 12) * 12);
        CardWarningLeft = Math.Clamp(from / span, 0, 1) * WarningBarWidth;
        CardWarningWidth = Math.Max(2, (Math.Clamp(until / span, 0, 1) - Math.Clamp(from / span, 0, 1)) * WarningBarWidth);
        CardWarningSpan = $"+{span:0} h";
        CardWarningText = WindowText(from, until);
        CardWarningFacts = new List<Fact>
        {
            new Fact { Label = "WINDOW", Value = CardWarningText },
            new Fact { Label = "INTELLIGENCE LEVEL", Value = $"{w.IntelLevel}" },
            new Fact { Label = "PAST WARNINGS TRUE", Value = $"{record.cameTrue} / {record.past}" },
        };
        CardWarningTip = SiteWarningTip(c, w);
    }

    /// <summary>A warning's window, in hours from now.</summary>
    internal static string WindowText(double from, double until) =>
        from <= 0 ? $"NOW – +{Math.Max(0, until):0} h" : $"+{from:0} – +{until:0} h";

    /// <summary>A warning's figures for a tooltip: the window, the intelligence level that gave it, and how many past
    /// warnings came true.</summary>
    internal static string SiteWarningTip(Campaign c, SiteWarning w)
    {
        var record = c.WarningRecord;
        return $"WINDOW  {WindowText((w.From - c.WarMinute) / 60.0, (w.Until - c.WarMinute) / 60.0)}\nINTELLIGENCE LEVEL  {w.IntelLevel}\nPAST WARNINGS  {record.past}\nCAME TRUE  {record.cameTrue}";
    }

    /// <summary>The player's sites in the order their crews would mend them: the order set first, then by value.</summary>
    static List<Site> RepairOrderOf(Campaign c)
    {
        var order = c.Human.RepairOrder;
        return c.SitesOf(c.Human).OrderBy(s => order.IndexOf(s.Id) is int i && i >= 0 ? i : int.MaxValue)
            .ThenByDescending(s => s.Value).ThenBy(s => s.Id).ToList();
    }

    void RefreshRepair(Campaign c)
    {
        var sites = RepairOrderOf(c);
        RepairRows = sites.Select((s, i) =>
        {
            int at = i;
            return new RepairRow
            {
                Id = s.Id,
                Rank = $"{i + 1}",
                Name = s.Name,
                Days = s.Health >= 1 ? "100%" : Days(c.DaysToMend(s)),
                Dash = Dash(s.Health, 18, 3),
                Ring = OwnBrush,
                Opacity = s.Health >= 1 ? 0.6 : 1,
                Tip = $"HEALTH  {Pct(s.Health)}\nTO WHOLE  {(s.Health >= 1 ? "—" : Days(c.DaysToMend(s)))}\nREPAIR  {s.Row.RepairDays:0} d\nREBUILD  {s.Row.RebuildDays:0} d",
                Up = new DelegateCommand(_ => MoveRepair(at, at - 1)),
            };
        }).ToList();
        RepairEmpty = sites.Count == 0 ? "—" : "";
    }

    /// <summary>Moves a site in the repair order, and sends the order.</summary>
    internal void MoveRepair(int from, int to)
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        var ids = RepairOrderOf(c).Select(s => s.Id).ToList();
        if (from < 0 || from >= ids.Count) return;
        to = Math.Clamp(to, 0, ids.Count - 1);
        if (to == from) return;
        int id = ids[from];
        ids.RemoveAt(from);
        ids.Insert(to, id);
        Say("repair " + string.Join(" ", ids));
    }

    void RefreshLedger(Campaign c)
    {
        var mine = c.PlayAttacker ? c.NeighbourLedger : c.PlayerLedger;
        var theirs = c.PlayAttacker ? c.PlayerLedger : c.NeighbourLedger;
        LedgerVisibility = mine != null && theirs != null ? Visibility.Visible : Visibility.Collapsed;
        if (mine == null || theirs == null) return;
        LedgerFacts = new List<Fact>
        {
            new Fact { Label = "RESULT", Value = c.HumanWon == true ? "WON" : c.HumanWon == false ? "LOST" : "—" },
            new Fact { Label = "DAYS OF WAR", Value = $"{c.WarDay}" },
            new Fact { Label = "CEASEFIRES", Value = $"{c.Ceasefires}" },
            new Fact { Label = "SITE VALUE LOST", Value = $"{Campaign.Money(mine.SiteValueLost)} / {Campaign.Money(theirs.SiteValueLost)}", Tip = "YOU / ENEMY" },
        };
        double fleetTop = Math.Max(1, Math.Max(mine.FleetAtStart, theirs.FleetAtStart));
        LedgerPairs = new List<Pair>
        {
            new Pair
            {
                Label = "INCOME: PEACE AGAINST END",
                YouStart = PairWidth, YouEnd = PairWidth * mine.IncomeShare, YouText = $"PEACE 100%  END {mine.IncomeShare * 100:0}%",
                EnemyStart = PairWidth, EnemyEnd = PairWidth * theirs.IncomeShare, EnemyText = $"PEACE 100%  END {theirs.IncomeShare * 100:0}%",
            },
            new Pair
            {
                Label = "FLEET: WAR START AGAINST END",
                YouStart = PairWidth * mine.FleetAtStart / fleetTop, YouEnd = PairWidth * Math.Min(mine.FleetAtEnd, mine.FleetAtStart) / fleetTop,
                YouText = $"START {Campaign.Money(mine.FleetAtStart)}  END {Campaign.Money(mine.FleetAtEnd)}",
                EnemyStart = PairWidth * theirs.FleetAtStart / fleetTop, EnemyEnd = PairWidth * Math.Min(theirs.FleetAtEnd, theirs.FleetAtStart) / fleetTop,
                EnemyText = $"START {Campaign.Money(theirs.FleetAtStart)}  END {Campaign.Money(theirs.FleetAtEnd)}",
            },
        };
        LedgerRungs = Enumerable.Range(0, 4).Select(r => new RungCell
        {
            Text = $"{r}", Tip = Campaign.RungNames[r].ToUpperInvariant(),
            You = mine.Rung == r ? Visibility.Visible : Visibility.Collapsed,
            Enemy = theirs.Rung == r ? Visibility.Visible : Visibility.Collapsed,
        }).ToList();
        List<SiteRow> Ended(Side side, LedgerSide l) => c.SitesOf(side).OrderByDescending(s => s.Value)
            .Select(s => SiteRowOf(c, s, l.SiteHealth.TryGetValue(s.Id, out double h) ? h : s.Health, false, exact: true)).ToList();
        LedgerYourSites = Ended(c.Human, mine);
        LedgerEnemySites = Ended(c.Computer, theirs);
        var score = c.Score;
        LedgerScore = score == null ? new List<Fact>() : new List<Fact>
        {
            new Fact { Label = "DELAY", Value = $"{score.DelayYears:0.0} yr   {score.DelayPoints:0}" },
            new Fact { Label = "COST EXCHANGE", Value = $"×{score.Exchange:0.0}   {score.ExchangePoints:0}" },
            new Fact { Label = "MONEY LEFT", Value = $"{Campaign.Money(score.MoneyLeft)}   {score.MoneyPoints:0}" },
            new Fact { Label = "SITES KEPT", Value = $"{Pct(score.SitesKept)}   {score.SitesPoints:0}" },
            new Fact { Label = "TOTAL", Value = $"{score.Total:0}" },
        };
    }
}

/// <summary>Dragging the repair order: a press on a row and a move of a few pixels picks it up, a line shows where it will
/// go, and letting go sends the new order. A press on a row's own button is left to the button.</summary>
static class RepairDrag
{
    /// <summary>A row's height and the gap under it, in the view's pixels, as Nation.xaml draws them.</summary>
    const double Pitch = 32;
    const double Start = 4;

    internal static void Attach(FrameworkElement content, ShipyardModel model)
    {
        if (content.FindName("RepairList") is not ItemsControl list || content.FindName("RepairDrop") is not Canvas drop)
        {
            Entry.Log.LogWarning("NATION: the repair list was not found; its rows can only be moved with their buttons.");
            return;
        }
        int from = -1;
        double startY = 0;
        bool dragging = false;
        var line = new Rectangle { Height = 2, Fill = new SolidColorBrush(ShipyardModel.Amber), Visibility = Visibility.Collapsed };
        drop.Children.Add(line);
        int At(double y) => (int)Math.Clamp(Math.Round(y / Pitch), 0, Math.Max(0, model.RepairRows.Count));
        void Reset()
        {
            (from, dragging) = (-1, false);
            line.Visibility = Visibility.Collapsed;
        }
        list.PreviewMouseLeftButtonDown += (s, e) =>
        {
            Reset();
            for (var at = e.Source as DependencyObject; at != null && at != list; at = VisualTreeHelper.GetParent(at as Visual))
            {
                if (at is Button) return;
                if (at is FrameworkElement { DataContext: ShipyardModel.RepairRow row })
                {
                    from = model.RepairRows.IndexOf(row);
                    startY = e.GetPosition(list).Y;
                    return;
                }
            }
        };
        list.PreviewMouseMove += (s, e) =>
        {
            if (from < 0) return;
            double y = e.GetPosition(list).Y;
            if (!dragging)
            {
                if (Math.Abs(y - startY) < Start) return;
                dragging = true;
                list.CaptureMouse();
            }
            line.Width = (float)Math.Max(10, list.ActualWidth);
            Canvas.SetTop(line, (float)(At(y) * Pitch - 3));
            line.Visibility = Visibility.Visible;
            e.Handled = true;
        };
        list.PreviewMouseLeftButtonUp += (s, e) =>
        {
            if (!dragging) { Reset(); return; }
            int to = At(e.GetPosition(list).Y);
            int was = from;
            list.ReleaseMouseCapture();
            Reset();
            // A drop below its own place lands one up, since the row leaves its old place first.
            if (to > was) to--;
            try { model.MoveRepair(was, to); }
            catch (Exception ex) { Entry.Log.LogError($"NATION, repair order: {ex}"); }
            e.Handled = true;
        };
        list.LostMouseCapture += (s, e) => { if (dragging) Reset(); };
    }
}
