using Microsoft.AspNetCore.SignalR;
using MissTerra.Hubs;
using System.Threading.Tasks;

namespace MissTerra.Services
{
    public class RealTimeNotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public RealTimeNotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyNewOrderAsync(string orderNumber, string customerName)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("NewOrder", orderNumber, customerName);
        }

        public async Task NotifyNewProductAsync(string productName)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("NewProduct", productName);
        }

        public async Task NotifyLowStockAsync(string productName, int stockQuantity)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("LowStock", productName, stockQuantity);
        }

        public async Task NotifyAllAsync(string title, string message, string type)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", title, message, type);
        }
    }
}