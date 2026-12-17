using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PracticeLab.Testing.Api;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Running;

[assembly: Parallelizable(ParallelScope.Fixtures)]

namespace PracticeLab.Api.Tests;

[SetUpFixture]
public sealed class ApiRunSetup : TestRunSetupBase
{
    protected override string SuiteName => "Api";

    protected override void ConfigureServices(IServiceCollection services, IConfiguration configuration, RunContext runContext) =>
        services.AddPracticeLabApi(configuration);
}
