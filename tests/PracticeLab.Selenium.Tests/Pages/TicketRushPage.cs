using System.Globalization;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Pages;
using Keyboard = OpenQA.Selenium.Interactions.Actions;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class TicketRushPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private const int MaxTabPresses = 80;

    private static readonly By SeatMapHost = Locate.TestId("seat-map");
    private static readonly By AllSeats = By.CssSelector("button[data-seat]");
    private static readonly By NoticeText = Locate.TestId("notice-text");
    private static readonly By TicketLines = Locate.TestIdPrefix("ticket-line-");
    private static readonly By PromoInput = Locate.TestId("promo-input");
    private static readonly By PromoMessage = Locate.TestId("promo-message");
    private static readonly By HoldTimer = Locate.TestId("hold-timer");
    private static readonly By HoldWarning = Locate.TestId("hold-warning");
    private static readonly By ExtendButton = Locate.TestId("hold-extend");
    private static readonly By ExpiryDialog = By.CssSelector("[role='alertdialog']");

    public override string Route => AppRoutes.TicketRush;

    protected override By ReadyIndicator => SeatMapHost;

    public string LevelBadge => Actions.TextOf(Locate.TestId("level-badge"));

    public int TotalSeats => SeatMap.FindElements(AllSeats).Count;

    public string HoldTimeLeft => Actions.TextOf(HoldTimer);

    public bool IsHoldWarningShown => Actions.IsDisplayed(HoldWarning);

    public bool CanExtendHold => Actions.IsDisplayed(ExtendButton);

    public IReadOnlyList<string> HeldSeats =>
        Driver.FindElements(TicketLines).Select(line => line.GetDomAttribute("data-testid")!["ticket-line-".Length..]).ToList();

    public TicketSummary Summary => new(
        Actions.TextOf(Locate.TestId("summary-subtotal")),
        OptionalText(Locate.TestId("summary-discount-label")),
        OptionalText(Locate.TestId("summary-discount")),
        Actions.TextOf(Locate.TestId("summary-fee")),
        Actions.TextOf(Locate.TestId("summary-total")));

    public override void WaitUntilLoaded()
    {
        base.WaitUntilLoaded();
        var wait = Actions.Wait();
        wait.Message = $"the seat map to show {TicketRushVenue.SeatCount} seats";
        wait.Until(_ => SeatMap.FindElements(AllSeats).Count == TicketRushVenue.SeatCount);
    }

    public TicketRushPage Hold(params string[] seatIds)
    {
        ArgumentNullException.ThrowIfNull(seatIds);
        foreach (var seatId in seatIds)
        {
            ClickSeat(seatId);
            WaitForSeatState(seatId, SeatState.Mine);
        }

        return this;
    }

    public TicketRushPage ClickSeat(string seatId)
    {
        UntilStable($"seat {seatId} to be clicked", () =>
        {
            Seat(seatId).ClickCentered();
            return true;
        });
        return this;
    }

    public TicketRushPage WaitForSeatState(string seatId, string state)
    {
        UntilStable($"seat {seatId} to be {state}", () => Seat(seatId).GetDomAttribute("data-state") == state);
        return this;
    }

    public string StateOf(string seatId) => UntilStable($"state of seat {seatId}", () => Seat(seatId).GetDomAttribute("data-state"))!;

    public string SeatDescription(string seatId) => UntilStable($"label of seat {seatId}", () => Seat(seatId).GetDomAttribute("aria-label"))!;

    public IReadOnlyList<string> Seats(string state) =>
        UntilStable($"seats that are {state}", () => SeatMap.FindElements(By.CssSelector($"button[data-state='{state}']"))
            .Select(seat => seat.GetDomAttribute("data-seat")!)
            .ToList())!;

    public IReadOnlyList<string> FreeSeatsIn(VenueSection section, int count)
    {
        ArgumentNullException.ThrowIfNull(section);
        return Seats(SeatState.Free).Where(id => section.Rows.Contains(id[0], StringComparison.Ordinal)).Take(count).ToList();
    }

    public TicketRushPage WaitForSoldSeats(int atLeast)
    {
        UntilStable($"at least {atLeast} sold seats", () => SeatMap.FindElements(By.CssSelector("button[data-state='sold']")).Count >= atLeast);
        return this;
    }

    public string Notice => Actions.TextOf(NoticeText);

    public TicketRushPage RetryReservation()
    {
        Actions.Click(Locate.TestId("notice-retry"));
        Actions.WaitUntilGone(NoticeText);
        return this;
    }

    public string PriceOf(string seatId) => Actions.TextOf(Locate.TestId($"ticket-price-{seatId}"));

    public TicketRushPage Remove(string seatId)
    {
        Actions.Click(By.CssSelector($"button[aria-label='Remove {seatId}']"));
        Actions.WaitUntilGone(Locate.TestId($"ticket-line-{seatId}"));
        return this;
    }

    public string ApplyPromo(string code)
    {
        Actions.FillAndVerify(PromoInput, code);
        Actions.Click(Locate.TestId("promo-apply"));
        return Actions.Wait().UntilText(PromoMessage, text => text.Length > 0, "not empty");
    }

    public TicketRushPage ChooseCurrency(TicketCurrency currency)
    {
        var button = Locate.TestId(currency == TicketCurrency.Pln ? "currency-PLN" : "currency-EUR");
        Actions.Click(button);
        var wait = Actions.Wait();
        wait.Message = $"{currency} to be selected";
        wait.Until(driver => driver.FindElement(button).GetDomAttribute("aria-pressed") == "true");
        return this;
    }

    public TimeSpan WaitForHoldWarning()
    {
        Actions.Visible(HoldWarning);
        return TimeLeft();
    }

    public TimeSpan ExtendHold()
    {
        Actions.Click(ExtendButton);
        Actions.WaitUntilGone(HoldWarning);
        return TimeLeft();
    }

    public TimeSpan TimeLeft() =>
        TimeSpan.ParseExact(HoldTimeLeft, @"mm\:ss", CultureInfo.InvariantCulture);

    public string WaitForExpiryDialog() => Actions.Visible(ExpiryDialog).FindElement(By.TagName("h2")).Text;

    public TicketRushPage PickAgain()
    {
        Actions.Click(Locate.TestId("pick-again"));
        Actions.WaitUntilGone(ExpiryDialog);
        return this;
    }

    public TicketAttendeesStep Continue()
    {
        Actions.Click(Locate.TestId("continue"));
        return Pages.Loaded<TicketAttendeesStep>();
    }

    public string TabIntoSeatMap()
    {
        Driver.FindElement(By.TagName("body")).SendKeys(string.Empty);
        for (var press = 0; press < MaxTabPresses; press++)
        {
            new Keyboard(Driver).SendKeys(Keys.Tab).Perform();
            if (FocusedSeat() is { } seat)
            {
                return seat;
            }
        }

        throw new InvalidOperationException($"The seat map did not get focus after {MaxTabPresses} Tab presses.");
    }

    public string PressOnSeatMap(SeatMapKey key)
    {
        new Keyboard(Driver).SendKeys(key switch
        {
            SeatMapKey.Right => Keys.ArrowRight,
            SeatMapKey.Left => Keys.ArrowLeft,
            SeatMapKey.Up => Keys.ArrowUp,
            SeatMapKey.Down => Keys.ArrowDown,
            SeatMapKey.Home => Keys.Home,
            SeatMapKey.End => Keys.End,
            SeatMapKey.Space => Keys.Space,
            SeatMapKey.Enter => Keys.Enter,
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, null),
        }).Perform();
        return FocusedSeat() ?? throw new InvalidOperationException("Focus left the seat map.");
    }

    private ISearchContext SeatMap => Actions.Visible(SeatMapHost).GetShadowRoot();

    private IWebElement Seat(string seatId) => SeatMap.FindElement(By.CssSelector($"button[data-seat='{seatId}']"));

    private string? FocusedSeat() =>
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "return document.activeElement?.shadowRoot?.activeElement?.dataset.seat ?? null;") as string;

    private string? OptionalText(By locator) => Driver.FindElements(locator).FirstOrDefault()?.Text;

    private T UntilStable<T>(string description, Func<T> probe)
    {
        var wait = Actions.Wait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(ElementClickInterceptedException));
        wait.Message = description;
        return wait.Until(_ => probe() is { } value && !value.Equals(false) ? value : default)!;
    }
}

public enum SeatMapKey
{
    Left,
    Right,
    Up,
    Down,
    Home,
    End,
    Space,
    Enter,
}
