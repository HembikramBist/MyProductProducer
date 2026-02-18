using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Application.Services;

public class SalesReportService : ISalesReportService
{
    private readonly ISaleRepository _saleRepository;

    public SalesReportService(ISaleRepository saleRepository)
    {
        _saleRepository = saleRepository;
    }


    public async Task<List<ProductSalesReportResponse>> GetProductSalesReportAsync()
    {
        var sales = await _saleRepository.GetAllSalesAsync();

        var report = sales.GroupBy(s => s.ProductId)
            .Select(g => new ProductSalesReportResponse
            {
                ProductId = g.Key,
                ProductName = g.First().Product.Name ?? "Unknown Product",
                TotalSold = g.Sum(s => s.QuantitySold),
                TotalRevenue = g.Sum(s => s.QuantitySold * s.SalingPrice)
            }).ToList();
        return report;
    }

}