using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Core.Running;

public abstract class TestRunSetupBase
{
    protected abstract string SuiteName { get; }

    protected abstract void ConfigureServices(IServiceCollection services, IConfiguration configuration, RunContext runContext);

    [OneTimeSetUp]
    public async Task StartRunAsync()
    {
        var runContext = RunContext.FromEnvironment();
        var configuration = TestConfiguration.Build(runContext);

        var services = new ServiceCollection();
        services.AddPracticeLabCore(configuration, runContext);
        ConfigureServices(services, configuration, runContext);

        var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true,
        });
        await provider.GetRequiredService<IAsyncStartupValidator>().ValidateAsync();

        TestRun.Start(SuiteName, provider);

        provider.GetRequiredService<ILoggerFactory>()
            .CreateLogger($"PracticeLab.{SuiteName}")
            .LogInformation("Run started for {System} (CI: {IsCi})", runContext.SystemName, runContext.IsContinuousIntegration);
    }

    [OneTimeTearDown]
    public async Task FinishRun()
    {
        var summary = TestRun.Services.GetRequiredService<RunSummary>();
        var runContext = TestRun.Services.GetRequiredService<RunContext>();
        var report = summary.Render(SuiteName, runContext);

        await TestContext.Progress.WriteLineAsync(report);
        await RunSummary.AppendToCiSummaryAsync(report);

        await TestRun.StopAsync();
    }
}
