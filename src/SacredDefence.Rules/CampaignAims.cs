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
    double playerValueAtWarStart, playerLostAtWarStart, neighbourLostAtWarStart;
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

    /// <summary>Chooses the attacker's aim and plan: an aim whose plans the theatre allows, and the landing ships exist for.</summary>
    void ChooseAim()
    {
        bool canLand = Catalogue.Any(i => i.Kind == "landing" && i.Troops > 0 && NeighbourBloc.Contains(i.Supplier));
        var plans = Theatre.Plans.Where(p => p != Plan.Land || canLand).ToList();
        var aims = PlansFor.Where(a => a.Value.Any(plans.Contains)).Select(a => a.Key).ToList();
        WarAim = aims[rng.Next(aims.Count)];
        var allowed = PlansFor[WarAim].Where(plans.Contains).ToList();
        WarPlan = allowed[rng.Next(allowed.Count)];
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

    /// <summary>Where the plan needs control: the objective, or, for a strike, wherever the player's ships are.</summary>
    int PlanArea => WarPlan == Plan.Strike ? Theatre.DefenderWaters : Theatre.Objective;

    void StartAim()
    {
        playerValueAtWarStart = Player.FleetValue;
        playerLostAtWarStart = Player.ValueLost;
        neighbourLostAtWarStart = Neighbour.ValueLost;
        Landed = 0;
        BlockadeDays = 0;
    }

    /// <summary>Troops the attacker must land: three for each defender, the old rule of thumb for an attack.</summary>
    public int TroopsNeeded => Scenario.Garrison * Tuning.AttackerTroopsPerDefender;

    /// <summary>Whether the attacker still wants landing ships: until it can lift a margin over the troops it needs.</summary>
    bool WantsLandingShips => WarPlan == Plan.Land
        && Neighbour.Afloat.Concat(Neighbour.Orders.Select(o => new Unit(0, o.Item, 0, 0))).Where(u => u.Item.IsLanding).Sum(u => u.Item.Troops)
           < TroopsNeeded * Tuning.LandingLiftMargin;

    /// <summary>Landing ships back in the attacker's port take on troops again, whoever gives their orders.</summary>
    void Reembark() => unloaded.RemoveWhere(s => s.Zone == Theatre.AttackerPort);

    /// <summary>Moves the attacker's landing ships: into the objective once the player no longer controls it, home to embark
    /// more troops after they unload. Their escorts sail with them, and stay out while any is out.</summary>
    void LandingOrders()
    {
        bool safe = Controls.GetValueOrDefault(Theatre.Objective) != Control.Player
                    && Neighbour.Afloat.Any(u => u.Zone == Theatre.Objective && u.Item.IsSurface && !u.Item.IsLanding);
        bool needed = WarPlan == Plan.Land && Landed < TroopsNeeded;
        var ships = Neighbour.Afloat.Where(u => u.Item.IsLanding && CanSail(u)).ToList();
        foreach (var ship in ships) Send(ship, unloaded.Contains(ship) || !safe || !needed ? Theatre.AttackerPort : Theatre.Objective);
        var escorts = Neighbour.Afloat.Where(u => EscortType(u) && jobs.GetValueOrDefault(u, FleetJob.Main) == FleetJob.Landing && CanSail(u)).ToList();
        bool going = ships.Any(u => u.Destination == Theatre.Objective);
        foreach (var u in escorts) Send(u, going ? Theatre.Objective : Theatre.AttackerPort);
        FormUp(Neighbour, ships.Concat(escorts), "Landing force");
        foreach (var u in Neighbour.Afloat.Where(u => u.Item.IsLanding && !CanSail(u))) LeaveGroup(u);
    }

    /// <summary>Landing ships at the objective put their troops ashore, unless the player controls the waters there.</summary>
    void Land()
    {
        if (WarPlan != Plan.Land || Rough || Controls.GetValueOrDefault(Theatre.Objective) == Control.Player) return;
        var ships = Neighbour.Afloat.Where(u => u.Item.IsLanding && u.Zone == Theatre.Objective && !unloaded.Contains(u)).ToList();
        if (ships.Count == 0) return;
        int troops = ships.Sum(s => (int)(s.Item.Troops * s.Strength));
        Landed += troops;
        unloaded.UnionWith(ships);
        Say(View($"{ships.Count} enemy landing ships put {troops} troops ashore on {Theatre.ObjectiveLabel}. {Landed:N0} of the {TroopsNeeded:N0} it needs are ashore.",
            $"{ships.Count} of your landing ships put {troops} troops ashore on {Theatre.ObjectiveLabel}. {Landed:N0} of the {TroopsNeeded:N0} you need are ashore."), LogKind.War, Theatre.Objective);
    }

    /// <summary>Whether the attacker has met its aim today. Updates the plan's own count.</summary>
    bool AimMet(out string how)
    {
        var control = Controls[PlanArea];
        switch (WarPlan)
        {
            case Plan.Land:
                bool ashore = Landed >= TroopsNeeded;
                GoalDaysHeld = ashore && control != Control.Player ? GoalDaysHeld + 1 : 0;
                how = View($"The enemy has {Landed} troops on {Theatre.ObjectiveLabel} and has kept them supplied for {GoalDaysHeld} days.",
                    $"You have {Landed} troops on {Theatre.ObjectiveLabel} and have kept them supplied for {GoalDaysHeld} days.");
                return GoalDaysHeld >= Tuning.DaysToHoldGoal;
            case Plan.Blockade:
                if (control == Control.Neighbour) BlockadeDays++;
                how = View($"The enemy has blockaded your trade for {BlockadeDays} days. Your economy has collapsed.",
                    $"You have blockaded {DefenderName}'s trade for {BlockadeDays} days. Its economy has collapsed.");
                return BlockadeDays >= Tuning.BlockadeDaysToWin;
            default:
                // A punishing blow must cost the enemy less than it inflicts, or it is no win.
                double lost = Player.ValueLost - playerLostAtWarStart, paid = Neighbour.ValueLost - neighbourLostAtWarStart;
                how = View($"The enemy has destroyed {Money(lost)} of your forces, {lost / Math.Max(1, playerValueAtWarStart):P0} of what you had, for {Money(paid)} of its own.",
                    $"You have destroyed {Money(lost)} of the enemy's forces, {lost / Math.Max(1, playerValueAtWarStart):P0} of what it had, for {Money(paid)} of your own.");
                return lost >= Tuning.StrikeShareToWin * playerValueAtWarStart && paid < lost;
        }
    }

    /// <summary>A blockade cuts the player's income from trade while it lasts.</summary>
    double TradeShare => WarPlan == Plan.Blockade && Controls.GetValueOrDefault(PlanArea) == Control.Neighbour ? 1 - Tuning.BlockadeIncomeLoss : 1;
}
