using ProductManagment.API.Features.ProductManagment.Domain;

namespace ProductManagment.Tests;

public class ProductTests
{
    private int _secondThreshold = 0;
    [SetUp]
    public void Setup()
    {
        _secondThreshold = 5;
    }

    [Test]
    public void Product_ChangePrice_AddPriceHistoryAndUpdatePrice()
    {
        Product product = new Product(5, "External SSD 1TB", Price.Create(109.99m), DateTime.UtcNow.AddDays(-1),
        new List<PriceHistory>
        {
            new PriceHistory(129.99m, DateTime.UtcNow.AddDays(-30)),
            new PriceHistory(119.99m, DateTime.UtcNow.AddDays(-14)),
            new PriceHistory(109.99m, DateTime.UtcNow.AddDays(-1))
        });

        product.ChangePrice(Price.Create(105.00m));

        PriceHistory lastHistory = product.PriceHistory.OrderBy(ph => ph.DateUpdated).Last();
        Assert.That((DateTime.Now - lastHistory.DateUpdated).TotalSeconds < _secondThreshold);
        Assert.That(lastHistory.Price == product.CurrentPrice.Value);

        Assert.That((DateTime.Now - product.LastUpdated).TotalSeconds < _secondThreshold);
        Assert.That(product.PriceHistory.Count == 4);
        Assert.That(product.CurrentPrice.Value == 105.00m);
    }

    [Test]
    public void Product_Discount_AddPriceHistoryAndUpdatePriceToDiscountedValue()
    {
        Product product = new Product(4, "USB-C Hub", Price.Create(35.00m), DateTime.UtcNow.AddDays(-4),
        new List<PriceHistory>
        {
            new PriceHistory(36.99m, DateTime.UtcNow.AddDays(-8)),
            new PriceHistory(34.99m, DateTime.UtcNow.AddDays(-4))
        });

        product.ApplyDiscount(Discount.Create(10));

        PriceHistory lastHistory = product.PriceHistory.OrderBy(ph => ph.DateUpdated).Last();
        Assert.That((DateTime.Now - lastHistory.DateUpdated).TotalSeconds < _secondThreshold);
        Assert.That(lastHistory.Price == product.CurrentPrice.Value);

        Assert.That((DateTime.Now - product.LastUpdated).TotalSeconds < _secondThreshold);
        Assert.That(product.PriceHistory.Count == 3);
        Assert.That(product.CurrentPrice.Value == 31.50m);
    }

    [Test]
    public void Product_Discount_EdgeCase_DiscountGoesBelowPriceMinumum_PriceSetToPriceMinimum()
    {
        Product product = new Product(4, "USB-C Hub", Price.Create(14.99m), DateTime.UtcNow.AddDays(-1),
        new List<PriceHistory>
        {
            new PriceHistory(36.99m, DateTime.UtcNow.AddDays(-3)),
            new PriceHistory(14.99m, DateTime.UtcNow.AddDays(-1))
        });

        product.ApplyDiscount(Discount.Create(99.99m));

        PriceHistory lastHistory = product.PriceHistory.OrderBy(ph => ph.DateUpdated).Last();
        Assert.That((DateTime.Now - lastHistory.DateUpdated).TotalSeconds < _secondThreshold);
        Assert.That(lastHistory.Price == product.CurrentPrice.Value);

        Assert.That((DateTime.Now - product.LastUpdated).TotalSeconds < _secondThreshold);
        Assert.That(product.PriceHistory.Count == 3);
        Assert.That(product.CurrentPrice.Value == 00.01m);
    }

}
