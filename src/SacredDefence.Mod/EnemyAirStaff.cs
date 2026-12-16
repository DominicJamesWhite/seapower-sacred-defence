using System;
using System.Collections.Generic;
using System.Linq;
using SeaPower;

namespace SacredDefence.Mod;

/// <summary>
/// The computer's air staff in the tactical view: the enemy's, and in a watched campaign the defender's too (see
/// Spectator), on the same terms. The game's flight deck AI still flies its fighters, radar aircraft and
/// helicopters. Every ten game minutes of war, this plans what that AI does poorly:
/// <list type="bullet">
/// <item>Strikes: on the most valuable group of ships or sites the computer tracks, in the numbers its defences call for
/// (Campaign.StrikeSize), flown from as many bases and carriers as that needs. Until enough aircraft are ready it strikes
/// lesser targets. The game's own strikes come from one base, at the first target it finds. A ship and a site are weighed
/// alike, by what a typical strike would destroy of each: see Campaign.StrikeWorth. The human's national sites count only
/// under a raid the rules have set out.</item>
/// <item>Searches: patrol aircraft go to the areas the campaign's rules search, each to a different one. The game's own
/// patrols stay near their base.</item>
/// </list>
/// </summary>
static class EnemyAirStaff
{
    /// <summary>The game's own reach of an air strike and the circle its targets are in, in nautical miles.</summary>
    const double StrikeNm = 300, TargetNm = 10;
    /// <summary>The furthest a base joins a strike from, in nautical miles from the base nearest the target, where the game
    /// has the whole strike form up. A modelling choice.</summary>
    const double AssembleNm = 150;
    const double UnitsPerNm = 27.559496;
    /// <summary>The most aircraft the game sends on one strike, and the most strikes sent together at one group of targets.
    /// The first is the game's own (AssigningAircraft); the second is a modelling choice: about the 100 aircraft of a Soviet
    /// strike on a carrier group.</summary>
    const int GameMost = 36, MostWaves = 3;
    /// <summary>Game seconds before a base sends another strike: the game's own wait.</summary>
    const double StrikeWait = 2400;
    /// <summary>Game seconds the game's own strikes are held off. Longer than the ten minutes between plans, and short enough
    /// that they come back if this fails.</summary>
    const double HoldOff = 900;
    /// <summary>Game seconds an area counts as searched, and the most searches at once. Modelling choices.</summary>
    const double SearchWait = 3 * 3600;
    const int MaxSearches = 3;
    /// <summary>Laps of its box a search flies, and half the box's side in km, as AirJump has for a patrol.</summary>
    const int Laps = 8;
    const double BoxKm = 15;
    /// <summary>The worth of an airfield that is not a campaign unit, such as a friendly foreign base, in $ million. A
    /// modelling choice: about that of a frigate. The campaign's own air bases are worth their price.</summary>
    const double AirfieldWorth = 100;

    /// <summary>Clearance beyond a missile's minimum launch range (when above 5 nm), so a strike launching and assembling
    /// near its base starts outside minimum range.</summary>
    const double MinRangeMarginNm = 5;
    /// <summary>The loadouts the game strikes with, in its own names. Whether a loadout flies as a missile or bomb strike,
    /// what targets it can hit, and its minimum launch range come from its actual weapons.</summary>
    static readonly string[] StrikeLoadouts =
    {
        "AntiShip", "AntiShipHeavy", "AntiShipLongRange", "AntiShipPrecision",
        "LandAttack", "StrikePrecision", "Attack", "AttackLongRange", "GuidedStrike",
        "Strike", "StrikeHeavy", "StrikeLongRange",
    };
    static readonly string[] SeadLoadouts = { "SEADLongRange", "SEADAdvanced", "SEAD" };
    const double SeadRadiusNm = 35;

    /// <summary>Cached attack properties of an ammunition file, read from its INI as the game reads it.</summary>
    readonly struct AmmoSpec
    {
        public readonly bool IsBomb, IsMissile, CannotAttackShip, CannotAttackLand, LandInstallation, LandMobile, ShoreOnly, IsEoVisual;
        public readonly double MinRangeNm;
        public AmmoSpec(bool isBomb, bool isMissile, bool cannotAttackShip, bool cannotAttackLand,
            bool landInstallation, bool landMobile, bool shoreOnly, bool isEoVisual, double minRangeNm)
        {
            IsBomb = isBomb; IsMissile = isMissile; CannotAttackShip = cannotAttackShip; CannotAttackLand = cannotAttackLand;
            LandInstallation = landInstallation; LandMobile = landMobile; ShoreOnly = shoreOnly; IsEoVisual = isEoVisual; MinRangeNm = minRangeNm;
        }
        public bool CanHit(ObjectBase target) => target switch
        {
            Vessel => !CannotAttackShip,
            LandUnit land => !CannotAttackLand && (IsBomb || (IsMissile && (!ShoreOnly || land.isNearShore) && (land._isMobile ? LandMobile : LandInstallation))),
            _ => false,
        };
        public bool CanHitLand(bool mobile = false, bool nearShore = true) =>
            !CannotAttackLand && (IsBomb || (IsMissile && (!ShoreOnly || nearShore) && (mobile ? LandMobile : LandInstallation)));
    }

    /// <summary>Cold War platforms with dedicated all-weather radar-bombing or night/all-weather attack suites (1960–1985).</summary>
    static bool AllWeatherAirframe(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return false;
        string s = fileName.ToLowerInvariant();
        return s.Contains("a-6") || s.Contains("a-7") || s.Contains("s-3") || s.Contains("f-111") || s.Contains("su-24")
            || s.Contains("tornado") || s.Contains("buccaneer") || s.Contains("tu-16") || s.Contains("tu-22")
            || s.Contains("tu-95") || s.Contains("b-52") || s.Contains("p-3") || s.Contains("il-38") || s.Contains("f-18");
    }

    static readonly Dictionary<string, AmmoSpec> ammoSpecs = new Dictionary<string, AmmoSpec>(StringComparer.OrdinalIgnoreCase);

    /// <summary>When each base may send its next strike, in game seconds.</summary>
    static readonly Dictionary<ObjectBase, double> nextStrike = new Dictionary<ObjectBase, double>();
    static readonly Dictionary<ObjectBase, double> nextCommerceStrike = new Dictionary<ObjectBase, double>();
    /// <summary>When each side last sent a search to each area, in game seconds.</summary>
    static readonly Dictionary<(Side side, int area), double> searched = new Dictionary<(Side, int), double>();

    internal static void Drop()
    {
        nextStrike.Clear();
        nextCommerceStrike.Clear();
        searched.Clear();
    }

    /// <summary>Across a time jump: shifts base strike cooldowns and area-searched timers backward by jumpedSeconds
    /// instead of wiping them, pruning expired entries.</summary>
    internal static void Advance(double jumpedSeconds)
    {
        double now = GameTime.missionElapsedTime;
        foreach (var kv in nextStrike.ToList())
        {
            double shifted = kv.Value - jumpedSeconds;
            if (kv.Key == null || kv.Key.IsDestroyed || shifted <= now) nextStrike.Remove(kv.Key);
            else nextStrike[kv.Key] = shifted;
        }
        foreach (var kv in nextCommerceStrike.ToList())
        {
            double shifted = kv.Value - jumpedSeconds;
            if (kv.Key == null || kv.Key.IsDestroyed || shifted <= now) nextCommerceStrike.Remove(kv.Key);
            else nextCommerceStrike[kv.Key] = shifted;
        }
        foreach (var kv in searched.ToList())
        {
            double shifted = kv.Value - jumpedSeconds;
            if (now - shifted >= SearchWait) searched.Remove(kv.Key);
            else searched[kv.Key] = shifted;
        }
    }

    /// <summary>Plans strikes and searches. Runs after each ten-minute step of war.</summary>
    internal static void Step(Campaign c, BattlePlan plan)
    {
        Step(c, plan, c.Computer, Globals._enemyTaskforce);
        if (Spectator.Flying) Step(c, plan, c.Human, Globals._playerTaskforce);
    }

    static void Step(Campaign c, BattlePlan plan, Side own, Taskforce side)
    {
        if (side == null) return;
        string whose = own == c.Computer ? "enemy" : "defender";
        var bases = Singleton<ObjectsManager>.Instance._listOfAllUnits.Where(o => o != null && !o.IsDestroyed && o._taskforce == side
            && o._ai != null && o._geoPosition != null && Formations.AirBase(o) && !o._obp._flightDeck._aiDisabled && !o._obp._flightDeck.Inoperable.Value).ToList();
        try { Strike(c, own, side, bases); }
        catch (Exception e) { Entry.Log.LogWarning($"The {whose}'s air strikes: {e}"); }
        try { Search(c, plan, own, side, bases); }
        catch (Exception e) { Entry.Log.LogWarning($"The {whose}'s air searches: {e}"); }
        try { HeloControl.Step(c, plan, own, side); }
        catch (Exception e) { Entry.Log.LogWarning($"The {whose}'s shipboard helicopters: {e}"); }
    }

    static double Nm(ObjectBase a, GeoPosition b) => a._geoPosition.GetDistance(b) / UnitsPerNm;

    // ---------- Strikes ----------

    /// <summary>Sends one strike at the best target that can be reached. The bases not in it are free for the next plan.</summary>
    static void Strike(Campaign c, Side own, Taskforce side, List<ObjectBase> bases)
    {
        double now = GameTime.missionElapsedTime;
        foreach (var b in bases) b._ai._airstrikeAllowedTime = now + HoldOff;
        var ready = bases.Where(b => nextStrike.GetValueOrDefault(b, 0) <= now).ToList();
        if (ready.Count == 0) return;

        // The scene's number for the other side: 1 for the human's, 2 for the computer's.
        var foe = own == c.Computer ? c.Human : c.Computer;
        int foeNumber = foe == c.Human ? 1 : 2;
        var units = foe.Units.ToDictionary(u => u.Id);
        var ids = BattleWatcher.LiveUnits().Where(u => u.side == foeNumber && units.ContainsKey(u.id)).GroupBy(u => u.unit).ToDictionary(g => g.Key, g => g.First().id);
        var worth = ids.ToDictionary(i => i.Key, i => c.StrikeWorth(units[i.Value]));
        // The other side's national sites under a raid the rules have set out, worth what a strike would destroy of them.
        // Only those, so that every strike on a site follows a raid the human could be warned of.
        var raided = new HashSet<Site>(c.SitesUnderAirRaid(own));
        foreach (var (unit, site) in NationalSites.OpenTo(c, own))
            if (raided.Contains(site)) worth[unit] = c.StrikeWorth(site);
        double Worth(ObjectBase o) => worth.TryGetValue(o, out double w) ? w : o.HasRole(ObjectBaseParameters.UnitRoles.Airfield) ? AirfieldWorth : 0;

        // What the side knows: where it last had each, not where each really is.
        var known = side.PlottingTable.LocalVehicles.ToList().Where(v => v.Key != null && !v.Key.IsDestroyed && v.Value != null
                && v.Key.isUnit() && !v.Key.IsAirUnit && !v.Key.isSubmerged() && v.Value.IsClassified && !v.Value.IsDormant.Value && v.Value.PositionEstimate.HasValue
                && side.RelationshipTo(v.Key._taskforce) == RelationsState.Hostile)
            .Select(v => (target: v.Key, at: v.Value.PositionEstimate.Value.Item1, worth: Worth(v.Key))).ToList();
        // At rung 0 a side may not start a fight in the other's waters, as in a time jump.
        bool Open(GeoPosition at) { var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude); return c.MayAttackAt(own, x, y); }
        var targets = known.Where(k => k.worth > 0 && !side._taskforceAirstrikeTargets.Contains(k.target) && Open(k.at)).Select(k =>
        {
            var near = known.Where(o => o.target == k.target || o.at.GetDistance(k.at) <= TargetNm * UnitsPerNm).ToList();
            return (k.target, k.at, near.Count, worth: near.Sum(o => o.worth), near: near.Select(o => o.target).ToList());
        }).OrderByDescending(t => t.worth).ThenByDescending(t => Worth(t.target)).ToList();

        foreach (var t in targets)
        {
            var reach = ready.Where(b => Nm(b, t.at) <= StrikeNm).OrderBy(b => Nm(b, t.at)).ToList();
            if (reach.Count == 0) continue;
            bool poorLight = c.IsDarkOrPoorVis;
            bool highValue = t.near.Any(o => ids.TryGetValue(o, out int id) && units.TryGetValue(id, out var u) && (u.Item.IsCarrier || u.Item.IsLanding));
            var (loadout, missile, requireMinRange, visualOnly) = Loadout(reach, t.target, t.at, preferAllWeather: poorLight);
            if (loadout == null) continue;
            // In darkness or poor visibility, daylight/visual-only strikes hold unless urgency is high or an HVU is exposed.
            if (poorLight && visualOnly && c.SideUrgency(own) < 0.7 && !highValue) continue;

            // The nearest bases, until they have enough aircraft between them for what is known of the target's defences. A
            // target that is no unit of the campaign's, such as a national site, takes two for each, and two more.
            var (tx, ty) = c.Theatre.KmOf(t.at._latitude, t.at._longitude);
            var (least, wanted) = c.StrikeSize(own, tx, ty, t.near.Where(ids.ContainsKey).Select(o => ids[o]).ToList());
            if (wanted == 0) wanted = 2 * t.Count + 2;
            int have = 0;
            var from = new List<ObjectBase>();
            var vehicles = new HashSet<string>();
            foreach (var b in reach)
            {
                double dist = from.Count > 0 ? Nm(from[0], t.at) : Nm(b, t.at);
                var avail = Available(b, loadout, missile, t.target, dist, requireMinRange, requireAllWeather: poorLight && !visualOnly).ToList();
                int n = avail.Sum(v => v.Item2);
                if (n == 0 || from.Count > 0 && Nm(b, from[0]._geoPosition) > AssembleNm) continue;
                from.Add(b);
                foreach (var v in avail) vehicles.Add(v.Item1._fileName);
                have += n;
                if (have >= wanted) break;
            }
            // Too few are ready: they wait for more, and a lesser target may do meanwhile.
            if (have < least) continue;
            int send = Math.Min(wanted, have);
            // The game counts its own aircraft for each target (AssigningAircraft), and adds the number given.
            int counted = missile
                ? t.near.Sum(o => o is Vessel v ? (v.VP._displacement > 4000f ? 2 : 1)
                    : o is LandUnit lu ? 1 + (lu.LandUnitParams._targetPoints.Count > 2 ? 1 : 0) + (lu.LandUnitParams._targetPoints.Count > 4 ? 1 : 0) + (lu.LandUnitParams._targetPoints.Count > 6 ? 1 : 0) : 0)
                : AirStrike.DistributeBomberTargets(t.near).bombersTotal;
            for (int wave = 0; wave < MostWaves && send > 0; wave++, send -= GameMost)
            {
                var strike = new AirStrike
                {
                    _type = missile ? AirStrike.Type.Missile : AirStrike.Type.Bomb,
                    _participatingAirBases = from,
                    _airstrikeRadius = (float)(TargetNm * UnitsPerNm),
                    _targetGeoPos = t.at,
                    _allowPartial = true,
                    _allowLarge = true,
                    _additionalAttackAircraft = Math.Min(GameMost, send) - counted,
                };
                strike._initialTargets.Add(t.target);
                strike._forceloadouts.Add(loadout);
                foreach (var v in vehicles) strike._forceVehicles.Add(v);
                side._airStrikes.Add(strike);
                strike.init();
            }
            double wait = poorLight && visualOnly ? StrikeWait * 2 : StrikeWait;
            foreach (var b in from) nextStrike[b] = now + wait;
            // Opportunistic EW jamming & co-timed SEAD support when target is SAM-defended (never delays the main strike).
            var ewPool = reach.Where(b => Nm(b, from[0]._geoPosition) <= AssembleNm).ToList();
            bool samDefended = t.near.Any(o => ids.TryGetValue(o, out int id) && units.TryGetValue(id, out var u) && (u.Item.LoadOf(WeaponClass.AntiAir) > 0 || u.Item.IsSamSite))
                || t.target is LandUnit;
            if (samDefended)
            {
                LaunchEwSupport(own, side, ewPool, t.target, t.at);
                LaunchSeadSupport(c, own, side, ewPool, t.at);
            }
            Entry.Log.LogInfo($"The {(own == c.Computer ? "enemy" : "defender")}'s air staff: {(missile ? "missile" : "bomb")} strike on {t.target.getUIDAndName()} and {t.Count - 1} near it, worth {t.worth:0}, {Math.Min(wanted, have)} of {wanted} aircraft wanted, with {loadout} from {from.Count} of {bases.Count} bases.");
            return;
        }
        // Standalone SEAD rollback (Rung 1+) against known emitting shore SAM/radar sites when no main strike launched.
        TryStandaloneSead(c, own, side, ready, now);
        // Opportunistic light commerce strikes (2–4 aircraft with bombs/cheap weapons, separate cooldown) on hostile trade.
        TryCommerceStrike(c, own, side, bases, ids, now);
    }

    /// <summary>Opportunistic light tactical air strike against classified hostile merchant vessels (under Blockade or
    /// Exclusion Zone). Strictly capped to 2–4 aircraft with bomb/cheap loadouts and a separate cooldown so commerce
    /// strikes never waste heavy bombers/ASMs or starve fleet strikes.</summary>
    static void TryCommerceStrike(Campaign c, Side own, Taskforce side, List<ObjectBase> bases, Dictionary<ObjectBase, int> militaryIds, double now)
    {
        if (c.ClosureBy(own) == Closure.None) return;
        var merchReady = bases.Where(b => nextCommerceStrike.GetValueOrDefault(b, 0) <= now).ToList();
        if (merchReady.Count == 0) return;
        var merchants = side.PlottingTable.LocalVehicles.ToList()
            .Where(v => v.Key is Vessel && !v.Key.IsDestroyed && !militaryIds.ContainsKey(v.Key) && v.Value != null
                && v.Value.IsClassified && !v.Value.IsDormant.Value && v.Value.PositionEstimate.HasValue
                && side.RelationshipTo(v.Key._taskforce) == RelationsState.Hostile
                && !side._taskforceAirstrikeTargets.Contains(v.Key))
            .Select(v => (target: v.Key, at: v.Value.PositionEstimate.Value.Item1))
            .Where(m => { var (x, y) = c.Theatre.KmOf(m.at._latitude, m.at._longitude); return c.MayAttackAt(own, x, y); })
            .ToList();
        if (merchants.Count == 0) return;
        string[] lightLoadouts = { "Strike", "Attack", "StrikePrecision", "GuidedStrike", "AntiShip" };
        foreach (var pick in merchants)
        {
            var reach = merchReady.Where(b => Nm(b, pick.at) <= StrikeNm).OrderBy(b => Nm(b, pick.at)).ToList();
            if (reach.Count == 0) continue;
            foreach (var b in reach)
            {
                foreach (var name in lightLoadouts)
                {
                    bool isMissile = name == "AntiShip";
                    var avail = Available(b, name, isMissile, pick.target, Nm(b, pick.at), requireMinRange: true, requireAllWeather: c.IsDarkOrPoorVis).ToList();
                    int n = avail.Sum(v => v.Item2);
                    if (n < 2) continue;
                    int send = Math.Min(4, n);
                    var strike = new AirStrike
                    {
                        _type = isMissile ? AirStrike.Type.Missile : AirStrike.Type.Bomb,
                        _participatingAirBases = new List<ObjectBase> { b },
                        _airstrikeRadius = (float)(TargetNm * UnitsPerNm),
                        _targetGeoPos = pick.at,
                        _allowPartial = true,
                        _additionalAttackAircraft = send - 2,
                    };
                    strike._initialTargets.Add(pick.target);
                    strike._forceloadouts.Add(name);
                    foreach (var v in avail) strike._forceVehicles.Add(v.Item1._fileName);
                    side._airStrikes.Add(strike);
                    strike.init();
                    nextCommerceStrike[b] = now + StrikeWait * 1.5;
                    Entry.Log.LogInfo($"The {(own == c.Computer ? "enemy" : "defender")}'s air staff: commerce strike ({send} × {name}) on hostile merchant {pick.target.getUIDAndName()}.");
                    return;
                }
            }
        }
    }

    /// <summary>Opportunistically launches 1–2 dedicated EW jamming aircraft to support a strike package (never blocks).</summary>
    static void LaunchEwSupport(Side own, Taskforce side, List<ObjectBase> bases, ObjectBase primary, GeoPosition targetAt)
    {
        var ewBases = new List<ObjectBase>();
        var ewVehicles = new HashSet<string>();
        int avail = 0;
        foreach (var b in bases)
        {
            var list = b.FlightDeckGetUnitAndNumberForLoadout("EW", VehicleTypeOnBoard.PermittedUsage.Airstrike)
                .Where(v => v.Item1._type != VehicleType.Helicopter).ToList();
            int n = list.Sum(v => v.Item2);
            if (n <= 0) continue;
            ewBases.Add(b);
            foreach (var v in list) ewVehicles.Add(v.Item1._fileName);
            avail += n;
            if (avail >= 2) break;
        }
        if (avail == 0) return;
        int send = Math.Min(2, avail);
        var jam = new AirStrike
        {
            _type = AirStrike.Type.Jam,
            _participatingAirBases = ewBases,
            _airstrikeRadius = (float)(TargetNm * UnitsPerNm),
            _targetGeoPos = targetAt,
            _allowPartial = true,
            _additionalAttackAircraft = send - 1,
        };
        jam._initialTargets.Add(primary);
        jam._forceloadouts.Add("EW");
        foreach (var v in ewVehicles) jam._forceVehicles.Add(v);
        side._airStrikes.Add(jam);
        jam.init();
        Entry.Log.LogInfo($"The {(own == null ? "air" : "side")}'s air staff: attached {send} EW jammer(s) to strike near {primary.getUIDAndName()}.");
    }

    /// <summary>Co-timed SEAD support against known emitting SAM sites/ships within SeadRadiusNm of the strike target (FoW-honest).</summary>
    static void LaunchSeadSupport(Campaign c, Side own, Taskforce side, List<ObjectBase> bases, GeoPosition targetAt)
    {
        var emitters = side.PlottingTable.LocalVehicles.ToList()
            .Where(v => v.Key != null && !v.Key.IsDestroyed && v.Value != null
                && v.Key.isUnit() && !v.Key.IsAirUnit && !v.Key.isSubmerged()
                && v.Value.IsClassified && !v.Value.IsDormant.Value && v.Value.PositionEstimate.HasValue
                && side.RelationshipTo(v.Key._taskforce) == RelationsState.Hostile
                && (v.Value.DetectingSensors & SensorSystem.SensorTypeSet.ESM) != 0
                && v.Value.PositionEstimate.Value.Item1.GetDistance(targetAt) <= SeadRadiusNm * UnitsPerNm)
            .Select(v => v.Key).ToList();
        if (emitters.Count == 0) return;
        string bestLoadout = null;
        var seadBases = new List<ObjectBase>();
        var seadVehicles = new HashSet<string>();
        int avail = 0;
        foreach (var name in SeadLoadouts)
        {
            var foundBases = new List<ObjectBase>();
            var foundVehicles = new HashSet<string>();
            int count = 0;
            foreach (var b in bases)
            {
                var list = b.FlightDeckGetUnitAndNumberForLoadout(name, VehicleTypeOnBoard.PermittedUsage.Airstrike)
                    .Where(v => v.Item1._type != VehicleType.Helicopter).ToList();
                int n = list.Sum(v => v.Item2);
                if (n <= 0) continue;
                foundBases.Add(b);
                foreach (var v in list) foundVehicles.Add(v.Item1._fileName);
                count += n;
            }
            if (count > avail) (bestLoadout, seadBases, seadVehicles, avail) = (name, foundBases, foundVehicles, count);
        }
        if (avail < 2 || bestLoadout == null) return;
        int send = Math.Min(4, avail);
        var sead = new AirStrike
        {
            _type = AirStrike.Type.SEAD,
            _participatingAirBases = seadBases,
            _airstrikeRadius = (float)(SeadRadiusNm * UnitsPerNm),
            _targetGeoPos = targetAt,
            _allowPartial = true,
            _additionalAttackAircraft = send - 2,
        };
        foreach (var e in emitters.Take(4)) sead._initialTargets.Add(e);
        sead._forceloadouts.Add(bestLoadout);
        foreach (var v in seadVehicles) sead._forceVehicles.Add(v);
        side._airStrikes.Add(sead);
        sead.init();
        Entry.Log.LogInfo($"The {(own == c.Computer ? "enemy" : "defender")}'s air staff: co-timed {send} SEAD ({bestLoadout}) against {emitters.Count} emitter(s).");
    }

    /// <summary>Standalone SEAD rollback against known emitting hostile shore SAM/radar sites at Rung 1+.</summary>
    static void TryStandaloneSead(Campaign c, Side own, Taskforce side, List<ObjectBase> ready, double now)
    {
        if (c.RungOf(own) < 1) return;
        var shoreEmitters = side.PlottingTable.LocalVehicles.ToList()
            .Where(v => v.Key is LandUnit && !v.Key.IsDestroyed && v.Value != null
                && v.Value.IsClassified && !v.Value.IsDormant.Value && v.Value.PositionEstimate.HasValue
                && side.RelationshipTo(v.Key._taskforce) == RelationsState.Hostile
                && (v.Value.DetectingSensors & SensorSystem.SensorTypeSet.ESM) != 0
                && !side._taskforceAirstrikeTargets.Contains(v.Key))
            .Select(v => (target: v.Key, at: v.Value.PositionEstimate.Value.Item1))
            .Where(e => { var (x, y) = c.Theatre.KmOf(e.at._latitude, e.at._longitude); return c.MayAttackAt(own, x, y); })
            .ToList();
        if (shoreEmitters.Count == 0) return;
        foreach (var pick in shoreEmitters)
        {
            var reach = ready.Where(b => Nm(b, pick.at) <= StrikeNm).OrderBy(b => Nm(b, pick.at)).ToList();
            if (reach.Count == 0) continue;
            string bestLoadout = null;
            var seadBases = new List<ObjectBase>();
            var seadVehicles = new HashSet<string>();
            int avail = 0;
            foreach (var name in SeadLoadouts)
            {
                var fb = new List<ObjectBase>();
                var fv = new HashSet<string>();
                int count = 0;
                foreach (var b in reach)
                {
                    if (fb.Count > 0 && Nm(b, fb[0]._geoPosition) > AssembleNm) continue;
                    var list = b.FlightDeckGetUnitAndNumberForLoadout(name, VehicleTypeOnBoard.PermittedUsage.Airstrike)
                        .Where(v => v.Item1._type != VehicleType.Helicopter).ToList();
                    int n = list.Sum(v => v.Item2);
                    if (n <= 0) continue;
                    fb.Add(b);
                    foreach (var v in list) fv.Add(v.Item1._fileName);
                    count += n;
                }
                if (count > avail) (bestLoadout, seadBases, seadVehicles, avail) = (name, fb, fv, count);
            }
            if (avail < 2 || bestLoadout == null) continue;
            int send = Math.Min(4, avail);
            var sead = new AirStrike
            {
                _type = AirStrike.Type.SEAD,
                _participatingAirBases = seadBases,
                _airstrikeRadius = (float)(TargetNm * UnitsPerNm),
                _targetGeoPos = pick.at,
                _allowPartial = true,
                _additionalAttackAircraft = send - 2,
            };
            sead._initialTargets.Add(pick.target);
            sead._forceloadouts.Add(bestLoadout);
            foreach (var v in seadVehicles) sead._forceVehicles.Add(v);
            side._airStrikes.Add(sead);
            sead.init();
            foreach (var b in seadBases) nextStrike[b] = now + StrikeWait;
            Entry.Log.LogInfo($"The {(own == c.Computer ? "enemy" : "defender")}'s air staff: standalone SEAD ({send} × {bestLoadout}) against {pick.target.getUIDAndName()}.");
            return;
        }
    }

    static AmmoSpec SpecOf(string ammoRef)
    {
        if (string.IsNullOrWhiteSpace(ammoRef)) return default;
        if (ammoSpecs.TryGetValue(ammoRef, out var cached)) return cached;
        var ini = Utils.openIniFile("/ammunition", "/" + ammoRef + ".ini", logErrors: false);
        if (ini == null) return ammoSpecs[ammoRef] = default;
        string typeText = ini.readValue("General", "Type", "");
        bool isBomb = typeText.Equals("Bomb", StringComparison.OrdinalIgnoreCase)
            || typeText.Equals("Cluster", StringComparison.OrdinalIgnoreCase)
            || typeText.Equals("AerialRocket", StringComparison.OrdinalIgnoreCase)
            || typeText.Equals("MLRS", StringComparison.OrdinalIgnoreCase);
        var targetType = ini.readValue("General", "TargetType", Ammunition.Target.UNKNOWN);
        var secondaryType = ini.readValue("General", "SecondaryTargetType", Ammunition.Target.UNKNOWN, performLogging: false);
        bool isMissile = typeText.Equals("Missile", StringComparison.OrdinalIgnoreCase)
            && (targetType == Ammunition.Target.ASuW || secondaryType == Ammunition.Target.ASuW);
        bool cannotShip = false, cannotLand = false;
        if (ini.doesKeyExist("General", "CanNotAttackTypes"))
            foreach (var part in ini.readValue("General", "CanNotAttackTypes", "").Split(','))
                if (Enum.TryParse<ObjectBase.ObjectType>(part.Trim(), ignoreCase: true, out var ot))
                {
                    if (ot == ObjectBase.ObjectType.Vessel) cannotShip = true;
                    if (ot == ObjectBase.ObjectType.LandUnit) cannotLand = true;
                }
        bool landInst = false, landMob = false, shoreOnly = false;
        if (ini.doesKeyExist("General", "LandAttackCapability"))
        {
            string cap = ini.readValue("General", "LandAttackCapability", "").Trim();
            if (cap.Equals("All", StringComparison.OrdinalIgnoreCase)) landInst = landMob = true;
            else foreach (var part in cap.Split(','))
                if (Enum.TryParse<Ammunition.LandAttack>(part.Trim(), ignoreCase: true, out var la))
                {
                    if (la == Ammunition.LandAttack.Installation) landInst = true;
                    if (la == Ammunition.LandAttack.Mobile) landMob = true;
                    if (la == Ammunition.LandAttack.ShoreTargetsOnly) shoreOnly = true;
                }
        }
        string guidanceType = ini.readValue("Guidance", "SeekerType", "", performLogging: false) + " "
            + ini.readValue("Guidance", "Type", "", performLogging: false);
        bool isEoVisual = isBomb || guidanceType.IndexOf("TV", StringComparison.OrdinalIgnoreCase) >= 0
            || guidanceType.IndexOf("EO", StringComparison.OrdinalIgnoreCase) >= 0
            || guidanceType.IndexOf("Optical", StringComparison.OrdinalIgnoreCase) >= 0
            || guidanceType.IndexOf("Laser", StringComparison.OrdinalIgnoreCase) >= 0
            || guidanceType.IndexOf("Visual", StringComparison.OrdinalIgnoreCase) >= 0;
        double minRange = isMissile ? ini.readValue("Guidance", "MinLaunchRange", 0f) : 0;
        return ammoSpecs[ammoRef] = new AmmoSpec(isBomb, isMissile, cannotShip, cannotLand, landInst, landMob, shoreOnly, isEoVisual, minRange);
    }

    /// <summary>Whether an aircraft's loadout carries weapons of the requested kind (missile or bomb) that can attack the
    /// target, and optionally whose minimum launch range is already met from the base.</summary>
    static bool LoadoutFits(VehicleTypeOnBoard v, string loadoutName, bool missile, ObjectBase target, double distNm, bool requireMinRange, bool requireAllWeather = false)
    {
        var l = v.Loadouts?.FirstOrDefault(x => x.Name == loadoutName);
        if (l?.AmmunitionAmounts == null || l.AmmunitionAmounts.Count == 0) return false;
        bool any = false, allWeatherAircraft = AllWeatherAirframe(v._fileName);
        double maxMinRange = 0;
        foreach (var kv in l.AmmunitionAmounts)
        {
            if (kv.Value < 1) continue;
            var spec = SpecOf(kv.Key);
            if (!(missile ? spec.IsMissile : spec.IsBomb) || !spec.CanHit(target)) continue;
            if (requireAllWeather && spec.IsEoVisual && !(spec.IsBomb && allWeatherAircraft)) continue;
            any = true;
            if (spec.MinRangeNm > maxMinRange) maxMinRange = spec.MinRangeNm;
        }
        if (!any) return false;
        return !missile || !requireMinRange || maxMinRange <= 5 || distNm >= maxMinRange + MinRangeMarginNm;
    }

    /// <summary>Minimum launch range in nm of a loadout's weapons that can attack a ship or land installation, or null if
    /// the loadout carries no weapons that can hit that target kind.</summary>
    internal static double? StrikeMinRangeNm(Loadout l, bool land)
    {
        if (l?.AmmunitionAmounts == null || l.AmmunitionAmounts.Count == 0) return null;
        bool any = false;
        double maxMinRange = 0;
        foreach (var kv in l.AmmunitionAmounts)
        {
            if (kv.Value < 1) continue;
            var spec = SpecOf(kv.Key);
            if (!spec.IsMissile && !spec.IsBomb) continue;
            if (land ? !spec.CanHitLand() : spec.CannotAttackShip) continue;
            any = true;
            if (spec.MinRangeNm > maxMinRange) maxMinRange = spec.MinRangeNm;
        }
        return any ? maxMinRange : null;
    }

    /// <summary>The aircraft at a base that can fly a strike of the given kind and loadout against a target at distNm.</summary>
    static IEnumerable<(VehicleTypeOnBoard, int)> Available(ObjectBase b, string loadout, bool missile, ObjectBase target, double distNm, bool requireMinRange, bool requireAllWeather = false) =>
        b.FlightDeckGetUnitAndNumberForLoadout(loadout, VehicleTypeOnBoard.PermittedUsage.Airstrike)
            .Where(v => v.Item1._type != VehicleType.Helicopter && LoadoutFits(v.Item1, loadout, missile, target, distNm, requireMinRange, requireAllWeather));

    /// <summary>The loadout the most aircraft at some bases can fly with, and whether it is of missiles. Ships are attacked
    /// with missiles if there are any, and shore targets with bombs when bombs are available, falling back to standoff
    /// land-attack missiles. In darkness/poor visibility, all-weather (radar missile or radar-bomber) loadouts are preferred.</summary>
    static (string loadout, bool missile, bool requireMinRange, bool visualOnly) Loadout(List<ObjectBase> bases, ObjectBase target, GeoPosition at, bool preferAllWeather)
    {
        string Best(bool missile, bool requireMinRange, bool allWeather) => StrikeLoadouts
            .Select(n => (n, count: bases.Sum(b => Available(b, n, missile, target, Nm(b, at), requireMinRange, allWeather).Sum(v => v.Item2))))
            .Where(x => x.count > 0).OrderByDescending(x => x.count).Select(x => x.n).FirstOrDefault();
        if (preferAllWeather)
        {
            var awMissile = Best(true, true, true);
            bool reqMin = awMissile != null;
            if (awMissile == null) awMissile = Best(true, false, true);
            var awBomb = Best(false, false, true);
            bool useAwMissile = target is Vessel ? awMissile != null : awBomb == null;
            if (useAwMissile && awMissile != null) return (awMissile, true, reqMin, false);
            if (!useAwMissile && awBomb != null) return (awBomb, false, false, false);
        }
        var missile = Best(true, true, false);
        bool requireMinRange = missile != null;
        if (missile == null) missile = Best(true, false, false);
        var bomb = Best(false, false, false);
        bool useMissile = target is Vessel ? missile != null : bomb == null;
        return useMissile ? (missile, true, requireMinRange, preferAllWeather) : (bomb, false, false, preferAllWeather);
    }

    // ---------- Searches ----------

    /// <summary>Sends one patrol aircraft to search the next area, and has those in the air use their radar.</summary>
    static void Search(Campaign c, BattlePlan plan, Side own, Taskforce side, List<ObjectBase> bases)
    {
        double now = GameTime.missionElapsedTime;
        foreach (var old in searched.Where(s => now - s.Value >= SearchWait || now < s.Value).Select(s => s.Key).ToList()) searched.Remove(old);
        var types = new HashSet<string>(own.Afloat.Where(u => u.Item.IsAircraft && u.Item.Kind == "patrol").Select(u => u.Item.Key));
        if (types.Count == 0) return;
        foreach (var o in Singleton<ObjectsManager>.Instance._listOfAllUnits)
            if (o is Aircraft { _isInFlight: true } && !o.IsDestroyed && o._taskforce == side && types.Contains(o._obp?._objectIniName) && !o.IsSurfaceSearchRadarsOn.Value)
                o.EnableRadars(RadarParameters.Role.Surface);
        var sent = searched.Keys.Where(k => k.side == own).Select(k => k.area).ToList();
        if (sent.Count >= MaxSearches) return;

        // Prefer re-acquiring fresh rules-layer LKP contacts (e.g. after a jump pruned stale tracks) via FoW-honest area recce.
        var lkp = c.ContactsOf(own).Where(ct => ct.Unit != null && !ct.Unit.Sunk && (ct.Unit.Item.IsSurface || ct.Unit.Item.IsSubmarine)
            && !sent.Contains(ct.Zone)).OrderByDescending(ct => ct.Minute).FirstOrDefault();

        foreach (string type in types.OrderBy(t => t))
        {
            int area = lkp != null ? lkp.Zone : c.SearchArea(own, type, sent);
            if (area < 0) continue;
            var (x, y) = lkp != null ? (lkp.X, lkp.Y) : c.Theatre.Middle(area);
            var (lat, lon) = plan.LatLonOf(x, y);
            var at = new GeoPosition(lat, lon);
            foreach (var b in bases.OrderBy(b => Nm(b, at)))
            {
                if (!(b._obp._flightDeck.GetVehicleByName(type) is VehicleTypeOnBoard v) || v.Numbers < 1) continue;
                var (bx, by) = plan.KmOf(b._geoPosition._latitude, b._geoPosition._longitude);
                var (sx, sy) = AirControl.SafeSearchPoint(c, plan, own, side, x, y, bx, by);
                if (!b.FlightDeckLaunchUnit(type, new LaunchTaskParameters { _missionType = FlightDeckTask.MissionType.Recon, _waypoints = Box(plan, sx, sy) })) continue;
                searched[(own, area)] = now;
                Entry.Log.LogInfo($"The {(own == c.Computer ? "enemy" : "defender")}'s air staff: {type} from {b.getUIDAndName()} searches area {area + 1}.");
                return;
            }
        }
    }

    /// <summary>Laps of a box round a point, at a patrol aircraft's height. The game sends the aircraft home when its fuel runs
    /// low.</summary>
    static List<GeoPosition> Box(BattlePlan plan, double x, double y)
    {
        double height = BattleMission.Altitude("patrol") * AirJump.UnityPerFoot;
        var points = new List<GeoPosition>();
        for (int lap = 0; lap < Laps; lap++)
            foreach (var (dx, dy) in new[] { (0.0, BoxKm), (BoxKm, 0.0), (0.0, -BoxKm), (-BoxKm, 0.0) })
            {
                var (lat, lon) = plan.LatLonOf(x + dx, y + dy);
                points.Add(new GeoPosition(lat, lon, height));
            }
        return points;
    }
}
