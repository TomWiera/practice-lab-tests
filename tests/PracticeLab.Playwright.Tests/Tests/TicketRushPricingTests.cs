using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Ticket Rush")]
public sealed class TicketRushPricingTests : PlaywrightTestBase
{
    private static IEnumerable<TestCaseData> PromoCases =>
        TicketPromoCase.All.Select(promo => new TestCaseData(promo).SetArgDisplayNames(promo.Name));

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketGroupDiscountAndFee)]
    public async Task Fourth_ticket_turns_on_the_group_discount()
    {
        string[] seats = ["C7", "C8", "D5", "D6"];
        var prices = seats.Select(seat => TicketPricing.PriceOf(seat)).ToList();
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());

        await StepAsync("Hold three seats", () => rush.HoldAsync(seats[..3]));
        var threeTickets = await rush.SummaryAsync();
        await StepAsync("Hold the fourth seat", () => rush.HoldAsync(seats[3]));
        var fourTickets = await rush.SummaryAsync();

        Assert.Multiple(() =>
        {
            Assert.That(threeTickets, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote(prices[..3]))), "three tickets");
            Assert.That(fourTickets, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote(prices))), "four tickets");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketHighDemandPrices)]
    public async Task Busy_sections_use_high_demand_prices()
    {
        var hooks = TicketRushHooks.Quiet with { Occupancy = 0.75 };
        var rush = await Navigation.OpenAsync<TicketRushPage>(hooks.ToQuery());
        var seats = new List<string>();
        foreach (var section in TicketRushVenue.Sections)
        {
            seats.Add((await rush.FreeSeatsInAsync(section, 1)).Single());
        }

        await StepAsync("Hold one seat in every section", () => rush.HoldAsync([.. seats]));
        var prices = seats.Select(seat => TicketPricing.PriceOf(seat, highDemand: true)).ToList();

        foreach (var (seat, price) in seats.Zip(prices))
        {
            await Expect(rush.PriceOf(seat)).ToHaveTextAsync(TicketPricing.Pln(price));
        }

        Assert.That(await rush.SummaryAsync(), Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote(prices))), "summary");
    }

    [TestCaseSource(nameof(PromoCases))]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketPromoCodes)]
    public async Task Promo_code_follows_its_rules(TicketPromoCase promo)
    {
        ArgumentNullException.ThrowIfNull(promo);
        var hooks = TicketRushHooks.Quiet with { Now = promo.Now };
        var rush = await Navigation.OpenAsync<TicketRushPage>(hooks.ToQuery());
        await StepAsync("Hold seats", () => rush.HoldAsync([.. promo.Seats]));

        var message = await StepAsync($"Apply '{promo.Typed}'", () => rush.ApplyPromoAsync(promo.Typed));
        var summary = await rush.SummaryAsync();
        var expected = TicketPricing.Quote(promo.Seats.Select(seat => TicketPricing.PriceOf(seat)).ToList(), promo.Accepted);

        Assert.Multiple(() =>
        {
            Assert.That(message, Is.EqualTo(promo.Message), "promo message");
            Assert.That(summary, Is.EqualTo(TicketSummary.Expected(expected, promo.Code)), "summary");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketEuroTotals)]
    public async Task Euro_total_is_converted_not_summed()
    {
        string[] seats = ["A1", "A2", "D1"];
        var prices = seats.Select(seat => TicketPricing.PriceOf(seat)).ToList();
        var quote = TicketPricing.Quote(prices);
        var sumOfLines = prices.Append(quote.Fee).Sum(TicketPricing.ToEuroCents);
        Assume.That(TicketPricing.ToEuroCents(quote.Total), Is.Not.EqualTo(sumOfLines), "these seats must round differently");

        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        await StepAsync("Hold three seats", () => rush.HoldAsync(seats));
        await StepAsync("Switch to EUR", () => rush.ChooseCurrencyAsync(TicketCurrency.Eur));

        foreach (var (seat, price) in seats.Zip(prices))
        {
            await Expect(rush.PriceOf(seat)).ToHaveTextAsync(TicketPricing.EuroFromPln(price));
        }

        Assert.That(await rush.SummaryAsync(), Is.EqualTo(TicketSummary.Expected(quote, currency: TicketCurrency.Eur)), "summary");

        var payment = await StepAsync("Go to payment", async () =>
            await (await (await rush.ContinueAsync()).FillInAsync(TestData.TicketBuyer(seats))).GoToPaymentAsync());
        await Expect(payment.Amount).ToHaveTextAsync(TicketPricing.EuroFromPln(quote.Total));
    }
}
