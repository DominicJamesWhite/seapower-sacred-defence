using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>One campaign unit placed in a battle mission.</summary>
sealed class Placed
{
    public int UnitId;
    public string Type;
    /// <summary>1 for the player's taskforce, 2 for the enemy's.</summary>
    public int Side;
    /// <summary>For aircraft: in the air when the mission starts, and the share of a full load of fuel it has left.</summary>
    public bool Airborne;
    public double Fuel = 1;
    /// <summary>For ships and submarines that lead their group or sail alone: the campaign route as waypoints, and the
    /// speed to sail it at, in knots. Empty for a unit at its station already.</summary>
    public readonly List<(double lat, double lon)> Path = new List<(double, double)>();
    public double Knots;
    /// <summary>Whether it leads its group, or sails alone, so it takes orders. Its group keeps station on it.</summary>
    public bool Leads;
    /// <summary>Where its campaign orders send it, as latitude and longitude: the route's end, or where it starts.</summary>
    public double GoalLat, GoalLon;
}

/// <summary>A battle sent to Sea Power: its number, the area at its middle, the point the map is centred on, and who was
/// placed in it.</summary>
sealed class BattlePlan
{
    public int Battle, Zone;
    /// <summary>The campaign mission, which holds the whole campaign, rather than one battle or visit.</summary>
    public bool Campaign;
    /// <summary>The map's middle: in km on the theatre's map, and as latitude and longitude.</summary>
    public double X, Y, Lat, Lon;
    /// <summary>Half the map's edge, in nautical miles.</summary>
    public double HalfEdgeNm = BattleMission.MaxHalfEdgeNm;
    /// <summary>Ships, submarines and shore sites, each matched to the unit the game makes for it.</summary>
    public readonly List<Placed> Units = new List<Placed>();
    /// <summary>Aircraft, counted by type at the end rather than matched one by one.</summary>
    public readonly List<Placed> Aircraft = new List<Placed>();
    /// <summary>Both sides' national sites: see NationalSites.</summary>
    public readonly List<PlacedSite> Sites = new List<PlacedSite>();

    /// <summary>The theatre, whose own conversion is used when it is a real place, so a point is the same in both views.</summary>
    public Theatre Theatre;

    const double KmPerDegreeLat = 110.57, KmPerDegreeLon = 111.32;

    /// <summary>A point in km on the theatre's map as latitude and longitude.</summary>
    public (double lat, double lon) LatLonOf(double x, double y) => Theatre?.Place != null ? Theatre.LatLonOf(x, y) :
        (Lat + (y - Y) / KmPerDegreeLat, Lon + (x - X) / (KmPerDegreeLon * Math.Cos(Lat * Math.PI / 180)));

    /// <summary>A latitude and longitude as km on the theatre's map.</summary>
    public (double x, double y) KmOf(double lat, double lon) => Theatre?.Place != null ? Theatre.KmOf(lat, lon) :
        (X + (lon - Lon) * KmPerDegreeLon * Math.Cos(Lat * Math.PI / 180), Y + (lat - Lat) * KmPerDegreeLat);
}

/// <summary>
/// Writes a mission for a waiting battle and loads it the way the Scenarios menu's Play button does: Globals.OpenMission,
/// then MissionManager.DoLoad. That works only from the main menu.
/// <list type="bullet">
/// <item>The map reaches every area of the theatre with 200 nm to spare, up to the largest the game allows.</item>
/// <item>Both sides bring everything they have in the theatre: ships, submarines and shore sites where the campaign has
/// them, flights in the air where they are, and aircraft ready to fly at their airfields and on their carriers.</item>
/// <item>The time of day is the campaign's.</item>
/// </list>
/// </summary>
static class BattleMission
{
    /// <summary>The mission the whole campaign is played in.</summary>
    internal const string CampaignFile = "Sacred Defence campaign.ini";
    static string CampaignPath => Path.Combine(Application.persistentDataPath, "SacredDefence", CampaignFile);

    /// <summary>Half the map's edge. The game refuses an edge longer than 5,000 nm, measured along the map's border, and the
    /// border bulges a little on its projection, so the map is drawn a little smaller.</summary>
    internal const double MaxHalfEdgeNm = 2450;
    /// <summary>Sea beyond the theatre's farthest area on each side of the campaign mission's map, for patrols and
    /// aircraft. A design choice: a smaller map loads faster.</summary>
    const double MarginNm = 200;
    /// <summary>Ships at the same spot in the campaign stand this far apart, in a line across the enemy's bearing.</summary>
    const double KmPerNm = 1.852;
    /// <summary>The airfield the game places for a side's home airfield and a friendly foreign base.</summary>
    const string Airfield = "airfield_small_1";

    /// <summary>
    /// Opens the campaign as one tactical mission: both sides' whole forces where the campaign has them, on a map centred
    /// on the theatre. In peace the two sides are neutral to each other. Time runs at the game's own speeds; the time
    /// panel's jump buttons move it on further: see JumpButtons.
    /// </summary>
    internal static void LaunchCampaign(Campaign c)
    {
        if (!MenuButton.AtMainMenu) throw new InvalidOperationException("The campaign can only start from the main menu.");
        var plan = CampaignPlan(c, out string ini);
        string path = CampaignPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, ini);
        IniHandler.invalidateCache(path);
        // The campaign's clock runs as the mission's time passes. See BattleWatcher.
        Session.RunQuietly("tactical begin 0");
        BattleWatcher.Plan = plan;
        Globals.OpenMission(path);
        try { MissionManager.DoLoad(); }
        catch
        {
            BattleWatcher.Plan = null;
            Session.RunQuietly("tactical cancel");
            throw;
        }
        Entry.Log.LogInfo($"Campaign mission: {plan.Units.Count} units and {plan.Aircraft.Count} aircraft: {path}");
    }

    /// <summary>The campaign mission for the campaign as it stands: who goes where, and the mission file's text.</summary>
    internal static BattlePlan CampaignPlan(Campaign c, out string ini)
    {
        var areas = c.Theatre.Areas.Where((a, i) => c.Theatre.IsSea(i)).ToList();
        double x = areas.Average(a => a.X), y = areas.Average(a => a.Y);
        var middle = new Engagement { Id = 0, X = x, Y = y, Zone = c.Theatre.AreaAt(x, y), Minute = c.WarMinute, Units = new List<Unit>() };
        var plan = new BattlePlan { Battle = 0, Zone = middle.Zone, X = x, Y = y, Theatre = c.Theatre, Campaign = true };
        // The map reaches every area of the theatre, foreign bases included, with a margin round them.
        double farthestKm = c.Theatre.Areas.Max(a => Math.Max(Math.Abs(a.X - x), Math.Abs(a.Y - y)));
        plan.HalfEdgeNm = Math.Min(MaxHalfEdgeNm, farthestKm / KmPerNm + MarginNm);
        (plan.Lat, plan.Lon) = c.Theatre.Place != null ? c.Theatre.LatLonOf(x, y) : (-50.5, -56.5);
        ini = Mission(c, middle, plan, campaign: true);
        return plan;
    }

    /// <summary>A side's ships and submarines in the theatre.</summary>
    static List<Unit> Vessels(Campaign c, Side side) =>
        c.Fighters(side).Where(u => u.Item.IsSurface || u.Item.IsSubmarine).OrderBy(u => u.Id).ToList();

    static GeoPosition Geo(BattlePlan plan, double x, double y)
    {
        var (lat, lon) = plan.LatLonOf(x, y);
        return new GeoPosition(lat, lon);
    }

    static string Mission(Campaign c, Engagement battle, BattlePlan plan, bool campaign = false)
    {
        var centre = new GeoPosition(plan.Lat, plan.Lon);
        string place = c.Theatre.Zones[battle.Zone];
        // Task force 1 is the human's side, defender or attacker. Each side waits for weapons free in the other's waters.
        bool limited = !c.MayAttack(c.Human, battle.Zone);
        var ours = Vessels(c, c.Human);
        var theirs = Vessels(c, c.Computer);

        var sections = new StringBuilder();
        var counts = new Dictionary<string, int>();
        militaryFields.Clear();
        unitNames.Clear();
        var formations = new Dictionary<int, List<string>>();
        // The two sides' ships take sea squares from one list, so ports on one body of water do not share squares.
        var taken = new HashSet<(double x, double y)>();
        Forces(c, c.Human, 1, theirs, plan, sections, counts, formations, taken);
        Forces(c, c.Computer, 2, ours, plan, sections, counts, formations, taken);
        if (campaign) CivilAirfields(c, plan, sections, counts);
        if (campaign) PlaceSites(c, plan, sections, counts);

        var ini = new StringBuilder();
        ini.AppendLine(campaign ? "; Written by Sacred Defence for the campaign." : "; Written by Sacred Defence for one battle; rewritten for every battle.");
        ini.AppendLine();
        ini.AppendLine("[Language_en]");
        string what = battle.Id == 0 ? "Tactical view" : "Battle";
        if (campaign)
        {
            ini.AppendLine($"Name=Sacred Defence - {c.Theatre.Name}");
            ini.AppendLine($"Description=The campaign, with both sides' whole forces in the theatre.");
            ini.AppendLine($"Taskforce1StartMessage=<size=40>Sacred Defence</size>|{c.Theatre.Name}, {c.When.ToLowerInvariant()}.|Good luck");
            TradeSides.WriteNames(ini);
        }
        else
        {
            ini.AppendLine($"Name=Sacred Defence - {what.ToLowerInvariant()} near {place}, {c.When}");
            ini.AppendLine($"Description={what} near {place}, with both sides' whole forces in the theatre.");
            ini.AppendLine("Taskforce1StartMessage=<size=40>Sacred Defence</size>|" +
                           $"{what} near {place}, {c.When.ToLowerInvariant()}. Your whole force in the theatre is here." +
                           (limited ? "\\nReturn fire only: weapons free is not ordered." : "") +
                           "\\nEnd the mission from the pause menu to go back to the campaign view.|Good luck");
        }
        // The game reads a unit's own name from the language section.
        foreach (var (section, name) in unitNames) ini.AppendLine($"{section}NameOverride={name}");
        ini.AppendLine();
        ini.AppendLine("[General]");
        ini.AppendLine("Type=Scenario");
        ini.AppendLine();
        ini.AppendLine("[Environment]");
        // The campaign's clock is local time. Zulu time is four minutes earlier for every degree east.
        int zulu = (int)Math.Round(c.MinuteOfDay - centre._longitude * 4);
        zulu = (zulu % 1440 + 1440) % 1440;
        // Every campaign starts on 1 January 1985, a design choice; the calendar then runs on by the campaign's days.
        var date = new DateTime(1985, 1, 1).AddDays(c.Today);
        ini.AppendLine($"Date={date.Year},{date.Month},{date.Day}");
        ini.AppendLine($"Time={zulu / 60},{zulu % 60}");
        ini.AppendLine("ConvertTimeToLocal=False");
        ini.AppendLine($"SeaState={Math.Max(1, c.Weather.SeaState)}");
        ini.AppendLine($"Clouds={c.Weather.Sky}");
        if (c.Weather.Obscuration == WeatherObscuration.Rain) ini.AppendLine("Weather=Rain");
        else if (c.Weather.Obscuration == WeatherObscuration.LowVis) ini.AppendLine("Weather=Fog");
        ini.AppendLine($"WindDirection={c.Weather.Wind}");
        ini.AppendLine(Invariant($"MapCenterLatitude={centre._latitude:F4}"));
        ini.AppendLine(Invariant($"MapCenterLongitude={centre._longitude:F4}"));
        WritePlayArea(ini, centre, plan.HalfEdgeNm);
        ini.AppendLine("LoadBackgroundData=False");
        ini.AppendLine();

        ini.AppendLine("[Mission]");
        ini.AppendLine("Difficulty=2");
        ini.AppendLine("PlayerTaskforce=Taskforce1");
        ini.AppendLine("EnemyTaskforce=Taskforce2");
        ini.AppendLine("NeutralTaskforce=Neutral");
        foreach (var kv in counts) ini.AppendLine($"NumberOf{kv.Key}s={kv.Value}");
        foreach (var kv in formations)
        {
            ini.AppendLine($"Taskforce{kv.Key}_NumberOfFormations={kv.Value.Count}");
            for (int i = 0; i < kv.Value.Count; i++) ini.AppendLine($"Taskforce{kv.Key}_Formation{i + 1}={kv.Value[i]}");
        }
        ini.AppendLine();
        ini.AppendLine("[Sides]");
        ini.AppendLine("Side1=Taskforce1");
        ini.AppendLine("Side2=Taskforce2");
        ini.AppendLine("Side3=Neutral|Civilian");
        if (campaign) TradeSides.WriteSides(ini);
        ini.AppendLine();
        ini.AppendLine("[Relations]");
        ini.AppendLine(campaign && !c.AtWar ? "Taskforce1,Taskforce2=Neutral" : "Taskforce1,Taskforce2=Hostile");
        ini.AppendLine("Taskforce1,Neutral=Neutral");
        ini.AppendLine("Taskforce2,Neutral=Neutral");
        if (campaign) TradeSides.WriteRelations(c, ini);
        ini.Append(sections);
        return ini.ToString();
    }

    /// <summary>
    /// One side's whole force in the theatre.
    /// <list type="bullet">
    /// <item>Ships and submarines where the campaign has them, facing the enemy's ships. Units that share a spot, as a group
    /// does, stand in a line across that bearing, two miles apart.</item>
    /// <item>Shore sites where they stand.</item>
    /// <item>An airfield at the home airfield, and for the player at a friendly foreign base, holding the land-based aircraft
    /// ready there. A bought airbase holds those in its area. Carriers hold their own aircraft.</item>
    /// <item>Flights in the air where they are, flying on to where they were going.</item>
    /// </list>
    /// </summary>
    static void Forces(Campaign c, Side side, int tf, List<Unit> enemyVessels, BattlePlan plan, StringBuilder ini,
        Dictionary<string, int> counts, Dictionary<int, List<string>> formations, HashSet<(double x, double y)> taken)
    {
        double ex = enemyVessels.Count > 0 ? enemyVessels.Average(u => u.X) : plan.X, ey = enemyVessels.Count > 0 ? enemyVessels.Average(u => u.Y) : plan.Y;
        var grounded = c.Grounded(side).ToList();
        // Each base's section name, by its area, and each carrier's, by its id. Aircraft whose base has no section fly from home.
        var bases = new Dictionary<int, string>();
        var sites = new Dictionary<int, string>();
        var carriers = new Dictionary<int, string>();

        // Ships at one spot, such as a port, each take a clear sea square near it: Theatre.Berths. A campaign group's ships
        // take squares next to each other and form up as a formation from there. Other ships wait or sail alone.
        foreach (var spot in Vessels(c, side).GroupBy(u => (Math.Round(u.X * 2) / 2, Math.Round(u.Y * 2) / 2)))
        {
            var (x, y) = spot.Key;
            var list = spot.OrderBy(u => u.Group > 0 ? u.Group : int.MaxValue).ThenBy(u => u.Id).ToList();
            // A ship alone in a harbour slot stays exactly there.
            var berths = list.Count == 1 && c.InHarbourSlot(list[0])
                ? new List<(double x, double y)> { (list[0].X, list[0].Y) } : c.Theatre.Berths(x, y, list.Count, taken);
            var groups = new Dictionary<int, List<string>>();
            for (int i = 0; i < list.Count; i++)
            {
                var u = list[i];
                bool grouped = u.Group > 0 && u.Item.IsSurface && !(c.Scenario.TaskGroups && c.FriendlyPort(side, u.Zone));
                bool leads = !grouped || !groups.ContainsKey(u.Group);
                var route = leads ? c.PathOf(u) : new List<(double x, double y)>();
                var (bx, by) = berths[i];
                var at = Geo(plan, bx, by);
                float heading = (float)((Math.Atan2(ex - bx, ey - by) * 180 / Math.PI + 360) % 360);
                if (route.Count > 0) heading = (float)((Math.Atan2(route[0].x - bx, route[0].y - by) * 180 / Math.PI + 360) % 360);
                var s = Open(ini, counts, tf, u.Item.IsSubmarine ? "Submarine" : "Vessel", u.Item.Key, u.Readiness);
                string subDepth = u.Item.IsSubmarine ? (c.Theatre.Areas[u.Zone].DepthM >= 150 ? "deep" : "shallow") : "0";
                ini.AppendLine(Invariant($"GeoPosition={at._latitude:F6},{at._longitude:F6},{subDepth}"));
                ini.AppendLine(Invariant($"Heading={heading:F0}"));
                // Ships on their way are given their route and speed once the mission has loaded. Those at their station wait.
                ini.AppendLine(route.Count > 0 ? "Telegraph=2" : "Telegraph=0");
                // Ships start silent, radars and active sonar off, so a side gives itself away only when it chooses to.
                ini.AppendLine("RadarsActive=False");
                ini.AppendLine("ActiveSonarsEnabled=False");
                if (u.Item.IsCarrier)
                {
                    carriers[u.Id] = s;
                    AirGroup(ini, tf, grounded.Where(a => a.CarrierId == u.Id).ToList(), plan);
                }
                var placed = new Placed { UnitId = u.Id, Type = u.Item.Key, Side = tf, Leads = leads, Knots = Campaign.CruiseKnots(u) };
                foreach (var (px, py) in route) placed.Path.Add(plan.LatLonOf(px, py));
                (placed.GoalLat, placed.GoalLon) = placed.Path.Count > 0 ? placed.Path[placed.Path.Count - 1] : (at._latitude, at._longitude);
                plan.Units.Add(placed);
                if (grouped)
                {
                    if (!groups.TryGetValue(u.Group, out var names)) groups[u.Group] = names = new List<string>();
                    names.Add(s);
                }
            }
            // The game's own commonest formation line, with no OverrideSpawnPositions: ships start on their own squares and
            // then take station.
            foreach (var g in groups.Where(g => g.Value.Count > 1))
                Formation(formations, tf, $"{string.Join(",", g.Value)}|Local|{side.GroupNames.GetValueOrDefault(g.Key) ?? c.Theatre.Zones[c.Theatre.AreaAt(x, y)]}|Loose|1.5");
        }

        // Land-based aircraft wait at the base in their area, or at the home airfield if their area has none.
        int homeZone = c.HomePort(side);
        int foreign = c.Theatre.ForeignBase;
        bool foreignOpen = side == c.Player && c.BaseRights && foreign >= 0;
        var baseZones = new HashSet<int>(c.Fighters(side).Where(u => u.Item.IsAirbase).Select(u => u.Zone)) { homeZone };
        if (foreignOpen) baseZones.Add(foreign);
        var landBased = grounded.Where(a => a.CarrierId == 0 || !carriers.ContainsKey(a.CarrierId)).ToList();
        List<Unit> At(int zone) => landBased.Where(a => (baseZones.Contains(a.Zone) ? a.Zone : homeZone) == zone).ToList();
        // A side with air bases of its own keeps each aircraft at its own base. A base out of action is left out of the
        // scene, and so are the aircraft standing at it.
        bool own = c.FixedSites(side).Any(u => u.Item.Kind == "airfield");
        foreach (var u in c.Fighters(side).Where(u => u.Item.IsShore && (!u.Item.IsFixedSite || u.SiteWorks)).OrderBy(u => u.Id))
        {
            var s = Open(ini, counts, tf, "LandUnit", u.Item.Key, u.Readiness);
            u.SceneHit = 0;
            if (u.SiteName != null) unitNames.Add((s, u.SiteName));
            // A site the player placed stands where they put it; others where the map puts them.
            var at = u.SitePlaced ? Geo(plan, u.X, u.Y) : Geography.ShoreSpot(c, u) ?? Geo(plan, u.X, u.Y);
            ini.AppendLine(Invariant($"GeoPosition={at._latitude:F6},{at._longitude:F6},low"));
            ini.AppendLine("Heading=0");
            ini.AppendLine("RadarsActive=True");
            if (u.Item.IsAirbase) militaryFields.Add(at);
            if (u.Item.IsAirbase && own)
            {
                bases.TryAdd(u.Zone, s);
                sites[u.Id] = s;
                AirGroup(ini, tf, landBased.Where(a => a.AtSite == u.Id && !(foreignOpen && a.Zone == foreign)).ToList(), plan, tf == 1, u.Item.AirCapacity);
            }
            else if (u.Item.IsAirbase && !bases.ContainsKey(u.Zone))
            {
                bases[u.Zone] = s;
                AirGroup(ini, tf, At(u.Zone), plan, tf == 1);
            }
            plan.Units.Add(new Placed { UnitId = u.Id, Type = u.Item.Key, Side = tf });
            Battery(ini, counts, tf, u, at, plan);
        }
        if (own)
        {
            int unbased = landBased.Count(a => !(foreignOpen && a.Zone == foreign)
                                              && !c.Fighters(side).Any(b => b.Id == a.AtSite && b.Item.IsAirbase && (!b.Item.IsFixedSite || b.SiteWorks)));
            if (unbased > 0) Entry.Log.LogWarning($"{unbased} of side {tf}'s aircraft on the ground have no air base in action and are left out of the mission.");
        }

        var fields = new List<(int zone, string name, double lat, double lon)>();
        var site = c.Theatre.Place == null ? null : (side == c.Player ? c.Theatre.Place.DefenderAirfields : c.Theatre.Place.AttackerAirfields).FirstOrDefault();
        if (!own && !bases.ContainsKey(homeZone))
        {
            var (lat, lon) = site != null ? (site.Lat, site.Lon) : plan.LatLonOf(c.Theatre.Areas[homeZone].X, c.Theatre.Areas[homeZone].Y);
            fields.Add((homeZone, site?.Name, lat, lon));
        }
        if (foreignOpen && !bases.ContainsKey(foreign))
        {
            var (lat, lon) = plan.LatLonOf(c.Theatre.Areas[foreign].X, c.Theatre.Areas[foreign].Y);
            fields.Add((foreign, c.Theatre.Areas[foreign].Name, lat, lon));
        }
        foreach (var (zone, name, lat, lon) in fields)
        {
            var s = Open(ini, counts, tf, "LandUnit", Airfield, 0.6);
            if (name != null) unitNames.Add((s, name));
            ini.AppendLine(Invariant($"GeoPosition={lat:F6},{lon:F6},low"));
            militaryFields.Add(new GeoPosition(lat, lon));
            ini.AppendLine("Heading=0");
            bases[zone] = s;
            AirGroup(ini, tf, At(zone), plan, tf == 1);
        }

        foreach (var f in c.Flights.Where(f => f.Side == side))
        {
            var (hx, hy) = c.Heading(f);
            string homeBase = f.CarrierId > 0 && carriers.TryGetValue(f.CarrierId, out var cs) ? cs
                : f.Planes.Count > 0 && sites.TryGetValue(f.Planes[0].AtSite, out var site1) ? site1 : bases.TryGetValue(f.Base, out var bs) ? bs : bases.GetValueOrDefault(homeZone);
            var members = new List<string>();
            float heading = (float)((Math.Atan2(hx - f.X, hy - f.Y) * 180 / Math.PI + 360) % 360);
            foreach (var u in f.Planes.Where(u => !u.Sunk))
            {
                bool helicopter = u.Item.IsRotary;
                int feet = Altitude(u.Item);
                var s = Open(ini, counts, tf, helicopter ? "Helicopter" : "Aircraft", u.Item.Key, u.Readiness);
                ini.AppendLine($"SquadronReference={SquadronKey(u)}");
                ini.AppendLine(Invariant($"RelativePositionInNM={(f.X - plan.X) / KmPerNm:F2},{feet},{(f.Y - plan.Y) / KmPerNm:F2}"));
                ini.AppendLine(Invariant($"Heading={heading:F0}"));
                ini.AppendLine("Telegraph=2");
                ini.AppendLine(Invariant($"Waypoints={(hx - plan.X) / KmPerNm:F2},{feet},{(hy - plan.Y) / KmPerNm:F2}"));
                if (homeBase != null) ini.AppendLine($"HomeBase={homeBase}");
                members.Add(s);
                plan.Aircraft.Add(new Placed { UnitId = u.Id, Type = u.Item.Key, Side = tf, Airborne = true, Fuel = f.FuelLeft });
            }
            if (members.Count > 0) Formation(formations, tf, $"{string.Join(",", members)}|Flight {f.Id}|Vic|0.1|OverrideSpawnPositions");
        }
    }

    /// <summary>The names of the airfields and national sites in the mission being written, by section.</summary>
    static readonly List<(string section, string name)> unitNames = new List<(string, string)>();

    /// <summary>Where each side's airfields stand in the mission being written, so a civil airfield is not put on top of one.</summary>
    static readonly List<GeoPosition> militaryFields = new List<GeoPosition>();

    /// <summary>Airliners each civil airfield holds at the start, of each type. A design choice: arrivals and departures
    /// run at the same rate, so the stock stays about this size.</summary>
    const int AirlinersPerType = 2;

    /// <summary>
    /// A neutral airfield at each civil airport on the map that airliners fly to, named after it, holding airliners. The
    /// game's civilian routes land arriving airliners there and launch departing ones from it, as the game's own Hormuz
    /// mission does for its patrols (SpawnFrom and DespawnAt). See CivilLife.
    /// </summary>
    static void CivilAirfields(Campaign c, BattlePlan plan, StringBuilder ini, Dictionary<string, int> counts)
    {
        var jets = CivilLife.AirlinerTypes();
        if (jets.Count == 0) return;
        foreach (var (l, field) in CivilLife.Airports(c, plan))
        {
            var at = CivilLife.CivilFieldAt(c, plan, field, militaryFields);
            string key = "NeutralLandUnit";
            counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
            ini.AppendLine();
            ini.AppendLine($"[{key}{counts[key]}]");
            ini.AppendLine($"Type={Airfield}");
            ini.AppendLine("VariantReference=Variant1");
            ini.AppendLine("CrewSkill=Trained");
            unitNames.Add(($"{key}{counts[key]}", l.Name));
            ini.AppendLine(Invariant($"GeoPosition={at._latitude:F6},{at._longitude:F6},low"));
            ini.AppendLine("Heading=0");
            ini.AppendLine("CustomAirGroup=True");
            // The game's carrier and airfield AI would send the airliners on its own missions.
            ini.AppendLine("FlightDeckAIDisabled=True");
            ini.AppendLine("FlightDeck_AutocalculateAmmo=True");
            foreach (var t in jets) ini.AppendLine($"{t}=Squadron1,{AirlinersPerType},Trained");
        }
    }

    /// <summary>
    /// Both sides' national sites, each as its game model, named after it. A site its enemy's rung keeps closed stands on
    /// the neutral side, so no one's AI strikes it; an open one on its owner's side. NationalSites follows them once the
    /// mission has loaded: their damage, their side as the rungs change, and what the enemy knows of them.
    /// </summary>
    static void PlaceSites(Campaign c, BattlePlan plan, StringBuilder ini, Dictionary<string, int> counts)
    {
        foreach (var p in NationalSites.Place(c, plan))
        {
            var site = c.SiteById(p.SiteId);
            int tf = NationalSites.SideOf(c, site);
            string section;
            if (tf == 0)
            {
                string key = "NeutralLandUnit";
                counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
                section = $"{key}{counts[key]}";
                ini.AppendLine();
                ini.AppendLine($"[{section}]");
                ini.AppendLine($"Type={p.Type}");
                ini.AppendLine("VariantReference=Variant1");
                ini.AppendLine("CrewSkill=Trained");
            }
            else section = Open(ini, counts, tf, "LandUnit", p.Type, 0.6);
            unitNames.Add((section, site.Name));
            ini.AppendLine(Invariant($"GeoPosition={p.Lat:F6},{p.Lon:F6},low"));
            ini.AppendLine("Heading=0");
            plan.Sites.Add(p);
        }
    }

    /// <summary>Cruising height by kind of aircraft, in feet. A modelling choice.</summary>
    internal static int Altitude(Item i) => i.IsRotary ? 500 : Altitude(i.Kind);
    internal static int Altitude(string kind) => kind switch
    {
        "fighter" => 25000,
        "aew" => 30000,
        "patrol" => 15000,
        "helicopter" => 500,
        _ => 18000,
    };

    /// <summary>The game's name for an aircraft's squadron, which sets its markings.</summary>
    internal static string SquadronKey(Unit a) => a.Squadron?.GameKey ?? a.Item.PlainSquadron;

    /// <summary>The aircraft a base or carrier holds, by type. The player's bases launch only when the player orders it.</summary>
    static void AirGroup(StringBuilder ini, int tf, List<Unit> aircraft, BattlePlan plan, bool playerControls = false, int capacity = 0)
    {
        // The game drops aircraft past what the airfield holds. Those are kept out of the mission's count, or they would be
        // taken for losses. They join once there is room: BattleWatcher.LandDeliveries.
        if (capacity > 0 && aircraft.Count > capacity)
        {
            Entry.Log.LogWarning($"{aircraft.Count - capacity} of {aircraft.Count} aircraft at one of side {tf}'s air bases have no room there and wait outside the mission.");
            aircraft = aircraft.OrderBy(a => a.Id).Take(capacity).ToList();
        }
        ini.AppendLine("CustomAirGroup=True");
        if (playerControls) ini.AppendLine("FlightDeckAIDisabled=True");
        ini.AppendLine("FlightDeck_AutocalculateAmmo=True");
        foreach (var type in aircraft.GroupBy(a => a.Item.Key))
        {
            // Each squadron in its own markings, as the game's own missions list them.
            ini.AppendLine($"{type.Key}=" + string.Join("|", type.GroupBy(SquadronKey).Select(s => $"{s.Key},{s.Count()},{Skill(s.Average(a => a.Readiness))}")));
            foreach (var a in type) plan.Aircraft.Add(new Placed { UnitId = a.Id, Type = a.Item.Key, Side = tf });
        }
    }

    /// <summary>Spacing of a battery's pieces, in nautical miles. The game links a launcher to a guidance radar in its
    /// own task force within its ExternalGuidingSystemSearchRadius, 0.5 nm for every such launcher.</summary>
    const float BatteryNm = (float)(Tuning.BatteryRingKm / KmPerNm);

    /// <summary>
    /// The rest of a battery around its first launcher, which is at <paramref name="at"/>, each with its spot:
    /// <list type="bullet">
    /// <item>its other launchers, on a ring around the first;</item>
    /// <item>the radar units its launchers need to guide their missiles, beside the first.</item>
    /// </list>
    /// </summary>
    internal static List<(string type, GeoPosition at)> BatteryPieces(Item item, GeoPosition at)
    {
        var pieces = Enumerable.Repeat(item.Key, item.Count - 1).Concat(item.Guidance).ToList();
        return pieces.Select((type, i) => (type, Offset(at, BatteryNm, 360f * i / pieces.Count))).ToList();
    }

    /// <summary>Writes the rest of a battery to the mission: BatteryPieces. Every piece is placed under the battery's unit,
    /// so the battle reports them together.</summary>
    static void Battery(StringBuilder ini, Dictionary<string, int> counts, int tf, Unit u, GeoPosition at, BattlePlan plan)
    {
        foreach (var (type, spot) in BatteryPieces(u.Item, at))
        {
            Open(ini, counts, tf, "LandUnit", type, u.Readiness);
            ini.AppendLine(Invariant($"GeoPosition={spot._latitude:F6},{spot._longitude:F6},low"));
            ini.AppendLine("Heading=0");
            ini.AppendLine("RadarsActive=True");
            plan.Units.Add(new Placed { UnitId = u.Id, Type = type, Side = tf });
        }
    }

    /// <summary>Starts a unit's section and counts it. Returns the section's name.</summary>
    static string Open(StringBuilder ini, Dictionary<string, int> counts, int tf, string kind, string type, double readiness)
    {
        string key = $"Taskforce{tf}{kind}";
        counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
        string name = $"{key}{counts[key]}";
        ini.AppendLine();
        ini.AppendLine($"[{name}]");
        ini.AppendLine($"Type={type}");
        ini.AppendLine("VariantReference=Variant1");
        ini.AppendLine($"CrewSkill={Skill(readiness)}");
        return name;
    }

    static void Formation(Dictionary<int, List<string>> formations, int tf, string text)
    {
        if (!formations.TryGetValue(tf, out var list)) formations[tf] = list = new List<string>();
        list.Add(text);
    }

    /// <summary>The game's crew grades, from the unit's readiness.</summary>
    static string Skill(double readiness) => readiness < 0.4 ? "Green" : readiness < 0.8 ? "Trained" : "Seasoned";

    static GeoPosition Offset(GeoPosition from, float nm, float bearing)
    {
        var to = from.GeoOffsetByDistanceOnHeading(nm, bearing);
        to._height = 0.0;
        return to;
    }

    /// <summary>The map's projection and edge, as the mission editor writes them: the game's own fit from a control point due north of the centre.</summary>
    static void WritePlayArea(StringBuilder ini, GeoPosition start, double halfEdgeNm)
    {
        var centre = new GeoPosition(Math.Round(start._latitude, 4), Math.Round(start._longitude, 4));
        var control = centre.GeoOffsetByDistanceOnHeading((float)halfEdgeNm, 0f);
        var projection = LCC.FromControlPoint(centre, control, PlayArea.DefaultMarginNm, out double extent);
        const double Degrees = 180.0 / Math.PI;
        ini.AppendLine(Invariant($"LambertParallel1={projection.parallel_1 * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertParallel2={projection.parallel_2 * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertAxisLatitude={projection.axis_lat * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertAxisLongitude={projection.axis_lon * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertExtent={extent:G}"));
        ini.AppendLine(Invariant($"LambertMarginNm={PlayArea.DefaultMarginNm:G}"));
        ini.AppendLine(Invariant($"LambertControlPointLatitude={control._latitude:G}"));
        ini.AppendLine(Invariant($"LambertControlPointLongitude={control._longitude:G}"));
    }

    static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
