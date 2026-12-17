using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Files")]
public sealed class ChecklistExportTests : PlaywrightTestBase
{
    private const string ApiChecklist = "REST API";
    private const int ItemsToCheck = 2;

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ChecklistExport)]
    public async Task Exported_markdown_marks_the_checked_items()
    {
        var checklist = await (await Navigation.OpenAsync<QaChecklistPage>()).ChooseTypeAsync(ApiChecklist);
        var checkedItems = await StepAsync("Tick the first items", () => checklist.CheckFirstItemsAsync(ItemsToCheck));

        var download = await StepAsync("Export to Markdown", checklist.ExportMarkdownAsync);
        var path = Path.Combine(Path.GetTempPath(), $"{TestData.UniqueSuffix}-{download.SuggestedFilename}");
        await download.SaveAsAsync(path);
        Cleanup.Register($"exported checklist {path}", () => File.Delete(path));

        var lines = await File.ReadAllLinesAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(download.SuggestedFilename, Does.StartWith("qa-checklist-").And.EndWith(".md"), "file name");
            Assert.That(lines[0], Does.StartWith("# QA Checklist"), "document title");
            foreach (var item in checkedItems)
            {
                Assert.That(lines, Has.Member($"- [x] {item}"), $"'{item}' is ticked");
            }

            Assert.That(lines.Count(line => line.StartsWith("- [x]", StringComparison.Ordinal)), Is.EqualTo(ItemsToCheck), "only the ticked items are marked");
        });
    }
}
