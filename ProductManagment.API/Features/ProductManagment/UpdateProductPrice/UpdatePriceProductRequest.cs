namespace ProductManagment.API.Features.ProductManagment.UpdateProductPrice;

public class UpdatePriceProductRequest
{
    public int ProductID { get; set; }
    public decimal NewPrice { get; set; }
}
