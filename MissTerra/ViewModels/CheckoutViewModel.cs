using System.ComponentModel.DataAnnotations;

namespace MissTerra.ViewModels
{
    public class CheckoutViewModel
    {
        public List<CartItemDisplayViewModel> CartItems { get; set; } = new();

        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone Number")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Shipping address is required")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; } = string.Empty;

        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "COD";

        [Display(Name = "Order Notes")]
        public string OrderNotes { get; set; } = string.Empty;

        // Calculated properties
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; } = 200;
        public decimal Total => Subtotal + Shipping;
        public int CartItemCount { get; set; }

        // User info
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class CartItemDisplayViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string SuitType { get; set; } = string.Empty;
        public decimal Subtotal => Price * Quantity;
    }
}