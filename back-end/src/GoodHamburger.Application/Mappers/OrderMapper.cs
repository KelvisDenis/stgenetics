using GoodHamburger.Application.DTOs;
using GoodHamburger.Domain.Entities;

namespace GoodHamburger.Application.Mappers;

public static class OrderMapper
{
    public static OrderDto ToDto(Order order) =>
        new(
            order.Id,
            order.CustomerName,
            order.Items.Select(item => new OrderItemDto(item.MenuItemId, item.Name, item.UnitPrice)).ToList(),
            order.Subtotal,
            order.Discount,
            order.Total,
            order.CreatedAtUtc,
            order.UpdatedAtUtc);
}
