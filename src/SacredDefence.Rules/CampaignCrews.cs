using System;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// People. Every ship, aircraft and shore site needs a crew of its real size, from a pool of trained people.
/// <list type="bullet">
/// <item>Each nation trains a fixed number of people a year. A navy that grows faster than that runs out of crews.</item>
/// <item>A new unit with no one to crew it waits in port, laid up, until people are free.</item>
/// <item>A reduced crew or reserve frees people for other ships.</item>
/// <item>Most of a sunk ship's crew survive and return to the pool.</item>
/// <item>In war a nation can recall its reservists once, and call up conscripts. Conscripts arrive after basic training,
/// and dilute the skill of every crew while they make up part of it.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    public static double CrewShare(Crew crew) => crew switch
    {
        Crew.Full => 1.0,
        Crew.Reduced => Tuning.ReducedCrewShare,
        Crew.Reserve => Tuning.ReserveCrewShare,
        _ => 0,
    };

    /// <summary>People serving in a side's units.</summary>
    public static double Assigned(Side side) => side.Afloat.Sum(u => u.Item.Crew * CrewShare(u.Crew));

    /// <summary>People lost with sunk and shot-down units.</summary>
    static double Lost(Side side) => side.Units.Where(u => u.Sunk).Sum(u => u.Item.Crew * CrewShare(u.Crew) * Tuning.CrewLostWhenSunk);

    /// <summary>Trained people not serving in any unit.</summary>
    public static double Spare(Side side) => side.Trained - Lost(side) - Assigned(side);

    /// <summary>Whether a side could crew an item when it arrives, counting the people it trains meanwhile and the crews its
    /// other orders will need.</summary>
    public static bool CanCrew(Side side, Item item, int count = 1)
    {
        double meanwhile = side.Intake * item.BuildMonths / 12.0;
        double ordered = side.Orders.Sum(o => o.Item.Crew);
        return Spare(side) + meanwhile - ordered >= item.Crew * count;
    }

    /// <summary>People a side has for crews on the first day: as many as its yearly budget keeps, at
    /// Tuning.SpendPerPerson each scaled by its pay level, times the share who serve in crews.</summary>
    public static double CrewPool(Side side) => side.BudgetPerYear / (Tuning.SpendPerPerson * side.PayLevel) * Tuning.SeaGoingShare;

    /// <summary>People the human has for the crews of the navy it commissions.</summary>
    public double CommissionCrews => CrewPool(Human) - Assigned(Human);

    /// <summary>Sets the pool at the start, and the yearly intake. A starting navy draws its crews from it.</summary>
    void StartCrews(Side side)
    {
        side.Trained = CrewPool(side);
        side.Intake = side.Trained * Tuning.IntakeShareOfPool;
        side.StartingCrews = Assigned(side);
    }

    /// <summary>The best crew level a new or laid-up unit can have from the people free.</summary>
    static Crew BestCrew(Side side, Item item)
    {
        double spare = Spare(side);
        if (spare >= item.Crew) return Crew.Full;
        if (spare >= item.Crew * Tuning.ReducedCrewShare) return Crew.Reduced;
        return Crew.None;
    }

    /// <summary>A month of training: new people join, and laid-up units take crews if people are free.</summary>
    void TrainCrews(Side side, double years)
    {
        side.Trained += side.Intake * years;
        if (side.ConscriptionFromDay > 0 && WarDay >= side.ConscriptionFromDay)
        {
            double conscripts = side.Intake * (Tuning.ConscriptIntakeFactor - 1) * years;
            side.Trained += conscripts;
            side.Conscripts += conscripts;
        }
        if (side.ReservistsDueDay > 0 && WarDay >= side.ReservistsDueDay)
        {
            double reservists = side.StartingCrews * Tuning.ReservistShare;
            side.Trained += reservists;
            side.ReservistsDueDay = 0;
            if (side == Human) Say($"{reservists:N0} reservists report for duty.", LogKind.Fleet);
        }
        // A crew joins its ship in harbour, or at the builder's yard for a ship still to sail in.
        foreach (var u in side.Afloat.Where(u => u.Crew == Crew.None && (u.Item.IsAircraft || u.Item.IsShore || InPort(side, u) || u.ArrivesDay > Today))
                     .OrderBy(u => u.Id).ToList())
        {
            var crew = BestCrew(side, u.Item);
            if (crew == Crew.None) break;
            u.Crew = crew;
            if (side == Human) Say($"{u.Name} has a crew at last.", LogKind.Fleet);
        }
    }

    /// <summary>The share of a side's people who are wartime conscripts. Their lack of skill lowers every crew's readiness.</summary>
    public static double ConscriptShare(Side side) => side.Trained <= 0 ? 0 : Math.Min(1, side.Conscripts / side.Trained);

    /// <summary>Recalls the reservists: people who left the navy in recent years. Once only, in war.</summary>
    public string RecallReservists(Side side)
    {
        if (Phase != Phase.War && Phase != Phase.Ceasefire) return "Reservists can only be recalled in war.";
        if (side.ReservistsRecalled) return "The reservists have already been recalled.";
        side.ReservistsRecalled = true;
        side.ReservistsDueDay = WarDay + Tuning.ReservistDays;
        return null;
    }

    /// <summary>Calls up conscripts for the rest of the war. They arrive after basic training.</summary>
    public string CallUpConscripts(Side side)
    {
        if (Phase != Phase.War && Phase != Phase.Ceasefire) return "Conscripts can only be called up in war.";
        if (side.ConscriptionFromDay > 0) return "Conscripts are already being called up.";
        side.ConscriptionFromDay = WarDay + Tuning.ConscriptTrainingDays;
        return null;
    }

    /// <summary>Changes a unit's crew level, if people are free for a larger crew.</summary>
    public string SetCrew(Side side, Unit unit, Crew crew)
    {
        if (unit.Item.IsFixedSite) return $"{unit.Name} is staffed by the nation, not the navy.";
        if (!unit.Item.IsAircraft && !unit.Item.IsShore && !InPort(side, unit)) return $"{unit.Name} must be in harbour to change its crew.";
        double needed = unit.Item.Crew * (CrewShare(crew) - CrewShare(unit.Crew));
        if (needed > Spare(side)) return $"{unit.Name} needs {needed:N0} more people. You have {Math.Max(0, Spare(side)):N0} free.";
        unit.Crew = crew;
        return null;
    }
}
