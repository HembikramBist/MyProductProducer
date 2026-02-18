using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface IRawMaterialPurchaseRepository
{
   Task<RawMaterialPurchase>  AddAsync(RawMaterialPurchase purchase);
   Task< List<RawMaterialPurchase>> GetAllAsync();
    
    Task<RawMaterialPurchase?> GetBySupplierAndBatchAsync(
        int supplierId,
        string batchNumber);

    Task UpdateAsync(RawMaterialPurchase purchase);

}