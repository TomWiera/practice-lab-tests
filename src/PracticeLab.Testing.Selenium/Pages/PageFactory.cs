using Microsoft.Extensions.DependencyInjection;

namespace PracticeLab.Testing.Selenium.Pages;

public interface IPageFactory
{
    TPage Create<TPage>()
        where TPage : IPage;

    TPage Loaded<TPage>()
        where TPage : IPage;
}

public sealed class PageFactory(IServiceProvider services) : IPageFactory
{
    public TPage Create<TPage>()
        where TPage : IPage => ActivatorUtilities.CreateInstance<TPage>(services);

    public TPage Loaded<TPage>()
        where TPage : IPage
    {
        var page = Create<TPage>();
        page.WaitUntilLoaded();
        return page;
    }
}
