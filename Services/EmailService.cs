using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using ReservasApp.Models.Configurations;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _settings;

        public EmailService(IOptions<SmtpSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string html)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_settings.FromName, _settings.User));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = html
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                MailKit.Security.SecureSocketOptions.StartTls
            );

            await client.AuthenticateAsync(_settings.User, _settings.Password);

            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }
    }
}