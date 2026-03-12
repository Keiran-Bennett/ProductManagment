using ProductManagment.Shared;

namespace ProductManagment.API.Features.ProductManagment.Domain;

public class Discount
{
    private decimal _discount;
    private const decimal oneHundredPercent = 100.00m;
    private Discount(decimal discount)
    {
        _discount = discount; 
    }

    public static Discount Create(decimal discount)
    {
        if (discount < Constants.MininumDiscount || discount > Constants.MaxinumDiscount)
            throw new Exception($"Discount must be inbetween {Constants.MininumDiscount} and {Constants.MaxinumDiscount}");

        return new Discount(discount); 
    }

    public decimal GetDiscountMultiplier()
    {
        decimal discountPercentage = oneHundredPercent - _discount;
        return discountPercentage / 100;
    }
}
