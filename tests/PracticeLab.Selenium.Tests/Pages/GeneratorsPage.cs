using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class GeneratorsPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By ValidatorsTab = By.XPath("//button[@role='tab'][normalize-space()='Validators']");
    private static readonly By ActiveValidatorsPanel = By.XPath("//div[@role='tabpanel'][@data-state='active'][contains(@id, 'validators')]");

    public override string Route => AppRoutes.Generators;

    protected override By ReadyIndicator => ValidatorsTab;

    public ValidatorsPanel OpenValidators()
    {
        Actions.Click(ValidatorsTab);
        Actions.Visible(ActiveValidatorsPanel);
        return Pages.Create<ValidatorsPanel>();
    }
}

public sealed class ValidatorsPanel(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    public override string Route => AppRoutes.Generators;

    protected override By ReadyIndicator => By.XPath("//div[@role='tabpanel'][@data-state='active']");

    public string Validate(ChecksumNumber kind, string number)
    {
        var placeholder = ChecksumNumbers.ValidatorPlaceholder(kind);
        var input = By.XPath($"//input[@placeholder='{placeholder}']");

        Actions.FillAndVerify(input, number);
        Actions.Click(By.XPath($"//input[@placeholder='{placeholder}']/following-sibling::button"));
        return Actions.TextOf(By.XPath($"//input[@placeholder='{placeholder}']/../following-sibling::div[1]"));
    }
}
