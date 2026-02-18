using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Application.Services;

public class RawMaterialService : IRawMaterialService
{
    private readonly IRawMaterialRepository _repo;

    public RawMaterialService(IRawMaterialRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<RawMaterialResponse>> GetAllAsync()
    {
        var materials = await _repo.GetAllAsync();

        return materials.Select(m => new RawMaterialResponse
        {
            Id = m.Id,
            MaterialName = m.MaterialName,
            CreatedDate = m.CreatedDate,
            TotalQuantity = m.Purchases.Sum(p => p.RemainingQuantity)
        }).ToList();
    }

    public async Task<RawMaterial> CreateAsync(string materialName)
    {
        var material = new RawMaterial
        {
            MaterialName = materialName,
            
        };

        return await _repo.AddAsync(material);
    }
}