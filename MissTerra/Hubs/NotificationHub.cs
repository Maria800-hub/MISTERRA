using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace MissTerra.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public async Task SendNotification(string title, string message, string type)
        {
            await Clients.All.SendAsync("ReceiveNotification", title, message, type);
        }

        public async Task SendOrderNotification(string orderNumber, string customerName)
        {
            await Clients.Group("Admins").SendAsync("NewOrder", orderNumber, customerName);
        }

        public async Task SendProductNotification(string productName)
        {
            await Clients.Group("Admins").SendAsync("NewProduct", productName);
        }

        public async Task SendLowStockAlert(string productName, int stockQuantity)
        {
            await Clients.Group("Admins").SendAsync("LowStock", productName, stockQuantity);
        }

        public override async Task OnConnectedAsync()
        {
            // Check if user is admin
            var isAdmin = Context.User?.IsInRole("Admin") ?? false;
            if (isAdmin)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var isAdmin = Context.User?.IsInRole("Admin") ?? false;
            if (isAdmin)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admins");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}