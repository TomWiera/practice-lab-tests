using Microsoft.Playwright;

namespace PracticeLab.Testing.Playwright.Pages;

public abstract class BasePage(IPage page, PageFactory pages)
{
    public abstract string Route { get; }

    protected IPage Page { get; } = page;

    protected PageFactory Pages { get; } = pages;

    public ILocator Heading => Page.GetByRole(AriaRole.Heading, new() { Level = 1 });

    public virtual Task WaitUntilLoadedAsync() => Assertions.Expect(ReadyIndicator).ToBeVisibleAsync();

    protected abstract ILocator ReadyIndicator { get; }
}
