using Allure.NUnit.Attributes;
using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Accessibility")]
public sealed class AccessibilityTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Accessibility)]
    [Scenario(ScenarioIds.Accessibility)]
    public Task Booking_form_has_no_serious_wcag_violations() => AssertNoBlockingViolationsAsync<BookingPage>();

    [Test]
    [Category(TestCategories.Accessibility)]
    [Scenario(ScenarioIds.Accessibility)]
    public Task Quality_operations_board_has_no_serious_wcag_violations() => AssertNoBlockingViolationsAsync<QualityOperationsPage>();

    [Test]
    [Category(TestCategories.Accessibility)]
    [Scenario(ScenarioIds.Accessibility)]
    public Task Ticket_rush_has_no_serious_wcag_violations() =>
        AssertNoBlockingViolationsAsync<TicketRushPage>(TicketRushHooks.Quiet.ToQuery());

    private async Task AssertNoBlockingViolationsAsync<TPage>(string? query = null)
        where TPage : BasePage
    {
        var page = await Navigation.OpenAsync<TPage>(query);

        var result = await StepAsync("Run axe", () => Page.Locator("main").RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = [.. AccessibilityViolation.WcagTags] },
        }));

        var blocking = result.Violations
            .Select(violation => new AccessibilityViolation(
                violation.Id,
                violation.Impact,
                violation.Help,
                violation.Nodes.Select(node => node.Target?.ToString() ?? string.Empty).ToList()))
            .Where(violation => violation.IsBlocking)
            .Select(violation => violation.ToString());

        Assert.That(blocking, Is.Empty, $"{page.Route} has serious or critical WCAG violations");
    }
}
