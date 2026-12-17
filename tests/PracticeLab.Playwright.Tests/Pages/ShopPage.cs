using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Playwright.Pages;

namespace PracticeLab.Playwright.Tests.Pages;

public sealed class ShopPage(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Shop;

    public ILocator CartButton => Page.GetByTestId("cart-button");

    public ILocator ProductNames => Page.Locator("[data-testid^='product-card-'] h3");

    public ILocator OrderConfirmation => Page.GetByTestId("order-success");

    protected override ILocator ReadyIndicator => Page.GetByPlaceholder("Search products...");

    public async Task<ShopPage> AddToCartAsync(params Product[] products)
    {
        ArgumentNullException.ThrowIfNull(products);
        foreach (var product in products)
        {
            await Page.GetByTestId($"add-to-cart-{product.Id}").ClickAsync();
        }

        return this;
    }

    public async Task<ShopPage> SearchAsync(string phrase)
    {
        await ReadyIndicator.FillAsync(phrase);
        return this;
    }

    public async Task<ShopPage> SortByAsync(string option)
    {
        await Page.GetByTestId("sort-select").SelectOptionAsync(new SelectOptionValue { Label = option });
        return this;
    }

    public async Task<CartPanel> OpenCartAsync()
    {
        await CartButton.ClickAsync();
        var cart = Pages.Create<CartPanel>();
        await cart.WaitUntilLoadedAsync();
        return cart;
    }
}

public sealed class CartPanel(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Shop;

    public ILocator Total => Page.GetByTestId("cart-total");

    protected override ILocator ReadyIndicator => Page.GetByRole(AriaRole.Heading, new() { NameRegex = new("^Cart \\(\\d+\\)$") });

    public ILocator Item(Product product) => Page.GetByTestId($"cart-item-{Id(product)}");

    public ILocator Quantity(Product product) => Page.GetByTestId($"qty-value-{Id(product)}");

    public async Task<CartPanel> IncreaseAsync(Product product, int times = 1)
    {
        for (var i = 0; i < times; i++)
        {
            await Page.GetByTestId($"qty-plus-{Id(product)}").ClickAsync();
        }

        return this;
    }

    public async Task<CartPanel> RemoveAsync(Product product)
    {
        await Page.GetByTestId($"remove-item-{Id(product)}").ClickAsync();
        return this;
    }

    public async Task<CheckoutForm> CheckoutAsync()
    {
        await Page.GetByTestId("checkout-button").ClickAsync();
        var form = Pages.Create<CheckoutForm>();
        await form.WaitUntilLoadedAsync();
        return form;
    }

    private static int Id(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        return product.Id;
    }
}

public sealed class CheckoutForm(IPage page, PageFactory pages) : BasePage(page, pages)
{
    public override string Route => AppRoutes.Shop;

    public ILocator Form => Page.GetByTestId("checkout-form");

    public ILocator FullName => Page.GetByPlaceholder("Full name");

    protected override ILocator ReadyIndicator => Form;

    public async Task<CheckoutForm> FillInAsync(CheckoutDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        await FullName.FillAsync(details.FullName);
        await Page.GetByPlaceholder("Email address").FillAsync(details.Email);
        await Page.GetByPlaceholder("Shipping address").FillAsync(details.Address);
        await Page.GetByPlaceholder("Card number").FillAsync(details.CardNumber);
        await Page.GetByPlaceholder("MM/YY").FillAsync(details.Expiry);
        await Page.GetByPlaceholder("CVV").FillAsync(details.Cvv);
        return this;
    }

    public async Task<CheckoutForm> SubmitAsync()
    {
        await Page.GetByTestId("place-order").ClickAsync();
        return this;
    }

    public async Task<ShopPage> PlaceOrderAsync()
    {
        await SubmitAsync();
        return Pages.Create<ShopPage>();
    }

    public Task<string> NameValidationMessageAsync() =>
        FullName.EvaluateAsync<string>("input => input.validationMessage");
}
