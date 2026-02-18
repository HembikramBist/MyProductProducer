using Producer.Application.DTOs;

namespace Producer.Application.Interfaces;

public interface ISaleReturnService
{
    Task<SaleReturnResponse> ReturnSaleAsync(CreateSaleReturnRequest request);
}