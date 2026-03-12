namespace ProductManagment.Shared.DTOs;

public class GetProductsDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateTime? LastUpdated { get; set; }
}
