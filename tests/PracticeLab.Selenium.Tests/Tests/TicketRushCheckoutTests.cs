using System.Text;
using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData;
using PracticeLab.Testing.Selenium;
using PracticeLab.Testing.Selenium.Driver;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Ticket Rush")]
public sealed class TicketRushCheckoutTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketAttendees)]
    public void Attendee_names_and_email_are_validated()
    {
        string[] seats = ["C7", "C8"];
        var buyer = TestData.TicketBuyer(seats);
        var attendees = Step("Hold two seats and continue", () =>
            Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery()).Hold(seats).Continue());

        Step("Submit the empty form", () => attendees.SubmitWithErrors());
        Assert.Multiple(() =>
        {
            Assert.That(attendees.ErrorFor("C7"), Is.EqualTo(UiText.TicketRush.NameTooShort), "C7 name");
            Assert.That(attendees.IsMarkedInvalid("C7"), Is.True, "C7 is marked invalid");
            Assert.That(attendees.ErrorFor(TicketAttendeesStep.Email), Is.EqualTo(UiText.TicketRush.EmailInvalid), "email");
        });

        Step("Use one name twice and mistype the email", () => attendees
            .NameOnTicket("C7", buyer.NamesBySeat["C7"])
            .NameOnTicket("C8", buyer.NamesBySeat["C7"].ToUpperInvariant())
            .Emails(buyer.Email, $"x{buyer.Email}")
            .SubmitWithErrors());
        Assert.Multiple(() =>
        {
            Assert.That(attendees.ErrorFor("C7"), Is.Null, "first name is fine");
            Assert.That(attendees.ErrorFor("C8"), Is.EqualTo(UiText.TicketRush.NameDuplicate), "duplicate name ignoring case");
            Assert.That(attendees.ErrorFor(TicketAttendeesStep.EmailAgain), Is.EqualTo(UiText.TicketRush.EmailMismatch), "repeated email");
        });

        var payment = Step("Fix the form", () => attendees.FillIn(buyer).GoToPayment());
        var quote = TicketPricing.Quote(seats.Select(seat => TicketPricing.PriceOf(seat)).ToList());
        Assert.That(payment.Amount, Is.EqualTo(TicketPricing.Pln(quote.Total)), "amount to pay");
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

        var rush = Step("Hold two front seats", () => Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery()).Hold(seats));
        Step("Apply ONCE", () => rush.ApplyPromo("ONCE"));
        var payment = Step("Fill in attendees", () => rush.Continue().FillIn(buyer).GoToPayment());
        var amount = payment.Amount;

        Step("Pay by card", () => payment.EnterCard(TestPaymentCard.Number, TestPaymentCard.Expiry, TestPaymentCard.Cvv, buyer.CardHolder).WaitForChallenge());
        var wrongCode = Step("Enter a wrong code", () => payment.EnterWrongCode("111111"));
        var confirmation = Step("Enter the right code", () => payment.ConfirmWith(UiText.TicketRush.ChallengeCode));
        var order = confirmation.OrderNumber;

        Step("Download the ticket", () => confirmation.DownloadTicket());
        var file = await Resolve<Downloads>().WaitForFileAsync("ticket-rush-TR-*.ics");
        var content = await File.ReadAllTextAsync(file.FullName, Encoding.UTF8);
        var lines = content.Split("\r\n");

        Assert.Multiple(() =>
        {
            Assert.That(amount, Is.EqualTo(TicketPricing.Pln(quote.Total)), "amount in the payment frame");
            Assert.That(wrongCode, Is.EqualTo(UiText.TicketRush.WrongCode(2)), "wrong code message");
            Assert.That(order, Does.Match(@"^TR-\d{6}$"), "order number");
            Assert.That(confirmation.Total, Does.EndWith(TicketPricing.Pln(quote.Total)), "order total");
            Assert.That(confirmation.Tickets, Is.EqualTo(seats.Select(seat => $"{TicketRushVenue.SeatLabel(seat)} · {buyer.NamesBySeat[seat]}")), "tickets");
            Assert.That(file.Name, Is.EqualTo($"ticket-rush-{order}.ics"), "file name");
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

        rush = Step("Buy more tickets", () => confirmation.BuyMore());
        var reused = Step("Try ONCE again", () => rush.Hold("J1").ApplyPromo("ONCE"));
        Assert.Multiple(() =>
        {
            Assert.That(rush.StateOf("C7"), Is.EqualTo(SeatState.Sold), "bought seat is sold");
            Assert.That(reused, Is.EqualTo(UiText.TicketRush.OnceUsed), "ONCE works once per browser");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.TicketPaymentFailures)]
    public void Payment_frame_rejects_bad_cards_and_codes()
    {
        string[] seats = ["A1", "A2"];
        var buyer = TestData.TicketBuyer(seats);
        var payment = Step("Reach the payment step", () => Navigation.Open<TicketRushPage>(TicketRushHooks.Quiet.ToQuery())
            .Hold(seats).Continue().FillIn(buyer).GoToPayment());

        var invalid = Step("Pay with an invalid card", () => payment.EnterCard("4242424242424241", "13/30", "12", "A").CardErrors());
        var expired = Step("Pay with an expired card", () => payment.EnterCard(TestPaymentCard.Number, "01/25", TestPaymentCard.Cvv, buyer.CardHolder).CardErrors());
        var declined = Step("Pay with a declined card", () => payment.EnterCard(UiText.TicketRush.DeclinedCard, TestPaymentCard.Expiry, TestPaymentCard.Cvv, buyer.CardHolder).WaitForDecline());

        Step("Pay with a good card", () => payment.EnterCard(TestPaymentCard.Number, TestPaymentCard.Expiry, TestPaymentCard.Cvv, buyer.CardHolder).WaitForChallenge());
        var attempts = Step("Enter two wrong codes", () => Texts(payment.EnterWrongCode("000000"), payment.EnterWrongCode("999999")));
        Step("Enter a third wrong code", () => payment.EnterWrongCodeAndLock("123123"));
        var locked = payment.WaitForLock();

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
            Assert.That(declined, Is.EqualTo(UiText.TicketRush.CardDeclined), "declined card");
            Assert.That(attempts, Is.EqualTo(Texts(UiText.TicketRush.WrongCode(2), UiText.TicketRush.WrongCode(1))), "attempts left");
            Assert.That(locked, Is.EqualTo(UiText.TicketRush.PaymentLocked), "third wrong code");
        });
    }

    private static string[] Texts(params string[] values) => values;
}
