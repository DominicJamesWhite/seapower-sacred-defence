using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// Raids on national sites, on the campaign's clock. The rules plan and sail raids; the game fires every round.
/// <list type="bullet">
/// <item>Air strikes: a flight sent at a site flies to it with its escorts. Only aircraft whose weapons can hit the site
/// go.</item>
/// <item>Raids by ships: a ship ordered to raid a site sails to a point at sea within its land load's range.</item>
/// <item>The computer's raids: every so often, by its boldness, the computer plans a raid on the human's open site most
/// worth it, with the ships, boats and aircraft it has that can hit it. The raid sets out some hours later, and
/// intelligence may warn the human meanwhile: see CampaignWarnings.</item>
/// </list>
/// A site loses health only as the game reports it: see SetSiteHealth. In a time jump, a strike nearing a site, or the
/// computer's raid ships reaching their launch point, stop the jump, and the game fights the raid.
/// Sites are known to both sides from the start, so no search is needed.
/// </summary>
public partial class Campaign
{
    /// <summary>The human's ships ordered to raid a site, with the point they fire from.</summary>
    readonly Dictionary<Unit, (Site site, double x, double y)> raidOrders = new Dictionary<Unit, (Site, double, double)>();

    /// <summary>The war minute the computer may plan its next raid on a site, or -1 before its first; the ceasefires it
    /// has counted.</summary>
    int siteRaidFrom = -1, siteRaidCeasefires;

    // ---------- Reach ----------

    static double KmTo(double x, double y, Site s) => Math.Sqrt((x - s.X) * (x - s.X) + (y - s.Y) * (y - s.Y));

    /// <summary>The point of a straight path nearest a point.</summary>
    static (double x, double y) NearestOnPath(double px, double py, double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, length = dx * dx + dy * dy;
        double t = length < 1e-9 ? 0 : Math.Clamp(((px - ax) * dx + (py - ay) * dy) / length, 0, 1);
        return (ax + t * dx, ay + t * dy);
    }

    /// <summary>The km from a point to the nearest point of a straight path.</summary>
    static double KmToPath(double px, double py, double ax, double ay, double bx, double by)
    {
        var (x, y) = NearestOnPath(px, py, ax, ay, bx, by);
        return Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
    }

    /// <summary>The rounds a ship, submarine or battery carries that can hit a site: its land load (SiteLoad).</summary>
    static int LandRounds(Unit u, Site s) => SiteLoad(u.Item, s)?.Rounds ?? 0;

    /// <summary>Whether a ship or submarine could fire on a site from where it is now: its weapons can hit it, it carries
    /// rounds that can, and the site is within their range. The rung is not checked.</summary>
    public bool InReach(Unit u, Site s) =>
        (u.Item.IsSurface || u.Item.IsSubmarine) && !u.Sunk && SiteLoad(u.Item, s) is SiteRounds load && load.Rounds > 0
        && KmTo(u.X, u.Y, s) <= load.RangeKm;

    /// <summary>The enemy sites a ship or submarine of a side could fire on from where it is now, that its side's rung opens.</summary>
    public IEnumerable<Site> SitesInReach(Side side, Unit u) => Sites.Where(s => MayAttackSite(side, s) && !s.Destroyed && InReach(u, s));

    /// <summary>
    /// A point at sea from which weapons of a range reach a site: within 0.8 of the range, the one nearest a side's home
    /// port by sea. Null if there is none, as for a site far inland.
    /// </summary>
    public (double x, double y)? LaunchPoint(Site s, double rangeKm, Side side)
    {
        var nav = Theatre.Nav();
        if (rangeKm <= 0) return null;
        if (nav == null)
        {
            var m = Theatre.Middle(Theatre.AreaAt(s.X, s.Y));
            return KmTo(m.x, m.y, s) <= rangeKm ? m : null;
        }
        var (hx, hy) = Theatre.Middle(HomePort(side));
        (double x, double y)? best = null;
        double bestKm = double.MaxValue;
        foreach (double share in new[] { 0.8, 0.6, 0.4, 0.2 })
            for (int bearing = 0; bearing < 360; bearing += 10)
            {
                double a = bearing * Math.PI / 180, x = s.X + Math.Cos(a) * rangeKm * share, y = s.Y + Math.Sin(a) * rangeKm * share;
                if (!nav.IsSea(x, y)) continue;
                // Distances are to the home port, so the map's sea distances to it are worked out only once.
                double km = nav.KmBySea(x, y, hx, hy);
                if (km < bestKm) (best, bestKm) = ((x, y), km);
            }
        return best;
    }

    // ---------- Defences, for the estimates ----------

    /// <summary>The owner's anti-air sites and ships, with missiles, crews and out of refit, that could fire for a site.</summary>
    List<Unit> SiteDefenders(Site s) => s.Owner.Afloat.Where(u => u.RoundsOf(WeaponClass.AntiAir) > 0 && u.Crew != Crew.None && !u.InRefit
        && (u.Item.IsSamSite || u.Item.IsSurface) && Theatre.IsSea(u.Zone)).ToList();

    /// <summary>Whether a defender's anti-air missiles reach a path: from where an attacker comes, to where it fires or what
    /// it fires at.</summary>
    static bool Covers(Unit d, double ax, double ay, double bx, double by) =>
        KmToPath(d.X, d.Y, ax, ay, bx, by) <= d.Item.RangeOf(WeaponClass.AntiAir);

    /// <summary>A site's defenders whose missiles reach the way in from a point: those a raid from there passes. A force on
    /// Cover between the site and the enemy is passed on the way in.</summary>
    List<Unit> DefendersOnPath(Site s, double fromX, double fromY) =>
        SiteDefenders(s).Where(d => Covers(d, fromX, fromY, s.X, s.Y)).ToList();

    // ---------- Air strikes ----------

    /// <summary>Sends aircraft to strike a site, one flight from each base, aimed at the site.</summary>
    void LaunchSiteStrike(Side side, Site s, List<Unit> planes)
    {
        int before = Flights.Count;
        Launch(side, Mission.Strike, Theatre.AreaAt(s.X, s.Y), planes);
        foreach (var f in Flights.Skip(before)) (f.SiteId, f.AimX, f.AimY) = (s.Id, s.X, s.Y);
    }

    /// <summary>Whether an aircraft is armed for a strike: it has its anti-ship rounds, or carries none, so its land load
    /// is its only strike load. A strike spends them all.</summary>
    static bool Armed(Unit u) => u.RoundsOf(WeaponClass.AntiShip) > 0 || u.Item.LoadOf(WeaponClass.AntiShip) == 0;

    // ---------- Raids by ships ----------

    /// <summary>
    /// The human orders ships to raid an enemy site: they sail to a point at sea within the shortest range among them. The
    /// game fires on the site once they are there. Only ships and submarines whose weapons can hit the site go, and only
    /// when the human's rung opens it. New orders for a ship end its raid. Returns why not, or null.
    /// </summary>
    public string RaidSite(List<Unit> units, int siteId)
    {
        var s = SiteById(siteId);
        if (s == null) return "No such site.";
        if (s.Owner == Human) return "That is your own site.";
        if (Phase != Phase.War) return "Raids are only for war.";
        if (!MayAttackSite(Human, s)) return $"Climb to rung {s.Rung} first.";
        var able = units.Where(u => Groupable(u) && Human.Units.Contains(u) && !u.Sunk && CanHit(u.Item, s) && LandRounds(u, s) > 0).ToList();
        if (able.Count == 0) return "None of these can hit it.";
        var point = LaunchPoint(s, able.Min(u => SiteLoad(u.Item, s).RangeKm), Human);
        if (point is not (double x, double y)) return "No point at sea within range.";
        foreach (var u in able)
            if (Station(u, Theatre.AreaAt(x, y), x, y) == null) raidOrders[u] = (s, x, y);
        return null;
    }

    /// <summary>The site a ship of the human's is ordered to raid, or null.</summary>
    public Site RaidOf(Unit u) => raidOrders.TryGetValue(u, out var r) ? r.site : null;

    /// <summary>The computer's raid ships that reached their site in this step of a time jump.</summary>
    readonly List<Unit> raidersInReach = new();

    /// <summary>The sites the computer's aircraft are raiding in the tactical view, each to a war minute. The game flies the
    /// computer's aircraft there, and its air staff strikes only these sites, so every strike on a site follows a raid
    /// that could be warned.</summary>
    readonly Dictionary<Site, int> liveAirRaids = new();

    /// <summary>The enemy's sites that a side run by the computer is raiding by air now in the tactical view.</summary>
    public IEnumerable<Site> SitesUnderAirRaid(Side side) =>
        Phase == Phase.War ? liveAirRaids.Where(r => r.Value >= WarMinute && MayAttackSite(side, r.Key)).Select(r => r.Key).ToList() : new List<Site>();

    /// <summary>In a watched campaign, the defender's own commander of raids: the war minute of its next, its boldness, and
    /// its dice, so the attacker's draws are not shifted.</summary>
    int watchedRaidFrom = -1;
    double watchedBoldness;
    Random watchedDice;

    void DrawWatchedAdmiral()
    {
        watchedDice = new Random(unchecked(Seed * 40692 ^ 0x2c9d7));
        watchedBoldness = watchedDice.NextDouble();
    }

    /// <summary>
    /// Each step of war: the human's raid orders end once the ship has other orders or the site is destroyed. In a time
    /// jump, the computer's raid ships in reach of an open site are kept in raidersInReach, and the jump stops as a
    /// contact, so the game fights the raid. The human's ships in reach stop the jump too: see JumpStop.InReach. The rules
    /// fire on no site.
    /// </summary>
    void RaidsStep()
    {
        if (jumping)
        {
            var busy = new HashSet<Unit>(fights.SelectMany(e => e.Units));
            foreach (var o in Operations.Where(o => o.Kind == OperationKind.SiteRaid && o.Sailed && o.Turned < 0))
                foreach (var u in o.Ships.Where(u => !u.Sunk && !busy.Contains(u) && InReach(u, o.Site)))
                    if (MayAttackSite(Computer, o.Site) && !o.Site.Destroyed) raidersInReach.Add(u);
        }
        foreach (var (u, (site, x, y)) in raidOrders.ToList())
            // The human gave the ship other orders, or the site is gone.
            if (u.Sunk || !Same(u.GoX, x) || !Same(u.GoY, y) || site.Destroyed) raidOrders.Remove(u);
    }

    // ---------- The computer's raids ----------

    /// <summary>Whether an aircraft is kept at home for a raid on a site that is due to set out now. Until then it flies
    /// other missions; when the raid sets out, ready aircraft take the place of any still away.</summary>
    bool KeptForRaid(Unit u) => Operations.Any(o => o.Kind == OperationKind.SiteRaid && !o.Sailed && o.Planes.Contains(u) && o.Sails <= WarMinute);

    /// <summary>The share of a raid's aircraft the computer expects to get through to a site, from a point: past the
    /// human's fighters, as AirSurvival counts them, and past the anti-air missiles of the defenders on the way in. Its
    /// staff misjudge that cover: the aircraft they expect the defenders to shoot down are multiplied by seen, their error.
    /// An estimate for choosing a target; it resolves nothing.</summary>
    double RaidGetsThrough(Site s, int planes, double fromX, double fromY, double seen = 1)
    {
        if (planes <= 0) return 1;
        double fighters = AirSurvival(planes, Enemy(s.Owner), s.Owner, Theatre.AreaAt(s.X, s.Y), Seen(Enemy(s.Owner), Theatre.AreaAt(s.X, s.Y)));
        double kills = DefendersOnPath(s, fromX, fromY).Sum(d =>
            Math.Min(d.RoundsOf(WeaponClass.AntiAir), (d.Item.LoadOf(WeaponClass.AntiAir) >= Tuning.LargeMagazine ? Tuning.SamChannelsLarge : Tuning.SamChannelsSmall)
                                                       * Tuning.SamsPerAircraft) * Tuning.SamKillAircraftChance * d.Readiness) * seen;
        return fighters * Math.Exp(-kills / Math.Max(1, planes * fighters));
    }

    /// <summary>The error of the computer's staff in judging a site's cover, drawn once for each raid it plans: a
    /// log-normal factor with the spread of Tuning.NeighbourIntelError, the same error it plans the war with. It uses
    /// its admiral's dice, so the campaign's other draws are not shifted.</summary>
    double RaidCoverError(Random dice)
    {
        double u1 = 1 - dice.NextDouble(), u2 = dice.NextDouble();
        return Math.Exp(Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2) * Tuning.NeighbourIntelError);
    }

    /// <summary>
    /// Each step of war or ceasefire: every hour of war the computer runs its raids on sites and may plan a new one; raid
    /// ships in reach are noted; warnings arrive and close. A ceasefire calls off every raid.
    /// </summary>
    void SiteStep()
    {
        raidersInReach.Clear();
        if (Phase == Phase.War)
        {
            if (siteRaidCeasefires != Ceasefires)
            {
                siteRaidCeasefires = Ceasefires;
                siteRaidFrom = watchedRaidFrom = -1;
            }
            if (WarMinute % 60 == 0)
            {
                SiteRaidOrders(Computer);
                if (Spectate) SiteRaidOrders(Human);
            }
            RaidsStep();
        }
        else if (Phase == Phase.Ceasefire)
        {
            liveAirRaids.Clear();
            foreach (var o in Operations.Where(o => o.Kind == OperationKind.SiteRaid).ToList())
            {
                o.Why ??= "ceasefire";
                Operations.Remove(o);
                PastOperations.Add(o);
            }
        }
        WarningsStep();
    }

    /// <summary>
    /// Every hour of war, the raids on its enemy's sites of a side the computer runs: the human's opponent, and in a
    /// watched campaign the defender too, on the same terms as a computer defender:
    /// <list type="bullet">
    /// <item>Each raid waits at home until it sets out. Its aircraft then fly at the site, with escorts if there are
    /// fighters to spare, and its ships sail to their launch point. The game fires. In the tactical view the game flies the
    /// computer's aircraft, so a raid setting out then sends only its ships.</item>
    /// <item>The ships turn for home as other raids do: at a loss of strength, fuel or weapons, a while after reaching their
    /// point, after Tuning.OperationHours, or once the site is destroyed or no longer open.</item>
    /// <item>With no raid on a site planned or out, once the gap its boldness sets has passed, it plans one against the
    /// enemy's open site most worth it that it has aircraft or ships to hit and reach: its value left, times the share of
    /// a raid's aircraft it expects to get past the site's defences, with its staff's error (RaidGetsThrough). Ships go from those free in port,
    /// as for other raids, and missile boats from wherever they are. Only an attacker sends ships: the computer defender
    /// keeps its ships for its own waters.</item>
    /// </list>
    /// </summary>
    void SiteRaidOrders(Side computer)
    {
        bool watched = computer != Computer;
        if (staffDice == null) DrawAdmiral();
        if (watched && watchedDice == null) DrawWatchedAdmiral();
        foreach (var o in Operations.Where(o => o.Kind == OperationKind.SiteRaid && o.By == computer).ToList()) RunSiteRaid(o);

        double gap = 60 * Between(Tuning.SiteRaidGapHours.most, Tuning.SiteRaidGapHours.least, watched ? watchedBoldness : Boldness);
        ref int next = ref siteRaidFrom;
        if (watched) next = ref watchedRaidFrom;
        if (next < 0) next = WarMinute + (int)(gap / 2);
        if (WarMinute < next || Operations.Any(o => o.Kind == OperationKind.SiteRaid && o.By == computer)) return;
        var (hx, hy) = Theatre.Middle(HomePort(computer));
        // Its staff judge the sites' cover with an error drawn for this plan, so a site whose cover moved in late can catch
        // a raid that expected it to be bare.
        double seen = RaidCoverError(watched ? watchedDice : staffDice);
        var targets = SitesOf(Enemy(computer)).Where(s => MayAttackSite(computer, s) && s.Health >= Tuning.SiteRaidLeastHealth)
            .OrderByDescending(s => s.Value * s.Health * RaidGetsThrough(s, Tuning.SiteRaidPlanes, hx, hy, seen)).ThenBy(s => s.Id).ToList();
        if (targets.Count == 0) return;

        var fleet = computer == Neighbour ? Neighbour.Afloat.Where(u => u.Item.IsSurface && !u.Item.IsLanding && u.ArrivesDay <= Today).ToList() : new List<Unit>();
        double spare = 0;
        var free = computer == Neighbour ? RaidPool(fleet, out spare) : new List<Unit>();
        // Missile boats may go from wherever they are, as long as they are not fighting: raids on sites are their work.
        if (computer == Neighbour)
        {
            var busy = new HashSet<Unit>(fights.SelectMany(e => e.Units));
            free.AddRange(fleet.Where(u => !free.Contains(u) && jobs.GetValueOrDefault(u, JobOf(u)) == FleetJob.Boats && CanSail(u) && Fit(u)
                                           && !InOperation(u) && !busy.Contains(u) && !(Rough && u.Item.Kind == "boat")
                                           && FuelShare(u) is not < 0.5 && WeaponsLeft(u) >= Tuning.ReturnAbove)
                .OrderBy(u => u.Id));
        }
        // Aircraft already named for a raid stay free until it musters, but are not named twice.
        var named = new HashSet<Unit>(Operations.Where(o => o.Kind == OperationKind.SiteRaid && !o.Sailed).SelectMany(o => o.Planes));
        var ready = Ready(computer).Where(u => u.Flight == null && Striker(u) && Armed(u) && !named.Contains(u)).ToList();
        foreach (var s in targets)
        {
            var planes = ready.Where(u => CanHit(u.Item, s) && CanReach(computer, u, s)).OrderBy(u => u.Id).Take(Tuning.SiteRaidPlanes).ToList();
            var able = free.Where(u => CanHit(u.Item, s) && LandRounds(u, s) > 0).ToList();
            (double x, double y)? point = able.Count == 0 ? null : LaunchPoint(s, able.Min(u => SiteLoad(u.Item, s).RangeKm), computer);
            var ships = new List<Unit>();
            if (point is (double px, double py) && Reachable(Theatre.AreaAt(px, py)))
            {
                double room = spare;
                ships = Take(able.Where(u => HasFuelFor(u, Theatre.AreaAt(px, py))), ConceptOf(computer).RaidShips, ref room);
                // A raid by sea needs two ships at least, as other raids do.
                if (ships.Count < 2) ships.Clear();
            }
            if (planes.Count == 0 && ships.Count == 0) continue;
            PlanSiteRaid(computer, s, ships, planes, point);
            next = WarMinute + (int)gap;
            return;
        }
    }

    void PlanSiteRaid(Side by, Site s, List<Unit> ships, List<Unit> planes, (double x, double y)? point)
    {
        var o = new Operation
        {
            Kind = OperationKind.SiteRaid, By = by, Site = s, Ships = ships, Planes = planes, Began = WarMinute,
            Sails = WarMinute + Tuning.SiteRaidPrepareHours * 60, Target = Theatre.AreaAt(s.X, s.Y),
        };
        if (ships.Count > 0 && point is (double x, double y))
        {
            (o.LaunchX, o.LaunchY) = (x, y);
            o.Target = Theatre.AreaAt(x, y);
        }
        Operations.Add(o);
        foreach (var u in ships)
        {
            LeaveGroup(u);
            Send(u, HomePort(by));
            sortie.Remove(u);
        }
        DrawWarnings(o, o.Sails + (int)(60 * SiteRaidHours(o)));
    }

    /// <summary>The hours a raid should take from setting out to reaching its site: its aircraft's flight, or its ships'
    /// passage by sea, whichever is quicker.</summary>
    double SiteRaidHours(Operation o)
    {
        double hours = double.MaxValue;
        if (o.Planes.Count > 0)
        {
            var (bx, by) = Theatre.Middle(HomePort(o.By));
            double knots = o.Planes.Min(u => u.Item.CruiseKnots > 0 ? u.Item.CruiseKnots : Tuning.TypicalTransitKnots);
            hours = KmTo(bx, by, o.Site) / (knots * Tuning.KmPerNauticalMile);
        }
        if (o.Ships.Count > 0 && !double.IsNaN(o.LaunchX))
        {
            var (hx, hy) = Theatre.Middle(HomePort(o.By));
            double km = Theatre.Nav()?.KmBySea(o.LaunchX, o.LaunchY, hx, hy) ?? Math.Sqrt(Math.Pow(o.LaunchX - hx, 2) + Math.Pow(o.LaunchY - hy, 2));
            hours = Math.Min(hours, km / (o.Ships.Min(OwnKnots) * Tuning.KmPerNauticalMile));
        }
        return hours == double.MaxValue || double.IsInfinity(hours) ? 0 : hours;
    }

    /// <summary>One hour of a raid on a site: it waits, sets out, runs, turns for home or ends.</summary>
    void RunSiteRaid(Operation o)
    {
        var computer = o.By;
        int home = HomePort(computer);
        o.Ships.RemoveAll(u => u.Retired);
        o.Planes.RemoveAll(u => u.Sunk || u.Retired);
        var left = o.Ships.Where(u => !u.Sunk).ToList();
        if (!o.Sailed)
        {
            if (WarMinute < o.Sails)
            {
                foreach (var u in left.Where(CanSail)) Send(u, home);
                return;
            }
            o.Sailed = true;
            // The aircraft named for it go if they are back and ready; others that can hit the site take the place of any
            // still out on other missions.
            bool CanGo(Unit u) => u.Flight == null && u.ReadyMinute <= AirMinute && u.AvailableToday && u.Crew != Crew.None
                                && Armed(u) && CanHit(u.Item, o.Site) && CanReach(computer, u, o.Site);
            var planes = o.Planes.Where(CanGo).ToList();
            if (planes.Count < o.Planes.Count)
            {
                var others = new HashSet<Unit>(Operations.Where(x => x != o && x.Kind == OperationKind.SiteRaid).SelectMany(x => x.Planes));
                planes.AddRange(Ready(computer).Where(u => Striker(u) && CanGo(u) && !planes.Contains(u) && !others.Contains(u))
                    .OrderBy(u => u.Id).Take(o.Planes.Count - planes.Count));
                o.Planes = planes.ToList();
            }
            if (planes.Count > 0 && MayAttackSite(computer, o.Site) && !o.Site.Destroyed && InTactical && !jumping)
                liveAirRaids[o.Site] = WarMinute + Tuning.SiteRaidLiveHours * 60;
            else if (planes.Count > 0 && MayAttackSite(computer, o.Site) && !o.Site.Destroyed)
            {
                var escorts = EscortFighters(computer);
                var package = planes.Concat(Ready(computer).Where(u => escorts.Contains(u) && u.Flight == null && u.ReadyMinute <= AirMinute
                                                                         && CanReach(computer, u, o.Site))).ToList();
                LaunchSiteStrike(computer, o.Site, package);
            }
        }
        bool airborne = o.Planes.Any(u => u.Flight != null);
        if (left.Count == 0 && !airborne || left.Count > 0 && o.Turned >= 0 && left.All(u => u.Zone == home) && !airborne)
        {
            Operations.Remove(o);
            PastOperations.Add(o);
            return;
        }
        if (left.Count == 0) return;
        if (o.Turned < 0 && SiteRaidTurns(o, left) is string why) (o.Turned, o.Why) = (WarMinute, why);
        foreach (var u in left.Where(CanSail))
        {
            if (o.Turned >= 0 || !Fit(u)) Send(u, home);
            else
            {
                u.Destination = u.Station = o.Target;
                (u.GoX, u.GoY) = (o.LaunchX, o.LaunchY);
            }
        }
        FormUp(computer, left.Where(CanSail), "Raid");
        foreach (var u in left.Where(u => !CanSail(u))) LeaveGroup(u);
    }

    /// <summary>Why a raid on a site turns for home now, or null.</summary>
    string SiteRaidTurns(Operation o, List<Unit> left)
    {
        if (o.Site.Destroyed || !MayAttackSite(o.By, o.Site)) return "done";
        double full = o.Ships.Sum(u => u.HitPoints);
        if (left.Sum(u => u.HitPoints - u.Damage) < Tuning.RaidBreakOff * full) return "strength";
        if (left.Any(u => u.Refuelling)) return "fuel";
        if (left.Average(MainWeaponsLeft) < Tuning.RaidWeapons) return "weapons";
        if (o.Reached < 0 && left.Any(u => InReach(u, o.Site))) o.Reached = WarMinute;
        if (o.Reached >= 0 && WarMinute - o.Reached >= Tuning.RaidStayHours * 60) return "time";
        return WarMinute - o.Sails >= Tuning.OperationHours * 60 ? "late" : null;
    }
}
