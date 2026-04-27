using System.Collections.Generic;
using System.Linq;

namespace MissTerra.ViewModels
{
    public class CartSessionItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
    }

    public class CartSession
    {
        public List<CartSessionItem> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Subtotal);
        public int ItemCount => Items.Sum(x => x.Quantity);
    }
}
