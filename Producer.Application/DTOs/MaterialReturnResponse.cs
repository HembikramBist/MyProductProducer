namespace Producer.Application.DTOs;

public class MaterialReturnResponse
{
    public int Id { get; set; }
    public string RawMaterial { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public int QuantityReturned { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
}