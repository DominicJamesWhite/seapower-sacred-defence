using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Tactical air AI control in the tactical view: keeps computer-commanded aircraft (the enemy's, and in a watched campaign
/// the defender's too) under doctrinal control rather than letting Sea Power's native Weapons-Free AI chase targets blindly
/// into enemy SAM networks or charge with short-range heatseekers while BVR-armed fighters are airborne.
/// <list type="bullet">
/// <item>SAM WEZ avoidance: tracks known enemy SAM sites and SAM-armed ships strictly from the side's own PlottingTable
/// (plus recently dormant contacts and observed SAM launch origins), radar-horizon capped, with SARH post-launch margin
/// and an InnerDefenseNm hard override so parked SAM ships cannot paralyze base/carrier defense.</item>
/// <item>BVR-first discipline: WVR-only fighters hold back from offensive fighter engagements when BVR-armed friendlies are
/// already airborne in sector; BVR-Winchester fighters RTB instead of diving into dogfights; closer WVR-only fighters never
/// block fresh BVR-armed fighters from shooting.</item>
/// <item>FoW-honest 5-tier target prioritization: self-defense &amp; forward-quarter ASMs, bombers/strikers, AEW/MPA/EW,
/// escort fighters (with commit cap to prevent baiting), and helicopters/cold egressers.</item>
/// <item>Doctrinal leash &amp; cold-aspect gating: clamped by each aircraft's combat radius, with hysteresis once committed.</item>
/// </list>
/// </summary>
static class AirControl
{
    const double UnitsPerNm = 27.559496;
    const double KmPerNm = 1.852;
    const double MinSamRangeNm = 5.0;
    const double DormantSamSeconds = 900.0;
    const double DormantUncertaintyNm = 5.0;
    const double PopUpSamRangeNm = 25.0;
    const double PopUpSamSeconds = 600.0;
    const double SarhMarginNm = 8.0;
    const double SelfDefenseNm = 30.0;
    const double WvrFighterLeashNm = 45.0;
    const double BvrSupportCapNm = 80.0;
    const double EgressCheckSeconds = 5.0;
    const double EgressMarginNm = 8.0;
    const int EscortCommitCap = 2;

    internal enum TargetTier
    {
        ImmediateThreat = 1,
        Bomber = 2,
        Support = 3,
        Fighter = 4,
        Low = 5,
    }

    internal readonly struct SamThreat
    {
        public readonly Vector3 Pos;
        public readonly GeoPosition Geo;
        public readonly double RangeNm;
        public readonly bool IsLand;
        public SamThreat(Vector3 pos, GeoPosition geo, double rangeNm, bool isLand)
        {
            Pos = pos; Geo = geo; RangeNm = rangeNm; IsLand = isLand;
        }
    }

    sealed class ThreatCache
    {
        public double At = double.NegativeInfinity;
        public List<SamThreat> Threats = new List<SamThreat>();
    }

    static readonly Dictionary<Taskforce, ThreatCache> threatCaches = new Dictionary<Taskforce, ThreatCache>();
    static readonly Dictionary<(Taskforce side, ObjectBase unit), (Vector3 pos, GeoPosition geo, double rangeNm, bool isLand, double at)> rememberedSams
        = new Dictionary<(Taskforce, ObjectBase), (Vector3, GeoPosition, double, bool, double)>();
    static readonly Dictionary<(Taskforce side, int missileId), (Vector3 pos, GeoPosition geo, double at)> popUpSams
        = new Dictionary<(Taskforce, int), (Vector3, GeoPosition, double)>();
    static readonly Dictionary<ObjectBase, double> nextEgressCheck = new Dictionary<ObjectBase, double>();
    static readonly HashSet<Aircraft> detachedForEgress = new HashSet<Aircraft>();

    internal static void Drop()
    {
        threatCaches.Clear();
        rememberedSams.Clear();
        popUpSams.Clear();
        nextEgressCheck.Clear();
        detachedForEgress.Clear();
    }

    /// <summary>Across a time jump: clears ephemeral per-frame/pop-up state, retains located fixed shore SAMs permanently
    /// until destroyed, and ages mobile ship SAM memory by jumpedSeconds.</summary>
    internal static void OnJump(double jumpedSeconds)
    {
        threatCaches.Clear();
        popUpSams.Clear();
        nextEgressCheck.Clear();
        detachedForEgress.Clear();
        double now = GameTime.missionElapsedTime;
        foreach (var kv in rememberedSams.ToList())
        {
            var (_, unit) = kv.Key;
            var val = kv.Value;
            if (unit == null || unit.IsDestroyed) { rememberedSams.Remove(kv.Key); continue; }
            if (val.isLand)
            {
                // Fixed shore SAM sites are permanent order-of-battle intelligence until destroyed.
                rememberedSams[kv.Key] = (val.pos, val.geo, val.rangeNm, true, now);
                continue;
            }
            double shifted = val.at - jumpedSeconds;
            if (now - shifted > DormantSamSeconds) rememberedSams.Remove(kv.Key);
            else rememberedSams[kv.Key] = (val.pos, val.geo, val.rangeNm, false, shifted);
        }
    }

    // ---------- Scoping & Doctrine ----------

    internal static bool IsComputerAir(ObjectBase o) =>
        BattleWatcher.Plan != null
        && Session.Commands?.Campaign is { Phase: Phase.War }
        && o != null && !o.IsDestroyed && o.IsAirUnit && o._taskforce != null
        && (o._taskforce == Globals._enemyTaskforce
            || (Spectator.Flying && o._taskforce == Globals._playerTaskforce))
        && !(o is Aircraft ac && ac._playerCommandOverride);

    internal static bool IsComputerBase(ObjectBase o) =>
        BattleWatcher.Plan != null
        && Session.Commands?.Campaign is { Phase: Phase.War }
        && o != null && !o.IsDestroyed && o._taskforce != null
        && (o._taskforce == Globals._enemyTaskforce
            || (Spectator.Flying && o._taskforce == Globals._playerTaskforce));

    static Side SideOf(Campaign c, Taskforce tf) => tf == Globals._playerTaskforce ? c.Human : c.Computer;

    internal static WarConcept ConceptOf(Taskforce tf)
    {
        var c = Session.Commands?.Campaign;
        return c == null ? WarConcept.All[0] : c.ConceptOf(SideOf(c, tf));
    }

    internal static bool IsEvadingMissile(Aircraft a)
    {
        var state = a.StateMachine?.CurrentState;
        if (state == null) return false;
        string name = state.GetType().Name;
        return name.Contains("Evasion") || name.Contains("Evade");
    }

    internal static bool IsArmedStriker(Aircraft a)
    {
        if (a._currentLoadoutCapabilities.CanStrike) return true;
        var strikes = a._taskforce?._airStrikes;
        if (strikes != null)
            for (int i = 0; i < strikes.Count; i++)
            {
                var s = strikes[i];
                if (s != null && !s._isFinished && s._attackAircraft.Contains(a))
                    return true;
            }
        return false;
    }

    internal static bool IsStrikeEscort(Aircraft a, out ObjectBase packageAnchor)
    {
        packageAnchor = null;
        var strikes = a._taskforce?._airStrikes;
        if (strikes == null) return false;
        for (int i = 0; i < strikes.Count; i++)
        {
            var s = strikes[i];
            if (s != null && !s._isFinished && s._escortFighters.Contains(a))
            {
                packageAnchor = s._attackFormation?.LeaderStation?.UnitObject;
                if (packageAnchor == null || packageAnchor.IsDestroyed)
                    packageAnchor = s._attackAircraft.FirstOrDefault(u => u != null && !u.IsDestroyed);
                return true;
            }
        }
        return false;
    }

    internal static bool IsReturningOrRefuelling(Aircraft a)
    {
        var ord = a.CurrentOrder.Value?.OrderType;
        if (ord == SeaPower.Order.Type.ReturnToBase || ord == SeaPower.Order.Type.Refuel) return true;
        var st = a.StateMachine?.CurrentState;
        return st is AircraftStates.ReturnToBase or AircraftStates.BingoFuel or AircraftStates.Winchester;
    }

    internal static bool IsDetachedForEgress(Aircraft a) => detachedForEgress.Contains(a);

    internal static bool HasBvr(Aircraft a) => a._currentLoadoutCapabilities.HasMLRAAM;
    internal static bool IsWvrOnly(Aircraft a) => !a._currentLoadoutCapabilities.HasMLRAAM && a._currentLoadoutCapabilities._hasSRAAM;
    internal static bool IsBvrWinchester(Aircraft a) => a._initialLoadoutCapabilities.HasMLRAAM && !a._currentLoadoutCapabilities.HasMLRAAM;

    static bool HasSarhBvr(Aircraft a)
    {
        if (a.AmmunitionAmountDictionary == null || a.AmmunitionNameToAmmunitionDictionary == null) return false;
        foreach (var kv in a.AmmunitionAmountDictionary)
        {
            if (kv.Value < 1) continue;
            if (a.AmmunitionNameToAmmunitionDictionary.TryGetValue(kv.Key, out var ammo) && ammo?._ap != null
                && ammo._ap._type == Ammunition.Type.Missile
                && ammo._ap._targetType == Ammunition.Target.AAW
                && ammo._ap._requiresGuidance
                && ammo._ap._launchRangesInUnity.y / UnitsPerNm > 12.0)
                return true;
        }
        return false;
    }

    // ---------- Known Enemy SAM Threat Map (FoW-Honest) ----------

    internal static List<SamThreat> GetSamThreats(Taskforce side)
    {
        double now = GameTime.missionElapsedTime;
        if (!threatCaches.TryGetValue(side, out var cache)) threatCaches[side] = cache = new ThreatCache();
        if (now - cache.At < 1.0 && now >= cache.At) return cache.Threats;

        cache.At = now;
        var list = new List<SamThreat>();
        var activeUnits = new HashSet<ObjectBase>();

        if (side?.PlottingTable?.LocalVehicles != null)
        {
            foreach (var kv in side.PlottingTable.LocalVehicles)
            {
                var o = kv.Key;
                var v = kv.Value;
                if (o == null || o.IsDestroyed || v == null || !v.PositionEstimate.HasValue) continue;

                // Pop-up SAM launch detection: record first seen position of hostile AAW missiles.
                if (o is Missile m && m._ap != null && m._ap._targetType == Ammunition.Target.AAW
                    && side.RelationshipTo(o._taskforce) == RelationsState.Hostile)
                {
                    var key = (side, o.UniqueID);
                    if (!popUpSams.ContainsKey(key))
                    {
                        var mGeo = v.PositionEstimate.Value.Item1;
                        var mPos = Utils.longLatToLocalV3(mGeo, Globals._currentCenterTile);
                        popUpSams[key] = (mPos, mGeo, now);
                    }
                    continue;
                }

                if (v.IsDormant.Value || !v.IsClassified) continue;
                if (!(o is Vessel || o is LandUnit)) continue;
                if (side.RelationshipTo(o._taskforce) != RelationsState.Hostile) continue;

                // Use _initialLoadoutCapabilities so the AI does not cheat by reading depleted enemy SAM magazines.
                double rangeNm = o._initialLoadoutCapabilities.Range_AAW / UnitsPerNm;
                if (rangeNm <= MinSamRangeNm) continue;

                var geo = v.PositionEstimate.Value.Item1;
                var pos = Utils.longLatToLocalV3(geo, Globals._currentCenterTile);
                bool isLand = o is LandUnit;
                activeUnits.Add(o);
                rememberedSams[(side, o)] = (pos, geo, rangeNm, isLand, now);
                list.Add(new SamThreat(pos, geo, rangeNm, isLand));
            }
        }

        // Retain recently dormant classified SAM contacts with a small uncertainty margin.
        var staleUnits = new List<(Taskforce, ObjectBase)>();
        foreach (var kv in rememberedSams)
        {
            if (kv.Key.side != side) continue;
            if (kv.Key.unit == null || kv.Key.unit.IsDestroyed || now - kv.Value.at > DormantSamSeconds || now < kv.Value.at)
            {
                staleUnits.Add(kv.Key);
                continue;
            }
            if (!activeUnits.Contains(kv.Key.unit))
                list.Add(new SamThreat(kv.Value.pos, kv.Value.geo, kv.Value.rangeNm + DormantUncertaintyNm, kv.Value.isLand));
        }
        foreach (var k in staleUnits) rememberedSams.Remove(k);

        // Include recent pop-up SAM origins.
        var stalePopUps = new List<(Taskforce, int)>();
        foreach (var kv in popUpSams)
        {
            if (kv.Key.side != side) continue;
            if (now - kv.Value.at > PopUpSamSeconds || now < kv.Value.at)
            {
                stalePopUps.Add(kv.Key);
                continue;
            }
            list.Add(new SamThreat(kv.Value.pos, kv.Value.geo, PopUpSamRangeNm, isLand: false));
        }
        foreach (var k in stalePopUps) popUpSams.Remove(k);

        cache.Threats = list;
        return list;
    }

    /// <summary>Radar-horizon capped effective SAM radius in nm against an aircraft at acAltFt.</summary>
    static double EffectiveSamRadiusNm(SamThreat sam, double acAltFt)
    {
        double radarFt = sam.IsLand ? 150.0 : 100.0;
        double altFt = Math.Max(500.0, acAltFt);
        double horizonNm = 1.23 * (Math.Sqrt(radarFt) + Math.Sqrt(altFt));
        return Math.Min(sam.RangeNm, Math.Max(horizonNm, 15.0));
    }

    static double DistNm(Vector3 a, Vector3 b)
    {
        double dx = a.x - b.x, dz = a.z - b.z;
        return Math.Sqrt(dx * dx + dz * dz) / UnitsPerNm;
    }

    static double SegmentPointDistNm(Vector3 a, Vector3 b, Vector3 p)
    {
        double ax = a.x, az = a.z, bx = b.x, bz = b.z, px = p.x, pz = p.z;
        double dx = bx - ax, dz = bz - az;
        double lenSq = dx * dx + dz * dz;
        double t = lenSq < 1e-6 ? 0.0 : Math.Clamp(((px - ax) * dx + (pz - az) * dz) / lenSq, 0.0, 1.0);
        double cx = ax + t * dx, cz = az + t * dz;
        return Math.Sqrt((px - cx) * (px - cx) + (pz - cz) * (pz - cz)) / UnitsPerNm;
    }

    static bool InsideAnySam(Vector3 pos, double acAltFt, List<SamThreat> sams, double bufferNm)
    {
        for (int i = 0; i < sams.Count; i++)
            if (DistNm(pos, sams[i].Pos) <= EffectiveSamRadiusNm(sams[i], acAltFt) + bufferNm)
                return true;
        return false;
    }

    /// <summary>Whether engaging target from fighterPos with weaponRangeNm requires entering a known enemy SAM WEZ.</summary>
    internal static bool EntersSamWez(Aircraft ac, AI ai, ObjectBase target, List<SamThreat> sams, WarConcept concept)
    {
        if (sams.Count == 0) return false;
        Vector3 acPos = ac.transform.position;
        Vector3 tgtPos = EstimatedPos(ac._taskforce, target);
        double acAltFt = Math.Max(500.0, acPos.y / AirJump.UnityPerFoot);

        // Compute forward travel to launch point, always adding SARH post-launch illumination travel margin.
        double rawWeaponRangeNm = Math.Max(0.0, ai.MaxRangeForObject(target) / UnitsPerNm);
        double sarhRunInNm = HasBvr(ac) && HasSarhBvr(ac) ? SarhMarginNm : 0.0;

        double distNm = DistNm(acPos, tgtPos);
        Vector3 endPos = acPos;
        if (distNm > 0.1)
        {
            double travelNm = Math.Min(distNm, Math.Max(0.0, distNm - rawWeaponRangeNm) + sarhRunInNm);
            if (travelNm > 0.0)
                endPos = Vector3.Lerp(acPos, tgtPos, (float)Math.Clamp(travelNm / distNm, 0.0, 1.0));
        }

        for (int i = 0; i < sams.Count; i++)
        {
            double dangerNm = EffectiveSamRadiusNm(sams[i], acAltFt) + concept.SamBufferNm;
            if (SegmentPointDistNm(acPos, endPos, sams[i].Pos) <= dangerNm)
                return true;
        }
        return false;
    }

    static Vector3 EstimatedPos(Taskforce side, ObjectBase target)
    {
        if (side?.PlottingTable?.LocalVehicles != null
            && side.PlottingTable.LocalVehicles.TryGetValue(target, out var v)
            && v != null && v.PositionEstimate.HasValue)
            return Utils.longLatToLocalV3(v.PositionEstimate.Value.Item1, Globals._currentCenterTile);
        return target.transform.position;
    }

    /// <summary>Safe standoff point for patrol/search aircraft in EnemyAirStaff.Search: if the planned center lies inside
    /// a known enemy SAM WEZ, offsets it toward home base outside the SAM WEZ + margin.</summary>
    internal static (double x, double y) SafeSearchPoint(Campaign c, BattlePlan plan, Side own, Taskforce side, double x, double y, double baseX, double baseY)
    {
        var sams = GetSamThreats(side);
        if (sams.Count == 0) return (x, y);
        var concept = c.ConceptOf(own);
        double patrolAltFt = BattleMission.Altitude("patrol");
        double extraMarginNm = concept.SamBufferNm + 15.0;

        // Offset along the homeward vector away from any SAM WEZ covering the planned search box.
        double rx = 0, ry = 0;
        bool inside = false;
        double maxPushKm = 0;
        foreach (var sam in sams)
        {
            if (sam.Geo == null) continue;
            var (sx, sy) = plan.KmOf(sam.Geo._latitude, sam.Geo._longitude);
            double dangerKm = (EffectiveSamRadiusNm(sam, patrolAltFt) + extraMarginNm) * KmPerNm;
            double dx = x - sx, dy = y - sy;
            double d = Math.Sqrt(dx * dx + dy * dy);
            if (d < dangerKm)
            {
                inside = true;
                double hx = baseX - sx, hy = baseY - sy;
                double hd = Math.Sqrt(hx * hx + hy * hy);
                double ux = hd > 0.1 ? hx / hd : (d > 0.1 ? dx / d : 1.0);
                double uy = hd > 0.1 ? hy / hd : (d > 0.1 ? dy / d : 0.0);
                double pen = dangerKm + 10.0;
                if (pen > maxPushKm) maxPushKm = pen;
                rx += ux * pen;
                ry += uy * pen;
            }
        }
        if (!inside) return (x, y);
        double rlen = Math.Sqrt(rx * rx + ry * ry);
        if (rlen < 0.1) return (x, y);
        // Place standoff point at maxPushKm toward home from the threatened area.
        double nx = x + rx / rlen * (maxPushKm * 0.5);
        double ny = y + ry / rlen * (maxPushKm * 0.5);
        // Ensure the new point is outside every SAM WEZ; if still inside, step further homeward.
        for (int step = 0; step < 4; step++)
        {
            bool clear = true;
            foreach (var sam in sams)
            {
                if (sam.Geo == null) continue;
                var (sx, sy) = plan.KmOf(sam.Geo._latitude, sam.Geo._longitude);
                double dangerKm = (EffectiveSamRadiusNm(sam, patrolAltFt) + extraMarginNm) * KmPerNm;
                if (Math.Sqrt((nx - sx) * (nx - sx) + (ny - sy) * (ny - sy)) < dangerKm) { clear = false; break; }
            }
            if (clear) break;
            nx += rx / rlen * 25.0;
            ny += ry / rlen * 25.0;
        }
        return (nx, ny);
    }

    // ---------- BVR / WVR Discipline ----------

    /// <summary>Whether another already-airborne friendly air-to-air fighter with BVR missiles is in the sector and able to
    /// cover target. Never counts aircraft on deck, armed strikers, held-fire, or RTB/Bingo/Winchester aircraft.</summary>
    internal static bool AirborneBvrInSector(Aircraft self, ObjectBase target, double supportNm)
    {
        var aircraft = self._taskforce?._taskforceAircraft;
        if (aircraft == null) return false;
        Vector3 tgtPos = EstimatedPos(self._taskforce, target);
        foreach (var o in aircraft)
        {
            if (o == null || o == self || o.IsDestroyed || !(o is Aircraft mate) || !mate._isInFlight) continue;
            if (!HasBvr(mate) || IsArmedStriker(mate) || IsReturningOrRefuelling(mate)) continue;
            if (mate._weaponStatus == ObjectBase.WeaponStatus.Hold) continue;
            if (DistNm(mate.transform.position, tgtPos) <= supportNm) return true;
        }
        return false;
    }

    internal static bool HasImmediateAirThreat(Aircraft a, double rangeNm)
    {
        if (a._threats != null && a._threats.Count > 0) return true;
        var plot = a._taskforce?.PlottingTable?.LocalVehicles;
        if (plot == null) return false;
        Vector3 pos = a.transform.position;
        foreach (var kv in plot)
        {
            var o = kv.Key;
            if (o == null || o.IsDestroyed || !o.isAirTarget() || kv.Value == null || kv.Value.IsDormant.Value) continue;
            if (a._taskforce.RelationshipTo(o._taskforce) != RelationsState.Hostile) continue;
            if (DistNm(pos, EstimatedPos(a._taskforce, o)) <= rangeNm) return true;
        }
        return false;
    }

    // ---------- FoW-Honest 5-Tier Target Classification ----------

    static TargetTier ClassifyTarget(Aircraft ac, ObjectBase target, Vehicle track, WarConcept concept, out bool exemptFromAspect)
    {
        exemptFromAspect = false;
        Vector3 acPos = ac.transform.position;
        Vector3 tgtPos = target.transform.position;
        double distNm = DistNm(acPos, tgtPos);

        // Tier 1a: Hostile inbound weapon (ASM) — only if forward/beam quarter, never tail-chase.
        if (target is WeaponBase)
        {
            exemptFromAspect = true;
            return TargetTier.ImmediateThreat;
        }

        // Tier 1b: Immediate self-defense against nose-hot hostile air contact within SelfDefenseNm.
        if (ac._threats != null && ac._threats.Contains(target))
        {
            exemptFromAspect = true;
            return TargetTier.ImmediateThreat;
        }

        bool classified = track != null && track.IsClassified;
        if (classified)
        {
            if (target is Helicopter) return TargetTier.Low;
            var obp = target._obp;
            if (obp != null)
            {
                bool isSupport = obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.AEW)
                    || obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.MPA)
                    || obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.EW)
                    || obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.Recon);
                if (isSupport)
                {
                    exemptFromAspect = true;
                    return TargetTier.Support;
                }
                bool isFighter = obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.Fighter);
                bool isBomber = obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.Bomber)
                    || (target._initialLoadoutCapabilities.CanStrike && !isFighter);
                if (isBomber)
                {
                    exemptFromAspect = true;
                    return TargetTier.Bomber;
                }
                if (isFighter)
                {
                    if (distNm <= SelfDefenseNm && IsHotToward(target, acPos, 70.0))
                    {
                        exemptFromAspect = true;
                        return TargetTier.ImmediateThreat;
                    }
                    return TargetTier.Fighter;
                }
            }
        }
        else if (track != null)
        {
            // FoW-honest observables for unclassified contacts: ESM radar emitter -> Support; close hot -> Immediate.
            bool heardByEsm = (track.DetectingSensors & SensorSystem.SensorTypeSet.ESM) != 0;
            if (heardByEsm)
            {
                exemptFromAspect = true;
                return TargetTier.Support;
            }
            if (distNm <= SelfDefenseNm && IsHotToward(target, acPos, 70.0))
            {
                exemptFromAspect = true;
                return TargetTier.ImmediateThreat;
            }
        }

        return TargetTier.Fighter;
    }

    static bool IsHotToward(ObjectBase moving, Vector3 point, double maxAngleDeg)
    {
        Vector3 vel = moving.UnityVelocityVector;
        vel.y = 0f;
        if (vel.sqrMagnitude < 1e-4f) return true;
        Vector3 toPoint = point - moving.transform.position;
        toPoint.y = 0f;
        if (toPoint.sqrMagnitude < 1e-4f) return true;
        return Vector3.Angle(vel, toPoint) <= maxAngleDeg;
    }

    static bool IsTailChaseAsm(Aircraft ac, WeaponBase weapon)
    {
        Vector3 wVel = weapon.UnityVelocityVector;
        wVel.y = 0f;
        if (wVel.sqrMagnitude < 1e-4f) return false;
        Vector3 fromWeaponToAc = ac.transform.position - weapon.transform.position;
        fromWeaponToAc.y = 0f;
        if (fromWeaponToAc.sqrMagnitude < 1e-4f) return false;
        // Angle > 125 deg means the missile is flying away from the fighter (tail chase).
        return Vector3.Angle(wVel, fromWeaponToAc) > 125.0;
    }

    static int FriendlyFightersTargeting(Aircraft self, ObjectBase target)
    {
        var aircraft = self._taskforce?._taskforceAircraft;
        if (aircraft == null) return 0;
        int count = 0;
        foreach (var o in aircraft)
        {
            if (o == null || o == self || o.IsDestroyed || o._ai == null) continue;
            if (o._ai._objectToDestroy == target) count++;
        }
        return count;
    }

    /// <summary>Effective doctrinal leash in nm from the defended home base, clamped by the aircraft's own combat radius.</summary>
    static double EffectiveLeashNm(Aircraft ac, WarConcept concept)
    {
        double leash = concept.FighterLeashNm;
        var c = Session.Commands?.Campaign;
        string ini = ac._obp?._objectIniName;
        if (c != null && !string.IsNullOrEmpty(ini))
        {
            var side = SideOf(c, ac._taskforce);
            var unit = side.Afloat.FirstOrDefault(u => u.Item.IsAircraft && u.Item.Key == ini);
            if (unit != null && unit.Item.RadiusKm > 0)
            {
                double maxCombatNm = unit.Item.RadiusKm / KmPerNm * 0.80;
                if (maxCombatNm < leash) leash = maxCombatNm;
            }
        }
        return Math.Max(30.0, leash);
    }

    // ---------- Central Engagement Gate ----------

    internal static bool AllowAirTarget(Aircraft ac, AI ai, ObjectBase target, WarConcept concept, List<SamThreat> sams, out int priority)
    {
        priority = 50;
        if (target == null || target.IsDestroyed || !target.isAirTarget()) return true;

        Vehicle track = null;
        ac._taskforce?.PlottingTable?.LocalVehicles?.TryGetValue(target, out track);
        var tier = ClassifyTarget(ac, target, track, concept, out bool exemptFromAspect);

        // Never tail-chase a fast anti-ship missile.
        if (target is WeaponBase wb && IsTailChaseAsm(ac, wb)) return false;

        Vector3 tgtPos = EstimatedPos(ac._taskforce, target);
        bool isCurrent = ai._objectToDestroy == target;

        // Strike escorts anchor to their strike package rather than their distant home base.
        if (IsStrikeEscort(ac, out var packageAnchor))
        {
            Vector3 anchorPos = packageAnchor != null ? packageAnchor.transform.position : ac.transform.position;
            double distToPackageNm = DistNm(tgtPos, anchorPos);
            double escortLeash = isCurrent ? 70.0 : 60.0;
            if (tier != TargetTier.ImmediateThreat && distToPackageNm > escortLeash)
                return false;
            priority = tier switch
            {
                TargetTier.ImmediateThreat => 1,
                TargetTier.Fighter => 10,
                TargetTier.Bomber => 15,
                TargetTier.Support => 25,
                _ => 50,
            };
            return true;
        }

        Vector3 homePos = ac._homeBase != null && !ac._homeBase.IsDestroyed ? ac._homeBase.transform.position : ac.transform.position;
        double tgtToHomeNm = DistNm(tgtPos, homePos);
        double leashNm = EffectiveLeashNm(ac, concept);
        bool inInnerDefense = tgtToHomeNm <= concept.InnerDefenseNm;
        bool hardDefenseOverride = inInnerDefense && (tier == TargetTier.ImmediateThreat || tier == TargetTier.Bomber);

        // 1. SAM WEZ Avoidance (overridden ONLY for Tier 1/2 threats inside InnerDefenseNm).
        if (!hardDefenseOverride && EntersSamWez(ac, ai, target, sams, concept))
            return false;

        // 2. Doctrinal Leash from defended base/carrier, plus CAP station commit radius.
        double effectiveLeash = isCurrent ? leashNm + 10.0 : leashNm;
        if (!hardDefenseOverride && tier != TargetTier.ImmediateThreat && tgtToHomeNm > effectiveLeash)
            return false;

        if (!hardDefenseOverride && tier != TargetTier.ImmediateThreat
            && ac.FollowingFormation && ac.FormationStation?.Role == StationRole.CAP
            && ac.ActiveFormationStationGeoPosition is GeoPosition capGeo
            && track != null && track.PositionEstimate.HasValue)
        {
            double capDistNm = capGeo.GetDistance(track.PositionEstimate.Value.Item1) / UnitsPerNm;
            if (capDistNm > concept.CapCommitNm + (isCurrent ? 10.0 : 0.0))
                return false;
        }

        // 3. Cold-aspect filter beyond 60% of leash (prevents chasing retreating MiGs into traps; AEW/MPA/Bombers exempt).
        if (!exemptFromAspect && tgtToHomeNm > leashNm * 0.60)
        {
            double aspectLimit = concept.CommitAspectDeg + (isCurrent ? 30.0 : 0.0);
            if (!IsHotToward(target, homePos, aspectLimit))
                return false;
        }

        // 4. BVR-First / WVR-Only Holdback:
        //    - WVR-only fighters never hold back against Tier 1/2/3 unless an airborne BVR fighter is already targeting it.
        //    - Against Tier 4 fighters outside InnerDefenseNm, hold back if BVR friendlies are airborne in sector,
        //      or beyond WVR-vs-fighter leash (45 nm).
        if (IsWvrOnly(ac) && !hardDefenseOverride && tier != TargetTier.ImmediateThreat)
        {
            if (tier == TargetTier.Fighter)
            {
                if (concept.HoldWvrWhenBvrAvailable && !inInnerDefense && AirborneBvrInSector(ac, target, Math.Min(leashNm, BvrSupportCapNm)))
                    return false;
                double wvrLeash = Math.Min(leashNm, WvrFighterLeashNm);
                if (tgtToHomeNm > (isCurrent ? wvrLeash + 10.0 : wvrLeash))
                    return false;
            }
        }

        // 5. Anti-bait Escort Commit Cap: don't let 2 bait fighters pull the entire CAP off station.
        if (concept.PrioritizeBombers && tier == TargetTier.Fighter && !inInnerDefense && !isCurrent)
        {
            if (FriendlyFightersTargeting(ac, target) >= EscortCommitCap)
                return false;
        }

        // 6. Compute doctrinal priority (lower number = higher priority in Sea Power's Dictionary<ObjectBase, int>).
        priority = tier switch
        {
            TargetTier.ImmediateThreat => 1,
            TargetTier.Bomber => 10,
            TargetTier.Support => 20,
            TargetTier.Fighter => concept.PrioritizeBombers ? 35 : 15,
            _ => 55,
        };
        return true;
    }

    // ---------- Active SAM WEZ Egress (Game-Time Cadence) ----------

    internal static void CheckSamEgress(Aircraft ac, AI ai, WarConcept concept, List<SamThreat> sams)
    {
        if (IsReturningOrRefuelling(ac))
        {
            detachedForEgress.Remove(ac);
            return;
        }
        if (sams.Count == 0 || !ac._isInFlight || IsEvadingMissile(ac) || ac.HasGuidingAlignment()
            || IsArmedStriker(ac) || IsStrikeEscort(ac, out _))
            return;
        // Do not abort an active ASW submarine engagement.
        if (ai._objectToDestroy is Submarine)
            return;

        double now = GameTime.missionElapsedTime;
        if (nextEgressCheck.TryGetValue(ac, out double next) && now < next && now >= next - EgressCheckSeconds - 1.0)
            return;
        nextEgressCheck[ac] = now + EgressCheckSeconds;

        // Periodically prune destroyed or landed aircraft references.
        if (nextEgressCheck.Count > 64)
            foreach (var k in nextEgressCheck.Keys.Where(o => o == null || o.IsDestroyed || (o is Aircraft a && !a._isInFlight)).ToList())
                nextEgressCheck.Remove(k);
        detachedForEgress.RemoveWhere(a => a == null || a.IsDestroyed || !a._isInFlight);

        Vector3 pos = ac.transform.position;
        double acAltFt = Math.Max(500.0, pos.y / AirJump.UnityPerFoot);

        // If inside InnerDefenseNm and engaging a Tier 1/2 threat, stand and fight.
        if (ac._homeBase != null && !ac._homeBase.IsDestroyed && DistNm(pos, ac._homeBase.transform.position) <= concept.InnerDefenseNm
            && ai._objectToDestroy != null && !ai._objectToDestroy.IsDestroyed && ai._objectToDestroy.isAirTarget())
        {
            Vehicle curTrack = null;
            ac._taskforce?.PlottingTable?.LocalVehicles?.TryGetValue(ai._objectToDestroy, out curTrack);
            var curTier = ClassifyTarget(ac, ai._objectToDestroy, curTrack, concept, out _);
            if (curTier == TargetTier.ImmediateThreat || curTier == TargetTier.Bomber)
                return;
        }

        if (!InsideAnySam(pos, acAltFt, sams, concept.SamBufferNm))
        {
            // Require extra margin AND a safe formation station before returning to formation to prevent boundary ping-pong.
            if (detachedForEgress.Contains(ac)
                && !InsideAnySam(pos, acAltFt, sams, concept.SamBufferNm + EgressMarginNm * 0.5))
            {
                bool stationSafe = true;
                if (ac.ActiveFormationStationGeoPosition is GeoPosition stGeo)
                {
                    Vector3 stPos = Utils.longLatToLocalV3(stGeo, Globals._currentCenterTile);
                    stationSafe = !InsideAnySam(stPos, acAltFt, sams, concept.SamBufferNm);
                }
                if (stationSafe)
                {
                    detachedForEgress.Remove(ac);
                    BattleWatcher.ClearWaypoints(ac);
                    ac.Formation?.ReturnToFormation(ac);
                }
            }
            return;
        }

        // Compute multi-SAM vector-sum repulsion heading, tie-broken toward home base.
        Vector3 homePos = ac._homeBase != null && !ac._homeBase.IsDestroyed ? ac._homeBase.transform.position : pos;
        Vector3 repel = Vector3.zero;
        double maxPushUnits = 0.0;
        for (int i = 0; i < sams.Count; i++)
        {
            double dangerUnits = (EffectiveSamRadiusNm(sams[i], acAltFt) + concept.SamBufferNm + EgressMarginNm) * UnitsPerNm;
            Vector3 diff = pos - sams[i].Pos;
            diff.y = 0f;
            double d = diff.magnitude;
            if (d < dangerUnits)
            {
                double pen = dangerUnits - d;
                if (pen > maxPushUnits) maxPushUnits = pen;
                if (d > 1.0) repel += diff.normalized * (float)pen;
                else
                {
                    Vector3 toHome = homePos - pos;
                    toHome.y = 0f;
                    repel += (toHome.sqrMagnitude > 1f ? toHome.normalized : Vector3.forward) * (float)pen;
                }
            }
        }
        if (repel.sqrMagnitude < 1e-4f) return;

        Vector3 egressPos = pos + repel.normalized * (float)Math.Max(maxPushUnits, EgressMarginNm * UnitsPerNm);
        egressPos.y = pos.y;

        // Clear non-guiding engage & classification tasks so Identify*Contact does not fight egress.
        ai._objectToDestroy = null;
        ai._objectsToDestroyList.Clear();
        ai._objectToClassify = null;
        ai._objectToIdentify = null;
        ai._objectsToIdentifyList?.Clear();
        ac.ClearEngageTasksKeepGuiding();
        if (ac.FollowingFormation && ac.Formation != null)
        {
            ac.Formation.MakeUnitActIndependently(ac);
            detachedForEgress.Add(ac);
        }
        var c = Session.Commands?.Campaign;
        var plan = BattleWatcher.Plan;
        if (c != null && plan != null && ac._geoPosition != null)
        {
            double unitsPerKm = UnitsPerNm / KmPerNm;
            var (ax, ay) = plan.KmOf(ac._geoPosition._latitude, ac._geoPosition._longitude);
            double ex = ax + (egressPos.x - pos.x) / unitsPerKm;
            double ey = ay + (egressPos.z - pos.z) / unitsPerKm;
            var (lat, lon) = plan.LatLonOf(ex, ey);
            BattleWatcher.ClearWaypoints(ac);
            ac.setWaypointTask(new GeoPosition(lat, lon, pos.y), "SAM egress", WaypointData.WaypointHeightState.Number);
            // For non-formation patrol/recon aircraft, add standoff patrol legs so they resume searching instead of idling.
            if (!ac.FollowingFormation && !detachedForEgress.Contains(ac) && ac._obp != null
                && (ac._obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.MPA)
                    || ac._obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.Recon)
                    || ac._obp._unitRoles.Contains(ObjectBaseParameters.UnitRoles.AEW)))
            {
                const double boxKm = 15.0;
                for (int lap = 0; lap < 4; lap++)
                    foreach (var (dx, dy) in new[] { (0.0, boxKm), (boxKm, 0.0), (0.0, -boxKm), (-boxKm, 0.0) })
                    {
                        var (blat, blon) = plan.LatLonOf(ex + dx, ey + dy);
                        ac.setWaypointTask(new GeoPosition(blat, blon, pos.y), "Standoff patrol", WaypointData.WaypointHeightState.Number);
                    }
            }
        }
    }

    internal static void PruneDestroyList(Aircraft ac, AI ai, WarConcept concept, List<SamThreat> sams)
    {
        if (ai._objectsToDestroyList == null || ai._objectsToDestroyList.Count == 0) return;
        for (int i = ai._objectsToDestroyList.Count - 1; i >= 0; i--)
        {
            var t = ai._objectsToDestroyList[i];
            if (t != null && t.isAirTarget() && !AllowAirTarget(ac, ai, t, concept, sams, out _))
                ai._objectsToDestroyList.RemoveAt(i);
        }
    }
}

// ---------- Harmony Patches ----------

/// <summary>Filters and prioritizes air targets for computer aircraft right after Sea Power builds _possibleTargetsWithPriorities.</summary>
[HarmonyPatch(typeof(AI), "GetPossibleTargetsList")]
static class AirControlTargetsPatch
{
    static void Postfix(AI __instance, ObjectBase ____baseObject)
    {
        if (!AirControl.IsComputerAir(____baseObject) || !(____baseObject is Aircraft ac)) return;
        if (AirControl.IsArmedStriker(ac)) return;

        var concept = AirControl.ConceptOf(ac._taskforce);
        var sams = AirControl.GetSamThreats(ac._taskforce);

        // Active SAM WEZ egress check on game-time cadence.
        AirControl.CheckSamEgress(ac, __instance, concept, sams);

        var targets = __instance._possibleTargetsWithPriorities;
        if (targets == null || targets.Count == 0) return;

        var toRemove = new List<ObjectBase>();
        var toReprioritize = new List<(ObjectBase obj, int prio)>();
        foreach (var kv in targets)
        {
            if (kv.Key == null || !kv.Key.isAirTarget()) continue;
            if (!AirControl.AllowAirTarget(ac, __instance, kv.Key, concept, sams, out int prio))
                toRemove.Add(kv.Key);
            else if (kv.Key != __instance._objectToDestroy)
                toReprioritize.Add((kv.Key, prio));
        }

        foreach (var r in toRemove) targets.Remove(r);
        foreach (var (obj, prio) in toReprioritize) targets[obj] = prio;

        // If current air target is now forbidden and we are not guiding a SARH missile or evading, drop it cleanly.
        if (__instance._objectToDestroy != null && __instance._objectToDestroy.isAirTarget()
            && toRemove.Contains(__instance._objectToDestroy)
            && !ac.HasGuidingAlignment()
            && !AirControl.IsEvadingMissile(ac))
        {
            var dropped = __instance._objectToDestroy;
            __instance._objectToDestroy = null;
            __instance._objectsToDestroyList?.Remove(dropped);
            ac.ClearEngageTasksKeepGuiding();
            bool clearOrder = ac.CurrentOrder.Value?.OrderType == SeaPower.Order.Type.Attack;
            ac.CeaseFire(report: false, clearOrder: clearOrder, formationCheck: false, stopJamming: false, airFormationCheck: false);
        }
    }
}

/// <summary>Prunes forbidden air targets right after a computer base's MaintainAirDefence assigns them to CAP/Intercept fighters.</summary>
[HarmonyPatch(typeof(AI), "MaintainAirDefence")]
static class AirControlAirDefencePatch
{
    static void Postfix(ObjectBase ____baseObject)
    {
        if (!AirControl.IsComputerBase(____baseObject) || ____baseObject.Formation == null) return;
        var concept = AirControl.ConceptOf(____baseObject._taskforce);
        var sams = AirControl.GetSamThreats(____baseObject._taskforce);
        foreach (var station in ____baseObject.Formation.Stations)
        {
            if ((station.Role != StationRole.CAP && station.Role != StationRole.Intercept)
                || !(station.UnitObject is Aircraft ac) || ac.IsDestroyed || ac._ai == null) continue;
            AirControl.PruneDestroyList(ac, ac._ai, concept, sams);
        }
    }
}

/// <summary>Closes Sea Power's CAP/Intercept Winchester loophole so BVR-Winchester fighters RTB when BVR friendlies are airborne.</summary>
[HarmonyPatch(typeof(Aircraft), nameof(Aircraft.CheckWinchester))]
static class AirControlWinchesterPatch
{
    static void Postfix(Aircraft __instance, ref bool __result)
    {
        if (__result || !AirControl.IsComputerAir(__instance)) return;
        if (!__instance._isInFlight || !__instance.VirtualRecovery.HasDestination || __instance.HasGuidingAlignment()) return;
        if (!__instance._checkForWinchester || !__instance.TacticalDoctrine.PlanesWinchester.ResolvedValue) return;
        // Never abort an armed multirole aircraft carrying strike ordnance or a fighter escorting an active strike.
        if (AirControl.IsArmedStriker(__instance) || AirControl.IsStrikeEscort(__instance, out _)) return;
        if (!AirControl.IsBvrWinchester(__instance)) return;

        var concept = AirControl.ConceptOf(__instance._taskforce);
        if (!concept.HoldWvrWhenBvrAvailable) return;

        // Do not RTB if directly threatened or defending inner defense ring against an active air threat.
        if (__instance._threats != null && __instance._threats.Count > 0) return;
        if (__instance._homeBase != null && !__instance._homeBase.IsDestroyed)
        {
            var pos = __instance.transform.position;
            double d = Math.Sqrt(Math.Pow(pos.x - __instance._homeBase.transform.position.x, 2) + Math.Pow(pos.z - __instance._homeBase.transform.position.z, 2)) / 27.559496;
            if (d <= concept.InnerDefenseNm && AirControl.HasImmediateAirThreat(__instance, concept.InnerDefenseNm)) return;
        }
        if (AirControl.AirborneBvrInSector(__instance, __instance, Math.Min(concept.FighterLeashNm, 80.0)))
            __result = true;
    }
}

/// <summary>Prevents a closer WVR-only fighter from blocking a fresh BVR-armed fighter behind it from shooting.</summary>
[HarmonyPatch(typeof(AI), "CloserEligibleShooterExists")]
static class AirControlCloserEligiblePatch
{
    static void Postfix(ObjectBase ____baseObject, ObjectBase target, ref bool __result)
    {
        if (!__result || !AirControl.IsComputerAir(____baseObject) || !(____baseObject is Aircraft self) || !AirControl.HasBvr(self) || target == null)
            return;
        // Re-check: only stay blocked if there is a closer allied shooter that ALSO has BVR missiles.
        var aircraft = self._taskforce?._taskforceAircraft;
        if (aircraft == null) return;
        float myDist = (target.transform.position - self.transform.position).magnitude;
        foreach (var o in aircraft)
        {
            if (o == null || o == self || o.IsDestroyed || !(o is Aircraft mate) || !mate._isInFlight || !AirControl.HasBvr(mate)) continue;
            if (AirControl.IsArmedStriker(mate) || AirControl.IsReturningOrRefuelling(mate) || mate._weaponStatus == ObjectBase.WeaponStatus.Hold) continue;
            if (mate._ai == null || !mate._ai._possibleTargetsWithPriorities.ContainsKey(target)) continue;
            if ((target.transform.position - mate.transform.position).magnitude < myDist)
                return; // A closer BVR shooter genuinely exists.
        }
        __result = false;
    }
}

/// <summary>Prevents a closer WVR-only fighter holding a target from forcing a BVR-armed fighter to drop it.</summary>
[HarmonyPatch(typeof(AI), "CloserAlliedShooterHolds")]
static class AirControlCloserHoldsPatch
{
    static void Postfix(ObjectBase ____baseObject, ObjectBase target, ref bool __result)
    {
        if (!__result || !AirControl.IsComputerAir(____baseObject) || !(____baseObject is Aircraft self) || !AirControl.HasBvr(self) || target == null)
            return;
        var aircraft = self._taskforce?._taskforceAircraft;
        if (aircraft == null) return;
        float myDist = (target.transform.position - self.transform.position).magnitude;
        foreach (var o in aircraft)
        {
            if (o == null || o == self || o.IsDestroyed || !(o is Aircraft mate) || !mate._isInFlight || !AirControl.HasBvr(mate)) continue;
            if (mate._ai?._objectToDestroy == target && (target.transform.position - mate.transform.position).magnitude < myDist)
                return;
        }
        __result = false;
    }
}

/// <summary>Abandons air chases that violate SAM WEZ, doctrinal leash, cold aspect, or WVR holdback.</summary>
[HarmonyPatch(typeof(AI), "ShouldAbandonAirChase")]
static class AirControlAbandonChasePatch
{
    static void Postfix(AI __instance, ObjectBase ____baseObject, ObjectBase target, ref bool __result)
    {
        if (__result || !AirControl.IsComputerAir(____baseObject) || !(____baseObject is Aircraft ac) || target == null) return;
        var concept = AirControl.ConceptOf(ac._taskforce);
        var sams = AirControl.GetSamThreats(ac._taskforce);
        if (!AirControl.AllowAirTarget(ac, __instance, target, concept, sams, out _))
            __result = true;
    }
}

/// <summary>Prevents computer aircraft from making suicidal gun strafing runs once missiles are expended.</summary>
[HarmonyPatch(typeof(AI), "AutoFireGunsInRange")]
static class AirControlGunsPatch
{
    static bool Prefix(AI __instance, ObjectBase ____baseObject)
    {
        if (!AirControl.IsComputerAir(____baseObject) || !(____baseObject is Aircraft ac)) return true;
        if (AirControl.IsArmedStriker(ac)) return true;
        // Allow guns only in close WVR self-defense against an air target outside known SAM WEZs.
        var concept = AirControl.ConceptOf(ac._taskforce);
        var sams = AirControl.GetSamThreats(ac._taskforce);
        var tgt = __instance._objectToDestroy;
        if (tgt != null && !tgt.IsDestroyed && tgt.isAirTarget()
            && (tgt.transform.position - ac.transform.position).magnitude / 27.559496 <= 3.0)
            return !AirControl.EntersSamWez(ac, __instance, tgt, sams, concept);
        if (__instance._possibleTargetsWithPriorities != null)
            foreach (var kv in __instance._possibleTargetsWithPriorities)
                if (kv.Key != null && !kv.Key.IsDestroyed && kv.Key.isAirTarget()
                    && (kv.Key.transform.position - ac.transform.position).magnitude / 27.559496 <= 3.0
                    && !AirControl.EntersSamWez(ac, __instance, kv.Key, sams, concept))
                    return true;
        return false;
    }
}

/// <summary>Prevents computer MPA aircraft from flying into or across known hostile SAM WEZs to visually classify ships.</summary>
[HarmonyPatch(typeof(AI), "MaintainMPA")]
static class AirControlMpaPatch
{
    static void Postfix(ObjectBase ____baseObject)
    {
        if (!AirControl.IsComputerBase(____baseObject) || ____baseObject.Formation == null) return;
        var concept = AirControl.ConceptOf(____baseObject._taskforce);
        var sams = AirControl.GetSamThreats(____baseObject._taskforce);
        if (sams.Count == 0) return;
        foreach (var station in ____baseObject.Formation.Stations)
        {
            if (station.Role != StationRole.MPA || !(station.UnitObject is Aircraft ac) || ac.IsDestroyed || ac._ai == null) continue;
            var tgt = ac._ai._objectToClassify;
            if (tgt == null || tgt.IsDestroyed) continue;
            if (AirControl.EntersSamWez(ac, ac._ai, tgt, sams, concept))
                ac._ai._objectToClassify = null;
        }
    }
}

/// <summary>Prevents UpdateJammerPositioning from steering a computer EW aircraft back into a known SAM WEZ during egress.</summary>
[HarmonyPatch(typeof(AI), "UpdateJammerPositioning")]
static class AirControlJammerPatch
{
    static bool Prefix(ObjectBase ____baseObject)
    {
        if (!AirControl.IsComputerAir(____baseObject) || !(____baseObject is Aircraft ac)) return true;
        if (AirControl.IsDetachedForEgress(ac) || AirControl.IsReturningOrRefuelling(ac)) return false;
        var sams = AirControl.GetSamThreats(ac._taskforce);
        if (sams.Count == 0) return true;
        var concept = AirControl.ConceptOf(ac._taskforce);
        double altFt = Math.Max(500.0, ac.transform.position.y / AirJump.UnityPerFoot);
        foreach (var sam in sams)
        {
            double radarFt = sam.IsLand ? 150.0 : 100.0;
            double effNm = Math.Min(sam.RangeNm, Math.Max(1.23 * (Math.Sqrt(radarFt) + Math.Sqrt(altFt)), 15.0));
            double dx = ac.transform.position.x - sam.Pos.x, dz = ac.transform.position.z - sam.Pos.z;
            if (Math.Sqrt(dx * dx + dz * dz) / 27.559496 <= effNm + concept.SamBufferNm + 8.0)
                return false;
        }
        return true;
    }
}
