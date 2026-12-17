using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Shop")]
public sealed class ShopTests : SeleniumTestBase
{
    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.ShopCartTotal)]
    public void Cart_total_is_the_sum_of_added_products()
    {
        var products = new[] { ShopCatalog.WirelessHeadphones, ShopCatalog.YogaMat };

        var shop = Step("Open the shop", Navigation.Open<ShopPage>);
        Step("Add two products", () => products.ToList().ForEach(product => shop.AddToCart(product)));
        var cart = Step("Open the cart", shop.OpenCart);

        Assert.Multiple(() =>
        {
            Assert.That(shop.CartBadge, Is.EqualTo(products.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)), "cart badge");
            Assert.That(cart.TotalText, Is.EqualTo(Money.Format(products.Sum(p => p.Price))), "cart total");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ShopCartQuantity)]
    public void Changing_quantity_and_removing_items_recalculates_the_total()
    {
        var keyboard = ShopCatalog.MechanicalKeyboard;
        var lamp = ShopCatalog.DeskLamp;

        var cart = Step("Add a keyboard and a lamp", () => Navigation.Open<ShopPage>()
            .AddToCart(keyboard)
            .AddToCart(lamp)
            .OpenCart());

        Step("Buy three keyboards", () => cart.Increase(keyboard).Increase(keyboard));
        Step("Remove the lamp", () => cart.Remove(lamp));

        var expectedTotal = keyboard.Price * 3;
        cart.WaitForTotal(expectedTotal);

        Assert.Multiple(() =>
        {
            Assert.That(cart.QuantityOf(keyboard), Is.EqualTo("3"), "keyboard quantity");
            Assert.That(cart.Contains(lamp), Is.False, "lamp is no longer in the cart");
            Assert.That(cart.TotalAmount, Is.EqualTo(expectedTotal), "cart total");
        });
    }

    [Test]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ShopSearchAndSort)]
    public void Search_and_sort_narrow_the_catalog()
    {
        var shop = Step("Open the shop", Navigation.Open<ShopPage>);

        var sortedByPrice = Step("Sort by lowest price", () => shop.SortBy("Price: Low to High").VisibleProductNames(ShopCatalog.All.Count));
        var searchResults = Step("Search for 'shoes'", () => shop.Search("shoes").VisibleProductNames(1));

        Assert.Multiple(() =>
        {
            Assert.That(
                sortedByPrice,
                Is.EqualTo(ShopCatalog.All.OrderBy(p => p.Price).Select(p => p.Name)),
                "catalog ordered by ascending price");
            Assert.That(searchResults, Is.EqualTo(new[] { ShopCatalog.RunningShoes.Name }), "search results");
        });
    }

    [Test]
    [Category(TestCategories.Smoke)]
    [Scenario(ScenarioIds.ShopCheckout)]
    public void Placing_an_order_confirms_the_purchase()
    {
        var customer = TestData.Checkout();

        var checkout = Step("Add a product and go to checkout", () => Navigation.Open<ShopPage>()
            .AddToCart(ShopCatalog.BackpackPro)
            .OpenCart()
            .Checkout());

        Step("Submit an empty form", () => checkout.SubmitExpectingValidation());
        Assert.Multiple(() =>
        {
            Assert.That(checkout.IsOpen, Is.True, "checkout stays open while required fields are empty");
            Assert.That(checkout.ValidationMessageOfName, Is.Not.Empty, "browser explains the missing name");
        });

        var shop = Step("Complete the form and place the order", () => checkout.FillIn(customer).PlaceOrder());

        Assert.That(shop.OrderConfirmation, Does.Contain(UiText.Shop.OrderPlaced), "order confirmation");
    }
}
