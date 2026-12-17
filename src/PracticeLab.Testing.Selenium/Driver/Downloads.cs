using Microsoft.Extensions.Options;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Polling;

namespace PracticeLab.Testing.Selenium.Driver;

public sealed class Downloads(BrowserSession session, IOptions<BrowserOptions> browserOptions)
{
    private static readonly string[] PartialDownloadExtensions = [".crdownload", ".part", ".tmp"];

    public async Task<FileInfo> WaitForFileAsync(string searchPattern, CancellationToken cancellationToken = default)
    {
        var directory = new DirectoryInfo(session.DownloadDirectory);

        var files = await Poll.UntilAsync(
            () => directory.Exists ? directory.GetFiles(searchPattern) : [],
            found => found.Length == 1 && !PartialDownloadExtensions.Contains(found[0].Extension, StringComparer.OrdinalIgnoreCase) && found[0].Length > 0,
            browserOptions.Value.DefaultTimeout,
            $"a completed download matching '{searchPattern}' in {directory.FullName}",
            cancellationToken: cancellationToken);

        return files[0];
    }
}
