using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MissTerra.Data;
using MissTerra.Services;
using System.Linq;
using System.Threading.Tasks;

namespace MissTerra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NewsletterController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISendGridService _sendGrid;
        private readonly IEmailService _smtp;
        private readonly ILogger<NewsletterController> _logger;

        public NewsletterController(ApplicationDbContext context, ISendGridService sendGrid, IEmailService smtp, ILogger<NewsletterController> logger)
        {
            _context = context;
            _sendGrid = sendGrid;
            _smtp = smtp;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var subs = await _context.NewsletterSubscribers
                .OrderByDescending(s => s.SubscribedAt)
                .ToListAsync();

            ViewBag.SubscriberCount = subs.Count;
            return View(subs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMassEmail(string subject, string message, string buttonText, string buttonLink)
        {
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Subject and message are required.";
                return RedirectToAction("Index");
            }

            var subscribers = await _context.NewsletterSubscribers
                .Where(s => s.IsActive)
                .ToListAsync();

            if (!subscribers.Any())
            {
                TempData["Warning"] = "No active subscribers to send to.";
                return RedirectToAction("Index");
            }

            int sent = 0;

            // Build html once
            string htmlTemplate = message;
            if (!string.IsNullOrWhiteSpace(buttonLink))
            {
                htmlTemplate += $"<p style=\"text-align:center;\"><a href='{buttonLink}' style=\"display:inline-block;padding:10px 20px;background:#d4a5a5;color:#fff;text-decoration:none;border-radius:6px;\">{(string.IsNullOrWhiteSpace(buttonText) ? "Learn More" : buttonText)}</a></p>";
            }

            foreach (var sub in subscribers)
            {
                bool ok = false;
                try
                {
                    _logger.LogInformation("Sending newsletter to {Email} via SendGrid", sub.Email);
                    ok = await _sendGrid.SendEmailAsync(sub.Email, subject, htmlTemplate);
                    _logger.LogInformation("SendGrid result for {Email}: {Result}", sub.Email, ok);
                }
                catch (System.Exception ex)
                {
                    _logger.LogWarning(ex, "SendGrid failed for {Email}", sub.Email);
                    ok = false;
                }

                if (!ok)
                {
                    try
                    {
                        _logger.LogInformation("Falling back to SMTP for {Email}", sub.Email);
                        await _smtp.SendSystemUpdateEmailAsync(sub.Email, subject, message, buttonText ?? "Learn More", buttonLink ?? "");
                        ok = true;
                    }
                    catch (System.Exception ex)
                    {
                        _logger.LogError(ex, "SMTP fallback failed for {Email}", sub.Email);
                        ok = false;
                    }
                }

                if (ok) sent++;

                // small delay to avoid throttling limits on SMTP/SendGrid
                await Task.Delay(300);
            }

            TempData["Success"] = $"Mass email processed for {sent} of {subscribers.Count} subscribers.";
            return RedirectToAction("Index");
        }
    }
}
