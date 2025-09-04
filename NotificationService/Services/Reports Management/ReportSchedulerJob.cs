using Hangfire;

namespace NotificationService.Services.Reports_Management;

public class ReportSchedulerJob
{
    private readonly IReportService _reportService;
    public ReportSchedulerJob(IReportService reportService)
    {
        _reportService = reportService;
    }
    public async Task Execute()
    {
        var dueSchedules = await _reportService.GetDueSchedulesAsync(); // Logic to check Cron expressions

        foreach (var schedule in dueSchedules)
        {
            // For each due schedule, enqueue a background job to call the API.
            // We pass the ReportID to the job.

            var options = new RecurringJobOptions();
            options.TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dubai");

            RecurringJob.AddOrUpdate<ApiTriggerService>(
                $"report-job-{schedule.ReportScheduleID}",
                job => job.CallGenerateReportAPI(schedule.ReportDefinitionID),
                schedule.CronExpression, options
            );
            // BackgroundJob.Enqueue<ApiTriggerService>(job => job.CallGenerateReportAPI(schedule.ReportDefinitionID));
        }

        var deletedSchedules = await _reportService.GetDeletedJobsAsync();
        foreach (var schedule in deletedSchedules)
        {
            RemoveJobFromHangfire(schedule.ReportScheduleID);
        }

    }
    private void RemoveJobFromHangfire(int scheduleId)
    {
        RecurringJob.RemoveIfExists($"report-job-{scheduleId}");
    }
}
