using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class TicketAttendeesStep(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public const string Email = "email";
    public const string EmailAgain = "emailAgain";

    public override string Route => AppRoutes.TicketRush;

    protected override ILocator ReadyIndicator => Page.GetByTestId("attendees-form");

    public ILocator Field(string field) => Page.GetByTestId($"attendee-{field}");

    public ILocator ErrorFor(string field) => Page.Locator($"#attendee-{field}-error");

    public async Task<TicketAttendeesStep> FillInAsync(TicketBuyer buyer)
    {
        ArgumentNullException.ThrowIfNull(buyer);
        foreach (var (seatId, name) in buyer.NamesBySeat)
        {
            await NameOnTicketAsync(seatId, name);
        }

        return await EmailsAsync(buyer.Email, buyer.Email);
    }

    public async Task<TicketAttendeesStep> NameOnTicketAsync(string seatId, string name)
    {
        await Field(seatId).FillAsync(name);
        return this;
    }

    public async Task<TicketAttendeesStep> EmailsAsync(string email, string repeated)
    {
        await Field(Email).FillAsync(email);
        await Field(EmailAgain).FillAsync(repeated);
        return this;
    }

    public async Task<TicketAttendeesStep> SubmitAsync()
    {
        await Page.GetByTestId("to-payment").ClickAsync();
        return this;
    }

    public async Task<TicketPaymentStep> GoToPaymentAsync()
    {
        await SubmitAsync();
        var step = Pages.Create<TicketPaymentStep>();
        await step.WaitUntilLoadedAsync();
        return step;
    }
}
