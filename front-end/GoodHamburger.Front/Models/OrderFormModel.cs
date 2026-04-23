namespace GoodHamburger.Front.Models;

public class OrderFormModel
{
    public string CustomerName { get; set; } = string.Empty;
    public List<Guid> SelectedMenuItemIds { get; set; } = [];
}
