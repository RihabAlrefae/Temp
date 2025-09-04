using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement
{
    public class ReportSubscriptionDataAccess : BaseDataAccess
    {
        public ReportSubscriptionDataAccess(AppDbContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Retrieves all subscriptions for a specific report definition.
        /// </summary>
        public List<BaseEntity> GetAllByReportDefinitionID(int reportDefinitionId)
        {
            return Context.ReportSubscriptions
                           .Where(rs => rs.ReportDefinitionID == reportDefinitionId && rs.IsEnabled)
                           .ToList<BaseEntity>();

        }
    }
}
