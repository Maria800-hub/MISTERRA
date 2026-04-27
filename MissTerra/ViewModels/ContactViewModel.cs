using System.ComponentModel.DataAnnotations;

namespace MissTerra.ViewModels
{
    public class ContactViewModel
    {
        public int CartItemCount { get; set; }
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;

        public ContactFormModel ContactForm { get; set; } = new ContactFormModel();

        // Store Information
        public string StoreEmail { get; set; } = "subhanmaria16@gmail.com";
        public string StorePhone { get; set; } = "+92 328 6519808";
        public string StoreAddress { get; set; } = "Lahore, Pakistan";
        public string WorkingHours { get; set; } = "Monday - Saturday: 10:00 AM - 8:00 PM";

        public List<SocialMediaLink> SocialLinks { get; set; } = new List<SocialMediaLink>
        {
            new SocialMediaLink { Platform = "Instagram", Icon = "instagram", Url = "https://instagram.com/missterra", Color = "#e4405f" },
            new SocialMediaLink { Platform = "Facebook", Icon = "facebook", Url = "https://facebook.com/missterra", Color = "#1877f2" },
            new SocialMediaLink { Platform = "TikTok", Icon = "tiktok", Url = "https://tiktok.com/@missterra", Color = "#000000" },
            new SocialMediaLink { Platform = "WhatsApp", Icon = "whatsapp", Url = "https://wa.me/923286519808", Color = "#25d366" }
        };
    }

    public class ContactFormModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject is required")]
        [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        [MinLength(10, ErrorMessage = "Message must be at least 10 characters")]
        public string Message { get; set; } = string.Empty;
    }

    public class SocialMediaLink
    {
        public string Platform { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }
}