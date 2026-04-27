using System.Threading.Tasks;

namespace MissTerra.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendOrderConfirmationEmailAsync(string toEmail, string customerName, int orderId, decimal totalAmount);
        Task SendOrderStatusUpdateEmailAsync(string toEmail, string customerName, int orderId, string status);
        Task SendNewsletterConfirmationEmailAsync(string toEmail);
        Task SendWelcomeEmailAsync(string toEmail, string customerName);
        Task SendNewProductAlertEmailAsync(string toEmail, string productName, decimal productPrice, string productImageUrl);
        Task SendSystemUpdateEmailAsync(string toEmail, string subject, string message, string buttonText, string buttonLink);
    }
}