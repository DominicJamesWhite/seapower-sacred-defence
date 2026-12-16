using System;
using System.Linq;

namespace SacredDefence;

/// <summary>What a national site is. Its kind sets the rung of the escalation ladder that opens it to attack.</summary>
public enum SiteKind
{
    /// <summary>An oil or gas export terminal, or an offshore loading buoy.</summary>
    Terminal,
    /// <summary>A commercial port.</summary>
    Port,
    /// <summary>A refinery or petrochemical plant.</summary>
    Refinery,
    /// <summary>A fuel store or tank farm.</summary>
    Fuel,
    /// <summary>An oil or gas field, or its platforms.</summary>
    Field,
    /// <summary>A steelworks, shipyard or other plant.</summary>
    Industry,
    /// <summary>A power station.</summary>
    Power,
    /// <summary>A desalination plant, or a combined power and water plant.</summary>
    Water,
    /// <summary>A city.</summary>
    City,
    /// <summary>A bridge, causeway, tunnel, ferry, canal or pipeline that links the country.</summary>
    Link,
}

/// <summary>What a side's fixed sites on land can be hit by.</summary>
public enum LandReach
{
    /// <summary>No land targets.</summary>
    None,
    /// <summary>Sites at the waterline only, as the game's ShoreTargetsOnly: a unit at most 2.27 m above the sea.</summary>
    Shore,
    /// <summary>Any installation.</summary>
    Any,
}

/// <summary>One of a side's national sites at a place, as tools/sites.py writes it from tools/sites.csv.</summary>
public class SiteRow
{
    public string Place, Name, Source = "", Figure = "";
    /// <summary>Whether it is on side A's coast, as in tools/places.py.</summary>
    public bool SideA;
    public SiteKind Kind;
    public double Lat, Lon;
    /// <summary>The share of its nation's income it carries, from 0 to 1. A design choice, from the figure.</summary>
    public double Income;
    /// <summary>Its weight in its nation's will to fight, from 0 to 1. A design choice, from the figure.</summary>
    public double Will;
    /// <summary>The game's land unit that stands for it in the tactical view, such as oil_terminal_1.</summary>
    public string Model = "";
    /// <summary>Days to mend its quickest part at least, and to rebuild all its parts one after another. A part takes its
    /// share of the parts' integrity of the second, but no less than the first.</summary>
    public double RepairDays, RebuildDays;
    /// <summary>Offshore: a platform or buoy, which any anti-ship weapon can hit, as the game's oil rigs.</summary>
    public bool Offshore;
    /// <summary>At the waterline: weapons that reach only shore targets, such as the Styx, can hit it.</summary>
    public bool Waterline;
    /// <summary>The year its figure is from, or 0 where the figure is later than 1985 or undated.</summary>
    public int Year;

    /// <summary>The rung of the escalation ladder that opens it to attack: 2 for economic sites, 3 for civil ones.</summary>
    public int Rung => Kind is SiteKind.Power or SiteKind.Water or SiteKind.City or SiteKind.Link ? 3 : 2;

    /// <summary>Its model's parts and damage points, from the game's land unit; one plain part if the model is unknown.</summary>
    public SiteModel Parts => SiteData.Models.TryGetValue(Model, out var m) ? m : SiteModel.Plain;
}

/// <summary>One part of a site's game model that the game destroys on its own: a hit zone, or its control centre.</summary>
public readonly struct SitePart
{
    /// <summary>Its section in the model's file, such as HitZone3: the game's system of that name.</summary>
    public readonly string Name;
    /// <summary>The damage that destroys it: its integrity times its resilience, as the game loads it.</summary>
    public readonly double Integrity;

    public SitePart(string name, double integrity) => (Name, Integrity) = (name, integrity);
}

/// <summary>
/// How the game counts damage to a site's model, from its land unit file (tools/sites.py):
/// <list type="bullet">
/// <item>A hit damages one part. A part is destroyed once its damage reaches 99% of its integrity.</item>
/// <item>The model's damage is the integrity of its destroyed parts over its damage points. The game destroys the model
/// once that passes 99%. The parts' integrity can add up to more than the damage points, so some parts may stand when it
/// does.</item>
/// </list>
/// </summary>
public class SiteModel
{
    /// <summary>The damage its destroyed parts must pass, beyond Tuning.SiteWreckedAbove, before the game destroys it.</summary>
    public double DamagePoints;
    /// <summary>Whether it has a radar, which anti-radiation missiles home on.</summary>
    public bool Radar;
    /// <summary>How far it reaches from its middle, in metres.</summary>
    public double FootprintM;
    public SitePart[] Parts = Array.Empty<SitePart>();
    /// <summary>The part each of its target points aims at, by index into Parts: where weapons fired at it strike. Empty
    /// where the model has none; any part may then be struck.</summary>
    public int[] Aims = Array.Empty<int>();

    /// <summary>A model of one part, for a site whose model the game folder lacked.</summary>
    public static readonly SiteModel Plain = new SiteModel { DamagePoints = 100, Parts = new[] { new SitePart("ControlSystem", 100) } };
}

public static partial class SiteData
{
    /// <summary>A place's sites, both sides'.</summary>
    public static SiteRow[] For(string place) => place == null ? Array.Empty<SiteRow>() : All.Where(s => s.Place == place).ToArray();
}
