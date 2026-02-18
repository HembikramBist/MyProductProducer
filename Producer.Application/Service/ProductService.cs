using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IRawMaterialRepository _rawMaterialRepo;

        public ProductService(
            IProductRepository productRepo,
            IRawMaterialRepository rawMaterialRepo)
        {
            _productRepo = productRepo;
            _rawMaterialRepo = rawMaterialRepo;
        }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Product name is required.");

            var product = new Product
            {
                Name = request.Name,
                SellingPrice = request.SellingPrice
            };

            product = await _productRepo.AddProductAsync(product);

            var materials = new List<ProductMaterial>();

            foreach (var rm in request.RawMaterialsToUse)
            {
                var rawMaterial =
                    await _rawMaterialRepo.GetByIdAsync(rm.RawMaterialId);

                if (rawMaterial == null)
                    throw new Exception($"Raw material {rm.RawMaterialId} not found");

                materials.Add(new ProductMaterial
                {
                    ProductId = product.Id,
                    RawMaterialId = rm.RawMaterialId,
                    RequiredQuantity = rm.RequiredQuantity
                });
            }

            if (materials.Any())
                await _productRepo.AddProductMaterialsAsync(materials);

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                SellingPrice = product.SellingPrice,
                RawMaterialsToUse = materials.Select(m => new ProductMaterialResponse
                {
                    RawMaterialId = m.RawMaterialId,
                    Quantity = m.RequiredQuantity
                }).ToList()
            };
        }

        public async Task<List<ProductResponse>> GetAllProductsAsync()
        {
            var products = await _productRepo.GetAllProductsAsync();

            return products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                SellingPrice = p.SellingPrice,
                RawMaterialsToUse = p.ProductMaterials.Select(pm => new ProductMaterialResponse
                {
                    RawMaterialId = pm.RawMaterialId,
                    RawMaterialName = pm.RawMaterial.MaterialName,
                    Quantity = pm.RequiredQuantity
                }).ToList()
            }).ToList();
        }
    }
}