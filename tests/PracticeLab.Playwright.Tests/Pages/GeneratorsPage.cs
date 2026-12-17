using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class GeneratorsPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Generators;

    protected override ILocator ReadyIndicator => Page.GetByRole(AriaRole.Tab, new() { Name = "Validators" });

    public async Task<GeneratorsPage> OpenValidatorsAsync()
    {
        await ReadyIndicator.ClickAsync();
        await Assertions.Expect(ReadyIndicator).ToHaveAttributeAsync("aria-selected", "true");
        return this;
    }

    public ILocator ValidatorInput(ChecksumNumber kind) =>
        Page.GetByRole(AriaRole.Tabpanel).GetByPlaceholder(ChecksumNumbers.ValidatorPlaceholder(kind), new() { Exact = true });

    public ILocator VerdictFor(ChecksumNumber kind) =>
        ValidatorInput(kind).Locator("xpath=../following-sibling::div[1]");

    public async Task<ILocator> ValidateAsync(ChecksumNumber kind, string number)
    {
        var input = ValidatorInput(kind);
        await input.FillAsync(number);
        await input.Locator("xpath=following-sibling::button").ClickAsync();
        return VerdictFor(kind);
    }
}
