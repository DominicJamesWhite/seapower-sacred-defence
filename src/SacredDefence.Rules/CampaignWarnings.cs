using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>A warning from the human's intelligence that the enemy will attack one of the human's sites.</summary>
public class SiteWarning
{
    /// <summary>Its number, from 1, in the order warnings arrive.</summary>
    public int Id;
    /// <summary>The site it names.</summary>
    public Site Site;
    /// <summary>The war minute it reached the human.</summary>
    public int Minute;
    /// <summary>Its window, as war minutes: from when the raid should set out to some hours after it should arrive.</summary>
    public int From, Until;
    /// <summary>Whether a planned raid lies behind it. A false one looks the same to the human.</summary>
    public bool True;
    /// <summary>The human's intelligence level when it was drawn.</summary>
    public int IntelLevel;
    /// <summary>Whether the enemy fired on the site within the window.</summary>
    public bool CameTrue;
    /// <summary>Whether a ceasefire closed the warning before it could come true or pass. It then counts in no record.</summary>
    public bool CalledOff;
    /// <summary>The war minute it closed: when the site was attacked or the window passed. -1 while open.</summary>
    public int Closed = -1;
    /// <summary>The war minute the warning was drawn: an attack from then on counts.</summary>
    internal int Drawn;
}

/// <summary>
/// Warnings of the enemy's raids on the human's sites, from intelligence: docs/stakes-and-loops.md, "Warning of the enemy's
/// targets".
/// <list type="bullet">
/// <item>Each time the computer plans a raid on one of the human's sites, the human may be warned, with the chance its
/// intelligence level gives. The warning arrives some hours before the raid sets out.</item>
/// <item>The same plan may bring a false warning, naming another of the human's sites that the computer's rung opens, at
/// about the same time. A bold admiral plants more.</item>
/// <item>A warning names the site and a window, never the force. It closes when the site is attacked, or when the window
/// passes with no attack.</item>
/// </list>
/// The draws use dice of their own, so the rest of the campaign's draws are not shifted.
/// </summary>
public partial class Campaign
{
    /// <summary>The warnings open now, and those closed, oldest first.</summary>
    public readonly List<SiteWarning> Warnings = new List<SiteWarning>(), PastWarnings = new List<SiteWarning>();

    /// <summary>Warnings drawn that have not yet reached the human.</summary>
    readonly List<SiteWarning> comingWarnings = new List<SiteWarning>();
    int nextWarningId = 1;
    Random warningDice;

    /// <summary>The warnings that arrived in the last step.</summary>
    readonly List<SiteWarning> warnedThisStep = new List<SiteWarning>();

    public SiteWarning WarningById(int id) => Warnings.Concat(PastWarnings).FirstOrDefault(w => w.Id == id);

    /// <summary>The warnings closed so far, and how many of them came true.</summary>
    public (int past, int cameTrue) WarningRecord => (PastWarnings.Count(w => !w.CalledOff), PastWarnings.Count(w => w.CameTrue));

    /// <summary>The open warning on a site, or null.</summary>
    public SiteWarning WarningOn(Site s) => Warnings.FirstOrDefault(w => w.Site == s);

    /// <summary>
    /// The computer has planned a raid on a site, to set out at the raid's Sails and arrive at a war minute. Draws whether the
    /// human is warned, and whether a false warning comes with it.
    /// </summary>
    void DrawWarnings(Operation o, int arrives)
    {
        if (o.Site == null || o.Site.Owner != Human) return;
        int level = Math.Clamp(Human.IntelLevel, 0, 3);
        if (level == 0) return;
        warningDice ??= new Random(unchecked(Seed * 16807 ^ 0x3a7e1));
        double chance = Tuning.WarningChance[level];
        if (warningDice.NextDouble() < chance) Queue(o.Site, true, o.Sails, arrives, level);
        double planted = chance * Tuning.FalseWarningsPerTrue[level] * (Tuning.FalseWarningBase + Boldness);
        if (warningDice.NextDouble() >= planted) return;
        // A false warning names only a site the computer's rung opens, as a true one would.
        var others = SitesOf(Human).Where(s => s != o.Site && !s.Destroyed && MayAttackSite(Computer, s)).OrderBy(s => s.Id).ToList();
        if (others.Count == 0) return;
        // About the same time as the true raid: up to half a day either way.
        int shift = warningDice.Next(-12 * 60, 12 * 60 + 1);
        Queue(others[warningDice.Next(others.Count)], false, Math.Max(WarMinute, o.Sails + shift), Math.Max(WarMinute, arrives + shift), level);
    }

    /// <summary>Draws a warning's lead and puts it on its way to the human.</summary>
    void Queue(Site s, bool real, int sails, int arrives, int level)
    {
        var (least, most) = Tuning.WarningLeadHours[level];
        int lead = (int)(60 * (least + (most - least) * warningDice.NextDouble()));
        comingWarnings.Add(new SiteWarning
        {
            Site = s, True = real, IntelLevel = level, Drawn = WarMinute,
            Minute = Math.Max(WarMinute, sails - lead), From = sails, Until = arrives + Tuning.WarningSlackHours * 60,
        });
    }

    /// <summary>Whether the enemy has hit a site since a war minute, as the game reports it.</summary>
    bool AttackedSince(Site s, int minute) =>
        s.LastHitMinute >= minute && s.LastHitBy != null && s.LastHitBy != s.Owner;

    /// <summary>
    /// Each step of war or ceasefire: warnings due reach the human, and open ones close when their site is attacked or their
    /// window passes. A warning whose site was attacked before it arrived is dropped. A ceasefire closes them all.
    /// </summary>
    void WarningsStep()
    {
        warnedThisStep.Clear();
        if (Phase != Phase.War)
        {
            comingWarnings.Clear();
            foreach (var w in Warnings.ToList())
            {
                w.CalledOff = true;
                Close(w, false);
            }
            return;
        }
        foreach (var w in comingWarnings.Where(w => w.Minute <= WarMinute).ToList())
        {
            comingWarnings.Remove(w);
            if (AttackedSince(w.Site, w.Drawn) || WarMinute > w.Until) continue;
            w.Id = nextWarningId++;
            w.Minute = WarMinute;
            Warnings.Add(w);
            warnedThisStep.Add(w);
            Say($"Warning: {w.Site.Name}, {Math.Max(0, w.From - WarMinute) / 60}-{(w.Until - WarMinute) / 60} h.", LogKind.War, Theatre.AreaAt(w.Site.X, w.Site.Y));
        }
        foreach (var w in Warnings.ToList())
        {
            if (AttackedSince(w.Site, w.Drawn)) Close(w, true);
            else if (WarMinute > w.Until) Close(w, false);
        }
    }

    void Close(SiteWarning w, bool cameTrue)
    {
        w.CameTrue = cameTrue;
        w.Closed = WarMinute;
        Warnings.Remove(w);
        PastWarnings.Add(w);
    }
}
