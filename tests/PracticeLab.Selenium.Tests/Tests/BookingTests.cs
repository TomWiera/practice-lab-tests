using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Booking")]
public sealed class BookingTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.BookingConfirmation)]
    public void Valid_booking_is_confirmed()
    {
        var booking = TestData.Booking(daysAhead: 14, guests: 4);

        var page = Step("Book a session", () => Navigation.Open<BookingPage>().FillIn(booking).Confirm());

        Assert.That(page.ConfirmationText, Does.Contain(UiText.Booking.Confirmed));
    }

    [TestCase(1, 0, TestName = "Booking_rejects_a_one_letter_name")]
    [TestCase(2, -1, TestName = "Booking_rejects_yesterday")]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.BookingBoundaries)]
    public void Booking_rejects_values_outside_the_boundaries(int nameLength, int daysAhead)
    {
        var valid = TestData.Booking();
        var booking = valid with
        {
            FullName = valid.FullName[..nameLength],
            Date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(daysAhead),
        };
        var invalidField = nameLength < 2 ? BookingField.FullName : BookingField.Date;
        var expectedError = nameLength < 2 ? UiText.Booking.NameTooShort : UiText.Booking.DateInPast;

        var page = Step("Submit the out-of-range booking", () => Navigation.Open<BookingPage>().FillIn(booking).Confirm());

        Assert.Multiple(() =>
        {
            Assert.That(page.ErrorFor(invalidField), Is.EqualTo(expectedError), "field error");
            Assert.That(page.IsMarkedInvalid(invalidField), Is.True, "field is marked aria-invalid");
            Assert.That(page.AlertText, Is.EqualTo(UiText.Booking.FormHasErrors), "form level alert");
            Assert.That(page.IsConfirmed, Is.False, "booking is not confirmed");
        });
    }
}
