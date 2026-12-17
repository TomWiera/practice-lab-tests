using System.Globalization;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class CrmPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Crm;

    public ILocator TotalContacts => Stat("Total Contacts");

    public ILocator Revenue => Stat("Revenue");

    protected override ILocator ReadyIndicator => Page.GetByTestId("contacts-table");

    public ILocator Row(string contactName) =>
        Page.Locator("[data-testid^='contact-row-']").Filter(new() { Has = Page.GetByText(contactName, new() { Exact = true }) });

    public ILocator Cell(string contactName, ContactColumn column) =>
        Row(contactName).GetByRole(AriaRole.Cell).Nth((int)column);

    public async Task<int> TotalContactsAsync() =>
        int.Parse(await TotalContacts.InnerTextAsync(), CultureInfo.InvariantCulture);

    public async Task<decimal> RevenueAsync() => Money.Parse(await Revenue.InnerTextAsync());

    public async Task<ContactForm> AddContactAsync()
    {
        await Page.GetByTestId("add-contact").ClickAsync();
        return await ContactFormAsync();
    }

    public async Task<ContactForm> EditAsync(string contactName)
    {
        await Row(contactName).Locator("[data-testid^='edit-contact-']").ClickAsync();
        return await ContactFormAsync();
    }

    public async Task<CrmPage> DeleteAsync(string contactName)
    {
        await Row(contactName).Locator("[data-testid^='delete-contact-']").ClickAsync();
        return this;
    }

    public async Task<CrmPage> FilterByStatusAsync(ContactStatus status)
    {
        await Page.GetByTestId("crm-status-filter").SelectOptionAsync(FormValues.Of(status));
        return this;
    }

    private ILocator Stat(string label) =>
        Page.Locator("main p").Filter(new() { HasTextString = label }).Locator("xpath=following-sibling::p[1]");

    private async Task<ContactForm> ContactFormAsync()
    {
        var form = Pages.Create<ContactForm>();
        await form.WaitUntilLoadedAsync();
        return form;
    }
}

public enum ContactColumn
{
    Name,
    Company,
    Email,
    Status,
    Value,
}

public sealed class ContactForm(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Crm;

    protected override ILocator ReadyIndicator => Page.GetByTestId("contact-form");

    public async Task<ContactForm> FillInAsync(CrmContact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        await Page.GetByTestId("form-name").FillAsync(contact.Name);
        await Page.GetByTestId("form-email").FillAsync(contact.Email);
        await Page.GetByTestId("form-company").FillAsync(contact.Company);
        await Page.GetByTestId("form-phone").FillAsync(contact.Phone);
        await Page.GetByTestId("form-value").FillAsync(contact.Value.ToString(CultureInfo.InvariantCulture));
        return await WithStatusAsync(contact.Status);
    }

    public async Task<ContactForm> WithStatusAsync(ContactStatus status)
    {
        await Page.GetByTestId("form-status").SelectOptionAsync(FormValues.Of(status));
        return this;
    }

    public async Task<CrmPage> SaveAsync()
    {
        await Page.GetByTestId("form-submit").ClickAsync();
        await Assertions.Expect(ReadyIndicator).ToBeHiddenAsync();
        return Pages.Create<CrmPage>();
    }
}
