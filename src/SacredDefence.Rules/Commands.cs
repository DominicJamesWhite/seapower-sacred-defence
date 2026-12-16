using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SacredDefence;

/// <summary>
/// The player's typed commands, shared by the terminal and the in-game screen. Each command writes its answer
/// through Out. Nothing fights in the terminal: the game fights every battle.
/// </summary>
public class Commands
{
    readonly Campaign c;
    readonly StringBuilder line = new StringBuilder();
    int shown;

    /// <summary>Where answers go, a line at a time.</summary>
    public Action<string> Out;
    /// <summary>The enemy's ships whose orders changed in the last "tactical step".</summary>
    public List<Unit> Retasked = new List<Unit>();
    /// <summary>The minutes the last time jump ran.</summary>
    public int Jumped;

    /// <summary>Called by "tactical open" to open the tactical view, with 0 for its number. Null where there is no tactical
    /// view.</summary>
    public Action<int> FightRequested;

    public Commands(Campaign campaign, Action<string> output)
    {
        c = campaign;
        Out = output;
    }

    public Campaign Campaign => c;

    /// <summary>The opening lines of a campaign.</summary>
    public void Intro()
    {
        Out(c.PlayAttacker
            ? c.Distant
                ? $"Sacred Defence: campaign {c.Seed}. You are {c.AttackerName(true)}, a great power far from {c.Foe(true)}. Your ships sail from {c.Theatre.DistantHome}, {c.Theatre.PassageDays} days away."
                : $"Sacred Defence: campaign {c.Seed}. You are {c.AttackerName(true)}, the larger nation. {c.Foe(true)} is your smaller neighbour."
            : $"Sacred Defence: campaign {c.Seed}. You are a small nation. Your neighbour is larger and angry.");
        Out($"Theatre: {c.Theatre.Name}. Zones: {Zones()}.");
        Out(c.PlayAttacker ? "Build your fleet, then type declare to start the war. Type help for commands."
            : "War is coming. You do not know when. Type help for commands.");
        Out("");
        Flush();
        Status();
    }

    /// <summary>Runs one typed line. Returns false for quit. A line that starts with @ and a war minute runs the war on to
    /// that minute first, as saved games do: "@4380 move 3 12".</summary>
    public bool Run(string text)
    {
        var words = text.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length > 0 && words[0].StartsWith("@") && int.TryParse(words[0].Substring(1), out int at))
        {
            RunOn(at - c.WarMinute);
            words = words.Skip(1).ToArray();
        }
        if (words.Length == 0) return true;
        bool go = true;
        try
        {
            go = Command(words);
        }
        catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is ArgumentOutOfRangeException || e is OverflowException)
        {
            Out("I didn't understand that. Type help.");
        }
        Flush();
        if (c.Phase == Phase.Over) Summary();
        return go;
    }

    public string Prompt => c.Phase == Phase.Peace ? "peace" : "war";

    const string PeaceHelp = @"Commands in peace:
  shop                  list what you can buy
  buy <number> [count]  order an item from the shop list
  declare               start the war, when you play the attacker
  used                  list used ships and submarines for sale
  buyused <offer>       buy one
  status                money, people, budget and support
  fleet                 list your ships, batteries and orders
  enemy                 what your intelligence says the neighbour has
  crew <unit> full|reduced|reserve   set a unit's crew level
  defer <unit> [off]    put off a unit's refit, at a cost to its readiness, or allow it again
  retire <unit>         take a unit in harbour out of service for good
  station <unit> <zone> send a unit to a zone
  form <units> [name]   make a task force or submarine group; the first ship leads, the rest join it: form 3,5,8 Strike Group
  join <group> <units>  add ships to a group; ships elsewhere sail to join it
  merge <group> <into>  move every ship of one group into another
  detach <units>        take ships out into a group of their own, holding where they are
  disband <group>       end a group; its ships hold where they are
  rename <group> <name> rename a group
  send <group> <zone>   send a group to a zone
  groups                list your groups
  hold <units>          stop where they are
  home <units>          sail for the nearest port that can mend them
  via <units> <zone> [lat lon]   add a stop to the end of their route
  zone new <cap|patrol|asuw|mines> <zones> [name]   make a patrol zone over zones given with commas
  zone sectors|rename|delete|parent <id> ...   change a patrol zone; parent takes a group, or 0
  minefield <units|-> <lat:lon> <lat:lon> <lat:lon> ...   mark a minefield by its corners and give it minelayers
  declarefield <id>     declare a minefield, so merchant ships keep away
  zones                 list your patrol zones
  assign <units> <zone id>   assign ships or aircraft to a patrol zone
  airstaff <aircraft>   hand aircraft to the Air Staff, which chooses their missions
  idle <aircraft>       stand aircraft down: they stay on the ground
  cancel <delivery>     cancel a new item on order, as numbered in deliveries
  deliveries            what is on order
  stock [ship|air|sub] [millions]   show your war stock of missiles, or order more
  budget <percent>      ask for up to 50% more budget; support for the navy falls while you have it
  intel <0-3>           set your intelligence spending
  suppliers             how each supplier sees you
  sites                 both sides' national sites: health, value, income share and repair order
  deterrence            the neighbour's sum before war, as your intelligence sees it
  next [months]         end the month, or several
  quit";

    const string WarHelp = @"Commands in war:
  fleet                 list your forces and where they are
  map                   what is in each zone
  move <unit|all> <zone>  send a unit, or every surface ship, to a zone
  goto <units> <lat> <lon>  send units, as numbers with commas, to a point at sea
  strike <aircraft> <zone>  send the ready aircraft among these on a strike now
  recall <flight>       turn a flight for home
  flights               what is in the air
  form <units> [name]   make a task force or submarine group; the first ship leads, the rest join it: form 3,5,8 Strike Group
  join <group> <units>  add ships to a group; ships elsewhere sail to join it
  merge <group> <into>  move every ship of one group into another
  detach <units>        take ships out into a group of their own, holding where they are
  disband <group>       end a group; its ships hold where they are
  rename <group> <name> rename a group
  send <group> <zone>   send a group to a zone
  groups                list your groups
  hold <units>          stop where they are
  home <units>          sail for the nearest port that can mend them
  via <units> <zone> [lat lon]   add a stop to the end of their route
  zone new <cap|patrol|asuw|mines> <zones> [name]   make a patrol zone over zones given with commas
  zone sectors|rename|delete|parent <id> ...   change a patrol zone; parent takes a group, or 0
  minefield <units|-> <lat:lon> <lat:lon> <lat:lon> ...   mark a minefield by its corners and give it minelayers
  declarefield <id>     declare a minefield, so merchant ships keep away
  blockade              declare a blockade of the enemy's ports
  exclusion             declare an exclusion zone: the lanes are closed to all but your own trade
  trade                 merchant sailings of each kind: normal a day, share that sails, kept away by hits
  zones                 list your patrol zones
  assign <units> <zone id>   assign ships or aircraft to a patrol zone
  airstaff <aircraft>   hand aircraft to the Air Staff, which chooses their missions
  idle <aircraft>       stand aircraft down: they stay on the ground
  cancel <delivery>     cancel a new item on order, as numbered in deliveries
  deliveries            what is on order
  buy <number> [count]  order more from the shop list
  used, buyused <offer> the second-hand market
  stock [ship|air|sub] [millions]   show your war stock of missiles, or order more
  crew <unit> full|reduced|reserve   set a unit's crew level
  budget <percent>      ask for up to 50% more budget; support for the navy falls while you have it
  weaponsfree           let your forces attack the enemy's own waters; outside powers will press harder
  rung <0-3>            climb the escalation ladder: 1 weapons free, 2 economic sites, 3 civil sites; step down one rung in a ceasefire
  sites                 both sides' national sites: health, value, income share and repair order
  repair <id> [<id> ...]   set the order your crews repair your sites in
  raid <units> <site>   send ships to a point in range of, or aircraft to strike, an enemy site your rung opens
  warnings              intelligence's warnings of raids on your sites
  standing <units> cover <site> [km]   in time jumps, patrol between your site and the enemy's nearest base
  reservists            recall your reservists, once in a war
  conscripts            call up conscripts for the rest of the war
  next [days]           run the war to the next midnight, or several
  wait <minutes>        run the war on for a time
  quit";

    bool Command(string[] w)
    {
        bool peace = c.Phase == Phase.Peace;
        switch (w[0])
        {
            case "help": Out(peace ? PeaceHelp : WarHelp); break;
            case "quit": return false;
            case "shop": Shop(); break;
            case "fleet": Fleet(); break;
            case "status": Status(); break;
            case "enemy": Enemy(); break;
            case "map": Map(); break;
            case "suppliers":
                foreach (var s in Suppliers.All)
                    Out($"  {s,-13}{Mood(c.Human.RelationWith(s))}{(c.Human.SparesCut.Contains(s) ? "  (spare parts stopped)" : "")}");
                break;
            case "buy":
            {
                var item = ShopList()[int.Parse(w[1]) - 1];
                int count = w.Length > 2 ? int.Parse(w[2]) : 1;
                for (int i = 0; i < count; i++)
                {
                    var why = c.Buy(c.Human, item);
                    if (why != null) { Out(why); break; }
                    Out($"Ordered: {item.Name}, {Campaign.Money(item.Price)}, paid {Campaign.Money(Campaign.FirstPayment(item))} a month over {item.BuildMonths} months, ready then.");
                }
                break;
            }
            case "used":
                if (c.Offers.Count == 0) { Out("No used ships are offered at the moment. Suppliers make offers each January."); break; }
                foreach (var o in c.Offers.OrderBy(o => o.Item.Supplier).ThenBy(o => o.Item.Kind))
                    Out("  " + Describe(c.TermsFor(c.Human, o)) + (c.Human.WillSell(o.Item) ? "" : "  REFUSES"));
                break;
            case "buyused":
            {
                int id = int.Parse(w[1]);
                var offer = c.Offers.FirstOrDefault(o => o.Id == id);
                var terms = offer == null ? null : c.TermsFor(c.Human, offer);
                var why = c.BuyUsed(c.Human, id);
                Out(why ?? $"Bought: {terms.Item.Name}, {terms.AgeYears:0} years old. It arrives in {Months(terms.DeliveryMonths)}, due for a refit.");
                break;
            }
            case "name":
            {
                // "name <id> <name>": renames one of your ships.
                var ship = Find(w[1]);
                Out(c.Rename(ship, string.Join(" ", w.Skip(2))) ?? $"Renamed {ship.ShipName}.");
                break;
            }
            case "crew":
            {
                var unit = Find(w[1]);
                var why = c.SetCrew(c.Human, unit, w[2] switch { "full" => Crew.Full, "reduced" => Crew.Reduced, "reserve" => Crew.Reserve, _ => throw new FormatException() });
                if (why != null) { Out(why); break; }
                Out($"{unit.Name}: {unit.Crew.ToString().ToLower()} crew. Running cost {Campaign.Money(unit.RunningCostPerYear)} a year.");
                break;
            }
            case "station":
            case "move":
            {
                int zone = Zone(w[2]);
                var units = w[1] == "all" ? c.Human.Afloat.Where(u => u.Item.IsSurface).ToList() : new List<Unit> { Find(w[1]) };
                foreach (var u in units)
                {
                    var why = c.Station(u, zone);
                    Out(why ?? $"{u.Name}: ordered to {c.Theatre.Zones[zone]}.");
                }
                break;
            }
            case "goto":
            {
                if (c.Theatre.Place == null) { Out("This map has no latitudes. Use move."); break; }
                var units = Many(w[1]);
                double lat = double.Parse(w[2], System.Globalization.CultureInfo.InvariantCulture), lon = double.Parse(w[3], System.Globalization.CultureInfo.InvariantCulture);
                var (x, y) = c.Theatre.KmOf(lat, lon);
                int zone = c.Theatre.AreaAt(x, y);
                foreach (var u in units)
                {
                    var why = c.Station(u, zone, x, y);
                    Out(why ?? $"{u.Name}: ordered to {lat:0.00}, {lon:0.00}, in {c.Theatre.Zones[zone]}.");
                }
                break;
            }
            case "form":
            {
                var units = Many(w[1]);
                var why = c.FormGroup(units, string.Join(" ", w.Skip(2)), out int id);
                Out(why ?? $"Group {id}, {c.Human.GroupNames[id]}: {units.Count} ships.");
                break;
            }
            case "join":
            {
                int id = int.Parse(w[1]);
                var units = Many(w[2]);
                Out(c.JoinGroup(id, units) ?? $"{units.Count} joining {c.Human.GroupNames[id]}.");
                break;
            }
            case "merge":
            {
                int from = int.Parse(w[1]), into = int.Parse(w[2]);
                Out(c.MergeGroups(from, into) ?? $"Merged into {c.Human.GroupNames[into]}.");
                break;
            }
            case "detach":
            case "leave":
            {
                var units = Many(w[1]);
                var why = c.Detach(units, out int id);
                Out(why ?? $"Group {id}, {c.Human.GroupNames[id]}: {units.Count} ships, holding.");
                break;
            }
            case "disband":
                Out(c.Disband(int.Parse(w[1])) ?? "Group disbanded. Its ships hold where they are.");
                break;
            case "standing":
            {
                // "standing <units> hold|port", "patrol <x km> <y km> <radius km>", "escort <units>", "cover <site> [km]", or
                // "limits <fuel> <strength> <weapons>", as percentages or "-" for the fleet's: what ships do in a time jump.
                // "standing all limits" sets the fleet's.
                double Share(string t) => t == "-" ? double.NaN : Num(t) / 100;
                if (w[1] == "all")
                {
                    if (w[2] != "limits") throw new FormatException();
                    c.LimitFleet(Num(w[3]) / 100, Num(w[4]) / 100, Num(w[5]) / 100);
                    Out("XO orders set.");
                    break;
                }
                var units = Many(w[1]);
                var why = w[2] switch
                {
                    "hold" => c.GiveStanding(units, StandingTask.Hold),
                    "port" => c.GiveStanding(units, StandingTask.Port),
                    "patrol" => c.GiveStanding(units, StandingTask.Patrol, Num(w[3]), Num(w[4]), Num(w[5])),
                    "escort" => c.GiveStanding(units, StandingTask.Escort, escort: Many(w[3])),
                    "cover" => c.GiveCover(units, int.Parse(w[3]), w.Length > 4 ? Num(w[4]) : double.NaN),
                    "limits" => c.LimitStanding(units, Share(w[3]), Share(w[4]), Share(w[5])),
                    _ => throw new FormatException(),
                };
                Out(why ?? "XO orders set.");
                break;
            }
            case "hold":
                foreach (var u in Many(w[1])) Out(c.Hold(u) ?? $"{u.Name}: holding in {c.Theatre.Zones[u.Zone]}.");
                break;
            case "home":
                foreach (var u in Many(w[1])) Out(c.ReturnToBase(u) ?? $"{u.Name}: returning to {c.Theatre.Zones[u.Destination]}.");
                break;
            case "via":
            {
                var units = Many(w[1]);
                int zone = Zone(w[2]);
                double x = double.NaN, y = double.NaN;
                if (w.Length > 4 && c.Theatre.Place != null)
                {
                    (x, y) = c.Theatre.KmOf(double.Parse(w[3], System.Globalization.CultureInfo.InvariantCulture), double.Parse(w[4], System.Globalization.CultureInfo.InvariantCulture));
                    zone = c.Theatre.AreaAt(x, y);
                }
                foreach (var u in units) Out(c.AddStop(u, zone, x, y) ?? $"{u.Name}: stop added in {c.Theatre.Zones[zone]}.");
                break;
            }
            case "zone":
            {
                switch (w[1])
                {
                    case "new":
                    {
                        var type = w[2] switch { "cap" => ZoneType.CombatAirPatrol, "patrol" => ZoneType.MaritimePatrol, "asuw" => ZoneType.AntiSurface, "mines" => ZoneType.Minefield, _ => throw new FormatException() };
                        var why = c.NewZone(type, Sectors(w[3]), string.Join(" ", w.Skip(4)), out int id);
                        Out(why ?? $"Patrol zone {id}, {c.ZoneById(id).Name}.");
                        break;
                    }
                    case "sectors":
                        Out(c.SetZoneSectors(int.Parse(w[2]), Sectors(w[3])) ?? "Patrol zone changed.");
                        break;
                    case "rename":
                    {
                        var z = c.ZoneById(int.Parse(w[2]));
                        string name = string.Join(" ", w.Skip(3));
                        if (z == null || name.Length == 0) { Out("No such patrol zone."); break; }
                        z.Name = name;
                        Out($"Patrol zone {z.Id} is now {name}.");
                        break;
                    }
                    case "delete":
                        Out(c.DeleteZone(int.Parse(w[2])) ?? "Patrol zone deleted.");
                        break;
                    case "parent":
                        Out(c.SetZoneParent(int.Parse(w[2]), int.Parse(w[3])) ?? "Patrol zone changed.");
                        break;
                    default: throw new FormatException();
                }
                break;
            }
            case "zones":
                if (c.Human.PatrolZones.Count == 0) { Out("You have no patrol zones."); break; }
                foreach (var z in c.Human.PatrolZones)
                    Out($"  {z.Id,3} {z.Name}: {z.Type}, {string.Join(", ", c.SectorsOf(z).Select(a => c.Theatre.Zones[a]))}"
                        + (z.Parent > 0 && c.Human.GroupNames.ContainsKey(z.Parent) ? $", following {c.Human.GroupNames[z.Parent]}" : "")
                        + $". Assigned: {Count(c.Human.Afloat.Where(u => u.PatrolZone == z.Id).ToList())}.");
                break;
            case "assign":
            {
                var units = Many(w[1]);
                int id = int.Parse(w[2]);
                foreach (var u in units) Out(c.Assign(u, id) ?? $"{u.Name}: assigned to {c.ZoneById(id).Name}.");
                break;
            }
            case "airstaff":
                foreach (var u in Many(w[1])) Out(c.HandToAirStaff(u) ?? $"{u.Name}: the Air Staff chooses its missions.");
                break;
            case "idle":
                foreach (var u in Many(w[1])) Out(c.StandDown(u) ?? $"{u.Name}: idle on the ground.");
                break;
            case "strike":
            {
                var why = c.StrikeNow(Many(w[1]), Zone(w[2]), out int sent);
                Out(why ?? $"{sent} aircraft strike {c.Theatre.Zones[Zone(w[2])]}.");
                break;
            }
            case "recall":
                Out(c.Recall(int.Parse(w[1])) ?? "The flight turns for home.");
                break;
            case "deliveries":
            {
                int n = 1;
                foreach (var o in c.Human.Orders)
                    Out($"  {n++,3} {o.Item.Name}, {Months(o.MonthsLeft)} left" + (o.UsedAgeYears >= 0 ? ", second-hand" : ""));
                break;
            }
            case "cancel":
            {
                int n = int.Parse(w[1]);
                var order = n >= 1 && n <= c.Human.Orders.Count ? c.Human.Orders[n - 1] : null;
                var why = order == null ? "No such order." : c.CancelOrder(order, out double refund);
                Out(why ?? $"Cancelled: {order.Item.Name}.");
                break;
            }
            case "rename":
            {
                int id = int.Parse(w[1]);
                string name = string.Join(" ", w.Skip(2));
                if (!c.Human.GroupNames.ContainsKey(id) || name.Length == 0) { Out("No such group."); break; }
                c.Human.GroupNames[id] = name;
                Out($"Group {id} is now {name}.");
                break;
            }
            case "send":
            {
                int id = int.Parse(w[1]), zone = Zone(w[2]);
                var units = c.Human.Afloat.Where(u => u.Group == id && !u.Joining).ToList();
                if (units.Count == 0) { Out("No such group."); break; }
                string refused = null;
                int sent = 0;
                foreach (var u in units)
                {
                    var why = c.Station(u, zone);
                    if (why == null) sent++;
                    else refused ??= why;
                }
                Out(sent > 0 ? $"{c.Human.GroupNames[id]}: {sent} of {units.Count} ordered to {c.Theatre.Zones[zone]}." + (refused != null ? " " + refused : "") : refused ?? "No orders given.");
                break;
            }
            case "groups":
                foreach (var (id, name, units) in c.Human.Groups)
                    Out($"  {id,3} {name}: {Count(units)}");
                break;
            case "site":
            {
                // site <unit> <lat>:<lon>: puts a shore site there, or moves it.
                var unit = Find(w[1]);
                var q = w[2].Split(':');
                var (x, y) = c.Theatre.KmOf(Num(q[0]), Num(q[1]));
                bool moving = unit != null && !unit.Unplaced;
                var why = c.PlaceSite(unit, x, y);
                double hours = why == null ? (unit.SettingUpUntil - c.NowMinutes) / 60 : 0;
                Out(why ?? (moving ? $"{unit.Name} packs up and moves. It is ready again in {hours:0.#} hours."
                                   : $"{unit.Name} sets up. It is ready in {hours:0.#} hours."));
                break;
            }
            case "defer":
            {
                var unit = Find(w[1]);
                bool defer = w.Length < 3 || w[2] != "off";
                Out(c.DeferRefit(unit, defer) ?? (defer ? $"{unit.Name}: refit put off. Its readiness falls while the refit is overdue." : $"{unit.Name}: refit allowed when due."));
                break;
            }
            case "retire":
            {
                var unit = Find(w[1]);
                Out(c.Retire(c.Human, unit) ?? $"{unit.Name}: retired.");
                break;
            }
            case "stock":
            {
                if (w.Length >= 3)
                {
                    var cls = w[1] switch { "ship" => WeaponClass.AntiShip, "air" => WeaponClass.AntiAir, "sub" => WeaponClass.AntiSub, _ => throw new FormatException() };
                    Out(c.OrderStock(c.Human, cls, double.Parse(w[2])) ?? $"Ordered. It arrives in {Tuning.StockDeliveryMonths} months.");
                }
                foreach (WeaponClass cls in Enum.GetValues(typeof(WeaponClass)))
                {
                    double reload = c.Human.Afloat.Sum(u => u.Item.LoadOf(cls) * u.Item.RoundPriceOf(cls));
                    double coming = c.Human.StockOrders.Where(o => o.Class == cls).Sum(o => o.Value);
                    Out($"  {cls,-9} in store {Campaign.Money(c.Human.StockOf(cls)),8}, on order {Campaign.Money(coming),8}. One full reload of your fleet costs {Campaign.Money(reload)}.");
                    foreach (var s in c.Human.Afloat.Where(u => u.Item.LoadOf(cls) > 0).Select(u => u.Item.Supplier).Distinct().OrderBy(s => s))
                        Out($"    {s,-13} in store {Campaign.Money(c.Human.StockOf(cls, s)),8}{(c.Human.WillSupply(s) ? "" : "  (will not send more)")}");
                }
                break;
            }
            case "budget":
                if (c.PlayAttacker) { Out("Your budget is fixed."); break; }
                Out(c.AskBudget(double.Parse(w[1]) / 100) ?? $"Budget {Campaign.Money(c.PlayerBudget)} a year. Support for the navy {c.Support:P0}.");
                break;
            case "weaponsfree":
                Out(c.LiftLimits() ?? "Your forces may now attack anywhere.");
                break;
            case "rung":
            {
                int rung = int.Parse(w[1]);
                Out(c.SetRung(rung) ?? $"Rung {rung}: {Campaign.RungNames[rung]}.");
                break;
            }
            case "sites": Sites(); break;
            case "warnings": Warnings(); break;
            case "raid":
            {
                // Aircraft strike the site now; ships sail to a point within range of it.
                var raiders = Many(w[1]);
                var planes = raiders.Where(u => u.Item.IsAircraft).ToList();
                if (planes.Count > 0) Out(c.StrikeSiteNow(planes, int.Parse(w[2]), out int sent) ?? $"{sent} aircraft strike the site.");
                if (planes.Count < raiders.Count)
                    Out(c.RaidSite(raiders.Except(planes).ToList(), int.Parse(w[2])) ?? "Raid ordered. The ships sail to a point within range.");
                break;
            }
            case "deterrence": Deterrence(); break;
            case "repair":
                Out(c.SetRepairOrder(w.Skip(1).Select(int.Parse)) ?? "Repair order set.");
                break;
            case "sitehealth":
            {
                // Written by the mod as the tactical view reports damage to a site: sitehealth <id> <health from 0 to 1>
                // [human|computer|unknown, the side whose weapon hit it] [the model's destroyed parts, by comma].
                var why = c.SetSiteHealth(int.Parse(w[1]), Num(w[2]), w.Length > 3 && w[3] != "unknown" ? w[3] : null,
                    w.Length > 4 ? w[4].Split(',', StringSplitOptions.RemoveEmptyEntries) : null);
                if (why != null) Out(why);
                break;
            }
            case "minefield":
            {
                var corners = w.Skip(2).Select(s => s.Split(':')).Select(q => c.Theatre.KmOf(
                    double.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture),
                    double.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture))).ToList();
                var why = c.NewMinefield(c.Human, corners, null, out int id);
                if (why != null) { Out(why); break; }
                Out($"{c.ZoneById(id).Name} marked.");
                if (w[1] != "-") foreach (var u in Many(w[1])) Out(c.Assign(u, id) ?? $"{u.Name}: lays mines in {c.ZoneById(id).Name}.");
                break;
            }
            case "declarefield":
                Out(c.DeclareMinefield(c.Human, int.Parse(w[1])) ?? "Minefield declared.");
                break;
            case "trade":
                foreach (var t in new[] { Trade.Through, Trade.Defender, Trade.Attacker })
                    Out(System.FormattableString.Invariant($"  {t,-9} {c.TradePerDay(t),7:0.0} a day   sails {c.SailingShareOf(t),4:P0}   declarations {c.StoppedShare(t),4:P0}   hits {c.Deterred[(int)t],4:P0}"));
                Out($"  Declared: you {c.ClosureBy(c.Human)}, enemy {c.ClosureBy(c.Computer)}. Trade income lost: you {c.TradeIncomeLost(c.Human):P0}, enemy {c.TradeIncomeLost(c.Computer):P0}.");
                break;
            case "blockade":
                Out(c.Declare(c.Human, Closure.Blockade) ?? "Blockade declared.");
                break;
            case "exclusion":
                Out(c.Declare(c.Human, Closure.Exclusion) ?? "Exclusion zone declared.");
                break;
            case "reservists":
                Out(c.RecallReservists(c.Human) ?? $"Reservists recalled. They report in {Tuning.ReservistDays} days.");
                break;
            case "conscripts":
                Out(c.CallUpConscripts(c.Human) ?? $"Conscription begins. The first conscripts finish basic training in {Tuning.ConscriptTrainingDays} days.");
                break;
            case "declare":
                { var refused = c.DeclareWar(); if (refused != null) Out(refused); }
                break;
            case "intel":
                c.Human.IntelLevel = Math.Clamp(int.Parse(w[1]), 0, 3);
                Out($"Intelligence level {c.Human.IntelLevel}: {Campaign.Money(c.Human.IntelLevel * Tuning.IntelCostPerLevel)} a year.");
                break;
            case "next":
            {
                int n = w.Length > 1 ? int.Parse(w[1]) : 1;
                if (c.Phase == Phase.Peace)
                {
                    for (int i = 0; i < n && c.Phase == Phase.Peace; i++)
                    {
                        c.AdvanceMonth();
                        if (c.Log.Count > shown) Flush();
                    }
                    Status();
                    break;
                }
                int day = c.WarDay + n;
                if (RunWhile(() => c.WarDay < day)) Status();
                break;
            }
            case "wait":
                if (RunOn(int.Parse(w[1]))) Status();
                break;
            case "clock":
                // The map's clock: runs the war on as game time passes, without a status line each time.
                RunOn(int.Parse(w[1]));
                break;
            case "fly":
            {
                // Older saves: "auto" hands aircraft to the Air Staff; a strike flies now. Patrols and guards are patrol zones now.
                var planes = Many(w[1]);
                if (w[2] == "auto") foreach (var u in planes) Out(c.HandToAirStaff(u) ?? $"{u.Name}: the Air Staff chooses its missions.");
                else if (w[2] == "strike") Out(c.StrikeNow(planes, Zone(w[3]), out int sent) ?? $"{sent} aircraft strike.");
                else Out("Patrols and guards are flown from patrol zones. Use zone and assign.");
                break;
            }
            case "flights":
                if (c.Flights.Count(f => f.Side == c.Human) == 0) { Out("None of your aircraft are in the air."); break; }
                foreach (var f in c.Flights.Where(f => f.Side == c.Human))
                    Out($"  {Count(f.Planes)}: {Doing(f)}, now over {c.Theatre.Zones[f.Zone]}.");
                break;
            case "commission":
            {
                // The starting navy, once, before the first day: item key:count for each choice, none for an empty navy.
                var choices = w.Skip(1).Select(t => t.Split(':')).Select(p => (c.Catalogue.FirstOrDefault(i => i.Key == p[0]), int.Parse(p[1]))).ToList();
                if (choices.Any(x => x.Item1 == null)) { Out("No such item."); break; }
                Out(c.Commission(choices) ?? "Your navy is commissioned.");
                break;
            }
            case "tactical":
            {
                // Written by the mod. "tactical begin <battle>" as the tactical view opens, 0 for no battle; "tactical step"
                // and each ship's id:x km:y km there, every ten minutes of its time; "tactical cancel" if it fails to open.
                switch (w[1])
                {
                    case "open":
                        // Typed, or the map's TACTICAL VIEW button.
                        if (!c.AtWar) { Out("The tactical view opens only in war."); break; }
                        if (FightRequested == null) { Out("The tactical view opens only from the game."); break; }
                        FightRequested(0);
                        break;
                    case "forces":
                        // The human's formations in the game, as ids with commas, each formation's leader first.
                        c.TakeFormations(w.Skip(2).Select(t => t.Split(',').Select(int.Parse).ToList()).ToList());
                        break;
                    case "begin":
                        c.BeginTactical(int.Parse(w[2]));
                        break;
                    case "cancel":
                        c.EndTactical();
                        break;
                    case "shallow":
                        // Berth and anchorage slots the game's terrain puts on land or in shallow water, as lat:lon.
                        c.Theatre.DropShallowSlots(w.Skip(2).Select(t => t.Split(':')).Select(p => (Num(p[0]), Num(p[1]))).ToList());
                        break;
                    case "steps":
                        // Several steps with no positions, as one line, so a long quiet spell keeps the save short.
                        for (int i = int.Parse(w[2]); i > 0; i--) Retasked = c.TacticalStep(Array.Empty<(int, double, double)>());
                        break;
                    case "lost":
                        // Units sunk, destroyed or shot down in the tactical view, by id, with commas.
                        c.TacticalLost(w[2].Split(',').Select(int.Parse));
                        break;
                    case "state":
                        // Damage and rounds left of units in the tactical view, as id:damage share:rounds left share, then
                        // the share left of those against ships, aircraft and submarines. Older saves have only the first.
                        c.TacticalState(w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]),
                            double.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture),
                            Enumerable.Range(0, 3).Select(k => Num(p.Length > 5 ? p[3 + k] : p[2])).ToArray())).ToList());
                        break;
                    case "chaff":
                        c.TacticalChaff(w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]), Num(p[1]))));
                        break;
                    case "dc":
                        c.TacticalDc(int.Parse(w[2]), w.Skip(3).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]), Num(p[1]), Num(p[2]))));
                        break;
                    case "subs":
                        c.TacticalSubsystems(w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]), int.Parse(p[1]))));
                        break;
                    case "merchanthit":
                        // Merchant ships hit in the game by one side's forces: "human" or "computer", whose trade they
                        // were (through, defender, attacker or intruder), then how many.
                        c.MerchantHit(w[2] == "human" ? c.Human : c.Computer, (Trade)Enum.Parse(typeof(Trade), w[3], true), int.Parse(w[4]));
                        break;
                    case "distress":
                        // A distress call placed in the game: its number, x km, y km and the vessel's name, or "none".
                        if (w[3] == "none") c.DistressPlaced(int.Parse(w[2]), 0, 0, null);
                        else c.DistressPlaced(int.Parse(w[2]), Num(w[3]), Num(w[4]), string.Join(" ", w.Skip(5)));
                        break;
                    case "rescued":
                        // People the human's ships picked up from a distress call's rafts, then how many are still in them.
                        c.Rescued(int.Parse(w[2]), int.Parse(w[3]), int.Parse(w[4]));
                        break;
                    case "probe":
                        // An attacker's warship in the defender's waters: "in" with x km and y km, or "out".
                        if (w[3] == "in") c.ProbeIn(int.Parse(w[2]), Num(w[4]), Num(w[5]));
                        else c.ProbeOut(int.Parse(w[2]));
                        break;
                    case "challenged":
                        // The probing ship's id, then the id of the defender's ship that challenged it.
                        c.Challenged(int.Parse(w[2]), int.Parse(w[3]));
                        break;
                    case "incident":
                        // The human's ship and the computer's ship that passed within 500 yards.
                        c.Incident(int.Parse(w[2]), int.Parse(w[3]));
                        break;
                    case "shadow":
                        // Minutes the human's forces held a live track on rival warships, as id:minutes.
                        c.Shadowed(w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]), Num(p[1]))).ToList());
                        break;
                    case "seen":
                        // The human's units the computer's side tracks in the game, by id, with commas.
                        c.TacticalSeen(w.Length > 2 ? w[2].Split(',').Select(int.Parse) : Enumerable.Empty<int>());
                        break;
                    case "watched":
                        // In a watched campaign, the computer's units the human's side tracks in the game, by id, with commas.
                        c.TacticalSeenByHuman(w.Length > 2 ? w[2].Split(',').Select(int.Parse) : Enumerable.Empty<int>());
                        break;
                    case "airground":
                        if (w.Length > 2) c.TacticalAirGround(w[2].Split(',').Select(int.Parse));
                        break;
                    case "jump":
                    {
                        // Time jumped from the game: the minutes, then each ship's id:x km:y km, and for a ship with orders
                        // there, :x km:y km of their end, then :its speed ordered in knots, and :x;y km of each waypoint
                        // before the end, in order, joined by ";".
                        // Then each aircraft in the air there: a, its side (1 the human's, 2 the computer's), then
                        // :type:x km:y km:x km:y km of where it is going, or NaN:NaN, :its share of fuel left, :its
                        // loadout's name, escaped as in a URL, :its sensor and weapons settings, as AirJump codes them,
                        // :its damage as the game counts it, :the mod's number for it, :1 if ordered home, and :x;y km of
                        // each waypoint before where it is going, in order. All after the share of fuel may be left out.
                        static double D(string t) => double.Parse(t, System.Globalization.CultureInfo.InvariantCulture);
                        static List<(double x, double y)> Points(string t)
                        {
                            var p = t.Split(';', StringSplitOptions.RemoveEmptyEntries);
                            return Enumerable.Range(0, p.Length / 2).Select(i => (D(p[2 * i]), D(p[2 * i + 1]))).ToList();
                        }
                        var ships = w.Skip(3).Where(t => !t.StartsWith("a") && !t.StartsWith("dc") && !t.StartsWith("sub")).Select(t => t.Split(':')).Select(p =>
                        {
                            var s = new ShipInGame { Id = int.Parse(p[0]), X = D(p[1]), Y = D(p[2]) };
                            if (p.Length > 4 && !double.IsNaN(D(p[3])))
                            {
                                if (p.Length > 6) s.Route.AddRange(Points(p[6]));
                                s.Route.Add((D(p[3]), D(p[4])));
                            }
                            if (p.Length > 5) s.Knots = D(p[5]);
                            return s;
                        }).ToList();
                        var shipsById = ships.ToDictionary(s => s.Id);
                        foreach (var t in w.Skip(3).Where(t => t.StartsWith("dc")))
                        {
                            var p = t.Substring(2).Split(':');
                            if (p.Length >= 3 && shipsById.TryGetValue(int.Parse(p[0]), out var s))
                            {
                                s.Fire = D(p[1]);
                                s.FloodRate = D(p[2]);
                            }
                        }
                        foreach (var t in w.Skip(3).Where(t => t.StartsWith("sub")))
                        {
                            var p = t.Substring(3).Split(':');
                            if (p.Length >= 3 && shipsById.TryGetValue(int.Parse(p[0]), out var s))
                            {
                                s.BatteryPct = D(p[1]);
                                s.Snorkeling = p[2] == "1";
                            }
                        }
                        var air = w.Skip(3).Where(t => t.StartsWith("a") && !t.StartsWith("ah") && !t.StartsWith("aa")).Select(t => t.Substring(1).Split(':')).Select(p =>
                        {
                            var a = new AircraftInGame
                            {
                                Side = int.Parse(p[0]), Type = p[1], X = D(p[2]), Y = D(p[3]), Fuel = D(p[6]),
                                Loadout = p.Length > 7 && p[7].Length > 0 ? Uri.UnescapeDataString(p[7]) : null,
                                Settings = p.Length > 8 && p[8].Length > 0 ? p[8] : null,
                                Damage = p.Length > 9 ? D(p[9]) : 0.0,
                                Ref = p.Length > 10 ? int.Parse(p[10]) : -1,
                                Homeward = p.Length > 11 && p[11] == "1",
                            };
                            if (p.Length > 12) a.Route.AddRange(Points(p[12]));
                            if (!double.IsNaN(D(p[4])) && !double.IsNaN(D(p[5]))) a.Route.Add((D(p[4]), D(p[5])));
                            return a;
                        }).ToList();
                        var airByRef = air.Where(a => a.Ref >= 0).ToDictionary(a => a.Ref);
                        foreach (var t in w.Skip(3).Where(t => t.StartsWith("ah")))
                        {
                            var p = t.Substring(2).Split(':');
                            if (p.Length >= 2 && airByRef.TryGetValue(int.Parse(p[0]), out var a)) a.HomeId = int.Parse(p[1]);
                        }
                        foreach (var t in w.Skip(3).Where(t => t.StartsWith("aa")))
                        {
                            var p = t.Substring(2).Split(':');
                            if (p.Length >= 4 && airByRef.TryGetValue(int.Parse(p[0]), out var a))
                            {
                                a.AnchorUnitId = int.Parse(p[1]);
                                a.AnchorDx = D(p[2]);
                                a.AnchorDy = D(p[3]);
                            }
                        }
                        Jumped = c.Jump(int.Parse(w[2]), ships, air);
                        Retasked = new List<Unit>();
                        if (c.LastJump != null && FightRequested == null) JumpSummary(c.LastJump);
                        break;
                    }
                    case "skip":
                        // From saves made before time jumps: the rest of a month of peace skipped, with each ship's
                        // id:x km:y km at the end of its orders.
                        Retasked = c.SkipMonth(w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]),
                            double.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture),
                            double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture))).ToList());
                        break;
                    case "follow":
                        // Written by the mod: the human's ships with standing orders and no waypoints left in the game,
                        // each id:x km:y km, so their forces follow their sheets at once.
                        Retasked = c.FollowLive(w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]),
                            double.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture),
                            double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture))).ToList());
                        break;
                    case "react":
                        // Written by the mod between steps, when there is news: what each side run by the computer tracks, as
                        // side (1 the human's, 2 the computer's):id of the enemy unit:x km:y km.
                        Retasked = c.TacticalReact(w.Skip(2).Select(t => t.Split(':')).Select(p => (p[0] == "2", int.Parse(p[1]), Num(p[2]), Num(p[3]))).ToList());
                        break;
                    case "step":
                        var at = w.Skip(2).Select(t => t.Split(':')).Select(p => (int.Parse(p[0]),
                            double.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture),
                            double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture)));
                        Retasked = c.TacticalStep(at.ToList());
                        break;
                    default: throw new FormatException();
                }
                break;
            }
            case "result":
            {
                // Written by the mod after the tactical view: the battle's number, then for each unit
                // id:sunk:damage:rounds left share:missiles fired:x km:y km:flew:order x km:order y km:fuel. All after
                // missiles fired may be left out, and "-" stands for no position, no new order, or an aircraft on the ground.
                // "t" and the game minutes the tactical view ran may follow the battle's number.
                int minutes = w.Length > 2 && w[2].StartsWith("t") ? int.Parse(w[2].Substring(1)) : 0;
                var outcomes = w.Skip(minutes > 0 || (w.Length > 2 && w[2].StartsWith("t")) ? 3 : 2).Select(Outcome).ToList();
                c.ApplyBattle(int.Parse(w[1]), outcomes, minutes);
                Flush();
                Status();
                break;
            }
            default: Out("I didn't understand that. Type help."); break;
        }
        return true;
    }

    static double Num(string t) => double.Parse(t, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>The shop in the order "buy" numbers it, from 1: what can be bought during the campaign.</summary>
    public List<Item> ShopList() => c.Catalogue.Where(i => !i.IsFixedSite && i.ForSale).OrderBy(i => i.Kind).ThenBy(i => i.Price).ToList();

    void Shop()
    {
        Out($"{"",4}{"item",-30}{"price",9}{"a year",9}{"crew",6}{"months",8}{"anti-ship",11}{"anti-air",10}  supplier");
        int n = 1;
        foreach (var i in ShopList())
        {
            string guess = i.Guessed.Count > 0 ? "  (guessed: " + string.Join(", ", i.Guessed) + ")" : "";
            string refuse = c.Human.WillSell(i) ? "" : "  REFUSES";
            Out($"{n++,3} {i.Name,-30}{Campaign.Money(i.Price),9}{Campaign.Money(i.RunningCostAt(c.Human.PayLevel, 0)),9}{i.Crew,6}{(i.CanOrder ? i.BuildMonths.ToString() : "none"),8}{i.LoadOf(WeaponClass.AntiShip),11}{i.LoadOf(WeaponClass.AntiAir),10}  {i.Supplier}{refuse}{guess}");
        }
    }

    void Fleet()
    {
        foreach (var u in c.Human.Afloat.OrderBy(u => u.Id))
            Out($"  {u.Id,3} {(u.ShipName != null ? u.ShipName + ", " : "") + u.Item.Name,-44} {c.Theatre.Zones[u.Zone],-13}"
                              + (u.Flight != null ? $"  in the air, {Doing(u.Flight)}" : "")
                              + (u.PatrolZone > 0 && c.ZoneById(u.PatrolZone) != null ? $"  in {c.ZoneById(u.PatrolZone).Name}" : u.Item.IsAircraft ? (u.AirStaff ? "  Air Staff" : "  idle") : "")
                              + (u.Joining ? "  joining its group" : "")
                              + (u.Destination != u.Zone && !u.Item.IsAircraft ? $"  bound for {c.Theatre.Zones[u.Destination]}" : "")
                              + $"  readiness {u.Readiness:P0}  {(u.Crew == Crew.None ? "no crew, laid up" : u.Crew.ToString().ToLower() + " crew")}"
                              + $"  age {u.AgeYears:0}"
                              + (u.InRefit ? $"  in refit for {(u.RefitUntilDay - c.Today) / 30 + 1} more months"
                                 : u.OverdueYears > 0 ? $"  refit overdue {u.OverdueYears * 12:0} months" : "")
                              + (c.Phase != Phase.Peace && !u.Item.IsAircraft && !double.IsNaN(Campaign.FuelShare(u)) ? $"  fuel {Campaign.FuelShare(u):P0} ({string.Join(", ", Campaign.FuelLasts(u))})" : "")
                              + (u.Damage > 0 ? $"  damaged {u.Damage / u.HitPoints:P0}" : "")
                              + (u.Item.LoadOf(WeaponClass.AntiShip) > 0 ? $"  missiles {u.RoundsOf(WeaponClass.AntiShip)}/{u.Item.LoadOf(WeaponClass.AntiShip)}" : ""));
        foreach (var o in c.Human.Orders)
            Out((o.UsedAgeYears >= 0 ? $"      bought used: {o.Item.Name}, arrives in {Months(o.MonthsLeft)}" : $"      on order: {o.Item.Name}, {o.MonthsLeft} months of building left")
                              + (c.Human.Orders.TakeWhile(x => x != o).Count(x => x.Item.Supplier == o.Item.Supplier && (x.Item.IsSurface || x.Item.IsSubmarine)) >= Tuning.HullsBuildingPerSupplier
                                 && (o.Item.IsSurface || o.Item.IsSubmarine) ? ", waiting for a free building berth" : ""));
        if (c.Human.MinesInStock > 0)
        {
            var sectors = c.MineSectors(c.Human);
            Out($"      {c.Human.MinesInStock} mines in store" + (sectors.Count > 0 ? $", to be laid in {string.Join(", ", sectors.Select(a => c.Theatre.Zones[a]))} once war starts" : ", with no minefield zone to lay them in"));
        }
    }

    void Enemy()
    {
        Out($"Your intelligence (level {c.Human.IntelLevel}) says {c.Foe(false)} has:");
        foreach (var (kind, (low, high)) in c.EnemyEstimate.OrderBy(e => e.Key))
            Out(low == high ? $"  {low} {kind}s" : $"  {low} to {high} {kind}s");
    }

    void Map()
    {
        for (int z = 0; z < c.Theatre.Zones.Length; z++)
        {
            int ours = c.Human.Afloat.Count(u => u.Zone == z), theirs = c.Computer.Afloat.Count(u => u.Zone == z && !u.Item.IsSubmarine);
            int mines = (int)Math.Round(Campaign.FieldsOf(c.Human).Where(f => f.Sectors.Contains(z)).Sum(f => f.Mines));
            Out($"  {z + 1}. {c.Theatre.Zones[z],-13} yours {ours,3}   enemy seen {theirs,3}" + (mines > 0 ? $"   mines {mines}" : "")
                              + (z == c.Theatre.Objective ? (c.PlayAttacker ? "   <- your objective" : "   <- the enemy's objective") : "")
                              + (c.Phase != Phase.Peace && c.Controls.TryGetValue(z, out var ctl) ? $"   control: {ctl.ToString().ToLower()}" : ""));
        }
    }

    void Status()
    {
        line.Append($"{c.When}. Money {Campaign.Money(c.Human.Treasury)}. Fleet worth {Campaign.Money(c.Human.FleetValue)}, running cost {Campaign.Money(c.Human.Afloat.Sum(u => u.RunningCostPerYear))} a year, payments on orders and credit {Campaign.Money(Campaign.PaymentsPerYear(c.Human))} over the next year. People free {Math.Max(0, Campaign.Spare(c.Human)):N0} of {c.Human.Trained:N0}, {c.Human.Intake:N0} trained a year. Budget {Campaign.Money(c.HumanBudget)} a year; " + (c.PlayAttacker ? $"will to fight {c.Will:P0}." : $"support for the navy {c.Support:P0}."));
        if (c.Phase == Phase.War) line.Append($" Enemy lost {Campaign.Money(c.Computer.ValueLost)}; you lost {Campaign.Money(c.Human.ValueLost)}.");
        if (c.Phase == Phase.Ceasefire) line.Append($" Ceasefire: {c.CeasefireDaysLeft} days left.");
        if (c.AtWar) line.Append($" Rungs: you {c.RungOf(c.Human)}, enemy {c.RungOf(c.Computer)}.");
        if (c.Sites.Count > 0) line.Append($" Site income: you {c.SiteIncomeShare(c.Human):P0}, enemy {c.SiteIncomeShareSeen(c.Computer):P0}.");
        Out(line.ToString()); line.Clear();
    }

    /// <summary>Both sides' national sites: id, kind, rung, health, value and repair order, and each side's income share.</summary>
    void Sites()
    {
        if (c.Sites.Count == 0) { Out("This map has no national sites."); return; }
        foreach (var side in new[] { c.Human, c.Computer })
        {
            var queue = c.RepairQueue(side);
            Out($"{(side == c.Human ? "Yours" : "The enemy's")}: income share {c.SiteIncomeShareSeen(side):P0}, rung {c.RungOf(side)}, value lost {Campaign.Money(c.SiteValueLostSeen(side))}.");
            foreach (var s in c.SitesOf(side))
            {
                int place = queue.IndexOf(s);
                var (low, guess, high) = c.HealthSeen(s);
                string health = side == c.Human || low == high ? $"{guess,4:P0}" : $"{guess,4:P0} ({low:P0} to {high:P0})";
                Out($"  {s.Id,3} {s.Name,-40} {s.Kind,-9} rung {s.Rung}  health {health}{(s.Destroyed ? " destroyed" : "")}"
                    + $"  value {Campaign.Money(s.Value),7}  income {s.Row.Income:P0}  will {s.Row.Will:P0}"
                    + (place >= 0 ? $"  repair #{place + 1}, {c.DaysToMendSeen(s):0} days" : ""));
            }
        }
    }

    /// <summary>In the terminal only: how a time jump ended, and what it noted at sites.</summary>
    void JumpSummary(JumpReport r)
    {
        Out($"Jump: {r.Minutes} of {r.AskedMinutes} min, stop {r.Stop}{(r.StopSite != null ? $" at {r.StopSite.Name}" : "")}{(r.StopUnit != null ? $", {r.StopUnit.Name}" : "")}.");
        foreach (var e in r.Events.Where(e => e.Site > 0))
            Out($"  +{e.Minute} min {e.Kind} {c.SiteById(e.Site)?.Name}" + (e.Kind == JumpEventKind.SiteWarning ? $", window {e.Value:0}-{e.Limit:0} h" : e.Kind == JumpEventKind.SiteHit ? $", health {e.Value:P0}" : ""));
        foreach (var (id, before) in r.SiteHealthBefore)
            if (r.SiteHealthAfter.TryGetValue(id, out double after) && Math.Abs(after - before) > 1e-9)
                Out($"  {c.SiteById(id).Name}: health {before:P0} to {after:P0}");
        Out($"  Your site income {r.IncomeShareBefore:P0} to {r.IncomeShareAfter:P0}.");
    }

    /// <summary>Intelligence's warnings of raids on the human's sites: those open, then the record of those past.</summary>
    void Warnings()
    {
        foreach (var w in c.Warnings)
            Out($"  {w.Id,3} {w.Site.Name,-40} {Math.Max(0, w.From - c.WarMinute) / 60}-{(w.Until - c.WarMinute) / 60} h  intelligence {w.IntelLevel}");
        var (past, cameTrue) = c.WarningRecord;
        Out($"Open {c.Warnings.Count}. Past {past}, {cameTrue} came true. Intelligence level {c.Human.IntelLevel}.");
    }

    /// <summary>The neighbour's sum before war in its parts, as the human's intelligence sees it.</summary>
    void Deterrence()
    {
        var (fleet, site, resolve) = c.DeterrenceSeen();
        string Range((double low, double guess, double high) r) => $"{Campaign.Money(r.guess)} ({Campaign.Money(r.low)} to {Campaign.Money(r.high)})";
        Out($"Fleet risk {Range(fleet)}. Site risk {Range(site)}. Resolve {Range(resolve)}.");
    }

    void Flush()
    {
        for (; shown < c.Log.Count; shown++) Out(c.Log[shown]);
    }

    void Summary()
    {
        if (c.PlayAttacker) Out($"\n{c.Foe(true)}'s doctrine was \"{c.Doctrine}\".");
        else
        {
            Out($"\n{c.Foe(true)}'s doctrine was \"{c.Doctrine}\", buying from {string.Join(", ", c.NeighbourBloc)}.");
            Out($"It was ready in year {c.EarliestWarMonth / 12 + 1}. You delayed the war by {c.DelayYears:0.0} years.");
        }
        Out($"The war lasted {c.WarDay} days with {c.Ceasefires} ceasefires.");
        Out($"Value sunk: enemy {Campaign.Money(c.Computer.ValueLost)}, yours {Campaign.Money(c.Human.ValueLost)}.");
        Out($"You spent {Campaign.Money(c.Human.SpentOnUnits)} on ships and batteries, {Campaign.Money(c.Human.SpentOnMissiles)} on missiles, and {Campaign.Money(c.Human.SpentOnRunning)} running them.");
        var (mine, theirs) = c.PlayAttacker ? (c.NeighbourLedger, c.PlayerLedger) : (c.PlayerLedger, c.NeighbourLedger);
        if (mine != null && c.Sites.Count > 0)
            Out($"Sites: your income share {mine.IncomeShare:P0}, rung {mine.Rung}, value lost {Campaign.Money(mine.SiteValueLost)}; enemy income share {theirs.IncomeShare:P0}, rung {theirs.Rung}, value lost {Campaign.Money(theirs.SiteValueLost)}.");
        if (c.Score is ScoreCard sc)
            Out($"Score {sc.Total:0}: delay {sc.DelayPoints:0}, exchange {sc.ExchangePoints:0}, money left {sc.MoneyPoints:0}, sites kept {sc.SitesPoints:0} ({sc.SitesKept:P0}).");
    }

    /// <summary>One used hull on offer, with its terms for the player.</summary>
    public static string Describe(Offer t) =>
        $"{t.Id,3} {t.Item.Name}, {t.AgeYears:0} years old, from {t.Item.Supplier}: "
        + (t.Credit ? $"{Campaign.Money(t.MonthlyPayment)} a month for {t.Payments / 12} years, {Campaign.Money(t.Price)} in all ({t.Discount:P0} off its worth at that age)"
                    : $"{Campaign.Money(t.Price)} ({t.Price / t.Item.Price:P0} of new)")
        + $". Arrives in {Months(t.DeliveryMonths)}" + (t.DeliveryMonths > Tuning.UsedHandoverMonths ? ", after your crew trains with the seller" : "")
        + $". Offer open {Months(t.MonthsLeft)} more.";

    public static string Months(int n) => n == 1 ? "1 month" : $"{n} months";

    /// <summary>Units given as numbers with commas, such as 3,5,8.</summary>
    List<Unit> Many(string ids) => ids.Split(',').Select(Find).Distinct().ToList();

    /// <summary>Zones given by number or name, with commas.</summary>
    List<int> Sectors(string text) => text.Split(',').Select(Zone).Distinct().ToList();

    Unit Find(string id) =>
        c.Human.Afloat.FirstOrDefault(u => u.Id == int.Parse(id)) ?? throw new FormatException();

    string Zones() => string.Join(", ", c.Theatre.Zones.Select((z, i) => $"{i + 1} {z}"));

    /// <summary>Reads one unit's outcome, as "result" lines write it.</summary>
    Unit OutcomeUnit(int id) => c.Player.Units.Concat(c.Neighbour.Units).FirstOrDefault(u => u.Id == id);

    UnitOutcome Outcome(string text)
    {
        var p = text.Split(':');
        int id = int.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture);
        double left = double.Parse(p[3], System.Globalization.CultureInfo.InvariantCulture);
        var o = new UnitOutcome
        {
            UnitId = id,
            Sunk = p[1] == "1",
            DamageShare = double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture),
            MissilesFired = int.Parse(p[4], System.Globalization.CultureInfo.InvariantCulture),
        };
        if (p.Length > 6 && p[5] != "-")
        {
            o.X = double.Parse(p[5], System.Globalization.CultureInfo.InvariantCulture);
            o.Y = double.Parse(p[6], System.Globalization.CultureInfo.InvariantCulture);
        }
        if (p.Length > 7) o.Flew = p[7] == "1";
        if (p.Length > 9 && p[8] != "-")
        {
            o.GoX = double.Parse(p[8], System.Globalization.CultureInfo.InvariantCulture);
            o.GoY = double.Parse(p[9], System.Globalization.CultureInfo.InvariantCulture);
        }
        if (p.Length > 10 && p[10] != "-") o.Fuel = double.Parse(p[10], System.Globalization.CultureInfo.InvariantCulture);
        var u = OutcomeUnit(id);
        if (u != null)
            foreach (WeaponClass cls in Enum.GetValues(typeof(WeaponClass)))
                o.Rounds[cls] = (int)Math.Round(c.BaseRoundsOf(u, cls) * Math.Min(1, left));
        return o;
    }

    /// <summary>One unit's outcome as a "result" line carries it.</summary>
    public static string Encode(UnitOutcome o, double roundsLeftShare) =>
        string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}:{1}:{2:0.###}:{3:0.###}:{4}:{5}:{6}:{7}:{8}:{9}:{10}", o.UnitId, o.Sunk ? 1 : 0, o.DamageShare,
            roundsLeftShare, o.MissilesFired, Km(o.X), Km(o.Y), o.Flew ? 1 : 0, Km(o.GoX), Km(o.GoY),
            double.IsNaN(o.Fuel) ? "-" : o.Fuel.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));

    static string Km(double km) => double.IsNaN(km) ? "-" : km.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    public static string Mood(double r) => r >= 0.7 ? "friendly" : r >= 0.3 ? "neutral" : r >= 0 ? "cool" : "hostile, will not sell";

    /// <summary>Runs the war on for some minutes. Returns false if the tactical view is open.</summary>
    bool RunOn(int minutes)
    {
        int until = c.WarMinute + minutes;
        return RunWhile(() => c.WarMinute < until);
    }

    /// <summary>Runs the war on while a test holds, showing what happens. Nothing fights. Returns false if the tactical
    /// view is open, whose time runs the clock.</summary>
    bool RunWhile(Func<bool> more)
    {
        if (c.InTactical)
        {
            Out("The tactical view is open. Its time runs the clock.");
            return false;
        }
        while (c.AtWar && more())
        {
            c.Step();
            if (c.Log.Count > shown) Flush();
        }
        return true;
    }

    /// <summary>The time of day a flight leaves its station, in minutes after midnight.</summary>
    int Until(Flight f) => ((c.MinuteOfDay + f.StationUntil - c.AirMinute) % Tuning.MinutesPerDay + Tuning.MinutesPerDay) % Tuning.MinutesPerDay;

    /// <summary>What a flight is doing, in a few words.</summary>
    string Doing(Flight f) =>
        $"{f.Mission.ToString().ToLower()} {(f.Mission == Mission.Strike ? "on" : "over")} {c.Theatre.Zones[f.Target]}, "
        + (f.Homeward ? "flying home" : f.OnStation ? $"on station until {Until(f) / 60:00}:{Until(f) % 60:00}" : "on the way out")
        + $", fuel {f.FuelLeft:P0}";

    /// <summary>A zone given by its number from 1, or by its name.</summary>
    int Zone(string text)
    {
        if (int.TryParse(text, out int n)) return n - 1 >= 0 && n - 1 < c.Theatre.Zones.Length ? n - 1 : throw new FormatException();
        int i = Array.FindIndex(c.Theatre.Zones, z => string.Equals(z, text, StringComparison.OrdinalIgnoreCase));
        return i >= 0 ? i : throw new FormatException();
    }

    public static string Count(List<Unit> units) => units.Count == 0 ? "nothing" :
        string.Join(", ", units.GroupBy(u => u.Item.Name).Select(g => g.Count() > 1 ? $"{g.Count()} {g.Key}" : g.Key));
}
