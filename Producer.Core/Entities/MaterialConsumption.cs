namespace Producer.Core.Entities;

public class MaterialConsumption : BaseEntity
{
    public int ProductionId { get; set; }
    public Production Production { get; set; } = null!;

    public int RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;

    public int RawMaterialPurchaseId { get; set; }
    public RawMaterialPurchase RawMaterialPurchase { get; set; } = null!;

    public int QuantityUsed { get; set; }
    public DateTime UsedAt { get; set; } = DateTime.UtcNow;
}