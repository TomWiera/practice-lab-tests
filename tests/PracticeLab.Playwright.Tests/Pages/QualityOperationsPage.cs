using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class QualityOperationsPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.QualityOperations;

    public ILocator IssueRows => Page.Locator("[data-testid^='qualityops-row-']");

    protected override ILocator ReadyIndicator => Page.GetByTestId("qualityops-list");

    public ILocator Row(string issueId) => Page.GetByTestId($"qualityops-row-{issueId}");

    public ILocator StatusOf(string issueId) => Row(issueId).Locator("xpath=./span[3]");

    public ILocator OwnerOf(string issueId) => Row(issueId).Locator("xpath=./span[5]");

    public async Task<NewIssueForm> NewIssueAsync()
    {
        await Page.GetByTestId("qualityops-create").ClickAsync();
        var form = Pages.Create<NewIssueForm>();
        await form.WaitUntilLoadedAsync();
        return form;
    }

    public async Task<QualityOperationsPage> SelectAsync(IEnumerable<string> issueIds)
    {
        ArgumentNullException.ThrowIfNull(issueIds);
        foreach (var issueId in issueIds)
        {
            await Page.GetByRole(AriaRole.Checkbox, new() { Name = $"Select {issueId}", Exact = true }).CheckAsync();
        }

        return this;
    }

    public async Task<QualityOperationsPage> MarkSelectedResolvedAsync()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = UiText.QualityOperations.MarkResolved }).ClickAsync();
        return this;
    }

    public async Task<QualityOperationsPage> FilterByStatusAsync(string statusValue)
    {
        await Page.GetByTestId("qualityops-status").SelectOptionAsync(statusValue);
        return this;
    }
}

public sealed class NewIssueForm(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.QualityOperations;

    public ILocator Title => ReadyIndicator.GetByLabel("Issue title");

    public ILocator TitleError => ReadyIndicator.GetByText(UiText.QualityOperations.TitleTooShort);

    protected override ILocator ReadyIndicator => Page.GetByTestId("qualityops-create-form");

    public async Task<NewIssueForm> FillInAsync(IssueDraft issue)
    {
        ArgumentNullException.ThrowIfNull(issue);
        await Title.FillAsync(issue.Title);
        await ReadyIndicator.GetByLabel("Service").SelectOptionAsync(new SelectOptionValue { Label = issue.Service });
        await ReadyIndicator.GetByLabel("Priority").SelectOptionAsync(FormValues.Of(issue.Priority));
        return this;
    }

    public async Task<NewIssueForm> SubmitAsync()
    {
        await ReadyIndicator.GetByRole(AriaRole.Button, new() { Name = "Create issue" }).ClickAsync();
        return this;
    }

    public async Task<IssueDetailPanel> CreateAsync()
    {
        await SubmitAsync();
        var detail = Pages.Create<IssueDetailPanel>();
        await detail.WaitUntilLoadedAsync();
        return detail;
    }
}

public sealed class IssueDetailPanel(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.QualityOperations;

    public ILocator Title => ReadyIndicator.GetByRole(AriaRole.Heading, new() { Level = 2 });

    public ILocator IssueId => Title.Locator("xpath=preceding-sibling::span[1]");

    public ILocator Status => ReadyIndicator.GetByRole(AriaRole.Combobox).First;

    protected override ILocator ReadyIndicator => Page.GetByTestId("qualityops-detail");

    public async Task<QualityOperationsPage> CloseAsync()
    {
        await ReadyIndicator.GetByRole(AriaRole.Button, new() { Name = "Close panel" }).ClickAsync();
        await Assertions.Expect(ReadyIndicator).ToBeHiddenAsync();
        return Pages.Create<QualityOperationsPage>();
    }
}
