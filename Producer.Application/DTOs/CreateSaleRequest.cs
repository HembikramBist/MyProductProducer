namespace Producer.Application.DTOs;

public class CreateSaleRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal SellingPrice { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
}