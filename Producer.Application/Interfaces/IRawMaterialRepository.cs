using Producer.Core.Entities;

namespace Producer.Application.DTOs;

public interface IRawMaterialRepository
{
    Task<List<RawMaterial>> GetAllAsync();
    Task<RawMaterial?> GetByIdAsync(int id);
    Task<RawMaterial> AddAsync(RawMaterial material);
}