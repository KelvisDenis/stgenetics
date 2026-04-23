namespace GoodHamburger.Application.DTOs;

public class UpdateOrderRequestDto
{
    public string CustomerName { get; set; } = string.Empty;
    public List<Guid> MenuItemIds { get; set; } = [];
}
