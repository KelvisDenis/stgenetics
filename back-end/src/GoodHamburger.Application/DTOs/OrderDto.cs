namespace GoodHamburger.Application.DTOs;

public record OrderDto(
    Guid Id,
    string CustomerName,
    IReadOnlyCollection<OrderItemDto> Items,
    decimal Subtotal,
    decimal Discount,
    decimal Total,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
