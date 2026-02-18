namespace Producer.Application.DTOs
{
    public class CreateSupplierRequest
    {
        public string Name { get; set; } = string.Empty;
        public string ContactInfo { get; set; } = string.Empty;
        public int SupplierPhone { get; set; }
       
    }
}