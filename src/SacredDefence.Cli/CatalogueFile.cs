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
            if (e.TryGetProperty("fuel_points", out var points))
                foreach (var point in points.EnumerateArray()) item.FuelPoints.Add((point[0].GetDouble(), point[1].GetDouble()));
            items.Add(item);
        }
        return items;
    }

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
