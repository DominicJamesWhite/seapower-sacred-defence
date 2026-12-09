using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence.Cli;

/// <summary>One campaign played by hand in the terminal.</summary>
static class Play
{
    const string PeaceHelp = @"Commands in peace:
  shop                  list what you can buy
  buy <number> [count]  order an item from the shop list
  fleet                 list your ships, batteries and orders
  enemy                 what your intelligence says the neighbour has
  crew <unit> full|reduced|reserve   set a unit's crew level
  defer <unit> [off]    put off a unit's refit, at a cost to its readiness, or allow it again
  station <unit> <zone> send a unit to a zone
  mines <zone>          where your minefields are laid when war starts
  stock [ship|air|sub] [millions]   show your war stock of missiles, or order more
  budget <percent>      ask for up to 50% more budget; support for the navy falls while you have it
  intel <0-3>           set your intelligence spending
  suppliers             how each supplier sees you
  next [months]         end the month, or several
  quit";

    const string WarHelp = @"Commands in war:
  fleet                 list your forces and where they are
  map                   what is in each zone
  move <unit|all> <zone>  send a unit, or every surface ship, to a zone
  buy <number> [count]  order more from the shop list
  stock [ship|air|sub] [millions]   show your war stock of missiles, or order more
  crew <unit> full|reduced|reserve   set a unit's crew level
  budget <percent>      ask for up to 50% more budget; support for the navy falls while you have it
  weaponsfree           let your forces attack the enemy's own waters; outside powers will press harder
  reservists            recall your reservists, once in a war
  conscripts            call up conscripts for the rest of the war
  next [days]           end the day, or several
  quit";

    static int shown;

    public static void Run(List<Item> catalogue, int seed)
    {
        var c = new Campaign(catalogue, seed);
        Console.WriteLine($"Sacred Defence: campaign {seed}. You are a small nation. Your neighbour is larger and angry.");
        Console.WriteLine($"Theatre: {c.Theatre.Name}. Zones: {Zones(c)}.");
        Console.WriteLine("War is coming. You do not know when. Type help for commands.\n");
        Flush(c);
        Status(c);
        while (c.Phase != Phase.Over)
        {
            Console.Write(c.Phase == Phase.Peace ? "\npeace> " : "\nwar> ");
            var line = Console.ReadLine();
            if (line == null) return;
            var words = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) continue;
            try
            {
                if (!Command(c, words)) return;
            }
            catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is ArgumentOutOfRangeException)
            {
                Console.WriteLine("I didn't understand that. Type help.");
            }
            Flush(c);
        }
        Summary(c);
    }

    static bool Command(Campaign c, string[] w)
    {
        bool peace = c.Phase == Phase.Peace;
        switch (w[0])
        {
            case "help": Console.WriteLine(peace ? PeaceHelp : WarHelp); break;
            case "quit": return false;
            case "shop": Shop(c); break;
            case "fleet": Fleet(c); break;
            case "enemy": Enemy(c); break;
            case "map": Map(c); break;
            case "suppliers":
                foreach (var s in Suppliers.All)
                    Console.WriteLine($"  {s,-13}{Mood(c.Player.RelationWith(s))}{(c.Player.SparesCut.Contains(s) ? "  (spare parts stopped)" : "")}");
                break;
            case "buy":
            {
                var item = ShopList(c)[int.Parse(w[1]) - 1];
                int count = w.Length > 2 ? int.Parse(w[2]) : 1;
                for (int i = 0; i < count; i++)
                {
                    var why = c.Buy(c.Player, item);
                    if (why != null) { Console.WriteLine(why); break; }
                    Console.WriteLine($"Ordered: {item.Name}, {Campaign.Money(item.Price)}, ready in {item.BuildMonths} months.");
                }
                break;
            }
            case "crew":
            {
                var unit = Find(c, w[1]);
                var why = c.SetCrew(c.Player, unit, w[2] switch { "full" => Crew.Full, "reduced" => Crew.Reduced, "reserve" => Crew.Reserve, _ => throw new FormatException() });
                if (why != null) { Console.WriteLine(why); break; }
                Console.WriteLine($"{unit.Name}: {unit.Crew.ToString().ToLower()} crew. Running cost {Campaign.Money(unit.RunningCostPerYear)} a year.");
                break;
            }
            case "station":
            case "move":
            {
                int zone = int.Parse(w[2]) - 1;
                var units = w[1] == "all" ? c.Player.Afloat.Where(u => u.Item.IsSurface).ToList() : new List<Unit> { Find(c, w[1]) };
                foreach (var u in units)
                {
                    var why = c.Station(u, zone);
                    Console.WriteLine(why ?? $"{u.Name}: ordered to {c.Theatre.Zones[zone]}.");
                }
                break;
            }
            case "defer":
            {
                var unit = Find(c, w[1]);
                bool defer = w.Length < 3 || w[2] != "off";
                Console.WriteLine(c.DeferRefit(unit, defer) ?? (defer ? $"{unit.Name}: refit put off. Its readiness falls while the refit is overdue." : $"{unit.Name}: refit allowed when due."));
                break;
            }
            case "stock":
            {
                if (w.Length >= 3)
                {
                    var cls = w[1] switch { "ship" => WeaponClass.AntiShip, "air" => WeaponClass.AntiAir, "sub" => WeaponClass.AntiSub, _ => throw new FormatException() };
                    Console.WriteLine(c.OrderStock(c.Player, cls, double.Parse(w[2])) ?? $"Ordered. It arrives in {Tuning.StockDeliveryMonths} months.");
                }
                foreach (WeaponClass cls in Enum.GetValues(typeof(WeaponClass)))
                {
                    double reload = c.Player.Afloat.Sum(u => u.Item.LoadOf(cls) * u.Item.RoundPriceOf(cls));
                    double coming = c.Player.StockOrders.Where(o => o.Class == cls).Sum(o => o.Value);
                    Console.WriteLine($"  {cls,-9} in store {Campaign.Money(c.Player.Stock.GetValueOrDefault(cls)),8}, on order {Campaign.Money(coming),8}. One full reload of your fleet costs {Campaign.Money(reload)}.");
                }
                break;
            }
            case "budget":
                Console.WriteLine(c.AskBudget(double.Parse(w[1]) / 100) ?? $"Budget {Campaign.Money(c.PlayerBudget)} a year. Support for the navy {c.Support:P0}.");
                break;
            case "weaponsfree":
                Console.WriteLine(c.LiftLimits() ?? "Your forces may now attack anywhere.");
                break;
            case "reservists":
                Console.WriteLine(c.RecallReservists(c.Player) ?? $"Reservists recalled. They report in {Tuning.ReservistDays} days.");
                break;
            case "conscripts":
                Console.WriteLine(c.CallUpConscripts(c.Player) ?? $"Conscription begins. The first conscripts finish basic training in {Tuning.ConscriptTrainingDays} days.");
                break;
            case "mines":
                int mz = int.Parse(w[1]) - 1;
                if (!c.CanMine(mz))
                {
                    Console.WriteLine($"{c.Theatre.Zones[mz]} is too deep for moored mines, or is a port.");
                    break;
                }
                c.Player.MineZone = mz;
                Console.WriteLine($"Mines will be laid in {c.Theatre.Zones[c.Player.MineZone]} once war starts.");
                break;
            case "intel":
                c.Player.IntelLevel = Math.Clamp(int.Parse(w[1]), 0, 3);
                Console.WriteLine($"Intelligence level {c.Player.IntelLevel}: {Campaign.Money(c.Player.IntelLevel * Tuning.IntelCostPerLevel)} a year.");
                break;
            case "next":
            {
                int n = w.Length > 1 ? int.Parse(w[1]) : 1;
                for (int i = 0; i < n && c.Phase != Phase.Over; i++)
                {
                    var before = c.Phase;
                    if (c.Phase == Phase.Peace) c.AdvanceMonth(); else c.AdvanceDay();
                    if (c.Phase != before || c.Log.Count > shown) { Flush(c); if (c.Phase != before) break; }
                }
                Status(c);
                break;
            }
            default: Console.WriteLine("I didn't understand that. Type help."); break;
        }
        return true;
    }

    static List<Item> ShopList(Campaign c) => c.Catalogue.OrderBy(i => i.Kind).ThenBy(i => i.Price).ToList();

    static void Shop(Campaign c)
    {
        Console.WriteLine($"{"",4}{"item",-30}{"price",9}{"a year",9}{"crew",6}{"months",8}{"anti-ship",11}{"anti-air",10}  supplier");
        int n = 1;
        foreach (var i in ShopList(c))
        {
            string guess = i.Guessed.Count > 0 ? "  (guessed: " + string.Join(", ", i.Guessed) + ")" : "";
            string refuse = c.Player.WillSell(i) ? "" : "  REFUSES";
            Console.WriteLine($"{n++,3} {i.Name,-30}{Campaign.Money(i.Price),9}{Campaign.Money(i.RunningCost),9}{i.Crew,6}{(i.CanOrder ? i.BuildMonths.ToString() : "none"),8}{i.LoadOf(WeaponClass.AntiShip),11}{i.LoadOf(WeaponClass.AntiAir),10}  {i.Supplier}{refuse}{guess}");
        }
    }

    static void Fleet(Campaign c)
    {
        foreach (var u in c.Player.Afloat.OrderBy(u => u.Id))
            Console.WriteLine($"  {u.Id,3} {u.Item.Name,-30} {c.Theatre.Zones[u.Zone],-13} readiness {u.Readiness:P0}  {(u.Crew == Crew.None ? "no crew, laid up" : u.Crew.ToString().ToLower() + " crew")}"
                              + $"  age {u.AgeYears:0}"
                              + (u.InRefit ? $"  in refit for {(u.RefitUntilDay - c.Today) / 30 + 1} more months"
                                 : u.OverdueYears > 0 ? $"  refit overdue {u.OverdueYears * 12:0} months" : "")
                              + (c.Phase != Phase.Peace && u.Item.EnduranceDays > 0 ? $"  fuel {Math.Max(0, u.Item.EnduranceDays - u.DaysAtSea):0} days" : "")
                              + (u.Damage > 0 ? $"  damaged {u.Damage / u.HitPoints:P0}" : "")
                              + (u.Item.LoadOf(WeaponClass.AntiShip) > 0 ? $"  missiles {u.RoundsOf(WeaponClass.AntiShip)}/{u.Item.LoadOf(WeaponClass.AntiShip)}" : ""));
        foreach (var o in c.Player.Orders)
            Console.WriteLine($"      on order: {o.Item.Name}, {o.MonthsLeft} months of building left"
                              + (c.Player.Orders.TakeWhile(x => x != o).Count(x => x.Item.Supplier == o.Item.Supplier && (x.Item.IsSurface || x.Item.IsSubmarine)) >= Tuning.HullsBuildingPerSupplier
                                 && (o.Item.IsSurface || o.Item.IsSubmarine) ? ", waiting for a free building berth" : ""));
        if (c.Player.MinesInStock > 0)
            Console.WriteLine($"      {c.Player.MinesInStock} mines in store, to be laid in {c.Theatre.Zones[c.Player.MineZone]} once war starts");
    }

    static void Enemy(Campaign c)
    {
        Console.WriteLine($"Your intelligence (level {c.Player.IntelLevel}) says the neighbour has:");
        foreach (var (kind, (low, high)) in c.EnemyEstimate.OrderBy(e => e.Key))
            Console.WriteLine(low == high ? $"  {low} {kind}s" : $"  {low} to {high} {kind}s");
    }

    static void Map(Campaign c)
    {
        for (int z = 0; z < c.Theatre.Zones.Length; z++)
        {
            int ours = c.Player.Afloat.Count(u => u.Zone == z), theirs = c.Neighbour.Afloat.Count(u => u.Zone == z && !u.Item.IsSubmarine);
            int mines = c.Mines.TryGetValue(z, out var m) ? m : 0;
            Console.WriteLine($"  {z + 1}. {c.Theatre.Zones[z],-13} yours {ours,3}   enemy seen {theirs,3}" + (mines > 0 ? $"   mines {mines}" : "")
                              + (z == c.Theatre.Objective ? "   <- the enemy's objective" : "")
                              + (c.Phase != Phase.Peace && c.Controls.TryGetValue(z, out var ctl) ? $"   control: {ctl.ToString().ToLower()}" : ""));
        }
    }

    static void Status(Campaign c)
    {
        Console.Write($"{c.When}. Money {Campaign.Money(c.Player.Treasury)}. Fleet worth {Campaign.Money(c.Player.FleetValue)}, running cost {Campaign.Money(c.Player.Afloat.Sum(u => u.RunningCostPerYear))} a year. People free {Math.Max(0, Campaign.Spare(c.Player)):N0} of {c.Player.Trained:N0}, {c.Player.Intake:N0} trained a year. Budget {Campaign.Money(c.PlayerBudget)} a year; support for the navy {c.Support:P0}.");
        if (c.Phase == Phase.War) Console.Write($" Enemy lost {Campaign.Money(c.Neighbour.ValueLost)}; you lost {Campaign.Money(c.Player.ValueLost)}.");
        if (c.Phase == Phase.Ceasefire) Console.Write($" Ceasefire: {c.CeasefireDaysLeft} days left.");
        Console.WriteLine();
    }

    static void Flush(Campaign c)
    {
        for (; shown < c.Log.Count; shown++) Console.WriteLine(c.Log[shown]);
    }

    static void Summary(Campaign c)
    {
        Console.WriteLine($"\nThe neighbour's doctrine was \"{c.Doctrine}\", buying from {string.Join(", ", c.NeighbourBloc)}.");
        Console.WriteLine($"It was ready in year {c.EarliestWarMonth / 12 + 1}. You delayed the war by {c.DelayYears:0.0} years.");
        Console.WriteLine($"The war lasted {c.WarDay} days with {c.Ceasefires} ceasefires.");
        Console.WriteLine($"Value sunk: enemy {Campaign.Money(c.Neighbour.ValueLost)}, yours {Campaign.Money(c.Player.ValueLost)}.");
        Console.WriteLine($"You spent {Campaign.Money(c.Player.SpentOnUnits)} on ships and batteries, {Campaign.Money(c.Player.SpentOnMissiles)} on missiles, and {Campaign.Money(c.Player.SpentOnRunning)} running them.");
    }

    static Unit Find(Campaign c, string id) =>
        c.Player.Afloat.FirstOrDefault(u => u.Id == int.Parse(id)) ?? throw new FormatException();

    static string Zones(Campaign c) => string.Join(", ", c.Theatre.Zones.Select((z, i) => $"{i + 1} {z}"));

    static string Mood(double r) => r >= 0.7 ? "friendly" : r >= 0.3 ? "neutral" : r >= 0 ? "cool" : "hostile, will not sell";
}
