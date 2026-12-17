using Allure.NUnit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using PracticeLab.Testing.Core.TestData;

namespace PracticeLab.Testing.Core.Running;

[AllureNUnit]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class TestBase
{
    private TestScope? _scope;

    protected TestScope Scope => _scope ?? throw new InvalidOperationException("The test scope is created in SetUp.");

    protected ILogger Logger => Scope.Logger;

    protected TestDataFactory TestData => Scope.Services.GetRequiredService<TestDataFactory>();

    protected CleanupRegistry Cleanup => Scope.Services.GetRequiredService<CleanupRegistry>();

    protected T Resolve<T>()
        where T : notnull => Scope.Services.GetRequiredService<T>();

    [SetUp]
    public void BeginTestScope() => _scope = TestScope.Begin();

    [TearDown]
    public async Task EndTestScope()
    {
        if (_scope is not null)
        {
            await _scope.DisposeAsync();
        }
    }
}
