using Producer.Application.DTOs;

namespace Producer.Application.Interfaces;

public interface IProductService
{
    Task<ProductResponse> CreateProductAsync(CreateProductRequest request);
    // get product with list
    Task<List<ProductResponse>> GetAllProductsAsync();
}