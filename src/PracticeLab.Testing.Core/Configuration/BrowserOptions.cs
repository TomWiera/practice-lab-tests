using System.ComponentModel.DataAnnotations;

namespace PracticeLab.Testing.Core.Configuration;

public sealed class BrowserOptions
{
    public const string SectionName = "Browser";

    public BrowserName Name { get; init; } = BrowserName.Chrome;

    public bool Headless { get; init; } = true;

    public Uri? GridUrl { get; init; }

    [Range(1, 120)]
    public int DefaultTimeoutSeconds { get; init; } = 10;

    [Range(1, 120)]
    public int NavigationTimeoutSeconds { get; init; } = 30;

    [Range(320, 3840)]
    public int WindowWidth { get; init; } = 1366;

    [Range(320, 2160)]
    public int WindowHeight { get; init; } = 900;

    [Required]
    public string DownloadDirectory { get; init; } = "downloads";

    public bool UsesGrid => GridUrl is not null;

    public TimeSpan DefaultTimeout => TimeSpan.FromSeconds(DefaultTimeoutSeconds);

    public TimeSpan NavigationTimeout => TimeSpan.FromSeconds(NavigationTimeoutSeconds);
}

public enum BrowserName
{
    Chrome,
    Edge,
    Firefox,
}
