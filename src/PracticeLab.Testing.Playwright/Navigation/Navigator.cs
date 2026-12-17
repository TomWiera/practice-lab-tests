using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Testing.Playwright.Navigation;

public sealed class Navigator(IPage page, PageFactory pages, ILogger logger)
{
    public async Task<TPage> OpenAsync<TPage>()
        where TPage : BasePage
    {
        var target = pages.Create<TPage>();
        logger.LogInformation("Opening {Route}", target.Route);

        await page.GotoAsync(target.Route, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await target.WaitUntilLoadedAsync();
        return target;
    }
}
