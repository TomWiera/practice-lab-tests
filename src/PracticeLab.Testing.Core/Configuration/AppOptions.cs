using System.ComponentModel.DataAnnotations;

namespace PracticeLab.Testing.Core.Configuration;

public sealed class AppOptions
{
    public const string SectionName = "App";

    [Required]
    public required Uri BaseUrl { get; init; }

    [Required, RegularExpression("^(en|pl)$")]
    public string Language { get; init; } = "en";
}
