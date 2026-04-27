using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Threading.Tasks;

namespace MissTerra.Services
{
    public class SendGridService : ISendGridService
    {
        private readonly string _apiKey;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public SendGridService(IConfiguration configuration)
        {
            _apiKey = configuration["SendGrid:ApiKey"] ?? "";
            _fromEmail = configuration["SendGrid:FromEmail"] ?? "noreply@missterra.com";
            _fromName = configuration["SendGrid:FromName"] ?? "MISSTERA";
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            try
            {
                Console.WriteLine($"📧 SendGrid: Sending to {toEmail}");
                Console.WriteLine($"📧 Subject: {subject}");

                var client = new SendGridClient(_apiKey);
                var from = new EmailAddress(_fromEmail, _fromName);
                var to = new EmailAddress(toEmail);
                var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlContent);
                var response = await client.SendEmailAsync(msg);

                Console.WriteLine($"📧 Response Status: {response.StatusCode}");

                return response.StatusCode == System.Net.HttpStatusCode.Accepted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ SendGrid Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendNewsletterConfirmationAsync(string toEmail)
        {
            var subject = "Welcome to MISSTERA Newsletter! 🎉";
            var htmlContent = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Welcome to MISSTERA</title>
                    <style>
                        body {{ font-family: Arial, sans-serif; background: #f8f9fa; margin: 0; padding: 20px; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: white; border-radius: 12px; overflow: hidden; }}
                        .header {{ background: #d4a5a5; padding: 30px; text-align: center; }}
                        .header h1 {{ color: white; margin: 0; }}
                        .content {{ padding: 30px; }}
                        .button {{ display: inline-block; padding: 12px 30px; background: #d4a5a5; color: white; text-decoration: none; border-radius: 8px; }}
                        .footer {{ text-align: center; padding: 20px; font-size: 12px; color: #666; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>MISSTERA</h1>
                            <p>Thank you for subscribing!</p>
                        </div>
                        <div class='content'>
                            <h2>Welcome to the MISSTERA family! 💕</h2>
                            <p>You've been successfully subscribed to our newsletter.</p>
                            <div style='text-align: center;'>
                                <a href='https://localhost:44341/ClientProduct' class='button'>Start Shopping</a>
                            </div>
                        </div>
                        <div class='footer'>
                            <p>&copy; 2024 MISSTERA. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

            return await SendEmailAsync(toEmail, subject, htmlContent);
        }

        public async Task<bool> SendOrderConfirmationAsync(string toEmail, string customerName, int orderId, decimal totalAmount)
        {
            var subject = $"Order Confirmation - #{orderId:D6}";
            var htmlContent = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: #d4a5a5; padding: 20px; text-align: center; color: white; }}
                        .order-details {{ background: #f8f9fa; padding: 15px; border-radius: 5px; }}
                        .button {{ background: #d4a5a5; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>MISSTERA</h1>
                            <p>Thank you for your order!</p>
                        </div>
                        <div class='content'>
                            <h2>Hello {customerName},</h2>
                            <p>Your order has been confirmed.</p>
                            <div class='order-details'>
                                <h3>Order Details</h3>
                                <p><strong>Order Number:</strong> #{orderId:D6}</p>
                                <p><strong>Total Amount:</strong> ₨ {totalAmount:N0}</p>
                                <p><strong>Status:</strong> Confirmed</p>
                            </div>
                            <a href='https://localhost:44341/ClientOrder/History' class='button'>View Order</a>
                        </div>
                    </div>
                </body>
                </html>
            ";

            return await SendEmailAsync(toEmail, subject, htmlContent);
        }

        public async Task<bool> SendOrderStatusUpdateAsync(string toEmail, string customerName, int orderId, string status)
        {
            var subject = $"Order Status Update - #{orderId:D6}";
            var htmlContent = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: #d4a5a5; padding: 20px; text-align: center; color: white; }}
                        .status {{ background: #10b981; color: white; padding: 10px; text-align: center; border-radius: 5px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>MISSTERA</h1>
                        </div>
                        <div class='content'>
                            <h2>Hello {customerName},</h2>
                            <p>Your order status has been updated.</p>
                            <div class='status'>
                                <strong>Status: {status}</strong>
                            </div>
                            <a href='https://localhost:44341/ClientOrder/History'>Track Your Order</a>
                        </div>
                    </div>
                </body>
                </html>
            ";

            return await SendEmailAsync(toEmail, subject, htmlContent);
        }

        public async Task<bool> SendNewProductAlertAsync(string toEmail, string productName, decimal productPrice)
        {
            var subject = $"✨ New Arrival: {productName} is here!";
            var htmlContent = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: #d4a5a5; padding: 20px; text-align: center; color: white; }}
                        .product {{ background: #f8f9fa; padding: 15px; border-radius: 5px; text-align: center; }}
                        .button {{ background: #d4a5a5; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>MISSTERA</h1>
                            <p>New Collection Alert!</p>
                        </div>
                        <div class='content'>
                            <h2>Hello Subscriber!</h2>
                            <p>Check out our newest arrival:</p>
                            <div class='product'>
                                <h3>{productName}</h3>
                                <p>Price: ₨ {productPrice:N0}</p>
                            </div>
                            <a href='https://localhost:44341/ClientProduct' class='button'>Shop Now</a>
                        </div>
                    </div>
                </body>
                </html>
            ";

            return await SendEmailAsync(toEmail, subject, htmlContent);
        }
    }
}