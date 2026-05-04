using AI.TaskProcessingPlatform.Domain.Common;

namespace AI.TaskProcessingPlatform.Domain.Events;

public class TaskCompletedEvent : IDomainEvent
{
    public Guid TaskId { get; }

    public DateTime OccurredOn { get; }

    public TaskCompletedEvent(Guid taskId)
    {
        TaskId = taskId;
        OccurredOn = DateTime.UtcNow;
    }
}
