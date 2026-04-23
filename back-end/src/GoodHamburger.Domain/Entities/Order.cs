using GoodHamburger.Domain.Exceptions;
using GoodHamburger.Domain.Responses;

namespace GoodHamburger.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; private set; }
    public string CustomerName { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal Subtotal { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Total { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public Order(Guid id, string customerName, IEnumerable<OrderItem> items, PriceCalculationResponse calculation)
    {
        if (id == Guid.Empty)
        {
            throw new DomainValidationException("Order id is required.");
        }

        ValidateCustomerName(customerName);
        ApplyItems(items);
        ApplyCalculation(calculation);

        Id = id;
        CustomerName = customerName.Trim();
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Update(string customerName, IEnumerable<OrderItem> items, PriceCalculationResponse calculation)
    {
        ValidateCustomerName(customerName);
        ApplyItems(items);
        ApplyCalculation(calculation);

        CustomerName = customerName.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void ValidateCustomerName(string customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new DomainValidationException("Customer name is required.");
        }
    }

    private void ApplyItems(IEnumerable<OrderItem> items)
    {
        var orderItems = items?.ToList() ?? [];

        if (orderItems.Count == 0)
        {
            throw new DomainValidationException("Order must contain at least one item.");
        }

        _items.Clear();
        _items.AddRange(orderItems);
    }

    private void ApplyCalculation(PriceCalculationResponse calculation)
    {
        Subtotal = calculation.Subtotal;
        Discount = calculation.Discount;
        Total = calculation.Total;
    }
}
