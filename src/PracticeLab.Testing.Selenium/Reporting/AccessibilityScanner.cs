using Deque.AxeCore.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium.Driver;

namespace PracticeLab.Testing.Selenium.Reporting;

public sealed class AccessibilityScanner(BrowserSession session)
{
    public IReadOnlyList<AccessibilityViolation> Scan(string includeSelector = "main")
    {
        var result = new AxeBuilder(session.Driver)
            .WithTags([.. AccessibilityViolation.WcagTags])
            .Include(includeSelector)
            .Analyze();

        return result.Violations
            .Select(violation => new AccessibilityViolation(
                violation.Id,
                violation.Impact,
                violation.Help,
                violation.Nodes.Select(node => node.Target?.ToString() ?? string.Empty).ToList()))
            .ToList();
    }
}
