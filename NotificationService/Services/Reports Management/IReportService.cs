using EmployeeCoPilot.DataAccess.Models.ReportsManagement;

namespace NotificationService.Services.Reports_Management
{
    public interface IReportService
    {
        // Retrieves schedules that are currently due based on their cron expression.
        // This method will contain the logic to evaluate cron expressions.
        Task<IEnumerable<ReportSchedule>> GetDueSchedulesAsync();
        Task<IEnumerable<ReportSchedule>> GetDeletedJobsAsync();

    }
}
