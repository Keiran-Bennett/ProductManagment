
using ProductManagment.API.Features.ProductManagment.Domain;
using ProductManagment.API.Features.ProductManagment.Repo;
using ProductManagment.API.Shared;
using ProductManagment.Shared;
using ProductManagment.Shared.Responses;

namespace ProductManagment.API.Features.ProductManagment.UpdateProductPrice;

public class UpdateProductPriceService
{
    private ProductRepository _productRepository;
    public UpdateProductPriceService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public Result<UpdatePriceProductResponse> UpdatePrice(UpdatePriceProductRequest request)
    {
        Result validateResult = ValidateRequest(request);
        if (validateResult.IsError)
            return Result.Failure<UpdatePriceProductResponse>(validateResult.ErrorMessage);

        Result<Product> productResult = _productRepository.GetProduct(request.ProductID);
        if (productResult.IsError)
            return Result.Failure<UpdatePriceProductResponse>(productResult.ErrorMessage);

        Price newPrice = Price.Create(request.NewPrice);
        Product product = productResult.Value;
        product.ChangePrice(newPrice);

        UpdatePriceProductResponse response = CreateResponseFromProduct(product);
        return Result.Success(response);
    }

    private Result ValidateRequest(UpdatePriceProductRequest request)
    {
        if (request.NewPrice < Constants.MinimunPrice)
            return Result.Failure<UpdatePriceProductResponse>($"New price must be at least {Constants.MinimunPrice}");

        return Result.Success();
    }

    private static UpdatePriceProductResponse CreateResponseFromProduct(Product product)
    {
        return new UpdatePriceProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            NewPrice = product.CurrentPrice.Value,
            LastUpdated = product.LastUpdated
        };
    }
}
