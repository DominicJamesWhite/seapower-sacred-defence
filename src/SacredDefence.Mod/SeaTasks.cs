using System;
using System.Collections.Generic;
using System.Linq;
using MapControl;
using SeaPower;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// The game's side of the peacetime tasks in Campaign (CampaignPeaceTasks.cs). The rules decide when a distress call or a
/// probe starts; this class acts it out with the game's own units and reports what happens as "tactical" commands.
/// <list type="bullet">
/// <item>Distress: a civilian vessel on the map is sunk with the game's own call, so its crew take to the game's life
/// rafts. A red ring marks the spot on the map. People the human's ships pick up are counted from the game's own tally.
/// When the rules close the call, rafts still afloat are taken away.</item>
/// <item>Probes: an attacker's warship inside the defender's 12 nm waters is reported on entry, each hour inside, and
/// on leaving. A defender's ship within the radio-contact distance of the 1986 UK–Soviet agreement challenges it: 2 nm
/// by day, 3 nm at night.</item>
/// <item>Incidents: a human's ship within 500 yards of a computer's warship.</item>
/// <item>Shadowing: each ten minutes the human's forces hold a live track on a rival warship.</item>
/// </list>
/// </summary>
static class SeaTasks
{
    /// <summary>The 1986 UK–Soviet agreement's radio-contact distances, in nm: 20 cables by day, 30 at night. Day is
    /// 06:00 to 18:00, a design choice.</summary>
    const double ChallengeDayNm = 2, ChallengeNightNm = 3;
    /// <summary>500 yards in nm: the widest close approach that a navy called unsafe in the named incidents
    /// (USS Cowpens, 2013).</summary>
    const double IncidentNm = 500 * 0.9144 / 1852;
    /// <summary>How far from the sinking vessel its rafts are looked for, in nm. A design choice.</summary>
    const double RaftSearchNm = 1.5;

    static readonly HashSet<int> inside = new(), challenged = new();
    static readonly Dictionary<int, double> reportedAt = new();
    static readonly HashSet<(int, int)> close = new();

    // The distress call being acted out.
    static int distressId = -1;
    static readonly HashSet<ObjectBase> rafts = new();
    static readonly HashSet<ObjectBase> raftsBefore = new();
    static int rescuedBefore, lastLeft = -1;
    static double placedAt;
    static PolygonDrawing ring;

    static MainGameViewModel View => Globals._mainGameViewModel;
    static MapDrawingLayer Layer => View?.Map?.DrawingLayer ?? View?.Drawings;

    internal static void Tick(Campaign c, BattlePlan plan)
    {
        try
        {
            Rescue(c, plan);
            if (c.Phase != Phase.Peace) { inside.Clear(); challenged.Clear(); return; }
            Probes(c, plan);
            Incidents(c);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Sea tasks: {e.Message}");
        }
    }

    /// <summary>Each ten minutes, before the campaign's step: the rival warships the human's forces hold a live track on.</summary>
    internal static void Step(Campaign c)
    {
        if (c.Phase != Phase.Peace || c.PlayAttacker) return;
        var tracks = Globals._playerTaskforce?.PlottingTable?.Vehicles;
        if (tracks == null) return;
        var held = new HashSet<ObjectBase>(tracks.Where(v => v?.Object != null && v.HasLiveTrack).Select(v => v.Object));
        var ids = BattleWatcher.LiveUnits().Where(l => l.side == 2 && held.Contains(l.unit) && Warship(c, l.id)).Select(l => l.id).ToList();
        if (ids.Count > 0) Session.RunStep("tactical shadow " + string.Join(" ", ids.Select(id => $"{id}:10")));
    }

    static bool Warship(Campaign c, int id) =>
        c.Player.Units.Concat(c.Neighbour.Units).FirstOrDefault(u => u.Id == id) is Unit u && Campaign.IsWarship(u.Item);

    // ---------- Probes and incidents ----------

    static void Probes(Campaign c, BattlePlan plan)
    {
        var attackers = new HashSet<int>(c.Neighbour.Units.Select(u => u.Id));
        var live = BattleWatcher.LiveUnits().Where(l => l.unit._geoPosition != null).ToList();
        double now = GameTime.missionElapsedTime;
        bool night = c.MinuteOfDay < 6 * 60 || c.MinuteOfDay >= 18 * 60;
        foreach (var (id, _, unit) in live.Where(l => attackers.Contains(l.id) && Warship(c, l.id)))
        {
            var (x, y) = plan.KmOf(unit._geoPosition._latitude, unit._geoPosition._longitude);
            bool isIn = c.DefenderWatersAt(x, y);
            if (isIn && (!inside.Contains(id) || c.PlayAttacker && now - reportedAt.GetValueOrDefault(id) > 3600))
            {
                inside.Add(id);
                reportedAt[id] = now;
                BattleWatcher.Report(FormattableString.Invariant($"tactical probe {id} in {x:0.##} {y:0.##}"));
            }
            else if (!isIn && inside.Remove(id))
            {
                challenged.Remove(id);
                BattleWatcher.Report($"tactical probe {id} out");
            }
            if (!isIn || challenged.Contains(id)) continue;
            var by = live.FirstOrDefault(l => !attackers.Contains(l.id) && Warship(c, l.id)
                                              && Traffic.Nm(l.unit._geoPosition, unit._geoPosition) <= (night ? ChallengeNightNm : ChallengeDayNm));
            if (by.unit == null) continue;
            challenged.Add(id);
            BattleWatcher.Report($"tactical challenged {id} {by.id}");
        }
    }

    /// <summary>A human's ship within 500 yards of a computer's warship. A pair counts again only once it has been more
    /// than 2 nm apart.</summary>
    static void Incidents(Campaign c)
    {
        var live = BattleWatcher.LiveUnits().Where(l => l.unit._geoPosition != null).ToList();
        foreach (var h in live.Where(l => l.side == 1))
            foreach (var k in live.Where(l => l.side == 2 && Warship(c, l.id)))
            {
                double nm = Traffic.Nm(h.unit._geoPosition, k.unit._geoPosition);
                if (nm > ChallengeDayNm) { close.Remove((h.id, k.id)); continue; }
                if (nm > IncidentNm || !close.Add((h.id, k.id))) continue;
                BattleWatcher.Report($"tactical incident {h.id} {k.id}");
            }
    }

    // ---------- Distress ----------

    static void Rescue(Campaign c, BattlePlan plan)
    {
        var d = c.OpenDistress;
        if (d == null)
        {
            if (distressId >= 0) EndDistress(c);
            return;
        }
        if (d.Id != distressId)
        {
            if (distressId >= 0) EndDistress(c);
            if (d.Placed) Rejoin(d, plan);
            else Place(c, plan, d);
            return;
        }
        FollowRafts(d, plan);
    }

    /// <summary>Sinks a random civilian vessel on the map, with the game's own call, so the game spawns its life rafts.</summary>
    static void Place(Campaign c, BattlePlan plan, Distress d)
    {
        var boats = Singleton<ObjectsManager>.Instance._listOfAllObjects
            .Where(o => o is Vessel && !o.IsDestroyed && o._geoPosition != null && o.Compartments != null && !o.Compartments._isSinking
                        && o._obp?._objectIniName is string n && (n.StartsWith("civ_fv_") || n.StartsWith("civ_ms_")))
            .ToList();
        distressId = d.Id;
        if (boats.Count == 0)
        {
            BattleWatcher.Report($"tactical distress {d.Id} none");
            return;
        }
        var boat = boats[UnityEngine.Random.Range(0, boats.Count)];
        raftsBefore.Clear();
        raftsBefore.UnionWith(Singleton<ObjectsManager>.Instance._listOfAllRafts.Where(r => r != null));
        rafts.Clear();
        rescuedBefore = Globals._playerTaskforce?._survivorsResqued ?? 0;
        lastLeft = -1;
        placedAt = GameTime.missionElapsedTime;
        var at = boat._geoPosition;
        var (x, y) = plan.KmOf(at._latitude, at._longitude);
        string name = boat.Name?.Value;
        if (string.IsNullOrWhiteSpace(name)) name = boat._obp._className;
        if (string.IsNullOrWhiteSpace(name)) name = "fishing boat";
        boat.Compartments.Sink(Compartments.SinkFocus.All);
        BattleWatcher.Report(FormattableString.Invariant($"tactical distress {d.Id} {x:0.##} {y:0.##} {name.Trim()}"));
        DrawRing(at);
    }

    /// <summary>After a load, finds the open call's rafts again near where its vessel sank.</summary>
    static void Rejoin(Distress d, BattlePlan plan)
    {
        distressId = d.Id;
        raftsBefore.Clear();
        rafts.Clear();
        rescuedBefore = Globals._playerTaskforce?._survivorsResqued ?? 0;
        lastLeft = -1;
        placedAt = GameTime.missionElapsedTime;
        var (lat, lon) = plan.LatLonOf(d.X, d.Y);
        DrawRing(new GeoPosition(lat, lon));
    }

    /// <summary>
    /// Gathers the rafts that appear near the sinking vessel, and reports people picked up. The human's pick-ups come
    /// from the game's own count of survivors rescued by the player's task force. Once every raft is empty, the call
    /// closes, as when other ships picked them up.
    /// </summary>
    static void FollowRafts(Distress d, BattlePlan plan)
    {
        if (ring == null || ring.Locations.Count == 0) return;
        var centre = Centre(ring.Locations);
        foreach (var r in Singleton<ObjectsManager>.Instance._listOfAllRafts)
            if (r != null && !r.IsDestroyed && !raftsBefore.Contains(r) && r._geoPosition != null && Traffic.Nm(r._geoPosition, centre) <= RaftSearchNm)
                rafts.Add(r);
        int left = rafts.Where(r => r != null && !r.IsDestroyed).Sum(r => r._obp.CurrentTransportedOnBoard.Value);
        int rescued = (Globals._playerTaskforce?._survivorsResqued ?? 0) - rescuedBefore;
        // The rafts spawn a few seconds apart as the vessel sinks: wait for them before calling the rafts empty.
        bool settled = rafts.Count > 0 && GameTime.missionElapsedTime - placedAt > 60;
        if (rescued > 0 || settled && left == 0 && lastLeft != 0)
        {
            rescuedBefore += Math.Max(0, rescued);
            lastLeft = left;
            BattleWatcher.Report($"tactical rescued {d.Id} {Math.Max(0, rescued)} {(settled ? left : Math.Max(1, left))}");
        }
    }

    static GeoPosition Centre(List<GeoPosition> points) =>
        new GeoPosition(points.Average(p => p._latitude), points.Average(p => p._longitude));

    /// <summary>A red ring, 1 nm across, drawn with the game's own polygon drawing where the vessel sank.</summary>
    static void DrawRing(GeoPosition at)
    {
        var layer = Layer;
        if (layer == null) return;
        var points = new List<GeoPosition>();
        double km = 0.926, dLat = km / 111.32, dLon = km / (111.32 * Math.Cos(at._latitude * Math.PI / 180));
        for (int i = 0; i < 12; i++)
        {
            double a = 2 * Math.PI * i / 12;
            points.Add(new GeoPosition(at._latitude + dLat * Math.Sin(a), at._longitude + dLon * Math.Cos(a)));
        }
        // A save keeps the map's drawings, so a ring drawn before is found again rather than drawn twice.
        ring = layer.Graphics.OfType<PolygonDrawing>().FirstOrDefault(g => g.Locations.Count == 12 && Traffic.Nm(Centre(g.Locations), at) < 0.05);
        if (ring == null)
        {
            ring = new PolygonDrawing { Locations = points };
            layer.Graphics.Add(ring);
        }
        ring.ColorPreset = DrawingColorPreset.Red;
    }

    /// <summary>The rules closed the call: rafts still afloat are taken away, with the people in them, and the ring goes.</summary>
    static void EndDistress(Campaign c)
    {
        foreach (var r in rafts.Where(r => r != null && !r.IsDestroyed).ToList())
            r.destroyObject(keepInFlightEffectAlive: false, score: false);
        if (ring != null) Layer?.Graphics.Remove(ring);
        ring = null;
        rafts.Clear();
        raftsBefore.Clear();
        distressId = -1;
    }

    internal static void Drop()
    {
        inside.Clear();
        challenged.Clear();
        reportedAt.Clear();
        close.Clear();
        rafts.Clear();
        raftsBefore.Clear();
        distressId = -1;
        ring = null;
    }
}
