using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace SacredDefence.Mod;

/// <summary>Reads catalogue.json from the mod's folder, as the terminal game reads model/catalogue.json.</summary>
static class CatalogueFile
{
    public static List<Item> Load(string path)
    {
        var items = new List<Item>();
        foreach (JObject e in JArray.Parse(File.ReadAllText(path)))
        {
            // Unpriced items are left out. Items with no build time stay, for starting forces, but cannot be ordered.
            if (e["price"].Type == JTokenType.Null) continue;
            var item = new Item
            {
                Key = (string)e["key"],
                Name = (string)e["name"],
                Kind = (string)e["kind"],
                Type = (string)e["type"] ?? "",
                Supplier = (string)e["supplier"],
                SecondHand = (string)e["second_hand"] ?? "",
                BuildMonths = Int(e, "build_months"),
                Price = (double)e["price"],
                Armament = (double)e["armament"],
                FirstYear = (int)e["first_year"],
                LastYear = (int)e["last_year"],
                Built = (int)e["built"],
                InProduction = (bool)e["in_production"],
                Displacement = (double)e["displacement"],
                SurfaceRadarKm = (double)e["surface_radar_km"],
                SonarKm = e["sonar_km"] == null ? 0 : (double)e["sonar_km"],
                SeekerKm = Num(e, "seeker_km"),
                VisualIdKm = Num(e, "visual_id_km"),
                AirRadarKm = (double)e["air_radar_km"],
                CruiseRangeKm = (double)e["cruise_range_km"],
                Overfly = (bool)e["overfly"],
                LandAttack = Reach((string)e["land_attack"]),
                MineLoad = Int(e, "mines"),
                DamagePoints = Num(e, "damage_points"),
                BeamM = Num(e, "beam_m"),
                Crew = Int(e, "crew"),
                RunningCost = Num(e, "running"),
                Pay = Num(e, "pay"),
                EnduranceDays = Num(e, "endurance_days"),
                TopKnots = Num(e, "top_knots"),
                CruiseKnots = Num(e, "cruise_knots"),
                ReloadAtSea = Bool(e, "reload_at_sea"),
                TransfersMunitions = Bool(e, "transfers_munitions"),
                AirWing = Int(e, "air_wing"),
                CarrierCapable = Bool(e, "carrier_capable"),
                Troops = Int(e, "troops"),
                UnitSize = Int(e, "unit_size"),
                Guessed = e["guessed"].Select(g => (string)g).ToList(),
            };
            foreach (var (name, cls) in new[] { ("antiship", WeaponClass.AntiShip), ("antiair", WeaponClass.AntiAir), ("antisub", WeaponClass.AntiSub) })
            {
                item.Load[cls] = (int)e["load"][name];
                item.Warhead[cls] = (double)e["warhead"][name];
                item.RoundPrice[cls] = (double)e["reload"][name];
                if (e["range_km"] != null) item.RangeKm[cls] = (double)e["range_km"][name];
            }
            item.Torpedo = Group(e["torpedo"] as JObject);
            item.AntiShipMissile = Group(e["antiship_missile"] as JObject);
            item.CloseAntiSub = Group(e["close_antisub"] as JObject);
            item.AntiAirKill = Num(e, "antiair_kill");
            item.SonarActiveKm = Num(e, "sonar_active_km");
            item.SonarPassiveKm = Num(e, "sonar_passive_km");
            if (e["sonar_kinds"] is JArray kinds) item.SonarKinds = kinds.Select(k => (string)k).ToList();
            item.SonobuoyKm = Num(e, "sonobuoy_km");
            var noise = e["noise"] as JObject;
            item.Noise = new NoiseFigures { BaseDb = Num(noise, "base_db"), FlowDbPerKnot = Num(noise, "flow_db_per_knot"), CavitationDb = Num(noise, "cavitation_db") };
            var soft = e["soft_kill"] as JObject;
            item.SoftKill = new SoftKillFigures
            {
                Chaff = Num(soft, "chaff"), Decoy = Num(soft, "decoy"), Jam = Num(soft, "jam"),
                CiwsMounts = Int(soft, "ciws_mounts"), CiwsIntercept = Num(soft, "ciws_intercept"),
            };
            var gun = e["gun"] as JObject;
            item.Gun = new GunFigures
            {
                RangeKm = Num(gun, "range_km"), Power = Num(gun, "power"), RoundsPerMinute = Int(gun, "rounds_per_min"),
                Mounts = Int(gun, "mounts"), Shells = Int(gun, "shells"),
            };
            var land = e["land"] as JObject;
            item.Land = new LandLoad
            {
                Rounds = Int(land, "rounds"), InlandRounds = Int(land, "inland_rounds"), Warhead = Num(land, "warhead"),
                RangeKm = Num(land, "range_km"), Bombs = Bool(land, "bombs"), RadarOnly = Bool(land, "radar_only"),
                Reach = Reach((string)land?["reach"]), Stick = Int(land, "stick"), Loadout = (string)land?["loadout"] ?? "",
            };
            item.Stick = Int(e, "stick");
            item.Nuclear = Bool(e, "nuclear");
            item.MastRadarKm = Num(e, "mast_radar_km");
            if (e["battery"] is JObject bat)
                item.Battery = new BatteryFigures { Capacity = Num(bat, "capacity"), DischargeRate = Num(bat, "discharge_rate"), RechargeRate = Num(bat, "recharge_rate"),
                                                    SubmergedKnots = Num(bat, "submerged_knots"), SnorkelKnots = Num(bat, "snorkel_knots"), SnorkelDb = Num(bat, "snorkel_db") };
            item.ForSale = !(e["for_sale"] != null && e["for_sale"].Type == JTokenType.Boolean && !(bool)e["for_sale"]);
            item.LoiterKnots = Num(e, "loiter_knots");
            item.FootprintM = Num(e, "footprint_m");
            item.AirCapacity = (int)Num(e, "air_capacity");
            if ((string)e["plain_squadron"] is { Length: > 0 } plain) item.PlainSquadron = plain;
            if (e["squadrons"] is JArray squadrons) item.Squadrons = squadrons.Select(q => ((string)q[0], (string)q[1])).ToList();
            item.Deck = (string)e["deck"] ?? "";
            if (e["operates"] is JArray operates) item.Operates = operates.Select(a => (string)a).ToList();
            if (e["guidance"] is JArray guidance) item.Guidance = guidance.Select(a => (string)a).ToList();
            item.Count = Math.Max(1, (int)Num(e, "count"));
            var scores = e["scores"] as JObject;
            item.Scores = new GameScores
            {
                Points = Int(scores, "points"), AntiAir = Num(scores, "aa"), AntiSurface = Num(scores, "asuw"),
                AntiSub = Num(scores, "asw"), Scout = Num(scores, "scout"), ElectronicWarfare = Num(scores, "ew"),
                Land = Num(scores, "land"), Hosting = Num(scores, "hosting"),
            };
            item.EscortCover = Num(e, "escort_cover");
            if (e["fuel_points"] is JArray points)
                foreach (var point in points) item.FuelPoints.Add(((double)point[0], (double)point[1]));
            items.Add(item);
        }
        return items;
    }

    /// <summary>What fixed sites an item can hit, from its "land_attack": "none", "shore" or "any". None if missing.</summary>
    static LandReach Reach(string s) => s == "any" ? LandReach.Any : s == "shore" ? LandReach.Shore : LandReach.None;

    /// <summary>A group of rounds, such as "torpedo". All 0 if it is missing.</summary>
    static RoundGroup Group(JObject g) => new RoundGroup
    {
        Rounds = Int(g, "rounds"), RangeKm = Num(g, "range_km"), RangeFastKm = Num(g, "range_fast_km"), Warhead = Num(g, "warhead"),
        Kill = Num(g, "kill"), AntiCountermeasures = Num(g, "anti_cm"), AntiJammer = Num(g, "anti_jam"),
    };

    static double Num(JObject e, string key) => e != null && e[key] != null && (e[key].Type == JTokenType.Float || e[key].Type == JTokenType.Integer) ? (double)e[key] : 0;
    static int Int(JObject e, string key) => (int)Num(e, key);
    static bool Bool(JObject e, string key) => e != null && e[key] != null && e[key].Type == JTokenType.Boolean && (bool)e[key];
}
