using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Logs where the game's ObjectBase.HandleEngageTasks fails. A ship that throws there every frame keeps a task it can
/// never finish, and the game's update loop skips the units after it in that frame.
/// <list type="bullet">
/// <item>A Harmony finalizer sees the error before it is thrown again, with its original stack. Sea Power Survivors
/// patches the same method and throws the error again, which loses that stack in the game's own log.</item>
/// <item>Survivors also records which of the method's list reads was out of range and what changed the task list while
/// the method ran. That record is read here if Survivors is loaded.</item>
/// <item>Each ship is logged at most once every 30 seconds, with a count of the errors since.</item>
/// </list>
/// It changes nothing: the error goes on as before.
/// </summary>
[HarmonyPatch(typeof(ObjectBase), nameof(ObjectBase.HandleEngageTasks))]
static class EngageErrors
{
    const double ReportEverySeconds = 30;

    static readonly Dictionary<ObjectBase, (double at, int since)> reported = new();
    static FieldInfo badRead, change, stage;
    static bool looked;

    static Exception Finalizer(ObjectBase __instance, Exception __exception)
    {
        if (__exception == null || __instance == null) return __exception;
        try
        {
            double now = GameTime.missionElapsedTime;
            reported.TryGetValue(__instance, out var last);
            if (last.at > 0 && now - last.at < ReportEverySeconds)
            {
                reported[__instance] = (last.at, last.since + 1);
                return __exception;
            }
            reported[__instance] = (now, 0);
            Entry.Log.LogWarning(Describe(__instance, __exception, last.since, now));
        }
        catch (Exception e) { Entry.Log.LogWarning($"Engage error log failed: {e.Message}"); }
        return __exception;
    }

    static string Describe(ObjectBase ship, Exception error, int since, double now)
    {
        string side = ship._taskforce == Globals._playerTaskforce ? "player" : ship._taskforce == Globals._enemyTaskforce ? "enemy" : "other";
        var sb = new StringBuilder($"Engage error: {ship.getUIDAndName()} ({side}) at {now / 60:0.0} min, {since} more since the last report");
        sb.Append($"\n  state {ship.StateMachine?.CurrentStateName}, alignments {ship._alignmentTasks.Count}, in formation {ship.FollowingFormation}");
        var tasks = ship._currentEngageTasks;
        for (int i = 0; i < tasks.Count; i++)
        {
            var t = tasks[i];
            if (t == null) { sb.Append($"\n  task {i}: null"); continue; }
            string target = t._targetObject == null ? "a position" : $"{t._targetObject.getUIDAndName()}{(t._targetObject.IsDestroyed ? " (destroyed)" : "")}";
            sb.Append($"\n  task {i}: {t._ammoId} at {target}, shots {t._shotsToFire}, auto {t._isAutoAttack}, age {now - t.CreationTime:0} s, " +
                      $"weapon type {t._ammunition?._ap?._type}");
        }
        foreach (var w in ship._obp?._weaponSystems?.Where(w => w != null && w._executingEngageTask) ?? Enumerable.Empty<WeaponSystem>())
            sb.Append($"\n  engaging: {w._vwp?._sectionName} ({w.GetType().Name}) at {w._targetObject?.getUIDAndName() ?? "a position"}, state {w._engageState}");
        FindSurvivors();
        if (badRead != null)
        {
            sb.Append($"\n  Survivors: stage {stage?.GetValue(null)}; bad read {badRead.GetValue(null) ?? "none of the loop's own"}");
            if (change?.GetValue(null) is string changed) sb.Append($"\n  task list changed during the loop: {changed}");
        }
        sb.Append($"\n  {error}");
        return sb.ToString();
    }

    /// <summary>Survivors' record of the failing read, if Survivors is loaded.</summary>
    static void FindSurvivors()
    {
        if (looked) return;
        looked = true;
        var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("SeapowerSurvivors.EngageLoopGuard", false)).FirstOrDefault(t => t != null);
        if (type == null) return;
        const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
        (badRead, change, stage) = (type.GetField("badRead", flags), type.GetField("change", flags), type.GetField("stage", flags));
    }

    /// <summary>Forgets the ships of a mission that has ended.</summary>
    internal static void Drop() => reported.Clear();
}
