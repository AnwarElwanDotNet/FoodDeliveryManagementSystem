using BL.Contract;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace FoodDeliverySystem.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public EmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            var smtpServer = _config["Email:SmtpServer"];
            var username = _config["Email:Username"];
            var password = _config["Email:Password"];
            var fromEmail = _config["Email:From"];

            if (string.IsNullOrWhiteSpace(smtpServer) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fromEmail))
            {
                throw new Exception("SMTP configuration is missing in appsettings.json");
            }

            if (!int.TryParse(_config["Email:Port"], out int port))
                throw new Exception("Invalid SMTP port configuration");

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("🍔 Food Delivery System", fromEmail));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            // ================= HTML BODY =================
            message.Body = new TextPart("html")
            {
                Text = htmlBody
            };

            using var smtp = new SmtpClient();

            smtp.Timeout = 15000;

            try
            {
                await smtp.ConnectAsync(
                    smtpServer,
                    port,
                    SecureSocketOptions.StartTls
                );

                await smtp.AuthenticateAsync(username, password);

                await smtp.SendAsync(message);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}