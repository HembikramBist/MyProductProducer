namespace Producer.Core.Entities;

public class ProductMaterial : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int SellingPrice  { get; set; }

    public int RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;

    public int RequiredQuantity { get; set; } // Quantity needed per product unit
    
}