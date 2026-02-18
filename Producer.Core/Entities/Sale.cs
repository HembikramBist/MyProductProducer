namespace Producer.Core.Entities;

public class Sale : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int QuantitySold { get; set; }
    public decimal SalingPrice { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public int CostumerId { get; set; }
    public Costumer? Costumer { get; set; }
    
}