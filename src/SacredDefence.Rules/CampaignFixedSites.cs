using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Each nation's own military sites on a real map: its air bases, and the ammunition depot and dry docks at its naval
/// base. A side starts with them and cannot buy more. Each holds part of something the rules count:
/// <list type="bullet">
/// <item>An air base: aircraft stand at it and fly from it. Out of action, nothing flies from it. When rules combat puts
/// it out of action, the aircraft on the ground there are lost, as the game loses them when an airfield's flight deck is
/// knocked out.</item>
/// <item>The depot: the war stock. A hit destroys the share of the stock that its damage is of the depot's strength left.
/// Out of action, nothing rearms from the stock.</item>
/// <item>A dry dock: heavy repair for one ship. Out of action, it repairs nothing.</item>
/// </list>
/// A site is never destroyed for good. It is out of action while its damage is Tuning.SiteWorksBelow of its hit points
/// or more, and it is mended each day over Tuning.SiteRepairDays. It costs nothing to run and adds nothing to the
/// fleet's value. Both sides know where every site is. A map with no real place has none; there aircraft fly from the
/// home port.
/// </summary>
public partial class Campaign
{
    /// <summary>Gives each side its air bases, depot and docks, at the real places tools/places.py writes.</summary>
    void StartFixedSites()
    {
        var place = Theatre.Place;
        if (place == null) return;
        AddFixedSites(Player, place.DefenderAirfields, place.DefenderBaseSpots, place.DefenderPorts, Scenario.PlayerDocks);
        AddFixedSites(Neighbour, place.AttackerAirfields, place.AttackerBaseSpots, place.AttackerPorts, Scenario.NeighbourDocks);
    }

    void AddFixedSites(Side side, PlaceSite[] airfields, PlaceSite[] spots, PlaceSite[] ports, int docks)
    {
        var airfield = Catalogue.FirstOrDefault(i => i.Kind == "airfield");
        var depot = Catalogue.FirstOrDefault(i => i.IsDepot);
        var dock = Catalogue.FirstOrDefault(i => i.IsDocks);
        if (airfield != null)
            foreach (var a in airfields ?? Array.Empty<PlaceSite>()) AddFixedSite(side, airfield, a.Name, a.Lat, a.Lon);
        // The depot takes the spot nearest the naval base, then each dock the next. With too few spots, the rest stand
        // at the naval base itself.
        var at = (spots ?? Array.Empty<PlaceSite>()).ToList();
        var naval = ports?.FirstOrDefault();
        PlaceSite Spot(int n) => n < at.Count ? at[n] : naval;
        if (depot != null && Spot(0) is PlaceSite d) AddFixedSite(side, depot, naval?.Name, d.Lat, d.Lon);
        if (dock != null)
            for (int k = 0; k < docks; k++)
                if (Spot(1 + k) is PlaceSite s) AddFixedSite(side, dock, naval?.Name, s.Lat, s.Lon);
    }

    void AddFixedSite(Side side, Item item, string name, double lat, double lon)
    {
        var (x, y) = Theatre.KmOf(lat, lon);
        var u = AddUnit(side, item, 1.0, Theatre.AreaAt(x, y));
        u.SiteName = name;
        u.Cost = 0;
        u.LifeYears = double.PositiveInfinity;
        u.Unplaced = false;
        u.SitePlaced = true;
        (u.X, u.Y) = (x, y);
        u.PlacedIn = u.Station = u.Destination = u.Zone;
    }

    /// <summary>A side's fixed sites, in action or not.</summary>
    public IEnumerable<Unit> FixedSites(Side side) => side.Afloat.Where(u => u.Item.IsFixedSite);

    /// <summary>Whether a side has its own air bases, so its aircraft stand at them and not at the home port.</summary>
    bool HasOwnAirBases(Side side) => side.Units.Any(u => u.Item.Kind == "airfield");

    /// <summary>Whether aircraft can fly from a site: a fixed air base in action, or a bought airbase.</summary>
    static bool AirSiteWorks(Unit b) => b.Item.IsAirbase && (!b.Item.IsFixedSite || b.SiteWorks);

    /// <summary>Whether a side's war stock can be drawn on: it has no depot, or its depot is in action.</summary>
    bool StockReachable(Side side) => FixedSites(side).Where(u => u.Item.IsDepot).All(u => u.SiteWorks);

    /// <summary>Dry docks a side can repair ships in: those in action, or the scenario's number on a map with none.</summary>
    int DocksWorking(Side side)
    {
        var docks = FixedSites(side).Where(u => u.Item.IsDocks).ToList();
        if (docks.Count > 0) return docks.Count(u => u.SiteWorks);
        return side == Player ? Scenario.PlayerDocks : Scenario.NeighbourDocks;
    }

    /// <summary>
    /// Puts each land-based aircraft on the ground at an air base. One already at a base stays there, even while it is
    /// out of action: it cannot take off until the base is mended. One with no base, or that has landed in another
    /// area, goes to a base in action in its area if there is one, else to the base in action with the fewest aircraft.
    /// </summary>
    void StandAircraft(Side side)
    {
        if (!HasOwnAirBases(side)) return;
        var bases = side.Afloat.Where(b => b.Item.IsAirbase && !SiteAway(b)).ToList();
        var byId = bases.ToDictionary(b => b.Id);
        var count = bases.ToDictionary(b => b.Id, b => 0);
        var planes = side.Afloat.Where(u => u.Item.IsAircraft && u.CarrierId == 0 && u.Flight == null
                                            && !(side == Player && BaseRights && u.Zone == Theatre.ForeignBase)).OrderBy(u => u.Id).ToList();
        var loose = new List<Unit>();
        foreach (var u in planes)
        {
            if (byId.TryGetValue(u.AtSite, out var b) && b.Zone == u.Zone) count[b.Id]++;
            else loose.Add(u);
        }
        foreach (var u in loose)
        {
            var open = bases.Where(AirSiteWorks).ToList();
            if (open.Count == 0) { u.AtSite = 0; continue; }
            var b = open.Where(o => o.Zone == u.Zone).DefaultIfEmpty().Aggregate((Unit)null, (best, o) => o == null ? best : best == null || count[o.Id] < count[best.Id] ? o : best)
                    ?? open.OrderBy(o => count[o.Id]).ThenBy(o => Theatre.DistanceKm(o.Zone, u.Zone)).ThenBy(o => o.Id).First();
            u.AtSite = b.Id;
            u.Zone = b.Zone;
            count[b.Id]++;
        }
    }

    /// <summary>Whether a land-based aircraft on the ground can take off: its base is in action. Carrier aircraft, those
    /// at a foreign base and those of a side with no air bases of its own always can.</summary>
    bool CanTakeOff(Side side, Unit u)
    {
        if (u.CarrierId > 0 || u.Flight != null || !HasOwnAirBases(side)) return true;
        if (side == Player && BaseRights && u.Zone == Theatre.ForeignBase) return true;
        var b = side.Afloat.FirstOrDefault(s => s.Id == u.AtSite);
        return b != null && AirSiteWorks(b);
    }

    /// <summary>Mends each fixed site a day's share of its repair time.</summary>
    void MendSites(Side side)
    {
        foreach (var u in FixedSites(side).Where(u => u.Damage > 0))
        {
            double days = Tuning.SiteRepairDays(u.Item);
            u.Damage = days <= 0 ? 0 : Math.Max(0, u.Damage - u.HitPoints / days);
        }
    }

    /// <summary>
    /// What follows from damage done to fixed sites: the depot's share of the war stock is destroyed. When the damage
    /// came from the rules' own combat, aircraft on the ground at an air base it puts out of action are lost too. In the
    /// tactical view the game destroys them itself, and reports them lost.
    /// </summary>
    void SiteDamaged(Unit site, double before, BattleReport report)
    {
        if (!site.Item.IsFixedSite || site.Damage <= before) return;
        var side = Player.Units.Contains(site) ? Player : Neighbour;
        if (site.Item.IsDepot)
        {
            double left = site.HitPoints - before;
            double share = left <= 1e-9 ? 1 : Math.Min(1, (site.Damage - before) / left);
            foreach (var c in side.Stock.Keys.ToList()) side.Stock[c] *= 1 - share;
        }
        if (report != null && site.Item.IsAirbase && before < site.HitPoints * Tuning.SiteWorksBelow && !site.SiteWorks)
            foreach (var plane in side.Afloat.Where(p => p.Item.IsAircraft && p.AtSite == site.Id && p.Flight == null && p.CarrierId == 0).ToList())
                Lose(plane, side, report);
    }

    /// <summary>Works out what a battle in the rules did to the fixed sites it hit.</summary>
    void SitesHit(BattleReport report)
    {
        foreach (var (site, before) in report.SitesBefore) SiteDamaged(site, before, report);
        report.SitesBefore.Clear();
    }
}
