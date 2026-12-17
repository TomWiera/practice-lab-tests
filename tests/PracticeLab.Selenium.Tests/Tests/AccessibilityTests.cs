using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Selenium;
using PracticeLab.Testing.Selenium.Pages;
using PracticeLab.Testing.Selenium.Reporting;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Accessibility")]
public sealed class AccessibilityTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Accessibility)]
    [Scenario(ScenarioIds.Accessibility)]
    public void Booking_form_has_no_serious_wcag_violations() => AssertNoBlockingViolations<BookingPage>();

    [Test]
    [Category(TestCategories.Accessibility)]
    [Scenario(ScenarioIds.Accessibility)]
    public void Quality_operations_board_has_no_serious_wcag_violations() => AssertNoBlockingViolations<QualityOperationsPage>();

    private void AssertNoBlockingViolations<TPage>()
        where TPage : IPage
    {
        var page = Step($"Open {typeof(TPage).Name}", Navigation.Open<TPage>);
        var violations = Step("Run axe", () => Resolve<AccessibilityScanner>().Scan());

        Assert.That(
            violations.Where(violation => violation.IsBlocking).Select(violation => violation.ToString()),
            Is.Empty,
            $"{page.Route} has serious or critical WCAG violations");
    }
}
