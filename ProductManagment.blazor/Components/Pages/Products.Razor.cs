using Microsoft.AspNetCore.Components;
using ProductManagment.API.Shared;
using ProductManagment.blazor.Components.Shared;
using ProductManagment.blazor.API;
using ProductManagment.Shared.DTOs;
using ProductManagment.Shared.Responses;

namespace ProductManagment.blazor.Components.Pages;

public partial class Products : ComponentBase
{
    protected List<GetProductsDTO> _products { get; set; } = new();

    protected PriceEditHistoryModal ViewPriceHistoryModal { get; set; } = new();
    protected GetProductDTO CurrentViewHistoryProduct { get; set; } = new();

    protected UpdatePriceModal UpdatePriceModal { get; set; } = new();
    protected GetProductsDTO CurrentUpdatePriceProduct { get; set; } = new();

    protected ApplyDiscountModal ApplyDiscountModal { get; set; } = new();
    protected GetProductsDTO CurrentApplyDiscountProduct { get; set; } = new();

    protected Result? APIResult { get; set; }
    protected string SuccessMessage { get; set; } = string.Empty;

    protected async Task UpdatePrice(GetProductsDTO productDTO)
    {
        CurrentUpdatePriceProduct = productDTO;
        UpdatePriceModal.Show(productDTO);
    }

    protected async Task ConfirmPrice(decimal newPrice)
    {
        var responseResult = await TidyHttpClient.PutAsync<decimal, UpdatePriceProductResponse>($"/products/{CurrentUpdatePriceProduct.Id}/update-price", newPrice);
        if (responseResult.IsSuccess)
        {
            ShowSuccessMessage(responseResult, $"{CurrentUpdatePriceProduct.Name} has successfully updated its price to {responseResult.Value.NewPrice.ToUKPricingDisplay()}");
            CurrentUpdatePriceProduct.Price = responseResult.Value.NewPrice;
            CurrentUpdatePriceProduct.LastUpdated = responseResult.Value.LastUpdated;
        }
        else
        {
            ShowErrorMessage(responseResult);
        }
        StateHasChanged();
    }

    protected async Task DiscountProduct(GetProductsDTO productDTO)
    {
        CurrentApplyDiscountProduct = productDTO;
        ApplyDiscountModal.Show(productDTO);
    }

    protected async Task ConfirmDiscount(decimal discount)
    {
        var responseResult = await TidyHttpClient.PostAsync<decimal, DiscountProductResponse>($"/products/{CurrentApplyDiscountProduct.Id}/apply-discount", discount);
        if (responseResult.IsSuccess)
        {
            ShowSuccessMessage(responseResult, $"{CurrentApplyDiscountProduct.Name} has successfully applied a discount of {discount}%, new price is {responseResult.Value.DiscountedPrice.ToUKPricingDisplay()}");
            CurrentApplyDiscountProduct.Price = responseResult.Value.DiscountedPrice;
        }
        else
        {
            ShowErrorMessage(responseResult);
        }
        StateHasChanged();
    }

    protected void ShowSuccessMessage(Result result, string successMessage)
    {
        APIResult = result;
        SuccessMessage = successMessage;
    }

    protected void ShowErrorMessage(Result result)
    {
        APIResult = result;
    }

    protected void ClearMessage()
    {
        APIResult = null;
        SuccessMessage = string.Empty;
    }

    protected async Task ViewHistory(GetProductsDTO getProductsDTO)
    {
        Result<GetProductDTO> getHistoryResult = await TidyHttpClient.GetAsync<GetProductDTO>($"/products/{getProductsDTO.Id}");
        if (getHistoryResult.IsSuccess)
        {
            CurrentViewHistoryProduct = getHistoryResult.Value;
            ViewPriceHistoryModal.Show();
        }
        else
        {
            APIResult = Result.Failure($"Unable to load product history for {getProductsDTO.Name}"); 
        }
        StateHasChanged();
    }

    protected async override Task OnInitializedAsync()
    {
        Result<List<GetProductsDTO>> getProductsResult = await TidyHttpClient.GetAsync<List<GetProductsDTO>>("/products");
        if (getProductsResult.IsSuccess)
        {
            _products = getProductsResult.Value;
        }
        else
        {
            APIResult = Result.Failure("Unable to load products");
        }
        StateHasChanged();
    }
}
