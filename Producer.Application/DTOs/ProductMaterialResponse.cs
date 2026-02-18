namespace Producer.Application.DTOs;

public class ProductMaterialResponse
{
    public int RawMaterialId { get; set; }
    public string RawMaterialName { get; set; } = string.Empty;
    public int Quantity { get; set; }
} 