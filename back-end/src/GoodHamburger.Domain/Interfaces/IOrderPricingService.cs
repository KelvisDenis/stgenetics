using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Responses;

namespace GoodHamburger.Domain.Interfaces;

public interface IOrderPricingService
{
    PriceCalculationResponse Calculate(IEnumerable<MenuItem> menuItems);
}
