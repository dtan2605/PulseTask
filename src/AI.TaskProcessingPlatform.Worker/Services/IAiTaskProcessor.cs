using AI.TaskProcessingPlatform.Domain.Enums;

namespace AI.TaskProcessingPlatform.Worker.Services;

public interface IAiTaskProcessor
{
    Task<AiProcessingResult> ProcessAsync(
        TaskType taskType,
        string? customTypeName,
        string inputData,
        CancellationToken cancellationToken);
}
