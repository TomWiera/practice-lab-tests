using OpenQA.Selenium;

namespace PracticeLab.Testing.Selenium.Pages;

public static class Locate
{
    public static By TestId(string testId) => By.CssSelector($"[data-testid='{testId}']");

    public static By TestIdPrefix(string prefix) => By.CssSelector($"[data-testid^='{prefix}']");

    public static By Button(string text) => By.XPath($"//button[normalize-space()='{text}']");

    public static By Label(string text) => By.XPath($"//label[normalize-space()='{text}']");
}
