using System.Globalization;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Selenium.Driver;

public sealed class DriverOptionsFactory(IOptions<BrowserOptions> browserOptions)
{
    public const string UiLocale = "en-US";

    private readonly BrowserOptions _browser = browserOptions.Value;

    public DriverOptions Create(string downloadDirectory)
    {
        DriverOptions options = _browser.Name switch
        {
            BrowserName.Chrome => Chromium(new ChromeOptions(), downloadDirectory),
            BrowserName.Edge => Chromium(new EdgeOptions(), downloadDirectory),
            BrowserName.Firefox => Firefox(downloadDirectory),
            _ => throw new NotSupportedException($"Browser {_browser.Name} is not supported."),
        };

        options.EnableDownloads = _browser.UsesGrid;
        return options;
    }

    private T Chromium<T>(T options, string downloadDirectory)
        where T : ChromiumOptions
    {
        if (_browser.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument(string.Create(CultureInfo.InvariantCulture, $"--window-size={_browser.WindowWidth},{_browser.WindowHeight}"));
        options.AddArgument("--disable-search-engine-choice-screen");
        options.AddArgument($"--lang={UiLocale}");
        options.AddUserProfilePreference("intl.accept_languages", UiLocale);
        if (!_browser.UsesGrid)
        {
            options.AddUserProfilePreference("download.default_directory", downloadDirectory);
            options.AddUserProfilePreference("download.prompt_for_download", false);
        }

        options.PageLoadStrategy = PageLoadStrategy.Normal;
        return options;
    }

    private FirefoxOptions Firefox(string downloadDirectory)
    {
        var options = new FirefoxOptions();
        if (_browser.Headless)
        {
            options.AddArgument("-headless");
        }

        options.AddArgument(string.Create(CultureInfo.InvariantCulture, $"--width={_browser.WindowWidth}"));
        options.AddArgument(string.Create(CultureInfo.InvariantCulture, $"--height={_browser.WindowHeight}"));
        options.SetPreference("intl.locale.requested", UiLocale);
        options.SetPreference("intl.accept_languages", UiLocale);
        options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "text/markdown");
        if (!_browser.UsesGrid)
        {
            options.SetPreference("browser.download.folderList", 2);
            options.SetPreference("browser.download.dir", downloadDirectory);
        }

        return options;
    }
}
