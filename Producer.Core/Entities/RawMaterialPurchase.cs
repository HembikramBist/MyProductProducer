using System.ComponentModel.DataAnnotations.Schema;

namespace Producer.Core.Entities;

public class RawMaterialPurchase : BaseEntity
{
    public int RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public string BatchNumber { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public int PurchasedQuantity { get; set; }
    public int RemainingQuantity { get; set; } // This will be updated during consumption
        
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public virtual ICollection<MaterialConsumption> Consumptions { get; set; } = new List<MaterialConsumption>();
}