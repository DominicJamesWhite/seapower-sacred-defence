using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// The new campaign's setup screen, shown in the game's menu in place of the main menu as the Survivors screen is: the
/// region, then the chosen region's map, then your role, your nation, both starting fleets and the alignment. NEXT makes the campaign and opens the
/// second page, CommissionScreen, where the player commissions their starting navy before it loads. The choices are kept while the game runs.
/// </summary>
public sealed class SetupScreen : Observable, IMenuSystemPage
{
    public object PreviousWindow { get; set; }
    public LanguageResourceHandler LanguageResourceHandler => Singleton<LanguageResourceHandler>.Instance;

    public List<RegionGroup> Regions { get; private set; }
    public string RegionName { get; private set; }
    public string RegionKind { get; private set; }
    public ImageSource Map { get; private set; }
    public List<SetupFact> Facts { get; private set; }
    public List<OpponentRow> Roles { get; private set; }
    public List<NationCard> Nations { get; private set; }
    public string NationHeading { get; private set; }
    public string OpponentHeading { get; private set; }
    public List<OpponentRow> Opponents { get; private set; }
    /// <summary>The starting fleets the player may choose for themselves, and for the opponent.</summary>
    public List<FleetTab> YourFleets { get; private set; }
    public List<FleetTab> OpponentFleets { get; private set; }
    public List<AlignmentRow> Alignments { get; private set; }
    /// <summary>The opponent's doctrines for the dropdown: Random first, then every doctrine, with the navy it is based on.
    /// Doctrines with weak sources say so.</summary>
    public List<string> Doctrines { get; private set; }
    /// <summary>The dropdown's choice: 0 for Random.</summary>
    public int DoctrineIndex
    {
        get => doctrine == null ? 0 : Math.Max(0, DoctrineNames().IndexOf(doctrine) + 1);
        set => doctrine = value <= 0 ? null : DoctrineNames().ElementAtOrDefault(value - 1);
    }
    /// <summary>Whether classes that were never built, such as the Orel carrier, are in the campaign.</summary>
    public bool WhatIf { get => whatIf; set => whatIf = value; }
    /// <summary>Whether the computer plays both sides, for the player to watch. The player's side is then the defender.</summary>
    public bool Watch { get => watch; set => watch = value; }
    public List<DefconTab> Tensions { get; private set; }
    /// <summary>Only a defender chooses the starting tension: an attacker starts the war when they choose.</summary>
    public Visibility TensionVisibility => attack ? Visibility.Collapsed : Visibility.Visible;
    public string Message { get; private set; } = "";
    public string StartText => starting ? "LOADING..." : "NEXT";

    public ICommand BackCommand { get; }
    public ICommand StartCommand { get; }

    /// <summary>The choices last made, kept while the game runs.</summary>
    static string region = "Strait of Hormuz";
    /// <summary>Whether the defender's coast is side A, whichever role the player takes.</summary>
    static bool playerIsA;
    static bool attack;
    static bool whatIf, watch;
    /// <summary>The player's starting fleet and the opponent's, in millions.</summary>
    static double yourFleet = 1500, opponentFleet = 6000;
    static int defcon = 6;
    static Alignment alignment = Alignment.NonAligned;
    static Opponent opponent = Opponent.Neighbour;
    /// <summary>The opponent's doctrine by name, or null for one drawn.</summary>
    static string doctrine;
    static readonly Dictionary<string, ImageSource> maps = new Dictionary<string, ImageSource>();

    object fallback;
    bool starting;

    static readonly (string kind, string heading)[] Kinds =
    {
        ("chokepoint", "Chokepoints"), ("trade", "Trade routes"), ("archipelago", "Archipelagos"), ("flashpoint", "Flashpoints"),
    };

    SetupScreen()
    {
        BackCommand = new DelegateCommand(_ =>
        {
            var menu = Singleton<MenuSystemViewModel>.Instance;
            menu.CurrentWindow = PreviousWindow ?? fallback;
        });
        StartCommand = new DelegateCommand(_ => !starting, _ => Start());
        Refresh();
    }

    internal static void Show()
    {
        var menu = Singleton<MenuSystemViewModel>.Instance;
        var screen = new SetupScreen { fallback = menu.CurrentWindow };
        menu.CurrentWindow = new UserControl { Content = Views.Load("SetupScreen.xaml"), DataContext = screen };
    }

    static PlaceCells Place => PlaceData.All.FirstOrDefault(p => p.Name == region) ?? PlaceData.All[0];

    void Start()
    {
        try
        {
            starting = true;
            Changed(nameof(StartText));
            ((DelegateCommand)StartCommand).RaiseCanExecuteChanged();
            // Watched, the computer plays the defender for the player, whichever role is chosen.
            bool attacks = attack && !watch;
            Session.New(new Scenario { Theatre = Place.Name, PlayerIsA = playerIsA, Alignment = alignment, Opponent = opponent, PlayAttacker = attacks, Doctrine = doctrine, WhatIf = whatIf, Spectate = watch }
                .WithStartingFleets(attacks ? opponentFleet : yourFleet, attacks ? yourFleet : opponentFleet).WithDefcon(defcon));
            // The second page, where the player commissions their starting navy, then loads the campaign.
            starting = false;
            Changed(nameof(StartText));
            ((DelegateCommand)StartCommand).RaiseCanExecuteChanged();
            CommissionScreen.Show(Session.Commands.Campaign, Singleton<MenuSystemViewModel>.Instance.CurrentWindow);
        }
        catch (Exception e)
        {
            starting = false;
            Entry.Log.LogError($"Campaign: {e}");
            Message = $"The campaign did not start: {e.Message}";
            Changed(nameof(Message));
            Changed(nameof(StartText));
            ((DelegateCommand)StartCommand).RaiseCanExecuteChanged();
        }
    }

    void Choose(Action change)
    {
        change();
        Refresh();
    }

    void Refresh()
    {
        var place = Place;
        Regions = Kinds.Select(k => new RegionGroup(k.heading, PlaceData.All.Where(p => p.Kind == k.kind)
            .Select(p => new RegionRow(p, p.Name == place.Name, () => Choose(() => region = p.Name))).ToList()))
            .Where(g => g.Rows.Count > 0).ToList();
        RegionName = place.Name;
        RegionKind = Kinds.FirstOrDefault(k => k.kind == place.Kind).heading?.TrimEnd('s') ?? "";
        // The map shows the player's own coast in light grey: an attacker's is the facing one.
        Map = MapOf(place, attack ? !playerIsA : playerIsA);
        Facts = new List<SetupFact>
        {
            new SetupFact("Disputed", place.Disputed.Length > 0 ? string.Join(", ", place.Disputed.Select(d => d.Name)) : "None"),
            new SetupFact("Sea areas", place.Cells.Length.ToString(CultureInfo.InvariantCulture)),
        };
        Roles = new List<OpponentRow>
        {
            new OpponentRow("Defend", "The smaller nation", null, new List<string>
            {
                "You defend your coast against a larger opponent.",
                "It attacks when it judges the war worth the cost.",
            }, !attack, () => Choose(() => attack = false)),
            new OpponentRow("Attack", "The larger side", null, new List<string>
            {
                "You build the larger force and declare the war.",
                "The computer buys and fights for the smaller nation.",
            }, attack, () => Choose(() => attack = true)),
        };
        var powers = Campaign.DistantChoices(place, alignment, attack);
        if (powers.Count == 0) opponent = Opponent.Neighbour;
        bool distant = opponent == Opponent.DistantPower;
        // A defender picks their own coast. An attacker picks the facing coast: their own, or their host's.
        string defenderState = attack ? "Opponent" : "You", attackerState = attack && !distant ? "You" : distant ? "Host" : "Opponent";
        Nations = new List<NationCard>
        {
            new NationCard(place.ANation, place.AFlag, place.APorts, place.AAirfields, playerIsA != attack, playerIsA ? defenderState : attackerState,
                () => Choose(() => playerIsA = !attack)),
            new NationCard(place.BNation, place.BFlag, place.BPorts, place.BAirfields, playerIsA == attack, playerIsA ? attackerState : defenderState,
                () => Choose(() => playerIsA = attack)),
        };
        NationHeading = attack && distant ? "Your host" : "Your nation";
        OpponentHeading = attack ? "You play" : "Opponent";
        string facing = playerIsA ? place.BNation : place.ANation;
        Opponents = new List<OpponentRow>
        {
            new OpponentRow(facing, "Neighbour", playerIsA ? place.BFlag : place.AFlag, new List<string> { $"{facing} fights from its own ports and air bases." },
                opponent == Opponent.Neighbour, () => Choose(() => opponent = Opponent.Neighbour)),
        };
        if (powers.Count > 0)
        {
            var named = powers.Select(h => PlaceData.Powers.First(p => p.Bloc == h.Bloc)).ToList();
            Opponents.Add(new OpponentRow(string.Join(" or ", named.Select(p => p.Name)), $"Distant power, hosted by {facing}",
                powers.Count == 1 ? named[0].Flag : null,
                powers.Select((h, i) => FormattableString.Invariant(
                    $"{named[i].Name}: from {h.Name}, {h.Nm:N0} nm, {Campaign.PassageDaysFor(h.Nm)} days")).ToList(),
                opponent == Opponent.DistantPower, () => Choose(() => opponent = Opponent.DistantPower)));
        }
        YourFleets = StartingFleet.Values.Select(v => new FleetTab(v, v == yourFleet, () => Choose(() => yourFleet = v))).ToList();
        OpponentFleets = StartingFleet.Values.Select(v => new FleetTab(v, v == opponentFleet, () => Choose(() => opponentFleet = v))).ToList();
        Alignments = new[] { Alignment.NonAligned, Alignment.West, Alignment.East }
            .Select(a => new AlignmentRow(a, a == alignment, () => Choose(() => alignment = a))).ToList();
        Tensions = Enumerable.Range(1, Scenario.DefconTimings.Length - 1).Reverse().Select(level =>
        {
            var t = Scenario.DefconTimings[level];
            var effects = t.toHours > 0
                ? new List<string> { $"War starts {Hours(t.fromHours, t.toHours)} in, whatever the odds" }
                : new List<string>
                {
                    $"Opponent's navy is ready {t.fromMonths} to {t.toMonths} months in",
                    "It attacks when it judges the war worth the cost",
                    $"It attacks within {Months(t.latestMonths)} of being ready, whatever the odds",
                };
            return new DefconTab(level, DefconNames[level - 1], effects, level == defcon, () => Choose(() => defcon = level));
        }).ToList();
        Doctrines = new[] { "Random" }.Concat(NavyDoctrine.All.Select(d => $"{d.Name} ({d.Basis}{(d.Weak ? ", weak sources" : "")})")).ToList();
        Message = "";
        foreach (var name in new[] { nameof(Doctrines), nameof(DoctrineIndex), nameof(Regions), nameof(RegionName), nameof(RegionKind), nameof(Map), nameof(Facts),
                     nameof(Roles), nameof(Nations), nameof(NationHeading), nameof(OpponentHeading), nameof(Opponents), nameof(YourFleets), nameof(OpponentFleets), nameof(Alignments), nameof(Tensions), nameof(TensionVisibility), nameof(Message) })
            Changed(name);
    }

    /// <summary>The names of the doctrines the computer may follow, on either side.</summary>
    static List<string> DoctrineNames() => NavyDoctrine.All.Select(d => d.Name).ToList();

    /// <summary>What each starting tension means, by its number less one.</summary>
    static readonly string[] DefconNames =
    {
        "War is hours away", "War is days away", "War is weeks away", "War is months away", "War is a year away",
        "War is a couple of years away",
    };

    /// <summary>A span of hours in the largest unit that fits the longer end: hours, days or weeks.</summary>
    static string Hours(int from, int to) => to <= 24 ? $"{from} to {to} hours"
        : to <= 168 ? $"{from / 24} to {to / 24} days"
        : $"{from / 168} to {to / 168} weeks";

    static string Months(int months) => months % 12 == 0
        ? (months == 12 ? "1 year" : $"{months / 12} years")
        : (months == 1 ? "1 month" : $"{months} months");

    internal static string Bn(double millions) => millions >= 950
        ? string.Format(CultureInfo.InvariantCulture, "${0:0.#}bn", millions / 1000)
        : string.Format(CultureInfo.InvariantCulture, "${0:0}m", millions);

    // The map's colours: the game's dark sea, its own land in the theatre's light grey, the opponent's in a dull red.
    static readonly Color32 Sea = new Color32(16, 24, 32, 255), Shelf = new Color32(26, 38, 50, 255),
        OwnLand = new Color32(150, 160, 160, 255), TheirLand = new Color32(120, 52, 46, 255), OtherLand = new Color32(70, 74, 76, 255),
        PortDot = new Color32(240, 240, 230, 255), LaneDot = new Color32(70, 110, 140, 255), DisputedDot = new Color32(230, 190, 70, 255);

    /// <summary>The region from its sea and land mask: your land light, the opponent's red, ports white, lanes blue and
    /// disputed land amber. Painted once for each region and side.</summary>
    static ImageSource MapOf(PlaceCells place, bool playerIsA)
    {
        string key = place.Name + "|" + playerIsA;
        if (maps.TryGetValue(key, out var made)) return made;
        int w = place.Mask.Max(r => r.Length), h = place.Mask.Length;
        int k = Math.Max(1, (int)Math.Ceiling(420.0 / Math.Max(w, h)));
        int tw = w * k, th = h * k;
        var pixels = new Color32[tw * th];
        char own = playerIsA ? 'A' : 'B', theirs = playerIsA ? 'B' : 'A';
        for (int y = 0; y < h; y++)
        {
            string row = place.Mask[y];
            for (int x = 0; x < w; x++)
            {
                char c = x < row.Length ? row[x] : '.';
                var colour = c == own ? OwnLand : c == theirs ? TheirLand : c == '#' ? OtherLand : c == '.' ? Sea : Shelf;
                for (int dy = 0; dy < k; dy++)
                    for (int dx = 0; dx < k; dx++)
                        pixels[(y * k + dy) * tw + x * k + dx] = colour;
            }
        }
        double kx = 111.32 * Math.Cos(place.Lat0 * Math.PI / 180), ky = 110.57;
        void Dot(double xKm, double yKm, Color32 colour, int radius)
        {
            int px = (int)(xKm / place.MaskKm * k), py = (int)(yKm / place.MaskKm * k);
            for (int dy = -radius; dy <= radius; dy++)
                for (int dx = -radius; dx <= radius; dx++)
                    if (dx * dx + dy * dy <= radius * radius && px + dx >= 0 && px + dx < tw && py + dy >= 0 && py + dy < th)
                        pixels[(py + dy) * tw + px + dx] = colour;
        }
        void Site(PlaceSite s, Color32 colour, int radius)
        {
            var cell = place.Cells[s.Cell];
            Dot(cell.X + (s.Lon - cell.Lon) * kx, cell.Y + (s.Lat - cell.Lat) * ky, colour, radius);
        }
        int r = Math.Max(2, tw / 140);
        foreach (int i in place.Lanes) Dot(place.Cells[i].X, place.Cells[i].Y, LaneDot, Math.Max(1, r / 2));
        foreach (var s in place.APorts.Concat(place.BPorts)) Site(s, PortDot, r);
        foreach (var s in place.Disputed) Site(s, DisputedDot, r);
        var texture = new Texture2D(tw, th, UnityEngine.TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave,
            name = "Region " + key,
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        return maps[key] = new TextureSource(texture);
    }

    static readonly Dictionary<string, TextureSource> flags = new Dictionary<string, TextureSource>();
    static readonly Dictionary<string, Texture2D> flagTextures = new Dictionary<string, Texture2D>();

    /// <summary>A flag from its bands: "h" or "v" for their direction, then each band's colour, as tools/nations.py
    /// writes them.</summary>
    internal static TextureSource FlagOf(string spec)
    {
        if (flags.TryGetValue(spec, out var made)) return made;
        return flags[spec] = new TextureSource(FlagTextureOf(spec));
    }

    /// <summary>A flag's picture, for a ship's mast.</summary>
    internal static Texture2D FlagTextureOf(string spec)
    {
        if (flagTextures.TryGetValue(spec, out var made)) return made;
        var parts = spec.Split(' ');
        bool across = parts[0] == "h";
        var bands = parts.Skip(1).Select(p => ColorUtility.TryParseHtmlString(p, out var c) ? (Color32)c : new Color32(128, 128, 128, 255)).ToArray();
        const int W = 60, H = 40;
        var pixels = new Color32[W * H];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                // Texture rows run bottom to top; bands are counted from the top.
                int band = across ? (H - 1 - y) * bands.Length / H : x * bands.Length / W;
                pixels[y * W + x] = bands[band];
            }
        var texture = new Texture2D(W, H, UnityEngine.TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave,
            name = "Flag " + spec,
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        return flagTextures[spec] = texture;
    }
}

/// <summary>The regions of one kind, under a heading.</summary>
public sealed class RegionGroup
{
    public string Heading { get; }
    public List<RegionRow> Rows { get; }
    internal RegionGroup(string heading, List<RegionRow> rows) { Heading = heading; Rows = rows; }
}

/// <summary>A region to fight in: its name and the two nations on its coasts.</summary>
public sealed class RegionRow
{
    public string Name { get; }
    public string Detail { get; }
    public bool Selected { get; }
    public ICommand Command { get; }

    internal RegionRow(PlaceCells place, bool selected, Action choose)
    {
        Name = place.Name;
        Detail = $"{place.ANation} and {place.BNation}";
        Selected = selected;
        Command = new DelegateCommand(_ => choose());
    }
}

/// <summary>A fact about the chosen region: a label and its value.</summary>
public sealed class SetupFact
{
    public string Label { get; }
    public string Value { get; }
    internal SetupFact(string label, string value) { Label = label; Value = value; }
}

/// <summary>A nation on one of the region's coasts: its flag and name, and its ports and air bases. The one chosen is yours.</summary>
public sealed class NationCard
{
    public string Name { get; }
    public ImageSource Flag { get; }
    public string Ports { get; }
    public string Airfields { get; }
    public string State { get; }
    public bool Selected { get; }
    public ICommand Command { get; }

    internal NationCard(string name, string flag, PlaceSite[] ports, PlaceSite[] airfields, bool selected, string other, Action choose)
    {
        Name = name;
        Flag = SetupScreen.FlagOf(flag);
        Ports = "Ports: " + string.Join(", ", ports.Select(p => p.Name));
        Airfields = "Air bases: " + string.Join(", ", airfields.Select(a => a.Name));
        State = selected ? "You" : other;
        Selected = selected;
        Command = new DelegateCommand(_ => choose());
    }
}

/// <summary>Who to fight: the neighbour on the facing coast, or a distant power that uses that coast as its host. The
/// tooltip gives where a distant power sails from and how long it takes.</summary>
public sealed class OpponentRow
{
    public string Name { get; }
    public string Detail { get; }
    public ImageSource Flag { get; }
    public Visibility FlagVisibility => Flag != null ? Visibility.Visible : Visibility.Collapsed;
    public List<string> Effects { get; }
    public bool Selected { get; }
    public ICommand Command { get; }

    internal OpponentRow(string name, string detail, string flag, List<string> effects, bool selected, Action choose)
    {
        Name = name;
        Detail = detail;
        Flag = flag != null ? SetupScreen.FlagOf(flag) : null;
        Effects = effects;
        Selected = selected;
        Command = new DelegateCommand(_ => choose());
    }
}

/// <summary>A starting fleet to choose, in millions, with the yearly budget and crews that come with it.</summary>
public sealed class FleetTab
{
    public string Name { get; }
    public List<string> Effects { get; }
    public bool Selected { get; }
    public ICommand Command { get; }

    internal FleetTab(double fleet, bool selected, Action choose)
    {
        double budget = fleet * Scenario.BudgetPerFleetValue, pay = Tuning.PayLevelFor(fleet);
        Name = SetupScreen.Bn(fleet);
        Effects = new List<string>
        {
            $"Starting fleet {SetupScreen.Bn(fleet)}",
            $"Budget {SetupScreen.Bn(budget)} a year",
            FormattableString.Invariant($"About {budget / (Tuning.SpendPerPerson * pay) * Tuning.SeaGoingShare:N0} sea-going crew"),
            pay < 1 ? "A small country's wages" : "A rich country's wages",
        };
        Selected = selected;
        Command = new DelegateCommand(_ => choose());
    }
}

/// <summary>A starting tension: its DEFCON number, what it means, and when the opponent's navy is ready.</summary>
public sealed class DefconTab
{
    public string Number { get; }
    public string Name { get; }
    public List<string> Effects { get; }
    public bool Selected { get; }
    public ICommand Command { get; }

    internal DefconTab(int level, string name, List<string> effects, bool selected, Action choose)
    {
        Number = level.ToString(CultureInfo.InvariantCulture);
        Name = $"DEFCON {level}: {name}";
        Effects = effects;
        Selected = selected;
        Command = new DelegateCommand(_ => choose());
    }
}

/// <summary>A bloc to lean to: its name, the suppliers friendly to it, and those that refuse to sell.</summary>
public sealed class AlignmentRow
{
    public string Name { get; }
    public string Detail { get; }
    public bool Selected { get; }
    public ICommand Command { get; }

    internal AlignmentRow(Alignment alignment, bool selected, Action choose)
    {
        Name = alignment == Alignment.NonAligned ? "Non-aligned" : alignment.ToString();
        var refuse = Suppliers.All.Where(s => Suppliers.StartingRelation(alignment, s) < Tuning.RefuseBelow).ToList();
        Detail = refuse.Count == 0 ? "Every supplier sells" : "Refuses to sell: " + string.Join(", ", refuse);
        Selected = selected;
        Command = new DelegateCommand(_ => choose());
    }
}
