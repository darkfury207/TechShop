using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;


namespace TechShop.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string? Color { get; set; }
        public string? Memory { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
        public int StockQuantity { get; set; } = 10;

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}