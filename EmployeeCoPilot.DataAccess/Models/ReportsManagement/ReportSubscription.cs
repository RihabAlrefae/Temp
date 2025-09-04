namespace EmployeeCoPilot.DataAccess.Models.ReportsManagement
{
    public class ReportSubscription :BaseEntity
    {
        public int ReportSubscriptionID { get; set; }
        public int ReportDefinitionID { get; set; }
        public string EmailTo { get; set; }
        public string? CCTo { get; set; }
        public bool IsEnabled { get; set; }
        public override bool IsNew => ReportSubscriptionID == 0;

        public override int GetIdentity()
        {
            return ReportSubscriptionID;
        }
    }
}
