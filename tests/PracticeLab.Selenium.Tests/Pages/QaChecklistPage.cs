using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class QaChecklistPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By ChecklistItems = By.XPath("//label[input[@type='checkbox']]");
    private static readonly By ExportMarkdownButton = Locate.Button("Markdown");

    public override string Route => AppRoutes.QaChecklist;

    protected override By ReadyIndicator => Locate.Button("REST API");

    public QaChecklistPage ChooseType(string applicationType)
    {
        Actions.Click(Locate.Button(applicationType));
        Actions.WaitForCount(ChecklistItems, count => count > 0, "at least one item");
        return this;
    }

    public IReadOnlyList<string> CheckFirstItems(int count)
    {
        var labels = Actions.WaitForCount(ChecklistItems, found => found >= count, $"at least {count}").Take(count).ToList();
        foreach (var label in labels)
        {
            label.FindElement(By.TagName("input")).ClickCentered();
        }

        return labels.Select(label => label.Text.Trim()).ToList();
    }

    public string Progress => Actions.TextOf(By.XPath("//span[contains(., '%)')]"));

    public QaChecklistPage ExportMarkdown()
    {
        Actions.Click(ExportMarkdownButton);
        return this;
    }
}
