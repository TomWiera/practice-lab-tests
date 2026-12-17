using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Running;
using PracticeLab.Testing.Playwright.Browser;

[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]

namespace PracticeLab.Playwright.Tests;

[SetUpFixture]
public sealed class PlaywrightRunSetup : TestRunSetupBase
{
    protected override string SuiteName => "Playwright";

    protected override void ConfigureServices(IServiceCollection services, IConfiguration configuration, RunContext runContext)
    {
    }

    [OneTimeSetUp]
    public Task WriteStorageStateAsync() =>
        StorageState.WritePreferencesAsync(TestRun.Services.GetRequiredService<IOptions<AppOptions>>().Value);
}
