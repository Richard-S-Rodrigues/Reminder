using Reminder.Messaging;

namespace Reminder.Workers;

public class ReminderWorker : BackgroundService
{
    private readonly ReminderConsumer _consumer;

    public ReminderWorker(ReminderConsumer consumer)
    {
        _consumer = consumer;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Start();
        return Task.CompletedTask;
    }
}
