using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>A ship in distress on the map: a civilian vessel that sinks, and its crew in the game's life rafts.</summary>
public class Distress
{
    public int Id;
    /// <summary>Campaign minutes, as Campaign.NowMinutes counts them, when the call came and when it closes.</summary>
    public double StartMinute, DueMinute;
    /// <summary>Hours people last in the water there now. Infinity when the water is warm enough or not known.</summary>
    public double SurvivalHours;
    /// <summary>The mod has picked the vessel and sunk it.</summary>
    public bool Placed, Closed;
    public string Name = "";
    public double X = double.NaN, Y = double.NaN;
    /// <summary>People the human's ships have picked up.</summary>
    public int Rescued;
}

/// <summary>A warship of the attacker in the defender's 12 nm waters in peace, or on its way there as a probe.</summary>
public class Intrusion
{
    public Unit Unit;
    /// <summary>Sent by the computer as a probe, and when.</summary>
    public bool Sent;
    public double SentMinute;
    public bool Entered, Challenged;
    /// <summary>The computer defender's ship sent to challenge a human attacker's ship.</summary>
    public Unit Challenger;
}

/// <summary>
/// Peacetime tasks in the tactical view, from docs/peacetime-tasks.md and the figures in tools/research/peacetime-tasks.md.
/// <list type="bullet">
/// <item>Rescue: a civilian vessel sinks and its crew take to the game's life rafts. The human's ships have until the
/// coast guard arrives, or until people in water that cold die, to pick them up. Picking anyone up earns support. A
/// missed call costs nothing.</item>
/// <item>Probes: the computer attacker sends a warship into the human defender's 12 nm waters. A defender's ship that
/// closes to the distance at which the 1986 UK–Soviet agreement requires radio contact challenges it. A probe that
/// leaves unchallenged costs support. A human attacker's ship in the defender's waters is a probe too, and the
/// computer defender sends a ship to challenge it.</item>
/// <item>Incidents: two rival warships within 500 yards raise tension, which brings the war nearer.</item>
/// <item>Shadowing: a live track held on one rival warship for some hours teaches the human defender's analysts about
/// that kind of ship.</item>
/// </list>
/// The mod measures what happens in the game and reports it as "tactical" commands, so a replay of the save gives the
/// same campaign. These tasks draw from their own random numbers, so the campaign's other draws are unchanged.
/// </summary>
public partial class Campaign
{
    Random taskRng;
    Random TaskRng => taskRng ??= new Random(Seed ^ 0x5EA5);

    public readonly List<Distress> Distresses = new List<Distress>();
    public readonly Dictionary<int, Intrusion> Intrusions = new Dictionary<int, Intrusion>();
    /// <summary>Minutes the human's forces have held a live track on each rival warship, by unit id, and the units
    /// already learned from.</summary>
    readonly Dictionary<int, double> shadowMinutes = new Dictionary<int, double>();
    readonly HashSet<int> studied = new HashSet<int>();
    /// <summary>Kinds of rival ship the human defender has learned about by shadowing, and the month each lesson ends.</summary>
    public readonly Dictionary<string, int> StudiedKinds = new Dictionary<string, int>();
    /// <summary>The last day each pair of ships, human's then computer's, had an incident.</summary>
    readonly Dictionary<(int, int), int> incidentDay = new Dictionary<(int, int), int>();
    /// <summary>The computer's ships whose orders a task changed, to be routed in the game at the next step.</summary>
    readonly List<Unit> taskRetasked = new List<Unit>();

    /// <summary>A warship for these tasks: a surface combatant, from patrol boat to carrier.</summary>
    public static bool IsWarship(Item i) => i.Kind is "boat" or "frigate" or "destroyer" or "cruiser" or "carrier";

    /// <summary>The campaign's clock in minutes.</summary>
    public double NowMinutes => Today * (double)Tuning.MinutesPerDay + MinuteOfDay;

    /// <summary>The distress call open now, or null.</summary>
    public Distress OpenDistress => Distresses.LastOrDefault(d => !d.Closed);

    /// <summary>The defender's territorial sea, as the map's tint draws it: within 12 nm of its land, islands included, up to
    /// the median line with another coast. On a map with no navigation mask, the defender's coastal areas.</summary>
    public bool DefenderWatersAt(double x, double y) => Theatre.Nav() is Navigation nav
        ? nav.DefenderWaters(x, y) ?? nav.IsSea(x, y) && nav.KmFromDefenderLand(x, y) <= Tuning.TerritorialSeaKm
        : Theatre.IsDefenderCoast(Theatre.AreaAt(x, y));

    /// <summary>
    /// The tasks' part of a step of peace in the tactical view: open distress calls close when time is up, and new calls
    /// and probes may start. Returns why a time jump should stop here, or null.
    /// </summary>
    string PeaceTasks(int minutes)
    {
        if (played == null || Phase != Phase.Peace) return null;
        double now = NowMinutes;
        string stop = null;
        if (OpenDistress is Distress open && now >= open.DueMinute) CloseDistress(open, timedOut: true);
        if (TaskRng.NextDouble() < minutes / (365.0 / Tuning.DistressCallsPerYear * Tuning.MinutesPerDay) && OpenDistress == null)
        {
            double sea = SeaTemperature.At(Theatre.Place?.Name, Now);
            double survive = SeaTemperature.SurvivalHours(sea);
            Distresses.Add(new Distress
            {
                Id = Distresses.Count + 1, StartMinute = now, SurvivalHours = survive,
                DueMinute = now + Math.Min(survive, Tuning.CoastGuardHours) * 60,
            });
            stop = "Distress call.";
        }
        if (TaskRng.NextDouble() < minutes / (365.0 / Tuning.ProbesPerYear * Tuning.MinutesPerDay) && !PlayAttacker
            && !Intrusions.Values.Any(i => i.Sent))
            stop ??= SendProbe();
        foreach (var i in Intrusions.Values.Where(i => i.Sent && !i.Entered && now - i.SentMinute > Tuning.ProbeGiveUpDays * Tuning.MinutesPerDay).ToList())
        {
            Intrusions.Remove(i.Unit.Id);
            SendBack(i.Unit);
        }
        return stop;
    }

    /// <summary>In a peace jump, a probe that reaches the defender's waters stops the jump, so the human sees it.</summary>
    string ProbeArrived()
    {
        var i = Intrusions.Values.FirstOrDefault(i => i.Sent && !i.Entered && !i.Unit.Sunk && DefenderWatersAt(i.Unit.X, i.Unit.Y));
        if (i == null) return null;
        i.Entered = true;
        return $"{Foe(true)}'s {i.Unit.Item.Name} enters your waters near {Theatre.Zones[Theatre.AreaAt(i.Unit.X, i.Unit.Y)]}.";
    }

    /// <summary>Whether a probe is on its way, when a peace jump runs in short steps so it stops near the waters' edge.</summary>
    bool ProbeSailing => Intrusions.Values.Any(i => i.Sent && !i.Entered);

    /// <summary>The computer attacker sends one free warship into the defender's waters and home again.</summary>
    string SendProbe()
    {
        var ships = Computer.Afloat.Where(u => u.Item.Kind is "boat" or "frigate" or "destroyer" or "cruiser" && played.Contains(u)
                                               && !u.Sunk && !u.Refuelling && !u.InRefit && u.Fuel > 0.5 && u.Group == 0
                                               && u.MineTarget < 0 && !Intrusions.ContainsKey(u.Id)).OrderBy(u => u.Id).ToList();
        var areas = Enumerable.Range(0, Theatre.Areas.Count).Where(a => Theatre.IsSea(a)
                                                                         && DefenderWatersAt(Theatre.Middle(a).x, Theatre.Middle(a).y)).ToList();
        if (ships.Count == 0 || areas.Count == 0) return null;
        var u = ships[TaskRng.Next(ships.Count)];
        int area = areas[TaskRng.Next(areas.Count)];
        u.Destination = u.Station = area;
        (u.GoX, u.GoY) = Theatre.Middle(area);
        u.Route.Clear();
        u.Route.Add((HomePort(Computer), double.NaN, double.NaN));
        Intrusions[u.Id] = new Intrusion { Unit = u, Sent = true, SentMinute = NowMinutes };
        taskRetasked.Add(u);
        Say($"{Foe(true)}'s {u.Item.Name} is heading for your waters near {Theatre.Zones[area]}.", LogKind.Sea, area);
        if (!PlayAttacker) Sign(+1, $"{Foe(true)}'s {u.Item.Name} probes your waters near {Theatre.Zones[area]}.");
        return "Rival warship heading for your waters.";
    }

    /// <summary>Sends a computer ship back to its home port.</summary>
    void SendBack(Unit u)
    {
        if (u.Sunk) return;
        u.Destination = u.Station = HomePort(Computer);
        (u.GoX, u.GoY) = (double.NaN, double.NaN);
        u.Route.Clear();
        taskRetasked.Add(u);
    }

    /// <summary>The computer's ships whose orders the tasks changed since the last call.</summary>
    List<Unit> TakeTaskRetasked()
    {
        var list = taskRetasked.Where(u => !u.Sunk && played != null && played.Contains(u)).Distinct().ToList();
        taskRetasked.Clear();
        return list;
    }

    // ---------- Reports from the game ----------

    /// <summary>The mod has picked a vessel for the open call and sunk it, at x, y km. A null name means no vessel was on
    /// the map: the call is dropped without a word.</summary>
    public void DistressPlaced(int id, double x, double y, string name)
    {
        var d = Distresses.FirstOrDefault(d => d.Id == id && !d.Closed);
        if (d == null) return;
        if (name == null) { d.Closed = true; return; }
        (d.Placed, d.X, d.Y, d.Name) = (true, x, y, name);
        int zone = Theatre.AreaAt(x, y);
        double sea = SeaTemperature.At(Theatre.Place?.Name, Now);
        double left = (d.DueMinute - NowMinutes) / 60;
        // Whichever comes first: the people in the water die, or the coast guard arrives.
        string time = d.SurvivalHours <= Tuning.CoastGuardHours
            ? $"In water at {sea:0}°C people last about {Hours(left)}."
            : $"The coast guard arrives in {Hours(left)}.";
        Say($"Distress call: the {name} is sinking near {Theatre.Zones[zone]}. The crew are in life rafts. {time}", LogKind.Sea, zone);
    }

    static string Hours(double h) => h < 1 ? $"{Math.Max(1, Math.Round(h * 60)):0} minutes" : h < 1.05 ? "an hour" : $"{h:0.#} hours";

    /// <summary>The human's ships picked up people from a call's rafts; left is how many are still in them.</summary>
    public void Rescued(int id, int people, int left)
    {
        var d = Distresses.FirstOrDefault(d => d.Id == id && !d.Closed);
        if (d == null) return;
        d.Rescued += Math.Max(0, people);
        if (left <= 0) CloseDistress(d, timedOut: false);
    }

    void CloseDistress(Distress d, bool timedOut)
    {
        d.Closed = true;
        if (!d.Placed) return;
        int zone = Theatre.AreaAt(d.X, d.Y);
        if (d.Rescued > 0)
        {
            if (!PlayAttacker) Support = Math.Min(1, Support + Tuning.RescueSupport);
            Say($"Your ships picked up {d.Rescued} {(d.Rescued == 1 ? "survivor" : "survivors")} of the {d.Name}."
                + (PlayAttacker ? "" : " The papers praise the navy."), LogKind.Sea, zone);
        }
        else if (!timedOut) Say($"Other ships picked up the survivors of the {d.Name}.", LogKind.Sea, zone);
        else if (d.SurvivalHours <= Tuning.CoastGuardHours) Say($"The survivors of the {d.Name} are lost.", LogKind.Sea, zone);
        else Say($"The coast guard picks up the survivors of the {d.Name}.", LogKind.Sea, zone);
    }

    /// <summary>An attacker's warship is in the defender's waters at x, y km, as the mod reports on entry and each hour
    /// after. If the human is the attacker, the computer defender sends its nearest free ship to challenge it.</summary>
    public void ProbeIn(int id, double x, double y)
    {
        var u = Neighbour.Units.FirstOrDefault(u => u.Id == id && !u.Sunk && IsWarship(u.Item));
        if (u == null || Phase != Phase.Peace) return;
        if (!Intrusions.TryGetValue(id, out var i)) Intrusions[id] = i = new Intrusion { Unit = u };
        int zone = Theatre.AreaAt(x, y);
        if (!i.Entered)
        {
            i.Entered = true;
            Say(PlayAttacker ? $"Your {u.Name} enters {Foe(false)}'s waters near {Theatre.Zones[zone]}."
                             : $"{Foe(true)}'s {u.Item.Name} enters your waters near {Theatre.Zones[zone]}.", LogKind.Sea, zone);
        }
        if (!PlayAttacker || i.Challenged) return;
        i.Challenger ??= Player.Afloat.Where(c => c.Item.Kind is "boat" or "frigate" or "destroyer" or "cruiser" && played != null
                                                  && played.Contains(c) && !c.Sunk && !c.Refuelling && !c.InRefit && c.Group == 0
                                                  && !Intrusions.Values.Any(o => o.Challenger == c))
                                      .OrderBy(c => (c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y)).FirstOrDefault();
        if (i.Challenger == null) return;
        i.Challenger.Destination = i.Challenger.Station = zone;
        (i.Challenger.GoX, i.Challenger.GoY) = (x, y);
        i.Challenger.Route.Clear();
        taskRetasked.Add(i.Challenger);
    }

    /// <summary>An attacker's warship has left the defender's waters. An unchallenged probe of the human defender costs
    /// support.</summary>
    public void ProbeOut(int id)
    {
        if (!Intrusions.TryGetValue(id, out var i) || !i.Entered) return;
        Intrusions.Remove(id);
        var u = i.Unit;
        if (i.Sent) SendBack(u);
        if (i.Challenger != null) SendHomeChallenger(i.Challenger);
        if (Phase != Phase.Peace) return;
        if (PlayAttacker)
            Say($"Your {u.Name} leaves {Foe(false)}'s waters{(i.Challenged ? ", challenged by its navy" : " unchallenged")}.", LogKind.Sea, u.Zone);
        else if (i.Challenged)
            Say($"{Foe(true)}'s {u.Item.Name} leaves your waters, challenged by your navy.", LogKind.Sea, u.Zone);
        else
        {
            Support -= Tuning.UnchallengedProbeSupport;
            CheckSupport();
            Say($"{Foe(true)}'s {u.Item.Name} leaves your waters unchallenged. The papers ask where the navy was.", LogKind.Politics, u.Zone);
        }
    }

    void SendHomeChallenger(Unit c)
    {
        if (c.Sunk) return;
        c.Destination = c.Station = HomePort(Player);
        (c.GoX, c.GoY) = (double.NaN, double.NaN);
        c.Route.Clear();
        taskRetasked.Add(c);
    }

    /// <summary>A defender's ship came close enough to an attacker's ship in the defender's waters to challenge it.</summary>
    public void Challenged(int probeId, int byId)
    {
        if (!Intrusions.TryGetValue(probeId, out var i) || i.Challenged || Phase != Phase.Peace) return;
        i.Challenged = true;
        var by = Player.Units.FirstOrDefault(u => u.Id == byId);
        Say(PlayAttacker ? $"{Foe(true)}'s {by?.Item.Name ?? "navy"} challenges your {i.Unit.Name}."
                         : $"{by?.Name ?? "Your navy"} challenges {Foe(false)}'s {i.Unit.Item.Name}.", LogKind.Sea, i.Unit.Zone);
        if (i.Challenger != null) { SendHomeChallenger(i.Challenger); i.Challenger = null; }
    }

    /// <summary>A human's ship and a computer's ship passed within 500 yards in peace: tension rises, once a day for a pair.</summary>
    public void Incident(int humanId, int computerId)
    {
        if (Phase != Phase.Peace) return;
        var a = Human.Units.FirstOrDefault(u => u.Id == humanId);
        var b = Computer.Units.FirstOrDefault(u => u.Id == computerId);
        if (a == null || b == null || !IsWarship(b.Item)) return;
        if (incidentDay.TryGetValue((humanId, computerId), out int day) && day == Today) return;
        incidentDay[(humanId, computerId)] = Today;
        Tension *= Tuning.IncidentTension;
        Say($"Incident at sea: {a.Name} and {Foe(false)}'s {b.Item.Name} pass within 500 yards. {Foe(true)} protests.", LogKind.Sea, a.Zone);
        if (!PlayAttacker) Sign(+1, $"Incident at sea: {a.Name} and {Foe(false)}'s {b.Item.Name}.");
    }

    /// <summary>Minutes the human's forces held a live track on rival warships, by unit id. A human defender learns about
    /// a kind of ship from one shadowed long enough.</summary>
    public void Shadowed(IEnumerable<(int id, double minutes)> tracks)
    {
        if (Phase != Phase.Peace || PlayAttacker) return;
        foreach (var (id, minutes) in tracks)
        {
            var u = Computer.Units.FirstOrDefault(u => u.Id == id && !u.Sunk && IsWarship(u.Item));
            if (u == null || studied.Contains(id)) continue;
            shadowMinutes[id] = shadowMinutes.GetValueOrDefault(id) + minutes;
            if (shadowMinutes[id] < Tuning.ShadowHoursToStudy * 60) continue;
            studied.Add(id);
            bool known = StudiedKinds.TryGetValue(u.Item.Kind, out int until) && Month < until;
            StudiedKinds[u.Item.Kind] = Month + Tuning.StudyMonths;
            if (known) continue;
            UpdateEstimate();
            Say($"Shadowing {Foe(false)}'s {u.Item.Name} for {Tuning.ShadowHoursToStudy:0} hours teaches your analysts about its {u.Item.Kind}s. "
                + "Your estimate of them is closer.", LogKind.Sea, u.Zone);
        }
    }

    /// <summary>The spread of the human defender's estimate of one kind of rival ship: halved while a lesson from
    /// shadowing lasts.</summary>
    double EstimateSpread(string kind, double spread) =>
        StudiedKinds.TryGetValue(kind, out int until) && Month < until ? spread / 2 : spread;

    /// <summary>The war ends every peacetime task.</summary>
    void EndPeaceTasks()
    {
        foreach (var d in Distresses) d.Closed = true;
        foreach (var i in Intrusions.Values)
            if (i.Challenger != null) SendHomeChallenger(i.Challenger);
        Intrusions.Clear();
    }
}
