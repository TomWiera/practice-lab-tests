using System.Globalization;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class InstallmentPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By StepOne = Locate.TestId("step-1");
    private static readonly By StepTwo = Locate.TestId("step-2");
    private static readonly By StepThree = Locate.TestId("step-3");
    private static readonly By NextButton = Locate.TestId("next-step");
    private static readonly By SubmitButton = Locate.TestId("submit-application");
    private static readonly By MonthlyPaymentPreview = Locate.TestId("monthly-payment");
    private static readonly By EmploymentTypeSelect = Locate.TestId("field-employmentType");
    private static readonly By Months = Locate.TestId("field-months");
    private static readonly By Purpose = Locate.TestId("field-purpose");

    public override string Route => AppRoutes.Installment;

    protected override By ReadyIndicator => StepOne;

    public string MonthlyPayment => Actions.TextOf(MonthlyPaymentPreview);

    public InstallmentPage EnterPersonalDetails(PersonalDetails personal)
    {
        ArgumentNullException.ThrowIfNull(personal);
        Type("firstName", personal.FirstName);
        Type("lastName", personal.LastName);
        Type("pesel", personal.Pesel);
        Type("idNumber", personal.IdNumber);
        Type("email", personal.Email);
        Type("phone", personal.Phone);
        return this;
    }

    public InstallmentPage ContinueToEmployment()
    {
        Actions.Click(NextButton);
        Actions.Visible(StepTwo);
        return this;
    }

    public InstallmentPage ContinueExpectingErrors()
    {
        Actions.Click(NextButton);
        return this;
    }

    public InstallmentPage EnterEmployment(EmploymentDetails employment)
    {
        ArgumentNullException.ThrowIfNull(employment);
        Actions.SelectValue(EmploymentTypeSelect, FormValues.Of(employment.Type));
        if (employment.Type == EmploymentType.Employed)
        {
            Type("employer", employment.Employer);
        }

        Type("income", employment.MonthlyIncome.ToString(CultureInfo.InvariantCulture));
        Type("bankAccount", employment.BankAccount);
        return this;
    }

    public InstallmentPage ContinueToLoanDetails()
    {
        Actions.Click(NextButton);
        Actions.Visible(StepThree);
        return this;
    }

    public InstallmentPage EnterLoan(LoanRequest loan)
    {
        ArgumentNullException.ThrowIfNull(loan);
        Actions.SelectValue(Months, loan.Months.ToString(CultureInfo.InvariantCulture));
        Actions.SelectValue(Purpose, FormValues.Of(loan.Purpose));
        Type("product", loan.Product);
        return this;
    }

    public InstallmentPage AcceptRequiredConsents()
    {
        Actions.SetChecked(Locate.TestId("consent-terms"), true);
        Actions.SetChecked(Locate.TestId("consent-privacy"), true);
        Actions.SetChecked(Locate.TestId("consent-creditCheck"), true);
        return this;
    }

    public ApplicationSubmittedPage Submit()
    {
        Actions.Click(SubmitButton);
        return Pages.Loaded<ApplicationSubmittedPage>();
    }

    public string ErrorFor(string field) =>
        Actions.TextOf(By.XPath($"//input[@data-testid='field-{field}']/following-sibling::p[1]"));

    public bool IsOnPersonalDetailsStep => Actions.IsDisplayed(StepOne);

    // Every keystroke re-mounts these inputs and drops focus, so each character is typed into a freshly focused field.
    private void Type(string field, string value) =>
        Actions.FillCharacterByCharacter(Locate.TestId($"field-{field}"), value);
}

public sealed class ApplicationSubmittedPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By SuccessScreen = Locate.TestId("success-screen");

    public override string Route => AppRoutes.Installment;

    protected override By ReadyIndicator => SuccessScreen;

    public string Title => Actions.Visible(SuccessScreen).FindElement(By.TagName("h2")).Text;

    public string Summary => Actions.TextOf(SuccessScreen);
}
