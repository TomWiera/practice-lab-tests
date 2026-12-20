using System.Text.RegularExpressions;
using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Ticket Rush")]
public sealed class TicketRushSeatTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.TicketHoldAndSummary)]
    public async Task Held_seats_show_up_in_the_order_until_the_limit()
    {
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        await StepAsync("Hold two seats", () => rush.HoldAsync("C7", "J1"));

        await Expect(rush.LevelBadge).ToHaveTextAsync(UiText.TicketRush.Level);
        await Expect(rush.AllSeats).ToHaveCountAsync(TicketRushVenue.SeatCount);
        await Expect(rush.PriceOf("C7")).ToHaveTextAsync(TicketPricing.Pln(TicketPricing.PriceOf("C7")));
        await Expect(rush.Seat("C7")).ToHaveAttributeAsync("aria-label", new Regex("held by you$"));
        var held = await rush.HeldSeatsAsync();
        var timeLeft = await rush.TimeLeftAsync();
        var summary = await rush.SummaryAsync();
        Assert.Multiple(() =>
        {
            Assert.That(held, Is.EqualTo(Ids("C7", "J1")), "order lines");
            Assert.That(timeLeft, Is.InRange(TimeSpan.FromSeconds(290), TimeSpan.FromMinutes(5)), "hold timer");
            Assert.That(summary, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote([TicketPricing.PriceOf("C7"), TicketPricing.PriceOf("J1")]))), "summary");
        });

        await StepAsync("Remove J1", () => rush.RemoveAsync("J1"));
        await StepAsync("Hold five more seats", () => rush.HoldAsync("A1", "A2", "A3", "A4", "A5"));
        await StepAsync("Try a seventh seat", () => rush.ClickSeatAsync("A6"));

        await Expect(rush.Notice).ToHaveTextAsync(UiText.TicketRush.MaxSeats);
        await Expect(rush.Seat("J1")).ToHaveAttributeAsync("data-state", SeatState.Free);
        await Expect(rush.Seat("A6")).ToHaveAttributeAsync("data-state", SeatState.Free);
        Assert.That(await rush.HeldSeatsAsync(), Has.Count.EqualTo(TicketRushVenue.MaxTickets), "order lines");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketSeatRace)]
    public async Task Seat_lost_in_a_race_is_rolled_back()
    {
        var hooks = TicketRushHooks.Quiet with { Race = ["C7"] };
        var rush = await Navigation.OpenAsync<TicketRushPage>(hooks.ToQuery());

        await StepAsync("Click C7", () => rush.ClickSeatAsync("C7"));
        await Expect(rush.Notice).ToHaveTextAsync(UiText.TicketRush.SeatTaken("C7"));
        await Expect(rush.Seat("C7")).ToHaveAttributeAsync("data-state", SeatState.Sold);

        await StepAsync("Hold C8 instead", () => rush.HoldAsync("C8"));
        Assert.That(await rush.HeldSeatsAsync(), Is.EqualTo(Ids("C8")), "only C8 is in the order");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketNetworkRetry)]
    public async Task Failed_reservation_can_be_retried()
    {
        var hooks = TicketRushHooks.Quiet with { Failures = 1 };
        var rush = await Navigation.OpenAsync<TicketRushPage>(hooks.ToQuery());

        await StepAsync("Click D1", () => rush.ClickSeatAsync("D1"));
        await Expect(rush.Notice).ToHaveTextAsync(UiText.TicketRush.SeatNotReached("D1"));
        await Expect(rush.Seat("D1")).ToHaveAttributeAsync("data-state", SeatState.Free);
        Assert.That(await rush.HeldSeatsAsync(), Is.Empty, "order lines");

        await StepAsync("Retry", () => rush.RetryReservationAsync());
        await Expect(rush.Seat("D1")).ToHaveAttributeAsync("data-state", SeatState.Mine);
        Assert.That(await rush.HeldSeatsAsync(), Is.EqualTo(Ids("D1")), "order lines after retry");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketRivals)]
    public async Task Rivals_never_take_held_seats()
    {
        var hooks = TicketRushHooks.Quiet with { Rivals = true, RivalEvery = TimeSpan.FromMilliseconds(150) };
        var rush = await Navigation.OpenAsync<TicketRushPage>(hooks.ToQuery());

        await StepAsync("Hold two seats", () => rush.HoldAsync("C7", "C8"));
        await StepAsync("Let rivals buy at least 12 seats", () => Expect(rush.SoldSeats.Nth(11)).ToBeAttachedAsync());

        await Expect(rush.Seat("C7")).ToHaveAttributeAsync("data-state", SeatState.Mine);
        await Expect(rush.Seat("C8")).ToHaveAttributeAsync("data-state", SeatState.Mine);
        Assert.That(await rush.HeldSeatsAsync(), Is.EqualTo(Ids("C7", "C8")), "order lines");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketHoldTimer)]
    public async Task Hold_can_be_extended_once_in_the_last_minute()
    {
        await Page.Clock.InstallAsync();
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        await StepAsync("Hold E1", () => rush.HoldAsync("E1"));

        await StepAsync("Move the clock four minutes ahead", () => Page.Clock.FastForwardAsync("04:01"));
        await Expect(rush.HoldWarning).ToHaveTextAsync(UiText.TicketRush.LastMinute);
        var beforeExtension = await rush.TimeLeftAsync();

        var afterExtension = await StepAsync("Add two minutes", rush.ExtendHoldAsync);
        await Expect(rush.ExtendButton).ToBeHiddenAsync();
        Assert.Multiple(() =>
        {
            Assert.That(beforeExtension, Is.LessThanOrEqualTo(TimeSpan.FromMinutes(1)), "warning time");
            Assert.That(afterExtension, Is.InRange(beforeExtension + TimeSpan.FromSeconds(115), beforeExtension + TimeSpan.FromMinutes(2)), "time after the extension");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketHoldTimer)]
    public async Task Expired_hold_releases_the_seats()
    {
        await Page.Clock.InstallAsync();
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        await StepAsync("Hold two seats", () => rush.HoldAsync("E1", "E2"));

        await StepAsync("Move the clock past five minutes", () => Page.Clock.FastForwardAsync("05:01"));
        await Expect(rush.ExpiryDialog.GetByRole(AriaRole.Heading)).ToHaveTextAsync(UiText.TicketRush.ExpiredTitle);
        await StepAsync("Pick seats again", rush.PickAgainAsync);

        await Expect(rush.Seat("E1")).ToHaveAttributeAsync("data-state", SeatState.Free);
        await Expect(rush.Seat("E2")).ToHaveAttributeAsync("data-state", SeatState.Free);
        Assert.That(await rush.HeldSeatsAsync(), Is.Empty, "order lines");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketTabSync)]
    public async Task Seats_held_in_another_tab_are_locked()
    {
        var query = TicketRushHooks.Quiet.ToQuery();
        var first = await Navigation.OpenAsync<TicketRushPage>(query);
        var secondTab = await OpenTabAsync();
        var second = await secondTab.OpenAsync<TicketRushPage>(query);

        await StepAsync("Hold H3 in the second tab", () => second.HoldAsync("H3"));
        await Expect(first.Seat("H3")).ToHaveAttributeAsync("data-state", SeatState.OtherTab);
        await Expect(first.Seat("H3")).ToHaveAttributeAsync("aria-label", new Regex("held in another tab$"));

        await StepAsync("Click H3 in the first tab", () => first.ClickSeatAsync("H3"));
        await Expect(first.Seat("H3")).ToHaveAttributeAsync("data-state", SeatState.OtherTab);

        await StepAsync("Release H3 in the second tab", () => second.RemoveAsync("H3"));
        await Expect(first.Seat("H3")).ToHaveAttributeAsync("data-state", SeatState.Free);
        Assert.That(await first.HeldSeatsAsync(), Is.Empty, "first tab order lines");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketKeyboard)]
    public async Task Seat_map_works_with_the_keyboard()
    {
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());

        var path = await StepAsync("Move around the map", async () => new[]
        {
            await rush.TabIntoSeatMapAsync(),
            await rush.PressOnSeatMapAsync("ArrowRight"),
            await rush.PressOnSeatMapAsync("ArrowDown"),
            await rush.PressOnSeatMapAsync("End"),
            await rush.PressOnSeatMapAsync("Home"),
        });
        Assert.That(path, Is.EqualTo(Ids("A1", "A2", "B2", "B14", "B1")), "focused seats");

        await StepAsync("Hold with Space", () => rush.PressOnSeatMapAsync("Space"));
        await Expect(rush.Seat("B1")).ToHaveAttributeAsync("aria-pressed", "true");
        await StepAsync("Release with Enter", () => rush.PressOnSeatMapAsync("Enter"));
        await Expect(rush.Seat("B1")).ToHaveAttributeAsync("data-state", SeatState.Free);
        Assert.That(await rush.HeldSeatsAsync(), Is.Empty, "order lines");
    }

    private static string[] Ids(params string[] values) => values;
}
