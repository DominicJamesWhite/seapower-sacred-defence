using System;
using System.Collections.Generic;
using System.Linq;
using SacredDefence;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// A human's leading ship's orders across a time jump. Before it, the ship's waypoints, each with its own orders, and its
/// speed order are kept, and the waypoints at fixed points and the speed in knots go to the rules, which sail the ship
/// through them. After it, the ship takes back the waypoints it has not reached, with the rules' way between them, and its
/// speed order. A ship ordered to stop stays where it is, and keeps all its waypoints.
/// </summary>
sealed class ShipOrders
{
    List<WaypointData> waypoints = new List<WaypointData>();
    List<bool> isFixed = new List<bool>();
    SpeedRequest speed;
    /// <summary>The fixed waypoints, in km on the theatre's map, in order.</summary>
    public readonly List<(double x, double y)> Points = new List<(double, double)>();
    /// <summary>Whether the ship had any waypoints (fixed, relative, or patrol-zone) before the jump.</summary>
    public bool HasWaypoints => waypoints.Count > 0;
    /// <summary>The speed ordered, in knots.</summary>
    public double Knots;
    /// <summary>Ordered to stop, or to a speed too slow to count.</summary>
    public bool Stopped;

    /// <summary>Whether a waypoint is at a fixed point, which the rules can sail through: not one relative to a unit or a
    /// patrol zone.</summary>
    internal static bool IsFixed(WaypointData w) => string.IsNullOrEmpty(w._patrolZoneID) && !w._isRelative;

    internal static ShipOrders Keep(ObjectBase o, BattlePlan plan)
    {
        var k = new ShipOrders();
        try
        {
            foreach (var w in o.ExportWaypoints())
            {
                k.waypoints.Add(w);
                k.isFixed.Add(IsFixed(w));
                if (IsFixed(w)) k.Points.Add(plan.KmOf(w._geoposition._latitude, w._geoposition._longitude));
            }
            k.speed = o.Speed.Request;
            k.Knots = o.Speed.GetDemandedSpeedInKnots(o);
            k.Stopped = k.Knots < 0.5;
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not keep the orders of {o.name}: {e.Message}"); }
        return k;
    }

    /// <summary>Gives the ship back its orders, once the rules have it where the jump left it.</summary>
    internal void Restore(ObjectBase o, Campaign c, Unit u, BattlePlan plan)
    {
        try
        {
            if (Stopped || Points.Count == 0)
            {
                if (waypoints.Count > 0) o.ImportWaypoints(waypoints);
            }
            else
            {
                // The rules' way on, with each waypoint not yet reached where its leg ends.
                var (path, stops) = c.PathAndStops(u);
                var fixedAt = Enumerable.Range(0, waypoints.Count).Where(i => isFixed[i]).ToList();
                int first = Math.Max(0, fixedAt.Count - stops.Count), stop = 0;
                for (int i = 0; i < path.Count; i++)
                {
                    bool given = false;
                    while (stop < stops.Count && stops[stop] == i)
                    {
                        if (first + stop < fixedAt.Count)
                        {
                            o.ImportWaypoints(new List<WaypointData> { waypoints[fixedAt[first + stop]] });
                            given = true;
                        }
                        stop++;
                    }
                    if (!given)
                    {
                        var (lat, lon) = plan.LatLonOf(path[i].x, path[i].y);
                        o.setWaypointTask(new GeoPosition(lat, lon), $"Campaign {i + 1}");
                    }
                }
                // Any waypoints after the last fixed one, as one relative to a unit.
                if (stops.Count > 0 && fixedAt.Count > 0) o.ImportWaypoints(waypoints.Skip(fixedAt[^1] + 1).ToList());
            }
            if (speed.Kind != SpeedKind.None)
            {
                // Cap restored speed if propulsion is damaged.
                if ((u.SubsystemMask & 1) != 0 && Knots > 0.5)
                {
                    double cap = Math.Max(6.0, (u.Item.TopKnots > 0 ? u.Item.TopKnots : 20.0) * 0.45);
                    if (Knots > cap)
                    {
                        var capped = new ConstantSpeed((float)cap, o);
                        o.SetSpeedCommand(in capped);
                        return;
                    }
                }
                o.SetSpeedCommand(in speed);
            }
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not give {o.name} its orders back: {e.Message}"); }
    }
}
