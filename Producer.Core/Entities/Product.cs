namespace Producer.Core.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int SellingPrice { get; set; }
    // Navigation properties
    public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
    public virtual ICollection<Production> Productions { get; set; } = new List<Production>();
}