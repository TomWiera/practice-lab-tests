using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Running;

namespace PracticeLab.Testing.Selenium.Driver;

public sealed class BrowserSession : IDisposable
{
    private readonly Lazy<IWebDriver> _driver;

    public BrowserSession(IWebDriverFactory driverFactory, IOptions<BrowserOptions> browserOptions, CleanupRegistry cleanup)
    {
        ArgumentNullException.ThrowIfNull(browserOptions);
        ArgumentNullException.ThrowIfNull(cleanup);

        DownloadDirectory = Path.Combine(
            Path.GetFullPath(browserOptions.Value.DownloadDirectory, AppContext.BaseDirectory),
            Guid.NewGuid().ToString("N"));

        _driver = new Lazy<IWebDriver>(() =>
        {
            Directory.CreateDirectory(DownloadDirectory);
            cleanup.Register($"download directory {DownloadDirectory}", () => Directory.Delete(DownloadDirectory, recursive: true));
            return driverFactory.Create(DownloadDirectory);
        });
    }

    public string DownloadDirectory { get; }

    public IWebDriver Driver => _driver.Value;

    public bool IsStarted => _driver.IsValueCreated;

    public bool IsClosed { get; private set; }

    public void Close()
    {
        if (_driver.IsValueCreated && !IsClosed)
        {
            IsClosed = true;
            _driver.Value.Quit();
            _driver.Value.Dispose();
        }
    }

    public void Dispose() => Close();
}
