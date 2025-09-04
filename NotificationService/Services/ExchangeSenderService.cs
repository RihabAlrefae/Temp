using System.Net;
using System.Net.Mail;

namespace NotificationService.Services
{
    public class ExchangeSenderService : IEmailSender
    {
        private readonly IConfiguration _config;

        public ExchangeSenderService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string toEmail, string? ccTo, string subject, string htmlBody, string? attachmentPath = null)
        {
            var fromEmail = _config["EmailSettings:ExchangeFrom"];
            var smtp = _config["EmailSettings:ExchangeSmtp"];
            var port = int.Parse(_config["EmailSettings:ExchangePort"]);
            var user = _config["EmailSettings:ExchangeUser"];
            var password = _config["EmailSettings:ExchangePassword"];

            using var client = new SmtpClient(smtp, port)
            {
                Credentials = new NetworkCredential(user, password),
                EnableSsl = false
            };

            var mail = new MailMessage(fromEmail, toEmail)
            {
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            if (!string.IsNullOrEmpty(attachmentPath))
                mail.Attachments.Add(new Attachment(attachmentPath));

            if (ccTo != null)
            {
                var emails = ccTo
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();

                foreach (var item in emails)
                {
                    if (item != string.Empty)
                    {

                        mail.CC.Add(item);
                    }

                }

            }

            // Add images as embedded attachments
            var govLogo = new Attachment("img/government_logo.png");
            govLogo.ContentId = "gov_logo";
            govLogo.ContentDisposition.Inline = true;
            mail.Attachments.Add(govLogo);

            var landLogo = new Attachment("img/land_department_logo.png");
            landLogo.ContentId = "land_logo";
            landLogo.ContentDisposition.Inline = true;
            mail.Attachments.Add(landLogo);

            await client.SendMailAsync(mail);
        }
    }

}
