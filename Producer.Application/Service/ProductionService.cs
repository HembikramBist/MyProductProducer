using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Application.Services
{
    public class ProductionService : IProductionService
    {
        private readonly IProductionRepository _repo;

        public ProductionService(IProductionRepository repo)
        {
            _repo = repo;
        }

        
        // CREATE PRODUCTION (FIFO)
         
        public async Task<ProductionResponse> ProduceAsync(CreateProductionRequest request)
        {
            var production = new Production
            {
                ProductId = request.ProductId,
                SellingPrice = request.SellingPrice,
                QuantityProduced = request.QuantityToProduce
            };

            await _repo.AddProductionAsync(production);
            await _repo.SaveChangesAsync(); // generates ProductionId

            var productMaterials =
                await _repo.GetProductMaterialsAsync(request.ProductId);

            if (!productMaterials.Any())
                throw new Exception("Product has no BOM defined.");

            foreach (var pm in productMaterials)
            {
                int requiredQty = pm.RequiredQuantity * request.QuantityToProduce;

                var purchases =
                    await _repo.GetAvailablePurchasesAsync(pm.RawMaterialId);

                foreach (var purchase in purchases)
                {
                    if (requiredQty <= 0)
                        break;

                    int usedQty = Math.Min(purchase.RemainingQuantity, requiredQty);

                    purchase.RemainingQuantity -= usedQty;
                    requiredQty -= usedQty;

                    await _repo.AddMaterialConsumptionAsync(new MaterialConsumption
                    {
                        ProductionId = production.Id,
                        RawMaterialId = pm.RawMaterialId,
                        RawMaterialPurchaseId = purchase.Id,
                        QuantityUsed = usedQty
                    });
                }

                if (requiredQty > 0)
                    throw new Exception(
                        $"Insufficient stock for RawMaterial '{pm.RawMaterial.MaterialName}'");
            }

            await _repo.SaveChangesAsync();

            return new ProductionResponse
            {
                ProductionId = production.Id,
                ProductId = production.ProductId,
                QuantityProduced = production.QuantityProduced,
                SellingPrice = production.SellingPrice,
                CreatedDate = production.CreatedDate
            };
        }

        // GET ALL PRODUCTIONS
         
        public async Task<List<ProductionResponse>> GetAllAsync()
        {
            var productions = await _repo.GetProductionsAsync();
            var consumptions = await _repo.GetAllConsumptionsAsync();
            var suppliers = await _repo.GetAllSuppliersAsync();

            var result = new List<ProductionResponse>();

            foreach (var production in productions)
            {
                var productionConsumptions =
                    consumptions.Where(c => c.ProductionId == production.Id).ToList();

                var supplierUsage = new List<SupplierUsageResponse>();

                // Used suppliers
                foreach (var c in productionConsumptions)
                {
                    supplierUsage.Add(new SupplierUsageResponse
                    {
                        SupplierId = c.RawMaterialPurchase.SupplierId,
                        SupplierName = c.RawMaterialPurchase.Supplier.Name,
                        RawMaterial = c.RawMaterial.MaterialName,
                        QuantityUsed = c.QuantityUsed,
                        BatchNumber = c.RawMaterialPurchase.BatchNumber
                    });
                }

                // Unused suppliers → 0
                var usedSupplierIds = supplierUsage
                    .Select(s => s.SupplierId)
                    .Distinct()
                    .ToList();

                foreach (var supplier in suppliers)
                {
                    if (!usedSupplierIds.Contains(supplier.Id))
                    {
                        supplierUsage.Add(new SupplierUsageResponse
                        {
                            SupplierId = supplier.Id,
                            SupplierName = supplier.Name,
                            RawMaterial = null,
                            QuantityUsed = 0,
                            BatchNumber = null
                        });
                    }
                }

                result.Add(new ProductionResponse
                {
                    ProductionId = production.Id,
                    ProductId = production.ProductId,
                    QuantityProduced = production.QuantityProduced,
                    CreatedDate = production.CreatedDate,
                    SupplierUsage = supplierUsage
                });
            }

            return result;
        }
    }
}