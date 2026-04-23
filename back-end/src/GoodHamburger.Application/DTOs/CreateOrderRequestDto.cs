namespace GoodHamburger.Application.DTOs;

public class CreateOrderRequestDto
{
    public string CustomerName { get; set; } = string.Empty;
    public List<Guid> MenuItemIds { get; set; } = [];
}
