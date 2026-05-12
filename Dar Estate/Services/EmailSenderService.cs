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
            var subject = "Confirm Your Email - Dar Estate";
            var message = BuildEmailTemplate(
                "Confirm Your Email Address",
                "Welcome to Dar Estate! Please confirm your email address to activate your account and start exploring properties.",
                confirmationLink,
                "Confirm Email",
                "If you did not create an account on Dar Estate, you can safely ignore this email."
            );
            return SendEmailAsync(email, subject, message);
        }

        public Task SendPasswordResetEmailAsync(string email, string resetLink)
        {
            var subject = "Reset Your Password - Dar Estate";
            var message = BuildEmailTemplate(
                "Reset Your Password",
                "We received a request to reset the password for your Dar Estate account. Click the button below to create a new password. This link will expire in 2 hours.",
                resetLink,
                "Reset Password",
                "If you did not request a password reset, please ignore this email. Your password will remain unchanged."
            );
            return SendEmailAsync(email, subject, message);
        }

        private static string BuildEmailTemplate(string heading, string bodyText, string actionUrl, string buttonText, string footerNote)
        {
            return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
</head>
<body style=""margin:0;padding:0;background-color:#f4f6f9;font-family:'Segoe UI',Roboto,Arial,sans-serif;"">
    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color:#f4f6f9;padding:40px 0;"">
        <tr>
            <td align=""center"">
                <table role=""presentation"" width=""600"" cellspacing=""0"" cellpadding=""0"" style=""background-color:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 4px 24px rgba(0,0,0,0.08);"">
                    <!-- Header -->
                    <tr>
                        <td style=""background:linear-gradient(135deg,#1a73e8,#0d47a1);padding:32px 40px;text-align:center;"">
                            <h1 style=""margin:0;color:#ffffff;font-size:24px;font-weight:700;letter-spacing:-0.5px;"">
                                &#127970; Dar Estate
                            </h1>
                        </td>
                    </tr>
                    <!-- Body -->
                    <tr>
                        <td style=""padding:40px;"">
                            <h2 style=""margin:0 0 16px;color:#1a1a2e;font-size:22px;font-weight:700;"">{heading}</h2>
                            <p style=""margin:0 0 28px;color:#555;font-size:15px;line-height:1.7;"">{bodyText}</p>
                            <table role=""presentation"" cellspacing=""0"" cellpadding=""0"" style=""margin:0 auto 28px;"">
                                <tr>
                                    <td style=""border-radius:8px;background:linear-gradient(135deg,#1a73e8,#0d47a1);"">
                                        <a href=""{actionUrl}"" target=""_blank""
                                           style=""display:inline-block;padding:14px 36px;color:#ffffff;font-size:15px;font-weight:600;text-decoration:none;letter-spacing:0.3px;"">
                                            {buttonText}
                                        </a>
                                    </td>
                                </tr>
                            </table>
                            <p style=""margin:0 0 8px;color:#888;font-size:13px;line-height:1.6;"">
                                If the button doesn't work, copy and paste the following link into your browser:
                            </p>
                            <p style=""margin:0 0 28px;word-break:break-all;color:#1a73e8;font-size:13px;"">
                                <a href=""{actionUrl}"" style=""color:#1a73e8;text-decoration:underline;"">{actionUrl}</a>
                            </p>
                            <hr style=""border:none;border-top:1px solid #eee;margin:24px 0;"" />
                            <p style=""margin:0;color:#999;font-size:12px;line-height:1.6;"">{footerNote}</p>
                        </td>
                    </tr>
                    <!-- Footer -->
                    <tr>
                        <td style=""background-color:#f8f9fa;padding:20px 40px;text-align:center;"">
                            <p style=""margin:0;color:#aaa;font-size:12px;"">
                                &copy; {DateTime.Now.Year} Dar Estate. All rights reserved.
                            </p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
        }
    }
}
