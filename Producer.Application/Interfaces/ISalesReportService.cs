using Producer.Application.DTOs;

namespace Producer.Application.Interfaces;

public interface ISalesReportService
{
   Task<List<ProductSalesReportResponse>> GetProductSalesReportAsync();
}