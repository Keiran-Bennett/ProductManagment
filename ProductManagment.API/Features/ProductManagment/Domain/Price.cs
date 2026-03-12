using ProductManagment.Shared;

namespace ProductManagment.API.Features.ProductManagment.Domain;

public class Price
{
    public decimal Value { get; private set; }
    private Price(decimal price)
    {
        if (price < Constants.MinimunPrice)
            price = Constants.MinimunPrice;

        Value = Math.Round(price,2);
    }

    public static Price Create(decimal price)
    {
        return new Price(price);
    }

    public Price DiscountPrice(Discount discount)
    {
        decimal discountedPrice = Value * discount.GetDiscountMultiplier();
        return new Price(discountedPrice);
    }
}
