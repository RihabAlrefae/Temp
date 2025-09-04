namespace NotificationService.Config
{
    public class NotificationJobOptions
    {
        public string CronExpression { get; set; } = "*/5 * * * *";
        public int MaxRetryCount { get; set; } = 3;
    }
}
