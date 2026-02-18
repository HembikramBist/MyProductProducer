namespace Producer.Application.DTOs;

public class MaterialPurchaseResponse
{
    public int Id { get; set; }
    public string RawMaterial { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public int PurchasedQuantity { get; set; }
    public int RemainingQuantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public DateTime PurchaseDate { get; set; }
}