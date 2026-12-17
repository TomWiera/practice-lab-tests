using System.Globalization;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class InstallmentPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Installment;

    public ILocator PersonalDetailsStep => Page.GetByTestId("step-1");

    public ILocator MonthlyPayment => Page.GetByTestId("monthly-payment");

    protected override ILocator ReadyIndicator => PersonalDetailsStep;

    public ILocator ErrorFor(string field) => Field(field).Locator("xpath=following-sibling::p[1]");

    public async Task<InstallmentPage> EnterPersonalDetailsAsync(PersonalDetails personal)
    {
        ArgumentNullException.ThrowIfNull(personal);
        await Field("firstName").FillAsync(personal.FirstName);
        await Field("lastName").FillAsync(personal.LastName);
        await Field("pesel").FillAsync(personal.Pesel);
        await Field("idNumber").FillAsync(personal.IdNumber);
        await Field("email").FillAsync(personal.Email);
        await Field("phone").FillAsync(personal.Phone);
        return this;
    }

    public async Task<InstallmentPage> NextAsync()
    {
        await Page.GetByTestId("next-step").ClickAsync();
        return this;
    }

    public async Task<InstallmentPage> EnterEmploymentAsync(EmploymentDetails employment)
    {
        ArgumentNullException.ThrowIfNull(employment);
        await Page.GetByTestId("field-employmentType").SelectOptionAsync(FormValues.Of(employment.Type));
        if (employment.Type == EmploymentType.Employed)
        {
            await Field("employer").FillAsync(employment.Employer);
        }

        await Field("income").FillAsync(employment.MonthlyIncome.ToString(CultureInfo.InvariantCulture));
        await Field("bankAccount").FillAsync(employment.BankAccount);
        return this;
    }

    public async Task<InstallmentPage> EnterLoanAsync(LoanRequest loan)
    {
        ArgumentNullException.ThrowIfNull(loan);
        await Page.GetByTestId("field-months").SelectOptionAsync(loan.Months.ToString(CultureInfo.InvariantCulture));
        await Page.GetByTestId("field-purpose").SelectOptionAsync(FormValues.Of(loan.Purpose));
        await Field("product").FillAsync(loan.Product);
        return this;
    }

    public async Task<InstallmentPage> AcceptRequiredConsentsAsync()
    {
        await Page.GetByTestId("consent-terms").CheckAsync();
        await Page.GetByTestId("consent-privacy").CheckAsync();
        await Page.GetByTestId("consent-creditCheck").CheckAsync();
        return this;
    }

    public async Task<ILocator> SubmitAsync()
    {
        await Page.GetByTestId("submit-application").ClickAsync();
        return Page.GetByTestId("success-screen");
    }

    private ILocator Field(string name) => Page.GetByTestId($"field-{name}");
}
