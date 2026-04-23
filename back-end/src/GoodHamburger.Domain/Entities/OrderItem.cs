using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Domain.Entities;

public class OrderItem
{
    public Guid MenuItemId { get; private set; }
    public string Name { get; private set; }
    public decimal UnitPrice { get; private set; }

    public OrderItem(Guid menuItemId, string name, decimal unitPrice)
    {
        if (menuItemId == Guid.Empty)
        {
            throw new DomainValidationException("Menu item id is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("Menu item name is required.");
        }

        if (unitPrice <= 0)
        {
            throw new DomainValidationException("Menu item price must be greater than zero.");
        }

        MenuItemId = menuItemId;
        Name = name.Trim();
        UnitPrice = unitPrice;
    }
}
