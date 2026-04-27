using System.Threading.Tasks;

namespace MissTerra.Services
{
    public interface ISendGridService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string htmlContent);
        Task<bool> SendNewsletterConfirmationAsync(string toEmail);
        Task<bool> SendOrderConfirmationAsync(string toEmail, string customerName, int orderId, decimal totalAmount);
        Task<bool> SendOrderStatusUpdateAsync(string toEmail, string customerName, int orderId, string status);
        Task<bool> SendNewProductAlertAsync(string toEmail, string productName, decimal productPrice);
    }
}