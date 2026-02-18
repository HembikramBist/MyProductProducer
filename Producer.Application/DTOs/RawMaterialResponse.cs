namespace Producer.Application.DTOs;

public class RawMaterialResponse
{
    public int Id { get; set; }
    public string MaterialName { get; set; }
    public int TotalQuantity { get; set; }
    public DateTime CreatedDate { get; set; }
}