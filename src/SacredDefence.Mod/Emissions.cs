using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Emission control: when the ships and coastal batteries the computer commands use radar and active sonar, by their
/// doctrine's concept (WarConcept, docs/war-staff.md). Checked each second in war. The game's own routine keeps ships dark,
/// then has every ship near a threat switch on everything for 5 minutes; its "forced EMCON" flag turns that off, and leaves
/// each ship free to defend itself against a weapon it has identified coming at it.
/// <list type="bullet">
/// <item>Silent: the usual state. The group listens, and lives on what aircraft, shore radars and other ships report.</item>
/// <item>Picket: one ship, never a carrier, searches the air for the rest. For a doctrine that uses pickets, when enemy
/// strike aircraft could reach the group and no radar aircraft of its own is up; and for any group whose place an enemy
/// radar has probably found already.</item>
/// <item>Sweep: one ship turns its surface radar on for a few seconds, to fix an enemy ship the group knows of but cannot
/// place well enough to fire at.</item>
/// <item>Close action: every ship uses its surface radar, once an enemy ship is placed within FightKm. Guns and missiles
/// that ride a radar beam need it, and both sides can see each other by then.</item>
/// <item>Defend: every ship uses all its radars, while hostile aircraft or weapons are close and for a while after.</item>
/// </list>
/// What a side knows comes only from its own plot: a radar it hears by ESM, never one it has not heard.
/// <para>Units whose work is to look radiate all the time, in peace and war, on both sides: see Watchers.</para>
/// </summary>
static class Emissions
{
    const double KmPerNm = 1.852, UnitsPerKm = 27.559496 / KmPerNm;
    /// <summary>How near a hostile aircraft or weapon sets a group to defend itself, in km, and how long it stays so once
    /// clear, in game seconds. Design choices: 100 km is about 6 minutes' flight for a strike aircraft at 540 knots, and 5
    /// minutes is the game's own alert.</summary>
    const double DefendKm = 100, DefendSeconds = 300;
    /// <summary>How near a hostile radar the group hears has probably found it, in km: about a ship's radar horizon to a ship,
    /// and that of an aircraft at 5,000 m. How long it then counts as found, in game seconds. Design choices.</summary>
    const double ShipHearsKm = 45, AircraftHearsKm = 300, FoundSeconds = 1800;
    /// <summary>Game seconds a surface sweep lasts: the game's own.</summary>
    const double SweepSeconds = 20;
    /// <summary>How far off a contact is worth a sweep, in km: about a warship's radar horizon to another.</summary>
    const double SweepKm = 60;
    /// <summary>How near a placed enemy ship starts a close action, in km, and how long one lasts past the last sight of it, in
    /// game seconds. Design choices: 40 km is about a Gabriel II's or a Styx's reach.</summary>
    const double FightKm = 40, FightSeconds = 120;
    /// <summary>How near a radar aircraft must be to cover a group, in km.</summary>
    /// <summary>Terminal reactive jamming radius in km (~16 nm): ships never light up offensive jammers at DefendKm (100 km)
    /// to avoid creating a 200 nm Home-on-Jam beacon.</summary>
    const double TerminalJamKm = 30;
    /// <summary>Computer shore SAM/radar sites blink off for this many game seconds when an inbound weapon/ARM threatens.</summary>
    const double BlinkSeconds = 60;
    static readonly Dictionary<ObjectBase, double> blinkUntil = new Dictionary<ObjectBase, double>();

    sealed class State
    {
        public double DefendUntil = double.NegativeInfinity, FoundUntil = double.NegativeInfinity, SweptAt = double.NegativeInfinity, SweepUntil = double.NegativeInfinity, FightUntil = double.NegativeInfinity;
        public ObjectBase Sweeper;
        public ObjectBase Picket;
        public double PicketUntil = double.NegativeInfinity;
    }

    const double PicketTenureSeconds = 600;

    /// <summary>The ship currently assigned as active air-search radar picket for this formation's leader, or null.</summary>
    internal static ObjectBase PicketOf(ObjectBase leader) =>
        leader != null && states.TryGetValue(leader, out var s) && s.Picket != null && !s.Picket.IsDestroyed ? s.Picket : null;

    /// <summary>A group's state, by its leader.</summary>
    static readonly Dictionary<ObjectBase, State> states = new Dictionary<ObjectBase, State>();
    /// <summary>The units whose radars this now commands.</summary>
    static readonly HashSet<ObjectBase> held = new HashSet<ObjectBase>();
    /// <summary>Whether enemy strike aircraft could reach an area, by side, area and tenth minute of the war.</summary>
    static readonly Dictionary<(Side side, int area), (int at, bool yes)> airDanger = new Dictionary<(Side, int), (int, bool)>();

    /// <summary>How far from its side's bases an aircraft uses its radar, in km: clear of the circuit. A design choice.</summary>
    const double ClearOfBaseKm = 15;

    /// <summary>The human's radar stations, anti-air sites and radar aircraft already switched on once, each with the game
    /// second of its last alert, and whether its radars were on, when last looked at out of an alert.</summary>
    static readonly Dictionary<ObjectBase, (double raised, bool on)> watching = new Dictionary<ObjectBase, (double, bool)>();

    const double CoverKm = 300;

    internal static void Drop()
    {
        watching.Clear();
        states.Clear();
        held.Clear();
        airDanger.Clear();
        blinkUntil.Clear();
    }

    internal static void Tick(Campaign c)
    {
        Watchers(c, c.Computer, Globals._enemyTaskforce, 2);
        Watchers(c, c.Human, Globals._playerTaskforce, 1);
        if (c.Phase != Phase.War) { Release(); return; }
        Command(c, c.Computer, Globals._enemyTaskforce, 2);
        if (Spectator.Flying) Command(c, c.Human, Globals._playerTaskforce, 1);
        foreach (var dead in states.Keys.Where(o => o == null || o.IsDestroyed).ToList()) states.Remove(dead);
    }

    /// <summary>
    /// Keeps on the radars of a side's radar stations, anti-air sites and radar aircraft in flight. The game turns every radar
    /// of a land unit off when an alert ends, and never on again; it makes a site that arrives later without turning its
    /// radar on; and it gives an aircraft the emission state of its base, which has no radar, so a radar aircraft flies
    /// dark.
    /// <list type="bullet">
    /// <item>The computer's are turned on whenever they are off.</item>
    /// <item>The human's are turned on once, and again when the end of an alert turned them off. One the player turns off stays
    /// off.</item>
    /// </list>
    /// A unit with a weapon coming at it is left alone.
    /// </summary>
    static void Watchers(Campaign c, Side own, Taskforce force, int number)
    {
        if (force == null) return;
        bool human = number == 1 && !Spectator.Flying;
        var units = own.Afloat.ToDictionary(u => u.Id);
        var look = new List<ObjectBase>();
        foreach (var (id, side, o) in BattleWatcher.LiveUnits())
            if (side == number && o is LandUnit && units.TryGetValue(id, out var u) && (u.Item.IsRadarSite || u.Item.IsSamSite)) look.Add(o);
        var radarPlanes = new HashSet<string>(own.Afloat.Where(u => u.Item.Kind == "aew").Select(u => u.Item.Key));
        if (radarPlanes.Count > 0)
        {
            var all = Singleton<ObjectsManager>.Instance._listOfAllUnits.Where(o => o != null && !o.IsDestroyed && o._taskforce == force && o._geoPosition != null).ToList();
            var bases = all.Where(Formations.AirBase).ToList();
            look.AddRange(all.Where(o => o is Aircraft { _isInFlight: true } && radarPlanes.Contains(o._obp?._objectIniName)
                                         && !bases.Any(b => Km(b._geoPosition, o._geoPosition) < ClearOfBaseKm)));
        }
        foreach (var gone in watching.Keys.Where(o => o == null || o.IsDestroyed).ToList()) watching.Remove(gone);
        foreach (var gone in blinkUntil.Keys.Where(o => o == null || o.IsDestroyed).ToList()) blinkUntil.Remove(gone);
        double now = GameTime.missionElapsedTime;
        foreach (var o in look)
        {
            if (o._ai == null || !(o.HasAirSearchRadar() || o.HasSurfaceSearchRadar())) continue;
            // Computer shore SAM/radar sites blink dark briefly ONLY when an anti-radiation missile threatens
            // (never blinding the site against subsonic cruise missiles or bombs).
            if (!human && o is LandUnit)
            {
                bool inboundArm = o._incomingWeapons != null && o._incomingWeapons.Any(w =>
                {
                    if (w == null || w.IsDestroyed) return false;
                    string n = (w._obp?._objectIniName ?? w.name ?? "").ToLowerInvariant();
                    return n.Contains("shrike") || n.Contains("harm") || n.Contains("arm") || n.Contains("agm-45")
                        || n.Contains("agm-78") || n.Contains("agm-88") || n.Contains("kh-28") || n.Contains("kh-58")
                        || n.Contains("kh-31") || n.Contains("martel") || n.Contains("as-11") || n.Contains("as-12");
                });
                if (inboundArm && !blinkUntil.ContainsKey(o))
                    blinkUntil[o] = now + BlinkSeconds;
                if (blinkUntil.TryGetValue(o, out double until))
                {
                    if (now < until)
                    {
                        if (Radiates(o)) { o.DisableAirSearchRadars(); o.DisableSurfaceSearchRadars(); }
                        continue;
                    }
                    blinkUntil.Remove(o);
                }
            }
            bool on = Radiates(o), alert = o._ai._onAlert, first = !watching.TryGetValue(o, out var last);
            // An alert that ended since the last look turned them off. While one lasts, the game has them on.
            bool turnedOff = !first && last.on && !alert && o._ai._alertRaisedTime > last.raised;
            bool turnOn = !on && !o.HasObservedIdentifiedInboundWeapon() && (!human || first || turnedOff);
            if (turnOn) o.EnableAllRadars();
            if (first && alert) watching[o] = (o._ai._alertRaisedTime - 1, true);
            else if (!alert) watching[o] = (o._ai._alertRaisedTime, on || turnOn);
        }
    }

    /// <summary>Whether any of a unit's search radars is on or turning on, read from the radars themselves: the game marks a
    /// unit's radars as on at the mission's start, whether they are or not.</summary>
    static bool Radiates(ObjectBase o) => o._obp != null && o._obp._airSearchRadars.Concat(o._obp._surfaceSearchRadars).Any(x => x.IsOn.Value);

    /// <summary>Out of war the game's own routine has the radars again.</summary>
    static void Release()
    {
        if (held.Count == 0) return;
        foreach (var o in held)
            if (o != null && !o.IsDestroyed && o._ai != null) o._ai._excludeFromAIRadarRoutine = false;
        held.Clear();
        states.Clear();
    }

    /// <summary>One thing a side's plot holds on the enemy.</summary>
    struct Contact
    {
        public GeoPosition At;
        public bool Air, Surface, Submarine, Weapon, Fixed, Heard;
    }

    static double Km(GeoPosition a, GeoPosition b) => a.GetDistance(b) / UnitsPerKm;

    static void Command(Campaign c, Side own, Taskforce force, int number)
    {
        if (force == null) return;
        double now = GameTime.missionElapsedTime;
        var concept = c.ConceptOf(own);
        var units = own.Afloat.ToDictionary(u => u.Id);
        var ships = new List<(Unit unit, ObjectBase ship)>();
        foreach (var (id, side, o) in BattleWatcher.LiveUnits())
            if (side == number && o._geoPosition != null && o._ai != null && units.TryGetValue(id, out var u)
                && (o is Vessel || o is LandUnit && u.Item.IsBattery)) ships.Add((u, o));
        if (ships.Count == 0) return;

        var plot = Plot(force);
        var radarPlanes = new HashSet<string>(own.Afloat.Where(u => u.Item.Kind == "aew").Select(u => u.Item.Key));
        var cover = radarPlanes.Count == 0 ? new List<ObjectBase>() : Singleton<ObjectsManager>.Instance._listOfAllUnits.Where(o => o is Aircraft { _isInFlight: true } && !o.IsDestroyed && o._taskforce == force
            && o._geoPosition != null && radarPlanes.Contains(o._obp?._objectIniName)).ToList();
        foreach (var g in ships.GroupBy(s => Leader(s.ship, s.unit, ships)))
            try { Group(c, own, concept, g.Key, g.ToList(), plot, cover, now); }
            catch (Exception e) { Entry.Log.LogWarning($"Emission control of {g.Key.getUIDAndName()}: {e.Message}"); }
    }

    /// <summary>The unit a group is kept by: its campaign group or task group leader (so littoral independent transit never
    /// shatters group EMCON), else its formation's leader, else the first piece of a battery, or the ship itself.</summary>
    static ObjectBase Leader(ObjectBase o, Unit unit, List<(Unit unit, ObjectBase ship)> all)
    {
        if (o is LandUnit) return all.First(s => s.unit == unit).ship;
        if (unit.Group > 0)
        {
            var members = all.Where(s => s.unit.Group == unit.Group).ToList();
            if (members.Count > 1)
                return members.OrderByDescending(s => s.unit.Item.IsCarrier).ThenByDescending(s => s.ship.IsFormationLeader)
                    .ThenByDescending(s => s.unit.Item.Displacement).ThenBy(s => s.unit.Id).First().ship;
        }
        if (unit.TaskGroup != null)
        {
            var members = all.Where(s => s.unit.TaskGroup == unit.TaskGroup).ToList();
            if (members.Count > 1)
                return members.OrderByDescending(s => s.unit.Item.IsCarrier).ThenByDescending(s => s.ship.IsFormationLeader)
                    .ThenByDescending(s => s.unit.Item.Displacement).ThenBy(s => s.unit.Id).First().ship;
        }
        return o.Formation?.LeaderStation?.UnitObject is ObjectBase lead && lead != null && !lead.IsDestroyed ? lead : o;
    }

    static List<Contact> Plot(Taskforce force)
    {
        var list = new List<Contact>();
        foreach (var kv in force.PlottingTable.LocalVehicles.ToList())
        {
            var (o, v) = (kv.Key, kv.Value);
            if (o == null || o.IsDestroyed || v == null || v.IsDormant.Value || !v.PositionEstimate.HasValue) continue;
            bool weapon = o is WeaponBase;
            if (weapon ? v.CurrentRelationship() != RelationsState.Hostile
                : !o.isUnit() || !v.IsClassified || force.RelationshipTo(o._taskforce) != RelationsState.Hostile) continue;
            list.Add(new Contact
            {
                At = v.PositionEstimate.Value.Item1, Weapon = weapon && !(o is Torpedo), Air = o.IsAirUnit, Surface = o is Vessel, Submarine = o is Submarine,
                // Heard by its radar; placed by radar, sight or sonar.
                Heard = (v.DetectingSensors & SensorSystem.SensorTypeSet.ESM) != 0,
                Fixed = v.HasLiveTrack && (v.DetectingSensors & (SensorSystem.SensorTypeSet.SearchRadar | SensorSystem.SensorTypeSet.FCR | SensorSystem.SensorTypeSet.Visual)) != 0,
            });
        }
        return list;
    }

    static void Group(Campaign c, Side own, WarConcept concept, ObjectBase leader, List<(Unit unit, ObjectBase ship)> group, List<Contact> plot, List<ObjectBase> cover, double now)
    {
        if (!states.TryGetValue(leader, out var s)) states[leader] = s = new State();
        var at = leader._geoPosition;
        bool shore = leader is LandUnit;

        bool NearAny(GeoPosition p, double km) => group.Any(m => m.ship._geoPosition != null && Km(p, m.ship._geoPosition) <= km);
        if (group.Any(m => m.ship.HasObservedIdentifiedInboundWeapon()) || plot.Any(p => (p.Air || p.Weapon) && NearAny(p.At, DefendKm))) s.DefendUntil = now + DefendSeconds;
        if (s.DefendUntil > now || plot.Any(p => p.Heard && NearAny(p.At, p.Air ? AircraftHearsKm : ShipHearsKm))) s.FoundUntil = now + FoundSeconds;
        if (plot.Any(p => p.Surface && p.Fixed && NearAny(p.At, FightKm))) s.FightUntil = now + FightSeconds;
        bool defend = s.DefendUntil > now, found = s.FoundUntil > now, fight = s.FightUntil > now;

        // The picket: the best air radar that is not a carrier's. Held with a 10-minute tenure so it does not oscillate.
        bool wantPicket = !defend && !shore && (found || concept.RadarPicket && group.Count > 1 && !cover.Any(a => Km(a._geoPosition, at) <= CoverKm) && AirDanger(c, own, at));
        ObjectBase picket = null;
        if (wantPicket)
        {
            if (s.Picket != null && !s.Picket.IsDestroyed && group.Any(m => m.ship == s.Picket) && now < s.PicketUntil)
                picket = s.Picket;
            else
            {
                picket = group.Where(m => !m.unit.Item.IsCarrier && m.ship.HasAirSearchRadar()).OrderByDescending(m => m.unit.Item.AirRadarKm).ThenBy(m => m.unit.Id)
                    .Select(m => m.ship).FirstOrDefault();
                s.Picket = picket;
                s.PicketUntil = picket != null ? now + PicketTenureSeconds : double.NegativeInfinity;
            }
        }
        else if (defend || cover.Any(a => Km(a._geoPosition, at) <= CoverKm))
        {
            s.Picket = null;
            s.PicketUntil = double.NegativeInfinity;
        }

        // A sweep: to place an enemy ship well enough to fire at. A battery sweeps its water in any case, as it has no other eyes.
        bool armed = group.Any(m => m.unit.RoundsOf(WeaponClass.AntiShip) > 0);
        bool vague = plot.Any(p => p.Surface && !p.Fixed && Km(p.At, at) <= SweepKm);
        if (!defend && s.SweepUntil <= now && now - s.SweptAt >= concept.SweepMinutes * 60 && armed && (vague || shore))
        {
            s.Sweeper = group.Where(m => !m.unit.Item.IsCarrier && m.ship.HasSurfaceOrAirSurfaceSearchRadar()).OrderBy(m => m.ship == s.Sweeper ? 1 : 0)
                .ThenByDescending(m => m.unit.Item.SurfaceRadarKm).ThenBy(m => m.unit.Id).Select(m => m.ship).FirstOrDefault();
            (s.SweptAt, s.SweepUntil) = (now, now + SweepSeconds);
        }
        bool sweeping = s.SweepUntil > now;

        foreach (var (unit, ship) in group)
        {
            if (!ship._ai._excludeFromAIRadarRoutine)
            {
                ship._ai._excludeFromAIRadarRoutine = true;
                held.Add(ship);
            }
            // A ship with a weapon coming at it, or its own in the air, runs its sensors itself.
            if (ship.HasObservedIdentifiedInboundWeapon()) continue;
            Set(ship, defend || ship == picket, defend || fight && !unit.Item.IsCarrier || sweeping && ship == s.Sweeper);
            if (ship is Vessel)
            {
                Sonar(c, concept, unit, ship, plot);
                Jammer(unit, ship, plot);
            }
        }
    }

    static readonly System.Reflection.MethodInfo ceaseJamming = HarmonyLib.AccessTools.Method(typeof(ObjectBase), "CeaseOffensiveJamming");

    /// <summary>Reactive shipboard OECM discipline: keeps offensive jammers dark during Silent/Picket/Sweep/distant Defend
    /// so the fleet does not broadcast a 200 nm Home-on-Jam strobe, allowing jamming only against terminal inbound missiles.</summary>
    static void Jammer(Unit unit, ObjectBase ship, List<Contact> plot)
    {
        if (ship.IsOffensivelyJamming == null || !ship.IsOffensivelyJamming.Value) return;
        bool terminalThreat = ship.HasObservedIdentifiedInboundWeapon()
            || !unit.Item.IsCarrier && plot.Any(p => p.Weapon && Km(p.At, ship._geoPosition) <= TerminalJamKm);
        if (!terminalThreat) ceaseJamming?.Invoke(ship, null);
    }

    /// <summary>Turns a ship's air and surface search radars on or off, if they are not so already.</summary>
    static void Set(ObjectBase ship, bool air, bool surface)
    {
        if (air && !ship.IsAirSearchRadarsOn.Value) ship.EnableAirSearchRadars();
        if (surface && !ship.IsSurfaceSearchRadarsOn.Value) ship.EnableRadarsForSurfaceSearch();
        if (!surface && ship.IsSurfaceSearchRadarsOn.Value) ship.DisableSurfaceSearchRadars();
        // A radar that searches both was turned on for either.
        if (!air && !surface && ship.IsAirSearchRadarsOn.Value) ship.DisableAirSearchRadars();
    }

    /// <summary>Active sonar gives a ship away to a submarine much further off than it finds one. A ship pings only near a
    /// submarine it already has on its plot, as near as its doctrine allows, and one sent to hunt streams its passive
    /// array.</summary>
    static void Sonar(Campaign c, WarConcept concept, Unit unit, ObjectBase ship, List<Contact> plot)
    {
        bool hunting = c.IsHunting(unit);
        double near = plot.Where(p => p.Submarine).Select(p => Km(p.At, ship._geoPosition)).DefaultIfEmpty(double.MaxValue).Min();
        bool ping = near <= concept.ActiveSonarKm;
        if (ping && !ship.IsActiveSonarsOn.Value) ship.EnableActiveSonars(voiceover: false);
        else if (!ping && ship.IsActiveSonarsOn.Value) ship.DisableActiveSonars(voiceover: false);
        if (hunting && near > concept.ActiveSonarKm) ship.DeployTowedSonars(allowMessage: false);
    }

    /// <summary>Whether the side's staff think enemy strike aircraft can reach it here, worked out every ten minutes.</summary>
    static bool AirDanger(Campaign c, Side own, GeoPosition at)
    {
        var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude);
        int area = c.Theatre.AreaAt(x, y);
        if (airDanger.TryGetValue((own, area), out var known) && known.at == c.WarMinute) return known.yes;
        bool yes = c.FacesAirAttack(own, area);
        airDanger[(own, area)] = (c.WarMinute, yes);
        return yes;
    }
}
