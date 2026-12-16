using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>One of a side's national sites in a campaign: a terminal, refinery, plant, city or link on its coast, with its
/// health. See docs/stakes-and-loops.md.</summary>
public class Site
{
    /// <summary>Its number, from 1, in the order of SiteData.</summary>
    public int Id;
    public SiteRow Row;
    /// <summary>The side whose coast it stands on.</summary>
    public Side Owner;
    /// <summary>Where it stands, in km on the theatre's map.</summary>
    public double X, Y;
    /// <summary>Where its model stands in the tactical view, in km on the map: its place, or beside it where something else
    /// stands there (Campaign.StandNationalSites).</summary>
    public double StandX, StandY;
    /// <summary>Km from it to the sea: 0 at the waterline or offshore.</summary>
    public double SeaKm;
    /// <summary>Its model's parts and damage points: see SiteModel.</summary>
    public SiteModel Model;
    /// <summary>Damage on each of its model's parts, and whether each is destroyed. Damage on a part still standing costs
    /// no income, and is mended after the lost parts.</summary>
    public double[] PartDamage;
    public bool[] PartLost;
    /// <summary>Days of work done on the lost part being mended now.</summary>
    public double Mending;
    /// <summary>What it is worth, in millions, fixed at the start: see Campaign.SiteValueOf.</summary>
    public double Value;
    /// <summary>The income it has lost so far, in millions, and the income lost so far and still to come, as last booked to
    /// its owner's value lost.</summary>
    public double LossSoFar, LossBooked;
    /// <summary>The war minute it was last hit, or -1, and the side that hit it.</summary>
    public int LastHitMinute = -1;
    public Side LastHitBy;

    public string Name => Row.Name;
    public SiteKind Kind => Row.Kind;
    /// <summary>The rung of the escalation ladder that opens it to attack.</summary>
    public int Rung => Row.Rung;
    public bool Civil => Row.Rung >= 3;

    /// <summary>The integrity of its destroyed parts.</summary>
    public double Lost => Enumerable.Range(0, PartLost.Length).Where(i => PartLost[i]).Sum(i => Model.Parts[i].Integrity);

    /// <summary>From 1, whole, to 0: 1 less its destroyed parts' integrity over its model's damage points, as the game
    /// counts a land unit's damage.</summary>
    public double Health => HealthWith(Lost);

    public double HealthWith(double lost) => Math.Clamp(1 - lost / Model.DamagePoints, 0, 1);

    /// <summary>Destroyed, as the game destroys the model: its destroyed parts pass Tuning.SiteWreckedAbove of its damage
    /// points. It comes back part by part, as any damaged site does.</summary>
    public bool Destroyed => Lost > Tuning.SiteWreckedAbove * Model.DamagePoints;

    /// <summary>Days a lost part takes to mend at full rate: its share of the parts' integrity of RebuildDays, but no less
    /// than RepairDays.</summary>
    public double PartDays(int i)
    {
        double all = Model.Parts.Sum(p => p.Integrity);
        return Math.Max(Row.RepairDays, Row.RebuildDays * Model.Parts[i].Integrity / Math.Max(1e-9, all));
    }

    /// <summary>Its lost parts in the order its crews mend them: the quickest first, so the most comes back soonest.</summary>
    public List<int> MendOrder() => Enumerable.Range(0, PartLost.Length).Where(i => PartLost[i])
        .OrderBy(PartDays).ThenByDescending(i => Model.Parts[i].Integrity).ThenBy(i => i).ToList();
}

/// <summary>The rounds a unit fires at a site: see Campaign.SiteLoad.</summary>
public class SiteRounds
{
    /// <summary>Rounds it carries that can hit the site.</summary>
    public readonly int Rounds;
    /// <summary>Their average power, and their longest range in km.</summary>
    public readonly double Warhead, RangeKm;
    /// <summary>Bombs: the aircraft flies over the site.</summary>
    public readonly bool Bombs;
    /// <summary>Rounds an aircraft fires in its one pass: its stick of bombs, or all its missiles.</summary>
    public readonly int PerPass;

    public SiteRounds(int rounds, double warhead, double rangeKm, bool bombs, int perPass) =>
        (Rounds, Warhead, RangeKm, Bombs, PerPass) = (rounds, warhead, rangeKm, bombs, Math.Min(rounds, perPass));

    public override string ToString() => $"{Rounds} x {Warhead:0} to {RangeKm:0} km{(Bombs ? $", bombs, {PerPass} a pass" : "")}";
}

/// <summary>Each side's state when the war ended, for the ledger.</summary>
public class LedgerSide
{
    /// <summary>Each of its sites' health at the end, by id.</summary>
    public Dictionary<int, double> SiteHealth = new Dictionary<int, double>();
    /// <summary>The share of its sites' income they still brought in, and the rung it held.</summary>
    public double IncomeShare;
    public int Rung;
    /// <summary>Its fleet's value when the war began and at the end, and the value its sites lost.</summary>
    public double FleetAtStart, FleetAtEnd, SiteValueLost;
}

/// <summary>The score of a won campaign, in its parts, each worth up to 100 points, as DESIGN.md says. The weights are
/// design choices. The score never changes who won, and a lost campaign has none.</summary>
public class ScoreCard
{
    public double DelayYears, Exchange, MoneyLeft, SitesKept;
    /// <summary>Points: 100 for the longest delay the scenario allows, 20 for each unit of the cost exchange up to 5, 100 for
    /// a year's budget left, and Tuning.ScorePerSitesKept for all the human's sites' value kept. Design choices.</summary>
    public double DelayPoints, ExchangePoints, MoneyPoints, SitesPoints;
    public double Total => DelayPoints + ExchangePoints + MoneyPoints + SitesPoints;
}

/// <summary>
/// National sites, the escalation ladder and repairs.
/// <list type="bullet">
/// <item>Sites: each side's real sites at the place, from SiteData. Each carries a share of its nation's income and a
/// weight in its will. A theatre with no place has none.</item>
/// <item>Income: each side's income is cut by the income its damaged sites no longer bring in.</item>
/// <item>Will and support: the attacker's will falls with the value its sites lose, as with its ships. The defender's
/// support rallies when its civil sites are hit, and wears down with the income lost.</item>
/// <item>The ladder: each side holds a rung from 0 to 3. A side may attack an enemy site only from the site's rung up.</item>
/// <item>Repair: each side mends its damaged sites every day, the first in its order fastest.</item>
/// </list>
/// </summary>
public partial class Campaign
{
    /// <summary>Both sides' sites, built at the start.</summary>
    public readonly List<Site> Sites = new List<Site>();

    /// <summary>What each rung opens, by number, for the log and the interface.</summary>
    public static readonly string[] RungNames = { "limited", "weapons free", "economic sites", "civil sites" };

    int playerRung, neighbourRung;
    /// <summary>The war day the computer will match the human's higher rung, or -1.</summary>
    int rungMatchDay = -1;
    /// <summary>The human stepped down in this ceasefire, so the computer may follow.</summary>
    bool humanSteppedDown;
    /// <summary>SiteWillLoss at the end of the last day of war.</summary>
    double siteLostBeforeToday;
    Random rungDice;

    /// <summary>The ledger at the end of the war, by side; null before.</summary>
    public LedgerSide PlayerLedger, NeighbourLedger;
    /// <summary>The score at the end of the war; null before.</summary>
    public ScoreCard Score;

    void BuildSites()
    {
        var place = Theatre.Place;
        if (place == null) return;
        var nav = Theatre.Nav();
        int id = 1;
        foreach (var row in SiteData.For(place.Name))
        {
            var (x, y) = Theatre.KmOf(row.Lat, row.Lon);
            // Owned by the side whose coast it is on, as IsDefenderPort decides for trade ports: the place's PlayerIsA names
            // the defender's coast.
            var owner = row.SideA == place.PlayerIsA ? Player : Neighbour;
            var model = row.Parts;
            var s = new Site
            {
                Id = id++, Row = row, Owner = owner, X = x, Y = y, StandX = x, StandY = y,
                SeaKm = row.Waterline || row.Offshore || nav == null ? 0 : nav.KmToSea(x, y),
                Model = model, PartDamage = new double[model.Parts.Length], PartLost = new bool[model.Parts.Length],
            };
            s.Value = SiteValueOf(s);
            Sites.Add(s);
        }
    }

    /// <summary>A site's value, in millions: its income share and will weight together, times its owner's budget, times
    /// Tuning.SiteValueYears. A distant power's sites at the place are its hosts', so they are valued at the defender's
    /// budget, a nation of the region. A design choice.</summary>
    double SiteValueOf(Site s) => (s.Row.Income + s.Row.Will) * SiteBudget(s) * Tuning.SiteValueYears;

    /// <summary>The yearly budget a site's income share is of: its owner's, or for a distant power the defender's.</summary>
    double SiteBudget(Site s) => s.Owner == Neighbour && Distant ? Player.BudgetPerYear : s.Owner.BudgetPerYear;

    public Site SiteById(int id) => Sites.FirstOrDefault(s => s.Id == id);

    public IEnumerable<Site> SitesOf(Side side) => Sites.Where(s => s.Owner == side);

    /// <summary>The share of a side's income its sites still bring in: 1 less the sum of each site's income share times the
    /// health it has lost. A distant power's income comes from home, not from its hosts' sites, so it stays 1.</summary>
    public double SiteIncomeShare(Side side)
    {
        if (side == Neighbour && Distant) return 1;
        return Math.Max(0, 1 - SitesOf(side).Sum(s => s.Row.Income * (1 - s.Health)));
    }

    /// <summary>The attacker's will its damaged economic sites take now: each site's weight in its will (SiteRow.Will, from
    /// tools/sites.csv) times the health it has lost. It saturates by itself: it never passes the will weight of all the
    /// attacker's economic sites, 0.1 for Kharg, 0.03 for Mina al-Bakr, so no one site can end a war. Iraq lost Mina
    /// al-Bakr in 1980 and fought on for 8 years. It falls back as the sites are mended.</summary>
    public double SiteWillLoss => SitesOf(Neighbour).Where(s => !s.Civil).Sum(s => s.Row.Will * (1 - s.Health));

    /// <summary>
    /// Parts of a site destroyed by a side, or by no one known. The owner's value lost is booked as the income lost until
    /// they are mended. A side that hits a site its rung keeps closed climbs to that rung. A hit on an economic site of the
    /// attacker's costs it will, as SiteWillLoss says, at the end of the day. A hit on a civil site adds outside pressure, turns suppliers against
    /// the side that hit it, and hardens its owner: the defender's support or the attacker's will.
    /// </summary>
    void LoseParts(Site s, List<int> parts, Side by)
    {
        parts = parts.Where(i => !s.PartLost[i]).Distinct().ToList();
        if (parts.Count == 0) return;
        double before = s.Health;
        foreach (int i in parts) s.PartLost[i] = true;
        double lost = before - s.Health;
        BookLosses(s.Owner);
        bool enemy = by != null && by != s.Owner;
        // Firing on a site the ladder keeps closed climbs the side that fired to the site's rung, with the pressure that
        // brings. In the tactical view the player can mark a closed site hostile and fire on it.
        if (enemy && AtWar && RungOf(by) < s.Rung)
        {
            SetRungOf(by, s.Rung);
            if (by == Human) ScheduleMatch();
        }
        if (enemy && s.Civil)
        {
            Pressure = Math.Min(1, Pressure + lost * Tuning.CivilHitPressure);
            Blame(by, lost * Tuning.CivilHitIllwill);
            if (s.Owner == Player) Support = Math.Min(1, Support + lost * s.Row.Will * Tuning.RallyPerCivilLoss);
            else Will = Math.Min(1, Will + lost * s.Row.Will * Tuning.RallyPerCivilLoss);
        }
        // The computer's sites show the health the human's intelligence guesses.
        Say($"{s.Name} {(s.Destroyed ? "destroyed" : "hit")}: health {HealthSeen(s).guess:P0}.", LogKind.War, Theatre.AreaAt(s.X, s.Y));
    }

    /// <summary>
    /// The tactical view reports damage to a site: the parts of its model the game has destroyed, by name, or with none
    /// named, its health from 0 to 1, which the rules meet by losing the parts that come nearest. The rules mend sites
    /// themselves, so a part already lost or a rise in health changes nothing. The side that fired is the one the game
    /// says: "human" or "computer". With none known, an open site counts as hit by its enemy, and a closed one by no one,
    /// so no one climbs the ladder or takes the blame. Returns why not, or null.
    /// </summary>
    public string SetSiteHealth(int id, double health, string firedBy = null, IEnumerable<string> partNames = null)
    {
        var s = SiteById(id);
        if (s == null) return "No such site.";
        var parts = new List<int>();
        var names = partNames?.ToList();
        if (names != null && names.Count > 0)
            parts = Enumerable.Range(0, s.Model.Parts.Length).Where(i => !s.PartLost[i] && names.Contains(s.Model.Parts[i].Name)).ToList();
        else
        {
            health = Math.Clamp(health, 0, 1);
            if (health >= s.Health) return null;
            double want = (s.Health - health) * s.Model.DamagePoints;
            foreach (int i in Enumerable.Range(0, s.Model.Parts.Length).Where(i => !s.PartLost[i]).OrderByDescending(i => s.Model.Parts[i].Integrity))
            {
                double size = s.Model.Parts[i].Integrity;
                // A site reported destroyed loses parts until the game would destroy it. Otherwise a part is taken while it
                // brings the damage nearer the health reported.
                bool standing = s.Lost + parts.Sum(p => s.Model.Parts[p].Integrity) <= Tuning.SiteWreckedAbove * s.Model.DamagePoints;
                if (!(health <= 0 && standing) && size >= 2 * want) continue;
                parts.Add(i);
                want -= size;
            }
        }
        if (parts.Count == 0) return null;
        var enemy = s.Owner == Player ? Neighbour : Player;
        var by = firedBy == "human" ? Human : firedBy == "computer" ? Computer : MayAttackSite(enemy, s) ? enemy : null;
        if (by != null && by != s.Owner)
        {
            s.LastHitMinute = WarMinute;
            s.LastHitBy = by;
        }
        LoseParts(s, parts, by);
        return null;
    }

    // ---------- The escalation ladder ----------

    /// <summary>A side's rung on the escalation ladder, from 0 to 3: 0, the first limits; 1, weapons free; 2, economic
    /// sites open; 3, civil sites open.</summary>
    public int RungOf(Side side) => side == Player ? playerRung : neighbourRung;

    /// <summary>The highest rung either side holds.</summary>
    public int TopRung => Math.Max(playerRung, neighbourRung);

    /// <summary>Whether a side's rung opens an enemy site to its attacks.</summary>
    public bool MayAttackSite(Side side, Site s) => s.Owner != side && RungOf(side) >= s.Rung;

    void SetRungOf(Side side, int rung)
    {
        rung = Math.Clamp(rung, 0, 3);
        if (RungOf(side) == rung) return;
        bool up = rung > RungOf(side);
        if (side == Player) playerRung = rung; else neighbourRung = rung;
        Say($"{(side == Human ? "You" : "Enemy")}: rung {rung}, {RungNames[rung]}{(up ? "" : ", down")}.", LogKind.Politics);
    }

    /// <summary>
    /// The human sets its rung. In war or a ceasefire it may climb to any higher rung. Only in a ceasefire may it step down,
    /// one rung at a time. Returns why not, or null.
    /// </summary>
    public string SetRung(int rung)
    {
        if (!AtWar) return "The ladder applies only in war.";
        if (rung < 0 || rung > 3) return "Rungs run from 0 to 3.";
        int now = RungOf(Human);
        if (rung == now) return $"You already hold rung {rung}.";
        if (rung < now)
        {
            if (Phase != Phase.Ceasefire) return "You may step down only in a ceasefire.";
            if (rung != now - 1) return "You may step down one rung at a time.";
            humanSteppedDown = true;
        }
        SetRungOf(Human, rung);
        if (rung > now) ScheduleMatch();
        return null;
    }

    /// <summary>The war's first rungs. The computer attacker starts at the lowest rung that lets it fire where its plan
    /// sends it: rung 1 under the Strike plan, whose target is the defender's port, and under a blockade or landing whose
    /// fleet's area lies in the defender's waters; otherwise rung 0. Every other side starts at rung 0.</summary>
    void StartRungs()
    {
        playerRung = 0;
        neighbourRung = !PlayAttacker && PlanNeedsWeaponsFree ? 1 : 0;
        rungMatchDay = -1;
        humanSteppedDown = false;
        rungDice ??= new Random(unchecked(Seed * 69621 ^ 0x5a17e));
    }

    /// <summary>Whether the attacker's plan needs it to fire in the defender's waters: always under the Strike plan, and
    /// under a blockade or landing when the area the plan sends its fleet to lies there.</summary>
    public bool PlanNeedsWeaponsFree => WarPlan == Plan.Strike || DefenderWaters(PlanArea);

    /// <summary>Draws the day the computer will match the human's higher rung. The draw uses dice of its own, so the
    /// admiral's other draws are not shifted.</summary>
    void ScheduleMatch()
    {
        if (RungOf(Computer) >= RungOf(Human) || rungMatchDay >= 0) return;
        rungDice ??= new Random(unchecked(Seed * 69621 ^ 0x5a17e));
        rungMatchDay = WarDay + rungDice.Next(Tuning.RungMatchDaysLeast, Tuning.RungMatchDaysMost + 1);
    }

    /// <summary>
    /// Each day of war or ceasefire, the computer's rung:
    /// <list type="bullet">
    /// <item>It matches a higher rung of the human's within 1 to 3 days. It climbs to rung 3 only this way.</item>
    /// <item>A bold attacking admiral climbs to rung 2 by itself once its will falls below a half.</item>
    /// <item>In a ceasefire it steps down one rung after the human does.</item>
    /// </list>
    /// Watched (Spectate), the human's side is the computer's too: it matches a higher rung of the attacker's the same day.
    /// </summary>
    void ComputerRung()
    {
        var computer = Computer;
        if (Spectate && Phase == Phase.War && RungOf(Human) < RungOf(computer)) SetRungOf(Human, RungOf(computer));
        if (RungOf(computer) < RungOf(Human))
        {
            ScheduleMatch();
            if (WarDay >= rungMatchDay)
            {
                SetRungOf(computer, RungOf(Human));
                rungMatchDay = -1;
            }
        }
        else rungMatchDay = -1;
        if (computer == Neighbour && Phase == Phase.War && RungOf(computer) < 2)
        {
            if (staffDice == null) DrawAdmiral();
            if (Boldness > Tuning.RungBoldness && Will < Tuning.RungClimbWill) SetRungOf(computer, 2);
        }
        if (Phase == Phase.Ceasefire && humanSteppedDown && RungOf(computer) > RungOf(Human))
            SetRungOf(computer, RungOf(computer) - 1);
        if (Phase != Phase.Ceasefire) humanSteppedDown = false;
    }

    // ---------- Repair ----------

    /// <summary>Sets the human's repair order by site id. Returns why not, or null.</summary>
    public string SetRepairOrder(IEnumerable<int> ids)
    {
        var list = ids.Distinct().ToList();
        if (list.Any(id => SiteById(id)?.Owner != Human)) return "Only your own sites can be ordered.";
        Human.RepairOrder = list;
        return null;
    }

    /// <summary>A side's damaged sites in the order its crews mend them: the human's order first, then the sites with
    /// lost parts that come back whole soonest, then those with only damage on parts still standing. The computer orders
    /// the same way without an order of its own.</summary>
    public List<Site> RepairQueue(Side side)
    {
        var order = side == Human ? side.RepairOrder : new List<int>();
        return SitesOf(side).Where(Damaged)
            .OrderBy(s => order.IndexOf(s.Id) is int i && i >= 0 ? i : int.MaxValue)
            .ThenBy(s => s.PartLost.Any(x => x) ? 0 : 1)
            .ThenBy(FullRateDays).ThenBy(s => s.Id).ToList();
    }

    static bool Damaged(Site s) => s.PartLost.Any(x => x) || s.PartDamage.Any(d => d > 0);

    /// <summary>Days to mend the damage on a part still standing at full rate: its share of the part's integrity of the
    /// part's days.</summary>
    static double DamageDays(Site s, int i) => s.PartLost[i] ? 0 : s.PartDays(i) * Math.Min(1, s.PartDamage[i] / s.Model.Parts[i].Integrity);

    /// <summary>Days of work left to mend a site whole at full rate: each lost part's days, less the work done on the
    /// first, then the damage on parts still standing.</summary>
    static double FullRateDays(Site s)
    {
        var order = s.MendOrder();
        double lost = order.Count == 0 ? 0 : Math.Max(0, order.Sum(s.PartDays) - s.Mending);
        return lost + Enumerable.Range(0, s.PartDamage.Length).Sum(i => DamageDays(s, i));
    }

    /// <summary>The share of full rate a site's crews work at: 1 for the first in its owner's queue, Tuning.SiteRepairOthers
    /// for the rest.</summary>
    double RepairRate(Site s) => RepairQueue(s.Owner).FirstOrDefault() == s ? 1 : Tuning.SiteRepairOthers;

    /// <summary>Days a site takes to mend to whole at the rate its place in the queue gives it.</summary>
    public double DaysToMend(Site s) => Damaged(s) ? FullRateDays(s) / RepairRate(s) : 0;

    /// <summary>
    /// A day of repairs, after each damaged site's income lost in the day past is counted:
    /// <list type="bullet">
    /// <item>The first site in each side's queue mends at full rate, the rest at Tuning.SiteRepairOthers of it.</item>
    /// <item>A site's crews mend its lost parts one at a time, the quickest first. A part stands again once its days of
    /// work are done.</item>
    /// <item>Once its lost parts stand, the damage on its other parts is mended at the same rate: a part's days for its
    /// whole integrity.</item>
    /// </list>
    /// Each side's value lost is then booked again, as the time its sites stay down has changed.
    /// </summary>
    void RepairSites()
    {
        foreach (var side in new[] { Player, Neighbour })
        {
            foreach (var s in SitesOf(side)) s.LossSoFar += IncomePerDay(s) * (1 - s.Health);
            var queue = RepairQueue(side);
            for (int q = 0; q < queue.Count; q++)
            {
                var s = queue[q];
                double work = q == 0 ? 1 : Tuning.SiteRepairOthers;
                bool lostAny = s.PartLost.Any(x => x);
                foreach (int i in s.MendOrder())
                {
                    double need = s.PartDays(i) - s.Mending;
                    if (work < need)
                    {
                        s.Mending += work;
                        work = 0;
                        break;
                    }
                    work -= need;
                    s.Mending = 0;
                    s.PartLost[i] = false;
                    s.PartDamage[i] = 0;
                }
                for (int i = 0; i < s.PartDamage.Length && work > 0; i++)
                {
                    double days = DamageDays(s, i);
                    if (days <= 0) continue;
                    double done = Math.Min(work, days);
                    s.PartDamage[i] = done >= days ? 0 : s.PartDamage[i] * (1 - done / days);
                    work -= done;
                }
                if (side == Human && lostAny && !s.PartLost.Any(x => x)) Say($"{s.Name} repaired.", LogKind.War, Theatre.AreaAt(s.X, s.Y));
            }
            BookLosses(side);
        }
    }

    // ---------- Income lost ----------

    /// <summary>The income a site brings in a day when whole, in millions.</summary>
    double IncomePerDay(Site s) => s.Row.Income * SiteBudget(s) / 365;

    /// <summary>
    /// The income a site would lose until mended whole, in millions, with a share of each part lost, after some days of
    /// work on the first, at a share of full rate. Its crews mend the parts in its mend order, each in its share of its
    /// days, and the site earns its health meanwhile. The war books a site's losses with this, and the attacker's sum
    /// before war weighs its sites' risk with it.
    /// </summary>
    double LossAhead(Site s, double[] lostShare, double done, double rate)
    {
        if (rate <= 0) return 0;
        var order = Enumerable.Range(0, lostShare.Length).Where(i => lostShare[i] > 0)
            .OrderBy(s.PartDays).ThenByDescending(i => s.Model.Parts[i].Integrity).ThenBy(i => i).ToList();
        double lost = order.Sum(i => s.Model.Parts[i].Integrity * lostShare[i]), down = 0;
        foreach (int i in order)
        {
            double days = Math.Max(0, s.PartDays(i) * lostShare[i] - done) / rate;
            done = 0;
            down += (1 - s.HealthWith(lost)) * days;
            lost -= s.Model.Parts[i].Integrity * lostShare[i];
        }
        return down * IncomePerDay(s);
    }

    /// <summary>Books each of a side's sites' income lost to its value lost: the income lost so far, and that still to come
    /// at its crews' present rate. A change from what was booked before, as when a site moves up the queue, is added.</summary>
    void BookLosses(Side side)
    {
        foreach (var s in SitesOf(side))
        {
            double ahead = s.PartLost.Any(x => x)
                ? LossAhead(s, s.PartLost.Select(x => x ? 1.0 : 0).ToArray(), s.Mending, RepairRate(s)) : 0;
            double book = s.LossSoFar + ahead;
            side.SiteValueLost += book - s.LossBooked;
            s.LossBooked = book;
        }
    }

    // ---------- What sites do each day ----------

    /// <summary>The start of a day of war or ceasefire: repairs and the computer's rung.</summary>
    void SitesDay()
    {
        RepairSites();
        ComputerRung();
    }

    /// <summary>Each day of war, the defender's support wears down with the income its sites have lost.</summary>
    void SupportWears() => Support -= (1 - SiteIncomeShare(Player) + TradeIncomeLost(Player)) * Tuning.SupportWearPerIncomeLost;

    // ---------- What can hit a site ----------

    /// <summary>
    /// The rounds an item fires at a site, or null if none can hit it. Design choices, from how the game lets weapons hit
    /// land:
    /// <list type="bullet">
    /// <item>Its land-attack load (Item.Land), if any of those rounds reach the site: any of them at the waterline or
    /// offshore, only those that reach any installation inland. Anti-radiation missiles alone hit only a site with a
    /// radar.</item>
    /// <item>Failing that, an offshore platform or buoy is hit by any anti-ship missile or bomb, as the game's oil rigs
    /// are.</item>
    /// </list>
    /// </summary>
    public static SiteRounds SiteLoad(Item item, Site s)
    {
        var land = item.Land;
        bool shore = s.Row.Waterline || s.Row.Offshore;
        int rounds = shore ? land.Rounds : land.InlandRounds;
        if (rounds > 0 && !(land.RadarOnly && !s.Model.Radar))
            return new SiteRounds(rounds, land.Warhead, land.RangeKm, land.Bombs, land.Bombs ? Math.Max(1, land.Stick) : rounds);
        var ship = item.AntiShipMissile;
        if (s.Row.Offshore && ship.Rounds > 0)
            return new SiteRounds(ship.Rounds, ship.Warhead, ship.RangeKm, item.Overfly, item.Overfly ? Math.Max(1, item.Stick) : ship.Rounds);
        return null;
    }

    /// <summary>Whether an item's weapons can hit a site: see SiteLoad.</summary>
    public static bool CanHit(Item item, Site s) => SiteLoad(item, s) != null;

    /// <summary>Whether a unit of a side could reach a site to fire on it: an aircraft within its radius of a base, a battery
    /// within its weapon range, a ship or submarine within its weapon range of the sea by the site.</summary>
    bool CanReach(Side side, Unit u, Site s)
    {
        if (u.Item.IsAircraft)
            return AirBases(side, u).Any(b => Math.Sqrt(Math.Pow(Theatre.Areas[b].X - s.X, 2) + Math.Pow(Theatre.Areas[b].Y - s.Y, 2)) <= u.Item.RadiusKm);
        double range = SiteLoad(u.Item, s)?.RangeKm ?? 0;
        if (u.Item.IsBattery)
            return Math.Sqrt(Math.Pow(u.X - s.X, 2) + Math.Pow(u.Y - s.Y, 2)) <= range;
        return (u.Item.IsSurface || u.Item.IsSubmarine) && s.SeaKm <= range;
    }

    // ---------- The attacker's sum before war ----------

    /// <summary>
    /// What the defender's forces could do to the attacker's sites in the war, in millions: the site risk. An estimate the
    /// attacker plans with before war; it resolves nothing. A design choice:
    /// <list type="bullet">
    /// <item>The attacker assumes the defender climbs to rung 2, so only economic sites count.</item>
    /// <item>Each unit that can hit and reach a site fires its land load (SiteLoad) on it each day, for Tuning.SiteRaidDays
    /// days: aircraft one pass a day, their bomb stick or their missiles; ships and batteries half a load in each of the
    /// battle's rounds. Missiles find their mark at Tuning.MissileReachChance, bombs at Tuning.BombHitChance. Aircraft
    /// get through the attacker's fighters and anti-air sites by AirSurvival, ships and submarines by
    /// Tuning.SiteRaidGetThrough.</item>
    /// <item>Each hit strikes one part at a target point and destroys it with the chance its damage draw reaches the
    /// part's integrity, as in the war.</item>
    /// <item>The loss is the income the site would lose until mended, with its crews at full rate: LossAhead, the same sum
    /// the war books.</item>
    /// </list>
    /// </summary>
    public double SiteRisk(double error = 1)
    {
        double risk = 0;
        var units = Player.Afloat.Where(u => u.Crew != Crew.None
                                             && (u.Item.IsAircraft || u.Item.IsSurface || u.Item.IsSubmarine || u.Item.IsBattery)).ToList();
        foreach (var s in SitesOf(Neighbour).Where(s => s.Rung <= 2))
        {
            var reach = units.Where(u => CanHit(u.Item, s) && CanReach(Player, u, s)).ToList();
            if (reach.Count == 0) continue;
            var planes = reach.Where(u => u.Item.IsAircraft).ToList();
            double survive = planes.Count == 0 ? 1 : AirSurvival(planes.Count, Neighbour, Theatre.AreaAt(s.X, s.Y));
            double hits = 0, power = 0;
            foreach (var u in reach)
            {
                var load = SiteLoad(u.Item, s);
                double h = u.Item.IsAircraft
                    ? load.PerPass * (load.Bombs ? Tuning.BombHitChance : Tuning.MissileReachChance) * u.Readiness * survive
                    : Math.Min(load.Rounds, (load.Rounds + 1) / 2 * Tuning.BattleRounds) * Tuning.MissileReachChance * u.Readiness
                      * (u.Item.IsBattery ? 1 : Tuning.SiteRaidGetThrough);
                hits += h;
                power += h * load.Warhead;
            }
            if (hits <= 0) continue;
            risk += LossAhead(s, ExpectedLost(s, hits * Tuning.SiteRaidDays * error, power / hits), 0, 1);
        }
        return risk;
    }

    /// <summary>The share of each of a site's parts a number of hits of a power would destroy, on average: each hit strikes
    /// a target point's part and destroys it with the chance its damage draw reaches Tuning.SitePartLostAt of the part's
    /// integrity.</summary>
    static double[] ExpectedLost(Site s, double hits, double power)
    {
        int n = s.Model.Parts.Length;
        var aimed = new double[n];
        if (s.Model.Aims.Length > 0) foreach (int i in s.Model.Aims) aimed[i] += 1.0 / s.Model.Aims.Length;
        else for (int i = 0; i < n; i++) aimed[i] = 1.0 / n;
        var (least, most) = Tuning.SiteHitDamage;
        var share = new double[n];
        for (int i = 0; i < n; i++)
        {
            double need = Tuning.SitePartLostAt * s.Model.Parts[i].Integrity / Math.Max(1e-9, power);
            double kill = Math.Clamp((most - need) / (most - least), 0, 1);
            share[i] = 1 - Math.Pow(1 - aimed[i] * kill, hits);
        }
        return share;
    }

    /// <summary>The attacker's sum before war, in its three parts, in millions, before its staff's error: what the
    /// defender could do to its fleet, and to its sites, and the losses it will accept.</summary>
    public (double fleetRisk, double siteRisk, double resolve) Deterrence()
    {
        double fleet = FleetRisk(1);
        return (fleet >= double.MaxValue ? 0 : fleet, SiteRisk(1), Resolve());
    }

    /// <summary>The three parts of the attacker's sum as the human's intelligence sees them, with the error of DangerSeen:
    /// each a best guess and the range it is sure of.</summary>
    public ((double low, double guess, double high) fleetRisk, (double low, double guess, double high) siteRisk,
        (double low, double guess, double high) resolve) DeterrenceSeen()
    {
        var (fleet, site, resolve) = Deterrence();
        double s = Math.Exp(SeenSpread);
        (double, double, double) Seen(double truth, int kind)
        {
            double guess = truth * SeenError(kind);
            return (guess / s, guess, guess * s);
        }
        return (Seen(fleet, 5), Seen(site, 6), Seen(resolve, 7));
    }

    // ---------- The ledger ----------

    /// <summary>At the end of the war: each side's sites, income share and rung, and the score.</summary>
    void KeepLedger()
    {
        LedgerSide Of(Side side, double fleetAtStart) => new LedgerSide
        {
            SiteHealth = SitesOf(side).ToDictionary(s => s.Id, s => s.Health),
            IncomeShare = SiteIncomeShare(side),
            Rung = RungOf(side),
            FleetAtStart = fleetAtStart,
            FleetAtEnd = side.FleetValue,
            SiteValueLost = side.SiteValueLost,
        };
        PlayerLedger = Of(Player, playerValueAtWarStart);
        NeighbourLedger = Of(Neighbour, neighbourValueAtWarStart);
        // Only a won campaign is scored.
        Score = null;
        if (HumanWon != true) return;
        var human = SitesOf(Human).ToList();
        double total = human.Sum(s => s.Value);
        var card = new ScoreCard
        {
            DelayYears = PlayAttacker ? 0 : DelayYears,
            Exchange = Computer.ValueLost / Math.Max(1, Human.ValueLost),
            MoneyLeft = Human.Treasury,
            SitesKept = total <= 0 ? 1 : human.Sum(s => s.Value * s.Health) / total,
        };
        card.DelayPoints = 100 * Math.Min(1, card.DelayYears / Math.Max(1.0 / 12, Scenario.MaxDelayMonths / 12.0));
        card.ExchangePoints = 20 * Math.Min(5, card.Exchange);
        card.MoneyPoints = 100 * Math.Min(1, Math.Max(0, card.MoneyLeft) / Math.Max(1, HumanBudget));
        card.SitesPoints = Tuning.ScorePerSitesKept * Math.Min(1, card.SitesKept);
        Score = card;
    }
}
