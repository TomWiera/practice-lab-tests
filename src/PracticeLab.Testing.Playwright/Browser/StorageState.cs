using System.Text.Json;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Playwright.Browser;

public static class StorageState
{
    public static string FilePath { get; } = Path.Combine(AppContext.BaseDirectory, "playwright", "storage-state.json");

    public static async Task WritePreferencesAsync(AppOptions app, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(app);

        var state = new
        {
            cookies = Array.Empty<object>(),
            origins = new[]
            {
                new
                {
                    origin = app.BaseUrl.GetLeftPart(UriPartial.Authority),
                    localStorage = new[] { new { name = "language", value = app.Language } },
                },
            },
        };

        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        await using var file = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(file, state, cancellationToken: cancellationToken);
    }
}
