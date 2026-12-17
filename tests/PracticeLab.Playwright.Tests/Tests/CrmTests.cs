using System.Globalization;
using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("CRM")]
public sealed class CrmTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.CrmAddContact)]
    public async Task New_contact_is_listed_and_counted()
    {
        var contact = TestData.Contact(ContactStatus.Customer);

        var crm = await StepAsync("Open the CRM", Navigation.OpenAsync<CrmPage>);
        var contactsBefore = await crm.TotalContactsAsync();
        var revenueBefore = await crm.RevenueAsync();

        await StepAsync("Add a customer", async () =>
        {
            var form = await crm.AddContactAsync();
            await form.FillInAsync(contact);
            await form.SaveAsync();
        });

        await Expect(crm.TotalContacts).ToHaveTextAsync((contactsBefore + 1).ToString(CultureInfo.InvariantCulture));
        await Expect(crm.Cell(contact.Name, ContactColumn.Email)).ToHaveTextAsync(contact.Email);
        await Expect(crm.Cell(contact.Name, ContactColumn.Company)).ToHaveTextAsync(contact.Company);
        await Expect(crm.Cell(contact.Name, ContactColumn.Status)).ToHaveTextAsync(FormValues.Of(contact.Status));
        Assert.That(await crm.RevenueAsync(), Is.EqualTo(revenueBefore + contact.Value), "revenue includes the new customer");
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.CrmEditContact)]
    public async Task Edited_status_moves_the_contact_between_filters()
    {
        var contact = TestData.Contact(ContactStatus.Lead);
        var crm = await AddContactAsync(contact);

        await StepAsync("Promote the lead to prospect", async () =>
        {
            var form = await crm.EditAsync(contact.Name);
            await form.WithStatusAsync(ContactStatus.Prospect);
            await form.SaveAsync();
        });

        await crm.FilterByStatusAsync(ContactStatus.Prospect);
        await Expect(crm.Row(contact.Name)).ToBeVisibleAsync();

        await crm.FilterByStatusAsync(ContactStatus.Lead);
        await Expect(crm.Row(contact.Name)).ToHaveCountAsync(0);
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.CrmDeleteContact)]
    public async Task Deleting_a_customer_removes_the_row_and_its_revenue()
    {
        var contact = TestData.Contact(ContactStatus.Customer);
        var crm = await AddContactAsync(contact);
        var contactsWithCustomer = await crm.TotalContactsAsync();
        var revenueWithCustomer = await crm.RevenueAsync();

        await StepAsync("Delete the customer", () => crm.DeleteAsync(contact.Name));

        await Expect(crm.Row(contact.Name)).ToHaveCountAsync(0);
        await Expect(crm.TotalContacts).ToHaveTextAsync((contactsWithCustomer - 1).ToString(CultureInfo.InvariantCulture));
        Assert.That(await crm.RevenueAsync(), Is.EqualTo(revenueWithCustomer - contact.Value), "revenue no longer includes the customer");
    }

    private Task<CrmPage> AddContactAsync(CrmContact contact) =>
        StepAsync($"Add {contact.Status} {contact.Name}", async () =>
        {
            var crm = await Navigation.OpenAsync<CrmPage>();
            var form = await crm.AddContactAsync();
            await form.FillInAsync(contact);
            await form.SaveAsync();
            await Expect(crm.Row(contact.Name)).ToBeVisibleAsync();
            return crm;
        });
}
