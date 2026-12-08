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
            if (e.GetProperty("price").ValueKind == JsonValueKind.Null || e.GetProperty("build_months").ValueKind == JsonValueKind.Null)
                continue;
            var item = new Item
            {
                Key = e.GetProperty("key").GetString(),
                Name = e.GetProperty("name").GetString(),
                Kind = e.GetProperty("kind").GetString(),
                Supplier = e.GetProperty("supplier").GetString(),
                BuildMonths = e.GetProperty("build_months").GetInt32(),
                Price = e.GetProperty("price").GetDouble(),
                Displacement = e.GetProperty("displacement").GetDouble(),
                SurfaceRadarKm = e.GetProperty("surface_radar_km").GetDouble(),
                Guessed = e.GetProperty("guessed").EnumerateArray().Select(g => g.GetString()).ToList(),
            };
            foreach (var (name, cls) in new[] { ("antiship", WeaponClass.AntiShip), ("antiair", WeaponClass.AntiAir), ("antisub", WeaponClass.AntiSub) })
            {
                item.Load[cls] = e.GetProperty("load").GetProperty(name).GetInt32();
                item.Warhead[cls] = e.GetProperty("warhead").GetProperty(name).GetDouble();
                item.RoundPrice[cls] = e.GetProperty("reload").GetProperty(name).GetDouble();
            }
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
