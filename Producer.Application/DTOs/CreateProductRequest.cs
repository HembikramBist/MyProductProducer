namespace Producer.Application.DTOs;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public int SellingPrice { get; set; }
    public List<ProductMaterialRequest> RawMaterialsToUse { get; set; } = new();

}