using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace Producer.Infrastructure.Repositories
{
    public class ProductionRepository : IProductionRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductionRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ProductMaterial>> GetProductMaterialsAsync(int productId)
        {
            return await _dbContext.ProductMaterials
                .Include(pm => pm.RawMaterial)
                .Where(pm => pm.ProductId == productId)
                .ToListAsync();
        }

        public async Task<List<RawMaterialPurchase>> GetAvailablePurchasesAsync(int rawMaterialId)
        {
            return await _dbContext.RawMaterialPurchases
                .Include(p => p.Supplier)
                .Include(p => p.RawMaterial)
                .Where(p => p.RawMaterialId == rawMaterialId && p.RemainingQuantity > 0)
                .OrderBy(p => p.PurchaseDate) // FIFO
                .ToListAsync();
        }

        public async Task AddProductionAsync(Production production)
        {
            await _dbContext.Productions.AddAsync(production);
        }

        public async Task AddMaterialConsumptionAsync(MaterialConsumption consumption)
        {
            await _dbContext.MaterialConsumptions.AddAsync(consumption);
        }

        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            return await _dbContext.Suppliers.ToListAsync();
        }

        public async Task<List<Production>> GetProductionsAsync()
        {
            return await _dbContext.Productions.Include(p => p.Product).ToListAsync();
        }

        public async Task<List<MaterialConsumption>> GetAllConsumptionsAsync()
        {
            return await _dbContext.MaterialConsumptions
                .Include(c => c.RawMaterialPurchase)
                    .ThenInclude(p => p.Supplier)
                .Include(c => c.RawMaterial)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}