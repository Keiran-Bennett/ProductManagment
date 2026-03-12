using ProductManagment.API.Features.ProductManagment.Domain;

namespace ProductManagment.Tests;

public class DiscountTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Discount_Create_LessThan01_ThrowException()
    {
        Assert.Throws<Exception>(() => Discount.Create(-0m));      
    }

    [Test]
    public void Discount_Create_MoreThan99_ThrowException()
    {
        Assert.Throws<Exception>(() => Discount.Create(100.0m));
    }

    [TestCase(1.00)]
    [TestCase(99.00)]
    [TestCase(0.01)]
    [TestCase(99.99)]
    [TestCase(75)]
    [TestCase(55)]
    [TestCase(33)]
    public void Discount_Create_Between0And100_NonInclusive_CreateObject(decimal discountAmount)
    {
        var discount = Discount.Create(discountAmount);
        Assert.Pass();
    }
}
