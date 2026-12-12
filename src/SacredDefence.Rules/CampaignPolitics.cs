using System;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The government's support for the navy, from 0 to 1. It drifts back to the middle in peace.
/// <list type="bullet">
/// <item>Budget: the player can ask for up to half as much again. The money comes from the army and air force, and support
/// falls each month the extra lasts. If support falls too low, the extra is withdrawn and the base budget is cut.</item>
/// <item>Showpieces: a large, visible order raises support.</item>
/// <item>War: being attacked hardens a defender's support, and its losses harden it further, weighted by the people lost,
/// so one big ship sunk counts for more than several boats. The attacker's will falls with its losses instead.</item>
/// <item>Limits on firing: at rung 0 a side's forces may attack only outside the enemy's own waters. Rung 1 lets them
/// strike the enemy's coast and ports, but outside powers press harder for a ceasefire and suppliers cool. Each side keeps
/// this limit by its own rung.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>The government's support for the navy, from 0 to 1.</summary>
    public double Support = Tuning.SupportStart;
    /// <summary>The extra budget the player has asked for, as a share of the base budget, from 0 to the maximum.</summary>
    public double BudgetExtra;
    /// <summary>The human's forces may attack in the enemy's own waters: its rung on the ladder is at least 1.</summary>
    public bool WeaponsFree => RungOf(Human) >= 1;
    double crewLostCounted;

    /// <summary>The player's budget this year, with any extra.</summary>
    public double PlayerBudget => Player.BudgetPerYear * (1 + BudgetExtra);

    public string AskBudget(double extra)
    {
        if (extra < 0 || extra > Tuning.MaxBudgetExtra) return $"You can ask for up to {Tuning.MaxBudgetExtra:P0} more.";
        BudgetExtra = extra;
        return null;
    }

    /// <summary>The attacker's own waters. On a real map, its territorial sea: within 12 nm of its coast or islands, from
    /// the UN Convention on the Law of the Sea, at the area's middle. Otherwise, areas nearer its port than the defender's,
    /// away from the defender's coast.</summary>
    public bool AttackerWaters(int area) => Theatre.Nav() is Navigation nav
        ? nav.AttackerWaters(Theatre.Areas[area].X, Theatre.Areas[area].Y)
        : !Theatre.IsDefenderCoast(area) && Theatre.Steps(area, Theatre.AttackerPort) < Theatre.Steps(area, Theatre.DefenderPort);

    /// <summary>The attacker's own waters at a point: on a real map, within 12 nm of its coast; otherwise by the area there.</summary>
    public bool AttackerWatersAt(double x, double y) => Theatre.Nav() is Navigation nav ? nav.AttackerWaters(x, y) : AttackerWaters(Theatre.AreaAt(x, y));

    /// <summary>The defender's own waters in an area, at its middle: see DefenderWatersAt.</summary>
    public bool DefenderWaters(int area) => DefenderWatersAt(Theatre.Areas[area].X, Theatre.Areas[area].Y);

    /// <summary>A side's own waters in an area, or at a point.</summary>
    public bool WatersOf(Side owner, int area) => owner == Player ? DefenderWaters(area) : AttackerWaters(area);
    public bool WatersOfAt(Side owner, double x, double y) => owner == Player ? DefenderWatersAt(x, y) : AttackerWatersAt(x, y);

    /// <summary>Whether a side's forces may start a fight in an area today: outside the enemy's own waters, or anywhere
    /// from rung 1. Both sides keep this limit, each by its own rung. Never in a third country's waters.</summary>
    public bool MayAttack(Side side, int area) =>
        !NeutralAt(Theatre.Areas[area].X, Theatre.Areas[area].Y) && (RungOf(side) >= 1 || !WatersOf(Enemy(side), area));

    /// <summary>Whether a side's forces may start a fight at a point today.</summary>
    public bool MayAttackAt(Side side, double x, double y) => !NeutralAt(x, y) && (RungOf(side) >= 1 || !WatersOfAt(Enemy(side), x, y));

    /// <summary>Lifts the limits on firing: climbs the human to rung 1.</summary>
    public string LiftLimits()
    {
        if (Phase != Phase.War && Phase != Phase.Ceasefire) return "Limits on firing apply only in war.";
        if (WeaponsFree) return "Your forces may already attack anywhere.";
        return SetRung(1);
    }

    /// <summary>A month of politics in peace: support drifts to the middle, and an extra budget costs support.</summary>
    void PeacePolitics()
    {
        Support += (Tuning.SupportStart - Support) * Tuning.SupportDriftPerMonth;
        Support -= BudgetExtra * Tuning.SupportCostPerExtraPerMonth;
        CheckSupport();
    }

    /// <summary>A day of politics in war: the defender's losses harden support, and the income its sites have lost wears it
    /// down; an extra budget still costs it; the ladder brings outside pressure by the highest rung either side holds, and
    /// cools suppliers towards each side by its own rung.</summary>
    void WarPolitics()
    {
        double lost = Player.Units.Where(u => u.Sunk).Sum(u => u.Item.Crew * CrewShare(u.Crew));
        if (lost > crewLostCounted && Player.StartingCrews > 0)
        {
            Support = Math.Min(1, Support + (lost - crewLostCounted) / Player.StartingCrews * Tuning.RallyPerCrewShareLost);
            crewLostCounted = lost;
        }
        Support -= BudgetExtra * Tuning.SupportCostPerExtraPerMonth / 30;
        SupportWears();
        CheckSupport();
        Pressure += Tuning.RungPressure[TopRung] / Tuning.DaysToCeasefire;
        foreach (var side in new[] { Player, Neighbour })
            if (Tuning.RungIllwillPerDay[RungOf(side)] > 0) Blame(side, Tuning.RungIllwillPerDay[RungOf(side)]);
    }

    void CheckSupport()
    {
        Support = Math.Max(0, Math.Min(1, Support));
        if (Support >= Tuning.SupportFloor || BudgetExtra == 0 && Support > 0) return;
        if (BudgetExtra > 0 && !PlayAttacker) Say("The government withdraws the navy's extra money: the army and air force have won the argument.", LogKind.Politics);
        BudgetExtra = 0;
        Player.BudgetPerYear *= 1 - Tuning.BudgetCutWhenSupportFails;
        Support = Tuning.SupportFloor + 0.1;
        if (!PlayAttacker) Say($"The navy's budget is cut to {Money(Player.BudgetPerYear)} a year.", LogKind.Politics);
    }

    /// <summary>Being attacked rallies the country behind its forces.</summary>
    void RallyAtWarStart()
    {
        Support = Math.Min(1, Support + Tuning.RallyAtWarStart);
        crewLostCounted = Player.Units.Where(u => u.Sunk).Sum(u => u.Item.Crew * CrewShare(u.Crew));
    }

    /// <summary>A large, visible contract pleases leaders, shipyards and voters.</summary>
    void NoteShowpiece(Side side, Item item)
    {
        if (side != Player || item.Price < Tuning.ShowpiecePrice) return;
        Support = Math.Min(1, Support + Tuning.ShowpieceSupport);
        if (!PlayAttacker) Say($"The order for a {item.Name} makes the front pages. Support for the navy rises.", LogKind.Politics);
    }
}
