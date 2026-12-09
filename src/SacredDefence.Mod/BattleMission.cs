using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SeaPower;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>One campaign unit placed in a battle mission.</summary>
sealed class Placed
{
    public int UnitId;
    public string Type;
    /// <summary>1 for the player's taskforce, 2 for the enemy's.</summary>
    public int Side;
}

/// <summary>A battle sent to Sea Power: the zone, and who was placed in it.</summary>
sealed class BattlePlan
{
    public int Zone;
    public readonly List<Placed> Units = new List<Placed>();
}

/// <summary>
/// Writes a mission for one of the day's battles and loads it the way the Scenarios menu's Play button does:
/// Globals.OpenMission, then MissionManager.DoLoad. That works only from the main menu. Both sides' ships and
/// submarines in the zone are placed 50 nautical miles apart. Shore sites and aircraft are left out.
/// </summary>
static class BattleMission
{
    static string MissionPath => Path.Combine(Application.persistentDataPath, "SacredDefence", "Sacred Defence battle.ini");

    /// <summary>Half the width of the map, each way from its centre.</summary>
    const float MapHalfEdgeNm = 120f;
    const float SeparationNm = 50f, SpacingNm = 2f, SubmarinesAheadNm = 8f;

    internal static void Launch(Campaign c, int zone)
    {
        if (!MenuButton.AtMainMenu) throw new InvalidOperationException("Battles can only start from the main menu.");
        if (BattleWatcher.Plan != null) throw new InvalidOperationException("A battle is already under way.");
        var ours = Fighting(c.Player, zone);
        var theirs = Fighting(c.Neighbour, zone);
        if (ours.Count == 0 || theirs.Count == 0)
        {
            Session.Run($"auto {zone + 1}");
            return;
        }

        var plan = new BattlePlan { Zone = zone };
        string ini = Mission(c, zone, ours, theirs, plan);
        string path = MissionPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, ini);
        IniHandler.invalidateCache(path);

        BattleWatcher.Plan = plan;
        Globals.OpenMission(path);
        try { MissionManager.DoLoad(); }
        catch
        {
            BattleWatcher.Plan = null;
            throw;
        }
        Entry.Log.LogInfo($"Battle in zone {zone + 1}: {ours.Count} of ours against {theirs.Count}: {path}");
    }

    /// <summary>A side's ships and submarines in the zone. Units in refit or laid up stay out.</summary>
    static List<Unit> Fighting(Side side, int zone) =>
        side.Afloat.Where(u => u.Zone == zone && (u.Item.IsSurface || u.Item.IsSubmarine) && !u.InRefit && u.Crew != Crew.None)
            .OrderBy(u => u.Id).ToList();

    /// <summary>Where the battle is fought: the middle of its cell on a real place; north-east of the Falklands for a map made by hand.</summary>
    static GeoPosition Centre(Campaign c, int zone) =>
        c.Theatre.Place != null ? new GeoPosition(c.Theatre.Place.Cells[zone].Lat, c.Theatre.Place.Cells[zone].Lon) : new GeoPosition(-50.5, -56.5);

    static string Mission(Campaign c, int zone, List<Unit> ours, List<Unit> theirs, BattlePlan plan)
    {
        var centre = Centre(c, zone);
        string place = c.Theatre.Zones[zone];
        bool limited = !c.PlayerMayAttack(zone);
        var ini = new StringBuilder();
        ini.AppendLine("; Written by Sacred Defence for one battle; rewritten for every battle.");
        ini.AppendLine();
        ini.AppendLine("[Language_en]");
        ini.AppendLine($"Name=Sacred Defence - {place}, {c.When}");
        ini.AppendLine($"Description=A battle of the campaign: your {ours.Count} ship(s) against {theirs.Count} in {place}.");
        ini.AppendLine("Taskforce1StartMessage=<size=40>Sacred Defence</size>|" +
                       $"Battle in {place}, {c.When.ToLowerInvariant()}." +
                       (limited ? "\\nYour government allows you only to return fire here." : "") +
                       "\\nEnd the mission from the pause menu when you are done. What was sunk and damaged goes back to the campaign.|Good luck");
        ini.AppendLine("Taskforce1DefeatMessage=<color=red>Your ships are lost</color>|End the mission to return to the campaign.");
        ini.AppendLine("Taskforce1VictoryMessage=Their ships are sunk|End the mission to return to the campaign.");
        ini.AppendLine();
        ini.AppendLine("[General]");
        ini.AppendLine("Type=Scenario");
        ini.AppendLine();
        ini.AppendLine("[Environment]");
        // Eight in the morning local time, four minutes of the clock for every degree of longitude.
        int zulu = (int)Math.Round(8 * 60 - centre._longitude * 4);
        zulu = (zulu % 1440 + 1440) % 1440;
        ini.AppendLine($"Date=1985,{c.Month % 12 + 1},15");
        ini.AppendLine($"Time={zulu / 60},{zulu % 60}");
        ini.AppendLine("ConvertTimeToLocal=False");
        ini.AppendLine($"SeaState={Math.Max(1, c.SeaState)}");
        ini.AppendLine(c.SeaState >= 7 ? "Clouds=Overcast\r\nWeather=Rain" : c.SeaState >= 6 ? "Clouds=Overcast" : "Clouds=Scattered");
        ini.AppendLine("WindDirection=SW");
        ini.AppendLine(Invariant($"MapCenterLatitude={centre._latitude:F4}"));
        ini.AppendLine(Invariant($"MapCenterLongitude={centre._longitude:F4}"));
        WritePlayArea(ini, centre);
        ini.AppendLine("LoadBackgroundData=False");
        ini.AppendLine();

        var sections = new StringBuilder();
        var counts = new Dictionary<string, int>();
        Side(sections, counts, plan, 1, ours, Offset(centre, SeparationNm / 2, 270), 90f);
        Side(sections, counts, plan, 2, theirs, Offset(centre, SeparationNm / 2, 90), 270f);

        bool oursSurface = ours.Any(u => u.Item.IsSurface), theirsSurface = theirs.Any(u => u.Item.IsSurface);
        int triggers = (oursSurface ? 1 : 0) + (theirsSurface ? 1 : 0);
        ini.AppendLine("[Mission]");
        ini.AppendLine("Difficulty=2");
        ini.AppendLine("PlayerTaskforce=Taskforce1");
        ini.AppendLine("EnemyTaskforce=Taskforce2");
        foreach (var kv in counts) ini.AppendLine($"NumberOf{kv.Key}s={kv.Value}");
        ini.AppendLine($"NumberOfTriggers={triggers}");
        ini.AppendLine();
        ini.AppendLine("[Sides]");
        ini.AppendLine("Side1=Taskforce1");
        ini.AppendLine("Side2=Taskforce2");
        ini.AppendLine();
        ini.AppendLine("[Relations]");
        ini.AppendLine("Taskforce1,Taskforce2=Hostile");
        ini.Append(sections);

        int t = 0;
        if (oursSurface) Trigger(ini, ++t, "Taskforce1", "DefeatMessage", "Taskforce2");
        if (theirsSurface) Trigger(ini, ++t, "Taskforce2", "VictoryMessage", "Taskforce1");
        return ini.ToString();
    }

    /// <summary>A side's ships in a line north to south, and its submarines a little ahead of them.</summary>
    static void Side(StringBuilder ini, Dictionary<string, int> counts, BattlePlan plan, int side, List<Unit> units, GeoPosition line, float heading)
    {
        var ships = units.Where(u => u.Item.IsSurface).ToList();
        var subs = units.Where(u => u.Item.IsSubmarine).ToList();
        var subLine = Offset(line, SubmarinesAheadNm, heading);
        Place(ini, counts, plan, side, ships, line, heading, "Vessel", "0");
        Place(ini, counts, plan, side, subs, subLine, heading, "Submarine", "shallow");
    }

    static void Place(StringBuilder ini, Dictionary<string, int> counts, BattlePlan plan, int side, List<Unit> units, GeoPosition line, float heading, string kind, string depth)
    {
        string key = $"Taskforce{side}{kind}";
        for (int i = 0; i < units.Count; i++)
        {
            var u = units[i];
            float along = (i - (units.Count - 1) / 2f) * SpacingNm;
            var at = along >= 0 ? Offset(line, along, 0) : Offset(line, -along, 180);
            counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
            ini.AppendLine();
            ini.AppendLine($"[{key}{counts[key]}]");
            ini.AppendLine($"Type={u.Item.Key}");
            ini.AppendLine("VariantReference=Variant1");
            ini.AppendLine($"CrewSkill={Skill(u.Readiness)}");
            ini.AppendLine(Invariant($"GeoPosition={at._latitude:F6},{at._longitude:F6},{depth}"));
            ini.AppendLine(Invariant($"Heading={heading:F0}"));
            ini.AppendLine("Telegraph=2");
            ini.AppendLine("RadarsActive=True");
            plan.Units.Add(new Placed { UnitId = u.Id, Type = u.Item.Key, Side = side });
        }
    }

    /// <summary>The game's crew grades, from the unit's readiness.</summary>
    static string Skill(double readiness) => readiness < 0.4 ? "Green" : readiness < 0.8 ? "Trained" : "Seasoned";

    static void Trigger(StringBuilder ini, int index, string loser, string message, string winner)
    {
        ini.AppendLine();
        ini.AppendLine($"[Trigger{index}]");
        ini.AppendLine($"Name={loser} has no ships");
        ini.AppendLine("Condition_Condition1_Type=HasNoUnitsOfType");
        ini.AppendLine($"Condition_Condition1_Taskforce={loser}");
        ini.AppendLine("Condition_Condition1_UnitType=Vessel");
        ini.AppendLine("ConditionsCompleted=<Condition1>");
        ini.AppendLine($"Action_Taskforce1_Message={message}");
        ini.AppendLine("Action_EndMission=True");
        ini.AppendLine($"Action_Victory={winner}");
    }

    static GeoPosition Offset(GeoPosition from, float nm, float bearing)
    {
        var to = from.GeoOffsetByDistanceOnHeading(nm, bearing);
        to._height = 0.0;
        return to;
    }

    /// <summary>The map's projection and edge, as the mission editor writes them: the game's own fit from a control point due north of the centre.</summary>
    static void WritePlayArea(StringBuilder ini, GeoPosition start)
    {
        var centre = new GeoPosition(Math.Round(start._latitude, 4), Math.Round(start._longitude, 4));
        var control = centre.GeoOffsetByDistanceOnHeading(MapHalfEdgeNm, 0f);
        var projection = LCC.FromControlPoint(centre, control, PlayArea.DefaultMarginNm, out double extent);
        const double Degrees = 180.0 / Math.PI;
        ini.AppendLine(Invariant($"LambertParallel1={projection.parallel_1 * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertParallel2={projection.parallel_2 * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertAxisLatitude={projection.axis_lat * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertAxisLongitude={projection.axis_lon * Degrees:G}"));
        ini.AppendLine(Invariant($"LambertExtent={extent:G}"));
        ini.AppendLine(Invariant($"LambertMarginNm={PlayArea.DefaultMarginNm:G}"));
        ini.AppendLine(Invariant($"LambertControlPointLatitude={control._latitude:G}"));
        ini.AppendLine(Invariant($"LambertControlPointLongitude={control._longitude:G}"));
    }

    static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
