using Microsoft.Extensions.Options;
using NotificationService.Config;
using NotificationService.Data;

namespace NotificationService.Services
{
    public class EmailSenderService
    {
        private readonly NotificationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly NotificationJobOptions _options;
        private readonly IConfiguration _config;


        public EmailSenderService(
            NotificationDbContext context,
            IEmailSender emailSender,
            IOptions<NotificationJobOptions> options,
            IConfiguration config)
        {
            _context = context;
            _emailSender = emailSender;
            _options = options.Value;
            _config = config;
        }

        public async Task ProcessPendingEmailsAsync()
        {
            var emails = _context.NotificationQueue
                .Where(e => (e.Status == "Pending" || e.Status == "Failed") && (e.RetryCount ?? 0) < _options.MaxRetryCount)
                .ToList();

            foreach (var email in emails)
            {
                try
                {
                    await _emailSender.SendAsync(email.EmailTo, email.CCTo, email.Subject, email.BodyHTML, email.AttachmentPath);
                    email.Status = "Sent";
                    email.FailureReason = null;
                }
                catch (Exception ex)
                {
                    email.Status = "Failed";
                    email.RetryCount = (email.RetryCount ?? 0) + 1;
                    email.FailureReason = ex.Message;
                    if (email.RetryCount == _options.MaxRetryCount)
                    {
                        this.SendFailureEmail(email.BodyHTML, email.EmailTo, ex.Message);
                    }
                }

                email.LastTriedOn = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }

        private async void SendFailureEmail(string bodyHtml, string emailTo, string ex)
        {
            var failureEmailAddresses = _config.GetSection("EmailSettings:FailureEmailAddresses").Get<List<string>>();

            foreach (var address in failureEmailAddresses)
            {
                await _emailSender.SendAsync(address, " " ,"Failed to send this Email to: " + emailTo + " cause: " + ex + " on: " + DateTime.Now, bodyHtml, "");
            }
        }

        private string FillFailureEmailHtml()
        {
            return "";
        }
    }

}
