using System;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Shore sites the human places on the map, as the defender or the attacker:
/// <list type="bullet">
/// <item>A new site waits, unplaced and out of action, until the player gives it a spot on their own land.</item>
/// <item>It then sets up there, out of action for its set-up time.</item>
/// <item>The player may move it later. It packs up, moves and sets up again, out of action meanwhile. An airbase cannot move.</item>
/// </list>
/// The computer's sites, and sites on a map with no land data, stand where the map puts them.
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
        if (u.Item.IsFixedSite || u.Item.IsAirbase && !u.Unplaced) return $"{u.Name} cannot move.";
        if (!OnHumanLand(x, y)) return "Shore sites can only stand on your own land.";
        bool moving = !u.Unplaced;
        double hours = Tuning.SiteSetUpHours(u.Item) + (moving ? Tuning.SiteTakeDownHours(u.Item) : 0);
        (u.X, u.Y) = (x, y);
        u.Zone = u.PlacedIn = u.Station = u.Destination = Theatre.AreaAt(x, y);
        u.Unplaced = false;
        u.SitePlaced = true;
        u.SettingUpUntil = NowMinutes + hours * 60;
        return null;
    }

    /// <summary>
    /// The computer places its new anti-air and shore missile sites, on either side, by what each is for:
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
    void PlaceComputerSites()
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

    /// <summary>A spot for a shore site the scripted player places: the human's own land nearest the objective.</summary>
    public (double x, double y)? DefaultSiteSpot()
    {
        var (x, y) = Theatre.Middle(Theatre.Objective);
        return Theatre.Nav()?.NearestLandOf(!PlayAttacker, x, y);
    }
}
