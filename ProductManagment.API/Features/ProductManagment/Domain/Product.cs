namespace ProductManagment.API.Features.ProductManagment.Domain;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public Price CurrentPrice { get; private set; }
    public DateTime LastUpdated { get; private set; }
    public IReadOnlyList<PriceHistory> PriceHistory => _priceHistory;

    private List<PriceHistory> _priceHistory;

    public Product(int id, string name, Price currentPrice, DateTime lastUpdated, List<PriceHistory> priceHistory)
    {
        Id = id;
        Name = name;
        CurrentPrice = currentPrice;
        LastUpdated = lastUpdated;
        _priceHistory = priceHistory;
    }

    public void ApplyDiscount(Discount discount)
    {
        CurrentPrice = CurrentPrice.DiscountPrice(discount);
        AuditPriceChange(CurrentPrice);
    }

    public void ChangePrice(Price newPrice)
    {
        CurrentPrice = newPrice;
        AuditPriceChange(CurrentPrice);
    }

    private void AuditPriceChange(Price newPrice)
    {
        DateTime auditTime = DateTime.Now;
        PriceHistory priceHistory = new PriceHistory(newPrice.Value, auditTime);
        _priceHistory.Add(priceHistory);
        LastUpdated = auditTime;
    }
}
