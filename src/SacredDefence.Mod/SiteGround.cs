using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Moves things ashore to the right ground once the game's terrain is loaded, without putting one on top of another. The
/// rules place them by map squares 2 km across, which can hold some water. The rules keep their own spot for each: the
/// move is nearly always under SettleNm.
/// </summary>
static class SiteGround
{
    /// <summary>How far to look for the right ground, in nm, and in what steps.</summary>
    internal const float SettleNm = 3f, SettleStepNm = 0.05f;
    /// <summary>How far to look for a bought shore site with no land within SettleNm, as on an islet the game does not
    /// draw, and in what steps. Only its side's own land counts that far off.</summary>
    const float FarNm = 20f, FarStepNm = 0.25f;
    /// <summary>The height the game's terrain gives where it is not loaded.</summary>
    internal const float Unknown = -9999f;

    /// <summary>Where shore sites, by unit, and national sites, by site, stand after a move.</summary>
    static readonly Dictionary<int, (double x, double y)> movedUnits = new(), movedSites = new();
    static readonly HashSet<int> settled = new();

    internal static void Drop()
    {
        movedUnits.Clear();
        movedSites.Clear();
        settled.Clear();
    }

    /// <summary>A shore site that arrives in the scene, perhaps at a new spot, is to be checked again.</summary>
    internal static void Forget(int unitId)
    {
        settled.Remove(unitId);
        movedUnits.Remove(unitId);
    }

    /// <summary>The ground taken by everything ashore but one shore site, or one national site, where it stands in the scene.</summary>
    static List<Campaign.Plot> Others(Campaign c, int unitId, int siteId)
    {
        var own = siteId > 0 ? c.SiteById(siteId) : null;
        var plots = new List<Campaign.Plot>();
        foreach (var p in c.Ground())
        {
            if (p.Unit != null ? p.Unit.Id == unitId : own != null && p.Name == own.Row.Name && p.X == own.StandX && p.Y == own.StandY) continue;
            var at = (p.X, p.Y);
            if (p.Unit != null) { if (movedUnits.TryGetValue(p.Unit.Id, out var m)) at = m; }
            else if (c.Sites.FirstOrDefault(s => s.Row.Name == p.Name && s.StandX == p.X && s.StandY == p.Y) is Site s && movedSites.TryGetValue(s.Id, out var n)) at = n;
            plots.Add(new Campaign.Plot(p.Name, at.Item1, at.Item2, p.Km, p.Unit));
        }
        return plots;
    }

    /// <summary>The point nearest a spot whose ground fits and is clear of everything else ashore, or null.</summary>
    static GeoPosition? Nearest(Campaign c, GeoPosition at, double km, List<Campaign.Plot> others, Func<GeoPosition, bool> fits,
        float from = SettleStepNm, float to = SettleNm, float step = SettleStepNm)
    {
        for (float nm = from; nm <= to; nm += step)
        {
            int steps = Math.Max(8, (int)Math.Ceiling(2 * Math.PI * nm / step));
            for (int k = 0; k < steps; k++)
            {
                var p = at.GeoOffsetByDistanceOnHeading(nm, 360f * k / steps);
                var (x, y) = c.Theatre.KmOf(p._latitude, p._longitude);
                if (fits(p) && others.All(o => o.Clear(x, y, km) >= 0)) return p;
            }
        }
        return null;
    }

    /// <summary>The right ground nearest a national site, clear of everything else ashore, or null. Notes the move.</summary>
    internal static GeoPosition? ForSite(Campaign c, int siteId, GeoPosition at, Func<float, bool> fits)
    {
        var site = c.SiteById(siteId);
        if (site == null) return null;
        var to = Nearest(c, at, site.Model.FootprintM / 1000, Others(c, 0, siteId), p =>
        {
            float g = TerrainUtils.GetHeightAt(p);
            return g > Unknown && fits(g);
        });
        if (to is GeoPosition q) movedSites[siteId] = c.Theatre.KmOf(q._latitude, q._longitude);
        return to;
    }

    /// <summary>Stands a land unit on the ground at a point.</summary>
    internal static void PutAt(LandUnit unit, GeoPosition p)
    {
        float g = TerrainUtils.GetHeightAt(p);
        p._height = g;
        var to = Utils.longLatToLocalV3(p, Globals._currentCenterTile);
        to.y = g;
        unit.transform.position = to;
        Physics.SyncTransforms();
        unit._geoPosition = p;
        // The game stands it on the ground at its new point on its next frame.
        unit._correctAltitudeOnSpawn = true;
    }

    /// <summary>
    /// Checks a bought shore site once: if any of its pieces stands in water, all of them move together to the nearest
    /// point where each is on dry land, at most FarNm away. Does nothing until the terrain is loaded there. Air bases, depots and docks stay
    /// where they are.
    /// </summary>
    internal static void Settle(Campaign c, int unitId, List<LandUnit> pieces)
    {
        if (pieces.Count == 0 || settled.Contains(unitId)) return;
        var u = c.Player.Units.Concat(c.Neighbour.Units).FirstOrDefault(v => v.Id == unitId);
        if (u == null || u.Item.IsFixedSite || u.Item.IsAirbase) { settled.Add(unitId); return; }
        var heights = pieces.Select(l => TerrainUtils.GetHeightAt(l._geoPosition)).ToList();
        if (heights.Any(h => h <= Unknown)) return;
        settled.Add(unitId);
        if (heights.All(h => h > 0f)) return;
        var at = pieces[0]._geoPosition;
        // The scene pairs pieces with units by type alone, so a battery's pieces could be another's, far away.
        if (pieces.Any(l => at.HeadingRangeMeters(l._geoPosition).range / 1000 > 2 * Campaign.GroundKm(u.Item) + 0.1)) return;
        // Each piece keeps its place round the first.
        var offsets = pieces.Select(l => (lat: l._geoPosition._latitude - at._latitude, lon: l._geoPosition._longitude - at._longitude)).ToList();
        bool Dry(GeoPosition p) => offsets.All(o => TerrainUtils.GetHeightAt(new GeoPosition(p._latitude + o.lat, p._longitude + o.lon)) > 0f);
        bool OwnDry(GeoPosition p)
        {
            var (x, y) = c.Theatre.KmOf(p._latitude, p._longitude);
            return c.Theatre.Nav()?.IsLandOf(c.Player.Units.Contains(u), x, y) == true && Dry(p);
        }
        var others = Others(c, unitId, 0);
        double km = Campaign.GroundKm(u.Item);
        var to = Nearest(c, at, km, others, Dry) ?? Nearest(c, at, km, others, OwnDry, SettleNm, FarNm, FarStepNm);
        if (to is not GeoPosition q)
        {
            Entry.Log.LogWarning($"{u.Name} {unitId} stands in water, with no clear land of its side within {FarNm} nm.");
            return;
        }
        for (int i = 0; i < pieces.Count; i++) PutAt(pieces[i], new GeoPosition(q._latitude + offsets[i].lat, q._longitude + offsets[i].lon));
        movedUnits[unitId] = c.Theatre.KmOf(q._latitude, q._longitude);
        Entry.Log.LogInfo(FormattableString.Invariant($"{u.Name} {unitId} moved {at.HeadingRangeMeters(q).range:0} m out of the water."));
    }
}
