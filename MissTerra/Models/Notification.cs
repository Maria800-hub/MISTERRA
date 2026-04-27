using System;
using System.ComponentModel.DataAnnotations;

namespace MissTerra.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Message { get; set; }

        [Required]
        public string Type { get; set; } = "Info"; // Order, Stock, User, System

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? Link { get; set; }

        public string? Icon { get; set; }
    }
}