using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using System.Text.Json;

namespace MissTerra.Controllers
{
    public class DiagnosticController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DiagnosticController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();

            // Get first product for testing
            var firstProduct = products.FirstOrDefault();

            ViewBag.Products = products;
            ViewBag.FirstProductId = firstProduct?.Id ?? 0;
            ViewBag.ProductCount = products.Count;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> TestProductId(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return Json(new
                {
                    success = false,
                    message = $"Product {id} not found",
                    availableIds = (await _context.Products.Select(p => p.Id).ToListAsync())
                });
            }

            return Json(new
            {
                success = true,
                id = product.Id,
                name = product.Name,
                price = product.Price
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllIds()
        {
            var ids = await _context.Products.Select(p => p.Id).ToListAsync();
            return Json(ids);
        }
    }
}