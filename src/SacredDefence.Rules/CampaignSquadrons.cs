using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>Aircraft of one type that serve together from one air base or carrier.</summary>
public class Squadron
{
    public int Id;
    public Item Item;
    /// <summary>The game's name for it in the type's squadron file, such as Squadron3, which sets its markings.</summary>
    public string GameKey;
    /// <summary>Its name, such as VF-32 'Swordsmen'.</summary>
    public string Name;
    /// <summary>The Id of the air base it lives at, or 0 for none.</summary>
    public int HomeSite;
    /// <summary>The Id of the carrier it serves in, or 0 for one based ashore.</summary>
    public int Carrier;
}

/// <summary>
/// Each side's aircraft serve in squadrons, and each squadron has a home:
/// <list type="bullet">
/// <item>New aircraft fill up a squadron of their type that is short, then form new ones. Each takes the name and markings
/// of one of the game's own squadrons of the type, the two sides never the same one while there are enough.</item>
/// <item>A squadron ashore lives at one air base, chosen by its role (HomeFor). Squadrons of one type share a base, as a
/// wing does. No base gets more aircraft than the game's airfield holds, while another has room.</item>
/// <item>Its aircraft go home whenever they are on the ground and the base is in action.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    int nextSquadronId = 1;

    /// <summary>Aircraft in a full squadron: the type's sourced unit size, or Tuning's for its kind.</summary>
    public static int SquadronSize(Item i) => i.UnitSize > 0 ? i.UnitSize : i.Kind switch
    {
        "aew" or "ew" or "tanker" or "rescue" => Tuning.SupportSquadron,
        "helicopter" => Tuning.HelicopterSquadron,
        "patrol" => Tuning.PatrolSquadron,
        _ => i.IsLargeAircraft ? Tuning.BomberSquadron : Tuning.FighterSquadron,
    };

    /// <summary>The aircraft of a squadron, on the ground and in the air.</summary>
    public static IEnumerable<Unit> PlanesOf(Side side, Squadron s) => side.Afloat.Where(u => u.Squadron == s);

    /// <summary>Where a land-based aircraft's air base is, in km on the map, or null for none.</summary>
    public (double x, double y)? HomeOfPlane(Unit u)
    {
        if (u.CarrierId > 0 || u.AtSite == 0) return null;
        var b = SideOf(u).Afloat.FirstOrDefault(s => s.Id == u.AtSite);
        return b == null ? null : (b.X, b.Y);
    }

    /// <summary>Puts every aircraft in a squadron, and gives each squadron ashore a home.</summary>
    void FormSquadrons(Side side)
    {
        var planes = side.Afloat.Where(u => u.Item.IsAircraft).OrderBy(u => u.Id).ToList();
        // An aircraft that has joined or left a carrier leaves its old squadron.
        foreach (var u in planes.Where(u => u.Squadron != null && u.Squadron.Carrier != u.CarrierId)) u.Squadron = null;
        var strength = planes.Where(u => u.Squadron != null).GroupBy(u => u.Squadron).ToDictionary(g => g.Key, g => g.Count());
        side.Squadrons.RemoveAll(s => !strength.ContainsKey(s));
        var bases = side.Afloat.Where(b => b.Item.IsAirbase && !SiteAway(b)).ToList();
        foreach (var s in side.Squadrons.Where(s => s.Carrier == 0 && bases.All(b => b.Id != s.HomeSite)))
            s.HomeSite = HomeFor(side, s.Item, strength[s], bases, strength);

        var loose = planes.Where(u => u.Squadron == null).GroupBy(u => (u.Item, u.CarrierId)).ToList();
        // Fighters choose first, so they get the forward bases.
        foreach (var group in loose.OrderBy(g => g.Key.Item.Kind == "fighter" ? 0 : g.Key.Item.Kind == "strike" ? 1 : 2).ThenBy(g => g.Min(u => u.Id)))
        {
            var (item, carrier) = group.Key;
            int size = SquadronSize(item);
            var waiting = new Queue<Unit>(group.OrderBy(u => u.Id));
            foreach (var s in side.Squadrons.Where(s => s.Item == item && s.Carrier == carrier).OrderBy(s => s.Id))
                while (waiting.Count > 0 && strength[s] < size && (carrier > 0 || RoomAt(side, bases.FirstOrDefault(b => b.Id == s.HomeSite), strength) > 0))
                {
                    waiting.Dequeue().Squadron = s;
                    strength[s]++;
                }
            while (waiting.Count > 0)
            {
                int count = Math.Min(size, waiting.Count);
                var (key, name) = SquadronName(item);
                var s = new Squadron { Id = nextSquadronId++, Item = item, GameKey = key, Name = name, Carrier = carrier };
                if (carrier == 0) s.HomeSite = HomeFor(side, item, count, bases, strength);
                side.Squadrons.Add(s);
                strength[s] = count;
                for (int k = 0; k < count; k++) waiting.Dequeue().Squadron = s;
            }
        }
    }

    /// <summary>One of the game's squadrons of a type that neither side has yet, in the order of the game's file. Once all
    /// are taken, they are used again with a number.</summary>
    (string key, string name) SquadronName(Item item)
    {
        var all = Player.Squadrons.Concat(Neighbour.Squadrons).Where(s => s.Item.Key == item.Key).ToList();
        if (item.Squadrons.Count == 0) return (item.PlainSquadron, $"{Ordinal(all.Count + 1)} Squadron");
        for (int round = 1; ; round++)
            foreach (var (key, name) in item.Squadrons)
            {
                string called = round == 1 ? name : $"{name} ({round})";
                if (all.All(s => s.Name != called)) return (key, called);
            }
    }

    static string Ordinal(int n) => n + ((n / 10 % 10 == 1) ? "th" : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });

    /// <summary>How many more aircraft an air base holds beside the squadrons that live there.</summary>
    int RoomAt(Side side, Unit b, Dictionary<Squadron, int> strength) =>
        b == null ? 0 : b.Item.AirCapacity - side.Squadrons.Where(s => s.HomeSite == b.Id).Sum(s => strength.GetValueOrDefault(s));

    /// <summary>
    /// The air base a new squadron makes its home: one with room for all of it, by its role.
    /// <list type="bullet">
    /// <item><b>Fighters</b> go forward, towards the war's objective, different types at different bases.</item>
    /// <item><b>Strike aircraft</b> go further back, where they still reach the objective.</item>
    /// <item><b>Bombers,</b> and <b>patrol, radar and tanker aircraft,</b> go to the rear.</item>
    /// <item><b>Helicopters</b> go near the naval base.</item>
    /// <item>Up to Tuning.SquadronsPerWing squadrons of one type share a base.</item>
    /// <item>The fuller a base, the less it draws another squadron, so one raid does not catch a whole air arm.</item>
    /// </list>
    /// With no base that has room, the one with the most room left. 0 if the side has no base in action.
    /// </summary>
    int HomeFor(Side side, Item item, int count, List<Unit> bases, Dictionary<Squadron, int> strength)
    {
        var open = bases.Where(AirSiteWorks).ToList();
        if (open.Count == 0) open = bases;
        if (open.Count == 0) return 0;
        var roomy = open.Where(b => RoomAt(side, b, strength) >= count).ToList();
        if (roomy.Count == 0) return open.OrderByDescending(b => RoomAt(side, b, strength)).ThenBy(b => b.Id).First().Id;
        var (ox, oy) = Theatre.Middle(Theatre.Objective);
        var (nx, ny) = Theatre.Middle(HomePort(side));
        // From 0 for the farthest base from a point to 1 for the nearest.
        double Near(Unit b, double x, double y) =>
            open.Count < 2 ? 0.5 : open.Count(o => Apart(o.X, o.Y, x, y) > Apart(b.X, b.Y, x, y)) / (double)(open.Count - 1);
        static int Group(Item i) => i.Kind == "fighter" ? 0 : i.IsRotary ? 3 : i.Kind == "strike" ? (i.IsLargeAircraft ? 4 : 1) : 2;
        double Worth(Unit b)
        {
            var there = side.Squadrons.Where(s => s.HomeSite == b.Id).ToList();
            int same = there.Count(s => s.Item == item), alike = there.Count(s => s.Item != item && Group(s.Item) == Group(item));
            double front = Near(b, ox, oy);
            double place = Group(item) switch { 0 => 0.6 * front, 2 => -0.6 * front, 4 => -front, 3 => Near(b, nx, ny), _ => -0.4 * front };
            if (Group(item) == 1 && item.RadiusKm < Apart(b.X, b.Y, ox, oy)) place -= 1;
            double company = same == 0 ? 0 : same < Tuning.SquadronsPerWing ? 0.8 : -0.3;
            if (alike > 0) company += Group(item) switch { 0 => -0.3, 3 => 0.4, _ => 0.2 };
            // A full base is one target: the fuller it is, the less it is worth to another squadron.
            return place + company - 2 * (1 - RoomAt(side, b, strength) / (double)Math.Max(1, b.Item.AirCapacity));
        }
        return roomy.OrderByDescending(Worth).ThenBy(b => b.Id).First().Id;
    }

    /// <summary>
    /// Stands each land-based aircraft on the ground at its squadron's home. While that is out of action, those standing at
    /// it stay, and cannot take off. Those that were away stand with the rest of their squadron elsewhere, or at the base in
    /// action with the most room, one in their own area first.
    /// </summary>
    void StandSquadrons(Side side)
    {
        FormSquadrons(side);
        var bases = side.Afloat.Where(b => b.Item.IsAirbase && !SiteAway(b)).ToDictionary(b => b.Id);
        var planes = side.Afloat.Where(u => u.Item.IsAircraft && u.CarrierId == 0 && u.Flight == null
                                            && !(side == Player && BaseRights && u.Zone == Theatre.ForeignBase)).OrderBy(u => u.Id).ToList();
        var count = bases.Keys.ToDictionary(id => id, id => planes.Count(u => u.AtSite == id));
        foreach (var u in planes)
        {
            bases.TryGetValue(u.Squadron?.HomeSite ?? 0, out var home);
            bool at = bases.TryGetValue(u.AtSite, out var now) && now.Zone == u.Zone;
            if (at && (now == home || home != null && !AirSiteWorks(home))) continue;
            var to = home != null && AirSiteWorks(home) ? home : null;
            if (to == null)
            {
                var open = bases.Values.Where(AirSiteWorks).ToList();
                var mates = planes.Where(m => m != u && m.Squadron == u.Squadron).Select(m => m.AtSite).ToHashSet();
                to = open.OrderByDescending(b => count[b.Id] < b.Item.AirCapacity).ThenByDescending(b => mates.Contains(b.Id)).ThenByDescending(b => b.Zone == u.Zone)
                    .ThenBy(b => count[b.Id] - b.Item.AirCapacity).ThenBy(b => b.Id).FirstOrDefault();
            }
            if (count.ContainsKey(u.AtSite)) count[u.AtSite]--;
            if (to == null) { u.AtSite = 0; continue; }
            u.AtSite = to.Id;
            u.Zone = to.Zone;
            count[to.Id]++;
        }
    }
}
