using System.Collections.Generic;

namespace MissTerra.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string SuitType { get; set; }
        public int StockQuantity { get; set; }
    }

    public class HomeViewModel
    {
        public List<ProductViewModel> AllProducts { get; set; } = new List<ProductViewModel>();
        public List<ProductViewModel> FeaturedProducts { get; set; } = new List<ProductViewModel>();
        public int TwoPieceCount { get; set; }
        public int ThreePieceCount { get; set; }
        public int TotalProducts { get; set; }
        public int NewArrivalsCount { get; set; }
    }
}