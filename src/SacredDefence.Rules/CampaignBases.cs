using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Bases.
/// <list type="bullet">
/// <item>Aircraft fly from the nearest base their side can use: its home port, any airbase it has bought and still holds,
/// a carrier at sea for carrier aircraft, and for the player a friendly foreign base while it holds basing rights.</item>
/// <item>Each carrier takes as many carrier aircraft as its air wing holds. Aircraft aboard a carrier that sinks are lost.</item>
/// <item>A foreign base belongs to one supplier. Its owner lets the player's ships refuel and rearm there, and aircraft fly
/// from it, while relations stay good. If relations fall, the rights are withdrawn.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>The supplier that owns the map's foreign base, if it has one.</summary>
    public string BaseOwner;
    bool hadRights;

    public bool BaseRights => Theatre.ForeignBase >= 0 && Player.RelationWith(BaseOwner) >= Tuning.BaseRightsAbove;

    /// <summary>A port where a side's ships can refuel, rearm and mend light damage.</summary>
    public bool FriendlyPort(Side side, int zone) =>
        zone == HomePort(side) || side == Player && zone == Theatre.ForeignBase && BaseRights;

    /// <summary>The ports whose harbours serve a side: its home port, and the foreign base while it has base rights.</summary>
    public IEnumerable<int> Harbours(Side side)
    {
        yield return HomePort(side);
        if (side == Player && BaseRights) yield return Theatre.ForeignBase;
    }

    /// <summary>The radius of a harbour with no berths in the data, such as a foreign base's, in km. See
    /// Tuning.HarbourRadiusNm.</summary>
    public static double HarbourKm => Tuning.HarbourRadiusNm * Tuning.KmPerNauticalMile;

    /// <summary>Half the width of a berth or anchorage slot, in km. See Tuning.HarbourSlotNm.</summary>
    public static double SlotHalfKm => Tuning.HarbourSlotNm / 2 * Tuning.KmPerNauticalMile;

    static bool Berthed(Item item) => item.IsSurface || item.IsSubmarine;

    /// <summary>How many of a harbour's berth slots a side uses: one for each of its ships and submarines, and each on
    /// order, so none is shut out. Navies nest ships alongside each other when pier space runs short.</summary>
    public int BerthCount(Side side, Theatre.Harbour h) =>
        Math.Min(h.Berths.Count, Math.Max(1, side.Afloat.Count(o => Berthed(o.Item)) + side.Orders.Count(o => Berthed(o.Item))));

    static bool InSlot(Unit u, (double x, double y) slot) => Math.Abs(u.X - slot.x) <= SlotHalfKm && Math.Abs(u.Y - slot.y) <= SlotHalfKm;

    /// <summary>Whether a ship holds one of some slots: it is inside one, and no lower-numbered ship of its side is.</summary>
    bool HoldsSlot(Side side, Unit u, IEnumerable<(double x, double y)> slots)
    {
        foreach (var slot in slots)
            if (InSlot(u, slot))
                return !side.Afloat.Any(o => o != u && o.Id < u.Id && Berthed(o.Item) && o.ArrivesDay <= Today && InSlot(o, slot));
        return false;
    }

    readonly Dictionary<int, int> harbourRoom = new Dictionary<int, int>();

    /// <summary>How many ships a harbour with no berths in the data holds: its clear 2 km squares.</summary>
    int HarbourRoom(int port)
    {
        if (Theatre.Nav() is not Navigation nav) return int.MaxValue;
        if (!harbourRoom.TryGetValue(port, out int room))
        {
            var (px, py) = Theatre.Middle(port);
            harbourRoom[port] = room = Math.Max(1, nav.BerthsWithin(px, py, HarbourKm));
        }
        return room;
    }

    bool InHarbourCircle(Unit u, int port)
    {
        var (px, py) = Theatre.Middle(port);
        return (u.X - px) * (u.X - px) + (u.Y - py) * (u.Y - py) <= HarbourKm * HarbourKm;
    }

    bool InCircleHarbour(Side side, Unit u, int port) =>
        InHarbourCircle(u, port)
        && side.Afloat.Where(o => Berthed(o.Item) && o.ArrivesDay <= Today && InHarbourCircle(o, port)).OrderBy(o => o.Id).Take(HarbourRoom(port)).Contains(u);

    /// <summary>
    /// Whether a ship is in port, where it refuels, mends light damage, starts a refit and changes its crew.
    /// <list type="bullet">
    /// <item>On a real map it must hold a berth slot of a friendly home port: any free one will do.</item>
    /// <item>A foreign base has no berths in the data: there it must be within Tuning.HarbourRadiusNm of the base, and the
    /// base takes as many ships as it has clear 2 km squares.</item>
    /// <item>Off a real map it must be in the port's area.</item>
    /// <item>A ship away from the theatre, on a passage, is not in port.</item>
    /// </list>
    /// </summary>
    public bool InPort(Side side, Unit u)
    {
        if (Theatre.Nav() == null) return FriendlyPort(side, u.Zone);
        if (u.ArrivesDay > Today || !Berthed(u.Item)) return false;
        foreach (int port in Harbours(side))
        {
            var h = Theatre.HarbourOf(port);
            if (h != null ? HoldsSlot(side, u, h.Berths.Take(BerthCount(side, h))) : InCircleHarbour(side, u, port)) return true;
        }
        return false;
    }

    /// <summary>Whether a ship can rearm where it is. On a real map it must hold a slot of its home port's anchorage, as
    /// navies load ammunition at explosive anchorages away from their piers. A foreign base, with no anchorage in the
    /// data, rearms ships in its harbour. Off a real map a ship rearms in port.</summary>
    public bool AtAnchorage(Side side, Unit u)
    {
        if (Theatre.Nav() == null) return FriendlyPort(side, u.Zone);
        if (u.ArrivesDay > Today || !Berthed(u.Item)) return false;
        foreach (int port in Harbours(side))
        {
            var h = Theatre.HarbourOf(port);
            if (h != null ? HoldsSlot(side, u, h.AnchorageSlots) : InCircleHarbour(side, u, port)) return true;
        }
        return false;
    }

    /// <summary>Whether a ship is inside a berth or anchorage slot of its side's home port, so it can be placed exactly
    /// where it is: the slots are at sea, clear of land.</summary>
    public bool InHarbourSlot(Unit u)
    {
        if (!Berthed(u.Item) || Theatre.HarbourOf(HomePort(SideOf(u))) is not Theatre.Harbour h) return false;
        return h.Berths.Any(b => InSlot(u, b)) || h.AnchorageSlots.Any(b => InSlot(u, b));
    }

    /// <summary>Whether a point is inside a berth or anchorage slot of either side's home port.</summary>
    public bool IsHarbourSlot(double x, double y)
    {
        foreach (var side in new[] { Player, Neighbour })
            if (Theatre.HarbourOf(HomePort(side)) is Theatre.Harbour h
                && h.Berths.Concat(h.AnchorageSlots).Any(b => Math.Abs(x - b.x) <= SlotHalfKm && Math.Abs(y - b.y) <= SlotHalfKm))
                return true;
        return false;
    }

    /// <summary>The first of some slots that no other ship of the side is in, or the last slot if all are taken. Ships
    /// far from the harbour are not checked.</summary>
    (double x, double y) FreeSlot(Side side, Unit u, IList<(double x, double y)> slots)
    {
        var (hx, hy) = slots[0];
        var near = side.Afloat.Where(o => o != u && Berthed(o.Item) && o.ArrivesDay <= Today
                                          && Math.Abs(o.X - hx) < Tuning.HarbourSearchKm && Math.Abs(o.Y - hy) < Tuning.HarbourSearchKm).ToList();
        foreach (var slot in slots)
            if (!near.Any(o => InSlot(o, slot))) return slot;
        return slots[slots.Count - 1];
    }

    /// <summary>The berth a ship takes at its home port: the one it holds, or the first free one, nearest the port first.
    /// Null off a real map or for a unit with no berth.</summary>
    public (double x, double y)? BerthFor(Unit u)
    {
        var side = SideOf(u);
        if (!Berthed(u.Item) || Theatre.HarbourOf(HomePort(side)) is not Theatre.Harbour h) return null;
        var berths = h.Berths.Take(BerthCount(side, h)).ToList();
        if (HoldsSlot(side, u, berths)) return (u.X, u.Y);
        return FreeSlot(side, u, berths);
    }

    /// <summary>Where a ship sent to its home port goes: a free anchorage slot while the war stock has rounds for it, then a
    /// free berth. Null if the harbour has no berths in the data.</summary>
    public (double x, double y)? HarbourGoal(Unit u)
    {
        var side = SideOf(u);
        if (u.Destination != HomePort(side) || !Berthed(u.Item) || Theatre.HarbourOf(HomePort(side)) is not Theatre.Harbour h) return null;
        if (CanTakeRounds(side, u))
            return HoldsSlot(side, u, h.AnchorageSlots) ? (u.X, u.Y) : FreeSlot(side, u, h.AnchorageSlots);
        return BerthFor(u);
    }

    /// <summary>Whether a supply ship can refuel and rearm a ship: on a real map, within Sea Power's supply range of it
    /// (or within 3.5 nm for ships sailing in the same task group/formation); otherwise in the same area.</summary>
    public bool Alongside(Unit supply, Unit u)
    {
        if (Theatre.Nav() == null) return supply.Zone == u.Zone;
        bool sameGroup = (supply.Group > 0 && supply.Group == u.Group) || (supply.TaskGroup != null && supply.TaskGroup == u.TaskGroup);
        double rangeNm = sameGroup ? Math.Max(Tuning.SupplyRangeNm, 3.5) : Tuning.SupplyRangeNm;
        return Math.Sqrt((u.X - supply.X) * (u.X - supply.X) + (u.Y - supply.Y) * (u.Y - supply.Y)) <= rangeNm * Tuning.KmPerNauticalMile;
    }

    /// <summary>The friendly port fewest areas away.</summary>
    int NearestPort(Side side, int from)
    {
        int home = HomePort(side);
        if (side == Player && BaseRights && Theatre.Steps(from, Theatre.ForeignBase) < Theatre.Steps(from, home)) return Theatre.ForeignBase;
        return home;
    }

    void ChooseBaseOwner()
    {
        if (Theatre.ForeignBase < 0) return;
        var owners = Suppliers.All.Where(s => s != Suppliers.Local && Player.RelationWith(s) >= Tuning.BaseRightsAbove).ToList();
        BaseOwner = owners.Count > 0 ? owners[rng.Next(owners.Count)] : Suppliers.All.First(s => s != Suppliers.Local);
        hadRights = BaseRights;
        if (!PlayAttacker) Say($"{BaseOwner} owns {Theatre.InText(Theatre.ForeignBase)}. It lets your ships and aircraft use it while relations stay good.");
    }

    void CheckBaseRights()
    {
        if (Theatre.ForeignBase < 0 || BaseRights == hadRights) return;
        hadRights = BaseRights;
        if (!PlayAttacker) Say(hadRights ? $"{BaseOwner} grants your forces the use of {Theatre.InText(Theatre.ForeignBase)} again."
            : $"{BaseOwner} withdraws your rights to {Theatre.InText(Theatre.ForeignBase)}.");
    }

    /// <summary>The areas an aircraft can fly from today.</summary>
    IEnumerable<int> AirBases(Side side, Unit u)
    {
        if (airBases != null && airBases.TryGetValue(side, out var known))
        {
            foreach (int b in known.fixedBases) yield return b;
            if (u.CarrierId > 0 && known.carriers.TryGetValue(u.CarrierId, out int at)) yield return at;
            yield break;
        }
        if (!HasOwnAirBases(side)) yield return HomePort(side);
        foreach (var b in side.Afloat.Where(AirSiteWorks)) yield return b.Zone;
        if (side == Player && BaseRights) yield return Theatre.ForeignBase;
        if (u.CarrierId > 0)
        {
            var carrier = side.Afloat.FirstOrDefault(c => c.Id == u.CarrierId);
            if (carrier != null && Theatre.IsSea(carrier.Zone)) yield return carrier.Zone;
        }
    }

    /// <summary>Each side's bases, worked out once for a step of the air war, while it runs; otherwise null.</summary>
    Dictionary<Side, (List<int> fixedBases, Dictionary<int, int> carriers)> airBases;

    void KnowAirBases()
    {
        airBases = new Dictionary<Side, (List<int>, Dictionary<int, int>)>();
        foreach (var side in new[] { Player, Neighbour })
        {
            var fixedBases = HasOwnAirBases(side) ? new List<int>() : new List<int> { HomePort(side) };
            fixedBases.AddRange(side.Afloat.Where(AirSiteWorks).Select(b => b.Zone).Distinct());
            if (side == Player && BaseRights) fixedBases.Add(Theatre.ForeignBase);
            var carriers = side.Afloat.Where(c => c.Item.IsCarrier && Theatre.IsSea(c.Zone)).ToDictionary(c => c.Id, c => c.Zone);
            airBases[side] = (fixedBases, carriers);
        }
    }

    /// <summary>Where a flight lands when its base is gone: the side's nearest base in action, or its home port if none
    /// is.</summary>
    int LandingBase(Flight f) =>
        AirBases(f.Side, f.Planes[0]).OrderBy(b => Theatre.DistanceKm(b, f.Zone))
            .DefaultIfEmpty(HomePort(f.Side)).First();

    bool Reaches(Side side, Unit u, int zone)
    {
        double radius = u.Item.RadiusKm;
        foreach (int b in AirBases(side, u))
            if (radius >= Theatre.DistanceKm(b, zone)) return true;
        return false;
    }

    /// <summary>Puts carrier aircraft aboard carriers with room whose deck can take them, and loses those whose carrier
    /// has sunk. Carriers with the simplest decks fill first, each with the most demanding aircraft it can take, so
    /// helicopters do not use room that only a catapult deck has.</summary>
    void AssignCarriers(Side side)
    {
        var carriers = side.Units.Where(c => c.Item.IsCarrier).ToList();
        foreach (var u in side.Afloat.Where(u => u.CarrierId > 0).ToList())
        {
            var carrier = carriers.FirstOrDefault(c => c.Id == u.CarrierId);
            if (carrier == null || carrier.Retired) u.CarrierId = 0;
            else if (carrier.Sunk)
            {
                u.Sunk = true;
                side.ValueLost += u.BookValue;
                if (side == Human) Say($"{u.Name} is lost with {carrier.Name}.", LogKind.Battle, carrier.Zone);
            }
        }
        foreach (var carrier in carriers.Where(c => !c.Sunk && !c.Retired && c.Crew != Crew.None && !c.InRefit).OrderBy(c => c.Item.DeckRank))
        {
            int room = carrier.Item.AirWing - side.Afloat.Count(u => u.CarrierId == carrier.Id);
            foreach (var u in side.Afloat.Where(u => u.Item.CarrierCapable && u.Item.IsAircraft && u.CarrierId == 0 && u.Item.FitsDeck(carrier.Item)).OrderByDescending(u => u.Item.DeckRank).ToList().Take(Math.Max(0, room)))
                u.CarrierId = carrier.Id;
        }
    }
}
