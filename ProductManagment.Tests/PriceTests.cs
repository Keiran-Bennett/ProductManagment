using ProductManagment.API.Features.ProductManagment.Domain;

namespace ProductManagment.Tests;

public class PriceTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Price_Create_LessThan0_SetTo1Pence()
    {
        var price = Price.Create(-0.000001m);
        Assert.That(price.Value == 0.01m);
    }

  
    [TestCase(0.01)]
    [TestCase(565)]
    [TestCase(25)]
    [TestCase(52)]
    [TestCase(890.00)]
    [TestCase(364.25)]
    public void Price_Create_Above0_CreateObject(decimal priceAmount)
    {
        var discount = Price.Create(priceAmount);
        Assert.Pass();
    }

    [TestCase(50, 1000, 500)]
    [TestCase(2, 100, 98)]
    [TestCase(25, 500, 375)]
    public void Price_ApplyDiscount_ShouldEqualPercentageOff(decimal discountAmount, decimal priceAmount, decimal expectedResult)
    {
        var discount = Discount.Create(discountAmount);
        var price = Price.Create(priceAmount);

        Price result = price.DiscountPrice(discount);

        Assert.That(result.Value == expectedResult);
    }
}
