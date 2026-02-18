using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Application.Services
{
    public class MaterialPurchaseService : IRawMaterialPurchaseService
    {
        private readonly IRawMaterialPurchaseRepository _repo;
        private readonly IRawMaterialRepository _rawMaterialRepo;
        private readonly ISupplierRepository _supplierRepo;

        public MaterialPurchaseService(
            IRawMaterialPurchaseRepository repo,
            IRawMaterialRepository rawMaterialRepo,
            ISupplierRepository supplierRepo)
        {
            _repo = repo;
            _rawMaterialRepo = rawMaterialRepo;
            _supplierRepo = supplierRepo;
        }

        public async Task<MaterialPurchaseResponse> CreateAsync(MaterialPurchaseRequest request)
        {
            var rawMaterial = await _rawMaterialRepo.GetByIdAsync(request.RawMaterialId)
                ?? throw new Exception("Raw material not found");

            var supplier = await _supplierRepo.GetByIdAsync(request.SupplierId)
                ?? throw new Exception("Supplier not found");

            var purchase = new RawMaterialPurchase
            {
                RawMaterialId = rawMaterial.Id,
                SupplierId = supplier.Id,
                BatchNumber = request.BatchNumber,
                PurchasePrice = request.PurchasePrice,
                PurchasedQuantity = request.Quantity,
                RemainingQuantity = request.Quantity,
                PurchaseDate = request.PurchaseDate
            };

            await _repo.AddAsync(purchase);

            return new MaterialPurchaseResponse
            {
                Id = purchase.Id,
                RawMaterial = rawMaterial.MaterialName,
                Supplier = supplier.Name,
                BatchNumber = purchase.BatchNumber,
                PurchasedQuantity = purchase.PurchasedQuantity,
                RemainingQuantity = purchase.RemainingQuantity,
                PurchasePrice = purchase.PurchasePrice,
                PurchaseDate = purchase.PurchaseDate
            };
        }

        public async Task<List<MaterialPurchaseResponse>> GetAllAsync()
        {
            var purchases = await _repo.GetAllAsync();

            return purchases.Select(p => new MaterialPurchaseResponse
            {
                Id = p.Id,
                RawMaterial = p.RawMaterial.MaterialName,
                Supplier = p.Supplier.Name,
                BatchNumber = p.BatchNumber,
                PurchasedQuantity = p.PurchasedQuantity,
                RemainingQuantity = p.RemainingQuantity,
                PurchasePrice = p.PurchasePrice,
                PurchaseDate = p.PurchaseDate
            }).ToList();
        }
    }
}