using System.Linq;

namespace SacredDefence;

/// <summary>
/// Who plays which side. The rules keep two roles: the defender, Player, and the attacker, Neighbour. The human plays the
/// defender unless Scenario.PlayAttacker is set; then the human plays the attacker, the larger neighbour or the distant
/// power, and DefenderAI plays the defender.
/// </summary>
public partial class Campaign
{
    public bool PlayAttacker => Scenario.PlayAttacker;
    /// <summary>Whether the computer plays both sides: see Scenario.Spectate. The human's side is the defender.</summary>
    public bool Spectate => Scenario.Spectate && !Scenario.PlayAttacker;
    /// <summary>Whether the computer runs the defender: when the human attacks, or watches.</summary>
    bool ComputerDefends => PlayAttacker || Spectate;
    /// <summary>The side the human plays, and the side the computer plays.</summary>
    public Side Human => PlayAttacker ? Neighbour : Player;
    public Side Computer => PlayAttacker ? Player : Neighbour;

    readonly DefenderAI defender;

    /// <summary>The side a unit belongs to.</summary>
    public Side SideOf(Unit u) => Player.Units.Contains(u) ? Player : Neighbour;

    /// <summary>The human's side's budget a year: the defender's, with any extra it has won, or the attacker's fixed one.</summary>
    public double HumanBudget => PlayAttacker ? Neighbour.BudgetPerYear : PlayerBudget;

    /// <summary>A message in the words of the side the human plays: the defender's, or the attacker's.</summary>
    string View(string defenderView, string attackerView) => PlayAttacker ? attackerView : defenderView;

    /// <summary>The attacker's name: the distant power's or the facing nation's invented name, or "the neighbour" on a map
    /// with no real place.</summary>
    public string AttackerName(bool start) => DistantName ?? Theatre.Place?.OpponentNation ?? (start ? "The neighbour" : "the neighbour");

    /// <summary>The defender's invented name, or "the defender" on a map with no real place.</summary>
    public string DefenderName => Theatre.Place?.PlayerNation ?? "the defender";

    /// <summary>The attacker's invented flag, as PlaceCells writes flags: the distant power's or the facing nation's. Null
    /// on a map with no real place.</summary>
    public string AttackerFlag => DistantBloc != null ? PlaceData.Powers.First(p => p.Bloc == DistantBloc).Flag
        : Theatre.Place == null ? null : Theatre.Place.PlayerIsA ? Theatre.Place.BFlag : Theatre.Place.AFlag;

    /// <summary>The defender's invented flag, or null on a map with no real place.</summary>
    public string DefenderFlag => Theatre.Place == null ? null : Theatre.Place.PlayerIsA ? Theatre.Place.AFlag : Theatre.Place.BFlag;

    /// <summary>The name of the side the computer plays, inside a message. Start is true at the start of a sentence.</summary>
    public string Foe(bool start) => PlayAttacker ? (start && Theatre.Place == null ? "The defender" : DefenderName) : AttackerName(start);

    /// <summary>A human attacker buys as its alignment allows, or as its bloc does for a distant power, as a human
    /// defender does. Its starting fleet comes from suppliers at 0.3 or more, as the defender's does.</summary>
    void HumanAttackerSuppliers()
    {
        string bloc = DistantBloc ?? (Scenario.Alignment == Alignment.West ? "West" : Scenario.Alignment == Alignment.East ? "East" : null);
        foreach (var s in Suppliers.All) Neighbour.Relations[s] = Suppliers.StartingRelationOfBloc(bloc, s);
        NeighbourBloc = Suppliers.All.Where(s => Neighbour.RelationWith(s) >= Tuning.SparesRiskBelow).ToArray();
    }
}
