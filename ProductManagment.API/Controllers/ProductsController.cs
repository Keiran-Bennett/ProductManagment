using Microsoft.AspNetCore.Mvc;
using ProductManagment.API.Features.ProductManagment.DiscountProduct;
using ProductManagment.API.Features.ProductManagment.GetProduct;
using ProductManagment.API.Features.ProductManagment.GetProducts;
using ProductManagment.API.Features.ProductManagment.UpdateProductPrice;
using ProductManagment.API.Shared;
using ProductManagment.Shared.DTOs;
using ProductManagment.Shared.Responses;

namespace ProductManagment.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly GetProductsService _getProductsService;
    private readonly GetProductService _getProductService;
    private readonly DiscountProductService _discountProductService;
    private readonly UpdateProductPriceService _updateProductPriceService;
    public ProductsController(
        GetProductsService getProductsService,
        GetProductService getProductService,
        DiscountProductService discountProductService,
        UpdateProductPriceService updateProductPriceService)
    {
        _getProductsService = getProductsService;
        _getProductService = getProductService;
        _discountProductService = discountProductService;
        _updateProductPriceService = updateProductPriceService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        List<GetProductsDTO> products = _getProductsService.GetProducts();
        return Ok(products);
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetProduct(int id)
    {
        Result<GetProductDTO> getProductResult = _getProductService.GetProduct(id);
        return ConvertResultToHttpResponse(getProductResult);
    }

    [HttpPost]
    [Route("{id}/apply-discount")]
    public IActionResult DiscountProduct(int id, [FromBody] decimal discountPercentage)
    {
        var request = new DiscountProductRequest() { ProductID = id, DiscountPercentage = discountPercentage };
        Result<DiscountProductResponse> discountResult = _discountProductService.DiscountProduct(request);
        return ConvertResultToHttpResponse(discountResult);
    }

    [HttpPut]
    [Route("{id}/update-price")]
    public IActionResult UpdateProductPrice(int id, [FromBody] decimal newPrice)
    {
        var request = new UpdatePriceProductRequest() { ProductID = id, NewPrice = newPrice };
        Result<UpdatePriceProductResponse> changePriceResult = _updateProductPriceService.UpdatePrice(request);
        return ConvertResultToHttpResponse(changePriceResult);
    }

    private IActionResult ConvertResultToHttpResponse<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return BadRequest(result.ErrorMessage);
    }
}