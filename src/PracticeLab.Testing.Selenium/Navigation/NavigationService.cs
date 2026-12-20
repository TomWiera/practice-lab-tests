using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Testing.Selenium.Navigation;

public sealed class NavigationService(
    BrowserSession session,
    IPageFactory pages,
    IOptions<AppOptions> appOptions,
    ILogger<NavigationService> logger)
{
    private const string LanguageStorageKey = "language";

    private bool _languageApplied;

    public Uri UrlFor(string route) => new(appOptions.Value.BaseUrl, route);

    public string CurrentTab => session.Driver.CurrentWindowHandle;

    public TPage Open<TPage>()
        where TPage : IPage => Open<TPage>(query: null);

    public TPage Open<TPage>(string? query)
        where TPage : IPage
    {
        var page = pages.Create<TPage>();
        var url = UrlFor(string.IsNullOrEmpty(query) ? page.Route : $"{page.Route}?{query}");

        logger.LogInformation("Opening {Url}", url);
        session.Driver.Navigate().GoToUrl(url);
        ApplyLanguageOnce();

        page.WaitUntilLoaded();
        return page;
    }

    public TPage OpenInNewTab<TPage>(string? query)
        where TPage : IPage
    {
        session.Driver.SwitchTo().NewWindow(WindowType.Tab);
        return Open<TPage>(query);
    }

    public TPage SwitchToTab<TPage>(string tab)
        where TPage : IPage
    {
        session.Driver.SwitchTo().Window(tab);
        return pages.Loaded<TPage>();
    }

    private void ApplyLanguageOnce()
    {
        if (_languageApplied)
        {
            return;
        }

        var language = appOptions.Value.Language;
        var js = (IJavaScriptExecutor)session.Driver;
        var current = js.ExecuteScript("return window.localStorage.getItem(arguments[0]);", LanguageStorageKey) as string;
        if (current != language)
        {
            js.ExecuteScript("window.localStorage.setItem(arguments[0], arguments[1]);", LanguageStorageKey, language);
            session.Driver.Navigate().Refresh();
        }

        _languageApplied = true;
    }
}
