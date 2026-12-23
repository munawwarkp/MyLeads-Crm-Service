using Hangfire;
using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Infrastructure.Persistence;
using MyLeads.Crm.Infrastructure.Repositories;
using MyLeads.Crm.Worker.Jobs;


var builder = Host.CreateApplicationBuilder(args);


// Read CRM database connection string
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection is not configured.");

// Configure Hangfire with SQL Server storage
builder.Services.AddHangfire(configuration =>
{
    configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(connectionString);
});


// Start Hangfire background job server
builder.Services.AddHangfireServer();

//builder.Services.AddApplication();
//builder.Services.AddInfrastructure(
//    builder.Configuration);


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<ReminderProcessingJob>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

var host = builder.Build();

var recurringJobManager =
    host.Services.GetRequiredService<IRecurringJobManager>();

recurringJobManager.AddOrUpdate<ReminderProcessingJob>(
    "process-activity-reminders",
    job => job.ExecuteAsync(CancellationToken.None),
    Cron.Minutely);

Console.WriteLine("Recurring reminder job registration attempted.");

//enque a test background job
// Resolve Hangfire's job client through dependency injection
//var jobClient = host.Services.GetRequiredService<IBackgroundJobClient>();

// Enqueue a test background job
//jobClient.Enqueue<TestHangfireJob>(
//    job => job.Execute());

host.Run();
