using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Runs a watched campaign (Scenario.Spectate), where the computer plays both sides. Once a second, while the game is not
/// paused:
/// <list type="bullet">
/// <item>In peace it jumps a month at a time, until the war starts. Each jump stops early for news, as a player's does.</item>
/// <item>In war it lets the game fight while the two sides are in contact, and jumps a day once contact has been broken
/// for QuietMinutes of game time. A jump stopped by the war, as when aircraft are about to meet, also leaves the game
/// QuietMinutes to fight it out.</item>
/// <item>After each jump it waits PauseSeconds, so the jump's result can be read.</item>
/// <item>In war it sets the defender's units weapons free once each, as the computer's own units are. The limits on firing
/// still tighten them where their side may not start a fight.</item>
/// <item>In war it has the game's own AI fly the defender's aircraft as it flies the enemy's: see Flying.</item>
/// </list>
/// Pause the game to stop it. Both sides' ships and aircraft stay under the player's hand: an order given still holds.
/// </summary>
static class Spectator
{
    /// <summary>Real seconds between the end of one jump and the next. A design choice.</summary>
    const float PauseSeconds = 5f;
    /// <summary>Game minutes without contact before the next jump in war: as long as the game's own wait to show contact
    /// broken. A design choice.</summary>
    const double QuietMinutes = 30;

    static float nextAt;
    /// <summary>The game second before which the game plays on, after a jump the war stopped.</summary>
    static double playUntil;
    static bool wasJumping;
    static readonly HashSet<ObjectBase> freed = new HashSet<ObjectBase>();

    /// <summary>
    /// Whether the game's AI commands the defender's units now: in war, in a watched campaign. It then does for them what it
    /// does for the enemy's. Bases and carriers launch fighters, radar aircraft, patrols and strikes; ships launch
    /// anti-submarine helicopters; jammers take their stations; submarines attack and evade.
    /// </summary>
    internal static bool Flying => BattleWatcher.Plan is { Campaign: true } && Session.Commands?.Campaign is { Spectate: true, Phase: Phase.War };

    /// <summary>The side whose aircraft the game's AI leaves to a person: the player's, or none while Flying. The game's own
    /// checks read this: see SpectatorFlightDecks.</summary>
    internal static Taskforce HandFlown() => Flying ? null : Globals._playerTaskforce;

    /// <summary>Whether the game's submarine AI has been given the defender's units.</summary>
    static bool commands;

    /// <summary>Turns the game's AI on for the defender's flight decks and submarines, or off again.</summary>
    static void Command(bool on)
    {
        // The mission file turns the AI of the player's airfields off.
        foreach (var o in Singleton<ObjectsManager>.Instance?._listOfAllUnits?.ToList() ?? new List<ObjectBase>())
            if (o != null && !o.IsDestroyed && o._taskforce == Globals._playerTaskforce && Formations.AirBase(o)) o._obp._flightDeck._aiDisabled = !on;
        if (commands == on) return;
        commands = on;
        DM._subAIAppliesToPlayer = on;
    }

    internal static void Drop()
    {
        if (commands) DM._subAIAppliesToPlayer = false;
        commands = false;
        nextAt = 0;
        playUntil = double.NegativeInfinity;
        wasJumping = false;
        freed.Clear();
    }

    internal static void Tick(BattleWatcher w, Campaign c)
    {
        if (c == null || !c.Spectate) return;
        Command(Flying);
        if (c.Phase == Phase.War) Free();
        if (w.IsJumping) { wasJumping = true; return; }
        if (wasJumping)
        {
            wasJumping = false;
            nextAt = Time.realtimeSinceStartup + PauseSeconds;
            playUntil = c.Phase == Phase.War && c.LastJump is { Stop: not JumpStop.Done } ? GameTime.missionElapsedTime + QuietMinutes * 60 : double.NegativeInfinity;
        }
        if (Time.realtimeSinceStartup < nextAt || GameTime.IsPaused() || !BattleWatcher.CanJump) return;
        int hours;
        if (c.Phase == Phase.Peace) hours = 720;
        else if (BattleWatcher.InContactNow || c.Phase == Phase.War && (w.QuietForMinutes < QuietMinutes || GameTime.missionElapsedTime < playUntil)) return;
        else hours = 24;
        nextAt = Time.realtimeSinceStartup + PauseSeconds;
        w.Jump(hours);
    }

    /// <summary>The defender's units in the scene that hold their fire for a target to be named, set weapons free once.</summary>
    static void Free()
    {
        var side = Globals._playerTaskforce;
        var objects = Singleton<ObjectsManager>.Instance?._listOfAllObjects;
        if (side == null || objects == null) return;
        foreach (var o in objects.ToList())
        {
            if (o == null || o.IsDestroyed || !o.isUnit() || o._taskforce != side || freed.Contains(o)) continue;
            freed.Add(o);
            // The game's options may have aircraft take off holding fire.
            if (o._weaponStatus == ObjectBase.WeaponStatus.Tight || o.IsAirUnit && o._weaponStatus == ObjectBase.WeaponStatus.Hold) o._weaponStatus = ObjectBase.WeaponStatus.Free;
        }
    }
}

/// <summary>
/// Lets the game's AI fly the player's aircraft while Spectator.Flying. The game skips the player's side in three places,
/// each by comparing a unit's side with Globals._playerTaskforce: the missions of bases and carriers, anti-submarine
/// helicopters, and jammers. There, the comparison is made with Spectator.HandFlown instead.
/// </summary>
[HarmonyPatch]
static class SpectatorFlightDecks
{
    static IEnumerable<MethodBase> TargetMethods() => new MethodBase[]
    {
        AccessTools.Method(typeof(AI), "HandleCarrierFunctions"),
        AccessTools.Method(typeof(AI), "UpdateJammerPositioning"),
        AccessTools.Method(typeof(UnitFormation), nameof(UnitFormation.CheckAI)),
    };

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code, MethodBase original)
    {
        var field = AccessTools.Field(typeof(Globals), nameof(Globals._playerTaskforce));
        int changed = 0;
        foreach (var i in code)
        {
            if (i.opcode == OpCodes.Ldsfld && Equals(i.operand, field))
            {
                i.opcode = OpCodes.Call;
                i.operand = AccessTools.Method(typeof(Spectator), nameof(Spectator.HandFlown));
                changed++;
            }
            yield return i;
        }
        if (changed != 1) throw new InvalidOperationException($"{original.Name} checks the player's side {changed} times, not once.");
    }
}
