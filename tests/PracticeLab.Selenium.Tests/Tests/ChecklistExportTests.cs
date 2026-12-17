using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Selenium;
using PracticeLab.Testing.Selenium.Driver;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Files")]
public sealed class ChecklistExportTests : SeleniumTestBase
{
    private const string ApiChecklist = "REST API";
    private const int ItemsToCheck = 2;

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ChecklistExport)]
    public async Task Exported_markdown_marks_the_checked_items()
    {
        var checklist = Step("Open the REST API checklist", () => Navigation.Open<QaChecklistPage>().ChooseType(ApiChecklist));
        var checkedItems = Step("Tick the first items", () => checklist.CheckFirstItems(ItemsToCheck));
        Step("Export to Markdown", () => checklist.ExportMarkdown());

        var file = await Resolve<Downloads>().WaitForFileAsync("qa-checklist-*.md");
        var lines = await File.ReadAllLinesAsync(file.FullName);

        Assert.Multiple(() =>
        {
            Assert.That(lines[0], Does.StartWith("# QA Checklist"), "document title");
            foreach (var item in checkedItems)
            {
                Assert.That(lines, Has.Member($"- [x] {item}"), $"'{item}' is ticked");
            }

            Assert.That(lines.Count(line => line.StartsWith("- [x]", StringComparison.Ordinal)), Is.EqualTo(ItemsToCheck), "only the ticked items are marked");
        });
    }
}
