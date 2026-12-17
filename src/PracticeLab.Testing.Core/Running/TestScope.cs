using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PracticeLab.Testing.Core.Scenarios;
using PracticeLab.Testing.Core.TestData;

namespace PracticeLab.Testing.Core.Running;

public sealed class TestScope : IAsyncDisposable
{
    private readonly AsyncServiceScope _scope;

    private TestScope(AsyncServiceScope scope, ILogger logger)
    {
        _scope = scope;
        Logger = logger;
    }

    public IServiceProvider Services => _scope.ServiceProvider;

    public ILogger Logger { get; }

    public int Seed => Services.GetRequiredService<TestDataSeed>().Value;

    public static TestScope Begin()
    {
        var scope = TestRun.Services.CreateAsyncScope();
        var test = TestContext.CurrentContext.Test;
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger($"PracticeLab.{TestRun.SuiteName}.{test.ClassName?.Split('.').Last()}");

        var testScope = new TestScope(scope, logger);
        logger.LogInformation("Starting {Scenario} {Test} with data seed {Seed}", ScenarioIdOf(test), test.Name, testScope.Seed);
        return testScope;
    }

    public async ValueTask DisposeAsync()
    {
        var context = TestContext.CurrentContext;
        var status = context.Result.Outcome.Status switch
        {
            TestStatus.Passed => OutcomeStatus.Passed,
            TestStatus.Skipped or TestStatus.Inconclusive => OutcomeStatus.Skipped,
            _ => OutcomeStatus.Failed,
        };

        if (status == OutcomeStatus.Failed)
        {
            Logger.LogError(
                "{Test} failed. Reproduce the data with {Variable}={Seed}",
                context.Test.Name,
                TestDataSeed.EnvironmentVariable,
                Seed);
        }

        await Services.GetRequiredService<CleanupRegistry>().RunAsync();

        Services.GetRequiredService<RunSummary>()
            .Record(new TestOutcome(ScenarioIdOf(context.Test), context.Test.Name, status, Seed));

        await _scope.DisposeAsync();
    }

    private static string ScenarioIdOf(TestContext.TestAdapter test) =>
        test.Properties.Get(ScenarioAttribute.PropertyName) as string
        ?? ScenarioIdDeclaredOn(test.ClassName, test.MethodName)
        ?? "unassigned";

    private static string? ScenarioIdDeclaredOn(string? className, string? methodName)
    {
        if (className is null || methodName is null)
        {
            return null;
        }

        return AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType(className))
            .FirstOrDefault(type => type is not null)
            ?.GetMethod(methodName)
            ?.GetCustomAttribute<ScenarioAttribute>()
            ?.Id;
    }
}
