namespace Producer.Application.DTOs;

public class ProductionResponse
{
    public int ProductionId { get; set; }
    public int SellingPrice  { get; set; }
    public int ProductId { get; set; }
    public int QuantityProduced { get; set; }
    public DateTime CreatedDate { get; set; }
    public List<SupplierUsageResponse> SupplierUsage { get; set; } = new();
}