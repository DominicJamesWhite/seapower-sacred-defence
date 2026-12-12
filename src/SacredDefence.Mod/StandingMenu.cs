using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;
using UniRx;

namespace SacredDefence.Mod;

/// <summary>
/// The XO ORDERS menu, a force's standing orders: Hold, Patrol, Escort, Cover, Port, and the limits at which it goes home.
/// Cover lists the player's sites, each with a choice of the station's distance from it. It is in the
/// game's own right-click menu for the player's ships, submarines and formations, on the map and in the Formation Manager,
/// and opens from the force's task in the Formation Manager and from its patrol's label on the map.
/// </summary>
static class StandingMenu
{
    /// <summary>One of the player's forces: its leader, its ships with the leader first, and its name.</summary>
    internal sealed class Force
    {
        public int Lead;
        public List<int> Ids;
        public List<Unit> Ships;
        public string Name;
        public StandingOrders Orders => Ships[0].Standing;
        public StandingTask Task => Orders?.Task ?? StandingTask.Hold;
    }

    static Campaign C => Session.Commands?.Campaign;

    /// <summary>The player's forces in the mission: its formations, and its ships in none.</summary>
    internal static List<Force> Forces()
    {
        var c = C;
        if (c == null) return new List<Force>();
        var units = c.Human.Afloat.Where(Campaign.Groupable).ToDictionary(u => u.Id);
        return BattleWatcher.Forces().Select(f => (f.name, ships: f.ids.Where(units.ContainsKey).Select(id => units[id]).ToList())).Where(f => f.ships.Count > 0)
            .Select(f => new Force { Lead = f.ships[0].Id, Ships = f.ships, Ids = f.ships.Select(u => u.Id).ToList(), Name = f.name ?? NameOf(f.ships[0]) }).ToList();
    }

    internal static Force ForceOf(int id) => Forces().FirstOrDefault(f => f.Ids.Contains(id));

    internal static string NameOf(Unit u) => u.ShipName ?? u.Name;

    /// <summary>Gives a force an order, as a typed line.</summary>
    /// <summary>Gives a force an order, as a typed line. A new task is the human's latest order, so it takes over at once
    /// in the tactical view: the force's waypoints there are cleared, and it follows the task (BattleWatcher.FollowNow).
    /// A change of limits leaves its waypoints alone.</summary>
    internal static void Order(Force f, string order)
    {
        Send($"standing {string.Join(",", f.Ids)} {order}");
        if (!order.StartsWith("limits")) BattleWatcher.FollowNow(f.Ids);
    }

    internal static void Send(string line)
    {
        try
        {
            Session.Answer(line);
            StandingMap.Refresh();
            StandingColumn.Refresh();
            JumpDisplay.Refresh();
        }
        catch (Exception e) { Entry.Log.LogError($"Standing orders: {e}"); }
    }

    internal static string Patrol(double x, double y, double km) => FormattableString.Invariant($"patrol {x:0.##} {y:0.##} {km:0.##}");

    /// <summary>A force's limits by name: what it has, and what the fleet has.</summary>
    internal static (string name, double own, double fleet)[] Limits(Campaign c, StandingOrders o) => new[]
    {
        ("Fuel", o?.FuelLimit ?? double.NaN, c.FleetFuelLimit),
        ("Strength", o?.StrengthLimit ?? double.NaN, c.FleetStrengthLimit),
        ("Weapons", o?.WeaponsLimit ?? double.NaN, c.FleetWeaponsLimit),
    };

    /// <summary>Sets one of a force's own limits. NaN gives it the fleet's again.</summary>
    internal static void Limit(Force f, int which, double share)
    {
        var now = Limits(C, f.Orders).Select(l => l.own).ToArray();
        now[which] = share;
        Order(f, "limits " + string.Join(" ", now.Select(v => double.IsNaN(v) ? "-" : FormattableString.Invariant($"{v * 100:0.##}"))));
    }

    /// <summary>Moves one of the fleet's limits up or down.</summary>
    internal static void StepFleet(int which, double by)
    {
        var now = Limits(C, null).Select(l => l.fleet).ToArray();
        now[which] = Step(now[which], by);
        Send("standing all limits " + string.Join(" ", now.Select(v => FormattableString.Invariant($"{v * 100:0.##}"))));
    }

    internal static double Step(double share, double by) => Math.Max(0, Math.Min(0.95, Math.Round((share + by) * 20) / 20));

    static ContextMenuItem Item(string label, bool on, Action act) => new ContextMenuItem(label, (TrulyObservableCollection<ContextMenuItem>)null,
        new DelegateCommand(_ => act()), isChecked: new ReactiveProperty<bool>(on).ToReadOnlyReactiveProperty());

    static ContextMenuItem Under(string label, IEnumerable<ContextMenuItem> items) =>
        new ContextMenuItem(label, new TrulyObservableCollection<ContextMenuItem>(items));

    internal static TrulyObservableCollection<ContextMenuItem> Items(int id)
    {
        var c = C;
        var f = ForceOf(id);
        var all = new TrulyObservableCollection<ContextMenuItem>();
        if (c == null || f == null) return all;
        all.Add(Item("Hold", f.Task == StandingTask.Hold, () => Order(f, "hold")));
        all.Add(Item("Patrol", f.Task == StandingTask.Patrol, () => RingPicker.Start((x, y, km) => Order(f, Patrol(x, y, km)))));
        all.Add(Item("Escort", f.Task == StandingTask.Escort, () => PointPicker.Start(ship: true, (x, y) => Escort(f, x, y))));
        var sites = c.SitesOf(c.Human).OrderByDescending(s => s.Value).ToList();
        if (sites.Count > 0) all.Add(Under(f.Task == StandingTask.Cover ? $"Cover {c.SiteById(f.Orders.SiteId)?.Name}" : "Cover", sites.Select(s => Under(s.Name, CoverItems(c, f, s)))));
        all.Add(Item("Port", f.Task == StandingTask.Port, () => Order(f, "port")));
        all.Add(Under("Home %", Limits(c, f.Orders).Select((l, i) =>
        {
            bool fleet = double.IsNaN(l.own);
            var steps = new List<ContextMenuItem> { Item($"Fleet {l.fleet * 100:0}", fleet, () => Limit(f, i, double.NaN)) };
            steps.AddRange(new[] { 0, 20, 25, 30, 40, 50, 75, 90 }.Select(p => Item(p == 0 ? "Off" : $"{p}", !fleet && Math.Abs(l.own * 100 - p) < 0.5, () => Limit(f, i, p / 100.0))));
            double now = fleet ? l.fleet : l.own;
            return Under($"{l.name} {(now <= 0 ? "Off" : $"{now * 100:0}")}", steps);
        })));
        return all;
    }

    /// <summary>Distances, in nautical miles, a force covering a site may stand from it, besides the picket's. Design choices.</summary>
    static readonly int[] CoverMiles = { 5, 10, 20, 30, 40 };

    /// <summary>The distances a force may cover a site from: the picket the rules choose with none given, within its
    /// anti-air missiles' reach of the site, and some fixed ones.</summary>
    static IEnumerable<ContextMenuItem> CoverItems(Campaign c, Force f, Site s)
    {
        bool here = f.Task == StandingTask.Cover && f.Orders.SiteId == s.Id;
        double picket = Campaign.CoverKmOf(f.Ships);
        double now = here ? f.Orders.CoverKm : double.NaN;
        bool Near(double km) => Math.Abs(now - km) < 0.5;
        yield return Item($"Picket {picket / Tuning.KmPerNauticalMile:0} nm", here && Near(picket), () => Order(f, $"cover {s.Id}"));
        foreach (int nm in CoverMiles)
        {
            double km = nm * Tuning.KmPerNauticalMile;
            yield return Item($"{nm} nm", here && Near(km), () => Order(f, FormattableString.Invariant($"cover {s.Id} {km:0.##}")));
        }
    }

    /// <summary>Has a force escort the force with the ship nearest a point. It follows that force's leader first.</summary>
    static void Escort(Force f, double x, double y)
    {
        var near = Forces().Where(o => o.Lead != f.Lead)
            .SelectMany(o => o.Ids.Select(id => (force: o, at: BattleWatcher.KmOf(id)))).Where(o => o.at != null)
            .OrderBy(o => Math.Pow(o.at.Value.x - x, 2) + Math.Pow(o.at.Value.y - y, 2)).FirstOrDefault();
        if (near.force != null) Order(f, "escort " + string.Join(",", near.force.Ids));
    }

    /// <summary>Opens the menu at the pointer.</summary>
    internal static void Open(int id)
    {
        var menu = MainGameView.Instance?.ContextMenuCanvas?.ContextMenu;
        var items = Items(id);
        if (menu == null || items.Count == 0) return;
        menu.ItemsSource = items;
        menu.IsOpen = true;
    }

    /// <summary>Adds the menu to one of the game's.</summary>
    internal static void AddTo(TrulyObservableCollection<ContextMenuItem> menu, ObjectBase unit)
    {
        try
        {
            if (menu == null || BattleWatcher.IdOf(unit) is not int id) return;
            var items = Items(id);
            if (items.Count > 0) menu.Add(new ContextMenuItem("XO orders", items));
        }
        catch (Exception e) { Entry.Log.LogWarning($"Standing orders: {e.Message}"); }
    }
}

[HarmonyPatch(typeof(ObjectBaseViewModel), nameof(ObjectBaseViewModel.GetContextMenuItems))]
static class ShipMenuPatch
{
    static void Postfix(ObjectBaseViewModel __instance, TrulyObservableCollection<ContextMenuItem> __result) => StandingMenu.AddTo(__result, __instance._objectBase);
}

[HarmonyPatch(typeof(UnitFormation), nameof(UnitFormation.GetContextMenuItems))]
static class FormationMenuPatch
{
    static void Postfix(UnitFormation __instance, TrulyObservableCollection<ContextMenuItem> __result) => StandingMenu.AddTo(__result, __instance.LeaderStation?.UnitObject);
}
