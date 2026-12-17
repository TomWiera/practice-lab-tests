namespace PracticeLab.Testing.Core.Configuration;

public sealed record RunContext(string SystemName, bool IsContinuousIntegration)
{
    public const string DefaultSystem = "Production";

    public static RunContext FromEnvironment()
    {
        var system = Environment.GetEnvironmentVariable($"{TestConfiguration.EnvironmentPrefix}SYSTEM");
        return new RunContext(
            string.IsNullOrWhiteSpace(system) ? DefaultSystem : system,
            IsSet("CI") || IsSet("GITHUB_ACTIONS") || IsSet("TF_BUILD"));
    }

    private static bool IsSet(string variable) =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable));
}
