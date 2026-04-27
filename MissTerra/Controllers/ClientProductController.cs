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
    public class ClientProductController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartSession";

        public ClientProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🛍️ SHOP PAGE - Product Listing (YEH ADD KARNA HAI)
        public async Task<IActionResult> Index(
            string? category = "All",
            string? search = null,
            string? sort = "name_asc",
            int page = 1,
            int pageSize = 12)
        {
            var query = _context.Products.AsQueryable();

            // Apply Category Filter
            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                query = query.Where(p => p.SuitType == category);
            }

            // Apply Search Filter
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    (p.Name != null && p.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)) ||
                    (p.Description != null && p.Description.Contains(search, StringComparison.CurrentCultureIgnoreCase)));
            }

            // Get Total Count for Pagination
            int totalProducts = await query.CountAsync();

            // Apply Sorting
            query = sort switch
            {
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.Id),
                _ => query.OrderBy(p => p.Name)
            };

            // Apply Pagination
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var viewModel = new ProductViewModel
            {
                Products = products,
                SelectedCategory = category,
                SearchQuery = search,
                SortBy = sort,
                PageNumber = page,
                PageSize = pageSize,
                TotalProducts = totalProducts,
                TotalPages = (int)Math.Ceiling(totalProducts / (double)pageSize),
                CartItemCount = await GetCartItemCount(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };

            return View(viewModel);
        }

        // ✅ DETAILS METHOD
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Get related products
            var relatedProducts = await _context.Products
                .Where(p => p.SuitType == product.SuitType && p.Id != id)
                .Take(4)
                .ToListAsync();

            var productImages = new List<string>
            {
                product.ImageUrl ?? string.Empty,
                product.ImageUrl ?? string.Empty,
                product.ImageUrl ?? string.Empty,
                product.ImageUrl ?? string.Empty
            };

            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                RelatedProducts = relatedProducts,
                ProductImages = productImages,
                CartItemCount = await GetCartItemCount(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                // Debug
                Console.WriteLine($"AddToCart called - ProductId: {productId}, Quantity: {quantity}");

                // Validate productId
                if (productId <= 0)
                {
                    return Json(new { success = false, message = "Invalid product ID" });
                }

                // Find product
                var product = await _context.Products.FindAsync(productId);

                if (product == null)
                {
                    return Json(new { success = false, message = $"Product not found with ID: {productId}" });
                }

                // Return success
                return Json(new
                {
                    success = true,
                    message = $"Added {product.Name} to cart",
                    itemCount = 1
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        

        // ✅ GET CART ITEM COUNT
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
    }
}