using AI.TaskProcessingPlatform.Domain.Common;

namespace AI.TaskProcessingPlatform.Domain.Events;

public class TaskCreatedEvent : IDomainEvent
{
    public Guid TaskId { get; }

    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    public TaskCreatedEvent(Guid taskId)
    {
        TaskId = taskId;
    }
}
