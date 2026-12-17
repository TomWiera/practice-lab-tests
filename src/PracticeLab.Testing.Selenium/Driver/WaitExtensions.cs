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
        wait.UntilClickable(locator).Click();

    public static void TypeWhenReady(this WebDriverWait wait, By locator, string text)
    {
        var element = wait.UntilClickable(locator);
        element.SendKeys(Keys.Control + "a" + Keys.Control);
        element.SendKeys(Keys.Delete + text);
    }
}
