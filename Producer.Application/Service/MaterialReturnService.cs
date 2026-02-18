using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Application.Services
{
    public class MaterialReturnService : IMaterialReturnService
    {
        private readonly IRawMaterialReturnRepository _returnRepo;
        private readonly IRawMaterialPurchaseRepository _purchaseRepo;

        public MaterialReturnService(
            IRawMaterialReturnRepository returnRepo,
            IRawMaterialPurchaseRepository purchaseRepo)
        {
            _returnRepo = returnRepo;
            _purchaseRepo = purchaseRepo;
        }

        public async Task<MaterialReturnResponse> ReturnAsync(MaterialReturnRequest request)
        {
            var purchases = await _purchaseRepo.GetAllAsync();
            var purchase = purchases.FirstOrDefault(p => p.Id == request.RawMaterialPurchaseId)
                ?? throw new Exception("Purchase not found");

            if (request.QuantityReturned > purchase.RemainingQuantity)
                throw new Exception("Invalid return quantity");

            
            purchase.RemainingQuantity =  - request.QuantityReturned;
            purchase.PurchasedQuantity =  - request.QuantityReturned;
            await _purchaseRepo.UpdateAsync(purchase);

            return new MaterialReturnResponse
            {
                Id = request.RawMaterialPurchaseId,
                RawMaterial = purchase.RawMaterial.MaterialName,
                Supplier = purchase.Supplier.Name,
                BatchNumber = purchase.BatchNumber,
                QuantityReturned = request.QuantityReturned,
                Reason = request.Reason,
                ReturnDate = request.ReturnDate
            };
        }

        public async Task<List<MaterialReturnResponse>> GetAllAsync()
        {
            return _returnRepo.GetAll().Select(r => new MaterialReturnResponse
            {
                Id = r.Id,
                RawMaterial = r.RawMaterialPurchase.RawMaterial.MaterialName,
                Supplier = r.RawMaterialPurchase.Supplier.Name,
                BatchNumber = r.RawMaterialPurchase.BatchNumber,
                QuantityReturned = r.QuantityReturned,
                Reason = r.Reason,
                ReturnDate = r.ReturnDate
            }).ToList();
        }
    }
}