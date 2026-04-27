using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using MissTerra.Models;
using MissTerra.ViewModels;
using System.Security.Claims;
using System.Text.Json;

namespace MissTerra.Controllers
{
    public class ClientCartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartSession";

        public ClientCartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /ClientCart
        public async Task<IActionResult> Index()
        {
            var viewModel = await GetCartViewModel();

            // Set cart count for navbar
            HttpContext.Session.SetInt32("CartItemCount", viewModel.ItemCount);
            ViewBag.CartItemCount = viewModel.ItemCount;

            return View(viewModel);
        }

        // POST: /ClientCart/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                Console.WriteLine($"\n========== ADDTOCART ==========");
                Console.WriteLine($"ProductId: {productId}");
                Console.WriteLine($"Quantity: {quantity}");

                if (productId < 2)
                {
                    return Json(new { success = false, message = $"Invalid ID: {productId}" });
                }

                var product = await _context.Products.FindAsync(productId);

                if (product == null)
                {
                    return Json(new { success = false, message = $"Product not found" });
                }

                int itemCount = 0;

                if (User.Identity?.IsAuthenticated == true)
                {
                    // Logged in user logic
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var cart = await _context.Carts
                        .Include(c => c.CartItems)
                        .FirstOrDefaultAsync(c => c.UserId == userId);

                    if (cart == null)
                    {
                        cart = new Cart { UserId = userId ?? string.Empty };
                        _context.Carts.Add(cart);
                        await _context.SaveChangesAsync();
                    }

                    var cartItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == productId);

                    if (cartItem == null)
                    {
                        cartItem = new CartItem
                        {
                            ProductId = productId,
                            Quantity = quantity,
                            CartId = cart.Id
                        };
                        _context.CartItems.Add(cartItem);
                    }
                    else
                    {
                        cartItem.Quantity += quantity;
                    }

                    await _context.SaveChangesAsync();
                    itemCount = cart.CartItems?.Sum(ci => ci.Quantity) ?? 0;

                    // Update session for navbar
                    HttpContext.Session.SetInt32("CartItemCount", itemCount);
                }
                else
                {
                    // Guest user logic
                    var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                    GuestCartSession cartSession;

                    if (string.IsNullOrEmpty(cartSessionJson))
                    {
                        cartSession = new GuestCartSession();
                    }
                    else
                    {
                        cartSession = JsonSerializer.Deserialize<GuestCartSession>(cartSessionJson) ?? new GuestCartSession();
                    }

                    var existingItem = cartSession.Items.FirstOrDefault(i => i.ProductId == productId);

                    if (existingItem != null)
                    {
                        existingItem.Quantity += quantity;
                    }
                    else
                    {
                        cartSession.Items.Add(new GuestCartSessionItem
                        {
                            ProductId = productId,
                            ProductName = product.Name ?? string.Empty,
                            Price = product.Price,
                            ImageUrl = product.ImageUrl ?? string.Empty,
                            Quantity = quantity
                        });
                    }

                    HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cartSession));
                    itemCount = cartSession.ItemCount;

                    // Update session cart count
                    HttpContext.Session.SetInt32("CartItemCount", itemCount);
                }

                return Json(new
                {
                    success = true,
                    message = $"Added {product.Name} to cart",
                    itemCount = itemCount
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: /ClientCart/UpdateCart
        [HttpPost]
        public async Task<IActionResult> UpdateCart(int productId, int quantity)
        {
            try
            {
                if (quantity < 1)
                {
                    return Json(new { success = false, message = "Quantity must be at least 1" });
                }

                if (User.Identity?.IsAuthenticated == true)
                {
                    // LOGGED IN USER
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var cart = await _context.Carts
                        .Include(c => c.CartItems)
                        .FirstOrDefaultAsync(c => c.UserId == userId);

                    if (cart == null)
                    {
                        return Json(new { success = false, message = "Cart not found" });
                    }

                    var cartItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == productId);
                    if (cartItem == null)
                    {
                        return Json(new { success = false, message = "Item not found in cart" });
                    }

                    // Check stock
                    var product = await _context.Products.FindAsync(productId);
                    if (product != null && quantity > product.StockQuantity)
                    {
                        return Json(new { success = false, message = $"Only {product.StockQuantity} items available" });
                    }

                    cartItem.Quantity = quantity;
                    await _context.SaveChangesAsync();

                    // Update session cart count
                    var itemCount = cart.CartItems?.Sum(ci => ci.Quantity) ?? 0;
                    HttpContext.Session.SetInt32("CartItemCount", itemCount);

                    var viewModel = await GetCartViewModel();
                    return Json(new
                    {
                        success = true,
                        message = "Cart updated successfully",
                        html = await RenderCartView(viewModel),
                        itemCount = itemCount
                    });
                }
                else
                {
                    // GUEST USER
                    var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                    if (string.IsNullOrEmpty(cartSessionJson))
                    {
                        return Json(new { success = false, message = "Cart not found" });
                    }

                    var cartSession = JsonSerializer.Deserialize<GuestCartSession>(cartSessionJson);
                    var item = cartSession?.Items.FirstOrDefault(i => i.ProductId == productId);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found in cart" });
                    }

                    // Check stock
                    var product = await _context.Products.FindAsync(productId);
                    if (product != null && quantity > product.StockQuantity)
                    {
                        return Json(new { success = false, message = $"Only {product.StockQuantity} items available" });
                    }

                    item.Quantity = quantity;
                    HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cartSession));

                    // Update session cart count
                    HttpContext.Session.SetInt32("CartItemCount", cartSession.ItemCount);

                    var viewModel = await GetCartViewModel();
                    return Json(new
                    {
                        success = true,
                        message = "Cart updated successfully",
                        html = await RenderCartView(viewModel),
                        itemCount = cartSession.ItemCount
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // POST: /ClientCart/RemoveFromCart
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            try
            {
                if (User.Identity?.IsAuthenticated == true)
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var cart = await _context.Carts
                        .Include(c => c.CartItems)
                        .FirstOrDefaultAsync(c => c.UserId == userId);

                    if (cart == null)
                    {
                        return Json(new { success = false, message = "Cart not found" });
                    }

                    var cartItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == productId);
                    if (cartItem == null)
                    {
                        return Json(new { success = false, message = "Item not found in cart" });
                    }

                    _context.CartItems.Remove(cartItem);
                    await _context.SaveChangesAsync();

                    // Update session cart count
                    var itemCount = cart.CartItems?.Sum(ci => ci.Quantity) ?? 0;
                    HttpContext.Session.SetInt32("CartItemCount", itemCount);

                    var viewModel = await GetCartViewModel();
                    return Json(new
                    {
                        success = true,
                        message = "Item removed from cart",
                        html = await RenderCartView(viewModel),
                        itemCount = itemCount
                    });
                }
                else
                {
                    var cartSessionJson = HttpContext.Session.GetString(CartSessionKey);
                    if (string.IsNullOrEmpty(cartSessionJson))
                    {
                        return Json(new { success = false, message = "Cart not found" });
                    }

                    var cartSession = JsonSerializer.Deserialize<GuestCartSession>(cartSessionJson);
                    var item = cartSession?.Items.FirstOrDefault(i => i.ProductId == productId);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found in cart" });
                    }

                    cartSession?.Items.Remove(item);
                    HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cartSession));

                    // Update session cart count
                    HttpContext.Session.SetInt32("CartItemCount", cartSession?.ItemCount ?? 0);

                    var viewModel = await GetCartViewModel();
                    return Json(new
                    {
                        success = true,
                        message = "Item removed from cart",
                        html = await RenderCartView(viewModel),
                        itemCount = cartSession?.ItemCount ?? 0
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // POST: /ClientCart/ClearCart
        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            try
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

                // Clear cart count
                HttpContext.Session.Remove("CartItemCount");

                return Json(new { success = true, redirectUrl = Url.Action("Index") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // GET: /ClientCart/GetCartCount
        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var count = await GetCartItemCount();
            return Json(new { count = count });
        }

        // ============================================
        // HELPER METHODS - MUST BE IN THIS ORDER
        // ============================================

        // Helper method to get cart item count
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

        // ✅ THIS METHOD MUST BE HERE - GetCartViewModel
        private async Task<CartViewModel> GetCartViewModel()
        {
            var viewModel = new CartViewModel
            {
                CartItems = new List<CartItemViewModel>(),
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
                UserName = User.Identity?.Name ?? string.Empty
            };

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
                            viewModel.CartItems.Add(new CartItemViewModel
                            {
                                ProductId = item.ProductId,
                                ProductName = item.Product.Name ?? string.Empty,
                                ImageUrl = item.Product.ImageUrl ?? string.Empty,
                                Price = item.Product.Price,
                                Quantity = item.Quantity,
                                MaxStock = item.Product.StockQuantity,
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
                            viewModel.CartItems.Add(new CartItemViewModel
                            {
                                ProductId = item.ProductId,
                                ProductName = item.ProductName,
                                ImageUrl = item.ImageUrl,
                                Price = item.Price,
                                Quantity = item.Quantity,
                                MaxStock = product?.StockQuantity ?? 0,
                                SuitType = product?.SuitType ?? string.Empty
                            });
                        }
                    }
                }
            }

            viewModel.Subtotal = viewModel.CartItems.Sum(x => x.Subtotal);
            viewModel.Shipping = viewModel.IsFreeShippingEligible ? 0 : 200;

            return viewModel;
        }

        // Helper method to render cart view as HTML for AJAX updates
        private async Task<string> RenderCartView(CartViewModel viewModel)
        {
            var html = new System.Text.StringBuilder();

            if (!viewModel.CartItems.Any())
            {
                html.Append(@"
                    <div class='empty-cart text-center py-5'>
                        <i class='bi bi-bag-x display-1 text-muted'></i>
                        <h3 class='mt-3'>Your cart is empty</h3>
                        <p class='text-muted'>Looks like you haven't added anything to your cart yet.</p>
                        <a href='/ClientProduct' class='btn-shop-now mt-3'>Continue Shopping</a>
                    </div>");
            }
            else
            {
                foreach (var item in viewModel.CartItems)
                {
                    html.Append($@"
                        <div class='cart-item' id='cart-item-{item.ProductId}'>
                            <div class='row align-items-center'>
                                <div class='col-md-2 col-4'>
                                    <img src='{item.ImageUrl}' class='cart-item-image' alt='{item.ProductName}'>
                                </div>
                                <div class='col-md-3 col-8'>
                                    <h4 class='cart-item-name'>{item.ProductName}</h4>
                                    <p class='cart-item-type'>
                                        <span class='badge {(item.SuitType == "Two Piece" ? "badge-two" : "badge-three")}'>
                                            {item.SuitType}
                                        </span>
                                    </p>
                                </div>
                                <div class='col-md-2 col-4'>
                                    <span class='cart-item-price'>₨ {item.Price:N0}</span>
                                </div>
                                <div class='col-md-2 col-4'>
                                    <div class='cart-quantity'>
                                        <button class='qty-btn' onclick='updateQuantity({item.ProductId}, {item.Quantity - 1})'>-</button>
                                        <input type='number' value='{item.Quantity}' min='1' max='{item.MaxStock}' 
                                               onchange='updateQuantity({item.ProductId}, this.value)'>
                                        <button class='qty-btn' onclick='updateQuantity({item.ProductId}, {item.Quantity + 1})'>+</button>
                                    </div>
                                </div>
                                <div class='col-md-2 col-4'>
                                    <span class='cart-item-subtotal'>₨ {item.Subtotal:N0}</span>
                                </div>
                                <div class='col-md-1 col-4'>
                                    <button class='cart-item-remove' onclick='removeFromCart({item.ProductId})'>
                                        <i class='bi bi-trash'></i>
                                    </button>
                                </div>
                            </div>
                        </div>");
                }

                html.Append($@"
                    <div class='cart-summary'>
                        <div class='row justify-content-end'>
                            <div class='col-lg-5 col-md-7'>
                                <div class='summary-box'>
                                    <h3 class='summary-title'>Order Summary</h3>
                                    
                                    <div class='summary-row'>
                                        <span>Subtotal:</span>
                                        <span>₨ {viewModel.Subtotal:N0}</span>
                                    </div>
                                    
                                    <div class='summary-row'>
                                        <span>Shipping:</span>
                                        <span>{(viewModel.Shipping == 0 ? "<span class='free-shipping'>Free</span>" : $"₨ {viewModel.Shipping:N0}")}</span>
                                    </div>");

                if (viewModel.AmountForFreeShipping > 0)
                {
                    var progressPercentage = (viewModel.Subtotal / viewModel.FreeShippingThreshold) * 100;
                    html.Append($@"
                                    <div class='free-shipping-progress'>
                                        <p class='progress-text'>
                                            Add ₨ {viewModel.AmountForFreeShipping:N0} more for 
                                            <span class='free-highlight'>FREE shipping</span>
                                        </p>
                                        <div class='progress-bar'>
                                            <div class='progress-fill' style='width: {progressPercentage}%'></div>
                                        </div>
                                    </div>");
                }
                else
                {
                    html.Append(@"
                                    <div class='free-shipping-eligible'>
                                        <i class='bi bi-check-circle-fill'></i>
                                        <span>Your order qualifies for FREE shipping!</span>
                                    </div>");
                }

                html.Append($@"
                                    <div class='summary-total'>
                                        <span>Total:</span>
                                        <span class='total-amount'>₨ {viewModel.Total:N0}</span>
                                    </div>

                                    <div class='cart-actions'>
                                        <a href='/ClientProduct' class='btn-continue'>
                                            <i class='bi bi-arrow-left'></i>
                                            Continue Shopping
                                        </a>
                                        <a href='/ClientOrder/Checkout' class='btn-checkout'>
                                            Proceed to Checkout
                                            <i class='bi bi-arrow-right'></i>
                                        </a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>");
            }

            return html.ToString();
        }
    }
}