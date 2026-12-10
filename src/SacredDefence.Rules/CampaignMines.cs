using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Mines. What limits them is what limited them in real wars:
/// <list type="bullet">
/// <item>Laying: ships carry their real mine loads from port to the minefield, one trip at a time, once the war starts.</item>
/// <item>Depth: moored mines need their cable to reach the bottom, so deep areas cannot be mined.</item>
/// <item>Lanes: the attacker sweeps a lane and keeps to it. The lane holds the same share of the mines as its share of the
/// area's width, so a bigger field costs the attacker more sweeping time rather than making every passage certain death.</item>
/// <item>Mines do not choose: a mined area that the player's own trade uses cuts the player's income, and the neutral
/// shipping they sink brings outside pressure and the anger of suppliers.</item>
/// </list>
/// The chance a ship hits a mine comes from geometry. A ship crossing a lane of width w meets each mine in it, and hits it if
/// the mine lies within the ship's beam d. With n mines in the lane, the chance of crossing safely is exp(-n d / w).
/// A ship off the lane meets the same density of mines, so merchant ships, which do not keep to it, use the whole area:
/// all its mines across its whole width.
/// </summary>
public partial class Campaign
{
    /// <summary>Mines in the attacker's lane through each area. The rest of each area's mines lie outside it.</summary>
    public readonly Dictionary<int, double> LaneMines = new Dictionary<int, double>();

    public bool CanMine(int area) => Theatre.Areas[area].DepthM <= Tuning.MooredMineMaxDepthM && !Theatre.IsPort(area);

    /// <summary>The chance a ship of this beam, entering an area by the attacker's lane, hits a mine.</summary>
    public double MineHitChance(int area, double beamM) =>
        1 - Math.Exp(-LaneMines.GetValueOrDefault(area) * beamM / 1000 / Tuning.SweptLaneWidthKm);

    /// <summary>The average beam of a side's ships, for judging mines against its fleet as a whole.</summary>
    static double FleetBeamM(Side side)
    {
        var beams = side.Afloat.Where(u => u.Item.IsSurface && u.Item.BeamM > 0).Select(u => u.Item.BeamM).ToList();
        return beams.Count == 0 ? 10 : beams.Average();
    }

    /// <summary>The share of an area's width that the attacker's lane takes, so the share of its mines that lie in the lane.</summary>
    double LaneShare(int area) => Math.Min(1, Tuning.SweptLaneWidthKm / Theatre.Areas[area].WidthKm);

    /// <summary>The areas of the player's minefield zones that can be mined.</summary>
    public List<int> MineSectors => Player.PatrolZones.Where(z => z.Type == ZoneType.Minefield).SelectMany(z => z.Sectors).Where(CanMine).Distinct().ToList();

    /// <summary>A player's minelayer assigned to a minefield zone, and the zone's areas that can be mined.</summary>
    List<int> MinefieldOf(Unit u)
    {
        var z = ZoneById(u.PatrolZone);
        return z == null || z.Type != ZoneType.Minefield ? null : z.Sectors.Where(CanMine).ToList();
    }

    /// <summary>
    /// Minelayers assigned to a minefield zone shuttle while mines are in store: they embark mines at the home port, sail
    /// to the area of the zone with fewest mines, lay them, and come back for more. When the store is empty they return to
    /// their stations.
    /// </summary>
    void MinelayingOrders()
    {
        foreach (var u in Player.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft && !u.Refuelling))
        {
            var field = MinefieldOf(u);
            if (field == null || field.Count == 0)
            {
                u.MineTarget = -1;
                continue;
            }
            if (u.MinesAboard == 0 && Player.MinesInStock == 0)
            {
                u.Destination = u.Station;
                continue;
            }
            if (u.MinesAboard == 0)
            {
                if (u.Zone == Theatre.DefenderPort)
                {
                    u.MinesAboard = Math.Min(Player.MinesInStock, u.Item.MineLoad);
                    Player.MinesInStock -= u.MinesAboard;
                    u.MineTarget = -1;
                }
                else
                {
                    u.Destination = Theatre.DefenderPort;
                    continue;
                }
            }
            if (!field.Contains(u.MineTarget))
                u.MineTarget = field.OrderBy(a => Mines.GetValueOrDefault(a)).ThenBy(a => Theatre.Steps(a, Theatre.Objective)).First();
            u.Destination = u.MineTarget;
        }
    }

    /// <summary>Ships that have reached their mine area with mines aboard lay them.</summary>
    void LayMines()
    {
        var layers = Player.Afloat.Where(u => u.MinesAboard > 0 && u.MineTarget >= 0 && u.Zone == u.MineTarget && CanMine(u.Zone)).ToList();
        foreach (var g in layers.GroupBy(u => u.Zone))
        {
            int area = g.Key, laid = g.Sum(u => u.MinesAboard);
            foreach (var u in g) { u.MinesAboard = 0; u.MineTarget = -1; }
            Mines[area] = Mines.GetValueOrDefault(area) + laid;
            LaneMines[area] = LaneMines.GetValueOrDefault(area) + laid * LaneShare(area);
            if (!PlayAttacker) Say($"{g.Count()} of your ships lay {laid} mines in {Theatre.InText(area)}. {Mines[area]} are there now.", LogKind.War, area);
        }
    }

    /// <summary>A ship entering a mined area may hit a mine in its lane. Sweepers do not: they cut mines loose ahead of them.</summary>
    void MineCheck(Unit u)
    {
        if (u.Item.IsSweeper || u.Item.IsSubmarine || rng.NextDouble() >= MineHitChance(u.Zone, u.Item.BeamM)) return;
        Mines[u.Zone] = Math.Max(0, Mines.GetValueOrDefault(u.Zone) - 1);
        LaneMines[u.Zone] = Math.Max(0, LaneMines.GetValueOrDefault(u.Zone) - 1);
        knownMines.Add(u.Zone);
        var report = new BattleReport { Zone = u.Zone, A = Player, B = Neighbour };
        Battle.Hit(u, Tuning.MineWarhead, report);
        Say(u.Sunk ? $"{u.Name} hits a mine in {Theatre.InText(u.Zone)} and sinks." : $"{u.Name} hits a mine in {Theatre.InText(u.Zone)}.", LogKind.Battle, u.Zone);
    }

    /// <summary>Sweepers clear the lane through the area they are in, a share of a day's work each step.</summary>
    void Sweep(double share)
    {
        foreach (var area in LaneMines.Keys.ToList())
        {
            int sweepers = Neighbour.Afloat.Count(s => s.Item.IsSweeper && s.Zone == area);
            if (sweepers == 0 || LaneMines[area] <= 0) continue;
            knownMines.Add(area);
            double cleared = Math.Min(LaneMines[area], sweepers * Tuning.SweptPerDay * share);
            LaneMines[area] -= cleared;
            double carry = sweptCarry.GetValueOrDefault(area) + cleared;
            int whole = (int)carry;
            sweptCarry[area] = carry - whole;
            Mines[area] = Math.Max(0, Mines.GetValueOrDefault(area) - whole);
        }
    }

    /// <summary>
    /// Where mines known to the attacker lie ahead of its fleet, the fleet waits while its sweepers clear the lane,
    /// until the chance of a hit is one it will accept.
    /// </summary>
    int SweepFirst(int target)
    {
        if (!knownMines.Contains(target) || MineHitChance(target, FleetBeamM(Neighbour)) <= Tuning.AcceptableMineRisk) return target;
        if (!Neighbour.Afloat.Any(u => u.Item.IsSweeper)) return target;
        return Theatre.Towards(target, Theatre.AttackerPort);
    }

    /// <summary>
    /// Mines in areas the player's own trade passes through: the share of merchant ships that would be lost there.
    /// Insurers and owners keep that share of the trade away. Merchant ships cross the whole area, not the attacker's lane.
    /// </summary>
    double OwnTradeLost => Theatre.Areas.Select((a, i) => a.Trade && a.WidthKm > 0
        ? 1 - Math.Exp(-Mines.GetValueOrDefault(i) * Tuning.MerchantBeamM / 1000 / a.WidthKm) : 0).DefaultIfEmpty(0).Max();

    /// <summary>Mined trade lanes sink neutral ships too. Outside powers press for a ceasefire, and suppliers turn against the player.</summary>
    void NeutralShipping()
    {
        double lost = OwnTradeLost;
        if (lost <= 0) return;
        Pressure += lost / Tuning.DaysToCeasefire;
        foreach (var s in Suppliers.All.Where(s => s != Suppliers.Local))
            Player.Relations[s] = Math.Max(-1, Player.RelationWith(s) - lost * Tuning.MiningIllwillPerDay);
    }

    /// <summary>The mines the player could lay in an area within a number of days, from its store and its minelayers' trips.</summary>
    double MinesLayable(int area, double days)
    {
        if (!MineSectors.Contains(area)) return 0;
        int trip = Math.Max(1, 2 * SailDays(Theatre.DefenderPort, area));
        double capacity = Player.Afloat.Where(u => u.Item.MineLoad > 0 && !u.Item.IsAircraft && MinefieldOf(u)?.Contains(area) == true).Sum(u => u.Item.MineLoad) * Math.Ceiling(days / trip);
        return Math.Min(Player.MinesInStock, capacity);
    }
}
