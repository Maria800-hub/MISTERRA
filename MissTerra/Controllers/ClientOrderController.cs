using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using MissTerra.Models;
using MissTerra.ViewModels;
using MissTerra.Services;
using System.Security.Claims;
using System.Text.Json;

namespace MissTerra.Controllers
{
    public class ClientOrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartSession";

        public ClientOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /ClientOrder/Checkout
        public async Task<IActionResult> Checkout()
        {
            var cartItems = await GetCartItems();
            if (cartItems.Count == 0)
            {
                TempData["Error"] = "Your cart is empty. Please add items first.";
                return RedirectToAction("Index", "ClientCart");
            }

            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                Subtotal = cartItems.Sum(x => x.Price * x.Quantity),
                CartItemCount = cartItems.Sum(x => x.Quantity),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };

            return View(viewModel);
        }

        // POST: /ClientOrder/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cartItems = await GetCartItems();

            if (cartItems.Count == 0)
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "ClientCart");
            }

            if (!ModelState.IsValid)
            {
                model.CartItems = cartItems;
                model.Subtotal = cartItems.Sum(x => x.Price * x.Quantity);
                model.CartItemCount = cartItems.Sum(x => x.Quantity);
                return View("Checkout", model);
            }

            try
            {
                // Create Order
                var order = new Order
                {
                    UserId = User.Identity?.IsAuthenticated == true
                        ? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "guest"
                        : "guest_" + Guid.NewGuid().ToString(),
                    OrderDate = DateTime.Now,
                    TotalAmount = cartItems.Sum(x => x.Price * x.Quantity) + 200,
                    CustomerName = model.CustomerName ?? "Customer",
                    CustomerEmail = model.Email ?? "email@example.com",
                    CustomerPhone = model.PhoneNumber ?? "00000000",
                    ShippingAddress = $"{model.ShippingAddress}, {model.City} - {model.PostalCode}".Trim(' ', ','),
                    OrderStatus = "Confirmed"
                };

                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();

                // Add Order Items
                foreach (var item in cartItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = item.Price
                        };
                        await _context.OrderItems.AddAsync(orderItem);

                        // Update stock
                        product.StockQuantity -= item.Quantity;
                    }
                }

                await _context.SaveChangesAsync();

                // ✅ Send real-time notification to admin dashboard
                try
                {
                    var realTimeService = HttpContext.RequestServices.GetRequiredService<RealTimeNotificationService>();
                    await realTimeService.NotifyNewOrderAsync(order.Id.ToString(), order.CustomerName);
                    Console.WriteLine($"✅ Real-time order notification sent for order #{order.Id}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Real-time notification failed: {ex.Message}");
                }

                // ✅ Create DB notification for admins
                try
                {
                    var notificationService = HttpContext.RequestServices.GetRequiredService<NotificationService>();
                    await notificationService.CreateOrderNotification(order);
                    Console.WriteLine($"✅ DB notification created for order #{order.Id}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ DB notification creation failed: {ex.Message}");
                }

                // ✅ Send ORDER CONFIRMATION EMAIL to customer
                try
                {
                    var emailService = HttpContext.RequestServices.GetRequiredService<IEmailService>();
                    await emailService.SendOrderConfirmationEmailAsync(
                        order.CustomerEmail,
                        order.CustomerName,
                        order.Id,
                        order.TotalAmount);
                    Console.WriteLine($"✅ Order confirmation email sent to {order.CustomerEmail}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Order email failed: {ex.Message}");
                }

                await ClearCart();

                TempData["Success"] = "Order placed successfully! A confirmation email has been sent to your email address.";
                return RedirectToAction("Confirmation", new { id = order.Id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error placing order: {ex.Message}");
                TempData["Error"] = "An error occurred while placing your order. Please try again.";
                model.CartItems = cartItems;
                model.Subtotal = cartItems.Sum(x => x.Price * x.Quantity);
                model.CartItemCount = cartItems.Sum(x => x.Quantity);
                return View("Checkout", model);
            }
        }

        // GET: /ClientOrder/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var viewModel = new OrderConfirmationViewModel
            {
                OrderId = order.Id,
                OrderNumber = "ORD-" + order.Id.ToString("D6"),
                OrderDate = order.OrderDate,
                CustomerName = order.CustomerName ?? "",
                CustomerEmail = order.CustomerEmail ?? "",
                CustomerPhone = order.CustomerPhone ?? "",
                ShippingAddress = order.ShippingAddress ?? "",
                TotalAmount = order.TotalAmount,
                PaymentMethod = "Cash on Delivery",
                OrderStatus = order.OrderStatus ?? "Confirmed",
                Items = order.OrderItems.Select(oi => new OrderItemDisplayViewModel
                {
                    ProductName = oi.Product?.Name ?? "Product",
                    ProductImage = oi.Product?.ImageUrl ?? "",
                    Price = oi.Price,
                    Quantity = oi.Quantity
                }).ToList(),
                CartItemCount = await GetCartItemCount(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };

            return View(viewModel);
        }

        // GET: /ClientOrder/History
        public async Task<IActionResult> History()
        {
            // Check if user is logged in
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                TempData["Error"] = "Please login to view your order history.";
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderSummaryViewModel
                {
                    OrderId = o.Id,
                    OrderNumber = "ORD-" + o.Id.ToString("D6"),
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    OrderStatus = o.OrderStatus ?? "Processing",
                    ItemCount = o.OrderItems.Count,
                    CustomerName = o.CustomerName ?? ""
                })
                .ToListAsync();

            var viewModel = new OrderHistoryViewModel
            {
                Orders = orders,
                CartItemCount = await GetCartItemCount(),
                IsAuthenticated = true,
                UserName = User.Identity?.Name ?? string.Empty
            };

            return View(viewModel);
        }

        // Helper Methods
        private async Task<List<CartItemDisplayViewModel>> GetCartItems()
        {
            var items = new List<CartItemDisplayViewModel>();

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart?.CartItems != null)
                {
                    foreach (var item in cart.CartItems)
                    {
                        if (item.Product != null)
                        {
                            items.Add(new CartItemDisplayViewModel
                            {
                                ProductId = item.ProductId,
                                ProductName = item.Product.Name ?? string.Empty,
                                ImageUrl = item.Product.ImageUrl ?? string.Empty,
                                Price = item.Product.Price,
                                Quantity = item.Quantity,
                                SuitType = item.Product.SuitType ?? string.Empty
                            });
                        }
                    }
                }
            }
            else
            {
                var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                if (!string.IsNullOrEmpty(cartSessionJson))
                {
                    var cartSession = JsonSerializer.Deserialize<GuestCartSession>(cartSessionJson);
                    if (cartSession?.Items != null)
                    {
                        foreach (var item in cartSession.Items)
                        {
                            var product = await _context.Products.FindAsync(item.ProductId);
                            items.Add(new CartItemDisplayViewModel
                            {
                                ProductId = item.ProductId,
                                ProductName = item.ProductName,
                                ImageUrl = item.ImageUrl,
                                Price = item.Price,
                                Quantity = item.Quantity,
                                SuitType = product?.SuitType ?? string.Empty
                            });
                        }
                    }
                }
            }

            return items;
        }

        private async Task<int> GetCartItemCount()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                return cart?.CartItems?.Sum(ci => ci.Quantity) ?? 0;
            }
            else
            {
                var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                if (!string.IsNullOrEmpty(cartSessionJson))
                {
                    var cartSession = JsonSerializer.Deserialize<GuestCartSession>(cartSessionJson);
                    return cartSession?.ItemCount ?? 0;
                }
                return 0;
            }
        }

        private async Task ClearCart()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart?.CartItems != null)
                {
                    _context.CartItems.RemoveRange(cart.CartItems);
                    await _context.SaveChangesAsync();
                }
            }
            else
            {
                HttpContext.Session.Remove(CartSessionKey);
            }
        }
    }

    // OrderHistoryViewModel and OrderSummaryViewModel are defined in MissTerra.ViewModels and are used by this controller.
}