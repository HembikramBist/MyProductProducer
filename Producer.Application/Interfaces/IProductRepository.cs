using Producer.Core.Entities;

namespace Producer.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> AddProductAsync(Product product);
        Task AddProductMaterialsAsync(List<ProductMaterial> materials);

        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetByIdAsync(int productId);

        Task SaveChangesAsync();
    }
}