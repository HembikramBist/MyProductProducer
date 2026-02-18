using Producer.Application.DTOs;

namespace Producer.Application.Interfaces;

public interface IMaterialReturnService
{
    Task<MaterialReturnResponse> ReturnAsync(MaterialReturnRequest request);
    Task<List<MaterialReturnResponse>> GetAllAsync();
}