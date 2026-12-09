using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Path = System.IO.Path;
using System.Linq;
using System.Text;
using HarmonyLib;
using MapControl;
using Noesis;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SacredDefence.Mod;

/// <summary>
/// The campaign map: the game's own campaign map scene, loaded on top of the main menu with a campaign file of our own
/// that places nothing, so the game draws the world, its coasts and its map controls, and we draw the rest. The
/// method follows Dynamic Campaign Mod's: load the scene, run the game's own start-up steps in order, then add our
/// layers, map groups and panel.
/// </summary>
static class MapSession
{
    /// <summary>The game's campaign map scene.</summary>
    const int CampaignScene = 5;

    /// <summary>True while our campaign map is open. Every patch does nothing unless it is.</summary>
    internal static bool Active { get; private set; }

    static Scene sceneBefore;
    static string gameCampaignPath;
    static bool pathKept;
    static FrameworkElement panel, zoneLayer;
    /// <summary>The fuel range of the force selected: how far its shortest-legged ship can sail at cruising speed before it
    /// is down to its reserve.</summary>
    static MapPolygon fuelRing;
    /// <summary>The selected force's routes and the places they end, and the route the pointer would give it.</summary>
    static readonly List<MapPolyline> routeLines = new List<MapPolyline>();
    static readonly List<MapPolygon> destinationMarks = new List<MapPolygon>();
    static MapPolyline previewLine;
    static MapPolygon previewMark;
    static MapPanel.Model panelModel;

    /// <summary>
    /// Where the campaign files go. The game cuts the campaign file's path at "campaigns" (CampaignMain.Initialise),
    /// so the path must have a folder of that name. Its ini reader breaks on ; # , and // in a path.
    /// </summary>
    static string Folder
    {
        get
        {
            string folder = Path.Combine(Application.persistentDataPath, "SacredDefence", "campaigns", "map");
            if (folder.IndexOfAny(new[] { ';', '#', ',' }) >= 0 || folder.Contains("//")) folder = Path.Combine(Path.GetTempPath(), "SacredDefence", "campaigns", "map");
            return folder;
        }
    }

    internal static void Open()
    {
        if (Active) return;
        // The campaign first: the map's files name its zones.
        try { Session.Open(); }
        catch (Exception e) { Entry.Log.LogError($"Campaign map, the campaign: {e}"); }
        string ini = WriteCampaignFiles();
        var controller = Singleton<BackgroundSceneController>.Instance;
        var steps = new List<LoadAction>
        {
            new LoadAction(9999, "LoadCampaignAssets", LoadScene(ini)),
            new LoadAction(7500, "LoadCampaignData", Step("campaign data", () => Singleton<CampaignMain>.Instance.Initialise())),
            new LoadAction(5000, "InitialiseCampaign", Step("campaign screen", () =>
            {
                CampaignViewModel.Initialise();
                Singleton<CampaignEnvironment>.Instance.Initialise();
            })),
            new LoadAction(2500, "LoadCampaignScenario", Step("campaign scenario", () => Singleton<CampaignMain>.Instance.LoadScenario())),
            new LoadAction(0, "FinalisingInitalisation", Step("our map", Finish)),
        };
        Singleton<MenuSystemViewModel>.Instance.CurrentWindow = new BlankMenuView();
        controller.loadActions = steps;
        controller.StartCoroutine(Singleton<LoadScreen>.Instance.ExecuteLoadScreen(controller.loadActions));
    }

    /// <summary>A campaign file that places nothing, and an empty file for every list it names.</summary>
    static string WriteCampaignFiles()
    {
        string folder = Folder;
        Directory.CreateDirectory(folder);
        string P(string name) => Path.Combine(folder, name).Replace('\\', '/');
        File.WriteAllText(P("empty.ini"), "");
        File.WriteAllText(P("map_labels.ini"), MapLabels());
        var ini = new StringBuilder();
        ini.AppendLine("[Campaign]");
        ini.AppendLine("Difficulty=2");
        ini.AppendLine("BackgroundTraffic=Disabled");
        ini.AppendLine("MapLabelsFiles=" + P("map_labels.ini"));
        foreach (var key in new[] { "PatrolAreasFiles", "PortsFiles", "SeaPointsFiles", "SeaLinksFiles", "AirportsFiles", "AirPointsFiles", "AirLinksFiles", "InstallationsFiles", "CitiesFiles", "LandPointsFiles", "LandLinksFiles" })
            ini.AppendLine(key + "=" + P("empty.ini"));
        ini.AppendLine();
        ini.AppendLine("[Language_en]");
        ini.AppendLine("Name=Sacred Defence");
        ini.AppendLine("Description=Sacred Defence campaign map");
        ini.AppendLine();
        ini.AppendLine("[Environment]");
        ini.AppendLine("StartYear=1980");
        ini.AppendLine("StartMonth=1");
        ini.AppendLine("StartDay=1");
        ini.AppendLine("StartHour=12");
        ini.AppendLine("StartMinutes=0");
        ini.AppendLine();
        ini.AppendLine("[PlayerSide]");
        ini.AppendLine("PlayerNation=US");
        ini.AppendLine("FriendlyNations=");
        ini.AppendLine();
        ini.AppendLine("[EnemySide]");
        ini.AppendLine("EnemyNations=Iran");
        ini.AppendLine();
        foreach (var section in new[] { "PlayerSurfaceGroups", "PlayerSubmarineGroups", "PlayerAirGroups", "PlayerLandGroups", "EnemySurfaceGroups", "EnemySubmarineGroups", "EnemyAirGroups", "EnemyLandGroups" })
            ini.AppendLine($"[{section}]\r\nNumberOfGroups=0\r\n");
        ini.AppendLine("[Missions]\r\nNumberOfMissionFiles=0\r\n");
        ini.AppendLine("[Events]\r\nNumberOfEventFiles=0\r\n");
        ini.AppendLine("[Objectives]\r\nNumberOfObjectives=0");
        string path = P("campaign.ini");
        File.WriteAllText(path, ini.ToString());
        IniHandler.invalidateCache(path);
        return path;
    }

    /// <summary>Each zone's name as one of the game's own map labels.</summary>
    static string MapLabels()
    {
        var c = Session.Commands?.Campaign;
        var shapes = c == null ? null : Geography.Of(c.Theatre);
        if (shapes == null) return "";
        var text = new StringBuilder();
        // Each cell's name, faint, in its top-left corner, so a log entry or an order can be found on the map.
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        for (int z = 0; z < shapes.Length && z < c.Theatre.Zones.Length; z++)
        {
            var outline = shapes[z].Outline;
            if (outline == null || outline.Length == 0) continue;
            double top = outline.Max(p => p._latitude), left = outline.Min(p => p._longitude);
            text.AppendLine($"[{c.Theatre.Zones[z]}]");
            text.AppendLine(string.Format(inv, "Location={0:0.####}, {1:0.####}", top - 0.025, left + 0.035));
            text.AppendLine("Colour=110,230,230,230");
            text.AppendLine("FontSize=9");
            text.AppendLine();
        }
        // The objective is labelled where the enemy aims.
        if (c.Theatre.ObjectiveName != null)
        {
            var at = shapes[c.Theatre.Objective].Anchor;
            text.AppendLine($"[{c.Theatre.ObjectiveName.ToUpperInvariant()}]");
            text.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "Location={0:0.####}, {1:0.####}", at._latitude + 0.12, at._longitude));
            text.AppendLine("Colour=230,255,210,120");
            text.AppendLine("FontSize=13");
            text.AppendLine();
        }
        return text.ToString();
    }

    static IEnumerator LoadScene(string ini)
    {
        if (!pathKept)
        {
            gameCampaignPath = SaveLoadManager.GetGlobalCampaignSaveFilePath();
            pathKept = true;
        }
        SaveLoadManager.SetGlobalCampaignSaveFilePath(ini);
        SceneManager.sceneLoaded += OnSceneLoaded;
        var load = SceneManager.LoadSceneAsync(CampaignScene, LoadSceneMode.Additive);
        while (load != null && !load.isDone) yield return null;
    }

    /// <summary>The campaign's own objects belong to its scene while it is open, as the game's campaign arranges.</summary>
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != CampaignScene) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        sceneBefore = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(scene);
        if (Singleton<ResourceLoader>.InstanceExists()) SceneManager.MoveGameObjectToScene(Singleton<ResourceLoader>.Instance.gameObject, scene);
        if (Singleton<CampaignViewModel>.InstanceExists()) SceneManager.MoveGameObjectToScene(Singleton<CampaignViewModel>.Instance.gameObject, scene);
        if (Singleton<CampaignMain>.InstanceExists()) SceneManager.MoveGameObjectToScene(Singleton<CampaignMain>.Instance.gameObject, scene);
        if (Singleton<CampaignEnvironment>.InstanceExists()) SceneManager.MoveGameObjectToScene(Singleton<CampaignEnvironment>.Instance.gameObject, scene);
    }

    static IEnumerator Step(string what, Action action)
    {
        try { action(); }
        catch (Exception e) { Entry.Log.LogError($"Campaign map, {what}: {e}"); }
        yield break;
    }

    /// <summary>Each part on its own, so one that no longer fits the game costs only itself.</summary>
    static void Part(string what, Action action)
    {
        try { action(); }
        catch (Exception e) { Entry.Log.LogError($"Campaign map, {what}: {e}"); }
    }

    static void Finish()
    {
        var campaign = Session.Commands?.Campaign;
        zones = campaign == null ? null : Geography.Of(campaign.Theatre);
        Part("the map", () =>
        {
            TerrainLoader.invalidateDEMChunkCache();
            CampaignViewModel.LinkMapContents();
            var map = Singleton<CampaignViewModel>.Instance.Map.Map;
            map.Center = zones != null ? Geography.Centre(zones) : new GeoPosition(26.3, 56.5);
            map.Zoom = 7f;
        });
        Part("the game's updates", () => Singleton<CampaignMain>.Instance.AllowUpdating());
        Part("the clock", () => GameTime.OnStart(isDynamicCampaign: true));
        Active = true;
        Part("the zones", DrawZones);
        Part("the forces", Sync);
        Part("the panel", AddPanel);
        Part("the game's clock", HideClock);
        Part("the selection", () => Singleton<CampaignViewModel>.Instance.PropertyChanged += OnViewChanged);
        if (openingMessage != null) Say(openingMessage);
        openingMessage = null;
        Entry.Log.LogInfo("Campaign map open.");
    }

    /// <summary>Shown in the bar once the map is open, as after a battle.</summary>
    internal static string openingMessage;

    static void OnViewChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (Active && e.PropertyName == "SelectedGroup")
        {
            panelModel?.SelectionChanged();
            Part("the selection", ShowSelection);
        }
    }

    /// <summary>What a force drawn on the map stands for: one of the player's named groups, a zone's reserve, or the enemy.</summary>
    internal sealed class Force
    {
        public int Group;
        public bool Enemy;
        public int Zone;
        public List<int> Units;
        /// <summary>For a flight in the air: the flight.</summary>
        public Flight Flight;
        /// <summary>For enemy contacts: when the oldest was last seen, as a war minute.</summary>
        public int SeenMinute;
        public GroupOfUnits Drawn;

        /// <summary>Who it is: the same key means the same marker, which can be moved rather than drawn again.</summary>
        public string Key => $"{(Enemy ? "e" : "p")}{Group}/{Zone}/{Flight?.Id ?? 0}/{string.Join(",", Units)}";
    }

    static ZoneShape[] zones;
    static readonly List<Force> forces = new List<Force>();
    /// <summary>The keys of the forces the map was last drawn for, including any that could not be drawn.</summary>
    static List<string> drawnKeys = new List<string>();
    static readonly List<CampaignCity> places = new List<CampaignCity>();
    static readonly List<MapPolygon> outlines = new List<MapPolygon>();

    /// <summary>The force selected on the map, if it is one we drew.</summary>
    internal static Force Selected()
    {
        var selected = Singleton<CampaignViewModel>.InstanceExists() ? Singleton<CampaignViewModel>.Instance.SelectedGroup : null;
        return forces.FirstOrDefault(f => ReferenceEquals(f.Drawn, selected));
    }

    /// <summary>Selects a force on the map and moves the map to it.</summary>
    internal static void Show(Force force)
    {
        if (force?.Drawn == null) return;
        var view = Singleton<CampaignViewModel>.Instance;
        view.SelectedGroup = force.Drawn;
        view.Map.Map.Center = force.Drawn.GroupLocation;
    }

    /// <summary>Moves the map to a zone, as when a log entry or a battle is shown.</summary>
    internal static void Centre(int zone)
    {
        if (zones == null || zone < 0 || zone >= zones.Length) return;
        Part("the map centre", () => Singleton<CampaignViewModel>.Instance.Map.Map.Center = zones[zone].Base ?? zones[zone].Anchor);
    }

    /// <summary>Hours until a ship reaches its ordered place at cruising speed, along its route.</summary>
    internal static double HoursTo(Campaign c, SacredDefence.Unit u)
    {
        var path = c.PathOf(u);
        if (path.Count == 0) return c.Theatre.DaysBetween(u.Zone, u.Destination) * 24.0;
        double km = 0, x = u.X, y = u.Y;
        foreach (var (px, py) in path)
        {
            km += Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y));
            (x, y) = (px, py);
        }
        return km / Tuning.KmPerNauticalMile / Campaign.CruiseKnots(u);
    }

    /// <summary>Rings the selected force with its fuel range, in war, if any of its ships has its fuel counted.</summary>
    static void ShowFuelRing()
    {
        if (fuelRing == null) return;
        fuelRing.Visibility = Visibility.Collapsed;
        var force = Selected();
        var c = Session.Commands.Campaign;
        if (force?.Drawn == null || force.Enemy || c.Phase == Phase.Peace) return;
        var ranges = c.Player.Afloat.Where(u => force.Units.Contains(u.Id)).Select(Campaign.RangeNm).Where(r => !double.IsNaN(r)).ToList();
        if (ranges.Count == 0) return;
        float nm = (float)Math.Max(0, ranges.Min());
        var centre = force.Drawn.GroupLocation;
        fuelRing.Locations = Enumerable.Range(0, 73).Select(i => centre.GeoOffsetByDistanceOnHeading(nm, i * 5f)).ToArray();
        fuelRing.Visibility = Visibility.Visible;
    }

    /// <summary>The forces drawn for one of the player's named groups.</summary>
    internal static IEnumerable<Force> ForcesOf(int group) => forces.Where(f => !f.Enemy && f.Group == group);

    /// <summary>The player's forces on the map.</summary>
    internal static IEnumerable<Force> MyForces() => forces.Where(f => !f.Enemy);

    /// <summary>The units a force on the map stands for.</summary>
    internal static List<SacredDefence.Unit> UnitsOf(Campaign c, Force force) =>
        (force.Enemy ? c.Neighbour : c.Player).Afloat.Where(u => force.Units.Contains(u.Id)).ToList();

    /// <summary>The selected force's fuel ring, routes and destinations.</summary>
    static void ShowSelection()
    {
        ShowFuelRing();
        ShowRoutes();
        ClearPreview();
    }

    static readonly Brush RouteEdge = Solid(220, 215, 215, 215), PreviewEdge = Solid(230, 213, 168, 118);

    static MapPolyline NewLine(Brush stroke, string dashes)
    {
        var line = new MapPolyline { StrokeThickness = 1.5f, IsHitTestVisible = false, Stroke = stroke, Visibility = Visibility.Collapsed };
        if (dashes != null) line.StrokeDashArray = dashes;
        Bind(line);
        return line;
    }

    static MapPolygon NewMark(Brush stroke)
    {
        var mark = new MapPolygon { StrokeThickness = 2f, IsHitTestVisible = false, Stroke = stroke, Fill = NoFill, Visibility = Visibility.Collapsed };
        Bind(mark);
        return mark;
    }

    /// <summary>A small ring round a point, to mark where a route ends.</summary>
    static GeoPosition[] Ring(GeoPosition centre, float nm) =>
        Enumerable.Range(0, 25).Select(i => centre.GeoOffsetByDistanceOnHeading(nm, i * 15f)).ToArray();

    /// <summary>
    /// Draws the route each of the selected force's ships will follow, and rings where it ends. A flight shows the line
    /// to where it is heading. The destination zone's outline is drawn bold.
    /// </summary>
    static void ShowRoutes()
    {
        foreach (var l in routeLines) l.Visibility = Visibility.Collapsed;
        foreach (var m in destinationMarks) m.Visibility = Visibility.Collapsed;
        var force = Selected();
        var c = Session.Commands.Campaign;
        if (outlines.Count > 0) ColourZones(c);
        if (force?.Drawn == null || force.Enemy || c.Theatre.Place == null) return;
        var routes = new List<(List<GeoPosition> points, int zone)>();
        if (force.Flight != null)
        {
            var (hx, hy) = c.Heading(force.Flight);
            routes.Add((new List<GeoPosition> { force.Drawn.GroupLocation, Geo(c, hx, hy) }, force.Flight.Target));
        }
        else
            foreach (var g in UnitsOf(c, force).Where(u => !u.Item.IsAircraft).GroupBy(u => (u.Destination, Math.Round(u.GoX, 1), Math.Round(u.GoY, 1))))
            {
                var lead = g.OrderByDescending(u => u.Item.Price).First();
                var path = c.PathOf(lead);
                if (path.Count == 0) continue;
                var points = new List<GeoPosition> { Geo(c, lead.X, lead.Y) };
                points.AddRange(path.Select(p => Geo(c, p.x, p.y)));
                routes.Add((points, lead.Destination));
            }
        for (int i = 0; i < routes.Count && i < routeLines.Count; i++)
        {
            var (points, zone) = routes[i];
            routeLines[i].Locations = points.ToArray();
            routeLines[i].Visibility = Visibility.Visible;
            destinationMarks[i].Locations = Ring(points[points.Count - 1], 4f);
            destinationMarks[i].Visibility = Visibility.Visible;
            if (zone >= 0 && zone < outlines.Count)
            {
                outlines[zone].Stroke = RouteEdge;
                outlines[zone].StrokeThickness = 2.5f;
            }
        }
    }

    static int hoverZone = -1;

    /// <summary>
    /// While one of your forces is selected, the pointer previews an order: the route to the zone under it, and in the
    /// card the arrival time and the least fuel on arrival.
    /// </summary>
    internal static void Hover(GeoPosition at)
    {
        int zone = zones == null ? -1 : Geography.ZoneAt(zones, at);
        if (zone == hoverZone) return;
        hoverZone = zone;
        var force = Selected();
        var c = Session.Commands.Campaign;
        if (zone < 0 || force?.Drawn == null || force.Enemy || force.Flight != null || c.Theatre.Place == null || previewLine == null) { ClearPreview(); return; }
        var units = Moving(c, force);
        var ships = units.Where(u => !u.Item.IsAircraft).ToList();
        if (ships.Count == 0)
        {
            // Aircraft: the straight line, and whether the zone is in their radius.
            var planes = units.Where(u => u.Item.IsAircraft).ToList();
            if (planes.Count == 0) { ClearPreview(); return; }
            var p0 = planes[0];
            double km = Math.Sqrt(Math.Pow(c.Theatre.Areas[zone].X - p0.X, 2) + Math.Pow(c.Theatre.Areas[zone].Y - p0.Y, 2));
            double radius = planes.Min(u => u.Item.RadiusKm);
            DrawPreview(new List<GeoPosition> { force.Drawn.GroupLocation, Geo(c, c.Theatre.Areas[zone].X, c.Theatre.Areas[zone].Y) });
            panelModel?.SetPreview($"{c.Theatre.Zones[zone]}   {km:N0} km   {(km <= radius ? "IN RANGE" : "OUT OF RANGE")}");
            return;
        }
        var lead = ships.OrderByDescending(u => u.Item.Price).First();
        var path = c.PathTo(lead, zone);
        if (path.Count == 0 && lead.Zone != zone) { panelModel?.SetPreview($"{c.Theatre.Zones[zone]}   NO ROUTE"); HidePreviewLine(); return; }
        var points = new List<GeoPosition> { Geo(c, lead.X, lead.Y) };
        points.AddRange(path.Select(p => Geo(c, p.x, p.y)));
        DrawPreview(points);
        double hours = ships.Max(u => HoursAlong(c, u, c.PathTo(u, zone)));
        var text = $"{c.Theatre.Zones[zone]}   ETA {Hours(hours)}";
        double least = LeastFuelOnArrival(c, ships, u => HoursAlong(c, u, c.PathTo(u, zone)));
        if (!double.IsNaN(least)) text += $"   FUEL ON ARRIVAL {Math.Max(0, least):P0}";
        panelModel?.SetPreview(text);
    }

    static void DrawPreview(List<GeoPosition> points)
    {
        previewLine.Locations = points.ToArray();
        previewLine.Visibility = Visibility.Visible;
        previewMark.Locations = Ring(points[points.Count - 1], 4f);
        previewMark.Visibility = Visibility.Visible;
    }

    static void HidePreviewLine()
    {
        if (previewLine != null) previewLine.Visibility = Visibility.Collapsed;
        if (previewMark != null) previewMark.Visibility = Visibility.Collapsed;
    }

    static void ClearPreview()
    {
        hoverZone = -1;
        HidePreviewLine();
        panelModel?.SetPreview("");
    }

    static string Hours(double hours) => hours < 1 ? $"{hours * 60:0} min" : hours < 48 ? $"{hours:0} h" : $"{hours / 24:0.0} d";

    /// <summary>The units an order goes to: those selected in the card, or the whole force.</summary>
    static List<SacredDefence.Unit> Moving(Campaign c, Force force)
    {
        var all = UnitsOf(c, force);
        var picked = all.Where(u => MapPanel.Model.Picked.Contains(u.Id)).ToList();
        return picked.Count > 0 ? picked : all;
    }

    /// <summary>Hours along a route at cruising speed, from where the unit is.</summary>
    static double HoursAlong(Campaign c, SacredDefence.Unit u, List<(double x, double y)> path)
    {
        double km = 0, x = u.X, y = u.Y;
        foreach (var (px, py) in path)
        {
            km += Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y));
            (x, y) = (px, py);
        }
        return km / Tuning.KmPerNauticalMile / Campaign.CruiseKnots(u);
    }

    /// <summary>The least fuel any of the ships will have on arrival, or NaN if none has its fuel counted. Range is in
    /// proportion to the fuel above the reserve, at a steady speed.</summary>
    static double LeastFuelOnArrival(Campaign c, List<SacredDefence.Unit> ships, Func<SacredDefence.Unit, double> hours)
    {
        if (c.Phase == Phase.Peace) return double.NaN;
        var fuel = ships.Select(u => (u, share: Campaign.FuelShare(u))).Where(t => !double.IsNaN(t.share)).ToList();
        if (fuel.Count == 0) return double.NaN;
        return fuel.Min(t =>
        {
            double range = Campaign.RangeNm(t.u), trip = hours(t.u) * Campaign.CruiseKnots(t.u);
            return double.IsNaN(range) || range <= 0 ? t.share : t.u.Fuel - trip / range * (t.u.Fuel - Tuning.FuelReserveShare);
        });
    }

    static Brush Solid(byte a, byte r, byte g, byte b) => new SolidColorBrush(Noesis.Color.FromArgb(a, r, g, b));
    static readonly Brush Edge = Solid(55, 230, 230, 230), NoFill = Solid(0, 0, 0, 0);
    static readonly Brush LaneEdge = Solid(120, 255, 200, 80), LaneFill = Solid(14, 255, 200, 80);
    static readonly Brush OursEdge = Solid(200, 90, 160, 230), OursFill = Solid(22, 90, 160, 230);
    static readonly Brush TheirsEdge = Solid(200, 230, 80, 70), TheirsFill = Solid(22, 230, 80, 70);
    static readonly Brush ContestedEdge = Solid(200, 255, 200, 80), ContestedFill = Solid(22, 255, 200, 80);

    /// <summary>Each zone as a thin outline. In war its colour says who holds it. Names are the game's own map labels.</summary>
    static void DrawZones()
    {
        outlines.Clear();
        if (zones == null) return;
        var map = Singleton<CampaignViewModel>.Instance.Map.Map;
        var layer = new MapControl.MapPanel { IsHitTestVisible = false };
        foreach (var zone in zones)
        {
            var polygon = new MapPolygon { Locations = zone.Outline, StrokeThickness = 1f, IsHitTestVisible = false };
            Bind(polygon);
            layer.Children.Add(polygon);
            outlines.Add(polygon);
        }
        fuelRing = new MapPolygon { StrokeThickness = 1f, IsHitTestVisible = false, Stroke = OursEdge, Fill = NoFill, Visibility = Visibility.Collapsed };
        Bind(fuelRing);
        layer.Children.Add(fuelRing);
        routeLines.Clear();
        destinationMarks.Clear();
        for (int i = 0; i < 8; i++)
        {
            routeLines.Add(NewLine(RouteEdge, null));
            destinationMarks.Add(NewMark(RouteEdge));
            layer.Children.Add(routeLines[i]);
            layer.Children.Add(destinationMarks[i]);
        }
        previewLine = NewLine(PreviewEdge, "4,3");
        previewMark = NewMark(PreviewEdge);
        layer.Children.Add(previewLine);
        layer.Children.Add(previewMark);
        Bind(layer);
        int at = map.ForegroundElements.OfType<CampaignMapViewModel>().Select(m => map.ForegroundElements.IndexOf(m)).DefaultIfEmpty(0).First();
        map.ForegroundElements.Insert(Math.Max(0, at), layer);
        zoneLayer = layer;
    }

    static void ColourZones(Campaign c)
    {
        for (int z = 0; z < outlines.Count; z++)
        {
            var control = c.Phase != Phase.Peace && c.Controls.TryGetValue(z, out var held) ? held : Control.Nobody;
            var (edge, fill) = control switch
            {
                Control.Player => (OursEdge, OursFill),
                Control.Neighbour => (TheirsEdge, TheirsFill),
                Control.Contested => (ContestedEdge, ContestedFill),
                _ => c.Theatre.ObjectiveAreas.Contains(z) ? (LaneEdge, LaneFill) : (Edge, NoFill),
            };
            outlines[z].Stroke = edge;
            outlines[z].Fill = fill;
            outlines[z].StrokeThickness = z == c.Theatre.Objective ? 2f : 1f;
        }
    }

    /// <summary>Ties a map element to the map it is drawn on, as the game's own templates do.</summary>
    static void Bind(FrameworkElement element)
    {
        var property = AccessTools.Field(typeof(MapControl.MapPanel), "ParentMapProperty")?.GetValue(null) as DependencyProperty;
        if (property == null) { Entry.Log.LogWarning("MapPanel.ParentMapProperty not found."); return; }
        element.SetBinding(property, new Binding { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(MapBase), 0) });
    }

    enum Kind { Ships, Submarines, Aircraft }

    static Kind KindOf(SacredDefence.Unit u) => u.Item.IsAircraft ? Kind.Aircraft : u.Item.IsSubmarine ? Kind.Submarines : Kind.Ships;

    /// <summary>
    /// Draws the campaign: zone colours, bases, airfields, shore sites and mines as the game's own map places, and forces
    /// as the game's map groups. Each named group is one force in each zone it has units in. Units in no group make a
    /// reserve in their zone: ships, submarines and aircraft apart. In war, the enemy's ships in each zone are one force.
    /// </summary>
    internal static void Sync()
    {
        var main = Singleton<CampaignMain>.Instance;
        var before = Selected();
        foreach (var f in forces) if (f.Drawn != null) main.GroupsToRemove.Add(f.Drawn);
        forces.Clear();
        foreach (var p in places) main.Cities.Remove(p);
        places.Clear();
        if (zones == null) return;
        var c = Session.Commands.Campaign;
        Part("the zone colours", () => ColourZones(c));
        Part("the places", () => DrawPlaces(c));

        forces.AddRange(Forces(c));
        drawnKeys = forces.Select(f => f.Key).ToList();

        foreach (var zoneForces in forces.GroupBy(f => (f.Zone, f.Enemy)))
        {
            int slot = 0;
            foreach (var force in zoneForces)
            {
                int n = slot++;
                Part("a force", () =>
                {
                    force.Drawn = Draw(c, force, n);
                    if (force.Drawn != null) main.GroupsToAdd.Add(force.Drawn);
                });
            }
        }
        forces.RemoveAll(f => f.Drawn == null);
        // The force selected before stays selected: the same group, or the force its first unit is now in.
        if (selectAfter > 0 && forces.Any(f => !f.Enemy && f.Group == selectAfter))
        {
            var made = forces.First(f => !f.Enemy && f.Group == selectAfter);
            Part("the selection", () => Singleton<CampaignViewModel>.Instance.SelectedGroup = made.Drawn);
        }
        else if (before != null)
        {
            var again = before.Group > 0 && !before.Enemy
                ? forces.FirstOrDefault(f => !f.Enemy && f.Group == before.Group)
                : forces.FirstOrDefault(f => f.Enemy == before.Enemy && f.Units.Contains(before.Units[0]));
            Part("the selection", () => Singleton<CampaignViewModel>.Instance.SelectedGroup = again?.Drawn);
        }
        selectAfter = 0;
        Part("the selection", ShowSelection);
    }

    /// <summary>A group just formed from the card, to select once the map is drawn again.</summary>
    static int selectAfter;

    /// <summary>
    /// What the map shows:
    /// <list type="bullet">
    /// <item>the player's named groups and each zone's reserve, at the mean of their ships' positions, or at the base in port;</item>
    /// <item>the player's flights in the air, where they are, with their route;</item>
    /// <item>in war, only the enemy ships and submarines the player has seen in the last 6 hours, where they were last seen.</item>
    /// </list>
    /// </summary>
    static List<Force> Forces(Campaign c)
    {
        var list = new List<Force>();
        var mine = c.Player.Afloat.Where(u => !u.Item.IsShore && !u.Item.IsMinefield && u.Flight == null && u.Zone != c.Theatre.Passage).ToList();
        foreach (var g in mine.Where(u => u.Group > 0 && c.Player.GroupNames.ContainsKey(u.Group)).GroupBy(u => (u.Group, u.Zone)).OrderBy(g => g.Key.Group))
            list.Add(new Force { Group = g.Key.Group, Zone = g.Key.Zone, Units = g.Select(u => u.Id).OrderBy(i => i).ToList() });
        foreach (var g in mine.Where(u => u.Group == 0 || !c.Player.GroupNames.ContainsKey(u.Group)).GroupBy(u => (u.Zone, kind: KindOf(u))).OrderBy(g => g.Key.kind))
            list.Add(new Force { Zone = g.Key.Zone, Units = g.Select(u => u.Id).OrderBy(i => i).ToList() });
        foreach (var f in c.Flights.Where(f => f.Side == c.Player && f.Planes.Any(u => !u.Sunk)))
            list.Add(new Force { Zone = Math.Max(0, f.Zone), Flight = f, Units = f.Planes.Where(u => !u.Sunk).Select(u => u.Id).OrderBy(i => i).ToList() });
        if (c.Phase == Phase.War || c.Phase == Phase.Ceasefire)
            foreach (var g in c.ContactsOf(c.Player).Where(k => k.Unit.Item.IsSurface || k.Unit.Item.IsSubmarine).GroupBy(k => (k.Zone, sub: k.Unit.Item.IsSubmarine)))
                list.Add(new Force { Enemy = true, Zone = g.Key.Zone, Units = g.Select(k => k.Unit.Id).OrderBy(i => i).ToList(), SeenMinute = g.Min(k => k.Minute) });
        return list;
    }

    static GeoPosition Geo(Campaign c, double x, double y)
    {
        var (lat, lon) = c.Theatre.LatLonOf(x, y);
        return new GeoPosition(lat, lon);
    }

    /// <summary>Where a force is now: a flight where it flies, contacts where they were seen, ships where they are. In a
    /// port, ships stand at the naval base and aircraft at the airfield.</summary>
    static GeoPosition Where(Campaign c, Force force, List<SacredDefence.Unit> units, Kind kind, int slot)
    {
        if (force.Flight != null) return Geo(c, force.Flight.X, force.Flight.Y);
        if (force.Enemy)
        {
            var seen = c.ContactsOf(c.Player).Where(k => force.Units.Contains(k.Unit.Id)).ToList();
            if (seen.Count > 0) return Geo(c, seen.Average(k => k.X), seen.Average(k => k.Y));
        }
        if (c.Theatre.IsPort(force.Zone) || kind == Kind.Aircraft || c.Theatre.Place == null) return Station(force, kind, slot);
        return Geo(c, units.Average(u => u.X), units.Average(u => u.Y));
    }

    /// <summary>
    /// Moves the markers to where their forces are now, after the clock has run. If the forces have changed, such as a
    /// group entering a new zone, a contact found or a flight landed, the map is drawn again.
    /// </summary>
    internal static void MoveForces()
    {
        if (zones == null) return;
        var c = Session.Commands.Campaign;
        var now = Forces(c);
        if (!now.Select(f => f.Key).SequenceEqual(drawnKeys))
        {
            Sync();
            return;
        }
        Part("the zone colours", () => ColourZones(c));
        foreach (var zoneForces in forces.GroupBy(f => (f.Zone, f.Enemy)))
        {
            int slot = 0;
            foreach (var force in zoneForces)
            {
                int n = slot++;
                Part("a force's place", () =>
                {
                    var side = force.Enemy ? c.Neighbour : c.Player;
                    var units = side.Afloat.Where(u => force.Units.Contains(u.Id)).ToList();
                    if (units.Count == 0 || force.Drawn == null) return;
                    var kinds = units.Select(KindOf).Distinct().ToList();
                    var at = Where(c, force, units, kinds.Count == 1 ? kinds[0] : Kind.Ships, n);
                    force.Drawn.GroupLocation = at;
                    if (force.Drawn is CampaignShip ship) ship.SetLocation(at);
                    else if (force.Drawn is CampaignAircraft aircraft) aircraft.SetLocation(at);
                    if (force.Enemy) force.Drawn.Name = ContactName(c, force, units);
                });
            }
        }
        Part("the selection", ShowSelection);
    }

    /// <summary>An enemy contact's label: what it is, and how long since it was seen.</summary>
    static string ContactName(Campaign c, Force force, List<SacredDefence.Unit> units)
    {
        int minutes = c.WarMinute - force.SeenMinute;
        string age = minutes < 60 ? $"{minutes} min" : $"{minutes / 60} h";
        return $"{(units.All(u => u.Item.IsSubmarine) ? "Submarine" : "Contact")} {units.Count}, {age}";
    }

    static GroupOfUnits Draw(Campaign c, Force force, int slot)
    {
        if (force.Zone < 0 || force.Zone >= zones.Length) return null;
        var side = force.Enemy ? c.Neighbour : c.Player;
        var units = side.Afloat.Where(u => force.Units.Contains(u.Id)).ToList();
        if (units.Count == 0) return null;
        var kinds = units.Select(KindOf).Distinct().ToList();
        var kind = kinds.Count == 1 ? kinds[0] : Kind.Ships;
        string name = force.Enemy ? ContactName(c, force, units)
            : force.Flight != null ? $"Flight {force.Flight.Id}"
            : force.Group > 0 ? c.Player.GroupNames[force.Group]
            : kind == Kind.Aircraft ? "Reserve aircraft" : kind == Kind.Submarines ? "Reserve submarines" : "Reserve ships";
        var group = MakeGroup(kind, units, name, Where(c, force, units, kind, slot), -1, force.Enemy);
        return group;
    }

    /// <summary>
    /// Where a force is drawn. In a port, at the naval base, or at the airfield for aircraft. At sea, each force in a zone
    /// takes its own station around the zone's middle: the player's from the south, the enemy's from the north.
    /// </summary>
    static GeoPosition Station(Force force, Kind kind, int slot)
    {
        var zone = zones[force.Zone];
        if (kind == Kind.Aircraft && zone.Airfield.HasValue) return Around(zone.Airfield.Value, slot, 0.04, force.Enemy);
        if (zone.Base.HasValue) return Around(zone.Base.Value, slot + 1, 0.035, force.Enemy);
        return Around(zone.Anchor, slot, 0.07, force.Enemy);
    }

    static GeoPosition Around(GeoPosition centre, int slot, double radius, bool enemy)
    {
        if (slot == 0 && radius > 0.06) return new GeoPosition(centre._latitude + (enemy ? 0.04 : -0.04), centre._longitude);
        double angle = (enemy ? 90 : 270) + (slot % 2 == 0 ? 1 : -1) * 40 * ((slot + 1) / 2);
        double r = radius * (1 + slot / 6);
        return new GeoPosition(centre._latitude + r * Math.Sin(angle * Math.PI / 180), centre._longitude + r * Math.Cos(angle * Math.PI / 180));
    }

    static GroupOfUnits MakeGroup(Kind kind, List<SacredDefence.Unit> units, string name, GeoPosition at, int destination, bool enemy)
    {
        var view = Singleton<CampaignViewModel>.Instance;
        GroupOfUnits group = kind == Kind.Aircraft
            ? new CampaignAircraft(view) { Speed = 0f, OnMission = true }
            : new CampaignShip(view) { Speed = 0f, OnMission = true };
        group.Name = name;
        var side = enemy ? MissionEditorViewModel.Side.Red : MissionEditorViewModel.Side.Blue;
        group.GroupSide = side;
        group.Nation = enemy ? EnemyNation : PlayerNation;
        var metadata = Singleton<UnitMetadataProvider>.Instance;
        metadata.EnsureStart();
        var members = new ObservableCollection<SeapowerUI.ViewModels.Unit>();
        foreach (var u in units)
        {
            var member = NewUnit(metadata, group, u.Item.Key, KindOf(u));
            if (member != null) members.Add(member);
        }
        if (members.Count == 0) return null;
        group.Units = members;
        group.GroupCategory = kind == Kind.Aircraft ? UnitCategory.Aircrafts : kind == Kind.Submarines ? UnitCategory.Submarines : UnitCategory.Vessels;
        group.VisualType = kind == Kind.Aircraft ? MapVisualType.Air : kind == Kind.Submarines ? MapVisualType.Submarine : MapVisualType.Surface;
        group.GroupFormationType = kind == Kind.Aircraft ? MissionEditorViewModel.FormationType.Vic : MissionEditorViewModel.FormationType.Circle;
        var (posture, brush) = CampaignMain.GetVisualPostureAndColour(side);
        group.VisualPosture = posture;
        group.UnitColorBrush = brush;
        group.GroupLocation = at;
        if (group is CampaignShip ship) ship.SetLocation(at);
        else if (group is CampaignAircraft aircraft) aircraft.SetLocation(at);
        // A force under orders shows its route to where it is going.
        if (destination >= 0 && destination < zones.Length)
            group.Waypoints = new ObservableCollection<GeoPosition> { zones[destination].Base ?? zones[destination].Anchor };
        group.SetupFormation();
        return group;
    }

    static SeapowerUI.ViewModels.Unit NewUnit(UnitMetadataProvider metadata, GroupOfUnits group, string type, Kind kind)
    {
        var parameters = metadata.UnitData.FirstOrDefault(kv => kv.Key.Item2 == type).Value.Item2;
        if (parameters == null)
        {
            Entry.Log.LogWarning($"Campaign map: {type} is not known to the game.");
            return null;
        }
        var unit = new SeapowerUI.ViewModels.Unit(group, type) { UnitType = new UnitType(parameters) { IniName = type } };
        var variant = parameters._variants?.Values.Cast<VariantInfo?>().FirstOrDefault();
        unit.VariantAndName = variant.HasValue ? new UnitVariant(variant.Value) { VariantId = 0 } : new UnitVariant { VariantId = 0, UnitName = type, ShortName = type, DefaultName = type, NationId = group.Nation };
        unit.ParentUnitGroup = group;
        unit.Category = kind == Kind.Aircraft
            ? (parameters._objectType == ObjectBase.ObjectType.Helicopter ? UnitCategory.Helicopters : UnitCategory.Aircrafts)
            : kind == Kind.Submarines ? UnitCategory.Submarines : UnitCategory.Vessels;
        return unit;
    }

    /// <summary>The nations the campaign file names for each side. The map colours places and forces by them.</summary>
    const string PlayerNation = "US", EnemyNation = "Iran";

    /// <summary>
    /// Bases, airfields, shore sites and laid mines, as the game's own map places: the port and airfield icons, and a
    /// dot for a shore site or a minefield. Double-clicking one says what it is. The enemy's shore sites show in war.
    /// </summary>
    static void DrawPlaces(Campaign c)
    {
        for (int z = 0; z < zones.Length; z++)
        {
            var zone = zones[z];
            bool ours = c.Theatre.IsDefenderCoast(z) && z == c.Theatre.DefenderPort, theirs = z == c.Theatre.AttackerPort;
            if (zone.Base.HasValue && (ours || theirs))
            {
                Place(ours ? "Your naval base" : "Enemy naval base", ours, zone.Base.Value, port: true,
                    about: ours ? "Your naval base. Ships refuel, rearm and refit here." : "The enemy's naval base.");
                if (zone.Airfield.HasValue)
                    Place(ours ? "Your airfield" : "Enemy airfield", ours, zone.Airfield.Value, airfield: true,
                        about: ours ? "Your aircraft fly from here." : "The enemy's aircraft fly from here.");
            }
            int slot = 0;
            foreach (var u in c.Player.Afloat.Where(u => u.Zone == z && u.Item.IsShore).OrderBy(u => u.Id))
                Place(u.Name, true, ShorePoint(zone.OurShore, zone, slot++, false), airfield: u.Item.IsAirbase, about: About(c, u));
            if (c.Phase != Phase.Peace)
            {
                slot = 0;
                foreach (var u in c.Neighbour.Afloat.Where(u => u.Zone == z && u.Item.IsShore).OrderBy(u => u.Id))
                    Place(u.Item.Name, false, ShorePoint(zone.TheirShore, zone, slot++, true), airfield: u.Item.IsAirbase, about: $"An enemy {u.Item.Name.ToLowerInvariant()}.");
            }
            int mines = c.Mines.TryGetValue(z, out var m) ? m : 0;
            if (mines > 0)
                Place($"Minefield, {mines} mines", true, new GeoPosition(zone.Anchor._latitude + 0.03, zone.Anchor._longitude - 0.06), neutral: true,
                    about: $"{mines} mines laid in {c.Theatre.Zones[z]}. They threaten both sides' ships and neutral shipping.");
        }
    }

    static GeoPosition ShorePoint(GeoPosition[] points, ZoneShape zone, int slot, bool enemy)
    {
        if (points.Length == 0) return Around(zone.Anchor, slot + 2, 0.05, enemy);
        var p = points[slot % points.Length];
        // Past the last point, further sites stand a little inland of the first ones.
        int ring = slot / points.Length;
        return ring == 0 ? p : new GeoPosition(p._latitude + 0.03 * ring, p._longitude + (enemy ? 0.03 : -0.03) * ring);
    }

    static string About(Campaign c, SacredDefence.Unit u) =>
        $"{u.Name}, in {c.Theatre.Zones[u.Zone]}: readiness {u.Readiness:P0}, {(u.Crew == Crew.None ? "no crew" : u.Crew.ToString().ToLowerInvariant() + " crew")}"
        + (u.Damage > 0 ? $", damaged {u.Damage / u.HitPoints:P0}" : "") + ".";

    static void Place(string name, bool ours, GeoPosition at, bool port = false, bool airfield = false, bool neutral = false, string about = null)
    {
        var city = new CampaignCity(Singleton<CampaignViewModel>.Instance, name, neutral ? "Neutral" : ours ? PlayerNation : EnemyNation, nlocation: at)
        {
            ShowAsPort = port,
            ShowAsAirbase = airfield,
            Ports = new List<CampaignPort>(),
            Airports = new List<CampaignAirport>(),
            Installations = new List<CampaignInstallation>(),
        };
        city.OpenInfoCommand = new DelegateCommand(_ => Say(about ?? name));
        Singleton<CampaignMain>.Instance.Cities.Add(city);
        places.Add(city);
    }

    /// <summary>
    /// A right-click on the map, with one of your forces selected:
    /// <list type="bullet">
    /// <item>on another of your forces, the selected units join it;</item>
    /// <item>with aircraft, a menu offers strike, patrol or guard over the zone;</item>
    /// <item>otherwise the selected units sail for the zone. Units selected in the card split off as a new group.</item>
    /// </list>
    /// </summary>
    internal static void OrderTo(object selected, object target, GeoPosition at)
    {
        int zone = zones == null ? -1 : Geography.ZoneAt(zones, at);
        var c = Session.Commands.Campaign;
        var force = forces.FirstOrDefault(f => ReferenceEquals(f.Drawn, selected));
        if (force == null || force.Enemy) return;
        var units = Moving(c, force);
        var onto = forces.FirstOrDefault(f => ReferenceEquals(f.Drawn, target));
        if (onto != null && !onto.Enemy && onto != force && onto.Flight == null && force.Flight == null)
        {
            Merge(c, force, units, onto);
            return;
        }
        if (zone < 0) return;
        if (force.Flight != null) return;
        if (units.All(u => u.Item.IsAircraft))
        {
            AirMenu(c, units, zone);
            return;
        }
        var ships = units.Where(u => !u.Item.IsAircraft).ToList();
        // Some of a group's ships, selected in the card, split off as a group of their own.
        if (force.Group > 0 && ships.Count < UnitsOf(c, force).Count(u => !u.Item.IsAircraft))
        {
            int made = c.Player.NextGroup;
            Session.Answer($"form {string.Join(",", ships.Select(u => u.Id))} Task Group {made}");
            selectAfter = made;
        }
        var sent = new List<SacredDefence.Unit>();
        string refused = null;
        foreach (var u in ships)
        {
            var a = Session.Answer($"station {u.Id} {zone + 1}");
            if (a.Any(l => l.Contains("ordered to"))) sent.Add(u);
            else refused ??= a.FirstOrDefault();
        }
        MapPanel.Model.Picked.Clear();
        Say(sent.Count == 0 ? refused ?? "No orders given." : Ordered(c, sent, zone, ships.Count, refused));
        Sync();
        RefreshPanel();
    }

    /// <summary>The selected units join another of your forces, and sail to it if it is elsewhere. Joining a reserve
    /// makes a new group of both.</summary>
    static void Merge(Campaign c, Force force, List<SacredDefence.Unit> units, Force onto)
    {
        var ids = units.Select(u => u.Id).ToList();
        int group = onto.Group;
        if (group > 0) Session.Answer($"join {group} {string.Join(",", ids)}");
        else
        {
            group = c.Player.NextGroup;
            Session.Answer($"form {string.Join(",", ids.Concat(onto.Units).Distinct())} Task Group {group}");
        }
        foreach (var u in units.Where(u => !u.Item.IsAircraft && u.Zone != onto.Zone))
            Session.Answer($"station {u.Id} {onto.Zone + 1}");
        selectAfter = group;
        MapPanel.Model.Picked.Clear();
        Say($"JOINED {c.Player.GroupNames[group].ToUpperInvariant()}   {ids.Count}");
        Sync();
        RefreshPanel();
    }

    /// <summary>A menu at the pointer: what the selected aircraft should do over the zone.</summary>
    static void AirMenu(Campaign c, List<SacredDefence.Unit> planes, int zone)
    {
        string ids = string.Join(",", planes.Select(u => u.Id));
        var menu = new Noesis.ContextMenu();
        foreach (var (header, mission) in new[] { ("Strike " + c.Theatre.Zones[zone], "strike"), ("Patrol " + c.Theatre.Zones[zone], "patrol"), ("Guard " + c.Theatre.Zones[zone], "guard") })
        {
            var item = new MenuItem { Header = header };
            item.Click += (_, __) =>
            {
                var answer = Session.Answer($"fly {ids} {mission} {zone + 1}");
                var refused = answer.FirstOrDefault(a => !a.Contains(" when ready."));
                Say(refused ?? $"{mission.ToUpperInvariant()} {c.Theatre.Zones[zone]}   {planes.Count} aircraft");
                Sync();
                RefreshPanel();
            };
            menu.Items.Add(item);
        }
        menu.PlacementTarget = panel;
        menu.Placement = PlacementMode.MousePoint;
        menu.IsOpen = true;
    }

    /// <summary>The answer to a move order: where to, how many, when the slowest arrives and the least fuel it will have.</summary>
    static string Ordered(Campaign c, List<SacredDefence.Unit> sent, int zone, int asked, string refused)
    {
        var text = $"TO {c.Theatre.Zones[zone]}   {sent.Count}/{asked}   ETA {Hours(sent.Max(u => HoursTo(c, u)))}";
        double least = LeastFuelOnArrival(c, sent, u => HoursTo(c, u));
        if (!double.IsNaN(least)) text += $"   FUEL ON ARRIVAL {Math.Max(0, least):P0}";
        return refused != null ? text + "   " + refused : text;
    }

    /// <summary>Puts back the units selected in the card after the panel is drawn again.</summary>
    static void RestoreCardSelection()
    {
        if (cardList == null) return;
        restoring = true;
        try
        {
            cardList.SelectedItems.Clear();
            foreach (var item in cardList.Items)
                if (item is MapPanel.UnitRow row && MapPanel.Model.Picked.Contains(row.Id)) cardList.SelectedItems.Add(item);
        }
        finally { restoring = false; }
    }

    static ListBox cardList;
    static bool restoring;

    static void OnCardSelection(object sender, SelectionChangedEventArgs e)
    {
        if (restoring || cardList == null) return;
        MapPanel.Model.Picked.Clear();
        foreach (var item in cardList.SelectedItems)
            if (item is MapPanel.UnitRow row) MapPanel.Model.Picked.Add(row.Id);
        hoverZone = -1;
    }

    static UIElement clock;

    /// <summary>Shows the game's time panel while the war runs on its clock, and hides it in peace.</summary>
    internal static void ShowClock(bool show)
    {
        if (clock != null) clock.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        RefreshPanel();
    }

    /// <summary>
    /// Sets the game's campaign date to the campaign's own time, so its time panel shows it. The game's date setter keeps
    /// the old day, so the day is set on its own.
    /// </summary>
    internal static void SetDate(Campaign c, double seconds)
    {
        if (!Singleton<CampaignEnvironment>.InstanceExists()) return;
        var env = Singleton<CampaignEnvironment>.Instance;
        var start = new DateTime(MapClock.FirstYear + c.Month / 12, c.Month % 12 + 1, 1);
        var now = c.Phase == Phase.Peace ? start : start.AddMinutes(c.WarMinute).AddSeconds(seconds);
        env.Year = now.Year;
        env.Month = now.Month;
        env.Day = now.Day;
        env.Hour = now.Hour;
        env.Minutes = now.Minute;
        env.Seconds = now.Second;
    }

    /// <summary>A battle stopped the clock: the battles drawer opens.</summary>
    internal static void BattlesWaiting()
    {
        Sync();
        panelModel?.OpenBattles();
    }

    /// <summary>
    /// The game's clock and time controls. They are hidden in peace, which moves a month at a time from the NEXT button,
    /// and shown in war, which runs on them. MapClock shows them.
    /// </summary>
    static void HideClock()
    {
        if (!(CampaignView.Instance?.Content is Grid grid)) return;
        object timeCompression = Singleton<CampaignViewModel>.Instance.TimeCompression;
        clock = grid.Children.OfType<ContentControl>().FirstOrDefault(c =>
            c.Content != null && (ReferenceEquals(c.Content, timeCompression) || c.Content.GetType().Name.Contains("TimeCompression")));
        if (clock == null) Entry.Log.LogWarning("Campaign map: the game's clock was not found, so it still shows.");
        else clock.Visibility = Visibility.Collapsed;
    }

    static void AddPanel()
    {
        if (!(CampaignView.Instance?.Content is Grid grid)) throw new InvalidOperationException("The campaign screen's layout is not a grid.");
        panelModel = new MapPanel.Model();
        panel = Views.Load("MapPanel.xaml");
        panel.DataContext = panelModel;
        cardList = panel.FindName("CardList") as ListBox;
        if (cardList != null) cardList.SelectionChanged += OnCardSelection;
        else Entry.Log.LogWarning("Campaign map: the card's unit list was not found.");
        MapPanel.Model.AfterRefresh = RestoreCardSelection;
        Grid.SetRow(panel, 0);
        Grid.SetColumnSpan(panel, 2);
        grid.Children.Insert(Math.Min(1, grid.Children.Count), panel);
    }

    internal static void Say(string text) => panelModel?.Show(text);

    internal static void RefreshPanel() => panelModel?.Refresh();

    internal static void ExpireMessage() => panelModel?.ExpireMessage();

    /// <summary>Back to the main menu: our parts off the map, the scene unloaded, the game's campaign path put back.</summary>
    internal static AsyncOperation Close()
    {
        if (!Active) return null;
        Session.SaveIfDirty(now: true);
        Active = false;
        Part("the selection", () => Singleton<CampaignViewModel>.Instance.PropertyChanged -= OnViewChanged);
        foreach (var f in forces) if (f.Drawn != null) Part("a force", () => Singleton<CampaignMain>.Instance?.GroupsToRemove.Add(f.Drawn));
        forces.Clear();
        foreach (var p in places) Part("a place", () => Singleton<CampaignMain>.Instance?.Cities.Remove(p));
        places.Clear();
        outlines.Clear();
        fuelRing = null;
        routeLines.Clear();
        destinationMarks.Clear();
        previewLine = null;
        previewMark = null;
        cardList = null;
        MapPanel.Model.AfterRefresh = null;
        Part("the panel", () =>
        {
            if (panel != null && CampaignView.Instance?.Content is Grid grid) grid.Children.Remove(panel);
            panel = null;
        });
        Part("the game's clock", () =>
        {
            if (clock != null) clock.Visibility = Visibility.Visible;
            clock = null;
        });
        Part("the zone", () =>
        {
            var map = Singleton<CampaignViewModel>.Instance?.Map?.Map;
            if (zoneLayer != null) map?.ForegroundElements.Remove(zoneLayer);
            zoneLayer = null;
        });
        if (sceneBefore.IsValid() && sceneBefore.isLoaded)
        {
            if (Singleton<ResourceLoader>.InstanceExists() && Singleton<ResourceLoader>.Instance.transform.parent == null)
                SceneManager.MoveGameObjectToScene(Singleton<ResourceLoader>.Instance.gameObject, sceneBefore);
            SceneManager.SetActiveScene(sceneBefore);
        }
        AsyncOperation unload = null;
        Part("the scene", () => unload = SceneManager.UnloadSceneAsync(CampaignScene));
        if (pathKept)
        {
            Part("the game's campaign path", () => SaveLoadManager.SetGlobalCampaignSaveFilePath(gameCampaignPath));
            pathKept = false;
        }
        Singleton<MenuSystemViewModel>.Instance.CurrentWindow = new MainMenuView();
        Entry.Log.LogInfo("Campaign map closed.");
        return unload;
    }

    /// <summary>
    /// Opens the tactical view, for a waiting battle or for none (0). A mission loads only from the main menu, so the map closes first, and the
    /// battle starts once its scene has gone. The map opens again after the battle, or at once if it never starts.
    /// </summary>
    internal static void Fight(int battle)
    {
        var unload = Close();
        BattleWatcher.Instance.StartCoroutine(FightWhenClosed(unload, battle));
    }

    static IEnumerator FightWhenClosed(AsyncOperation unload, int battle)
    {
        while (unload != null && !unload.isDone) yield return null;
        yield return null;
        try
        {
            BattleMission.Launch(Session.Commands.Campaign, battle);
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Battle launch failed: {e}");
            openingMessage = $"The tactical view could not open: {e.Message}";
        }
        if (BattleWatcher.Plan == null) Open();
    }

}

/// <summary>
/// Right-click on our campaign map. Without this the game's own handler would route the selected group along sea
/// links, and ours has none. Only while our map is open; otherwise the game, or another mod, handles it.
/// </summary>
[HarmonyPatch(typeof(CampaignViewModel.CampaignDefaultInteractionState), nameof(CampaignViewModel.CampaignDefaultInteractionState.MouseAction))]
static class MapRightClick
{
    static bool rightHeld;

    static bool Prefix(CampaignViewModel.CampaignDefaultInteractionState __instance, object v, RoutedEventArgs args, GeoPosition mousePosition, ref HitTestResultBehavior __result)
    {
        if (!MapSession.Active) return true;
        try
        {
            if (!(args is MouseEventArgs mouse)) return true;
            bool pressed = mouse.RightButton == MouseButtonState.Pressed;
            if (!pressed)
            {
                rightHeld = false;
                if (args.RoutedEvent == UIElement.PreviewMouseMoveEvent || args.RoutedEvent == UIElement.MouseMoveEvent) MapSession.Hover(mousePosition);
                return true;
            }
            // The game's own handler would route the selected group along sea links, which ours has none of. Only the
            // first event of a press gives an order: a held button sends moves and repeats.
            if (!rightHeld)
            {
                rightHeld = true;
                MapSession.OrderTo(__instance.ViewModel?.SelectedGroup, v, mousePosition);
            }
            __result = HitTestResultBehavior.Stop;
            return false;
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Campaign map right-click: {e}");
            return true;
        }
    }
}
