using Microsoft.EntityFrameworkCore;
using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;

namespace Producer.Infrastructure.Repositories
{
    public class RawMaterialPurchaseRepository : IRawMaterialPurchaseRepository
    {
        private readonly ApplicationDbContext _context;

        public RawMaterialPurchaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RawMaterialPurchase> AddAsync(RawMaterialPurchase purchase)
        {
            await _context.RawMaterialPurchases.AddAsync(purchase);
            await _context.SaveChangesAsync();
            return purchase;
        }

        public async Task<List<RawMaterialPurchase>> GetAllAsync()
        {
            return await _context.RawMaterialPurchases
                .Include(p => p.RawMaterial)
                .Include(p => p.Supplier)
                .ToListAsync();
        }

        public async Task<RawMaterialPurchase?> GetBySupplierAndBatchAsync(
            int supplierId,
            string batchNumber)
        {
            return await _context.RawMaterialPurchases
                .FirstOrDefaultAsync(p =>
                    p.SupplierId == supplierId &&
                    p.BatchNumber == batchNumber);
        }

        public async Task UpdateAsync(RawMaterialPurchase purchase)
        {
            _context.RawMaterialPurchases.Update(purchase);
            await _context.SaveChangesAsync();
        }
    }
}