namespace EmployeeCoPilot.DataAccess.Models
{
    public class NotificationQueue : BaseEntity
    {
        public int NotificationQueueID { get; set; }
        public string EmailTo { get; set; }
        public string? CCTo { get; set; }
        public string Subject { get; set; }
        public string BodyHTML { get; set; }
        public string? AttachmentPath { get; set; }
        public string Status { get; set; }
        public int? RetryCount { get; set; }
        public DateTime? LastTriedOn { get; set; }
        public string? FailureReason { get; set; }

        public override bool IsNew => NotificationQueueID == 0;

        public override int GetIdentity()
        {
            return NotificationQueueID;
        }
    }
}
