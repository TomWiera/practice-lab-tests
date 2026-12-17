using System.Net.Http.Headers;
using System.Text;

namespace PracticeLab.Testing.Api.Clients;

public sealed class RawApiClient(HttpClient http)
{
    public async Task<HttpResponseMessage> GetAsync(
        string relativePath,
        AuthenticationHeaderValue? authorization = null,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(relativePath, UriKind.Relative));
        request.Headers.Authorization = authorization;
        return await http.SendAsync(request, cancellationToken);
    }

    public async Task<HttpResponseMessage> PostAsync(
        string relativePath,
        string body,
        string mediaType,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(relativePath, UriKind.Relative));
        request.Content = new StringContent(body, Encoding.UTF8, mediaType);
        return await http.SendAsync(request, cancellationToken);
    }

    public async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(method, new Uri(relativePath, UriKind.Relative));
        return await http.SendAsync(request, cancellationToken);
    }
}
