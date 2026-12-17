using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Installment application")]
public sealed class InstallmentTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.LoanApplication)]
    public void Complete_application_is_accepted_with_the_quoted_monthly_payment()
    {
        var application = TestData.LoanApplication().Borrowing(5_000, 24).Build();
        var expectedPayment = Money.Format(LoanCalculator.MonthlyPayment(application.Loan.Amount, application.Loan.Months));

        var form = Step("Open the application", Navigation.Open<InstallmentPage>);
        Step("Enter personal details", () => form.EnterPersonalDetails(application.Personal).ContinueToEmployment());
        Step("Enter employment", () => form.EnterEmployment(application.Employment).ContinueToLoanDetails());
        Step("Choose the loan", () => form.EnterLoan(application.Loan).AcceptRequiredConsents());
        var quotedPayment = form.MonthlyPayment;

        var submitted = Step("Submit", form.Submit);

        Assert.Multiple(() =>
        {
            Assert.That(quotedPayment, Is.EqualTo(expectedPayment), "monthly payment shown before submitting");
            Assert.That(submitted.Title, Is.EqualTo(UiText.Installment.SubmittedTitle), "confirmation title");
            Assert.That(submitted.Summary, Does.Contain(expectedPayment), "monthly payment in the confirmation");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.LoanPersonalDataValidation)]
    public void Personal_details_with_malformed_pesel_and_email_are_rejected()
    {
        var application = TestData.LoanApplication()
            .WithPesel("1234567890")
            .WithEmail("not-an-email")
            .Build();

        var form = Step("Enter malformed personal details", () => Navigation.Open<InstallmentPage>()
            .EnterPersonalDetails(application.Personal)
            .ContinueExpectingErrors());

        Assert.Multiple(() =>
        {
            Assert.That(form.ErrorFor("pesel"), Is.EqualTo(UiText.Installment.InvalidPesel), "PESEL error");
            Assert.That(form.ErrorFor("email"), Is.EqualTo(UiText.Installment.InvalidEmail), "email error");
            Assert.That(form.IsOnPersonalDetailsStep, Is.True, "the form stays on the first step");
        });
    }
}
