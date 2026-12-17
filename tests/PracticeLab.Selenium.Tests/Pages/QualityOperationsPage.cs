using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class QualityOperationsPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By NewIssueButton = Locate.TestId("qualityops-create");
    private static readonly By IssueList = Locate.TestId("qualityops-list");
    private static readonly By StatusFilter = Locate.TestId("qualityops-status");
    private static readonly By MarkResolvedButton = Locate.Button(UiText.QualityOperations.MarkResolved);

    public override string Route => AppRoutes.QualityOperations;

    protected override By ReadyIndicator => IssueList;

    public NewIssueForm NewIssue()
    {
        Actions.Click(NewIssueButton);
        return Pages.Loaded<NewIssueForm>();
    }

    public QualityOperationsPage Select(string issueId)
    {
        Actions.SetChecked(By.CssSelector($"input[aria-label='Select {issueId}']"), true);
        return this;
    }

    public QualityOperationsPage MarkSelectedResolved()
    {
        Actions.Click(MarkResolvedButton);
        Actions.WaitUntilGone(MarkResolvedButton);
        return this;
    }

    public QualityOperationsPage FilterByStatus(string statusValue)
    {
        Actions.SelectValue(StatusFilter, statusValue);
        return this;
    }

    public IssueRow Row(string issueId)
    {
        var spans = Actions.Visible(Locate.TestId($"qualityops-row-{issueId}"))
            .FindElements(By.XPath("./span[position() > 1]"));
        return new IssueRow(issueId, spans[0].FindElement(By.XPath("./span[1]")).Text, spans[1].Text, spans[2].Text, spans[3].Text);
    }

    public IReadOnlyList<string> VisibleIssueIds() =>
        Driver.FindElements(Locate.TestIdPrefix("qualityops-row-"))
            .Select(row => row.GetDomAttribute("data-testid")!["qualityops-row-".Length..])
            .ToList();
}

public sealed record IssueRow(string Id, string Title, string Status, string Priority, string Owner);

public sealed class NewIssueForm(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By Form = Locate.TestId("qualityops-create-form");
    private static readonly By Title = FieldInLabel("Issue title", "input");
    private static readonly By Service = FieldInLabel("Service", "select");
    private static readonly By Priority = FieldInLabel("Priority", "select");
    private static readonly By CreateButton = By.XPath("//form[@data-testid='qualityops-create-form']//button[@type='submit']");
    private static readonly By TitleError = By.XPath("//form[@data-testid='qualityops-create-form']//label[contains(., 'Issue title')]/span");

    public override string Route => AppRoutes.QualityOperations;

    protected override By ReadyIndicator => Form;

    public NewIssueForm FillIn(IssueDraft issue)
    {
        ArgumentNullException.ThrowIfNull(issue);
        Actions.FillAndVerify(Title, issue.Title);
        Actions.Select(Service, issue.Service);
        Actions.SelectValue(Priority, FormValues.Of(issue.Priority));
        return this;
    }

    public IssueDetailPanel Create()
    {
        Actions.Click(CreateButton);
        return Pages.Loaded<IssueDetailPanel>();
    }

    public NewIssueForm CreateExpectingError()
    {
        Actions.Click(CreateButton);
        return this;
    }

    public string TitleErrorText => Actions.TextOf(TitleError);

    public bool IsOpen => Actions.IsDisplayed(Form);

    private static By FieldInLabel(string label, string tag) =>
        By.XPath($"//form[@data-testid='qualityops-create-form']//label[contains(., '{label}')]//{tag}");
}

public sealed class IssueDetailPanel(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By Panel = Locate.TestId("qualityops-detail");
    private static readonly By IssueId = By.XPath("//aside[@data-testid='qualityops-detail']//h2/preceding-sibling::span[1]");
    private static readonly By IssueTitle = By.XPath("//aside[@data-testid='qualityops-detail']//h2");
    private static readonly By StatusSelect = By.XPath("//aside[@data-testid='qualityops-detail']//select");
    private static readonly By CloseButton = By.XPath("//aside[@data-testid='qualityops-detail']//button[@aria-label='Close panel']");

    public override string Route => AppRoutes.QualityOperations;

    protected override By ReadyIndicator => Panel;

    public string Id => Actions.TextOf(IssueId);

    public string Title => Actions.TextOf(IssueTitle);

    public string StatusValue => Actions.ValueOf(StatusSelect);

    public QualityOperationsPage Close()
    {
        Actions.Click(CloseButton);
        Actions.WaitUntilGone(Panel);
        return Pages.Create<QualityOperationsPage>();
    }
}
