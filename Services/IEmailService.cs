using MailNotification.Models;

namespace MailNotification.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailDTO email);
    }
}
