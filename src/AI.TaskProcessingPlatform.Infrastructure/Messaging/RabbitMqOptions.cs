using System.ComponentModel.DataAnnotations;

namespace AI.TaskProcessingPlatform.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    [Required]
    public string HostName { get; init; } = "localhost";

    [Range(1, 65535)]
    public int Port { get; init; } = 5672;

    public string VirtualHost { get; init; } = "/";

    [Required]
    public string UserName { get; init; } = "guest";

    [Required]
    public string Password { get; init; } = "guest";

    [Required]
    public string QueueName { get; init; } = "task-created";

    public bool UseTls { get; init; } = false;
}
