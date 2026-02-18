using Microsoft.EntityFrameworkCore;
using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;

namespace Producer.Infrastructure.Repositories;

public class RawMaterialReturnRepository : IRawMaterialReturnRepository
{
    private readonly ApplicationDbContext _context;
    public RawMaterialReturnRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public RawMaterialReturn Add(RawMaterialReturn rmReturn)
    {
        _context.RawMaterialReturns.Add(rmReturn);
        _context.SaveChanges();
        return rmReturn;
            
    }
    
    public List<RawMaterialReturn> GetAll()
    {
        return _context.RawMaterialReturns
            .Include(r => r.RawMaterialPurchase)
            .ThenInclude(p => p.RawMaterial)
            .Include(r => r.RawMaterialPurchase)
            .ThenInclude(p => p.Supplier)
            .ToList();
    }
}