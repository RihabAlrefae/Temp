using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ReportsManagement;
using Microsoft.EntityFrameworkCore;

namespace NotificationService.Data
{
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

        public DbSet<NotificationQueue> NotificationQueue { get; set; }

        public DbSet<ReportSchedule> ReportSchedules { get; set; }
    }
}
