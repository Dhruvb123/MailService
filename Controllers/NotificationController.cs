using MailNotification.Models;
using MailNotification.Services;
using Microsoft.AspNetCore.Mvc;

namespace MailNotification.Controllers
{
    public class NotificationController : Controller
    {
        private readonly IEmailService _emailService;

        public NotificationController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> SendMail()
        {
            try
            {
                EmailDTO dto = new EmailDTO()
                {
                    ToEmail = "bhedadhruv71@gmail.com",
                    Body = "Hi Dhruv",
                    Subject = "This is mail from .NET Code"
                };
                await _emailService.SendEmailAsync(dto);
                return Ok("Mail Sent!");
            }
            catch (Exception ex) { 
                return BadRequest(ex.Message);
            }
        }
    }

}
