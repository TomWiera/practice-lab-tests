using Microsoft.Extensions.DependencyInjection;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Navigation;
using PracticeLab.Testing.Selenium.Pages;
using PracticeLab.Testing.Selenium.Reporting;

namespace PracticeLab.Testing.Selenium;

public static class SeleniumServiceCollectionExtensions
{
    public static IServiceCollection AddPracticeLabSelenium(this IServiceCollection services)
    {
        services.AddSingleton<DriverOptionsFactory>();
        services.AddSingleton<IWebDriverFactory, WebDriverFactory>();
        services.AddSingleton<WaitFactory>();

        services.AddScoped<BrowserSession>();
        services.AddScoped<Downloads>();
        services.AddScoped<AccessibilityScanner>();
        services.AddScoped<PageActions>();
        services.AddScoped<IPageFactory, PageFactory>();
        services.AddScoped<NavigationService>();

        return services;
    }
}
