using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using PracticeLab.Testing.Core.Configuration;

namespace PracticeLab.Testing.Core.Running;

public sealed class RunSummary
{
    private readonly ConcurrentQueue<TestOutcome> _outcomes = new();
    private readonly DateTimeOffset _startedAt = DateTimeOffset.UtcNow;

    public void Record(TestOutcome outcome) => _outcomes.Enqueue(outcome);

    public string Render(string suiteName, RunContext runContext)
    {
        ArgumentNullException.ThrowIfNull(runContext);

        var outcomes = _outcomes.ToArray();
        var failed = outcomes.Where(o => o.Status == OutcomeStatus.Failed).ToArray();
        var duration = DateTimeOffset.UtcNow - _startedAt;
        var culture = CultureInfo.InvariantCulture;

        var report = new StringBuilder()
            .AppendLine(culture, $"### {suiteName} run summary ({runContext.SystemName})")
            .AppendLine()
            .AppendLine("| Passed | Failed | Skipped | Duration |")
            .AppendLine("|---:|---:|---:|---:|")
            .AppendLine(culture, $"| {Count(outcomes, OutcomeStatus.Passed)} | {failed.Length} | {Count(outcomes, OutcomeStatus.Skipped)} | {duration:mm\\:ss} |");

        if (failed.Length > 0)
        {
            report.AppendLine().AppendLine("Failed scenarios:");
            foreach (var outcome in failed.OrderBy(o => o.ScenarioId, StringComparer.Ordinal))
            {
                report.AppendLine(culture, $"- `{outcome.ScenarioId}` {outcome.TestName} (data seed {outcome.Seed})");
            }
        }

        return report.ToString();
    }

    public static async Task AppendToCiSummaryAsync(string report)
    {
        var path = Environment.GetEnvironmentVariable("GITHUB_STEP_SUMMARY");
        if (!string.IsNullOrEmpty(path))
        {
            await File.AppendAllTextAsync(path, report + Environment.NewLine);
        }
    }

    private static int Count(IEnumerable<TestOutcome> outcomes, OutcomeStatus status) =>
        outcomes.Count(o => o.Status == status);
}

public sealed record TestOutcome(string ScenarioId, string TestName, OutcomeStatus Status, int Seed);

public enum OutcomeStatus
{
    Passed,
    Failed,
    Skipped,
}
