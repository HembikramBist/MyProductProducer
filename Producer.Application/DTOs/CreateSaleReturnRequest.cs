namespace Producer.Application.DTOs;

public class CreateSaleReturnRequest
{
    public int SaleId { get; set; }
    public int CustomerId { get; set; }
    public int QuantityReturned { get; set; }
    public string? Reason { get; set; }
}
