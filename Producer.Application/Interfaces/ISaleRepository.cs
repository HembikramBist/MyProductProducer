using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface ISaleRepository
{
    Task<Sale?> GetByIdAsync(int saleId); 
    Task<Sale> AddSaleAsync(Sale sale);
    Task<List<Sale>> GetAllSalesAsync();
}