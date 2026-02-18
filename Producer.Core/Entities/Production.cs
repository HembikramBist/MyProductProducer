namespace Producer.Core.Entities
{
    public class Production : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int SellingPrice { get; set; }
        public int QuantityProduced { get; set; }
        public string Notes { get; set; } = string.Empty;
        public virtual ICollection<MaterialConsumption> MaterialConsumptions { get; set; } = new List<MaterialConsumption>();
        
    }
}