namespace GoodHamburger.Application.DTOs;

public record OrderItemDto(Guid MenuItemId, string Name, decimal UnitPrice);
