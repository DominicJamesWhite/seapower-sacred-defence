using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>How near war is, as the human defender's intelligence staff judge it.</summary>
public enum WarningLevel { Calm, Strained, Crisis, Mobilising, War }

/// <summary>A sign of the neighbour's intent the human has seen: when, what, and whether it points towards war (+1), away
/// from it (-1) or neither (0).</summary>
public class Sign
{
    public DateTime When;
    public string Text;
    public int Trend;
}

/// <summary>
/// The build-up to war, as the human sees it. The neighbour attacks once it is ready, when an attack would cost it no more
/// than the losses it will accept, and its fleet is worth enough times the human's: see ConsiderAttack. The human sees that
/// sum only through its intelligence, with the error of its force estimates, so the true sum stays hidden:
/// <list type="bullet">
/// <item>Danger: the lesser of the losses the neighbour accepts over what an attack would cost it, and its fleet's worth
/// over the worth it needs. At 1 on both, a ready neighbour attacks.</item>
/// <item>Readiness: the months until the neighbour's navy is ready, as seen. Before then it does not attack.</item>
/// <item>The warning level follows both: see Warning.</item>
/// <item>Signs: the news that points towards war or away from it, kept for the GOVERNMENT window.</item>
/// </list>
/// The errors are drawn from their own dice, so looking does not change the campaign.
/// </summary>
public partial class Campaign
{
    public readonly List<Sign> Signs = new List<Sign>();
    /// <summary>The warning level last told to the human.</summary>
    public WarningLevel LastWarning = WarningLevel.Calm;

    /// <summary>Danger seen at or above each level: Strained, Crisis and Mobilising. Strained starts where the neighbour's
    /// warning signs start, at an attack costing up to 1.5 times what it accepts; the others are design choices.</summary>
    static readonly double[] WarningFrom = { 1 / 1.5, 0.8, 0.95 };
    /// <summary>Months to the neighbour's readiness seen at or below each level: Strained, Crisis and Mobilising. Design
    /// choices: a navy two years from ready is a worry, six months from ready is an emergency.</summary>
    static readonly double[] ReadyWithin = { double.MaxValue, 24, 6 };
    /// <summary>The clear margin before the level drops back: the danger seen must fall 10% below a step's start, or the
    /// months to readiness rise half as far again past it, so an estimate wavering at a step does not flip the level back
    /// and forth. Design choices.</summary>
    const double DangerMargin = 0.9, ReadyMargin = 1.5;

    /// <summary>Tells the human a sign, in the log as a warning, and keeps it.</summary>
    void Signal(int trend, string text)
    {
        Say(text, LogKind.Warning);
        Sign(trend, text);
    }

    /// <summary>Keeps a sign without a word in the log, for news the log already has in its own words.</summary>
    void Sign(int trend, string text) => Signs.Add(new Sign { When = Now, Text = text, Trend = trend });

    (int month, int day, double danger) dangerCache = (-1, -1, 0);

    /// <summary>How near the neighbour is to attacking, by its own sum, with its staff's error left out: 1 or more and a
    /// ready neighbour attacks. 0 with no surface fleet.</summary>
    public double Danger()
    {
        if (PlayAttacker) return 0;
        if (dangerCache.month == Month && dangerCache.day == Today) return dangerCache.danger;
        double cost = EstimatedAttackCost(knownError: 1);
        double years = Math.Max(0, Month - EarliestWarMonth) / 12.0;
        double need = NeededFleetRatio * Player.FleetValue;
        double danger = cost >= double.MaxValue ? 0
            : Math.Min(cost <= 0 ? 10 : Resolve() / cost, need <= 0 ? 10 : Neighbour.FleetValue / need);
        dangerCache = (Month, Today, danger);
        return danger;
    }

    /// <summary>How many times the human's fleet the neighbour's must be worth to attack: less the longer it has been
    /// ready.</summary>
    public double NeededFleetRatio => Tuning.AttackValueRatio / Math.Pow(1 + Tuning.ResolveGrowthPerYear, Math.Max(0, Month - EarliestWarMonth) / 12.0);

    /// <summary>The spread of the human's estimates, as of its force estimates: halved by each level of intelligence.</summary>
    public double SeenSpread => Tuning.IntelError / Math.Pow(2, Player.IntelLevel);

    /// <summary>This month's error of an estimate, the same each time it is asked: a factor near 1. Each kind of estimate
    /// has its own. The error drifts from month to month, not drawn afresh, so an estimate changes slowly unless the truth
    /// does: each month keeps 0.9 of the last month's error. The 0.9 is a design choice.</summary>
    double SeenError(int kind)
    {
        const double keep = 0.9;
        var dice = new Random(unchecked(Seed * 7919 + kind * 31));
        double g = 0;
        for (int m = 0; m <= Month; m++)
        {
            double u1 = 1 - dice.NextDouble(), u2 = dice.NextDouble();
            double n = Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
            g = m == 0 ? n : keep * g + Math.Sqrt(1 - keep * keep) * n;
        }
        return Math.Exp(g * SeenSpread);
    }

    /// <summary>The danger as the human's intelligence sees it: its best guess, and the range it is sure of.</summary>
    public (double low, double guess, double high) DangerSeen()
    {
        double guess = Danger() * SeenError(1), s = Math.Exp(SeenSpread);
        return (guess / s, guess, guess * s);
    }

    /// <summary>The computer's fleet's worth, in millions, as the human's intelligence sees it.</summary>
    public (double low, double guess, double high) EnemyFleetSeen()
    {
        double guess = Computer.FleetValue * SeenError(2), s = Math.Exp(SeenSpread);
        return (guess / s, guess, guess * s);
    }

    /// <summary>Months until the neighbour's navy is ready to attack, as the human's intelligence sees it; 0 once
    /// ready.</summary>
    public (double low, double guess, double high) ReadySeen()
    {
        double months = Math.Max(0, EarliestWarMonth - Month), guess = months * SeenError(4), s = Math.Exp(SeenSpread);
        return (guess / s, guess, guess * s);
    }

    /// <summary>The attacker's will to fight, from 0 to 1, as the human defender's intelligence sees it.</summary>
    public (double low, double guess, double high) WillSeen()
    {
        double guess = Math.Clamp(Will * SeenError(3), 0, 1), s = Math.Exp(SeenSpread);
        return (Math.Clamp(guess / s, 0, 1), guess, Math.Clamp(guess * s, 0, 1));
    }

    /// <summary>The warning level now. It drops back only by a clear margin: see DangerMargin. In peace it is the lower of two: how near an attack is to being worth it to the
    /// neighbour, by the danger seen, and how soon its navy is ready, by the months seen. A neighbour that would gain
    /// nothing by attacking is not a danger however ready, and one not near ready is not a danger however strong.</summary>
    public WarningLevel Warning
    {
        get
        {
            if (Phase != Phase.Peace) return WarningLevel.War;
            if (PlayAttacker) return WarningLevel.Calm;
            double seen = DangerSeen().guess, months = ReadySeen().guess;
            int Level(double dangerScale, double readyScale)
            {
                int worth = 0, ready = 0;
                for (int i = 0; i < WarningFrom.Length; i++)
                {
                    if (seen >= WarningFrom[i] * dangerScale) worth = i + 1;
                    if (months <= ReadyWithin[i] * readyScale) ready = i + 1;
                }
                return Math.Min(worth, ready);
            }
            // A rise takes the steps as they are; a fall must clear them by the margin.
            int up = Level(1, 1), held = Math.Min((int)LastWarning, Level(DangerMargin, ReadyMargin));
            return (WarningLevel)Math.Min((int)WarningLevel.Mobilising, Math.Max(up, held));
        }
    }

    /// <summary>The share of outside pressure for a ceasefire added each day of war now, from 0 to 1.</summary>
    public double PressurePerDay => ((1 - SailingShare) + (WeaponsFree ? Tuning.WeaponsFreePressure : 0)) / Tuning.DaysToCeasefire;

    /// <summary>Each month in peace, the human is told when the warning level changes.</summary>
    void NoteWarning()
    {
        if (PlayAttacker || Phase != Phase.Peace) return;
        var now = Warning;
        if (now == LastWarning) return;
        bool up = now > LastWarning;
        LastWarning = now;
        Signal(up ? +1 : -1, $"Your intelligence staff {(up ? "raise" : "lower")} the warning level to {now.ToString().ToLowerInvariant()}.");
    }
}
