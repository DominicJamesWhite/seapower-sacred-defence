using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Shore sites the human places on the map, as the defender or the attacker:
/// <list type="bullet">
/// <item>A new site waits, unplaced and out of action, until the player gives it a spot on their own land.</item>
/// <item>It then sets up there, out of action for its set-up time.</item>
/// <item>The player may move it later. It packs up, moves and sets up again, out of action meanwhile. An airbase or a
/// fixed emplacement cannot move (Item.Emplaced).</item>
/// </list>
/// A computer's sites are placed by PlaceSites. On a map with no land data, sites stand where the map puts them.
/// </summary>
public partial class Campaign
{
    /// <summary>Whether the human places their shore sites: on a real map, on either side.</summary>
    public bool PlacesSites => Theatre.Nav() != null;

    /// <summary>Whether a point, in km on the map, is on the human's own land, where its shore sites may stand.</summary>
    public bool OnHumanLand(double x, double y) => Theatre.Nav()?.IsLandOf(!PlayAttacker, x, y) ?? false;

    /// <summary>A shore site out of action because it is unplaced, or packing up, moving or setting up.</summary>
    public bool SiteAway(Unit u) => u.Item.IsShore && (u.Unplaced || u.SettingUpUntil > NowMinutes);

    /// <summary>Gives the human's shore site a spot, in km on the map. Returns why not, or null.</summary>
    public string PlaceSite(Unit u, double x, double y)
    {
        if (u == null || !Human.Units.Contains(u) || !u.Item.IsShore || u.Sunk || u.Retired) return "Only your own shore sites can be placed.";
        if (!PlacesSites) return "Shore sites can only be placed on a real map.";
        if (u.Item.IsFixedSite || (u.Item.IsAirbase || u.Item.Emplaced) && !u.Unplaced) return $"{u.Name} cannot move.";
        if (WhyNotStand(u, x, y) is string why) return why;
        bool moving = !u.Unplaced;
        double hours = Tuning.SiteSetUpHours(u.Item) + (moving ? Tuning.SiteTakeDownHours(u.Item) : 0);
        (u.X, u.Y) = (x, y);
        u.Zone = u.PlacedIn = u.Station = u.Destination = Theatre.AreaAt(x, y);
        u.Unplaced = false;
        u.SitePlaced = true;
        u.SettingUpUntil = NowMinutes + hours * 60;
        return null;
    }

    /// <summary>Places the computer's new shore sites. They work at once.</summary>
    void PlaceComputerSites()
    {
        if (!Scenario.SpacedSites) PlaceSitesAsBefore();
        else PlaceSites(Computer, (u, x, y) =>
        {
            (u.X, u.Y) = (x, y);
            u.Zone = u.PlacedIn = u.Station = u.Destination = Theatre.AreaAt(x, y);
            u.Unplaced = false;
            u.SitePlaced = true;
        });
    }

    /// <summary>Places the human side's new shore sites as a computer would, for a watched campaign and the console app's
    /// strategies. Each sets up first, as a player's does.</summary>
    public void PlaceHumanSites()
    {
        if (Scenario.SpacedSites) PlaceSites(Human, (u, x, y) => PlaceSite(u, x, y));
        else if (DefaultSiteSpot() is (double sx, double sy))
            foreach (var u in Human.Afloat.Where(u => u.Unplaced).ToList()) PlaceSite(u, sx, sy);
    }

    /// <summary>
    /// Finds a spot for each of a side's shore sites not yet placed, on its own land, by what each is for:
    /// <list type="bullet">
    /// <item><b>An anti-air site</b> goes by the side's national site with the most value per anti-air site already
    /// covering it, within its own missile reach of that site, as raids on those sites are what it guards against.</item>
    /// <item><b>A shore launcher or gun</b> joins a battery of its kind that is short of its full number, or starts a new
    /// one where it covers the most valuable water least covered already: see BatterySpot.</item>
    /// <item><b>An anti-air site with nothing in reach to guard</b> goes on the land nearest the objective, which the
    /// enemy's fleet must come to.</item>
    /// <item><b>A radar</b> goes on the coast nearest the objective, a radar horizon from the side's other radars, so
    /// together they watch the length of the coast.</item>
    /// <item><b>An airbase</b> goes inland, nearest the objective.</item>
    /// </list>
    /// Sites of one kind keep the distances in Tuning from each other. Where there is too little land for that, they stand
    /// closer, but never on top of each other or of anything else ashore. A site with no room anywhere stays unplaced, out
    /// of action, and is tried again the next time.
    /// </summary>
    void PlaceSites(Side side, Action<Unit, double, double> place)
    {
        var nav = Theatre.Nav();
        if (nav == null) return;
        var waiting = side.Afloat.Where(u => u.Item.IsShore && !u.Item.IsFixedSite && !u.SitePlaced).OrderBy(u => u.Id).ToList();
        if (waiting.Count == 0) return;
        var squares = nav.LandSquares(side == Player);
        var ground = Ground();
        var airports = CivilFields();
        var (ox, oy) = Theatre.Middle(Theatre.Objective);
        static double AirReach(Item i) => i.RangeOf(WeaponClass.AntiAir);
        double ApartFrom(Item i, Plot p)
        {
            var o = p.Unit?.Item;
            if (i.IsAirbase) return o?.IsAirbase == true ? Tuning.AirbaseApartKm : airports.Any(a => a.X == p.X && a.Y == p.Y) ? Tuning.AirbaseFromAirportKm : 0;
            // Sites of the other side are no part of this side's spacing.
            if (o == null || !side.Units.Contains(p.Unit)) return 0;
            if (i.IsSamSite && o.IsSamSite) return Math.Min(Tuning.AntiAirApartKm, Tuning.AntiAirApartShare * Math.Min(AirReach(i), AirReach(o)));
            if (i.IsRadarSite && o.IsRadarSite) return Tuning.ShoreHorizonKm;
            return i.IsBattery && o.IsBattery ? Tuning.BatteryApartKm : 0;
        }
        // Sixteen points in each land square, 0.5 km apart, for when the squares' middles are full, as on a small island.
        (double x, double y, bool coast)[] inside = null;
        (double x, double y, bool coast)[] Inside()
        {
            double step = Theatre.Place.MaskKm / 4;
            return inside ??= squares.SelectMany(q => Enumerable.Range(0, 16).Select(k => (q.x + (k % 4 - 1.5) * step, q.y + (k / 4 - 1.5) * step, q.coast))).ToArray();
        }
        // The nearest land square to a point, within a distance of it, that keeps a share of the distances above.
        (double x, double y)? Nearest(Item i, double cx, double cy, double within, double share, double gap, bool? coast, bool fine = false)
        {
            double km = GroundKm(i), bestKm = within;
            var need = ground.Select(p => (p, km: Math.Max(share * ApartFrom(i, p), p.Km + km + gap))).ToList();
            (double x, double y)? best = null;
            foreach (var (x, y, onCoast) in fine ? Inside() : squares)
            {
                if (coast != null && onCoast != coast) continue;
                double d = Apart(x, y, cx, cy);
                if (d > bestKm || best != null && d == bestKm || need.Any(n => Apart(n.p.X, n.p.Y, x, y) < n.km)) continue;
                (best, bestKm) = ((x, y), d);
            }
            return best;
        }
        (double x, double y)? Spot(Item i, double cx, double cy, double within, bool? coast)
        {
            foreach (var kind in coast == null ? new bool?[] { null } : new bool?[] { coast, null })
                foreach (double share in new[] { 1, 0.5, 0.25, 0 })
                    if (Nearest(i, cx, cy, within, share, Tuning.SiteGapKm, kind) is (double, double) spot) return spot;
            return Nearest(i, cx, cy, within, 0, 0, null) ?? Nearest(i, cx, cy, within, 0, 0, null, fine: true);
        }
        var sites = SitesOf(side).ToList();
        var guards = sites.ToDictionary(s => s, s => side.Afloat.Count(u => u.Item.IsSamSite && u.SitePlaced && Apart(u.X, u.Y, s.X, s.Y) <= AirReach(u.Item)));
        foreach (var u in waiting)
        {
            (double x, double y)? spot = null;
            if (u.Item.IsSamSite)
                foreach (var s in sites.OrderByDescending(s => s.Value / (1 + guards[s])).ThenBy(s => s.Id))
                    if ((spot = Spot(u.Item, s.X, s.Y, AirReach(u.Item), null)) != null) break;
            if (u.Item.IsBattery) spot = BatterySpot(side, u.Item, ground);
            spot ??= Spot(u.Item, ox, oy, double.MaxValue, u.Item.IsAirbase ? false : u.Item.IsSamSite ? null : true);
            if (spot is not (double px, double py))
            {
                u.Unplaced = true;
                continue;
            }
            place(u, px, py);
            if (!u.SitePlaced) continue;
            ground.Add(new Plot(u.Name, u.X, u.Y, GroundKm(u.Item), u));
            if (u.Item.IsSamSite)
                foreach (var s in sites.Where(s => Apart(u.X, u.Y, s.X, s.Y) <= AirReach(u.Item))) guards[s]++;
        }
    }

    /// <summary>How far a shore battery's missiles or guns reach ships, in km.</summary>
    static double BatteryReach(Item i) => Math.Max(i.RangeOf(WeaponClass.AntiShip), i.Gun.RangeKm);

    /// <summary>The water a side's shore batteries watch, as points at sea with what each is worth: the approaches to its
    /// ports, the war's objective and the shipping lanes. Either side may want to close a lane or keep it open.</summary>
    List<(double x, double y, double worth)> WatchedWater(Side side)
    {
        var nav = Theatre.Nav();
        var points = new List<(double, double, double)>();
        var ports = side == Player ? Theatre.Place.DefenderPorts : Theatre.Place.AttackerPorts;
        for (int k = 0; k < ports.Length; k++)
        {
            var (px, py) = Theatre.KmOf(ports[k].Lat, ports[k].Lon);
            var near = new List<(double x, double y)>();
            int n = (int)(Tuning.ApproachToKm / Tuning.ApproachStepKm);
            for (int i = -n; i <= n; i++)
                for (int j = -n; j <= n; j++)
                {
                    double x = px + i * Tuning.ApproachStepKm, y = py + j * Tuning.ApproachStepKm, d = Apart(x, y, px, py);
                    if (d >= Tuning.ApproachFromKm && d <= Tuning.ApproachToKm && nav.IsSea(x, y) && Theatre.OnMapKm(x, y)) near.Add((x, y));
                }
            double worth = k == 0 ? Tuning.WatchNavalBase : Tuning.WatchPort;
            points.AddRange(near.Select(p => (p.x, p.y, worth / near.Count)));
        }
        void Area(int a, double worth)
        {
            var (x, y) = (Theatre.Areas[a].X, Theatre.Areas[a].Y);
            if (nav.IsSea(x, y)) points.Add((x, y, worth));
        }
        foreach (int a in Theatre.ObjectiveAreas) Area(a, Theatre.Place.Disputed.Length > 0 ? Tuning.WatchObjective : Tuning.WatchLane);
        foreach (int a in Theatre.Place.Lanes.Except(Theatre.ObjectiveAreas)) Area(a, Tuning.WatchLane);
        return points;
    }

    /// <summary>
    /// Where a new shore launcher or gun stands, or null if nothing it could watch is in reach:
    /// <list type="bullet">
    /// <item>In a free place of a battery of its kind that has fewer than its full number, so a battery fights from one
    /// position.</item>
    /// <item>Otherwise at a new position on the side's coast: the one whose reach takes in the most valuable watched water,
    /// with a clear line of fire over the sea, each point worth a quarter once one battery covers it, a ninth once two do. A small island counts for less. So the first
    /// batteries cover the naval base's approaches and the narrows, and the next spread to what is left. Between equal
    /// positions, the one nearest a port of the side, where the battery is supplied.</item>
    /// </list>
    /// </summary>
    (double x, double y)? BatterySpot(Side side, Item item, List<Plot> ground)
    {
        var nav = Theatre.Nav();
        double km = GroundKm(item), off = Tuning.LauncherOffsetKm;
        int full = BatteryReach(item) > item.Gun.RangeKm ? Tuning.LaunchersPerBattery : (int)Tuning.GunsPerBattery;
        var corners = new[] { (-off, off), (off, off), (-off, -off), (off, -off) };
        var batteries = Positions(side);
        foreach (var b in batteries.Where(b => b.item.Key == item.Key && b.count < Math.Min(full, corners.Length)))
            foreach (var (dx, dy) in corners)
                if (ground.All(p => p.Clear(b.x + dx, b.y + dy, km) >= 0)) return (b.x + dx, b.y + dy);

        double reach = BatteryReach(item) * Tuning.BatteryReachShare;
        var water = WatchedWater(side).Select(p =>
        {
            int covering = batteries.Count(b => Apart(b.x, b.y, p.x, p.y) <= BatteryReach(b.item) * Tuning.BatteryReachShare && nav.Clear(b.x, b.y, p.x, p.y));
            return (p.x, p.y, worth: p.worth / ((1 + covering) * (1 + covering)));
        }).ToList();
        var ports = (side == Player ? Theatre.Place.DefenderPorts : Theatre.Place.AttackerPorts).Select(p => Theatre.KmOf(p.Lat, p.Lon)).ToList();
        foreach (double apart in new[] { Tuning.BatteryApartKm, Tuning.BatteryApartKm / 2, 0 })
        {
            (double x, double y)? best = null;
            double bestWorth = 0, bestPort = double.MaxValue;
            foreach (var (x, y, coast) in nav.LandSquares(side == Player))
            {
                if (!coast || batteries.Any(b => Apart(b.x, b.y, x, y) < apart) || ground.Any(p => p.Clear(x, y, 1.5 * off + km + Tuning.SiteGapKm) < 0)) continue;
                double worth = water.Where(p => Apart(x, y, p.x, p.y) <= reach && nav.Clear(x, y, p.x, p.y)).Sum(p => p.worth);
                if (worth > bestWorth && nav.IslandKm2(x, y) < Tuning.SmallIslandKm2 && !ports.Any(p => nav.SameIsland(p.x, p.y, x, y))) worth *= Tuning.SmallIslandShare;
                if (worth <= 0 || worth < bestWorth - 1e-9) continue;
                double port = ports.Min(p => Apart(p.x, p.y, x, y));
                if (worth < bestWorth + 1e-9 && port >= bestPort) continue;
                (best, bestWorth, bestPort) = ((x, y), worth, port);
            }
            if (best is (double bx, double by)) return (bx + corners[0].Item1, by + corners[0].Item2);
        }
        return null;
    }

    /// <summary>A side's battery positions: the middle of the map square each stands in, its kind, and how many launchers or
    /// guns are there. Those the player placed count where they stand.</summary>
    List<(double x, double y, Item item, int count)> Positions(Side side)
    {
        double step = Theatre.Place.MaskKm;
        return side.Afloat.Where(u => u.Item.IsBattery && u.SitePlaced)
            .GroupBy(u => (Math.Floor(u.X / step), Math.Floor(u.Y / step), u.Item.Key))
            .Select(g => ((g.Key.Item1 + 0.5) * step, (g.Key.Item2 + 0.5) * step, g.First().Item, g.Count())).ToList();
    }

    /// <summary>
    /// How saves from before Scenario.SpacedSites placed the computer's sites. The computer places its new anti-air and shore missile sites, on either side, by what each is for:
    /// <list type="bullet">
    /// <item>An anti-air site goes beside the computer's own national site with the most value per anti-air site already
    /// covering it, since raids on those sites are what it guards against. It goes only where land lies within its own
    /// missile reach of that site, so an offshore field with no land in reach gets no guard.</item>
    /// <item>A shore missile battery, or an anti-air site when the side has no national sites, goes on the side's own land
    /// nearest the objective, which the enemy's fleet must come to.</item>
    /// </list>
    /// Sites at one spot stand Tuning.ComputerSiteSpacingKm apart, round it, on the side's own land. Airbases and radar
    /// sites keep where the map puts them.
    /// </summary>
    void PlaceSitesAsBefore()
    {
        var nav = Theatre.Nav();
        if (nav == null) return;
        var side = Computer;
        bool defender = side == Player;
        var sites = SitesOf(side).ToList();
        double Km(double x1, double y1, double x2, double y2) => Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
        bool Covers(Unit u, Site s) => Km(u.X, u.Y, s.X, s.Y) <= u.Item.RangeOf(WeaponClass.AntiAir);
        var guards = sites.ToDictionary(s => s, s => side.Afloat.Count(u => u.Item.IsSamSite && u.SitePlaced && !u.Sunk && Covers(u, s)));
        var near = sites.ToDictionary(s => s, s => side.Afloat.Count(u => (u.Item.IsBattery || u.Item.IsSamSite) && u.SitePlaced
            && Km(u.X, u.Y, s.X, s.Y) <= 4 * Tuning.ComputerSiteSpacingKm));
        var (ox, oy) = Theatre.Middle(Theatre.Objective);
        int atObjective = side.Afloat.Count(u => (u.Item.IsBattery || u.Item.IsSamSite) && u.SitePlaced
            && sites.All(s => Km(u.X, u.Y, s.X, s.Y) > 4 * Tuning.ComputerSiteSpacingKm));
        (double x, double y)? SpotNear(double cx, double cy, int k)
        {
            double a = 2 * Math.PI * k / 8, r = Tuning.ComputerSiteSpacingKm * (1 + k / 8);
            return nav.NearestLandOf(defender, cx + r * Math.Sin(a), cy + r * Math.Cos(a));
        }
        foreach (var u in side.Afloat.Where(u => (u.Item.IsBattery || u.Item.IsSamSite) && !u.SitePlaced && !u.Sunk && !u.Retired).OrderBy(u => u.Id))
        {
            (double x, double y)? spot = null;
            if (u.Item.IsSamSite)
            {
                double reach = u.Item.RangeOf(WeaponClass.AntiAir);
                foreach (var s in sites.OrderByDescending(s => s.Value / (1 + guards[s])).ThenBy(s => s.Id))
                {
                    var p = SpotNear(s.X, s.Y, near[s]);
                    if (p == null || Km(p.Value.x, p.Value.y, s.X, s.Y) > reach) continue;
                    spot = p;
                    near[s]++;
                    break;
                }
            }
            spot ??= SpotNear(ox, oy, atObjective++);
            if (spot == null) continue;
            (u.X, u.Y) = spot.Value;
            u.Zone = u.PlacedIn = u.Station = u.Destination = Theatre.AreaAt(u.X, u.Y);
            u.Unplaced = false;
            u.SitePlaced = true;
            if (u.Item.IsSamSite)
                foreach (var s in sites.Where(s => Covers(u, s))) guards[s]++;
        }
    }

    /// <summary>Where saves from before Scenario.SpacedSites put every shore site of a watched defender: the human's own
    /// land nearest the objective.</summary>
    (double x, double y)? DefaultSiteSpot()
    {
        var (x, y) = Theatre.Middle(Theatre.Objective);
        return Theatre.Nav()?.NearestLandOf(!PlayAttacker, x, y);
    }
}
