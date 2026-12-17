using Microsoft.Extensions.Configuration;

namespace PracticeLab.Testing.Core.Configuration;

public static class TestConfiguration
{
    public const string EnvironmentPrefix = "PRACTICELAB_";

    public static IConfigurationRoot Build(RunContext runContext)
    {
        ArgumentNullException.ThrowIfNull(runContext);

        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{runContext.SystemName}.json", optional: true);

        if (!runContext.IsContinuousIntegration)
        {
            builder.AddJsonFile("appsettings.Development.json", optional: true);
        }

        return builder.AddEnvironmentVariables(EnvironmentPrefix).Build();
    }
}
