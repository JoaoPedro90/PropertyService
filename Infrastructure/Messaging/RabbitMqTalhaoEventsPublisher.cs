using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Shared.Events;

namespace PropertyService.Infrastructure.Messaging;

public sealed class RabbitMqTalhaoEventsPublisher : PropertyService.Application.Interfaces.ITalhaoEventsPublisher, IDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;

    public RabbitMqTalhaoEventsPublisher(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;

        var factory = new ConnectionFactory
        {
            HostName = _options.Host,
            Port = _options.Port,
            UserName = _options.User,
            Password = _options.Pass,
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
    }

    public Task PublishTalhaoCreatedAsync(TalhaoCreatedEvent evt, CancellationToken ct = default)
    {
        // ct não é usado diretamente pelo RabbitMQ.Client aqui; mantemos na assinatura para consistência.
        using var channel = _connection.CreateModel();

        // Exchange do tipo "topic": permite roteamento por routingKey.
        channel.ExchangeDeclare(exchange: _options.Exchange, type: ExchangeType.Topic, durable: true, autoDelete: false);

        var json = JsonSerializer.Serialize(evt);
        var body = Encoding.UTF8.GetBytes(json);

        var props = channel.CreateBasicProperties();
        props.Persistent = true;
        props.ContentType = "application/json";
        props.DeliveryMode = 2;

        channel.BasicPublish(
            exchange: _options.Exchange,
            routingKey: _options.RoutingKey,
            basicProperties: props,
            body: body
        );

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        try { _connection.Close(); } catch { }
        _connection.Dispose();
    }
}
