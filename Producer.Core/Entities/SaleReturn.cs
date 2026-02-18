using Producer.Core.Entities;

public class SaleReturn : BaseEntity
{
    public int Id { get; set; }

    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public int CustomerId { get; set; }
    public Costumer Costumer { get; set; } = null!;

    public int QuantityReturned { get; set; }
    public string? Reason { get; set; }
    public DateTime ReturnDate { get; set; }
}