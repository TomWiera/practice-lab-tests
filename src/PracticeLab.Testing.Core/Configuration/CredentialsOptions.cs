namespace PracticeLab.Testing.Core.Configuration;

public sealed class CredentialsOptions
{
    public const string SectionName = "Credentials";

    public string? ApiToken { get; init; }
}
