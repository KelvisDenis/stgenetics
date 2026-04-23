using GoodHamburger.Domain.Enums;

namespace GoodHamburger.Domain.Entities;

public class MenuItem
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public MenuItemType Type { get; private set; }
    public decimal Price { get; private set; }

    public MenuItem(Guid id, string name, MenuItemType type, decimal price)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Menu item id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Menu item name is required.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentException("Menu item price must be greater than zero.", nameof(price));
        }

        Id = id;
        Name = name.Trim();
        Type = type;
        Price = price;
    }
}
