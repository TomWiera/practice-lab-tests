using Allure.Net.Commons;
using Allure.NUnit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Running;
using PracticeLab.Testing.Core.TestData;
using PracticeLab.Testing.Playwright.Browser;
using PracticeLab.Testing.Playwright.Navigation;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Testing.Playwright;

[AllureNUnit]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class PlaywrightTestBase : PageTest
{
    private TestScope? _scope;

    protected TestScope Scope => _scope ?? throw new InvalidOperationException("The test scope is created in SetUp.");

    protected ILogger Logger => Scope.Logger;

    protected TestDataFactory TestData => Scope.Services.GetRequiredService<TestDataFactory>();

    protected CleanupRegistry Cleanup => Scope.Services.GetRequiredService<CleanupRegistry>();

    protected Navigator Navigation { get; private set; } = null!;

    public override BrowserNewContextOptions ContextOptions()
    {
        var browser = TestRun.Services.GetRequiredService<IOptions<BrowserOptions>>().Value;
        var app = TestRun.Services.GetRequiredService<IOptions<AppOptions>>().Value;

        return new BrowserNewContextOptions
        {
            BaseURL = app.BaseUrl.ToString(),
            Locale = "en-US",
            StorageStatePath = StorageState.FilePath,
            ViewportSize = new ViewportSize { Width = browser.WindowWidth, Height = browser.WindowHeight },
        };
    }

    [SetUp]
    public async Task BeginTestAsync()
    {
        _scope = TestScope.Begin();

        var browser = Scope.Services.GetRequiredService<IOptions<BrowserOptions>>().Value;
        Page.SetDefaultTimeout((float)browser.DefaultTimeout.TotalMilliseconds);
        Page.SetDefaultNavigationTimeout((float)browser.NavigationTimeout.TotalMilliseconds);
        SetDefaultExpectTimeout((float)browser.DefaultTimeout.TotalMilliseconds);

        Navigation = new Navigator(Page, new PageFactory(Scope.Services, Page), Logger);

        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Title = TestContext.CurrentContext.Test.FullName,
            Screenshots = true,
            Snapshots = true,
            Sources = true,
        });
    }

    [TearDown]
    public async Task EndTestAsync()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        var artifactName = string.Concat(TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "playwright-traces");

        string? tracePath = null;
        if (failed)
        {
            Directory.CreateDirectory(directory);
            tracePath = Path.Combine(directory, $"{artifactName}.zip");

            var screenshot = await Page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
            AllureApi.AddAttachment("final state", "image/png", screenshot, "png");
        }

        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });

        if (tracePath is not null)
        {
            TestContext.AddTestAttachment(tracePath, "Playwright trace");
        }

        if (_scope is not null)
        {
            await _scope.DisposeAsync();
        }
    }

    protected static Task StepAsync(string name, Func<Task> action) => AllureApi.Step(name, action);

    protected static Task<T> StepAsync<T>(string name, Func<Task<T>> action) => AllureApi.Step(name, action);
}
