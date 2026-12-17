namespace PracticeLab.Testing.Api.Models;

public sealed record EchoResponse(
    IReadOnlyDictionary<string, string> Args,
    IReadOnlyDictionary<string, string> Headers,
    Uri Url);

public sealed record EchoResponse<TPayload>(
    IReadOnlyDictionary<string, string> Headers,
    TPayload? Json);

public sealed record BearerResponse(bool Authenticated, string Token);

public sealed record TicketPayload(string Title, string Priority, IReadOnlyList<string> Labels);
