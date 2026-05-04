using AI.TaskProcessingPlatform.Application.DTOs.Messaging;

namespace AI.TaskProcessingPlatform.Application.Interfaces.Messaging;

public interface ITaskQueuePublisher
{
    Task PublishTaskCreatedAsync(
        TaskCreatedMessageDto message,
        CancellationToken cancellationToken = default);
}
