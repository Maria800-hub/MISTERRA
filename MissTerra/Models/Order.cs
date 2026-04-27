using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MissTerra.Models
{
    public class Order
    {
        public int Id { get; set; }

        // Link to user (nullable for guest orders)
        public string UserId { get; set; }

        public DateTime OrderDate { get; set; }

        // Totals and customer/shipping details expected by controllers
        public decimal TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string ShippingAddress { get; set; }
        public string OrderStatus { get; set; }

        // Navigation property for order items
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
    