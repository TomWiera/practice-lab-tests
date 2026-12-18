using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Selenium.Driver;

public interface IWebDriverFactory
{
    IWebDriver Create(string downloadDirectory);
}

public sealed class WebDriverFactory(
    DriverOptionsFactory optionsFactory,
    IOptions<BrowserOptions> browserOptions,
    ILogger<WebDriverFactory> logger) : IWebDriverFactory
{
    private const int StartAttempts = 3;

    public IWebDriver Create(string downloadDirectory)
    {
        var options = optionsFactory.Create(downloadDirectory);
        var browser = browserOptions.Value;

        var driver = InfrastructureRetry.Execute(
            () => browser.GridUrl is { } grid ? new RemoteWebDriver(grid, options) : Start(browser.Name, options),
            StartAttempts,
            attempt => logger.LogWarning("Browser {Browser} failed to start (attempt {Attempt})", browser.Name, attempt));

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        driver.Manage().Timeouts().PageLoad = browser.NavigationTimeout;
        logger.LogInformation("Started {Browser} (headless: {Headless}, grid: {Grid})", browser.Name, browser.Headless, browser.GridUrl?.ToString() ?? "none");
        return driver;
    }

    private static WebDriver Start(BrowserName browser, DriverOptions options) => browser switch
    {
        BrowserName.Chrome => new ChromeDriver((ChromeOptions)options),
        BrowserName.Edge => new EdgeDriver((EdgeOptions)options),
        BrowserName.Firefox => new FirefoxDriver((FirefoxOptions)options),
        _ => throw new NotSupportedException($"Browser {browser} is not supported."),
    };
}
