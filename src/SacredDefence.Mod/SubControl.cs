using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Out-of-contact submarine depth and snorkel discipline for computer-commanded submarines (and defender in Spectator mode):
/// <list type="bullet">
/// <item>Strictly yields to Sea Power's native submarine AI whenever the boat is evading torpedoes or within 12 nm of a
/// hostile warship, so it never fights native TMA/attack/evasion behavior.</item>
/// <item>In deep water (&gt;80 m), keeps patrolling/transiting submarines below Sea Power's active sonic layer
/// (CurrentLayerDepth); in shallow straits, holds shallow submerged depth.</item>
/// <item>SSK snorkel ESM discipline: if any hostile airborne radar ESM is on the side's PlottingTable and battery is
/// above 15%, retracts the snorkel mast and dives below periscope depth.</item>
/// </list>
/// </summary>
static class SubControl
{
    const double UnitsPerNm = 27.559496;
    const double YieldCombatNm = 12;
    const float CriticalBatteryPct = 15f;
    const double CheckIntervalSeconds = 60;

    static double nextCheck = double.NegativeInfinity;

    internal static void Drop() => nextCheck = double.NegativeInfinity;

    internal static void Tick(Campaign c)
    {
        if (c == null || c.Phase != Phase.War) return;
        double now = GameTime.missionElapsedTime;
        if (now < nextCheck) return;
        nextCheck = now + CheckIntervalSeconds;
        Command(c, c.Computer, Globals._enemyTaskforce, 2);
        if (Spectator.Flying) Command(c, c.Human, Globals._playerTaskforce, 1);
    }

    static void Command(Campaign c, Side own, Taskforce side, int sideNum)
    {
        if (side == null) return;
        var units = own.Afloat.ToDictionary(u => u.Id);
        // Track local positions of hostile airborne radars heard on ESM (only abort snorkel when within ~55 nm of the sub).
        var airRadars = new List<GeoPosition>();
        var hostileSurface = new List<GeoPosition>();
        foreach (var kv in side.PlottingTable.LocalVehicles.ToList())
        {
            var (o, v) = (kv.Key, kv.Value);
            if (o == null || o.IsDestroyed || v == null || v.IsDormant.Value || !v.PositionEstimate.HasValue) continue;
            if (!o.isUnit() || side.RelationshipTo(o._taskforce) != RelationsState.Hostile) continue;
            if (o.IsAirUnit && (v.DetectingSensors & SensorSystem.SensorTypeSet.ESM) != 0) airRadars.Add(v.PositionEstimate.Value.Item1);
            if (o is Vessel && v.IsClassified) hostileSurface.Add(v.PositionEstimate.Value.Item1);
        }

        float layerFt = Singleton<SeaPower.Environment>.InstanceExists()
            ? Singleton<SeaPower.Environment>.Instance.CurrentLayerDepth : 200f;

        foreach (var (id, sNum, obj) in BattleWatcher.LiveUnits())
        {
            if (sNum != sideNum || obj is not Submarine sub || sub.IsDestroyed || sub._geoPosition == null) continue;
            if (!units.TryGetValue(id, out var u)) continue;
            // Yield immediately to Sea Power's native AI during torpedo evasion or active close engagement.
            if (sub.HasObservedIdentifiedInboundWeapon() || (sub._incomingWeapons != null && sub._incomingWeapons.Count > 0)) continue;
            if (hostileSurface.Any(p => p.GetDistance(sub._geoPosition) / UnitsPerNm <= YieldCombatNm)) continue;

            try
            {
                bool localAirThreat = airRadars.Any(p => p.GetDistance(sub._geoPosition) / UnitsPerNm <= 55);
                float battery = sub.BatteryChargePercentage != null ? sub.BatteryChargePercentage.Value : 100f;
                // SSK snorkel ESM discipline: retract snorkel and dive if a hostile air radar is nearby and battery > 15%.
                if (!u.Item.Nuclear && sub.isSnorkelMastOut() && localAirThreat && battery > CriticalBatteryPct)
                {
                    sub.setSnorkelMastOutState(false);
                    sub.setPresetDepth(2, false);
                    continue;
                }
                // Do not fight Sea Power's native AI when a low-battery SSK is climbing to snorkel.
                if (!u.Item.Nuclear && battery < 40f) continue;

                // Out-of-contact depth discipline: sit below the active sonic layer where water depth allows (>80 m).
                float waterDepthM = -TerrainUtils.GetRealHeightInMetersAt(sub._geoPosition);
                if (waterDepthM > 80f && waterDepthM < 9000f && !sub.isSnorkelMastOut())
                {
                    int targetPreset = 2; // Shallow by default
                    for (int preset = 2; preset <= 4; preset++)
                    {
                        float presetFt = sub.GetPresetDepthFeet(preset);
                        if (presetFt > layerFt + 30f && presetFt * 0.3048f < waterDepthM - 30f)
                        {
                            targetPreset = preset;
                            break;
                        }
                    }
                    if (sub._currentPresetDepth != targetPreset)
                        sub.setPresetDepth(targetPreset, false);
                }
            }
            catch (Exception e) { Entry.Log.LogWarning($"SubControl of {sub.name}: {e.Message}"); }
        }
    }
}

/// <summary>
/// Supplies our seasonal SeaTemperature.Layer() thermocline depth whenever Sea Power's own _layerDepths grid has no
/// entry for a theatre/cell (or cuts off at 500 ft in 80–150 m shelf water), preventing "Thermal Layer: 0ft" in
/// deep-enough campaign seas.
/// </summary>
[HarmonyPatch(typeof(SeaPower.Environment), "getLayerHeight")]
static class ThermalLayerPatch
{
    static void Postfix(GeoPosition geoPosition, ref float __result, ref float ____currentLayerDepth)
    {
        if (Math.Abs(__result) > 1e-4f) return;
        var c = Session.Commands?.Campaign;
        if (c == null || BattleWatcher.Plan == null || geoPosition == null) return;
        float waterDepthM = -TerrainUtils.GetRealHeightInMetersAt(geoPosition);
        if (waterDepthM < 80f || waterDepthM > 12000f) return;
        var (strength, depthM) = SeaTemperature.Layer(c.Theatre.Place?.Name, c.Now, waterDepthM, c.SeaState);
        if (strength <= 0 || depthM <= 0) return;
        float depthFt = (float)(depthM * 3.28084);
        ____currentLayerDepth = depthFt;
        __result = -(float)(depthFt * AirJump.UnityPerFoot);
    }
}
