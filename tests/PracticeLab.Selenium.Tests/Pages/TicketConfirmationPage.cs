using System.Text.RegularExpressions;
using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed partial class TicketConfirmationPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    public override string Route => AppRoutes.TicketRush;

    public string Title => Actions.TextOf(By.Id("done-title"));

    public string OrderNumber => OrderPattern().Match(Actions.TextOf(Locate.TestId("order-number"))).Value;

    public IReadOnlyList<string> Tickets =>
        Actions.Visible(Locate.TestId("order-tickets")).FindElements(By.TagName("li")).Select(item => item.Text).ToList();

    public string Total => Actions.TextOf(Locate.TestId("order-total"));

    protected override By ReadyIndicator => Locate.TestId("order-number");

    public TicketConfirmationPage DownloadTicket()
    {
        Actions.Click(Locate.TestId("download-ticket"));
        return this;
    }

    public TicketRushPage BuyMore()
    {
        Actions.Click(Locate.Button("Buy more tickets"));
        return Pages.Loaded<TicketRushPage>();
    }

    [GeneratedRegex(@"TR-\d{6}")]
    private static partial Regex OrderPattern();
}
