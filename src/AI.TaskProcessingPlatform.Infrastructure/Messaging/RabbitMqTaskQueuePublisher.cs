using System.Text.Json;
using AI.TaskProcessingPlatform.Application.DTOs.Messaging;
using AI.TaskProcessingPlatform.Application.Interfaces.Messaging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace AI.TaskProcessingPlatform.Infrastructure.Messaging;

public sealed class RabbitMqTaskQueuePublisher : ITaskQueuePublisher
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqTaskQueuePublisher> _logger;

    public RabbitMqTaskQueuePublisher(
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqTaskQueuePublisher> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task PublishTaskCreatedAsync(TaskCreatedMessageDto message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        cancellationToken.ThrowIfCancellationRequested();

        var factory = BuildConnectionFactory(_options);

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: _options.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var payload = JsonSerializer.SerializeToUtf8Bytes(message, SerializerOptions);
        var properties = channel.CreateBasicProperties();
        properties.ContentType = "application/json";
        properties.DeliveryMode = 2; // Persistent message.

        channel.BasicPublish(
            exchange: string.Empty,
            routingKey: _options.QueueName,
            basicProperties: properties,
            body: payload);

        _logger.LogInformation(
            "Published task {TaskId} to RabbitMQ queue {QueueName}.",
            message.TaskId,
            _options.QueueName);

        return Task.CompletedTask;
    }

    private static ConnectionFactory BuildConnectionFactory(RabbitMqOptions options)
    {
        var factory = new ConnectionFactory
        {
            HostName = options.HostName,
            Port = options.Port,
            VirtualHost = options.VirtualHost,
            UserName = options.UserName,
            Password = options.Password,
            DispatchConsumersAsync = true
        };

        if (options.UseTls)
        {
            factory.Ssl = new SslOption
            {
                Enabled = true,
                ServerName = options.HostName,
                Version = System.Security.Authentication.SslProtocols.Tls12
            };
        }

        return factory;
    }
}
