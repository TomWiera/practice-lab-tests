using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Ticket Rush")]
public sealed class TicketRushPricingTests : SeleniumTestBase
{
    private static IEnumerable<TestCaseData> PromoCases =>
        TicketPromoCase.All.Select(promo => new TestCaseData(promo).SetArgDisplayNames(promo.Name));

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketGroupDiscountAndFee)]
    public void Fourth_ticket_turns_on_the_group_discount()
    {
        string[] seats = ["C7", "C8", "D5", "D6"];
        var prices = seats.Select(seat => TicketPricing.PriceOf(seat)).ToList();
        var rush = Step("Open Ticket Rush", () => Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery()));

        var threeTickets = Step("Hold three seats", () => rush.Hold(seats[..3]).Summary);
        var fourTickets = Step("Hold the fourth seat", () => rush.Hold(seats[3]).Summary);

        Assert.Multiple(() =>
        {
            Assert.That(threeTickets, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote(prices[..3]))), "three tickets");
            Assert.That(fourTickets, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote(prices))), "four tickets");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketHighDemandPrices)]
    public void Busy_sections_use_high_demand_prices()
    {
        var hooks = TicketRushHooks.Quiet with { Occupancy = 0.75 };
        var rush = Step("Open Ticket Rush with 75% of seats sold", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()));
        var seats = TicketRushVenue.Sections.Select(section => rush.FreeSeatsIn(section, 1).Single()).ToArray();

        Step("Hold one seat in every section", () => rush.Hold(seats));
        var prices = seats.Select(seat => TicketPricing.PriceOf(seat, highDemand: true)).ToList();

        Assert.Multiple(() =>
        {
            foreach (var (seat, price) in seats.Zip(prices))
            {
                Assert.That(rush.PriceOf(seat), Is.EqualTo(TicketPricing.Pln(price)), $"price of {seat}");
            }

            Assert.That(rush.Summary, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote(prices))), "summary");
        });
    }

    [TestCaseSource(nameof(PromoCases))]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketPromoCodes)]
    public void Promo_code_follows_its_rules(TicketPromoCase promo)
    {
        ArgumentNullException.ThrowIfNull(promo);
        var hooks = TicketRushHooks.Quiet with { Now = promo.Now };
        var rush = Step("Open Ticket Rush", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()).Hold([.. promo.Seats]));

        var message = Step($"Apply '{promo.Typed}'", () => rush.ApplyPromo(promo.Typed));
        var expected = TicketPricing.Quote(promo.Seats.Select(seat => TicketPricing.PriceOf(seat)).ToList(), promo.Accepted);

        Assert.Multiple(() =>
        {
            Assert.That(message, Is.EqualTo(promo.Message), "promo message");
            Assert.That(rush.Summary, Is.EqualTo(TicketSummary.Expected(expected, promo.Code)), "summary");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketEuroTotals)]
    public void Euro_total_is_converted_not_summed()
    {
        string[] seats = ["A1", "A2", "D1"];
        var prices = seats.Select(seat => TicketPricing.PriceOf(seat)).ToList();
        var quote = TicketPricing.Quote(prices);
        var sumOfLines = prices.Append(quote.Fee).Sum(TicketPricing.ToEuroCents);
        Assume.That(TicketPricing.ToEuroCents(quote.Total), Is.Not.EqualTo(sumOfLines), "these seats must round differently");

        var rush = Step("Hold three seats", () => Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery()).Hold(seats));
        Step("Switch to EUR", () => rush.ChooseCurrency(TicketCurrency.Eur));

        Assert.Multiple(() =>
        {
            foreach (var (seat, price) in seats.Zip(prices))
            {
                Assert.That(rush.PriceOf(seat), Is.EqualTo(TicketPricing.EuroFromPln(price)), $"price of {seat}");
            }

            Assert.That(rush.Summary, Is.EqualTo(TicketSummary.Expected(quote, currency: TicketCurrency.Eur)), "summary");
        });

        var payment = Step("Go to payment", () => rush.Continue().FillIn(TestData.TicketBuyer(seats)).GoToPayment());
        Assert.That(payment.Amount, Is.EqualTo(TicketPricing.EuroFromPln(quote.Total)), "amount to pay");
    }
}
