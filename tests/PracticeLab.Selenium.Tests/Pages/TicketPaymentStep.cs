using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class TicketPaymentStep(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By Frame = Locate.TestId("payment-frame");
    private static readonly By Challenge = Locate.TestId("pay-challenge");
    private static readonly By Code = Locate.TestId("pay-code");

    public override string Route => AppRoutes.TicketRush;

    protected override By ReadyIndicator => Frame;

    public string Amount => InFrame(() => Actions.TextOf(Locate.TestId("pay-amount")));

    public TicketPaymentStep EnterCard(string number, string expiry, string securityCode, string holder) => InFrame(() =>
    {
        Actions.FillAndVerify(Locate.TestId("pay-card"), number);
        Actions.FillAndVerify(Locate.TestId("pay-expiry"), expiry);
        Actions.FillAndVerify(Locate.TestId("pay-cvc"), securityCode);
        Actions.FillAndVerify(Locate.TestId("pay-holder"), holder);
        Actions.Click(Locate.TestId("pay-submit"));
        return this;
    });

    public IReadOnlyDictionary<string, string> CardErrors() => InFrame(() =>
    {
        Actions.Visible(By.CssSelector("[id^='pay-'][id$='-error']"));
        return Driver.FindElements(By.CssSelector("[id^='pay-'][id$='-error']"))
            .ToDictionary(error => error.GetDomAttribute("id")!["pay-".Length..^"-error".Length], error => error.Text);
    });

    public string WaitForDecline() => InFrame(() => Actions.TextOf(Locate.TestId("pay-declined")));

    public TicketPaymentStep WaitForChallenge()
    {
        InFrame(() => Actions.Visible(Challenge));
        return this;
    }

    public string EnterWrongCode(string code) => InFrame(() =>
    {
        SubmitCode(code);
        var wait = Actions.Wait();
        wait.Message = "the wrong code to be cleared";
        wait.Until(driver => driver.FindElement(Code).GetDomProperty("value") == string.Empty);
        return Actions.TextOf(Locate.TestId("pay-code-error"));
    });

    public TicketPaymentStep EnterWrongCodeAndLock(string code)
    {
        InFrame(() =>
        {
            SubmitCode(code);
            return Actions.Visible(Locate.TestId("pay-locked"));
        });
        return this;
    }

    public string WaitForLock() => InFrame(() => Actions.TextOf(Locate.TestId("pay-locked")));

    public TicketConfirmationPage ConfirmWith(string code)
    {
        InFrame(() =>
        {
            SubmitCode(code);
            return true;
        });
        return Pages.Loaded<TicketConfirmationPage>();
    }

    public TicketConfirmationPage WaitForConfirmation() => Pages.Loaded<TicketConfirmationPage>();

    private void SubmitCode(string code)
    {
        var wait = Actions.Wait();
        wait.Message = "the code field to be empty";
        wait.Until(driver => driver.FindElement(Code).GetDomProperty("value") == string.Empty);
        Actions.FillAndVerify(Code, code);
        Actions.Click(Locate.TestId("pay-confirm"));
    }

    private T InFrame<T>(Func<T> action)
    {
        Driver.SwitchTo().Frame(Actions.Visible(Frame));
        try
        {
            return action();
        }
        finally
        {
            Driver.SwitchTo().DefaultContent();
        }
    }
}
