using MyLeads.Crm.Application.Features.Activities.Events;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MyLeads.Crm.Infrastructure.Messaging
{
    public class RabbitMqActivityReminderEventPublisher (
        RabbitMqConnectionFactory connectionFactory): IActivityReminderEventPublisher
    {
        public async Task PublishAsync(
            ReminderDueEvent reminderEvent,
            CancellationToken cancellationToken = default)
        {
            await using var connection = await connectionFactory.CreateConnectionAsync(
                  cancellationToken);

            await using var channel =
                await connection.CreateChannelAsync(
                    cancellationToken: cancellationToken);

            await channel.ExchangeDeclareAsync(
              exchange: "crm_events",
              type: ExchangeType.Direct,
              durable: true,
              cancellationToken: cancellationToken);

            var eventName = typeof(ReminderDueEvent).Name;


            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(reminderEvent));

            await channel.BasicPublishAsync(
                exchange: "crm_events",
                routingKey: eventName,
                body: body,
                cancellationToken: cancellationToken);

        }
    }
}
