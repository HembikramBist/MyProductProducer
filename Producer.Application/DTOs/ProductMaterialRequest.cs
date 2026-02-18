namespace Producer.Application.DTOs;

public class ProductMaterialRequest
{
    public int RawMaterialId { get; set; }
    public int RequiredQuantity { get; set; }
}