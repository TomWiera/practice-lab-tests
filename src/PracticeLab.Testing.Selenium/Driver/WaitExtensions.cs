using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PracticeLab.Testing.Selenium.Driver;

public static class WaitExtensions
{
    public static IWebElement UntilVisible(this WebDriverWait wait, By locator)
    {
        ArgumentNullException.ThrowIfNull(wait);
        wait.Message = $"{locator} to be visible";
        return wait.Until(driver => driver.FindElement(locator) is { Displayed: true } element ? element : null)!;
    }

    public static IWebElement UntilClickable(this WebDriverWait wait, By locator)
    {
        ArgumentNullException.ThrowIfNull(wait);
        wait.Message = $"{locator} to be clickable";
        return wait.Until(driver => driver.FindElement(locator) is { Displayed: true, Enabled: true } element ? element : null)!;
    }

    public static void UntilGone(this WebDriverWait wait, By locator)
    {
        ArgumentNullException.ThrowIfNull(wait);
        wait.Message = $"{locator} to disappear";
        wait.Until(driver => driver.FindElements(locator).All(element => !element.Displayed));
    }

    public static IReadOnlyCollection<IWebElement> UntilCount(this WebDriverWait wait, By locator, Func<int, bool> expectedCount, string description)
    {
        ArgumentNullException.ThrowIfNull(wait);
        wait.Message = $"{locator} count to be {description}";
        return wait.Until(driver => driver.FindElements(locator) is var elements && expectedCount(elements.Count) ? elements : null)!;
    }

    public static string UntilText(this WebDriverWait wait, By locator, Func<string, bool> isExpected, string description)
    {
        ArgumentNullException.ThrowIfNull(wait);
        wait.Message = $"text of {locator} to be {description}";
        return wait.Until(driver => driver.FindElement(locator).Text is var text && isExpected(text) ? text : null)!;
    }

    public static void ClickWhenReady(this WebDriverWait wait, By locator) =>
        wait.UntilClickable(locator).ClickCentered();

    public static void TypeWhenReady(this WebDriverWait wait, By locator, string text)
    {
        ArgumentNullException.ThrowIfNull(wait);
        ArgumentNullException.ThrowIfNull(text);
        var element = wait.UntilClickable(locator);
        element.ScrollToCenter();
        element.SendKeys(Keys.Control + "a" + Keys.Control);
        element.SendKeys(text.Length == 0 ? Keys.Delete : text);
    }

    // The site scrolls smoothly, so the native scroll before a click can leave the target under the fixed header or outside the viewport.
    public static void ScrollToCenter(this IWebElement element)
    {
        var driver = (IJavaScriptExecutor)((IWrapsDriver)element).WrappedDriver;
        driver.ExecuteScript("arguments[0].scrollIntoView({ block: 'center', inline: 'nearest', behavior: 'instant' });", element);
    }

    public static void ClickCentered(this IWebElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.ScrollToCenter();
        element.Click();
    }
}
