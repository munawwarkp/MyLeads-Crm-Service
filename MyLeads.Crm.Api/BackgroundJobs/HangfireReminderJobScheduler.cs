using Hangfire;
using MyLeads.Crm.Application.Interfaces;

namespace MyLeads.Crm.Api.BackgroundJobs
{
    public class HangfireReminderJobScheduler(
        IBackgroundJobClient backgroundJobClient): IReminderJobScheduler
    {
        public Task ScheduleAsync(
           Guid activityId,
           Guid companyId,
           DateTime reminderAtUtc)
        {
            backgroundJobClient.Schedule<ReminderProcessingJob>(
               job => job.ExecuteAsync(
                   activityId,
                   companyId,
                   CancellationToken.None),
               reminderAtUtc);

            return Task.CompletedTask;
        }
    }
}
