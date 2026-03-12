using ProductManagment.API.Features.ProductManagment.Domain;
using ProductManagment.API.Features.ProductManagment.Repo;
using ProductManagment.API.Shared;
using ProductManagment.Shared.DTOs;

namespace ProductManagment.API.Features.ProductManagment.GetProduct;

public class GetProductService
{
    private ProductRepository _productRepository;
    public GetProductService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Result<GetProductDTO> GetProduct(int id)
    {
        Result<Product> productResult = _productRepository.GetProduct(id);
        if (productResult.IsError)
            return Result.Failure<GetProductDTO>(productResult.ErrorMessage);

        Product product = productResult.Value;
        GetProductDTO productDTO = CreateDTO(product);
        return Result.Success(productDTO);
    }

    private static GetProductDTO CreateDTO(Product product)
    {
        return new GetProductDTO
        {
            Id = product.Id,
            Name = product.Name,
            PriceHistory = product.PriceHistory.Select(p => new GetProductPriceHistoryDTO
            {
                Price = p.Price,
                Date = p.DateUpdated
            }).ToList(),
        };
    }
}
