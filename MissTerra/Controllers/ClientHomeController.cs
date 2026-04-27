using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using MissTerra.Models;
using MissTerra.Services;
using MissTerra.ViewModels;
using System.Security.Claims;
using System.Text.Json;

namespace MissTerra.Controllers
{
    public class ClientHomeController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartSession";

        public ClientHomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /ClientHome/Index (Home Page)
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();

            // Get 5 random products for hero carousel
            var random = new Random();
            var heroProducts = products.OrderBy(x => random.Next()).Take(5).ToList();

            var viewModel = new HomeViewModel
            {
                HeroProducts = heroProducts,
                FeaturedProducts = products,
                TwoPieceProducts = products.Where(p => p.SuitType == "Two Piece").Take(4).ToList(),
                ThreePieceProducts = products.Where(p => p.SuitType == "Three Piece").Take(4).ToList(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty,
                CartItemCount = GetCartItemCount()
            };

            return View(viewModel);
        }

        // ✅ GET: /ClientHome/About (About Page) - THIS WAS MISSING
        public IActionResult About()
        {
            var viewModel = new AboutViewModel
            {
                CartItemCount = GetCartItemCount(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };
            return View(viewModel);
        }

        // GET: /ClientHome/Contact (Contact Page)
        public IActionResult Contact()
        {
            var viewModel = new ContactViewModel
            {
                CartItemCount = GetCartItemCount(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Subscribe(string email)
        {
            Console.WriteLine($"========== SUBSCRIBE ACTION CALLED ==========");
            Console.WriteLine($"Email received: {email}");

            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Please enter a valid email address.";
                return RedirectToAction("Index");
            }

            try
            {
                var newsletterService = HttpContext.RequestServices.GetRequiredService<NewsletterService>();
                var result = await newsletterService.SubscribeAsync(email);

                if (result)
                {
                    TempData["Success"] = "Thank you for subscribing to our newsletter! Check your email for confirmation.";
                    Console.WriteLine($"✅ Subscription successful for {email}");
                }
                else
                {
                    TempData["Error"] = "Could not subscribe. Please try again.";
                    Console.WriteLine($"❌ Subscription failed for {email}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Subscribe action error: {ex.Message}");
                TempData["Error"] = "An error occurred. Please try again later.";
            }

            return RedirectToAction("Index");
        }
        // POST: /ClientHome/SendContactMessage
        [HttpPost]
        public IActionResult SendContactMessage(ContactFormModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Contact", new ContactViewModel
                {
                    ContactForm = model,
                    CartItemCount = GetCartItemCount(),
                    IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                    UserName = User.Identity?.Name ?? string.Empty
                });
            }

            TempData["SuccessMessage"] = "Thank you for contacting us! We'll get back to you soon.";
            return RedirectToAction("Contact");
        }

        [HttpGet]
        public async Task<IActionResult> DebugEmail()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("<h2>Email Debug Test</h2>");

            try
            {
                // 1. Check configuration
                var config = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
                var apiKey = config["SendGrid:ApiKey"];
                var fromEmail = config["SendGrid:FromEmail"];

                result.AppendLine($"<p>✅ Config loaded</p>");
                result.AppendLine($"<p>API Key length: {(apiKey?.Length ?? 0)} characters</p>");
                result.AppendLine($"<p>From Email: {fromEmail}</p>");

                if (string.IsNullOrEmpty(apiKey) || apiKey.Length < 10)
                {
                    result.AppendLine("<p style='color:red'>❌ API Key is missing or invalid! Please check appsettings.json</p>");
                    return Content(result.ToString(), "text/html");
                }

                // 2. Try sending test email
                result.AppendLine("<p>📧 Attempting to send test email...</p>");

                var sendGridService = HttpContext.RequestServices.GetRequiredService<ISendGridService>();
                var success = await sendGridService.SendEmailAsync(
                    "mariasubhan789@gmail.com",  // Change to your email
                    "DEBUG TEST from MISSTERA",
                    "<h1>Test</h1><p>If you see this, SendGrid is working!</p>"
                );

                if (success)
                {
                    result.AppendLine("<p style='color:green'>✅ Email sent successfully via SendGrid!</p>");
                    result.AppendLine("<p>Check your inbox/spam folder.</p>");
                }
                else
                {
                    result.AppendLine("<p style='color:red'>❌ SendGrid returned failure</p>");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"<p style='color:red'>❌ Error: {ex.Message}</p>");
                result.AppendLine($"<p style='color:red'>Inner: {ex.InnerException?.Message}</p>");
            }

            return Content(result.ToString(), "text/html");
        }
        [HttpGet]
        public async Task<IActionResult> SimpleEmailTest()
        {
            var result = "";

            try
            {
                var emailService = HttpContext.RequestServices.GetRequiredService<IEmailService>();

                result += "<h3>Testing Email...</h3>";

                // Test with your own Gmail
                await emailService.SendEmailAsync(
                    "mariasubhan789@gmail.com",  // Your email
                    "TEST from MISSTERA",
                    "<h1>Test</h1><p>If you see this, email is working!</p>"
                );

                result += "<p style='color:green'>✅ Email sent successfully!</p>";
                result += "<p>Check your Gmail inbox/spam folder.</p>";
            }
            catch (Exception ex)
            {
                result += $"<p style='color:red'>❌ Error: {ex.Message}</p>";
                result += $"<p style='color:red'>Inner: {ex.InnerException?.Message}</p>";
            }

            return Content(result, "text/html");
        }
        // GET: /ClientHome/GetCartCount
        [HttpGet]
        public IActionResult GetCartCount()
        {
            int count = 0;

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var cart = _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefault(c => c.UserId == userId);
                count = cart?.CartItems?.Sum(ci => ci.Quantity) ?? 0;
            }
            else
            {
                var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                if (!string.IsNullOrEmpty(cartSessionJson))
                {
                    var cartSession = JsonSerializer.Deserialize<CartSession>(cartSessionJson);
                    count = cartSession?.ItemCount ?? 0;
                }
            }

            return Json(new { count = count });
        }

        private int GetCartItemCount()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var cart = _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefault(c => c.UserId == userId);

                return cart?.CartItems?.Sum(ci => ci.Quantity) ?? 0;
            }
            else
            {
                var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                if (!string.IsNullOrEmpty(cartSessionJson))
                {
                    var cartSession = JsonSerializer.Deserialize<CartSession>(cartSessionJson);
                    return cartSession?.ItemCount ?? 0;
                }
                return 0;
            }
        }
    }

    // CartSession class for session storage
    public class CartSession
    {
        public List<CartSessionItem> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Subtotal);
        public int ItemCount => Items.Sum(x => x.Quantity);
    }

    public class CartSessionItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
    }
}