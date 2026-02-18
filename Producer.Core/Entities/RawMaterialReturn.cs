namespace Producer.Core.Entities;

public class RawMaterialReturn : BaseEntity
{
    public int RawMaterialPurchaseId { get; set; }
    public RawMaterialPurchase RawMaterialPurchase { get; set; } = null!;

    public int QuantityReturned { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
}