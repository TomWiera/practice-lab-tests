using OpenQA.Selenium;

namespace PracticeLab.Testing.Selenium.Pages;

public interface IPage
{
    string Route { get; }

    void WaitUntilLoaded();
}

public abstract class BasePage(PageActions actions, IPageFactory pages) : IPage
{
    private static readonly By MainHeading = By.CssSelector("main h1");

    public abstract string Route { get; }

    protected PageActions Actions { get; } = actions;

    protected IPageFactory Pages { get; } = pages;

    protected IWebDriver Driver => Actions.Driver;

    public string Heading => Actions.TextOf(MainHeading);

    public virtual void WaitUntilLoaded() => Actions.Visible(ReadyIndicator);

    protected abstract By ReadyIndicator { get; }
}
