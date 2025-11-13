using MailNotification.Models;
using MimeKit;
using MailKit.Net.Smtp;

namespace MailNotification.Services
{
    public class MailKitEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        public MailKitEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendEmailAsync(EmailDTO email)
        {
            try
            {
                var mailSettings = _configuration.GetSection("EmailSettings");

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    mailSettings["SenderName"],
                    mailSettings["SenderEmail"]
                ));
                message.To.Add(MailboxAddress.Parse(email.ToEmail));
                message.Subject = email.Subject;

                // Build the email body (HTML or plain text)
                message.Body = new TextPart("html")
                {
                    Text = email.Body
                };

                using (var client = new SmtpClient())
                {
                    // Connect to the SMTP server
                    await client.ConnectAsync(
                        mailSettings["Server"],
                        int.Parse(mailSettings["Port"]),
                        MailKit.Security.SecureSocketOptions.StartTls
                    );

                    // Authenticate with app password
                    await client.AuthenticateAsync(
                        mailSettings["Username"],
                        mailSettings["Password"]
                    );

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);

                    Console.WriteLine("MailKit Email sent successfully!");
                }
            
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
