using Dar_Estate.Models.Settings;
using Dar_Estate.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Dar_Estate.Services
{
    public class EmailSenderService : IEmailSenderService
    {
        private readonly ILogger<EmailSenderService> _logger;
        private readonly EmailSettings _emailSettings;

        public EmailSenderService(ILogger<EmailSenderService> logger, IOptions<EmailSettings> emailSettings)
        {
            _logger = logger;
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            try
            {
                if (string.IsNullOrEmpty(_emailSettings.Host) || string.IsNullOrEmpty(_emailSettings.Email))
                {
                    _logger.LogWarning("Email sending failed. SMTP settings are not properly configured.");
                    return;
                }

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.Email, "Dar Estate"),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);

                using var smtpClient = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
                {
                    Credentials = new NetworkCredential(_emailSettings.Email, _emailSettings.Password),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation("Successfully sent email to {Email} with subject {Subject}.", email, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email} with subject {Subject}.", email, subject);
                // We intentionally don't rethrow here to prevent email failures from breaking core flows like booking or registration,
                // but errors are properly logged for debugging.
            }
        }

        public Task SendEmailConfirmationAsync(string email, string confirmationLink)
        {
            var subject = "Confirm your email - Dar Estate";
            var message = $"Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.";
            return SendEmailAsync(email, subject, message);
        }

        public Task SendPasswordResetEmailAsync(string email, string resetLink)
        {
            var subject = "Reset Password - Dar Estate";
            var message = $"Please reset your password by <a href='{resetLink}'>clicking here</a>.";
            return SendEmailAsync(email, subject, message);
        }
    }
}
