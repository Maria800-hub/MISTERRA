using MissTerra.Models;

namespace MissTerra.ViewModels
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; } = new Product();
        public List<Product> RelatedProducts { get; set; } = new List<Product>();

        // Cart and User Info
        public int CartItemCount { get; set; }
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;

        // UI Helper Properties
        public int SelectedQuantity { get; set; } = 1;
        public bool IsInStock => Product.StockQuantity > 0;
        public string StockStatus => IsInStock ? "In Stock" : "Out of Stock";
        public string StockStatusClass => IsInStock ? "stock-in" : "stock-out";

        // Thumbnail Images (for gallery)
        public List<string> ProductImages { get; set; } = new List<string>();
    }
}