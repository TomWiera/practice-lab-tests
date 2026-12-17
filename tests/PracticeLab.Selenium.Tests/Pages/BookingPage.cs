using System.Globalization;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class BookingPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By FullName = By.Id("booking-name");
    private static readonly By Email = By.Id("booking-email");
    private static readonly By Date = By.Id("booking-date");
    private static readonly By Guests = By.Id("booking-guests");
    private static readonly By ConfirmButton = Locate.Button("Confirm booking");
    private static readonly By Alert = By.CssSelector("main [role='alert']");
    private static readonly By Confirmation = By.CssSelector("main [role='status']");

    public override string Route => AppRoutes.Booking;

    protected override By ReadyIndicator => FullName;

    public BookingPage FillIn(BookingRequest booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        Actions.FillAndVerify(FullName, booking.FullName);
        Actions.FillAndVerify(Email, booking.Email);
        EnterDate(booking.Date);
        Actions.SelectValue(Guests, booking.Guests.ToString(CultureInfo.InvariantCulture));
        return this;
    }

    public BookingPage Confirm()
    {
        Actions.Click(ConfirmButton);
        return this;
    }

    public string ConfirmationText => Actions.TextOf(Confirmation);

    public string AlertText => Actions.TextOf(Alert);

    public bool IsConfirmed => Actions.IsDisplayed(Confirmation);

    public string ErrorFor(BookingField field) => Actions.TextOf(By.Id($"{FieldId(field)}-error"));

    public bool IsMarkedInvalid(BookingField field) =>
        Actions.Visible(By.Id(FieldId(field))).GetDomAttribute("aria-invalid") == "true";

    private void EnterDate(DateOnly date)
    {
        var field = Actions.Wait().UntilClickable(Date);
        field.SendKeys(date.ToString("MMddyyyy", CultureInfo.InvariantCulture));
        var wait = Actions.Wait();
        wait.Message = $"date field to hold {date:yyyy-MM-dd}";
        wait.Until(driver => driver.FindElement(Date).GetDomProperty("value") == date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    private static string FieldId(BookingField field) => field switch
    {
        BookingField.FullName => "booking-name",
        BookingField.Email => "booking-email",
        BookingField.Date => "booking-date",
        BookingField.Guests => "booking-guests",
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, null),
    };
}

public enum BookingField
{
    FullName,
    Email,
    Date,
    Guests,
}
