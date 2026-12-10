using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Aircraft across a time jump. The game cannot run ahead, so the campaign's rules fly the air through the jump:
/// <list type="bullet">
/// <item>Before it, each aircraft in the air in the game is reported to the rules, with where it is going, its fuel, its
/// loadout, its radar, sonar and weapons settings, and its damage. The rules fly it on as part of a flight with a standing task, and relieve it when it turns for home.</item>
/// <item>After it, every aircraft lands on its base or carrier at once, with the call the game makes at the end of a Task
/// Force mission. Then each aircraft the rules have in the air is taken off its base's deck and put in the air where the
/// rules have it, with its fuel, loadout, settings and damage, flying its task.</item>
/// </list>
/// </summary>
static class AirJump
{
    /// <summary>The height in the game's units of a height in feet, as the game reads mission files.</summary>
    const double UnityPerFoot = 0.004535709973424673;

    /// <summary>Half the side of the square a flight on station flies round, in km. A modelling choice: about the size of a
    /// patrol box, and small for a helicopter, which works close in.</summary>
    const double BoxKm = 15, HelicopterBoxKm = 5;

    /// <summary>Laps of its box a flight on station is given. More than its fuel allows: the game sends it home at bingo
    /// fuel.</summary>
    const int Laps = 8;

    /// <summary>Whether an object is an aircraft or helicopter in flight.</summary>
    static bool Flying(ObjectBase o) => o is Aircraft { _isInFlight: true } || o is Helicopter { _isInFlight: true };

    /// <summary>The share of a full load of fuel an aircraft has left: its range left over its full range, which is how the
    /// game keeps fuel.</summary>
    internal static double Fuel(ObjectBase o) =>
        o._obp._maxRangeInKm > 0 ? Math.Clamp(o.RangeInKm.Value / o._obp._maxRangeInKm, 0, 1) : 0.5;

    /// <summary>Gives an aircraft a share of a full load of fuel, as range left.</summary>
    internal static void SetFuel(ObjectBase o, double share)
    {
        if (o._obp._maxRangeInKm > 0) o.RangeInKm.Value = (float)(Math.Clamp(share, 0.05, 1) * o._obp._maxRangeInKm);
    }

    /// <summary>The jump command's words for each side's aircraft in the air: see Commands' "jump".</summary>
    internal static IEnumerable<string> Report(BattlePlan plan, Func<ObjectBase, GeoPosition?> lastWaypoint)
    {
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllObjects.ToList())
        {
            if (o == null || o.IsDestroyed || o._obp == null || o._geoPosition == null || !Flying(o)) continue;
            int side = o._taskforce == Globals._playerTaskforce ? 1 : o._taskforce == Globals._enemyTaskforce ? 2 : 0;
            if (side == 0) continue;
            var (x, y) = plan.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
            var go = lastWaypoint(o);
            var (gx, gy) = go.HasValue ? plan.KmOf(go.Value._latitude, go.Value._longitude) : (double.NaN, double.NaN);
            string loadout = Uri.EscapeDataString(o._obp._loadoutVariant ?? "");
            yield return FormattableString.Invariant($"a{side}:{o._obp._objectIniName}:{x:0.##}:{y:0.##}:{gx:0.##}:{gy:0.##}:{Fuel(o):0.###}:{loadout}:{Settings(o)}:{o._ciwsDamageTaken:0.###}");
        }
    }

    /// <summary>An aircraft's settings as the player or the game left them, as four digits: air search radar on (1) or off
    /// (0), surface search radar on or off, active sonar on or off, and its weapons status as the game numbers it.</summary>
    static string Settings(ObjectBase o) =>
        $"{(o.IsAirSearchRadarsOn.Value ? 1 : 0)}{(o.IsSurfaceSearchRadarsOn.Value ? 1 : 0)}{(o.IsActiveSonarsOn.Value ? 1 : 0)}{(int)o.WeaponState.Value}";

    /// <summary>Gives an aircraft the settings Settings coded, with the game's own switches.</summary>
    static void Apply(ObjectBase o, string code)
    {
        if (code == null || code.Length < 4 || !code.All(char.IsDigit)) return;
        try
        {
            if (code[0] == '1') o.EnableRadars(RadarParameters.Role.Air); else o.DisableRadars(RadarParameters.Role.Air);
            if (code[1] == '1') o.EnableRadars(RadarParameters.Role.Surface); else o.DisableRadars(RadarParameters.Role.Surface);
            if (code[2] == '1') o.EnableActiveSonars(voiceover: false); else o.DisableActiveSonars(voiceover: false);
            o.SetWeaponStatus((ObjectBase.WeaponStatus)(code[3] - '0'));
        }
        catch (Exception e) { Entry.Log.LogWarning($"Could not set the settings of {o.name}: {e.Message}"); }
    }

    /// <summary>Lands every aircraft on its base or carrier at once, on both sides, with the game's own call: refuelled, its
    /// stores back in the magazine. Airliners, which belong to no base, keep flying.</summary>
    internal static void LandAll()
    {
        foreach (var unit in Singleton<ObjectsManager>.Instance._listOfAllUnits.ToList())
        {
            var deck = unit == null || unit.IsDestroyed ? null : unit._obp?._flightDeck;
            if (deck == null || deck.Inoperable.Value) continue;
            try { deck.RecoverAll(instant: true, abortAllTasks: true); }
            catch (Exception e) { Entry.Log.LogWarning($"Could not land the aircraft of {unit.name}: {e.Message}"); }
        }
    }

    /// <summary>Puts the rules' flights in the air. Each aircraft comes off the deck of its side's base or carrier nearest
    /// where the rules have it land, which holds one of its type; with none there, it stays on the ground.</summary>
    internal static void FlyFlights(Campaign c, BattlePlan plan)
    {
        var objects = Singleton<ObjectsManager>.Instance;
        var bases = objects._listOfAllUnits.Where(o => o != null && !o.IsDestroyed && o._obp?._flightDeck != null
                                                       && !o._obp._flightDeck.Inoperable.Value && o._geoPosition != null).ToList();
        int flown = 0, grounded = 0;
        foreach (var f in c.Flights.ToList())
        {
            var tf = f.Side == c.Human ? Globals._playerTaskforce : Globals._enemyTaskforce;
            var (hx, hy) = c.HomeOf(f);
            var (gx, gy) = c.Heading(f);
            double KmFromHome(ObjectBase o)
            {
                var (x, y) = plan.KmOf(o._geoPosition._latitude, o._geoPosition._longitude);
                return (x - hx) * (x - hx) + (y - hy) * (y - hy);
            }
            foreach (var u in f.Planes.Where(u => !u.Sunk))
            {
                var home = bases.Where(o => o._taskforce == tf && o._obp._flightDeck.GetVehicleByName(u.Item.Key) is VehicleTypeOnBoard v
                                            && v.Squadrons.Any(s => s.Numbers > 0)).OrderBy(KmFromHome).FirstOrDefault();
                if (home != null && Fly(c, plan, f, u, home, tf, gx, gy)) flown++;
                else grounded++;
            }
        }
        Entry.Log.LogInfo($"Time jump: {flown} aircraft put in the air as the rules fly them" + (grounded > 0 ? $", {grounded} left on the ground with none of their type aboard a base." : "."));
    }

    /// <summary>Takes one aircraft off a deck and puts it in the air: where its flight is, at its cruising height, with its
    /// fuel and loadout, heading for its task.</summary>
    static bool Fly(Campaign c, BattlePlan plan, Flight f, Unit u, ObjectBase home, Taskforce tf, double gx, double gy)
    {
        var deck = home._obp._flightDeck;
        var type = deck.GetVehicleByName(u.Item.Key);
        var squadron = type.Squadrons.First(s => s.Numbers > 0);
        bool helicopter = type._type == VehicleType.Helicopter;
        double height = BattleMission.Altitude(u.Item.Kind) * UnityPerFoot;
        var (lat, lon) = plan.LatLonOf(f.X, f.Y);
        var at = new GeoPosition(lat, lon, height);
        float bearing = (float)((Math.Atan2(gx - f.X, gy - f.Y) * 180 / Math.PI + 360) % 360);
        string loadout = LoadoutFor(type, f);
        var objects = Singleton<ObjectsManager>.Instance;
        var centre = Singleton<SceneCreator>.Instance.GeoCenterPosition;
        ObjectBase made;
        try
        {
            made = helicopter
                ? objects.createHelicopter(squadron._name, loadout, null, null, u.Item.Key, objects._listOfAllObjects.Count + 1, centre, at, new Vector3(0, bearing, 0), tf)
                : objects.createAircraft(squadron._name, loadout, null, null, u.Item.Key, objects._listOfAllObjects.Count + 1, centre, at, new Vector3(0, bearing, 0), tf,
                                         createMinimapSymbol: true, loadWeaponSystems: true);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not put a {u.Item.Key} in the air: {e.Message}");
            return false;
        }
        if (made == null) return false;

        // Off the deck: the counts AddVehicle raises, lowered by one.
        squadron.Numbers -= 1;
        type.Numbers -= 1;
        deck.AircraftCurrentlyOnBoard -= 1;
        made.Rebase(home);
        // As the game readies an aircraft it loads in the air.
        if (made is Aircraft plane)
        {
            plane.setTelegraph(2);
            plane._velocityInKnots = plane.SpeedCommand.Value.GetDemandedSpeedInKnots(plane);
            if (plane._obp._codeAnimations.TryGetValue("Gear_Extend", out var gear)) gear.setClosedState();
            plane.ImmediateStartEngines();
        }
        else if (made._obp._codeAnimations.TryGetValue("Gear_Extend", out var gear)) gear.setClosedState();
        SetFuel(made, f.FuelLeft);
        Apply(made, f.Settings);
        // The damage it carries: the same type has the same toughness, so the game's own figure carries over as it is.
        if (u.AirframeDamage > 0)
        {
            made._ciwsDamageTaken = (float)u.AirframeDamage;
            made.UpdateGunDamageState();
        }

        if (f.Homeward)
        {
            made.setOrder(global::SeaPower.Order.Type.ReturnToBase, home, displayOrderText: false);
            return true;
        }
        // On the way out, it flies to its station; patrols and guards then fly round it.
        if (!f.OnStation) Waypoint(made, plan, gx, gy, height, "Campaign task");
        if (f.Mission != Mission.Strike)
        {
            double box = helicopter ? HelicopterBoxKm : BoxKm;
            for (int lap = 0; lap < Laps; lap++)
                foreach (var (dx, dy) in new[] { (0.0, box), (box, 0.0), (0.0, -box), (-box, 0.0) })
                    Waypoint(made, plan, gx + dx, gy + dy, height, "Campaign station");
        }
        return true;
    }

    static void Waypoint(ObjectBase o, BattlePlan plan, double x, double y, double height, string name)
    {
        var (lat, lon) = plan.LatLonOf(x, y);
        o.setWaypointTask(new GeoPosition(lat, lon, height), name, WaypointData.WaypointHeightState.Number);
    }

    /// <summary>
    /// The loadout an aircraft flies with, by its game name:
    /// <list type="bullet">
    /// <item>The one its flight carried in the game, or carried by the flight it relieves, if the deck has it.</item>
    /// <item>Otherwise the deck's loadout in service this year that best fits the flight's task: air-to-air missiles for a
    /// guard; anti-ship missiles, then guided weapons, then bombs and rockets for a strike; sonobuoys and anti-submarine
    /// weapons for a patrol. Among equals, the deck's first.</item>
    /// <item>With none in service, the type's standard loadout.</item>
    /// </list>
    /// </summary>
    static string LoadoutFor(VehicleTypeOnBoard type, Flight f)
    {
        var loadouts = type.Loadouts?.ToList() ?? new List<Loadout>();
        if (f.Loadout != null && loadouts.Any(l => l.Name == f.Loadout)) return f.Loadout;
        int year = Singleton<SeaPower.Environment>.InstanceExists() ? Singleton<SeaPower.Environment>.Instance.Year : int.MaxValue;
        var usable = loadouts.Where(l => !l._isCivilian && l.ServiceEntryYear <= year).ToList();
        if (usable.Count == 0) return "";
        int Fit(Loadout l)
        {
            var k = l._loadoutCapabilities;
            return f.Mission switch
            {
                Mission.Guard => (k._hasLRAAM ? 4 : 0) + (k._hasMRAAM ? 3 : 0) + (k._hasSRAAM ? 2 : 0) + (k._hasGun ? 1 : 0)
                                 - (k._hasBombs || k._hasAShM ? 2 : 0),
                Mission.Strike => (k._hasAShM ? 8 : 0) + (k._hasLRAGM || k._hasMRAGM || k._hasSRAGM ? 4 : 0) + (k._hasASuWTorpedoes ? 4 : 0)
                                  + (k._hasBombs || k._hasCluster || k._hasRockets ? 2 : 0),
                _ => (k._hasSonobuoys ? 4 : 0) + (k._hasASWTorpedoes || k._hasASWMissiles ? 2 : 0),
            };
        }
        int best = usable.Max(Fit);
        return usable.First(l => Fit(l) == best).Name;
    }
}
