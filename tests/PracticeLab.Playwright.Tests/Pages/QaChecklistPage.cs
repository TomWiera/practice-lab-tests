using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class QaChecklistPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.QaChecklist;

    public ILocator Items => Page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Checkbox);

    protected override ILocator ReadyIndicator => Page.GetByRole(AriaRole.Button, new() { Name = "REST API" });

    public async Task<QaChecklistPage> ChooseTypeAsync(string applicationType)
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = applicationType, Exact = true }).ClickAsync();
        await Assertions.Expect(Items.First).ToBeVisibleAsync();
        return this;
    }

    public async Task<IReadOnlyList<string>> CheckFirstItemsAsync(int count)
    {
        var labels = new List<string>();
        for (var index = 0; index < count; index++)
        {
            var item = Page.GetByRole(AriaRole.Main).Locator("label").Filter(new() { Has = Page.GetByRole(AriaRole.Checkbox) }).Nth(index);
            await item.GetByRole(AriaRole.Checkbox).CheckAsync();
            labels.Add((await item.InnerTextAsync()).Trim());
        }

        return labels;
    }

    public Task<IDownload> ExportMarkdownAsync() =>
        Page.RunAndWaitForDownloadAsync(() => Page.GetByRole(AriaRole.Button, new() { Name = "Markdown" }).ClickAsync());
}
