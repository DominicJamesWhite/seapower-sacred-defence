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
/// layers, map groups and panel. This is a first test: one zone, one ship and a stub orders menu.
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
    static GroupOfUnits testShip;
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

    // The test's place: the Strait of Hormuz.
    const double CentreLat = 26.3, CentreLon = 56.5;

    internal static void Open()
    {
        if (Active) return;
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
        File.WriteAllText(P("map_labels.ini"), "[Strait of Hormuz]\r\nLocation=26.55, 56.45\r\nColour=255,255,255,255\r\nFontSize=24\r\n");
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
        Part("the map", () =>
        {
            TerrainLoader.invalidateDEMChunkCache();
            CampaignViewModel.LinkMapContents();
            var map = Singleton<CampaignViewModel>.Instance.Map.Map;
            map.Center = new GeoPosition(CentreLat, CentreLon);
            map.Zoom = 6f;
        });
        Part("the game's updates", () => Singleton<CampaignMain>.Instance.AllowUpdating());
        Part("the clock", () => GameTime.OnStart(isDynamicCampaign: true));
        Active = true;
        Part("the zone", AddZone);
        Part("the ship", AddShip);
        Part("the panel", AddPanel);
        Entry.Log.LogInfo("Campaign map open.");
    }

    /// <summary>A test zone: the strait itself, drawn as an outlined area.</summary>
    static void AddZone()
    {
        var map = Singleton<CampaignViewModel>.Instance.Map.Map;
        var polygon = new MapPolygon
        {
            Locations = new[]
            {
                new GeoPosition(26.75, 56.05), new GeoPosition(26.75, 56.75), new GeoPosition(26.05, 56.75), new GeoPosition(26.05, 56.05),
            },
            Stroke = new SolidColorBrush(Noesis.Color.FromArgb(220, 255, 200, 80)),
            StrokeThickness = 2f,
            Fill = new SolidColorBrush(Noesis.Color.FromArgb(40, 255, 200, 80)),
        };
        var layer = new MapControl.MapPanel();
        layer.Children.Add(polygon);
        var label = new TextBlock { Text = "THE STRAIT", Foreground = Brushes.White, FontSize = 14f };
        MapControl.MapPanel.SetLocation(label, new Location(26.7, 56.1));
        layer.Children.Add(label);
        Bind(layer);
        Bind(polygon);
        int at = map.ForegroundElements.OfType<CampaignMapViewModel>().Select(m => map.ForegroundElements.IndexOf(m)).DefaultIfEmpty(0).First();
        map.ForegroundElements.Insert(Math.Max(0, at), layer);
        zoneLayer = layer;
    }

    /// <summary>Ties a map element to the map it is drawn on, as the game's own templates do.</summary>
    static void Bind(FrameworkElement element)
    {
        var property = AccessTools.Field(typeof(MapControl.MapPanel), "ParentMapProperty")?.GetValue(null) as DependencyProperty;
        if (property == null) { Entry.Log.LogWarning("MapPanel.ParentMapProperty not found."); return; }
        element.SetBinding(property, new Binding { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(MapBase), 0) });
    }

    /// <summary>A test ship, shown as one of the game's own map groups.</summary>
    static void AddShip()
    {
        var view = Singleton<CampaignViewModel>.Instance;
        const string type = "rn_ff_leander";
        var group = new CampaignShip(view) { Speed = 0f, OnMission = true };
        group.Name = "Leander frigate 21";
        group.GroupSide = MissionEditorViewModel.Side.Blue;
        group.Nation = "UK";
        var metadata = Singleton<UnitMetadataProvider>.Instance;
        metadata.EnsureStart();
        var parameters = metadata.UnitData.FirstOrDefault(kv => kv.Key.Item2 == type).Value.Item2;
        if (parameters == null) throw new InvalidOperationException($"{type} is not known to the game.");
        var unit = new SeapowerUI.ViewModels.Unit(group, type) { UnitType = new UnitType(parameters) { IniName = type } };
        var variant = parameters._variants?.Values.Cast<VariantInfo?>().FirstOrDefault();
        unit.VariantAndName = variant.HasValue ? new UnitVariant(variant.Value) { VariantId = 0 } : new UnitVariant { VariantId = 0, UnitName = type, ShortName = type, DefaultName = type, NationId = "UK" };
        unit.ParentUnitGroup = group;
        unit.Category = UnitCategory.Vessels;
        group.Units = new ObservableCollection<SeapowerUI.ViewModels.Unit> { unit };
        group.GroupCategory = UnitCategory.Vessels;
        group.VisualType = MapVisualType.Surface;
        group.GroupFormationType = MissionEditorViewModel.FormationType.Circle;
        var (posture, brush) = CampaignMain.GetVisualPostureAndColour(MissionEditorViewModel.Side.Blue);
        group.VisualPosture = posture;
        group.UnitColorBrush = brush;
        var at = new GeoPosition(26.0, 56.9);
        group.GroupLocation = at;
        group.SetLocation(at);
        group.SetupFormation();
        Singleton<CampaignMain>.Instance.GroupsToAdd.Add(group);
        testShip = group;
    }

    static void AddPanel()
    {
        if (!(CampaignView.Instance?.Content is Grid grid)) throw new InvalidOperationException("The campaign screen's layout is not a grid.");
        panelModel = new MapPanel.Model();
        panel = Views.Load("MapPanel.xaml");
        panel.DataContext = panelModel;
        Grid.SetRow(panel, 0);
        Grid.SetColumnSpan(panel, 2);
        grid.Children.Insert(Math.Min(1, grid.Children.Count), panel);
    }

    internal static void Say(string text) => panelModel?.Show(text);

    /// <summary>Back to the main menu: our parts off the map, the scene unloaded, the game's campaign path put back.</summary>
    internal static void Close()
    {
        if (!Active) return;
        Active = false;
        Part("the panel", () =>
        {
            if (panel != null && CampaignView.Instance?.Content is Grid grid) grid.Children.Remove(panel);
            panel = null;
        });
        Part("the zone", () =>
        {
            var map = Singleton<CampaignViewModel>.Instance?.Map?.Map;
            if (zoneLayer != null) map?.ForegroundElements.Remove(zoneLayer);
            zoneLayer = null;
        });
        testShip = null;
        if (sceneBefore.IsValid() && sceneBefore.isLoaded)
        {
            if (Singleton<ResourceLoader>.InstanceExists() && Singleton<ResourceLoader>.Instance.transform.parent == null)
                SceneManager.MoveGameObjectToScene(Singleton<ResourceLoader>.Instance.gameObject, sceneBefore);
            SceneManager.SetActiveScene(sceneBefore);
        }
        Part("the scene", () => SceneManager.UnloadSceneAsync(CampaignScene));
        if (pathKept)
        {
            Part("the game's campaign path", () => SaveLoadManager.SetGlobalCampaignSaveFilePath(gameCampaignPath));
            pathKept = false;
        }
        Singleton<MenuSystemViewModel>.Instance.CurrentWindow = new MainMenuView();
        Entry.Log.LogInfo("Campaign map closed.");
    }

    internal static bool IsTestShip(object group) => group != null && ReferenceEquals(group, testShip);
}

/// <summary>
/// Right-click on our campaign map. Without this the game's own handler would route the selected group along sea
/// links, and ours has none. Only while our map is open; otherwise the game, or another mod, handles it.
/// </summary>
[HarmonyPatch(typeof(CampaignViewModel.CampaignDefaultInteractionState), nameof(CampaignViewModel.CampaignDefaultInteractionState.MouseAction))]
static class MapRightClick
{
    static bool Prefix(CampaignViewModel.CampaignDefaultInteractionState __instance, object v, RoutedEventArgs args, GeoPosition mousePosition, ref HitTestResultBehavior __result)
    {
        if (!MapSession.Active) return true;
        try
        {
            if (!(args is MouseEventArgs mouse) || mouse.RightButton != MouseButtonState.Pressed) return true;
            var selected = __instance.ViewModel?.SelectedGroup;
            string where = $"{mousePosition._latitude:0.00}, {mousePosition._longitude:0.00}";
            MapSession.Say(selected is GroupOfUnits g
                ? $"Orders for {g.Name}: move to {where}. (Orders are not built yet.)"
                : $"Right-click at {where}. Select a ship first, then right-click where it should go.");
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
