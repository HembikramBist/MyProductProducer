using Producer.Application.DTOs;

namespace Producer.Application.Interfaces;

public interface ISaleService
{ 
    
    Task<SaleResponse> SellProductAsync(CreateSaleRequest request);
    Task<List<SaleResponse>> GetAllSalesAsync();
   
}