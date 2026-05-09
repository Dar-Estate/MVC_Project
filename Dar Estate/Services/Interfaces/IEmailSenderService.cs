using Microsoft.AspNetCore.Identity.UI.Services;

namespace Dar_Estate.Services.Interfaces
{
    public interface IEmailSenderService : IEmailSender
    {
        Task SendPasswordResetEmailAsync(string email, string resetLink);
        Task SendEmailConfirmationAsync(string email, string confirmationLink);
    }
}
