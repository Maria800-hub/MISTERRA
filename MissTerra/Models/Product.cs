using System.ComponentModel.DataAnnotations;

namespace MissTerra.Models  // ✅ YEH NAMESPACE IMPORTANT HAI
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public string SuitType { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int StockQuantity { get; set; }
    }
}