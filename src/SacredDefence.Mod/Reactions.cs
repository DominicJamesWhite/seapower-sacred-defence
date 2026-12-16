using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// Tells the campaign's commanders of news as it comes, between the ten-minute steps, so they give orders at once: an enemy
/// ship or submarine newly found or well away from where it was last reported, or a ship of theirs hit or lost. Checked each
/// second. A staff takes ReactSeconds of game time between one set of orders and the next.
/// </summary>
static class Reactions
{
    /// <summary>The least game seconds between reactions: time for a report to be read, weighed and passed on. A design
    /// choice.</summary>
    const double ReactSeconds = 120;
    /// <summary>Game seconds after which a contact found again is news, and how far a ship or a submarine must have moved, in
    /// km. Design choices.</summary>
    const double ForgetSeconds = 1800, ShipKm = 8, SubmarineKm = 3;
    /// <summary>The share of a ship's strength lost since the last report that is news. A design choice.</summary>
    const double HurtShare = 0.05;

    static readonly Dictionary<(int side, int id), (double x, double y, double at)> told = new Dictionary<(int, int), (double, double, double)>();
    static readonly Dictionary<int, double> hurt = new Dictionary<int, double>();
    static double reactedAt = double.NegativeInfinity;

    internal static void Drop()
    {
        told.Clear();
        hurt.Clear();
        reactedAt = double.NegativeInfinity;
    }

    /// <summary>The line that reports the news to the campaign, or null if there is none or the staff are still busy. Damage is
    /// each live unit's, by campaign id.</summary>
    internal static string News(Campaign c, double now, IEnumerable<(int id, int side, double damage)> units)
    {
        if (c.Phase != Phase.War) { Drop(); return null; }
        // Damage already told, and ships that were there at the last report: one missing since is lost, or has left.
        var state = units.Where(u => u.side == 2 || c.Spectate).ToDictionary(u => u.id, u => u.damage);
        bool news = hurt.Any(h => !state.ContainsKey(h.Key)) || state.Any(u => hurt.TryGetValue(u.Key, out double before) && u.Value >= before + HurtShare);
        foreach (var u in state)
            if (!hurt.ContainsKey(u.Key)) hurt[u.Key] = u.Value;
        var parts = new List<string>();
        news |= Side(c, Globals._enemyTaskforce, 2, 1, now, parts);
        if (c.Spectate) news |= Side(c, Globals._playerTaskforce, 1, 2, now, parts);
        if (!news || now - reactedAt < ReactSeconds) return null;
        reactedAt = now;
        hurt.Clear();
        foreach (var u in state) hurt[u.Key] = u.Value;
        foreach (var p in parts)
        {
            var f = p.Split(':');
            told[(int.Parse(f[0]), int.Parse(f[1]))] = (double.Parse(f[2], CultureInfo.InvariantCulture), double.Parse(f[3], CultureInfo.InvariantCulture), now);
        }
        return ("tactical react " + string.Join(" ", parts)).TrimEnd();
    }

    /// <summary>Adds what a side tracks now, each as side:id:x km:y km. Returns whether any of it is news.</summary>
    static bool Side(Campaign c, Taskforce viewer, int number, int foe, double now, List<string> parts)
    {
        var tracks = viewer?.PlottingTable?.Vehicles;
        if (tracks == null) return false;
        bool news = false;
        var ids = BattleWatcher.LiveUnits().Where(u => u.side == foe && (u.unit is Vessel || u.unit is Submarine)).GroupBy(u => u.unit).ToDictionary(g => g.Key, g => g.First().id);
        foreach (var v in tracks)
        {
            if (v?.Object == null || !v.HasLiveTrack || !v.PositionEstimate.HasValue || !ids.TryGetValue(v.Object, out int id)) continue;
            var at = v.PositionEstimate.Value.Item1;
            var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude);
            parts.Add(FormattableString.Invariant($"{number}:{id}:{x:0.##}:{y:0.##}"));
            if (!told.TryGetValue((number, id), out var last) || now - last.at > ForgetSeconds
                || Math.Sqrt((x - last.x) * (x - last.x) + (y - last.y) * (y - last.y)) > (v.Object is Submarine ? SubmarineKm : ShipKm)) news = true;
        }
        return news;
    }
}
