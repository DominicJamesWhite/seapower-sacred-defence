using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Makes each of the computer's campaign groups a formation in the game, so its ships sail together:
/// <list type="bullet">
/// <item>A carrier leads, else the ship that already leads most of the group, else the biggest.</item>
/// <item>The others take places in a circle round the leader.</item>
/// <item>A ship that has left its group leaves the formation.</item>
/// </list>
/// A carrier is never put in another ship's formation: the game keeps the carrier's air patrols in the formation it leads.
/// </summary>
static class Formations
{
    /// <summary>The distance of the circle from its leader, in nautical miles: close enough for the ships' missiles to cover
    /// each other. A modelling choice.</summary>
    const float CircleNm = 2;

    /// <summary>Brings the formations of the computer's ships into line with their groups. Each ship comes with its group,
    /// 0 for none.</summary>
    internal static void Match(Campaign c, List<(Unit unit, ObjectBase ship)> ships)
    {
        var groups = ships.Where(s => s.unit.Group > 0).GroupBy(s => s.unit.Group).Where(g => g.Count() > 1).ToList();
        var grouped = new HashSet<ObjectBase>(groups.SelectMany(g => g).Select(s => s.ship));
        foreach (var (unit, ship) in ships)
            if (!grouped.Contains(ship)) Try(unit, () => Leave(ship));
        foreach (var g in groups)
        {
            var leader = Leader(g.ToList());
            string name = c.Computer.GroupNames.GetValueOrDefault(g.Key) ?? "Group";
            Try(g.First().unit, () => Form(name, leader, g.Select(s => s.ship).ToList()));
        }
    }

    static void Try(Unit unit, Action action)
    {
        try { action(); }
        catch (Exception e) { Entry.Log.LogWarning($"Could not set the formation of unit {unit.Id}: {e.Message}"); }
    }

    /// <summary>Takes a ship out of another ship's formation.</summary>
    static void Leave(ObjectBase ship)
    {
        if (ship.IsFormationWingman) ship.Formation.DetachUnit(ship);
    }

    static ObjectBase Leader(List<(Unit unit, ObjectBase ship)> group)
    {
        int Led(ObjectBase ship) => ship.IsFormationLeader ? group.Count(s => s.ship.Formation == ship.Formation) : 0;
        return group.OrderByDescending(s => s.unit.Item.IsCarrier).ThenByDescending(s => Led(s.ship))
            .ThenByDescending(s => s.unit.Item.Displacement).ThenBy(s => s.unit.Id).First().ship;
    }

    static void Form(string name, ObjectBase leader, List<ObjectBase> ships)
    {
        Leave(leader);
        var formation = leader.Formation ?? new UnitFormation(new UnitFormationParameters
        {
            _name = name, _leaderObject = leader, _pattern = UnitFormation.FormationPattern.Circle, _spacing = CircleNm,
        });
        int place = 0;
        foreach (var ship in ships)
        {
            if (ship == leader || ship.Formation == formation || AirBase(ship)) continue;
            if (ship.IsFormationLeader) ship.Formation.Disband();
            else Leave(ship);
            // The ship gets a place of its own. The game's AddUnit would give it the first empty one, which round a carrier
            // can be an aircraft's.
            Vector3 at;
            do at = UnitFormation.GetNewStationPositionInCircularFormation(CircleNm, ++place, false);
            while (formation.Stations.Any(s => s.UnitObject != null && (s.StationPosition - at).magnitude < 1f));
            var station = new Station(ship, at, formation);
            formation.Stations.Add(station);
            ship.Formation = formation;
            station.Tag = StationTag.Default;
            formation.ReturnToFormation(ship);
        }
    }

    /// <summary>Whether a ship carries aircraft the game's flight deck AI flies from it.</summary>
    internal static bool AirBase(ObjectBase o) =>
        o._obp?._flightDeck != null && (o.HasRole(ObjectBaseParameters.UnitRoles.Carrier) || o.HasRole(ObjectBaseParameters.UnitRoles.Airfield)
            || o.HasRole(ObjectBaseParameters.UnitRoles.CVS) || o.HasRole(ObjectBaseParameters.UnitRoles.CVL));
}
