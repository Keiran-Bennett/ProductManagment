namespace ProductManagment.Shared.DTOs;

public class GetProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<GetProductPriceHistoryDTO> PriceHistory { get; set; } = new();

}
