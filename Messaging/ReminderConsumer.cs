using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Reminder.Services;

namespace Reminder.Messaging;

public class ReminderConsumer
{
    private readonly RabbitMqConnection _connection;
    private readonly WhatsAppService _whatsAppService;

    public ReminderConsumer(RabbitMqConnection connection, WhatsAppService whatsAppService)
    {
        _connection = connection;
        _whatsAppService = whatsAppService;
    }

    public void Start()
    {
        var connection = _connection.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare("reminders", durable: true, exclusive: false, autoDelete: false);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += (model, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            var reminder = JsonSerializer.Deserialize<Models.Reminder>(message)!;

            if (reminder.ScheduledAt <= DateTime.UtcNow)
            {
                Console.WriteLine($"Processing reminder: ID: {reminder.Id}, Message: {reminder.Message}, ScheduledAt (UTC): {reminder.ScheduledAt}, SendedAt (UTC): {reminder.SendedAt}");
                _whatsAppService.SendReminder(reminder);
                reminder.IsProcessed = true;
                channel.BasicAck(ea.DeliveryTag, false);
            }
            else
            {
                channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        channel.BasicConsume("reminders", autoAck: false, consumer: consumer);
    }
}
