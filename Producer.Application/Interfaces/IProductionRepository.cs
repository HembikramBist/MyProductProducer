using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface IProductionRepository
{
    Task AddProductionAsync(Production production);
    Task AddMaterialConsumptionAsync(MaterialConsumption consumption);

    Task<List<ProductMaterial>> GetProductMaterialsAsync(int productId);
    Task<List<RawMaterialPurchase>> GetAvailablePurchasesAsync(int rawMaterialId);

    Task<List<Supplier>> GetAllSuppliersAsync();
    Task<List<Production>> GetProductionsAsync();
    Task<List<MaterialConsumption>> GetAllConsumptionsAsync();

    Task SaveChangesAsync();

}