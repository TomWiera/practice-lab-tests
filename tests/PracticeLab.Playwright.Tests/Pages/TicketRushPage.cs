using System.Globalization;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class TicketRushPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    private const int MaxTabPresses = 80;

    public override string Route => AppRoutes.TicketRush;

    public ILocator LevelBadge => Page.GetByTestId("level-badge");

    public ILocator AllSeats => Page.Locator("seat-map button[data-seat]");

    public ILocator SoldSeats => Page.Locator($"seat-map button[data-state='{SeatState.Sold}']");

    public ILocator Notice => Page.GetByTestId("notice-text");

    public ILocator HoldTimer => Page.GetByTestId("hold-timer");

    public ILocator HoldWarning => Page.GetByTestId("hold-warning");

    public ILocator ExtendButton => Page.GetByTestId("hold-extend");

    public ILocator ExpiryDialog => Page.GetByRole(AriaRole.Alertdialog);

    public ILocator PromoMessage => Page.GetByTestId("promo-message");

    protected override ILocator ReadyIndicator => Page.GetByTestId("seat-map");

    public override async Task WaitUntilLoadedAsync()
    {
        await base.WaitUntilLoadedAsync();
        await Assertions.Expect(AllSeats).ToHaveCountAsync(TicketRushVenue.SeatCount);
    }

    public ILocator Seat(string seatId) => Page.Locator($"seat-map button[data-seat='{seatId}']");

    public ILocator PriceOf(string seatId) => Page.GetByTestId($"ticket-price-{seatId}");

    public async Task<TicketRushPage> HoldAsync(params string[] seatIds)
    {
        ArgumentNullException.ThrowIfNull(seatIds);
        foreach (var seatId in seatIds)
        {
            await Seat(seatId).ClickAsync();
            await Assertions.Expect(Seat(seatId)).ToHaveAttributeAsync("data-state", SeatState.Mine);
        }

        return this;
    }

    public async Task<TicketRushPage> ClickSeatAsync(string seatId)
    {
        await Seat(seatId).ClickAsync(new() { Force = true });
        return this;
    }

    public async Task<IReadOnlyList<string>> HeldSeatsAsync()
    {
        var ids = await Page.Locator("[data-testid^='ticket-line-']").EvaluateAllAsync<string[]>(
            "lines => lines.map(line => line.dataset.testid.replace('ticket-line-', ''))");
        return ids;
    }

    public async Task<IReadOnlyList<string>> FreeSeatsInAsync(VenueSection section, int count)
    {
        ArgumentNullException.ThrowIfNull(section);
        var free = await Page.Locator($"seat-map button[data-state='{SeatState.Free}']").EvaluateAllAsync<string[]>(
            "seats => seats.map(seat => seat.dataset.seat)");
        return free.Where(id => section.Rows.Contains(id[0], StringComparison.Ordinal)).Take(count).ToList();
    }

    public async Task<TicketSummary> SummaryAsync() => new(
        await Page.GetByTestId("summary-subtotal").InnerTextAsync(),
        await OptionalTextAsync(Page.GetByTestId("summary-discount-label")),
        await OptionalTextAsync(Page.GetByTestId("summary-discount")),
        await Page.GetByTestId("summary-fee").InnerTextAsync(),
        await Page.GetByTestId("summary-total").InnerTextAsync());

    public async Task<TicketRushPage> RetryReservationAsync()
    {
        await Page.GetByTestId("notice-retry").ClickAsync();
        await Assertions.Expect(Notice).ToBeHiddenAsync();
        return this;
    }

    public async Task<TicketRushPage> RemoveAsync(string seatId)
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = $"Remove {seatId}", Exact = true }).ClickAsync();
        await Assertions.Expect(Page.GetByTestId($"ticket-line-{seatId}")).ToBeHiddenAsync();
        return this;
    }

    public async Task<string> ApplyPromoAsync(string code)
    {
        await Page.GetByTestId("promo-input").FillAsync(code);
        await Page.GetByTestId("promo-apply").ClickAsync();
        await Assertions.Expect(PromoMessage).Not.ToBeEmptyAsync();
        return await PromoMessage.InnerTextAsync();
    }

    public async Task<TicketRushPage> ChooseCurrencyAsync(TicketCurrency currency)
    {
        var button = Page.GetByTestId(currency == TicketCurrency.Pln ? "currency-PLN" : "currency-EUR");
        await button.ClickAsync();
        await Assertions.Expect(button).ToHaveAttributeAsync("aria-pressed", "true");
        return this;
    }

    public async Task<TimeSpan> TimeLeftAsync() =>
        TimeSpan.ParseExact(await HoldTimer.InnerTextAsync(), @"mm\:ss", CultureInfo.InvariantCulture);

    public async Task<TimeSpan> ExtendHoldAsync()
    {
        await ExtendButton.ClickAsync();
        await Assertions.Expect(HoldWarning).ToBeHiddenAsync();
        return await TimeLeftAsync();
    }

    public async Task<TicketRushPage> PickAgainAsync()
    {
        await Page.GetByTestId("pick-again").ClickAsync();
        await Assertions.Expect(ExpiryDialog).ToBeHiddenAsync();
        return this;
    }

    public async Task<TicketAttendeesStep> ContinueAsync()
    {
        await Page.GetByTestId("continue").ClickAsync();
        var step = Pages.Create<TicketAttendeesStep>();
        await step.WaitUntilLoadedAsync();
        return step;
    }

    public async Task<string> TabIntoSeatMapAsync()
    {
        for (var press = 0; press < MaxTabPresses; press++)
        {
            await Page.Keyboard.PressAsync("Tab");
            if (await FocusedSeatAsync() is { } seat)
            {
                return seat;
            }
        }

        throw new InvalidOperationException($"The seat map did not get focus after {MaxTabPresses} Tab presses.");
    }

    public async Task<string> PressOnSeatMapAsync(string key)
    {
        await Page.Keyboard.PressAsync(key);
        return await FocusedSeatAsync() ?? throw new InvalidOperationException("Focus left the seat map.");
    }

    private Task<string?> FocusedSeatAsync() =>
        Page.EvaluateAsync<string?>("() => document.activeElement?.shadowRoot?.activeElement?.dataset.seat ?? null");

    private static async Task<string?> OptionalTextAsync(ILocator locator) =>
        await locator.CountAsync() == 0 ? null : await locator.InnerTextAsync();
}
