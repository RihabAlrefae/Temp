using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.ReportsManagement
{
    public class ReportsDefinition : BaseEntity
    {
        [Key]
        [Column("ReportsDefinistionID")]
        public int ReportsDefinistionID { get; set; }
        public string ReportCode { get; set; }
        public string ReportName { get; set; }
        public string ReportQuery { get; set; }
        public string? ReportQueryFilter { get; set; }
        public string? ProcessingMethodName { get; set; }
        public string ReportHTMLPath { get; set; }
        public string ReportSubject { get; set; }
        public bool IsEnabled { get; set; }
        public override bool IsNew => ReportsDefinistionID == 0;

        public override int GetIdentity()
        {
            return ReportsDefinistionID;
        }
    }
}
