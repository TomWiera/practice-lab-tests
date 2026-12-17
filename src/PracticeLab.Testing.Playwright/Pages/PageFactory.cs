using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace PracticeLab.Testing.Playwright.Pages;

public sealed class PageFactory(IServiceProvider services, IPage page)
{
    public TPage Create<TPage>()
        where TPage : BasePage => ActivatorUtilities.CreateInstance<TPage>(services, page, this);
}
