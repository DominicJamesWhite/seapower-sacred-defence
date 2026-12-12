using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>One of the campaign's national sites placed in the campaign mission: its model and where it stands.</summary>
sealed class PlacedSite
{
    public int SiteId;
    public string Type;
    public double Lat, Lon;
    public bool Waterline, Offshore;
}

/// <summary>
/// Each side's national sites in the tactical view: terminals, ports, refineries, plants, cities and links. See
/// docs/stakes-and-loops.md.
/// <list type="bullet">
/// <item><b>Placed:</b> as the site's game model where the rules put it. Two sites at one point stand SpreadKm apart. Once
/// the game's terrain is loaded, a site on the wrong ground moves to the nearest right ground: see Settle.</item>
/// <item><b>Damage shown:</b> each part of the model the rules count as lost has its system broken, so it burns as the
/// game shows damage. The rules and the game count a site's damage alike: its destroyed parts over its damage points.</item>
/// <item><b>Side by rung:</b> a site its enemy's rung does not open stands on the neutral side, so no one's AI strikes it.
/// Once the rung opens it, it moves to its owner's side with the game's own transfer call.</item>
/// <item><b>Known to both sides:</b> each site is revealed to both task forces for the whole mission, as the stock
/// missions' Action_UnitRevealToTaskforce with time -1 does.</item>
/// <item><b>Damage back to the rules:</b> the parts the game has newly destroyed are sent by name with the sitehealth
/// command, at each ten-minute step and before a jump, as ship damage is, with the side whose weapons hit the site since
/// the last report (SiteHits).</item>
/// </list>
/// </summary>
static class NationalSites
{
    /// <summary>Two sites closer than SameSpotKm stand SpreadKm apart. A design choice: some sites share a town's point,
    /// such as Assab's port and refinery.</summary>
    const double SameSpotKm = 0.5, SpreadKm = 1.5;
    /// <summary>A unit of a site's model this near its point is taken as the site, as a save loads.</summary>
    const double MatchKm = 5;
    /// <summary>Seconds after the scene is seen before a site not found is made anew, and the terrain stops being waited for.</summary>
    const float WaitSeconds = 60f;
    /// <summary>The most damage shown by breaking systems while the rules count the site standing: above 0.99 the game
    /// destroys the unit.</summary>
    const double MostShownDamage = 0.98;
    /// <summary>The game counts a land unit as near the shore, where shore-only weapons such as the Styx can hit it, at most
    /// 2.267855 units of height above the sea (LandUnit.isNearShore). A waterline site stands no higher than ShoreTop.</summary>
    const float ShoreTop = 2.0f;
    /// <summary>How far Settle looks for the right ground, in nm, in steps of SettleStepNm.</summary>
    const float SettleNm = 3f, SettleStepNm = 0.05f;
    /// <summary>The game's destroyed share of a land unit's damage points.</summary>
    const double WreckedAbove = 0.99;

    sealed class Held
    {
        public PlacedSite Placed;
        public LandUnit Unit;
        /// <summary>Checked against the game's terrain.</summary>
        public bool Settled;
        /// <summary>The model's destroyed systems, by section name, when the rules and the game last agreed. A system
        /// destroyed in the game since then is new damage; one the rules have mended stays broken in the game, which
        /// cannot mend it, and is not sent again. Based is false until the first agreement.</summary>
        public bool Based;
        public HashSet<string> BaseBroken = new HashSet<string>();
        /// <summary>The sides whose weapons have hit it since the last report: 1 for the human's, 2 for the computer's.</summary>
        public HashSet<int> HitBy = new HashSet<int>();
        /// <summary>The model's damage share at the last look, and whether it was destroyed.</summary>
        public double Damage;
        public bool Wrecked;
        /// <summary>The task force it is revealed to, or null.</summary>
        public readonly HashSet<Taskforce> RevealedTo = new();
    }

    static readonly Dictionary<int, Held> held = new Dictionary<int, Held>();
    static readonly HashSet<ObjectBase> units = new HashSet<ObjectBase>();
    /// <summary>Sites not found in the scene that have been made anew, or tried, so each is tried once.</summary>
    static readonly HashSet<int> made = new HashSet<int>();

    internal static void Drop()
    {
        held.Clear();
        units.Clear();
        made.Clear();
    }

    /// <summary>Whether a scene unit is one of the national sites.</summary>
    internal static bool IsSite(ObjectBase o) => o != null && units.Contains(o);

    /// <summary>A weapon of a task force's has hit a scene unit: if it is a site, notes which side fired.</summary>
    internal static void NoteHit(ObjectBase o, Taskforce by)
    {
        if (o == null || by == null || !units.Contains(o)) return;
        int side = by == Globals._playerTaskforce ? 1 : by == Globals._enemyTaskforce ? 2 : 0;
        if (side == 0) return;
        foreach (var h in held.Values.Where(h => h.Unit == o)) h.HitBy.Add(side);
    }

    /// <summary>The sites a side may attack now, by its rung, with the unit that stands for each in the scene.</summary>
    internal static IEnumerable<(ObjectBase unit, Site site)> OpenTo(Campaign c, Side side) =>
        held.Values.Where(h => h.Unit != null && !h.Unit.IsDestroyed && c.SiteById(h.Placed.SiteId) is Site s && c.MayAttackSite(side, s))
            .Select(h => ((ObjectBase)h.Unit, c.SiteById(h.Placed.SiteId))).ToList();

    /// <summary>The side a site stands on in the mission: 0 for neutral while its enemy's rung keeps it closed, then 1 for
    /// the human's, 2 for the computer's.</summary>
    internal static int SideOf(Campaign c, Site s)
    {
        var enemy = s.Owner == c.Human ? c.Computer : c.Human;
        if (!c.MayAttackSite(enemy, s)) return 0;
        return s.Owner == c.Human ? 1 : 2;
    }

    static Taskforce TaskforceOf(int side) => side switch
    {
        1 => Globals._playerTaskforce,
        2 => Globals._enemyTaskforce,
        _ => Globals._neutralTaskforce,
    };

    // ---------- Where each stands ----------

    /// <summary>
    /// Where each of the campaign's sites stands in the mission. A site at the point of one placed before it moves
    /// SpreadKm away, again until clear: a waterline or offshore site along the coast, any other inland, away from the
    /// nearest sea the rules' map shows.
    /// </summary>
    internal static List<PlacedSite> Place(Campaign c, BattlePlan plan)
    {
        var list = new List<PlacedSite>();
        var taken = new List<(double x, double y)>();
        var nav = c.Theatre.Nav();
        foreach (var s in c.Sites.OrderBy(s => s.Id))
        {
            if (string.IsNullOrEmpty(s.Row.Model)) continue;
            double x = s.X, y = s.Y;
            bool shore = s.Row.Waterline || s.Row.Offshore;
            if (taken.Any(t => Km(t, (x, y)) < SameSpotKm))
            {
                double sea = SeaBearing(nav, x, y);
                double b = shore ? sea + Math.PI / 2 : sea + Math.PI;
                for (int k = 1; k <= 10 && taken.Any(t => Km(t, (x, y)) < SameSpotKm); k++)
                    (x, y) = (s.X + k * SpreadKm * Math.Sin(b), s.Y + k * SpreadKm * Math.Cos(b));
            }
            taken.Add((x, y));
            var (lat, lon) = plan.LatLonOf(x, y);
            list.Add(new PlacedSite { SiteId = s.Id, Type = s.Row.Model, Lat = lat, Lon = lon, Waterline = s.Row.Waterline, Offshore = s.Row.Offshore });
        }
        return list;
    }

    /// <summary>The bearing from a point to the nearest sea on the rules' map, in radians from north: the first sea square
    /// met on rings 2 km apart, out to 20 km. North if there is none.</summary>
    static double SeaBearing(Navigation nav, double x, double y)
    {
        if (nav == null) return 0;
        for (double r = 2; r <= 20; r += 2)
            for (int k = 0; k < 16; k++)
            {
                double b = 2 * Math.PI * k / 16;
                if (nav.IsSea(x + r * Math.Sin(b), y + r * Math.Cos(b))) return b;
            }
        return 0;
    }

    static double Km((double x, double y) a, (double x, double y) b) => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));

    // ---------- Each second ----------

    /// <summary>Finds the sites in the scene, makes any not found, and keeps each on its ground, on its side by the rungs,
    /// revealed to its enemy, and its damage noted. Runs every second of the campaign mission.</summary>
    internal static void Tick(Campaign c, BattlePlan plan, float sinceSeen)
    {
        if (plan.Sites.Count == 0 || !Singleton<ObjectsManager>.InstanceExists(false)) return;
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        bool loaded = Singleton<SceneCreator>.InstanceExists(false) && Singleton<SceneCreator>.Instance.IsLoadingDone;
        if (plan.Sites.Any(p => !held.ContainsKey(p.SiteId) && !made.Contains(p.SiteId))) Match(c, plan, objects, loaded && sinceSeen > WaitSeconds);
        if (!loaded) return;
        foreach (var h in held.Values)
        {
            var s = c.SiteById(h.Placed.SiteId);
            if (s == null || h.Unit == null) continue;
            try
            {
                Look(h);
                if (h.Wrecked) { Unreveal(h); continue; }
                if (!h.Settled) h.Settled = Settle(h, sinceSeen > WaitSeconds);
                if (!h.Based) Show(c, h);
                SetSide(c, h, s);
                Reveal(c, h, s);
            }
            catch (Exception e)
            {
                Entry.Log.LogWarning($"Site {s.Name}: {e.Message}");
            }
        }
    }

    /// <summary>Pairs each placed site with the nearest unclaimed unit of its model, on any side, as a save may have moved it
    /// to another. Once the scene has been up a while, a site still not found is made anew.</summary>
    static void Match(Campaign c, BattlePlan plan, List<ObjectBase> objects, bool make)
    {
        var claimed = new HashSet<ObjectBase>(units);
        foreach (var (_, _, unit) in BattleWatcher.LiveUnits()) claimed.Add(unit);
        foreach (var p in plan.Sites.Where(p => !held.ContainsKey(p.SiteId)))
        {
            var at = new GeoPosition(p.Lat, p.Lon);
            var unit = objects.OfType<LandUnit>().Where(o => o != null && !claimed.Contains(o) && o._obp?._objectIniName == p.Type)
                .Select(o => (o, km: at.HeadingRangeMeters(o._geoPosition).range / 1000.0)).Where(x => x.km <= MatchKm)
                .OrderBy(x => x.km).Select(x => x.o).FirstOrDefault();
            if (unit == null && make && made.Add(p.SiteId) && c.SiteById(p.SiteId) is Site s) unit = Make(c, p, s);
            if (unit == null) continue;
            claimed.Add(unit);
            units.Add(unit);
            held[p.SiteId] = new Held { Placed = p, Unit = unit };
        }
    }

    /// <summary>A site's model made in the running mission with the game's own call for land units, on the side its rung
    /// gives it, standing on the ground as BattleWatcher's shore sites do.</summary>
    static LandUnit Make(Campaign c, PlacedSite p, Site s)
    {
        try
        {
            var at = new GeoPosition(p.Lat, p.Lon);
            float ground = TerrainUtils.GetHeightAt(at);
            at._height = ground > 0f ? ground : 0f;
            var objects = Singleton<ObjectsManager>.Instance;
            var centre = Singleton<SceneCreator>.Instance.GeoCenterPosition;
            var made = objects.createLandUnit("Variant1", "default", p.Type, objects._listOfAllObjects.Count + 1, centre, at, 0, Vector3.zero, TaskforceOf(SideOf(c, s)));
            if (made == null) return null;
            made._altitudeCorrection = ObjectBase.AltitudeCorrection.Low;
            if (made._obp != null)
            {
                made._obp._objectName = made._obp._shortName = s.Name;
                made._obp._nameOverride = made._obp._shortNameOverride = true;
                made.setName(s.Name);
            }
            Entry.Log.LogInfo($"Site {s.Name} made in the scene as {p.Type}.");
            return made;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Could not bring site {s.Name} into the tactical view: {e.Message}");
            return null;
        }
    }

    /// <summary>Notes a site's damage share and whether the game has destroyed it.</summary>
    static void Look(Held h)
    {
        if (h.Unit == null) return;
        h.Damage = Damage(h.Unit);
        h.Wrecked = h.Unit.IsDestroyed || h.Damage > WreckedAbove;
    }

    /// <summary>
    /// A land unit's damage share, as the game's LandUnit counts it: the integrity lost by its destroyed systems over its
    /// damage points. It is the same as LandUnit._landUnitOverallDamage over _totalDamagePoints, worked out here because
    /// the game updates that field only on its next frame.
    /// </summary>
    static double Damage(LandUnit u)
    {
        if (u._totalDamagePoints <= 0 || u._obp?._systems == null) return 0;
        double lost = u._obp._systems.Where(s => s != null && s.IsDestroyed).Sum(s => (double)(s._maxIntegrity - s.CurrentIntegrity));
        return Math.Clamp(lost / u._totalDamagePoints, 0, 1);
    }

    /// <summary>
    /// Moves a site to the right ground once the game's terrain is loaded at it, as Refloat does for ships. A site on land
    /// needs ground above the sea. A waterline site also needs it no higher than ShoreTop, so shore-only weapons can hit it.
    /// It moves to the nearest such point within SettleNm. An oil rig stands in the sea, as the game floats it. Any other
    /// model offshore, such as a terminal, would stand on the sea bed, so it goes to the nearest shore, as a waterline site,
    /// or with none near, stands on the water. True once done, or once the terrain has been waited for long enough.
    /// </summary>
    static bool Settle(Held h, bool waited)
    {
        if (h.Unit.LandUnitParams?._landUnitSubType == LandUnitParameters.LandUnitSubType.OilRig) return true;
        var at = h.Unit._geoPosition;
        bool shore = h.Placed.Waterline || h.Placed.Offshore;
        bool Fits(float g) => g > 0f && (!shore || g <= ShoreTop);
        float here = TerrainUtils.GetHeightAt(at);
        if (here <= -9999f) return waited;
        if (Fits(here)) return true;
        for (float nm = SettleStepNm; nm <= SettleNm; nm += SettleStepNm)
        {
            int steps = Math.Max(8, (int)Math.Ceiling(2 * Math.PI * nm / SettleStepNm));
            for (int k = 0; k < steps; k++)
            {
                var p = at.GeoOffsetByDistanceOnHeading(nm, 360f * k / steps);
                float g = TerrainUtils.GetHeightAt(p);
                if (g <= -9999f || !Fits(g)) continue;
                p._height = g;
                var to = Utils.longLatToLocalV3(p, Globals._currentCenterTile);
                to.y = g;
                h.Unit.transform.position = to;
                Physics.SyncTransforms();
                h.Unit._geoPosition = p;
                // The game stands it on the ground at its new point on its next frame.
                h.Unit._correctAltitudeOnSpawn = true;
                (h.Placed.Lat, h.Placed.Lon) = (p._latitude, p._longitude);
                Entry.Log.LogInfo(FormattableString.Invariant($"Site {h.Unit.name} moved {nm:0.##} nm to ground {g:0.##} high: {here:0.##} high at its point is not {(shore ? "shore" : "land")}."));
                return true;
            }
        }
        if (h.Placed.Offshore && here <= 0f)
        {
            // Far out at sea, as Mina al-Bakr is: it stands on the water, where the game would not lower it again.
            var to = h.Unit.transform.position;
            to.y = 0f;
            h.Unit.transform.position = to;
            Physics.SyncTransforms();
            h.Unit._altitudeCorrection = ObjectBase.AltitudeCorrection.None;
            Entry.Log.LogInfo($"Site {h.Unit.name} stands on the sea, with no shore within {SettleNm} nm.");
            return true;
        }
        Entry.Log.LogWarning(FormattableString.Invariant($"Site {h.Unit.name} stands {here:0.##} high, with no {(shore ? "shore" : "land")} within {SettleNm} nm."));
        return true;
    }

    /// <summary>Breaks the model's systems for the parts the rules count as lost, then takes the model's broken systems as
    /// agreed.</summary>
    static void Show(Campaign c, Held h)
    {
        var s = c.SiteById(h.Placed.SiteId);
        if (s == null || h.Unit == null || h.Wrecked) return;
        Break(h.Unit, s);
        Look(h);
        h.BaseBroken = Broken(h.Unit);
        h.Based = true;
    }

    /// <summary>The model's destroyed systems, by section name.</summary>
    static HashSet<string> Broken(LandUnit u) =>
        new HashSet<string>(u._obp?._systems?.Where(x => x != null && x.IsDestroyed && !string.IsNullOrEmpty(x._sectionName)).Select(x => x._sectionName)
                            ?? Enumerable.Empty<string>());

    /// <summary>Destroys the system of each part the rules count as lost that still stands in the game. While the rules
    /// count the site standing, no system is broken that would take the model past MostShownDamage, which the game would
    /// destroy. The game sets each broken system burning.</summary>
    static void Break(LandUnit u, Site s)
    {
        double total = u._totalDamagePoints, d = Damage(u);
        if (total <= 0 || u._obp?._systems == null) return;
        var lost = new HashSet<string>(Enumerable.Range(0, s.PartLost.Length).Where(i => s.PartLost[i]).Select(i => s.Model.Parts[i].Name));
        foreach (var sys in u._obp._systems.Where(x => x != null && !x.IsDestroyed && x._maxIntegrity > 0 && lost.Contains(x._sectionName)).ToList())
        {
            // A destroyed system counts its whole integrity.
            double share = sys._maxIntegrity / total;
            if (!s.Destroyed && d + share > MostShownDamage) continue;
            sys.Destroy();
            d += share;
        }
    }

    /// <summary>Moves a site to the side its enemy's rung gives it, with the game's own call, and reveals it again so each
    /// side's track takes its new side.</summary>
    static void SetSide(Campaign c, Held h, Site s)
    {
        var to = TaskforceOf(SideOf(c, s));
        if (to == null || h.Unit._taskforce == to) return;
        Unreveal(h);
        h.Unit.TransferToTaskforce(to, clearWaypoints: false, detachFromFormation: true, transferAircraft: false);
        Entry.Log.LogInfo($"Site {s.Name} moves to {to.Side}: {(SideOf(c, s) == 0 ? "closed" : "open")} by the rungs.");
    }

    /// <summary>
    /// Reveals a site to both sides' task forces for the rest of the mission, as the stock missions' trigger action does:
    /// one track at once, identified, and a place in the task force's list of units it keeps revealing, with no end time.
    /// Both sides know where every site is. A site is not revealed to the side it stands on, which sees it as its own.
    /// </summary>
    static void Reveal(Campaign c, Held h, Site s)
    {
        foreach (var to in new[] { Globals._playerTaskforce, Globals._enemyTaskforce })
        {
            if (to?._sensorSystemsLink == null || h.Unit._taskforce == to || h.RevealedTo.Contains(to)) continue;
            var host = to._taskforceUnits?.FirstOrDefault(u => u != null && !u.IsDestroyed);
            if (host == null) continue;
            Utils.RevealContactToObject(host, h.Unit, "Comms", 3);
            var keep = to._sensorSystemsLink._unitsToRevealOverride;
            if (!keep.ContainsKey(h.Unit)) keep.Add(h.Unit, -1.0);
            h.RevealedTo.Add(to);
        }
    }

    /// <summary>Takes a site out of the lists of units the task forces keep revealing, once it is destroyed or leaves the
    /// scene.</summary>
    static void Unreveal(Held h)
    {
        foreach (var tf in h.RevealedTo)
        {
            try { tf._sensorSystemsLink?._unitsToRevealOverride.Remove(h.Unit); }
            catch (Exception e) { Entry.Log.LogWarning($"Site not taken off the reveal list: {e.Message}"); }
        }
        h.RevealedTo.Clear();
    }

    // ---------- With the rules ----------

    /// <summary>
    /// Sends the rules the parts of each site the game has destroyed since the last report, by name, with the side whose
    /// weapons hit it meanwhile: "human", "computer", or "unknown" if the game named none. If both did, the side that does
    /// not own the site counts.
    /// A site the game has destroyed whole is sent with health 0. Runs at each step of the campaign's clock, before a
    /// jump, and as the mission ends.
    /// </summary>
    internal static void Report(Campaign c)
    {
        if (c == null) return;
        foreach (var h in held.Values.Where(h => h.Based))
        {
            if (h.Unit != null) Look(h);
            var now = h.Unit != null ? Broken(h.Unit) : new HashSet<string>();
            var fresh = now.Where(n => !h.BaseBroken.Contains(n)).OrderBy(n => n).ToList();
            bool wreck = h.Wrecked && c.SiteById(h.Placed.SiteId) is Site s && !s.Destroyed;
            if (fresh.Count == 0 && !wreck) continue;
            // When both sides hit it, the side that does not own it is the one that attacked it.
            bool both = h.HitBy.Contains(1) && h.HitBy.Contains(2);
            string by = both ? (c.SiteById(h.Placed.SiteId)?.Owner == c.Human ? "computer" : "human")
                : h.HitBy.Contains(1) ? "human" : h.HitBy.Contains(2) ? "computer" : "unknown";
            double health = h.Wrecked ? 0 : 1 - h.Damage;
            string parts = fresh.Count > 0 ? " " + string.Join(",", fresh) : "";
            // A wreck is sent by its health, so the rules lose parts until it is destroyed.
            Session.RunStep(FormattableString.Invariant($"sitehealth {h.Placed.SiteId} {health:0.###} {by}{(wreck ? "" : parts)}"));
            h.BaseBroken = now;
            h.HitBy.Clear();
        }
    }

    /// <summary>
    /// After the rules have run, as at a step or after a jump, each site's model follows the rules:
    /// <list type="bullet">
    /// <item>A site the rules damaged further, as in a jump, has more systems broken to show it.</item>
    /// <item>A site the game destroyed that the rules have rebuilt whole is made again.</item>
    /// <item>Repairs the rules made are taken as agreed. The model keeps its broken systems, as the game cannot mend them.</item>
    /// </list>
    /// </summary>
    internal static void Sync(Campaign c, BattlePlan plan)
    {
        // The last step as a mission ends runs with the scene gone.
        if (c == null || plan == null || !Singleton<MissionManager>.InstanceExists(false)) return;
        foreach (var h in held.Values)
        {
            var s = c.SiteById(h.Placed.SiteId);
            if (s == null) continue;
            try
            {
                if (h.Unit == null || h.Wrecked || h.Unit.IsDestroyed)
                {
                    if (s.Destroyed) continue;
                    Remake(c, h, s);
                    continue;
                }
                if (h.Based) Show(c, h);
            }
            catch (Exception e)
            {
                Entry.Log.LogWarning($"Site {s.Name}: {e.Message}");
            }
        }
    }

    /// <summary>Takes a destroyed site's wreck out of the scene and makes its model again where it stood.</summary>
    static void Remake(Campaign c, Held h, Site s)
    {
        Unreveal(h);
        if (h.Unit != null)
        {
            units.Remove(h.Unit);
            try { h.Unit.despawnObject(); }
            catch (Exception e) { Entry.Log.LogWarning($"Could not take the wreck of {s.Name} out of the scene: {e.Message}"); }
        }
        var made = Make(c, h.Placed, s);
        h.Unit = made;
        h.Based = h.Wrecked = false;
        h.Damage = 0;
        h.BaseBroken.Clear();
        if (made != null) units.Add(made);
    }
}

/// <summary>Notes which side's weapon hit a national site in the tactical view, so a hit on a closed site climbs the
/// ladder only for the side that fired. The game's blast names the task force that fired it.</summary>
[HarmonyPatch(typeof(Blastzone), "OnHitUnit")]
static class SiteHits
{
    static void Prefix(ObjectBase hitObject, Taskforce ____taskforce)
    {
        try { NationalSites.NoteHit(hitObject, ____taskforce); }
        catch (Exception e) { Entry.Log.LogWarning($"Site hit not noted: {e.Message}"); }
    }
}
