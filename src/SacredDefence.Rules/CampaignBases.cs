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

    /// <summary>Whether a ship is in a friendly port. On a real map it must be at the port itself, within one square of
    /// the land map; otherwise anywhere in the port's area.</summary>
    public bool InPort(Side side, Unit u)
    {
        if (!FriendlyPort(side, u.Zone)) return false;
        if (Theatre.Nav() == null) return true;
        var (px, py) = Theatre.Middle(u.Zone);
        return Math.Sqrt((u.X - px) * (u.X - px) + (u.Y - py) * (u.Y - py)) <= Theatre.Place.MaskKm;
    }

    /// <summary>Whether a supply ship can refuel and rearm a ship: on a real map, within Sea Power's supply range of it;
    /// otherwise in the same area.</summary>
    public bool Alongside(Unit supply, Unit u)
    {
        if (Theatre.Nav() == null) return supply.Zone == u.Zone;
        return Math.Sqrt((u.X - supply.X) * (u.X - supply.X) + (u.Y - supply.Y) * (u.Y - supply.Y)) <= Tuning.SupplyRangeNm * Tuning.KmPerNauticalMile;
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
        yield return HomePort(side);
        foreach (var b in side.Afloat.Where(b => b.Item.IsAirbase)) yield return b.Zone;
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
            var fixedBases = new List<int> { HomePort(side) };
            fixedBases.AddRange(side.Afloat.Where(b => b.Item.IsAirbase).Select(b => b.Zone));
            if (side == Player && BaseRights) fixedBases.Add(Theatre.ForeignBase);
            var carriers = side.Afloat.Where(c => c.Item.IsCarrier && Theatre.IsSea(c.Zone)).ToDictionary(c => c.Id, c => c.Zone);
            airBases[side] = (fixedBases, carriers);
        }
    }

    bool Reaches(Side side, Unit u, int zone)
    {
        double radius = u.Item.RadiusKm;
        foreach (int b in AirBases(side, u))
            if (radius >= Theatre.DistanceKm(b, zone)) return true;
        return false;
    }

    /// <summary>Puts carrier aircraft aboard carriers with room, and loses those whose carrier has sunk.</summary>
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
        foreach (var carrier in carriers.Where(c => !c.Sunk && !c.Retired && c.Crew != Crew.None && !c.InRefit))
        {
            int room = carrier.Item.AirWing - side.Afloat.Count(u => u.CarrierId == carrier.Id);
            foreach (var u in side.Afloat.Where(u => u.Item.CarrierCapable && u.CarrierId == 0).Take(Math.Max(0, room)))
                u.CarrierId = carrier.Id;
        }
    }
}
