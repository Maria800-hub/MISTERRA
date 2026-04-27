using MissTerra.Models;

namespace MissTerra.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> HeroProducts { get; set; } = new();
        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Product> TwoPieceProducts { get; set; } = new();
        public List<Product> ThreePieceProducts { get; set; } = new();
        public int CartItemCount { get; set; }
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; }
    }
}