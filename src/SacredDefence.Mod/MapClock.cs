using System;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// Runs the war on the game's own campaign clock while the campaign view is open. The game's time panel sets the speed,
/// up to 3000 times, and pauses it. Every 10 minutes of game time is one campaign step. A battle pauses the clock until
/// it is settled. In peace the clock is hidden and the campaign moves a month at a time.
/// </summary>
sealed class MapClock : MonoBehaviour
{
    /// <summary>
    /// The calendar year the campaign starts in, for the game's date display only. A placeholder: the campaign has no
    /// calendar of its own yet.
    /// </summary>
    internal const int FirstYear = 1980;

    /// <summary>Game seconds run since the last campaign step.</summary>
    double carried;
    bool shown;
    float refreshedAt;

    void Update()
    {
        if (!MapSession.Active)
        {
            carried = 0;
            shown = false;
            return;
        }
        try { Tick(); }
        catch (Exception e)
        {
            Entry.Log.LogError($"Campaign clock: {e}");
        }
    }

    void Tick()
    {
        var c = Session.Commands?.Campaign;
        if (c == null) return;
        MapSession.ExpireMessage();
        MapSession.Keys();
        bool live = c.AtWar && !c.InTactical && BattleWatcher.Plan == null;
        if (live != shown)
        {
            shown = live;
            MapSession.ShowClock(live);
            if (live) Pause();
        }
        if (!live)
        {
            carried = 0;
            MapSession.SetDate(c, 0);
            return;
        }
        if (c.PendingBattles.Count > 0)
        {
            if (!GameTime.IsPaused()) Pause();
            carried = 0;
            MapSession.SetDate(c, 0);
            return;
        }
        carried += GameTime.deltaTime;
        int steps = (int)(carried / (Tuning.StepMinutes * 60));
        if (steps > 0)
        {
            carried -= steps * Tuning.StepMinutes * 60;
            Session.Tick(steps * Tuning.StepMinutes);
            if (c.PendingBattles.Count > 0)
            {
                Pause();
                carried = 0;
                MapSession.BattlesWaiting();
            }
            MapSession.MoveForces();
        }
        Session.SaveIfDirty();
        MapSession.SetDate(c, carried);
        if (Time.realtimeSinceStartup - refreshedAt > 1f)
        {
            refreshedAt = Time.realtimeSinceStartup;
            MapSession.RefreshPanel();
        }
    }

    static void Pause()
    {
        GameTime.Pause();
        if (Singleton<InputHandler>.InstanceExists()) Singleton<InputHandler>.Instance.IsInPauseMode.Value = true;
    }
}
