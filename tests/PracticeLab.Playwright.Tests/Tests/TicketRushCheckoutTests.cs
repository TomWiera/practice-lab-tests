using System.Text;
using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Ticket Rush")]
public sealed class TicketRushCheckoutTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketAttendees)]
    public async Task Attendee_names_and_email_are_validated()
    {
        string[] seats = ["C7", "C8"];
        var buyer = TestData.TicketBuyer(seats);
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        var attendees = await StepAsync("Hold two seats and continue", async () => await (await rush.HoldAsync(seats)).ContinueAsync());

        await StepAsync("Submit the empty form", attendees.SubmitAsync);
        await Expect(attendees.ErrorFor("C7")).ToHaveTextAsync(UiText.TicketRush.NameTooShort);
        await Expect(attendees.Field("C7")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(attendees.ErrorFor(TicketAttendeesStep.Email)).ToHaveTextAsync(UiText.TicketRush.EmailInvalid);

        await StepAsync("Use one name twice and mistype the email", async () =>
        {
            await attendees.NameOnTicketAsync("C7", buyer.NamesBySeat["C7"]);
            await attendees.NameOnTicketAsync("C8", buyer.NamesBySeat["C7"].ToUpperInvariant());
            await attendees.EmailsAsync(buyer.Email, $"x{buyer.Email}");
            await attendees.SubmitAsync();
        });
        await Expect(attendees.ErrorFor("C8")).ToHaveTextAsync(UiText.TicketRush.NameDuplicate);
        await Expect(attendees.ErrorFor("C7")).ToHaveCountAsync(0);
        await Expect(attendees.ErrorFor(TicketAttendeesStep.EmailAgain)).ToHaveTextAsync(UiText.TicketRush.EmailMismatch);

        var payment = await StepAsync("Fix the form", async () => await (await attendees.FillInAsync(buyer)).GoToPaymentAsync());
        var quote = TicketPricing.Quote(seats.Select(seat => TicketPricing.PriceOf(seat)).ToList());
        await Expect(payment.Amount).ToHaveTextAsync(TicketPricing.Pln(quote.Total));
    }

    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.TicketPaymentAndCalendarFile)]
    public async Task Paid_order_gives_a_calendar_ticket()
    {
        string[] seats = ["C7", "C8"];
        var buyer = TestData.TicketBuyer(seats);
        var quote = TicketPricing.Quote(seats.Select(seat => TicketPricing.PriceOf(seat)).ToList(), PromoCode.Once);
        Assume.That(quote.Total, Is.GreaterThan(TicketPricing.SecureChallengeAbove), "the order must need 3-D Secure");

        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        await StepAsync("Hold two front seats", () => rush.HoldAsync(seats));
        await StepAsync("Apply ONCE", () => rush.ApplyPromoAsync("ONCE"));
        var payment = await StepAsync("Fill in attendees", async () => await (await (await rush.ContinueAsync()).FillInAsync(buyer)).GoToPaymentAsync());
        await Expect(payment.Amount).ToHaveTextAsync(TicketPricing.Pln(quote.Total));

        await StepAsync("Pay by card", () => payment.EnterCardAsync(TestPaymentCard.Number, TestPaymentCard.Expiry, TestPaymentCard.Cvv, buyer.CardHolder));
        await Expect(payment.Challenge).ToBeVisibleAsync();
        var wrongCode = await StepAsync("Enter a wrong code", () => payment.EnterWrongCodeAsync("111111"));
        var confirmation = await StepAsync("Enter the right code", () => payment.ConfirmWithAsync(UiText.TicketRush.ChallengeCode));
        var order = await confirmation.OrderNumberAsync();

        await Expect(confirmation.Total).ToHaveTextAsync($"Total: {TicketPricing.Pln(quote.Total)}");
        await Expect(confirmation.Tickets).ToHaveTextAsync(seats.Select(seat => $"{TicketRushVenue.SeatLabel(seat)} · {buyer.NamesBySeat[seat]}").ToArray());

        var download = await StepAsync("Download the ticket", confirmation.DownloadTicketAsync);
        var path = Path.Combine(Path.GetTempPath(), $"{TestData.UniqueSuffix}-{download.SuggestedFilename}");
        await download.SaveAsAsync(path);
        Cleanup.Register($"downloaded ticket {path}", () => File.Delete(path));
        var content = await File.ReadAllTextAsync(path, Encoding.UTF8);
        var lines = content.Split("\r\n");

        Assert.Multiple(() =>
        {
            Assert.That(wrongCode, Is.EqualTo(UiText.TicketRush.WrongCode(2)), "wrong code message");
            Assert.That(order, Does.Match(@"^TR-\d{6}$"), "order number");
            Assert.That(download.SuggestedFilename, Is.EqualTo($"ticket-rush-{order}.ics"), "file name");
            Assert.That(content.Replace("\r\n", string.Empty, StringComparison.Ordinal), Does.Not.Contain("\n"), "every line ends with CRLF");
            Assert.That(lines, Does.Contain("BEGIN:VEVENT").And.Contain("END:VCALENDAR"), "calendar structure");
            Assert.That(lines, Does.Contain($"SUMMARY:{TicketRushVenue.EventSummary}"), "event name");
            Assert.That(lines, Does.Contain($"DTSTART:{TicketRushVenue.EventStart}").And.Contain($"DTEND:{TicketRushVenue.EventEnd}"), "event time");
            Assert.That(lines, Does.Contain($"DESCRIPTION:Order {order}"), "order in the description");
            foreach (var seat in seats)
            {
                Assert.That(lines, Does.Contain($"X-SEAT:{seat};{buyer.NamesBySeat[seat]}"), $"seat {seat}");
            }
        });

        rush = await StepAsync("Buy more tickets", confirmation.BuyMoreAsync);
        await Expect(rush.Seat("C7")).ToHaveAttributeAsync("data-state", SeatState.Sold);
        var reused = await StepAsync("Try ONCE again", async () => await (await rush.HoldAsync("J1")).ApplyPromoAsync("ONCE"));
        Assert.That(reused, Is.EqualTo(UiText.TicketRush.OnceUsed), "ONCE works once per browser");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketPaymentFailures)]
    public async Task Payment_frame_rejects_bad_cards_and_codes()
    {
        string[] seats = ["A1", "A2"];
        var buyer = TestData.TicketBuyer(seats);
        var rush = await Navigation.OpenAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());
        var payment = await StepAsync("Reach the payment step", async () =>
            await (await (await (await rush.HoldAsync(seats)).ContinueAsync()).FillInAsync(buyer)).GoToPaymentAsync());

        var invalid = await StepAsync("Pay with an invalid card", async () =>
            await (await payment.EnterCardAsync("4242424242424241", "13/30", "12", "A")).CardErrorsAsync());
        var expired = await StepAsync("Pay with an expired card", async () =>
            await (await payment.EnterCardAsync(TestPaymentCard.Number, "01/25", TestPaymentCard.Cvv, buyer.CardHolder)).CardErrorsAsync());
        await StepAsync("Pay with a declined card", () => payment.EnterCardAsync(UiText.TicketRush.DeclinedCard, TestPaymentCard.Expiry, TestPaymentCard.Cvv, buyer.CardHolder));
        await Expect(payment.Declined).ToHaveTextAsync(UiText.TicketRush.CardDeclined);

        await StepAsync("Pay with a good card", () => payment.EnterCardAsync(TestPaymentCard.Number, TestPaymentCard.Expiry, TestPaymentCard.Cvv, buyer.CardHolder));
        await Expect(payment.Challenge).ToBeVisibleAsync();
        var first = await StepAsync("Enter a wrong code", () => payment.EnterWrongCodeAsync("000000"));
        var second = await StepAsync("Enter another wrong code", () => payment.EnterWrongCodeAsync("999999"));
        await StepAsync("Enter a third wrong code", () => payment.EnterWrongCodeAndLockAsync("123123"));
        await Expect(payment.Locked).ToHaveTextAsync(UiText.TicketRush.PaymentLocked);

        Assert.Multiple(() =>
        {
            Assert.That(invalid, Is.EquivalentTo(new Dictionary<string, string>
            {
                ["card"] = UiText.TicketRush.CardInvalid,
                ["expiry"] = UiText.TicketRush.ExpiryInvalid,
                ["cvc"] = UiText.TicketRush.CvcInvalid,
                ["holder"] = UiText.TicketRush.HolderInvalid,
            }), "invalid card");
            Assert.That(expired, Is.EquivalentTo(new Dictionary<string, string> { ["expiry"] = UiText.TicketRush.CardExpired }), "expired card");
            Assert.That(first, Is.EqualTo(UiText.TicketRush.WrongCode(2)), "first wrong code");
            Assert.That(second, Is.EqualTo(UiText.TicketRush.WrongCode(1)), "second wrong code");
        });
    }
}
