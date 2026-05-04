namespace AI.TaskProcessingPlatform.Infrastructure.Cache;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public string? ConnectionString { get; init; }

    public string InstanceName { get; init; } = "task-platform:";

    public int DefaultTtlMinutes { get; init; } = 10;
}
