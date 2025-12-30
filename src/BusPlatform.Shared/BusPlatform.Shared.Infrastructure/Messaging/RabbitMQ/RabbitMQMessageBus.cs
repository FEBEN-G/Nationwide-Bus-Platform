using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace BusPlatform.Shared.Infrastructure.Messaging.RabbitMQ;

public class RabbitMQMessageBus : IMessageBus
{
    private readonly RabbitMQSettings _settings;
    private readonly ILogger<RabbitMQMessageBus> _logger;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMQMessageBus(IOptions<RabbitMQSettings> settings, ILogger<RabbitMQMessageBus> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    private async Task InitializeAsync()
    {
        if (_connection != null && _connection.IsOpen)
            return;

        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            UserName = _settings.UserName,
            Password = _settings.Password,
            VirtualHost = _settings.VirtualHost,
            Port = _settings.Port
        };

        _connection = await factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        await InitializeAsync();

        if (_channel is null) throw new InvalidOperationException("RabbitMQ channel is not initialized");

        var eventName = typeof(T).Name;
        
        // Ensure exchange exists
        await _channel.ExchangeDeclareAsync(exchange: "bus_platform_events", type: ExchangeType.Topic, durable: true, cancellationToken: cancellationToken);

        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        
        var properties = new BasicProperties();
        properties.Persistent = true;

        await _channel.BasicPublishAsync(
            exchange: "bus_platform_events",
            routingKey: eventName,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);
            
        _logger.LogInformation("Published event {EventName} to RabbitMQ", eventName);
    }
}
