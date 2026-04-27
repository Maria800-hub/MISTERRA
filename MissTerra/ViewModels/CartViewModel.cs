using MissTerra.Models;

namespace MissTerra.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemViewModel> CartItems { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; } = 200;
        public decimal Total => Subtotal + Shipping;
        public int ItemCount => CartItems.Sum(x => x.Quantity);

        public decimal FreeShippingThreshold { get; set; } = 5000;
        public bool IsFreeShippingEligible => Subtotal >= FreeShippingThreshold;
        public decimal AmountForFreeShipping => IsFreeShippingEligible ? 0 : FreeShippingThreshold - Subtotal;

        public int CartItemCount { get; set; }
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
        public int MaxStock { get; set; }
        public string SuitType { get; set; } = string.Empty;
    }
}