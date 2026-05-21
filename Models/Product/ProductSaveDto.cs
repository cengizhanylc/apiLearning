namespace webApi.Models
{
    public class ProductSaveDto
    {
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}