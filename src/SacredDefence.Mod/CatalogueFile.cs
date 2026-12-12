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
            if (e["fuel_points"] is JArray points)
                foreach (var point in points) item.FuelPoints.Add(((double)point[0], (double)point[1]));
            items.Add(item);
        }
        return items;
    }

    static double Num(JObject e, string key) => e[key] != null && (e[key].Type == JTokenType.Float || e[key].Type == JTokenType.Integer) ? (double)e[key] : 0;
    static int Int(JObject e, string key) => (int)Num(e, key);
    static bool Bool(JObject e, string key) => e[key] != null && e[key].Type == JTokenType.Boolean && (bool)e[key];
}
