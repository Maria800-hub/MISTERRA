using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using MissTerra.Models;
using MissTerra.Services;

namespace MissTerra.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        // GET: Admin/Products/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_environment.WebRootPath, "images");

                        // Create folder if it doesn't exist
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(fileStream);
                        }

                        product.ImageUrl = "/images/" + uniqueFileName;
                    }
                    else
                    {
                        // Default image if no file uploaded
                        product.ImageUrl = "/images/default-product.jpg";
                    }

                    _context.Add(product);
                    await _context.SaveChangesAsync();

                    // ✅ Send real-time notification to admin dashboard (SignalR)
                    try
                    {
                        var realTimeService = HttpContext.RequestServices.GetRequiredService<RealTimeNotificationService>();
                        await realTimeService.NotifyNewProductAsync(product.Name);
                        Console.WriteLine($"✅ Real-time notification sent for product: {product.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Real-time notification failed: {ex.Message}");
                    }

                    // ✅ Create DB notification for admins
                    try
                    {
                        var notificationService = HttpContext.RequestServices.GetRequiredService<NotificationService>();
                        await notificationService.CreateProductNotification(product);
                        Console.WriteLine($"✅ DB notification created for product: {product.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ DB notification creation failed: {ex.Message}");
                    }

                    // ✅ Send email to all newsletter subscribers
                    try
                    {
                        var newsletterService = HttpContext.RequestServices.GetRequiredService<NewsletterService>();
                        await newsletterService.NotifySubscribersAboutNewProductAsync(product);
                        Console.WriteLine($"✅ Newsletter emails sent for product: {product.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Newsletter emails failed: {ex.Message}");
                    }

                    TempData["Success"] = $"Product '{product.Name}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error creating product: {ex.Message}");
                    TempData["Error"] = "Error creating product: " + ex.Message;
                    return View(product);
                }
            }
            return View(product);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                Console.WriteLine("❌ Edit called with null id");
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                Console.WriteLine($"❌ Product with ID {id} not found");
                return NotFound();
            }

            Console.WriteLine($"✅ Edit view for product: {product.Name}");
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            Console.WriteLine("===== EDIT PRODUCT CALLED =====");
            Console.WriteLine($"ID from route: {id}, Product.Id from form: {product.Id}");
            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            if (id != product.Id)
            {
                Console.WriteLine("❌ ID mismatch");
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Get existing product to check if image needs to be updated
                    var existingProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_environment.WebRootPath, "images");

                        // Delete old image if exists and not default
                        if (existingProduct != null &&
                            !string.IsNullOrEmpty(existingProduct.ImageUrl) &&
                            !existingProduct.ImageUrl.Contains("default-product"))
                        {
                            string oldFilePath = Path.Combine(_environment.WebRootPath,
                                existingProduct.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                                Console.WriteLine($"✅ Deleted old image: {existingProduct.ImageUrl}");
                            }
                        }

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(fileStream);
                        }

                        product.ImageUrl = "/images/" + uniqueFileName;
                        Console.WriteLine($"✅ New image uploaded: {product.ImageUrl}");
                    }
                    else
                    {
                        // Keep existing image
                        product.ImageUrl = existingProduct?.ImageUrl ?? "/images/default-product.jpg";
                        Console.WriteLine($"✅ Keeping existing image: {product.ImageUrl}");
                    }

                    _context.Update(product);
                    await _context.SaveChangesAsync();

                    Console.WriteLine($"✅ Product '{product.Name}' updated successfully!");
                    TempData["Success"] = $"Product '{product.Name}' updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    Console.WriteLine($"❌ Concurrency error: {ex.Message}");
                    if (!ProductExists(product.Id))
                    {
                        Console.WriteLine("❌ Product no longer exists");
                        return NotFound();
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error updating product. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error: {ex.Message}");
                    ModelState.AddModelError("", "Error updating product: " + ex.Message);
                }
            }
            else
            {
                // Log validation errors
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state?.Errors.Count > 0)
                    {
                        Console.WriteLine($"Field '{key}' errors:");
                        foreach (var error in state.Errors)
                        {
                            Console.WriteLine($"  - {error.ErrorMessage}");
                        }
                    }
                }
            }

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Console.WriteLine($"===== DELETE PRODUCT CALLED FOR ID: {id} =====");

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                Console.WriteLine($"❌ Product with ID {id} not found");
                TempData["Error"] = "Product not found!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Delete image file if not default
                if (!string.IsNullOrEmpty(product.ImageUrl) &&
                    !product.ImageUrl.Contains("default-product"))
                {
                    string filePath = Path.Combine(_environment.WebRootPath,
                        product.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                        Console.WriteLine($"✅ Deleted image: {product.ImageUrl}");
                    }
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Product '{product.Name}' deleted successfully!");
                TempData["Success"] = $"Product '{product.Name}' deleted successfully!";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error deleting product: {ex.Message}");
                TempData["Error"] = "Error deleting product: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}