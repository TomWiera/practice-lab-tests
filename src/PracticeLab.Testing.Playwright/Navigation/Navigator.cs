using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Testing.Playwright.Navigation;

public sealed class Navigator(IPage page, PageFactory pages, ILogger logger)
{
    public Task<TPage> OpenAsync<TPage>()
        where TPage : BasePage => OpenAsync<TPage>(query: null);

    public async Task<TPage> OpenAsync<TPage>(string? query)
        where TPage : BasePage
    {
        var target = pages.Create<TPage>();
        var address = string.IsNullOrEmpty(query) ? target.Route : $"{target.Route}?{query}";
        logger.LogInformation("Opening {Route}", address);

        await page.GotoAsync(address, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await target.WaitUntilLoadedAsync();
        return target;
    }
}
