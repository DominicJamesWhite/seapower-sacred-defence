using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>What the attacker wants from the war. Drawn from the naval wars of the 20th century: see DESIGN.md.</summary>
public enum Aim { TakeTerritory, RetakeTerritory, ForceConcession, ChangeGovernment, ProtectPeople, RuinEconomy, Punish }

/// <summary>How the attacker's navy tries to get it.</summary>
public enum Plan { Land, Blockade, Strike }

/// <summary>
/// The attacker's war aim and plan. Each plan is won in its own way, and every plan needs control of the sea.
/// <list type="bullet">
/// <item>Land: put enough troops ashore on the objective, then keep the player from controlling the waters there.</item>
/// <item>Blockade: control the objective, where the player's trade passes, for long enough to ruin its economy.</item>
/// <item>Strike: destroy a share of the player's forces quickly, and lose less than it destroys, before the attacker's own
/// politicians lose patience.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    public Aim WarAim { get; private set; }
    public Plan WarPlan { get; private set; }
    /// <summary>Troops the attacker has landed on the objective.</summary>
    public int Landed;
    /// <summary>Days the attacker has blockaded the player's trade, in all.</summary>
    public int BlockadeDays;
    /// <summary>The value of the player's forces when the war began, and what each side had lost by then.</summary>
    double playerValueAtWarStart, neighbourValueAtWarStart, playerLostAtWarStart, neighbourLostAtWarStart;
    /// <summary>What each side's sites had lost when the war began.</summary>
    double playerSiteLostAtWarStart, neighbourSiteLostAtWarStart;
    /// <summary>Landing ships that have put their troops ashore and must go home to embark more.</summary>
    readonly HashSet<Unit> unloaded = new HashSet<Unit>();

    static readonly Dictionary<Aim, Plan[]> PlansFor = new Dictionary<Aim, Plan[]>
    {
        [Aim.TakeTerritory] = new[] { Plan.Land },
        [Aim.RetakeTerritory] = new[] { Plan.Land },
        [Aim.ChangeGovernment] = new[] { Plan.Land },
        [Aim.ProtectPeople] = new[] { Plan.Land },
        [Aim.RuinEconomy] = new[] { Plan.Blockade },
        [Aim.ForceConcession] = new[] { Plan.Blockade, Plan.Strike },
        [Aim.Punish] = new[] { Plan.Strike },
    };

    static readonly Dictionary<Aim, string> AimText = new Dictionary<Aim, string>
    {
        [Aim.TakeTerritory] = "to take {0}",
        [Aim.RetakeTerritory] = "to take back {0}, which it says you stole",
        [Aim.ChangeGovernment] = "to overthrow your government",
        [Aim.ProtectPeople] = "to \"protect\" its people living on {0}",
        [Aim.RuinEconomy] = "to ruin your economy",
        [Aim.ForceConcession] = "to force you to give way in talks",
        [Aim.Punish] = "to punish you",
    };

    /// <summary>
    /// Chooses the attacker's aim and plan: an aim whose plans the theatre allows, and the landing ships exist for. A
    /// landing's chance is what its doctrine's concept gives it (WarConcept.LandingWill), against 1 for a blockade or a
    /// strike. An aim's chance is that of its likeliest plan.
    /// </summary>
    void ChooseAim()
    {
        bool canLand = Catalogue.Any(i => i.Kind == "landing" && i.Troops > 0 && NeighbourBloc.Contains(i.Supplier));
        var plans = Theatre.Plans.Where(p => p != Plan.Land || canLand).ToList();
        double Chance(Plan p) => p == Plan.Land && !PlayAttacker && ComputerDoctrine != null ? WarConcept.Of(ComputerDoctrine.Name).LandingWill : 1;
        var aims = PlansFor.Where(a => a.Value.Any(plans.Contains)).Select(a => a.Key).ToList();
        WarAim = Draw(aims, a => PlansFor[a].Where(plans.Contains).Max(Chance));
        WarPlan = Draw(PlansFor[WarAim].Where(plans.Contains).ToList(), Chance);
    }

    /// <summary>One of a list, each drawn with a chance in proportion to its weight.</summary>
    T Draw<T>(List<T> options, Func<T, double> weight)
    {
        double roll = rng.NextDouble() * options.Sum(weight);
        foreach (var o in options)
            if ((roll -= weight(o)) < 0) return o;
        return options[options.Count - 1];
    }

    public string AimDescription => string.Format((PlayAttacker ? OwnAimText : AimText)[WarAim], Theatre.ObjectiveLabel);

    /// <summary>The aims as the attacker states them to itself, when the human attacks.</summary>
    static readonly Dictionary<Aim, string> OwnAimText = new Dictionary<Aim, string>
    {
        [Aim.TakeTerritory] = "to take {0}",
        [Aim.RetakeTerritory] = "to take back {0}",
        [Aim.ChangeGovernment] = "to overthrow its government",
        [Aim.ProtectPeople] = "to protect your people living on {0}",
        [Aim.RuinEconomy] = "to ruin its economy",
        [Aim.ForceConcession] = "to force it to give way in talks",
        [Aim.Punish] = "to punish it",
    };

    /// <summary>Where the plan needs control: the objective; for a strike, wherever the player's ships are; for a landing,
    /// where the troops go ashore.</summary>
    int PlanArea => WarPlan == Plan.Strike ? Theatre.DefenderWaters : WarPlan == Plan.Land ? LandingArea : Theatre.Objective;

    /// <summary>Where the attacker lands: the objective, or, to overthrow the government, the waters next to the defender's
    /// home port, which stands for its capital, as at Grenada in 1983.</summary>
    public int LandingArea => WarAim == Aim.ChangeGovernment ? Theatre.DefenderWaters : Theatre.Objective;

    /// <summary>What the landing area is called in messages.</summary>
    public string LandingLabel => WarAim == Aim.ChangeGovernment ? "the coast near the capital" : Theatre.ObjectiveLabel;

    /// <summary>Days the attacker must keep its troops ashore and supplied to win: the days the defender's ships take to
    /// sail there from its home port, then Tuning.DaysToHoldGoal, so a far defender can arrive before the time runs out.</summary>
    public int DaysToHold => Tuning.DaysToHoldGoal + DaysToSail(Theatre.DefenderPort, LandingArea);

    /// <summary>Days for a typical ship to sail from one area to another, counting the days of long links on a map made by
    /// hand.</summary>
    int DaysToSail(int from, int to)
    {
        if (Theatre.Place != null) return SailDays(from, to);
        int days = 0, at = from;
        foreach (int next in Theatre.Route(from, to)) { days += Theatre.DaysBetween(at, next); at = next; }
        return days;
    }

    void StartAim()
    {
        playerValueAtWarStart = Player.FleetValue;
        neighbourValueAtWarStart = Neighbour.FleetValue;
        playerSiteLostAtWarStart = Player.SiteValueLost;
        neighbourSiteLostAtWarStart = Neighbour.SiteValueLost;
        playerLostAtWarStart = Player.ValueLost;
        neighbourLostAtWarStart = Neighbour.ValueLost;
        Landed = 0;
        BlockadeDays = 0;
    }

    /// <summary>Troops the attacker must land: three for each defender, the old rule of thumb for an attack.</summary>
    public int TroopsNeeded => Scenario.Garrison * Tuning.AttackerTroopsPerDefender;

    /// <summary>Landing ships back in the attacker's port take on troops again, whoever gives their orders.</summary>
    void Reembark() => unloaded.RemoveWhere(s => s.Zone == Theatre.AttackerPort);

    /// <summary>Moves the attacker's landing ships: into the landing area once the main force has it in hand (LandingClear),
    /// home to embark more troops after they unload. Their escorts sail with them, and stay out while any is out.</summary>
    void LandingOrders()
    {
        int area = LandingArea;
        bool safe = WarPlan == Plan.Land && LandingClear(Neighbour.Afloat.Any(u => u.Item.IsLanding && u.Destination == area && u.Zone != Theatre.AttackerPort));
        bool needed = WarPlan == Plan.Land && Landed < TroopsNeeded;
        var ships = Neighbour.Afloat.Where(u => u.Item.IsLanding && CanSail(u)).ToList();
        foreach (var ship in ships) Send(ship, unloaded.Contains(ship) || !safe || !needed ? Theatre.AttackerPort : area);
        var escorts = Neighbour.Afloat.Where(u => EscortType(u) && jobs.GetValueOrDefault(u, FleetJob.Main) == FleetJob.Landing && CanSail(u)).ToList();
        bool going = ships.Any(u => u.Destination == area);
        foreach (var u in escorts) Send(u, going ? area : Theatre.AttackerPort);
        FormUp(Neighbour, ships.Concat(escorts), "Landing force");
        foreach (var u in Neighbour.Afloat.Where(u => u.Item.IsLanding && !CanSail(u))) LeaveGroup(u);
    }

    /// <summary>Continuous debarkation progress (0 to 1) per landing ship currently unloading in the landing area.</summary>
    readonly Dictionary<Unit, double> debarkProgress = new Dictionary<Unit, double>();

    /// <summary>
    /// Continuous 10-minute step amphibious debarkation: landing ships inside the landing area unload over ~3.5 hours
    /// while the attacker controls the waters alone and seas are calm enough (!Rough). Gun-armed escorts on station
    /// provide Naval Gunfire Support (NGFS) suppression, accelerating debarkation by up to 40%.
    /// </summary>
    void StepLanding(double hours)
    {
        if (hours <= 0 || WarPlan != Plan.Land) return;
        int area = LandingArea;
        // Clear progress for any landing ship that sunk or retreated out of the landing area.
        foreach (var gone in debarkProgress.Keys.Where(s => s.Sunk || s.Zone != area).ToList())
            debarkProgress.Remove(gone);
        if (Rough || Controls.GetValueOrDefault(area) != Control.Neighbour) return;
        var ships = Neighbour.Afloat.Where(u => u.Item.IsLanding && u.Zone == area && !unloaded.Contains(u)).ToList();
        if (ships.Count == 0) return;
        // NGFS suppression from fit, gun-armed escorts on station speeds beachhead debarkation (up to +40%).
        int gunEscorts = Neighbour.Afloat.Count(u => u.Item.IsWarship && u.Zone == area && !u.Sunk && !u.WeaponsDamaged && u.Strength > 0.5 && WeaponReach.FiresGuns(u.Item));
        double ngfsBoost = 1.0 + Math.Min(0.40, gunEscorts * 0.12);
        double step = (hours / 3.5) * ngfsBoost;
        var started = ships.Where(s => !debarkProgress.ContainsKey(s)).ToList();
        if (started.Count > 0)
        {
            string ngfs = gunEscorts > 0 ? $" under naval gunfire support from {gunEscorts} escort(s)" : "";
            Say(View($"{started.Count} enemy landing ship(s) begin unloading at {LandingLabel}{ngfs}.",
                $"{started.Count} of your landing ship(s) begin unloading at {LandingLabel}{ngfs}."), LogKind.War, area);
        }
        var finished = new List<Unit>();
        foreach (var s in ships)
        {
            double p = debarkProgress.GetValueOrDefault(s, 0) + step;
            debarkProgress[s] = p;
            if (p >= 1.0) finished.Add(s);
        }
        if (finished.Count == 0) return;
        int troops = finished.Sum(s => (int)(s.Item.Troops * s.Strength));
        Landed += troops;
        unloaded.UnionWith(finished);
        foreach (var s in finished) debarkProgress.Remove(s);
        Say(View($"{finished.Count} enemy landing ships put {troops} troops ashore on {LandingLabel}. {Landed:N0} of the {TroopsNeeded:N0} it needs are ashore.",
            $"{finished.Count} of your landing ships put {troops} troops ashore on {LandingLabel}. {Landed:N0} of the {TroopsNeeded:N0} you need are ashore."), LogKind.War, area);
    }

    void Land() { }

    /// <summary>Troops ashore wear down each day the attacker does not control the waters off them alone: they are cut off
    /// from supply.</summary>
    void CutOff()
    {
        if (WarPlan != Plan.Land || Landed <= 0 || Controls.GetValueOrDefault(LandingArea) == Control.Neighbour) return;
        Landed = (int)(Landed * (1 - Tuning.CutOffTroopLossPerDay));
    }

    /// <summary>Whether the attacker has met its aim today. Updates the plan's own count.</summary>
    bool AimMet(out string how)
    {
        var control = Controls[PlanArea];
        switch (WarPlan)
        {
            case Plan.Land:
                // A day held counts only while the attacker controls the waters alone. A day cut off counts for nothing,
                // and costs troops: once too few are ashore, the count starts again.
                CutOff();
                bool ashore = Landed >= TroopsNeeded;
                GoalDaysHeld = !ashore ? 0 : control == Control.Neighbour ? GoalDaysHeld + 1 : GoalDaysHeld;
                how = View($"The enemy has {Landed} troops on {LandingLabel} and has kept them supplied for {GoalDaysHeld} days.",
                    $"You have {Landed} troops on {LandingLabel} and have kept them supplied for {GoalDaysHeld} days.");
                return GoalDaysHeld >= DaysToHold;
            case Plan.Blockade:
                // A day counts when the attacker holds the trade route, or when the defender's sites are so damaged that
                // its economy is ruined anyway. The second is a design choice: see Tuning.RuinedIncomeShare.
                if (control == Control.Neighbour || SiteIncomeShare(Player) < Tuning.RuinedIncomeShare) BlockadeDays++;
                how = View($"The enemy has blockaded your trade for {BlockadeDays} days. Your economy has collapsed.",
                    $"You have blockaded {DefenderName}'s trade for {BlockadeDays} days. Its economy has collapsed.");
                return BlockadeDays >= Tuning.BlockadeDaysToWin;
            default:
                // A punishing blow must cost the enemy less than it inflicts, or it is no win. Both sides' losses count
                // their sites' value lost with their forces, as at Praying Mantis. The share is still of the defender's
                // forces at the start. Design choices.
                double lost = StrikeLost, paid = Neighbour.ValueLost - neighbourLostAtWarStart + Neighbour.SiteValueLost - neighbourSiteLostAtWarStart;
                how = View($"The enemy has destroyed {Money(lost)} of your forces, {lost / Math.Max(1, playerValueAtWarStart):P0} of what you had, for {Money(paid)} of its own.",
                    $"You have destroyed {Money(lost)} of the enemy's forces, {lost / Math.Max(1, playerValueAtWarStart):P0} of what it had, for {Money(paid)} of your own.");
                // The blow must also last: see Tuning.StrikeMinWarDays.
                return WarDay >= Tuning.StrikeMinWarDays && lost >= Tuning.StrikeShareToWin * playerValueAtWarStart && paid < lost;
        }
    }

    /// <summary>What a strike counts as the defender's loss since the war began: its forces and its sites' value lost.</summary>
    double StrikeLost => Player.ValueLost - playerLostAtWarStart + Player.SiteValueLost - playerSiteLostAtWarStart;

    /// <summary>The attacker cuts the player's income from trade while it controls the area a blockade aims at, or any area
    /// the player's trade passes through, whatever its plan.</summary>
    double TradeShare => WarPlan == Plan.Blockade && Controls.GetValueOrDefault(PlanArea) == Control.Neighbour
                         || Theatre.SeaAreas.Any(a => Theatre.Areas[a].Trade && Controls.GetValueOrDefault(a) == Control.Neighbour)
        ? 1 - Tuning.BlockadeIncomeLoss : 1;
}
