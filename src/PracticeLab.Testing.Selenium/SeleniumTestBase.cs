using Allure.Net.Commons;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PracticeLab.Testing.Core.Running;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Navigation;
using PracticeLab.Testing.Selenium.Reporting;

namespace PracticeLab.Testing.Selenium;

public abstract class SeleniumTestBase : TestBase
{
    protected NavigationService Navigation => Resolve<NavigationService>();

    private BrowserSession Session => Resolve<BrowserSession>();

    protected void Step(string name, Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        try
        {
            AllureApi.Step(name, action);
        }
        catch (Exception) when (Session.IsStarted)
        {
            FailureArtifacts.CaptureScreenshot(Session.Driver, $"{TestContext.CurrentContext.Test.Name} - {name}");
            throw;
        }
    }

    protected T Step<T>(string name, Func<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        T result = default!;
        Step(name, () => { result = action(); });
        return result;
    }

    [TearDown]
    public void CloseBrowser()
    {
        var session = Session;
        if (!session.IsStarted)
        {
            return;
        }

        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            FailureArtifacts.CaptureScreenshot(session.Driver, $"{TestContext.CurrentContext.Test.Name} - final state");
        }

        session.Close();
    }
}
