using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>A used ship or submarine a supplier offers from its own navy.</summary>
public class Offer
{
    public int Id;
    public Item Item;
    public double AgeYears;
    /// <summary>The price, in millions of today's dollars. On credit, the sum of every payment.</summary>
    public double Price;
    /// <summary>Paid in monthly instalments, rather than at once.</summary>
    public bool Credit;
    public double MonthlyPayment;
    public int Payments;
    /// <summary>Months from the deal to delivery, including any crew training with the seller.</summary>
    public int DeliveryMonths;
    /// <summary>Months left before the supplier withdraws the offer.</summary>
    public int MonthsLeft;
    /// <summary>The discount off the new price, for a sale on Soviet terms.</summary>
    public double Discount;
}

/// <summary>Credit still being paid off.</summary>
public class Debt
{
    public string Supplier;
    public double MonthlyPayment;
    public int PaymentsLeft;
}

/// <summary>
/// The second-hand market. Each year, suppliers offer some of their older hulls. Either side can buy them.
/// <list type="bullet">
/// <item>Western sellers price a hull by its condition, as the US did from 1982: its new cost times 5% to 50%
/// (tools/research/second-hand-west.md). Old US destroyers and landing ships sold for 1% to 5% of new.</item>
/// <item>The USSR charged the same list price for new and used ships, less a discount that depended on the buyer, on long
/// cheap credit: none off for India, about 25% for Indonesia, 48% to 63% for Egypt, Syria and Algeria, over 10 years at 2%
/// (tools/research/second-hand-east.md). China's terms were not found; China sells on the same terms here, a guess.</item>
/// <item>A ship arrives as it stands, with its refit due. In peace it goes into the usual year-long refit, or the buyer
/// puts the refit off and its readiness falls.</item>
/// <item>A crew new to a supplier's ships trains with the seller first: 6 to 18 months for the first Soviet crews.</item>
/// </list>
/// The market uses its own random numbers, so the rest of a campaign draws the same as without it.
/// </summary>
public partial class Campaign
{
    public readonly List<Offer> Offers = new List<Offer>();
    Random marketRng;
    int nextOfferId = 1;

    static bool OnSovietTerms(string supplier) => supplier == "USSR" || supplier == "China";

    static bool Hull(Item i) => i.IsSurface || i.IsSubmarine;

    /// <summary>A Western hull's price as a share of new, by age: 50% up to 10 years old, falling evenly to 5% at 25.
    /// The two ends are the US rule's range; the line between them is a guess.</summary>
    public static double ConditionShare(double ageYears) =>
        ageYears <= Tuning.UsedYoungYears ? Tuning.UsedYoungShare
        : ageYears >= Tuning.UsedOldYears ? Tuning.UsedOldShare
        : Tuning.UsedYoungShare + (Tuning.UsedOldShare - Tuning.UsedYoungShare) * (ageYears - Tuning.UsedYoungYears) / (Tuning.UsedOldYears - Tuning.UsedYoungYears);

    /// <summary>The Soviet discount for a buyer, from none for a supplier that likes it least to 60% for one that likes it most.
    /// The ends are the discounts found; tying them to how much the supplier likes the buyer is a guess.</summary>
    public static double SovietDiscount(double relation) =>
        Tuning.UsedMaxDiscount * Math.Clamp((relation - Tuning.RefuseBelow) / (1 - Tuning.RefuseBelow), 0, 1);

    /// <summary>At the end of each month of peace, offers age and lapse. New offers come for each January.</summary>
    void MarketMonth()
    {
        foreach (var o in Offers.ToList())
            if (--o.MonthsLeft <= 0) Offers.Remove(o);
        if ((Month + 1) % 12 == 0) NewOffers();
    }

    /// <summary>Whether a hull may be offered second-hand. Campaigns from before version 2 of the shop offer only hulls still built new.</summary>
    bool Offerable(Item i) => Scenario.Shop >= 2 ? i.SecondHand != "no" : i.CanOrder;

    /// <summary>A year's offers: up to a few hulls from each supplier. The USSR and China never sold a carrier in this era.</summary>
    void NewOffers()
    {
        marketRng ??= new Random(Seed ^ 0x5eed);
        foreach (var supplier in Sellers)
        {
            var hulls = Catalogue.Where(i => i.Supplier == supplier && Hull(i) && Offerable(i) && !(i.IsCarrier && OnSovietTerms(supplier))).ToList();
            // A hull no longer built new goes into the draw several times, so old ships come up more often.
            if (Scenario.Shop >= 2)
                hulls = hulls.SelectMany(i => Enumerable.Repeat(i, i.CanOrder || i.IsCarrier ? 1 : Tuning.UsedOldHullWeight)).ToList();
            if (hulls.Count == 0) continue;
            int count = marketRng.Next(Tuning.UsedOffersPerSupplierMax + 1);
            for (int n = 0; n < count; n++)
            {
                var item = hulls[marketRng.Next(hulls.Count)];
                double life = ServiceLifeYears(item);
                double age = Math.Round(Tuning.UsedMinAgeYears + marketRng.NextDouble() * Math.Max(0, life - Tuning.UsedMinLifeLeftYears - Tuning.UsedMinAgeYears));
                Offers.Add(new Offer { Id = nextOfferId++, Item = item, AgeYears = age, MonthsLeft = 12 });
            }
        }
    }

    /// <summary>An offer's terms for a buyer: the price, credit and delivery time.</summary>
    public Offer TermsFor(Side side, Offer o)
    {
        var t = new Offer { Id = o.Id, Item = o.Item, AgeYears = o.AgeYears, MonthsLeft = o.MonthsLeft };
        if (OnSovietTerms(o.Item.Supplier))
        {
            t.Discount = SovietDiscount(side.RelationWith(o.Item.Supplier));
            double principal = o.Item.Price * (1 - t.Discount);
            double r = Tuning.UsedCreditRate / 12;
            t.Payments = Tuning.UsedCreditYears * 12;
            t.MonthlyPayment = principal * r / (1 - Math.Pow(1 + r, -t.Payments));
            t.Price = t.MonthlyPayment * t.Payments;
            t.Credit = true;
        }
        else t.Price = o.Item.SecondHand == "price" ? o.Item.Price : o.Item.Price * ConditionShare(o.AgeYears);
        bool knows = side.Afloat.Any(u => u.Item.Supplier == o.Item.Supplier && Hull(u.Item))
                     || side.Orders.Any(x => x.Item.Supplier == o.Item.Supplier && Hull(x.Item));
        t.DeliveryMonths = Tuning.UsedHandoverMonths + (knows ? 0 : Tuning.UsedNewSupplierTrainingMonths);
        return t;
    }

    /// <summary>Why a side cannot buy a used hull now, or null if it can.</summary>
    public string WhyNotBuyUsed(Side side, int offerId)
    {
        var o = Offers.FirstOrDefault(x => x.Id == offerId);
        if (o == null) return "That offer has gone.";
        if (Phase == Phase.Over) return "The campaign is over.";
        if (!side.WillSell(o.Item)) return $"{o.Item.Supplier} refuses to sell to you.";
        var t = TermsFor(side, o);
        double now = t.Credit ? t.MonthlyPayment : t.Price;
        if (side.Treasury < now) return $"You have {Money(side.Treasury)}; it needs {Money(now)} now.";
        return null;
    }

    /// <summary>Buys a used hull. Returns why not, or null on success.</summary>
    public string BuyUsed(Side side, int offerId)
    {
        if (WhyNotBuyUsed(side, offerId) is string why) return why;
        var o = Offers.First(x => x.Id == offerId);
        var t = TermsFor(side, o);
        double now = t.Credit ? t.MonthlyPayment : t.Price;
        side.Treasury -= now;
        side.SpentOnUnits += now;
        if (t.Credit && t.Payments > 1)
            side.Debts.Add(new Debt { Supplier = o.Item.Supplier, MonthlyPayment = t.MonthlyPayment, PaymentsLeft = t.Payments - 1 });
        side.NoteBought(o.Item);
        side.Orders.Add(new Order { Item = o.Item, MonthsLeft = t.DeliveryMonths, UsedAgeYears = o.AgeYears, UsedPrice = t.Price });
        Offers.Remove(o);
        return null;
    }

    /// <summary>Monthly payments on credit. A supplier at odds with the buyer still collects.</summary>
    void PayDebts(Side side)
    {
        foreach (var d in side.Debts.ToList())
        {
            side.Treasury -= d.MonthlyPayment;
            side.SpentOnUnits += d.MonthlyPayment;
            if (--d.PaymentsLeft <= 0) side.Debts.Remove(d);
        }
    }

    /// <summary>The neighbour buys a used hull from its bloc when one is cheap for what it is: a chance each month.</summary>
    void NeighbourBuysUsed()
    {
        if (marketRng == null || marketRng.NextDouble() >= Tuning.NeighbourUsedChance) return;
        double reserve = Neighbour.BudgetPerYear * Tuning.NeighbourReserveShare;
        var best = Offers.Where(o => NeighbourBloc.Contains(o.Item.Supplier) && Neighbour.WillSell(o.Item)
                                     && (!o.Item.IsLanding || WantsLandingShips)
                                     && CanCrew(Neighbour, o.Item, 1))
            .Select(o => (o, t: TermsFor(Neighbour, o)))
            .Where(x => (x.t.Credit ? x.t.MonthlyPayment : x.t.Price) <= Neighbour.Treasury - reserve)
            .OrderBy(x => x.t.Price / x.o.Item.Price).FirstOrDefault();
        if (best.o == null) return;
        BuyUsed(Neighbour, best.o.Id);
    }
}
