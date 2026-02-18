using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface ISalesReturnRepo
{
    Task<SaleReturn> AddAsync(SaleReturn saleReturn);
    Task<int> GetTotalReturnedQtyAsync(int saleId);
}