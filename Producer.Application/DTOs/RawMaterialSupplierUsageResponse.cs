namespace Producer.Application.DTOs;

public class RawMaterialSupplierUsageResponse
{
    public int RawMaterialId { get; set; }
    public string RawMaterialName { get; set; } = string.Empty;

    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;

    public int PurchasedQuantity { get; set; }
    public int UsedQuantity { get; set; }
    public int RemainingQuantity { get; set; }
}
