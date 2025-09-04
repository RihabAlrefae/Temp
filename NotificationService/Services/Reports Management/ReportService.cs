using EmployeeCoPilot.DataAccess.Models.ReportsManagement;
using Microsoft.EntityFrameworkCore;
using NCrontab;
using NotificationService.Data;

namespace NotificationService.Services.Reports_Management
{
    public class ReportService : IReportService
    {

        private readonly NotificationDbContext _context;
        public ReportService(NotificationDbContext context)
        {
            _context = context;
        }
        private async Task<IEnumerable<ReportSchedule>> GetAllSchedulesAsync()
        {
            return await _context.ReportSchedules
                                 .Where(rs => rs.IsEnabled)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<ReportSchedule>> GetDueSchedulesAsync()
        {
            var now = DateTime.Now;
            var dueSchedules = new List<ReportSchedule>();

            var allActiveSchedules = await GetAllSchedulesAsync(); // Get all enabled schedules

            foreach (var schedule in allActiveSchedules)
            {
                try
                {
                    var cronExpression = CrontabSchedule.Parse(schedule.CronExpression);

                    // Get the next occurrence *before or at* the current time.
                    // We look back slightly to catch schedules that might have just passed
                    // since the last check, but haven't been processed yet.
                    // This helps prevent missing a scheduled run if the job runs slightly late.
                    DateTime? nextOccurrence = cronExpression.GetNextOccurrence(now.AddMinutes(-1).AddSeconds(-1), now);
                    //DateTime? nextOccurrence1 = cronExpression.GetNextOccurrence(now);

                    if (nextOccurrence.HasValue)
                    {
                        // To prevent duplicate processing if the job runs frequently,
                        // you might want to store the last run time for each schedule
                        // in the database and only add it if lastOccurrence > LastRunTime.
                        // For simplicity, I'm omitting that here, but it's a common refinement.
                        dueSchedules.Add(schedule);
                    }
                }
                catch (CrontabException ex)
                {
                    // Log invalid cron expression for this schedule
                    Console.WriteLine($"Invalid cron expression for ScheduleID {schedule.ReportScheduleID}: {schedule.CronExpression}. Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Log other unexpected errors during cron evaluation
                    Console.WriteLine($"Error processing schedule {schedule.ReportScheduleID}: {ex.Message}");
                }
            }

            return dueSchedules;
        }

        public async Task<IEnumerable<ReportSchedule>> GetDeletedJobsAsync()
        {
            return await _context.ReportSchedules
                                 .Where(rs => !rs.IsEnabled)
                                 .ToListAsync();
        }
    }
}
