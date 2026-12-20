using System.Text.RegularExpressions;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed partial class TicketConfirmationPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.TicketRush;

    public ILocator Title => Page.Locator("#done-title");

    public ILocator Tickets => Page.GetByTestId("order-tickets").GetByRole(AriaRole.Listitem);

    public ILocator Total => Page.GetByTestId("order-total");

    protected override ILocator ReadyIndicator => Page.GetByTestId("order-number");

    public async Task<string> OrderNumberAsync() =>
        OrderPattern().Match(await ReadyIndicator.InnerTextAsync()).Value;

    public Task<IDownload> DownloadTicketAsync() =>
        Page.RunAndWaitForDownloadAsync(() => Page.GetByTestId("download-ticket").ClickAsync());

    public async Task<TicketRushPage> BuyMoreAsync()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Buy more tickets" }).ClickAsync();
        var rush = Pages.Create<TicketRushPage>();
        await rush.WaitUntilLoadedAsync();
        return rush;
    }

    [GeneratedRegex(@"TR-\d{6}")]
    private static partial Regex OrderPattern();
}
