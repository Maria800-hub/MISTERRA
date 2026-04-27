using System.Text.Json.Serialization;

namespace MissTerra.Models
{
    public class GuestCartSession
    {
        public List<GuestCartSessionItem> Items { get; set; } = new();

        [JsonIgnore]
        public decimal Total => Items.Sum(x => x.Subtotal);

        [JsonIgnore]
        public int ItemCount => Items.Sum(x => x.Quantity);
    }

    public class GuestCartSessionItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }

        [JsonIgnore]
        public decimal Subtotal => Price * Quantity;
    }
}