namespace Producer.Application.DTOs;

public class MaterialReturnRequest
{
    public int RawMaterialPurchaseId { get; set; }
    public int QuantityReturned { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
}