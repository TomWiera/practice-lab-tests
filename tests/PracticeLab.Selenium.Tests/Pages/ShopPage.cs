using OpenQA.Selenium;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Core.TestData.Models;
using PracticeLab.Testing.Selenium.Pages;

namespace PracticeLab.Selenium.Tests.Pages;

public sealed class ShopPage(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By SearchInput = Locate.TestId("search-input");
    private static readonly By SortSelect = Locate.TestId("sort-select");
    private static readonly By CartButton = Locate.TestId("cart-button");
    private static readonly By ProductCards = Locate.TestIdPrefix("product-card-");
    private static readonly By ProductName = By.TagName("h3");
    private static readonly By OrderSuccess = Locate.TestId("order-success");

    public override string Route => AppRoutes.Shop;

    protected override By ReadyIndicator => ProductCards;

    public string CartBadge => Actions.TextOf(CartButton);

    public ShopPage AddToCart(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        Actions.Click(Locate.TestId($"add-to-cart-{product.Id}"));
        return this;
    }

    public ShopPage Search(string phrase)
    {
        Actions.Fill(SearchInput, phrase);
        return this;
    }

    public ShopPage SortBy(string option)
    {
        Actions.Select(SortSelect, option);
        return this;
    }

    public IReadOnlyList<string> VisibleProductNames(int expectedCount) =>
        Actions.WaitForCount(ProductCards, count => count == expectedCount, expectedCount.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Select(card => card.FindElement(ProductName).Text)
            .ToList();

    public CartPanel OpenCart()
    {
        Actions.Click(CartButton);
        return Pages.Loaded<CartPanel>();
    }

    public string OrderConfirmation => Actions.TextOf(OrderSuccess);
}

public sealed class CartPanel(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By Total = Locate.TestId("cart-total");
    private static readonly By CheckoutButton = Locate.TestId("checkout-button");

    public override string Route => AppRoutes.Shop;

    protected override By ReadyIndicator => Total;

    public decimal TotalAmount => Money.Parse(Actions.TextOf(Total));

    public string TotalText => Actions.TextOf(Total);

    public string WaitForTotal(decimal expected) => Actions.WaitForText(Total, Money.Format(expected));

    public string QuantityOf(Product product) => Actions.TextOf(Locate.TestId($"qty-value-{Id(product)}"));

    public CartPanel Increase(Product product)
    {
        Actions.Click(Locate.TestId($"qty-plus-{Id(product)}"));
        return this;
    }

    public CartPanel Decrease(Product product)
    {
        Actions.Click(Locate.TestId($"qty-minus-{Id(product)}"));
        return this;
    }

    public CartPanel Remove(Product product)
    {
        Actions.Click(Locate.TestId($"remove-item-{Id(product)}"));
        Actions.WaitUntilGone(Locate.TestId($"cart-item-{Id(product)}"));
        return this;
    }

    public bool Contains(Product product) => Actions.IsDisplayed(Locate.TestId($"cart-item-{Id(product)}"));

    public CheckoutForm Checkout()
    {
        Actions.Click(CheckoutButton);
        return Pages.Loaded<CheckoutForm>();
    }

    private static int Id(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        return product.Id;
    }
}

public sealed class CheckoutForm(PageActions actions, IPageFactory pages) : BasePage(actions, pages)
{
    private static readonly By Form = Locate.TestId("checkout-form");
    private static readonly By Name = Locate.TestId("checkout-name");
    private static readonly By Email = Locate.TestId("checkout-email");
    private static readonly By Address = Locate.TestId("checkout-address");
    private static readonly By Card = Locate.TestId("checkout-card");
    private static readonly By Expiry = Locate.TestId("checkout-expiry");
    private static readonly By Cvv = Locate.TestId("checkout-cvv");
    private static readonly By PlaceOrderButton = Locate.TestId("place-order");

    public override string Route => AppRoutes.Shop;

    protected override By ReadyIndicator => Form;

    public CheckoutForm FillIn(CheckoutDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        Actions.Fill(Name, details.FullName);
        Actions.Fill(Email, details.Email);
        Actions.Fill(Address, details.Address);
        Actions.Fill(Card, details.CardNumber);
        Actions.Fill(Expiry, details.Expiry);
        Actions.Fill(Cvv, details.Cvv);
        return this;
    }

    public ShopPage PlaceOrder()
    {
        Actions.Click(PlaceOrderButton);
        return Pages.Create<ShopPage>();
    }

    public CheckoutForm SubmitExpectingValidation()
    {
        Actions.Click(PlaceOrderButton);
        return this;
    }

    public bool IsOpen => Actions.IsDisplayed(Form);

    public string ValidationMessageOfName => Actions.Visible(Name).GetDomProperty("validationMessage") ?? string.Empty;
}
