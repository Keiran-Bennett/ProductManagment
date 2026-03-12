using ProductManagment.API.Features.ProductManagment.Domain;
using ProductManagment.API.Shared;

namespace ProductManagment.API.Features.ProductManagment.Repo;

public class ProductRepository
{
    private List<Product> _products = GetStaticProducts();

    /*Design Decision - With a real database this would be a result as well but because its in memory, I know it can't fail*/
    public List<Product> GetProducts()
    {
        return _products;
    }

    public Result<Product> GetProduct(int id)
    {
        Product? product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null)
            return Result.Failure<Product>("Product was not found");

        return Result.Success(product);
    }

    private static List<Product> GetStaticProducts()
    {
        return new List<Product>
{
    new Product(1, "Wireless Mouse", Price.Create(19.99m), DateTime.UtcNow.AddDays(-1),
        new List<PriceHistory>
        {
            new PriceHistory(24.99m, DateTime.UtcNow.AddDays(-10)),
            new PriceHistory(22.99m, DateTime.UtcNow.AddDays(-5)),
            new PriceHistory(19.99m, DateTime.UtcNow.AddDays(-1))
        }),

    new Product(2, "Mechanical Keyboard", Price.Create(89.99m), DateTime.UtcNow.AddDays(-2),
        new List<PriceHistory>
        {
            new PriceHistory(99.99m, DateTime.UtcNow.AddDays(-20)),
            new PriceHistory(94.99m, DateTime.UtcNow.AddDays(-7)),
            new PriceHistory(89.99m, DateTime.UtcNow.AddDays(-2))
        }),

    new Product(3, "27inch Monitor", Price.Create(219.99m), DateTime.UtcNow.AddDays(-3),
        new List<PriceHistory>
        {
            new PriceHistory(249.99m, DateTime.UtcNow.AddDays(-15)),
            new PriceHistory(229.99m, DateTime.UtcNow.AddDays(-7)),
            new PriceHistory(219.99m, DateTime.UtcNow.AddDays(-3))
        }),

    new Product(4, "USB-C Hub", Price.Create(34.99m), DateTime.UtcNow.AddDays(-4),
        new List<PriceHistory>
        {
            new PriceHistory(39.99m, DateTime.UtcNow.AddDays(-14)),
            new PriceHistory(36.99m, DateTime.UtcNow.AddDays(-8)),
            new PriceHistory(34.99m, DateTime.UtcNow.AddDays(-4))
        }),

    new Product(5, "External SSD 1TB", Price.Create(109.99m), DateTime.UtcNow.AddDays(-1),
        new List<PriceHistory>
        {
            new PriceHistory(129.99m, DateTime.UtcNow.AddDays(-30)),
            new PriceHistory(119.99m, DateTime.UtcNow.AddDays(-14)),
            new PriceHistory(109.99m, DateTime.UtcNow.AddDays(-1))
        }),

    new Product(6, "Noise Cancelling Headphones", Price.Create(179.99m), DateTime.UtcNow.AddDays(-6),
        new List<PriceHistory>
        {
            new PriceHistory(199.99m, DateTime.UtcNow.AddDays(-21)),
            new PriceHistory(189.99m, DateTime.UtcNow.AddDays(-10)),
            new PriceHistory(179.99m, DateTime.UtcNow.AddDays(-6))
        }),

    new Product(7, "Laptop Stand", Price.Create(29.99m), DateTime.UtcNow.AddDays(-2),
        new List<PriceHistory>
        {
            new PriceHistory(34.99m, DateTime.UtcNow.AddDays(-18)),
            new PriceHistory(31.99m, DateTime.UtcNow.AddDays(-9)),
            new PriceHistory(29.99m, DateTime.UtcNow.AddDays(-2))
        }),

    new Product(8, "HD Webcam", Price.Create(59.99m), DateTime.UtcNow.AddDays(-3),
        new List<PriceHistory>
        {
            new PriceHistory(69.99m, DateTime.UtcNow.AddDays(-20)),
            new PriceHistory(64.99m, DateTime.UtcNow.AddDays(-8)),
            new PriceHistory(59.99m, DateTime.UtcNow.AddDays(-3))
        }),

    new Product(9, "Gaming Mouse Pad", Price.Create(14.99m), DateTime.UtcNow.AddDays(-5),
        new List<PriceHistory>
        {
            new PriceHistory(19.99m, DateTime.UtcNow.AddDays(-15)),
            new PriceHistory(16.99m, DateTime.UtcNow.AddDays(-9)),
            new PriceHistory(14.99m, DateTime.UtcNow.AddDays(-5))
        }),

    new Product(10, "Bluetooth Speaker", Price.Create(49.99m), DateTime.UtcNow.AddDays(-4),
        new List<PriceHistory>
        {
            new PriceHistory(59.99m, DateTime.UtcNow.AddDays(-16)),
            new PriceHistory(54.99m, DateTime.UtcNow.AddDays(-9)),
            new PriceHistory(49.99m, DateTime.UtcNow.AddDays(-4))
        }),

    new Product(11, "Portable Charger", Price.Create(24.99m), DateTime.UtcNow.AddDays(-3),
        new List<PriceHistory>
        {
            new PriceHistory(29.99m, DateTime.UtcNow.AddDays(-18)),
            new PriceHistory(26.99m, DateTime.UtcNow.AddDays(-10)),
            new PriceHistory(24.99m, DateTime.UtcNow.AddDays(-3))
        }),

    new Product(12, "Desk Lamp LED", Price.Create(39.99m), DateTime.UtcNow.AddDays(-2),
        new List<PriceHistory>
        {
            new PriceHistory(44.99m, DateTime.UtcNow.AddDays(-22)),
            new PriceHistory(42.99m, DateTime.UtcNow.AddDays(-11)),
            new PriceHistory(39.99m, DateTime.UtcNow.AddDays(-2))
        }),

    new Product(13, "USB Flash Drive 128GB", Price.Create(17.99m), DateTime.UtcNow.AddDays(-1),
        new List<PriceHistory>
        {
            new PriceHistory(21.99m, DateTime.UtcNow.AddDays(-17)),
            new PriceHistory(19.99m, DateTime.UtcNow.AddDays(-9)),
            new PriceHistory(17.99m, DateTime.UtcNow.AddDays(-1))
        }),

    new Product(14, "Wireless Earbuds", Price.Create(79.99m), DateTime.UtcNow.AddDays(-4),
        new List<PriceHistory>
        {
            new PriceHistory(89.99m, DateTime.UtcNow.AddDays(-25)),
            new PriceHistory(84.99m, DateTime.UtcNow.AddDays(-12)),
            new PriceHistory(79.99m, DateTime.UtcNow.AddDays(-4))
        }),

    new Product(15, "Smart Watch", Price.Create(199.99m), DateTime.UtcNow.AddDays(-5),
        new List<PriceHistory>
        {
            new PriceHistory(229.99m, DateTime.UtcNow.AddDays(-30)),
            new PriceHistory(209.99m, DateTime.UtcNow.AddDays(-14)),
            new PriceHistory(199.99m, DateTime.UtcNow.AddDays(-5))
        })
};
    }
}
