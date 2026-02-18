using Producer.Application.DTOs;
using Producer.Core.Entities;

namespace Producer.Application.Interfaces
{
    public interface IRawMaterialPurchaseService
    {
    
        Task<MaterialPurchaseResponse> CreateAsync(MaterialPurchaseRequest request);
        Task<List<MaterialPurchaseResponse>> GetAllAsync();
    }
}