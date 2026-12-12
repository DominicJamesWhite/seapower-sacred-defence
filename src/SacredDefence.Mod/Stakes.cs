using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>
/// The stakes in GOVERNMENT and SHIPYARD:
/// <list type="bullet">
/// <item>The deterrence bars, from Campaign.DeterrenceSeen: fleet risk, site risk and the two together, each with its
/// estimate's range, and a line across all three for the enemy's resolve. Shown to a defender in peace.</item>
/// <item>The escalation ladder in war: 4 marks, each with the daily pressure it adds and each side's marker. A click on a
/// higher rung asks in the game's own message box, which shows the pressure and the enemy sites opened.</item>
/// <item>The purchase preview in SHIPYARD: the unit under the pointer, or else the one chosen, as ghost pieces on the
/// deterrence bars, the enemy sites it would reach as figures, and as lines on the map: see NationMap.</item>
/// </list>
/// </summary>
public sealed partial class ShipyardModel
{
    /// <summary>The deterrence bars' width in the view's pixels.</summary>
    public const double GaugeWidth = 300;

    /// <summary>One deterrence bar: the range seen, the best guess, a ghost piece for a unit previewed, and the resolve line.</summary>
    public sealed class Gauge
    {
        public string Label { get; set; }
        public string Text { get; set; }
        public string Tip { get; set; }
        public double BandLeft { get; set; }
        public double BandWidth { get; set; }
        public double Guess { get; set; }
        public double GhostLeft { get; set; }
        public double GhostWidth { get; set; }
        public Visibility GhostVisibility { get; set; } = Visibility.Collapsed;
        public double Line { get; set; }
        public Visibility LineVisibility { get; set; } = Visibility.Visible;
        public Brush Fill { get; set; }
    }

    /// <summary>One mark of the ladder, top rung first.</summary>
    public sealed class RungMark
    {
        public string Text { get; set; }
        public string Name { get; set; }
        public string Pressure { get; set; }
        public string Tip { get; set; }
        public Visibility You { get; set; } = Visibility.Collapsed;
        public Visibility Enemy { get; set; } = Visibility.Collapsed;
        public Visibility Held { get; set; } = Visibility.Collapsed;
        public bool Enabled { get; set; }
        public ICommand Command { get; set; }
    }

    public List<Gauge> DeterrenceGauges { get; private set; } = new List<Gauge>();
    public Visibility DeterrenceVisibility { get; private set; } = Visibility.Collapsed;
    public List<RungMark> Rungs { get; private set; } = new List<RungMark>();
    public Visibility LadderVisibility { get; private set; } = Visibility.Collapsed;

    public List<Gauge> PreviewGauges { get; private set; } = new List<Gauge>();
    public List<Fact> PreviewFacts { get; private set; } = new List<Fact>();
    public string PreviewTitle { get; private set; } = "";
    public Visibility PreviewVisibility { get; private set; } = Visibility.Collapsed;
    public Visibility PreviewGaugeVisibility { get; private set; } = Visibility.Collapsed;

    static readonly SolidColorBrush FleetBrush = new SolidColorBrush(Color.FromRgb(0x4f, 0x9e, 0xe3)),
        SiteBrush = new SolidColorBrush(Color.FromRgb(0xe0, 0xa0, 0x30)), TotalBrush = new SolidColorBrush(Color.FromRgb(0xd7, 0xd7, 0xd7));

    // ---------- The deterrence bars ----------

    static string Range(double lo, double hi) => Campaign.Money(lo) == Campaign.Money(hi) ? Campaign.Money(lo) : $"{Campaign.Money(lo)}–{Campaign.Money(hi)}";

    /// <summary>The bars as seen, with ghost pieces for what a unit would add to fleet and site risk.</summary>
    static List<Gauge> Bars(Campaign c, double addFleet, double addSite)
    {
        var (fleet, site, resolve) = c.DeterrenceSeen();
        (double lo, double guess, double hi) total = (fleet.low + site.low, fleet.guess + site.guess, fleet.high + site.high);
        double top = Math.Max(1, Math.Max(total.hi + addFleet + addSite, resolve.high) * 1.1);
        double Px(double m) => Math.Clamp(m / top, 0, 1) * GaugeWidth;
        Gauge Bar(string label, (double lo, double guess, double hi) v, double add, Brush fill, string tip) => new Gauge
        {
            Label = label, Text = Range(v.lo, v.hi), Fill = fill,
            BandLeft = Px(v.lo), BandWidth = Math.Max(2, Px(v.hi) - Px(v.lo)), Guess = Px(v.guess),
            GhostLeft = Px(v.guess), GhostWidth = Math.Max(2, Px(v.guess + add) - Px(v.guess)),
            GhostVisibility = add > 0.05 ? Visibility.Visible : Visibility.Collapsed,
            Line = Px(resolve.guess),
            Tip = $"{tip}\nRANGE  {Range(v.lo, v.hi)}\nBEST GUESS  {Campaign.Money(v.guess)}" + (add > 0.05 ? $"\nADDED  +{Campaign.Money(add)}" : "")
                  + $"\nRESOLVE  {Campaign.Money(resolve.guess)}",
        };
        var bars = new List<Gauge>
        {
            Bar("FLEET RISK", fleet, addFleet, FleetBrush, "FLEET RISK"),
            Bar("SITE RISK", site, addSite, SiteBrush, "SITE RISK"),
            Bar("TOTAL", total, addFleet + addSite, TotalBrush, "FLEET RISK + SITE RISK"),
        };
        bars.Add(new Gauge
        {
            Label = "RESOLVE", Text = Range(resolve.low, resolve.high), Fill = new SolidColorBrush(Color.FromRgb(0xff, 0xff, 0xff)),
            BandLeft = Px(resolve.low), BandWidth = Math.Max(2, Px(resolve.high) - Px(resolve.low)), Guess = Px(resolve.guess), Line = Px(resolve.guess),
            Tip = $"RESOLVE\nRANGE  {Range(resolve.low, resolve.high)}\nBEST GUESS  {Campaign.Money(resolve.guess)}",
        });
        return bars;
    }

    // ---------- The ladder ----------

    static string PerDay(double share) => $"+{share * 100:0.0}%/d";

    void RefreshLadder(Campaign c)
    {
        bool defender = !c.PlayAttacker;
        DeterrenceVisibility = defender && c.Phase == Phase.Peace && c.Sites.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        DeterrenceGauges = DeterrenceVisibility == Visibility.Visible ? Bars(c, 0, 0) : new List<Gauge>();
        LadderVisibility = c.AtWar ? Visibility.Visible : Visibility.Collapsed;
        if (!c.AtWar) { Rungs = new List<RungMark>(); return; }
        int mine = c.RungOf(c.Human), theirs = c.RungOf(c.Computer);
        Rungs = Enumerable.Range(0, 4).Reverse().Select(r =>
        {
            bool up = r > mine, down = r == mine - 1 && c.Phase == Phase.Ceasefire;
            int opened = c.SitesOf(c.Computer).Count(s => s.Rung == r);
            int rung = r;
            return new RungMark
            {
                Text = $"{r}",
                Name = Campaign.RungNames[r].ToUpperInvariant(),
                Pressure = PerDay(Campaign.RungPressurePerDay(r)),
                Tip = $"RUNG {r}  {Campaign.RungNames[r].ToUpperInvariant()}\nPRESSURE  {PerDay(Campaign.RungPressurePerDay(r))}\nENEMY SITES  {opened}\nYOUR SITES  {c.SitesOf(c.Human).Count(s => s.Rung == r)}",
                You = r == mine ? Visibility.Visible : Visibility.Collapsed,
                Enemy = r == theirs ? Visibility.Visible : Visibility.Collapsed,
                Held = r <= Math.Max(mine, theirs) ? Visibility.Visible : Visibility.Collapsed,
                Enabled = up || down,
                Command = new DelegateCommand(_ => AskRung(rung)),
            };
        }).ToList();
    }

    /// <summary>The rung asked for while the game's message box would not open: a second click within a few seconds
    /// climbs.</summary>
    int askedRung = -1;
    float askedRungAt;

    /// <summary>Asks before a change of rung, in the game's own message box: the pressure it brings, and the sites it opens
    /// on each side. The deputy never changes the rung: only this does.</summary>
    void AskRung(int rung)
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        int now = c.RungOf(c.Human);
        int top = Math.Max(rung, c.RungOf(c.Computer));
        var opened = c.SitesOf(c.Computer).Where(s => s.Rung <= rung && s.Rung > now).OrderByDescending(s => s.Value).ToList();
        var exposed = c.SitesOf(c.Human).Where(s => s.Rung <= rung && s.Rung > c.RungOf(c.Computer)).ToList();
        var lines = new List<string>
        {
            $"RUNG {rung}  {Campaign.RungNames[rung].ToUpperInvariant()}",
            "",
            $"PRESSURE NOW  {PerDay(Campaign.RungPressurePerDay(c.TopRung))}",
            $"PRESSURE AFTER  {PerDay(Campaign.RungPressurePerDay(top))}",
        };
        if (rung > now)
        {
            lines.Add($"ENEMY SITES OPENED  {opened.Count}  {Campaign.Money(opened.Sum(s => s.Value))}");
            lines.AddRange(opened.Take(8).Select(s => $"    {s.Name}"));
            lines.Add($"YOUR SITES OPEN TO A REPLY  {exposed.Count}  {Campaign.Money(exposed.Sum(s => s.Value))}");
        }
        string line = $"rung {rung}";
        if (MenuButton.GameAsk(MainGameView.Instance, string.Join("\n", lines), () => Say(line))) return;
        if (askedRung == rung && UnityEngine.Time.realtimeSinceStartup - askedRungAt < 5f)
        {
            askedRung = -1;
            Say(line);
            return;
        }
        (askedRung, askedRungAt) = (rung, UnityEngine.Time.realtimeSinceStartup);
        Show($"RUNG {rung}: PRESS AGAIN");
    }

    // ---------- The purchase preview ----------

    Item hovered;
    readonly Dictionary<string, (double fleet, double site)> added = new Dictionary<string, (double, double)>();

    /// <summary>The unit previewed: the one under the pointer, or else the one chosen.</summary>
    internal Item PreviewItem
    {
        get
        {
            if (hovered != null) return hovered;
            if (!showingOffer) return selected;
            return Session.Commands?.Campaign?.Offers.FirstOrDefault(o => o.Id == selectedOffer)?.Item;
        }
    }

    /// <summary>The pointer moved onto a unit's row, or off them all.</summary>
    internal void Hover(Item item)
    {
        if (item == hovered) return;
        hovered = item;
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        ShowPreview(c);
        NationMap.Redraw();
    }

    void RefreshPreview(Campaign c)
    {
        added.Clear();
        ShowPreview(c);
    }

    void ShowPreview(Campaign c)
    {
        var item = PreviewItem;
        PreviewVisibility = item != null && c.Sites.Count > 0 && !item.IsMinefield ? Visibility.Visible : Visibility.Collapsed;
        bool bars = PreviewVisibility == Visibility.Visible && !c.PlayAttacker && c.Phase == Phase.Peace;
        PreviewGaugeVisibility = bars ? Visibility.Visible : Visibility.Collapsed;
        if (PreviewVisibility == Visibility.Visible)
        {
            // An aircraft is bought by the number chosen; anything else one at a time.
            int count = item == selected && item.IsAircraft ? quantity : 1;
            string key = $"{item.Key}×{count}";
            if (!added.TryGetValue(key, out var add)) added[key] = add = bars ? c.DeterrenceAdded(item, count) : (0, 0);
            var reach = c.SitesReachedBy(item);
            PreviewTitle = $"{Names.ShortClass(item)}{(count > 1 ? $" ×{count}" : "")}";
            PreviewGauges = bars ? Bars(c, add.fleet, add.site) : new List<Gauge>();
            PreviewFacts = new List<Fact>
            {
                new Fact { Label = "ENEMY SITES IN REACH", Value = $"{reach.Count}", Tip = reach.Count == 0 ? null : string.Join("\n", reach.Select(s => $"{s.Name}  {Campaign.Money(s.Value)}")) },
            };
            if (bars)
            {
                PreviewFacts.Insert(0, new Fact { Label = "FLEET RISK", Value = $"+{Campaign.Money(add.fleet)}" });
                PreviewFacts.Insert(1, new Fact { Label = "SITE RISK", Value = $"+{Campaign.Money(add.site)}" });
            }
        }
        foreach (var name in new[] { nameof(PreviewGauges), nameof(PreviewFacts), nameof(PreviewTitle), nameof(PreviewVisibility), nameof(PreviewGaugeVisibility) })
            Changed(name);
    }
}
