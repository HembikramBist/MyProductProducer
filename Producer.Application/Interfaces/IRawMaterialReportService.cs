using Producer.Application.DTOs;

namespace Producer.Application.Interfaces
{
    public interface IRawMaterialReportService
    {
        Task<List<RawMaterialSupplierUsageResponse>> GetSupplierUsageAsync(int? rawMaterialId);
    }
}