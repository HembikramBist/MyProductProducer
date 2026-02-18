namespace Producer.Core.Entities;

public class Supplier : BaseEntity
{
    public String Name { get; set; }
    public String ContactInfo { get; set; } 
    public int SupplierPhone { get; set; }
    public virtual ICollection<RawMaterialPurchase> RawMaterialPurchases { get; set; } = new List<RawMaterialPurchase>();
}