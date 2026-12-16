using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Keeps the computer's aircraft and ships out of airspace and waters closed to them (Campaign.ClosedAirspace and
/// ClosedWaters), as the game's own AI knows no borders. Checked each second of mission time:
/// <list type="bullet">
/// <item>An aircraft whose course would take it into closed airspace within Tuning.BorderLookAheadAirSeconds, or that is
/// already inside, is ordered home. One already ordered home is left alone.</item>
/// <item>A ship whose course would take it into closed waters within Tuning.BorderLookAheadSeaSeconds, or that is already
/// inside, loses its waypoints and is sent to the nearest sea square outside them. A ship is turned at most once a
/// minute, so the game's AI and this do not fight over it at every check.</item>
/// </list>
/// Courses are measured from where each unit was at the last check. The human's forces are never turned.
/// </summary>
static class BorderWatch
{
    static readonly Dictionary<ObjectBase, (double x, double y, double t)> last = new Dictionary<ObjectBase, (double x, double y, double t)>();
    static readonly Dictionary<ObjectBase, double> turned = new Dictionary<ObjectBase, double>();
    static double checkedAt = double.NegativeInfinity;

    internal static void Tick(Campaign c, BattlePlan plan)
    {
        if (c == null || plan == null || c.Theatre.Nav() is not Navigation nav) return;
        double now = GameTime.missionElapsedTime;
        if (now - checkedAt < 1) return;
        checkedAt = now;
        var side = c.Computer;
        var tf = Globals._enemyTaskforce;
        var objects = Singleton<ObjectsManager>.Instance?._listOfAllObjects;
        if (objects == null || tf == null) return;
        var closedWaters = c.ClosedWaters(side);
        foreach (var o in objects)
        {
            if (o == null || o.IsDestroyed || !o.isUnit() || o._taskforce != tf || o._geoPosition == null) continue;
            bool air = o is Aircraft a ? a._isInFlight : o is Helicopter h && h._isInFlight;
            bool ship = o is Vessel || o is Submarine;
            if (!air && !ship) continue;
            var (x, y) = plan.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
            bool had = last.TryGetValue(o, out var was);
            last[o] = (x, y, now);
            if (!had || now <= was.t) continue;
            double ahead = (air ? Tuning.BorderLookAheadAirSeconds : Tuning.BorderLookAheadSeaSeconds) / (now - was.t);
            double px = x + (x - was.x) * ahead, py = y + (y - was.y) * ahead;
            try
            {
                if (air)
                {
                    if (o.CurrentOrder.Value?.OrderType == global::SeaPower.Order.Type.ReturnToBase || o._homeBase == null) continue;
                    if (c.MayFly(side, x, y) && c.MayFly(side, px, py)) continue;
                    BattleWatcher.ClearWaypoints(o);
                    o.setOrder(global::SeaPower.Order.Type.ReturnToBase, o._homeBase, displayOrderText: false);
                    Entry.Log.LogInfo($"Borders: {o.name} ordered home short of closed airspace.");
                }
                else
                {
                    if (closedWaters == Realm.Open) continue;
                    bool Closed(double qx, double qy) => nav.IsSea(qx, qy) && nav.RealmAt(qx, qy) == closedWaters;
                    if (!Closed(x, y) && !Closed(px, py)) continue;
                    if (turned.TryGetValue(o, out var at) && now - at < 60) continue;
                    turned[o] = now;
                    var to = nav.NearestWhere(x, y, atSea: true, (qx, qy) => !Closed(qx, qy));
                    if (to == null) continue;
                    BattleWatcher.ClearWaypoints(o);
                    var route = nav.Path(x, y, to.Value.x, to.Value.y, closedWaters);
                    for (int i = 0; i < route.Count; i++)
                    {
                        var (lat, lon) = plan.LatLonOf(route[i].x, route[i].y);
                        o.setWaypointTask(new GeoPosition(lat, lon), i + 1 == route.Count ? "Campaign border" : $"Campaign border {i + 1}");
                    }
                    Entry.Log.LogInfo($"Borders: {o.name} turned away from closed waters.");
                }
            }
            catch (Exception e) { Entry.Log.LogWarning($"Borders: could not turn {o.name}: {e.Message}"); }
        }
        foreach (var gone in last.Keys.Where(k => k == null || k.IsDestroyed).ToList()) { last.Remove(gone); turned.Remove(gone); }
    }

    /// <summary>Forgets every unit, as a mission ends.</summary>
    internal static void Drop()
    {
        last.Clear();
        turned.Clear();
        checkedAt = double.NegativeInfinity;
    }
}
