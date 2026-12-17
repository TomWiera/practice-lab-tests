namespace PracticeLab.Testing.Core.Application;

public static class IssueBoard
{
    public const int MinimumTitleLength = 8;

    public static IReadOnlyList<string> SeededOpenIssueIds { get; } = ["QO-1042", "QO-1039"];

    public static class StatusValue
    {
        public const string All = "all";
        public const string Open = "open";
        public const string InProgress = "in-progress";
        public const string Resolved = "resolved";
    }
}
