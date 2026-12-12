using System;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Shore sites the human defender places on the map:
/// <list type="bullet">
/// <item>A new site waits, unplaced and out of action, until the player gives it a spot on their own land.</item>
/// <item>It then sets up there, out of action for its set-up time.</item>
/// <item>The player may move it later. It packs up, moves and sets up again, out of action meanwhile. An airbase cannot move.</item>
/// </list>
/// The computer's sites, and sites on a map with no land data, stand where the map puts them.
/// </summary>
public partial class Campaign
{
    /// <summary>Whether the human places their shore sites: only as the defender, on a real map.</summary>
    public bool PlacesSites => Human == Player && Theatre.Nav() != null;

    /// <summary>A shore site out of action because it is unplaced, or packing up, moving or setting up.</summary>
    public bool SiteAway(Unit u) => u.Item.IsShore && (u.Unplaced || u.SettingUpUntil > NowMinutes);

    /// <summary>Gives the human's shore site a spot, in km on the map. Returns why not, or null.</summary>
    public string PlaceSite(Unit u, double x, double y)
    {
        if (u == null || !Human.Units.Contains(u) || !u.Item.IsShore || u.Sunk || u.Retired) return "Only your own shore sites can be placed.";
        if (!PlacesSites) return "Shore sites can only be placed on a real map, as the defender.";
        if (u.Item.IsFixedSite || u.Item.IsAirbase && !u.Unplaced) return $"{u.Name} cannot move.";
        if (!Theatre.Nav().IsDefenderLand(x, y)) return "Shore sites can only stand on your own land.";
        bool moving = !u.Unplaced;
        double hours = Tuning.SiteSetUpHours(u.Item) + (moving ? Tuning.SiteTakeDownHours(u.Item) : 0);
        (u.X, u.Y) = (x, y);
        u.Zone = u.PlacedIn = u.Station = u.Destination = Theatre.AreaAt(x, y);
        u.Unplaced = false;
        u.SitePlaced = true;
        u.SettingUpUntil = NowMinutes + hours * 60;
        return null;
    }

    /// <summary>A spot for a shore site the scripted player places: the defender's land nearest the objective.</summary>
    public (double x, double y)? DefaultSiteSpot()
    {
        var (x, y) = Theatre.Middle(Theatre.Objective);
        return Theatre.Nav()?.NearestDefenderLand(x, y);
    }
}
