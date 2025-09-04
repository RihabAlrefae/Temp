using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.NotificationManagement
{
    public class ReportSubscriptionBusinessLogic : BaseBusinessLogic
    {

        public ReportSubscriptionBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
            : base(context, businessValidationResults)
        {
        }

        /// <summary>
        /// Retrieves all subscriptions for a specific report definition.
        /// </summary>
        public List<BaseEntity> GetAllByReportDefinitionID(int reportDefinitionId, int userAccountID)
        {
            ReportSubscriptionDataAccess reportSubscriptionDataAccess = new ReportSubscriptionDataAccess(Context);
            // Add any business logic or authorization checks here if needed
            return reportSubscriptionDataAccess.GetAllByReportDefinitionID(reportDefinitionId);
        }
    }
}
