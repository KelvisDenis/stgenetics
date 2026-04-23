using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Enums;

namespace GoodHamburger.Infra.Seed;

public static class MenuSeed
{
    public static readonly Guid XBurgerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid XEggBurgerId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid FriesId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid NuggetsId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid SoftDrinkId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid JuiceId = Guid.Parse("66666666-6666-6666-6666-666666666666");

    public static IReadOnlyCollection<MenuItem> Build() =>
    [
        new MenuItem(XBurgerId, "X-Burger", MenuItemType.Sandwich, 5.00m),
        new MenuItem(XEggBurgerId, "X-Egg", MenuItemType.Sandwich, 4.50m),
        new MenuItem(FriesId, "Fries", MenuItemType.Side, 2.00m),
        new MenuItem(NuggetsId, "Nuggets", MenuItemType.Side, 3.50m),
        new MenuItem(SoftDrinkId, "Soft Drink", MenuItemType.Drink, 2.50m),
        new MenuItem(JuiceId, "Juice", MenuItemType.Drink, 3.00m)
    ];
}
