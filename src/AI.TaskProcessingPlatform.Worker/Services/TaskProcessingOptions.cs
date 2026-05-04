using System.ComponentModel.DataAnnotations;

namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed class TaskProcessingOptions
{
    public const string SectionName = "TaskProcessing";

    [Range(5, 300)]
    public int ProcessingTimeoutSeconds { get; init; } = 60;

    [Range(0, 10_000)]
    public int SimulatedLatencyMs { get; init; } = 350;

    [Range(0, 100)]
    public int SimulatedFailureRatePercent { get; init; } = 0;

    [Range(1, 100)]
    public int PrefetchCount { get; init; } = 1;
}
