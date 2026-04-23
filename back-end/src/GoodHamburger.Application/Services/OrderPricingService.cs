using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Enums;
using GoodHamburger.Domain.Exceptions;
using GoodHamburger.Domain.Interfaces;
using GoodHamburger.Domain.Responses;

namespace GoodHamburger.Application.Services;

public class OrderPricingService : IOrderPricingService
{
    public PriceCalculationResponse Calculate(IEnumerable<MenuItem> menuItems)
    {
        var items = menuItems?.ToList() ?? [];

        if (items.Count == 0)
        {
            throw new DomainValidationException("Order must contain at least one menu item.");
        }

        EnsureNoDuplicatedCategory(items, MenuItemType.Sandwich, "Only one sandwich is allowed per order.");
        EnsureNoDuplicatedCategory(items, MenuItemType.Side, "Only one side is allowed per order.");
        EnsureNoDuplicatedCategory(items, MenuItemType.Drink, "Only one drink is allowed per order.");

        var hasSandwich = items.Any(item => item.Type == MenuItemType.Sandwich);
        var hasSide = items.Any(item => item.Type == MenuItemType.Side);
        var hasDrink = items.Any(item => item.Type == MenuItemType.Drink);

        var subtotal = items.Sum(item => item.Price);
        var discountRate = ResolveDiscount(hasSandwich, hasSide, hasDrink);
        var discount = Math.Round(subtotal * discountRate, 2, MidpointRounding.AwayFromZero);
        var total = subtotal - discount;

        return new PriceCalculationResponse(subtotal, discount, total);
    }

    private static void EnsureNoDuplicatedCategory(IEnumerable<MenuItem> items, MenuItemType type, string message)
    {
        if (items.Count(item => item.Type == type) > 1)
        {
            throw new DomainValidationException(message);
        }
    }

    private static decimal ResolveDiscount(bool hasSandwich, bool hasSide, bool hasDrink)
    {
        if (hasSandwich && hasSide && hasDrink)
        {
            return 0.20m;
        }

        if (hasSandwich && hasDrink)
        {
            return 0.15m;
        }

        if (hasSandwich && hasSide)
        {
            return 0.10m;
        }

        return 0m;
    }
}
