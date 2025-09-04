namespace EmployeeCoPilot.DataAccess.Models.ReportsManagement
{
    public class ReportSchedule :BaseEntity
    {
        public int ReportScheduleID { get; set; }
        public int ReportDefinitionID { get; set; }
        public string CronExpression { get; set; }
        public bool IsEnabled { get; set; }


        public override bool IsNew => ReportScheduleID == 0;

        public override int GetIdentity()
        {
            return ReportScheduleID;
        }
    }
}
