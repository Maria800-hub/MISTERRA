using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using MissTerra.Models;

namespace MissTerra.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly RealTimeNotificationService _realTime;                 
        

        public NotificationService(ApplicationDbContext context, RealTimeNotificationService realTime)
        {
            _context = context;
            _realTime = realTime;
        }

        // Create notification for new order
        public async Task CreateOrderNotification(Order order)
        {
            var notification = new Notification
            {
                Title = "New Order Received",
                Message = $"Order #{order.Id} from {order.CustomerName} - ₨ {order.TotalAmount:N0}",
                Type = "Order",
                Icon = "bi-bag-check",
                Link = $"/Admin/Orders/Details/{order.Id}",
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send real-time notification to admin group
            try
            {
                await _realTime.NotifyNewOrderAsync(order.Id.ToString(), order.CustomerName);
            }
            catch { }
        }

        // Create notification for low stock
        public async Task CreateLowStockNotification(Product product)
        {
            // Check if already notified today
            var existing = await _context.Notifications
                .Where(n => n.Type == "Stock" && n.Message.Contains(product.Name)
                    && n.CreatedAt.Date == DateTime.Today)
                .FirstOrDefaultAsync();

            if (existing == null)
            {
                var notification = new Notification
                {
                    Title = "Low Stock Alert",
                    Message = $"{product.Name} has only {product.StockQuantity} units left",
                    Type = "Stock",
                    Icon = "bi-exclamation-triangle",
                    Link = $"/Admin/Products/Edit/{product.Id}",
                    CreatedAt = DateTime.Now
                };

                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                try
                {
                    await _realTime.NotifyLowStockAsync(product.Name, product.StockQuantity);
                }
                catch { }
            }
        }

        // Create notification for new user
        public async Task CreateNewUserNotification(IdentityUser user)
        {
            var notification = new Notification
            {
                Title = "New User Registered",
                Message = $"{user.Email} joined MISSTERA",
                Type = "User",
                Icon = "bi-person-plus",
                Link = $"/Admin/Users",
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            try
            {
                await _realTime.NotifyAllAsync(notification.Title, notification.Message, notification.Type);
            }
            catch { }
        }

        // Create notification for new product added by admin
        public async Task CreateProductNotification(Product product)    
        {
            var notification = new Notification
            {
                Title = "New Product Added",
                Message = $"{product.Name} has been added to the catalogue.",
                Type = "Product",
                Icon = "bi-box-seam",
                Link = $"/Admin/Products/Details/{product.Id}",
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        // Get unread notifications count
        public async Task<int> GetUnreadCount()
        {
            return await _context.Notifications
                .Where(n => !n.IsRead)
                .CountAsync();
        }

        // Get recent notifications
        public async Task<List<Notification>> GetRecentNotifications(int count = 10)
        {
            return await _context.Notifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        // Mark notification as read
        public async Task MarkAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        // Mark all as read
        public async Task MarkAllAsRead()
        {
            var unread = await _context.Notifications
                .Where(n => !n.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}