using Producer.Application.DTOs;

namespace Producer.Application.Interfaces;

public interface IProductionService
{
    Task<ProductionResponse> ProduceAsync(CreateProductionRequest request);
    Task<List<ProductionResponse>> GetAllAsync();
}