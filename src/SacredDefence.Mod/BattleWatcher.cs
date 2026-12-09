using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Follows a battle fought in Sea Power. Once the mission has loaded, it finds the ship the game made for each
/// campaign unit, then notes once a second whether each is sunk, how damaged it is and how many missiles and
/// torpedoes it has left. When the player is back at the main menu, it hands the last notes to the campaign as a
/// "result" order and opens the campaign map again.
/// </summary>
public class BattleWatcher : MonoBehaviour
{
    internal static BattlePlan Plan;
    internal static BattleWatcher Instance { get; private set; }

    void Awake() => Instance = this;

    sealed class Watched
    {
        public Placed Placed;
        public ObjectBase Unit;
        public int StartRounds;
        public bool Sunk;
        public double Damage;
        public int Rounds;
    }

    List<Watched> watched;
    bool inMission;
    float nextCheck, missionSeenAt;

    void Update()
    {
        if (Plan == null || Time.realtimeSinceStartup < nextCheck) return;
        nextCheck = Time.realtimeSinceStartup + 1f;
        try { Tick(); }
        catch (Exception e)
        {
            Entry.Log.LogError($"Battle watcher: {e}");
        }
    }

    void Tick()
    {
        if (Singleton<MissionManager>.InstanceExists(false))
        {
            if (!inMission) missionSeenAt = Time.realtimeSinceStartup;
            inMission = true;
            // The mission's units appear over the first seconds of loading.
            if (watched == null || watched.Any(w => w.Unit == null && !w.Sunk && Time.realtimeSinceStartup - missionSeenAt < 60f)) Match();
            Note();
            return;
        }
        if (!inMission || !MenuButton.AtMainMenu) return;
        if (!(Singleton<MenuSystemViewModel>.Instance.CurrentWindow is MainMenuView)) return;
        Finish();
    }

    /// <summary>Pairs each placed unit with an unclaimed unit of the same type on the same side.</summary>
    void Match()
    {
        var objects = Singleton<ObjectsManager>.Instance._listOfAllObjects;
        if (objects == null) return;
        watched ??= Plan.Units.Select(p => new Watched { Placed = p }).ToList();
        var claimed = new HashSet<ObjectBase>(watched.Where(w => w.Unit != null).Select(w => w.Unit));
        foreach (var w in watched.Where(w => w.Unit == null))
        {
            var side = w.Placed.Side == 1 ? Globals._playerTaskforce : Globals._enemyTaskforce;
            var unit = objects.FirstOrDefault(o => o != null && !claimed.Contains(o) && o._taskforce == side && o._obp?._objectIniName == w.Placed.Type);
            if (unit == null) continue;
            claimed.Add(unit);
            w.Unit = unit;
            w.StartRounds = w.Rounds = Rounds(unit);
        }
    }

    /// <summary>Sunk, damage and rounds left for each unit still in the scene. A unit gone from the scene keeps its last note.</summary>
    void Note()
    {
        foreach (var w in watched)
        {
            if (w.Unit == null) continue;
            if (w.Unit.IsDestroyed) w.Sunk = true;
            var c = w.Unit.Compartments;
            if (c != null) w.Damage = Math.Max(w.Damage, 1.0 - Math.Min(c.IntegrityPercentage, 100f - c.FloodingPercentage) / 100.0);
            w.Rounds = Rounds(w.Unit);
        }
    }

    /// <summary>Rounds in a unit's launchers and their magazines: missiles, torpedoes and rockets, but not shells.</summary>
    static int Rounds(ObjectBase unit)
    {
        var launchers = unit._obp?._launcherWeapons;
        if (launchers == null) return 0;
        int loaded = launchers.Where(l => l != null).Sum(l => l._loadedAmmunitionCount.Values.Sum());
        int stored = launchers.Where(l => l?._vwp?._associatedMagazine != null).Select(l => l._vwp._associatedMagazine).Distinct().Sum(m => m.getTotalAmmunitionCount());
        return loaded + stored;
    }

    void Finish()
    {
        var plan = Plan;
        var list = watched ?? new List<Watched>();
        Plan = null;
        watched = null;
        inMission = false;

        var parts = list.Select(w =>
        {
            var o = new UnitOutcome
            {
                UnitId = w.Placed.UnitId,
                Sunk = w.Sunk,
                DamageShare = Math.Min(1, w.Damage),
                MissilesFired = Math.Max(0, w.StartRounds - w.Rounds),
            };
            double left = w.StartRounds > 0 ? (double)w.Rounds / w.StartRounds : 1;
            return Commands.Encode(o, left);
        });
        Entry.Log.LogInfo($"Battle in zone {plan.Zone + 1} over: {list.Count(w => w.Sunk)} sunk, {list.Count(w => w.Unit == null)} never found in the scene.");
        Session.Run($"result {plan.Zone} " + string.Join(" ", parts));
        var c = Session.Commands.Campaign;
        MapSession.openingMessage = $"Battle in {c.Theatre.Zones[plan.Zone]} over: {list.Count(w => w.Sunk && w.Placed.Side == 2)} enemy sunk, {list.Count(w => w.Sunk && w.Placed.Side == 1)} of yours lost."
                                    + (c.PendingBattles.Count > 0 ? " More battles are waiting." : "");
        MapSession.Open();
    }
}
