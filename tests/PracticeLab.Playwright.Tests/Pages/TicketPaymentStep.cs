using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class TicketPaymentStep(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.TicketRush;

    public ILocator Amount => Frame.GetByTestId("pay-amount");

    public ILocator Declined => Frame.GetByTestId("pay-declined");

    public ILocator Challenge => Frame.GetByTestId("pay-challenge");

    public ILocator CodeError => Frame.GetByTestId("pay-code-error");

    public ILocator Locked => Frame.GetByTestId("pay-locked");

    protected override ILocator ReadyIndicator => Page.GetByTestId("payment-frame");

    private IFrameLocator Frame => Page.FrameLocator("[data-testid='payment-frame']");

    public async Task<TicketPaymentStep> EnterCardAsync(string number, string expiry, string securityCode, string holder)
    {
        await Frame.GetByTestId("pay-card").FillAsync(number);
        await Frame.GetByTestId("pay-expiry").FillAsync(expiry);
        await Frame.GetByTestId("pay-cvc").FillAsync(securityCode);
        await Frame.GetByTestId("pay-holder").FillAsync(holder);
        await Frame.GetByTestId("pay-submit").ClickAsync();
        return this;
    }

    public async Task<IReadOnlyDictionary<string, string>> CardErrorsAsync()
    {
        var errors = Frame.Locator("[id^='pay-'][id$='-error']");
        await Assertions.Expect(errors.First).ToBeVisibleAsync();
        var pairs = await errors.EvaluateAllAsync<string[][]>("errors => errors.map(error => [error.id, error.textContent])");
        return pairs.ToDictionary(pair => pair[0]["pay-".Length..^"-error".Length], pair => pair[1]);
    }

    public async Task<string> EnterWrongCodeAsync(string code)
    {
        await SubmitCodeAsync(code);
        await Assertions.Expect(Frame.GetByTestId("pay-code")).ToHaveValueAsync(string.Empty);
        return await CodeError.InnerTextAsync();
    }

    public async Task<TicketPaymentStep> EnterWrongCodeAndLockAsync(string code)
    {
        await SubmitCodeAsync(code);
        await Assertions.Expect(Locked).ToBeVisibleAsync();
        return this;
    }

    public async Task<TicketConfirmationPage> ConfirmWithAsync(string code)
    {
        await SubmitCodeAsync(code);
        var confirmation = Pages.Create<TicketConfirmationPage>();
        await confirmation.WaitUntilLoadedAsync();
        return confirmation;
    }

    private async Task SubmitCodeAsync(string code)
    {
        await Frame.GetByTestId("pay-code").FillAsync(code);
        await Frame.GetByTestId("pay-confirm").ClickAsync();
    }
}
