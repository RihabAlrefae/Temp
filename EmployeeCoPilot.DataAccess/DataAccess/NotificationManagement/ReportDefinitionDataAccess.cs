using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement
{
    public class ReportDefinitionDataAccess : BaseDataAccess
    {
        public ReportDefinitionDataAccess(AppDbContext context)
            : base(context)
        {
        }
        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ReportsDefinitions
                .FirstOrDefault(nq => nq.ReportsDefinistionID == id && nq.IsEnabled);

        }
        /// <summary>
        /// Retrieves a report definition by its unique code.
        /// </summary>
        //public BaseEntity GetByReportCode(string reportCode)
        //{
        //    try
        //    {
        //        return Context.ReportDefinitions.FirstOrDefault(rd => rd.ReportCode == reportCode);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log exception
        //        BusinessValidationResults.Add(new BusinessValidationResult($"Error retrieving report definition by code: {ex.Message}", ""));
        //        return null;
        //    }
        //}
    }
}
