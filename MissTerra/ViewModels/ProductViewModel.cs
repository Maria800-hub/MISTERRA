using MissTerra.Models;

namespace MissTerra.ViewModels
{
    public class ProductViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        // Filter Properties
        public string? SelectedCategory { get; set; }
        public string? SearchQuery { get; set; }
        public string? SortBy { get; set; }

        // Filter Options
        public List<string> Categories { get; set; } = new List<string> { "All", "Two Piece", "Three Piece" };
        public List<SortOption> SortOptions { get; set; } = new List<SortOption>
        {
            new SortOption { Value = "name_asc", Text = "Name: A to Z" },
            new SortOption { Value = "name_desc", Text = "Name: Z to A" },
            new SortOption { Value = "price_asc", Text = "Price: Low to High" },
            new SortOption { Value = "price_desc", Text = "Price: High to Low" },
            new SortOption { Value = "newest", Text = "Newest First" }
        };

        // Pagination Properties
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalPages { get; set; }
        public int TotalProducts { get; set; }

        // Cart Item Count (for navbar)
        public int CartItemCount { get; set; }
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class SortOption
    {
        public string Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}