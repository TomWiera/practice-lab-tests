using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class TicketAttendeesStep(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    public const string Email = "email";
    public const string EmailAgain = "emailAgain";

    public override string Route => AppRoutes.TicketRush;

    protected override By ReadyIndicator => Locate.TestId("attendees-form");

    public TicketAttendeesStep FillIn(TicketBuyer buyer)
    {
        ArgumentNullException.ThrowIfNull(buyer);
        foreach (var (seatId, name) in buyer.NamesBySeat)
        {
            NameOnTicket(seatId, name);
        }

        return Emails(buyer.Email, buyer.Email);
    }

    public TicketAttendeesStep NameOnTicket(string seatId, string name)
    {
        Actions.FillAndVerify(Field(seatId), name);
        return this;
    }

    public TicketAttendeesStep Emails(string email, string repeated)
    {
        Actions.FillAndVerify(Field(Email), email);
        Actions.FillAndVerify(Field(EmailAgain), repeated);
        return this;
    }

    public TicketAttendeesStep SubmitWithErrors()
    {
        Actions.Click(Locate.TestId("to-payment"));
        Actions.Visible(By.CssSelector("[data-testid='attendees-form'] [aria-invalid='true']"));
        return this;
    }

    public TicketPaymentStep GoToPayment()
    {
        Actions.Click(Locate.TestId("to-payment"));
        return Pages.Loaded<TicketPaymentStep>();
    }

    public string? ErrorFor(string field) =>
        Driver.FindElements(By.Id($"attendee-{field}-error")).FirstOrDefault()?.Text;

    public bool IsMarkedInvalid(string field) =>
        Actions.Visible(Field(field)).GetDomAttribute("aria-invalid") == "true";

    private static By Field(string field) => Locate.TestId($"attendee-{field}");
}
