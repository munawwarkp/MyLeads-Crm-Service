using Hangfire;
using MyLeads.Crm.Application.Interfaces;

namespace MyLeads.Crm.Api.BackgroundJobs
{
    public class HangfireReminderJobScheduler(
        IBackgroundJobClient backgroundJobClient): IReminderJobScheduler
    {
        public Task<string> ScheduleAsync(
           Guid activityId,
           Guid companyId,
           DateTime reminderAtUtc)
        {

            reminderAtUtc = DateTime.SpecifyKind(
                reminderAtUtc,
                DateTimeKind.Utc);

            var jobId = backgroundJobClient.Schedule<ReminderProcessingJob>(
                   job => job.ExecuteAsync(
                       activityId,
                       companyId,
                       CancellationToken.None),
                   reminderAtUtc);

            return Task.FromResult(jobId);
        }

        public Task CancelAsync(string jobId)
        {
            backgroundJobClient.Delete(jobId);

            return Task.CompletedTask;
        }

    }
}
