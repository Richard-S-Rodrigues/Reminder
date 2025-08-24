using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace Reminder.Messaging;

public class ReminderPublisher
{
    private readonly RabbitMqConnection _connection;

    public ReminderPublisher(RabbitMqConnection connection)
    {
        _connection = connection;
    }

    public void Publish(Models.Reminder reminder)
    {
        using var connection = _connection.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare("reminders", durable: true, exclusive: false, autoDelete: false);
        
        reminder.ScheduledAt = reminder.ScheduledAt.ToUniversalTime();
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(reminder));

        Console.WriteLine($"Publishing reminder: ID: {reminder.Id}, Message: {reminder.Message}, ScheduledAt (UTC): {reminder.ScheduledAt}, SendedAt (UTC): {reminder.SendedAt}");

        channel.BasicPublish(exchange: "", routingKey: "reminders", basicProperties: null, body: body);
    }
}
