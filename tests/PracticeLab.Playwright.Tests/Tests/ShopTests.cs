using System.Globalization;
using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Shop")]
public sealed class ShopTests : PlaywrightTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.ShopCartTotal)]
    public async Task Cart_total_is_the_sum_of_added_products()
    {
        Product[] products = [ShopCatalog.WirelessHeadphones, ShopCatalog.YogaMat];

        var shop = await StepAsync("Open the shop", Navigation.OpenAsync<ShopPage>);
        await StepAsync("Add two products", () => shop.AddToCartAsync(products));
        var cart = await StepAsync("Open the cart", shop.OpenCartAsync);

        await Expect(shop.CartButton).ToHaveTextAsync(products.Length.ToString(CultureInfo.InvariantCulture));
        await Expect(cart.Total).ToHaveTextAsync(Money.Format(products.Sum(p => p.Price)));
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ShopCartQuantity)]
    public async Task Changing_quantity_and_removing_items_recalculates_the_total()
    {
        var keyboard = ShopCatalog.MechanicalKeyboard;
        var lamp = ShopCatalog.DeskLamp;

        var shop = await Navigation.OpenAsync<ShopPage>();
        await shop.AddToCartAsync(keyboard, lamp);
        var cart = await shop.OpenCartAsync();

        await StepAsync("Buy three keyboards", () => cart.IncreaseAsync(keyboard, times: 2));
        await StepAsync("Remove the lamp", () => cart.RemoveAsync(lamp));

        await Expect(cart.Quantity(keyboard)).ToHaveTextAsync("3");
        await Expect(cart.Item(lamp)).ToHaveCountAsync(0);
        await Expect(cart.Total).ToHaveTextAsync(Money.Format(keyboard.Price * 3));
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ShopSearchAndSort)]
    public async Task Search_and_sort_narrow_the_catalog()
    {
        var shop = await Navigation.OpenAsync<ShopPage>();

        await StepAsync("Sort by lowest price", () => shop.SortByAsync("Price: Low to High"));
        await Expect(shop.ProductNames).ToHaveTextAsync(ShopCatalog.All.OrderBy(p => p.Price).Select(p => p.Name).ToArray());

        await StepAsync("Search for 'shoes'", () => shop.SearchAsync("shoes"));
        await Expect(shop.ProductNames).ToHaveTextAsync(new[] { ShopCatalog.RunningShoes.Name });
    }

    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.ShopCheckout)]
    public async Task Placing_an_order_confirms_the_purchase()
    {
        var customer = TestData.Checkout();

        var shop = await Navigation.OpenAsync<ShopPage>();
        await shop.AddToCartAsync(ShopCatalog.BackpackPro);
        var checkout = await (await shop.OpenCartAsync()).CheckoutAsync();

        await StepAsync("Submit an empty form", checkout.SubmitAsync);
        await Expect(checkout.Form).ToBeVisibleAsync();
        Assert.That(await checkout.NameValidationMessageAsync(), Is.Not.Empty, "browser explains the missing name");

        var confirmed = await StepAsync("Complete the form and place the order", async () =>
            await (await checkout.FillInAsync(customer)).PlaceOrderAsync());

        await Expect(confirmed.OrderConfirmation).ToContainTextAsync(UiText.Shop.OrderPlaced);
    }
}
