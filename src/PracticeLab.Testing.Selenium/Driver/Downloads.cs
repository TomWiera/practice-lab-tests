using System.IO.Enumeration;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Configuration;
using PracticeLab.Testing.Core.Polling;

namespace PracticeLab.Testing.Selenium.Driver;

public sealed class Downloads(BrowserSession session, IOptions<BrowserOptions> browserOptions)
{
    private static readonly string[] PartialDownloadExtensions = [".crdownload", ".part", ".tmp"];

    public async Task<FileInfo> WaitForFileAsync(string searchPattern, CancellationToken cancellationToken = default)
    {
        if (session.Driver is IHasDownloads remote && browserOptions.Value.UsesGrid)
        {
            var name = await Poll.UntilAsync(
                () => remote.GetDownloadableFiles().FirstOrDefault(file => IsCompleted(file) && FileSystemName.MatchesSimpleExpression(searchPattern, file)),
                found => found is not null,
                browserOptions.Value.DefaultTimeout,
                $"a completed download matching '{searchPattern}' on the grid node",
                cancellationToken: cancellationToken);

            remote.DownloadFile(name!, session.DownloadDirectory);
            return new FileInfo(Path.Combine(session.DownloadDirectory, name!));
        }

        var directory = new DirectoryInfo(session.DownloadDirectory);
        var files = await Poll.UntilAsync(
            () => directory.Exists ? directory.GetFiles(searchPattern) : [],
            found => found.Length == 1 && IsCompleted(found[0].Name) && found[0].Length > 0,
            browserOptions.Value.DefaultTimeout,
            $"a completed download matching '{searchPattern}' in {directory.FullName}",
            cancellationToken: cancellationToken);

        return files[0];
    }

    private static bool IsCompleted(string fileName) =>
        !PartialDownloadExtensions.Contains(Path.GetExtension(fileName), StringComparer.OrdinalIgnoreCase);
}
