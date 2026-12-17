namespace PracticeLab.Testing.Core.Application;

public sealed record AccessibilityViolation(string RuleId, string Impact, string Help, IReadOnlyList<string> Targets)
{
    public static IReadOnlyList<string> WcagTags { get; } = ["wcag2a", "wcag2aa"];

    public bool IsBlocking => Impact is "serious" or "critical";

    public override string ToString() => $"{RuleId} ({Impact}): {Help} -> {string.Join(", ", Targets)}";
}
