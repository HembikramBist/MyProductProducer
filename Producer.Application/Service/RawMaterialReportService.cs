using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Application.Services
{
    public class RawMaterialReportService : IRawMaterialReportService
    {
        private readonly IRawMaterialRepository _rawMaterialRepo;
        private readonly ISupplierRepository _supplierRepo;
        private readonly IRawMaterialPurchaseRepository _purchaseRepo;
        private readonly IProductionRepository _productionRepo;

        public RawMaterialReportService(
            IRawMaterialRepository rawMaterialRepo,
            ISupplierRepository supplierRepo,
            IRawMaterialPurchaseRepository purchaseRepo,
            IProductionRepository productionRepo)
        {
            _rawMaterialRepo = rawMaterialRepo;
            _supplierRepo = supplierRepo;
            _purchaseRepo = purchaseRepo;
            _productionRepo = productionRepo;
        }

        public async Task<List<RawMaterialSupplierUsageResponse>> GetSupplierUsageAsync(int? rawMaterialId)
        {
            var rawMaterials = await _rawMaterialRepo.GetAllAsync();
            var suppliers = await _supplierRepo.GetAllAsync();
            var purchases = await _purchaseRepo.GetAllAsync();
            var consumptions = await _productionRepo.GetAllConsumptionsAsync();

            if (rawMaterialId.HasValue)
                rawMaterials = rawMaterials.Where(r => r.Id == rawMaterialId).ToList();

            return (
                from rm in rawMaterials
                from s in suppliers
                let purchasedQty = purchases
                    .Where(p => p.RawMaterialId == rm.Id && p.SupplierId == s.Id)
                    .Sum(p => p.PurchasedQuantity)
                let usedQty = consumptions
                    .Where(c => c.RawMaterialId == rm.Id && c.RawMaterialPurchase.SupplierId == s.Id)
                    .Sum(c => c.QuantityUsed)
                select new RawMaterialSupplierUsageResponse
                {
                    RawMaterialId = rm.Id,
                    RawMaterialName = rm.MaterialName,
                    SupplierId = s.Id,
                    SupplierName = s.Name,
                    PurchasedQuantity = purchasedQty,
                    UsedQuantity = usedQty,
                    RemainingQuantity = purchasedQty - usedQty
                }
            ).ToList();
        }
    }
}