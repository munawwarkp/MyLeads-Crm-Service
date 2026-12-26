using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyLeads.Crm.Application.Features.Activities.Events;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;


namespace MyLeads.Crm.Infrastructure.Messaging
{
    public class ActivityReminderConsumer(
        RabbitMqConnectionFactory connectionFactory,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<ActivityReminderConsumer> logger) : BackgroundService
    {
        private IConnection? _connection;
        private IChannel? _channel;
        private string? _consumerTag;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _connection = await connectionFactory.CreateConnectionAsync(
                stoppingToken);

            _channel = await _connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

            await _channel.ExchangeDeclareAsync(
                exchange: "crm_events",
                type: ExchangeType.Direct,
                durable: true,
                cancellationToken: stoppingToken);

            await _channel.QueueDeclareAsync(
                queue: "activity_reminder_due_queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: stoppingToken);

            await _channel.QueueBindAsync(
                queue: "activity_reminder_due_queue",
                exchange: "crm_events",
                routingKey: nameof(ReminderDueEvent),
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, args) =>
            {
                // Message processing will be added next.
                try 
                { 

                    var message = Encoding.UTF8.GetString(args.Body.ToArray());

                    //var reminderEvent = JsonSerializer.Deserialize<ReminderDueEvent>(message);

                    ReminderDueEvent? reminderEvent;

                    //later introduce a dead letter queue
                    try
                    {
                        reminderEvent = JsonSerializer.Deserialize<ReminderDueEvent>(message);
                    }
                    catch (JsonException ex)
                    {
                        logger.LogWarning(ex, "Received an invalid reminder event.");

                        await _channel.BasicAckAsync(
                            args.DeliveryTag,
                            multiple: false);

                        return;
                    }

                    if (reminderEvent is null)
                    {
                        logger.LogWarning("Received an invalid reminder event.");

                        await _channel.BasicAckAsync(
                             args.DeliveryTag,
                             multiple: false);

                        return;
                    }

                    using var scope = serviceScopeFactory.CreateScope();

                    var activityRepository = scope.ServiceProvider
                        .GetRequiredService<IActivityRepository>();

                    var notificationRepository = scope.ServiceProvider
                     .GetRequiredService<INotificationRepository>();

                    var notificationPushService =
                        scope.ServiceProvider.GetRequiredService<INotificationPushService>();

                    var activity = await activityRepository.GetByIdAsync(
                        reminderEvent.ActivityId,
                        reminderEvent.CompanyId);

                    if (activity is null)
                    {
                        logger.LogInformation(
                            "Activity {ActivityId} not found. Skipping reminder.",
                            reminderEvent.ActivityId);

                        await _channel.BasicAckAsync(
                            args.DeliveryTag,
                            multiple: false);

                        return;
                    }

                    if (activity.IsDeleted ||
                        activity.IsCompleted ||
                        activity.ReminderStatus != ReminderStatus.Pending ||
                        activity.ReminderScheduledAtUtc > DateTime.UtcNow)
                    {
                        await _channel.BasicAckAsync(
                            args.DeliveryTag,
                            multiple: false);

                        return;
                    }

                    if (activity.AssignedToUserId is null)
                    {
                        activity.ReminderStatus = ReminderStatus.Failed;

                        await activityRepository.SaveChangesAsync();

                        await _channel.BasicAckAsync(
                            args.DeliveryTag,
                            multiple: false);

                        return;
                    }

                    var notification = new Notification
                    {
                        Id = Guid.NewGuid(),
                        CompanyId = activity.CompanyId,
                        UserId = activity.AssignedToUserId.Value,
                        ActivityId = activity.Id,
                        Title = "Activity reminder",
                        Message = $"{activity.Subject} is due.",
                        IsRead = false,
                        CreatedAtUtc = DateTime.UtcNow
                    };

                    await notificationRepository.AddAsync(notification);

                    activity.ReminderStatus = ReminderStatus.Sent;
                    activity.ReminderSentAtUtc = DateTime.UtcNow;
                    activity.ReminderJobId = null;

                    await notificationRepository.SaveChangesAsync();

                    //send the notification through signalR
                    try
                    {
                        await notificationPushService.SendNotificationAsync(
                            activity.CompanyId,
                            activity.AssignedToUserId.Value,
                            notification);
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(
                            ex,
                            "Failed to push reminder notification through SignalR for activity {ActivityId}.",
                            activity.Id);
                    }

                    await _channel.BasicAckAsync(
                        args.DeliveryTag,
                        multiple: false);

                }
                catch(Exception ex)
                {
                    logger.LogError(
                       ex,
                       "Error processing reminder event.");

                    await _channel.BasicNackAsync(
                        args.DeliveryTag,
                        multiple: false,
                        requeue: true);
                }
            };

            _consumerTag = await _channel.BasicConsumeAsync(
                queue: "activity_reminder_due_queue",
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);

        }

        public override async Task StopAsync(
            CancellationToken cancellationToken)
        {
            await base.StopAsync(cancellationToken);

            if (_channel is not null && _consumerTag is not null)
            {
                await _channel.BasicCancelAsync(
                    _consumerTag,
                    cancellationToken: cancellationToken);
            }

            if (_channel is not null)
                await _channel.DisposeAsync();

            if (_connection is not null)
                await _connection.DisposeAsync();
        }
    }
}
