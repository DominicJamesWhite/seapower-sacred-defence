using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Tactical shipboard helicopter controller for computer-commanded surface groups (and defender in Spectator mode):
/// <list type="bullet">
/// <item>Uses organic shipboard helicopter decks on escorts/cruisers/carriers without requiring Shipyard micromanagement
/// or starving carrier air wings.</item>
/// <item>Enforces a strict task-group airborne cap (at most 2 ASW helos and 1 OTHT helo per group) to prevent FPS collapse
/// and helo spam across large fleets.</item>
/// <item>OTHT radar helo orbits are strictly restricted to Soviet datalink-SSM groups carrying Ka-25Ts (wp_ka-25ts) when
/// no MPA/AEW covers the threat axis—never pushing Western SH-2F/Lynx out 30 nm with radar blazing.</item>
/// <item>Launches datum-prosecution ASW helos when a hostile submarine is tracked on the side's PlottingTable within
/// 45 nm, and inner-screen dipping/sonobuoy helos ahead of advancing groups.</item>
/// </list>
/// </summary>
static class HeloControl
{
    const double UnitsPerNm = 27.559496, KmPerNm = 1.852;
    const double DatumRangeNm = 45;
    const double OthtStandoffNm = 25;
    const double ScreenAheadNm = 8;
    const double FighterThreatNm = 40;
    const int MaxAswPerGroup = 2;
    const double LaunchCooldownSeconds = 1200;

    static readonly Dictionary<ObjectBase, double> nextLaunch = new Dictionary<ObjectBase, double>();

    internal static void Drop() => nextLaunch.Clear();

    /// <summary>Runs every 10 game minutes of war from EnemyAirStaff.Step.</summary>
    internal static void Step(Campaign c, BattlePlan plan, Side own, Taskforce side)
    {
        if (side == null || c.Rough) return;
        double now = GameTime.missionElapsedTime;
        foreach (var dead in nextLaunch.Keys.Where(o => o == null || o.IsDestroyed).ToList()) nextLaunch.Remove(dead);

        var allUnits = Singleton<ObjectsManager>.Instance?._listOfAllUnits;
        if (allUnits == null) return;

        // Gather airborne helicopters, AEW/MPA cover, and known hostile contacts (FoW-honest).
        var airborneHelos = allUnits.Where(o => o is Helicopter { _isInFlight: true } && !o.IsDestroyed && o._taskforce == side && o._geoPosition != null).ToList();
        var wideScouts = allUnits.Where(o => o is Aircraft { _isInFlight: true } && !o.IsDestroyed && o._taskforce == side && o._geoPosition != null
            && (o.HasRole(ObjectBaseParameters.UnitRoles.AEW) || o.HasRole(ObjectBaseParameters.UnitRoles.MPA))).ToList();

        var hostileSubs = new List<GeoPosition>();
        var hostileFighters = new List<GeoPosition>();
        foreach (var kv in side.PlottingTable.LocalVehicles.ToList())
        {
            var (o, v) = (kv.Key, kv.Value);
            if (o == null || o.IsDestroyed || v == null || v.IsDormant.Value || !v.PositionEstimate.HasValue) continue;
            if (!o.isUnit() || !v.IsClassified || side.RelationshipTo(o._taskforce) != RelationsState.Hostile) continue;
            if (o is Submarine) hostileSubs.Add(v.PositionEstimate.Value.Item1);
            else if (o is Aircraft && (v.DetectingSensors & SensorSystem.SensorTypeSet.ESM) != 0) hostileFighters.Add(v.PositionEstimate.Value.Item1);
        }

        // Recall airborne OTHT helos if hostile fighter radar ESM appears nearby.
        foreach (var h in airborneHelos)
        {
            if (h._obp?._objectIniName != "wp_ka-25ts") continue;
            if (hostileFighters.Any(f => f.GetDistance(h._geoPosition) / UnitsPerNm <= FighterThreatNm)
                && h._homeBase != null && h.CurrentOrder.Value?.OrderType != global::SeaPower.Order.Type.ReturnToBase)
                h.setOrder(global::SeaPower.Order.Type.ReturnToBase, h._homeBase, displayOrderText: false);
        }

        // Group live helo-capable ships by formation/task group.
        var decks = allUnits.Where(o => o is Vessel && !o.IsDestroyed && o._taskforce == side && o._geoPosition != null
            && o._obp?._flightDeck is FlightDeck fd && !fd._aiDisabled && !fd.Inoperable.Value).ToList();
        if (decks.Count == 0) return;

        var unitsById = own.Afloat.ToDictionary(u => u.Id);
        var liveIds = BattleWatcher.LiveUnits().Where(l => l.side == (own == c.Human ? 1 : 2))
            .GroupBy(l => l.unit).ToDictionary(g => g.Key, g => g.First().id);

        foreach (var group in decks.GroupBy(o => o.Formation?.LeaderStation?.UnitObject ?? o))
        {
            var leader = group.Key;
            if (leader == null || leader.IsDestroyed || leader._geoPosition == null) continue;
            var members = group.ToList();

            // Count already-airborne helos belonging to this group.
            int aswAloft = airborneHelos.Count(h => h._homeBase != null && members.Contains(h._homeBase) && h._obp?._objectIniName != "wp_ka-25ts");
            int othtAloft = airborneHelos.Count(h => h._homeBase != null && members.Contains(h._homeBase) && h._obp?._objectIniName == "wp_ka-25ts");

            // 1. Datum prosecution: if a hostile submarine is tracked within 45 nm, dispatch 1–2 ASW helos.
            var nearSub = hostileSubs.OrderBy(p => p.GetDistance(leader._geoPosition)).FirstOrDefault();
            if (nearSub != null && nearSub.GetDistance(leader._geoPosition) / UnitsPerNm <= DatumRangeNm && aswAloft < MaxAswPerGroup)
            {
                var (ship, helo) = PickReadyDeck(members, now, otht: false);
                if (ship != null && LaunchAsw(plan, ship, helo, nearSub, now))
                {
                    aswAloft++;
                    continue;
                }
            }

            // 2. Soviet datalink OTHT (strictly Ka-25Ts) when group has long-range SSMs and no AEW/MPA nearby.
            bool hasLongSsm = members.Any(m => liveIds.TryGetValue(m, out int id) && unitsById.TryGetValue(id, out var u) && u.Item.RangeOf(WeaponClass.AntiShip) > 60);
            bool scoutCovered = wideScouts.Any(s => s._geoPosition.GetDistance(leader._geoPosition) / UnitsPerNm <= 120);
            bool fighterDanger = hostileFighters.Any(f => f.GetDistance(leader._geoPosition) / UnitsPerNm <= FighterThreatNm + OthtStandoffNm);
            if (hasLongSsm && othtAloft == 0 && !scoutCovered && !fighterDanger)
            {
                var (othtShip, _) = PickReadyDeck(members, now, otht: true);
                if (othtShip != null)
                    LaunchOtht(c, plan, own, side, othtShip, leader, now);
            }

            // 3. Inner ASW screen: keep 1 dipping/sonobuoy helo ahead of advancing carrier/large ASW groups.
            if (aswAloft == 0 && members.Count >= 2)
            {
                var (ship, helo) = PickReadyDeck(members, now, otht: false);
                if (ship != null)
                {
                    var (lx, ly) = plan.KmOf(leader._geoPosition._latitude, leader._geoPosition._longitude);
                    double bearing = leader.transform.eulerAngles.y * Math.PI / 180.0;
                    var (lat, lon) = plan.LatLonOf(lx + ScreenAheadNm * KmPerNm * Math.Sin(bearing), ly + ScreenAheadNm * KmPerNm * Math.Cos(bearing));
                    LaunchAsw(plan, ship, helo, new GeoPosition(lat, lon), now);
                }
            }
        }
    }

    static (ObjectBase ship, VehicleTypeOnBoard helo) PickReadyDeck(List<ObjectBase> members, double now, bool otht)
    {
        foreach (var ship in members)
        {
            if (nextLaunch.GetValueOrDefault(ship, 0) > now) continue;
            var deck = ship._obp._flightDeck;
            if (otht)
            {
                var v = deck.GetVehicleByName("wp_ka-25ts");
                if (v != null && v.Numbers > 0 && deck.CanOperateHelicopterInCurrentSeaState(v)) return (ship, v);
            }
            else
            {
                var v = deck._vehiclesOnBoard?.FirstOrDefault(x => x._type == VehicleType.Helicopter && x.Numbers > 0 && x._fileName != "wp_ka-25ts" && deck.CanOperateHelicopterInCurrentSeaState(x));
                if (v != null) return (ship, v);
            }
        }
        return (null, null);
    }

    static bool LaunchAsw(BattlePlan plan, ObjectBase ship, VehicleTypeOnBoard v, GeoPosition target, double now)
    {
        if (v == null) return false;
        double alt = 400 * AirJump.UnityPerFoot;
        var (tx, ty) = plan.KmOf(target._latitude, target._longitude);
        var pts = new List<GeoPosition>();
        foreach (var (dx, dy) in new[] { (0.0, 4.0), (4.0, 0.0), (0.0, -4.0), (-4.0, 0.0) })
        {
            var (lat, lon) = plan.LatLonOf(tx + dx, ty + dy);
            pts.Add(new GeoPosition(lat, lon, alt));
        }
        if (!ship.FlightDeckLaunchUnit(v._fileName, new LaunchTaskParameters { _missionType = FlightDeckTask.MissionType.SearchAndDestroyASW, _waypoints = pts }))
            return false;
        nextLaunch[ship] = now + LaunchCooldownSeconds;
        Entry.Log.LogInfo($"HeloControl: {ship.name} launched ASW {v._fileName} toward datum.");
        return true;
    }

    static void LaunchOtht(Campaign c, BattlePlan plan, Side own, Taskforce side, ObjectBase ship, ObjectBase leader, double now)
    {
        var (lx, ly) = plan.KmOf(leader._geoPosition._latitude, leader._geoPosition._longitude);
        double bearing = leader.transform.eulerAngles.y * Math.PI / 180.0;
        double tx = lx + OthtStandoffNm * KmPerNm * Math.Sin(bearing);
        double ty = ly + OthtStandoffNm * KmPerNm * Math.Cos(bearing);
        var (sx, sy) = AirControl.SafeSearchPoint(c, plan, own, side, tx, ty, lx, ly);
        double alt = 1800 * AirJump.UnityPerFoot;
        var pts = new List<GeoPosition>();
        for (int lap = 0; lap < 4; lap++)
            foreach (var (dx, dy) in new[] { (0.0, 6.0), (6.0, 0.0), (0.0, -6.0), (-6.0, 0.0) })
            {
                var (lat, lon) = plan.LatLonOf(sx + dx, sy + dy);
                pts.Add(new GeoPosition(lat, lon, alt));
            }
        if (!ship.FlightDeckLaunchUnit("wp_ka-25ts", new LaunchTaskParameters { _missionType = FlightDeckTask.MissionType.Recon, _waypoints = pts }))
            return;
        nextLaunch[ship] = now + LaunchCooldownSeconds;
        Entry.Log.LogInfo($"HeloControl: {ship.name} launched Ka-25Ts OTHT standoff orbit.");
    }
}
