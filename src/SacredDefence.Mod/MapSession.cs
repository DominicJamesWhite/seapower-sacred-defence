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
        Part("the campaign", Session.Open);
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
        if (Active && e.PropertyName == "SelectedGroup") RefreshPanel();
    }

    /// <summary>The campaign units in the force selected on the map, if it is one of ours.</summary>
    internal static HashSet<int> SelectedUnitIds()
    {
        var selected = Singleton<CampaignViewModel>.InstanceExists() ? Singleton<CampaignViewModel>.Instance.SelectedGroup : null;
        return selected is GroupOfUnits g && groups.TryGetValue(g, out var ids) ? new HashSet<int>(ids) : new HashSet<int>();
    }

    internal static void PickedChanged() => panelModel?.PickedChanged();

    static ZoneShape[] zones;
    static readonly List<GroupOfUnits> enemyGroups = new List<GroupOfUnits>();
    static readonly List<TextBlock> zoneNotes = new List<TextBlock>();
    /// <summary>Our map groups, each with the campaign units it stands for.</summary>
    static readonly Dictionary<GroupOfUnits, List<int>> groups = new Dictionary<GroupOfUnits, List<int>>();

    static readonly Brush ZoneEdge = new SolidColorBrush(Noesis.Color.FromArgb(200, 230, 230, 230));
    static readonly Brush ZoneFill = new SolidColorBrush(Noesis.Color.FromArgb(25, 230, 230, 230));
    static readonly Brush ObjectiveEdge = new SolidColorBrush(Noesis.Color.FromArgb(230, 255, 200, 80));
    static readonly Brush ObjectiveFill = new SolidColorBrush(Noesis.Color.FromArgb(40, 255, 200, 80));

    /// <summary>Each zone as an outlined area with its name; the enemy's objective in amber.</summary>
    static void DrawZones()
    {
        if (zones == null) return;
        var theatre = Session.Commands.Campaign.Theatre;
        var map = Singleton<CampaignViewModel>.Instance.Map.Map;
        var layer = new MapControl.MapPanel();
        for (int i = 0; i < zones.Length; i++)
        {
            bool objective = i == theatre.Objective;
            var polygon = new MapPolygon
            {
                Locations = zones[i].Outline,
                Stroke = objective ? ObjectiveEdge : ZoneEdge,
                StrokeThickness = objective ? 2f : 1f,
                Fill = objective ? ObjectiveFill : ZoneFill,
            };
            Bind(polygon);
            layer.Children.Add(polygon);
            var label = new TextBlock
            {
                Text = theatre.Zones[i].ToUpperInvariant(),
                Foreground = objective ? ObjectiveEdge : ZoneEdge,
                FontSize = 12f,
                IsHitTestVisible = false,
            };
            var top = zones[i].Outline.OrderByDescending(p => p._latitude).First();
            MapControl.MapPanel.SetLocation(label, new Location(top._latitude, top._longitude));
            layer.Children.Add(label);
            // What stands in the zone besides ships: shore sites, mines and, in war, who holds it. Filled in by Sync.
            var note = new TextBlock
            {
                Foreground = objective ? ObjectiveEdge : ZoneEdge,
                FontSize = 11f,
                Opacity = 0.85f,
                IsHitTestVisible = false,
                Margin = new Thickness(0, 30, 0, 0),
            };
            MapControl.MapPanel.SetLocation(note, new Location(top._latitude, top._longitude));
            layer.Children.Add(note);
            zoneNotes.Add(note);
        }
        Bind(layer);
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

    enum Kind { Ships, Submarines, Aircraft }

    /// <summary>
    /// The player's forces as the game's map groups: one for the ships, one for the submarines and one for the aircraft
    /// in each zone, and one more for any of them under orders to the same other zone. Shore sites are not shown yet.
    /// </summary>
    internal static void Sync()
    {
        var main = Singleton<CampaignMain>.Instance;
        foreach (var old in groups.Keys) main.GroupsToRemove.Add(old);
        foreach (var old in enemyGroups) main.GroupsToRemove.Add(old);
        groups.Clear();
        enemyGroups.Clear();
        if (zones == null) return;
        var c = Session.Commands.Campaign;
        NoteZones(c);
        // The enemy's ships, once war has started: the forces your side can see, as the campaign's map order lists them.
        if (c.Phase == Phase.War || c.Phase == Phase.Ceasefire)
            foreach (var force in c.Neighbour.Afloat.Where(u => u.Item.IsSurface).GroupBy(u => u.Zone))
            {
                try
                {
                    var group = MakeGroup(Kind.Ships, force.ToList(), force.Key, force.Key, enemy: true);
                    if (group == null) continue;
                    enemyGroups.Add(group);
                    main.GroupsToAdd.Add(group);
                }
                catch (Exception e)
                {
                    Entry.Log.LogError($"Campaign map, an enemy group: {e}");
                }
            }
        var forces = c.Player.Afloat
            .Where(u => !u.Item.IsShore && !u.Item.IsMinefield)
            .GroupBy(u => (kind: u.Item.IsAircraft ? Kind.Aircraft : u.Item.IsSubmarine ? Kind.Submarines : Kind.Ships, u.Zone, u.Destination));
        foreach (var force in forces)
        {
            try
            {
                var group = MakeGroup(force.Key.kind, force.ToList(), force.Key.Zone, force.Key.Destination);
                if (group == null) continue;
                groups[group] = force.Select(u => u.Id).ToList();
                main.GroupsToAdd.Add(group);
            }
            catch (Exception e)
            {
                Entry.Log.LogError($"Campaign map, a group of {force.Key.kind.ToString().ToLowerInvariant()}: {e}");
            }
        }
    }

    /// <summary>Shore sites, mines and control of each zone, in small text under its name.</summary>
    static void NoteZones(Campaign c)
    {
        for (int z = 0; z < zoneNotes.Count && z < c.Theatre.Zones.Length; z++)
        {
            var parts = new List<string>();
            var shore = c.Player.Afloat.Where(u => u.Zone == z && u.Item.IsShore).ToList();
            if (shore.Count > 0) parts.Add("Yours ashore: " + Commands.Count(shore));
            var theirShore = c.Neighbour.Afloat.Where(u => u.Zone == z && u.Item.IsShore).ToList();
            if (theirShore.Count > 0 && c.Phase != Phase.Peace) parts.Add("Theirs ashore: " + Commands.Count(theirShore));
            if (c.Mines.TryGetValue(z, out int mines) && mines > 0) parts.Add($"{mines} mines");
            else if (c.Phase == Phase.Peace && z == c.Player.MineZone && c.Player.MinesInStock > 0) parts.Add($"{c.Player.MinesInStock} mines to be laid in war");
            if (c.Phase != Phase.Peace && c.Controls.TryGetValue(z, out var control) && control != Control.Nobody)
                parts.Add(control switch { Control.Player => "Held by you", Control.Neighbour => "Held by the enemy", _ => "Contested" });
            zoneNotes[z].Text = string.Join("\n", parts);
        }
    }

    static GroupOfUnits MakeGroup(Kind kind, List<SacredDefence.Unit> units, int zone, int destination, bool enemy = false)
    {
        if (zone < 0 || zone >= zones.Length) return null;
        var view = Singleton<CampaignViewModel>.Instance;
        GroupOfUnits group = kind == Kind.Aircraft
            ? new CampaignAircraft(view) { Speed = 0f, OnMission = true }
            : new CampaignShip(view) { Speed = 0f, OnMission = true };
        string noun = kind == Kind.Aircraft ? "aircraft" : kind == Kind.Submarines ? (units.Count == 1 ? "submarine" : "submarines") : (units.Count == 1 ? "ship" : "ships");
        group.Name = enemy ? $"Enemy, {units.Count} {noun}" : $"{units.Count} {noun}";
        var side = enemy ? MissionEditorViewModel.Side.Red : MissionEditorViewModel.Side.Blue;
        group.GroupSide = side;
        group.Nation = enemy ? "Iran" : "US";
        var metadata = Singleton<UnitMetadataProvider>.Instance;
        metadata.EnsureStart();
        var members = new ObservableCollection<SeapowerUI.ViewModels.Unit>();
        foreach (var u in units)
        {
            var member = NewUnit(metadata, group, u.Item.Key, kind);
            if (member != null) members.Add(member);
        }
        if (members.Count == 0) return null;
        group.Units = members;
        var category = kind == Kind.Aircraft ? UnitCategory.Aircrafts : kind == Kind.Submarines ? UnitCategory.Submarines : UnitCategory.Vessels;
        group.GroupCategory = category;
        group.VisualType = kind == Kind.Aircraft ? MapVisualType.Air : kind == Kind.Submarines ? MapVisualType.Submarine : MapVisualType.Surface;
        group.GroupFormationType = kind == Kind.Aircraft ? MissionEditorViewModel.FormationType.Vic : MissionEditorViewModel.FormationType.Circle;
        var (posture, brush) = CampaignMain.GetVisualPostureAndColour(side);
        group.VisualPosture = posture;
        group.UnitColorBrush = brush;
        // Ships at the zone's point, submarines a little south of it and aircraft a little north, so none hides another.
        var anchor = zones[zone].Anchor;
        var at = new GeoPosition(anchor._latitude + (kind == Kind.Aircraft ? 0.08 : kind == Kind.Submarines ? -0.08 : 0), anchor._longitude + (enemy ? 0.12 : 0));
        group.GroupLocation = at;
        if (group is CampaignShip ship) ship.SetLocation(at);
        else if (group is CampaignAircraft aircraft) aircraft.SetLocation(at);
        // A force under orders shows its route to where it is going.
        if (destination != zone && destination >= 0 && destination < zones.Length)
            group.Waypoints = new ObservableCollection<GeoPosition> { zones[destination].Anchor };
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

    /// <summary>Sends the units of one of our groups to the zone under the pointer, through the campaign's own orders.</summary>
    internal static void OrderTo(object selected, GeoPosition at)
    {
        List<int> ids;
        if (MapPanel.Model.Picked.Count > 0) ids = MapPanel.Model.Picked.ToList();
        else if (selected is GroupOfUnits group && groups.TryGetValue(group, out var inGroup)) ids = inGroup;
        else
        {
            Say(selected is GroupOfUnits g && enemyGroups.Contains(g)
                ? "That is an enemy force. Select one of yours, then right-click the zone it should go to."
                : "Select one of your forces, or pick units in the fleet list, then right-click the zone they should go to.");
            return;
        }
        int zone = zones == null ? -1 : Geography.ZoneAt(zones, at);
        if (zone < 0)
        {
            Say("That is not one of the theatre's zones.");
            return;
        }
        var theatre = Session.Commands.Campaign.Theatre;
        int sent = 0;
        string refused = null;
        foreach (int id in ids)
        {
            var answer = Session.Answer($"station {id} {zone + 1}");
            if (answer.Any(a => a.Contains("ordered to"))) sent++;
            else refused ??= answer.FirstOrDefault();
        }
        Say(sent > 0
            ? $"{sent} of {ids.Count} ordered to {theatre.Zones[zone]}." + (refused != null ? " " + refused : "")
            : refused ?? "No orders given.");
        if (sent > 0) MapPanel.Model.Picked.Clear();
        Sync();
        RefreshPanel();
    }

    static UIElement clock;

    /// <summary>
    /// The game's clock and time controls, which run its campaign in real time. Ours moves in months and days, from the
    /// NEXT button, so they are hidden while our map is open.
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
        Grid.SetRow(panel, 0);
        Grid.SetColumnSpan(panel, 2);
        grid.Children.Insert(Math.Min(1, grid.Children.Count), panel);
    }

    internal static void Say(string text) => panelModel?.Show(text);

    internal static void RefreshPanel() => panelModel?.Refresh();

    /// <summary>Back to the main menu: our parts off the map, the scene unloaded, the game's campaign path put back.</summary>
    internal static AsyncOperation Close()
    {
        if (!Active) return null;
        Active = false;
        Part("the selection", () => Singleton<CampaignViewModel>.Instance.PropertyChanged -= OnViewChanged);
        zoneNotes.Clear();
        foreach (var old in enemyGroups) Part("an enemy group", () => Singleton<CampaignMain>.Instance?.GroupsToRemove.Add(old));
        enemyGroups.Clear();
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
        foreach (var old in groups.Keys) Part("a group", () => Singleton<CampaignMain>.Instance?.GroupsToRemove.Add(old));
        groups.Clear();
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
    /// Fights one of the day's battles in Sea Power. A mission loads only from the main menu, so the map closes first,
    /// and the battle starts once its scene has gone. The map opens again after the battle, or at once if it never starts.
    /// </summary>
    internal static void Fight(int zone)
    {
        var unload = Close();
        BattleWatcher.Instance.StartCoroutine(FightWhenClosed(unload, zone));
    }

    static IEnumerator FightWhenClosed(AsyncOperation unload, int zone)
    {
        while (unload != null && !unload.isDone) yield return null;
        yield return null;
        try
        {
            BattleMission.Launch(Session.Commands.Campaign, zone);
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Battle launch failed: {e}");
            openingMessage = $"The battle could not be started in Sea Power: {e.Message}";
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
    static bool Prefix(CampaignViewModel.CampaignDefaultInteractionState __instance, object v, RoutedEventArgs args, GeoPosition mousePosition, ref HitTestResultBehavior __result)
    {
        if (!MapSession.Active) return true;
        try
        {
            if (!(args is MouseEventArgs mouse) || mouse.RightButton != MouseButtonState.Pressed) return true;
            MapSession.OrderTo(__instance.ViewModel?.SelectedGroup, mousePosition);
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
