using GoodHamburger.Application.Services;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Enums;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Tests;

public class OrderPricingServiceTests
{
    private readonly OrderPricingService _service = new();

    [Fact]
    public void Should_Apply_20_Percent_Discount_For_Full_Combo()
    {
        var items = BuildItems(MenuItemType.Sandwich, MenuItemType.Side, MenuItemType.Drink);

        var result = _service.Calculate(items);

        Assert.Equal(9.50m, result.Subtotal);
        Assert.Equal(1.90m, result.Discount);
        Assert.Equal(7.60m, result.Total);
    }

    [Fact]
    public void Should_Apply_15_Percent_Discount_For_Sandwich_And_Drink()
    {
        var items = BuildItems(MenuItemType.Sandwich, MenuItemType.Drink);

        var result = _service.Calculate(items);

        Assert.Equal(7.50m, result.Subtotal);
        Assert.Equal(1.13m, result.Discount);
        Assert.Equal(6.37m, result.Total);
    }

    [Fact]
    public void Should_Apply_10_Percent_Discount_For_Sandwich_And_Side()
    {
        var items = BuildItems(MenuItemType.Sandwich, MenuItemType.Side);

        var result = _service.Calculate(items);

        Assert.Equal(7.00m, result.Subtotal);
        Assert.Equal(0.70m, result.Discount);
        Assert.Equal(6.30m, result.Total);
    }

    [Fact]
    public void Should_Not_Apply_Discount_Without_Combo()
    {
        var items = BuildItems(MenuItemType.Drink);

        var result = _service.Calculate(items);

        Assert.Equal(2.50m, result.Subtotal);
        Assert.Equal(0m, result.Discount);
        Assert.Equal(2.50m, result.Total);
    }

    [Fact]
    public void Should_Throw_When_Has_Duplicated_Sandwich()
    {
        var items = BuildItems(MenuItemType.Sandwich, MenuItemType.Sandwich);

        var action = () => _service.Calculate(items);

        var exception = Assert.Throws<DomainValidationException>(action);
        Assert.Equal("Only one sandwich is allowed per order.", exception.Message);
    }

    private static IReadOnlyCollection<MenuItem> BuildItems(params MenuItemType[] types)
    {
        return types.Select((type, index) =>
        {
            var price = type switch
            {
                MenuItemType.Sandwich => 5.00m,
                MenuItemType.Side => 2.00m,
                MenuItemType.Drink => 2.50m,
                _ => 1m
            };

            return new MenuItem(Guid.NewGuid(), $"Item {index}", type, price);
        }).ToList();
    }
}
