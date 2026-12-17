using Microsoft.Extensions.DependencyInjection;

namespace PracticeLab.Testing.Core.Running;

public static class TestRun
{
    private static ServiceProvider? _services;

    public static string SuiteName { get; private set; } = "Tests";

    public static IServiceProvider Services =>
        _services ?? throw new InvalidOperationException(
            "The test run has not been started. Each test assembly needs a [SetUpFixture] deriving from TestRunSetupBase.");

    internal static void Start(string suiteName, ServiceProvider services)
    {
        SuiteName = suiteName;
        _services = services;
    }

    internal static async Task StopAsync()
    {
        if (_services is not null)
        {
            await _services.DisposeAsync();
            _services = null;
        }
    }
}
