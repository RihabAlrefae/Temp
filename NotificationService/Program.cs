using Hangfire;
using Microsoft.EntityFrameworkCore;
using NotificationService.Config;
using NotificationService.Data;
using NotificationService.Services;
using NotificationService.Services.Reports_Management;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHangfire(config => config
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireDb")));
builder.Services.AddHangfireServer();

builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DecisionSystem")));

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.Configure<NotificationJobOptions>(
builder.Configuration.GetSection("NotificationJob"));

builder.Services.AddHttpClient();

builder.Services.AddScoped<EmailSenderService>();

builder.Services.AddScoped<GmailSenderService>();
builder.Services.AddScoped<ExchangeSenderService>();

builder.Services.AddScoped<IEmailSender>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var provider = config["EmailSettings:Provider"];

    return provider == "Exchange"
        ? sp.GetRequiredService<ExchangeSenderService>()
        : sp.GetRequiredService<GmailSenderService>();
});

var app = builder.Build();

// Configure the Hangfire Dashboard
app.UseHangfireDashboard("/hangfire");
var cronExpr = builder.Configuration["NotificationJob:CronExpression"];


RecurringJob.AddOrUpdate<EmailSenderService>(
    "process-email-queue",
    job => job.ProcessPendingEmailsAsync(),
    cronExpr);

// 4. Register your recurring job using the DI-friendly method
RecurringJob.AddOrUpdate<ReportSchedulerJob>(
    "ReportScheduler",
    job => job.Execute(),
    Cron.Hourly());

var cronExprforGeneratingReport = builder.Configuration["GenerateReportJob:CronExpression"];

var options = new RecurringJobOptions();
options.TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dubai");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
