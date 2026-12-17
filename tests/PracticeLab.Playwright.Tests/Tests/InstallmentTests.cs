using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Installment application")]
public sealed class InstallmentTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.LoanApplication)]
    public async Task Complete_application_is_accepted_with_the_quoted_monthly_payment()
    {
        var application = TestData.LoanApplication().Borrowing(5_000, 24).Build();
        var expectedPayment = Money.Format(LoanCalculator.MonthlyPayment(application.Loan.Amount, application.Loan.Months));

        var form = await Navigation.OpenAsync<InstallmentPage>();
        await StepAsync("Enter personal details", async () => await (await form.EnterPersonalDetailsAsync(application.Personal)).NextAsync());
        await StepAsync("Enter employment", async () => await (await form.EnterEmploymentAsync(application.Employment)).NextAsync());
        await StepAsync("Choose the loan", async () => await (await form.EnterLoanAsync(application.Loan)).AcceptRequiredConsentsAsync());

        await Expect(form.MonthlyPayment).ToHaveTextAsync(expectedPayment);

        var confirmation = await StepAsync("Submit", form.SubmitAsync);

        await Expect(confirmation.GetByRole(AriaRole.Heading)).ToHaveTextAsync(UiText.Installment.SubmittedTitle);
        await Expect(confirmation).ToContainTextAsync(expectedPayment);
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.LoanPersonalDataValidation)]
    public async Task Personal_details_with_malformed_pesel_and_email_are_rejected()
    {
        var application = TestData.LoanApplication()
            .WithPesel("1234567890")
            .WithEmail("not-an-email")
            .Build();

        var form = await Navigation.OpenAsync<InstallmentPage>();
        await StepAsync("Enter malformed personal details", async () => await (await form.EnterPersonalDetailsAsync(application.Personal)).NextAsync());

        await Expect(form.ErrorFor("pesel")).ToHaveTextAsync(UiText.Installment.InvalidPesel);
        await Expect(form.ErrorFor("email")).ToHaveTextAsync(UiText.Installment.InvalidEmail);
        await Expect(form.PersonalDetailsStep).ToBeVisibleAsync();
    }
}
