using Producer.Application.DTOs;
using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface IRawMaterialService
{
    Task<List<RawMaterialResponse>> GetAllAsync(); // ✅ DTO
    Task<RawMaterial> CreateAsync(string materialName);
}