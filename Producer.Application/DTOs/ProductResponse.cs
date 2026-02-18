namespace Producer.Application.DTOs;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SellingPrice  { get; set; }
    public List<ProductMaterialResponse> RawMaterialsToUse { get; set; } = new List<ProductMaterialResponse>();

}