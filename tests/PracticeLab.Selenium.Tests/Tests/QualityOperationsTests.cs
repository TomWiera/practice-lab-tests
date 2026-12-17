using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Quality operations")]
public sealed class QualityOperationsTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.IssueCreation)]
    public void New_issue_needs_a_descriptive_title_and_lands_open_and_unassigned()
    {
        var issue = TestData.Issue();

        var form = Step("Try a title that is too short", () => Navigation.Open<QualityOperationsPage>()
            .NewIssue()
            .FillIn(issue with { Title = issue.Title[..(IssueBoard.MinimumTitleLength - 1)] })
            .CreateExpectingError());
        Assert.That(form.TitleErrorText, Is.EqualTo(UiText.QualityOperations.TitleTooShort), "short title error");

        var detail = Step("Create the issue", () => form.FillIn(issue).Create());
        var issueId = detail.Id;

        Assert.Multiple(() =>
        {
            Assert.That(detail.Title, Is.EqualTo(issue.Title), "detail panel title");
            Assert.That(detail.StatusValue, Is.EqualTo(IssueBoard.StatusValue.Open), "detail panel status");
        });

        var row = Step("Close the detail panel", () => detail.Close().Row(issueId));

        Assert.Multiple(() =>
        {
            Assert.That(row.Title, Is.EqualTo(issue.Title), "list title");
            Assert.That(row.Status, Is.EqualTo(UiText.QualityOperations.StatusOpen), "list status");
            Assert.That(row.Owner, Is.EqualTo(UiText.QualityOperations.Unassigned), "list owner");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.IssueBulkResolve)]
    public void Bulk_resolve_marks_every_selected_issue_resolved()
    {
        var openIssues = IssueBoard.SeededOpenIssueIds;

        var page = Step("Select both open issues", () =>
        {
            var operations = Navigation.Open<QualityOperationsPage>();
            foreach (var issueId in openIssues)
            {
                operations.Select(issueId);
            }

            return operations;
        });
        Step("Mark them resolved", () => page.MarkSelectedResolved());

        var openAfterwards = Step("Filter open issues", () => page.FilterByStatus(IssueBoard.StatusValue.Open).VisibleIssueIds());
        var statuses = Step("Show all issues", () =>
        {
            page.FilterByStatus(IssueBoard.StatusValue.All);
            return openIssues.ToDictionary(id => id, id => page.Row(id).Status);
        });

        Assert.Multiple(() =>
        {
            Assert.That(openAfterwards, Is.Empty, "no open issues remain");
            Assert.That(statuses.Values, Is.All.EqualTo(UiText.QualityOperations.StatusResolved), "statuses of the selected issues");
        });
    }
}
