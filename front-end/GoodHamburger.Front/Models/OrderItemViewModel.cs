namespace GoodHamburger.Front.Models;

public class OrderItemViewModel
{
    public Guid MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
}
