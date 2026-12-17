using System.Globalization;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class BookingPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Booking;

    public ILocator FullName => Page.GetByLabel("Full name");

    public ILocator PreferredDate => Page.GetByLabel("Preferred date");

    public ILocator Alert => Page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Alert);

    public ILocator Confirmation => Page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Status);

    protected override ILocator ReadyIndicator => FullName;

    public async Task<BookingPage> FillInAsync(BookingRequest booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        await FullName.FillAsync(booking.FullName);
        await Page.GetByLabel("Email address").FillAsync(booking.Email);
        await PreferredDate.FillAsync(booking.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        await Page.GetByLabel("Guests").SelectOptionAsync(booking.Guests.ToString(CultureInfo.InvariantCulture));
        return this;
    }

    public async Task<BookingPage> ConfirmAsync()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirm booking" }).ClickAsync();
        return this;
    }
}
