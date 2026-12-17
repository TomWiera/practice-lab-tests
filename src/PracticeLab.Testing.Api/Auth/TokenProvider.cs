using Microsoft.Extensions.Options;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Api.Auth;

public interface ITokenProvider
{
    bool HasToken { get; }

    ValueTask<string> GetTokenAsync(CancellationToken cancellationToken);
}

public sealed class ConfiguredTokenProvider(IOptions<CredentialsOptions> credentials) : ITokenProvider
{
    public const string EnvironmentVariable = TestConfiguration.EnvironmentPrefix + "Credentials__ApiToken";

    public bool HasToken => !string.IsNullOrWhiteSpace(credentials.Value.ApiToken);

    public ValueTask<string> GetTokenAsync(CancellationToken cancellationToken) =>
        HasToken
            ? ValueTask.FromResult(credentials.Value.ApiToken!)
            : throw new InvalidOperationException($"No API token configured. Set {EnvironmentVariable}.");
}
