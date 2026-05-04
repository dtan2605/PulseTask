using System.Text.Json;
using AI.TaskProcessingPlatform.Application.DTOs.Messaging;
using AI.TaskProcessingPlatform.Domain.Enums;
using AI.TaskProcessingPlatform.Infrastructure.Messaging;
using AI.TaskProcessingPlatform.Worker.Services;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace AI.TaskProcessingPlatform.Worker.Consumers;

public sealed class TaskCreatedConsumer : BackgroundService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly RabbitMqOptions _rabbitMqOptions;
    private readonly TaskProcessingOptions _taskProcessingOptions;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<TaskCreatedConsumer> _logger;

    private IConnection? _connection;
    private IModel? _channel;
    private string? _consumerTag;

    public TaskCreatedConsumer(
        IOptions<RabbitMqOptions> rabbitMqOptions,
        IOptions<TaskProcessingOptions> taskProcessingOptions,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<TaskCreatedConsumer> logger)
    {
        _rabbitMqOptions = rabbitMqOptions.Value;
        _taskProcessingOptions = taskProcessingOptions.Value;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                StartConsumer(stoppingToken);

                var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                using var registration = stoppingToken.Register(() => completion.TrySetResult());
                await completion.Task;
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Worker could not connect to RabbitMQ yet. Retrying in 5 seconds.");

                CloseRabbitMqResources();
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (_channel?.IsOpen == true && !string.IsNullOrWhiteSpace(_consumerTag))
            {
                _channel.BasicCancel(_consumerTag);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to cancel RabbitMQ consumer gracefully.");
        }

        CloseRabbitMqResources();
        return base.StopAsync(cancellationToken);
    }

    public override void Dispose()
    {
        CloseRabbitMqResources();
        base.Dispose();
    }

    private void StartConsumer(CancellationToken stoppingToken)
    {
        var connectionFactory = BuildConnectionFactory(_rabbitMqOptions);

        _connection = connectionFactory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.QueueDeclare(
            queue: _rabbitMqOptions.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _channel.BasicQos(
            prefetchSize: 0,
            prefetchCount: (ushort)_taskProcessingOptions.PrefetchCount,
            global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, messageArgs) => await HandleMessageAsync(messageArgs, stoppingToken);

        _consumerTag = _channel.BasicConsume(
            queue: _rabbitMqOptions.QueueName,
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation(
            "Worker consumer started. Queue: {QueueName}, prefetch: {PrefetchCount}.",
            _rabbitMqOptions.QueueName,
            _taskProcessingOptions.PrefetchCount);
    }

    private async Task HandleMessageAsync(BasicDeliverEventArgs messageArgs, CancellationToken stoppingToken)
    {
        if (_channel is null || !_channel.IsOpen)
        {
            _logger.LogWarning("RabbitMQ channel is not available while receiving a message.");
            return;
        }

        try
        {
            var message = Deserialize(messageArgs.Body);

            if (!IsValidMessage(message, out var validationError))
            {
                _logger.LogWarning(
                    "Invalid task message received. DeliveryTag: {DeliveryTag}, reason: {Reason}.",
                    messageArgs.DeliveryTag,
                    validationError);

                SafeAck(messageArgs.DeliveryTag);
                return;
            }

            using var scope = _serviceScopeFactory.CreateScope();
            var taskExecutionService = scope.ServiceProvider.GetRequiredService<ITaskExecutionService>();

            await taskExecutionService.ExecuteAsync(message, stoppingToken);
            SafeAck(messageArgs.DeliveryTag);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to deserialize task message. DeliveryTag: {DeliveryTag}.",
                messageArgs.DeliveryTag);

            SafeAck(messageArgs.DeliveryTag);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            SafeNack(messageArgs.DeliveryTag, requeue: true);
        }
        catch (Exception ex)
        {
            var requeue = !messageArgs.Redelivered;

            _logger.LogError(
                ex,
                "Unhandled error while processing message. DeliveryTag: {DeliveryTag}, redelivered: {Redelivered}, requeue: {Requeue}.",
                messageArgs.DeliveryTag,
                messageArgs.Redelivered,
                requeue);

            SafeNack(messageArgs.DeliveryTag, requeue);
        }
    }

    private static TaskCreatedMessageDto Deserialize(ReadOnlyMemory<byte> body)
    {
        var message = JsonSerializer.Deserialize<TaskCreatedMessageDto>(body.Span, SerializerOptions);
        if (message is null)
        {
            throw new JsonException("Task message payload is null.");
        }

        return message;
    }

    private static bool IsValidMessage(TaskCreatedMessageDto message, out string reason)
    {
        if (message.TaskId == Guid.Empty)
        {
            reason = "TaskId is empty.";
            return false;
        }

        if (message.UserId == Guid.Empty)
        {
            reason = "UserId is empty.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(message.InputData))
        {
            reason = "InputData is empty.";
            return false;
        }

        if (!Enum.IsDefined(typeof(TaskType), message.TaskType))
        {
            reason = $"TaskType '{message.TaskType}' is invalid.";
            return false;
        }

        if (message.TaskType == TaskType.Custom && string.IsNullOrWhiteSpace(message.CustomTypeName))
        {
            reason = "CustomTypeName is required for custom tasks.";
            return false;
        }

        reason = string.Empty;
        return true;
    }

    private void SafeAck(ulong deliveryTag)
    {
        try
        {
            _channel?.BasicAck(deliveryTag, multiple: false);
        }
        catch (AlreadyClosedException ex)
        {
            _logger.LogWarning(ex, "RabbitMQ channel closed while acknowledging message {DeliveryTag}.", deliveryTag);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to acknowledge message {DeliveryTag}.", deliveryTag);
        }
    }

    private void SafeNack(ulong deliveryTag, bool requeue)
    {
        try
        {
            _channel?.BasicNack(deliveryTag, multiple: false, requeue: requeue);
        }
        catch (AlreadyClosedException ex)
        {
            _logger.LogWarning(ex, "RabbitMQ channel closed while rejecting message {DeliveryTag}.", deliveryTag);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to reject message {DeliveryTag}.", deliveryTag);
        }
    }

    private void CloseRabbitMqResources()
    {
        try
        {
            if (_channel is { IsOpen: true })
            {
                _channel.Close();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error occurred while closing RabbitMQ channel.");
        }
        finally
        {
            _channel?.Dispose();
            _channel = null;
        }

        try
        {
            if (_connection is { IsOpen: true })
            {
                _connection.Close();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error occurred while closing RabbitMQ connection.");
        }
        finally
        {
            _connection?.Dispose();
            _connection = null;
        }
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
