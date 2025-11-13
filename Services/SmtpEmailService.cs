using MailNotification.Models;
using System.Net.Mail;
using System.Net;

namespace MailNotification.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config)
        {
            _config = config;
        }
        public async Task SendEmailAsync(EmailDTO email)
        {
            try
            {
                var smtpSettings = _config.GetSection("EmailSettings");

                var smtpClient = new SmtpClient(smtpSettings["Server"])
                {
                    Port = int.Parse(smtpSettings["Port"]),
                    Credentials = new NetworkCredential(
                        smtpSettings["Username"],
                        smtpSettings["Password"]
                    ),
                    EnableSsl = true
                };

                var mail = new MailMessage
                {
                    From = new MailAddress(smtpSettings["SenderEmail"], smtpSettings["SenderName"]),
                    Subject = email.Subject,
                    Body = email.Body,
                    IsBodyHtml = true
                };

                mail.To.Add(email.ToEmail);

                await smtpClient.SendMailAsync(mail);

                Console.WriteLine("Smtp Email Sent");
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
