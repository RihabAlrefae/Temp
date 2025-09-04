using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.NotificationManagement
{
    public class ReportDefinitionBusinessLogic : BaseBusinessLogic
    {
        public ReportDefinitionBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
            : base(context, businessValidationResults)
        {
        }

        /// <summary>
        /// Retrieves a report definition by its unique code.
        /// </summary>
        public BaseEntity GetByReportCode(int reportId, int userAccountID)
        {
            ReportDefinitionDataAccess reportDefinitionDataAccess = new ReportDefinitionDataAccess(Context);
            // Add any business logic or authorization checks here if needed
            return reportDefinitionDataAccess.Get(reportId, userAccountID);
        }
    }
}
