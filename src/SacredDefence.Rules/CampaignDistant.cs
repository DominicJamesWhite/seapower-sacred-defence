using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// A distant power: a great power with no coast in the region, which fights from its hosts' ports and airfields on the
/// facing coast.
/// <list type="bullet">
/// <item>Its home base is off the map, at the real position of its bloc's fleet base nearest the region by sea
/// (tools/passages.py). Its ships sail from there at 15 knots (Tuning.TypicalTransitKnots).</item>
/// <item>Its starting fleet is already in the region, at its hosts' ports and airfields.</item>
/// <item>New ships, refits and dock repairs are at home. A ship away is out of the theatre until the day it arrives, and
/// enters where the passage reaches the map.</item>
/// <item>Host ports refuel, rearm and mend light damage, as a foreign base does for the player. Hosts never withdraw.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Whether the opponent is a distant power.</summary>
    public bool Distant => Theatre.EntryArea >= 0;

    /// <summary>The distant power's bloc: West, East or China. Null for a neighbour.</summary>
    public string DistantBloc;

    /// <summary>The distant powers that may come to a place: the bloc that leans against the player's, East for a Western
    /// player and West for an Eastern one. A non-aligned player, or one whose opposite bloc cannot come, may meet any bloc
    /// that can.</summary>
    public static List<PlaceHome> DistantChoices(PlaceCells place, Alignment alignment)
    {
        var homes = place?.Homes ?? Array.Empty<PlaceHome>();
        string opposite = alignment == Alignment.West ? "East" : alignment == Alignment.East ? "West" : null;
        var choices = homes.Where(h => h.Bloc == opposite).ToList();
        return choices.Count > 0 ? choices : homes.ToList();
    }

    /// <summary>Days to sail a passage at 15 knots.</summary>
    public static int PassageDaysFor(int nm) => (int)Math.Ceiling(nm / (Tuning.TypicalTransitKnots * 24));

    /// <summary>One of the distant powers that may come, drawn from its own random numbers, so the rest of the campaign is
    /// the same either way.</summary>
    void ChooseDistantPower(int seed)
    {
        if (Scenario.Opponent != Opponent.DistantPower) return;
        var choices = DistantChoices(Theatre.Place, Scenario.Alignment);
        if (choices.Count == 0) return;
        var home = choices[new Random(seed ^ 0x2d5a1f).Next(choices.Count)];
        DistantBloc = home.Bloc;
        Theatre.DistantHome = home.Name;
        Theatre.EntryArea = home.Cell;
        Theatre.PassageDays = PassageDaysFor(home.Nm);
        NeighbourBloc = Suppliers.Blocs[home.Bloc == "East" ? 0 : home.Bloc == "West" ? 1 : 2];
    }

    /// <summary>The distant power's invented name, or null for a neighbour.</summary>
    public string DistantName => DistantBloc == null ? null : PlaceData.Powers.First(p => p.Bloc == DistantBloc).Name;

    /// <summary>The opponent's name inside a message: the distant power's or the facing nation's invented name, or "the
    /// neighbour" on a map with no real place. Start is true at the start of a sentence.</summary>
    public string Foe(bool start) => DistantName ?? Theatre.Place?.OpponentNation ?? (start ? "The neighbour" : "the neighbour");

    /// <summary>Sends a distant power's ship home, or keeps it there: it leaves the theatre and arrives where the passage
    /// ends after the passage and the extra days. It then makes for the host port.</summary>
    void SendHome(Unit u, int extraDays)
    {
        u.ArrivesDay = Today + Theatre.PassageDays + extraDays;
        u.Zone = Theatre.EntryArea;
        u.Destination = Theatre.AttackerPort;
        u.PlacedIn = -1;
        u.Route.Clear();
    }

    /// <summary>A distant power's heavily damaged ships in a host port sail home to a dock, are mended there, and sail back.
    /// The days in dock follow the dock rule (Tuning.DockRepairDays); a great power is taken to have docks to spare.
    /// Returns the ships still in port.</summary>
    List<Unit> SendDamagedHome(List<Unit> inPort)
    {
        var kept = new List<Unit>();
        foreach (var u in inPort)
        {
            if (u.Damage <= u.HitPoints * Tuning.LightDamageShare || u.ArrivesDay > Today) { kept.Add(u); continue; }
            double perDay = u.HitPoints * Tuning.DockRepairShareOfHitPoints / Tuning.DockRepairDays;
            int dockDays = (int)Math.Ceiling((u.Damage - u.HitPoints * Tuning.LightDamageShare) / perDay);
            u.Damage = u.HitPoints * Tuning.LightDamageShare;
            SendHome(u, Theatre.PassageDays + dockDays);
        }
        return kept;
    }
}
