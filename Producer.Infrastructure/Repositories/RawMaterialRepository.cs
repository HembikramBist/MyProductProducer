using Microsoft.EntityFrameworkCore;
using Producer.Application.DTOs;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;

namespace Producer.Infrastructure.Repositories;

public class RawMaterialRepository : IRawMaterialRepository
{
    private readonly ApplicationDbContext _context;
    
    public RawMaterialRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RawMaterial> AddAsync(RawMaterial material)
    {
        _context.RawMaterials.Add(material);
        await _context.SaveChangesAsync();
        return material;
    }

    public async Task<List<RawMaterial>> GetAllAsync()
    {
        return await _context.RawMaterials.Include(r => r.Purchases ).ToListAsync();
    }

    public async Task<RawMaterial?> GetByIdAsync(int id)
    {
        return await _context.RawMaterials.FindAsync(id);
    }
    
    

   
}