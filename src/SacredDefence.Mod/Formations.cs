using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Makes each of the computer's campaign groups a doctrinal, threat-axis-oriented formation in Sea Power:
/// <list type="bullet">
/// <item>Six archetypes (CBG/CVL layered screen, SAG wedge/citadel, ARG/convoy crescent, ASW hunting rake,
/// missile-boat littoral echelon, MCM echelon) selected from group composition and WarConcept.</item>
/// <item>Capability-based station assignment: active radar picket (from Emissions.PicketOf, capped at 10–12 nm inside
/// cover), HVUs/oilers astern, Area AAW up-threat, hull/VDS ASW on forward arcs, towed-array ASW on quiet outer flanks.</item>
/// <item>FoW-honest threat-axis orientation with 30° / 15-minute hysteresis and an immediate off-axis snap (&gt;45°)
/// when hostile air or missiles appear on a flank. Stations use world bearings (RotateStationsAroundLeader = false) so
/// carrier wind-over-deck turns do not whip escorts across the ocean.</item>
/// <item>Littoral compression validates every station against Navigation.IsSea, Navigation.Clear, ClosedWaters, and
/// Sea Power's loaded terrain depth before placing wingmen.</item>
/// </list>
/// </summary>
static class Formations
{
    const float DefaultCircleNm = 2f;
    const double OpenKm = 5;
    const double KmPerNm = 1.852, UnitsPerNm = 27.559496;
    const double RotateMinSeconds = 900; // 15 game minutes hysteresis
    const double RotateMinDeg = 30;
    const double OffAxisSnapDeg = 45;
    const float MinDepthM = -10f;

    enum Archetype { CarrierGroup, SurfaceAction, Amphibious, AswHunter, MissileBoats, Minesweepers }

    sealed class AxisState
    {
        public double BearingDeg;
        public double UpdatedAt = double.NegativeInfinity;
        public Archetype Kind;
        public ObjectBase LastPicket;
    }

    static readonly Dictionary<ObjectBase, AxisState> axes = new Dictionary<ObjectBase, AxisState>();

    internal static void Drop() => axes.Clear();

    /// <summary>Whether a ship steers by its own orders: alone, leading, or in a formation but acting independently.</summary>
    internal static bool Steers(ObjectBase ship) =>
        !ship.IsFormationWingman || ship.Formation?.GetStationForUnit(ship)?.UnitActsIndependently.Value == true;

    /// <summary>Brings the formations of a side's ships into line with their groups and doctrinal screening templates.</summary>
    internal static void Match(Campaign c, Side side, List<(Unit unit, ObjectBase ship)> ships)
    {
        foreach (var dead in axes.Keys.Where(o => o == null || o.IsDestroyed).ToList()) axes.Remove(dead);
        string NameOf(int group) => side.GroupNames.GetValueOrDefault(group);
        string Key(Unit u)
        {
            if (u.Group > 0) return "g" + u.Group;
            if (u.TaskGroup == null) return null;
            var main = ships.Select(s => s.unit).FirstOrDefault(v => v.Group > 0 && v.TaskGroup == u.TaskGroup && NameOf(v.Group) == u.TaskGroup.Name);
            return main != null ? "g" + main.Group : "t" + u.TaskGroup.Id;
        }
        var keyed = ships.Select(s => (s.unit, s.ship, key: Key(s.unit))).ToList();
        var groups = keyed.Where(s => s.key != null).GroupBy(s => s.key).Where(g => g.Count() > 1).ToList();
        var grouped = new HashSet<ObjectBase>(groups.SelectMany(g => g).Select(s => s.ship));
        foreach (var (unit, ship, _) in keyed)
            if (!grouped.Contains(ship)) Try(unit, () => Leave(ship));
        var concept = c.ConceptOf(side);
        var force = side == c.Human ? Globals._playerTaskforce : Globals._enemyTaskforce;
        foreach (var g in groups)
        {
            var sailing = g.Where(s => s.unit.Group > 0).Select(s => (s.unit, s.ship)).ToList();
            var members = g.Select(s => (s.unit, s.ship)).ToList();
            var archetype = Classify(c, members);
            var leader = Leader(sailing.Count > 0 ? sailing : members, archetype);
            string name = (sailing.Count > 0 ? NameOf(sailing[0].unit.Group) : g.First().unit.TaskGroup.Name) ?? "Group";
            bool clear = Open(c, leader);
            Try(g.First().unit, () => Form(c, side, concept, force, archetype, name, leader,
                members.Select(s => (s.unit, s.ship, follows: s.unit.Group > 0 && clear && Open(c, s.ship))).ToList(),
                new HashSet<ObjectBase>(sailing.Select(s => s.ship))));
        }
    }

    static Archetype Classify(Campaign c, List<(Unit unit, ObjectBase ship)> members)
    {
        if (members.Any(m => m.unit.Item.IsCarrier)) return Archetype.CarrierGroup;
        if (members.Count(m => m.unit.Item.IsSweeper) * 2 >= members.Count) return Archetype.Minesweepers;
        if (members.Count(m => m.unit.Item.Kind == "boat") * 2 >= members.Count) return Archetype.MissileBoats;
        if (members.Any(m => m.unit.Item.IsLanding) || (members.Any(m => m.unit.Item.IsSupply) && members.Count(m => m.unit.Item.IsWarship) <= 2))
            return Archetype.Amphibious;
        if (members.Any(m => c.IsHunting(m.unit)) || members.All(m => m.unit.Item.LoadOf(WeaponClass.AntiShip) == 0 && m.unit.Item.LoadOf(WeaponClass.AntiSub) > 0))
            return Archetype.AswHunter;
        return Archetype.SurfaceAction;
    }

    static bool Open(Campaign c, ObjectBase ship)
    {
        if (c.Theatre.Nav() is not Navigation nav || ship._geoPosition == null) return true;
        var (x, y) = c.Theatre.KmOf(ship._geoPosition._latitude, ship._geoPosition._longitude);
        for (int k = 0; k < 8; k++)
            if (!nav.IsSea(x + OpenKm * Math.Sin(k * Math.PI / 4), y + OpenKm * Math.Cos(k * Math.PI / 4))) return false;
        return nav.IsSea(x, y);
    }

    static void Try(Unit unit, Action action)
    {
        try { action(); }
        catch (Exception e) { Entry.Log.LogWarning($"Could not set the formation of unit {unit.Id}: {e.Message}"); }
    }

    static void Leave(ObjectBase ship)
    {
        if (ship.IsFormationWingman) ship.Formation.DetachUnit(ship);
    }

    static ObjectBase Leader(List<(Unit unit, ObjectBase ship)> group, Archetype archetype)
    {
        int Led(ObjectBase ship) => ship.IsFormationLeader ? group.Count(s => s.ship.Formation == ship.Formation) : 0;
        return archetype switch
        {
            Archetype.Amphibious => group.OrderByDescending(s => s.unit.Item.IsLanding).ThenByDescending(s => s.unit.Item.IsSupply)
                .ThenByDescending(s => Led(s.ship)).ThenByDescending(s => s.unit.Item.Displacement).ThenBy(s => s.unit.Id).First().ship,
            Archetype.AswHunter => group.OrderByDescending(s => s.unit.Item.Scores.AntiSub)
                .ThenByDescending(s => Led(s.ship)).ThenByDescending(s => s.unit.Item.Displacement).ThenBy(s => s.unit.Id).First().ship,
            _ => group.OrderByDescending(s => s.unit.Item.IsCarrier).ThenBy(s => s.unit.Item.IsSupply ? 1 : 0).ThenByDescending(s => Led(s.ship))
                .ThenByDescending(s => s.unit.Item.Displacement).ThenBy(s => s.unit.Id).First().ship,
        };
    }

    static void Form(Campaign c, Side side, WarConcept concept, Taskforce force, Archetype archetype, string name,
        ObjectBase leader, List<(Unit unit, ObjectBase ship, bool follows)> ships, HashSet<ObjectBase> sailing)
    {
        if (!leader.IsFormationLeader) Leave(leader);
        var formation = leader.Formation ?? new UnitFormation(new UnitFormationParameters
        {
            _name = name, _leaderObject = leader, _pattern = UnitFormation.FormationPattern.Circle, _spacing = DefaultCircleNm,
        });
        if (formation.Name != name) formation.Name = name;
        // Anchor stations in true-north bearings so carrier wind-over-deck turns do not whip escorts across the ocean.
        formation.RotateStationsAroundLeader = false;

        double now = GameTime.missionElapsedTime;
        var picket = Emissions.PicketOf(leader);
        double threatDeg = ResolveThreatBearing(c, side, force, leader, archetype, picket, now, out bool updateStations);

        int place = 0, joined = 0, followed = 0;
        var wingmen = new List<(Unit unit, ObjectBase ship, bool follows)>();
        foreach (var (unit, ship, follows) in ships)
        {
            if (ship == leader || AirBase(ship)) continue;
            wingmen.Add((unit, ship, follows));
            if (ship.Formation == formation)
            {
                var held = formation.GetStationForUnit(ship);
                if (held == null) continue;
                if (held.UnitActsIndependently.Value && follows)
                {
                    formation.ReturnToFormation(ship);
                    followed++;
                }
                else if (!held.UnitActsIndependently.Value && !sailing.Contains(ship))
                {
                    formation.MakeUnitActIndependently(ship);
                    ship.RemoveWaypoints();
                }
                continue;
            }
            if (ship.IsFormationLeader) ship.Formation.Disband();
            else Leave(ship);
            Vector3 at;
            do at = UnitFormation.GetNewStationPositionInCircularFormation(DefaultCircleNm, ++place, false);
            while (formation.Stations.Any(s => s.UnitObject != null && (s.StationPosition - at).magnitude < 1f));
            var station = new Station(ship, at, formation);
            formation.Stations.Add(station);
            ship.Formation = formation;
            station.Tag = StationTag.Default;
            joined++;
            updateStations = true;
            if (follows)
            {
                formation.ReturnToFormation(ship);
                followed++;
            }
            else station.UnitActsIndependently.Value = true;
        }

        if (updateStations && wingmen.Count > 0 && leader._geoPosition != null)
            AssignDoctrinalStations(c, side, concept, archetype, formation, leader, wingmen, picket, threatDeg);

        if (joined + followed > 0)
            Entry.Log.LogInfo($"Formation {name} ({archetype}): led by {leader.name}, {formation.Stations.Count(s => s.UnitObject != null)} ships; {joined} joined, {followed} now follow, axis {threatDeg:0}°.");
    }

    /// <summary>Computes the FoW-honest threat axis with 30° / 15-min hysteresis and an immediate &gt;45° off-axis snap
    /// when hostile air or missiles appear on a flank.</summary>
    static double ResolveThreatBearing(Campaign c, Side side, Taskforce force, ObjectBase leader, Archetype archetype,
        ObjectBase picket, double now, out bool shouldUpdate)
    {
        double desired = ThreatBearingDeg(c, side, force, leader, out bool urgentAir);
        if (!axes.TryGetValue(leader, out var state))
        {
            axes[leader] = new AxisState { BearingDeg = desired, UpdatedAt = now, Kind = archetype, LastPicket = picket };
            shouldUpdate = true;
            return desired;
        }
        double delta = AngleDiffDeg(state.BearingDeg, desired);
        bool snap = urgentAir && delta >= OffAxisSnapDeg;
        bool picketChanged = state.LastPicket != picket;
        bool kindChanged = state.Kind != archetype;
        bool rotated = delta >= RotateMinDeg && now - state.UpdatedAt >= RotateMinSeconds;
        shouldUpdate = snap || picketChanged || kindChanged || rotated;
        if (shouldUpdate)
        {
            state.BearingDeg = desired;
            state.UpdatedAt = now;
            state.Kind = archetype;
            state.LastPicket = picket;
        }
        return state.BearingDeg;
    }

    static double ThreatBearingDeg(Campaign c, Side side, Taskforce force, ObjectBase leader, out bool urgentAir)
    {
        urgentAir = false;
        if (leader._geoPosition == null) return 0;
        var (lx, ly) = c.Theatre.KmOf(leader._geoPosition._latitude, leader._geoPosition._longitude);
        if (force?.PlottingTable != null)
        {
            double bestDist = double.MaxValue;
            double bestBearing = double.NaN;
            bool bestAir = false;
            foreach (var kv in force.PlottingTable.LocalVehicles.ToList())
            {
                var (o, v) = (kv.Key, kv.Value);
                if (o == null || o.IsDestroyed || v == null || v.IsDormant.Value || !v.PositionEstimate.HasValue) continue;
                bool weapon = o is WeaponBase && !(o is Torpedo);
                if (weapon ? v.CurrentRelationship() != RelationsState.Hostile
                    : !o.isUnit() || !v.IsClassified || force.RelationshipTo(o._taskforce) != RelationsState.Hostile) continue;
                bool isAir = weapon || o.IsAirUnit;
                double nm = leader._geoPosition.GetDistance(v.PositionEstimate.Value.Item1) / UnitsPerNm;
                if (nm > (isAir ? 150 : 100)) continue;
                // Prioritize inbound air/missiles over distant surface contacts.
                double scoreDist = isAir ? nm * 0.6 : nm;
                if (scoreDist < bestDist)
                {
                    var (tx, ty) = c.Theatre.KmOf(v.PositionEstimate.Value.Item1._latitude, v.PositionEstimate.Value.Item1._longitude);
                    bestDist = scoreDist;
                    bestBearing = BearingDeg(lx, ly, tx, ty);
                    bestAir = isAir;
                }
            }
            if (!double.IsNaN(bestBearing))
            {
                urgentAir = bestAir;
                return bestBearing;
            }
        }
        // Fall back to bearing toward the theatre objective or enemy port.
        var (ox, oy) = c.Theatre.Middle(c.Theatre.Objective);
        if (Math.Abs(ox - lx) + Math.Abs(oy - ly) > 2) return BearingDeg(lx, ly, ox, oy);
        var (ex, ey) = c.Theatre.Middle(c.HomePort(side == c.Player ? c.Neighbour : c.Player));
        return BearingDeg(lx, ly, ex, ey);
    }

    /// <summary>Assigns each wingman to a capability-appropriate doctrinal slot, compressing radii in tight littorals.</summary>
    static void AssignDoctrinalStations(Campaign c, Side side, WarConcept concept, Archetype archetype,
        UnitFormation formation, ObjectBase leader, List<(Unit unit, ObjectBase ship, bool follows)> wingmen,
        ObjectBase picket, double threatDeg)
    {
        var (lx, ly) = c.Theatre.KmOf(leader._geoPosition._latitude, leader._geoPosition._longitude);
        var nav = c.Theatre.Nav();
        var closedWaters = c.ClosedWaters(side);
        bool tightSoviet = concept.Stance == Stance.Bastion; // Bastion defence relies on tighter overlapping SAM boxes

        // Build desired (relativeDeg, rangeNm) per wingman based on archetype and ship capabilities.
        var desired = new List<(ObjectBase ship, double relDeg, double rangeNm)>();
        var remaining = new List<(Unit unit, ObjectBase ship)>(wingmen.Select(w => (w.unit, w.ship)));

        void Place(ObjectBase ship, double relDeg, double nm)
        {
            desired.Add((ship, relDeg, nm));
            remaining.RemoveAll(r => r.ship == ship);
        }

        // 1. Active radar picket (capped at 10–12 nm for CBG, 9 nm for Western SAG; Soviet SAGs keep tight mutual SAM cover).
        if (picket != null && remaining.Any(r => r.ship == picket) && (archetype == Archetype.CarrierGroup || (archetype == Archetype.SurfaceAction && !tightSoviet)))
        {
            double picketNm = archetype == Archetype.CarrierGroup ? (tightSoviet ? 10.0 : 11.5) : 9.0;
            Place(picket, 0, picketNm);
        }

        // 2. HVUs & supply ships astern/core (supply within 1.8 nm so TaskGroup UNREP works seamlessly).
        var hvus = remaining.Where(r => r.unit.Item.IsLanding || r.unit.Item.IsSupply).ToList();
        for (int i = 0; i < hvus.Count; i++)
        {
            double nm = archetype == Archetype.Amphibious ? 1.0 + 0.6 * i : 1.8 + 0.5 * i;
            double rel = i == 0 ? 180 : (i % 2 == 1 ? 160 : -160);
            Place(hvus[i].ship, rel, nm);
        }

        if (archetype == Archetype.Minesweepers)
        {
            var list = remaining.ToList();
            for (int i = 0; i < list.Count; i++)
                Place(list[i].ship, i % 2 == 0 ? 155 : -155, 0.6 + 0.4 * (i / 2));
        }
        else if (archetype == Archetype.MissileBoats)
        {
            // Tight littoral echelon/spread-wedge (0.9–1.4 nm) so 6 boats fit inside Hormuz/Baltic channels.
            double[] angles = { 55, -55, 95, -95, 130, -130 };
            var list = remaining.ToList();
            for (int i = 0; i < list.Count; i++)
                Place(list[i].ship, angles[i % angles.Length], 1.0 + 0.35 * (i / 2));
        }
        else if (archetype == Archetype.AswHunter)
        {
            // Staggered line-abreast perpendicular to threat/search axis.
            bool hasTowed = remaining.Any(r => r.unit.Item.SonarKinds.Contains("towed"));
            double step = hasTowed ? 4.5 : 3.2;
            var list = remaining.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                double sideSign = i % 2 == 0 ? 1 : -1;
                Place(list[i].ship, sideSign * 90, step * (1 + i / 2));
            }
        }
        else
        {
            // CBG, SAG, or ARG: split remaining warships into Area AAW, Towed-Array ASW, Hull/VDS ASW, and General/Strikers.
            var areaAaw = remaining.Where(r => r.unit.Item.RangeOf(WeaponClass.AntiAir) >= 25)
                .OrderByDescending(r => r.unit.Item.Scores.AntiAir).ToList();
            double aawNm = archetype == Archetype.CarrierGroup ? (tightSoviet ? 5.5 : 8.0)
                : archetype == Archetype.SurfaceAction ? (tightSoviet ? 4.5 : 6.0) : 4.2;
            double[] aawAngles = { 30, -30, 0, 55, -55 };
            for (int i = 0; i < areaAaw.Count && i < aawAngles.Length; i++)
                Place(areaAaw[i].ship, aawAngles[i], aawNm);

            // Towed-array ASW escorts go to quiet outer flanks/rear quarters (never 180° dead astern in wake).
            var towedAsw = remaining.Where(r => r.unit.Item.SonarKinds.Contains("towed"))
                .OrderByDescending(r => r.unit.Item.Scores.AntiSub).ToList();
            double[] quietAngles = { 125, -125, 145, -145 };
            for (int i = 0; i < towedAsw.Count; i++)
                Place(towedAsw[i].ship, quietAngles[i % quietAngles.Length], archetype == Archetype.CarrierGroup ? 7.0 : 5.5);

            // Hull/VDS ASW escorts screen forward bows (±45°–65°) where submarines must position to shoot.
            var fwdAsw = remaining.Where(r => r.unit.Item.Scores.AntiSub > 0)
                .OrderByDescending(r => r.unit.Item.Scores.AntiSub).ToList();
            double[] fwdAngles = { 48, -48, 75, -75, 110, -110 };
            double aswNm = archetype == Archetype.CarrierGroup ? 4.2 : 3.8;
            for (int i = 0; i < fwdAsw.Count; i++)
                Place(fwdAsw[i].ship, fwdAngles[i % fwdAngles.Length], aswNm);

            // Remaining escorts/strikers fill beam/flank slots symmetrically.
            double[] flankAngles = { 85, -85, 135, -135, 35, -35 };
            var rest = remaining.ToList();
            for (int i = 0; i < rest.Count; i++)
                Place(rest[i].ship, flankAngles[i % flankAngles.Length], archetype == Archetype.CarrierGroup ? 4.5 : 3.5);
        }

        // Littoral compression: find the largest scale factor (1.0 -> 0.65 -> 0.40) whose stations all sit in valid open sea.
        double minDist = archetype is Archetype.Minesweepers or Archetype.MissileBoats ? 0.5 : 1.2;
        double[] scales = { 1.0, 0.65, 0.40 };
        double chosenScale = 0.40;
        foreach (double sc in scales)
        {
            if (desired.All(d => ValidStation(c, nav, closedWaters, lx, ly, threatDeg + d.relDeg, Math.Max(minDist, d.rangeNm * sc), out _)))
            {
                chosenScale = sc;
                break;
            }
        }

        foreach (var (ship, relDeg, rangeNm) in desired)
        {
            double distNm = Math.Max(minDist, rangeNm * chosenScale);
            if (!ValidStation(c, nav, closedWaters, lx, ly, threatDeg + relDeg, distNm, out var geo))
                if (!ValidStation(c, nav, closedWaters, lx, ly, threatDeg + relDeg, minDist, out geo))
                    continue;
            formation.ChangeStationPosition(ship, geo, false);
        }
    }

    static bool ValidStation(Campaign c, Navigation nav, Realm closedWaters, double lx, double ly, double bearingDeg, double distNm, out GeoPosition geo)
    {
        double rad = bearingDeg * Math.PI / 180.0;
        double sx = lx + distNm * KmPerNm * Math.Sin(rad);
        double sy = ly + distNm * KmPerNm * Math.Cos(rad);
        var (lat, lon) = c.Theatre.LatLonOf(sx, sy);
        geo = new GeoPosition(lat, lon);
        if (nav != null)
        {
            if (!nav.IsSea(sx, sy) || !nav.Clear(lx, ly, sx, sy)) return false;
            if (closedWaters != Realm.Open && nav.RealmAt(sx, sy) == closedWaters) return false;
        }
        float h = TerrainUtils.GetRealHeightInMetersAt(geo);
        if (h > -9990f && h > MinDepthM) return false;
        return true;
    }

    static double BearingDeg(double x1, double y1, double x2, double y2) =>
        (Math.Atan2(x2 - x1, y2 - y1) * 180.0 / Math.PI + 360.0) % 360.0;

    static double AngleDiffDeg(double a, double b)
    {
        double d = Math.Abs(a - b) % 360.0;
        return d > 180.0 ? 360.0 - d : d;
    }

    /// <summary>Whether a ship carries aircraft the game's flight deck AI flies from it.</summary>
    internal static bool AirBase(ObjectBase o) =>
        o._obp?._flightDeck != null && (o.HasRole(ObjectBaseParameters.UnitRoles.Carrier) || o.HasRole(ObjectBaseParameters.UnitRoles.Airfield)
            || o.HasRole(ObjectBaseParameters.UnitRoles.CVS) || o.HasRole(ObjectBaseParameters.UnitRoles.CVL));
}
