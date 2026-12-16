using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>One area of sea on a theatre's map.</summary>
public class Area
{
    public string Name;
    /// <summary>The middle of the area, in km from the map's corner.</summary>
    public double X, Y;
    /// <summary>The areas next to it. On a real map they are 8 to 50 km away, an hour or two's sailing; on a map made by hand,
    /// about a day's.</summary>
    public List<int> Links = new List<int>();
    /// <summary>Whether the defender's coast or islands border it, so its shore sites can stand there, and the same for the
    /// attacker's.</summary>
    public bool DefenderCoast, AttackerCoast;
    /// <summary>Width across the route ships take through it, in km, and typical depth, in metres. From the real place it is based on.</summary>
    public double WidthKm, DepthM;
    /// <summary>Whether the defender's trade passes through it.</summary>
    public bool Trade;
    /// <summary>A friendly foreign port: the player's ships may refuel and rearm there, and aircraft fly from it, while its
    /// owner grants basing rights.</summary>
    public bool Foreign;
}

/// <summary>
/// The sea areas a war is fought over. Ships sail along the links between areas. Aircraft reach any area
/// whose middle is within their radius. Positions and links are modelling choices for each map, sized on real places.
/// </summary>
public class Theatre
{
    public string Name;
    public List<Area> Areas = new List<Area>();
    /// <summary>The attacker's port, the defender's port, and the area the attacker's war aim turns on.</summary>
    public int AttackerPort, DefenderPort, Objective;
    /// <summary>What the objective is, in a few words for the player.</summary>
    public string Aim;
    /// <summary>The plans an attacker can follow here.</summary>
    public Plan[] Plans;

    public string[] Zones => Areas.Select(a => a.Name).ToArray();

    /// <summary>The area that stands for ships on a long passage between two areas, or -1 if the map has none. It is linked to
    /// nothing, and no one fights, searches or strikes there.</summary>
    public int Passage = -1;
    /// <summary>For a distant power: its home base, the days its ships take to sail from there, and the area their passage
    /// ends in. The home is off the map. EntryArea is -1 when the opponent is a neighbour.</summary>
    public string DistantHome;
    public int PassageDays, EntryArea = -1;
    /// <summary>A friendly foreign port, or -1 if the map has none.</summary>
    public int ForeignBase = -1;
    /// <summary>Days of sailing on links longer than one day.</summary>
    readonly Dictionary<(int, int), int> linkDays = new Dictionary<(int, int), int>();

    /// <summary>Days to sail from one area to the next on a link.</summary>
    public int DaysBetween(int a, int b) => linkDays.TryGetValue((a, b), out var d) ? d : 1;

    /// <summary>Areas where ships can be found and fought: every area except the passage.</summary>
    public bool IsSea(int area) => area != Passage;
    public IEnumerable<int> SeaAreas => Enumerable.Range(0, Areas.Count).Where(IsSea);

    /// <summary>Chance of rough seas (sea state 6 or worse, waves over 4 m) and of severe seas (7 or worse, over 6 m) on a
    /// day, by month from January. A real place takes them from SeaStateData; zero unless set.</summary>
    public double[] RoughChance = new double[12], SevereChance = new double[12];

    public (double rough, double severe) RoughSeas(int month) => (RoughChance[month], SevereChance[month]);

    /// <summary>Sets the chances of rough and severe seas by southern-hemisphere season: summer December to February,
    /// autumn March to May, winter June to August, spring September to November.</summary>
    void SouthernSeasons(double[] rough, double[] severe)
    {
        int[] season = { 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3, 0 };
        for (int m = 0; m < 12; m++)
        {
            RoughChance[m] = rough[season[m]];
            SevereChance[m] = severe[season[m]];
        }
    }

    /// <summary>All the maps, for a campaign to choose from.</summary>
    public static readonly Func<Theatre>[] All = { Hormuz, Islands, DistantIslands };

    /// <summary>The cells of the real place a theatre is drawn from, or null for a map made by hand.</summary>
    public PlaceCells Place;

    Navigation nav;

    /// <summary>Routes round the land of a real place, from Sea Power's own terrain; null for a theatre with no real map.</summary>
    public Navigation Nav() => nav ??= Place?.Mask != null ? new Navigation(Place) : null;

    /// <summary>Where a number of ships wait at a point, one to a clear sea square: see Navigation.Berths. A theatre with
    /// no real map puts them all at the point.</summary>
    public List<(double x, double y)> Berths(double x, double y, int count, HashSet<(double x, double y)> taken = null) =>
        Nav()?.Berths(x, y, count, taken) ?? Enumerable.Repeat((x, y), count).ToList();
    /// <summary>What the objective is called in messages, such as "the shipping lane".</summary>
    public string ObjectiveName;
    /// <summary>Every cell the objective covers: for a lane, all of it. The single Objective cell is where the enemy aims.</summary>
    public List<int> ObjectiveAreas = new List<int>();

    /// <summary>The Strait of Hormuz, cut into hexagons of sea from Sea Power's own depths by tools/places.py.</summary>
    public static Theatre Hormuz() => FromPlace(PlaceData.All.First(p => p.Name == "Strait of Hormuz").For(playerIsA: false));

    /// <summary>A theatre by name: a real place, with the player on side A's coast or side B's, or one of the maps made
    /// by hand. Null if there is none of that name.</summary>
    public static Theatre Named(string name, bool playerIsA)
    {
        var place = PlaceData.All.FirstOrDefault(p => p.Name == name);
        if (place != null) return FromPlace(place.For(playerIsA));
        return All.Select(make => make()).FirstOrDefault(t => t.Name == name);
    }

    /// <summary>The area of a disputed place: its own, or if a home port shares that, the nearest area that is no port. A
    /// landing there has to put to sea, and a fleet can tell a landing from ships in harbour.</summary>
    int OutOfPort(PlaceSite site)
    {
        if (!IsPort(site.Cell)) return site.Cell;
        double across = Math.Cos(site.Lat * Math.PI / 180);
        double Far(int a) => Math.Pow(Place.Cells[a].Lat - site.Lat, 2) + Math.Pow((Place.Cells[a].Lon - site.Lon) * across, 2);
        return Enumerable.Range(0, Areas.Count).Where(a => !IsPort(a) && Steps(site.Cell, a) < 1000).OrderBy(Far).ThenBy(a => a).DefaultIfEmpty(site.Cell).First();
    }

    /// <summary>The names of every real place a campaign can be fought in.</summary>
    public static IEnumerable<string> Places => PlaceData.All.Select(p => p.Name);

    /// <summary>
    /// A theatre from a real place. Each cell is an area. The attacker's and defender's ports are the cells nearest their
    /// first ports. A shipping lane, if there is one, carries the defender's trade, and the enemy aims to close it where it
    /// can best be held: the lane cell that lies most nearly between the two ports, and among those the narrowest. Disputed
    /// land, if there is any, makes a landing possible. A strike is always possible.
    /// </summary>
    public static Theatre FromPlace(PlaceCells place)
    {
        var t = new Theatre { Name = place.Name, Place = place };
        if (SeaStateData.ByPlace.TryGetValue(place.Name, out var seas))
            for (int m = 0; m < 12; m++) (t.RoughChance[m], t.SevereChance[m]) = seas[m];
        foreach (var c in place.Cells)
            t.Areas.Add(new Area { Name = c.Name, X = c.X, Y = c.Y, WidthKm = place.CellKm, DepthM = c.DepthM, DefenderCoast = c.DefenderCoast, AttackerCoast = c.AttackerCoast });
        for (int i = 0; i < place.Cells.Length; i++)
            foreach (int j in place.Cells[i].Links)
                if (!t.Areas[i].Links.Contains(j)) t.Areas[i].Links.Add(j);
        t.AttackerPort = place.AttackerPorts[0].Cell;
        t.DefenderPort = place.DefenderPorts[0].Cell;
        t.Areas[t.DefenderPort].DefenderCoast = true;
        foreach (int lane in place.Lanes) t.Areas[lane].Trade = true;
        t.Areas[t.DefenderPort].Trade = true;
        var plans = new List<Plan>();
        if (place.Disputed.Length > 0)
        {
            plans.Add(Plan.Land);
            t.Objective = t.OutOfPort(place.Disputed[0]);
            t.ObjectiveName = place.Disputed[0].Name;
            t.ObjectiveAreas = place.Disputed.Select(d => d.Cell).Distinct().ToList();
        }
        else if (place.Lanes.Length > 0)
        {
            plans.Add(Plan.Blockade);
            t.Objective = place.Lanes.Where(i => !t.IsPort(i)).DefaultIfEmpty(place.Lanes[0])
                .OrderBy(i => t.Steps(i, t.AttackerPort) + t.Steps(i, t.DefenderPort))
                .ThenBy(i => t.Areas[i].Links.Count)
                .First();
            t.ObjectiveName = "the shipping lane";
            t.ObjectiveAreas = place.Lanes.ToList();
        }
        else t.Objective = t.DefenderPort;
        plans.Add(Plan.Strike);
        t.Plans = plans.ToArray();
        t.Aim = t.ObjectiveName ?? "your coast";
        return t;
    }

    /// <summary>What the objective is called in messages.</summary>
    public string ObjectiveLabel => ObjectiveName ?? InText(Objective);

    /// <summary>An area's name inside a sentence: a grid reference as it is, a name made by hand in lower case.</summary>
    public string InText(int area) => Place != null ? Areas[area].Name : Areas[area].Name.ToLowerInvariant();

    /// <summary>Where a side's new shore sites go: its coast cell nearest the objective, or its port.</summary>
    public int ShoreSiteArea(bool defender) => Enumerable.Range(0, Areas.Count).Where(a => IsCoastOf(defender, a))
        .OrderBy(a => Steps(a, Objective)).DefaultIfEmpty(defender ? DefenderPort : AttackerPort).First();

    /// <summary>
    /// A strait between two coasts, about the size of the Strait of Hormuz: 400 km from port to port.
    /// The attacker blockades the strait, through which the defender's trade passes, or strikes.
    /// Widths and depths are choices for this map, based on Hormuz (tools/research/mines.md): a shallow sea on the enemy's
    /// side, like the Gulf; a strait 40 km wide and 60 to 100 m deep; deep water on yours, like the Gulf of Oman.
    /// The seas are the Gulf's: the highest waves found in the sources are about 2 m, below rough seas, so the weather never
    /// stops a fight here (tools/research/limits-other.md).
    /// </summary>
    public static Theatre Strait()
    {
        var t = new Theatre { Name = "A strait", Aim = "control of the strait", Plans = new[] { Plan.Blockade, Plan.Strike } };
        t.Add("The enemy's port", 0, 0, width: 10, depth: 20);
        t.Add("Off the enemy's coast", 100, 0, width: 150, depth: 50);
        t.Add("The strait", 200, 0, width: 40, depth: 80, defenderCoast: true, trade: true);
        t.Add("Off your coast", 300, 0, width: 150, depth: 2000, defenderCoast: true, trade: true);
        t.Add("Your port", 400, 0, width: 10, depth: 20, defenderCoast: true, trade: true);
        t.Link(0, 1); t.Link(1, 2); t.Link(2, 3); t.Link(3, 4);
        (t.AttackerPort, t.DefenderPort, t.Objective) = (0, 4, 2);
        return t;
    }

    /// <summary>
    /// A disputed group of islands that you hold, nearer the enemy's coast than yours, as the Falklands and the Paracels were.
    /// The enemy's aircraft reach the islands more easily than yours. The attacker lands on them, blockades them, or strikes.
    /// Widths and depths are choices for this map, based on the Falklands (tools/research/mines.md): a shelf about 100 m
    /// deep off the enemy's coast and around the islands, deep ocean between, and a shelf off your own coast.
    /// Your trade uses your own coast. The islands' few supply ships are not counted as trade.
    /// The seas are the Falklands': waves over 4 m 8% of the time in summer and 22% in winter, from a 2015 drilling study's
    /// wave model south-east of the islands (tools/research/limits-other.md).
    /// </summary>
    public static Theatre Islands()
    {
        var t = new Theatre { Name = "Disputed islands", Aim = "the islands", Plans = new[] { Plan.Land, Plan.Blockade, Plan.Strike } };
        t.Add("The enemy's port", 0, 0, width: 10, depth: 20);
        t.Add("Off the enemy's coast", 120, 0, width: 200, depth: 100);
        t.Add("The islands", 300, 100, width: 60, depth: 100, defenderCoast: true);
        t.Add("Open sea", 450, 0, width: 300, depth: 3000);
        t.Add("Off your coast", 650, 0, width: 150, depth: 100, defenderCoast: true, trade: true);
        t.Add("Your port", 750, 0, width: 10, depth: 20, defenderCoast: true, trade: true);
        t.Link(0, 1); t.Link(1, 2); t.Link(1, 3); t.Link(2, 3); t.Link(3, 4); t.Link(4, 5);
        (t.AttackerPort, t.DefenderPort, t.Objective) = (0, 5, 2);
        t.SouthernSeasons(new[] { 0.083, 0.168, 0.215, 0.169 }, new[] { 0.011, 0.026, 0.035, 0.029 });
        return t;
    }

    /// <summary>
    /// Islands you hold on the far side of the world, near the enemy's coast, as the Falklands were for Britain. Your home
    /// port is about 20 days' sailing away, by way of a friendly foreign island base, as Ascension was. The base lies 3,300
    /// nautical miles from the islands and 3,700 from home (tools/research/logistics.md): 9 and 10 days at 15 knots, the
    /// passage speed chosen here. Ships with too little fuel for a passage need a supply ship with them. Your aircraft reach
    /// the islands only from carriers, or from an airbase bought on the islands themselves.
    /// The seas are the Falklands'.
    /// </summary>
    public static Theatre DistantIslands()
    {
        var t = new Theatre { Name = "Distant islands", Aim = "the islands", Plans = new[] { Plan.Land, Plan.Blockade, Plan.Strike } };
        t.Add("The enemy's port", 0, 0, width: 10, depth: 20);
        t.Add("Off the enemy's coast", 120, 0, width: 200, depth: 100);
        t.Add("The islands", 300, 100, width: 60, depth: 100, defenderCoast: true);
        t.Add("Open sea", 450, 0, width: 300, depth: 3000);
        t.Add("The friendly island base", 6550, 0, width: 50, depth: 3000);
        t.Add("Off your coast", 13300, 0, width: 150, depth: 100, defenderCoast: true, trade: true);
        t.Add("Your port", 13400, 0, width: 10, depth: 20, defenderCoast: true, trade: true);
        t.Add("On passage", 0, -1000, width: 1000, depth: 4000);
        t.Link(0, 1); t.Link(1, 2); t.Link(1, 3); t.Link(2, 3);
        t.Link(3, 4, days: 9); t.Link(4, 5, days: 10); t.Link(5, 6);
        (t.AttackerPort, t.DefenderPort, t.Objective) = (0, 6, 2);
        (t.ForeignBase, t.Passage) = (4, 7);
        t.Areas[4].Foreign = true;
        t.SouthernSeasons(new[] { 0.083, 0.168, 0.215, 0.169 }, new[] { 0.011, 0.026, 0.035, 0.029 });
        return t;
    }

    void Add(string name, double x, double y, double width, double depth, bool defenderCoast = false, bool trade = false) =>
        Areas.Add(new Area { Name = name, X = x, Y = y, WidthKm = width, DepthM = depth, DefenderCoast = defenderCoast, Trade = trade });

    void Link(int a, int b, int days = 1)
    {
        Areas[a].Links.Add(b);
        Areas[b].Links.Add(a);
        if (days > 1) linkDays[(a, b)] = linkDays[(b, a)] = days;
    }

    /// <summary>Straight-line distance between the middles of two areas, in km.</summary>
    public double DistanceKm(int a, int b) =>
        Math.Sqrt(Math.Pow(Areas[a].X - Areas[b].X, 2) + Math.Pow(Areas[a].Y - Areas[b].Y, 2));

    /// <summary>Areas on the shortest route from one area to another, not counting the start; 1000 if there is no route.</summary>
    public int Steps(int from, int to) => from == to ? 0 : TowardsTable(to).steps[from] is var n && n > 0 ? n : 1000;

    /// <summary>The next area on the shortest route from one area towards another.</summary>
    public int Towards(int from, int to) => from == to ? from : TowardsTable(to).next[from];

    /// <summary>For each destination, the next area towards it and the areas left, from every area. Worked out once each, by
    /// a search outward from the destination: ships ask for their next area every ten minutes.</summary>
    readonly Dictionary<int, (int[] next, int[] steps)> towards = new Dictionary<int, (int[], int[])>();

    (int[] next, int[] steps) TowardsTable(int to)
    {
        if (towards.TryGetValue(to, out var table)) return table;
        int n = Areas.Count;
        var next = new int[n];
        var steps = new int[n];
        for (int i = 0; i < n; i++) { next[i] = i; steps[i] = -1; }
        steps[to] = 0;
        var queue = new Queue<int>();
        queue.Enqueue(to);
        while (queue.Count > 0)
        {
            int at = queue.Dequeue();
            foreach (int from in Areas[at].Links)
            {
                if (steps[from] >= 0) continue;
                steps[from] = steps[at] + 1;
                next[from] = at;
                queue.Enqueue(from);
            }
        }
        return towards[to] = (next, steps);
    }

    /// <summary>
    /// The narrowest stretch of sea a ship must cross going from one area to another, in km: the areas the same number of
    /// steps out from the start, as many steps as the end or fewer, their widths added. The narrowest of these rings is
    /// where a line of submarines can bar the way. The end's own width when the two are the same area or have no route.
    /// </summary>
    public double NarrowestKm(int from, int to)
    {
        var steps = TowardsTable(from).steps;
        int d = from == to ? 0 : steps[to];
        if (d <= 0) return Areas[to].WidthKm;
        double narrowest = double.PositiveInfinity;
        for (int k = 1; k <= d; k++)
        {
            double width = 0;
            for (int a = 0; a < Areas.Count; a++)
                if (steps[a] == k && IsSea(a)) width += Areas[a].WidthKm;
            narrowest = Math.Min(narrowest, width);
        }
        return narrowest;
    }

    /// <summary>The areas passed through on the shortest route, not counting the start.</summary>
    public List<int> Route(int from, int to)
    {
        var previous = new Dictionary<int, int> { [from] = -1 };
        var queue = new Queue<int>();
        queue.Enqueue(from);
        while (queue.Count > 0 && !previous.ContainsKey(to))
        {
            int at = queue.Dequeue();
            foreach (var next in Areas[at].Links.Where(n => !previous.ContainsKey(n)))
            {
                previous[next] = at;
                queue.Enqueue(next);
            }
        }
        var route = new List<int>();
        for (int at = to; at != from && previous.ContainsKey(at); at = previous[at]) route.Insert(0, at);
        return route;
    }

    /// <summary>A home port's harbour in km on the map: its berth slots, nearest the port first, and its anchorage, where
    /// ships rearm, with the anchorage's slots.</summary>
    public sealed class Harbour
    {
        public List<(double x, double y)> Berths, AnchorageSlots;
        public (double x, double y) Anchorage;
    }

    readonly Dictionary<int, Harbour> harbours = new Dictionary<int, Harbour>();
    /// <summary>Berth and anchorage slots the game's own terrain puts on land or in shallow water, in km: see
    /// DropShallowSlots.</summary>
    readonly List<(double x, double y)> shallowSlots = new List<(double x, double y)>();

    /// <summary>How near a slot must be to a dropped point to be dropped, in km: far less than the 0.93 km between slots.</summary>
    const double SlotMatchKm = 0.05;

    /// <summary>
    /// Leaves out of the home ports' harbours the berth and anchorage slots at some points, given by latitude and
    /// longitude. The berths come from the game's height tiles, but the game draws its terrain reprojected for each
    /// mission's map, and there some of them are on land. The mod finds those in the game's terrain and names them here.
    /// A harbour keeps all its slots of a kind if every one of them would go.
    /// </summary>
    public void DropShallowSlots(IEnumerable<(double lat, double lon)> points)
    {
        shallowSlots.AddRange(points.Select(p => KmOf(p.lat, p.lon)));
        harbours.Clear();
    }

    bool Shallow((double x, double y) slot) =>
        shallowSlots.Any(s => Math.Abs(s.x - slot.x) <= SlotMatchKm && Math.Abs(s.y - slot.y) <= SlotMatchKm);

    /// <summary>Some slots without those dropped as shallow, or all of them if every one is.</summary>
    List<(double x, double y)> Usable(IEnumerable<(double x, double y)> slots)
    {
        var all = slots.ToList();
        var kept = all.Where(s => !Shallow(s)).ToList();
        return kept.Count > 0 ? kept : all;
    }

    /// <summary>The harbour of the defender's or the attacker's home port, or null for any other area, a map made by
    /// hand, or a port with no berths in the data. Slots dropped as shallow are left out.</summary>
    public Harbour HarbourOf(int port)
    {
        if (Place == null || (port != DefenderPort && port != AttackerPort)) return null;
        if (harbours.TryGetValue(port, out var h)) return h;
        var data = port == DefenderPort ? Place.DefenderHarbour : Place.AttackerHarbour;
        h = data == null || data.Berths.Length == 0 || double.IsNaN(data.AnchorageLat) ? null : new Harbour
        {
            Berths = Usable(data.Berths.Select(b => KmOf(b.Lat, b.Lon))),
            AnchorageSlots = Usable(data.AnchorageSlots.Select(b => KmOf(b.Lat, b.Lon))),
            Anchorage = KmOf(data.AnchorageLat, data.AnchorageLon),
        };
        harbours[port] = h;
        return h;
    }

    /// <summary>Km east and north of the corner of a real place, per degree of longitude and latitude.</summary>
    (double kx, double ky) KmPerDegree => (111.32 * Math.Cos(Place.Lat0 * Math.PI / 180), 110.57);

    /// <summary>A point given by latitude and longitude, in km on the map of a real place.</summary>
    public (double x, double y) KmOf(double lat, double lon)
    {
        var (kx, ky) = KmPerDegree;
        var c = Place.Cells[0];
        return ((lon - c.Lon) * kx + c.X, (lat - c.Lat) * ky + c.Y);
    }

    /// <summary>Whether a point lies on the map of a real place: inside the box tools/places.py drew it in, which its sea
    /// and land mask covers from the south-west corner.</summary>
    public bool OnMap(double lat, double lon)
    {
        if (Place?.Mask == null || Place.Mask.Length == 0) return false;
        var (x, y) = KmOf(lat, lon);
        return x >= 0 && y >= 0 && x <= Place.Mask[0].Length * Place.MaskKm && y <= Place.Mask.Length * Place.MaskKm;
    }

    /// <summary>Whether a point in km is inside a real place's box.</summary>
    public bool OnMapKm(double x, double y) => Place?.Mask is { Length: > 0 } mask && x >= 0 && y >= 0 && x <= mask[0].Length * Place.MaskKm && y <= mask.Length * Place.MaskKm;

    /// <summary>A point in km on the map of a real place, as latitude and longitude.</summary>
    public (double lat, double lon) LatLonOf(double x, double y)
    {
        var (kx, ky) = KmPerDegree;
        var c = Place.Cells[0];
        return (c.Lat + (y - c.Y) / ky, c.Lon + (x - c.X) / kx);
    }

    /// <summary>Where a unit stands in an area when the rules put it there: a home port at the real port, anywhere else
    /// at the area's middle.</summary>
    public (double x, double y) Middle(int area)
    {
        if (Place != null && area == AttackerPort) return KmOf(Place.AttackerPorts[0].Lat, Place.AttackerPorts[0].Lon);
        if (Place != null && area == DefenderPort) return KmOf(Place.DefenderPorts[0].Lat, Place.DefenderPorts[0].Lon);
        return (Areas[area].X, Areas[area].Y);
    }

    /// <summary>The sea area whose middle is nearest a point, in km on the map.</summary>
    public int AreaAt(double x, double y)
    {
        int best = 0;
        double bestKm = double.MaxValue;
        for (int i = 0; i < Areas.Count; i++)
        {
            if (!IsSea(i)) continue;
            double km = (Areas[i].X - x) * (Areas[i].X - x) + (Areas[i].Y - y) * (Areas[i].Y - y);
            if (km < bestKm) (best, bestKm) = (i, km);
        }
        return best;
    }

    public bool IsPort(int area) => area == AttackerPort || area == DefenderPort || area == ForeignBase;

    /// <summary>Areas where the defender's shore sites can stand: those its coast or islands border.</summary>
    public bool IsDefenderCoast(int area) => Areas[area].DefenderCoast;

    /// <summary>Areas where the attacker's shore sites can stand: those its coast or islands border, and its port's.</summary>
    public bool IsAttackerCoast(int area) => Areas[area].AttackerCoast || area == AttackerPort;

    /// <summary>Areas where a side's shore sites can stand: the defender's, or the attacker's.</summary>
    public bool IsCoastOf(bool defender, int area) => defender ? IsDefenderCoast(area) : IsAttackerCoast(area);

    /// <summary>The area next to the defender's port on the way to the objective: where its ships wait in reserve.</summary>
    public int DefenderWaters => Towards(DefenderPort, Objective);
}
