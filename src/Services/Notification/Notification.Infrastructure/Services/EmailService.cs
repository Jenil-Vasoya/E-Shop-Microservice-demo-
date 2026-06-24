using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Notification.Application.Interfaces;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace Notification.Infrastructure.Services
{
    /// <summary>
    /// Sends rich HTML email notifications via Gmail SMTP server using MailKit.
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly string _senderEmail;
        private readonly string _senderName;
        private readonly string _apiKey;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailService"/> class.
        /// </summary>
        public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            ArgumentNullException.ThrowIfNull(configuration);
            _senderEmail = configuration["SmtpSettings:SenderEmail"] ?? "jenilvpatel7@gmail.com";
            _senderName = configuration["SmtpSettings:SenderName"] ?? "ShopEasy";
            _apiKey = configuration["SmtpSettings:ApiKey"] ?? string.Empty;
        }

        /// <inheritdoc />
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var keyInfo = string.IsNullOrEmpty(_apiKey) ? "None" : $"{_apiKey[..Math.Min(4, _apiKey.Length)]}****";
            _logger.LogInformation("Attempting to send SMTP email from {From} (Key: {Key}) to {To} | Subject: '{Subject}'", _senderEmail, keyInfo, to, subject);

            // 1. Generate the beautiful HTML body based on the subject and content
            string htmlBody = BuildHtmlEmail(subject, body);

            // 2. Dispatch via MailKit SmtpClient
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_senderName, _senderEmail));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
                message.Body = bodyBuilder.ToMessageBody();

                using var smtp = new SmtpClient();
                
                // Allow self-signed certificates in local / development environments if needed
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                // Connect using STARTTLS on port 587 (Standard for Gmail SMTP client)
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                
                if (!string.IsNullOrEmpty(_apiKey))
                {
                    await smtp.AuthenticateAsync(_senderEmail, _apiKey);
                }
                
                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);
                
                _logger.LogInformation("SMTP: Email successfully dispatched to {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email via SMTP. Falling back to local log logging.");
            }

            // Always write to local log file as fallback/audit trail
            try
            {
                var logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
                if (!Directory.Exists(logsDir))
                {
                    Directory.CreateDirectory(logsDir);
                }

                var filePath = Path.Combine(logsDir, "sent_emails.log");
                var emailContent = $"========================================\n" +
                                   $"Timestamp: {DateTime.UtcNow:o}\n" +
                                   $"From: {_senderEmail}\n" +
                                   $"To: {to}\n" +
                                   $"Subject: {subject}\n" +
                                   $"Body: {body}\n" +
                                   $"========================================\n\n";

                await File.AppendAllTextAsync(filePath, emailContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write email dispatch simulation to local log file.");
            }
        }

        private string BuildHtmlEmail(string subject, string plainTextBody)
        {
            // Parse common fields using regex to build a detailed card
            var orderIdMatch = Regex.Match(plainTextBody, @"([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})");
            string orderId = orderIdMatch.Success ? orderIdMatch.Value : "";

            var amountMatch = Regex.Match(plainTextBody, @"\$[0-9]+(?:\.[0-9]{2})?");
            string amount = amountMatch.Success ? amountMatch.Value : "";

            var txnMatch = Regex.Match(plainTextBody, @"Transaction ID:\s*([^\.\s]+)");
            string transactionId = txnMatch.Success ? txnMatch.Groups[1].Value : "";

            var reasonMatch = Regex.Match(plainTextBody, @"Reason:\s*([^.]+)\.");
            string reason = reasonMatch.Success ? reasonMatch.Groups[1].Value : "";

            var addressMatch = Regex.Match(plainTextBody, @"delivered to ([^!]+)", RegexOptions.IgnoreCase);
            string deliveryAddress = addressMatch.Success ? addressMatch.Groups[1].Value.Trim() : "";

            // Determine email theme colors, emojis, titles, and button labels
            string themeColor = "#4F46E5"; // Default Indigo
            string emoji = "✉️";
            string title = "ShopEasy Notification";
            string buttonText = "Visit ShopEasy";
            string buttonUrl = "https://shopeasy.com";

            string lowerSubject = subject.ToLowerInvariant();
            if (lowerSubject.Contains("delivered"))
            {
                themeColor = "#10B981"; // Emerald Green
                emoji = "🎁";
                title = "Order Delivered Successfully!";
                buttonText = "View Order History";
                buttonUrl = "https://shopeasy.com/orders";
            }
            else if (lowerSubject.Contains("placed") || lowerSubject.Contains("execute"))
            {
                themeColor = "#4F46E5"; // Indigo
                emoji = "🛍️";
                title = "Order Placed Successfully!";
                buttonText = "View Order Details";
                buttonUrl = $"https://shopeasy.com/orders/{orderId}";
            }
            else if (lowerSubject.Contains("cancel"))
            {
                themeColor = "#EF4444"; // Red
                emoji = "❌";
                title = "Order Cancelled";
                buttonText = "Contact Support";
                buttonUrl = "https://shopeasy.com/support";
            }
            else if (lowerSubject.Contains("payment") || lowerSubject.Contains("processed"))
            {
                themeColor = "#10B981"; // Emerald Green
                emoji = "✅";
                title = "Payment Completed";
                buttonText = "Download Invoice";
                buttonUrl = $"https://shopeasy.com/invoice/{transactionId}";
            }
            else if (lowerSubject.Contains("delivery") || lowerSubject.Contains("transit"))
            {
                themeColor = "#F59E0B"; // Amber Orange
                emoji = "🚚";
                title = "Order Out for Delivery!";
                buttonText = "Track Delivery";
                buttonUrl = $"https://shopeasy.com/track/{orderId}";
            }

            // Build details rows
            var detailsList = new List<string>();
            if (!string.IsNullOrEmpty(orderId))
            {
                detailsList.Add($"<tr><th>Order ID</th><td><code style=\"font-family: monospace; background: #f3f4f6; padding: 2px 4px; border-radius: 4px;\">{orderId}</code></td></tr>");
            }
            if (!string.IsNullOrEmpty(amount))
            {
                detailsList.Add($"<tr><th>Amount</th><td><strong style=\"color: #111827;\">{amount}</strong></td></tr>");
            }
            if (!string.IsNullOrEmpty(transactionId))
            {
                detailsList.Add($"<tr><th>Transaction ID</th><td><code style=\"font-family: monospace; background: #f3f4f6; padding: 2px 4px; border-radius: 4px;\">{transactionId}</code></td></tr>");
            }
            if (!string.IsNullOrEmpty(deliveryAddress))
            {
                detailsList.Add($"<tr><th>Delivered To</th><td style=\"color: #1f2937; font-weight: 500;\">{deliveryAddress}</td></tr>");
            }
            if (!string.IsNullOrEmpty(reason))
            {
                detailsList.Add($"<tr><th>Reason</th><td style=\"color: #ef4444;\">{reason}</td></tr>");
            }

            string detailsHtml = "";
            if (detailsList.Count > 0)
            {
                detailsHtml = $@"
                <div style=""margin-top: 25px; border-top: 1px solid #e5e7eb; padding-top: 20px;"">
                    <h3 style=""margin: 0 0 12px 0; font-size: 15px; font-weight: 600; color: #374151; text-transform: uppercase; letter-spacing: 0.05em;"">Transaction Summary</h3>
                    <table style=""width: 100%; border-collapse: collapse; font-size: 14px;"">
                        {string.Join("\n", detailsList)}
                    </table>
                </div>";
            }

            // Return the full styled HTML document
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>{subject}</title>
    <style>
        body {{
            font-family: 'Inter', system-ui, -apple-system, sans-serif;
            background-color: #f3f4f6;
            color: #1f2937;
            margin: 0;
            padding: 40px 20px;
        }}
        .container {{
            max-width: 550px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.05), 0 4px 6px -2px rgba(0, 0, 0, 0.02);
            border: 1px solid #e5e7eb;
        }}
        .header {{
            background-color: {themeColor};
            padding: 35px 30px;
            text-align: center;
            color: #ffffff;
        }}
        .icon {{
            font-size: 54px;
            margin-bottom: 10px;
            line-height: 1;
        }}
        .header h1 {{
            margin: 0;
            font-size: 24px;
            font-weight: 700;
            letter-spacing: -0.025em;
        }}
        .content {{
            padding: 35px 30px;
        }}
        .message-box {{
            font-size: 16px;
            line-height: 1.6;
            color: #4b5563;
            margin: 0 0 20px 0;
        }}
        th {{
            text-align: left;
            padding: 8px 0;
            font-weight: 500;
            color: #6b7280;
            border-bottom: 1px solid #f3f4f6;
            width: 35%;
        }}
        td {{
            text-align: right;
            padding: 8px 0;
            color: #1f2937;
            border-bottom: 1px solid #f3f4f6;
        }}
        .btn-container {{
            text-align: center;
            margin-top: 30px;
        }}
        .btn {{
            display: inline-block;
            padding: 12px 28px;
            background-color: {themeColor};
            color: #ffffff !important;
            text-decoration: none;
            border-radius: 8px;
            font-weight: 600;
            font-size: 15px;
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
            transition: all 0.2s ease;
        }}
        .footer {{
            padding: 25px 30px;
            background-color: #f9fafb;
            text-align: center;
            font-size: 12px;
            color: #9ca3af;
            border-top: 1px solid #e5e7eb;
            line-height: 1.5;
        }}
        .footer a {{
            color: {themeColor};
            text-decoration: none;
            font-weight: 500;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <div class=""icon"">{emoji}</div>
            <h1>{title}</h1>
        </div>
        <div class=""content"">
            <p class=""message-box"">
                {plainTextBody}
            </p>
            
            {detailsHtml}
            
            <div class=""btn-container"">
                <a href=""{buttonUrl}"" target=""_blank"" class=""btn"">{buttonText}</a>
            </div>
        </div>
        <div class=""footer"">
            <p style=""margin: 0 0 8px 0;"">&copy; {DateTime.UtcNow.Year} ShopEasy Inc. All rights reserved.</p>
            <p style=""margin: 0 0 8px 0;"">You received this notification because you are a registered user of ShopEasy.</p>
            <p style=""margin: 0;"">
                <a href=""https://shopeasy.com/support"" target=""_blank"">Support Center</a> &bull; 
                <a href=""https://shopeasy.com/unsubscribe"" target=""_blank"">Unsubscribe</a>
            </p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
