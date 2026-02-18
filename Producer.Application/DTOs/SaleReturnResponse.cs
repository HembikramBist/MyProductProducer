namespace Producer.Application.DTOs;

public class SaleReturnResponse
{
    public int ReturnId { get; set; }
    public int SaleId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantityReturned { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
}