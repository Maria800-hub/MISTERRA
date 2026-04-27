using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using System.Security.Claims;

namespace MissTerra.Controllers
{
    public class BaseController : Controller
    {
        private ApplicationDbContext _context;

        // This method will be called by every controller
        public override async Task OnActionExecutionAsync(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context, Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate next)
        {
            // Set cart count for all views
            await SetCartItemCount();

            await next();
        }

        private async Task SetCartItemCount()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    _context = _context ?? HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
                    var cart = await _context.Carts
                        .Include(c => c.CartItems)
                        .FirstOrDefaultAsync(c => c.UserId == userId);

                    ViewBag.CartItemCount = cart?.CartItems?.Sum(ci => ci.Quantity) ?? 0;
                }
                else
                {
                    ViewBag.CartItemCount = 0;
                }
            }
            else
            {
                // For guest users, get cart from session
                ViewBag.CartItemCount = HttpContext.Session.GetInt32("CartItemCount") ?? 0;
            }
        }
    }
}