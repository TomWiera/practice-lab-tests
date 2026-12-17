using System.Globalization;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium.Driver;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class CrmPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By AddContactButton = Locate.TestId("add-contact");
    private static readonly By StatusFilter = Locate.TestId("crm-status-filter");
    private static readonly By ContactsTable = Locate.TestId("contacts-table");
    private static readonly By TotalContactsValue = StatValue("Total Contacts");
    private static readonly By RevenueValue = StatValue("Revenue");

    public override string Route => AppRoutes.Crm;

    protected override By ReadyIndicator => ContactsTable;

    public int TotalContacts => int.Parse(Actions.TextOf(TotalContactsValue), CultureInfo.InvariantCulture);

    public decimal Revenue => Money.Parse(Actions.TextOf(RevenueValue));

    public ContactForm AddContact()
    {
        Actions.Click(AddContactButton);
        return Pages.Loaded<ContactForm>();
    }

    public ContactForm Edit(string contactName)
    {
        RowOf(contactName).FindElement(By.CssSelector("[data-testid^='edit-contact-']")).ClickCentered();
        return Pages.Loaded<ContactForm>();
    }

    public CrmPage Delete(string contactName)
    {
        RowOf(contactName).FindElement(By.CssSelector("[data-testid^='delete-contact-']")).ClickCentered();
        Actions.WaitUntilGone(RowLocator(contactName));
        return this;
    }

    public CrmPage FilterByStatus(ContactStatus status)
    {
        Actions.SelectValue(StatusFilter, FormValues.Of(status));
        return this;
    }

    public bool HasContact(string contactName) => Actions.IsDisplayed(RowLocator(contactName));

    public ContactRow Row(string contactName)
    {
        var cells = RowOf(contactName).FindElements(By.TagName("td"));
        return new ContactRow(
            cells[0].FindElement(By.TagName("p")).Text,
            cells[1].Text,
            cells[2].Text,
            cells[3].Text,
            Money.Parse(cells[4].Text));
    }

    public CrmPage WaitForTotalContacts(int expected)
    {
        Actions.WaitForExactText(TotalContactsValue, expected.ToString(CultureInfo.InvariantCulture));
        return this;
    }

    private IWebElement RowOf(string contactName) => Actions.Visible(RowLocator(contactName));

    private static By RowLocator(string contactName) =>
        By.XPath($"//tr[starts-with(@data-testid,'contact-row-')][.//td[1]/p[1][normalize-space()='{contactName}']]");

    private static By StatValue(string label) =>
        By.XPath($"//main//p[normalize-space()='{label}']/following-sibling::p[1]");
}

public sealed record ContactRow(string Name, string Company, string Email, string Status, decimal Value);

public sealed class ContactForm(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By Form = Locate.TestId("contact-form");
    private static readonly By Name = Locate.TestId("form-name");
    private static readonly By Email = Locate.TestId("form-email");
    private static readonly By Company = Locate.TestId("form-company");
    private static readonly By Phone = Locate.TestId("form-phone");
    private static readonly By Status = Locate.TestId("form-status");
    private static readonly By Value = Locate.TestId("form-value");
    private static readonly By Submit = Locate.TestId("form-submit");

    public override string Route => AppRoutes.Crm;

    protected override By ReadyIndicator => Form;

    public ContactForm FillIn(CrmContact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        Actions.Fill(Name, contact.Name);
        Actions.Fill(Email, contact.Email);
        Actions.Fill(Company, contact.Company);
        Actions.Fill(Phone, contact.Phone);
        WithStatus(contact.Status);
        Actions.FillAndVerify(Value, contact.Value.ToString(CultureInfo.InvariantCulture));
        return this;
    }

    public ContactForm WithStatus(ContactStatus status)
    {
        Actions.SelectValue(Status, FormValues.Of(status));
        return this;
    }

    public CrmPage Save()
    {
        Actions.Click(Submit);
        Actions.WaitUntilGone(Form);
        return Pages.Create<CrmPage>();
    }
}
