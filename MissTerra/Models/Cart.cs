using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MissTerra.Models
{
    public class Cart
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
