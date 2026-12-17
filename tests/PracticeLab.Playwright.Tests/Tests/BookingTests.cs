using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Booking")]
public sealed class BookingTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.BookingConfirmation)]
    public async Task Valid_booking_is_confirmed()
    {
        var booking = TestData.Booking(daysAhead: 14, guests: 4);

        var page = await Navigation.OpenAsync<BookingPage>();
        await StepAsync("Book a session", async () => await (await page.FillInAsync(booking)).ConfirmAsync());

        await Expect(page.Confirmation).ToContainTextAsync(UiText.Booking.Confirmed);
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.BookingBoundaries)]
    public async Task Booking_rejects_a_one_letter_name()
    {
        var valid = TestData.Booking();

        var page = await Navigation.OpenAsync<BookingPage>();
        await StepAsync("Submit a one letter name", async () => await (await page.FillInAsync(valid with { FullName = valid.FullName[..1] })).ConfirmAsync());

        await Expect(page.FullName).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(page.FullName).ToHaveAccessibleDescriptionAsync(UiText.Booking.NameTooShort);
        await Expect(page.Alert).ToHaveTextAsync(UiText.Booking.FormHasErrors);
        await Expect(page.Confirmation).ToHaveCountAsync(0);
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.BookingBoundaries)]
    public async Task Booking_rejects_yesterday()
    {
        var valid = TestData.Booking();
        var yesterday = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);

        var page = await Navigation.OpenAsync<BookingPage>();
        await StepAsync("Submit yesterday's date", async () => await (await page.FillInAsync(valid with { Date = yesterday })).ConfirmAsync());

        await Expect(page.PreferredDate).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(page.PreferredDate).ToHaveAccessibleDescriptionAsync(UiText.Booking.DateInPast);
        await Expect(page.Confirmation).ToHaveCountAsync(0);
    }
}
