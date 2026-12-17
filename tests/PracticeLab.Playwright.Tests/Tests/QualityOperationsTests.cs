using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Quality operations")]
public sealed class QualityOperationsTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.IssueCreation)]
    public async Task New_issue_needs_a_descriptive_title_and_lands_open_and_unassigned()
    {
        var issue = TestData.Issue();
        var board = await Navigation.OpenAsync<QualityOperationsPage>();
        var form = await board.NewIssueAsync();

        await StepAsync("Try a title that is too short", async () =>
            await (await form.FillInAsync(issue with { Title = issue.Title[..(IssueBoard.MinimumTitleLength - 1)] })).SubmitAsync());
        await Expect(form.TitleError).ToBeVisibleAsync();

        var detail = await StepAsync("Create the issue", async () => await (await form.FillInAsync(issue)).CreateAsync());
        await Expect(detail.Title).ToHaveTextAsync(issue.Title);
        await Expect(detail.Status).ToHaveValueAsync(IssueBoard.StatusValue.Open);
        var issueId = await detail.IssueId.InnerTextAsync();

        await StepAsync("Close the detail panel", detail.CloseAsync);
        await Expect(board.Row(issueId)).ToContainTextAsync(issue.Title);
        await Expect(board.StatusOf(issueId)).ToHaveTextAsync(UiText.QualityOperations.StatusOpen);
        await Expect(board.OwnerOf(issueId)).ToHaveTextAsync(UiText.QualityOperations.Unassigned);
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.IssueBulkResolve)]
    public async Task Bulk_resolve_marks_every_selected_issue_resolved()
    {
        var openIssues = IssueBoard.SeededOpenIssueIds;
        var board = await Navigation.OpenAsync<QualityOperationsPage>();

        await StepAsync("Select both open issues", () => board.SelectAsync(openIssues));
        await StepAsync("Mark them resolved", board.MarkSelectedResolvedAsync);

        foreach (var issueId in openIssues)
        {
            await Expect(board.StatusOf(issueId)).ToHaveTextAsync(UiText.QualityOperations.StatusResolved);
        }

        await board.FilterByStatusAsync(IssueBoard.StatusValue.Open);
        await Expect(board.IssueRows).ToHaveCountAsync(0);
    }
}
