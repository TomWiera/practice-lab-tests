using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Running;
using PracticeLab.Testing.Selenium;

[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]

namespace PracticeLab.Selenium.Tests;

[SetUpFixture]
public sealed class SeleniumRunSetup : TestRunSetupBase
{
    protected override string SuiteName => "Selenium";

    protected override void ConfigureServices(IServiceCollection services, IConfiguration configuration, RunContext runContext) =>
        services.AddPracticeLabSelenium();
}
