using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MissTerra.Data;
using MissTerra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MissTerra.Services
{
    public class NewsletterService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISendGridService _sendGridService;
        private readonly IEmailService _smtpService;
        private readonly ILogger<NewsletterService> _logger;

        public NewsletterService(ApplicationDbContext context, ISendGridService sendGridService, IEmailService smtpService, ILogger<NewsletterService> logger)
        {
            _context = context;
            _sendGridService = sendGridService;
            _smtpService = smtpService;
            _logger = logger;
        }

        public async Task<bool> SubscribeAsync(string email)
        {
            try
            {
                Console.WriteLine($"========== NEWSLETTER SUBSCRIPTION ==========");
                Console.WriteLine($"📧 Email: {email}");

                if (string.IsNullOrEmpty(email))
                {
                    return false;
                }

                var existing = await _context.NewsletterSubscribers
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (existing != null)
                {
                    if (!existing.IsActive)
                    {
                        existing.IsActive = true;
                        existing.UnsubscribedAt = null;
                        await _context.SaveChangesAsync();

                        // Try SendGrid first, fallback to SMTP
                        try
                        {
                            var ok = await _sendGridService.SendNewsletterConfirmationAsync(email);
                            if (!ok)
                            {
                                _logger.LogInformation("SendGrid did not accept newsletter confirmation for {Email}, falling back to SMTP.", email);
                                await _smtpService.SendNewsletterConfirmationEmailAsync(email);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "SendGrid failed for {Email}, falling back to SMTP.", email);
                            try
                            {
                                await _smtpService.SendNewsletterConfirmationEmailAsync(email);
                            }
                            catch (Exception smtpEx)
                            {
                                _logger.LogError(smtpEx, "SMTP sending also failed for {Email}", email);
                            }
                        }
                    }
                    return true;
                }

                var subscriber = new NewsletterSubscriber
                {
                    Email = email,
                    SubscribedAt = DateTime.Now,
                    IsActive = true
                };

                _context.NewsletterSubscribers.Add(subscriber);
                await _context.SaveChangesAsync();

                // Try SendGrid first, fallback to SMTP if SendGrid not configured or fails
                try
                {
                    var ok = await _sendGridService.SendNewsletterConfirmationAsync(email);
                    if (!ok)
                    {
                        _logger.LogInformation("SendGrid did not accept newsletter confirmation for {Email}, falling back to SMTP.", email);
                        await _smtpService.SendNewsletterConfirmationEmailAsync(email);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "SendGrid failed for {Email}, falling back to SMTP.", email);
                    try
                    {
                        await _smtpService.SendNewsletterConfirmationEmailAsync(email);
                    }
                    catch (Exception smtpEx)
                    {
                        _logger.LogError(smtpEx, "SMTP sending also failed for {Email}", email);
                    }
                }
                _logger.LogInformation("Confirmation email processed for {Email}", email);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Subscribe error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UnsubscribeAsync(string email)
        {
            var subscriber = await _context.NewsletterSubscribers
                .FirstOrDefaultAsync(s => s.Email == email);

            if (subscriber != null)
            {
                subscriber.IsActive = false;
                subscriber.UnsubscribedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task NotifySubscribersAboutNewProductAsync(Product product)
        {
            var activeSubscribers = await _context.NewsletterSubscribers
                .Where(s => s.IsActive)
                .ToListAsync();

            foreach (var subscriber in activeSubscribers)
            {
                try
                {
                    // Try SendGrid first
                    var sent = await _sendGridService.SendNewProductAlertAsync(subscriber.Email, product.Name, product.Price);      
                    if (!sent)
                    {
                        _logger.LogInformation("SendGrid did not accept new product alert for {Email}, falling back to SMTP.", subscriber.Email);
                        try
                        {
                            // Use SMTP as a fallback (EmailService supports including image url)
                            await _smtpService.SendNewProductAlertEmailAsync(subscriber.Email, product.Name, product.Price, product.ImageUrl ?? string.Empty);
                        }
                        catch (Exception smtpEx)
                        {
                            _logger.LogError(smtpEx, "SMTP fallback failed for new product alert to {Email}", subscriber.Email);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "SendGrid failed for new product alert to {Email}, attempting SMTP fallback.", subscriber.Email);
                    try
                    {
                        await _smtpService.SendNewProductAlertEmailAsync(subscriber.Email, product.Name, product.Price, product.ImageUrl ?? string.Empty);
                    }
                    catch (Exception smtpEx)
                    {
                        _logger.LogError(smtpEx, "SMTP fallback also failed for new product alert to {Email}", subscriber.Email);
                    }
                }
            }
        }

        public async Task<List<NewsletterSubscriber>> GetAllActiveSubscribersAsync()
        {
            return await _context.NewsletterSubscribers
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.SubscribedAt)
                .ToListAsync();
        }

        public async Task<int> GetSubscriberCountAsync()
        {
            return await _context.NewsletterSubscribers
                .Where(s => s.IsActive)
                .CountAsync();
        }
    }
}