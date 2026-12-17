namespace PracticeLab.Testing.Core.Application;

public sealed record Product(int Id, string Name, string Category, decimal Price, double Rating);

public static class ShopCatalog
{
    public static readonly Product WirelessHeadphones = new(1, "Wireless Headphones", "Electronics", 299.99m, 4.5);
    public static readonly Product MechanicalKeyboard = new(2, "Mechanical Keyboard", "Electronics", 449.99m, 4.8);
    public static readonly Product RunningShoes = new(3, "Running Shoes", "Sports", 549.99m, 4.2);
    public static readonly Product BackpackPro = new(4, "Backpack Pro", "Accessories", 199.99m, 4.6);
    public static readonly Product SmartWatch = new(5, "Smart Watch", "Electronics", 899.99m, 4.7);
    public static readonly Product CoffeeMaker = new(6, "Coffee Maker", "Home", 349.99m, 4.3);
    public static readonly Product YogaMat = new(7, "Yoga Mat", "Sports", 89.99m, 4.1);
    public static readonly Product DeskLamp = new(8, "Desk Lamp", "Home", 129.99m, 4.4);

    public static IReadOnlyList<Product> All { get; } =
    [
        WirelessHeadphones,
        MechanicalKeyboard,
        RunningShoes,
        BackpackPro,
        SmartWatch,
        CoffeeMaker,
        YogaMat,
        DeskLamp,
    ];
}
