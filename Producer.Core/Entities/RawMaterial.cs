namespace Producer.Core.Entities;

public class RawMaterial : BaseEntity
{
    public string MaterialName { get; set; }
    public virtual ICollection<RawMaterialPurchase> Purchases { get; set; } = new List<RawMaterialPurchase>();
    public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
    public virtual ICollection<MaterialConsumption> Consumptions { get; set; } = new List<MaterialConsumption>();
}