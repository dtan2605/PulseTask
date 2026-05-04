using AI.TaskProcessingPlatform.Application.DTOs.Messaging;

namespace AI.TaskProcessingPlatform.Worker.Services;

public interface ITaskExecutionService
{
    Task ExecuteAsync(TaskCreatedMessageDto message, CancellationToken cancellationToken);
}
