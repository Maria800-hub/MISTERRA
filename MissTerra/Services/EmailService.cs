using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Threading.Tasks;                       
using Microsoft.Extensions.Logging;                 
        

namespace MissTerra.Services
{
    public class EmailService : IEmailService       
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;                                             

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)                              
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;       
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder();
            builder.HtmlBody = body;
            email.Body = builder.ToMessageBody();

            // Use MailKit protocol logger to a file for troubleshooting SMTP sessions
            var logFile = "mailkit.log";
            _logger?.LogDebug("Sending email to {To} using SMTP {Server}:{Port}", toEmail, _emailSettings.SmtpServer, _emailSettings.SmtpPort);

            using var smtp = new SmtpClient(new MailKit.ProtocolLogger(logFile));
            try
            {
                // Connect with StartTls for port 587
                var socketOptions = _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;
                await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, socketOptions);
                _logger?.LogDebug("SMTP connected: {IsConnected}", smtp.IsConnected);

                // Authenticate if username provided
                if (!string.IsNullOrWhiteSpace(_emailSettings.Username))
                {
                    await smtp.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
                    _logger?.LogDebug("SMTP authenticated: {AuthMechanisms}", string.Join(',', smtp.AuthenticationMechanisms));
                }

                await smtp.SendAsync(email);
                _logger?.LogInformation("Email sent to {To}", toEmail);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "SMTP send failed for {To}", toEmail);
                // Rethrow so callers can perform fallback (SendGrid) and so error is visible in logs
                throw;
            }
        }

        public async Task SendOrderConfirmationEmailAsync(string toEmail, string customerName, int orderId, decimal totalAmount)
        {
            var subject = $"Order Confirmation - #{orderId:D6}";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head><style>body{{font-family:Arial,sans-serif}}.container{{max-width:600px;margin:0 auto;padding:20px}}.header{{background:#d4a5a5;padding:20px;text-align:center;color:white}}.order-details{{background:#f8f9fa;padding:15px;border-radius:5px}}.button{{background:#d4a5a5;color:white;padding:10px 20px;text-decoration:none;border-radius:5px}}</style></head>
                <body>
                    <div class='container'>
                        <div class='header'><h1>MISSTERA</h1><p>Thank you for your order!</p></div>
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
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendOrderStatusUpdateEmailAsync(string toEmail, string customerName, int orderId, string status)
        {
            var subject = $"Order Status Update - #{orderId:D6}";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head><style>body{{font-family:Arial,sans-serif}}.container{{max-width:600px;margin:0 auto;padding:20px}}.header{{background:#d4a5a5;padding:20px;text-align:center;color:white}}.status{{background:#10b981;color:white;padding:10px;text-align:center;border-radius:5px}}</style></head>
                <body>
                    <div class='container'>
                        <div class='header'><h1>MISSTERA</h1></div>
                        <div class='content'>
                            <h2>Hello {customerName},</h2>
                            <p>Your order status has been updated.</p>
                            <div class='status'><strong>Status: {status}</strong></div>
                            <a href='https://localhost:44341/ClientOrder/History'>Track Your Order</a>
                        </div>
                    </div>
                </body>
                </html>
            ";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendNewsletterConfirmationEmailAsync(string toEmail)
        {
            var subject = "Welcome to MISSTERA Newsletter!";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head><style>body{{font-family:Arial,sans-serif}}.container{{max-width:600px;margin:0 auto;padding:20px}}.header{{background:#d4a5a5;padding:20px;text-align:center;color:white}}.button{{background:#d4a5a5;color:white;padding:10px 20px;text-decoration:none;border-radius:5px}}</style></head>
                <body>
                    <div class='container'>
                        <div class='header'><h1>MISSTERA</h1></div>
                        <div class='content'>
                            <h2>You're subscribed!</h2>
                            <p>Thank you for subscribing to our newsletter.</p>
                            <a href='https://localhost:44341/ClientProduct' class='button'>Shop Now</a>
                        </div>
                    </div>
                </body>
                </html>
            ";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string customerName)
        {
            var subject = "Welcome to MISSTERA!";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head><style>body{{font-family:Arial,sans-serif}}.container{{max-width:600px;margin:0 auto;padding:20px}}.header{{background:#d4a5a5;padding:20px;text-align:center;color:white}}.button{{background:#d4a5a5;color:white;padding:10px 20px;text-decoration:none;border-radius:5px}}</style></head>
                <body>
                    <div class='container'>
                        <div class='header'><h1>MISSTERA</h1></div>
                        <div class='content'>
                            <h2>Welcome {customerName}!</h2>
                            <p>Thank you for joining MISSTERA.</p>
                            <p>Use code <strong>WELCOME10</strong> for 10% off!</p>
                            <a href='https://localhost:44341/ClientProduct' class='button'>Start Shopping</a>
                        </div>
                    </div>
                </body>
                </html>
            ";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendNewProductAlertEmailAsync(string toEmail, string productName, decimal productPrice, string productImageUrl)
        {
            var subject = $"✨ New Arrival: {productName} is here!";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head><style>body{{font-family:Arial,sans-serif}}.container{{max-width:600px;margin:0 auto;padding:20px}}.header{{background:#d4a5a5;padding:20px;text-align:center;color:white}}.product{{background:#f8f9fa;padding:15px;border-radius:5px;text-align:center}}.button{{background:#d4a5a5;color:white;padding:10px 20px;text-decoration:none;border-radius:5px}}</style></head>
                <body>
                    <div class='container'>
                        <div class='header'><h1>MISSTERA</h1><p>New Collection Alert!</p></div>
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
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendSystemUpdateEmailAsync(string toEmail, string subject, string message, string buttonText, string buttonLink)
        {
            var emailSubject = $"📢 {subject}";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head><style>body{{font-family:Arial,sans-serif}}.container{{max-width:600px;margin:0 auto;padding:20px}}.header{{background:#d4a5a5;padding:20px;text-align:center;color:white}}.button{{background:#d4a5a5;color:white;padding:10px 20px;text-decoration:none;border-radius:5px}}</style></head>
                <body>
                    <div class='container'>
                        <div class='header'><h1>MISSTERA</h1></div>
                        <div class='content'>
                            <h2>Hello Subscriber!</h2>
                            <p>{message}</p>
                            <a href='{buttonLink}' class='button'>{buttonText}</a>
                        </div>
                    </div>
                </body>
                </html>
            ";
            await SendEmailAsync(toEmail, emailSubject, body);
        }
    }

    public class EmailSettings
    {
        public string SmtpServer { get; set; } = "";
        public int SmtpPort { get; set; }
        public string SenderEmail { get; set; } = "";
        public string SenderName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool EnableSsl { get; set; }
    }
}