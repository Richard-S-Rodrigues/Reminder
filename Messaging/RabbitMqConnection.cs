using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Reminder.Messaging;

public class RabbitMqConnection
{
    private readonly RabbitMqSettings _settings;
    public RabbitMqConnection(IOptions<RabbitMqSettings> options) => _settings = options.Value;

    public IConnection CreateConnection()
    {
        var host = _settings.Host;
        var port = _settings.Port;
        var user = _settings.UserName;
        var password = _settings.Password;

        var uri = new Uri($"amqp://{user}:{password}@{host}:{port}/");
        var factory = new ConnectionFactory { Uri = uri };
        return factory.CreateConnection();
    }
}

public class RabbitMqSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
