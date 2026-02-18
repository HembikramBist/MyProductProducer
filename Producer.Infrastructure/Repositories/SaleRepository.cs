using Microsoft.EntityFrameworkCore;
using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;

namespace Producer.Infrastructure.Repositories;

public class SaleRepository : ISaleRepository
{
    
    private readonly ApplicationDbContext _context;
    public SaleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Sale> AddSaleAsync(Sale sale)
    {
        _context.Sales.Add(sale);
       await _context.SaveChangesAsync();
        return sale;
        
    }

    public async Task<List<Sale>>  GetAllSalesAsync()
    {
        return await _context.Sales
            .Include(s => s.Product)
            .Include(s => s.Costumer)
            .ToListAsync();
    }

    public async Task<Sale?> GetByIdAsync(int saleId)
    {
        return await _context.Sales
            .Include(s => s.Product)
            .Include(s => s.Costumer)
            .FirstOrDefaultAsync(s => s.Id == saleId);
    }

    
}