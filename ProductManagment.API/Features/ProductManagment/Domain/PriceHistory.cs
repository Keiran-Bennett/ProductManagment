namespace ProductManagment.API.Features.ProductManagment.Domain;

public class PriceHistory
{
    public decimal Price { get; private set; }
    public DateTime DateUpdated { get; private set; }

    public PriceHistory(decimal price, DateTime dateTime)
    {
        this.Price = price; 
        this.DateUpdated = dateTime;
    }
}