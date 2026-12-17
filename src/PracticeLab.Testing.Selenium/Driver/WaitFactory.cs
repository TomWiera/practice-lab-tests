using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Selenium.Driver;

public sealed class WaitFactory(IOptions<BrowserOptions> browserOptions)
{
    public WebDriverWait Create(IWebDriver driver, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(driver, timeout ?? browserOptions.Value.DefaultTimeout)
        {
            PollingInterval = TimeSpan.FromMilliseconds(200),
        };
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        return wait;
    }
}
