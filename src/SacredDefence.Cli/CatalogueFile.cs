using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SacredDefence.Cli;

/// <summary>Reads model/catalogue.json, written by tools/catalogue.py.</summary>
static class CatalogueFile
{
    public static List<Item> Load()
    {
        var path = Find();
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var items = new List<Item>();
        foreach (var e in doc.RootElement.EnumerateArray())
        {
            // Unpriced items are left out. Items with no build time stay, for starting forces, but cannot be ordered.
            if (e.GetProperty("price").ValueKind == JsonValueKind.Null)
                continue;
            var item = new Item
            {
                Key = e.GetProperty("key").GetString(),
                Name = e.GetProperty("name").GetString(),
                Kind = e.GetProperty("kind").GetString(),
                Type = e.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.String ? type.GetString() : "",
                Supplier = e.GetProperty("supplier").GetString(),
                SecondHand = e.TryGetProperty("second_hand", out var used) ? used.GetString() : "",
                BuildMonths = e.GetProperty("build_months").ValueKind == JsonValueKind.Null ? 0 : e.GetProperty("build_months").GetInt32(),
                Price = e.GetProperty("price").GetDouble(),
                Armament = e.GetProperty("armament").GetDouble(),
                FirstYear = e.GetProperty("first_year").GetInt32(),
                LastYear = e.GetProperty("last_year").GetInt32(),
                Built = e.GetProperty("built").GetInt32(),
                InProduction = e.GetProperty("in_production").GetBoolean(),
                Displacement = e.GetProperty("displacement").GetDouble(),
                SurfaceRadarKm = e.GetProperty("surface_radar_km").GetDouble(),
                SonarKm = e.TryGetProperty("sonar_km", out var sonar) ? sonar.GetDouble() : 0,
                SeekerKm = e.TryGetProperty("seeker_km", out var seeker) && seeker.ValueKind == JsonValueKind.Number ? seeker.GetDouble() : 0,
                VisualIdKm = e.TryGetProperty("visual_id_km", out var seen) && seen.ValueKind == JsonValueKind.Number ? seen.GetDouble() : 0,
                AirRadarKm = e.GetProperty("air_radar_km").GetDouble(),
                CruiseRangeKm = e.GetProperty("cruise_range_km").GetDouble(),
                Overfly = e.GetProperty("overfly").GetBoolean(),
                LandAttack = Reach(e.TryGetProperty("land_attack", out var land) && land.ValueKind == JsonValueKind.String ? land.GetString() : null),
                MineLoad = e.TryGetProperty("mines", out var mines) && mines.ValueKind == JsonValueKind.Number ? mines.GetInt32() : 0,
                DamagePoints = e.TryGetProperty("damage_points", out var dp) && dp.ValueKind == JsonValueKind.Number ? dp.GetDouble() : 0,
                BeamM = e.TryGetProperty("beam_m", out var beam) && beam.ValueKind == JsonValueKind.Number ? beam.GetDouble() : 0,
                Crew = e.TryGetProperty("crew", out var crew) && crew.ValueKind == JsonValueKind.Number ? crew.GetInt32() : 0,
                RunningCost = e.TryGetProperty("running", out var running) && running.ValueKind == JsonValueKind.Number ? running.GetDouble() : 0,
                Pay = e.TryGetProperty("pay", out var pay) && pay.ValueKind == JsonValueKind.Number ? pay.GetDouble() : 0,
                EnduranceDays = e.TryGetProperty("endurance_days", out var endurance) && endurance.ValueKind == JsonValueKind.Number ? endurance.GetDouble() : 0,
                TopKnots = e.TryGetProperty("top_knots", out var top) && top.ValueKind == JsonValueKind.Number ? top.GetDouble() : 0,
                CruiseKnots = e.TryGetProperty("cruise_knots", out var cruise) && cruise.ValueKind == JsonValueKind.Number ? cruise.GetDouble() : 0,
                ReloadAtSea = e.TryGetProperty("reload_at_sea", out var reload) && reload.ValueKind == JsonValueKind.True,
                TransfersMunitions = e.TryGetProperty("transfers_munitions", out var munitions) && munitions.ValueKind == JsonValueKind.True,
                AirWing = e.TryGetProperty("air_wing", out var wing) && wing.ValueKind == JsonValueKind.Number ? wing.GetInt32() : 0,
                CarrierCapable = e.TryGetProperty("carrier_capable", out var cc) && cc.ValueKind == JsonValueKind.True,
                Troops = e.TryGetProperty("troops", out var troops) && troops.ValueKind == JsonValueKind.Number ? troops.GetInt32() : 0,
                UnitSize = e.GetProperty("unit_size").ValueKind == JsonValueKind.Null ? 0 : e.GetProperty("unit_size").GetInt32(),
                Guessed = e.GetProperty("guessed").EnumerateArray().Select(g => g.GetString()).ToList(),
            };
            foreach (var (name, cls) in new[] { ("antiship", WeaponClass.AntiShip), ("antiair", WeaponClass.AntiAir), ("antisub", WeaponClass.AntiSub) })
            {
                item.Load[cls] = e.GetProperty("load").GetProperty(name).GetInt32();
                item.Warhead[cls] = e.GetProperty("warhead").GetProperty(name).GetDouble();
                item.RoundPrice[cls] = e.GetProperty("reload").GetProperty(name).GetDouble();
                if (e.TryGetProperty("range_km", out var ranges)) item.RangeKm[cls] = ranges.GetProperty(name).GetDouble();
            }
            item.Torpedo = Group(Obj(e, "torpedo"));
            item.AntiShipMissile = Group(Obj(e, "antiship_missile"));
            item.CloseAntiSub = Group(Obj(e, "close_antisub"));
            item.AntiAirKill = Num(e, "antiair_kill");
            item.SonarActiveKm = Num(e, "sonar_active_km");
            item.SonarPassiveKm = Num(e, "sonar_passive_km");
            if (e.TryGetProperty("sonar_kinds", out var kinds) && kinds.ValueKind == JsonValueKind.Array)
                item.SonarKinds = kinds.EnumerateArray().Select(k => k.GetString()).ToList();
            item.SonobuoyKm = Num(e, "sonobuoy_km");
            var noise = Obj(e, "noise");
            item.Noise = new NoiseFigures { BaseDb = Num(noise, "base_db"), FlowDbPerKnot = Num(noise, "flow_db_per_knot"), CavitationDb = Num(noise, "cavitation_db") };
            var soft = Obj(e, "soft_kill");
            item.SoftKill = new SoftKillFigures
            {
                Chaff = Num(soft, "chaff"), Decoy = Num(soft, "decoy"), Jam = Num(soft, "jam"),
                CiwsMounts = (int)Num(soft, "ciws_mounts"), CiwsIntercept = Num(soft, "ciws_intercept"),
            };
            var gun = Obj(e, "gun");
            item.Gun = new GunFigures
            {
                RangeKm = Num(gun, "range_km"), Power = Num(gun, "power"), RoundsPerMinute = (int)Num(gun, "rounds_per_min"),
                Mounts = (int)Num(gun, "mounts"), Shells = (int)Num(gun, "shells"),
            };
            var landLoad = Obj(e, "land");
            item.Land = new LandLoad
            {
                Rounds = (int)Num(landLoad, "rounds"), InlandRounds = (int)Num(landLoad, "inland_rounds"), Warhead = Num(landLoad, "warhead"),
                RangeKm = Num(landLoad, "range_km"), Bombs = Flag(landLoad, "bombs"), RadarOnly = Flag(landLoad, "radar_only"),
                Reach = Reach(landLoad.ValueKind == JsonValueKind.Object && landLoad.TryGetProperty("reach", out var r) && r.ValueKind == JsonValueKind.String ? r.GetString() : null),
                Stick = (int)Num(landLoad, "stick"),
                Loadout = landLoad.ValueKind == JsonValueKind.Object && landLoad.TryGetProperty("loadout", out var l) && l.ValueKind == JsonValueKind.String ? l.GetString() : "",
            };
            item.Stick = (int)Num(e, "stick");
            item.Nuclear = Flag(e, "nuclear");
            item.MastRadarKm = Num(e, "mast_radar_km");
            if (e.TryGetProperty("battery", out var bat) && bat.ValueKind == JsonValueKind.Object)
                item.Battery = new BatteryFigures { Capacity = Num(bat, "capacity"), DischargeRate = Num(bat, "discharge_rate"), RechargeRate = Num(bat, "recharge_rate"),
                                                    SubmergedKnots = Num(bat, "submerged_knots"), SnorkelKnots = Num(bat, "snorkel_knots"), SnorkelDb = Num(bat, "snorkel_db") };
            item.ForSale = !(e.TryGetProperty("for_sale", out var forSale) && forSale.ValueKind == JsonValueKind.False);
            item.LoiterKnots = Num(e, "loiter_knots");
            item.FootprintM = Num(e, "footprint_m");
            item.AirCapacity = (int)Num(e, "air_capacity");
            if (e.TryGetProperty("plain_squadron", out var plain) && plain.GetString() is { Length: > 0 } key) item.PlainSquadron = key;
            if (e.TryGetProperty("squadrons", out var squadrons) && squadrons.ValueKind == JsonValueKind.Array)
                item.Squadrons = squadrons.EnumerateArray().Select(q => (q[0].GetString(), q[1].GetString())).ToList();
            item.Deck = e.TryGetProperty("deck", out var deck) && deck.ValueKind == JsonValueKind.String ? deck.GetString() : "";
            if (e.TryGetProperty("operates", out var operates) && operates.ValueKind == JsonValueKind.Array)
                item.Operates = operates.EnumerateArray().Select(a => a.GetString()).ToList();
            if (e.TryGetProperty("guidance", out var guidance) && guidance.ValueKind == JsonValueKind.Array)
                item.Guidance = guidance.EnumerateArray().Select(a => a.GetString()).ToList();
            if (e.TryGetProperty("count", out var count) && count.ValueKind == JsonValueKind.Number) item.Count = Math.Max(1, count.GetInt32());
            var scores = e.TryGetProperty("scores", out var s) ? s : default;
            item.Scores = new GameScores
            {
                Points = (int)Num(scores, "points"), AntiAir = Num(scores, "aa"), AntiSurface = Num(scores, "asuw"),
                AntiSub = Num(scores, "asw"), Scout = Num(scores, "scout"), ElectronicWarfare = Num(scores, "ew"),
                Land = Num(scores, "land"), Hosting = Num(scores, "hosting"),
            };
            item.EscortCover = Num(e, "escort_cover");
            if (e.TryGetProperty("fuel_points", out var points))
                foreach (var point in points.EnumerateArray()) item.FuelPoints.Add((point[0].GetDouble(), point[1].GetDouble()));
            items.Add(item);
        }
        return items;
    }

    /// <summary>What fixed sites an item can hit, from its "land_attack": "none", "shore" or "any". None if missing.</summary>
    static LandReach Reach(string s) => s == "any" ? LandReach.Any : s == "shore" ? LandReach.Shore : LandReach.None;

    /// <summary>A member that is a JSON object, or an empty element if there is none.</summary>
    static JsonElement Obj(JsonElement e, string key) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Object ? v : default;
    /// <summary>A number member, or 0 if it is missing.</summary>
    static double Num(JsonElement e, string key) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
    /// <summary>A true-or-false member, or false if it is missing.</summary>
    static bool Flag(JsonElement e, string key) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.True;
    /// <summary>A group of rounds, such as "torpedo". All 0 if it is missing.</summary>
    static RoundGroup Group(JsonElement g) => new RoundGroup
    {
        Rounds = (int)Num(g, "rounds"), RangeKm = Num(g, "range_km"), RangeFastKm = Num(g, "range_fast_km"), Warhead = Num(g, "warhead"),
        Kill = Num(g, "kill"), AntiCountermeasures = Num(g, "anti_cm"), AntiJammer = Num(g, "anti_jam"),
    };

    /// <summary>Looks for model/catalogue.json in the current folder and the folders above it.</summary>
    static string Find()
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, "model", "catalogue.json");
            if (File.Exists(path)) return path;
        }
        throw new FileNotFoundException("model/catalogue.json not found. Run this from the repository, after python tools/catalogue.py.");
    }
}
