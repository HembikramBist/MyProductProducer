namespace Producer.Application.DTOs;

public class CreateProductionRequest
{
    public int ProductId { get; set; }
    public int SellingPrice  { get; set; }
    public int QuantityToProduce  { get; set; }
    
    
}
