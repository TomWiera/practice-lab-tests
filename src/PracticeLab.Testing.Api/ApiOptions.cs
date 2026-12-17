using System.ComponentModel.DataAnnotations;

namespace PracticeLab.Testing.Api;

public sealed class ApiOptions
{
    public const string SectionName = "Api";

    [Required]
    public required Uri BaseUrl { get; init; }

    [Range(1, 120)]
    public int TimeoutSeconds { get; init; } = 15;

    [Range(1, 5)]
    public int GatewayRetries { get; init; } = 2;
}
