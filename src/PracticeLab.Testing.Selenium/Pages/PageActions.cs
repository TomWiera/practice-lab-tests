using System.Globalization;
using Microsoft.Extensions.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using PracticeLab.Testing.Selenium.Driver;

namespace PracticeLab.Testing.Selenium.Pages;

public sealed class PageActions(BrowserSession session, WaitFactory waitFactory, ILogger<PageActions> logger)
{
    public IWebDriver Driver => session.Driver;

    public WebDriverWait Wait(TimeSpan? timeout = null) => waitFactory.Create(Driver, timeout);

    public IWebElement Visible(By locator) => Wait().UntilVisible(locator);

    public void Click(By locator)
    {
        logger.LogDebug("Click {Locator}", locator);
        Wait().ClickWhenReady(locator);
    }

    public void Fill(By locator, string text)
    {
        logger.LogDebug("Fill {Locator}", locator);
        Wait().TypeWhenReady(locator, text);
    }

    public void FillAndVerify(By locator, string text, string? expectedValue = null)
    {
        Fill(locator, text);
        WaitForValue(locator, expectedValue ?? text);
    }

    public void FillCharacterByCharacter(By locator, string text)
    {
        Wait().TypeWhenReady(locator, string.Empty);
        foreach (var character in text)
        {
            var field = Wait().UntilClickable(locator);
            field.ClickCentered();
            field.SendKeys(Keys.End + character);
        }

        WaitForValue(locator, text);
    }

    public void Select(By locator, string visibleText) =>
        new SelectElement(Wait().UntilClickable(locator)).SelectByText(visibleText);

    public void SelectValue(By locator, string value) =>
        new SelectElement(Wait().UntilClickable(locator)).SelectByValue(value);

    public void SetChecked(By locator, bool isChecked)
    {
        var checkbox = Wait().UntilClickable(locator);
        if (checkbox.Selected != isChecked)
        {
            checkbox.ClickCentered();
        }
    }

    public string TextOf(By locator) => Visible(locator).Text;

    public string ValueOf(By locator) => Visible(locator).GetDomProperty("value") ?? string.Empty;

    public bool IsDisplayed(By locator) => Driver.FindElements(locator).Any(element => element.Displayed);

    public string WaitForText(By locator, string expected) =>
        Wait().UntilText(locator, text => text.Contains(expected, StringComparison.Ordinal), $"containing '{expected}'");

    public string WaitForExactText(By locator, string expected) =>
        Wait().UntilText(locator, text => text.Trim() == expected, $"'{expected}'");

    public void WaitUntilGone(By locator) => Wait().UntilGone(locator);

    public IReadOnlyCollection<IWebElement> WaitForCount(By locator, Func<int, bool> expectedCount, string description) =>
        Wait().UntilCount(locator, expectedCount, description);

    // Native date pickers have no keyboard format shared by all browsers, so the value is set the way Playwright's Fill sets it.
    public void SetDate(By locator, DateOnly date)
    {
        var value = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var field = Wait().UntilClickable(locator);
        field.ScrollToCenter();
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            """
            const [input, value] = arguments;
            Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value').set.call(input, value);
            input.dispatchEvent(new Event('input', { bubbles: true }));
            input.dispatchEvent(new Event('change', { bubbles: true }));
            """,
            field,
            value);
        WaitForValue(locator, value);
    }

    private void WaitForValue(By locator, string expected)
    {
        var wait = Wait();
        wait.Message = $"value of {locator} to be '{expected}'";
        wait.Until(driver => driver.FindElement(locator).GetDomProperty("value") == expected);
    }
}
