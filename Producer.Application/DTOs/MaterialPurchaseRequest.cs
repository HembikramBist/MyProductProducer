namespace Producer.Application.DTOs;

public class MaterialPurchaseRequest
{
    public int RawMaterialId { get; set; }
    public int SupplierId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public int Quantity { get; set; }
    public DateTime PurchaseDate { get; set; }
}
