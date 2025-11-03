namespace ECommerceApi.Models
{
    public class Product
    {
        public int ProductId { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    // Rating from 0.0 to 5.0
    public double Rating { get; set; } = 0.0;
    // Number of reviews for the product
    public int ReviewCount { get; set; } = 0;
    public string ImageUrl { get; set; } = string.Empty; 
    public int StockQuantity { get; set; }
 
        public int CategoryId { get; set; }
        
        public Category Category { get; set; } = null!;
    }
}