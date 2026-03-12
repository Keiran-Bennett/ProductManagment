using ProductManagment.API.Features.ProductManagment.Domain;
using ProductManagment.API.Features.ProductManagment.Repo;
using ProductManagment.API.Shared;
using ProductManagment.Shared;
using ProductManagment.Shared.Responses;

namespace ProductManagment.API.Features.ProductManagment.DiscountProduct;

public class DiscountProductService
{
    private ProductRepository _productRepository;
    public DiscountProductService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public Result<DiscountProductResponse> DiscountProduct(DiscountProductRequest request)
    {
        Result validateRequestResult = ValidateRequest(request);
        if (validateRequestResult.IsError)
            return Result.Failure<DiscountProductResponse>(validateRequestResult.ErrorMessage);

        Result<Product> productResult = _productRepository.GetProduct(request.ProductID);
        if (productResult.IsError)
            return Result.Failure<DiscountProductResponse>(productResult.ErrorMessage);

        Product product = productResult.Value;
        DiscountProductResponse discountProductResponse = CreateInitalResponse(product);

        Discount discount = Discount.Create(request.DiscountPercentage);
        product.ApplyDiscount(discount);

        discountProductResponse.DiscountedPrice = product.CurrentPrice.Value;
        return Result.Success(discountProductResponse);
    }

    private Result ValidateRequest(DiscountProductRequest request)
    {
        if (request.DiscountPercentage < Constants.MininumDiscount || request.DiscountPercentage > Constants.MaxinumDiscount)
            return Result.Failure<DiscountProductResponse>($"Discount must be between {Constants.MininumDiscount} and {Constants.MaxinumDiscount}");

        return Result.Success();
    }

    private static DiscountProductResponse CreateInitalResponse(Product product)
    {
        return new() { Id = product.Id, Name = product.Name, OriginalPrice = product.CurrentPrice.Value, };
    }
}