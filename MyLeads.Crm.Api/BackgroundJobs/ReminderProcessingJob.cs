using MyLeads.Crm.Application.Features.Activities.Events;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;

namespace MyLeads.Crm.Api.BackgroundJobs
{
    public class ReminderProcessingJob(
       IActivityReminderEventPublisher eventPublisher,
        ILogger<ReminderProcessingJob> logger)
    {
        //hangfire should only publish an event to RabbitMq, rabbitmq consumer will handle notification creation.
        public async Task ExecuteAsync(
          Guid activityId,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            var reminderEvent = new ReminderDueEvent
            {
                EventId = Guid.NewGuid(),
                ActivityId = activityId,
                CompanyId = companyId
            };

            await eventPublisher.PublishAsync(
                reminderEvent,
                cancellationToken);

            logger.LogInformation(
               "Reminder due event published for activity {ActivityId}.",
               activityId);
        }


        //due reminder form sql server,create notification , mark reminders as sent
        //public async Task ExecuteAsync(
        //   CancellationToken cancellationToken = default)
        //{
        //    var nowUtc = DateTime.UtcNow;

        //    //var reminders = await activityRepository.GetDueRemindersAsync(
        //    //    nowUtc,
        //    //    batchSize: 100,
        //    //    cancellationToken);

        //    var reminders = await activityRepository.ClaimDueRemindersAsync(
        //        nowUtc,
        //        batchSize: 100,
        //        cancellationToken);

        //    logger.LogInformation(
        //        "Found {ReminderCount} due reminders.",
        //        reminders.Count);


        //    foreach (var reminder in reminders)
        //    {
        //        logger.LogInformation(
        //            "Processing reminder for activity {ActivityId}, assigned user {UserId}.",
        //            reminder.Id,
        //            reminder.AssignedToUserId);

        //        if (!reminder.AssignedToUserId.HasValue)
        //        {
        //            logger.LogWarning(
        //                "Activity {ActivityId} has no assigned user. Skipping notification.",
        //                reminder.Id);

        //            continue;
        //        }

        //        var notification = new Notification
        //        {
        //            Id = Guid.NewGuid(),
        //            CompanyId = reminder.CompanyId,
        //            UserId = reminder.AssignedToUserId.Value,
        //            ActivityId = reminder.Id,
        //            Title = "Activity reminder",
        //            Message = $"{reminder.Subject} is due."
        //        };

        //        await notificationRepository.AddAsync(
        //            notification,
        //            cancellationToken);

        //        logger.LogInformation(
        //            "Notification added to DbContext for activity {ActivityId}.",
        //            reminder.Id);

        //        reminder.ReminderStatus = ReminderStatus.Sent;
        //        reminder.ReminderSentAtUtc = DateTime.UtcNow;

        //        await notificationRepository.SaveChangesAsync(
        //            cancellationToken);

        //        logger.LogInformation(
        //            "Notification created for activity {ActivityId}.",
        //            reminder.Id);

        //    }
        //}
    }
}
