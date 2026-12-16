using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What covers a site against air attack: the owner's anti-air sites and ships that would fire for it, and the
/// owner's fighter bases within reach of it, with the fighters at each.</summary>
public class SiteCover
{
    public List<Unit> AirDefence = new List<Unit>();
    public List<Unit> Ships = new List<Unit>();
    public List<(int area, int fighters)> FighterBases = new List<(int, int)>();
}

/// <summary>
/// Figures about sites for the interface, read from the rules and never changing them:
/// <list type="bullet">
/// <item>The purchase preview: how much a unit would add to the deterrence bars, and the enemy sites it would reach.</item>
/// <item>A site's cover against air attack.</item>
/// <item>The ladder's daily pressure by rung.</item>
/// <item>The computer's sites' damage as the human's intelligence sees it.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>The first kind of estimate for SeenError that belongs to a site: each site's is this plus its id.</summary>
    const int SiteSeenKind = 1000;

    /// <summary>
    /// A site's health as the human sees it: a best guess, and the range it is sure of. The human knows its own sites'
    /// exactly. It judges the computer's with the error of its force estimates (SeenError and SeenSpread), each site with
    /// an error of its own, so more intelligence narrows the range. Before the war no site has been hit, so every site is
    /// known to be whole. A site's value is not judged: what a site carries is common knowledge
    /// (docs/stakes-and-loops.md).
    /// </summary>
    public (double low, double guess, double high) HealthSeen(Site s, double health)
    {
        if (s == null || s.Owner == Human || Phase == Phase.Peace) return (health, health, health);
        double guess = Math.Clamp(health * SeenError(SiteSeenKind + s.Id), 0, 1), spread = Math.Exp(SeenSpread);
        return (Math.Clamp(guess / spread, 0, 1), guess, Math.Clamp(guess * spread, 0, 1));
    }

    /// <summary>A site's health now as the human sees it.</summary>
    public (double low, double guess, double high) HealthSeen(Site s) => HealthSeen(s, s.Health);

    /// <summary>The days a site takes to mend as the human sees them: exact for its own; for the computer's, the true days
    /// scaled by the damage the human guesses over the true damage.</summary>
    public double DaysToMendSeen(Site s)
    {
        if (s.Owner == Human || s.Health >= 1) return DaysToMend(s);
        return DaysToMend(s) * (1 - HealthSeen(s).guess) / (1 - s.Health);
    }

    /// <summary>A side's income share as the human sees it: exact for its own; for the computer, from the health it guesses
    /// for each of its sites.</summary>
    public double SiteIncomeShareSeen(Side side)
    {
        if (side == Human || side == Neighbour && Distant) return SiteIncomeShare(side);
        return Math.Max(0, 1 - SitesOf(side).Sum(s => s.Row.Income * (1 - HealthSeen(s).guess)));
    }

    /// <summary>The value a side's sites have lost, in millions, as the human sees it: exact for its own; for the
    /// computer, with the error of its force estimates.</summary>
    public double SiteValueLostSeen(Side side) => side == Human ? side.SiteValueLost : side.SiteValueLost * SeenError(SiteSeenKind - 1);

    /// <summary>
    /// How much a number of units of an item would add to the defender's fleet risk and site risk, as the human's
    /// intelligence sees them: the best guesses of DeterrenceSeen with the units and without. Design choices:
    /// <list type="bullet">
    /// <item>Ships and submarines count at the area the attacker's plan needs, as the fleet risk counts the defender's
    /// forces there. Shore sites count at the shore sites' area, and aircraft at the home port.</item>
    /// <item>They count at full readiness: the preview shows what a unit adds once its crew has worked up.</item>
    /// </list>
    /// Zero for an attacker, whose purchases deter nobody.
    /// </summary>
    public (double fleetRisk, double siteRisk) DeterrenceAdded(Item item, int count = 1)
    {
        if (item == null || count <= 0 || PlayAttacker || item.IsMinefield) return (0, 0);
        var before = DeterrenceSeen();
        int zone = item.IsSurface || item.IsSubmarine ? PlanArea : item.IsShore ? Theatre.ShoreSiteArea(true) : Theatre.DefenderPort;
        var (x, y) = Theatre.Middle(zone);
        var added = Enumerable.Range(0, count).Select(_ => new Unit(0, item, 1.0, zone) { X = x, Y = y, PayLevel = Player.PayLevel }).ToList();
        Player.Units.AddRange(added);
        try
        {
            var after = DeterrenceSeen();
            return (Math.Max(0, after.fleetRisk.guess - before.fleetRisk.guess), Math.Max(0, after.siteRisk.guess - before.siteRisk.guess));
        }
        finally
        {
            foreach (var u in added) Player.Units.Remove(u);
        }
    }

    /// <summary>The computer's sites a unit of an item would reach and could hit, once delivered to the human: aircraft
    /// within their radius of a base, ships and submarines within their weapons' range of the sea by the site, a battery
    /// within range of the human's shore sites' area. The ladder is not checked.</summary>
    public List<Site> SitesReachedBy(Item item)
    {
        if (item == null) return new List<Site>();
        var side = Human;
        int zone = item.IsShore ? Theatre.ShoreSiteArea(side == Player) : side == Player ? Theatre.DefenderPort : Theatre.AttackerPort;
        var (x, y) = Theatre.Middle(zone);
        var u = new Unit(0, item, 1.0, zone) { X = x, Y = y };
        return SitesOf(Computer).Where(s => CanHit(item, s) && CanReach(side, u, s)).OrderByDescending(s => s.Value).ToList();
    }

    /// <summary>A site's cover against air attack, as the rules count it when a strike comes: its owner's anti-air sites and
    /// ships whose missiles reach the way in from the enemy's nearest base (DefendersOnPath), and its owner's bases with
    /// fighters whose radius reaches it.</summary>
    public SiteCover CoverOf(Site s)
    {
        var cover = new SiteCover();
        if (s == null) return cover;
        var (ex, ey) = EnemyBaseNear(s);
        var defenders = DefendersOnPath(s, ex, ey);
        cover.AirDefence = defenders.Where(u => u.Item.IsSamSite).ToList();
        cover.Ships = defenders.Where(u => u.Item.IsSurface).ToList();
        var bases = new Dictionary<int, int>();
        foreach (var u in s.Owner.Afloat.Where(u => u.Item.IsAircraft && u.Item.LoadOf(WeaponClass.AntiAir) > 0 && u.Crew != Crew.None && u.Crew != Crew.Reserve))
        {
            var reach = AirBases(s.Owner, u).Where(b => Math.Sqrt(Math.Pow(Theatre.Areas[b].X - s.X, 2) + Math.Pow(Theatre.Areas[b].Y - s.Y, 2)) <= u.Item.RadiusKm).ToList();
            if (reach.Count > 0) bases[reach[0]] = bases.GetValueOrDefault(reach[0]) + 1;
        }
        cover.FighterBases = bases.OrderBy(b => b.Key).Select(b => (b.Key, b.Value)).ToList();
        return cover;
    }

    /// <summary>The outside pressure for a ceasefire each day that a rung adds while it is the highest either side holds, as
    /// a share of the full pressure.</summary>
    public static double RungPressurePerDay(int rung) => Tuning.RungPressure[Math.Clamp(rung, 0, 3)] / Tuning.DaysToCeasefire;
}
