using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Ticket Rush")]
public sealed class TicketRushSeatTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.TicketHoldAndSummary)]
    public void Held_seats_show_up_in_the_order_until_the_limit()
    {
        var rush = Step("Open Ticket Rush", () => Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery()));
        Step("Hold two seats", () => rush.Hold("C7", "J1"));

        Assert.Multiple(() =>
        {
            Assert.That(rush.LevelBadge, Is.EqualTo(UiText.TicketRush.Level), "level badge");
            Assert.That(rush.TotalSeats, Is.EqualTo(TicketRushVenue.SeatCount), "seats on the map");
            Assert.That(rush.HeldSeats, Is.EqualTo(Ids("C7", "J1")), "order lines");
            Assert.That(rush.PriceOf("C7"), Is.EqualTo(TicketPricing.Pln(TicketPricing.PriceOf("C7"))), "price of C7");
            Assert.That(rush.SeatDescription("C7"), Does.EndWith("held by you"), "seat label read by screen readers");
            Assert.That(rush.TimeLeft(), Is.InRange(TimeSpan.FromSeconds(290), TimeSpan.FromMinutes(5)), "hold timer");
            Assert.That(rush.Summary, Is.EqualTo(TicketSummary.Expected(TicketPricing.Quote([TicketPricing.PriceOf("C7"), TicketPricing.PriceOf("J1")]))), "summary");
        });

        Step("Remove J1", () => rush.Remove("J1"));
        Step("Hold five more seats", () => rush.Hold("A1", "A2", "A3", "A4", "A5"));
        var notice = Step("Try a seventh seat", () => rush.ClickSeat("A6").Notice);

        Assert.Multiple(() =>
        {
            Assert.That(rush.StateOf("J1"), Is.EqualTo(SeatState.Free), "removed seat goes back on sale");
            Assert.That(notice, Is.EqualTo(UiText.TicketRush.MaxSeats), "limit message");
            Assert.That(rush.StateOf("A6"), Is.EqualTo(SeatState.Free), "seventh seat is not held");
            Assert.That(rush.HeldSeats, Has.Count.EqualTo(TicketRushVenue.MaxTickets), "order lines");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketSeatRace)]
    public void Seat_lost_in_a_race_is_rolled_back()
    {
        var hooks = TicketRushHooks.Quiet with { Race = ["C7"] };
        var rush = Step("Open Ticket Rush with a lost race on C7", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()));

        var notice = Step("Click C7", () => rush.ClickSeat("C7").Notice);
        Step("Hold C8 instead", () => rush.Hold("C8"));

        Assert.Multiple(() =>
        {
            Assert.That(notice, Is.EqualTo(UiText.TicketRush.SeatTaken("C7")), "conflict message");
            Assert.That(rush.StateOf("C7"), Is.EqualTo(SeatState.Sold), "C7 is shown as sold");
            Assert.That(rush.HeldSeats, Is.EqualTo(Ids("C8")), "only C8 is in the order");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketNetworkRetry)]
    public void Failed_reservation_can_be_retried()
    {
        var hooks = TicketRushHooks.Quiet with { Failures = 1 };
        var rush = Step("Open Ticket Rush with one network failure", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()));

        var notice = Step("Click D1", () => rush.ClickSeat("D1").Notice);
        Assert.Multiple(() =>
        {
            Assert.That(notice, Does.StartWith(UiText.TicketRush.SeatNotReached("D1")), "network message");
            Assert.That(rush.StateOf("D1"), Is.EqualTo(SeatState.Free), "D1 is free again");
            Assert.That(rush.HeldSeats, Is.Empty, "order lines");
        });

        Step("Retry", () => rush.RetryReservation().WaitForSeatState("D1", SeatState.Mine));
        Assert.That(rush.HeldSeats, Is.EqualTo(Ids("D1")), "order lines after retry");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketRivals)]
    public void Rivals_never_take_held_seats()
    {
        var hooks = TicketRushHooks.Quiet with { Rivals = true, RivalEvery = TimeSpan.FromMilliseconds(150) };
        var rush = Step("Open Ticket Rush with fast rivals", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()));

        Step("Hold two seats", () => rush.Hold("C7", "C8"));
        Step("Let rivals buy at least 12 seats", () => rush.WaitForSoldSeats(12));

        Assert.Multiple(() =>
        {
            Assert.That(rush.StateOf("C7"), Is.EqualTo(SeatState.Mine), "C7");
            Assert.That(rush.StateOf("C8"), Is.EqualTo(SeatState.Mine), "C8");
            Assert.That(rush.HeldSeats, Is.EqualTo(Ids("C7", "C8")), "order lines");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketHoldTimer)]
    public void Hold_can_be_extended_once_in_the_last_minute()
    {
        var hooks = TicketRushHooks.Quiet with { Hold = TimeSpan.FromSeconds(62) };
        var rush = Step("Open Ticket Rush with a 62 second hold", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()).Hold("E1"));

        var beforeExtension = Step("Wait for the last minute", rush.WaitForHoldWarning);
        var afterExtension = Step("Add two minutes", rush.ExtendHold);

        Assert.Multiple(() =>
        {
            Assert.That(beforeExtension, Is.LessThanOrEqualTo(TimeSpan.FromMinutes(1)), "warning time");
            Assert.That(afterExtension, Is.InRange(beforeExtension + TimeSpan.FromSeconds(115), beforeExtension + TimeSpan.FromMinutes(2)), "time after the extension");
            Assert.That(rush.IsHoldWarningShown, Is.False, "warning is gone");
            Assert.That(rush.CanExtendHold, Is.False, "extension is one-time");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketHoldTimer)]
    public void Expired_hold_releases_the_seats()
    {
        var hooks = TicketRushHooks.Quiet with { Hold = TimeSpan.FromSeconds(5) };
        var rush = Step("Open Ticket Rush with a 5 second hold", () => Navigation.Open<TicketRushPage>(hooks.ToQuery()).Hold("E1", "E2"));

        var title = Step("Wait for the hold to run out", rush.WaitForExpiryDialog);
        Step("Pick seats again", () => rush.PickAgain());

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo(UiText.TicketRush.ExpiredTitle), "dialog title");
            Assert.That(rush.StateOf("E1"), Is.EqualTo(SeatState.Free), "E1");
            Assert.That(rush.StateOf("E2"), Is.EqualTo(SeatState.Free), "E2");
            Assert.That(rush.HeldSeats, Is.Empty, "order lines");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketTabSync)]
    public void Seats_held_in_another_tab_are_locked()
    {
        var query = TicketRushHooks.Quiet.ToQuery();
        var first = Step("Open Ticket Rush", () => Navigation.Open<TicketRushPage>(query));
        var firstTab = Navigation.CurrentTab;

        var second = Step("Hold H3 in a second tab", () => Navigation.OpenInNewTab<TicketRushPage>(query).Hold("H3"));
        var secondTab = Navigation.CurrentTab;

        first = Step("Go back to the first tab", () => Navigation.SwitchToTab<TicketRushPage>(firstTab).WaitForSeatState("H3", SeatState.OtherTab));
        var locked = Step("Click H3", () => first.ClickSeat("H3").StateOf("H3"));
        var label = first.SeatDescription("H3");

        Step("Release H3 in the second tab", () => Navigation.SwitchToTab<TicketRushPage>(secondTab).Remove("H3"));
        first = Step("Check the first tab", () => Navigation.SwitchToTab<TicketRushPage>(firstTab).WaitForSeatState("H3", SeatState.Free));

        Assert.Multiple(() =>
        {
            Assert.That(locked, Is.EqualTo(SeatState.OtherTab), "H3 cannot be taken from the other tab");
            Assert.That(label, Does.EndWith("held in another tab"), "seat label");
            Assert.That(first.HeldSeats, Is.Empty, "first tab order lines");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketKeyboard)]
    public void Seat_map_works_with_the_keyboard()
    {
        var rush = Step("Open Ticket Rush", () => Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery()));

        var path = Step("Move around the map", () => new[]
        {
            rush.TabIntoSeatMap(),
            rush.PressOnSeatMap(SeatMapKey.Right),
            rush.PressOnSeatMap(SeatMapKey.Down),
            rush.PressOnSeatMap(SeatMapKey.End),
            rush.PressOnSeatMap(SeatMapKey.Home),
        });
        Step("Hold with Space", () => rush.PressOnSeatMap(SeatMapKey.Space));
        rush.WaitForSeatState("B1", SeatState.Mine);
        Step("Release with Enter", () => rush.PressOnSeatMap(SeatMapKey.Enter));
        rush.WaitForSeatState("B1", SeatState.Free);

        Assert.Multiple(() =>
        {
            Assert.That(path, Is.EqualTo(Ids("A1", "A2", "B2", "B14", "B1")), "focused seats");
            Assert.That(rush.HeldSeats, Is.Empty, "order lines");
        });
    }

    private static string[] Ids(params string[] values) => values;
}
