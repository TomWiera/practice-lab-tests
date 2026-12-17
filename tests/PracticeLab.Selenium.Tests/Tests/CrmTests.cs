using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("CRM")]
public sealed class CrmTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.CrmAddContact)]
    public void New_contact_is_listed_and_counted()
    {
        var contact = TestData.Contact(ContactStatus.Customer);

        var crm = Step("Open the CRM", Navigation.Open<CrmPage>);
        var contactsBefore = crm.TotalContacts;
        var revenueBefore = crm.Revenue;

        Step("Add a customer", () => crm.AddContact().FillIn(contact).Save());
        crm.WaitForTotalContacts(contactsBefore + 1);
        var row = crm.Row(contact.Name);

        Assert.Multiple(() =>
        {
            Assert.That(row.Email, Is.EqualTo(contact.Email), "email column");
            Assert.That(row.Company, Is.EqualTo(contact.Company), "company column");
            Assert.That(row.Status, Is.EqualTo(FormValues.Of(contact.Status)), "status badge");
            Assert.That(row.Value, Is.EqualTo(contact.Value), "deal value");
            Assert.That(crm.Revenue, Is.EqualTo(revenueBefore + contact.Value), "revenue includes the new customer");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.CrmEditContact)]
    public void Edited_status_moves_the_contact_between_filters()
    {
        var contact = TestData.Contact(ContactStatus.Lead);

        var crm = Step("Add a lead", () => Navigation.Open<CrmPage>().AddContact().FillIn(contact).Save());
        Step("Promote the lead to prospect", () => crm.Edit(contact.Name).WithStatus(ContactStatus.Prospect).Save());

        var listedAsProspect = Step("Filter prospects", () => crm.FilterByStatus(ContactStatus.Prospect).HasContact(contact.Name));
        var listedAsLead = Step("Filter leads", () => crm.FilterByStatus(ContactStatus.Lead).HasContact(contact.Name));

        Assert.Multiple(() =>
        {
            Assert.That(listedAsProspect, Is.True, "contact is listed among prospects");
            Assert.That(listedAsLead, Is.False, "contact is no longer listed among leads");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.CrmDeleteContact)]
    public void Deleting_a_customer_removes_the_row_and_its_revenue()
    {
        var contact = TestData.Contact(ContactStatus.Customer);

        var crm = Step("Add a customer", () => Navigation.Open<CrmPage>().AddContact().FillIn(contact).Save());
        var contactsWithCustomer = crm.TotalContacts;
        var revenueWithCustomer = crm.Revenue;

        Step("Delete the customer", () => crm.Delete(contact.Name));
        crm.WaitForTotalContacts(contactsWithCustomer - 1);

        Assert.Multiple(() =>
        {
            Assert.That(crm.HasContact(contact.Name), Is.False, "row is gone");
            Assert.That(crm.Revenue, Is.EqualTo(revenueWithCustomer - contact.Value), "revenue no longer includes the customer");
        });
    }
}
