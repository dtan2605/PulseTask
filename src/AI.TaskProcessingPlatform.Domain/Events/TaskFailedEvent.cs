using AI.TaskProcessingPlatform.Domain.Common;

namespace AI.TaskProcessingPlatform.Domain.Events;

public class TaskFailedEvent : IDomainEvent
{
    public Guid TaskId { get; }

    public string Reason { get; }

    public DateTime OccurredOn { get; }

    public TaskFailedEvent(Guid taskId, string reason)
    {
        TaskId = taskId;
        Reason = reason;
        OccurredOn = DateTime.UtcNow;
    }
}
