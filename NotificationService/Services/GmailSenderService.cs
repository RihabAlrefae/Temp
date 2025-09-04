using System.Net;
using System.Net.Mail;

namespace NotificationService.Services
{
    public class GmailSenderService : IEmailSender
    {
        private readonly IConfiguration _config;

        public GmailSenderService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string toEmail, string ccTo, string subject, string htmlBody, string? attachmentPath = null)
        {
            var fromEmail = _config["EmailSettings:GmailFrom"];
            var appPassword = _config["EmailSettings:GmailPassword"];

            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(fromEmail, appPassword),
                EnableSsl = true
            };

            var mail = new MailMessage(fromEmail, toEmail)
            {
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            if (!string.IsNullOrEmpty(attachmentPath))
                mail.Attachments.Add(new Attachment(attachmentPath));

            await client.SendMailAsync(mail);
        }
    }

}
