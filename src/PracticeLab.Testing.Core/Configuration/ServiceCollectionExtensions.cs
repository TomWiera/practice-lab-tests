using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PracticeLab.Testing.Core.Running;
using PracticeLab.Testing.Core.TestData;

namespace PracticeLab.Testing.Core.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPracticeLabCore(
        this IServiceCollection services,
        IConfiguration configuration,
        RunContext runContext)
    {
        services.AddSingleton(configuration);
        services.AddSingleton(runContext);
        services.AddSingleton<RunSummary>();

        services.AddOptions<AppOptions>()
            .Bind(configuration.GetSection(AppOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<BrowserOptions>()
            .Bind(configuration.GetSection(BrowserOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CredentialsOptions>()
            .Bind(configuration.GetSection(CredentialsOptions.SectionName));

        services.AddLogging(logging => logging
            .SetMinimumLevel(LogLevel.Warning)
            .AddFilter("PracticeLab", LogLevel.Information)
            .AddSimpleConsole(console =>
            {
                console.SingleLine = true;
                console.TimestampFormat = "HH:mm:ss.fff ";
            }));

        services.AddScoped<TestDataSeed>();
        services.AddScoped<TestDataFactory>();
        services.AddScoped<CleanupRegistry>();

        return services;
    }
}
