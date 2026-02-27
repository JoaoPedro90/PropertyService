namespace PropertyService.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string User { get; set; } = "guest";
    public string Pass { get; set; } = "guest";

    // Onde publicar
    public string Exchange { get; set; } = "property.events";
    public string RoutingKey { get; set; } = "talhao.created";
}
