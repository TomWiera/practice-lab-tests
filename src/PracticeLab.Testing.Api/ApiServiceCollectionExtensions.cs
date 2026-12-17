using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using PracticeLab.Testing.Api.Auth;
using PracticeLab.Testing.Api.Clients;

namespace PracticeLab.Testing.Api;

public static class ApiServiceCollectionExtensions
{
    private static readonly HttpStatusCode[] GatewayFailures =
    [
        HttpStatusCode.BadGateway,
        HttpStatusCode.ServiceUnavailable,
        HttpStatusCode.GatewayTimeout,
    ];

    public static IServiceCollection AddPracticeLabApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ApiOptions>()
            .Bind(configuration.GetSection(ApiOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ITokenProvider, ConfiguredTokenProvider>();
        services.AddTransient<BearerTokenHandler>();

        services.AddHttpClient<HttpBinClient>(ConfigureClient)
            .AddHttpMessageHandler<BearerTokenHandler>()
            .AddResilienceHandler("gateway-retry", (pipeline, context) =>
            {
                var api = context.ServiceProvider.GetRequiredService<IOptions<ApiOptions>>().Value;
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = api.GatewayRetries,
                    Delay = TimeSpan.FromMilliseconds(500),
                    BackoffType = DelayBackoffType.Exponential,
                    ShouldHandle = args => ValueTask.FromResult(
                        args.Outcome.Exception is HttpRequestException
                        || (args.Outcome.Result is { } response && GatewayFailures.Contains(response.StatusCode))),
                });
            });

        services.AddHttpClient<RawApiClient>(ConfigureClient);

        return services;
    }

    private static void ConfigureClient(IServiceProvider services, HttpClient client)
    {
        var api = services.GetRequiredService<IOptions<ApiOptions>>().Value;
        client.BaseAddress = api.BaseUrl;
        client.Timeout = TimeSpan.FromSeconds(api.TimeoutSeconds);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("PracticeLab.Tests/1.0");
    }
}
