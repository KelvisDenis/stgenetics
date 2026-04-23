namespace GoodHamburger.Domain.Responses;

public record PriceCalculationResponse(decimal Subtotal, decimal Discount, decimal Total);
