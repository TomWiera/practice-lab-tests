using System.Net.Http.Json;
using PracticeLab.Testing.Api.Models;

namespace PracticeLab.Testing.Api.Clients;

public sealed class HttpBinClient(HttpClient http)
{
    public async Task<EchoResponse> GetEchoAsync(IReadOnlyDictionary<string, string> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var queryString = string.Join('&', query.Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
        using var response = await http.GetAsync(new Uri($"get?{queryString}", UriKind.Relative), cancellationToken);
        return await ReadAsync<EchoResponse>(response, cancellationToken);
    }

    public async Task<EchoResponse<TPayload>> PostJsonAsync<TPayload>(TPayload payload, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync(new Uri("post", UriKind.Relative), payload, cancellationToken);
        return await ReadAsync<EchoResponse<TPayload>>(response, cancellationToken);
    }

    public async Task<BearerResponse> GetBearerAsync(CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync(new Uri("bearer", UriKind.Relative), cancellationToken);
        return await ReadAsync<BearerResponse>(response, cancellationToken);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
            ?? throw new InvalidOperationException($"Response body could not be read as {typeof(T).Name}.");
    }
}
