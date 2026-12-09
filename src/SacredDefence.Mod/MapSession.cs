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
    static MapPolyline previewLine;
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
        Part("the globe", UseGlobe);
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


    // ---------- Globe ----------

    static MapInstance globe;
    static MapProjection flatProjection;
    static List<object> flatLayers;

    /// <summary>
    /// Shows the campaign map as the game's 3D globe, the same map the Tactical View uses, with the player's own
    /// Tactical map theme and the game's terrain. The game's campaign map is flat by default; the flat tiles are kept
    /// aside and put back when the map closes.
    /// </summary>
    static void UseGlobe()
    {
        var map = Singleton<CampaignViewModel>.Instance.Map.Map;
        if (map.Instance != null) return;
        flatProjection = map.Projection;
        flatLayers = map.BackgroundElements.OfType<MapTileLayer>().Cast<object>().ToList();
        foreach (var layer in flatLayers) map.BackgroundElements.Remove(layer);
        map.Projection = new OrthographicProjection();
        var palette = new SeaPower.LiveMap.MapPalette(SeaPower.LiveMap.MapThemeSettings.Shared("Tactical"));
        var options = new MapInstance.Options
        {
            Name = "SacredDefence",
            HostActive = () => Active && CampaignView.Instance != null && CampaignView.Instance.IsVisible,
        };
        try { globe = new MapInstance(in options, map, new MapRegistry(), new MapTerrainBackground(palette), new MapGeometryOverlay(palette)); }
        catch
        {
            DropGlobe();
            throw;
        }
    }

    static void DropGlobe()
    {
        var map = Singleton<CampaignViewModel>.InstanceExists() ? Singleton<CampaignViewModel>.Instance.Map?.Map : null;
        var was = globe;
        globe = null;
        was?.Dispose();
        if (map != null && flatProjection != null)
        {
            map.Projection = flatProjection;
            foreach (var layer in flatLayers ?? new List<object>()) map.BackgroundElements.Insert(0, layer);
        }
        flatProjection = null;
        flatLayers = null;
    }

    /// <summary>Shown in the bar once the map is open, as after a battle.</summary>
    internal static string openingMessage;

    // ---------- Selection ----------

    internal enum SelKind { None, Units, Flight, Zone, Port }

    /// <summary>What is selected: some of the player's units, a flight, a patrol zone or a port. The game's map selects one
    /// marker at a time; this holds as many units as the player chose, from the map and the fleet list.</summary>
    internal sealed class Selection
    {
        public SelKind Kind;
        public List<int> Units = new List<int>();
        public int Flight;
        public int ZoneId;
        public int Port = -1;
    }

    internal static Selection Sel = new Selection();

    /// <summary>True while the map's own selection is being set from here, so the change is not taken as a click.</summary>
    static bool muting;

    /// <summary>When the markers were last drawn again.</summary>
    static float syncedAt;

    static bool Ctrl => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
    static bool Shift => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

    static void OnViewChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (!Active || muting || e.PropertyName != "SelectedGroup") return;
        Part("the selection", () =>
        {
            var force = Clicked();
            // The map drops its selection while markers are drawn again; only a click on open sea clears ours.
            if (force == null && Time.realtimeSinceStartup - syncedAt < 1f) return;
            if (force == null || force.Enemy)
            {
                if (!Ctrl) SetSelection(new Selection(), false);
                return;
            }
            if (force.Flight != null)
            {
                SetSelection(new Selection { Kind = SelKind.Flight, Flight = force.Flight.Id, Units = new List<int>(force.Units) }, false);
                return;
            }
            if (Ctrl && Sel.Kind == SelKind.Units)
            {
                Toggle(force);
                return;
            }
            SetSelection(new Selection { Kind = SelKind.Units, Units = new List<int>(force.Units) }, false);
        });
    }

    /// <summary>Adds a marker's units to the selection, or takes them out if all are in it already.</summary>
    static void Toggle(Force force)
    {
        if (force == null || force.Enemy || force.Flight != null) return;
        var units = Sel.Kind == SelKind.Units ? new List<int>(Sel.Units) : new List<int>();
        if (force.Units.All(units.Contains)) units.RemoveAll(force.Units.Contains);
        else units.AddRange(force.Units.Where(id => !units.Contains(id)));
        SetSelection(units.Count == 0 ? new Selection() : new Selection { Kind = SelKind.Units, Units = units }, true);
    }

    /// <summary>The marker the game's map has selected, if it is one drawn here.</summary>
    static Force Clicked()
    {
        var selected = Singleton<CampaignViewModel>.InstanceExists() ? Singleton<CampaignViewModel>.Instance.SelectedGroup : null;
        return selected == null ? null : forces.FirstOrDefault(f => ReferenceEquals(f.Drawn, selected));
    }

    /// <summary>Makes a selection, marks it on the map, and shows its card. The map's own selection follows it, so its
    /// marker is highlighted as the game highlights one.</summary>
    static void SetSelection(Selection sel, bool syncMap)
    {
        Sel = sel;
        if (syncMap) MatchMap();
        panelModel?.SelectionChanged();
        ShowSelection();
    }

    static void MatchMap()
    {
        if (!Singleton<CampaignViewModel>.InstanceExists()) return;
        var ids = SelectedIds();
        var marker = Sel.Kind == SelKind.Flight ? forces.FirstOrDefault(f => f.Flight?.Id == Sel.Flight)
            : forces.FirstOrDefault(f => !f.Enemy && f.Units.Any(ids.Contains));
        muting = true;
        try { Singleton<CampaignViewModel>.Instance.SelectedGroup = marker?.Drawn; }
        catch (Exception e) { Entry.Log.LogWarning($"Campaign map, the selection: {e.Message}"); }
        finally { muting = false; }
    }

    internal static void SelectUnits(IEnumerable<int> ids, bool add)
    {
        var list = add && Sel.Kind == SelKind.Units ? new List<int>(Sel.Units) : new List<int>();
        var adding = ids.ToList();
        if (add && adding.All(list.Contains)) list.RemoveAll(adding.Contains);
        else list.AddRange(adding.Where(id => !list.Contains(id)));
        SetSelection(list.Count == 0 ? new Selection() : new Selection { Kind = SelKind.Units, Units = list }, true);
    }

    internal static void SelectPort(int zone) => SetSelection(new Selection { Kind = SelKind.Port, Port = zone }, true);

    internal static void SelectZone(int id) => SetSelection(new Selection { Kind = SelKind.Zone, ZoneId = id }, true);

    internal static void ClearSelection() => SetSelection(new Selection(), true);

    /// <summary>Every unit of the player's: for Ctrl+A.</summary>
    internal static void SelectAll()
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        SelectUnits(c.Player.Afloat.Where(Campaign.Groupable).Select(u => u.Id), false);
    }

    /// <summary>The ids of the units selected, for the fleet list's highlights.</summary>
    internal static HashSet<int> SelectedIds() =>
        Sel.Kind == SelKind.Units || Sel.Kind == SelKind.Flight ? new HashSet<int>(Sel.Units) : new HashSet<int>();

    /// <summary>The units the selection stands for. A port stands for the ships and aircraft in it.</summary>
    internal static List<SacredDefence.Unit> SelectedUnits(Campaign c)
    {
        switch (Sel.Kind)
        {
            case SelKind.Units:
            case SelKind.Flight:
                return Sel.Units.Select(id => c.Player.Afloat.FirstOrDefault(u => u.Id == id)).Where(u => u != null).ToList();
            case SelKind.Port:
                return c.Player.Afloat.Where(u => u.Zone == Sel.Port && (Campaign.Groupable(u) || u.Item.IsAircraft && u.CarrierId == 0 && u.Flight == null)).ToList();
            default:
                return new List<SacredDefence.Unit>();
        }
    }

    /// <summary>The units an order goes to: those picked in the card, or the whole selection. A port's units take orders
    /// only once picked.</summary>
    static List<SacredDefence.Unit> Targets(Campaign c)
    {
        var all = SelectedUnits(c);
        var picked = all.Where(u => MapPanel.Model.Picked.Contains(u.Id)).ToList();
        if (picked.Count > 0) return picked;
        return Sel.Kind == SelKind.Port ? new List<SacredDefence.Unit>() : all;
    }

    /// <summary>The group these units make up whole, or 0.</summary>
    internal static int WholeGroup(Campaign c, List<SacredDefence.Unit> units)
    {
        if (units.Count == 0) return 0;
        int g = units[0].Group;
        if (g <= 0 || !c.Player.GroupNames.ContainsKey(g) || units.Any(u => u.Group != g)) return 0;
        return c.Player.Afloat.Count(u => u.Group == g) == units.Count ? g : 0;
    }

    /// <summary>Drops from the selection whatever has gone: sunk units, a landed flight, a deleted zone.</summary>
    static void PruneSelection(Campaign c)
    {
        switch (Sel.Kind)
        {
            case SelKind.Units:
                Sel.Units.RemoveAll(id => !c.Player.Afloat.Any(u => u.Id == id));
                if (Sel.Units.Count == 0) Sel = new Selection();
                break;
            case SelKind.Flight:
                if (!c.Flights.Any(f => f.Id == Sel.Flight && f.Side == c.Player)) Sel = new Selection();
                break;
            case SelKind.Zone:
                if (c.ZoneById(Sel.ZoneId) == null) Sel = new Selection();
                break;
        }
    }

    // ---------- Forces on the map ----------

    /// <summary>What a marker on the map stands for: a group in one sector, a ship on its own, a flight, or enemy contacts.</summary>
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
        public string Label;
        public GroupOfUnits Drawn;

        /// <summary>Who it is: the same key means the same marker, which can be moved rather than drawn again.</summary>
        public string Key => $"{(Enemy ? "e" : "p")}{Group}/{Zone}/{Flight?.Id ?? 0}/{Label}/{string.Join(",", Units)}";
    }

    static ZoneShape[] zones;
    static readonly List<Force> forces = new List<Force>();
    /// <summary>The keys of the forces the map was last drawn for, including any that could not be drawn.</summary>
    static List<string> drawnKeys = new List<string>();
    static readonly List<CampaignCity> places = new List<CampaignCity>();
    /// <summary>What a click on one of our places opens.</summary>
    static readonly Dictionary<CampaignCity, Action> placeActions = new Dictionary<CampaignCity, Action>();
    static readonly List<MapPolygon> outlines = new List<MapPolygon>();
    /// <summary>The sectors of each patrol zone, filled in its type's colour.</summary>
    static readonly List<MapPolygon> zoneFills = new List<MapPolygon>();
    /// <summary>Rings round each selected marker.</summary>
    static readonly List<MapPolygon> selectRings = new List<MapPolygon>();
    /// <summary>The box drawn with Ctrl and the left button.</summary>
    static MapPolygon box;

    /// <summary>Moves the map to a zone, as when a log entry or a battle is shown.</summary>
    internal static void Centre(int zone)
    {
        if (zones == null || zone < 0 || zone >= zones.Length) return;
        Part("the map centre", () => Singleton<CampaignViewModel>.Instance.Map.Map.Center = zones[zone].Base ?? zones[zone].Anchor);
    }

    /// <summary>Moves the map to the marker of one of these units.</summary>
    internal static void CentreOn(IEnumerable<int> ids)
    {
        var list = ids.ToList();
        var force = forces.FirstOrDefault(f => !f.Enemy && f.Units.Any(list.Contains));
        if (force?.Drawn != null)
        {
            Part("the map centre", () => Singleton<CampaignViewModel>.Instance.Map.Map.Center = force.Drawn.GroupLocation);
            return;
        }
        var u = Session.Commands.Campaign.Player.Afloat.FirstOrDefault(x => list.Contains(x.Id));
        if (u != null) Centre(u.Zone);
    }

    /// <summary>Hours until a ship reaches its ordered place at cruising speed, along its route.</summary>
    internal static double HoursTo(Campaign c, SacredDefence.Unit u)
    {
        var path = c.PathOf(u);
        if (path.Count == 0) return c.Theatre.DaysBetween(u.Zone, u.Destination) * 24.0;
        return HoursAlong(c, u, path);
    }

    /// <summary>Where a unit's marker is, or where the unit is.</summary>
    static GeoPosition MarkerOf(Campaign c, SacredDefence.Unit u)
    {
        var force = forces.FirstOrDefault(f => !f.Enemy && f.Units.Contains(u.Id));
        if (force?.Drawn != null) return force.Drawn.GroupLocation;
        return c.Theatre.Place != null ? Geo(c, u.X, u.Y) : zones[u.Zone].Base ?? zones[u.Zone].Anchor;
    }

    /// <summary>Rings the selection with the fuel range of its shortest-legged ship, in war.</summary>
    static void ShowFuelRing(Campaign c)
    {
        if (fuelRing == null) return;
        fuelRing.Visibility = Visibility.Collapsed;
        if (!c.AtWar) return;
        var ships = SelectedUnits(c).Where(u => !u.Item.IsAircraft && !double.IsNaN(Campaign.RangeNm(u))).ToList();
        if (ships.Count == 0 || Sel.Kind == SelKind.Port) return;
        var shortest = ships.OrderBy(Campaign.RangeNm).First();
        float nm = (float)Math.Max(0, Campaign.RangeNm(shortest));
        var centre = MarkerOf(c, shortest);
        fuelRing.Locations = Enumerable.Range(0, 73).Select(i => centre.GeoOffsetByDistanceOnHeading(nm, i * 5f)).ToArray();
        fuelRing.Visibility = Visibility.Visible;
    }

    /// <summary>The selection's rings, fuel ring and routes, and the patrol zones' fills.</summary>
    static void ShowSelection()
    {
        var c = Session.Commands?.Campaign;
        if (c == null || zones == null) return;
        Part("the selection rings", () => ShowRings(c));
        Part("the fuel ring", () => ShowFuelRing(c));
        Part("the routes", () => ShowRoutes(c));
        Part("the patrol zones", () => FillZones(c));
        ClearPreview();
    }

    static void ShowRings(Campaign c)
    {
        foreach (var r in selectRings) r.Visibility = Visibility.Collapsed;
        var ids = SelectedIds();
        var marked = Sel.Kind == SelKind.Flight ? forces.Where(f => f.Flight?.Id == Sel.Flight).ToList()
            : forces.Where(f => !f.Enemy && f.Flight == null && f.Units.Any(ids.Contains)).ToList();
        for (int i = 0; i < marked.Count && marked[i].Drawn != null; i++)
        {
            if (i >= selectRings.Count)
            {
                var ring = NewMark(SelectEdge);
                if (zoneLayer is MapControl.MapPanel layer) layer.Children.Add(ring);
                selectRings.Add(ring);
            }
            selectRings[i].Locations = Ring(marked[i].Drawn.GroupLocation, 5f);
            selectRings[i].Visibility = Visibility.Visible;
        }
    }

    static readonly Brush RouteEdge = Solid(220, 215, 215, 215), PreviewEdge = Solid(230, 213, 168, 118), SelectEdge = Solid(230, 255, 255, 255);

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
    /// Draws the route each selected ship will follow, with its stops, and rings where it ends. A flight shows the line
    /// to where it is heading. The destination's outline is drawn bold.
    /// </summary>
    static void ShowRoutes(Campaign c)
    {
        foreach (var l in routeLines) l.Visibility = Visibility.Collapsed;
        routeMarks.Clear();
        if (outlines.Count > 0) ColourZones(c);
        if (c.Theatre.Place == null) return;
        var routes = new List<(List<GeoPosition> points, int zone, List<(int at, string time)> stops)>();
        if (Sel.Kind == SelKind.Flight)
        {
            var f = c.Flights.FirstOrDefault(x => x.Id == Sel.Flight);
            var marker = forces.FirstOrDefault(x => x.Flight == f);
            if (f != null && marker?.Drawn != null)
            {
                var (hx, hy) = c.Heading(f);
                routes.Add((new List<GeoPosition> { marker.Drawn.GroupLocation, Geo(c, hx, hy) }, f.Target, new List<(int, string)> { (1, null) }));
            }
        }
        else if (Sel.Kind == SelKind.Units)
            foreach (var g in SelectedUnits(c).Where(u => !u.Item.IsAircraft && !u.Item.IsShore).GroupBy(u => (u.Destination, Math.Round(u.GoX, 1), Math.Round(u.GoY, 1), u.Route.Count)))
            {
                var lead = g.OrderByDescending(u => u.Item.Price).First();
                var (path, ends) = c.PathAndStops(lead);
                if (path.Count == 0) continue;
                var points = new List<GeoPosition> { Geo(c, lead.X, lead.Y) };
                points.AddRange(path.Select(p => Geo(c, p.x, p.y)));
                // Each stop's time is when the slowest of the ships there arrives.
                var slowest = g.OrderBy(u => Campaign.CruiseKnots(u)).First();
                var stops = ends.Select(e => (e + 1, MapPanel.Arrival(c, HoursAlong(c, slowest, path.Take(e + 1).ToList())))).ToList();
                routes.Add((points, lead.Route.Count > 0 ? lead.Route[^1].zone : lead.Destination, stops));
            }
        for (int i = 0; i < routes.Count && i < routeLines.Count; i++)
        {
            var (points, zone, stops) = routes[i];
            routeLines[i].Locations = points.ToArray();
            routeLines[i].Visibility = Visibility.Visible;
            foreach (var (at, time) in stops) routeMarks.Add(points[Math.Min(at, points.Count - 1)], time, RouteEdge);
            if (zone >= 0 && zone < outlines.Count)
            {
                outlines[zone].Stroke = RouteEdge;
                outlines[zone].StrokeThickness = 2.5f;
            }
        }
    }

    // ---------- Patrol zones on the map ----------

    /// <summary>A patrol zone being drawn or changed: its sectors are clicked on the map.</summary>
    internal sealed class Edit
    {
        public int Id;
        public ZoneType Type;
        public List<int> Sectors;
    }

    internal static Edit Editing;

    internal static void BeginEdit(int id, ZoneType type, List<int> sectors)
    {
        Editing = new Edit { Id = id, Type = type, Sectors = sectors };
        var c = Session.Commands?.Campaign;
        if (c != null) Part("the patrol zones", () => FillZones(c));
        RefreshPanel();
    }

    static void ToggleSector(int zone)
    {
        if (Editing == null || zone < 0) return;
        if (!Editing.Sectors.Remove(zone)) Editing.Sectors.Add(zone);
        Part("the patrol zones", () => FillZones(Session.Commands.Campaign));
        RefreshPanel();
    }

    internal static void FinishEdit()
    {
        var e = Editing;
        if (e == null) return;
        Editing = null;
        panelModel?.SaveZone(e.Id, e.Type, e.Sectors);
        Part("the patrol zones", () => FillZones(Session.Commands.Campaign));
        RefreshPanel();
    }

    internal static void CancelEdit()
    {
        if (Editing == null) return;
        Editing = null;
        Part("the patrol zones", () => FillZones(Session.Commands.Campaign));
        RefreshPanel();
    }

    /// <summary>The colours of the patrol zone types: air blue, sea patrol green, anti-surface orange, minefield violet.</summary>
    static (Brush edge, Brush fill) ZoneColours(ZoneType t) => t switch
    {
        ZoneType.CombatAirPatrol => (CapEdge, CapFill),
        ZoneType.MaritimePatrol => (PatrolEdge, PatrolFill),
        ZoneType.AntiSurface => (StrikeEdge, StrikeFill),
        _ => (MineEdge, MineFill),
    };

    /// <summary>Fills each patrol zone's sectors with its type's colour and a dashed edge. A zone being drawn is filled
    /// brighter, and the zone selected has a solid edge.</summary>
    static void FillZones(Campaign c)
    {
        if (!(zoneLayer is MapControl.MapPanel layer)) return;
        var shown = new List<(int sector, Brush edge, Brush fill, bool bold)>();
        foreach (var z in c.Player.PatrolZones)
        {
            if (Editing != null && Editing.Id == z.Id) continue;
            var (edge, fill) = ZoneColours(z.Type);
            bool selected = Sel.Kind == SelKind.Zone && Sel.ZoneId == z.Id;
            foreach (int s in c.SectorsOf(z)) shown.Add((s, edge, fill, selected));
        }
        if (Editing != null)
        {
            var (edge, _) = ZoneColours(Editing.Type);
            foreach (int s in Editing.Sectors) shown.Add((s, edge, EditFill, true));
        }
        for (int i = 0; i < shown.Count; i++)
        {
            if (i >= zoneFills.Count)
            {
                var poly = new MapPolygon { StrokeThickness = 1.5f, IsHitTestVisible = false, StrokeDashArray = "5,3" };
                Bind(poly);
                // Under the routes and rings, over the sector outlines.
                layer.Children.Insert(Math.Min(outlines.Count, layer.Children.Count), poly);
                zoneFills.Add(poly);
            }
            var (sector, e, f, bold) = shown[i];
            if (sector < 0 || sector >= zones.Length) continue;
            var p = zoneFills[i];
            p.Locations = zones[sector].Outline;
            p.Stroke = e;
            p.Fill = f;
            p.StrokeThickness = bold ? 2.5f : 1.5f;
            p.Visibility = Visibility.Visible;
        }
        for (int i = shown.Count; i < zoneFills.Count; i++) zoneFills[i].Visibility = Visibility.Collapsed;
    }

    // ---------- Pointer ----------

    static int hoverZone = -1;
    static bool hoverVia;
    static double hoverX = double.NaN, hoverY = double.NaN;
    /// <summary>The port under the pointer while ships are selected, drawn bold as a target.</summary>
    static int portUnder = -1;

    /// <summary>
    /// While ships are selected, the pointer previews an order: the route to the point under it, and in the card the
    /// arrival time and the least fuel on arrival. Aircraft show whether the point is in their radius.
    /// </summary>
    internal static void Hover(GeoPosition at)
    {
        int zone = zones == null ? -1 : Geography.ZoneAt(zones, at);
        bool via = Shift;
        var c = Session.Commands.Campaign;
        // On a real map the preview goes to the point under the pointer, as the order does; it is worked out again once
        // the pointer has moved a km.
        var (px, py) = c.Theatre.Place != null ? c.Theatre.KmOf(at._latitude, at._longitude) : (double.NaN, double.NaN);
        if (!double.IsNaN(px) && zone >= 0 && c.FriendlyPort(c.Player, zone)) (px, py) = c.Theatre.Middle(zone);
        bool near = double.IsNaN(px) || Math.Abs(px - hoverX) + Math.Abs(py - hoverY) < 1;
        if (zone == hoverZone && via == hoverVia && near) return;
        hoverZone = zone;
        hoverVia = via;
        (hoverX, hoverY) = (px, py);
        if (zone < 0 || Editing != null || Sel.Kind != SelKind.Units && Sel.Kind != SelKind.Port || c.Theatre.Place == null || previewLine == null) { ClearPreview(); return; }
        var units = Targets(c);
        var ships = units.Where(u => Campaign.Groupable(u)).ToList();
        if (ships.Count == 0)
        {
            var planes = units.Where(u => u.Item.IsAircraft).ToList();
            if (planes.Count == 0) { ClearPreview(); return; }
            var p0 = planes[0];
            double km = Math.Sqrt(Math.Pow(c.Theatre.Areas[zone].X - p0.X, 2) + Math.Pow(c.Theatre.Areas[zone].Y - p0.Y, 2));
            double radius = planes.Min(u => u.Item.RadiusKm);
            DrawPreview(new List<GeoPosition> { MarkerOf(c, p0), Geo(c, c.Theatre.Areas[zone].X, c.Theatre.Areas[zone].Y) });
            var (_, reach, baseKm, outHours) = c.StrikePreview(planes, zone);
            panelModel?.SetPreview($"{c.Theatre.Zones[zone]}   {(double.IsNaN(baseKm) ? km : baseKm):N0} km   {reach}/{planes.Count} IN REACH"
                                   + (double.IsNaN(outHours) ? "" : $"   {MapPanel.Hours(outHours)} OUT"));
            return;
        }
        // With Shift, the stop goes after the route already given, so the preview starts where that route ends.
        List<(double x, double y)> PathFor(SacredDefence.Unit u) => via ? c.PathWithStop(u, zone, px, py) : c.PathToPoint(u, px, py);
        var lead = ships.OrderByDescending(u => u.Item.Price).First();
        var path = PathFor(lead);
        if (path.Count == 0 && lead.Zone != zone) { panelModel?.SetPreview($"{c.Theatre.Zones[zone]}   NO ROUTE"); HidePreviewLine(); return; }
        double hours = ships.Max(u => HoursAlong(c, u, PathFor(u)));
        var points = new List<GeoPosition> { Geo(c, lead.X, lead.Y) };
        points.AddRange(path.Select(p => Geo(c, p.x, p.y)));
        DrawPreview(points, MapPanel.Arrival(c, hours));
        var text = $"{(via ? "STOP " : "")}{c.Theatre.Zones[zone]}   ETA {MapPanel.Arrival(c, hours)}";
        double least = LeastFuelOnArrival(c, ships, u => HoursAlong(c, u, PathFor(u)));
        if (!double.IsNaN(least)) text += $"   FUEL ON ARRIVAL {Math.Max(0, least):P0}";
        // A friendly port under the pointer is drawn bold, with what it can do for the ships.
        if (c.FriendlyPort(c.Player, zone))
        {
            text += zone == c.Theatre.DefenderPort ? "   HOME PORT: FUEL, ARMS, ALL REPAIRS" : "   PORT: FUEL, ARMS, LIGHT REPAIRS";
            portUnder = zone;
        }
        else portUnder = -1;
        Part("the zone colours", () => ColourZones(c));
        panelModel?.SetPreview(text);
    }

    static void DrawPreview(List<GeoPosition> points, string time = null)
    {
        previewLine.Locations = points.ToArray();
        previewLine.Visibility = Visibility.Visible;
        previewMarks.Clear();
        previewMarks.Add(points[points.Count - 1], time, PreviewEdge);
    }

    static void HidePreviewLine()
    {
        if (previewLine != null) previewLine.Visibility = Visibility.Collapsed;
        previewMarks.Clear();
    }

    /// <summary>
    /// The game's waypoints on a route: a small square at each stop with the arrival time beside it in small red type, as
    /// the Tactical View draws them. Kept and reused, as they are drawn again on every refresh.
    /// </summary>
    sealed class Waypoints
    {
        readonly List<(Border box, TextBlock time)> made = new List<(Border, TextBlock)>();
        int used;

        public void Add(GeoPosition at, string time, Brush fill)
        {
            if (!(zoneLayer is MapControl.MapPanel layer)) return;
            if (used == made.Count)
            {
                var box = new Border { Width = 7.5f, Height = 7.5f, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                var label = new TextBlock { FontSize = 10f, Foreground = WaypointTime, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(7, 0, 0, 0) };
                layer.Children.Add(box);
                layer.Children.Add(label);
                made.Add((box, label));
            }
            var (b, t) = made[used++];
            var location = new Location(at._latitude, at._longitude);
            b.Background = fill;
            MapControl.MapPanel.SetLocation(b, location);
            b.Visibility = Visibility.Visible;
            t.Text = time ?? "";
            MapControl.MapPanel.SetLocation(t, location);
            t.Visibility = string.IsNullOrEmpty(time) ? Visibility.Collapsed : Visibility.Visible;
        }

        public void Clear()
        {
            foreach (var (b, t) in made)
            {
                b.Visibility = Visibility.Collapsed;
                t.Visibility = Visibility.Collapsed;
            }
            used = 0;
        }

        /// <summary>Forgets the squares, for a map that is closing.</summary>
        public void Drop()
        {
            made.Clear();
            used = 0;
        }
    }

    static readonly Waypoints routeMarks = new Waypoints(), previewMarks = new Waypoints();
    static readonly Brush WaypointTime = Solid(255, 255, 0, 0);

    static void ClearPreview()
    {
        hoverZone = -1;
        if (portUnder >= 0)
        {
            portUnder = -1;
            var c = Session.Commands?.Campaign;
            if (c != null && outlines.Count > 0) Part("the zone colours", () => ColourZones(c));
        }
        HidePreviewLine();
        panelModel?.SetPreview("");
    }

    /// <summary>Hours for a ship to reach an area at cruising speed: for the hint while dragging.</summary>
    internal static double HoursAlongTo(Campaign c, SacredDefence.Unit u, int zone) => HoursAlong(c, u, c.PathTo(u, zone));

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

    /// <summary>The patrol zones these units can be assigned to: aircraft to any but a minefield, ships to a patrol or
    /// anti-surface zone, and minelayers to a minefield too.</summary>
    internal static List<PatrolZone> AssignableZones(Campaign c, List<SacredDefence.Unit> units)
    {
        bool planes = units.All(u => u.Item.IsAircraft);
        bool layers = units.All(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft);
        return c.Player.PatrolZones.Where(z => planes ? z.Type != ZoneType.Minefield
            : z.Type == ZoneType.MaritimePatrol || z.Type == ZoneType.AntiSurface || layers && z.Type == ZoneType.Minefield).ToList();
    }

    // ---------- Left button: sectors and the box ----------

    static GeoPosition boxStart;
    static object boxTarget;
    static bool boxing, boxMoved;

    /// <summary>A left press on the map. While a patrol zone is drawn it adds or removes the sector. With Ctrl it starts
    /// a box. True if the press is taken here.</summary>
    internal static bool LeftDown(object target, GeoPosition at)
    {
        // A place of ours opens with one click: the home port, its airfield, a shore site or a patrol zone's name.
        if (!Ctrl && target is CampaignCity city && placeActions.TryGetValue(city, out var open))
        {
            Part("a place", () => open());
            return true;
        }
        if (Editing != null)
        {
            ToggleSector(zones == null ? -1 : Geography.ZoneAt(zones, at));
            return true;
        }
        if (!Ctrl) return false;
        boxing = true;
        boxMoved = false;
        boxStart = at;
        boxTarget = target;
        return true;
    }

    /// <summary>The pointer moves with the left button held, while a box is drawn.</summary>
    internal static void BoxTo(GeoPosition at)
    {
        if (!boxing || box == null) return;
        boxMoved = Math.Abs(at._latitude - boxStart._latitude) + Math.Abs(at._longitude - boxStart._longitude) > 0.02;
        box.Locations = new[]
        {
            boxStart, new GeoPosition(boxStart._latitude, at._longitude), at, new GeoPosition(at._latitude, boxStart._longitude), boxStart,
        };
        box.Visibility = boxMoved ? Visibility.Visible : Visibility.Collapsed;
    }

    internal static bool Boxing => boxing;

    /// <summary>The left button is up: the box adds the markers inside it to the selection. A click without a drag
    /// adds or removes the marker under the pointer.</summary>
    internal static void EndBox(GeoPosition at)
    {
        if (!boxing) return;
        boxing = false;
        if (box != null) box.Visibility = Visibility.Collapsed;
        if (!boxMoved)
        {
            Toggle(forces.FirstOrDefault(f => ReferenceEquals(f.Drawn, boxTarget)));
            return;
        }
        double top = Math.Max(at._latitude, boxStart._latitude), bottom = Math.Min(at._latitude, boxStart._latitude);
        double right = Math.Max(at._longitude, boxStart._longitude), left = Math.Min(at._longitude, boxStart._longitude);
        var inside = forces.Where(f => !f.Enemy && f.Flight == null && f.Drawn != null
                                       && f.Drawn.GroupLocation._latitude <= top && f.Drawn.GroupLocation._latitude >= bottom
                                       && f.Drawn.GroupLocation._longitude <= right && f.Drawn.GroupLocation._longitude >= left)
            .SelectMany(f => f.Units).ToList();
        if (inside.Count > 0) SelectUnits(inside.Where(id => !SelectedIds().Contains(id)).ToList(), true);
    }

    // ---------- Drawing ----------

    static Brush Solid(byte a, byte r, byte g, byte b) => new SolidColorBrush(Noesis.Color.FromArgb(a, r, g, b));
    static readonly Brush Edge = Solid(55, 230, 230, 230), NoFill = Solid(0, 0, 0, 0);
    static readonly Brush LaneEdge = Solid(120, 255, 200, 80), LaneFill = Solid(14, 255, 200, 80);
    static readonly Brush OursEdge = Solid(200, 90, 160, 230), OursFill = Solid(22, 90, 160, 230);
    static readonly Brush TheirsEdge = Solid(200, 230, 80, 70), TheirsFill = Solid(22, 230, 80, 70);
    static readonly Brush ContestedEdge = Solid(200, 255, 200, 80), ContestedFill = Solid(22, 255, 200, 80);
    static readonly Brush CapEdge = Solid(220, 110, 190, 255), CapFill = Solid(30, 110, 190, 255);
    static readonly Brush PatrolEdge = Solid(220, 120, 210, 140), PatrolFill = Solid(30, 120, 210, 140);
    static readonly Brush StrikeEdge = Solid(220, 240, 150, 70), StrikeFill = Solid(30, 240, 150, 70);
    static readonly Brush MineEdge = Solid(220, 190, 130, 230), MineFill = Solid(30, 190, 130, 230);
    static readonly Brush EditFill = Solid(70, 255, 255, 255);

    /// <summary>Each zone as a thin outline. In war its colour says who holds it. Names are the game's own map labels.</summary>
    static void DrawZones()
    {
        outlines.Clear();
        zoneFills.Clear();
        selectRings.Clear();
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
        routeMarks.Drop();
        previewMarks.Drop();
        for (int i = 0; i < 8; i++)
        {
            routeLines.Add(NewLine(RouteEdge, null));
            layer.Children.Add(routeLines[i]);
        }
        previewLine = NewLine(PreviewEdge, "4,3");
        layer.Children.Add(previewLine);
        box = new MapPolygon { StrokeThickness = 1f, IsHitTestVisible = false, Stroke = SelectEdge, Fill = Solid(25, 255, 255, 255), Visibility = Visibility.Collapsed };
        box.StrokeDashArray = "3,3";
        Bind(box);
        layer.Children.Add(box);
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
        if (portUnder >= 0 && portUnder < outlines.Count)
        {
            outlines[portUnder].Stroke = PreviewEdge;
            outlines[portUnder].StrokeThickness = 3f;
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
    /// Draws the campaign: zone colours, patrol zones, bases, airfields, shore sites and mines as the game's own map
    /// places, and forces as the game's map groups.
    /// </summary>
    internal static void Sync()
    {
        syncedAt = Time.realtimeSinceStartup;
        var main = Singleton<CampaignMain>.Instance;
        foreach (var f in forces) if (f.Drawn != null) main.GroupsToRemove.Add(f.Drawn);
        forces.Clear();
        foreach (var p in places) main.Cities.Remove(p);
        places.Clear();
        placeActions.Clear();
        if (zones == null) return;
        var c = Session.Commands.Campaign;
        PruneSelection(c);
        FeedLog(c);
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
        MatchMap();
        Part("the selection", ShowSelection);
    }

    /// <summary>
    /// What the map shows:
    /// <list type="bullet">
    /// <item>each task force and submarine group in each sector it has ships in, with ships sailing to join it apart;</item>
    /// <item>each unassigned ship at sea on its own. In the home port, the port stands for them;</item>
    /// <item>the player's flights in the air, where they are. Aircraft on the ground show only in their base's card;</item>
    /// <item>in war, the enemy ships and submarines the player has seen in the last 6 hours, where they were last seen.</item>
    /// </list>
    /// </summary>
    static List<Force> Forces(Campaign c)
    {
        var list = new List<Force>();
        var ships = c.Player.Afloat.Where(u => Campaign.Groupable(u) && u.Zone != c.Theatre.Passage).ToList();
        bool HomeShown(int zone) => zone == c.Theatre.DefenderPort && zones[zone].Base.HasValue;
        foreach (var g in ships.Where(u => u.Group > 0 && c.Player.GroupNames.ContainsKey(u.Group) && !u.Joining).GroupBy(u => (u.Group, u.Zone)).OrderBy(g => g.Key.Group))
            list.Add(new Force { Group = g.Key.Group, Zone = g.Key.Zone, Label = c.Player.GroupNames[g.Key.Group] + Aboard(c, g), Units = g.Select(u => u.Id).OrderBy(i => i).ToList() });
        foreach (var u in ships.Where(u => u.Group > 0 && c.Player.GroupNames.ContainsKey(u.Group) && u.Joining))
            list.Add(new Force { Group = u.Group, Zone = u.Zone, Label = $"{MapPanel.ShortName(u)}, joining {c.Player.GroupNames[u.Group]}", Units = new List<int> { u.Id } });
        foreach (var u in ships.Where(u => (u.Group == 0 || !c.Player.GroupNames.ContainsKey(u.Group)) && !HomeShown(u.Zone)).OrderBy(u => u.Id))
            list.Add(new Force { Zone = u.Zone, Label = MapPanel.ShortName(u) + Aboard(c, new[] { u }), Units = new List<int> { u.Id } });
        foreach (var f in c.Flights.Where(f => f.Side == c.Player && f.Planes.Any(u => !u.Sunk)))
            list.Add(new Force
            {
                Zone = Math.Max(0, f.Zone), Flight = f, Units = f.Planes.Where(u => !u.Sunk).Select(u => u.Id).OrderBy(i => i).ToList(),
                Label = $"{f.Mission} {c.Theatre.Zones[f.Target]}" + (f.AirStaff ? ", Air Staff" : ""),
            });
        if (c.Phase == Phase.War || c.Phase == Phase.Ceasefire)
            foreach (var g in c.ContactsOf(c.Player).Where(k => k.Unit.Item.IsSurface || k.Unit.Item.IsSubmarine).GroupBy(k => (k.Zone, sub: k.Unit.Item.IsSubmarine)))
                list.Add(new Force { Enemy = true, Zone = g.Key.Zone, Units = g.Select(k => k.Unit.Id).OrderBy(i => i).ToList(), SeenMinute = g.Min(k => k.Minute) });
        return list;
    }

    /// <summary>The aircraft aboard these ships' carriers, as a figure for a marker's label: "  12 aircraft".</summary>
    static string Aboard(Campaign c, IEnumerable<SacredDefence.Unit> ships)
    {
        var ids = new HashSet<int>(ships.Where(u => u.Item.IsCarrier).Select(u => u.Id));
        if (ids.Count == 0) return "";
        int n = c.Player.Afloat.Count(p => p.Item.IsAircraft && ids.Contains(p.CarrierId) && p.Flight == null);
        return $"  {n} aircraft";
    }

    static GeoPosition Geo(Campaign c, double x, double y)
    {
        var (lat, lon) = c.Theatre.LatLonOf(x, y);
        return new GeoPosition(lat, lon);
    }

    /// <summary>Where a force is now: a flight where it flies, contacts where they were seen, ships where they are. In a
    /// port, ships stand at the naval base.</summary>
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
        if (!now.Select(f => f.Key).SequenceEqual(drawnKeys) || c.Player.PatrolZones.Count != zonesDrawn)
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
        string name = force.Enemy ? ContactName(c, force, units) : force.Label;
        return MakeGroup(kind, units, name, Where(c, force, units, kind, slot), force.Enemy);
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

    static GroupOfUnits MakeGroup(Kind kind, List<SacredDefence.Unit> units, string name, GeoPosition at, bool enemy)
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

    /// <summary>How many patrol zones the map last drew, so a new or deleted one draws the map again.</summary>
    static int zonesDrawn;

    /// <summary>
    /// Bases, airfields, shore sites, laid mines and patrol zones, as the game's own map places. Double-clicking the home
    /// port or its airfield selects the port, a shore site selects it, and a patrol zone's name selects the zone. The
    /// enemy's shore sites show in war.
    /// </summary>
    static void DrawPlaces(Campaign c)
    {
        zonesDrawn = c.Player.PatrolZones.Count;
        for (int z = 0; z < zones.Length; z++)
        {
            var zone = zones[z];
            bool ours = c.Theatre.IsDefenderCoast(z) && z == c.Theatre.DefenderPort, theirs = z == c.Theatre.AttackerPort;
            int port = z;
            if (zone.Base.HasValue && (ours || theirs))
            {
                if (ours)
                {
                    int ships = c.Player.Afloat.Count(u => u.Zone == z && Campaign.Groupable(u));
                    int planes = c.Player.Afloat.Count(u => u.Zone == z && u.Item.IsAircraft && u.CarrierId == 0 && u.Flight == null);
                    Place($"Home port  {ships} ships", true, zone.Base.Value, port: true, select: () => SelectPort(port));
                    if (zone.Airfield.HasValue)
                        Place($"Home airfield  {planes} aircraft", true, zone.Airfield.Value, airfield: true, select: () => SelectPort(port));
                }
                else
                {
                    Place("Enemy naval base", false, zone.Base.Value, port: true, about: "The enemy's naval base.");
                    if (zone.Airfield.HasValue) Place("Enemy airfield", false, zone.Airfield.Value, airfield: true, about: "The enemy's aircraft fly from here.");
                }
            }
            int slot = 0;
            foreach (var u in c.Player.Afloat.Where(u => u.Zone == z && u.Item.IsShore).OrderBy(u => u.Id))
            {
                int id = u.Id;
                string label = u.Name;
                if (u.Item.IsAirbase && z != c.Theatre.DefenderPort)
                    label += $"  {c.Player.Afloat.Count(p => p.Item.IsAircraft && p.CarrierId == 0 && p.Zone == z && p.Flight == null)} aircraft";
                Place(label, true, ShorePoint(zone.OurShore, zone, slot++, false), airfield: u.Item.IsAirbase,
                    select: u.Item.IsAirbase ? () => SelectPort(z) : () => SelectUnits(new[] { id }, false));
            }
            if (c.Phase != Phase.Peace)
            {
                slot = 0;
                foreach (var u in c.Neighbour.Afloat.Where(u => u.Zone == z && u.Item.IsShore).OrderBy(u => u.Id))
                    Place(u.Item.Name, false, ShorePoint(zone.TheirShore, zone, slot++, true), airfield: u.Item.IsAirbase, about: $"An enemy {u.Item.Name.ToLowerInvariant()}.");
            }
            int mines = c.Mines.TryGetValue(z, out var m) ? m : 0;
            if (mines > 0)
                Place($"Mines {mines}", true, new GeoPosition(zone.Anchor._latitude + 0.03, zone.Anchor._longitude - 0.06), neutral: true,
                    about: $"{mines} mines laid in {c.Theatre.Zones[z]}. They threaten both sides' ships and neutral shipping.");
        }
        foreach (var pz in c.Player.PatrolZones)
        {
            var sectors = c.SectorsOf(pz);
            if (sectors.Count == 0 || sectors[0] < 0 || sectors[0] >= zones.Length) continue;
            var anchor = zones[sectors[0]].Anchor;
            int id = pz.Id;
            Place(pz.Name, true, new GeoPosition(anchor._latitude - 0.05, anchor._longitude + 0.05), neutral: true, select: () => SelectZone(id));
        }
    }

    /// <summary>Where a shore site stands, the same on the map and in the tactical view: its place on the coast of its
    /// area, by its order among the side's sites there. Null if the theatre has no real map.</summary>
    internal static GeoPosition? ShoreSpot(Campaign c, SacredDefence.Unit u)
    {
        var shapes = zones ?? (c.Theatre.Place != null ? Geography.Of(c.Theatre) : null);
        if (shapes == null || u.Zone < 0 || u.Zone >= shapes.Length) return null;
        bool enemy = !c.Player.Afloat.Contains(u);
        var side = enemy ? c.Neighbour : c.Player;
        int slot = side.Afloat.Where(s => s.Zone == u.Zone && s.Item.IsShore).OrderBy(s => s.Id).ToList().IndexOf(u);
        var zone = shapes[u.Zone];
        return ShorePoint(enemy ? zone.TheirShore : zone.OurShore, zone, Math.Max(0, slot), enemy);
    }

    static GeoPosition ShorePoint(GeoPosition[] points, ZoneShape zone, int slot, bool enemy)
    {
        if (points.Length == 0) return Around(zone.Anchor, slot + 2, 0.05, enemy);
        var p = points[slot % points.Length];
        // Past the last point, further sites stand a little inland of the first ones.
        int ring = slot / points.Length;
        return ring == 0 ? p : new GeoPosition(p._latitude + 0.03 * ring, p._longitude + (enemy ? 0.03 : -0.03) * ring);
    }

    static void Place(string name, bool ours, GeoPosition at, bool port = false, bool airfield = false, bool neutral = false, string about = null, Action select = null)
    {
        var city = new CampaignCity(Singleton<CampaignViewModel>.Instance, name, neutral ? "Neutral" : ours ? PlayerNation : EnemyNation, nlocation: at)
        {
            ShowAsPort = port,
            ShowAsAirbase = airfield,
            Ports = new List<CampaignPort>(),
            Airports = new List<CampaignAirport>(),
            Installations = new List<CampaignInstallation>(),
        };
        city.OpenInfoCommand = new DelegateCommand(_ => { if (select != null) Part("a place", () => select()); else Say(about ?? name); });
        if (select != null) placeActions[city] = select;
        Singleton<CampaignMain>.Instance.Cities.Add(city);
        places.Add(city);
    }

    // ---------- Right button: orders ----------

    /// <summary>
    /// A right-click on the map, with ships or aircraft selected:
    /// <list type="bullet">
    /// <item>on one of your groups, ships join it; a whole group is offered a merge;</item>
    /// <item>on a ship of your own with no group, both form a new group;</item>
    /// <item>with aircraft, a menu offers a strike now and the patrol zones that cover the sector;</item>
    /// <item>otherwise ships sail to the point. With Shift the point is added as a stop after the ones before.</item>
    /// </list>
    /// Some of a group's ships, picked in the card, detach as a group of their own first.
    /// </summary>
    internal static void OrderTo(object target, GeoPosition at)
    {
        if (Editing != null) return;
        int zone = zones == null ? -1 : Geography.ZoneAt(zones, at);
        var c = Session.Commands.Campaign;
        if (Sel.Kind != SelKind.Units && Sel.Kind != SelKind.Port) return;
        var units = Targets(c);
        if (units.Count == 0) return;
        var ships = units.Where(Campaign.Groupable).ToList();
        var planes = units.Where(u => u.Item.IsAircraft).ToList();
        var onto = forces.FirstOrDefault(f => ReferenceEquals(f.Drawn, target));
        if (onto != null && !onto.Enemy && onto.Flight == null && ships.Count > 0 && !onto.Units.All(id => ships.Any(u => u.Id == id)))
        {
            JoinOnto(c, ships, onto);
            return;
        }
        if (zone < 0) return;
        if (ships.Count == 0)
        {
            if (planes.Count > 0) AirMenu(c, planes, zone);
            return;
        }
        // Some of a group's ships, picked in the card, split off as a group of their own.
        int group = ships[0].Group;
        if (group > 0 && ships.All(u => u.Group == group) && WholeGroup(c, ships) == 0)
            Session.Answer($"detach {Ids(ships)}");
        // A friendly port's area takes ships to the port itself, where they count as in port.
        if (c.Theatre.Place != null && c.FriendlyPort(c.Player, zone)) at = Geo(c, c.Theatre.Middle(zone).x, c.Theatre.Middle(zone).y);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        string lat = at._latitude.ToString("0.####", inv), lon = at._longitude.ToString("0.####", inv);
        var sent = new List<SacredDefence.Unit>();
        string refused = null;
        bool via = Shift;
        string order = c.Theatre.Place == null
            ? (via ? $"via {Ids(ships)} {zone + 1}" : null)
            : via ? $"via {Ids(ships)} {zone + 1} {lat} {lon}" : $"goto {Ids(ships)} {lat} {lon}";
        if (order != null)
        {
            var answer = Session.Answer(order);
            foreach (var u in ships)
                if (answer.Any(a => a.StartsWith(u.Name + ":", StringComparison.Ordinal) && (a.Contains("ordered to") || a.Contains("stop added")))) sent.Add(u);
            refused = answer.FirstOrDefault(a => !a.Contains("ordered to") && !a.Contains("stop added"));
        }
        else
            foreach (var u in ships)
            {
                var a = Session.Answer($"station {u.Id} {zone + 1}");
                if (a.Any(l => l.Contains("ordered to"))) sent.Add(u);
                else refused ??= a.FirstOrDefault();
            }
        MapPanel.Model.Picked.Clear();
        Sync();
        Say(sent.Count == 0 ? refused ?? "NO ORDERS GIVEN" : Ordered(c, sent, zone, ships.Count, refused, via));
    }

    static string Ids(IEnumerable<SacredDefence.Unit> units) => string.Join(",", units.Select(u => u.Id));

    /// <summary>Ships dropped onto another marker of yours: they join its group, a whole group is offered a merge, and a
    /// lone ship forms a new group with them.</summary>
    static void JoinOnto(Campaign c, List<SacredDefence.Unit> ships, Force onto)
    {
        int whole = WholeGroup(c, ships);
        if (onto.Group > 0)
        {
            string into = c.Player.GroupNames[onto.Group];
            if (whole > 0 && whole != onto.Group)
            {
                Menu(new[]
                {
                    ($"Merge {c.Player.GroupNames[whole]} into {into}", (Action)(() => Run($"merge {whole} {onto.Group}"))),
                    ($"Join {into}, ship by ship", (Action)(() => Run($"join {onto.Group} {Ids(ships)}"))),
                });
                return;
            }
            Run($"join {onto.Group} {Ids(ships)}");
            return;
        }
        Run($"form {string.Join(",", onto.Units.Concat(ships.Select(u => u.Id)).Distinct())}");
    }

    /// <summary>Runs an order from the map, draws the map again and shows the answer.</summary>
    static void Run(string order)
    {
        if (panelModel != null) { panelModel.Do(order); return; }
        Session.Answer(order);
        Sync();
    }

    /// <summary>A menu at the pointer.</summary>
    internal static void Menu(IEnumerable<(string header, Action action)> items) =>
        MenuTree(items.Select(i => (i.header, i.action, (List<(string, Action)>)null)));

    /// <summary>A menu at the pointer in the game's own menu style. An entry with a list opens a submenu, as the game's
    /// "Join Formation" lists the formations to join; an entry whose list is empty is left out.</summary>
    /// <summary>An entry in a right-click menu: an order, or a submenu of further entries.</summary>
    internal sealed class MenuNode
    {
        public string Header;
        public Action Action;
        public bool Checked;
        public List<MenuNode> Sub;
    }

    internal static void MenuTree(IEnumerable<(string header, Action action, List<(string header, Action action)> sub)> items) =>
        MenuNodes(items.Select(i => new MenuNode
        {
            Header = i.header, Action = i.action,
            Sub = i.sub?.Select(s => new MenuNode { Header = s.header, Action = s.action }).ToList(),
        }).ToList());

    /// <summary>A menu at the pointer in the game's menu style, with submenus to any depth. Empty submenus are left out.</summary>
    internal static void MenuNodes(List<MenuNode> nodes)
    {
        var style = (panel?.TryFindResource("ContextMenuItem") ?? CampaignView.Instance?.TryFindResource("ContextMenuItem")) as Style;
        MenuItem Build(MenuNode node)
        {
            if (node.Sub != null)
            {
                var children = node.Sub.Select(Build).Where(m => m != null).ToList();
                if (children.Count == 0) return null;
                var parent = Item(node.Header, null, false);
                foreach (var child in children) parent.Items.Add(child);
                return parent;
            }
            return Item(node.Header, node.Action, node.Checked);
        }
        MenuItem Item(string header, Action action, bool on)
        {
            // The game's style binds to its own menu item type; a blank data context keeps those bindings empty.
            var item = new MenuItem { DataContext = new object(), Header = header, IsChecked = on };
            if (style != null) item.Style = style;
            if (action != null) item.Click += (_, __) => Part("a menu order", () => action());
            return item;
        }
        var menu = new Noesis.ContextMenu();
        foreach (var item in nodes.Select(Build).Where(m => m != null)) menu.Items.Add(item);
        if (menu.Items.Count == 0) return;
        menu.PlacementTarget = panel;
        menu.Placement = PlacementMode.MousePoint;
        menu.IsOpen = true;
    }

    /// <summary>A menu at the pointer: a strike now on the sector, or the patrol zones that cover it.</summary>
    static void AirMenu(Campaign c, List<SacredDefence.Unit> planes, int zone)
    {
        string ids = Ids(planes);
        var items = new List<(string, Action)>();
        if (c.Phase == Phase.War && c.ContactsOf(c.Player).Any(k => k.Zone == zone))
            items.Add((StrikeLabel(c, planes, zone), () => Run($"strike {ids} {zone + 1}")));
        foreach (var z in c.Player.PatrolZones.Where(z => z.Type != ZoneType.Minefield && c.SectorsOf(z).Contains(zone)))
        {
            int id = z.Id;
            items.Add(($"Assign to {z.Name}", () => Run($"assign {ids} {id}")));
        }
        if (items.Count == 0)
        {
            Say($"NO CONTACT OR PATROL ZONE IN {c.Theatre.Zones[zone]}");
            return;
        }
        Menu(items);
    }

    /// <summary>A strike's menu line: the sector, how many of the aircraft are ready and in reach, the distance and the
    /// time out.</summary>
    internal static string StrikeLabel(Campaign c, List<SacredDefence.Unit> planes, int zone)
    {
        var (ready, reach, km, hours) = c.StrikePreview(planes, zone);
        return $"Strike {c.Theatre.Zones[zone]} now   {reach}/{planes.Count} ready in reach"
               + (double.IsNaN(km) ? "" : $"   {km:N0} km   {MapPanel.Hours(hours)} out");
    }

    static object freeContentFor;

    /// <summary>Opens a list in the game's own document window, the one its campaign events and briefings use, laid out
    /// by one of the panel's templates. The window's layout is loaded into the campaign screen the first time. False if
    /// it could not be opened, so the caller can use its own window.</summary>
    internal static bool GameWindow(string header, object data, string templateKey)
    {
        try
        {
            var host = CampaignView.Instance;
            if (host == null || panel == null || !(panel.TryFindResource(templateKey) is DataTemplate template)) return false;
            if (!ReferenceEquals(freeContentFor, host))
            {
                var dict = new ResourceDictionary { Source = new Uri("Assets/Scripts/UI/Game/Views/FreeContentView.xaml", UriKind.RelativeOrAbsolute) };
                if (dict.Count == 0 && dict.MergedDictionaries.Count == 0) return false;
                host.Resources.MergedDictionaries.Add(dict);
                freeContentFor = host;
            }
            var content = new ContentControl { Content = data, ContentTemplate = template };
            var window = new FreeContent(new Dictionary<string, object>(), content, header, null, host);
            WindowHostCommands.OpenWindowCommand.Execute(window, host);
            return true;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Campaign map: the game's document window did not open: {e.Message}");
            return false;
        }
    }

    /// <summary>The game's airbase window for a base or carrier: its aircraft by type, how many and how many are ready,
    /// with the game's reference a click away.</summary>
    internal static void OpenAirbase(Campaign c, string name, List<SacredDefence.Unit> planes)
    {
        try
        {
            var rows = planes.GroupBy(u => u.Item.Key).Select(g =>
            {
                var item = g.First().Item;
                return new CampaignAirbaseAircraftStatusRow
                {
                    Name = item.Name, TypeName = item.Type,
                    Remaining = g.Count(),
                    Operational = g.Count(u => u.Flight == null && u.ReadyMinute <= c.WarMinute && u.AvailableToday),
                    OpenUnitReferenceCommand = new DelegateCommand(_ => OpenReference(item)),
                };
            }).ToList();
            var window = new CampaignAirbaseStatusViewModel
            {
                BaseName = name, IsPlayerAirbase = true, HasAircraftInventory = true, Aircraft = rows,
            };
            WindowHostCommands.OpenWindowCommand.Execute(window, CampaignView.Instance);
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Campaign map: the game's airbase window did not open: {e.Message}");
            Say("THE AIRBASE WINDOW WOULD NOT OPEN");
        }
    }

    static int logFed;
    static object logFedTo;

    /// <summary>Copies the campaign's log into the game's own message log, newest at the top, as the game's alerts are. The
    /// game opens it from the button at the right of its bottom bar. The last 300 entries are kept.</summary>
    internal static void FeedLog(Campaign c)
    {
        try
        {
            var vm = Singleton<CampaignViewModel>.InstanceExists() ? Singleton<CampaignViewModel>.Instance.EventLog : null;
            if (vm == null) return;
            if (!ReferenceEquals(vm, logFedTo) || logFed > c.Entries.Count)
            {
                vm.Alerts.Clear();
                logFed = Math.Max(0, c.Entries.Count - 300);
                logFedTo = vm;
            }
            for (; logFed < c.Entries.Count; logFed++)
            {
                var e = c.Entries[logFed];
                var start = new DateTime(MapClock.FirstYear + e.Month / 12, e.Month % 12 + 1, 1);
                var when = e.Phase == Phase.Peace ? start : start.AddMinutes(e.WarMinute);
                vm.Alerts.Insert(0, new Alert(e.Text, 0, when));
            }
            while (vm.Alerts.Count > 300) vm.Alerts.RemoveAt(vm.Alerts.Count - 1);
        }
        catch (Exception e) { Entry.Log.LogWarning($"Campaign map: the message log: {e.Message}"); }
    }

    /// <summary>Asks in the game's own message box, with its OK and Cancel, as the game asks before a merge. False if the
    /// box could not be opened. The box's type is internal to the game, so it is made by name.</summary>
    internal static bool GameAsk(UIElement host, string message, Action yes)
    {
        try
        {
            var type = AccessTools.TypeByName("SeapowerUI.ViewModels.MessageBoxViewModel");
            if (type == null || host == null) return false;
            object box = Activator.CreateInstance(type, true);
            void Close() => WindowHostCommands.CloseWindowCommand.Execute(box, host);
            var t = Traverse.Create(box);
            t.Property("Message").SetValue(message);
            t.Property("AcknowledgeCommand").SetValue(new DelegateCommand(_ => { Close(); Part("a question", yes); }));
            t.Property("CancelCommand").SetValue(new DelegateCommand(_ => Close()));
            WindowHostCommands.OpenWindowCommand.Execute(box, host);
            return true;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Campaign map: the game's message box did not open: {e.Message}");
            return false;
        }
    }

    /// <summary>The game's own words for a key in its language files, or the fallback if it has none.</summary>
    internal static string GameText(string section, string key, string fallback)
    {
        try
        {
            string text = Singleton<LanguageResourceHandler>.Instance.getText(section, key, false, false);
            return string.IsNullOrEmpty(text) || text.StartsWith("MISSING") ? fallback : text;
        }
        catch { return fallback; }
    }

    /// <summary>Opens the game's own reference window for a class, as its Info button does. False if it would not open.</summary>
    internal static bool OpenReference(SacredDefence.Item item)
    {
        try
        {
            var info = new ObjectInformationViewModel(CampaignView.Instance, item.Key, 0, false, null);
            WindowHostCommands.OpenWindowCommand.Execute(info, CampaignView.Instance);
            return true;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Campaign map, the game's reference for {item.Key}: {e.Message}");
            return false;
        }
    }

    /// <summary>The answer to a move order: where to, how many, when the slowest arrives and the least fuel it will have.</summary>
    static string Ordered(Campaign c, List<SacredDefence.Unit> sent, int zone, int asked, string refused, bool via)
    {
        var text = $"{(via ? "STOP" : "TO")} {c.Theatre.Zones[zone]}   {sent.Count}/{asked}   ETA {MapPanel.Arrival(c, sent.Max(u => HoursTo(c, u)))}";
        double least = LeastFuelOnArrival(c, sent, u => HoursTo(c, u));
        if (!double.IsNaN(least)) text += $"   FUEL ON ARRIVAL {Math.Max(0, least):P0}";
        return refused != null ? text + "   " + refused : text;
    }

    // ---------- The panel's lists ----------

    /// <summary>Puts back the rows picked in the card after the panel is drawn again.</summary>
    static void RestoreCardSelection()
    {
        if (cardList == null) return;
        restoring = true;
        try
        {
            cardList.SelectedItems.Clear();
            foreach (var item in cardList.Items)
                if (item is MapPanel.UnitRow row && row.Ids.Any(MapPanel.Model.Picked.Contains)) cardList.SelectedItems.Add(item);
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
            if (item is MapPanel.UnitRow row)
                foreach (int id in row.Ids) MapPanel.Model.Picked.Add(id);
        hoverZone = -1;
        panelModel?.Refresh();
    }

    static void OnCardDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount < 2) return;
        if (RowOf<MapPanel.UnitRow>(e.Source) is MapPanel.UnitRow row) panelModel?.DetailsOf(row.Id);
    }

    /// <summary>The data of the row an element of a list belongs to.</summary>
    static T RowOf<T>(object source) where T : class
    {
        for (var node = source as DependencyObject; node != null; node = VisualTreeHelper.GetParent(node))
            if (node is FrameworkElement fe && fe.DataContext is T row) return row;
        return null;
    }

    static MapPanel.FleetRow pressedRow;
    static Point pressedAt;
    static bool dragging;
    static readonly string[] FleetTrees = { "FleetAll", "FleetSurface", "FleetSubs", "FleetAir", "FleetHelos", "FleetGround", "FleetZones" };

    /// <summary>A press on a fleet list row. The game's own drag behaviour starts a drag once the pointer moves 5 pixels.</summary>
    static void OnFleetDown(object sender, MouseButtonEventArgs e)
    {
        pressedRow = null;
        if (InToggle(e.Source)) return;
        var row = RowOf<MapPanel.FleetRow>(e.Source);
        if (row == null) return;
        pressedRow = row;
        pressedAt = e.GetPosition(panel);
        dragging = false;
    }

    static void OnFleetMove(object sender, MouseEventArgs e)
    {
        if (pressedRow == null || dragging) return;
        var p = e.GetPosition(panel);
        if (Math.Abs(p.X - pressedAt.X) + Math.Abs(p.Y - pressedAt.Y) >= 5) dragging = true;
    }

    /// <summary>The left button up on a row without a drag: a click that selects the row, or adds it with Ctrl, or picks it
    /// as the target of JOIN or ASSIGN.</summary>
    static void OnFleetUp(object sender, MouseButtonEventArgs e)
    {
        var from = pressedRow;
        bool wasDrag = dragging;
        pressedRow = null;
        dragging = false;
        if (from == null || wasDrag) return;
        if (RowOf<MapPanel.FleetRow>(e.Source) != from) return;
        Part("a fleet row", () => from.Select?.Invoke(Ctrl));
    }

    /// <summary>The game calls this when a row it dragged is dropped: on another row, or on nothing.</summary>
    internal static void Dropped(MapPanel.FleetRow from, UIElement target)
    {
        pressedRow = null;
        dragging = false;
        if (panelModel == null) return;
        if (target == null) { Part("a drop", () => panelModel.DropOut(from)); return; }
        var onto = RowOf<MapPanel.FleetRow>(target);
        if (onto != null && onto != from) Part("a drop", () => panelModel.Drop(from, onto));
    }

    /// <summary>True if the press is on a tree row's open and close arrow.</summary>
    static bool InToggle(object source)
    {
        for (var node = source as DependencyObject; node != null; node = VisualTreeHelper.GetParent(node))
        {
            if (node is ToggleButton) return true;
            if (node is TreeViewItem) return false;
        }
        return false;
    }

    /// <summary>The fleet list's trees: the game's own drag behaviour, and the click handlers.</summary>
    static void HookFleetList()
    {
        foreach (var name in FleetTrees)
        {
            if (!(panel.FindName(name) is TreeView tree)) { Entry.Log.LogWarning($"Campaign map: {name} was not found."); continue; }
            Noesis.Interactivity.Interaction.GetBehaviors(tree).Add(new SeapowerUI.TreeViewDragDropBehavior());
            tree.PreviewMouseLeftButtonDown += OnFleetDown;
            tree.PreviewMouseMove += OnFleetMove;
            tree.PreviewMouseLeftButtonUp += OnFleetUp;
        }
    }

    /// <summary>Keys on the campaign map: Escape steps back, Enter finishes a rename or a patrol zone, Ctrl+A selects
    /// every ship. Not while a text box has the keyboard, except Enter and Escape.</summary>
    internal static void Keys()
    {
        if (panelModel == null) return;
        bool typing = panel?.Keyboard?.FocusedElement is TextBox;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Part("Escape", panelModel.Escape);
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (panelModel.IsRenaming) Part("Enter", panelModel.FinishRename);
            else if (Editing != null) Part("Enter", FinishEdit);
        }
        else if (!typing && Ctrl && Input.GetKeyDown(KeyCode.A)) Part("Ctrl+A", SelectAll);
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
        if (cardList != null)
        {
            cardList.SelectionChanged += OnCardSelection;
            cardList.PreviewMouseLeftButtonDown += OnCardDoubleClick;
        }
        else Entry.Log.LogWarning("Campaign map: the card's unit list was not found.");
        HookFleetList();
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
        zoneFills.Clear();
        selectRings.Clear();
        box = null;
        Sel = new Selection();
        Editing = null;
        placeActions.Clear();
        pressedRow = null;
        fuelRing = null;
        routeLines.Clear();
        routeMarks.Drop();
        previewMarks.Drop();
        previewLine = null;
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
        Part("the globe", DropGlobe);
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
/// The mouse on our campaign map. A right-click gives orders: without this the game's own handler would route the
/// selected group along sea links, and ours has none. A left press picks sectors while a patrol zone is drawn, and draws
/// a selection box with Ctrl. Only while our map is open; otherwise the game, or another mod, handles it.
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
            bool move = args.RoutedEvent == UIElement.PreviewMouseMoveEvent || args.RoutedEvent == UIElement.MouseMoveEvent;
            bool down = args.RoutedEvent == UIElement.PreviewMouseDownEvent || args.RoutedEvent == UIElement.MouseDownEvent;
            // The left button: a target, a sector while a patrol zone is drawn, or a box with Ctrl.
            if (MapSession.Boxing)
            {
                if (mouse.LeftButton == MouseButtonState.Pressed) MapSession.BoxTo(mousePosition);
                else MapSession.EndBox(mousePosition);
                __result = HitTestResultBehavior.Stop;
                return false;
            }
            if (mouse.LeftButton == MouseButtonState.Pressed)
            {
                if (!down || leftHeld) return true;
                leftHeld = true;
                if (MapSession.LeftDown(v, mousePosition))
                {
                    __result = HitTestResultBehavior.Stop;
                    return false;
                }
                return true;
            }
            leftHeld = false;
            bool pressed = mouse.RightButton == MouseButtonState.Pressed;
            if (!pressed)
            {
                rightHeld = false;
                if (move) MapSession.Hover(mousePosition);
                return true;
            }
            // The game's own handler would route the selected group along sea links, which ours has none of. Only the
            // first event of a press gives an order: a held button sends moves and repeats.
            if (!rightHeld)
            {
                rightHeld = true;
                MapSession.OrderTo(v, mousePosition);
            }
            __result = HitTestResultBehavior.Stop;
            return false;
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Campaign map mouse: {e}");
            return true;
        }
    }

    static bool leftHeld;
}
