namespace Producer.Application.DTOs;

public class SupplierUsageResponse
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string RawMaterial { get; set; } = string.Empty;
    public int QuantityUsed { get; set; } = 0; // 0 if not used
    public string? BatchNumber { get; set; } = null;
    
}