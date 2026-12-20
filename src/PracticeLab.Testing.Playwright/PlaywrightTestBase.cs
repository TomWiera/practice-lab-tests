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
    private const float ScreenshotTimeoutMs = 5_000;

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

    protected async Task<Navigator> OpenTabAsync()
    {
        var tab = await Context.NewPageAsync();
        return new Navigator(tab, new PageFactory(Scope.Services, tab), Logger);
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
        try
        {
            await SaveFailureArtifactsAsync();
        }
        finally
        {
            if (_scope is not null)
            {
                await _scope.DisposeAsync();
            }
        }
    }

    private async Task SaveFailureArtifactsAsync()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        if (!failed)
        {
            await Context.Tracing.StopAsync();
            return;
        }

        var artifactName = string.Concat(TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "playwright-traces");
        Directory.CreateDirectory(directory);
        var tracePath = Path.Combine(directory, $"{artifactName}.zip");

        try
        {
            var screenshot = await Page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true, Timeout = ScreenshotTimeoutMs });
            AllureApi.AddAttachment("final state", "image/png", screenshot, "png");
        }
        catch (TimeoutException exception)
        {
            Logger.LogWarning("Final screenshot skipped: {Reason}", exception.Message);
        }

        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
        TestContext.AddTestAttachment(tracePath, "Playwright trace");
    }

    protected static Task StepAsync(string name, Func<Task> action) => AllureApi.Step(name, action);

    protected static Task<T> StepAsync<T>(string name, Func<Task<T>> action) => AllureApi.Step(name, action);
}
