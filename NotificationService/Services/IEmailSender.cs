namespace NotificationService.Services
{
    public interface IEmailSender
    {
        Task SendAsync(string toEmail, string ccTo, string subject, string htmlBody, string? attachmentPath = null);

    }
}
