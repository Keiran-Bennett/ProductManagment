using ProductManagment.API.Features.ProductManagment.Domain;
using ProductManagment.API.Features.ProductManagment.Repo;
using ProductManagment.Shared.DTOs;

namespace ProductManagment.API.Features.ProductManagment.GetProducts;

public class GetProductsService
{
    private ProductRepository _productRepository;
    public GetProductsService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
       
    /*Decision decision - for simplicity mapped straight from domain object,  in a more complicated system would seperate read and write access  
     */
    public List<GetProductsDTO> GetProducts()
    {
        List<Product> products = _productRepository.GetProducts();

        return products
            .Select(p =>
            new GetProductsDTO
            {
                Id = p.Id,
                Price = p.CurrentPrice.Value,
                Name = p.Name,
                LastUpdated = p.LastUpdated
            }).ToList();
    }
}
