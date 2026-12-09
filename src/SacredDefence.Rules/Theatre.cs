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
    /// <summary>The areas a ship can sail to in a day.</summary>
    public List<int> Links = new List<int>();
    /// <summary>Whether the defender's coast or islands border it, so its shore sites can stand there.</summary>
    public bool DefenderCoast;
    /// <summary>Width across the route ships take through it, in km, and typical depth, in metres. From the real place it is based on.</summary>
    public double WidthKm, DepthM;
    /// <summary>Whether the defender's trade passes through it.</summary>
    public bool Trade;
    /// <summary>A friendly foreign port: the player's ships may refuel and rearm there, and aircraft fly from it, while its
    /// owner grants basing rights.</summary>
    public bool Foreign;
}

/// <summary>
/// The sea areas a war is fought over. Ships sail one area a day along the links between areas. Aircraft reach any area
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
    /// day, by month from January. Zero unless the map sets them.</summary>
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
    public static readonly Func<Theatre>[] All = { Strait, Islands, DistantIslands };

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

    /// <summary>Days of sailing from one area to another.</summary>
    public int Steps(int from, int to) => from == to ? 0 : Route(from, to) is var r && r.Count > 0 ? r.Count : 1000;

    /// <summary>The next area on the shortest route from one area towards another.</summary>
    public int Towards(int from, int to)
    {
        var route = Route(from, to);
        return route.Count == 0 ? from : route[0];
    }

    /// <summary>The areas passed through on the shortest route, not counting the start.</summary>
    List<int> Route(int from, int to)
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

    public bool IsPort(int area) => area == AttackerPort || area == DefenderPort || area == ForeignBase;

    /// <summary>Areas where the defender's shore sites can stand: those its coast or islands border.</summary>
    public bool IsDefenderCoast(int area) => Areas[area].DefenderCoast;

    /// <summary>The area next to the defender's port on the way to the objective: where its ships wait in reserve.</summary>
    public int DefenderWaters => Towards(DefenderPort, Objective);
}
